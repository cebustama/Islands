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
// - H1b: lakes. The hollows the first step fills are the places where water stops. Each one deep
//   enough is a lake with a water balance (RiverLakesJob): if what comes in is more than what its
//   surface evaporates, it fills to the brim and overflows (an open lake); if not, it shrinks
//   until both are equal and nothing leaves (a closed lake, salty, with a salt flat around it),
//   and the rivers of its basin never reach the sea (as Poopó, the Aral or Lake Chad).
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

    const float RiverFromDefault = 500f, EvaporationDefault = 0.5f, LakeDepthDefault = 0.03f;
    [SerializeField, Range(100f, 10000f)] float riverFrom = RiverFromDefault;     // m³/s from which a cell is drawn as a river
    [SerializeField, Range(0f, 1f)] float evaporation = EvaporationDefault;       // runoff = rain − evaporation · temperature
    [SerializeField, Range(0f, 0.1f)] float lakeDepth = LakeDepthDefault;         // H1b: hollows at least this deep (height units) are lakes
    const float LakeEvaporation = 2f; // open water gives back this many times what land does: at Evaporation 0.5 and temperature 1, 2,000 mm a year
    const float FrozenBelow = 0.25f;  // D-H1-3: under this temperature (the cold row of BiomeTable) less water runs, none at 0: it stays as ice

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
        public int atSea;             // land cells exactly at the sea level, set just over it (LandHeight)
        // H1b: the lakes. lake[cell] = its lake or −1; per lake, the heights above the sea of the
        // water and of the salt around it (RiverLakesJob.NoWater = none), and whether it has no way out.
        public int[] lake, basin;          // basin[cell] = the cell its water ends in (a mouth or a closed lake's bottom); −1 = sea
        public float[] water, salt;
        public bool[] closed;
        public int[] lakeSea;              // H2c: per lake, the inland sea under it, 0 = none
        public int[] waterCells, saltCells; // per lake: coarse cells under its water, and under its salt's height
        public int lakes, closedLakes, dryLakes;
        public double evaporated;
        public float lakeMs, inland;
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
            if (s >= Show.Rivers) return true;
            map |= s == Show.Map;
        }
        if (map) foreach (var o in overlays) if (o.layer == OvRivers && o.on && o.opacity > 0f) return true;
        return false;
    }

    // The planet's rivers, each step only when something it reads has changed.
    void EnsureRivers()
    {
        if (!RiversAvailable) return;
        EnsureBase();
        string heightKey = baseHeightKey, climateKey = baseClimateKey;
        if (!ErosionOn && !RiseOn)
        {
            riverHeight = baseHeight;
            riverTemp = baseTemp;
            riverRain = baseRain;
        }
        else
        {
            // H2a: the worn relief, and the climate over it. H2c-b: and with the sea where it is now.
            heightKey += ErosionKey() + RiseKey();
            climateKey = heightKey;
            if (riverClimateKey != climateKey)
            {
                riverHeight = WornHeights();
                riverTemp = riverRain = null; // not the arrays of the uneroded climate
                RiverClimate(riverHeight, ref riverTemp, ref riverRain);
            }
        }
        riverHeightKey = heightKey;
        riverClimateKey = climateKey;
        EnsureInland(heightKey, climateKey); // H2c
        string flowKey = $"{climateKey}|{F(evaporation)}|{F(lakeDepth)}" + (InlandOn ? "|is1" : "");
        if (rivers == null || riverFlowKey != flowKey)
        {
            rivers = ComputeRivers(RiverRunoff(), LakeLoss(), true, useBurst);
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

    // The sea's temperature over its latitude's (°C) on the planet grid, with the margin of RiverClimate at each end. Currents on.
    float[] RiverSeaAnomaly()
    {
        const int w = RiverW + 2 * RiverMargin;
        var region = GetOceanRegion(0);
        var sea = new float[w * RiverH];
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
        return sea;
    }

    // Temperature and moisture of every coarse cell, with the big picture's climate (always the
    // sweep wind). The grid carries RiverMargin cells of the other side of the planet at each
    // end, so the wind and the coast do not notice the seam.
    void RiverClimate(float[] heights, ref float[] temps, ref float[] rains)
    {
        const int w = RiverW + 2 * RiverMargin;
        var ext = new float[w * RiverH];
        for (int y = 0; y < RiverH; y++)
            for (int x = 0; x < w; x++)
                ext[y * w + x] = heights[y * RiverW + (x - RiverMargin + RiverW) % RiverW];

        float[] sea = ocean ? RiverSeaAnomaly() : null;
        temps = Ensure(temps, RiverW * RiverH);
        rains = Ensure(rains, RiverW * RiverH);
        SweepClimate(ext, sea, RiverW, RiverH, RiverMargin, 0f, -LatitudeSpan, PlanetPeriod, 0f, temps, rains);
    }

    // What each cell adds to the rivers. D-H1-3: under FrozenBelow only a share of the water runs, the rest stays as ice.
    float[] Runoff(float[] heights, float[] temps, float[] rains) => RunRunoff(heights, temps, rains, null, false);

    // H2c: the same over the relief shown, where the bed of an inland sea is ground.
    float[] RiverRunoff() => RunRunoff(riverHeight, riverTemp, lakeRain, seaBody, false);

    // H1b: what a cell under a lake takes from it: evaporation − rain (negative = it adds water).
    float[] LakeLoss() => RunRunoff(riverHeight, riverTemp, lakeRain, null, true);

    float[] RunRunoff(float[] heights, float[] temps, float[] rains, int[] body, bool lakes)
    {
        using NativeArray<float> h = In(heights), t = In(temps), r = In(rains), result = Out<float>(RiverW * RiverH);
        using var b = In(body ?? System.Array.Empty<int>());
        Rows(new RunoffJob
        {
            heights = h, temps = t, rains = r, body = b, result = result, w = RiverW, threshold = threshold, evaporation = evaporation,
            frozenBelow = FrozenBelow, lakeEvaporation = LakeEvaporation, lakes = lakes
        }, RiverH, useBurst);
        return result.ToArray();
    }

    // The height of a land cell over the sea. One exactly at the sea level (riverHeight == threshold: it is land, as
    // SeaCell asks for less) would have no neighbour lower than itself on the coast: no direction, and its water would be
    // counted twice as reaching the sea. It goes just over it, as the fill raises a hollow. Seen on the S22 with Deltas
    // (2026-12-15): the phone rounds a coast cell onto the level; on the PC none is.
    float LandHeight(int i, ref int atSea)
    {
        float d = riverHeight[i] - threshold;
        if (d != 0f) return d;
        atSea++;
        return RiverEpsilon;
    }

    // Fill, D8 and accumulation over the planet grid. runoff: what each cell adds (0–1). The
    // heights go in minus the sea level: the package's D8 reads every sea cell as height 0.
    // lakeLoss: LakeLoss(), or null for no lakes (every hollow overflows, as in the package).
    RiverNet ComputeRivers(float[] runoff, float[] lakeLoss, bool wrap, bool burst)
    {
        int cells = RiverW * RiverH;
        var net = new RiverNet { filled = new float[cells], flow = new float[cells], dir = new int[cells] };
        var height = new NativeArray<float>(cells, Allocator.TempJob);
        var land = new NativeArray<byte>(cells, Allocator.TempJob);
        for (int i = 0; i < cells; i++)
        {
            if (SeaCell(i)) continue;
            land[i] = 1;
            height[i] = LandHeight(i, ref net.atSea);
            net.land++;
        }
        var rain = new NativeArray<float>(runoff, Allocator.TempJob);
        var filled = new NativeArray<float>(cells, Allocator.TempJob);
        var flow = new NativeArray<float>(cells, Allocator.TempJob);
        var dir = new NativeArray<int>(cells, Allocator.TempJob);
        var order = new NativeArray<int>(Mathf.Max(net.land, 1), Allocator.TempJob);
        var probe = new NativeArray<int>(1, Allocator.TempJob);
        double fallen, arrived;
        int dry, raised;
        try
        {
            var job = new RiverFlowJob
            {
                height = height, land = land, runoff = rain, filled = filled, flow = flow, dir = dir, order = order, probe = probe,
                w = RiverW, h = RiverH, landCount = net.land, wrap = wrap, epsilon = RiverEpsilon,
                wander = wrap ? RiverWander : 0f, salt = (uint)seed // H2a (the check against the package has no wrap and no wander)
            };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            if (burst) job.Schedule().Complete(); else job.Execute();
            net.ms = (float)watch.Elapsed.TotalMilliseconds;
            net.state = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                      : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            if (lakeLoss != null) Lakes(net, height, land, rain, filled, order, flow, dir, lakeLoss, wrap, burst);
            filled.CopyTo(net.filled);
            flow.CopyTo(net.flow);
            dir.CopyTo(net.dir);
            using var sums = new NativeArray<double>(2, Allocator.TempJob);
            using var tops = new NativeArray<float>(2, Allocator.TempJob);
            using var counts = new NativeArray<int>(4, Allocator.TempJob);
            Once(new RiverStatsJob
            {
                height = height, filled = filled, flow = flow, runoff = rain, land = land, dir = dir, sums = sums, tops = tops, counts = counts,
                w = RiverW, h = RiverH, wrap = wrap, cellFlow = CellFlow, riverFrom = riverFrom
            }, burst);
            (fallen, arrived) = (sums[0], sums[1]);
            (net.deepest, net.biggest) = (tops[0], tops[1]);
            (dry, raised, net.mouths, net.biggestCell) = (counts[0], counts[1], counts[2], counts[3]);
            if (lakeLoss != null)
            {
                using var basin = Out<int>(cells);
                Once(new BasinsJob { dir = dir, basin = basin, counts = counts, w = RiverW, h = RiverH, wrap = wrap }, burst);
                net.basin = basin.ToArray();
                net.inland = net.land > 0 ? (float)counts[0] / net.land : 0f;
            }
        }
        finally
        {
            height.Dispose(); land.Dispose(); rain.Dispose(); filled.Dispose();
            flow.Dispose(); dir.Dispose(); order.Dispose(); probe.Dispose();
        }

        net.dryShare = net.land > 0 ? (float)dry / net.land : 0f;
        net.filledShare = net.land > 0 ? (float)raised / net.land : 0f;
        net.imbalance = fallen > 0.0 ? (float)(System.Math.Abs(arrived + net.evaporated - fallen) / fallen) : 0f;
        net.biggest *= CellFlow;
        if (fallen > 0.0) net.evaporated /= fallen; // from here on, a share
        return net;
    }

    // H1b: the second job, over the result of the first.
    void Lakes(RiverNet net, NativeArray<float> height, NativeArray<byte> land, NativeArray<float> rain, NativeArray<float> filled,
               NativeArray<int> order, NativeArray<float> flow, NativeArray<int> dir, float[] lakeLoss, bool wrap, bool burst)
    {
        var loss = new NativeArray<float>(lakeLoss, Allocator.TempJob);
        var lake = new NativeArray<int>(height.Length, Allocator.TempJob);
        var water = new NativeArray<float>(order.Length, Allocator.TempJob);
        var salt = new NativeArray<float>(order.Length, Allocator.TempJob);
        var closed = new NativeArray<byte>(order.Length, Allocator.TempJob);
        var lakeCount = new NativeArray<int>(1, Allocator.TempJob);
        var evaporated = new NativeArray<double>(1, Allocator.TempJob);
        var probe = new NativeArray<int>(1, Allocator.TempJob);
        try
        {
            var job = new RiverLakesJob
            {
                height = height, land = land, runoff = rain, loss = loss, filled = filled, order = order, flow = flow, dir = dir,
                lake = lake, water = water, salt = salt, closed = closed, lakeCount = lakeCount, evaporated = evaporated, probe = probe,
                w = RiverW, h = RiverH, landCount = net.land, wrap = wrap, minDepth = Mathf.Max(lakeDepth, 1e-3f)
            };
            var watch = System.Diagnostics.Stopwatch.StartNew();
            if (burst) job.Schedule().Complete(); else job.Execute();
            net.lakeMs = (float)watch.Elapsed.TotalMilliseconds;
            if (burst && probe[0] != 0) net.state = GridNoiseJob<Simplex2D<Simplex>>.Managed;
            net.lakes = lakeCount[0];
            net.lake = lake.ToArray();
            net.water = new float[net.lakes];
            net.salt = new float[net.lakes];
            net.closed = new bool[net.lakes];
            for (int k = 0; k < net.lakes; k++)
            {
                net.water[k] = water[k];
                net.salt[k] = salt[k];
                net.closed[k] = closed[k] != 0;
                if (net.closed[k]) net.closedLakes++;
                if (water[k] <= RiverLakesJob.NoWater) net.dryLakes++;
            }
            net.waterCells = new int[net.lakes];
            net.saltCells = new int[net.lakes];
            net.lakeSea = new int[net.lakes];
            for (int i = 0; i < net.lake.Length; i++)
            {
                int id = net.lake[i];
                if (id < 0) continue;
                if (seaBody != null && seaBody[i] > 0) net.lakeSea[id] = seaBody[i];
                if (height[i] < net.water[id]) net.waterCells[id]++;
                if (height[i] < net.salt[id]) net.saltCells[id]++;
            }
            net.evaporated = evaporated[0];
        }
        finally
        {
            loss.Dispose(); lake.Dispose(); water.Dispose(); salt.Dispose(); closed.Dispose();
            lakeCount.Dispose(); evaporated.Dispose(); probe.Dispose();
        }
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
        int n = sampleN;
        if (riverWater == null || riverWater.Length != n * n) riverWater = new byte[n * n];
        ReadLakes(riverWater, null, values, viewBed ?? values, n, offset.x, offset.y, 0.5f, 1f / n);
        riverCover = DrawRivers(riverCover, sampleN, sampleN, offset.x, offset.y, 1f, riverFrom, true);
        riverDrawMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // H1b: what lies at a point of the map besides land: a lake, a closed lake or its salt.
    const byte NoLake = 0, OpenLake = 1, ClosedLake = 2, Salt = 3;
    byte[] riverWater; // view cells

    // The coarse grid gives the level of the water; the shore is drawn by the fine height at the
    // point. A lake reaches the points between one of its cells and the next ones (the four
    // cell centres around the point), so the shore is where the ground rises over the water and
    // not the side of a coarse cell.
    // above: the ground against the sea level, under 0 in an inland sea (H2c). lake: which one, −1 = none.
    byte LakeIn(float above, float x, float y, out int lake)
    {
        lake = -1;
        if (rivers.lakes == 0) return NoLake;
        float gx = (x - PlanetPeriod * Mathf.Floor(x / PlanetPeriod)) * RiverPerView - 0.5f;
        float gy = (y + LatitudeSpan) * RiverPerView - 0.5f;
        int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
        byte found = NoLake;
        for (int k = 0; k < 4; k++)
        {
            int cy = y0 + (k >> 1);
            if (cy < 0 || cy >= RiverH) continue;
            int id = rivers.lake[cy * RiverW + (x0 + (k & 1) + RiverW) % RiverW];
            if (id < 0) continue;
            if (above < rivers.water[id]) { lake = id; return rivers.closed[id] ? ClosedLake : OpenLake; }
            if (above < rivers.salt[id]) { lake = id; found = Salt; }
        }
        return found;
    }

    // The far pictures (×16, ×32), as an atlas does: only the lakes of at least minCells coarse
    // cells, with the shape they have on the coarse grid. The fine height read once every 40 or
    // 80 km would turn them into scattered dots.
    byte FarLakeAt(float height, float x, float y, int minCells)
    {
        if (height < threshold || rivers.lakes == 0) return NoLake;
        float half = 0.5f / RiverPerView;
        byte found = NoLake;
        for (int k = 0; k < 4; k++)
        {
            int c = RiverCell(x + ((k & 1) == 0 ? -half : half) * 0.99f, y + (k < 2 ? -half : half) * 0.99f);
            int id = rivers.lake[c];
            if (id < 0) continue;
            float above = riverHeight[c] - threshold;
            if (above < rivers.water[id] && rivers.waterCells[id] >= minCells) return rivers.closed[id] ? ClosedLake : OpenLake;
            if (above < rivers.salt[id] && rivers.saltCells[id] >= minCells) found = Salt;
        }
        return found;
    }

    // Lakes and rivers over a land colour.
    static Color32 WithWater(Color32 land, byte lake, float river)
    {
        if (lake == OpenLake) return LakeBlue;
        if (lake == ClosedLake) return SaltLake;
        if (lake == Salt) land = SaltFlat;
        return Color32.Lerp(land, RiverBlue, river);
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
        bool arms = span < 1f && ChannelsOn; // H4b
        if (arms) EnsureChannels(x0, y0, span, spanY);
        bool wander = span < 1f && MeandersOn; // H3
        if (wander) DrawMeanders(cover, n, rows, x0, y0, span, from);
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
                    if (arms && UnderChannels(a) || (wander || coverLeavesBeds) && inReach[a]) continue; // PL-14: nor those the cells make themselves
                    int bi = i + RiverFlowJob.Dx(d), bj = j + RiverFlowJob.Dy(d);
                    if (bi < 0 || bj < 0 || bi >= cw || bj >= ch) continue;
                    int kb = bj * cw + bi;
                    // Inside an open lake there is no river to draw (it would show on its islands).
                    // The far pictures leave small lakes out, so there the line goes on.
                    int id = rivers.lake[a];
                    if (low && id >= 0 && !rivers.closed[id] && rivers.lake[Cell(cx0 + bi, cy0 + bj)] == id) continue;
                    if (pass == 0) { fed[kb] = true; continue; }

                    int ka = j * cw + i;
                    var pa = new Vector2((nodeX[ka] - x0) * pixels, (nodeY[ka] - y0) * pixels);
                    var pb = new Vector2((nodeX[kb] - x0) * pixels, (nodeY[kb] - y0) * pixels);
                    float q = rivers.flow[a] / minFlow;
                    float width = Mathf.Max(1f, 0.25f * Mathf.Sqrt(q) * (span <= 1f ? n / 256f : 1f));
                    if (span < 1f) width = Mathf.Max(width, RiverMetres(rivers.flow[a] * CellFlow) * pixels / (KmPerView * 1000f)); // HZa: its own width, where it can be seen
                    float alpha = RiverAlpha(q);
                    var mid = 0.5f * (pa + pb);
                    if (!fed[ka]) Curve(cover, n, rows, pa, 0.5f * (pa + mid), mid, width, alpha);
                    if (arms && UnderChannels(Cell(cx0 + bi, cy0 + bj))) continue; // from halfway on, the arms of the delta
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

    static float RiverAlpha(float q) => Mathf.Lerp(0.7f, 1f, Mathf.InverseLerp(1f, 6f, q));

    // Width in a near picture of a river with this much water, as DrawRivers.
    static float RiverPixels(float water, float from, int n, float span) =>
        Mathf.Max(1f, 0.25f * Mathf.Sqrt(water / from) * (n / 256f), RiverMetres(water) * n / span / (KmPerView * 1000f));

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
        if (low) ErodeHeights(fine, w, cx0 * cell + 0.5f * sub, cy0 * cell - LatitudeSpan + 0.5f * sub, sub);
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
    // Each stamp visits only what it can change (2026-12-17): on each row, the pixels inside the brush, and not those the stamp
    // before left full, which are all within the brush less the step and half a pixel. The same bits as visiting the whole square.
    static void Curve(float[] cover, int n, int rows, Vector2 a, Vector2 b, Vector2 c, float width, float alpha)
    {
        int steps = Mathf.Max(1, Mathf.CeilToInt(2f * ((b - a).magnitude + (c - b).magnitude)));
        float radius = 0.5f * width, reach = radius + 0.5f;
        Vector2 before = default;
        for (int s = 0; s <= steps; s++)
        {
            float t = (float)s / steps, r = 1f - t;
            Vector2 p = r * r * a + 2f * r * t * b + t * t * c;
            int px0 = Mathf.Max(0, Mathf.FloorToInt(p.x - radius - 1f)), px1 = Mathf.Min(n - 1, Mathf.CeilToInt(p.x + radius));
            int py0 = Mathf.Max(0, Mathf.FloorToInt(p.y - radius - 1f)), py1 = Mathf.Min(rows - 1, Mathf.CeilToInt(p.y + radius));
            float inner = s > 0 ? radius - 0.51f - (p - before).magnitude : 0f;
            before = p;
            for (int y = py0; y <= py1; y++)
            {
                float dy = y + 0.5f - p.y, away = dy < 0f ? -dy : dy;
                if (away >= reach + 0.01f) continue;
                float half = Mathf.Sqrt(Mathf.Max(0f, reach * reach - dy * dy)) + 1f;
                int first = Mathf.Max(px0, Mathf.FloorToInt(p.x - half - 0.5f)), last = Mathf.Min(px1, Mathf.CeilToInt(p.x + half - 0.5f));
                int skipFrom = last + 1, skipTo = last;
                if (inner > 0f)
                {
                    float chord2 = inner * inner - dy * dy;
                    if (chord2 > 0f)
                    {
                        float chord = Mathf.Sqrt(chord2);
                        int s0 = Mathf.CeilToInt(p.x - chord - 0.49f), s1 = Mathf.FloorToInt(p.x + chord - 0.51f);
                        if (s1 >= s0) { skipFrom = s0; skipTo = s1; }
                    }
                }
                for (int x = first; x <= last; x++)
                {
                    if (x == skipFrom || (x == first && x > skipFrom && x <= skipTo))
                    {
                        x = skipTo;
                        continue;
                    }
                    float dx = x + 0.5f - p.x;
                    float k = alpha * Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy));
                    if (k > cover[y * n + x]) cover[y * n + x] = k;
                }
            }
        }
    }

    static readonly Color32 RiverBlue = Hex("2F86D8"), PlainSea = Hex("C9DCE6"), PlainLow = Hex("F0EBDC"), PlainHigh = Hex("A8977A");
    static readonly Color32 LakeBlue = Hex("2F86D8"), SaltLake = Hex("35B5A6"), SaltFlat = Hex("F7F1F4");
    static readonly Color32 FlowLow = Hex("EFE6CF"), FlowMid = Hex("4FA3B8"), FlowHigh = Hex("14285A");

    // Layer Rivers: the rivers alone over plain land (darker = higher).
    Color32 RiverColour(int i) => values[i] < threshold ? PlainSea
        : WithWater(Color32.Lerp(PlainLow, PlainHigh, (values[i] - threshold) / 0.8f), riverWater[i], riverCover[i]);

    // Layer River flow: the water through each coarse cell, as it was computed (log scale, 1 m³/s to
    // 100 000). Land the coarse grid takes for sea is grey.
    Color32 FlowMapColour(float height, float x, float y)
    {
        if (height < threshold) return PlainSea;
        int c = RiverCell(x, y);
        if (rivers.dir[c] == -1) return LandTint;
        return Ramp3(FlowLow, FlowMid, FlowHigh, Mathf.Clamp01(Mathf.Log10(Mathf.Max(1f, rivers.flow[c] * CellFlow)) / 5f));
    }

    static int RiverCell(float x, float y)
    {
        int cx = Mathf.FloorToInt((x - PlanetPeriod * Mathf.Floor(x / PlanetPeriod)) * RiverPerView) % RiverW;
        int cy = Mathf.Clamp(Mathf.FloorToInt((y + LatitudeSpan) * RiverPerView), 0, RiverH - 1);
        return cy * RiverW + cx;
    }

    // H1b, layer Basins: the land that drains to the same place in one colour. Greens and blues
    // reach the sea; oranges and pinks end in a closed lake. step: the size of a pixel, for the
    // dark line between two basins.
    static readonly Color32[] SeaBasins = { Hex("9CC5A1"), Hex("7FB0C9"), Hex("C3D8A0"), Hex("6FA58C"), Hex("A9C9DB"), Hex("8FA9D0"), Hex("5E93A8"), Hex("B7D3C2") };
    static readonly Color32[] InlandBasins = { Hex("E8A15C"), Hex("D97B6C"), Hex("F0C27B"), Hex("C98BA8"), Hex("E3B7A0") };

    Color32 BasinColour(float height, float x, float y, float step)
    {
        if (height < threshold) return PlainSea;
        int b = rivers.basin[RiverCell(x, y)];
        if (b < 0) return LandTint;
        uint hash = PlateHash(b, 17);
        Color32 c = rivers.dir[b] == RiverLakesJob.Sink ? InlandBasins[hash % (uint)InlandBasins.Length] : SeaBasins[hash % (uint)SeaBasins.Length];
        int right = rivers.basin[RiverCell(x + step, y)], up = rivers.basin[RiverCell(x, y + step)];
        bool border = (right >= 0 && right != b) || (up >= 0 && up != b);
        return border ? Color32.Lerp(c, Wall, 0.45f) : c;
    }

    // The big pictures: rivers over the biomes (Rivers) or the flow itself (River flow). Far away only
    // the larger ones are drawn: from ×4 on, twice the width, twice the water needed.
    float[] RiverCover(int n, int rows)
    {
        EnsureRivers();
        var cover = DrawRivers(null, n, rows, bigOrigin.x, bigOrigin.y, bigScale, BigRiverFrom(), bigScale < WorldScale);
        if (bigScale < 1f && ChannelsOn) DrawChannels(cover, n, rows, bigOrigin.x, bigOrigin.y, bigScale, BigRiverFrom()); // H4b
        if (bigScale < 1f && FineOn) FineStreams(cover, n, rows); // HZb
        return cover;
    }

    // cover: the one of RiverCover, when it has been drawn already (HZc).
    void BigRivers(Color32[] pixels, int n, int rows, float[] heights, float[] cover = null, float[] mud = null)
    {
        if (cover == null) // else cover and mud are those of RiverCover and WidenMouths, made already (HZc)
        {
            cover = RiverCover(n, rows);
            mud = bigScale < 1f ? WidenMouths(cover, n, rows, BigRiverFrom()) : null; // H5d
        }
        byte[] lakes = null;
        if (bigScale < WorldScale)
        {
            lakes = new byte[pixels.Length];
            ReadLakes(lakes, null, heights, bigBed ?? heights, n, bigOrigin.x, bigOrigin.y, 0.5f, bigScale / n);
        }
        for (int i = 0; i < pixels.Length; i++)
        {
            if (heights[i] < threshold) continue;
            byte lake = lakes != null ? lakes[i] : FarLakeAt(heights[i], bigOrigin.x + (i % n + 0.5f) * bigScale / n, bigOrigin.y + (i / n + 0.5f) * bigScale / n, (int)bigScale / 2);
            pixels[i] = WithWater(pixels[i], lake, cover[i]);
            if (mud != null && mud[i] > 0f && lake != OpenLake && lake != ClosedLake) pixels[i] = Color32.Lerp(pixels[i], Muddy, mud[i] * cover[i]);
        }
    }

    void BigBasins(Color32[] pixels, int n, int rows, float[] heights, float step)
    {
        EnsureRivers();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = BasinColour(heights[i], bigOrigin.x + (i % n + 0.5f) * step, bigOrigin.y + (i / n + 0.5f) * step, step);
        BigRivers(pixels, n, rows, heights);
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
            "The part of the rain that goes back to the air before it runs: rivers get rain − Evaporation × temperature, so hot and dry land feeds none (a river can still cross it, as the Nile). 0 = all the rain runs. Lakes lose twice as much from their surface, so it also decides which ones dry out. Frozen land (temperature under 0.25) gives less water, and none at 0."));
        InlandToggle(); // H2c
        lakeDepth = Mathf.Round(Slider("Lake depth", lakeDepth, 0f, 0.1f, "0.000",
            "How deep a hollow must be to hold a lake, in height units. Shallower ones count as filled with sediment and the rivers cross them. Low = many small lakes and more land without a way to the sea.") * 1000f) / 1000f;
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
        bool want = GUILayout.Toggle(on, new GUIContent(" Rivers and lakes over the map", "Adds the Rivers layer to the overlays (Map > Layers): rivers and lakes blue, closed lakes turquoise, their salt white. The Rivers, River flow and Basins layers show them on their own."), GUILayout.Height(30f));
        if (want != on)
        {
            if (layer != null) layer.on = want;
            else
            {
                if (overlays.Count == MaxOverlays) overlays.RemoveAt(MaxOverlays - 1);
                overlays.Add(new Overlay { layer = OvRivers, opacity = 1f });
            }
        }
        if (erosionAge == 0f) GUILayout.Label("The rivers have not worn the land yet: Age is 0 (Map > Time).");
        ErosionSliders(); // H2a
        FertileSlider(); // H2m
        RiverSliders();
        if (FertileOn) GUILayout.Label(SoilSummary());
        GUILayout.Label(ErosionSummary());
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
               $"lakes {rivers.lakes} (hollows ≥ {F(lakeDepth)} deep): {rivers.lakes - rivers.closedLakes} open, {rivers.closedLakes} closed ({rivers.dryLakes} of them without water); {100f * rivers.inland:0}% of the land never reaches the sea, {100.0 * rivers.evaporated:0}% of the water evaporates in lakes; " +
               $"hollows: {100f * rivers.filledShare:0}% of the land, deepest {rivers.deepest:0.000}; water lost {rivers.imbalance:G2}; " +
               $"heights {riverHeightMs:0} ms, climate {riverClimateMs:0} ms, flow {rivers.ms:0} ms, lakes {rivers.lakeMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(rivers.state)}), drawing {riverDrawMs:0.0} ms";
    }

    // Burst check, rivers: plain C# against Burst, Burst twice, the package's operators with
    // the same rain everywhere (runoff 1, edges not joined: the package's grid does not wrap),
    // and the same rivers after moving the view a quarter of its width.
    // Land cells that drain nowhere (not the bottom of a closed lake): their water is lost or counted twice. 0 is right.
    string NoWayOut(RiverNet net)
    {
        int count = 0, first = -1;
        for (int i = 0; i < net.dir.Length; i++)
        {
            if (SeaCell(i) || net.dir[i] != -1) continue;
            if (count++ == 0) first = i;
        }
        if (count == 0) return "0";
        float x = (first % RiverW + 0.5f) / RiverPerView, y = (first / RiverW + 0.5f) / RiverPerView - LatitudeSpan;
        return $"{count}, the first at x {x.ToString("0.00", Inv)}, y {y.ToString("0.00", Inv)}, {(riverHeight[first] - threshold).ToString("G3", Inv)} over the sea, flow {net.flow[first] * CellFlow:0} m³/s";
    }

    string RiverCheck()
    {
        if (!RiversAvailable) return "";
        EnsureRivers();
        int cells = RiverW * RiverH;
        int Differ(RiverNet p, RiverNet q)
        {
            int d = 0;
            for (int i = 0; i < cells; i++)
                if (p.flow[i] != q.flow[i] || p.filled[i] != q.filled[i] || p.dir[i] != q.dir[i] || (p.lake != null && q.lake != null && p.lake[i] != q.lake[i])) d++;
            if (p.lake != null && q.lake != null)
                for (int k = 0; k < Mathf.Min(p.lakes, q.lakes); k++) if (p.water[k] != q.water[k] || p.salt[k] != q.salt[k]) d++;
            return d;
        }
        float[] runoff = RiverRunoff(), loss = LakeLoss();
        var a = ComputeRivers(runoff, loss, true, false);
        var b = ComputeRivers(runoff, loss, true, true);
        var b2 = ComputeRivers(runoff, loss, true, true);

        var ones = new float[cells];
        for (int i = 0; i < cells; i++) ones[i] = 1f;
        var mine = ComputeRivers(ones, null, false, true);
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
                int atSea = 0;
                height.Values[i] = SeaCell(i) ? riverHeight[i] - threshold : LandHeight(i, ref atSea);
                if (!SeaCell(i)) land.SetUnchecked(i % RiverW, i / RiverW, true);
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
        return $"\nrivers: managed {a.ms:0.0} ms + lakes {a.lakeMs:0.0}, Burst {b.ms:0.0} ms + lakes {b.lakeMs:0.0} ({GridNoiseJob<Simplex2D<Simplex>>.StateName(b.state)}); cells that differ {Differ(a, b)} of {cells}; Burst run twice: {Differ(b, b2)} differ; " +
               $"against the package (rain 1 everywhere, no lakes, {packageMs:0} ms): {Differ(mine, package)} differ; water lost {b.imbalance:G2}; " +
               $"land at the sea level, set just over it: {b.atSea}; land without a way out: {NoWayOut(b)}; " +
               $"view moved a quarter: {moved1} of {drawn} river pixels change";
    }
}

// H1a: fill, D8 and accumulation (see NoiseLab.Rivers). One thread: each step depends on the
// order of the one before. The package's HeightFieldHydrologyOps2D, with two changes that give
// the same result: a binary heap instead of a SortedSet (same order: height, then cell index),
// and no sort before adding up the water, because the heap already hands the cells out from the
// lowest to the highest and a cell only drains to a strictly lower one.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RiverFlowJob : IJob
{
    [ReadOnly] public NativeArray<float> height, runoff; // height above the sea
    [ReadOnly] public NativeArray<byte> land;
    public NativeArray<float> filled, flow;
    public NativeArray<int> dir, probe;
    public NativeArray<int> order; // the land cells from the lowest to the highest (filled height, then index)
    public int w, h, landCount;
    public bool wrap;       // the east edge is joined to the west edge
    public float epsilon;
    public float wander;    // H2a: 0 = the steepest neighbour; up to 1 = each slope counts for a random part of itself
    public uint salt;

    // A fixed random number in [0, 1) for direction d of cell i.
    static float Chance(int i, int d, uint salt)
    {
        uint n = (uint)(i * 8 + d) * 0x9E3779B1u ^ salt * 0x85EBCA77u;
        n ^= n >> 15;
        n *= 0x2C1B3C6Du;
        n ^= n >> 12;
        n *= 0x297A2D39u;
        n ^= n >> 15;
        return (n >> 8) * (1f / 16777216f);
    }

    // Directions as the package: clockwise from North (0, −1).
    public static int Dx(int d) => d >= 1 && d <= 3 ? 1 : d >= 5 ? -1 : 0;
    public static int Dy(int d) => d <= 1 || d == 7 ? -1 : d >= 3 && d <= 5 ? 1 : 0;

    // Cell in direction d of (x, y), or −1 off the grid.
    int Neighbour(int x, int y, int d) => Neighbour(x, y, d, w, h, wrap);

    public static int Neighbour(int x, int y, int d, int w, int h, bool wrap)
    {
        x += Dx(d);
        y += Dy(d);
        if (wrap) { if (x < 0) x += w; else if (x >= w) x -= w; }
        return x < 0 || x >= w || y < 0 || y >= h ? -1 : y * w + x;
    }

    static bool Less(float ka, int a, float kb, int b) => ka < kb || (ka == kb && a < b);

    public static void Push(NativeArray<float> keys, NativeArray<int> items, ref int count, float key, int item)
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

    public static int Pop(NativeArray<float> keys, NativeArray<int> items, ref int count)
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
                    if (wander > 0f) // in double: the same bits with and without Burst
                        slope = (float)(((double)filled[i] - nh) / ((d & 1) == 0 ? 1.0 : 1.4142135623730951) * (1.0 - (double)wander * Chance(i, d, salt))); // still only lower neighbours, so the order holds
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

// H1b: lakes (see NoiseLab.Rivers). Reads the filled heights and the order of RiverFlowJob and adds
// the water up again, now with the lakes in the way. One thread.
// - A lake is a hollow: a connected piece of raised cells at least minDepth deep. Two raised cells
//   side by side always have the same brim, so each piece has one level and one way out: its
//   lowest cell in `order` (the first one the fill reached).
// - The cells are visited from the highest to the lowest. By the time a lake's way out comes up,
//   everything that flows into the lake has arrived, so its balance can be settled there:
//     full: inflow − Σ loss ≥ 0 → it overflows: the rest leaves through the way out;
//     else closed: the lowest cells go under water one by one until what they take is all that
//     comes in. Nothing leaves. Its cells are turned to drain to its bottom (a Sink).
// - Salt: where the water of a closed lake would reach with SaltYears times the inflow (an
//   assumption: the mark of wetter times).
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RiverLakesJob : IJob
{
    public const int Sink = -2;        // dir of the bottom of a closed lake
    public const float NoWater = -100f; // a level under any ground (H2c: the bed of an inland sea is under 0)
    const float SaltYears = 3f;

    [ReadOnly] public NativeArray<float> height, runoff, loss, filled;
    [ReadOnly] public NativeArray<byte> land;
    [ReadOnly] public NativeArray<int> order;
    public NativeArray<float> flow, water, salt; // water, salt: per lake, height above the sea (NoWater = none)
    public NativeArray<int> dir, lake, lakeCount, probe;
    public NativeArray<byte> closed;
    public NativeArray<double> evaporated;
    public int w, h, landCount;
    public bool wrap;
    public float minDepth;

    int Neighbour(int i, int d) => RiverFlowJob.Neighbour(i % w, i / w, d, w, h, wrap);

    public void Execute()
    {
        BurstProbe.Check(probe);
        const int None = -1, Shallow = -2, Unknown = -3, Reached = -4;
        int size = math.max(landCount, 1), lakes = 0, tail = 0;
        var members = new NativeArray<int>(size, Allocator.Temp);   // the cells of each lake, one lake after another
        var start = new NativeArray<int>(size + 1, Allocator.Temp); // where each lake begins in members
        var seen = new NativeArray<int>(size, Allocator.Temp);      // cells of the lake visited so far
        var keys = new NativeArray<float>(size, Allocator.Temp);
        var items = new NativeArray<int>(size, Allocator.Temp);
        var inner = new NativeArray<int>(size, Allocator.Temp);

        for (int i = 0; i < lake.Length; i++)
        {
            lake[i] = land[i] != 0 && filled[i] > height[i] ? Unknown : None;
            flow[i] = 0f;
        }

        // The hollows, from the lowest way out to the highest.
        for (int j = 0; j < landCount; j++)
        {
            int first = order[j];
            if (lake[first] != Unknown) continue;
            int head = tail, begin = tail;
            float deepest = 0f, lowest = 0f;
            lake[first] = lakes;
            members[tail++] = first;
            while (head < tail)
            {
                int c = members[head++];
                deepest = math.max(deepest, filled[first] - height[c]);
                lowest = math.min(lowest, height[c]);
                for (int d = 0; d < 8; d++)
                {
                    int k = Neighbour(c, d);
                    if (k < 0 || lake[k] != Unknown) continue;
                    lake[k] = lakes;
                    members[tail++] = k;
                }
            }
            if (deepest < minDepth && lowest >= 0f) // ground under the sea level is always a lake (H2c)
            {
                for (int m = begin; m < tail; m++) lake[members[m]] = Shallow;
                tail = begin;
                continue;
            }
            start[lakes++] = begin;
            start[lakes] = tail;
        }

        double lost = 0.0;
        for (int j = landCount - 1; j >= 0; j--)
        {
            int i = order[j], id = lake[i];
            if (id < 0)
            {
                flow[i] += runoff[i];
                PassOn(i, flow[i]);
                continue;
            }
            int from = start[id], count = start[id + 1] - from;
            members[from + seen[id]] = i; // the same cells, now from the highest to the lowest
            seen[id] = seen[id] + 1;
            if (seen[id] < count) continue;

            // i is the way out: everything has arrived.
            double supply = 0.0, rest = 0.0;
            for (int m = from; m < from + count; m++)
            {
                int c = members[m];
                supply += (double)flow[c] + runoff[c];
                rest += (double)flow[c] - loss[c];
            }
            if (rest >= 0.0)
            {
                water[id] = filled[i];
                salt[id] = NoWater;
                // Inside, the rivers are only drawn to the way out (the water hides them).
                for (int m = from; m < from + count; m++)
                {
                    int c = members[m];
                    flow[c] += runoff[c];
                    int k = Neighbour(c, dir[c]);
                    if (c != i && k >= 0 && lake[k] == id) flow[k] += flow[c];
                }
                flow[i] = (float)rest;
                PassOn(i, flow[i]);
                lost += supply - rest;
                continue;
            }

            closed[id] = 1;
            lost += supply;
            int heap = 0, done = 0;
            for (int m = from; m < from + count; m++) RiverFlowJob.Push(keys, items, ref heap, height[members[m]], members[m]);
            for (int m = 0; m < count; m++) inner[m] = RiverFlowJob.Pop(keys, items, ref heap); // by height
            water[id] = Level(inner, count, supply, 1.0, filled[i]);
            salt[id] = Level(inner, count, supply, SaltYears, filled[i]);

            // The bed drains to its bottom: the fill again, outward from the lowest cell, each
            // cell draining to the one that reached it.
            int bottom = inner[0];
            dir[bottom] = Sink;
            lake[bottom] = Reached;
            RiverFlowJob.Push(keys, items, ref heap, height[bottom], bottom);
            while (heap > 0)
            {
                float key = keys[0];
                int c = RiverFlowJob.Pop(keys, items, ref heap);
                inner[done++] = c;
                for (int d = 0; d < 8; d++)
                {
                    int k = Neighbour(c, d);
                    if (k < 0 || lake[k] != id) continue;
                    lake[k] = Reached;
                    dir[k] = (d + 4) & 7;
                    RiverFlowJob.Push(keys, items, ref heap, math.max(key, height[k]), k);
                }
            }
            for (int m = done - 1; m >= 0; m--)
            {
                int c = inner[m];
                lake[c] = id;
                flow[c] += runoff[c];
                if (m == 0) continue;
                int k = Neighbour(c, dir[c]);
                flow[k] += flow[c];
            }
        }

        for (int i = 0; i < lake.Length; i++) if (lake[i] < 0) lake[i] = None;
        lakeCount[0] = lakes;
        evaporated[0] = lost;
    }

    void PassOn(int i, float amount)
    {
        if (dir[i] < 0) return;
        int k = Neighbour(i, dir[i]);
        if (k >= 0 && land[k] != 0) flow[k] += amount;
    }

    // The height the water reaches in a closed lake with `years` times its supply: the lowest
    // cells go under, each taking its loss and no longer giving its runoff; the last one only in
    // part. NoWater: none.
    float Level(NativeArray<int> byHeight, int count, double supply, double years, float brim)
    {
        double left = supply * years;
        if (left <= 0.0) return NoWater;
        for (int m = 0; m < count; m++)
        {
            int c = byHeight[m];
            double takes = loss[c] + years * runoff[c];
            if (takes > left)
            {
                float next = m + 1 < count ? height[byHeight[m + 1]] : brim;
                return (float)(height[c] + ((double)next - height[c]) * (left / takes)); // in double: the same bits with and without Burst
            }
            left -= takes;
        }
        return brim;
    }
}
