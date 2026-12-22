using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// PL-14: the air of the day and of the night. Research: Documentation~/research/2026-12-22-day-night-and-tides.md, step 2.
//
// - The temperature of the climate is the middle between the coldest and the warmest of the day. The hour moves the air around it by
//   a curve that is always the same (Parton and Logan 1981: a sine by day, a decay by night), and by an amount of the place.
// - That amount, the swing, grows with the distance to the sea, with dry air and with the height. That it does so is published
//   (Jackson and Forster 2010); the formula is ours, set by days of Chilean stations.
// - One swing for the whole window (76 m): the air mixes. What changes from cell to cell is what one feels (NoiseLab.Heat).
// - The distance to the sea is made once for the planet, on its grid of 39 km, with the coast placed inside the cells.
public static class AirRule
{
    public const double Shore = 5.0;       // °C between the coldest and the warmest of a day beside the sea
    public const double Inland = 5.0;      // more, far from the sea
    public const double Dry = 8.0;         // more, far from the sea, with no moisture
    public const double High = 1.5;        // more, far from the sea, for each kilometre of height
    public const double SeaReach = 30.0;   // km in which what the sea holds back falls to a third (e to the −1)
    public const double Lag = 1.86, Decay = 2.2; // hours from noon to the warmest; and how fast the night cools (air at 1.5 m, Denver)

    // °C between the coldest and the warmest of a day. Moisture from 0 to 1.
    public static double Swing(double seaKm, double moisture, double metres)
    {
        double away = 1.0 - 1.0 / StepRule.Exp(math.clamp(seaKm / SeaReach, 0.0, 4.0));
        return Shore + away * (Inland + Dry * (1.0 - math.clamp(moisture, 0.0, 1.0)) + High * math.max(0.0, metres) * 0.001);
    }

    // 0 = the coldest of the day, at sunrise; 1 = the warmest, 1.86 hours after noon. The night ends where the day begins.
    public static double Shape(double hour, double dayHours = 12.0)
    {
        double rise = 12.0 - 0.5 * dayHours, since = hour - rise;
        since -= 24.0 * math.floor(since / 24.0);
        if (since <= dayHours) return Day(since, dayHours);
        double end = 1.0 / StepRule.Exp(Decay), left = 1.0 / StepRule.Exp(Decay * (since - dayHours) / (24.0 - dayHours));
        return Day(dayHours, dayHours) * (left - end) / (1.0 - end);
    }

    static double Day(double since, double dayHours) => HourRule.Sine(math.PI_DBL * since / (dayHours + 2.0 * Lag));

    // °C over the climate's, at an hour.
    public static double Over(double swing, double hour, double dayHours = 12.0) => swing * (Shape(hour, dayHours) - 0.5);
}

// How far each cell of the planet is from the coast, in cells: over 0 on land, under 0 in the sea, so that 0 falls on the coast
// when it is read between cells. Each cell passes on the point of the coast nearest to it (Danielsson 1980), there and back.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct SeaDistanceJob : IJob
{
    [ReadOnly] public NativeArray<float> heights;
    public NativeArray<float> result;
    public int w, h;
    public float sea;

    public void Execute()
    {
        var to = new NativeArray<double2>(w * h, Allocator.Temp, NativeArrayOptions.UninitializedMemory); // from the cell to its point of the coast
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                double here = (double)heights[y * w + x] - sea;
                double2 best = new double2(1e6, 0.0);
                for (int d = 0; d < 4; d++)
                {
                    int dx = d == 0 ? 1 : d == 1 ? -1 : 0, dy = d == 2 ? 1 : d == 3 ? -1 : 0;
                    if (y + dy < 0 || y + dy >= h) continue;
                    double there = (double)heights[(y + dy) * w + (x + dx + w) % w] - sea;
                    if (here >= 0.0 == there >= 0.0) continue;
                    double part = here / (here - there);
                    if (part < math.abs(best.x) + math.abs(best.y)) best = new double2(dx * part, dy * part);
                }
                to[y * w + x] = best;
            }
        for (int turn = 0; turn < 2; turn++) // the planet is round: the second turn crosses the seam
        {
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++) { Ask(to, x, y, -1, 0); Ask(to, x, y, -1, -1); Ask(to, x, y, 0, -1); Ask(to, x, y, 1, -1); }
                for (int x = w - 1; x >= 0; x--) Ask(to, x, y, 1, 0);
            }
            for (int y = h - 1; y >= 0; y--)
            {
                for (int x = w - 1; x >= 0; x--) { Ask(to, x, y, 1, 0); Ask(to, x, y, 1, 1); Ask(to, x, y, 0, 1); Ask(to, x, y, -1, 1); }
                for (int x = 0; x < w; x++) Ask(to, x, y, -1, 0);
            }
        }
        for (int i = 0; i < result.Length; i++) result[i] = (float)(heights[i] >= sea ? math.length(to[i]) : -math.length(to[i]));
        to.Dispose();
    }

    void Ask(NativeArray<double2> to, int x, int y, int dx, int dy)
    {
        if (y + dy < 0 || y + dy >= h) return;
        double2 by = to[(y + dy) * w + (x + dx + w) % w] + new double2(dx, dy);
        if (math.lengthsq(by) < math.lengthsq(to[y * w + x])) to[y * w + x] = by;
    }
}

public partial class NoiseLab
{
    float airSwing = 1f;            // how much of the swing counts: 0 = none, the air of the climate at every hour
    float[] seaFar;               // of the planet grid: SeaDistanceJob
    string seaFarKey;
    float seaFarMs;
    double walkSeaKm, walkSwing, walkAir; // of the window: km to the sea; °C of the day; °C over the climate at this hour

    void SwingSlider()
    {
        airSwing = R2(Slider("Swing", airSwing, 0f, 2f, "0.00", "How much the air warms by day and cools by night: little by the sea, much inland, in the dry and high up. The coldest at sunrise, the warmest near 14:00. 0 = the same air at every hour. 1 = as found. 2 = twice. It moves the degrees at the foot and the colours of Heat."));
    }

    void EnsureSeaDistance()
    {
        EnsureRivers();
        string key = $"{riverHeightKey}|{riverClimateKey}|{F(threshold)}";
        if (seaFar != null && seaFarKey == key) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        seaFar = SeaDistance(riverHeight, RiverW, RiverH, threshold, useBurst);
        seaFarKey = key;
        seaFarMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    static float[] SeaDistance(float[] heights, int w, int h, float sea, bool burst)
    {
        using NativeArray<float> from = In(heights), to = Out<float>(heights.Length);
        Once(new SeaDistanceJob { heights = from, result = to, w = w, h = h, sea = sea }, burst);
        return to.ToArray();
    }

    // km from the sea of a point in units of the world; 0 in it.
    double SeaKm(long x, long y) => System.Math.Max(0.0, SeaFar(x, y) * KmPerView / RiverPerView);

    // The same in cells of the planet grid, between the four around; under 0 in the sea.
    double SeaFar(long x, long y)
    {
        double gx = x / (double)UnitsPerView * RiverPerView - 0.5, gy = System.Math.Min(System.Math.Max(y / (double)UnitsPerView * RiverPerView - 0.5, 0.0), RiverH - 1.0);
        long x0 = (long)System.Math.Floor(gx);
        int y0 = System.Math.Min((int)gy, RiverH - 2), a = (int)((x0 % RiverW + RiverW) % RiverW), b = (a + 1) % RiverW;
        double u = gx - x0, v = gy - y0;
        double low = seaFar[y0 * RiverW + a] * (1.0 - u) + seaFar[y0 * RiverW + b] * u, high = seaFar[(y0 + 1) * RiverW + a] * (1.0 - u) + seaFar[(y0 + 1) * RiverW + b] * u;
        return low * (1.0 - v) + high * v;
    }

    // For the window: called when its arrays are made.
    void MakeAir()
    {
        walkSeaKm = walkSwing = 0.0;
        walkAir = walkSeason; // NoiseLab.Season
        if (airSwing <= 0f || !RiversAvailable || bigMoist == null || bigHeights == null) return;
        EnsureSeaDistance();
        double moist = 0.0, high = 0.0;
        for (int k = 0; k < bigMoist.Length; k++) { moist += bigMoist[k]; high += HeightAt(k); }
        walkSeaKm = SeaKm(closeX + walkAcross / 2 * WalkCell, closeY + walkAcross / 2 * WalkCell);
        walkSwing = airSwing * AirRule.Swing(walkSeaKm, moist / bigMoist.Length, high / bigMoist.Length);
        walkAir += AirRule.Over(walkSwing, walkHour, DayHoursHere);
    }

    string AirSummary()
    {
        if (walkSwing <= 0.0 || bigTemp == null) return "air: the same at every hour";
        double sum = 0.0;
        foreach (float t in bigTemp) sum += t;
        double mean = Celsius(sum / bigTemp.Length) + walkSeason;
        return $"air: {walkSeaKm:0} km from the sea, {walkSwing:0.0} °C between the coldest and the warmest: {mean - 0.5 * walkSwing:0.0} at sunrise, {mean + 0.5 * walkSwing:0.0} near 14:00, {mean + walkAir:0.0} at {HourText(walkHour)}; the distances of the planet in {seaFarMs:0} ms";
    }

    // Part of the heat check: the curve of the day, the distance to the sea against every point of the coast, and Burst.
    string AirCheck()
    {
        double least = double.MaxValue, most = double.MinValue, leastAt = 0.0, mostAt = 0.0, jump = 0.0, before = AirRule.Shape(0.0);
        for (int m = 1; m <= 24 * 60; m++)
        {
            double s = AirRule.Shape(m / 60.0);
            if (s < least) { least = s; leastAt = m / 60.0; }
            if (s > most) { most = s; mostAt = m / 60.0; }
            jump = System.Math.Max(jump, System.Math.Abs(s - before));
            before = s;
        }
        EnsureSeaDistance();
        float[] a = SeaDistance(riverHeight, RiverW, RiverH, threshold, false), b = SeaDistance(riverHeight, RiverW, RiverH, threshold, true);
        int differ = 0;
        for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) differ++;
        // The points of the coast, one by one, against 200 cells.
        var coast = new System.Collections.Generic.List<Vector2>();
        for (int y = 0; y < RiverH; y++)
            for (int x = 0; x < RiverW; x++)
            {
                double here = (double)riverHeight[y * RiverW + x] - threshold, east = (double)riverHeight[y * RiverW + (x + 1) % RiverW] - threshold;
                if (here >= 0.0 != east >= 0.0) coast.Add(new Vector2((float)(x + here / (here - east)), y));
                if (y + 1 == RiverH) continue;
                double north = (double)riverHeight[(y + 1) * RiverW + x] - threshold;
                if (here >= 0.0 != north >= 0.0) coast.Add(new Vector2(x, (float)(y + here / (here - north))));
            }
        double off = 0.0;
        for (int s = 0; coast.Count > 0 && s < 200; s++)
        {
            int i = (int)((s * 2654435761L + 12345L) % a.Length);
            double best = double.MaxValue;
            foreach (Vector2 c in coast)
            {
                double dx = System.Math.Abs(c.x - i % RiverW), dy = c.y - i / RiverW;
                dx = System.Math.Min(dx, RiverW - dx);
                best = System.Math.Min(best, dx * dx + dy * dy);
            }
            off = System.Math.Max(off, System.Math.Abs(System.Math.Sqrt(best) - System.Math.Abs(a[i])));
        }
        return $"\nair: the coldest at {HourText((float)leastAt)} ({least:0.000}) and the warmest at {HourText((float)mostAt)} ({most:0.000}), {jump:0.0000} at most from one minute to the next; distance to the sea: plain C# against Burst {differ} of {a.Length} cells differ, {off * KmPerView / RiverPerView:0.0} km off at most in 200 cells against each point of the coast; " +
               $"swing by the rule: Antofagasta {AirRule.Swing(1, 0, 110):0.0}, Calama {AirRule.Swing(150, 0, 2300):0.0}, Santiago {AirRule.Swing(85, 0.4, 500):0.0}, Valdivia {AirRule.Swing(25, 0.9, 20):0.0}, Punta Arenas {AirRule.Swing(1, 0.5, 40):0.0} °C";
    }
}
