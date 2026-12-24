using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// PL-14: the hour. Research: Documentation~/research/2026-12-22-day-night-and-tides.md, step 1 of its proposal.
//
// - One number, the hour of the place (0 to 24, the sun at its highest at 12), goes into closed formulas: where the sun is, and how
//   much light there is. Nothing is simulated or kept, so any hour can be asked for, forwards or back.
// - The declination is of the day of the year (NoiseLab.Season); with Seasons at 0 it is always an equinox: up at 6, down at 18.
// - What reads it: Heat (the sun on each slope) and the light over the window. The air: NoiseLab.Air.
// - Nights are lighter than real ones: under a clear moonless sky there is a ten-millionth of the light of day.
public static class HourRule
{
    public const double Twilight = 0.2079;  // sine of 12°: with the sun this far down, it is night (the end of nautical twilight)
    public const double FullDay = 0.1736;   // sine of 10°: with the sun this high, all the light
    public const double FireLights = 12.0, LavaLights = 9.0; // metres

    static readonly double3 Night = new double3(0.13, 0.17, 0.33), FullMoon = new double3(0.70, 0.80, 1.0), Under = new double3(0.52, 0.34, 0.52), Dusk = new double3(1.0, 0.54, 0.34), Gold = new double3(1.0, 0.83, 0.58), Glow = new double3(1.0, 0.80, 0.52);

    // Sums and products only: the same bits on every machine.
    public static double Sine(double x)
    {
        const double turn = 2.0 * math.PI_DBL;
        x -= turn * math.floor(x / turn + 0.5);                        // −π to π
        if (x > 0.5 * math.PI_DBL) x = math.PI_DBL - x;
        else if (x < -0.5 * math.PI_DBL) x = -math.PI_DBL - x;
        double z = x * x;
        return x * (1.0 - z / 6.0 * (1.0 - z / 20.0 * (1.0 - z / 42.0 * (1.0 - z / 72.0 * (1.0 - z / 110.0 * (1.0 - z / 156.0 * (1.0 - z / 210.0)))))));
    }

    public static double Cosine(double x) => Sine(x + 0.5 * math.PI_DBL);

    // Where the sun is: a unit vector to the east, to the north and up (negative = under the horizon). Radians; south is negative.
    public static double3 Sun(double latitude, double hour, double declination = 0.0)
    {
        double turned = (hour - 12.0) * math.PI_DBL / 12.0, sl = Sine(latitude), cl = Cosine(latitude), sd = Sine(declination), cd = Cosine(declination), ct = Cosine(turned);
        return new double3(-cd * Sine(turned), cl * sd - sl * cd * ct, sl * sd + cl * cd * ct);
    }

    static double Smooth(double t)
    {
        t = math.clamp(t, 0.0, 1.0);
        return t * t * (3.0 - 2.0 * t);
    }

    // What the colours are multiplied by, for this height of the sun (its sine): white by day, gold at 5°, red at the horizon, purple at 6° under
    // it, and at night almost black or, with a moon (0 to 1: how much of it is lit and up), nearly day in blue. As seen in the Atacama.
    public static double3 Light(double sunUp, double moon = 0.0)
    {
        if (sunUp >= FullDay) return new double3(1.0);
        if (sunUp >= 0.0) return sunUp < 0.5 * FullDay ? math.lerp(Dusk, Gold, 2.0 * sunUp / FullDay) : math.lerp(Gold, new double3(1.0), Smooth(2.0 * sunUp / FullDay - 1.0));
        double3 night = math.lerp(Night, FullMoon, moon), under = math.lerp(Under, math.max(Under, FullMoon * 0.8), moon);
        return sunUp > -0.5 * Twilight ? math.lerp(Dusk, under, -2.0 * sunUp / Twilight) : math.lerp(under, night, Smooth(-2.0 * sunUp / Twilight - 1.0));
    }

    // How much a fire or lava lights at this square of the distance in metres, 0 to 1.
    public static double Lit(bool lava, double metres2)
    {
        double reach = lava ? LavaLights : FireLights, left = 1.0 - metres2 / (reach * reach);
        return left <= 0.0 ? 0.0 : left * left;
    }

    // The light of the sky with that of a fire: it fills what is missing, so that by day it does nothing.
    public static double3 With(double3 sky, double lit) => sky + math.max(0.0, Glow - sky) * lit;
}

// The light over the painted window: what is seen, no more.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct LightJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<Color32> pixels;
    [ReadOnly] public NativeArray<float> lit; // per cell, by fires
    public int across, block, walker;         // the cell of the walker stays as it is, to be found
    public double3 sky;

    public void Execute(int y)
    {
        int wide = across * block, row = y / block * across;
        for (int i = 0; i < across; i++)
        {
            if (row + i == walker) continue;
            double3 by = HourRule.With(sky, lit[row + i]);
            for (int p = y * wide + i * block, end = p + block; p < end; p++)
            {
                Color32 c = pixels[p];
                pixels[p] = new Color32((byte)(c.r * by.x + 0.5), (byte)(c.g * by.y + 0.5), (byte)(c.b * by.z + 0.5), c.a);
            }
        }
    }
}

public partial class NoiseLab
{
    float walkHour = 12f;
    float[] fireLit;   // of each cell of the window, by fires and lava, 0 to 1; made with the heat
    float lightMs;

    void HourSlider()
    {
        walkHour = Slider("Hour", walkHour, 0f, 24f, "0.0", "The hour of the day: 12 = the sun at its highest; it rises near 6 and sets near 18, by the Date. It moves the sun of Heat, the tides, and darkens the window; fires and lava give light. With Heat on, the window stays lit, to read it. How much the air cools at night: Swing.", 0.5f);
    }

    static string HourText(float hour)
    {
        int minutes = Mathf.RoundToInt(hour * 60f) % (24 * 60);
        return $"{minutes / 60:00}:{minutes % 60:00}";
    }

    // Where the sun is over this row of cells of the world.
    double3 SunOver(long cellY) => SunOver(cellY, walkHour);
    double3 SunOver(long cellY, double hour)
    {
        double lat = System.Math.Min(System.Math.Max((cellY + 0.5) * WalkCell / UnitsPerView / LatitudeSpan - 1.0, -1.0), 1.0) * System.Math.PI / 2.0;
        return HourRule.Sun(lat, hour, SunTilt);
    }

    double3 SunHere => SunOver(closeY / WalkCell + walkAcross / 2);

    // Hours of the world until the sun comes up; 24 = it does not within a day.
    double HoursToSunrise()
    {
        long row = closeY / WalkCell + walkAcross / 2;
        bool up = SunOver(row).z >= 0.0;
        for (int t = 1; t < 240; t++)
        {
            bool now = SunOver(row, walkHour + 0.1 * t).z >= 0.0;
            if (now && !up) return 0.1 * t;
            up = now;
        }
        return 24.0;
    }

    // How much the moon lights this window, 0 to 1: its lit part, once it is 10° up.
    double MoonLight
    {
        get
        {
            double lat = System.Math.Min(System.Math.Max((closeY / WalkCell + walkAcross / 2 + 0.5) * WalkCell / UnitsPerView / LatitudeSpan - 1.0, -1.0), 1.0) * System.Math.PI / 2.0;
            return TideRule.Lit(MoonAge) * CoverRule.Ramp(HourRule.Sun(lat, TideRule.MoonHour(MoonAge, walkHour)).z, 0.0, HourRule.FullDay);
        }
    }

    // Less than all the light of day, and no Heat being read.
    bool LightWanted(double3 sun) => !heatShown && sun.z < HourRule.FullDay;

    static void LightWindow(Color32[] pixels, float[] lit, double3 sky, int across, int walker, bool burst)
    {
        int wide = (int)System.Math.Round(System.Math.Sqrt(pixels.Length));
        using NativeArray<Color32> p = In(pixels);
        using NativeArray<float> l = In(lit);
        Rows(new LightJob { pixels = p, lit = l, across = across, block = wide / across, walker = walker, sky = sky }, wide, burst);
        p.CopyTo(pixels);
    }

    string HourSummary()
    {
        double3 s = SunHere, light = HourRule.Light(s.z, MoonLight);
        double high = System.Math.Asin(System.Math.Min(1.0, System.Math.Max(-1.0, s.z))) * Mathf.Rad2Deg;
        int to = (Mathf.RoundToInt(Mathf.Atan2((float)s.y, (float)s.x) * Mathf.Rad2Deg / 45f) + 8) % 8;
        return $"hour {HourText(walkHour)}: the sun {System.Math.Abs(high):0}° {(high < 0.0 ? "under" : "over")} the horizon, to the {CompassNames[to]}; light of the sky {light.x:0.00} {light.y:0.00} {light.z:0.00}; {(LightWanted(s) ? $"{lightMs:0.0} ms" : "not drawn")}";
    }

    // Part of the heat check: the light over a made-up window, plain C# against Burst; and the sun at hours one knows.
    string HourCheck(float[] lit, int across)
    {
        var a = new Color32[WalkPixels * WalkPixels];
        for (int k = 0; k < a.Length; k++) a[k] = new Color32((byte)(k * 7), (byte)(k / 5), (byte)(k * 3 / 11), 255);
        var b = (Color32[])a.Clone();
        double3 sky = HourRule.Light(-1.0);
        LightWindow(a, lit, sky, across, across, false);
        var ms = new float[9];
        for (int s = 0; s < ms.Length; s++)
        {
            var c = (Color32[])b.Clone();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            LightWindow(c, lit, sky, across, across, true);
            ms[s] = (float)watch.Elapsed.TotalMilliseconds;
            if (s == ms.Length - 1) b = c;
        }
        System.Array.Sort(ms);
        int differ = 0;
        for (int k = 0; k < a.Length; k++) if (a[k].r != b[k].r || a[k].g != b[k].g || a[k].b != b[k].b) differ++;
        double off = 0.0;
        for (int d = -90; d <= 90; d += 15)
            for (int h = 0; h <= 24; h++)
            {
                double lat = d * System.Math.PI / 180.0, turned = (h - 12) * System.Math.PI / 12.0;
                double3 s = HourRule.Sun(lat, h);
                off = System.Math.Max(off, System.Math.Max(System.Math.Abs(s.x + System.Math.Sin(turned)), System.Math.Max(System.Math.Abs(s.y + System.Math.Sin(lat) * System.Math.Cos(turned)), System.Math.Abs(s.z - System.Math.Cos(lat) * System.Math.Cos(turned)))));
            }
        return $"\nhour: the light of night over {a.Length} pixels: plain C# against Burst {differ} differ; {ms[4]:0.00} ms (median of 9, with its copies); the sun against the sines of the system: {off:0.0e+0} at most, over 13 latitudes and 25 hours";
    }
}
