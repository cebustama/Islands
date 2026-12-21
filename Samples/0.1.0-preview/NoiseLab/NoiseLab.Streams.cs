using System.Collections.Generic;
using UnityEngine;

// PL-14, step 3 of the detail one walks on: the small streams. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c;
// research and prototype: Documentation~/research/2026-12-17-small-streams.md.
//
// - Only for the cells (Colour: Ground, closer than 20 km). There the streams of the gullies are not a brush any more: they are
//   lines of the same job that makes the inside of the rivers (NoiseLab.RiverBed), of a kind of their own, with no bars and no levee.
// - The course is the one the brush drew: from cell to cell of the gullies (610 m), through a place of its own inside each. Where
//   several streams meet, the largest goes on and the others end on it; the last stretch ends on the line of the river it reaches.
// - Between two cells the stream bends by a formula, not a simulation: a wave every 7.5 × width^1.125 m (Williams 1986: 7.5 w^1.12),
//   as wide as a sinuosity of 1.3 asks on flat ground and none from a slope of 3 % (ours). All of it is a function of the cells of
//   the gullies, fixed to the world: a picture moved or closer reads the same stream.
// - Width 5 √Q and depth 0.27 Q^(3/8), as the rivers. Which streams are drawn depends on how close the picture is.
public partial class NoiseLab
{
    const int StreamAround = 5;                 // cells of the gullies read around a picture: a stretch needs its neighbours' neighbours
    const double StreamBends = 0.3;             // sinuosity − 1 on flat ground (meandering proper is 1.5 and more: Leopold & Wolman 1957)
    const double StreamSteep = 0.03, StreamFlat = 0.005; // slope from which a stream runs straight, and under which it bends in full (ours)
    const double StreamWave = 7.5;              // widths in a wave, times width^(1/8)
    const double StreamSnap = 1.5 * CellFineUnits; // units: how far the end of a stream looks for the line of its river

    float streamMs;
    int streamPieces, streamPoints;

    // m³/s from which a stream is drawn: about half a pixel wide (1 at 4.9 km, 0.1 at 1.2 km).
    static double StreamFrom(int pixel) => pixel >= 16 ? 1.0 : pixel >= 2 ? 0.1 : 0.01; // the zone of 305 m (2 units) keeps the 0.1 of 1.2 km: smaller ones came out as ruler lines across a cell of the gullies (5a, 2026-12-20)

    struct StreamPiece
    {
        public double x0, y0, x1, y1, x2, y2;   // a quadratic curve, in units
        public double q0, q1, length, amp;      // m³/s at its ends; units
        public int waves;
        public uint key;
    }

    // Where a stream passes inside its cell, in units: as StreamPoint.
    static void StreamPlace(int cx, int cy, out double x, out double y)
    {
        const int round = FineAcross * FineCore;
        uint k = (uint)((cx % round + round) % round) * 0x9E3779B1u ^ (uint)cy * 0x85EBCA77u;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 13;
        x = (cx + 0.15 + 0.7 * (k & 1023) / 1023.0) * CellFineUnits;
        y = (cy + 0.15 + 0.7 * (k >> 10 & 1023) / 1023.0) * CellFineUnits;
    }

    static double StreamValue(int i, uint salt)
    {
        uint k = (uint)i * 0x9E3779B1u ^ salt * 0x85EBCA77u;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 12;
        k *= 0x297A2D39u;
        k ^= k >> 15;
        return (k & 0xFFFFu) / 32767.5 - 1.0;
    }

    static double StreamNoise(double s, uint salt)
    {
        double whole = System.Math.Floor(s), t = s - whole, u = t * t * (3.0 - 2.0 * t), a = StreamValue((int)whole, salt);
        return a + u * (StreamValue((int)whole + 1, salt) - a);
    }

    // A sine of period 1 made of a cubic: 0 at 0, 1 at a quarter.
    static double StreamSine(double u)
    {
        u -= 0.25;
        double t = System.Math.Abs(2.0 * (u - System.Math.Floor(u)) - 1.0);
        return 2.0 * t * t * (3.0 - 2.0 * t) - 1.0;
    }

    // The point at t of a stretch: its curve, moved to one side and the other. Nothing at its two ends, so the stretches meet.
    static void StreamAt(in StreamPiece p, double t, out double x, out double y)
    {
        double o = 1.0 - t;
        x = o * o * p.x0 + 2.0 * o * t * p.x1 + t * t * p.x2;
        y = o * o * p.y0 + 2.0 * o * t * p.y1 + t * t * p.y2;
        if (p.amp <= 0.0) return;
        double tx = o * (p.x1 - p.x0) + t * (p.x2 - p.x1), ty = o * (p.y1 - p.y0) + t * (p.y2 - p.y1), size = System.Math.Sqrt(tx * tx + ty * ty);
        if (size <= 0.0) return;
        double inner = 4.0 * t * o;
        inner *= inner;
        double more = 1.0 + 0.8 * StreamNoise(t * p.waves, p.key) * inner;                       // bends of uneven size
        double shift = 0.22 / p.waves * StreamNoise(2.0 * t * p.waves, p.key ^ 0x5BD1E995u) * inner; // and of uneven length
        double off = p.amp * more * StreamSine(p.waves * (t + shift));
        x -= off * ty / size;
        y += off * tx / size;
    }

    // The streams near a rectangle of the world, in units, as lines for RiverBedJob. After the rivers: their stretches are in `near`.
    void StreamCourses(double x0, double y0, double x1, double y1, int pixel, List<(Reach reach, float shift)> near,
        List<double> vx, List<double> vy, List<double> vq, List<double> vc, List<double> vp,
        List<int> chainFirst, List<byte> chainKind, List<double> chainSize, List<double> chainReach, List<double> chainSure, List<uint> chainSalt)
    {
        if (!FineOn) return;
        const int f = CellFineUnits;
        const double riverCell = UnitsPerView / RiverPerView;
        double metres = KmPerView * 1000.0 / UnitsPerView, from = StreamFrom(pixel);
        int left = (int)FloorDiv((long)System.Math.Floor(x0), f) - StreamAround, low = (int)FloorDiv((long)System.Math.Floor(y0), f) - StreamAround;
        int w = (int)FloorDiv((long)System.Math.Floor(x1), f) + StreamAround - left + 1, h = (int)FloorDiv((long)System.Math.Floor(y1), f) + StreamAround - low + 1;
        var water = new float[w * h];
        var dir = new byte[w * h];
        CutFine(left, low, w, h, null, water, dir);
        float[] level = CutDrain(left, low, w, h, true);

        bool Is(int k) => dir[k] <= 7 && water[k] >= from;
        int Down(int k)
        {
            int i = k % w + RiverFlowJob.Dx(dir[k]), j = k / w + RiverFlowJob.Dy(dir[k]);
            return i >= 0 && j >= 0 && i < w && j < h ? j * w + i : -1;
        }
        var main = new int[w * h]; // the largest stream that comes into each cell
        for (int k = 0; k < main.Length; k++) main[k] = -1;
        bool any = false;
        for (int k = 0; k < main.Length; k++)
        {
            if (!Is(k)) continue;
            any = true;
            int v = Down(k);
            if (v >= 0 && (main[v] < 0 || water[k] > water[main[v]])) main[v] = k;
        }
        if (!any) return;

        // The end of a stream in a cell that is water: on the line of its river, if one passes near.
        void Snap(ref double x, ref double y)
        {
            double least = StreamSnap * StreamSnap, bestX = x, bestY = y;
            foreach (var (r, shift) in near)
            {
                if (r.bedX == null || r.bedBlocks == null) continue;
                double ox = r.x0 + (double)shift * RiverPerView, oy = r.y0;
                for (int b = 0; 5 * b < r.bedBlocks.Length; b++)
                {
                    if ((ox + r.bedBlocks[5 * b + 2]) * riverCell < x - StreamSnap || (ox + r.bedBlocks[5 * b]) * riverCell > x + StreamSnap ||
                        (oy + r.bedBlocks[5 * b + 3]) * riverCell < y - StreamSnap || (oy + r.bedBlocks[5 * b + 1]) * riverCell > y + StreamSnap) continue;
                    for (int i = b * 64; i <= Mathf.Min(r.bedX.Length - 1, b * 64 + 64); i++)
                    {
                        double px = (ox + r.bedX[i]) * riverCell, py = (oy + r.bedY[i]) * riverCell, d = (px - x) * (px - x) + (py - y) * (py - y);
                        if (d < least) { least = d; bestX = px; bestY = py; }
                    }
                }
            }
            x = bestX;
            y = bestY;
        }

        uint Key(int k)
        {
            const int round = FineAcross * FineCore;
            return (uint)(((left + k % w) % round + round) % round) * 0x9E3779B1u ^ (uint)(low + k / w) * 0x85EBCA77u;
        }

        // How a stretch bends: so many whole waves, so wide.
        void Bend(ref StreamPiece p, int k, int v)
        {
            double ax = p.x1 - p.x0, ay = p.y1 - p.y0, bx = p.x2 - p.x1, by = p.y2 - p.y1, cx = p.x2 - p.x0, cy = p.y2 - p.y0;
            p.length = 0.5 * (System.Math.Sqrt(ax * ax + ay * ay) + System.Math.Sqrt(bx * bx + by * by) + System.Math.Sqrt(cx * cx + cy * cy));
            double wide = RiverBedJob.WidthBy * System.Math.Sqrt(0.5 * (p.q0 + p.q1)), wave = StreamWave * wide * System.Math.Sqrt(System.Math.Sqrt(System.Math.Sqrt(wide)));
            p.waves = Mathf.Max(1, (int)System.Math.Round(p.length * metres / wave));
            StreamPlace(left + k % w, low + k / w, out double kx, out double ky);
            StreamPlace(left + v % w, low + v / w, out double qx, out double qy);
            double run = System.Math.Sqrt((qx - kx) * (qx - kx) + (qy - ky) * (qy - ky)) * metres;
            double slope = level[k] < -1e8f || level[v] < -1e8f || run <= 0.0 ? 0.01 : System.Math.Max(0.0, ((double)level[k] - level[v]) * MetresPerHeight / run);
            double bends = StreamBends * System.Math.Min(1.0, System.Math.Max(0.0, (StreamSteep - slope) / (StreamSteep - StreamFlat)));
            p.amp = p.length / p.waves / System.Math.PI * System.Math.Sqrt(bends); // a sine this tall is that much longer than its chord
        }

        // The stretch through a cell: from halfway to it down the largest stream that comes in (or from its own place, if none does),
        // to halfway to the next, bent at its place. False: its end is not known here.
        bool Through(int k, out StreamPiece p)
        {
            p = default;
            int v = Down(k), up = main[k];
            if (v < 0) return false;
            StreamPlace(left + k % w, low + k / w, out double ax, out double ay);
            StreamPlace(left + v % w, low + v / w, out double bx, out double by);
            if (Is(v)) { p.x2 = 0.5 * (ax + bx); p.y2 = 0.5 * (ay + by); }
            else { p.x2 = bx; p.y2 = by; Snap(ref p.x2, ref p.y2); }
            if (up >= 0)
            {
                StreamPlace(left + up % w, low + up / w, out double ux, out double uy);
                p.x0 = 0.5 * (ux + ax); p.y0 = 0.5 * (uy + ay);
                p.x1 = ax; p.y1 = ay;
                p.q0 = water[up];
            }
            else
            {
                p.x0 = ax; p.y0 = ay;
                p.x1 = 0.5 * (ax + p.x2); p.y1 = 0.5 * (ay + p.y2);
                p.q0 = water[k];
            }
            p.q1 = water[k];
            p.key = Key(k);
            Bend(ref p, k, v);
            return true;
        }

        void Add(in StreamPiece p)
        {
            double half = 0.5 * RiverBedJob.WidthBy * System.Math.Sqrt(System.Math.Max(p.q0, p.q1)) / metres + pixel, far = half + 1.8 * p.amp;
            if (System.Math.Max(p.x0, System.Math.Max(p.x1, p.x2)) + far < x0 || System.Math.Min(p.x0, System.Math.Min(p.x1, p.x2)) - far > x1 ||
                System.Math.Max(p.y0, System.Math.Max(p.y1, p.y2)) + far < y0 || System.Math.Min(p.y0, System.Math.Min(p.y1, p.y2)) - far > y1) return;
            // As many straight pieces as keep the line within a quarter of a pixel of the curve (chord² × curvature / 8).
            double turn = 2.0 * System.Math.PI * p.waves / p.length, tight = 1.8 * p.amp * turn * turn + 4.0 / System.Math.Max(1.0, p.length);
            int n = Mathf.Clamp((int)System.Math.Ceiling(p.length * System.Math.Sqrt(tight / (2.0 * pixel))), 8, 4096);
            chainFirst.Add(vx.Count);
            chainKind.Add(RiverBedJob.Stream);
            chainSize.Add(0.0);
            chainReach.Add(half);
            chainSure.Add(0.0);
            chainSalt.Add(p.key);
            for (int s = 0; s <= n; s++)
            {
                double t = (double)s / n;
                StreamAt(p, t, out double x, out double y);
                vx.Add(x); vy.Add(y); vq.Add(p.q0 + t * (p.q1 - p.q0)); vc.Add(0.0); vp.Add(0.0);
            }
            streamPieces++;
            streamPoints += n + 1;
        }

        for (int k = 0; k < main.Length; k++)
        {
            if (!Is(k) || !Through(k, out StreamPiece p)) continue;
            Add(p);
            // A smaller stream that comes into the next cell ends on the stretch through it, halfway.
            int v = Down(k);
            if (!Is(v) || main[v] == k || !Through(v, out StreamPiece on)) continue;
            StreamPlace(left + k % w, low + k / w, out double ax, out double ay);
            StreamPlace(left + v % w, low + v / w, out double bx, out double by);
            var join = new StreamPiece { x0 = 0.5 * (ax + bx), y0 = 0.5 * (ay + by), q0 = water[k], q1 = water[k], key = Key(k) ^ 0x7F4A7C15u };
            StreamAt(on, 0.5, out join.x2, out join.y2);
            join.x1 = 0.5 * (join.x0 + join.x2);
            join.y1 = 0.5 * (join.y0 + join.y2);
            Bend(ref join, k, v);
            Add(join);
        }
    }
}
