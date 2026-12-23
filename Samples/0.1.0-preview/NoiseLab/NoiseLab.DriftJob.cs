using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// PL-14, R2b: what floats on a river (see NoiseLab.Drift). Research: Documentation~/research/2026-12-23-river-legible.md §3.
// Only + − × ÷ and √, in double and in units of the world, so that Burst and plain C# give the same bits, and any window too.
//
// - No state: a grid fixed to the world draws an anchor per cell and per life. What floats goes through its anchor at half its life;
//   where it is now comes from following the current from there, forwards or back. So it depends on the clock and the place alone.
// - It fades in and out: at the ends of its life, and as it nears the farthest it may be from its anchor.
// - A log is two ends that read the current: their mean moves it, their difference turns it.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct DriftJob : IJobFor
{
    [ReadOnly] public NativeArray<float> flowX, flowY, white;   // the field: m/s, and 0 to 1 of broken water (one value = none)
    public double fieldX, fieldY;                               // its corner, units
    public int fieldPixel, wide, high;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<double> x, y;            // units
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> shown, dirX, dirY, size; // 0 = nothing there; a log: the way it lies and its metres
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> leaf;
    public int across, side;                                    // cells of anchors in a row; units in one
    public long cellX, cellY;                                   // the first
    public double clock, life, fades, reach, metres, by, share; // seconds; units; metres in a unit; how much of the current counts; how many there are
    public bool logs;
    public uint seed;

    public const double Round = 600.0;                          // s: the clock begins again. Every life goes into it a whole number of times
    const int Around = 1 << 26;                                 // units round the planet
    const double Step = 0.5, LogStep = 0.25;                    // s
    public const double LogLeast = 3.0, LogMore = 9.0;          // m

    static uint Hash(uint a, uint b, uint c, uint salt)
    {
        uint k = a * 0x9E3779B1u ^ b * 0x85EBCA77u ^ c * 0xC2B2AE3Du ^ salt;
        k ^= k >> 15; k *= 0x2C1B3C6Du;
        k ^= k >> 12; k *= 0x297A2D39u;
        return k ^ k >> 15;
    }

    static double Part(uint k) => (k >> 8) / 16777216.0; // 0 to 1

    // The current at a place, between the middles of four cells of the field. Outside it, none.
    double2 At(double px, double py)
    {
        double gx = (px - fieldX) / fieldPixel - 0.5, gy = (py - fieldY) / fieldPixel - 0.5;
        int i = (int)math.floor(gx), j = (int)math.floor(gy);
        if (i < 0 || j < 0 || i + 1 >= wide || j + 1 >= high) return new double2(0.0);
        double u = gx - i, v = gy - j;
        int k = j * wide + i;
        double lowX = flowX[k] + u * ((double)flowX[k + 1] - flowX[k]), highX = flowX[k + wide] + u * ((double)flowX[k + wide + 1] - flowX[k + wide]);
        double lowY = flowY[k] + u * ((double)flowY[k + 1] - flowY[k]), highY = flowY[k + wide] + u * ((double)flowY[k + wide + 1] - flowY[k + wide]);
        return by * new double2(lowX + v * (highX - lowX), lowY + v * (highY - lowY));
    }

    bool Runs(double px, double py)
    {
        int i = (int)math.floor((px - fieldX) / fieldPixel), j = (int)math.floor((py - fieldY) / fieldPixel);
        return i >= 0 && j >= 0 && i < wide && j < high && (flowX[j * wide + i] != 0f || flowY[j * wide + i] != 0f);
    }

    public void Execute(int row)
    {
        for (int c = 0; c < across; c++)
        {
            int o = row * across + c;
            shown[o] = 0f;
            long gx = cellX + c, gy = cellY + row;
            uint hx = (uint)(((gx * side) & (Around - 1)) / side), hy = (uint)gy;
            double t = clock + life * Part(Hash(hx, hy, 0xFFFFu, seed)), turn = math.floor(t / life), age = t - turn * life;
            uint which = (uint)((int)turn % (int)(Round / life));
            uint a = Hash(hx, hy, which, seed + 1u), b = Hash(hx, hy, which, seed + 2u), n = Hash(hx, hy, which, seed + 3u), m = Hash(hx, hy, which, seed + 4u);
            double ax = (gx + Part(a)) * side, ay = (gy + Part(b)) * side;
            if (!Runs(ax, ay)) continue;
            double much = share;
            if (white.Length > 1) // more flecks where the water breaks
            {
                int i = (int)math.floor((ax - fieldX) / fieldPixel), j = (int)math.floor((ay - fieldY) / fieldPixel);
                if (!logs) much *= 1.0 + 2.0 * math.min(1f, white[j * wide + i]);
            }
            if (Part(n) >= much) continue;

            double left = age - 0.5 * life, sign = left < 0.0 ? -1.0 : 1.0, step = logs ? LogStep : Step;
            left *= sign;
            double px = ax, py = ay, length = 0.0;
            double2 d = new double2(1.0, 0.0);
            if (logs)
            {
                length = LogLeast + LogMore * Part(m) * Part(m);
                d = At(ax, ay);
                double speed = math.sqrt(d.x * d.x + d.y * d.y);
                if (speed > 0.0) d /= speed; else d = new double2(1.0, 0.0);
                // Only where the river is some two lengths wide.
                double off = length / metres;
                if (!Runs(ax - d.y * off, ay + d.x * off) || !Runs(ax + d.y * off, ay - d.x * off)) continue;
                double skew = 0.8 * Part(a ^ m) - 0.4;
                d += skew * new double2(-d.y, d.x);
                d /= math.sqrt(d.x * d.x + d.y * d.y);
            }
            double half = 0.5 * length / metres, farthest = reach * reach;
            bool gone = false;
            while (left > 1e-9)
            {
                double h = sign * math.min(step, left);
                left -= step;
                double2 v;
                if (logs)
                {
                    double2 head = At(px + half * d.x, py + half * d.y), tail = At(px - half * d.x, py - half * d.y);
                    v = 0.5 * (head + tail);
                    double spin = ((head.y - tail.y) * d.x - (head.x - tail.x) * d.y) / length;
                    d += h * spin * new double2(-d.y, d.x);
                    d /= math.sqrt(d.x * d.x + d.y * d.y);
                }
                else
                {
                    v = At(px, py);
                    v = At(px + 0.5 * h / metres * v.x, py + 0.5 * h / metres * v.y);
                }
                if (v.x == 0.0 && v.y == 0.0) break; // aground: it stays
                px += h / metres * v.x;
                py += h / metres * v.y;
                double far = (px - ax) * (px - ax) + (py - ay) * (py - ay);
                if (far >= farthest) { gone = true; break; }
            }
            if (gone) continue;
            double away = math.sqrt((px - ax) * (px - ax) + (py - ay) * (py - ay));
            double shows = math.min(1.0, math.min(age, life - age) / fades) * math.min(1.0, 5.0 * (1.0 - away / reach));
            x[o] = px;
            y[o] = py;
            shown[o] = (float)shows;
            dirX[o] = (float)d.x;
            dirY[o] = (float)d.y;
            size[o] = (float)length;
            leaf[o] = (byte)((m & 3u) == 0u ? 1 : 0);
        }
    }
}
