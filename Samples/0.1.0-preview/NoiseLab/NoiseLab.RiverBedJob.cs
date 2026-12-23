using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// PL-14, step 2: the inside of a river (see NoiseLab.RiverBed). Only + − × ÷ and √, in double, so that Burst and plain C# give
// the same bits; places are units of 0.6 m from the corner of the planet, so a picture moved reads the same river.

// Which pieces of curve each square of pixels has to ask. Twice: first how many, then which. One square per index.
// Of each line within reach, the nearest piece and those that can be nearer to some pixel of the square.
// A square that lies whole inside the wet ground of one old course gets one mark and no pieces of wet ground at all: an old river
// leaves some twenty courses one over another, and most squares near it are that.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct BedBinJob : IJobFor
{
    [ReadOnly] public NativeArray<double> vx, vy;
    [ReadOnly] public NativeArray<int> chainFirst;              // the first point of each line, and one more at the end
    [ReadOnly] public NativeArray<byte> chainKind;
    [ReadOnly] public NativeArray<double> chainReach;           // units: farther than this from the line, nothing
    [ReadOnly] public NativeArray<double> chainSure;            // units: nearer than this to a line of wet ground, wet for sure
    [ReadOnly] public NativeArray<double> chainBox;             // four per line: least x and y, most x and y
    [NativeDisableParallelForRestriction] public NativeArray<int> first;                  // counting: how many each square has; filling: where its own begin
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<int> piece, of;   // the first point of each piece, and its line
    public int across;
    public double originX, originY, size;                       // size: units in a square
    public bool fill;

    public void Execute(int b)
    {
        double cx = originX + size * (b % across + 0.5), cy = originY + size * (b / across + 0.5), around = 0.70711 * size;
        int at = fill ? first[b] : 0, soaked = -1;
        for (int c = 0; c < chainKind.Length && soaked < 0; c++)
        {
            double sure = chainSure[c] - around;
            if (chainKind[c] != RiverBedJob.Wet || sure <= 0.0) continue;
            if (cx < chainBox[4 * c] - sure || cy < chainBox[4 * c + 1] - sure || cx > chainBox[4 * c + 2] + sure || cy > chainBox[4 * c + 3] + sure) continue;
            for (int a = chainFirst[c]; a < chainFirst[c + 1] - 1; a++)
                if (RiverBedJob.Away(vx[a], vy[a], vx[a + 1], vy[a + 1], cx, cy, out _) < sure * sure) { soaked = c; break; }
        }
        for (int c = 0; c < chainKind.Length; c++)
        {
            if (chainKind[c] == RiverBedJob.Wet && soaked >= 0)
            {
                if (c != soaked) continue;
                if (fill) { piece[at] = -1; of[at] = c; }
                at++;
                continue;
            }
            double reach = chainReach[c] + around;
            if (cx < chainBox[4 * c] - reach || cy < chainBox[4 * c + 1] - reach || cx > chainBox[4 * c + 2] + reach || cy > chainBox[4 * c + 3] + reach) continue;
            int a0 = chainFirst[c], a1 = chainFirst[c + 1] - 1;
            double limit = reach * reach, least = double.MaxValue;
            for (int a = a0; a < a1; a++) least = math.min(least, RiverBedJob.Away(vx[a], vy[a], vx[a + 1], vy[a + 1], cx, cy, out _));
            if (least > limit) continue;
            double far = math.sqrt(least) + 2.0 * around; // the nearest piece to any pixel of the square is no farther than this from its middle
            limit = math.min(limit, far * far);
            for (int a = a0; a < a1; a++)
            {
                double ax = vx[a], bx = vx[a + 1];
                if ((ax < cx - reach && bx < cx - reach) || (ax > cx + reach && bx > cx + reach)) continue;
                if (RiverBedJob.Away(ax, vy[a], bx, vy[a + 1], cx, cy, out _) > limit) continue;
                if (fill) { piece[at] = a; of[at] = c; }
                at++;
            }
        }
        if (!fill) first[b] = at;
    }
}

// What the rivers make of each pixel. One row per index.
//
// - A river is a smooth line with, at each point, its water Q, the curvature it feels (that of the river above, fading) and how
//   many riffles it has passed. A pixel asks the nearest point of the line: n metres to the left of the flow.
// - Width 5 √Q; mean depth 0.27 Q^(3/8). Depth at n: H × section × (1 − 3 C n), between 0 and 2 H: deeper on the outside of a bend,
//   a bar on the inside. Where the river runs straight, a riffle every 6 widths, wider and shallower, and bars on one side and the other.
// - The water lies 0.35 H under the banks. What is left dry inside them is a bar; outside, a levee that falls to nothing in 3 widths.
// - Old courses and old oxbows are wet ground; an oxbow that still lasts is a pond.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RiverBedJob : IJobFor
{
    [ReadOnly] public NativeArray<double> vx, vy, vq, vc, vp;   // the points: units, m³/s, 1/m, riffles
    [ReadOnly] public NativeArray<byte> chainKind;
    [ReadOnly] public NativeArray<double> chainSize;            // wet ground: half its width, m; a pond: its age, 0 to 1
    [ReadOnly] public NativeArray<uint> chainSalt;
    [ReadOnly] public NativeArray<int> first, piece, of;        // of BedBinJob
    [ReadOnly] public NativeArray<float> ground;                // the heights: under the sea's level nothing is asked
    public float sea;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> what;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> depth, levee; // m of water (a bar: under 0, its height); m of levee
    // Step 5d: the current, m/s to the east and to the north, where the water of a river or a stream runs. One value = not kept.
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> flowX, flowY;
    [NativeDisableParallelForRestriction] public NativeArray<int> probe;
    public int wide, pixel, bin, across;                        // bin: pixels in a square; across: squares in a row
    public double originX, originY, metres;                     // the corner, in units; metres in a unit
    public uint seed;
    // R1 and R2 (NoiseLab.Narrows, NarrowRule): the width of each point of a river against 5 √Q; per line of a river, its first place
    // for a gorge and how many; per place, where the gorge begins, in riffles, and how narrow it is (0 = none). One value = off, the
    // bits of before. white: 0 to 1, broken water; one value = not kept.
    [ReadOnly] public NativeArray<double> narrow, gorges;
    [ReadOnly] public NativeArray<int> chainGorge;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> white;
    public double narrows, rapids;
    public double back, rocks;                                              // R2b: NarrowRule.At.back; how many of the rows of a rapid have a rock, 0 to 1

    public const float Stone = 2f;           // of white: a rock that stands out of the water, not foam
    public const int Gorge = 3;              // numbers per place for a gorge: where it begins, how narrow it is, and its rows of rocks per riffle
    public const double RockEvery = 20.0;    // m between two rows of rocks (ours, as all of them: no spacing was found)
    const double RockLeast = 1.5, RockMore = 2.5, RockWidest = 0.1; // m of radius, and of the width at most
    const double RockAside = 0.75, RockWake = 6.0, RockFrom = 1.15, RockTo = 1.9; // of the half width; radii; riffles from the entrance of the gorge

    public const byte None = 0, Water = 1, Bar = 2, Pond = 3, Soaked = 4;   // what
    public const byte River = 0, Stream = 1, Oxbow = 2, Wet = 3;            // kinds of line, in this order

    public const double WidthBy = 5.0;       // w = 5 √Q m, as NoiseLab.RiverMetres (5 by eye; Moody & Troutman 2002 give 7.2)
    public const double DeepBy = 0.27;       // h = 0.27 Q^(3/8) m: Moody & Troutman's 0.27 Q^0.39, with the exponent a root can give
    const double Tilt = 3.0;                 // A of h = H (1 + A n C): 2.89 the mean of 45 bends (Suga, in Ikeda, Parker & Sawai 1981), 4 Engelund's
    const double Low = 0.35;                 // of H: the water under the level of the banks (by eye; with 0 no bar is ever dry)
    const double Straight = 0.25;            // curvature × width from which a river is not straight at all
    const double Riffle = 0.6;               // depth at a riffle against the mean (a riffle is 1.1 to 1.4 times shallower; ours)
    const double Wider = 0.10, Wobble = 0.12; // of the width: at a riffle, and by a noise two widths long
    const double Bars = 0.5;                 // curvature × width that a straight river feels, to one side and the other
    const double Levee = 0.35, LeveeFar = 3.0; // of H at the bank; widths at which it ends (a levee is 60 to 700 times wider than tall)
    const double StreamLeast = 0.05;         // m: the water at the edge of a stream
    public const double Loose = 0.25;        // of its width: how much the edge of wet ground wanders, by a wave 76 m long
    public const double PondHalf = 0.38, PondAround = 0.5, PondDeep = 0.5; // of the width of the river: the water of an oxbow, and its wet rim; of H

    public void Execute(int y)
    {
        if (y == 0) BurstProbe.Check(probe);
        double py = originY + pixel * (y + 0.5);
        for (int x = 0; x < wide; x++)
        {
            int i = y * wide + x, b = y / bin * across + x / bin, k = first[b], end = first[b + 1];
            if (flowX.Length > 1) { flowX[i] = 0f; flowY[i] = 0f; }
            if (white.Length > 1) white[i] = 0f;
            if (k == end || ground[i] < sea) { what[i] = None; depth[i] = 0f; levee[i] = 0f; continue; }
            double px = originX + pixel * (x + 0.5);
            bool inside = false, pond = false, wet = false;
            double foam = 0.0, runX = 0.0, runY = 0.0; // step 5d: the current of the water that gave `deep`
            double deep = 0.0, bank = 0.0, pool = 0.0, loose = 2.0; // loose: how much the edge of wet ground wanders here; 2 = not asked yet
            while (k < end)
            {
                int c = of[k];
                byte kind = chainKind[c];
                if (kind != River && inside) break;      // the river is over all the rest
                if (kind == Wet && (pond || wet)) break;
                if (piece[k] < 0) { wet = true; break; } // the whole square is wet ground
                if (kind != River && loose > 1.5) loose = 1.0 + Loose * GroundDetailJob.Wave(px, py, 7, seed);
                if (kind == Wet)
                {
                    double half = chainSize[c] * loose / metres;
                    for (; k < end && of[k] == c; k++)
                    {
                        int a = piece[k];
                        if (Away(vx[a], vy[a], vx[a + 1], vy[a + 1], px, py, out _) < half * half) { wet = true; break; }
                    }
                    continue;
                }
                int best = -1;
                double least = double.MaxValue, along = 0.0;
                // A picture cuts a river in one line or in two, by where its corner is. With one width all along, asking each line gave the
                // same; with Narrows it does not, so the nearest is looked for in the whole stretch: its lines follow one another.
                bool whole = kind == River && narrow.Length > 1;
                for (; k < end && (of[k] == c || (whole && chainKind[of[k]] == River && chainSalt[of[k]] == chainSalt[c])); k++)
                {
                    int a = piece[k];
                    double d = Away(vx[a], vy[a], vx[a + 1], vy[a + 1], px, py, out double t);
                    if (d < least) { least = d; best = a; along = t; }
                }
                double far = math.sqrt(least) * metres, q = vq[best] + along * (vq[best + 1] - vq[best]), w = WidthBy * math.sqrt(q), h = Deep(q);
                if (kind == Stream) // step 3: no bars, no levee; never thinner than a pixel, or it would come and go along its course
                {
                    double half = math.max(0.5 * w, 0.5 * pixel * metres);
                    if (far < half)
                    {
                        double u = far / half, u2 = u * u, d = math.max(StreamLeast, h * 1.25 * (1.0 - u2 * u2));
                        if (!inside || d > deep) { deep = d; Run(best, q, w, h, d, out runX, out runY); }
                        inside = true;
                    }
                    continue;
                }
                if (kind == Oxbow)
                {
                    double half = PondHalf * w * loose;
                    if (far < half) { pond = true; pool = math.max(pool, 0.3 + PondDeep * h * (1.0 - chainSize[c]) * (1.0 - far * far / (half * half))); }
                    else if (far < PondAround * w * loose) wet = true;
                    continue;
                }
                double ex = vx[best + 1] - vx[best], ey = vy[best + 1] - vy[best];
                double n = ex * (py - vy[best]) - ey * (px - vx[best]) < 0.0 ? -far : far; // metres to the left of the flow
                double bend = vc[best] + along * (vc[best + 1] - vc[best]), p = vp[best] + along * (vp[best + 1] - vp[best]);
                double nominal = w, calm = 0.0;
                NarrowRule.At at = default;
                bool changed = narrow.Length > 1;
                if (changed)
                {
                    int place = (int)(p / NarrowRule.Every), from = chainGorge[2 * c];
                    bool has = place >= 0 && place < chainGorge[2 * c + 1];
                    at = NarrowRule.Of(has ? p - gorges[Gorge * (from + place)] : 0.0, narrow[best] + along * (narrow[best + 1] - narrow[best]), has ? gorges[Gorge * (from + place) + 1] : 0.0,
                                       narrows, rapids, q / (w * h), h, back);
                    w *= at.c;
                    h /= at.c * at.k; // Q = width × depth × speed, whatever c and k
                    calm = at.calm;
                }
                double turn = math.abs(bend) * w, straight = (1.0 - math.min(1.0, turn / Straight)) * (1.0 - calm), wave = Cos(p);
                double width = w * (1.0 + Wobble * Noise(3.0 * p, chainSalt[c]) + Wider * straight * wave), off = math.abs(n) - 0.5 * width;
                if (off < 0.0)
                {
                    double felt = bend + Bars / w * Cos(0.5 * p - 0.25) * straight, u = 2.0 * n / width, u2 = u * u;
                    double d = math.min(2.0 * h, h * 1.25 * (1.0 - u2 * u2) * math.clamp(1.0 - Tilt * felt * n, 0.0, 2.0) * (1.0 - (1.0 - Riffle) * straight * (0.5 + 0.5 * wave))) - Low * (1.0 - calm) * h;
                    if (!inside || d > deep)
                    {
                        deep = d;
                        Run(best, q, w, h, d, out runX, out runY);
                        if (changed)
                        {
                            NarrowRule.Current(at, u, nominal, width, out double down, out double left);
                            double keep = runX;
                            runX = runX * down - runY * left;
                            runY = runY * down + keep * left;
                            foam = at.white * (1.0 - 0.6 * u2);
                            if (rocks > 0.0 && at.white > 0.0)
                            {
                                int place = (int)(p / NarrowRule.Every), g = Gorge * (chainGorge[2 * c] + place); // at.white is over 0 only in a gorge
                                foam = Rocks(foam, p - gorges[g], u, gorges[g + 2], place, chainSalt[c], nominal, width);
                            }
                        }
                    }
                    inside = true;
                }
                else if (off < LeveeFar * w)
                {
                    double f = 1.0 - off / (LeveeFar * w), more = 2.0 * math.min(0.5, turn);
                    bank = math.max(bank, Levee * (1.0 - calm) * h * (bend * n < 0.0 ? 1.0 + more : math.max(0.3, 1.0 - more)) * f * f); // taller on the outside of a bend
                }
            }
            what[i] = inside ? (deep > 0.0 ? Water : Bar) : pond ? Pond : wet ? Soaked : None;
            depth[i] = (float)(inside ? deep : pond ? pool : 0.0);
            levee[i] = (float)(inside || pond ? 0.0 : bank);
            if (flowX.Length > 1 && inside && deep > 0.0) { flowX[i] = (float)runX; flowY[i] = (float)runY; }
            if (white.Length > 1 && inside && deep > 0.0) white[i] = (float)foam;
        }
    }

    // Step 5d: the current where the water is d metres deep, along the piece that starts at point a. The mean speed is the water
    // over the section, Q / (w H); where it is deeper it runs faster, by the root of the depth (Chézy). Nothing is simulated.
    void Run(int a, double q, double w, double h, double d, out double x, out double y)
    {
        double ex = vx[a + 1] - vx[a], ey = vy[a + 1] - vy[a], length = math.sqrt(ex * ex + ey * ey);
        double speed = length > 0.0 && d > 0.0 && w > 0.0 && h > 0.0 ? q / (w * h) * math.sqrt(d / h) / length : 0.0;
        x = ex * speed;
        y = ey * speed;
    }

    // The rocks of a rapid: one row in each RockEvery metres, with one rock or none by a die with the salt of the stretch. What the
    // white is at this place of the river (s: riffles from the entrance of the gorge; u: share of the half width): Stone on a rock; more
    // foam against it and in the wake behind it, which says which way the water runs. The current is not turned aside.
    double Rocks(double foam, double s, double u, double rows, int place, uint salt, double nominal, double width)
    {
        int row = (int)math.floor((s - 1.0) * rows);
        for (int r = row - 2; r <= row + 1; r++)
        {
            int die = (place * 4096 + r) * 4;
            uint own = salt ^ 0x3C6EF372u;
            if (r < 0 || 0.5 + 0.5 * Value(die, own) >= rocks) continue;
            double at = 1.0 + (r + 0.5 + 0.3 * Value(die + 1, own)) / rows;
            if (at < RockFrom || at > RockTo) continue;
            double radius = math.min(RockLeast + RockMore * (0.5 + 0.5 * Value(die + 3, own)), RockWidest * width);
            double ds = (s - at) * NarrowRule.Riffle * nominal, dn = 0.5 * width * (u - RockAside * Value(die + 2, own)), far = ds * ds + dn * dn;
            if (far < radius * radius) return Stone;
            if (ds > 0.0 && ds < RockWake * radius && math.abs(dn) < radius * (1.1 - 0.6 * ds / (RockWake * radius))) foam += 0.8 * rapids * (1.0 - ds / (RockWake * radius));
            else if (ds <= 0.0 && far < 2.6 * radius * radius) foam += 0.6 * rapids;
        }
        return math.min(1.4, foam);
    }

    public static double Deep(double q)
    {
        double r = math.sqrt(math.sqrt(math.sqrt(q)));
        return DeepBy * r * r * r;
    }

    // The square of how far (px, py) is from the piece a → b, and where along it the nearest point is.
    public static double Away(double ax, double ay, double bx, double by, double px, double py, out double t)
    {
        double ex = bx - ax, ey = by - ay, dx = px - ax, dy = py - ay, long2 = ex * ex + ey * ey;
        t = long2 > 0.0 ? math.clamp((dx * ex + dy * ey) / long2, 0.0, 1.0) : 0.0;
        dx -= t * ex;
        dy -= t * ey;
        return dx * dx + dy * dy;
    }

    // A wave as a cosine, without one: 1 at each whole number, −1 halfway.
    static double Cos(double u)
    {
        double t = math.abs(2.0 * (u - math.floor(u)) - 1.0);
        return 2.0 * t * t * (3.0 - 2.0 * t) - 1.0;
    }

    static double Noise(double s, uint salt)
    {
        double whole = math.floor(s), t = s - whole, u = t * t * (3.0 - 2.0 * t), a = Value((int)whole, salt);
        return a + u * (Value((int)whole + 1, salt) - a);
    }

    public static double Value(int i, uint salt)
    {
        uint k = (uint)i * 0x9E3779B1u ^ salt * 0x85EBCA77u;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 12;
        k *= 0x297A2D39u;
        k ^= k >> 15;
        return (k & 0xFFFFu) / 32767.5 - 1.0;
    }
}
