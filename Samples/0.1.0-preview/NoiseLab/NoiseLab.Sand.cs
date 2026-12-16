using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using static Islands.Noise;

// H5b (PL-14): the sand that the waves take from the rivers, laid along the coast: beaches, spits, bars, and the lagoons behind
// them. Design: Documentation~/planning/active/Hydrology_Module_Design.md §7b; why this and not a simulation step by step:
// Documentation~/research/2026-12-16-sand-along-the-coast.md. The work is SandJob (NoiseLab.SandJob).
//
// - The line of the beach is the edge of the sea where a disk of 78 km fits: it goes from headland to headland, hollow between them.
// - Each river lays its sand on that line from its mouth, easily the way the waves push and with effort the other way, until it is
//   spent. So little sand gives spits, and more closes the bays. Where the sea is deep it cannot.
// - Only the near pictures read it, and it only adds: no old land moves. *Sand* at 0 is the same bits, and above 0 the view, the far
//   pictures, the planet grid and the gullies are the same bits too.
// - One solution per river, on cells of 1.2 km fixed to the world, and each coast belongs to one river only: the nearest, the
//   ones with more sand reaching further. So none needs the others, and a picture is cut out of them.
// - The rivers keep their mouths open through the sand: those are the mouths of the lagoons.
public partial class NoiseLab
{
    const int SandPer = 32;                                      // cells in one of the planet grid: 1.2 km
    const int SandPerView = RiverPerView * SandPer;
    const int SandReach = 5, SandMargin = 5;                     // cells of the planet grid: how far a river's sand can go, and what is read beyond
    const int SandAcross = 2 * (SandReach + SandMargin) + 1, SandSide = SandAcross * SandPer, SandCore = (2 * SandReach + 1) * SandPer;
    const int SandWaves = SandAcross + 2;                        // the waves round each river, in cells of the planet grid
    const double SandMost = 0.05;                                // of what the waves sweep away, the part that is sand and stays, at Sand 1; with the square
    const int SandKept = 64;                                     // each is about 0.5 MB

    [SerializeField, Range(0f, 1f)] float sand = 0f;             // 0 = it is lost in the sea: the same bits as before H5b

    class SandCoast
    {
        public int x0, y0;                                       // of the core, in cells of the planet grid; they may be under 0
        public float[] cover;                                    // 1 = sand
        public double[] totals;
    }

    readonly Dictionary<int, SandCoast> sandCoasts = new Dictionary<int, SandCoast>(); // by river of deltaMouths
    string sandKey;
    int sandMade, sandState;
    float sandMs, sandJobMs;

    bool SandOn => sand > 0f && WavesOn && DeltasOn;

    // After EnsureDeltas.
    string SandKey() => SandOn ? $"|sd{F(sand)}|{riverFlowKey}|{deltaKey}|{F(threshold)}{ChannelKey()}" : "";

    double SandOf(int river) => (deltaLoad[river] - deltaLeft[river]) * DeltaShare * SandMost * sand * sand * SandPer * SandPer; // cells × height

    // The waves of each direction round one river. Land cells take those of the sea beside them.
    static void WavesAround(float[] around, int river, int mouth, NativeArray<byte> sea, NativeArray<float> ways)
    {
        int at = river * SandWaves * SandWaves * WavePassJob.Ways, x0 = mouth % RiverW - SandWaves / 2, y0 = mouth / RiverW - SandWaves / 2;
        for (int j = 0; j < SandWaves; j++)
            for (int i = 0; i < SandWaves; i++)
                for (int r = 0, n = 0; r <= 3 && n == 0; r++)
                {
                    for (int y = y0 + j - r; y <= y0 + j + r; y++)
                        for (int x = x0 + i - r; x <= x0 + i + r; x++)
                        {
                            int c = y * RiverW + (x + RiverW) % RiverW;
                            if (y < 0 || y >= RiverH || sea[c] == 0) continue;
                            n++;
                            for (int d = 0; d < WavePassJob.Ways; d++) around[at + (d * SandWaves + j) * SandWaves + i] += ways[d * RiverW * RiverH + c];
                        }
                    if (n > 1) for (int d = 0; d < WavePassJob.Ways; d++) around[at + (d * SandWaves + j) * SandWaves + i] /= n;
                }
    }

    SandJob SandWork(int river)
    {
        const int n = SandSide;
        const float step = 1f / SandPerView;
        int mouth = deltaMouthSea[river], cx = mouth % RiverW - SandReach - SandMargin, cy = mouth / RiverW - SandReach - SandMargin;
        float x = cx / (float)RiverPerView, y = cy / (float)RiverPerView - LatitudeSpan;
        float[] heights = RiverHeights(x, y, n, n, step);
        ErodeHeights(heights, n, x + 0.5f * step, y + 0.5f * step, step);
        AddChannels(heights, n, x + 0.5f * step, y + 0.5f * step, step);
        for (int i = 0; i < heights.Length; i++) heights[i] -= threshold;

        var otherX = new List<double>(); // the other rivers
        var otherY = new List<double>();
        var otherPull = new List<double>();
        for (int k = 0; k < deltaMouthSea.Length; k++)
        {
            double pull = deltaLoad[k] - deltaLeft[k];
            if (k == river || !(pull > 0.0)) continue;
            int dx = deltaMouthSea[k] % RiverW - mouth % RiverW, dy = deltaMouthSea[k] / RiverW - mouth / RiverW;
            dx -= RiverW * Mathf.RoundToInt(dx / (float)RiverW);
            otherX.Add((SandReach + SandMargin + 0.5 + dx) * SandPer);
            otherY.Add((SandReach + SandMargin + 0.5 + dy) * SandPer);
            otherPull.Add(pull);
        }
        var mouthX = new List<float>();
        var mouthY = new List<float>();
        SandMouths(x, y, cx, cy, mouthX, mouthY);
        var energy = new float[SandWaves * SandWaves * WavePassJob.Ways];
        System.Array.Copy(waveField.around, river * energy.Length, energy, 0, energy.Length);
        return new SandJob
        {
            heights = In(heights), otherX = In(otherX.ToArray()), otherY = In(otherY.ToArray()), otherPull = In(otherPull.ToArray()), mouthX = In(mouthX.ToArray()), mouthY = In(mouthY.ToArray()),
            energy = In(energy), cover = Out<float>(SandCore * SandCore), totals = new NativeArray<double>(SandJob.Totals, Allocator.TempJob), probe = new NativeArray<int>(1, Allocator.TempJob),
            n = n, core = SandCore, per = SandPer, energyW = SandWaves, worldX = cx * SandPer, worldY = cy * SandPer, worldW = RiverW * SandPer,
            pull = deltaLoad[river] - deltaLeft[river], budget = SandOf(river), salt = (uint)seed, uneven = 1.0
        };
    }

    // Where the rivers of the near pictures reach the sea, in cells of the window: the ends of the arms, and the planet's rivers without arms.
    void SandMouths(float x, float y, int cx, int cy, List<float> mouthX, List<float> mouthY)
    {
        const float across = SandAcross / (float)RiverPerView, scale = SandPer / (float)ChannelPer;
        foreach (var (net, shift) in EnsureChannels(x, y, across, across))
        {
            float left = (net.x0 / (float)RiverPerView + shift - x) * SandPerView, low = (net.y0 - cy) * SandPer;
            for (int e = 0; e < net.b.Length; e++)
            {
                if (net.first[net.b[e]] >= 0) continue;
                mouthX.Add(left + scale * net.x[net.b[e]]);
                mouthY.Add(low + scale * net.y[net.b[e]]);
            }
        }
        bool arms = ChannelsOn;
        RiverNodes(cx, cy, SandAcross, SandAcross, true);
        for (int j = 0; j < SandAcross; j++)
            for (int i = 0; i < SandAcross; i++)
            {
                if (cy + j < 0 || cy + j >= RiverH) continue;
                int c = (cy + j) * RiverW + ((cx + i) % RiverW + RiverW) % RiverW, d = rivers.dir[c];
                if (d < 0 || rivers.flow[c] * CellFlow < FineRiverFrom || arms && UnderChannels(c)) continue;
                int to = RiverNext(c), bi = i + RiverFlowJob.Dx(d), bj = j + RiverFlowJob.Dy(d);
                if (to < 0 || rivers.dir[to] >= 0 || rivers.lake[to] >= 0 || bi < 0 || bj < 0 || bi >= SandAcross || bj >= SandAcross) continue;
                mouthX.Add((nodeX[bj * SandAcross + bi] - x) * SandPerView);
                mouthY.Add((nodeY[bj * SandAcross + bi] - y) * SandPerView);
            }
    }

    // The rivers whose sand can be in a rectangle of the world, with how far each is moved to be beside it.
    List<(int river, float shift)> SandNear(float x, float y, float across, float up)
    {
        var found = new List<(int river, float shift)>();
        const float side = (2 * SandReach + 1) / (float)RiverPerView;
        for (int k = 0; k < deltaMouthSea.Length; k++)
        {
            if (!(SandOf(k) > 0.0)) continue;
            float left = (deltaMouthSea[k] % RiverW - SandReach) / (float)RiverPerView, low = (deltaMouthSea[k] / RiverW - SandReach) / (float)RiverPerView - LatitudeSpan;
            if (low > y + up || low + side < y) continue;
            float shift = PlanetPeriod * Mathf.Floor((x + across - left) / PlanetPeriod);
            if (left + shift + side < x) continue;
            found.Add((k, shift));
        }
        return found;
    }

    // Makes the coasts that are missing, some at once, one thread each.
    void EnsureSand(List<(int river, float shift)> near)
    {
        string key = SandKey();
        if (sandKey != key) { sandCoasts.Clear(); sandKey = key; }
        var missing = new List<int>();
        foreach (var (river, _) in near) if (!sandCoasts.ContainsKey(river)) missing.Add(river);
        if (missing.Count == 0) return;
        if (sandCoasts.Count + missing.Count > SandKept) // only those asked for now stay
        {
            var wanted = new HashSet<int>();
            foreach (var (river, _) in near) wanted.Add(river);
            foreach (int river in new List<int>(sandCoasts.Keys)) if (!wanted.Contains(river)) sandCoasts.Remove(river);
        }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        sandJobMs = 0f;
        int together = SystemInfo.processorCount > 8 ? 16 : 6; // each works on some 20 MB
        for (int from = 0; from < missing.Count; from += together)
        {
            var jobs = new List<SandJob>();
            try
            {
                for (int k = from; k < Mathf.Min(missing.Count, from + together); k++) jobs.Add(SandWork(missing[k]));
                var jobWatch = System.Diagnostics.Stopwatch.StartNew();
                if (useBurst)
                {
                    var handles = new NativeArray<JobHandle>(jobs.Count, Allocator.Temp);
                    for (int k = 0; k < jobs.Count; k++) handles[k] = jobs[k].Schedule();
                    JobHandle.CompleteAll(handles);
                    handles.Dispose();
                }
                else foreach (var job in jobs) job.Execute();
                sandJobMs += (float)jobWatch.Elapsed.TotalMilliseconds;
                sandState = !useBurst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                          : jobs[0].probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
                for (int k = 0; k < jobs.Count; k++)
                {
                    int river = missing[from + k];
                    sandCoasts[river] = new SandCoast
                    {
                        x0 = deltaMouthSea[river] % RiverW - SandReach, y0 = deltaMouthSea[river] / RiverW - SandReach, cover = jobs[k].cover.ToArray(), totals = jobs[k].totals.ToArray()
                    };
                }
            }
            finally { foreach (var job in jobs) job.Dispose(); }
        }
        sandMade = missing.Count;
        sandMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    float[] bigSand; // of the near picture: from 0.5 on there is sand, where there was sea; null = none

    // The sand on a w-wide grid of heights whose first point is (x, y). Returns how much of each point is covered.
    float[] AddSand(float[] heights, float[] raw, int w, float x, float y, float step)
    {
        if (!SandOn) return null;
        EnsureRivers();
        EnsureDeltas();
        EnsureWaves();
        if (ChannelsOn) EnsureChannelNets();
        int rows = heights.Length / w;
        var near = SandNear(x, y, w * step, rows * step);
        if (near.Count == 0) return null;
        EnsureSand(near);
        using NativeArray<float> cover = new NativeArray<float>(heights.Length, Allocator.TempJob), was = In(heights), now = Out<float>(heights.Length);
        foreach (var (river, shift) in near)
        {
            var coast = sandCoasts[river];
            using NativeArray<float> from = In(coast.cover);
            Rows(new SandReadJob
            {
                cover = cover, from = from, w = w, gridW = SandCore, step = (double)step * SandPerView,
                originX = ((double)x - shift) * SandPerView - coast.x0 * SandPer, originY = ((double)y + LatitudeSpan) * SandPerView - coast.y0 * SandPer
            }, rows, useBurst);
        }
        Rows(new SandLayJob { cover = cover, heights = was, result = now, w = w, sea = threshold }, rows, useBurst);
        if (raw != null) for (int i = 0; i < raw.Length; i++) raw[i] += now[i] - heights[i]; // Worn is about the rivers
        now.CopyTo(heights);
        return cover.ToArray();
    }

    static readonly Color32 SandWet = Hex("C9AE78"), SandDry = Hex("F0DCA0");

    void PaintSand(Color32[] pixels)
    {
        if (bigSand == null) return;
        for (int i = 0; i < pixels.Length; i++)
            if (bigSand[i] >= 0.5f) pixels[i] = Color32.Lerp(SandWet, SandDry, Mathf.Clamp01((bigSand[i] - 0.5f) * 6f));
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float sandWaiting;
    bool sandHeld;

    void SandSlider()
    {
        if (!sandHeld) sandWaiting = sand;
        bool before = GUI.changed, enabled = GUI.enabled;
        GUI.changed = false;
        GUI.enabled = enabled && deltas > 0f && waves > 0f && erosionAge > 0f;
        sandWaiting = R2(Slider("Sand", sandWaiting, 0f, 1f, "0.00",
            "How much of what the waves take from the rivers is sand that stays by the coast. Low = beaches by the mouths and loose spits. High = long bars that close lagoons; then what is left fills the corners of the bays. 0 = all of it is lost in the sea. It only adds land. Only in the pictures closer than the view; nothing else changes. Needs Deltas and Waves. Applied when you let go."));
        GUI.enabled = enabled;
        if (GUI.changed) sandHeld = true;
        GUI.changed = before;
        if (!sandHeld || GUIUtility.hotControl != 0) return;
        sandHeld = false;
        if (sand == sandWaiting) return;
        sand = sandWaiting;
        GUI.changed = true;
    }

    static double SandKm2 => (double)RiverCellKm / SandPer * RiverCellKm / SandPer;

    string SandSummary()
    {
        if (!SandOn) return "";
        if (sandCoasts.Count == 0) return $"sand {F(sand)}: shown in the pictures closer than the view, where the waves take sand from a river";
        double cells = 0.0, lagoon = 0.0, asked = 0.0, left = 0.0;
        foreach (var coast in sandCoasts.Values)
        {
            cells += coast.totals[SandJob.TotalCells];
            lagoon += coast.totals[SandJob.TotalLagoon];
            asked += coast.totals[SandJob.TotalAsked];
            left += coast.totals[SandJob.TotalLeft];
        }
        return $"sand {F(sand)}: {sandCoasts.Count} rivers looked at: {cells * SandKm2:0} km² of sand and {lagoon * SandKm2:0} km² of lagoons; {(asked > 0.0 ? 100.0 * left / asked : 0.0):0}% of the sand found no place and goes to deep water; " +
               $"the last {sandMade} new in {sandMs:0} ms, {sandJobMs:0} of them laying ({GridNoiseJob<Simplex2D<Simplex>>.StateName(sandState)})";
    }

    // Burst check, sand: the rivers with most of it in plain C# and with Burst; that the sand laid is the sand spent; that it only adds;
    // that a straight coast with the waves head on stays straight; and a window against the same one moved a quarter.
    string SandCheck()
    {
        if (!SandOn) return "";
        EnsureRivers();
        EnsureDeltas();
        EnsureWaves();
        if (ChannelsOn) EnsureChannelNets();
        var most = new List<int>();
        for (int k = 0; k < deltaMouthSea.Length; k++) if (SandOf(k) > 0.0) most.Add(k);
        int all = most.Count;
        most.Sort((a, b) => SandOf(a) != SandOf(b) ? SandOf(b).CompareTo(SandOf(a)) : a.CompareTo(b));
        if (most.Count > 8) most.RemoveRange(8, most.Count - 8);
        int differ = 0, totals = 0, loose = 0;
        double managedMs = 0.0, burstMs = 0.0, worst = 0.0, farthest = 0.0, cells = 0.0, lagoon = 0.0;
        var watch = new System.Diagnostics.Stopwatch();
        foreach (int river in most)
        {
            SandJob a = SandWork(river), b = SandWork(river);
            try
            {
                watch.Restart();
                a.Execute();
                managedMs = System.Math.Max(managedMs, watch.Elapsed.TotalMilliseconds);
                watch.Restart();
                b.Schedule().Complete();
                burstMs = System.Math.Max(burstMs, watch.Elapsed.TotalMilliseconds);
                for (int i = 0; i < a.cover.Length; i++) if (a.cover[i] != b.cover[i]) differ++;
                for (int i = 0; i < SandJob.Totals; i++) if (a.totals[i] != b.totals[i]) totals++;
                double asked = b.totals[SandJob.TotalAsked];
                worst = System.Math.Max(worst, System.Math.Abs(asked - b.totals[SandJob.TotalLeft] - b.totals[SandJob.TotalLaid]) / asked);
                farthest = System.Math.Max(farthest, b.totals[SandJob.TotalFarthest]);
                cells += b.totals[SandJob.TotalCells];
                lagoon += b.totals[SandJob.TotalLagoon];
                loose += SandLoose(b);
            }
            finally { a.Dispose(); b.Dispose(); }
        }

        // The picture of 313 km in the middle of the view.
        int n = BigN, shift = n / 4, changed = 0, sunk = 0, moved1 = 0;
        const float step = NearScale / BigN;
        float x = FineX(offset.x + 0.375f) / (float)FinePerView, y = FineY(offset.y + 0.375f) / (float)FinePerView - LatitudeSpan;
        float[] Near(float left, bool laid)
        {
            float[] h = RiverHeights(left, y, n, n, step);
            ErodeHeights(h, n, left + 0.5f * step, y + 0.5f * step, step);
            AddChannels(h, n, left + 0.5f * step, y + 0.5f * step, step);
            if (laid) AddSand(h, null, n, left + 0.5f * step, y + 0.5f * step, step);
            return h;
        }
        float[] old = Near(x, false);
        sandCoasts.Clear();
        float[] here = Near(x, true);
        sandCoasts.Clear();
        float[] there = Near(x + shift * step, true);
        for (int i = 0; i < here.Length; i++)
        {
            if (i % n >= shift && Mathf.Abs(here[i] - there[i - shift]) > 1e-4f) changed++;
            if (here[i] < old[i]) sunk++;
            if (old[i] >= threshold && here[i] != old[i]) moved1++;
        }
        double km = (double)RiverCellKm / SandPer;
        return $"\nsand: the {most.Count} rivers with most of {all}: managed {managedMs:0} ms at most, Burst {burstMs:0} ms, {differ} cells and {totals} totals differ; neither laid nor left over {100.0 * worst:0.000}% (1% at most); " +
               $"{cells * SandKm2:0} km² of sand, {lagoon * SandKm2:0} km² of lagoons, at most {farthest * km:0.0} km from the old coast (40 at most), {loose} cells with no sand up to the land; {SandStraight()}; " +
               $"the 313 km window: points of old land that change {moved1}, points lowered {sunk}; moved a quarter, made again: {changed} change";
    }

    // Cells of sand from which one cannot get to the land over sand (a river's way out can be crossed).
    static int SandLoose(SandJob job)
    {
        const int core = SandCore, n = SandSide, edge = (n - core) / 2;
        var seen = new bool[core * core];
        var next = new Stack<int>();
        int all = 0, held = 0;
        bool Is(int x, int y) => job.cover[y * core + x] >= 0.5f && job.heights[(y + edge) * n + x + edge] < 0f;
        for (int y = 0; y < core; y++)
            for (int x = 0; x < core; x++)
            {
                if (!Is(x, y)) continue;
                all++;
                bool beside = false;
                for (int k = 0; k < 9; k++) beside |= job.heights[(y + edge + k / 3 - 1) * n + x + edge + k % 3 - 1] >= 0f;
                if (beside) { seen[y * core + x] = true; next.Push(y * core + x); }
            }
        while (next.Count > 0)
        {
            int i = next.Pop(), x = i % core, y = i / core;
            held++;
            for (int Y = Mathf.Max(0, y - SandJob.Gap); Y <= Mathf.Min(core - 1, y + SandJob.Gap); Y++)
                for (int X = Mathf.Max(0, x - SandJob.Gap); X <= Mathf.Min(core - 1, x + SandJob.Gap); X++)
                    if (!seen[Y * core + X] && Is(X, Y)) { seen[Y * core + X] = true; next.Push(Y * core + X); }
        }
        return all - held;
    }

    // A straight coast, a river in the middle and the waves head on: the sand has to go as far to both sides, with an even edge.
    static string SandStraight()
    {
        const int n = SandSide;
        var heights = new float[n * n];
        for (int i = 0; i < heights.Length; i++) heights[i] = 0.0005f * (n / 2 - i / n) - 0.0001f; // the land to the south
        var energy = new float[SandWaves * SandWaves * WavePassJob.Ways];
        for (int i = 0; i < SandWaves * SandWaves; i++) energy[12 * SandWaves * SandWaves + i] = 4f; // direction 12: to the south
        var job = new SandJob
        {
            heights = In(heights), otherX = In(new double[0]), otherY = In(new double[0]), otherPull = In(new double[0]), mouthX = In(new float[0]), mouthY = In(new float[0]), energy = In(energy),
            cover = Out<float>(SandCore * SandCore), totals = new NativeArray<double>(SandJob.Totals, Allocator.TempJob), probe = new NativeArray<int>(1, Allocator.TempJob),
            n = n, core = SandCore, per = SandPer, energyW = SandWaves, worldW = RiverW * SandPer, pull = 1.0, budget = 1.5, uneven = 0.0
        };
        try
        {
            job.Schedule().Complete();
            int left = SandCore, right = -1, low = int.MaxValue, high = 0;
            var thick = new int[SandCore];
            for (int i = 0; i < job.cover.Length; i++) if (job.cover[i] > 0f && i / SandCore >= SandCore / 2) thick[i % SandCore]++;
            for (int i = 0; i < SandCore; i++)
                if (thick[i] > 0) { left = Mathf.Min(left, i); right = Mathf.Max(right, i); }
            int quarter = (right - left) / 4;
            for (int i = left + quarter; right >= 0 && i <= right - quarter; i++) { low = Mathf.Min(low, thick[i]); high = Mathf.Max(high, thick[i]); }
            return $"straight coast, waves head on: {SandCore / 2 - left} and {right - SandCore / 2} cells to each side, {low} to {high} wide in the middle";
        }
        finally { job.Dispose(); }
    }
}
