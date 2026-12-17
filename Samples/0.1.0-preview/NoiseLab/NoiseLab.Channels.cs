using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using static Islands.Noise;

// H4b (PL-14): the arms of the deltas, in the pictures closer than the view. Design: Documentation~/planning/active/Hydrology_Module_Design.md
// §7; why this method: Documentation~/research/2026-12-15-delta-simulation-state-of-the-art.md. The work is ChannelJob (NoiseLab.ChannelsJob).
//
// - H4a says where the land of a delta is and how much. Here its rivers open into arms over it, and the coast goes out before each
//   arm and back between them. The land keeps its area, and the coast never moves more than half a cell of the planet grid.
// - Only the near pictures read it. The view, the far pictures and the planet grid do not know it exists: *Channels* at 0 is the
//   same bits, and above 0 the rest of the app is the same bits too.
// - One net per delta, on cells of 4.9 km fixed to the world: a picture is cut out of it, so moving it changes nothing. Deltas
//   that touch are one. It also takes the cells by which their rivers go on to the sea, so that none is left without its end.
// - The rivers that enter are those of the planet grid from FineRiverFrom m³/s, with their water. Inside, the arms take their place.
// - Waves (H5a) decide how many arms: many while the waves move under a tenth of the sediment (Broaddus et al. 2022), few from a half.
// - The gullies (HZb) read the new coast, and the arms are their rivers.
public partial class NoiseLab
{
    const int ChannelPer = 8;                                    // cells in one of the planet grid: 4.9 km
    const int ChannelPerView = RiverPerView * ChannelPer, ChannelW = RiverW * ChannelPer;
    const int ChannelMargin = 3;                                 // cells of the planet grid round a delta
    const float ChannelLobes = 3.5f;                             // cells: how far the coast goes out, with no waves

    [SerializeField, Range(0f, 1f)] float channels = 0f;         // 0 = off: the same bits as before H4b

    class ChannelNet
    {
        public int x0, y0, w, h;                                 // of the planet grid; x0 may be under 0 or go round
        public List<int> cells;
        public double waves;                                     // 0 = many arms … 1 = the waves win
        public bool ready, lost;                                 // lost: a river has no way out, and the planet's line is drawn
        public float[] lift, x, y, water;                        // points in cells of the net; m³/s of each stretch
        public int[] a, b, first, then;                          // stretches; those that go on from each point
        public double[] totals;
        public List<Reach> arms;                                 // H3: each from split to split
        public List<Mouth> mouths;                               // H5d: of those that reach the sea
    }

    readonly List<ChannelNet> channelNets = new List<ChannelNet>();
    int[] channelOwner;                                          // per cell of the planet grid: its net, or −1
    string channelKey;
    int channelMade, channelState;
    float channelMs, channelJobMs;

    bool ChannelsOn => channels > 0f && DeltasOn && RiversAvailable;

    string ChannelKey() => ChannelsOn ? $"|ch{F(channels)}|{riverFlowKey}|{deltaKey}|{F(threshold)}" : "";

    // Which cells of the planet grid belong to each delta.
    void EnsureChannelNets()
    {
        EnsureRivers();
        EnsureDeltas();
        string key = ChannelKey();
        if (channelKey == key) return;
        channelNets.Clear();
        int cells = RiverW * RiverH;
        var part = new bool[cells];
        float least = FineRiverFrom / CellFlow;
        for (int i = 0; i < cells; i++)
        {
            if (deltaWorn[i] == deltaFrom[i]) continue;
            part[i] = true;
            if (rivers.dir[i] < 0 || rivers.flow[i] < least) continue;
            for (int c = RiverNext(i), n = 0; c >= 0 && rivers.dir[c] >= 0 && !part[c] && n < cells; c = RiverNext(c), n++) part[c] = true;
        }
        channelOwner = new int[cells];
        for (int i = 0; i < cells; i++) channelOwner[i] = -1;
        var at = new Dictionary<int, int>(); // cell → its x without going round
        var queue = new Queue<int>();
        for (int s = 0; s < cells; s++)
        {
            if (!part[s] || channelOwner[s] != -1) continue;
            int id = channelNets.Count, x0 = s % RiverW, x1 = x0, y0 = s / RiverW, y1 = y0;
            var net = new ChannelNet { cells = new List<int>() };
            at.Clear();
            at[s] = x0;
            channelOwner[s] = id;
            queue.Enqueue(s);
            bool land = false, river = false;
            while (queue.Count > 0)
            {
                int c = queue.Dequeue(), x = at[c], y = c / RiverW;
                net.cells.Add(c);
                x0 = Mathf.Min(x0, x);
                x1 = Mathf.Max(x1, x);
                y0 = Mathf.Min(y0, y);
                y1 = Mathf.Max(y1, y);
                land |= deltaFrom[c] < threshold && deltaWorn[c] >= threshold;
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % RiverW, y, d, RiverW, RiverH, true);
                    if (k < 0) continue;
                    if (!part[k])
                    {
                        river |= rivers.dir[k] >= 0 && RiverNext(k) == c && rivers.flow[k] * CellFlow >= DeltaRiver;
                        continue;
                    }
                    if (channelOwner[k] != -1) continue;
                    channelOwner[k] = id;
                    at[k] = x + RiverFlowJob.Dx(d);
                    queue.Enqueue(k);
                }
            }
            if (!land || !river || x1 - x0 + 1 + 2 * ChannelMargin > RiverW) // nothing to open: the planet's rivers stay
            {
                foreach (int c in net.cells) channelOwner[c] = -2;
                continue;
            }
            net.x0 = x0 - ChannelMargin;
            net.y0 = Mathf.Max(0, y0 - ChannelMargin);
            net.w = x1 - x0 + 1 + 2 * ChannelMargin;
            net.h = Mathf.Min(RiverH, y1 + 1 + ChannelMargin) - net.y0;
            channelNets.Add(net);
        }
        for (int i = 0; i < cells; i++) if (channelOwner[i] < 0) channelOwner[i] = -1;

        // What the waves take of the sediment of each delta's rivers.
        var load = new double[channelNets.Count];
        var kept = new double[channelNets.Count];
        for (int k = 0; k < deltaMouths.Length; k++)
        {
            int id = channelOwner[deltaMouthSea[k]];
            if (id < 0) id = channelOwner[deltaMouths[k]];
            if (id < 0) continue;
            load[id] += deltaLoad[k];
            kept[id] += deltaLeft[k];
        }
        for (int k = 0; k < load.Length; k++)
            channelNets[k].waves = load[k] > 0.0 ? System.Math.Min(1.0, System.Math.Max(0.0, (0.9 - kept[k] / load[k]) / 0.4)) : 0.0;
        channelKey = key;
    }

    int RiverNext(int c)
    {
        int d = rivers.dir[c];
        return d < 0 ? -1 : RiverFlowJob.Neighbour(c % RiverW, c / RiverW, d, RiverW, RiverH, true);
    }

    // Does the planet's river at cell c give way to the arms? Only where they have been made.
    bool UnderChannels(int c)
    {
        int id = channelOwner[c];
        return id >= 0 && channelNets[id].ready && !channelNets[id].lost;
    }

    ChannelJob ChannelWork(int id)
    {
        var net = channelNets[id];
        int w = net.w * ChannelPer, h = net.h * ChannelPer, n = w * h;
        const float step = 1f / ChannelPerView;
        float x = net.x0 / (float)RiverPerView, y = net.y0 / (float)RiverPerView - LatitudeSpan, cx = x + 0.5f * step, cy = y + 0.5f * step;
        float[] was = RiverHeights(x, y, w, h, step);
        ApplyKeep(was, w, cx, cy, step, useBurst);
        var worn = (float[])was.Clone();
        RaiseDeltas(worn, w, cx, cy, step, useBurst);

        // Each cell of the planet grid by what it is for this delta: its own (2), or beside it and of nobody (1); and whether the
        // ocean is there or next to it.
        var mine = new byte[net.w * net.h];
        var ocean = new bool[net.w * net.h];
        int Cell(int i, int j) => (net.y0 + j) * RiverW + ((net.x0 + i) % RiverW + RiverW) % RiverW;
        for (int j = 0; j < net.h; j++)
            for (int i = 0; i < net.w; i++)
            {
                int c = Cell(i, j), p = j * net.w + i, lowest = int.MaxValue;
                ocean[p] = deltaMouthsAt[c] == 1;
                if (channelOwner[c] == id) mine[p] = 2;
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % RiverW, c / RiverW, d, RiverW, RiverH, true);
                    if (k < 0) continue;
                    ocean[p] |= deltaMouthsAt[k] == 1;
                    if (channelOwner[k] >= 0) lowest = Mathf.Min(lowest, channelOwner[k]);
                }
                if (channelOwner[c] < 0 && lowest == id) mine[p] = 1; // beside two deltas, of the first
            }
        var kind = new byte[n];
        var own = new byte[n];
        for (int i = 0; i < n; i++)
        {
            was[i] -= threshold;
            worn[i] -= threshold;
            int p = i / w / ChannelPer * net.w + i % w / ChannelPer, c = Cell(p % net.w, p / net.w);
            own[i] = (byte)(mine[p] > 0 ? 1 : 0);
            bool path = mine[p] == 2 && deltaWorn[c] == deltaFrom[c]; // by which its rivers go on to the sea
            bool edge = i % w == 0 || i % w == w - 1 || i < w || i >= n - w;
            if (worn[i] < 0f && ocean[p]) kind[i] = ChannelJob.Sea;
            else if (!edge && mine[p] > 0 && worn[i] >= 0f && (was[i] < 0f || worn[i] != was[i] || path)) kind[i] = ChannelJob.Walk;
        }

        // The rivers that come in: the cell that can carry water nearest to where DrawRivers leaves each, halfway to the first cell of the delta.
        RiverNodes(net.x0, net.y0, net.w, net.h, true);
        var inlet = new List<int>();
        var inX = new List<float>();
        var inY = new List<float>();
        var inWater = new List<float>();
        for (int j = 0; j < net.h; j++)
            for (int i = 0; i < net.w; i++)
            {
                int c = Cell(i, j);
                if (channelOwner[c] != id) continue;
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % RiverW, c / RiverW, d, RiverW, RiverH, true), from = (j + RiverFlowJob.Dy(d)) * net.w + i + RiverFlowJob.Dx(d);
                    if (k < 0 || channelOwner[k] == id || rivers.dir[k] < 0 || RiverNext(k) != c || rivers.flow[k] * CellFlow < FineRiverFrom) continue;
                    float px = (0.5f * (nodeX[j * net.w + i] + nodeX[from]) - x) * ChannelPerView, py = (0.5f * (nodeY[j * net.w + i] + nodeY[from]) - y) * ChannelPerView, nearest = float.MaxValue;
                    int best = -1, bx = Mathf.FloorToInt(px), by = Mathf.FloorToInt(py);
                    for (int yy = Mathf.Max(1, by - 3 * ChannelPer); yy <= Mathf.Min(h - 2, by + 3 * ChannelPer); yy++)
                        for (int xx = Mathf.Max(1, bx - 3 * ChannelPer); xx <= Mathf.Min(w - 2, bx + 3 * ChannelPer); xx++)
                        {
                            if (kind[yy * w + xx] != ChannelJob.Walk) continue;
                            float dx = xx + 0.5f - px, dy = yy + 0.5f - py, far = dx * dx + dy * dy;
                            if (far < nearest) { nearest = far; best = yy * w + xx; }
                        }
                    if (best < 0) continue;
                    inlet.Add(best);
                    inX.Add(px);
                    inY.Add(py);
                    inWater.Add(rivers.flow[k] * CellFlow);
                }
            }
        return new ChannelJob
        {
            was = In(was), worn = In(worn), kind = In(kind), own = In(own), inlet = In(inlet.ToArray()), inX = In(inX.ToArray()), inY = In(inY.ToArray()), inWater = In(inWater.ToArray()),
            lift = Out<float>(n), nodeX = new NativeList<float>(1024, Allocator.TempJob), nodeY = new NativeList<float>(1024, Allocator.TempJob),
            edgeA = new NativeList<int>(1024, Allocator.TempJob), edgeB = new NativeList<int>(1024, Allocator.TempJob), edgeWater = new NativeList<float>(1024, Allocator.TempJob),
            totals = new NativeArray<double>(ChannelJob.Totals, Allocator.TempJob), probe = new NativeArray<int>(1, Allocator.TempJob),
            w = w, h = h, worldX = net.x0 * ChannelPer, worldY = net.y0 * ChannelPer, worldW = ChannelW, least = FineRiverFrom, salt = (uint)seed,
            branching = channels * (1.0 - net.waves), lobes = channels * (1.0 + (ChannelLobes - 1.0) * (1.0 - net.waves))
        };
    }

    static void TakeChannels(ChannelNet net, ChannelJob job)
    {
        net.totals = job.totals.ToArray();
        net.lost = net.totals[ChannelJob.TotalLost] > 0.0 || job.inlet.Length == 0;
        net.lift = job.lift.ToArray();
        net.x = job.nodeX.AsArray().ToArray();
        net.y = job.nodeY.AsArray().ToArray();
        net.a = job.edgeA.AsArray().ToArray();
        net.b = job.edgeB.AsArray().ToArray();
        net.water = job.edgeWater.AsArray().ToArray();
        net.first = new int[net.x.Length]; // the stretches that leave each point, as a chain
        net.then = new int[net.a.Length];
        for (int i = 0; i < net.first.Length; i++) net.first[i] = -1;
        for (int e = net.a.Length - 1; e >= 0; e--)
        {
            net.then[e] = net.first[net.a[e]];
            net.first[net.a[e]] = e;
        }
        net.ready = true;
    }

    // The nets a rectangle of the world touches, making the ones that are missing: all their jobs at once, one thread each.
    // With each, how far it is moved to be beside the rectangle: the planet goes round.
    List<(ChannelNet net, float shift)> EnsureChannels(float x, float y, float across, float up)
    {
        var found = new List<(ChannelNet net, float shift)>();
        if (!ChannelsOn) return found;
        EnsureChannelNets();
        var missing = new List<int>();
        for (int k = 0; k < channelNets.Count; k++)
        {
            var net = channelNets[k];
            float left = net.x0 / (float)RiverPerView, low = net.y0 / (float)RiverPerView - LatitudeSpan;
            if (low > y + up || low + net.h / (float)RiverPerView < y) continue;
            float shift = PlanetPeriod * Mathf.Floor((x + across - left) / PlanetPeriod);
            if (left + shift + net.w / (float)RiverPerView < x) continue;
            if (!net.ready) missing.Add(k);
            found.Add((net, shift));
        }
        if (missing.Count > 0)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            var jobs = new List<ChannelJob>();
            try
            {
                foreach (int k in missing) jobs.Add(ChannelWork(k));
                var jobWatch = System.Diagnostics.Stopwatch.StartNew();
                if (useBurst)
                {
                    var handles = new NativeArray<JobHandle>(jobs.Count, Allocator.Temp);
                    for (int k = 0; k < jobs.Count; k++) handles[k] = jobs[k].Schedule();
                    JobHandle.CompleteAll(handles);
                    handles.Dispose();
                }
                else foreach (var job in jobs) job.Execute();
                channelJobMs = (float)jobWatch.Elapsed.TotalMilliseconds;
                channelState = !useBurst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                             : jobs[0].probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
                for (int k = 0; k < jobs.Count; k++) TakeChannels(channelNets[missing[k]], jobs[k]);
            }
            finally { foreach (var job in jobs) job.Dispose(); }
            channelMade = missing.Count;
            channelMs = (float)watch.Elapsed.TotalMilliseconds;
        }
        found.RemoveAll(f => f.net.lost);
        return found;
    }

    // The new coast on a w-wide grid of worn heights whose first point is (x, y).
    void AddChannels(float[] heights, int w, float x, float y, float step)
    {
        if (!ChannelsOn) return;
        int rows = heights.Length / w;
        var nets = EnsureChannels(x, y, w * step, rows * step);
        if (nets.Count == 0) return;
        using NativeArray<float> h = In(heights);
        foreach (var (net, shift) in nets)
        {
            using NativeArray<float> lift = In(net.lift);
            Rows(new ChannelReadJob
            {
                heights = h, lift = lift, w = w, gridW = net.w * ChannelPer, gridH = net.h * ChannelPer, step = (double)step * ChannelPerView,
                originX = ((double)x - shift) * ChannelPerView - net.x0 * ChannelPer, originY = ((double)y + LatitudeSpan) * ChannelPerView - net.y0 * ChannelPer
            }, rows, useBurst);
        }
        h.CopyTo(heights);
    }

    // The arms as DrawRivers draws its rivers: from the middle of one stretch to the middle of the next, bent at the point between.
    // In cells of the net, with the water.
    static IEnumerable<(Vector2 a, Vector2 b, Vector2 c, float water)> ChannelCurves(ChannelNet net)
    {
        Vector2 P(int i) => new Vector2(net.x[i], net.y[i]);
        var fed = new bool[net.x.Length];
        for (int e = 0; e < net.b.Length; e++) fed[net.b[e]] = true;
        for (int e = 0; e < net.a.Length; e++)
        {
            Vector2 a = P(net.a[e]), b = P(net.b[e]), mid = 0.5f * (a + b);
            if (!fed[net.a[e]]) yield return (a, 0.5f * (a + mid), mid, net.water[e]);
            int next = net.first[net.b[e]];
            if (next < 0) yield return (mid, 0.5f * (mid + b), b, net.water[e]);
            for (; next >= 0; next = net.then[next]) yield return (mid, b, 0.5f * (b + P(net.b[next])), Mathf.Min(net.water[e], net.water[next]));
        }
    }

    // The arms over the cover of the rivers, as wide as a river with their water.
    void DrawChannels(float[] cover, int n, int rows, float x0, float y0, float span, float from)
    {
        if (MeandersOn || coverLeavesBeds) return; // H3: DrawMeanders has drawn them; PL-14: or the cells make them themselves
        float pixels = n / span, scale = pixels / ChannelPerView;
        foreach (var (net, shift) in EnsureChannels(x0, y0, span, span * rows / n))
        {
            var origin = new Vector2((net.x0 / (float)RiverPerView + shift - x0) * pixels, (net.y0 / (float)RiverPerView - LatitudeSpan - y0) * pixels);
            foreach (var (a, b, c, water) in ChannelCurves(net))
            {
                Vector2 pa = origin + scale * a, pb = origin + scale * b, pc = origin + scale * c;
                if (Mathf.Max(pa.x, pb.x, pc.x) < -20f || Mathf.Max(pa.y, pb.y, pc.y) < -20f || Mathf.Min(pa.x, pb.x, pc.x) > n + 20f || Mathf.Min(pa.y, pb.y, pc.y) > rows + 20f) continue;
                Curve(cover, n, rows, pa, pb, pc, RiverPixels(water, from, n, span), RiverAlpha(water / from));
            }
        }
    }

    // For the gullies: the arms are rivers, with their bed at the level of the sea.
    void FineChannels(FineInput t, int left, int low)
    {
        const double scale = FinePerView / (double)ChannelPerView;
        const float side = FineSide / (float)FinePerView;
        foreach (var (net, shift) in EnsureChannels(left / (float)FinePerView, low / (float)FinePerView - LatitudeSpan, side, side))
        {
            double x = ((double)net.x0 / RiverPerView + shift) * FinePerView - left, y = (double)net.y0 / RiverPerView * FinePerView - low;
            foreach (var (a, b, c, water) in ChannelCurves(net))
                FineCurve(t, water, x + scale * a.x, y + scale * a.y, 0.0, x + scale * b.x, y + scale * b.y, 0.0, x + scale * c.x, y + scale * c.y, 0.0);
        }
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float channelsWaiting;
    bool channelsHeld;

    void ChannelsSlider()
    {
        if (!channelsHeld) channelsWaiting = channels;
        bool before = GUI.changed, enabled = GUI.enabled;
        GUI.changed = false;
        GUI.enabled = enabled && deltas > 0f && erosionAge > 0f;
        channelsWaiting = R2(Slider("Channels", channelsWaiting, 0f, 1f, "0.00",
            "The rivers of the deltas open into arms, and the coast goes out before each arm and back between them. 0 = one line across the plain, as from afar. High = many arms; where the waves win (Waves), few, and a smooth coast. The land keeps its area. Only in the pictures closer than the view; nothing else changes. Needs Deltas. Applied when you let go."));
        GUI.enabled = enabled;
        if (GUI.changed) channelsHeld = true;
        GUI.changed = before;
        if (!channelsHeld || GUIUtility.hotControl != 0) return;
        channelsHeld = false;
        if (channels == channelsWaiting) return;
        channels = channelsWaiting;
        GUI.changed = true;
    }

    string ChannelSummary()
    {
        if (!ChannelsOn) return "";
        int ready = 0, mouths = 0;
        foreach (var net in channelNets)
            if (net.ready && !net.lost) { ready++; mouths += (int)net.totals[ChannelJob.TotalMouths]; }
        return ready == 0 ? $"channels {F(channels)}: shown in the pictures closer than the view, where there is a delta"
            : $"channels {F(channels)}: {ready} of {channelNets.Count} deltas opened, {mouths} mouths; the last {channelMade} new in {channelMs:0} ms, {channelJobMs:0} of them opening ({GridNoiseJob<Simplex2D<Simplex>>.StateName(channelState)})";
    }

    // Burst check, channels: all the deltas of the planet in plain C# and with Burst; that the water of the rivers comes out by the
    // mouths; that the land keeps its area and the coast its place; the angle of the splits; and a window against the same one
    // moved a quarter.
    string ChannelCheck()
    {
        if (!ChannelsOn) return "";
        EnsureChannelNets();
        int differ = 0, nodes = 0, lost = 0, mouths = 0, single = 0, splits = 0, biggest = -1;
        double managedMs = 0.0, slowest = 0.0, slowestManaged = 0.0, leak = 0.0, moved = 0.0, before = 0.0, after = 0.0, worstArea = 0.0, angle = 0.0;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        foreach (var net in channelNets) net.ready = false;
        bool keep = useBurst;
        useBurst = true;
        for (int q = 0; q < 4; q++) EnsureChannels(0.25f * q * PlanetPeriod, -LatitudeSpan, 0.25f * PlanetPeriod, 2f * LatitudeSpan);
        useBurst = keep;
        float allMs = (float)watch.Elapsed.TotalMilliseconds;
        for (int k = 0; k < channelNets.Count; k++)
        {
            var net = channelNets[k];
            var one = new ChannelNet();
            var job = ChannelWork(k);
            try
            {
                watch.Restart();
                job.Execute();
                double ms = watch.Elapsed.TotalMilliseconds;
                managedMs += ms;
                if (ms > slowestManaged) { slowestManaged = ms; biggest = k; }
                TakeChannels(one, job);
            }
            finally { job.Dispose(); }
            for (int i = 0; i < one.lift.Length; i++) if (one.lift[i] != net.lift[i]) differ++;
            if (one.x.Length != net.x.Length || one.a.Length != net.a.Length) { nodes += Mathf.Max(1, one.x.Length); continue; }
            for (int i = 0; i < one.x.Length; i++) if (one.x[i] != net.x[i] || one.y[i] != net.y[i]) nodes++;
            for (int i = 0; i < one.a.Length; i++) if (one.a[i] != net.a[i] || one.b[i] != net.b[i] || one.water[i] != net.water[i]) nodes++;
            if (net.lost) { lost++; continue; }
            double[] t = net.totals;
            mouths += (int)t[ChannelJob.TotalMouths];
            if (t[ChannelJob.TotalMouths] < 1.5) single++;
            leak = System.Math.Max(leak, System.Math.Abs(t[ChannelJob.TotalIn] - t[ChannelJob.TotalOut]) / t[ChannelJob.TotalIn]);
            moved = System.Math.Max(moved, t[ChannelJob.TotalMoved]);
            before += t[ChannelJob.TotalBefore];
            after += t[ChannelJob.TotalAfter];
            if (t[ChannelJob.TotalBefore] >= 200.0) worstArea = System.Math.Max(worstArea, System.Math.Abs(t[ChannelJob.TotalAfter] / t[ChannelJob.TotalBefore] - 1.0));
            for (int i = 0; i < net.first.Length; i++)
            {
                int e = net.first[i];
                if (e < 0 || net.then[e] < 0) continue;
                angle += Vector2.Angle(ChannelAlong(net, i, e), ChannelAlong(net, i, net.then[e]));
                splits++;
            }
        }
        if (biggest >= 0)
        {
            var job = ChannelWork(biggest);
            try
            {
                watch.Restart();
                job.Schedule().Complete();
                slowest = watch.Elapsed.TotalMilliseconds;
            }
            finally { job.Dispose(); }
        }

        // The picture of 313 km in the middle of the view, at the points of the gullies.
        int n = (int)(NearScale * FinePerView), shift = n / 4, changed = 0, sunk = 0, fresh = 0, freshWas = 0;
        const float step = 1f / FinePerView;
        float x = FineX(offset.x + 0.375f) * step, y = FineY(offset.y + 0.375f) * step - LatitudeSpan;
        float[] Near(float left, bool raised, bool arms)
        {
            float[] h = RiverHeights(left, y, n, n, step);
            ApplyKeep(h, n, left + 0.5f * step, y + 0.5f * step, step, useBurst);
            if (raised) RaiseDeltas(h, n, left + 0.5f * step, y + 0.5f * step, step, useBurst);
            if (arms) AddChannels(h, n, left + 0.5f * step, y + 0.5f * step, step);
            return h;
        }
        float[] old = Near(x, false, false), smooth = Near(x, true, false), here = Near(x, true, true), there = Near(x + shift * step, true, true);
        for (int i = 0; i < here.Length; i++)
        {
            if (i % n >= shift && Mathf.Abs(here[i] - there[i - shift]) > 1e-4f) changed++;
            if (old[i] >= threshold && here[i] < threshold) sunk++;
            if (old[i] < threshold && smooth[i] >= threshold) freshWas++;
            if (old[i] < threshold && here[i] >= threshold) fresh++;
        }
        return $"\nchannels: {channelNets.Count} deltas of the planet managed {managedMs:0} ms, Burst all of them {allMs:0} ms with their heights; the slowest {slowestManaged:0} and {slowest:0} ms; heights that differ {differ}, points and stretches {nodes}; " +
               $"{lost} without a way to the sea, {single} with one mouth, {mouths} mouths; water lost {leak:G2}; new land {(before > 0.0 ? 100.0 * (after / before - 1.0) : 0.0):0.00}%, the worst of the large ones {100.0 * worstArea:0.00}% (2% at most); " +
               $"coast moved at most {moved * RiverCellKm / ChannelPer:0.0} km (20 at most); {splits} splits of {(splits > 0 ? angle / splits : 0.0):0}° on average; " +
               $"the 313 km window: {freshWas} points of new land, now {fresh}; old land that sinks {sunk}; moved a quarter: {changed} change";
    }

    // From a split to the point five stretches on, by the strongest arm.
    static Vector2 ChannelAlong(ChannelNet net, int from, int edge)
    {
        for (int s = 0; s < 4 && net.first[net.b[edge]] >= 0; s++)
        {
            int best = net.first[net.b[edge]];
            for (int o = net.then[best]; o >= 0; o = net.then[o]) if (net.water[o] > net.water[best]) best = o;
            edge = best;
        }
        return new Vector2(net.x[net.b[edge]] - net.x[from], net.y[net.b[edge]] - net.y[from]);
    }
}
