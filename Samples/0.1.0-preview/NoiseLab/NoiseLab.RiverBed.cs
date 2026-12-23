using System.Collections.Generic;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using static Islands.Noise;

// PL-14, step 2 of the detail one walks on: the inside of a river. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c;
// research and prototype: Documentation~/research/2026-12-17-detail-at-walking-scale.md. The jobs are in NoiseLab.RiverBedJob.
//
// - Only for the cells (Colour: Ground, closer than 20 km). There, the rivers of the planet and the arms of their deltas are not
//   a band drawn with a brush any more: each pixel asks a smooth line through the points of the course how far it is and on
//   which side, and a formula gives its depth. The streams of the gullies and the wide mouths are still drawn as before.
// - The line is a curve through the points of the course (they are half a width apart, and joined by straight lines the river
//   had corners). It is cut in short pieces; a grid of squares keeps, for each, the pieces its pixels can be nearest to.
// - What each point of a course carries is worked out once per stretch, down the whole of it: so a picture moved reads the same.
// - Nothing is simulated, and no height changes: the cells get a type, a colour and a depth.
public partial class NoiseLab
{
    const int BedPieces = 16;                // of the curve between two points of a course, at most: as many as keep it within a quarter of a pixel of the curve
    const int BedBin = 16;                   // pixels in a square
    const double BedEvery = 6.0;             // widths between riffles (5 to 7: Leopold & Wolman 1957)
    const double BedLag = 1.5;               // widths over which the bed follows the curvature (ours; the deepest water is past the apex)
    const double OldHalf = 0.15;             // of the width: half the wet ground an old course leaves, and the oldest half of that. Ridges are some half a width apart, so with more the whole plain was marsh
    const float BedAround = 0.004f;          // views, 5 km: no levee is wider

    bool coverLeavesBeds;                    // the rivers the bed makes are not drawn by the brushes
    float cellBedMs, bedLinesMs, bedSquaresMs, bedNewMs;
    int bedNew;
    int bedPiecesMade, bedState;

    // What a stretch carries at each point of its course. With Meanders at 0, the line of DrawRivers.
    void BedOf(Reach r)
    {
        if (r.bedQ != null) return;
        if (MeandersOn) { r.bedX = r.x; r.bedY = r.y; }
        else if (r.lineX != null) // an arm of a delta, as ReachLine draws it: bent at each point, from halfway to halfway
        {
            var ax = new List<float>();
            var ay = new List<float>();
            var au = new List<float>();
            int last = r.lineX.Length - 1;
            double fromX = r.lineX[0], fromY = r.lineY[0], fromU = 0.0;
            ax.Add((float)fromX); ay.Add((float)fromY); au.Add(0f);
            for (int i = 1; i <= last; i++)
            {
                double toX = i < last ? 0.5 * (r.lineX[i] + r.lineX[i + 1]) : r.lineX[i], toY = i < last ? 0.5 * (r.lineY[i] + r.lineY[i + 1]) : r.lineY[i], toU = i < last ? i + 0.5 : i;
                for (int s = 1; s <= 8; s++)
                {
                    double t = s / 8.0, o = 1.0 - t;
                    ax.Add((float)(o * o * fromX + 2.0 * o * t * r.lineX[i] + t * t * toX));
                    ay.Add((float)(o * o * fromY + 2.0 * o * t * r.lineY[i] + t * t * toY));
                    au.Add((float)(fromU + t * (toU - fromU)));
                }
                fromX = toX; fromY = toY; fromU = toU;
            }
            r.bedX = ax.ToArray(); r.bedY = ay.ToArray(); r.u = au.ToArray();
        }
        else
        {
            var lx = new List<double>();
            var ly = new List<double>();
            var lu = new List<double>();
            PlanetLine(r, lx, ly, lu);
            r.bedX = new float[lx.Count];
            r.bedY = new float[lx.Count];
            r.u = new float[lx.Count];
            for (int i = 0; i < lx.Count; i++) { r.bedX[i] = (float)lx[i]; r.bedY[i] = (float)ly[i]; r.u[i] = (float)lu[i]; }
        }
        int n = r.bedX.Length;
        const double cell = UnitsPerView / RiverPerView;
        double metres = KmPerView * 1000.0 / UnitsPerView * cell; // in a cell of the planet grid
        var q = new double[n];
        var wide = new double[n];
        var bend = new double[n];
        var felt = new double[n];
        var riffles = new double[n];
        for (int i = 0; i < n; i++)
        {
            q[i] = Mathf.Max(1f, At(r.water, r.u[i]));
            wide[i] = RiverBedJob.WidthBy * System.Math.Sqrt(q[i]);
        }
        // The curvature at each point, from the circle through it and its two neighbours; to the left of the flow, over 0.
        for (int i = 1; i + 1 < n; i++)
        {
            double ax = ((double)r.bedX[i] - r.bedX[i - 1]) * metres, ay = ((double)r.bedY[i] - r.bedY[i - 1]) * metres;
            double bx = ((double)r.bedX[i + 1] - r.bedX[i]) * metres, by = ((double)r.bedY[i + 1] - r.bedY[i]) * metres;
            double sides = System.Math.Sqrt((ax * ax + ay * ay) * (bx * bx + by * by) * ((ax + bx) * (ax + bx) + (ay + by) * (ay + by)));
            bend[i] = sides > 0.0 ? 2.0 * (ax * by - ay * bx) / sides : 0.0;
        }
        var tight = new double[n];
        for (int i = 0; i < n; i++) tight[i] = System.Math.Max(System.Math.Abs(bend[i]), System.Math.Max(System.Math.Abs(bend[Mathf.Max(0, i - 1)]), System.Math.Abs(bend[Mathf.Min(n - 1, i + 1)])));
        for (int i = 0; i < n; i++)
        {
            double smooth = 0.25 * bend[Mathf.Max(0, i - 1)] + 0.5 * bend[i] + 0.25 * bend[Mathf.Min(n - 1, i + 1)];
            if (i == 0) { felt[0] = smooth; continue; }
            double dx = ((double)r.bedX[i] - r.bedX[i - 1]) * metres, dy = ((double)r.bedY[i] - r.bedY[i - 1]) * metres, length = System.Math.Sqrt(dx * dx + dy * dy);
            double share = length / (BedLag * wide[i]);
            felt[i] = (felt[i - 1] + share * smooth) / (1.0 + share); // what the river above felt fades in BedLag widths
            riffles[i] = riffles[i - 1] + length / (BedEvery * 0.5 * (wide[i - 1] + wide[i]));
        }
        r.bedQ = q;
        r.bedC = felt;
        r.bedP = riffles;
        r.bedTight = tight;
        r.bedBlocks = BedBlocks(r.bedX, r.bedY);
        r.oldBlocks = MeandersOn ? BedBlocks(r.oldX, r.oldY) : null;
        r.loopBlocks = MeandersOn ? BedBlocks(r.loopX, r.loopY) : null;
    }

    // The points of a course in blocks of 64, each with the box they fit in and how far the curve can leave it (see Course): five
    // numbers per block, in cells of the planet grid. A stretch keeps some twenty old courses, 160 km each, and a picture is 5 km.
    static float[] BedBlocks(float[] xs, float[] ys)
    {
        int n = xs.Length, count = (n + 63) / 64;
        var blocks = new float[5 * count];
        for (int b = 0; b < count; b++)
        {
            float lowX = float.MaxValue, lowY = float.MaxValue, highX = float.MinValue, highY = float.MinValue, step = 0f;
            for (int i = b * 64; i <= Mathf.Min(n - 1, b * 64 + 64); i++)
            {
                lowX = Mathf.Min(lowX, xs[i]); highX = Mathf.Max(highX, xs[i]);
                lowY = Mathf.Min(lowY, ys[i]); highY = Mathf.Max(highY, ys[i]);
            }
            for (int i = Mathf.Max(0, b * 64 - 1); i < Mathf.Min(n - 1, b * 64 + 65); i++) step = Mathf.Max(step, Mathf.Abs(xs[i + 1] - xs[i]) + Mathf.Abs(ys[i + 1] - ys[i]));
            blocks[5 * b] = lowX; blocks[5 * b + 1] = lowY; blocks[5 * b + 2] = highX; blocks[5 * b + 3] = highY; blocks[5 * b + 4] = 0.67f * step + 1e-5f;
        }
        return blocks;
    }

    // The stretches of river and the arms of the deltas near a rectangle of the world. With Meanders at 0 too.
    List<(Reach reach, float shift)> BedReaches(float x, float y, float across, float up)
    {
        if (MeandersOn) return ReachesNear(x, y, across, up);
        var found = new List<(Reach reach, float shift)>();
        EnsureReaches();
        foreach (var r in reaches)
        {
            float low = r.y0 / (float)RiverPerView - LatitudeSpan;
            if (low > y + up || low + r.h / (float)RiverPerView < y) continue;
            float left = r.x0 / (float)RiverPerView, shift = PlanetPeriod * Mathf.Floor((x + across - left) / PlanetPeriod);
            if (left + shift + r.w / (float)RiverPerView < x) continue;
            found.Add((r, shift));
        }
        foreach (var (net, shift) in EnsureChannels(x, y, across, up))
        {
            net.arms ??= ArmReaches(net, channelNets.IndexOf(net));
            foreach (var r in net.arms)
            {
                float left = r.x0 / (float)RiverPerView + shift, low = r.y0 / (float)RiverPerView - LatitudeSpan;
                if (low > y + up || low + r.h / (float)RiverPerView < y || left > x + across || left + r.w / (float)RiverPerView < x) continue;
                found.Add((r, shift));
            }
        }
        return found;
    }

    // What the rivers make of each pixel of a rectangle whose corner is (x, y), in units: water, bar, pond or wet ground, the
    // depth of the water and the height of the levee. Null = no river near.
    // Step 5d: with bedFlowWanted, the current of each pixel too (m/s east and north), in bedFlowX and bedFlowY; null = no river near.
    bool bedFlowWanted;
    float[] bedFlowX, bedFlowY;
    float[] bedWhite; // R2: the broken water of each pixel, 0 to 1; null = Rapids is 0, or no river near

    byte[] RiverBed(long x, long y, int pixel, int n, int rows, bool burst, float[] ground, out float[] depth, out float[] levee)
    {
        depth = levee = null;
        bedFlowX = bedFlowY = bedWhite = null;
        bedPiecesMade = 0;
        bedLinesMs = bedSquaresMs = bedNewMs = streamMs = 0f;
        streamPieces = streamPoints = 0;
        bedNew = 0;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        const double cell = UnitsPerView / RiverPerView;
        double metres = KmPerView * 1000.0 / UnitsPerView, x0 = x, y0 = y, x1 = x + (double)n * pixel, y1 = y + (double)rows * pixel;
        var vx = new List<double>();
        var vy = new List<double>();
        var vq = new List<double>();
        var vc = new List<double>();
        var vp = new List<double>();
        var chainFirst = new List<int>();
        var chainKind = new List<byte>();
        var chainSize = new List<double>();
        var chainReach = new List<double>();
        var chainSure = new List<double>();
        var chainSalt = new List<uint>();
        // R1 (NoiseLab.Narrows): only the rivers have them, and they are the first lines.
        var va = new List<double>();
        var gorges = new List<double>();
        var chainGorge = new List<int>();
        double[] narrow = null; // of the stretch whose course is being added
        int gorgesFrom = 0, gorgesMany = 0;

        // The points [from, to) of a course as a curve, where it can reach the rectangle. q null: all with `water`.
        void Course(float[] xs, float[] ys, float[] blocks, int from, int to, double ox, double oy, double[] q, double[] c, double[] p, double[] tight, double water, int pieces, byte kind, double size, double reach, uint salt)
        {
            int open = -2;
            for (int i = from; i + 1 < to; i++)
            {
                if (i == from || (i & 63) == 0) // a whole block out of reach
                {
                    int b = 5 * (i >> 6);
                    double beyond = reach + blocks[b + 4] * cell;
                    if ((ox + blocks[b + 2]) * cell + beyond < x0 || (ox + blocks[b]) * cell - beyond > x1 || (oy + blocks[b + 3]) * cell + beyond < y0 || (oy + blocks[b + 1]) * cell - beyond > y1)
                    {
                        i |= 63;
                        continue;
                    }
                }
                double ax = (ox + xs[i]) * cell, ay = (oy + ys[i]) * cell, bx = (ox + xs[i + 1]) * cell, by = (oy + ys[i + 1]) * cell;
                double beforeX = i > from ? (ox + xs[i - 1]) * cell : 2.0 * ax - bx, beforeY = i > from ? (oy + ys[i - 1]) * cell : 2.0 * ay - by;
                double afterX = i + 2 < to ? (ox + xs[i + 2]) * cell : 2.0 * bx - ax, afterY = i + 2 < to ? (oy + ys[i + 2]) * cell : 2.0 * by - ay;
                double far = reach + (System.Math.Abs(bx - beforeX) + System.Math.Abs(afterX - ax) + System.Math.Abs(by - beforeY) + System.Math.Abs(afterY - ay)) / 6.0;
                if (System.Math.Max(ax, bx) + far < x0 || System.Math.Min(ax, bx) - far > x1 || System.Math.Max(ay, by) + far < y0 || System.Math.Min(ay, by) - far > y1) continue;
                double qa = q != null ? q[i] : water, qb = q != null ? q[i + 1] : water, ca = c != null ? c[i] : 0.0, cb = c != null ? c[i + 1] : 0.0, pa = p != null ? p[i] : 0.0, pb = p != null ? p[i + 1] : 0.0;
                // A straight piece as long as a chord leaves a curve by chord² × curvature / 8: as many as keep that under a quarter of a pixel.
                if (tight != null)
                    pieces = Mathf.Clamp((int)System.Math.Ceiling(System.Math.Sqrt(((bx - ax) * (bx - ax) + (by - ay) * (by - ay)) * metres * System.Math.Max(tight[i], tight[i + 1]) / (2.0 * pixel))), 1, BedPieces);
                if (open != i - 1)
                {
                    chainFirst.Add(vx.Count);
                    chainKind.Add(kind);
                    chainSize.Add(size);
                    chainReach.Add(reach);
                    chainSure.Add(kind == RiverBedJob.Wet ? (1.0 - RiverBedJob.Loose) * size / metres : 0.0);
                    chainSalt.Add(salt);
                    vx.Add(ax); vy.Add(ay); vq.Add(qa); vc.Add(ca); vp.Add(pa);
                    if (narrow != null) { va.Add(narrow[i]); chainGorge.Add(gorgesFrom); chainGorge.Add(gorgesMany); }
                }
                for (int s = 1; s <= pieces; s++)
                {
                    double t = (double)s / pieces, t2 = t * t, t3 = t2 * t;
                    // Catmull and Rom's curve: through every point, and smooth at each.
                    vx.Add(s == pieces ? bx : 0.5 * (2.0 * ax + (bx - beforeX) * t + (2.0 * beforeX - 5.0 * ax + 4.0 * bx - afterX) * t2 + (3.0 * ax - beforeX - 3.0 * bx + afterX) * t3));
                    vy.Add(s == pieces ? by : 0.5 * (2.0 * ay + (by - beforeY) * t + (2.0 * beforeY - 5.0 * ay + 4.0 * by - afterY) * t2 + (3.0 * ay - beforeY - 3.0 * by + afterY) * t3));
                    vq.Add(qa + t * (qb - qa)); vc.Add(ca + t * (cb - ca)); vp.Add(pa + t * (pb - pa));
                    if (narrow != null) va.Add(narrow[i] + t * (narrow[i + 1] - narrow[i]));
                }
                open = i;
            }
        }

        float left = (float)(x / (double)UnitsPerView) - BedAround, low = (float)(y / (double)UnitsPerView - LatitudeSpan) - BedAround;
        var near = BedReaches(left, low, (float)((double)n * pixel / UnitsPerView) + 2f * BedAround, (float)((double)rows * pixel / UnitsPerView) + 2f * BedAround);
        int now = MeanderSteps;
        // The rivers first, then the streams, the oxbows that last and the wet ground: the job stops at the first that holds.
        for (byte kind = RiverBedJob.River; kind <= RiverBedJob.Wet; kind++)
        {
            if (kind == RiverBedJob.Stream)
            {
                double before = watch.Elapsed.TotalMilliseconds;
                StreamCourses(x0, y0, x1, y1, pixel, near, vx, vy, vq, vc, vp, chainFirst, chainKind, chainSize, chainReach, chainSure, chainSalt);
                streamMs = (float)(watch.Elapsed.TotalMilliseconds - before);
                continue;
            }
            foreach (var (r, shift) in near)
            {
                if (r.bedQ == null)
                {
                    double before = watch.Elapsed.TotalMilliseconds;
                    BedOf(r);
                    bedNewMs += (float)(watch.Elapsed.TotalMilliseconds - before);
                    bedNew++;
                }
                float most = 0f;
                foreach (float carried in r.water) most = Mathf.Max(most, carried);
                double ox = r.x0 + (double)shift * RiverPerView, oy = r.y0, width = RiverBedJob.WidthBy * System.Math.Sqrt(most);
                // An old course: its points are half a width apart, and on a bend as tight as the river is wide a straight piece leaves the curve by width / 32.
                int fewer = Mathf.Clamp(Mathf.CeilToInt(0.5f * (float)System.Math.Sqrt(width / (8.0 * metres * pixel))), 1, BedPieces);
                if (kind == RiverBedJob.River)
                {
                    double reach = 3.7 * width / metres;
                    if (NarrowsOn)
                    {
                        NarrowsOf(r);
                        narrow = r.bedNarrow;
                        gorgesFrom = gorges.Count / RiverBedJob.Gorge;
                        gorgesMany = r.bedGorges.Length / RiverBedJob.Gorge;
                        gorges.AddRange(r.bedGorges);
                        reach *= 1.0 + (NarrowRule.Most - 1.0) * narrows;
                    }
                    Course(r.bedX, r.bedY, r.bedBlocks, 0, r.bedX.Length, ox, oy, r.bedQ, r.bedC, r.bedP, r.bedTight, 0.0, 1, kind, 0.0, reach, r.salt);
                    narrow = null;
                    continue;
                }
                if (!MeandersOn) continue;
                if (kind == RiverBedJob.Wet)
                    for (int k = 0, from = 0; k < r.oldEnd.Length; from = r.oldEnd[k++])
                    {
                        double half = OldHalf * width * (0.5 + 0.5 * (k + 1.0) / r.oldEnd.Length); // the newest, the widest
                        Course(r.oldX, r.oldY, r.oldBlocks, from, r.oldEnd[k], ox, oy, null, null, null, null, most, fewer, kind, half, 1.25 * half / metres, 0u);
                    }
                for (int k = 0, from = 0; k < r.loopEnd.Length; from = r.loopEnd[k++])
                {
                    double age = (now - r.loopStep[k]) / (double)OxbowLasts;
                    int plug = Mathf.Min(5, (r.loopEnd[k] - from) / 4); // its two ends fill first: an oxbow does not touch the river
                    if (age < 1.0 == (kind == RiverBedJob.Wet)) continue;
                    double half = 0.45 * width * System.Math.Max(0.5, 1.1 - 0.1 * age); // an old one fills
                    if (r.loopEnd[k] - from - 2 * plug < 2) continue;
                    Course(r.loopX, r.loopY, r.loopBlocks, from + plug, r.loopEnd[k] - plug, ox, oy, null, null, null, null, most, fewer, kind,
                        kind == RiverBedJob.Wet ? half : age, 1.25 * (kind == RiverBedJob.Wet ? half : RiverBedJob.PondAround * width) / metres, 0u);
                }
            }
        }
        int chains = chainKind.Count;
        bedLinesMs = (float)watch.Elapsed.TotalMilliseconds - bedNewMs - streamMs;
        if (chains == 0) return null;
        chainFirst.Add(vx.Count);
        bedPiecesMade = vx.Count - chains;
        var box = new double[4 * chains];
        for (int c = 0; c < chains; c++)
        {
            double lowX = double.MaxValue, lowY = double.MaxValue, highX = double.MinValue, highY = double.MinValue;
            for (int a = chainFirst[c]; a < chainFirst[c + 1]; a++)
            {
                lowX = System.Math.Min(lowX, vx[a]); highX = System.Math.Max(highX, vx[a]);
                lowY = System.Math.Min(lowY, vy[a]); highY = System.Math.Max(highY, vy[a]);
            }
            box[4 * c] = lowX; box[4 * c + 1] = lowY; box[4 * c + 2] = highX; box[4 * c + 3] = highY;
        }

        int across = (n + BedBin - 1) / BedBin, bins = across * ((rows + BedBin - 1) / BedBin);
        using NativeArray<double> nx = In(vx.ToArray()), ny = In(vy.ToArray()), nq = In(vq.ToArray()), nc = In(vc.ToArray()), np = In(vp.ToArray()),
                                  nSize = In(chainSize.ToArray()), nReach = In(chainReach.ToArray()), nSure = In(chainSure.ToArray()), nBox = In(box);
        using NativeArray<int> nFirst = In(chainFirst.ToArray()), binFirst = new NativeArray<int>(bins + 1, Allocator.TempJob);
        using NativeArray<byte> nKind = In(chainKind.ToArray());
        using NativeArray<uint> nSalt = In(chainSalt.ToArray());
        bool narrowed = va.Count > 1;
        using NativeArray<double> nNarrow = In(narrowed ? va.ToArray() : new double[1]), nGorges = In(gorges.Count > 0 ? gorges.ToArray() : new double[1]);
        using NativeArray<int> nChainGorge = In(narrowed ? chainGorge.ToArray() : new int[1]);
        NativeArray<int> none = Out<int>(1), none2 = Out<int>(1), piece = default, of = default;
        try
        {
            var bin = new BedBinJob
            {
                vx = nx, vy = ny, chainFirst = nFirst, chainKind = nKind, chainReach = nReach, chainSure = nSure, chainBox = nBox, first = binFirst, piece = none, of = none2,
                across = across, originX = x0, originY = y0, size = (double)BedBin * pixel
            };
            Rows(bin, bins, burst);
            int total = 0;
            var counts = binFirst; // each square's count becomes where its own begin
            for (int b = 0; b < bins; b++) { int count = counts[b]; counts[b] = total; total += count; }
            counts[bins] = total;
            piece = Out<int>(Mathf.Max(1, total));
            of = Out<int>(Mathf.Max(1, total));
            bin.piece = piece;
            bin.of = of;
            bin.fill = true;
            Rows(bin, bins, burst);
            bedSquaresMs = (float)watch.Elapsed.TotalMilliseconds - bedLinesMs - bedNewMs - streamMs;

            using NativeArray<byte> nWhat = Out<byte>(n * rows);
            using NativeArray<float> nDepth = Out<float>(n * rows), nLevee = Out<float>(n * rows), nGround = In(ground);
            using var probe = new NativeArray<int>(1, Allocator.TempJob);
            using NativeArray<float> nFlowX = Out<float>(bedFlowWanted ? n * rows : 1), nFlowY = Out<float>(bedFlowWanted ? n * rows : 1);
            using NativeArray<float> nWhite = Out<float>(narrowed && rapids > 0f ? n * rows : 1);
            Rows(new RiverBedJob
            {
                narrow = nNarrow, gorges = nGorges, chainGorge = nChainGorge, white = nWhite, narrows = narrows, rapids = rapids, back = EddyBack(eddy), rocks = rocks,
                flowX = nFlowX, flowY = nFlowY,
                vx = nx, vy = ny, vq = nq, vc = nc, vp = np, chainKind = nKind, chainSize = nSize, chainSalt = nSalt, first = binFirst, piece = piece, of = of,
                what = nWhat, depth = nDepth, levee = nLevee, probe = probe, ground = nGround, sea = threshold, wide = n, pixel = pixel, bin = BedBin, across = across,
                originX = x0, originY = y0, metres = metres, seed = (uint)seed + 13u * 7919u
            }, rows, burst);
            bedState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            depth = nDepth.ToArray();
            levee = nLevee.ToArray();
            if (bedFlowWanted) { bedFlowX = nFlowX.ToArray(); bedFlowY = nFlowY.ToArray(); }
            if (nWhite.Length > 1) bedWhite = nWhite.ToArray();
            return nWhat.ToArray();
        }
        finally
        {
            none.Dispose();
            none2.Dispose();
            if (piece.IsCreated) piece.Dispose();
            if (of.IsCreated) of.Dispose();
        }
    }
}
