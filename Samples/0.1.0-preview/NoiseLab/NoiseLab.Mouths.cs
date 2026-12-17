using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using static Islands.Noise;

// H5d (PL-14): what a river does where it reaches the sea, in the pictures closer than the view: it widens, its muddy water goes out and
// is carried along the coast, and a bar of sand grows under the water where it slows down. Design: Documentation~/planning/active/
// Hydrology_Module_Design.md §7c; sources and why this way: Documentation~/research/2026-12-16-river-mouths.md. Jobs: NoiseLab.MouthsJob.
//
// - Nothing is simulated step by step. The mud is where the water can be after some time, spreading by itself while the waves' sea
//   carries it (PlumeJob); the bar is a shape (BarJob); the widening is how the river is drawn.
// - One solution per mouth, on its own small grid tied to the mouth, so a picture that moves changes nothing. The larger the river,
//   the larger the cells: every mouth costs the same.
// - *Mouths* at 0.5 is the Earth. The area of the mud grows with it, and so does the width of the mouth: 1 + 2 × Mouths times the river's.
//   At 0, the same bits. The land never changes, and only the near pictures read it.
// - Where the waves win (Waves), mouths are narrow and bars small. There are no tides here, which are what opens the great estuaries.
public partial class NoiseLab
{
    const int PlumeN = 128;                                      // cells across the grid of a mouth …
    const double PlumeAcross = 3.1;                              // … and how many times its mud would go by itself: room for what the sea adds
    const int MouthPer = 32;                                     // points of the ground in a cell of the planet grid, to look for the shore: 1.2 km
    const int MouthsKept = 300;                                  // each is 64 KB
    // Area of the muddy water, km² = this × (m³/s)^0.65: the exponent is Warrick and Fong's (2004), of plumes of all the world, for the
    // area of the basin and here for its water; the number gives the Mississippi's 2,700 km² at 20,000 m³/s.
    const float PlumeArea = 4.3f, PlumePower = 0.65f;
    const float JetCore = 5.18f;                                 // widths of the mouth before a jet slows down: 1 ÷ (√π × 0.109), Albertson et al. 1950
    const float MouthFunnel = 7f;                                // widths of the mouth in which the widening falls by e: a strong funnel (Davies and Woodroffe)

    [SerializeField, Range(0f, 1f)] float mouths = 0f;           // 0 = off: the same bits as before H5d

    class Mouth
    {
        public Reach reach, above;                               // whose end it is, and the stretch that ends where it begins
        public float water, waves, mud;                          // m³/s; 0 = the river wins … 1 = the waves; how muddy
        public uint salt;
        public double atX, atY;                                  // about where, in cells of the planet grid
        public bool ready, none;                                 // none: its line ends without reaching the sea
        public double x, y, axisX, axisY, barX, barY;            // the shore; which way it comes out, and where its bar is; cells of the planet grid
        public double wide, originX, originY, cell;              // of the mouth; of the grid's corner and its cell
        public float[] lineX, lineY, along;                      // the end of its course, and how far each point is from the shore (negative: past it)
        public float[] plume;
        public double[] totals;
        public int used;
    }

    readonly List<Mouth> riverMouths = new List<Mouth>();        // of the planet grid's rivers; those of the arms are in their nets
    string mouthKey;
    int mouthMade, mouthState, mouthClock;
    float mouthMs, mouthJobMs;

    bool MouthsOn => mouths > 0f && RiversAvailable;

    // After PrepareMouths.
    string MouthKey() => MouthsOn ? $"|mo{F(mouths)}|{riverFlowKey}|{F(threshold)}{(DeltasOn ? deltaKey : "")}{WaveKey()}{ChannelKey()}{SandKey()}{MeanderKey()}" : "";

    static float PlumeKm(float water, float value) => Mathf.Sqrt(2f * PlumeArea * 2f * value * Mathf.Pow(water, PlumePower) / Mathf.PI); // radius of half a disk

    float MouthWidening(Mouth m) => 1f + 2f * mouths * (1f - 0.7f * m.waves); // × the width of its river

    void PrepareMouths()
    {
        EnsureRivers();
        if (DeltasOn) EnsureDeltas();
        if (WavesOn) EnsureWaves();
        if (ChannelsOn) EnsureChannelNets();
    }

    void EnsureMouthList()
    {
        PrepareMouths();
        EnsureReaches();
        string key = MouthKey();
        if (mouthKey == key) return;
        riverMouths.Clear();
        foreach (var net in channelNets) net.mouths = null;
        var known = new Dictionary<int, int>();
        double load = 0.0, flow = 0.0;
        if (DeltasOn)
            for (int k = 0; k < deltaMouths.Length; k++)
            {
                for (int d = -1; d < 8; d++) // its delta may have taken its end some cells further
                    for (int e = -1; e < 8; e++)
                    {
                        int c = d < 0 ? deltaMouths[k] : RiverFlowJob.Neighbour(deltaMouths[k] % RiverW, deltaMouths[k] / RiverW, d, RiverW, RiverH, true);
                        if (c >= 0 && e >= 0) c = RiverFlowJob.Neighbour(c % RiverW, c / RiverW, e, RiverW, RiverH, true);
                        if (c >= 0 && (!known.TryGetValue(c, out int other) || deltaLoad[k] > deltaLoad[other])) known[c] = k;
                    }
                load += deltaLoad[k];
                flow += rivers.flow[deltaMouths[k]];
            }
        var ends = new Dictionary<int, Reach>();
        foreach (var r in reaches)
        {
            int end = r.cells[r.cells.Length - 1];
            if (!ends.TryGetValue(end, out var other) || rivers.flow[r.cells[r.cells.Length - 2]] > rivers.flow[other.cells[other.cells.Length - 2]]) ends[end] = r;
        }
        foreach (var r in reaches)
        {
            int last = r.cells[r.cells.Length - 1], before = r.cells[r.cells.Length - 2];
            if (!r.open || !SeaCell(last)) continue;
            var m = new Mouth
            {
                reach = r, water = rivers.flow[before] * CellFlow, salt = (uint)before, waves = WavesOn ? 0.9f : 0f, mud = 0.8f,
                atX = r.x0 + ((last % RiverW - r.x0) % RiverW + RiverW) % RiverW + 0.5, atY = last / RiverW + 0.5
            };
            if (r.cells.Length <= 3) ends.TryGetValue(r.cells[0], out m.above); // it may reach the shore before its last stretch begins
            if (known.TryGetValue(before, out int k) && m.water > 0.5f * DeltaRiver)
            {
                if (WavesOn && waveShare != null) m.waves = 1f - (float)waveShare[k];
                double q = load > 0.0 && rivers.flow[before] > 0f ? deltaLoad[k] / rivers.flow[before] / (load / flow) : 1.0;
                m.mud = (float)(0.6 + 0.4 * q / (1.0 + q)); // against the mean of the planet's rivers
            }
            riverMouths.Add(m);
        }
        mouthKey = key;
    }

    List<Mouth> NetMouths(ChannelNet net)
    {
        if (net.mouths != null) return net.mouths;
        net.arms ??= ArmReaches(net, channelNets.IndexOf(net));
        net.mouths = new List<Mouth>();
        foreach (var r in net.arms)
            if (r.open)
                net.mouths.Add(new Mouth
                {
                    reach = r, water = r.water[r.water.Length - 1], salt = r.salt, waves = (float)net.waves, mud = 0.8f,
                    atX = r.x0 + r.lineX[r.lineX.Length - 1], atY = r.y0 + r.lineY[r.lineY.Length - 1]
                });
        return net.mouths;
    }

    // The mouths whose water can be in a rectangle of the world, making those that are missing.
    List<(Mouth mouth, float shift)> MouthsNear(float x, float y, float across, float up)
    {
        var found = new List<(Mouth mouth, float shift)>();
        if (!MouthsOn) return found;
        EnsureMouthList();
        mouthClock++;
        var missing = new List<Mouth>();
        void Look(Mouth m, bool arm)
        {
            if (m.none) return;
            float reach = (2.2f * PlumeKm(m.water, mouths) / RiverCellKm + (arm ? 0.6f : 1.5f)) / RiverPerView; // with the sea's help, and what is not known yet of where it is
            float mx = (float)(m.ready ? m.x : m.atX) / RiverPerView, my = (float)(m.ready ? m.y : m.atY) / RiverPerView - LatitudeSpan;
            if (my + reach < y || my - reach > y + up) return;
            float shift = PlanetPeriod * Mathf.Floor((x + across + reach - mx) / PlanetPeriod);
            if (mx + shift + reach < x) return;
            if (!m.ready) missing.Add(m);
            m.used = mouthClock;
            found.Add((m, shift));
        }
        foreach (var m in riverMouths) Look(m, false);
        if (ChannelsOn)
            for (int k = 0; k < channelNets.Count; k++)
            {
                var net = channelNets[k];
                const float far = 3f; // cells of the planet grid: no arm has so much water that its mud goes further
                float low = (net.y0 - far) / RiverPerView - LatitudeSpan, left = (net.x0 - far) / RiverPerView, side = (net.w + 2f * far) / RiverPerView;
                if (low > y + up || low + (net.h + 2f * far) / RiverPerView < y || left + PlanetPeriod * Mathf.Floor((x + across - left) / PlanetPeriod) + side < x) continue;
                if (!net.ready) EnsureChannels(net.x0 / (float)RiverPerView, net.y0 / (float)RiverPerView - LatitudeSpan, net.w / (float)RiverPerView, net.h / (float)RiverPerView);
                if (net.lost) continue;
                foreach (var m in NetMouths(net)) Look(m, true);
            }
        if (missing.Count > 0) MakeMouths(missing, useBurst);
        found.RemoveAll(f => f.mouth.none);
        return found;
    }

    void MakeMouths(List<Mouth> missing, bool burst)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        if (MeandersOn) // their courses first, all at once
        {
            reachClock++;
            var courses = new List<Reach>();
            foreach (var m in missing)
                foreach (var r in new[] { m.reach, m.above })
                {
                    if (r == null) continue;
                    r.used = reachClock;
                    if (!r.ready && !courses.Contains(r)) courses.Add(r);
                }
            if (courses.Count > 0) MakeReaches(courses, burst);
        }
        var jobs = new List<PlumeJob>();
        var of = new List<Mouth>();
        try
        {
            foreach (var m in missing)
            {
                m.ready = true;
                if (FindMouth(m)) { jobs.Add(PlumeWork(m)); of.Add(m); }
                else m.none = true;
            }
            if (jobs.Count == 0) return;
            var jobWatch = System.Diagnostics.Stopwatch.StartNew();
            if (burst)
            {
                var handles = new NativeArray<JobHandle>(jobs.Count, Allocator.Temp);
                for (int k = 0; k < jobs.Count; k++) handles[k] = jobs[k].Schedule();
                JobHandle.CompleteAll(handles);
                handles.Dispose();
            }
            else foreach (var job in jobs) job.Execute();
            mouthJobMs = (float)jobWatch.Elapsed.TotalMilliseconds;
            mouthState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                       : jobs[0].probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            for (int k = 0; k < jobs.Count; k++)
            {
                of[k].plume = jobs[k].mud.ToArray();
                of[k].totals = jobs[k].totals.ToArray();
            }
        }
        finally { foreach (var job in jobs) job.Dispose(); }
        int ready = 0;
        foreach (var m in AllMouths()) if (m.plume != null) ready++;
        if (ready > MouthsKept) // only those asked for now stay
            foreach (var m in AllMouths()) if (m.plume != null && m.used < mouthClock) { m.ready = false; m.plume = null; }
        mouthMade = missing.Count;
        mouthMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    IEnumerable<Mouth> AllMouths()
    {
        foreach (var m in riverMouths) yield return m;
        foreach (var net in channelNets) if (net.mouths != null) foreach (var m in net.mouths) yield return m;
    }

    // Heights over the sea, with the coast of the near pictures.
    float[] MouthGround(double x, double y, int w, int h, float step)
    {
        float left = (float)(x / RiverPerView), low = (float)(y / RiverPerView - LatitudeSpan);
        float[] heights = RiverHeights(left, low, w, h, step);
        ErodeHeights(heights, w, left + 0.5f * step, low + 0.5f * step, step);
        AddChannels(heights, w, left + 0.5f * step, low + 0.5f * step, step);
        for (int i = 0; i < heights.Length; i++) heights[i] -= threshold;
        return heights;
    }

    float[] mouthGround; // from FindMouth to PlumeWork, of the same mouth
    double mouthCarryX, mouthCarryY;

    // The end of its course, the last place where that leaves the land, and which way the sea is.
    bool FindMouth(Mouth m)
    {
        var px = new List<float>();
        var py = new List<float>();
        void Course(Reach r)
        {
            if (r == null) return;
            int first = px.Count;
            if (MeandersOn) { px.AddRange(r.x); py.AddRange(r.y); }
            else ReachLine(r, px, py);
            for (int i = first; i < px.Count; i++) { px[i] += r.x0; py[i] += r.y0; }
        }
        Course(m.above);
        int joint = px.Count;
        Course(m.reach);
        if (joint > 0 && joint < px.Count) // of a planet that goes round, on the same side
        {
            float round = RiverW * Mathf.Round((px[joint] - px[joint - 1]) / RiverW);
            for (int i = 0; i < joint; i++) px[i] += round;
        }
        float Long(int i) => new Vector2(px[i + 1] - px[i], py[i + 1] - py[i]).magnitude;
        int from = px.Count - 1;
        for (float far = 0f; from > 0 && far < 3f; from--) far += Long(from - 1); // its last 117 km
        px.RemoveRange(0, from);
        py.RemoveRange(0, from);
        float x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
        for (int i = 0; i < px.Count; i++) { x0 = Mathf.Min(x0, px[i]); x1 = Mathf.Max(x1, px[i]); y0 = Mathf.Min(y0, py[i]); y1 = Mathf.Max(y1, py[i]); }
        const float margin = 0.5f;
        int gx = Mathf.FloorToInt((x0 - margin) * MouthPer), gy = Mathf.FloorToInt((y0 - margin) * MouthPer);
        int w = Mathf.CeilToInt((x1 + margin) * MouthPer) - gx, h = Mathf.CeilToInt((y1 + margin) * MouthPer) - gy;
        float[] ground = MouthGround(gx / (double)MouthPer, gy / (double)MouthPer, w, h, 1f / (RiverPerView * MouthPer));
        if (!Shore(px, py, ground, w, h, gx / (double)MouthPer, gy / (double)MouthPer, 1.0 / MouthPer, 0, px.Count - 1, out int at, out double t)) return false;
        m.x = px[at] + t * (px[at + 1] - px[at]);
        m.y = py[at] + t * (py[at + 1] - py[at]);

        // Where the sea is, 8 km round: the waves' sea goes along the coast and not into it.
        Seaward(ground, w, h, m.x * MouthPer - gx, m.y * MouthPer - gy, 7, out double outX, out double outY);
        double carryX = 0.0, carryY = 0.0;
        if (WavesOn) SeaCarries(m, out carryX, out carryY);
        double on = carryX * outX + carryY * outY;
        carryX -= 0.7 * on * outX;
        carryY -= 0.7 * on * outY;

        double spread = PlumeKm(m.water, mouths) / RiverCellKm;
        m.cell = PlumeAcross * spread / PlumeN;
        m.wide = RiverMetres(m.water) / (1000.0 * RiverCellKm) * MouthWidening(m);
        m.originX = m.x + 0.95 * spread * carryX - 0.5 * PlumeN * m.cell;
        m.originY = m.y + 0.95 * spread * carryY - 0.5 * PlumeN * m.cell;
        mouthGround = MouthGround(m.originX, m.originY, PlumeN, PlumeN, (float)(m.cell / RiverPerView));
        int low = at, high = at + 1;
        for (float far = 0f; low > 0 && far < 1.5f / MouthPer; low--) far += Long(low - 1);
        for (float far = 0f; high < px.Count - 1 && far < 1.5f / MouthPer; high++) far += Long(high);
        // The shore again, now finer.
        if (m.cell < 1.0 / MouthPer && Shore(px, py, mouthGround, PlumeN, PlumeN, m.originX, m.originY, m.cell, low, high, out int finer, out double t2))
        {
            at = finer;
            t = t2;
            m.x = px[at] + t * (px[at + 1] - px[at]);
            m.y = py[at] + t * (py[at + 1] - py[at]);
        }

        // With Sand, through the beach that is before it, and the bars beyond are open where the river is drawn over them.
        if (SandOn)
        {
            float step = (float)(m.cell / RiverPerView);
            for (int i = 0; i < mouthGround.Length; i++) mouthGround[i] += threshold;
            AddSand(mouthGround, null, PlumeN, (float)(m.originX / RiverPerView) + 0.5f * step, (float)(m.originY / RiverPerView - LatitudeSpan) + 0.5f * step, step);
            for (int i = 0; i < mouthGround.Length; i++) mouthGround[i] -= threshold;
            bool beach = true;
            double x = m.x, y = m.y, gap = 0.0;
            for (int i = at; i < px.Count - 1; i++)
            {
                double dx = px[i + 1] - px[i], dy = py[i + 1] - py[i], part = 0.5 * m.cell;
                int steps = Mathf.Max(1, Mathf.CeilToInt((float)(System.Math.Sqrt(dx * dx + dy * dy) / part)));
                for (int s = 0; s < steps; s++)
                {
                    double u = (double)s / steps;
                    if (i == at && u < t) continue;
                    int cx = (int)System.Math.Floor((px[i] + u * dx - m.originX) / m.cell), cy = (int)System.Math.Floor((py[i] + u * dy - m.originY) / m.cell);
                    if (cx < 0 || cy < 0 || cx >= PlumeN || cy >= PlumeN) { beach = false; continue; }
                    if (mouthGround[cy * PlumeN + cx] < 0f) { if ((gap += part) > 2.0 / MouthPer) beach = false; continue; }
                    if (beach)
                    {
                        gap = 0.0;
                        at = i;
                        t = u;
                        x = px[i] + u * dx;
                        y = py[i] + u * dy;
                    }
                    else
                        for (int k = 0; k < 4; k++) mouthGround[Mathf.Min(PlumeN - 1, cy + k / 2) * PlumeN + Mathf.Min(PlumeN - 1, cx + k % 2)] = -0.001f;
                }
            }
            m.x = x;
            m.y = y;
        }

        // It comes out between the way it was going and the way the sea is.
        int back = at;
        for (float far = 0f; back > 0 && far < 2.0 * m.wide; back--) far += Long(back - 1);
        double goX = m.x - px[back], goY = m.y - py[back], go = System.Math.Sqrt(goX * goX + goY * goY);
        Seaward(mouthGround, PlumeN, PlumeN, (m.x - m.originX) / m.cell, (m.y - m.originY) / m.cell, Mathf.Clamp((int)(3.0 * m.wide / m.cell), 3, 14), out outX, out outY);
        if (go > 1e-9 && goX * outX + goY * outY > 0.0) { outX += 0.7 * goX / go; outY += 0.7 * goY / go; }
        Unit(ref outX, ref outY);
        m.axisX = outX;
        m.axisY = outY;
        m.barX = outX + 0.6 * carryX; // oblique waves push it to one side (Nardin and Fagherazzi 2012)
        m.barY = outY + 0.6 * carryY;
        Unit(ref m.barX, ref m.barY);
        mouthCarryX = carryX;
        mouthCarryY = carryY;

        m.lineX = px.ToArray();
        m.lineY = py.ToArray();
        m.along = new float[px.Count];
        m.along[at] = (float)t * Long(at);
        for (int i = at - 1; i >= 0; i--) m.along[i] = m.along[i + 1] + Long(i);
        for (int i = at + 1; i < px.Count; i++) m.along[i] = m.along[i - 1] - Long(i - 1);
        return true;
    }

    PlumeJob PlumeWork(Mouth m)
    {
        return new PlumeJob
        {
            heights = In(mouthGround), mud = Out<float>(PlumeN * PlumeN), totals = new NativeArray<double>(PlumeJob.Totals, Allocator.TempJob), probe = new NativeArray<int>(1, Allocator.TempJob),
            n = PlumeN, x = (m.x - m.originX) / m.cell, y = (m.y - m.originY) / m.cell, axisX = m.axisX, axisY = m.axisY, core = System.Math.Min(16.0, JetCore * m.wide / m.cell),
            carryX = mouthCarryX, carryY = mouthCarryY, far = PlumeN / PlumeAcross, strength = m.mud, salt = (uint)seed * 31u + m.salt
        };
    }

    static void Unit(ref double x, ref double y)
    {
        double l = System.Math.Sqrt(x * x + y * y);
        if (l < 1e-12) { x = 1.0; y = 0.0; return; }
        x /= l;
        y /= l;
    }

    // The last point of a line, between two of its points, with land at it.
    static bool Shore(List<float> px, List<float> py, float[] ground, int w, int h, double left, double low, double cell, int from, int to, out int at, out double t)
    {
        at = 0;
        t = 1.0;
        for (int i = to - 1; i >= from; i--)
        {
            double dx = px[i + 1] - px[i], dy = py[i + 1] - py[i];
            int steps = Mathf.Max(1, Mathf.CeilToInt((float)(2.0 * System.Math.Sqrt(dx * dx + dy * dy) / cell)));
            for (int s = steps; s >= 0; s--)
            {
                double u = (double)s / steps;
                int x = (int)System.Math.Floor((px[i] + u * dx - left) / cell), y = (int)System.Math.Floor((py[i] + u * dy - low) / cell);
                if (x < 0 || y < 0 || x >= w || y >= h || ground[y * w + x] < 0f) continue;
                at = i;
                t = u;
                return true;
            }
        }
        return false;
    }

    static void Seaward(float[] ground, int w, int h, double x, double y, int r, out double outX, out double outY)
    {
        outX = outY = 0.0;
        for (int j = Mathf.Max(0, (int)y - r); j <= Mathf.Min(h - 1, (int)y + r); j++)
            for (int i = Mathf.Max(0, (int)x - r); i <= Mathf.Min(w - 1, (int)x + r); i++)
            {
                double dx = i + 0.5 - x, dy = j + 0.5 - y;
                if (dx * dx + dy * dy > r * r) continue;
                double side = ground[j * w + i] < 0f ? 1.0 : -1.0;
                outX += side * dx;
                outY += side * dy;
            }
        Unit(ref outX, ref outY);
    }

    // Which way the waves and their wind move the water before a mouth, in speeds of the mud's own spreading.
    void SeaCarries(Mouth m, out double x, out double y)
    {
        x = y = 0.0;
        double ex = 0.0, ey = 0.0, energy = 0.0;
        int cx = (int)System.Math.Floor(m.x), cy = (int)System.Math.Floor(m.y), n = 0;
        for (int r = 1; r <= 2 && n == 0; r++)
            for (int j = Mathf.Max(0, cy - r); j <= Mathf.Min(RiverH - 1, cy + r); j++)
                for (int i = cx - r; i <= cx + r; i++)
                {
                    int c = j * RiverW + (i % RiverW + RiverW) % RiverW;
                    double tall = waveField.height[c];
                    if (tall <= 0.0) continue;
                    n++;
                    ex += waveField.u[c];
                    ey += waveField.v[c];
                    energy += tall * tall;
                }
        if (n == 0 || energy <= 0.0) return;
        double height = waves * System.Math.Sqrt(energy / n), most = 0.85 * System.Math.Min(1.0, height / 1.5); // under 1, or no water could go against it
        x = most * ex / energy;
        y = most * ey / energy;
    }

    // ---------------------------------------------------------------------------------
    // The picture
    // ---------------------------------------------------------------------------------

    float[] bigBar; // of the near picture: the bars under the water

    // The bars on a w-wide grid of heights whose first point is (x, y). Null = none.
    float[] AddBars(float[] heights, float[] raw, int w, float x, float y, float step)
    {
        if (!MouthsOn) return null;
        int rows = heights.Length / w;
        double pixel = (double)step * RiverPerView;
        float[] was = raw != null ? (float[])heights.Clone() : null;
        NativeArray<float> ground = default, bar = default;
        try
        {
            foreach (var (m, shift) in MouthsNear(x, y, w * step, rows * step))
            {
                double far = JetCore * m.wide * (1.0 - 0.35 * m.waves) / pixel; // in points of the picture; waves bring it up to 35% closer (Nardin and Fagherazzi 2012)
                if (far < 5.0) continue; // too small to have a shape here
                double mx = m.x / pixel + (shift - (double)x) / step, my = m.y / pixel - ((double)y + LatitudeSpan) / step;
                int x0 = Mathf.Max(0, (int)System.Math.Floor(mx - 1.5 * far)), x1 = Mathf.Min(w, (int)System.Math.Ceiling(mx + 1.5 * far)),
                    y0 = Mathf.Max(0, (int)System.Math.Floor(my - 1.5 * far)), y1 = Mathf.Min(rows, (int)System.Math.Ceiling(my + 1.5 * far));
                if (x0 >= x1 || y0 >= y1) continue;
                if (!ground.IsCreated) { ground = In(heights); bar = new NativeArray<float>(heights.Length, Allocator.TempJob); }
                Rows(new BarJob
                {
                    heights = ground, bar = bar, w = w, row = y0, left = x0, right = x1, originX = -mx / far, originY = -my / far, step = 1.0 / far,
                    axisX = m.barX, axisY = m.barY, strength = System.Math.Min(1.0, 2.0 * mouths) * (1.0 - 0.6 * m.waves), sea = threshold, salt = (uint)seed * 31u + m.salt
                }, y1 - y0, useBurst);
            }
            if (!ground.IsCreated) return null;
            ground.CopyTo(heights);
            if (raw != null) for (int i = 0; i < raw.Length; i++) raw[i] += heights[i] - was[i];
            return bar.ToArray();
        }
        finally
        {
            if (ground.IsCreated) ground.Dispose();
            if (bar.IsCreated) bar.Dispose();
        }
    }

    static readonly Color32 Muddy = Hex("A48A58"), MuddyThin = Hex("7FB3A0"), UnderSand = Hex("D6C48E");

    void PaintMouths(Color32[] pixels, int n, int rows, float[] heights)
    {
        if (!MouthsOn) return;
        double pixel = (double)bigScale / n * RiverPerView; // cells of the planet grid
        NativeArray<float> mud = default;
        try
        {
            foreach (var (m, shift) in MouthsNear(bigOrigin.x, bigOrigin.y, bigScale, bigScale * rows / n))
            {
                double left = (m.originX + ((double)shift - bigOrigin.x) * RiverPerView) / pixel, low = (m.originY - ((double)bigOrigin.y + LatitudeSpan) * RiverPerView) / pixel, side = PlumeN * m.cell / pixel;
                int x0 = Mathf.Max(0, (int)System.Math.Floor(left)), x1 = Mathf.Min(n, (int)System.Math.Ceiling(left + side)), y0 = Mathf.Max(0, (int)System.Math.Floor(low)), y1 = Mathf.Min(rows, (int)System.Math.Ceiling(low + side));
                if (x0 >= x1 || y0 >= y1) continue;
                if (!mud.IsCreated) mud = new NativeArray<float>(pixels.Length, Allocator.TempJob);
                using NativeArray<float> from = In(m.plume);
                double step = pixel / m.cell;
                Rows(new PlumeReadJob { mud = mud, from = from, w = n, n = PlumeN, row = y0, left = x0, right = x1, originX = (0.5 - left) * step, originY = (0.5 - low) * step, step = step }, y1 - y0, useBurst);
            }
            float shown = Mathf.Min(1f, 4f * mouths); // the first quarter of the slider also fades it in
            float[] muddy = mud.IsCreated ? mud.ToArray() : null; // read from here: one by one from the native array it took 10 ms
            if (muddy == null && bigBar == null) return;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (heights[i] >= threshold) continue;
                float s = muddy != null ? muddy[i] : 0f;
                if (s > 0f) pixels[i] = Color32.Lerp(pixels[i], Color32.Lerp(MuddyThin, Muddy, 1.4f * s - 0.1f), shown * Mathf.Min(0.92f, 1.6f * s));
                if (bigBar != null && bigBar[i] > 0f) pixels[i] = Color32.Lerp(pixels[i], UnderSand, 0.5f * bigBar[i]);
            }
        }
        finally { if (mud.IsCreated) mud.Dispose(); }
    }

    // The rivers get wider up to the shore, and their water takes the colour of the mud. Returns how much, per pixel.
    float[] WidenMouths(float[] cover, int n, int rows, float from)
    {
        if (!MouthsOn) return null;
        float[] mud = null;
        float scale = n / bigScale / RiverPerView;
        foreach (var (m, shift) in MouthsNear(bigOrigin.x, bigOrigin.y, bigScale, bigScale * rows / n))
        {
            if (m.water < from) continue; // not drawn at this size
            float river = RiverPixels(m.water, from, n, bigScale), more = MouthWidening(m) - 1f, fall = MouthFunnel * (1f + more) * river, alpha = RiverAlpha(m.water / from);
            int first = 0;
            while (first < m.along.Length - 1 && m.along[first] * scale > 3f * fall) first++;
            var origin = new Vector2((shift - bigOrigin.x) * n / bigScale, (-LatitudeSpan - bigOrigin.y) * n / bigScale);
            mud ??= new float[cover.Length];
            float Near(int i) // 1 at the shore, 0 where the widening begins
            {
                float s = Mathf.Max(0f, m.along[i] * scale) / fall;
                return Mathf.Max(0f, Mathf.Exp(-s) - 0.0498f * Mathf.Min(1f, s / 3f));
            }
            Trace(cover, n, rows, m.lineX, m.lineY, first, m.lineX.Length, origin, scale, i => new Vector2(river * (1f + more * Near(i)), alpha), river * (1f + Mathf.Max(0f, more)));
            Trace(mud, n, rows, m.lineX, m.lineY, first, m.lineX.Length, origin, scale, i => new Vector2(river * (1f + more * Near(i)) + 1f, Mathf.Min(1f, 4f * mouths) * m.mud * Near(i)), river * (1f + Mathf.Max(0f, more)) + 1f, true); // from the shore inland: the mud is thickest there
        }
        return mud;
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float mouthsWaiting;
    bool mouthsHeld;

    void MouthsSlider()
    {
        if (!mouthsHeld) mouthsWaiting = mouths;
        bool before = GUI.changed;
        GUI.changed = false;
        mouthsWaiting = R2(Slider("Mouths", mouthsWaiting, 0f, 1f, "0.00",
            "What the rivers do where they reach the sea: they widen, their muddy water goes out and the waves' sea carries it along the coast, and a bar of sand grows under the water before them. 0 = they end at the shore. 0.5 = as on the Earth: mouths twice as wide as the river, and mud as large as that of rivers with their water. 1 = three times as wide, and twice the mud. Where the waves win, narrow mouths and small bars. Only in the pictures closer than the view; the land does not change. Applied when you let go."));
        if (GUI.changed) mouthsHeld = true;
        GUI.changed = before;
        if (!mouthsHeld || GUIUtility.hotControl != 0) return;
        mouthsHeld = false;
        if (mouths == mouthsWaiting) return;
        mouths = mouthsWaiting;
        GUI.changed = true;
    }

    string MouthSummary()
    {
        if (!MouthsOn) return "";
        int made = 0;
        double km2 = 0.0, farthest = 0.0;
        foreach (var m in AllMouths())
        {
            if (m.plume == null) continue;
            made++;
            double km = m.cell * RiverCellKm;
            km2 += m.totals[PlumeJob.TotalCells] * km * km;
            farthest = System.Math.Max(farthest, m.totals[PlumeJob.TotalFarthest] * km);
        }
        return made == 0 ? $"mouths {F(mouths)}: shown in the pictures closer than the view, where a river reaches the sea"
            : $"mouths {F(mouths)}: {made} looked at, {km2 / made:0} km² of muddy water each on average, {farthest:0} km from the mouth at most; the last {mouthMade} new in {mouthMs:0} ms, {mouthJobMs:0} of them spreading ({GridNoiseJob<Simplex2D<Simplex>>.StateName(mouthState)})";
    }

    // Burst check, mouths: some rivers and arms in plain C# and with Burst; that they reach the sea; their area against the one asked for;
    // that the bars do not touch the land or come out of the water; and a window against the same one moved a quarter.
    string MouthCheck()
    {
        if (!MouthsOn) return "";
        EnsureMouthList();
        var some = new List<Mouth>();
        for (int k = 0; k < 24 && riverMouths.Count > 0; k++) some.Add(riverMouths[(int)((long)k * riverMouths.Count / 24)]);
        if (ChannelsOn)
        {
            for (int q = 0; q < 4; q++) EnsureChannels(0.25f * q * PlanetPeriod, -LatitudeSpan, 0.25f * PlanetPeriod, 2f * LatitudeSpan);
            for (int k = 0, taken = 0; k < channelNets.Count && taken < 12; k++)
                if (!channelNets[k].lost) foreach (var m in NetMouths(channelNets[k])) if (taken++ < 12) some.Add(m);
        }
        if (MeandersOn)
        {
            var courses = new List<Reach>();
            reachClock++;
            foreach (var m in some)
                foreach (var r in new[] { m.reach, m.above })
                {
                    if (r == null) continue;
                    r.used = reachClock;
                    if (!r.ready && !courses.Contains(r)) courses.Add(r);
                }
            if (courses.Count > 0) MakeReaches(courses, useBurst);
        }
        int differ = 0, none = 0, dry = 0, edge = 0;
        double managedMs = 0.0, burstMs = 0.0, most = 0.0;
        var watch = new System.Diagnostics.Stopwatch();
        foreach (var of in some)
        {
            var m = new Mouth { reach = of.reach, above = of.above, water = of.water, waves = of.waves, mud = of.mud, salt = of.salt, atX = of.atX, atY = of.atY };
            if (!FindMouth(m)) { none++; continue; }
            PlumeJob a = PlumeWork(m), b = PlumeWork(m);
            try
            {
                watch.Restart();
                a.Execute();
                managedMs = System.Math.Max(managedMs, watch.Elapsed.TotalMilliseconds);
                watch.Restart();
                b.Schedule().Complete();
                burstMs = System.Math.Max(burstMs, watch.Elapsed.TotalMilliseconds);
                for (int i = 0; i < a.mud.Length; i++)
                {
                    if (a.mud[i] != b.mud[i]) differ++;
                    if (b.mud[i] > 0f && b.heights[i] < 0f && (i < PlumeN || i >= PlumeN * (PlumeN - 1) || i % PlumeN == 0 || i % PlumeN == PlumeN - 1)) edge++;
                }
                if (b.totals[PlumeJob.TotalCells] == 0.0) dry++;
                double km = m.cell * RiverCellKm;
                most = System.Math.Max(most, b.totals[PlumeJob.TotalCells] * km * km / (PlumeArea * 2.0 * mouths * System.Math.Pow(m.water, PlumePower)));
            }
            finally { a.Dispose(); b.Dispose(); }
        }

        // The picture of 20 km before the largest river.
        Mouth big = null;
        foreach (var m in riverMouths) if (big == null || m.water > big.water) big = m;
        if (big == null) return "\nmouths: no river reaches the sea";
        if (!big.ready)
        {
            big.used = ++mouthClock;
            MakeMouths(new List<Mouth> { big }, useBurst);
        }
        int n = BigN, shift = n / 4, changed = 0, land = 0, over = 0, raised = 0;
        const float step = ClosestScale / BigN;
        float x = (float)((big.none ? big.atX : big.x) / RiverPerView) - 0.5f * ClosestScale, y = (float)((big.none ? big.atY : big.y) / RiverPerView) - LatitudeSpan - 0.5f * ClosestScale;
        float[] Near(float left, bool bars)
        {
            float[] h = RiverHeights(left, y, n, n, step);
            ErodeHeights(h, n, left + 0.5f * step, y + 0.5f * step, step);
            AddChannels(h, n, left + 0.5f * step, y + 0.5f * step, step);
            if (bars) AddBars(h, null, n, left + 0.5f * step, y + 0.5f * step, step);
            return h;
        }
        float[] old = Near(x, false), here = Near(x, true), there = Near(x + shift * step, true);
        for (int i = 0; i < here.Length; i++)
        {
            if (i % n >= shift && Mathf.Abs(here[i] - there[i - shift]) > 2e-4f) changed++;
            if (here[i] == old[i]) continue;
            raised++;
            if (old[i] >= threshold) land++;
            if (here[i] >= threshold) over++;
        }
        return $"\nmouths: {riverMouths.Count} rivers of the planet reach the sea; {some.Count} of them and of the arms: managed {managedMs:0} ms at most, Burst {burstMs:0} ms, {differ} cells differ; {none} without a shore, {dry} without water before them, {edge} cells of mud at the edge of their grid; " +
               $"area at most {most:0.00} of the one asked for; the 20 km window of the largest river: {raised} points of bars, {land} on land, {over} out of the water; moved a quarter: {changed} change";
    }
}
