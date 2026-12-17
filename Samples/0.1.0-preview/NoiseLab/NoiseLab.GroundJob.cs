using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// HZc: the pictures closer than 20 km (see NoiseLab.Ground). Only + − × ÷ and √, in double and rounded when stored, so that
// Burst and plain C# give the same bits.

// One layer of the ground (cells of 38 m) at the pixels of a picture, with the curve of ReadPlanet. Places are whole numbers:
// units of 0.6 m from the corner of the first cell of the patch, doubled so that the middle of an odd pixel is whole too.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct GroundReadJob : IJobFor
{
    [ReadOnly] public NativeArray<float> patch;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    [NativeDisableParallelForRestriction] public NativeArray<int> probe;
    public int w, patchW, relX, relY, pixel, edge; // result: w wide, with `edge` pixels more on each side

    const int Cell2 = 2 * NoiseLab.GroundUnits; // a cell, in half units

    public void Execute(int y)
    {
        if (y == 0) BurstProbe.Check(probe);
        int v = 2 * relY + pixel * (2 * (y - edge) + 1) - Cell2 / 2, y0 = v / Cell2;
        double4 wY = ErosionApplyJob.Weights((v - y0 * Cell2) / (double)Cell2);
        for (int x = 0; x < w; x++)
        {
            int u = 2 * relX + pixel * (2 * (x - edge) + 1) - Cell2 / 2, x0 = u / Cell2;
            double4 wX = ErosionApplyJob.Weights((u - x0 * Cell2) / (double)Cell2);
            double sum = 0.0;
            for (int r = 0; r < 4; r++)
            {
                int at = (y0 - 1 + r) * patchW + x0 - 1;
                sum += wY[r] * (wX[0] * patch[at] + wX[1] * patch[at + 1] + wX[2] * patch[at + 2] + wX[3] * patch[at + 3]);
            }
            result[y * w + x] = (float)sum;
        }
    }
}

// The relief under 1.2 km, over the smooth ground of a picture. Waves of 1.2 km, 610 m, 305 m… down to eight pixels, each half
// as tall as the one before (the land is as rough at every size). Each wave is a noise on a grid of whole cells fixed to the
// world: the cell is a whole number and the place inside it a remainder, so it is as exact at x = 16 as at x = 0, and it goes
// round the planet without a seam. Taller on slopes, as the fine relief of the gullies; none under water, and it fades at the shore.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct GroundDetailJob : IJobFor
{
    [ReadOnly] public NativeArray<float> smooth; // n + 2 wide: one pixel more on each side
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    [NativeDisableParallelForRestriction] public NativeArray<int> probe;
    public int n, pixel, lowest;      // lowest: the shortest wave, as a power of two of units
    public double originX, originY;   // of the corner of the picture, in units
    public float sea, strength;
    public uint seed;

    public const int Longest = 11;    // 2048 units: 1.2 km
    const int Around = 26;            // the planet is 2^26 units round
    const double Relief = 2.8;        // as FineErosionJob at Gullies 0.7
    const double Flat = 0.004, HalfWave = 12.8, Shore = 0.01; // as FineErosionJob
    const double Tallest = 0.02;      // however steep the land (by eye: with the 0.11 of the gullies the mountains were all noise)
    const double Share = 1.0 / 12.0;  // the 1.2 km wave against that size (by eye; going on from the shortest wave of the gullies, 2 km and an eighth of the longest, it would be 1/24)
    const double FineCell = 1024.0;   // units in a cell of the gullies: the slope is measured over one

    public void Execute(int y)
    {
        if (y == 0) BurstProbe.Check(probe);
        int sw = n + 2;
        double perCell = FineCell / pixel, py = originY + pixel * (y + 0.5);
        for (int x = 0; x < n; x++)
        {
            int i = (y + 1) * sw + x + 1;
            double h = smooth[i];
            if (h < sea) { result[y * n + x] = smooth[i]; continue; }
            double gx = 0.5 * perCell * ((double)smooth[i + 1] - smooth[i - 1]), gy = 0.5 * perCell * ((double)smooth[i + sw] - smooth[i - sw]);
            double size = Relief * (Flat + HalfWave * math.sqrt(gx * gx + gy * gy));
            size = size * Tallest / (size + Tallest);
            double px = originX + pixel * (x + 0.5), sum = 0.0, weight = 1.0;
            for (int s = Longest; s >= lowest; s--, weight *= 0.5) sum += weight * Wave(px, py, s, seed + (uint)s * 0x9E3779B1u);
            double add = 2.0 * strength * Share * size * math.min(1.0, (h - sea) / Shore) * sum;
            result[y * n + x] = (float)math.max((double)sea, h + add);
        }
    }

    static uint Hash(int x, int y, uint seed)
    {
        uint k = (uint)x * 0x9E3779B1u ^ (uint)y * 0x85EBCA77u ^ seed;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 12;
        k *= 0x297A2D39u;
        k ^= k >> 15;
        return k;
    }

    static double Slope(uint k, double x, double y)
    {
        switch (k & 7u)
        {
            case 0: return x + y;
            case 1: return y - x;
            case 2: return x - y;
            case 3: return -x - y;
            case 4: return x;
            case 5: return -x;
            case 6: return y;
            default: return -y;
        }
    }

    static double Ease(double t) => t * t * t * (t * (6.0 * t - 15.0) + 10.0);

    // Between −1 and 1. Dividing by a power of two loses nothing.
    public static double Wave(double px, double py, int shift, uint seed)
    {
        double size = 1 << shift, gx = px / size, gy = py / size, fx = math.floor(gx), fy = math.floor(gy), tx = gx - fx, ty = gy - fy;
        int round = (1 << (Around - shift)) - 1, x0 = (int)fx & round, x1 = (x0 + 1) & round, y0 = (int)fy;
        double a = Slope(Hash(x0, y0, seed), tx, ty), b = Slope(Hash(x1, y0, seed), tx - 1.0, ty);
        double c = Slope(Hash(x0, y0 + 1, seed), tx, ty - 1.0), d = Slope(Hash(x1, y0 + 1, seed), tx - 1.0, ty - 1.0);
        double u = Ease(tx), v = Ease(ty), low = a + u * (b - a), high = c + u * (d - c);
        return low + v * (high - low);
    }
}
