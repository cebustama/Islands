using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

using Islands.PCG.Core;
using Islands.PCG.Fields;
using Islands.PCG.Grids;
using Islands.PCG.Layout.Maps.Operators;
using static Islands.Noise;

// H1a (PL-14): rivers fed by the rain of the climate. Design and decisions:
// Documentation~/planning/active/Hydrology_Module_Design.md §4 and NoiseLab_H1_Startup.md.
//
// - Where the water runs is decided once for the whole planet, on a grid fixed to the world
//   (RiverPerView cells per view width, east joined to west), as the ocean: a river can come
//   from far beyond the view, so nothing here depends on the view and dragging never changes a
//   river. The view only adds detail: where inside each coarse cell the river passes.
// - Steps, in the order of the package's HeightFieldHydrologyOps2D: fill the hollows from the
//   coast (Priority-Flood + ε, Barnes 2014), each cell drains to its steepest lower neighbour
//   (D8), and the water is added up from the highest cell to the lowest. The package counts
//   cells; here each cell adds its runoff = max(0, rain − Evaporation · temperature).
// - The rain is the moisture of the view's climate (noise, coast, wind, latitude) without
//   Aridity: that term already is evaporation, for the biomes, and it would count twice.
public partial class NoiseLab
{
    const int RiverPerView = 32;                                // coarse cells per view width (~39 km)
    const int RiverW = (int)PlanetPeriod * RiverPerView;        // 1024
    const int RiverH = 2 * (int)LatitudeSpan * RiverPerView;    // 512
    const int RiverMargin = 4 * RiverPerView;                   // climate margin on each side of the seam
    const int RiverSub = 5;                                     // height samples per cell side for the view's detail (odd: the centre is one)
    const float RiverEpsilon = 1e-5f;                           // as the package's default

    // Units (D-H-1, the size of the Earth): runoff 1 = RunoffMm of water a year over the cell (an
    // assumption: about the wettest river basins), so the flow reads in m³/s.
    const float RunoffMm = 2000f;
    const float RiverCellKm = KmPerView / RiverPerView;
    const float CellFlow = RiverCellKm * RiverCellKm * 1e6f * (RunoffMm * 1e-3f) / 31557600f; // m³/s of one cell at runoff 1

    const float RiverFromDefault = 500f, EvaporationDefault = 0.5f;
    [SerializeField, Range(100f, 10000f)] float riverFrom = RiverFromDefault;     // m³/s from which a cell is drawn as a river
    [SerializeField, Range(0f, 1f)] float evaporation = EvaporationDefault;       // runoff = rain − evaporation · temperature

    float[] riverHeight, riverTemp, riverRain;   // per coarse cell: height, climate
    string riverHeightKey, riverClimateKey, riverFlowKey;
    RiverNet rivers;
    float riverHeightMs, riverClimateMs;

    class RiverNet
    {
        public float[] filled, flow;  // height above the sea without hollows; flow in m³/s
        public int[] dir;             // D8 direction (0 = N, then as the package), −1 = sea
        public int state, land;
        public float ms, dryShare, filledShare, deepest, imbalance, biggest;
        public int mouths, biggestCell;
    }

    bool RiversAvailable => planet && colouring == Colouring.Biomes;

    // Anything on screen that needs the rivers?
    bool RiversShown()
    {
        if (!RiversAvailable) return false;
        bool map = false;
        for (int k = 0; k < viewCount; k++)
        {
            Show s = Effective(k);
            if (s == Show.Rivers || s == Show.Flow) return true;
            map |= s == Show.Map;
        }
        if (map) foreach (var o in overlays) if (o.layer == OvRivers && o.on && o.opacity > 0f) return true;
        return false;
    }

    // The planet's rivers, each step only when something it reads has changed.
    void EnsureRivers()
    {
        if (!RiversAvailable) return;
        string heightKey = HeightKey();
        if (riverHeight == null || riverHeightKey != heightKey)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            const float step = 1f / RiverPerView;
            riverHeight = RiverHeights(0f, -LatitudeSpan, RiverW, RiverH, step);
            riverHeightKey = heightKey;
            riverHeightMs = (float)watch.Elapsed.TotalMilliseconds;
        }
        string climateKey = $"{heightKey}|{F(threshold)}|{ClimateKey(false)}|{islandRule}";
        if (riverRain == null || riverClimateKey != climateKey)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            RiverClimate();
            riverClimateKey = climateKey;
            riverClimateMs = (float)watch.Elapsed.TotalMilliseconds;
        }
        string flowKey = $"{climateKey}|{F(evaporation)}";
        if (rivers == null || riverFlowKey != flowKey)
        {
            rivers = ComputeRivers(Runoff(), true, useBurst);
            riverFlowKey = flowKey;
        }
    }

    // Heights on a w × h grid whose lower-left corner is (x, y), as the view's.
    float[] RiverHeights(float x, float y, int w, int h, float step)
    {
        var src = new float[FieldCount][];
        int keepState = burstState;
        foreach (int k in HeightFields())
        {
            src[k] = new float[w * h];
            SampleInto(src[k], GetField(k), FieldSeed(k), w, h, x + 0.5f * step, y + 0.5f * step, step);
        }
        burstState = keepState;
        var target = new float[w * h];
        CombineHeight(target, src, w, y + 0.5f * step, step);
        return target;
    }

    // Temperature and moisture of every coarse cell, with the big picture's climate (always the
    // sweep wind). The grid carries RiverMargin cells of the other side of the planet at each
    // end, so the wind and the coast do not notice the seam.
    void RiverClimate()
    {
        const int w = RiverW + 2 * RiverMargin;
        var ext = new float[w * RiverH];
        for (int y = 0; y < RiverH; y++)
            for (int x = 0; x < w; x++)
                ext[y * w + x] = riverHeight[y * RiverW + (x - RiverMargin + RiverW) % RiverW];

        float[] sea = null;
        if (ocean)
        {
            var region = GetOceanRegion(0);
            sea = new float[w * RiverH];
            var field = new NativeArray<float>(region.anom, Allocator.TempJob);
            var output = new NativeArray<float>(sea.Length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);
            var probe = new NativeArray<int>(1, Allocator.TempJob);
            try
            {
                new RegionSampleJob
                {
                    field = field, output = output, probe = probe, first = 0, cols = w, n = RiverPerView,
                    originX = 0f, originY = -LatitudeSpan, shiftX = RiverMargin, shiftY = 0,
                    oceanN = region.ny, perView = OceanPerView, stride = OceanStride, latitudeSpan = LatitudeSpan,
                    wrapW = region.nx, period = PlanetPeriod
                }.ScheduleParallel(RiverH, 8, default).Complete();
                output.CopyTo(sea);
            }
            finally { field.Dispose(); output.Dispose(); probe.Dispose(); }
        }
        riverTemp = Ensure(riverTemp, RiverW * RiverH);
        riverRain = Ensure(riverRain, RiverW * RiverH);
        SweepClimate(ext, sea, RiverW, RiverH, RiverMargin, 0f, -LatitudeSpan, PlanetPeriod, 0f, riverTemp, riverRain);
    }

    float[] Runoff()
    {
        var r = new float[RiverW * RiverH];
        for (int i = 0; i < r.Length; i++)
            r[i] = riverHeight[i] >= threshold ? Mathf.Max(0f, riverRain[i] - evaporation * riverTemp[i]) : 0f;
        return r;
    }

    // Fill, D8 and accumulation over the planet grid. runoff: what each cell adds (0–1). The
    // heights go in minus the sea level: the package's D8 reads every sea cell as height 0.
    RiverNet ComputeRivers(float[] runoff, bool wrap, bool burst)
    {
        int cells = RiverW * RiverH;
        var net = new RiverNet { filled = new float[cells], flow = new float[cells], dir = new int[cells] };
        var height = new NativeArray<float>(cells, Allocator.TempJob);
        var land = new NativeArray<byte>(cells, Allocator.TempJob);
        for (int i = 0; i < cells; i++)
        {
            if (riverHeight[i] < threshold) continue;
            land[i] = 1;
            height[i] = riverHeight[i] - threshold;
            net.land++;
        }
        var rain = new NativeArray<float>(runoff, Allocator.TempJob);
        var filled = new NativeArray<float>(cells, Allocator.TempJob);
        var flow = new NativeArray<float>(cells, Allocator.TempJob);
        var dir = new NativeArray<int>(cells, Allocator.TempJob);
        var probe = new NativeArray<int>(1, Allocator.TempJob);
        try
        {
            var job = new RiverFlowJob
            {
                height = height, land = land, runoff = rain, filled = filled, flow = flow, dir = dir, probe = probe,
                w = RiverW, h = RiverH, landCount = net.land, wrap = wrap, epsilon = RiverEpsilon
            };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            if (burst) job.Schedule().Complete(); else job.Execute();
            net.ms = (float)watch.Elapsed.TotalMilliseconds;
            net.state = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                      : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            filled.CopyTo(net.filled);
            flow.CopyTo(net.flow);
            dir.CopyTo(net.dir);
        }
        finally
        {
            height.Dispose(); land.Dispose(); rain.Dispose(); filled.Dispose();
            flow.Dispose(); dir.Dispose(); probe.Dispose();
        }

        // Statistics, and the balance: what rains is what reaches the sea.
        double fallen = 0.0, arrived = 0.0;
        int dry = 0, raised = 0;
        net.biggestCell = -1;
        for (int i = 0; i < cells; i++)
        {
            if (riverHeight[i] < threshold) continue;
            fallen += runoff[i];
            if (runoff[i] <= 0f) dry++;
            float depth = net.filled[i] - (riverHeight[i] - threshold);
            if (depth > 0f) raised++;
            net.deepest = Mathf.Max(net.deepest, depth);
            int down = Downstream(net, i, wrap);
            if (down >= 0 && net.dir[down] >= 0) continue;
            arrived += net.flow[i];                               // a mouth: the next cell is sea
            if (net.flow[i] * CellFlow >= riverFrom) net.mouths++;
            if (net.flow[i] > net.biggest) { net.biggest = net.flow[i]; net.biggestCell = i; }
        }
        net.dryShare = net.land > 0 ? (float)dry / net.land : 0f;
        net.filledShare = net.land > 0 ? (float)raised / net.land : 0f;
        net.imbalance = fallen > 0.0 ? (float)(System.Math.Abs(arrived - fallen) / fallen) : 0f;
        net.biggest *= CellFlow;
        return net;
    }

    // The cell the water of cell i goes to (sea cells included), or −1 off the grid.
    static int Downstream(RiverNet net, int i, bool wrap)
    {
        int d = net.dir[i];
        if (d < 0) return -1;
        int x = i % RiverW + RiverFlowJob.Dx(d), y = i / RiverW + RiverFlowJob.Dy(d);
        if (wrap) x = (x + RiverW) % RiverW;
        return x < 0 || x >= RiverW || y < 0 || y >= RiverH ? -1 : y * RiverW + x;
    }

    // ---------------------------------------------------------------------------------
    // Drawing. A cell with enough water is a node; each node sits at the lowest of RiverSub ×
    // RiverSub height samples of its cell (fixed to the world), so the line follows the valley the
    // coarse grid cannot see. Between nodes the line is a smooth curve: from the middle of one
    // link to the middle of the next, bent by the node between them, so tributaries join without
    // a corner. The width grows with √flow (Leopold & Maddock 1953, not read) and is exaggerated:
    // at this scale a real river is thinner than a pixel.
    // ---------------------------------------------------------------------------------

    float[] riverCover;             // view cells, 0–1: how much of the pixel is river
    float[] nodeX, nodeY;           // of the cells in the last patch
    string nodeKey;
    float riverDrawMs;

    void ViewRivers()
    {
        EnsureRivers();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        riverCover = DrawRivers(riverCover, sampleN, sampleN, offset.x, offset.y, 1f, riverFrom, true);
        riverDrawMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // River cover of a picture n × rows pixels, `span` view widths across, from (x0, y0).
    // low: nodes at the lowest sample of the cell (else at its centre: far views).
    float[] DrawRivers(float[] cover, int n, int rows, float x0, float y0, float span, float from, bool low)
    {
        cover = Ensure(cover, n * rows);
        System.Array.Clear(cover, 0, cover.Length);
        float spanY = span * rows / n, pixels = n / span;
        // Cells that can touch the picture: 3 more on each side (a curve reaches 2 cells away).
        int cx0 = Mathf.FloorToInt(x0 * RiverPerView) - 3, cx1 = Mathf.CeilToInt((x0 + span) * RiverPerView) + 3;
        int cy0 = Mathf.Max(0, Mathf.FloorToInt((y0 + LatitudeSpan) * RiverPerView) - 3);
        int cy1 = Mathf.Min(RiverH, Mathf.CeilToInt((y0 + spanY + LatitudeSpan) * RiverPerView) + 3);
        int cw = cx1 - cx0, ch = cy1 - cy0;
        if (cw <= 0 || ch <= 0) return cover;
        RiverNodes(cx0, cy0, cw, ch, low);

        int Cell(int cx, int cy) => cy * RiverW + ((cx % RiverW) + RiverW) % RiverW;
        float minFlow = from / CellFlow;
        var fed = new bool[cw * ch]; // a river enters this cell from above
        for (int pass = 0; pass < 2; pass++)
            for (int j = 0; j < ch; j++)
                for (int i = 0; i < cw; i++)
                {
                    int a = Cell(cx0 + i, cy0 + j);
                    int d = rivers.dir[a];
                    if (d < 0 || rivers.flow[a] < minFlow) continue;
                    int bi = i + RiverFlowJob.Dx(d), bj = j + RiverFlowJob.Dy(d);
                    if (bi < 0 || bj < 0 || bi >= cw || bj >= ch) continue;
                    int kb = bj * cw + bi;
                    if (pass == 0) { fed[kb] = true; continue; }

                    int ka = j * cw + i;
                    var pa = new Vector2((nodeX[ka] - x0) * pixels, (nodeY[ka] - y0) * pixels);
                    var pb = new Vector2((nodeX[kb] - x0) * pixels, (nodeY[kb] - y0) * pixels);
                    float q = rivers.flow[a] / minFlow;
                    float width = Mathf.Max(1f, 0.25f * Mathf.Sqrt(q) * (span <= 1f ? n / 256f : 1f));
                    float alpha = Mathf.Lerp(0.7f, 1f, Mathf.InverseLerp(1f, 6f, q));
                    var mid = 0.5f * (pa + pb);
                    if (!fed[ka]) Curve(cover, n, rows, pa, 0.5f * (pa + mid), mid, width, alpha);
                    int e = rivers.dir[Cell(cx0 + bi, cy0 + bj)];
                    int ci = e < 0 ? -1 : bi + RiverFlowJob.Dx(e), cj = e < 0 ? -1 : bj + RiverFlowJob.Dy(e);
                    if (ci < 0 || cj < 0 || ci >= cw || cj >= ch) // the sea (or the edge of the patch)
                        Curve(cover, n, rows, mid, 0.5f * (mid + pb), pb, width, alpha);
                    else
                    {
                        int kc = cj * cw + ci;
                        var pc = new Vector2((nodeX[kc] - x0) * pixels, (nodeY[kc] - y0) * pixels);
                        Curve(cover, n, rows, mid, pb, 0.5f * (pb + pc), width, alpha);
                    }
                }
        return cover;
    }

    // Where the river passes inside each cell of the patch, in world units.
    void RiverNodes(int cx0, int cy0, int cw, int ch, bool low)
    {
        string key = $"{riverHeightKey}|{cx0}|{cy0}|{cw}|{ch}|{low}";
        if (nodeKey == key) return;
        const float cell = 1f / RiverPerView, sub = cell / RiverSub;
        nodeX = new float[cw * ch];
        nodeY = new float[cw * ch];
        int w = cw * RiverSub;
        float[] fine = low ? RiverHeights(cx0 * cell, cy0 * cell - LatitudeSpan, w, ch * RiverSub, sub) : null;
        for (int j = 0; j < ch; j++)
            for (int i = 0; i < cw; i++)
            {
                int best = RiverSub / 2 * RiverSub + RiverSub / 2; // the centre
                if (low)
                {
                    float lowest = float.MaxValue;
                    for (int s = 0; s < RiverSub * RiverSub; s++)
                    {
                        float v = fine[(j * RiverSub + s / RiverSub) * w + i * RiverSub + s % RiverSub];
                        if (v < lowest) { lowest = v; best = s; }
                    }
                }
                nodeX[j * cw + i] = (cx0 + i) * cell + (best % RiverSub + 0.5f) * sub;
                nodeY[j * cw + i] = (cy0 + j) * cell + (best / RiverSub + 0.5f) * sub - LatitudeSpan;
            }
        nodeKey = key;
    }

    // A quadratic curve a → c bent by b, stamped with a soft round brush.
    static void Curve(float[] cover, int n, int rows, Vector2 a, Vector2 b, Vector2 c, float width, float alpha)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(2f * ((b - a).magnitude + (c - b).magnitude)));
        float radius = 0.5f * width;
        for (int s = 0; s <= steps; s++)
        {
            float t = (float)s / steps, r = 1f - t;
            Vector2 p = r * r * a + 2f * r * t * b + t * t * c;
            int px0 = Mathf.Max(0, Mathf.FloorToInt(p.x - radius - 1f)), px1 = Mathf.Min(n - 1, Mathf.CeilToInt(p.x + radius));
            int py0 = Mathf.Max(0, Mathf.FloorToInt(p.y - radius - 1f)), py1 = Mathf.Min(rows - 1, Mathf.CeilToInt(p.y + radius));
            for (int y = py0; y <= py1; y++)
                for (int x = px0; x <= px1; x++)
                {
                    float dx = x + 0.5f - p.x, dy = y + 0.5f - p.y;
                    float k = alpha * Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                    if (k > cover[y * n + x]) cover[y * n + x] = k;
                }
        }
    }

    static readonly Color32 RiverBlue = Hex("2F86D8"), PlainSea = Hex("C9DCE6"), PlainLow = Hex("F0EBDC"), PlainHigh = Hex("A8977A");
    static readonly Color32 FlowLow = Hex("EFE6CF"), FlowMid = Hex("4FA3B8"), FlowHigh = Hex("14285A");

    // Layer Rivers: the rivers alone over plain land (darker = higher).
    Color32 RiverColour(int i) => values[i] < threshold ? PlainSea
        : Color32.Lerp(Color32.Lerp(PlainLow, PlainHigh, (values[i] - threshold) / 0.8f), RiverBlue, riverCover[i]);

    // Layer River flow: the water through each coarse cell, as it was computed (log scale, 1 m³/s to
    // 100 000). Land the coarse grid takes for sea is grey.
    Color32 FlowMapColour(float height, float x, float y)
    {
        if (height < threshold) return PlainSea;
        int cx = Mathf.FloorToInt((x - PlanetPeriod * Mathf.Floor(x / PlanetPeriod)) * RiverPerView) % RiverW;
        int cy = Mathf.Clamp(Mathf.FloorToInt((y + LatitudeSpan) * RiverPerView), 0, RiverH - 1);
        int c = cy * RiverW + cx;
        if (rivers.dir[c] < 0) return LandTint;
        return Ramp3(FlowLow, FlowMid, FlowHigh, Mathf.Clamp01(Mathf.Log10(Mathf.Max(1f, rivers.flow[c] * CellFlow)) / 5f));
    }

    // The big pictures: rivers over the biomes (Rivers) or the flow itself (River flow). Far away only
    // the larger ones are drawn: from ×4 on, twice the width, twice the water needed.
    void BigRivers(Color32[] pixels, int n, int rows, float[] heights)
    {
        EnsureRivers();
        var cover = DrawRivers(null, n, rows, bigOrigin.x, bigOrigin.y, bigScale, riverFrom * Mathf.Max(1f, 0.25f * bigScale), bigScale < WorldScale);
        for (int i = 0; i < pixels.Length; i++)
            if (heights[i] >= threshold) pixels[i] = Color32.Lerp(pixels[i], RiverBlue, cover[i]);
    }

    void BigFlow(Color32[] pixels, int n, float[] heights, float step)
    {
        EnsureRivers();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = FlowMapColour(heights[i], bigOrigin.x + (i % n + 0.5f) * step, bigOrigin.y + (i / n + 0.5f) * step);
    }

    // ---------------------------------------------------------------------------------
    // Controls, summary and checks
    // ---------------------------------------------------------------------------------

    void RiverSliders()
    {
        riverFrom = Mathf.Round(Slider("River from", riverFrom, 100f, 10000f, "0",
            "The water a river needs to be drawn, in m³/s (the Ebro carries about 400, the Rhine 2,300, the Amazon 209,000). Low = many streams; high = only the large rivers. The ×16 and ×32 pictures ask for 4 and 8 times as much.") / 100f) * 100f;
        evaporation = R2(Slider("Evaporation", evaporation, 0f, 1f, "0.00",
            "The part of the rain that goes back to the air before it runs: rivers get rain − Evaporation × temperature, so hot and dry land feeds none (a river can still cross it, as the Nile). 0 = all the rain runs."));
    }

    void RiverControls()
    {
        if (!planet)
        {
            GUILayout.Label("Rivers need Planet: the water is followed over the whole planet, so that a river does not change when the map is dragged.");
            if (GUILayout.Button(new GUIContent("Turn Planet on", "Closes the world east–west (Ocean tab)."), GUILayout.Height(30f))) planet = true;
            return;
        }
        var layer = overlays.Find(o => o.layer == OvRivers);
        bool on = layer != null && layer.on;
        bool want = GUILayout.Toggle(on, new GUIContent(" Rivers over the map", "Adds the Rivers layer to the overlays (Map > Layers). The Rivers and River flow layers show them on their own."), GUILayout.Height(30f));
        if (want != on)
        {
            if (layer != null) layer.on = want;
            else
            {
                if (overlays.Count == MaxOverlays) overlays.RemoveAt(MaxOverlays - 1);
                overlays.Add(new Overlay { layer = OvRivers, opacity = 1f });
            }
        }
        RiverSliders();
        GUILayout.Label(RiverSummary());
    }

    string RiverSummary()
    {
        if (!RiversAvailable) return "rivers: need Planet and Biomes";
        if (rivers == null) return "rivers: not computed yet (show the Rivers layer)";
        int c = rivers.biggestCell;
        float bx = c < 0 ? 0f : WrapX((c % RiverW + 0.5f) / RiverPerView), by = c < 0 ? 0f : (c / RiverW + 0.5f) / RiverPerView - LatitudeSpan;
        return $"rivers on {RiverW}×{RiverH} cells of {RiverCellKm:0} km: {rivers.land} land cells, {100f * rivers.dryShare:0}% give no water, {rivers.mouths} mouths ≥ {riverFrom:0} m³/s, " +
               $"the largest {rivers.biggest:0} m³/s at x {R2(bx).ToString(Inv)}, y {R2(by).ToString(Inv)} ({LatitudeName(by)}); " +
               $"hollows filled: {100f * rivers.filledShare:0}% of the land, deepest {rivers.deepest:0.000}; water lost {rivers.imbalance:G2}; " +
               $"heights {riverHeightMs:0} ms, climate {riverClimateMs:0} ms, flow {rivers.ms:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(rivers.state)}), drawing {riverDrawMs:0.0} ms";
    }

    // Burst check, rivers: plain C# against Burst, Burst twice, the package's operators with
    // the same rain everywhere (runoff 1, edges not joined: the package's grid does not wrap),
    // and the same rivers after moving the view a quarter of its width.
    string RiverCheck()
    {
        if (!RiversAvailable) return "";
        EnsureRivers();
        int cells = RiverW * RiverH;
        int Differ(RiverNet p, RiverNet q)
        {
            int d = 0;
            for (int i = 0; i < cells; i++) if (p.flow[i] != q.flow[i] || p.filled[i] != q.filled[i] || p.dir[i] != q.dir[i]) d++;
            return d;
        }
        var runoff = Runoff();
        var a = ComputeRivers(runoff, true, false);
        var b = ComputeRivers(runoff, true, true);
        var b2 = ComputeRivers(runoff, true, true);

        var ones = new float[cells];
        for (int i = 0; i < cells; i++) ones[i] = 1f;
        var mine = ComputeRivers(ones, false, true);
        var package = new RiverNet { filled = new float[cells], flow = new float[cells], dir = new int[cells] };
        var domain = new GridDomain2D(RiverW, RiverH);
        var height = new ScalarField2D(domain, Allocator.Persistent);
        var accum = new ScalarField2D(domain, Allocator.Persistent);
        var land = new MaskGrid2D(domain, Allocator.Persistent);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            for (int i = 0; i < cells; i++)
            {
                height.Values[i] = riverHeight[i] - threshold;
                if (riverHeight[i] >= threshold) land.SetUnchecked(i % RiverW, i / RiverW, true);
            }
            HeightFieldHydrologyOps2D.FillDepressions(ref height, ref land, package.filled, RiverW, RiverH, RiverEpsilon);
            HeightFieldHydrologyOps2D.ComputeFlowDirectionsD8(package.filled, ref land, package.dir, RiverW, RiverH);
            HeightFieldHydrologyOps2D.AccumulateFlow(package.filled, ref land, package.dir, ref accum, RiverW, RiverH);
            accum.Values.CopyTo(package.flow);
        }
        finally { height.Dispose(); accum.Dispose(); land.Dispose(); }
        double packageMs = watch.Elapsed.TotalMilliseconds;

        // The same world pixels in a view moved a quarter (a whole number of pixels).
        int n = resolution, shift = n / 4, moved1 = 0, drawn = 0;
        var here = DrawRivers(null, n, n, offset.x, offset.y, 1f, riverFrom, true);
        var there = DrawRivers(null, n, n, offset.x + (float)shift / n, offset.y, 1f, riverFrom, true);
        for (int y = 0; y < n; y++)
            for (int x = shift; x < n; x++)
            {
                float h = here[y * n + x], t = there[y * n + x - shift];
                if (h > 0f || t > 0f) drawn++;
                if (Mathf.Abs(h - t) > 0.02f) moved1++;
            }
        nodeKey = null;
        return $"\nrivers: managed {a.ms:0.0} ms, Burst {b.ms:0.0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(b.state)}); cells that differ {Differ(a, b)} of {cells}; Burst run twice: {Differ(b, b2)} differ; " +
               $"against the package (rain 1 everywhere, {packageMs:0} ms): {Differ(mine, package)} differ; water lost {b.imbalance:G2}; " +
               $"view moved a quarter: {moved1} of {drawn} river pixels change";
    }
}

// H1a: fill, D8 and accumulation (see NoiseLab.Rivers). One thread: each step depends on the
// order of the one before. The package's HeightFieldHydrologyOps2D, with two changes that give
// the same result: a binary heap instead of a SortedSet (same order: height, then cell index),
// and no sort before adding up the water, because the heap already hands the cells out from the
// lowest to the highest and a cell only drains to a strictly lower one.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true)]
struct RiverFlowJob : IJob
{
    [ReadOnly] public NativeArray<float> height, runoff; // height above the sea
    [ReadOnly] public NativeArray<byte> land;
    public NativeArray<float> filled, flow;
    public NativeArray<int> dir, probe;
    public int w, h, landCount;
    public bool wrap;       // the east edge is joined to the west edge
    public float epsilon;

    // Directions as the package: clockwise from North (0, −1).
    public static int Dx(int d) => d >= 1 && d <= 3 ? 1 : d >= 5 ? -1 : 0;
    public static int Dy(int d) => d <= 1 || d == 7 ? -1 : d >= 3 && d <= 5 ? 1 : 0;

    // Cell in direction d of (x, y), or −1 off the grid.
    int Neighbour(int x, int y, int d)
    {
        x += Dx(d);
        y += Dy(d);
        if (wrap) { if (x < 0) x += w; else if (x >= w) x -= w; }
        return x < 0 || x >= w || y < 0 || y >= h ? -1 : y * w + x;
    }

    static bool Less(float ka, int a, float kb, int b) => ka < kb || (ka == kb && a < b);

    static void Push(NativeArray<float> keys, NativeArray<int> items, ref int count, float key, int item)
    {
        int i = count++;
        while (i > 0)
        {
            int p = (i - 1) >> 1;
            if (!Less(key, item, keys[p], items[p])) break;
            keys[i] = keys[p];
            items[i] = items[p];
            i = p;
        }
        keys[i] = key;
        items[i] = item;
    }

    static int Pop(NativeArray<float> keys, NativeArray<int> items, ref int count)
    {
        int top = items[0];
        count--;
        float key = keys[count];
        int item = items[count], i = 0;
        while (true)
        {
            int c = 2 * i + 1;
            if (c >= count) break;
            if (c + 1 < count && Less(keys[c + 1], items[c + 1], keys[c], items[c])) c++;
            if (!Less(keys[c], items[c], key, item)) break;
            keys[i] = keys[c];
            items[i] = items[c];
            i = c;
        }
        keys[i] = key;
        items[i] = item;
        return top;
    }

    public void Execute()
    {
        BurstProbe.Check(probe);
        int size = math.max(landCount, 1), count = 0, done = 0;
        var keys = new NativeArray<float>(size, Allocator.Temp);
        var items = new NativeArray<int>(size, Allocator.Temp);
        var order = new NativeArray<int>(size, Allocator.Temp);
        var visited = new NativeArray<byte>(w * h, Allocator.Temp);

        // The coast: land next to the sea or to the edge of the grid.
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                filled[i] = land[i] != 0 ? height[i] : 0f;
                if (land[i] == 0) continue;
                bool coastal = false;
                for (int d = 0; d < 8 && !coastal; d++)
                {
                    int k = Neighbour(x, y, d);
                    coastal = k < 0 || land[k] == 0;
                }
                if (!coastal) continue;
                visited[i] = 1;
                Push(keys, items, ref count, filled[i], i);
            }

        // Inward from the lowest cell reached: a neighbour not above it is a hollow, raised.
        while (count > 0)
        {
            int c = Pop(keys, items, ref count);
            order[done++] = c;
            float fh = filled[c];
            int x = c % w, y = c / w;
            for (int d = 0; d < 8; d++)
            {
                int k = Neighbour(x, y, d);
                if (k < 0 || land[k] == 0 || visited[k] != 0) continue;
                visited[k] = 1;
                if (filled[k] <= fh) filled[k] = fh + epsilon;
                Push(keys, items, ref count, filled[k], k);
            }
        }

        // Each cell drains down the steepest slope; the sea is height 0.
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                dir[i] = -1;
                flow[i] = land[i] != 0 ? runoff[i] : 0f;
                if (land[i] == 0) continue;
                float best = 0f;
                for (int d = 0; d < 8; d++)
                {
                    int k = Neighbour(x, y, d);
                    float nh = k < 0 || land[k] == 0 ? 0f : filled[k];
                    float slope = (filled[i] - nh) / ((d & 1) == 0 ? 1f : 1.41421356f);
                    if (slope > best) { best = slope; dir[i] = d; }
                }
            }

        // From the highest to the lowest, each cell hands its water down.
        for (int j = done - 1; j >= 0; j--)
        {
            int i = order[j], d = dir[i];
            if (d < 0) continue;
            int k = Neighbour(i % w, i / w, d);
            if (k >= 0 && land[k] != 0) flow[k] += flow[i];
        }
    }
}
