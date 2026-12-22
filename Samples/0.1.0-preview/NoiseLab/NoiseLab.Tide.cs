using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// PL-14: the moon and the tides. Research: Documentation~/research/2026-12-22-day-night-and-tides.md, step 3.
//
// - The hour and the day of the moon say how high the sea is: two waves, the moon's (twice as tall) and the sun's. With the new and
//   the full moon they add up (spring tides), with the quarters they do not (neaps). Nothing is simulated.
// - The coast of the map is the highest spring tide, and the sea only goes down from it: the coasts here are so flat that three metres
//   more would drown a kilometre of forest. So the land, its biomes and the tiles kept never change.
// - What the sea leaves is sand, or mud where the coast is sheltered, with pools; it is walked as any ground.
// - Made on the picture, after its cells: the tiles, and the door of mundo-islas, give the sea at its highest. Whoever asks through
//   the door has TideRule to do the same.
public static class TideRule
{
    public const double MoonDays = 29.53;   // from one new moon to the next
    public const double Ocean = 1.0, Coast = 2.0, Enclosed = 6.0; // metres of range in spring tides: amid the ocean, on an open coast, in an inner sea (Reloncaví: up to 6)
    public const double OpenShare = 0.50, EnclosedShare = 0.70;   // of the 120 km around that is land: from an open coast to an inner sea (ours)

    // The moon's age in days at an hour of the day chosen: its day begins at noon.
    public static double Age(double day, double hour) => day + (hour - 12.0) / 24.0;

    // Metres under the highest spring tide. The moon passes over some 49 minutes later each day.
    public static double Down(double range, double age, double hour)
    {
        double sun = 2.0 * math.PI_DBL * (hour - 12.0) / 12.0, moon = sun - 4.0 * math.PI_DBL * age / MoonDays;
        return range / 3.0 * (1.0 - HourRule.Cosine(moon)) + range / 6.0 * (1.0 - HourRule.Cosine(sun));
    }

    // Metres between the spring high and the spring low, by the share of land around.
    public static double Range(double landShare) =>
        Ocean + (Coast - Ocean) * CoverRule.Ramp(landShare, 0.0, 0.5) + (Enclosed - Coast) * CoverRule.Ramp(landShare, OpenShare, EnclosedShare);

    // A cell of a tile is sea when its water is what is missing up to the sea level: rivers and lakes have a bed of their own.
    public static bool IsSea(byte type, float depth, float height, float sea, double heightMetres) =>
        type <= CellJob.Shallow && height < sea && depth == (float)(((double)sea - height) * heightMetres);

    // How much of its face the moon shows lit, 0 to 1.
    public static double Lit(double age) => 0.5 - 0.5 * HourRule.Cosine(2.0 * math.PI_DBL * age / MoonDays);

    // The hour as the moon would have it: 12 = at its highest.
    public static double MoonHour(double age, double hour) => hour - 24.0 * age / MoonDays;
}

[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct TideJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<byte> types;
    [NativeDisableParallelForRestriction] public NativeArray<float> depths;
    [NativeDisableParallelForRestriction] public NativeArray<Color32> colours;
    [ReadOnly] public NativeArray<float> heights;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> state;
    public int n, pixel;                // pixel: units in one
    public double originX, originY;     // of the first cell's corner, in units
    public double down, muddy, tall, metres; // metres the sea has gone down; share of mud, 0 to 1; metres in a unit of height; in a unit
    public float sea;
    public uint seed;

    public const byte NotSea = 0, Sea = 1, Bare = 2, Pool = 3;

    // All ours, by eye: the floor of the sea is smooth in the planet, and with nothing on it the edge of the water is a ruled line.
    const double Uneven = 0.30, UnevenFull = 0.5; // metres the floor goes up and down; metres of tide at which it counts in full
    const double PoolFrom = 0.24, PoolDeep = 1.2, PoolWidest = 2.5; // of the noise; metres per unit over it; metres of the largest pixel with pools

    public void Execute(int y)
    {
        double py = originY + pixel * (y + 0.5), fade = math.min(1.0, down / UnevenFull);
        for (int x = 0; x < n; x++)
        {
            int i = y * n + x;
            if (!TideRule.IsSea(types[i], depths[i], heights[i], sea, tall)) { state[i] = NotSea; continue; }
            double px = originX + pixel * (x + 0.5), was = depths[i];
            double level = was - down + fade * Uneven * (GroundDetailJob.Wave(px, py, 7, seed) + 0.6 * GroundDetailJob.Wave(px, py, 5, seed + 1u));
            if (level <= 0.0)
            {
                double pit = pixel * metres <= PoolWidest ? 0.6 * GroundDetailJob.Wave(px, py, 5, seed + 2u) + 0.4 * GroundDetailJob.Wave(px, py, 4, seed + 3u) - PoolFrom : 0.0;
                if (pit <= 0.0)
                {
                    bool mud = 0.5 + 0.5 * (0.7 * GroundDetailJob.Wave(px, py, 9, seed + 4u) + 0.3 * GroundDetailJob.Wave(px, py, 7, seed + 5u)) < 0.25 + 0.5 * muddy && muddy > 0.0;
                    double wet = math.clamp(1.0 + level, 0.0, 1.0), tone = (1.0 - 0.32 * wet) * (1.0 + 0.07 * GroundDetailJob.Wave(px, py, 6, seed + 6u)); // darker where the water has just left
                    types[i] = mud ? CellJob.Mud : CellJob.Sand;
                    depths[i] = 0f;
                    colours[i] = mud ? Toned(0x86, 0x70, 0x56, tone) : Toned(0xD6, 0xC4, 0x90, tone);
                    state[i] = Bare;
                    continue;
                }
                level = math.min(0.5, PoolDeep * pit);
                state[i] = Pool;
            }
            else state[i] = Sea;
            types[i] = level > 2.0 ? CellJob.Deep : CellJob.Shallow;
            depths[i] = (float)level;
            double dark = math.sqrt(math.clamp(level / 20.0, 0.0, 1.0)); // as CellJob paints water
            colours[i] = Toned(0x6C + (0x1E - 0x6C) * dark, 0xAE + (0x46 - 0xAE) * dark, 0xD2 + (0x7C - 0xD2) * dark, 1.0);
        }
    }

    static Color32 Toned(double r, double g, double b, double by) =>
        new Color32((byte)math.min(255.0, r * by + 0.5), (byte)math.min(255.0, g * by + 0.5), (byte)math.min(255.0, b * by + 0.5), 255);
}

public partial class NoiseLab
{
    float tides = 1f;               // 0 = none; 1 = as found; 2 = twice
    float moonDay = 0f;             // 0 = new moon, 14.8 = full
    byte[] tideState;               // of the picture's cells, as TideJob; null = no sea, or the sea at its highest
    double tideRange, tideDown, tideShare;
    float tideMs;
    int tideSea, tideBare, tidePools;

    double MoonAge => TideRule.Age(moonDay, walkHour);

    void MoonSliders()
    {
        moonDay = Slider("Moon", moonDay, 0f, 29.5f, "0.0", "The day of the moon: 0 = new, 7.4 = first quarter, 14.8 = full, 22.1 = last quarter. It moves the tides (the largest with the new and the full moon) and, walking, lights the night.", 0.5f);
        tides = R2(Slider("Tides", tides, 0f, 2f, "0.00", "How far the sea goes down from the coast of the map, which is its highest: 1 m amid the ocean, 2 on an open coast, up to 6 in an inner sea, as Reloncaví. With Hour and Moon. Highest with the new and the full moon at 12 and at 0, lowest at 6 and at 18. Walking, and in Colour: Ground closer than 20 km. 0 = off. 1 = as found. 2 = twice."));
    }

    // Of the land within three cells of the planet grid (some 120 km), between the four cells around a point in units.
    double LandShare(long x, long y)
    {
        double gx = x / (double)UnitsPerView * RiverPerView - 0.5, gy = y / (double)UnitsPerView * RiverPerView - 0.5;
        long x0 = (long)System.Math.Floor(gx), y0 = (long)System.Math.Floor(gy);
        double u = gx - x0, v = gy - y0;
        return (LandAround(x0, y0) * (1.0 - u) + LandAround(x0 + 1, y0) * u) * (1.0 - v) + (LandAround(x0, y0 + 1) * (1.0 - u) + LandAround(x0 + 1, y0 + 1) * u) * v;
    }

    double LandAround(long cx, long cy)
    {
        int land = 0, all = 0;
        for (int dy = -3; dy <= 3; dy++)
            for (int dx = -3; dx <= 3; dx++)
            {
                if (dx * dx + dy * dy > 10 || cy + dy < 0 || cy + dy >= RiverH) continue;
                all++;
                if (riverHeight[(cy + dy) * RiverW + ((cx + dx) % RiverW + RiverW) % RiverW] >= threshold) land++;
            }
        return all == 0 ? 0.0 : (double)land / all;
    }

    // On the arrays of a picture whose first cell's corner is x0, y0, in units: walking or not. They are changed in place.
    void MakeTide(byte[] types, float[] depths, float[] heights, Color32[] colours, int n, long x0, long y0, int pixel)
    {
        tideState = null;
        tideRange = tideDown = 0.0;
        tideSea = tideBare = tidePools = 0;
        if (tides <= 0f || makingTile || !RiversAvailable || types == null || depths == null || heights == null) return;
        bool any = false;
        for (int k = 0; k < types.Length && !any; k++) any = TideRule.IsSea(types[k], depths[k], heights[k], threshold, MetresPerHeight);
        if (!any) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        EnsureRivers();
        tideShare = LandShare(x0 + (long)n * pixel / 2, y0 + (long)(types.Length / n) * pixel / 2);
        tideRange = tides * TideRule.Range(tideShare);
        tideDown = TideRule.Down(tideRange, MoonAge, walkHour);
        if (tideDown < 0.005) { tideDown = 0.0; return; } // the highest: the map as it is
        tideState = LowerSea(types, depths, heights, colours, n, x0, y0, pixel, tideDown, CoverRule.Ramp(tideShare, TideRule.OpenShare, TideRule.EnclosedShare), useBurst);
        foreach (byte s in tideState)
            if (s == TideJob.Sea) tideSea++;
            else if (s == TideJob.Bare) tideBare++;
            else if (s == TideJob.Pool) tidePools++;
        tideMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    byte[] LowerSea(byte[] types, float[] depths, float[] heights, Color32[] colours, int n, long x0, long y0, int pixel, double down, double muddy, bool burst)
    {
        using NativeArray<byte> nTypes = In(types), nState = Out<byte>(types.Length);
        using NativeArray<float> nDepths = In(depths), nHeights = In(heights);
        using NativeArray<Color32> nColours = In(colours);
        Rows(new TideJob
        {
            types = nTypes, depths = nDepths, heights = nHeights, colours = nColours, state = nState, n = n, pixel = pixel, originX = x0, originY = y0,
            down = down, muddy = muddy, tall = MetresPerHeight, metres = KmPerView * 1000.0 / UnitsPerView, sea = threshold, seed = (uint)seed + 31u * 7919u
        }, types.Length / n, burst);
        nTypes.CopyTo(types);
        nDepths.CopyTo(depths);
        nColours.CopyTo(colours);
        return nState.ToArray();
    }

    // At the foot of the window, where there is sea or what it has left.
    string TideLine()
    {
        if (!heightText || tideRange <= 0.0) return null;
        double soon = TideRule.Down(tideRange, TideRule.Age(moonDay, walkHour + 0.05), walkHour + 0.05) - TideRule.Down(tideRange, TideRule.Age(moonDay, walkHour - 0.05), walkHour - 0.05);
        return $"tide {-tideDown:0.0} of {-tideRange:0.0} m, {(System.Math.Abs(soon) < 0.02 * tideRange * 0.1 ? "turning" : soon > 0.0 ? "going out" : "coming in")} · {MoonName(MoonAge)}";
    }

    static string MoonName(double age)
    {
        double part = age / TideRule.MoonDays;
        int eighth = (int)System.Math.Floor((part - System.Math.Floor(part)) * 8.0 + 0.5) % 8;
        return new[] { "new moon", "waxing crescent", "first quarter", "waxing moon", "full moon", "waning moon", "last quarter", "waning crescent" }[eighth];
    }

    string TideSummary()
    {
        double age = MoonAge;
        string moon = $"moon: {MoonName(age)}, {100.0 * TideRule.Lit(age):0}% lit";
        return tideRange <= 0.0 ? moon + "; tides: " + (tides <= 0f ? "off" : "no sea here")
             : $"{moon}; tides: {100.0 * tideShare:0}% of land around gives {tideRange:0.0} m in spring tides; now {tideDown:0.00} m under the highest: {tideBare} cells left by the sea, {tidePools} of pools, {tideSea} of sea; {tideMs:0.0} ms";
    }

    // For the checks that compare a picture with the tiles: the sea at its highest, and no season.
    string AtHighTide(System.Func<string> check)
    {
        float keep = tides, keepSeasons = seasons;
        tides = seasons = 0f;
        try { return check(); }
        finally { tides = keep; seasons = keepSeasons; }
    }

    // Burst check, tides: a made-up beach that falls 1 in 20 to the west, in plain C# and with Burst, and moved; how much of it is
    // left at each metre; and the two waves over a month.
    string TideCheck()
    {
        if (!RiversAvailable) return "";
        const int n = 256, by = 40;
        long x0 = ViewX / WalkCell * WalkCell, y0 = ViewY / WalkCell * WalkCell;
        (byte[], float[], float[], Color32[]) Beach(int moved)
        {
            var types = new byte[n * n];
            float[] depths = new float[n * n], heights = new float[n * n];
            var colours = new Color32[n * n];
            for (int k = 0; k < types.Length; k++)
            {
                heights[k] = (float)(threshold + (k % n + moved - 200) * WalkMetres / 20.0 / MetresPerHeight);
                bool sea = heights[k] < threshold;
                depths[k] = sea ? (float)(((double)threshold - heights[k]) * MetresPerHeight) : 0f;
                types[k] = sea ? depths[k] > 2f ? CellJob.Deep : CellJob.Shallow : CellJob.Grass;
            }
            return (types, depths, heights, colours);
        }
        byte[] Low(int moved, double down, bool burst, out byte[] types, out float[] depths, out Color32[] colours)
        {
            float[] heights;
            (types, depths, heights, colours) = Beach(moved);
            return LowerSea(types, depths, heights, colours, n, x0 + moved * WalkCell, y0, WalkCell, down, 0.5, burst);
        }
        Low(0, 4.0, false, out byte[] at, out float[] ad, out Color32[] ac);
        byte[] state = Low(0, 4.0, true, out byte[] bt, out float[] bd, out Color32[] bc);
        Low(by, 4.0, true, out byte[] ct, out float[] cd, out _);
        int differ = 0, changed = 0, land = 0, pools = 0;
        for (int k = 0; k < at.Length; k++)
        {
            if (at[k] != bt[k] || ad[k] != bd[k] || ac[k].r != bc[k].r || ac[k].g != bc[k].g || ac[k].b != bc[k].b) differ++;
            if (k % n >= by && (bt[k] != ct[k - by] || System.Math.Abs(bd[k] - cd[k - by]) > 1e-3f)) changed++; // the made-up heights are not the same floats
            if (state[k] == TideJob.NotSea && bt[k] != CellJob.Grass) land++;
            if (state[k] == TideJob.Pool) pools++;
        }
        var left = new System.Collections.Generic.List<string>();
        for (int d = 1; d <= 6; d++)
        {
            int bare = 0;
            foreach (byte s in Low(0, d, true, out _, out _, out _)) if (s >= TideJob.Bare) bare++;
            left.Add($"{bare * WalkMetres / n:0}");
        }
        // A month, every 6 minutes: the most and the least; the range of each day; and the time between two high waters.
        double most = 0.0, least = 9.0, neap = 9.0, spring = 0.0, first = -1.0, last = 0.0, a = 9.0, b = 9.0;
        int highs = 0;
        for (int day = 0; day < 30; day++)
        {
            double low = 0.0, high = 9.0;
            for (int s = 0; s < 240; s++)
            {
                double hour = s * 0.1, down = TideRule.Down(6.0, TideRule.Age(day, hour), hour);
                low = System.Math.Max(low, down);
                high = System.Math.Min(high, down);
                if (b < a && b < down) { highs++; last = day * 24.0 + hour; if (first < 0.0) first = last; }
                a = b;
                b = down;
            }
            most = System.Math.Max(most, low);
            least = System.Math.Min(least, high);
            neap = System.Math.Min(neap, low - high);
            spring = System.Math.Max(spring, low - high);
        }
        return $"\ntides: a made-up beach of 1 in 20, the sea 4 m down: plain C# against Burst {differ} of {at.Length} cells differ; moved by {by} cells {changed} change; {land} cells of land touched; {pools} of pools; metres left dry at 1 to 6 m: {string.Join(", ", left)} (20 a metre); " +
               $"a month of 6 m: from {least:0.00} to {most:0.00} m under the highest, days from {neap:0.0} to {spring:0.0} m, {(last - first) / System.Math.Max(1, highs - 1):0.00} h from one high water to the next";
    }
}
