using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

using static Islands.Noise;

// HZc (PL-14): the pictures closer than 20 km, on the way to a view to walk in. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c;
// research: Documentation~/research/2026-12-16-closer-than-20-km.md. The jobs are in NoiseLab.GroundJob.
//
// - Places are whole numbers of units: 2⁻²¹ of a view, 0.6 m. A float steps by 2.4 m beyond x = 16, more than a pixel from 1.2 km in.
//   The view keeps its float `offset`, rounded to 1/1000 as before, and a remainder in units beside it (nudge): the codes of before
//   have none, and give the same bits.
// - Nothing that reads heights was made exact. Instead, all of it (noise, erosion, arms, gullies, sand, bars) is worked out as the
//   20 km picture does, on cells of 38 m (2⁻¹⁵ of a view: a float holds them exactly), in tiles fixed to the world. A closer picture
//   is cut out of them and read with a curve, at whole units.
// - The new detail is added on the picture, by a noise on whole cells (GroundDetailJob): relief under 1.2 km, and the banks of the rivers.
// - What is drawn over the heights (rivers, old courses, muddy water, climate) still reads the float corner. That corner is a whole
//   pixel, of 16 or 4 units, and a float holds every even unit up to x = 16: so it is exact, and so are the middles of the pixels.
//   At 305 m (pixels of one unit) the middles would not be: that picture needs those readers in whole units.
public partial class NoiseLab
{
    const float CloseScale = 1f / 256f, CloserScale = 1f / 1024f; // 4.9 and 1.2 km across; 512 pixels of 9.5 and 2.4 m
    // Step 5 (PL-14): the zone one walks in, 305 m across. Its picture is 256 cells of 2 units (1.19 m), not 512 pixels of 1: a
    // float holds the corner of every cell of 2 units up to x = 16, and a cell is what is walked on. Measured in the probe (5a):
    // the same cells from any window and with or without Burst. Documentation~/research/2026-12-20-cell-view-and-walking.md.
    const float WalkScale = 1f / 4096f;
    const int WalkN = 256;
    const int UnitBits = 21;
    const long UnitsPerView = 1L << UnitBits;                    // 0.6 m each
    internal const int GroundUnits = 64;                         // a cell of the ground: 38 m, a pixel of the 20 km picture
    const int GroundPerView = (int)(UnitsPerView / GroundUnits); // 32768
    const int GroundCore = 256, GroundMargin = 16, GroundSide = GroundCore + 2 * GroundMargin; // a tile is 9.8 km; the margin is one cell of the gullies, so that they fit whole
    const int GroundAcross = (int)PlanetPeriod * GroundPerView / GroundCore; // tiles round the planet
    const int GroundTilesKept = 16;                              // each is about 1 MB
    const float BankDeep = 0.0003f;                              // at Ground 1 and 4.9 km, the water under its banks (by eye); the bank is one pixel wide, so closer it is lower: the same slope
    const float CloseShade = 4f;                                 // the shading of the 4.9 km picture, against the rule of the others: its relief is a few metres tall (by eye)
    const float ShoreSoft = 0.002f, ShoreLeast = 1e-5f;          // a shore steeper than this in one cell is a step; and how far from the sea's level a point moved to its side is left

    [SerializeField, Range(0f, 1f)] float ground = 0f;           // 0 = smooth: only what the 20 km picture has
    [SerializeField] int nudgeX, nudgeY;                         // the view's place beyond its rounded offset, in units

    long closeX, closeY;   // corner of the close picture, in units: x as the map's, y from the south pole
    int closePixel;        // units in one of its pixels
    float[] closeSmooth;   // its heights before the relief of Ground

    class GroundTile
    {
        public float[] heights, raw, sand, bar; // raw, sand and bar may be null
        public int used;
    }

    readonly Dictionary<int, GroundTile> groundTiles = new Dictionary<int, GroundTile>();
    string groundKey;
    int groundMade, groundClock, groundState;
    float groundMs, groundReadMs;

    bool CloseOn => bigScale < ClosestScale;
    bool GroundOn => ground > 0f;

    static long FloorDiv(long a, long b) => a >= 0 ? a / b : -((b - 1 - a) / b);

    // The lower left corner of the view, in units.
    long ViewX => (long)System.Math.Round((double)offset.x * UnitsPerView) + nudgeX;
    long ViewY => (long)System.Math.Round(((double)offset.y + LatitudeSpan) * UnitsPerView) + nudgeY;

    Vector2 NudgeInViews => new Vector2(nudgeX / (float)UnitsPerView, nudgeY / (float)UnitsPerView);

    // Takes the view there: the offset rounded to 1/1000 as always, and what is left over beside it.
    void SetView(long x, long y)
    {
        long around = (long)PlanetPeriod * UnitsPerView, half = around / 2;
        x = ((x + half) % around + around) % around - half;
        y = System.Math.Min(System.Math.Max(y, 0L), (long)(2f * LatitudeSpan - 1f) * UnitsPerView);
        float ox = (float)(System.Math.Round(x / (double)UnitsPerView * 1000.0) / 1000.0), oy = (float)(System.Math.Round((y / (double)UnitsPerView - LatitudeSpan) * 1000.0) / 1000.0);
        offset = new Vector2(ox, oy);
        nudgeX = (int)(x - (long)System.Math.Round((double)ox * UnitsPerView));
        nudgeY = (int)(y - (long)System.Math.Round(((double)oy + LatitudeSpan) * UnitsPerView));
    }

    // A tap on a picture closer than the view, at this share of its width from its lower left corner: that point becomes its centre.
    void TapNear(float fx, float fy)
    {
        long span = (long)System.Math.Round((double)bigScale * UnitsPerView);
        long x = CloseOn ? closeX : (long)System.Math.Round((double)bigOrigin.x * UnitsPerView), y = CloseOn ? closeY : (long)System.Math.Round(((double)bigOrigin.y + LatitudeSpan) * UnitsPerView);
        SetView(x + (long)((double)fx * span) - UnitsPerView / 2, y + (long)((double)fy * span) - UnitsPerView / 2);
    }

    // Where a close picture begins: around the centre of the view, at a whole pixel of its own.
    void PlaceClose(int n, int rows)
    {
        long span = (long)System.Math.Round((double)bigScale * UnitsPerView), pixel = span / n, high = pixel * rows;
        closePixel = (int)pixel;
        closeX = FloorDiv(ViewX + UnitsPerView / 2 - span / 2, pixel) * pixel;
        closeY = FloorDiv(ViewY + UnitsPerView / 2 - high / 2, pixel) * pixel;
        closeY = System.Math.Min(System.Math.Max(closeY, 0L), (long)(2f * LatitudeSpan) * UnitsPerView - high);
        bigOrigin = new Vector2((float)(closeX / (double)UnitsPerView), (float)(closeY / (double)UnitsPerView - LatitudeSpan));
    }

    // What the heights of a near picture need, whatever its place.
    void PrepareNear()
    {
        EnsureRivers();
        if (ChannelsOn) EnsureChannelNets();
        if (SandOn) EnsureDeltas();
        if (MouthsOn) PrepareMouths();
    }

    // The cell of the gullies under the corner of a near picture, and how far inside it the corner is, in pixels. The pictures from
    // 20 km out begin at one; the closer ones do not.
    int FineLeft() => CloseOn ? (int)FloorDiv(closeX, UnitsPerView / FinePerView) : FineX(bigOrigin.x);
    int FineLow() => CloseOn ? (int)FloorDiv(closeY, UnitsPerView / FinePerView) : FineY(bigOrigin.y);
    Vector2 FineInside(float pixels)
    {
        if (!CloseOn) return Vector2.zero;
        long cell = UnitsPerView / FinePerView;
        return new Vector2((closeX - FineLeft() * cell) / (float)cell * pixels, (closeY - FineLow() * cell) / (float)cell * pixels);
    }

    // ---------------------------------------------------------------------------------
    // The tiles
    // ---------------------------------------------------------------------------------

    static int GroundId(long tx, long ty) => (int)(ty * GroundAcross + (tx % GroundAcross + GroundAcross) % GroundAcross);

    // After PrepareNear.
    string GroundKey() => $"{HeightKey()}|{F(threshold)}{ErosionKey()}{ChannelKey()}" + (FineOn ? $"|gu{FineKey()}" : "") + (SandOn ? SandKey() : "") + (MouthsOn ? MouthKey() : "");

    // One tile: the heights of a near picture of its size, at its own place on the planet (x from −16 to 16), margin and all.
    GroundTile MakeGroundTile(int id)
    {
        int tx = id % GroundAcross, ty = id / GroundAcross;
        if (tx >= GroundAcross / 2) tx -= GroundAcross;
        const float step = 1f / GroundPerView;
        Vector2 keepOrigin = bigOrigin;
        float keepScale = bigScale;
        float[] heights, raw, sand, bar;
        try
        {
            bigScale = (float)GroundSide / GroundPerView;
            bigOrigin = new Vector2((tx * GroundCore - GroundMargin) * step, (ty * GroundCore - GroundMargin) * step - LatitudeSpan); // exact: multiples of 2⁻¹¹
            heights = NearHeights(GroundSide, GroundSide, step, FineOn, out raw, out sand, out bar);
        }
        finally
        {
            bigScale = keepScale;
            bigOrigin = keepOrigin;
        }
        static float[] Core(float[] all)
        {
            if (all == null) return null;
            var core = new float[GroundCore * GroundCore];
            for (int j = 0; j < GroundCore; j++) System.Array.Copy(all, (j + GroundMargin) * GroundSide + GroundMargin, core, j * GroundCore, GroundCore);
            return core;
        }
        return new GroundTile { heights = Core(heights), raw = Core(raw), sand = Core(sand), bar = Core(bar) };
    }

    // The tiles under a rectangle of cells, making the ones that are missing. One after another: what each one reads (the planet's
    // rivers, the tiles of the gullies, the sand of each river) is kept by the main thread, and its jobs already take every core.
    void EnsureGround(long x, long y, int w, int h)
    {
        string key = GroundKey();
        if (groundKey != key) { groundTiles.Clear(); groundKey = key; }
        groundClock++;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int made = 0;
        for (long ty = FloorDiv(y, GroundCore); ty <= FloorDiv(y + h - 1, GroundCore); ty++)
        {
            if (ty < 0 || ty >= (long)(2f * LatitudeSpan) * GroundPerView / GroundCore) continue; // beyond a pole
            for (long tx = FloorDiv(x, GroundCore); tx <= FloorDiv(x + w - 1, GroundCore); tx++)
            {
                int id = GroundId(tx, ty);
                if (!groundTiles.TryGetValue(id, out var tile))
                {
                    groundTiles[id] = tile = MakeGroundTile(id);
                    made++;
                }
                tile.used = groundClock;
            }
        }
        if (made == 0) return;
        groundMade = made;
        groundMs = (float)watch.Elapsed.TotalMilliseconds;
        while (groundTiles.Count > GroundTilesKept) // the one not looked at for longest
        {
            int oldest = -1;
            foreach (var pair in groundTiles)
                if (pair.Value.used < groundClock && (oldest < 0 || pair.Value.used < groundTiles[oldest].used)) oldest = pair.Key;
            if (oldest < 0) break;
            groundTiles.Remove(oldest);
        }
    }

    // A rectangle of cells cut out of the tiles, one layer of them. Beyond a pole, the last row. Null = no tile has that layer.
    float[] CutGround(long x, long y, int w, int h, System.Func<GroundTile, float[]> layer)
    {
        float[] patch = null;
        long top = (long)(2f * LatitudeSpan) * GroundPerView - 1;
        for (int j = 0; j < h; j++)
        {
            long cy = System.Math.Min(System.Math.Max(y + j, 0L), top), ty = FloorDiv(cy, GroundCore);
            int row = (int)(cy - ty * GroundCore) * GroundCore;
            for (int i = 0, run; i < w; i += run)
            {
                long tx = FloorDiv(x + i, GroundCore);
                int col = (int)(x + i - tx * GroundCore);
                run = Mathf.Min(GroundCore - col, w - i);
                float[] from = groundTiles.TryGetValue(GroundId(tx, ty), out var tile) ? layer(tile) : null;
                if (from == null) continue;
                patch ??= new float[w * h];
                System.Array.Copy(from, row + col, patch, j * w + i, run);
            }
        }
        return patch;
    }

    // ---------------------------------------------------------------------------------
    // The picture
    // ---------------------------------------------------------------------------------

    // The heights of a close picture n × rows whose corner is (x, y), in units, and the layers that go with them.
    float[] CloseRead(long x, long y, int pixel, int n, int rows, bool burst, out float[] smooth, out float[] raw, out float[] sand, out float[] bar, bool bare = false)
    {
        const int cell2 = 2 * GroundUnits;
        // One pixel more on each side, for the slope; and the curve reads one cell before and two after.
        long x0 = FloorDiv(2 * x - pixel - GroundUnits, cell2) - 1, y0 = FloorDiv(2 * y - pixel - GroundUnits, cell2) - 1;
        int w = (int)(FloorDiv(2 * x + (long)pixel * (2 * n + 1) - GroundUnits, cell2) + 2 - x0) + 1, h = (int)(FloorDiv(2 * y + (long)pixel * (2 * rows + 1) - GroundUnits, cell2) + 2 - y0) + 1;
        EnsureGround(x0, y0, w, h);
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int relX = (int)(x - x0 * GroundUnits), relY = (int)(y - y0 * GroundUnits);
        float[] Read(System.Func<GroundTile, float[]> layer, int edge) => ReadPatch(CutGround(x0, y0, w, h, layer), edge);
        float[] ReadPatch(float[] patch, int edge)
        {
            if (patch == null) return null;
            int rw = n + 2 * edge, rh = rows + 2 * edge;
            using NativeArray<float> from = In(patch), to = Out<float>(rw * rh);
            using var probe = new NativeArray<int>(1, Allocator.TempJob);
            Rows(new GroundReadJob { patch = from, result = to, probe = probe, w = rw, patchW = w, relX = relX, relY = relY, pixel = pixel, edge = edge }, rh, burst);
            groundState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            return to.ToArray();
        }
        float[] cells = CutGround(x0, y0, w, h, t => t.heights), wide = ReadPatch(cells, 1);
        // The shore. Where the land ends in a step (sand laid at the level of the sea, a bank), the line between land and water of
        // the curve would follow the squares of the cells. So which side each pixel is on is read apart, from the cells' side smoothed.
        var side = new float[cells.Length];
        for (int i = 0; i < side.Length; i++) side[i] = Mathf.Clamp((cells[i] - threshold) / ShoreSoft, -1f, 1f);
        side = ReadPatch(side, 1);
        float above = threshold + ShoreLeast, under = threshold - ShoreLeast;
        for (int i = 0; i < wide.Length; i++)
            if (side[i] > 0f) wide[i] = Mathf.Max(wide[i], above);
            else if (wide[i] >= threshold) wide[i] = under;
        raw = bare ? null : Read(t => t.raw, 0); // bare (PL-14 cells): only the smooth ground, which is all that is read around a picture
        sand = bare ? null : Read(t => t.sand, 0);
        bar = bare ? null : Read(t => t.bar, 0);
        smooth = new float[n * rows];
        for (int j = 0; j < rows; j++) System.Array.Copy(wide, (j + 1) * (n + 2) + 1, smooth, j * n, n);
        if (bare) return smooth;
        if (!GroundOn)
        {
            groundReadMs = (float)watch.Elapsed.TotalMilliseconds;
            return (float[])smooth.Clone();
        }
        int lowest = GroundDetailJob.Longest;
        while (lowest > 0 && 1 << (lowest - 1) >= 8 * pixel) lowest--; // the shortest wave is eight pixels long, or more: with four the land looked like static
        float[] heights;
        using (NativeArray<float> from = In(wide), to = Out<float>(n * rows))
        using (var probe = new NativeArray<int>(1, Allocator.TempJob))
        {
            Rows(new GroundDetailJob
            {
                smooth = from, result = to, probe = probe, n = n, pixel = pixel, lowest = lowest, originX = x, originY = y,
                sea = threshold, strength = ground, seed = (uint)seed + 11u * 7919u
            }, rows, burst);
            heights = to.ToArray();
        }
        if (raw != null) for (int i = 0; i < raw.Length; i++) raw[i] += heights[i] - smooth[i]; // Worn still shows only what the planet's rivers took
        groundReadMs = (float)watch.Elapsed.TotalMilliseconds;
        return heights;
    }

    // For MakeBigPicture, after PlaceClose.
    void CloseHeights(int n, int rows)
    {
        PrepareNear();
        bigHeights = CloseRead(closeX, closeY, closePixel, n, rows, useBurst, out closeSmooth, out bigRaw, out bigSand, out bigBar);
    }

    // The heights the shading reads in a close picture: the water of a river is flat and lies under its banks. The land is raised
    // and not the river sunk, because the shading takes whatever is under the sea's level for the sea, and deltas are at that level.
    float[] Banked(float[] heights, float[] cover)
    {
        var banked = new float[heights.Length];
        float deep = BankDeep * ground * closePixel / 16f;
        for (int i = 0; i < banked.Length; i++)
            banked[i] = heights[i] < threshold ? heights[i] : Mathf.Lerp(heights[i] + deep, closeSmooth[i], Mathf.Min(1f, 4f * cover[i])); // flat under any water, also that of a small river, drawn half clear
        return banked;
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float groundWaiting;
    bool groundHeld;

    void GroundSlider()
    {
        if (!groundHeld) groundWaiting = ground;
        bool before = GUI.changed;
        GUI.changed = false;
        groundWaiting = R2(Slider("Ground", groundWaiting, 0f, 1f, "0.00",
            "The relief too small to see from 20 km: humps and hollows from 1.2 km down to some 40 m, taller on slopes, and the banks of the rivers. Only in the pictures closer than 20 km; nothing else changes. 0 = the smooth ground of the 20 km picture. Applied when you let go."));
        if (GUI.changed) groundHeld = true;
        GUI.changed = before;
        if (!groundHeld || GUIUtility.hotControl != 0) return;
        groundHeld = false;
        if (ground == groundWaiting) return;
        ground = groundWaiting;
        GUI.changed = true;
    }

    string GroundSummary() => groundTiles.Count == 0 ? $"ground {F(ground)}: shown in the pictures closer than 20 km"
        : $"ground {F(ground)}: {groundTiles.Count} tiles of {KmPerView * GroundCore / GroundPerView:0.0} km kept; the last {groundMade} new in {groundMs:0} ms; read at the pixels in {groundReadMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(groundState)})";

    // Burst check, close pictures: the 4.9 km one in plain C# and with Burst; the same one moved a quarter, with the tiles made
    // again; what the relief of Ground adds; and the steps across the edges of the tiles against the steps beside them.
    string GroundCheck()
    {
        if (!RiversAvailable) return "";
        PrepareNear();
        const int n = BigN;
        long span = (long)System.Math.Round((double)CloseScale * UnitsPerView), pixel = span / n;
        long x = FloorDiv(ViewX + UnitsPerView / 2 - span / 2, pixel) * pixel, y = FloorDiv(ViewY + UnitsPerView / 2 - span / 2, pixel) * pixel;
        y = System.Math.Min(System.Math.Max(y, 0L), (long)(2f * LatitudeSpan) * UnitsPerView - span);
        groundTiles.Clear();
        float[] a = CloseRead(x, y, (int)pixel, n, n, false, out float[] smooth, out _, out _, out _);
        float allMs = groundMs, plainMs = groundReadMs;
        int made = groundMade;
        float[] b = CloseRead(x, y, (int)pixel, n, n, true, out _, out _, out _, out _);
        float burstMs = groundReadMs;
        int state = groundState, differ = 0, moved1 = 0, shift = n / 4, land = 0, shore = 0;
        groundTiles.Clear();
        float[] c = CloseRead(x + shift * pixel, y, (int)pixel, n, n, true, out _, out _, out _, out _);
        double sum = 0.0, most = 0.0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) differ++;
            if (i % n >= shift && b[i] != c[i - shift]) moved1++;
            if (smooth[i] >= threshold != a[i] >= threshold) shore++;
            if (smooth[i] < threshold) continue;
            land++;
            double d = (double)a[i] - smooth[i];
            sum += d;
            most = System.Math.Max(most, System.Math.Abs(d));
        }
        // The edges of the tiles: a step from one tile to the next against the step just before it.
        float across = 0f, inside = 0f;
        foreach (var pair in groundTiles)
        {
            if (!groundTiles.TryGetValue(GroundId(pair.Key % GroundAcross + 1, pair.Key / GroundAcross), out var right)) continue;
            float[] h = pair.Value.heights;
            for (int j = 0; j < GroundCore; j++)
            {
                int k = j * GroundCore + GroundCore - 1;
                across = Mathf.Max(across, Mathf.Abs(right.heights[j * GroundCore] - h[k]));
                inside = Mathf.Max(inside, Mathf.Abs(h[k] - h[k - 1]));
            }
        }
        groundState = state;
        return $"\nground: the {KmPerView * CloseScale:0.0} km picture, {made} tiles in {allMs:0} ms; read at its pixels in plain C# {plainMs:0} ms, Burst {burstMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(state)}), {differ} of {a.Length} points differ; " +
               $"moved a quarter, tiles made again: {moved1} change; the relief of Ground over {land} points of land: mean {(land > 0 ? sum / land : 0.0):G3}, at most {most:G3}, {shore} change between land and sea; " +
               $"largest step across the edge of a tile {across:G3}, just inside {inside:G3}";
    }
}
