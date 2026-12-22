using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// PL-14, what is overhead beyond the crowns: the rock shelter (alero). Research: Documentation~/research/2026-12-21-caves-overhangs-and-roofs.md.
//
// A shelter is the foot of a rock face where the soft layer under the hard one has gone (water, frost, the waves): the floor goes on
// under the rock. Chile: Cueva Fell, 9 m deep and 10 m wide with a mouth 3 m high; Cerro Castillo, 5 m deep along some 30 m (both from
// a search summary). The land here is gentle, so no face comes from the geometry: the rule is «a cell that is not rock, with rock
// uphill within the depth of the shelter there». Whether a stretch of rock has a shelter, and how deep it goes, is a noise read at the
// rock, fixed to the world: a stretch of foot gets the same roof all along. Near water (the river that undercuts, the waves of
// Anzota and of the marble of General Carrera) twice as much of the rock has it.
//
// Its own layer, not a thing: what stands on the floor (a shrub, a boulder) is still there under the roof. Only the cells of 1.19 m
// (the zone and the tiles of Walk) have it. Rock is read as CellJob reads it (the same slope and the same noise, in the same order of
// operations), in the margin around the picture as well: a tile's roofs do not depend on the tile.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RoofJob : IJobFor
{
    [ReadOnly] public NativeArray<float> smooth;   // as CellJob's: `wide` across, `margin` more on each side
    [ReadOnly] public NativeArray<byte> around;    // Land, Sea, River or Lake, as smooth
    [ReadOnly] public NativeArray<float> near;     // pixels from each cell of the picture to the nearest water
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> roofs;
    public int n, wide, margin, pixel;
    public double originX, originY, metres, tall;
    public uint seed;                              // CellJob's: the noise that moves the edge of the rock is the same
    public double gateFrom, gateNear;              // the gate a stretch of rock must pass, away from the water and near it (NoiseLab.Roof)

    public const byte Sky = 0, Shelter = 1;
    public const int Reach = 8;                    // cells: the deepest a shelter goes
    // Ours, on the two Chilean shelters measured: 2.4 to 9.5 m deep (Cerro Castillo 5, Fell 9).
    public const double DepthLeast = 2.4, DepthMost = 9.5;
    public const double WaterNear = 20.0;          // metres: a shelter this near water is twice as likely (ours)
    public const int GateShift = 6, DepthShift = 5; // waves of 38 m (stretches of rock 10–30 m long with a roof) and of 19 m (the depth along it)

    double Wander(double px, double py) =>
        0.5 * GroundDetailJob.Wave(px, py, 10, seed) + 0.3 * GroundDetailJob.Wave(px, py, 8, seed + 1u) + 0.2 * GroundDetailJob.Wave(px, py, 7, seed + 2u);

    public static double Gate(double px, double py, uint seed) =>
        0.7 * GroundDetailJob.Wave(px, py, GateShift, seed + 20u) + 0.3 * GroundDetailJob.Wave(px, py, GateShift - 2, seed + 21u);

    // As CellJob: slope over RockSlope, moved by the noise of the edges.
    bool Rocky(int e, double px, double py, double perRun, out double gx, out double gy)
    {
        gx = ((double)smooth[e + 1] - smooth[e - 1]) * perRun;
        gy = ((double)smooth[e + wide] - smooth[e - wide]) * perRun;
        double slope = math.sqrt(gx * gx + gy * gy);
        return slope > CellJob.RockSlope + CellJob.SlopeWander * Wander(px, py);
    }

    public void Execute(int y)
    {
        double py = originY + pixel * (y + 0.5), size = pixel * metres, perRun = tall / (2.0 * size);
        for (int x = 0; x < n; x++)
        {
            int i = y * n + x, e = (y + margin) * wide + x + margin;
            double px = originX + pixel * (x + 0.5);
            byte roof = Sky;
            if (!Rocky(e, px, py, perRun, out double gx, out double gy))
            {
                double slope = math.sqrt(gx * gx + gy * gy);
                if (slope > 0.0)
                {
                    double ux = gx / slope, uy = gy / slope; // uphill
                    for (int s = 1; s <= Reach; s++)
                    {
                        int cx = x + (int)math.floor(ux * s + 0.5), cy = y + (int)math.floor(uy * s + 0.5), f = (cy + margin) * wide + cx + margin;
                        double rx = originX + pixel * (cx + 0.5), ry = originY + pixel * (cy + 0.5);
                        if (around[f] != CellJob.Land || !Rocky(f, rx, ry, perRun, out _, out _)) continue;
                        double deep = DepthLeast + (DepthMost - DepthLeast) * (0.5 + 0.5 * GroundDetailJob.Wave(rx, ry, DepthShift, seed + 22u));
                        double gate = near[i] * size < WaterNear ? gateNear : gateFrom;
                        if (s * size <= deep && Gate(rx, ry, seed) > gate) roof = Shelter;
                        break;
                    }
                }
            }
            roofs[i] = roof;
        }
    }
}

public partial class NoiseLab
{
    // 0 = off; 0.5 = about one stretch of rock in ten has a shelter at its foot (twice that near water); 1 = twice as many.
    [SerializeField, Range(0f, 1f)] float shelters = 0f;
    const double ShelterShare = 0.10;   // of the stretches of rock, at 0.5 (Claudio, 2026-12-21: «expresivo», found while walking)
    const double GateSigma = 0.201;     // the spread of RoofJob.Gate: 0.2011 over 200,000 random points (a copy of Wave in Python, 2026-12-21); asking 10 % gives 10.4 %

    byte[] cellRoofs;                   // of the picture shown (and of the window while walking); null = none
    float roofMs;
    int roofCells;

    bool SheltersOn => shelters > 0f;

    void ShelterSlider()
    {
        if (!CellsShown) return;
        shelters = R2(Slider("Shelters", shelters, 0f, 1f, "0.00",
            "Rock shelters (aleros): at the foot of rock, the floor goes on under it, 2.4 to 9.5 m deep, as Cueva Fell or Cerro Castillo in Magallanes. Walking, one is under it as under a crown. 0 = off. 0.5 = about one stretch of rock in ten, twice that near water. 1 = twice as many. Only in the cells of 1.19 m (Open 305 m, Walk)."));
    }

    // The gate a stretch must pass so that `share` of them pass it: the noise taken as a normal of spread GateSigma (Acklam's rational
    // probit, to 1e-9; computed here, not in the job, and passed as a number).
    static double ShelterGate(double share)
    {
        share = System.Math.Min(System.Math.Max(share, 1e-6), 1.0 - 1e-6);
        return GateSigma * Probit(1.0 - share);
    }

    static double Probit(double p)
    {
        double[] a = { -3.969683028665376e+01, 2.209460984245205e+02, -2.759285104469687e+02, 1.383577518672690e+02, -3.066479806614716e+01, 2.506628277459239e+00 };
        double[] b = { -5.447609879822406e+01, 1.615858368580409e+02, -1.556989798598866e+02, 6.680131188771972e+01, -1.328068155288572e+01 };
        double[] c = { -7.784894002430293e-03, -3.223964580411365e-01, -2.400758277161838e+00, -2.549732539343734e+00, 4.374664141464968e+00, 2.938163982698783e+00 };
        double[] d = { 7.784695709041462e-03, 3.224671290700398e-01, 2.445134137142996e+00, 3.754408661907416e+00 };
        if (p < 0.02425)
        {
            double q = System.Math.Sqrt(-2.0 * System.Math.Log(p));
            return (((((c[0] * q + c[1]) * q + c[2]) * q + c[3]) * q + c[4]) * q + c[5]) / ((((d[0] * q + d[1]) * q + d[2]) * q + d[3]) * q + 1.0);
        }
        if (p > 1.0 - 0.02425) return -Probit(1.0 - p);
        double r = p - 0.5, t = r * r;
        return (((((a[0] * t + a[1]) * t + a[2]) * t + a[3]) * t + a[4]) * t + a[5]) * r / (((((b[0] * t + b[1]) * t + b[2]) * t + b[3]) * t + b[4]) * t + 1.0);
    }

    // Called by CellTypes with its arrays, once the types are made.
    void MakeRoofs(NativeArray<float> smooth, NativeArray<byte> around, NativeArray<float> near, long x, long y, int pixel, int n, int rows, int wide, int margin, bool burst)
    {
        cellRoofs = null;
        roofMs = 0f;
        roofCells = 0;
        if (!SheltersOn || pixel > WalkCell || margin <= RoofJob.Reach + 1) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        double share = ShelterShare * 2.0 * shelters;
        using NativeArray<byte> nRoofs = Out<byte>(n * rows);
        Rows(new RoofJob
        {
            smooth = smooth, around = around, near = near, roofs = nRoofs, n = n, wide = wide, margin = margin, pixel = pixel, originX = x, originY = y,
            metres = KmPerView * 1000.0 / UnitsPerView, tall = MetresPerHeight, seed = (uint)seed + 12u * 7919u,
            gateFrom = ShelterGate(share), gateNear = ShelterGate(System.Math.Min(1.0, 2.0 * share))
        }, rows, burst);
        cellRoofs = nRoofs.ToArray();
        foreach (byte r in cellRoofs) if (r != RoofJob.Sky) roofCells++;
        roofMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    string RoofSummary() => SheltersOn && cellRoofs != null ? $"; shelters {F(shelters)}: {roofCells} cells under rock ({100f * roofCells / cellRoofs.Length:0.0}%), {roofMs:0.0} ms" : "";

    // Burst check, shelters. Rock is rare on this gentle land, so first a search: zones of 305 m on a square of 7 × 7 around the view
    // (2.1 km), the one with most cells at the foot of rock. There, with a synthetic climate (as CellCheck) and Shelters at half if
    // it is 0: plain C# against Burst, and moved a quarter. Also how the gate's noise is spread (points off its lattice).
    string RoofCheck()
    {
        if (!RiversAvailable) return "";
        PrepareNear();
        const int n = WalkN;
        const int pixel = WalkCell;
        long span = (long)n * pixel, top = (long)(2f * LatitudeSpan) * UnitsPerView - span;
        long cx = FloorDiv(ViewX + UnitsPerView / 2 - span / 2, pixel) * pixel, cy = FloorDiv(ViewY + UnitsPerView / 2 - span / 2, pixel) * pixel;
        int shift = n / 4;
        float keepShelters = shelters;
        if (shelters == 0f) shelters = 0.5f;
        long y = cy;
        byte[] At(long left, long bottom, bool burst, out byte[] types)
        {
            float[] heights = CloseRead(left, bottom, pixel, n, n, true, out _, out _, out float[] sand, out _);
            float[] temp = new float[n * n], moist = new float[n * n];
            for (int i = 0; i < temp.Length; i++) { temp[i] = 0.5f; moist[i] = 0.5f; }
            types = CellTypes(left, bottom, pixel, n, n, burst, heights, temp, moist, sand, out _, out _);
            return cellRoofs;
        }
        int Foot(byte[] types, byte[] roofs, out int roofed, out int rock)
        {
            int foot = 0;
            roofed = rock = 0;
            for (int i = 0; i < types.Length; i++)
            {
                if (types[i] == CellJob.Rock) { rock++; continue; }
                int ix = i % n, iy = i / n;
                if (ix > 0 && iy > 0 && ix < n - 1 && iy < n - 1
                    && (types[i - 1] == CellJob.Rock || types[i + 1] == CellJob.Rock || types[i - n] == CellJob.Rock || types[i + n] == CellJob.Rock))
                {
                    foot++;
                    if (roofs != null && roofs[i] != RoofJob.Sky) roofed++;
                }
            }
            return foot;
        }
        try
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            long x = cx;
            int best = -1, zonesWithRock = 0;
            for (int j = -3; j <= 3; j++)
                for (int i = -3; i <= 3; i++)
                {
                    long zx = cx + i * span, zy = System.Math.Min(System.Math.Max(cy + j * span, 0L), top);
                    At(zx, zy, true, out byte[] t);
                    int foot = Foot(t, null, out _, out int r);
                    if (r > 0) zonesWithRock++;
                    if (foot > best) { best = foot; x = zx; y = zy; }
                }
            float searchMs = (float)watch.Elapsed.TotalMilliseconds;
            double codeX = (x + span / 2 - UnitsPerView / 2) / (double)UnitsPerView, codeY = (y + span / 2 - UnitsPerView / 2) / (double)UnitsPerView - LatitudeSpan;
            byte[] a = At(x, y, false, out byte[] typesA);
            float plainMs = roofMs;
            byte[] b = At(x, y, true, out _);
            float burstMs = roofMs;
            byte[] c = At(x + shift * pixel, y, true, out _);
            int differ = 0, moved = 0, under = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) differ++;
                if (i % n >= shift && b[i] != c[i - shift]) moved++;
                if (b[i] != RoofJob.Sky) under++;
            }
            int footAll = Foot(typesA, b, out int footRoofed, out int rock);
            uint s0 = (uint)seed + 12u * 7919u;
            double sum = 0.0, sum2 = 0.0;
            int count = 0;
            for (int j = 0; j < 64; j++)
                for (int i = 0; i < 64; i++)
                {
                    double g = RoofJob.Gate(x + i * 37.37 + j * 0.913, y + j * 41.13 + i * 0.577, s0); // off the lattice of the noise
                    sum += g; sum2 += g * g; count++;
                }
            double mean = sum / count, sigma = System.Math.Sqrt(System.Math.Max(0.0, sum2 / count - mean * mean));
            return $"\nroof: searched 49 zones of 305 m around the view in {searchMs:0} ms, {zonesWithRock} with rock; the one with most foot of rock is at x={codeX:0.00000};y={codeY:0.00000} " +
                   $"(shelters {F(shelters)}, synthetic climate): plain C# {plainMs:0.0} ms, Burst {burstMs:0.0} ms, {differ} of {a.Length} cells differ; moved a quarter: {moved} change; " +
                   $"{under} cells under rock, {rock} of rock, {footRoofed} of {footAll} cells at the foot of rock under it ({(footAll > 0 ? 100f * footRoofed / footAll : 0f):0}%); the gate's noise: mean {mean:0.000}, spread {sigma:0.000} (GateSigma {GateSigma})";
        }
        finally
        {
            shelters = keepShelters;
        }
    }
}
