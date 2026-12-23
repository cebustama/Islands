using System.Collections.Generic;
using UnityEngine;

using static Islands.Noise;

// PL-14, R1 and R2: a river that narrows, and what the water does there. Asked and accepted by Claudio on 2026-12-23.
// Research: Documentation~/research/2026-12-23-river-reach.md; the rule is NarrowRule, the drawing RiverBedJob.
//
// - *Narrows*: each river is narrower where it is steep and the rock is hard, and has short gorges, 12 widths long, one at most
//   in each 60: a die with the salt of the stretch, likelier where it is steep and hard. As deep as it is narrow.
// - *Rapids*: in the last half of a gorge the water runs up to 2.2 times as fast, white; after it a pool 1.65 times as deep, and
//   along its banks the water turns back upstream.
// - No height changes (D-HZ-18): a gorge shows in the water, not in the land. The arms of the deltas, the streams and the oxbows
//   stay as they were, and so do the pictures from farther than 20 km, which draw a river with its mean width.
// - What a stretch carries is worked out once, whatever the two controls say; they only mix it, in the job.
public partial class NoiseLab
{
    [SerializeField, Range(0f, 1f)] float narrows = 0f, rapids = 0f; // 0 = off: the same bits as before

    // R2b (research/2026-12-23-river-legible.md): how fast the water runs back along the banks of the pool, of the jet; and the rocks of the
    // rapids, 0 = none, the bits of before. A code with Rapids and no Eddy is from before it, when it was 0.17.
    const float EddyNow = 0.34f, EddyBefore = 0.17f;
    [SerializeField, Range(0f, 0.5f)] float eddy = EddyNow;
    [SerializeField, Range(0f, 1f)] float rocks = 0f;

    static double EddyBack(float eddy) => System.Math.Round(100.0 + 100.0 * eddy) / 100.0; // 0.17 is 1.17 to the bit

    float[] narrowNoise;     // per cell of the planet grid: the noise by which Rock makes it hard (NoiseLab.Erosion)
    int narrowSeed;

    bool NarrowsOn => narrows > 0f || rapids > 0f;

    void NarrowsSliders()
    {
        if (!CellsShown) return;
        narrows = R2(Slider("Narrows", narrows, 0f, 1f, "0.00",
            "How much a river narrows. Where it is steep and the rock is hard it runs in a narrower and deeper bed, and here and there through a gorge, 12 widths long and 0.3 to 0.6 of its width, as deep as it is narrow. 0 = every river as wide as its water says. 1 = as found in rivers measured. The land does not change: no walls. Only in Colour: Ground, closer than 20 km."));
        rapids = R2(Slider("Rapids", rapids, 0f, 1f, "0.00",
            "What the water does at a gorge: in its last half it runs up to 2.2 times as fast, white; after it comes a pool, 1.65 times as deep, and along its banks the water turns back upstream (that needs Narrows too). 0 = none. 1 = as found in rivers measured. Only in Colour: Ground, closer than 20 km."));
        if (rapids <= 0f) return;
        eddy = R2(Slider("Eddy", eddy, 0f, 0.5f, "0.00",
            "How fast the water turns back along the banks of the pool, against the jet in its middle. 0 = it only stands still there. 0.17 = as measured. 0.34 = twice that, to be felt when swimming: the river carries the same water, faster down the middle."));
        rocks = R2(Slider("Rocks", rocks, 0f, 1f, "0.00",
            "Large rocks that stand out of the white water, with a wake of foam that says which way it runs. They block who swims; the current is not turned aside. 0 = none. 0.5 = one in each 40 m of rapid. 1 = one in each 20."));
    }

    // What NarrowRule needs of a stretch: at each point of its course, and at each place for a gorge.
    void NarrowsOf(Reach r)
    {
        if (r.bedNarrow != null) return;
        int n = r.bedQ.Length, places = (int)(r.bedP[n - 1] / NarrowRule.Every) + 1;
        r.bedNarrow = new double[n];
        r.bedGorges = new double[RiverBedJob.Gorge * places];
        for (int i = 0; i < n; i++) r.bedNarrow[i] = 1.0;
        int nodes = r.level.Length;
        if (r.lineX != null || nodes < 2) return; // an arm of a delta runs over what the river left: nothing narrows it
        if (narrowNoise == null || narrowSeed != seed)
        {
            int keep = burstState;
            narrowNoise = new float[RiverW * RiverH];
            SampleInto(narrowNoise, new NoiseField(NoiseType.SimplexPerlinOnSimplex, 1f, 4, 2, 0.5f), seed + 9 * 7919, RiverW, RiverH, // as Erode
                       0.5f / RiverPerView, -LatitudeSpan + 0.5f / RiverPerView, 1f / RiverPerView);
            burstState = keep;
            narrowSeed = seed;
        }
        // From node to node of the planet: how hard each is, and the slope between each two.
        var hard = new double[nodes];
        var slope = new double[nodes - 1];
        for (int k = 0; k < nodes; k++)
        {
            int c = k < r.cells.Length ? r.cells[k] : RiverNext(r.cells[r.cells.Length - 1]);
            hard[k] = System.Math.Min(1.0, System.Math.Max(0.0, 0.5 + 1.5 * narrowNoise[c]));
            if (k + 1 < nodes) slope[k] = System.Math.Max(0.0, ((double)r.level[k] - r.level[k + 1]) * MetresPerHeight / (RiverCellKm * 1000.0 * ((rivers.dir[c] & 1) == 1 ? 1.4142135623730951 : 1.0)));
        }
        double Between(double[] v, double u)
        {
            u = System.Math.Min(v.Length - 1.0, System.Math.Max(0.0, u));
            int k = System.Math.Min(v.Length - 2, (int)u);
            return v.Length == 1 ? v[0] : v[k] + (u - k) * (v[k + 1] - v[k]);
        }
        double end = r.u[n - 1];
        var steep = new double[n];
        for (int i = 0; i < n; i++)
        {
            double u = r.u[i], c = NarrowRule.Smooth(Between(slope, u - 0.5), r.bedQ[i], Between(hard, u), out steep[i]); // a slope holds halfway between its nodes: two stretches in a row agree where they join
            double fade = r.open || r.arms ? System.Math.Min(1.0, 4.0 * (end - u)) : 1.0; // it meets the sea, a lake or its delta as wide as they expect
            r.bedNarrow[i] = 1.0 + fade * (c - 1.0);
        }
        for (int m = 0, i = 0; m < places; m++)
        {
            double begins = NarrowRule.Every * m + NarrowRule.Early + NarrowRule.Room * Share(3 * m);
            if (begins + NarrowRule.After > r.bedP[n - 1]) break;
            while (r.bedP[i] < begins + 0.5 * NarrowRule.Long) i++;
            if ((r.open || r.arms) && end - r.u[i] < 0.25) break;
            if (Share(3 * m + 1) >= NarrowRule.Chance(steep[i], Between(hard, r.u[i]))) continue;
            r.bedGorges[RiverBedJob.Gorge * m] = begins;
            r.bedGorges[RiverBedJob.Gorge * m + 1] = NarrowRule.GorgeLeast + NarrowRule.GorgeMore * Share(3 * m + 2);
            r.bedGorges[RiverBedJob.Gorge * m + 2] = System.Math.Max(1.0, System.Math.Floor(NarrowRule.Riffle * RiverBedJob.WidthBy * System.Math.Sqrt(r.bedQ[i]) / RiverBedJob.RockEvery));
        }
        double Share(int i) => 0.5 + 0.5 * RiverBedJob.Value(i, r.salt ^ 0x6A09E667u ^ (uint)seed * 0x9E3779B1u); // 0 to 1
    }

    string NarrowsSummary() => NarrowsOn ? $"; narrows {F(narrows)}, rapids {F(rapids)}, eddy {F(eddy)}, rocks {F(rocks)}" : "";

    // ---------------------------------------------------------------------------------
    // Where they are, and the check
    // ---------------------------------------------------------------------------------

    struct Gorge { public double x, y, toX, toY, width, water, factor, whiteX, whiteY, downX, downY; } // units: its end, and the way it runs; m; m³/s; of the width; units: the middle of its white water, and the way it runs there

    // The gorges of the stretches near the view, `across` views to each side, and the kilometres of river there.
    List<Gorge> GorgesNear(float across, out double km) =>
        GorgesNear((float)(ViewX / (double)UnitsPerView) + 0.5f, (float)(ViewY / (double)UnitsPerView - LatitudeSpan) + 0.5f, across, out km);

    // The same around any point, in views.
    List<Gorge> GorgesNear(float midX, float midY, float across, out double km)
    {
        var found = new List<Gorge>();
        const double cell = UnitsPerView / RiverPerView;
        km = 0.0;
        float x = midX - across, y = midY - across;
        foreach (var (r, shift) in BedReaches(x, y, 2f * across, 2f * across))
        {
            if (r.lineX != null) continue;
            BedOf(r);
            NarrowsOf(r);
            double ox = r.x0 + (double)shift * RiverPerView, oy = r.y0;
            for (int i = 1; i < r.bedP.Length; i++)
            {
                double dx = (double)r.bedX[i] - r.bedX[i - 1], dy = (double)r.bedY[i] - r.bedY[i - 1];
                km += System.Math.Sqrt(dx * dx + dy * dy) * RiverCellKm;
            }
            for (int m = 0, i = 1; RiverBedJob.Gorge * m < r.bedGorges.Length; m++)
            {
                if (r.bedGorges[RiverBedJob.Gorge * m + 1] <= 0.0) continue;
                void Place(double p, out double px, out double py)
                {
                    while (i + 1 < r.bedP.Length && r.bedP[i] < p) i++;
                    double t = (p - r.bedP[i - 1]) / System.Math.Max(1e-9, r.bedP[i] - r.bedP[i - 1]);
                    px = (ox + r.bedX[i - 1] + t * ((double)r.bedX[i] - r.bedX[i - 1])) * cell;
                    py = (oy + r.bedY[i - 1] + t * ((double)r.bedY[i] - r.bedY[i - 1])) * cell;
                }
                Place(r.bedGorges[RiverBedJob.Gorge * m] + 1.5, out double wx, out double wy); // NarrowRule: white from 1.25 to 1.9
                Place(r.bedGorges[RiverBedJob.Gorge * m] + 1.6, out double vx, out double vy);
                Place(r.bedGorges[RiverBedJob.Gorge * m] + 2.0, out double ax, out double ay); // its end, where the pool begins
                double q = r.bedQ[i], c = r.bedNarrow[i];
                Place(r.bedGorges[RiverBedJob.Gorge * m] + 2.4, out double bx, out double by);
                found.Add(new Gorge { x = ax, y = ay, toX = bx - ax, toY = by - ay, water = q, width = RiverBedJob.WidthBy * System.Math.Sqrt(q), factor = System.Math.Max(NarrowRule.Least, c * r.bedGorges[RiverBedJob.Gorge * m + 1]), whiteX = wx, whiteY = wy, downX = vx - wx, downY = vy - wy });
            }
        }
        return found;
    }

    // The water that goes through sections across the pool, in m³/s, with the eddy as it is and with that of before.
    static string SectionCheck(byte[] what, float[] depth, float[] fx, float[] fy, byte[] offWhat, float[] offDepth, float[] offX, float[] offY, int n, double side, Gorge g, double ux, double uy)
    {
        double Through(byte[] w, float[] d, float[] vx, float[] vy, double along)
        {
            double sum = 0.0, step = 0.5 * side;
            for (double off = -0.75 * g.width; off <= 0.75 * g.width; off += step)
            {
                int i = (int)System.Math.Floor(n / 2 + (along * ux - off * uy) / side), j = (int)System.Math.Floor(n / 2 + (along * uy + off * ux) / side);
                if (i < 0 || j < 0 || i >= n || j >= n || w[j * n + i] != RiverBedJob.Water) continue;
                sum += step * d[j * n + i] * (vx[j * n + i] * ux + vy[j * n + i] * uy);
            }
            return sum;
        }
        var says = new List<string>();
        foreach (double at in new[] { 0.5, 1.0, 1.5, 2.0 })
            says.Add($"{Through(what, depth, fx, fy, at * g.width):0} (at 0.17, {Through(offWhat, offDepth, offX, offY, at * g.width):0})");
        return $"; through the pool at 0.5, 1, 1.5 and 2 widths, m³/s: {string.Join(", ", says)}";
    }

    // Burst check, narrows: the gorges within 313 km of the view; at the nearest one that fits, the inside of the river with both
    // controls at 1, in plain C# and with Burst, and moved a quarter; with both at 0, against the river without them; and who swims by the bank.
    string NarrowsCheck()
    {
        if (!RiversAvailable) return "";
        float keepNarrows = narrows, keepRapids = rapids, keepRocks = rocks, keepEddy = eddy;
        bool keepFlow = bedFlowWanted;
        try
        {
            PrepareNear();
            var all = GorgesNear(0.25f, out double km);
            if (all.Count == 0) return $"\nnarrows: no gorge in {km:0} km of river near the view";
            const int n = 512, shift = n / 4;
            double vx = ViewX + UnitsPerView / 2, vy = ViewY + UnitsPerView / 2, least = double.MaxValue;
            var g = all[0];
            foreach (var a in all)
            {
                double away = (a.x - vx) * (a.x - vx) + (a.y - vy) * (a.y - vy);
                if (away < least) { least = away; g = a; }
            }
            int pixel = 1;
            double metre = KmPerView * 1000.0 / UnitsPerView;
            while (pixel * n * metre < 8.0 * g.width) pixel *= 2;
            long x = FloorDiv((long)g.x, pixel) * pixel - n / 2 * pixel, y = FloorDiv((long)g.y, pixel) * pixel - n / 2 * pixel;
            var land = new float[n * n];
            for (int i = 0; i < land.Length; i++) land[i] = threshold + 1f;
            bedFlowWanted = true;
            (byte[] what, float[] depth, float[] levee, float[] fx, float[] fy, float[] white, float ms) Make(long left, bool burst, float na, float ra)
            {
                narrows = na;
                rapids = ra;
                var watch = System.Diagnostics.Stopwatch.StartNew();
                byte[] what = RiverBed(left, y, pixel, n, n, burst, land, out float[] depth, out float[] levee);
                return (what, depth, levee, bedFlowX, bedFlowY, bedWhite, (float)watch.Elapsed.TotalMilliseconds);
            }
            rocks = 1f; // R2b: a rock in each row
            Make(x, true, 1f, 1f); // the stretches, made
            var off = Make(x, true, 0f, 0f);
            var a1 = Make(x, false, 1f, 1f);
            var b = Make(x, true, 1f, 1f);
            var c = Make(x + shift * pixel, true, 1f, 1f);
            var offMoved = Make(x + shift * pixel, true, 0f, 0f);
            if (b.what == null || c.what == null || offMoved.what == null) return "\nnarrows: no river at the gorge";
            int stones = 0, differ = 0, moved = 0, movedOff = 0, back = 0, wet = 0, foams = 0;
            double length = System.Math.Sqrt(g.toX * g.toX + g.toY * g.toY), ux = g.toX / length, uy = g.toY / length, fastest = 0.0, before = 0.0, deepest = 0.0, wasDeep = 0.0, worst = 0.0;
            for (int i = 0; i < n * n; i++)
            {
                if (a1.what[i] != b.what[i] || a1.depth[i] != b.depth[i] || a1.levee[i] != b.levee[i] || a1.fx[i] != b.fx[i] || a1.fy[i] != b.fy[i] || a1.white[i] != b.white[i]) differ++;
                if (i % n >= shift && (b.what[i] != c.what[i - shift] || b.depth[i] != c.depth[i - shift] || b.levee[i] != c.levee[i - shift] || b.fx[i] != c.fx[i - shift] || b.fy[i] != c.fy[i - shift] || b.white[i] != c.white[i - shift])) moved++;
                if (i % n >= shift && (off.what[i] != offMoved.what[i - shift] || off.depth[i] != offMoved.depth[i - shift] || off.levee[i] != offMoved.levee[i - shift] || off.fx[i] != offMoved.fx[i - shift])) movedOff++;
                fastest = System.Math.Max(fastest, System.Math.Sqrt((double)b.fx[i] * b.fx[i] + (double)b.fy[i] * b.fy[i]));
                before = System.Math.Max(before, System.Math.Sqrt((double)off.fx[i] * off.fx[i] + (double)off.fy[i] * off.fy[i]));
                deepest = System.Math.Max(deepest, b.depth[i]);
                wasDeep = System.Math.Max(wasDeep, off.depth[i]);
                if (b.white[i] >= RiverBedJob.Stone) stones++;
                else if (b.white[i] > 0.1f) foams++;
                if (b.what[i] != RiverBedJob.Water) continue;
                wet++;
                double px = (i % n - n / 2) * pixel * metre, py = (i / n - n / 2) * pixel * metre, down = b.fx[i] * ux + b.fy[i] * uy;
                if (px * px + py * py > 4.0 * g.width * g.width || down >= 0.0) continue;
                back++;
                worst = System.Math.Min(worst, down);
            }
            // Left to the water for two minutes, from each place in turn where it turns back: the farthest upstream any of them gets.
            double Upstream(float[] fx, float[] fy)
            {
                double best = 0.0;
                for (int i = 0; i < n * n; i++)
                {
                    double px = (i % n - n / 2) * pixel * metre, py = (i / n - n / 2) * pixel * metre;
                    if (px * px + py * py > 4.0 * g.width * g.width || fx[i] * ux + fy[i] * uy >= 0.0) continue;
                    double sx = 0.0, sy = 0.0;
                    for (int t = 0; t < 240; t++)
                    {
                        int a = i % n + (int)System.Math.Round(sx / (pixel * metre)), d = i / n + (int)System.Math.Round(sy / (pixel * metre));
                        if (a < 0 || d < 0 || a >= n || d >= n) break;
                        sx += 0.5 * fx[d * n + a];
                        sy += 0.5 * fy[d * n + a];
                        best = System.Math.Min(best, sx * ux + sy * uy);
                    }
                }
                return best;
            }
            double nowUp = Upstream(b.fx, b.fy);
            eddy = EddyBefore;
            var old = Make(x, true, 1f, 1f);
            eddy = keepEddy;
            double oldUp = Upstream(old.fx, old.fy);
            var inv = System.Globalization.CultureInfo.InvariantCulture;
            string flux = SectionCheck(b.what, b.depth, b.fx, b.fy, old.what, old.depth, old.fx, old.fy, n, pixel * metre, g, ux, uy);
            string afloat = DriftCheck((long)g.x - 512, (long)g.y - 512, 1024);
            long cornerX = (long)g.x - UnitsPerView / 2, cornerY = (long)g.y - UnitsPerView / 2;
            return $"\nnarrows: {all.Count} gorges in {km:0} km of river near the view, {1000.0 * all.Count / km:0.0} per 1000 km; the nearest, {System.Math.Sqrt(least) * metre / 1000.0:0.0} km away, of a river of {g.water:0} m³/s and {g.width:0} m, {g.factor:0.00} of its width " +
                   $"(x={(cornerX / (double)UnitsPerView).ToString("0.00000", inv)};y={(cornerY / (double)UnitsPerView - LatitudeSpan).ToString("0.00000", inv)}); {pixel * metre:0.0} m a pixel: " +
                   $"plain C# {a1.ms:0.0} ms, Burst {b.ms:0.0} ms, off {off.ms:0.0} ms; {differ} of {n * n} pixels differ; moved a quarter: {moved} change (off: {movedOff}); " +
                   $"fastest {fastest:0.00} m/s (off {before:0.00}), deepest {deepest:0.0} m (off {wasDeep:0.0}), white {foams}, rocks {stones} pixels, going back upstream {back} of {wet}, at {-worst:0.00} m/s at most; left to the water for two minutes one gets {-nowUp:0} m upstream at most (Eddy {F(eddy)}; at 0.17, {-oldUp:0}){flux}{afloat}";
        }
        finally
        {
            narrows = keepNarrows;
            rapids = keepRapids;
            rocks = keepRocks;
            eddy = keepEddy;
            bedFlowWanted = keepFlow;
            bedFlowX = bedFlowY = bedWhite = null;
        }
    }
}
