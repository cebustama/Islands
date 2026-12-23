using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using static Islands.Noise;

// H3 (PL-14): the rivers of the near pictures wander over their plains, cut their own bends and leave oxbows and old courses behind.
// Design: Documentation~/planning/active/Hydrology_Module_Design.md §6. The work is MeanderJob (NoiseLab.MeandersJob).
//
// - A river of the planet grid is cut in stretches: from a spring or a meeting of rivers to the next one, the sea, a lake or a delta,
//   and at most MeanderLong cells. Each is worked out alone, from its own seed, with its two ends where they were. So the rivers still
//   meet where they met, and a picture that moves changes nothing.
// - It wanders on plains. On a slope, at the shore and in a lake it stays where the planet put it.
// - *Meanders* is how long it has been doing it: 0.5 is the same river as 1, at half its age. At 0, the same bits.
// - Only the near pictures read it. The gullies take the new course as their river. The arms of the deltas (Channels) wander too, each between its
//   split and the next one or the sea.
// - The bends are as large as the river: its width is 5 √Q m. One narrower than MeanderLeast gets the bends of that width, or they would
//   not be seen in any picture.
public partial class NoiseLab
{
    const int MeanderLong = 4;                                   // cells of the planet grid: 160 km
    const int MeanderPer = 16;                                   // points of the ground in one: 2.4 km
    // Steps of the river's life at Meanders 0 (just over it: at 0 nothing is made), 0.1 … 1: some 150 years of a river 200 m wide at the end, more for a wider one. Bends grow slowly
    // at first, then all at once, and then they cut themselves: with the time as the value, nothing moved up to 0.25 and little from 0.7 on.
    // Measured so that each tenth makes the rivers longer by the same: 1 + 2 × Meanders times as long, on average.
    static readonly int[] MeanderTimes = { 100, 142, 162, 177, 192, 210, 231, 256, 290, 334, 450 };
    int MeanderSteps
    {
        get
        {
            int v = Mathf.RoundToInt(100f * meanders), k = Mathf.Min(v / 10, 9), past = v - 10 * k; // whole numbers: the phone rounds otherwise
            return (MeanderTimes[k] * (10 - past) + MeanderTimes[k + 1] * past + 5) / 10;
        }
    }
    const double MeanderBelt = 8.0;                              // widths to each side in which it is free; it stops at twice that
    const double ArmBelt = 0.1;                                  // and at most, for an arm, in cells of the planet grid: 4 km, or it would cross the next arm
    const float MeanderLeast = 150f;                             // m
    const int ReachesKept = 400;

    [SerializeField, Range(0f, 1f)] float meanders = 0f;         // 0 = off: the same bits as before H3

    class Reach
    {
        public int[] cells;                                      // of the planet grid, down the river; null = an arm of a delta:
        public double[] lineX, lineY;                            // its points, in cells from (x0, y0)
        public uint salt;
        public bool spring, open, arms;                          // begins at its first cell; ends at the last one (the sea, a lake); ends where the arms of a delta begin
        public int x0, y0, w, h;                                 // the cells its course can touch; x0 may be under 0
        public bool ready;
        public float[] x, y, u, loopX, loopY, oldX, oldY;        // cells of the planet grid from (x0, y0)
        public int[] loopEnd, loopStep, oldEnd;
        public float[] water, level;                             // m³/s and height of the water at each whole u
        public double[] totals;
        public int used;
        public float[] bedX, bedY;                               // PL-14, the inside of the river (NoiseLab.RiverBed): its course, and at each point
        public double[] bedQ, bedC, bedP, bedTight;              // its water, the curvature it feels, the riffles passed and how tight it turns
        public double[] bedNarrow, bedGorges;                    // R1 (NoiseLab.Narrows): its width against 5 √Q, and per place where a gorge begins and how narrow it is; null = not asked
        public float[] bedBlocks, oldBlocks, loopBlocks;         // the boxes its points fit in, by blocks
    }

    readonly List<Reach> reaches = new List<Reach>();
    bool[] inReach;                                              // per cell of the planet grid: its river is one of these, and not a line of DrawRivers
    string reachKey;
    int reachMade, reachState, reachClock;
    float reachMs, reachJobMs;

    bool MeandersOn => meanders > 0f && RiversAvailable;

    // After EnsureRivers (and EnsureChannelNets, with Channels).
    string MeanderKey() => MeandersOn ? $"|me{F(meanders)}|{riverFlowKey}|{F(threshold)}{ChannelKey()}" : "";

    bool RiverDrawn(int c) // does DrawRivers draw a line from here to the next cell?
    {
        if (rivers.dir[c] < 0 || rivers.flow[c] * CellFlow < FineRiverFrom || ChannelsOn && channelOwner[c] >= 0) return false;
        int id = rivers.lake[c], to = RiverNext(c);
        return to >= 0 && !(id >= 0 && !rivers.closed[id] && rivers.lake[to] == id);
    }

    // All the rivers of the planet cut in stretches. Only their cells: each course is worked out when a picture asks for it.
    void EnsureReaches()
    {
        EnsureRivers();
        if (ChannelsOn) EnsureChannelNets();
        string key = MeandersOn ? MeanderKey() : $"|{riverFlowKey}|{F(threshold)}{ChannelKey()}"; // H5d reads them with Meanders at 0 too
        if (reachKey == key) return;
        reaches.Clear();
        if (ChannelsOn) foreach (var net in channelNets) net.arms = null; // the arms of the deltas wander too, and their nets are kept
        int cells = RiverW * RiverH;
        var drawn = new bool[cells];
        var above = new byte[cells];
        inReach = new bool[cells];
        for (int c = 0; c < cells; c++)
        {
            if (!(drawn[c] = RiverDrawn(c))) continue;
            above[RiverNext(c)]++;
        }
        for (int c = 0; c < cells; c++)
        {
            if (!drawn[c] || above[c] == 1) continue; // a river begins at a spring, or after a meeting
            bool spring = above[c] == 0;
            for (int from = c; from >= 0;)
            {
                var path = new List<int> { from };
                int at = from, last = -1;
                bool open = false, arms = false;
                while (true)
                {
                    inReach[at] = true;
                    int to = RiverNext(at);
                    if (ChannelsOn && channelOwner[to] >= 0 && !drawn[to]) { arms = true; path.Add(to); break; }
                    path.Add(to);
                    if (!drawn[to]) { open = true; break; }
                    if (above[to] != 1) break;
                    if (path.Count > MeanderLong) { last = to; break; }
                    at = to;
                }
                var r = new Reach { cells = path.ToArray(), spring = spring, open = open, arms = arms };
                int x = from % RiverW, x1 = x, y0 = from / RiverW, y1 = y0;
                r.x0 = x;
                for (int k = 0; k < r.cells.Length; k++)
                {
                    if (k > 0) x += RiverFlowJob.Dx(rivers.dir[r.cells[k - 1]]);
                    r.x0 = Mathf.Min(r.x0, x);
                    x1 = Mathf.Max(x1, x);
                    y0 = Mathf.Min(y0, r.cells[k] / RiverW);
                    y1 = Mathf.Max(y1, r.cells[k] / RiverW);
                }
                int end = r.cells[r.cells.Length - 1]; // its line goes on to halfway to the next
                if (!open && !arms)
                {
                    int d = rivers.dir[end];
                    r.x0 = Mathf.Min(r.x0, x + RiverFlowJob.Dx(d));
                    x1 = Mathf.Max(x1, x + RiverFlowJob.Dx(d));
                    y0 = Mathf.Min(y0, end / RiverW + RiverFlowJob.Dy(d));
                    y1 = Mathf.Max(y1, end / RiverW + RiverFlowJob.Dy(d));
                }
                r.x0 -= 1;
                r.y0 = Mathf.Max(0, y0 - 1);
                r.w = x1 + 2 - r.x0;
                r.h = Mathf.Min(RiverH, y1 + 2) - r.y0;
                reaches.Add(r);
                from = last;
                spring = false;
            }
        }
        reachKey = key;
    }

    // The arms of one delta, from split to split.
    List<Reach> ArmReaches(ChannelNet net, int id)
    {
        var found = new List<Reach>();
        int points = net.x.Length;
        var comes = new int[points];
        for (int e = 0; e < net.b.Length; e++) comes[net.b[e]]++;
        bool Goes(int p) => comes[p] == 1 && net.first[p] >= 0 && net.then[net.first[p]] < 0; // one in and one out: the arm goes on
        for (int e = 0; e < net.a.Length; e++)
        {
            if (Goes(net.a[e])) continue;
            var x = new List<double> { net.x[net.a[e]] };
            var y = new List<double> { net.y[net.a[e]] };
            var water = new List<float> { net.water[e] };
            bool reachesSea;
            for (int at = e; ; at = net.first[net.b[at]])
            {
                x.Add(net.x[net.b[at]]);
                y.Add(net.y[net.b[at]]);
                water.Add(net.water[at]);
                reachesSea = net.first[net.b[at]] < 0;
                if (!Goes(net.b[at])) break;
            }
            double x0 = double.MaxValue, x1 = double.MinValue, y0 = double.MaxValue, y1 = double.MinValue;
            for (int k = 0; k < x.Count; k++)
            {
                x[k] = x[k] / ChannelPer + net.x0;
                y[k] = y[k] / ChannelPer + net.y0;
                x0 = System.Math.Min(x0, x[k]); x1 = System.Math.Max(x1, x[k]);
                y0 = System.Math.Min(y0, y[k]); y1 = System.Math.Max(y1, y[k]);
            }
            var r = new Reach { x0 = (int)System.Math.Floor(x0) - 1, y0 = Mathf.Max(0, (int)System.Math.Floor(y0) - 1), water = water.ToArray(), level = new float[x.Count], salt = (uint)(id * 4096 + e) ^ 0xA5A5u };
            r.w = (int)System.Math.Floor(x1) + 2 - r.x0;
            r.h = Mathf.Min(RiverH, (int)System.Math.Floor(y1) + 2) - r.y0;
            for (int k = 0; k < x.Count; k++) { x[k] -= r.x0; y[k] -= r.y0; }
            r.lineX = x.ToArray();
            r.lineY = y.ToArray();
            r.open = reachesSea;
            found.Add(r);
        }
        return found;
    }

    MeanderJob MeanderWork(Reach r)
    {
        const float cell = 1f / RiverPerView, step = cell / MeanderPer;
        float x = r.x0 * cell, y = r.y0 * cell - LatitudeSpan;
        int w = r.w * MeanderPer, h = r.h * MeanderPer;
        float[] heights = RiverHeights(x, y, w, h, step);
        ErodeHeights(heights, w, x + 0.5f * step, y + 0.5f * step, step);
        if (r.lineX != null) AddChannels(heights, w, x + 0.5f * step, y + 0.5f * step, step); // its own coast
        for (int i = 0; i < heights.Length; i++) heights[i] -= threshold;
        var still = new byte[r.w * r.h];
        for (int j = 0; j < r.h; j++)
            for (int i = 0; i < r.w; i++)
                if (rivers.lake[(r.y0 + j) * RiverW + ((r.x0 + i) % RiverW + RiverW) % RiverW] >= 0) still[j * r.w + i] = 1;

        if (r.lineX != null)
        {
            var along = new double[r.lineX.Length];
            for (int k = 0; k < along.Length; k++) along[k] = k;
            return MeanderOf(r, r.lineX, r.lineY, along, heights, still, w, h);
        }

        var px = new List<double>();
        var py = new List<double>();
        var pu = new List<double>();
        PlanetLine(r, px, py, pu);
        return MeanderOf(r, px.ToArray(), py.ToArray(), pu.ToArray(), heights, still, w, h);
    }

    // The line of DrawRivers: from halfway to halfway, bent at the point of each cell. With it, the water and the level of the stretch.
    void PlanetLine(Reach r, List<double> px, List<double> py, List<double> pu)
    {
        float x = r.x0 * (1f / RiverPerView), y = r.y0 * (1f / RiverPerView) - LatitudeSpan;
        RiverNodes(r.x0, r.y0, r.w, r.h, true);
        int count = r.cells.Length, cx = r.cells[0] % RiverW - r.x0;
        cx -= RiverW * Mathf.FloorToInt(cx / (float)RiverW);
        var nx = new List<double>();
        var ny = new List<double>();
        void Node(int at, int c)
        {
            int k = (c / RiverW - r.y0) * r.w + at;
            nx.Add(((double)nodeX[k] - x) * RiverPerView);
            ny.Add(((double)nodeY[k] - y) * RiverPerView);
        }
        Node(cx, r.cells[0]);
        for (int k = 1; k < count; k++) { cx += RiverFlowJob.Dx(rivers.dir[r.cells[k - 1]]); Node(cx, r.cells[k]); }
        int lastCell = r.cells[count - 1];
        if (!r.open && !r.arms) { cx += RiverFlowJob.Dx(rivers.dir[lastCell]); Node(cx, RiverNext(lastCell)); }
        void Bend(double ax, double ay, double bx, double by, double ex, double ey, double u0, double u1)
        {
            const int parts = 12;
            for (int s = px.Count == 0 ? 0 : 1; s <= parts; s++)
            {
                double t = (double)s / parts, q = 1.0 - t;
                px.Add(q * q * ax + 2.0 * q * t * bx + t * t * ex);
                py.Add(q * q * ay + 2.0 * q * t * by + t * t * ey);
                pu.Add(u0 + t * (u1 - u0));
            }
        }
        double Mid(List<double> v, int k) => 0.5 * (v[k] + v[k + 1]);
        if (r.spring) Bend(nx[0], ny[0], 0.5 * (nx[0] + Mid(nx, 0)), 0.5 * (ny[0] + Mid(ny, 0)), Mid(nx, 0), Mid(ny, 0), 0.0, 0.5);
        for (int k = 1; k + 1 < nx.Count; k++) Bend(Mid(nx, k - 1), Mid(ny, k - 1), nx[k], ny[k], Mid(nx, k), Mid(ny, k), k - 0.5, k + 0.5);
        if (r.open) // the sea or a lake: to its point
        {
            int k = nx.Count - 1;
            Bend(Mid(nx, k - 1), Mid(ny, k - 1), 0.5 * (Mid(nx, k - 1) + nx[k]), 0.5 * (Mid(ny, k - 1) + ny[k]), nx[k], ny[k], k - 0.5, k);
        }
        if (px.Count < 2) // between two meetings in a row, or at a delta: nothing between its ends
        {
            px.Clear(); py.Clear(); pu.Clear();
            for (int s = 0; s < 2; s++) { px.Add(Mid(nx, 0)); py.Add(Mid(ny, 0)); pu.Add(0.5); }
        }
        r.water = new float[nx.Count];
        r.level = new float[nx.Count];
        for (int k = 0; k < nx.Count; k++)
        {
            int c = k < count ? r.cells[k] : RiverNext(lastCell);
            bool runs = k < count - (r.open || r.arms ? 1 : 0);
            r.water[k] = runs ? rivers.flow[c] * CellFlow : r.water[k - 1];
            r.level[k] = Mathf.Max(0f, rivers.filled[c]);
        }
        r.salt = (uint)r.cells[0];
    }

    // The line of a stretch that has not wandered, as it is drawn: of a river, or of an arm (see ChannelCurves). From (x0, y0).
    void ReachLine(Reach r, List<float> x, List<float> y)
    {
        if (r.lineX == null)
        {
            var px = new List<double>();
            var py = new List<double>();
            PlanetLine(r, px, py, new List<double>());
            foreach (double v in px) x.Add((float)v);
            foreach (double v in py) y.Add((float)v);
            return;
        }
        Vector2 P(int i) => new Vector2((float)r.lineX[i], (float)r.lineY[i]);
        Vector2 a = P(0);
        x.Add(a.x);
        y.Add(a.y);
        for (int i = 1; i < r.lineX.Length; i++)
        {
            Vector2 b = P(i), c = i + 1 < r.lineX.Length ? 0.5f * (b + P(i + 1)) : b;
            for (int s = 1; s <= 8; s++)
            {
                float t = s / 8f, q = 1f - t;
                Vector2 p = q * q * a + 2f * q * t * b + t * t * c;
                x.Add(p.x);
                y.Add(p.y);
            }
            a = c;
        }
    }

    MeanderJob MeanderOf(Reach r, double[] px, double[] py, double[] pu, float[] heights, byte[] still, int w, int h)
    {
        float widest = 0f;
        foreach (float q in r.water) widest = Mathf.Max(widest, q);
        double width = Mathf.Max(MeanderLeast, RiverMetres(widest)) / (1000.0 * RiverCellKm), belt = MeanderBelt * width;
        return new MeanderJob
        {
            startX = In(px), startY = In(py), startU = In(pu), heights = In(heights), still = In(still),
            x = new NativeList<float>(4096, Allocator.TempJob), y = new NativeList<float>(4096, Allocator.TempJob), u = new NativeList<float>(4096, Allocator.TempJob),
            loopX = new NativeList<float>(4096, Allocator.TempJob), loopY = new NativeList<float>(4096, Allocator.TempJob),
            loopEnd = new NativeList<int>(64, Allocator.TempJob), loopStep = new NativeList<int>(64, Allocator.TempJob),
            oldX = new NativeList<float>(4096, Allocator.TempJob), oldY = new NativeList<float>(4096, Allocator.TempJob), oldEnd = new NativeList<int>(32, Allocator.TempJob),
            totals = new NativeArray<double>(MeanderJob.Totals, Allocator.TempJob), probe = new NativeArray<int>(1, Allocator.TempJob),
            w = w, h = h, per = MeanderPer, steps = MeanderSteps, width = width, belt = r.lineX != null ? System.Math.Min(ArmBelt, belt) : belt,
            salt = (uint)seed * 31u + r.salt
        };
    }

    static void TakeReach(Reach r, MeanderJob job)
    {
        r.x = job.x.AsArray().ToArray();
        r.y = job.y.AsArray().ToArray();
        r.u = job.u.AsArray().ToArray();
        r.loopX = job.loopX.AsArray().ToArray();
        r.loopY = job.loopY.AsArray().ToArray();
        r.loopEnd = job.loopEnd.AsArray().ToArray();
        r.loopStep = job.loopStep.AsArray().ToArray();
        r.oldX = job.oldX.AsArray().ToArray();
        r.oldY = job.oldY.AsArray().ToArray();
        r.oldEnd = job.oldEnd.AsArray().ToArray();
        r.totals = job.totals.ToArray();
        r.bedQ = null;
        r.bedNarrow = null;
        r.ready = true;
    }

    // The stretches a rectangle of the world touches, making those that are missing, with how far each is moved to be beside it.
    List<(Reach reach, float shift)> ReachesNear(float x, float y, float across, float up)
    {
        var found = new List<(Reach reach, float shift)>();
        if (!MeandersOn) return found;
        EnsureReaches();
        reachClock++;
        var missing = new List<Reach>();
        foreach (var r in reaches)
        {
            float low = r.y0 / (float)RiverPerView - LatitudeSpan;
            if (low > y + up || low + r.h / (float)RiverPerView < y) continue;
            float left = r.x0 / (float)RiverPerView, shift = PlanetPeriod * Mathf.Floor((x + across - left) / PlanetPeriod);
            if (left + shift + r.w / (float)RiverPerView < x) continue;
            r.used = reachClock;
            found.Add((r, shift));
            if (!r.ready) missing.Add(r);
        }
        foreach (var (net, shift) in EnsureChannels(x, y, across, up))
        {
            net.arms ??= ArmReaches(net, channelNets.IndexOf(net));
            foreach (var r in net.arms)
            {
                float left = r.x0 / (float)RiverPerView + shift, low = r.y0 / (float)RiverPerView - LatitudeSpan;
                if (low > y + up || low + r.h / (float)RiverPerView < y || left > x + across || left + r.w / (float)RiverPerView < x) continue;
                found.Add((r, shift));
                if (!r.ready) missing.Add(r);
            }
        }
        if (missing.Count > 0) MakeReaches(missing, useBurst);
        return found;
    }

    void MakeReaches(List<Reach> missing, bool burst)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        reachJobMs = 0f;
        const int together = 64;
        for (int from = 0; from < missing.Count; from += together)
        {
            var jobs = new List<MeanderJob>();
            try
            {
                for (int k = from; k < Mathf.Min(missing.Count, from + together); k++) jobs.Add(MeanderWork(missing[k]));
                var jobWatch = System.Diagnostics.Stopwatch.StartNew();
                if (burst)
                {
                    var handles = new NativeArray<JobHandle>(jobs.Count, Allocator.Temp);
                    for (int k = 0; k < jobs.Count; k++) handles[k] = jobs[k].Schedule();
                    JobHandle.CompleteAll(handles);
                    handles.Dispose();
                }
                else foreach (var job in jobs) job.Execute();
                reachJobMs += (float)jobWatch.Elapsed.TotalMilliseconds;
                reachState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                           : jobs[0].probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
                for (int k = 0; k < jobs.Count; k++) TakeReach(missing[from + k], jobs[k]);
            }
            finally { foreach (var job in jobs) job.Dispose(); }
        }
        int ready = 0;
        foreach (var r in reaches) if (r.ready) ready++;
        if (ready > ReachesKept) // only those asked for now stay
            foreach (var r in reaches)
                if (r.ready && r.used < reachClock) { r.ready = false; r.x = r.y = r.u = r.loopX = r.loopY = r.oldX = r.oldY = r.bedX = r.bedY = null; r.bedQ = null; r.bedNarrow = null; }
        reachMade = missing.Count;
        reachMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    static float At(float[] v, float u)
    {
        int k = Mathf.Clamp((int)u, 0, v.Length - 1);
        return Mathf.Lerp(v[k], v[Mathf.Min(k + 1, v.Length - 1)], u - k);
    }

    // A round brush along a line of points, with what it leaves kept where it is more. Each stretch between two points at once, from the
    // distance to it: stamping the brush every 0.4 pixels painted the wide bands of 20 km some twenty times over.
    //
    // Only the pixels that can change are visited (2026-12-17; a wide band took 70 to 145 ms of a picture). On each row, those the
    // brush reaches; and not those the stretch before left at full strength, which are all within its reach less one pixel of the
    // point where it ended and this one begins. What is left is a crescent: the work goes with the width of the brush and not with
    // its square. The same bits as visiting them all.
    // widest: no brush of this line is wider, in pixels. A course is thousands of points and most are off the picture: with it they
    // are passed over before anything is asked of them (129,000 points of old courses took 60 ms of a picture that showed a few hundred).
    // backwards: from the last stretch to the first. What is kept is the most, so the order changes nothing; where the brush grows
    // stronger along the line, going back lets each stretch find the pixels around its end done.
    static void Trace(float[] cover, int n, int rows, float[] x, float[] y, int from, int to, Vector2 origin, float scale, System.Func<int, Vector2> brush, float widest = float.PositiveInfinity, bool backwards = false)
    {
        float doneReach = 0f, doneStrength = -1f; // of the stretch drawn before this one
        float far = 0.5f * widest + 2f, ox = origin.x, oy = origin.y;
        for (int step = 0; step < to - from; step++)
        {
            int i = backwards ? to - 1 - step : from + step, j = i > from ? i - 1 : i;
            if (i == from && to - from > 1) continue;
            float pX = ox + scale * x[i], pY = oy + scale * y[i], ax = ox + scale * x[j], ay = oy + scale * y[j], ex = pX - ax, ey = pY - ay;
            if ((ax < -far && pX < -far) || (ax > n + far && pX > n + far) || (ay < -far && pY < -far) || (ay > rows + far && pY > rows + far)) { doneStrength = -1f; continue; }
            float sharedX = backwards ? pX : ax, sharedY = backwards ? pY : ay; // the point this stretch has in common with the one before
            var p = new Vector2(pX, pY);
            Vector2 b = brush(i); // width in pixels, strength
            float radius = 0.5f * b.x, long2 = ex * ex + ey * ey, per = long2 > 0f ? 1f / long2 : 0f, reach = radius + 0.5f;
            float lowX = Mathf.Min(ax, p.x), highX = Mathf.Max(ax, p.x), lowY = Mathf.Min(ay, p.y), highY = Mathf.Max(ay, p.y);
            int px0 = Mathf.Max(0, Mathf.FloorToInt(lowX - radius - 1f)), px1 = Mathf.Min(n - 1, Mathf.CeilToInt(highX + radius));
            int py0 = Mathf.Max(0, Mathf.FloorToInt(lowY - radius - 1f)), py1 = Mathf.Min(rows - 1, Mathf.CeilToInt(highY + radius));
            float inner = doneStrength >= b.y ? doneReach - 1.01f : 0f; // around the shared point, already at this strength or more
            doneReach = reach;
            doneStrength = b.y;
            if (px0 > px1 || py0 > py1) { doneStrength = -1f; continue; } // off the picture: nothing left around its end
            for (int yy = py0; yy <= py1; yy++)
            {
                // The part of the stretch this row can be near: where it is no more than the reach above or below.
                float cy = yy + 0.5f, fromX = lowX, toX = highX, most = reach + 0.01f;
                if (cy < lowY - most || cy > highY + most) continue;
                if (ey > 1e-6f || ey < -1e-6f)
                {
                    float t0 = (cy - most - ay) / ey, t1 = (cy + most - ay) / ey;
                    if (t0 > t1) { float swap = t0; t0 = t1; t1 = swap; }
                    t0 = t0 < 0f ? 0f : t0;
                    t1 = t1 > 1f ? 1f : t1;
                    if (t0 > t1) continue;
                    float x0 = ax + t0 * ex, x1 = ax + t1 * ex;
                    fromX = (x0 < x1 ? x0 : x1) - 1f;
                    toX = (x0 < x1 ? x1 : x0) + 1f;
                }
                int first = Mathf.Max(px0, Mathf.FloorToInt(fromX - reach - 1.5f)), last = Mathf.Min(px1, Mathf.CeilToInt(toX + reach + 0.5f));
                int skipFrom = last + 1, skipTo = last;
                if (inner > 0f)
                {
                    float away = cy - sharedY, chord2 = inner * inner - away * away;
                    if (chord2 > 0f)
                    {
                        float chord = (float)System.Math.Sqrt(chord2);
                        int s0 = Mathf.CeilToInt(sharedX - chord - 0.49f), s1 = Mathf.FloorToInt(sharedX + chord - 0.51f);
                        if (s1 >= s0) { skipFrom = s0; skipTo = s1; }
                    }
                }
                for (int xx = first, at = yy * n + first; xx <= last; xx++, at++)
                {
                    if (xx == skipFrom || (xx == first && xx > skipFrom && xx <= skipTo))
                    {
                        at += skipTo - xx;
                        xx = skipTo;
                        continue;
                    }
                    if (cover[at] >= b.y) continue; // it cannot leave more
                    float dx = xx + 0.5f - ax, dy = cy - ay, t = (dx * ex + dy * ey) * per;
                    t = t < 0f ? 0f : t > 1f ? 1f : t;
                    dx -= t * ex;
                    dy -= t * ey;
                    float d2 = dx * dx + dy * dy;
                    if (d2 >= reach * reach) continue;
                    float k = reach - (float)System.Math.Sqrt(d2);
                    k = k < 1f ? b.y * k : b.y;
                    if (k > cover[at]) cover[at] = k;
                }
            }
        }
    }

    // The rivers of a near picture that have wandered, over the cover of DrawRivers.
    void DrawMeanders(float[] cover, int n, int rows, float x0, float y0, float span, float from)
    {
        if (coverLeavesBeds) return; // PL-14: the cells make these rivers themselves (NoiseLab.RiverBed)
        float pixels = n / span, scale = pixels / RiverPerView;
        foreach (var (r, shift) in ReachesNear(x0, y0, span, span * rows / n))
        {
            float most = 0f;
            foreach (float q in r.water) most = Mathf.Max(most, q);
            Trace(cover, n, rows, r.x, r.y, 0, r.x.Length, new Vector2((r.x0 / (float)RiverPerView + shift - x0) * pixels, (r.y0 / (float)RiverPerView - LatitudeSpan - y0) * pixels), scale, i =>
            {
                float water = At(r.water, r.u[i]);
                return new Vector2(RiverPixels(water, from, n, span), water < from ? 0f : RiverAlpha(water / from));
            }, RiverPixels(most, from, n, span));
        }
    }

    // For the gullies: the new course is the river, with the height of the planet's.
    void FineMeanders(FineInput t, int left, int low)
    {
        const float side = FineSide / (float)FinePerView;
        foreach (var (r, shift) in ReachesNear(left / (float)FinePerView, low / (float)FinePerView - LatitudeSpan, side, side))
        {
            double x = ((double)r.x0 / RiverPerView + shift) * FinePerView - left, y = (double)r.y0 / RiverPerView * FinePerView - low;
            for (int i = 0; i + 1 < r.x.Length; i++)
            {
                double ax = x + (double)r.x[i] * FineCell, ay = y + (double)r.y[i] * FineCell, bx = x + (double)r.x[i + 1] * FineCell, by = y + (double)r.y[i + 1] * FineCell;
                if (System.Math.Max(ax, bx) < 0.0 || System.Math.Max(ay, by) < 0.0 || System.Math.Min(ax, bx) > FineSide || System.Math.Min(ay, by) > FineSide) continue;
                double ah = At(r.level, r.u[i]), bh = At(r.level, r.u[i + 1]);
                FineCurve(t, At(r.water, r.u[i]), ax, ay, ah, 0.5 * (ax + bx), 0.5 * (ay + by), 0.5 * (ah + bh), bx, by, bh);
            }
        }
    }

    // ---------------------------------------------------------------------------------
    // What the river left behind: from 78 km on
    // ---------------------------------------------------------------------------------

    const int OxbowLasts = 110;                                  // steps that an oxbow stays a lake, a quarter of the time at Meanders 1 (chosen); then it is wet ground
    static readonly Color32 OldCourse = Hex("A9B97A"), OldOxbow = Hex("1F5B52");

    // Old courses as pale bands, the newest the clearest; oxbows as water while they last, and then as wet ground.
    void PaintMeanders(Color32[] pixels, int n, int rows, float[] heights)
    {
        if (!MeandersOn || bigScale > NearestScale) return;
        var bands = new float[pixels.Length];
        var wet = new float[pixels.Length];
        var ponds = new float[pixels.Length];
        float scale = n / bigScale / RiverPerView;
        int now = MeanderSteps;
        foreach (var (r, shift) in ReachesNear(bigOrigin.x, bigOrigin.y, bigScale, bigScale * rows / n))
        {
            var origin = new Vector2((r.x0 / (float)RiverPerView + shift - bigOrigin.x) * n / bigScale, (r.y0 / (float)RiverPerView - LatitudeSpan - bigOrigin.y) * n / bigScale);
            float widest = 0f;
            foreach (float q in r.water) widest = Mathf.Max(widest, q);
            float wide = RiverPixels(widest, BigRiverFrom(), n, bigScale);
            for (int k = r.oldEnd.Length - 1; k >= 0; k--) // the newest first: it is the strongest, and what is kept is the most, so the older ones find most of their pixels done
            {
                int from = k > 0 ? r.oldEnd[k - 1] : 0;
                float strength = Mathf.Lerp(0.12f, 0.5f, (k + 1f) * MeanderJob.Every / now);
                Trace(bands, n, rows, r.oldX, r.oldY, from, r.oldEnd[k], origin, scale, _ => new Vector2(1.3f * wide, strength), 1.3f * wide);
            }
            for (int k = 0, from = 0; k < r.loopEnd.Length; from = r.loopEnd[k++])
            {
                float age = (now - r.loopStep[k]) / (float)OxbowLasts;
                int plug = Mathf.Min(5, (r.loopEnd[k] - from) / 4); // its two ends fill first: an oxbow does not touch the river
                Trace(age < 1f ? ponds : wet, n, rows, r.loopX, r.loopY, from + plug, r.loopEnd[k] - plug, origin, scale, _ => new Vector2((age < 1f ? 0.75f : 0.6f) * wide, age < 1f ? 1f : Mathf.Max(0.12f, 0.6f - 0.1f * age)), 0.75f * wide);
            }
        }
        for (int i = 0; i < pixels.Length; i++)
        {
            if (heights[i] < threshold) continue;
            if (bands[i] > 0f) pixels[i] = Color32.Lerp(pixels[i], OldCourse, bands[i]);
            if (wet[i] > 0f) pixels[i] = Color32.Lerp(pixels[i], OldOxbow, wet[i]);
            if (ponds[i] > 0f) pixels[i] = Color32.Lerp(pixels[i], LakeBlue, ponds[i]);
        }
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float meandersWaiting;
    bool meandersHeld;

    void MeandersSlider()
    {
        if (!meandersHeld) meandersWaiting = meanders;
        bool before = GUI.changed;
        GUI.changed = false;
        meandersWaiting = R2(Slider("Meanders", meandersWaiting, 0f, 1f, "0.00",
            "How much the rivers have wandered over their plains: how much longer than their straight line they are, on average. 0 = the line you see from afar, 0.5 = twice as long, 1 = three times. Low = open bends. High = tight bends that cut themselves: they leave oxbow lakes and old courses, seen from 78 km on. On slopes and by the sea a river does not move. Only in the pictures closer than the view; nothing else changes. Applied when you let go."));
        if (GUI.changed) meandersHeld = true;
        GUI.changed = before;
        if (!meandersHeld || GUIUtility.hotControl != 0) return;
        meandersHeld = false;
        if (meanders == meandersWaiting) return;
        meanders = meandersWaiting;
        GUI.changed = true;
    }

    string MeanderSummary()
    {
        if (!MeandersOn) return "";
        int ready = 0, oxbows = 0;
        double before = 0.0, after = 0.0;
        foreach (var r in reaches)
        {
            if (!r.ready) continue;
            ready++;
            oxbows += r.loopEnd.Length;
            before += r.totals[MeanderJob.TotalBefore];
            after += r.totals[MeanderJob.TotalAfter];
        }
        return ready == 0 ? $"meanders {F(meanders)}: shown in the pictures closer than the view"
            : $"meanders {F(meanders)}: {ready} of {reaches.Count} stretches of river made, {(before > 0.0 ? after / before : 1.0):0.00} times as long as before, {oxbows} bends cut; " +
              $"the last {reachMade} new in {reachMs:0} ms, {reachJobMs:0} of them wandering ({GridNoiseJob<Simplex2D<Simplex>>.StateName(reachState)})";
    }

    // Burst check, meanders: the longest stretches and some others in plain C# and with Burst; that their ends stay; that they do not
    // go into the sea; and how much they wind.
    string MeanderCheck()
    {
        if (!MeandersOn) return "";
        EnsureReaches();
        var some = new List<Reach>();
        for (int k = 0; k < 24 && reaches.Count > 0; k++) some.Add(reaches[(int)((long)k * reaches.Count / 24)]);
        if (ChannelsOn) // and the arms of the first deltas
        {
            for (int q = 0; q < 4; q++) EnsureChannels(0.25f * q * PlanetPeriod, -LatitudeSpan, 0.25f * PlanetPeriod, 2f * LatitudeSpan);
            for (int k = 0, taken = 0; k < channelNets.Count && taken < 12; k++)
                if (!channelNets[k].lost) foreach (var r in channelNets[k].arms ??= ArmReaches(channelNets[k], k)) if (taken++ < 12) some.Add(r);
        }
        int differ = 0, moved1 = 0, wet = 0, wetWas = 0, points = 0, oxbows = 0, free = 0, wetAll = 0;
        double managedMs = 0.0, slowest = 0.0, before = 0.0, after = 0.0, most = 1.0;
        var watch = new System.Diagnostics.Stopwatch();
        foreach (var r in some)
        {
            MeanderJob a = MeanderWork(r), b = MeanderWork(r);
            try
            {
                watch.Restart();
                a.Execute();
                managedMs = System.Math.Max(managedMs, watch.Elapsed.TotalMilliseconds);
                watch.Restart();
                b.Schedule().Complete();
                slowest = System.Math.Max(slowest, watch.Elapsed.TotalMilliseconds);
                if (a.x.Length != b.x.Length || a.loopX.Length != b.loopX.Length || a.oldX.Length != b.oldX.Length) differ += Mathf.Max(1, b.x.Length);
                else
                {
                    for (int i = 0; i < a.x.Length; i++) if (a.x[i] != b.x[i] || a.y[i] != b.y[i] || a.u[i] != b.u[i]) differ++;
                    for (int i = 0; i < a.loopX.Length; i++) if (a.loopX[i] != b.loopX[i] || a.loopY[i] != b.loopY[i]) differ++;
                }
                int last = b.x.Length - 1, first = b.startX.Length - 1;
                if (Mathf.Abs(b.x[0] - (float)b.startX[0]) + Mathf.Abs(b.y[0] - (float)b.startY[0]) + Mathf.Abs(b.x[last] - (float)b.startX[first]) + Mathf.Abs(b.y[last] - (float)b.startY[first]) > 1e-5f) moved1++;
                for (int i = 24; i < b.x.Length - 24; i++)
                {
                    int px = Mathf.Clamp((int)(b.x[i] * MeanderPer), 0, b.w - 1), py = Mathf.Clamp((int)(b.y[i] * MeanderPer), 0, b.h - 1);
                    if (b.heights[py * b.w + px] < 0f) wet++;
                }
                for (int i = 0; i < b.startX.Length; i++)
                {
                    int px = Mathf.Clamp((int)(b.startX[i] * MeanderPer), 0, b.w - 1), py = Mathf.Clamp((int)(b.startY[i] * MeanderPer), 0, b.h - 1);
                    if (b.heights[py * b.w + px] < 0f) wetWas++;
                }
                wetAll += b.startX.Length;
                points += b.x.Length;
                oxbows += b.loopEnd.Length;
                before += b.totals[MeanderJob.TotalBefore];
                after += b.totals[MeanderJob.TotalAfter];
                if (b.totals[MeanderJob.TotalFree] > 0.5) free++;
                most = System.Math.Max(most, b.totals[MeanderJob.TotalAfter] / System.Math.Max(1e-9, b.totals[MeanderJob.TotalBefore]));
            }
            finally { a.Dispose(); b.Dispose(); }
        }
        // Moving the slider: no course of the value before may stay.
        int stretches = reaches.Count, stale = 0;
        float was = meanders;
        meanders = was > 0.5f ? 0.1f : 0.9f;
        EnsureReaches();
        foreach (var r in reaches) if (r.ready) stale++;
        if (ChannelsOn) foreach (var net in channelNets) if (net.arms != null) foreach (var r in net.arms) if (r.ready) stale++;
        meanders = was;
        EnsureReaches();
        return $"\nmeanders: {stretches} stretches of river on the planet; {some.Count} of them ({free} mostly on a plain): managed {managedMs:0} ms at most, Burst {slowest:0} ms, {differ} of {points} points differ; ends that moved {moved1}; in water {100.0 * wet / Mathf.Max(1, points):0.0}% of the course, {100.0 * wetWas / Mathf.Max(1, wetAll):0.0}% before; " +
               $"{(before > 0.0 ? after / before : 1.0):0.00} times as long as before, {most:0.00} at most; {oxbows} bends cut; slider moved: {stale} courses of the value before stay";
    }
}
