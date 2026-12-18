using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using static Islands.Noise;

// HZb (PL-14): fine erosion in the pictures closer than the view. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c.
// The carving itself is FineErosionJob (NoiseLab.GulliesJob).
//
// - Only the near pictures read it. The view, the far pictures and the planet grid do not know it exists: *Gullies* at 0 is
//   the same bits, and above 0 the rest of the app is the same bits too.
// - Square tiles fixed to the world (D-HZ-5), 156 km across, with a margin that is computed and thrown away. A picture is cut
//   out of them, so moving it changes nothing. Each is computed once, at its own place on the planet (x inside the period).
// - First a fine relief is added (D-HZ-4): without one the water runs in parallel lines, because the finest noise of the
//   heights is tens of km long. More of it on slopes and on hard rock, less under sediment.
// - Then a few steps of the planet's own law (ErosionJob): fill the hollows, choose where each cell drains, add up the water, cut.
// - The rivers of the planet grid are given (D-HZ-3): their course is the line DrawRivers draws and their height the grid's.
//   So are the sea and the lakes. Everything else drains into them.
// - After each step the land is raised by what it lacks, on average over some 15 km, against the planet's relief. So the land
//   keeps its height while valleys open in it: coming closer does not change the world.
// - Dry land is cut too, more gently (D-HZ-7): its gullies come from rare rains, so no stream is drawn in them.
// - What is kept is the difference with the smooth relief. No dry point goes under the sea or under the lake beside it.
public partial class NoiseLab
{
    const int FinePerView = 2048;                                // cells of 0.61 km: the pixels of the 313 km picture
    const int FineCore = 256, FineMargin = 64, FineSide = FineCore + 2 * FineMargin; // the margin is one cell of the planet grid
    const int FineCell = FinePerView / RiverPerView;             // 64: fine cells in one of the planet grid
    const int FineAcross = (int)PlanetPeriod * FinePerView / FineCore; // tiles round the planet
    const int FineTilesKept = 48;                                // each is about 0.6 MB
    const float FineRiverFrom = 100f;                            // m³/s: from here on a river is the planet's
    const float FineFrequency = 80f;                             // per view: 15.6 km; four octaves, down to 2 km

    [SerializeField, Range(0f, 1f)] float gullies = 0f;          // 0 = off: the same bits as HZa

    class FineTile
    {
        public float[] delta;  // height over the smooth relief
        public float[] water;  // m³/s through each cell; 0 in the sea and in the lakes
        public byte[] dir;     // where it goes, as RiverFlowJob; 255 = nowhere
        public float[] drain;  // PL-14 cells: the height of the water it drains to (its own, where it is water or a stream)
        public float[] level;  // PL-14 streams: its own height
        public int used;
    }

    readonly Dictionary<int, FineTile> fineTiles = new Dictionary<int, FineTile>();
    string fineKey;
    int fineMade, fineClock, fineState;
    float fineMs, fineJobMs;

    bool FineOn => gullies > 0f && RiversAvailable;

    // After EnsureRivers.
    string FineKey() => $"{riverFlowKey}|{F(threshold)}|{F(gullies)}|{F(erosionRock)}{ChannelKey()}{MeanderKey()}";

    // What one tile needs, read on the main thread; the job does the rest.
    class FineInput
    {
        public float[] heights, detail, rock, runoff, laid, floor, bed, inflow;
    }

    FineInput ReadFine(int tx, int ty, float[] runoff)
    {
        const float step = 1f / FinePerView;
        int left = tx * FineCore - FineMargin, low = ty * FineCore - FineMargin; // in fine cells, from x = 0 and from the south pole
        float x = left * step, y = low * step - LatitudeSpan, cx = x + 0.5f * step, cy = y + 0.5f * step;
        const int cells = FineSide * FineSide;
        var t = new FineInput { heights = RiverHeights(x, y, FineSide, FineSide, step), detail = new float[cells], rock = new float[cells] };
        ErodeHeights(t.heights, FineSide, cx, cy, step);
        AddChannels(t.heights, FineSide, cx, cy, step); // H4b
        int keepState = burstState;
        SampleInto(t.detail, new NoiseField(NoiseType.SimplexPerlinOnSimplex, FineFrequency, 4, 2, 0.5f), seed + 10 * 7919, FineSide, FineSide, cx, cy, step);
        SampleInto(t.rock, new NoiseField(NoiseType.SimplexPerlinOnSimplex, 1f, 4, 2, 0.5f), seed + 9 * 7919, FineSide, FineSide, cx, cy, step); // the rock of Erode
        burstState = keepState;
        t.runoff = ReadPlanet(runoff, FineSide, FineSide, cx, cy, step, useBurst);
        t.laid = LaidOn ? ReadPlanet(LaidAt(), FineSide, FineSide, cx, cy, step, useBurst) : new float[cells];
        t.floor = FineFloor(left, low);
        if (MeandersOn) ReachesNear(x, y, FineSide * step, FineSide * step); // H3: made first, they read the points of the cells too
        FineRivers(t, left, low);
        if (MeandersOn) FineMeanders(t, left, low);
        if (ChannelsOn && !MeandersOn) FineChannels(t, left, low);
        return t;
    }

    // Above the sea, the height under which a point is water: the sea's, or that of a lake that can reach it (as LakeReadJob).
    float[] FineFloor(int left, int low)
    {
        var floor = new float[FineSide * FineSide];
        bool any = false; // most tiles have no lake: nothing to look for
        for (int cy = Mathf.Max(0, FloorDiv(low, FineCell) - 1); cy <= Mathf.Min(RiverH - 1, FloorDiv(low + FineSide, FineCell) + 1) && !any; cy++)
            for (int cx = FloorDiv(left, FineCell) - 1; cx <= FloorDiv(left + FineSide, FineCell) + 1 && !any; cx++)
                any = rivers.lake[cy * RiverW + (cx + RiverW) % RiverW] >= 0;
        if (!any) return floor;
        for (int j = 0; j < FineSide; j++)
        {
            int cy0 = FloorDiv(low + j - FineCell / 2, FineCell);
            for (int i = 0; i < FineSide; i++)
            {
                int cx0 = FloorDiv(left + i - FineCell / 2, FineCell);
                float level = 0f;
                for (int k = 0; k < 4; k++)
                {
                    int cy = cy0 + (k >> 1);
                    if (cy < 0 || cy >= RiverH) continue;
                    int id = rivers.lake[cy * RiverW + (cx0 + (k & 1) + RiverW) % RiverW];
                    if (id >= 0) level = Mathf.Max(level, rivers.water[id]);
                }
                floor[j * FineSide + i] = level;
            }
        }
        return floor;
    }

    // The planet's rivers on the tile: the curves of DrawRivers, one cell wide, with the height of the water and how much there is.
    void FineRivers(FineInput t, int left, int low)
    {
        t.bed = new float[FineSide * FineSide];
        t.inflow = new float[FineSide * FineSide];
        const int around = 3, side = FineSide / FineCell + 2 * around;
        int cx0 = left / FineCell - around, cy0 = low / FineCell - around; // exact: the margin is one cell
        RiverNodes(cx0, cy0, side, side, true);
        int Cell(int i, int j) => (cy0 + j) * RiverW + ((cx0 + i) % RiverW + RiverW) % RiverW;
        bool Inside(int i, int j) => i >= 0 && j >= 0 && i < side && j < side && cy0 + j >= 0 && cy0 + j < RiverH;
        double X(int i, int j) => (double)nodeX[j * side + i] * FinePerView - left;
        double Y(int i, int j) => ((double)nodeY[j * side + i] + LatitudeSpan) * FinePerView - low;
        double H(int i, int j) => System.Math.Max(0.0, rivers.filled[Cell(i, j)]);
        float minFlow = FineRiverFrom / CellFlow;
        var fed = new bool[side * side];
        bool arms = ChannelsOn; // made already: AddChannels came first
        for (int pass = 0; pass < 2; pass++)
            for (int j = 0; j < side; j++)
                for (int i = 0; i < side; i++)
                {
                    if (!Inside(i, j)) continue;
                    int a = Cell(i, j), d = rivers.dir[a];
                    if (d < 0 || rivers.flow[a] < minFlow) continue;
                    if (arms && UnderChannels(a) || MeandersOn && inReach[a]) continue; // H4b, H3
                    int bi = i + RiverFlowJob.Dx(d), bj = j + RiverFlowJob.Dy(d);
                    if (!Inside(bi, bj)) continue;
                    if (pass == 0) { fed[bj * side + bi] = true; continue; }
                    float q = rivers.flow[a] * CellFlow;
                    double ax = X(i, j), ay = Y(i, j), ah = H(i, j), bx = X(bi, bj), by = Y(bi, bj), bh = H(bi, bj);
                    double mx = 0.5 * (ax + bx), my = 0.5 * (ay + by), mh = 0.5 * (ah + bh);
                    if (!fed[j * side + i]) FineCurve(t, q, ax, ay, ah, 0.5 * (ax + mx), 0.5 * (ay + my), 0.5 * (ah + mh), mx, my, mh);
                    if (arms && UnderChannels(Cell(bi, bj))) continue; // from halfway on, the arms
                    int e = rivers.dir[Cell(bi, bj)], ci = bi, cj = bj;
                    if (e >= 0) { ci += RiverFlowJob.Dx(e); cj += RiverFlowJob.Dy(e); }
                    if (e < 0 || !Inside(ci, cj)) FineCurve(t, q, mx, my, mh, 0.5 * (mx + bx), 0.5 * (my + by), 0.5 * (mh + bh), bx, by, bh);
                    else FineCurve(t, q, mx, my, mh, bx, by, bh, 0.5 * (bx + X(ci, cj)), 0.5 * (by + Y(ci, cj)), 0.5 * (bh + H(ci, cj)));
                }
    }

    static void FineCurve(FineInput t, float flow, double ax, double ay, double ah, double bx, double by, double bh, double cx, double cy, double ch)
    {
        double long1 = System.Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)), long2 = System.Math.Sqrt((cx - bx) * (cx - bx) + (cy - by) * (cy - by));
        int steps = 1 + (int)System.Math.Ceiling(2.0 * (long1 + long2));
        for (int s = 0; s <= steps; s++)
        {
            double u = (double)s / steps, r = 1.0 - u, p = r * r, q = 2.0 * r * u, v = u * u;
            int x = (int)System.Math.Floor(p * ax + q * bx + v * cx), y = (int)System.Math.Floor(p * ay + q * by + v * cy);
            if (x < 0 || y < 0 || x >= FineSide || y >= FineSide) continue;
            int i = y * FineSide + x;
            float h = (float)(p * ah + q * bh + v * ch);
            t.bed[i] = t.inflow[i] > 0f ? Mathf.Min(t.bed[i], h) : h;
            t.inflow[i] = Mathf.Max(t.inflow[i], flow);
        }
    }

    // A tile's job with its arrays: run it, take the tile, dispose.
    FineErosionJob FineJob(FineInput t) => new FineErosionJob
    {
        heights = In(t.heights), detail = In(t.detail), rock = In(t.rock), runoff = In(t.runoff), laid = In(t.laid), floor = In(t.floor), bed = In(t.bed), inflow = In(t.inflow),
        delta = Out<float>(FineCore * FineCore), water = Out<float>(FineCore * FineCore), dir = Out<byte>(FineCore * FineCore), drain = Out<float>(FineCore * FineCore), level = Out<float>(FineCore * FineCore), probe = new NativeArray<int>(1, Allocator.TempJob),
        side = FineSide, margin = FineMargin, core = FineCore, sea = threshold, strength = gullies, contrast = erosionRock, cellFlow = CellFlow / (FineCell * FineCell)
    };

    static FineTile TakeFine(FineErosionJob job) => new FineTile { delta = job.delta.ToArray(), water = job.water.ToArray(), dir = job.dir.ToArray(), drain = job.drain.ToArray(), level = job.level.ToArray() };

    static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((b - 1 - a) / b);
    static int FineId(int tx, int ty) => ty * FineAcross + (tx % FineAcross + FineAcross) % FineAcross;

    // The tiles under a rectangle of fine cells, making the ones that are missing: all their jobs at once, one thread each.
    void EnsureFine(int x, int y, int w, int h)
    {
        EnsureRivers();
        string key = FineKey();
        if (fineKey != key) { fineTiles.Clear(); fineKey = key; }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        fineClock++;
        var missing = new List<int>();
        for (int ty = FloorDiv(y, FineCore); ty <= FloorDiv(y + h - 1, FineCore); ty++)
        {
            if (ty < 0 || ty >= RiverH * FineCell / FineCore) continue; // beyond a pole
            for (int tx = FloorDiv(x, FineCore); tx <= FloorDiv(x + w - 1, FineCore); tx++)
            {
                int id = FineId(tx, ty);
                if (fineTiles.TryGetValue(id, out var tile)) tile.used = fineClock;
                else missing.Add(id);
            }
        }
        if (missing.Count == 0) return;
        fineMade = missing.Count;
        var jobs = new List<FineErosionJob>();
        try
        {
            float[] runoff = RiverRunoff();
            if (MeandersOn) // H3: the rivers of all these tiles at once, and not tile by tile
                ReachesNear((x - FineCore - FineMargin) / (float)FinePerView, (y - FineCore - FineMargin) / (float)FinePerView - LatitudeSpan, (w + 2 * (FineCore + FineMargin)) / (float)FinePerView, (h + 2 * (FineCore + FineMargin)) / (float)FinePerView);
            foreach (int id in missing) jobs.Add(FineJob(ReadFine(id % FineAcross, id / FineAcross, runoff)));
            var jobWatch = System.Diagnostics.Stopwatch.StartNew();
            if (useBurst)
            {
                var handles = new NativeArray<JobHandle>(jobs.Count, Allocator.Temp);
                for (int k = 0; k < jobs.Count; k++) handles[k] = jobs[k].Schedule();
                JobHandle.CompleteAll(handles);
                handles.Dispose();
            }
            else foreach (var job in jobs) job.Execute();
            fineJobMs = (float)jobWatch.Elapsed.TotalMilliseconds;
            fineState = !useBurst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                      : jobs[0].probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            for (int k = 0; k < jobs.Count; k++)
            {
                var tile = TakeFine(jobs[k]);
                tile.used = fineClock;
                fineTiles[missing[k]] = tile;
            }
        }
        finally { foreach (var job in jobs) job.Dispose(); }
        while (fineTiles.Count > FineTilesKept) // the one not looked at for longest
        {
            int oldest = -1;
            foreach (var pair in fineTiles)
                if (pair.Value.used < fineClock && (oldest < 0 || pair.Value.used < fineTiles[oldest].used)) oldest = pair.Key;
            if (oldest < 0) break;
            fineTiles.Remove(oldest);
        }
        fineMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // A rectangle of fine cells cut out of the tiles; null = that one is not wanted.
    void CutFine(int x, int y, int w, int h, float[] delta, float[] water, byte[] dir)
    {
        EnsureFine(x, y, w, h);
        for (int j = 0; j < h; j++)
        {
            int ty = FloorDiv(y + j, FineCore), row = (y + j - ty * FineCore) * FineCore;
            for (int i = 0, run; i < w; i += run)
            {
                int tx = FloorDiv(x + i, FineCore), col = x + i - tx * FineCore;
                run = Mathf.Min(FineCore - col, w - i);
                if (!fineTiles.TryGetValue(FineId(tx, ty), out var tile))
                {
                    if (dir != null) for (int k = 0; k < run; k++) dir[j * w + i + k] = 255;
                    continue;
                }
                if (delta != null) System.Array.Copy(tile.delta, row + col, delta, j * w + i, run);
                if (water != null) System.Array.Copy(tile.water, row + col, water, j * w + i, run);
                if (dir != null) System.Array.Copy(tile.dir, row + col, dir, j * w + i, run);
            }
        }
    }

    // PL-14 cells: the level of the water each fine cell drains to, over a rectangle of them. Where there is no tile, far below.
    float[] CutDrain(int x, int y, int w, int h, bool level = false)
    {
        EnsureFine(x, y, w, h);
        var patch = new float[w * h];
        for (int j = 0; j < h; j++)
        {
            int ty = FloorDiv(y + j, FineCore), row = (y + j - ty * FineCore) * FineCore;
            for (int i = 0, run; i < w; i += run)
            {
                int tx = FloorDiv(x + i, FineCore), col = x + i - tx * FineCore;
                run = Mathf.Min(FineCore - col, w - i);
                if (fineTiles.TryGetValue(FineId(tx, ty), out var tile)) System.Array.Copy(level ? tile.level : tile.drain, row + col, patch, j * w + i, run);
                else for (int k = 0; k < run; k++) patch[j * w + i + k] = -1e9f;
            }
        }
        return patch;
    }

    static int FineX(float x) => Mathf.RoundToInt(x * FinePerView);
    static int FineY(float y) => Mathf.RoundToInt((y + LatitudeSpan) * FinePerView);

    // The near pictures begin at a fine cell, so a pixel of 313 km is one of them: at most half of one away from where it was asked.
    void SnapFine() => bigOrigin = new Vector2(FineX(bigOrigin.x) / (float)FinePerView, FineY(bigOrigin.y) / (float)FinePerView - LatitudeSpan);

    const int FineEdge = 2; // cells around a picture: the curve of FineAddJob reads them

    // Adds the fine relief to the heights of a near picture. raw moves with them, so that Worn still shows what the planet's rivers took.
    void AddFine(float[] heights, float[] raw, int n, int rows)
    {
        int cells = Mathf.RoundToInt(bigScale * FinePerView), w = cells + 2 * FineEdge, h = cells * rows / n + 2 * FineEdge;
        var patch = new float[w * h];
        CutFine(FineX(bigOrigin.x) - FineEdge, FineY(bigOrigin.y) - FineEdge, w, h, patch, null, null);
        using NativeArray<float> from = In(patch), was = In(heights), now = Out<float>(heights.Length);
        Rows(new FineAddJob { patch = from, heights = was, result = now, n = n, patchW = w, edge = FineEdge, perCell = n / cells, sea = threshold }, rows, useBurst);
        if (raw != null) for (int i = 0; i < raw.Length; i++) raw[i] += now[i] - heights[i];
        now.CopyTo(heights);
    }

    // Where a stream passes inside its cell, in pixels of the picture: a place of its own, fixed to the world.
    Vector2 StreamPoint(int i, int j, float pixels)
    {
        uint k = (uint)((FineLeft() + i) % (FineAcross * FineCore) + FineAcross * FineCore) % (uint)(FineAcross * FineCore) * 0x9E3779B1u ^ (uint)(FineLow() + j) * 0x85EBCA77u;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 13;
        return new Vector2((i - FineEdge + 0.15f + 0.7f * (k & 1023) / 1023f) * pixels, (j - FineEdge + 0.15f + 0.7f * (k >> 10 & 1023) / 1023f) * pixels) - FineInside(pixels); // HZc: zero from 20 km out
    }

    // The streams the planet grid does not know, over the cover of the rivers: from a hundredth of the water of the smallest river drawn.
    void FineStreams(float[] cover, int n, int rows)
    {
        if (coverLeavesBeds) return; // PL-14, step 3: the cells make the streams themselves (NoiseLab.Streams)
        float across = bigScale * FinePerView; // PL-14 cells: not always a whole number of cells (the margin around a picture)
        int cells = Mathf.CeilToInt(across - 1e-4f), spare = CloseOn ? 1 : 0, w = cells + 2 * FineEdge + spare, h = Mathf.CeilToInt(across * rows / n - 1e-4f) + 2 * FineEdge + spare; // HZc: a close picture begins inside a cell
        var water = new float[w * h];
        var dir = new byte[w * h];
        CutFine(FineLeft() - FineEdge, FineLow() - FineEdge, w, h, null, water, dir);
        float from = 0.01f * BigRiverFrom(), pixels = n / across;
        var fedStream = new bool[w * h];
        for (int k = 0; k < dir.Length; k++)
        {
            if (dir[k] > 7 || water[k] < from) continue;
            int ni = k % w + RiverFlowJob.Dx(dir[k]), nj = k / w + RiverFlowJob.Dy(dir[k]);
            if (ni >= 0 && nj >= 0 && ni < w && nj < h) fedStream[nj * w + ni] = true;
        }
        for (int j = 0; j < h; j++)
            for (int i = 0; i < w; i++)
            {
                int k = j * w + i, d = dir[k];
                if (d > 7 || water[k] < from) continue;
                // Not from centre to centre of the cells, which from close is a staircase; with Meanders at 0 too, so that its slider only moves rivers.
                float more = Mathf.Clamp01(0.5f * Mathf.Log10(water[k] / from)), wide = Mathf.Lerp(0.8f, 1.4f, more) * Mathf.Sqrt(pixels), alpha = Mathf.Lerp(0.35f, 0.8f, more);
                int ni = i + RiverFlowJob.Dx(d), nj = j + RiverFlowJob.Dy(d), e = ni >= 0 && nj >= 0 && ni < w && nj < h ? dir[nj * w + ni] : 255;
                Vector2 a = StreamPoint(i, j, pixels), b = StreamPoint(ni, nj, pixels), middle = 0.5f * (a + b);
                Vector2 then = e > 7 ? b : 0.5f * (b + StreamPoint(ni + RiverFlowJob.Dx(e), nj + RiverFlowJob.Dy(e), pixels));
                Curve(cover, n, rows, e > 7 ? 0.5f * (middle + b) : middle, b, then, wide, alpha);
                Curve(cover, n, rows, a, 0.5f * (a + middle), middle, wide, fedStream[k] ? 0f : alpha);
            }
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float gulliesWaiting;
    bool gulliesHeld;

    void GulliesSlider()
    {
        if (!gulliesHeld) gulliesWaiting = gullies;
        bool before = GUI.changed;
        GUI.changed = false;
        gulliesWaiting = R2(Slider("Gullies", gulliesWaiting, 0f, 1f, "0.00",
            "Fine relief carved by the rain: side valleys and gullies that end in the rivers you see from afar. Only in the pictures closer than the view; nothing else changes. 0 = smooth land. Where no water runs the gullies are shallower and have no stream. Applied when you let go."));
        if (GUI.changed) gulliesHeld = true;
        GUI.changed = before;
        if (!gulliesHeld || GUIUtility.hotControl != 0) return;
        gulliesHeld = false;
        if (gullies == gulliesWaiting) return;
        gullies = gulliesWaiting;
        GUI.changed = true;
    }

    string FineSummary() => !FineOn ? "" : fineTiles.Count == 0 ? $"gullies {F(gullies)}: shown in the pictures closer than the view"
        : $"gullies {F(gullies)}: {fineTiles.Count} tiles of {KmPerView * FineCore / FinePerView:0} km kept; the last {fineMade} new in {fineMs:0} ms, {fineJobMs:0} of them carving ({GridNoiseJob<Simplex2D<Simplex>>.StateName(fineState)})";

    // Burst check, gullies: one tile in plain C# and with Burst; a window against the same one moved a quarter, with the tiles made
    // again; the average of the picture against the view; and the water where it was.
    string FineCheck()
    {
        if (!FineOn) return "";
        EnsureRivers();
        int size = (int)(NearScale * FinePerView), x = FineX(offset.x + 0.375f), y = FineY(offset.y + 0.375f), shift = size / 4;
        int middle = FineId(FloorDiv(x + size / 2, FineCore), FloorDiv(y + size / 2, FineCore));
        var input = ReadFine(middle % FineAcross, middle / FineAcross, RiverRunoff());
        FineTile Run(bool burst, out double ms)
        {
            var job = FineJob(input);
            try
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                if (burst) job.Schedule().Complete(); else job.Execute();
                ms = watch.Elapsed.TotalMilliseconds;
                return TakeFine(job);
            }
            finally { job.Dispose(); }
        }
        FineTile a = Run(false, out double managedMs), b = Run(true, out double burstMs);
        int differ = 0;
        for (int i = 0; i < a.delta.Length; i++) if (a.delta[i] != b.delta[i] || a.water[i] != b.water[i] || a.dir[i] != b.dir[i]) differ++;

        float[] here = new float[size * size], there = new float[size * size], water = new float[size * size];
        fineTiles.Clear();
        CutFine(x, y, size, size, here, water, null);
        float allMs = fineMs, carveMs = fineJobMs;
        int made = fineMade, moved1 = 0;
        fineTiles.Clear();
        CutFine(x + shift, y, size, size, there, null, null);
        for (int j = 0; j < size; j++)
            for (int i = shift; i < size; i++) if (here[j * size + i] != there[j * size + i - shift]) moved1++;

        const float step = 1f / FinePerView;
        float fx = x * step, fy = y * step - LatitudeSpan;
        float[] smooth = RiverHeights(fx, fy, size, size, step);
        ErodeHeights(smooth, size, fx + 0.5f * step, fy + 0.5f * step, step);
        AddChannels(smooth, size, fx + 0.5f * step, fy + 0.5f * step, step);
        var fine = new float[smooth.Length];
        for (int i = 0; i < fine.Length; i++) fine[i] = smooth[i] >= threshold ? Mathf.Max(threshold, smooth[i] + here[i]) : smooth[i];
        byte[] lakesWere = new byte[fine.Length], lakesAre = new byte[fine.Length];
        ReadLakes(lakesWere, null, smooth, smooth, size, fx, fy, 0.5f, step);
        ReadLakes(lakesAre, null, fine, fine, size, fx, fy, 0.5f, step);
        bool Wet(float h, byte lake) => h < threshold || lake == OpenLake || lake == ClosedLake;
        int shore = 0, land = 0, river = 0;
        for (int i = 0; i < fine.Length; i++)
        {
            if (Wet(fine[i], lakesAre[i]) != Wet(smooth[i], lakesWere[i])) shore++;
            if (smooth[i] >= threshold) land++;
            if (water[i] >= FineRiverFrom) river++;
        }
        const int Block = 8; // a cell of the view at 256²
        double sum = 0.0, worst = 0.0;
        int blocks = size / Block;
        for (int by = 0; by < blocks; by++)
            for (int bx = 0; bx < blocks; bx++)
            {
                double d = 0.0;
                for (int k = 0; k < Block * Block; k++)
                {
                    int i = (by * Block + k / Block) * size + bx * Block + k % Block;
                    d += (double)fine[i] - smooth[i];
                }
                d = System.Math.Abs(d / (Block * Block));
                sum += d;
                worst = System.Math.Max(worst, d);
            }
        return $"\ngullies: one tile managed {managedMs:0} ms, Burst {burstMs:0} ms, {differ} of {a.delta.Length} cells differ; the 313 km window: {made} tiles in {allMs:0} ms ({carveMs:0} carving), {land} of {fine.Length} points of land, {river} of the planet's rivers; " +
               $"averaged over a cell of the view: mean |Δ| {sum / (blocks * blocks):G3} (0.005 at most), max {worst:G3} (0.03 at most); points that change between land and water {shore}; moved a quarter, tiles made again: {moved1} change";
    }
}
