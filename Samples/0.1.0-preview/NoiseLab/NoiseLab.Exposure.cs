using Unity.Mathematics;
using UnityEngine;

// PL-14: the water one is in, and the breeze. Research: Documentation~/research/2026-12-22-day-night-and-tides.md, step 4, and
// 2026-12-22-heat-map.md, «el aire, el sitio y el cuerpo». This is the middle of those three: what a place does to whoever stands
// in it, the same for everyone. What each body makes of it (clothes, fur, being wet, getting tired) is of the game.
//
// - The sea has the temperature the planet's currents give it: a cold current makes a beach one runs out of, a warm one a bath. It
//   does not change with the hour. Rivers and lakes have none in the planet: they take the mean of the air (ours).
// - Water takes heat away much faster than air, so 14 °C of water feel like far fewer of air. One is in it as deep as it reaches.
// - The breeze blows from the colder side to the warmer: from the sea by day, from the land by night, less the farther inland.
//   With a cold sea it is strong by day and hardly there at night. No other wind counts here yet.
public static class PlaceRule
{
    public const double WaterNeutral = 33.0, WaterTakes = 1.5; // °C of water that feels as air does; degrees felt per degree under it (ours)
    public const double SeaBreeze = 7.0, LandBreeze = 2.5;     // m/s at most, on the coast, by day and by night (ours)
    public const double BreezeFull = 6.0, BreezeReach = 40.0;  // °C between land and sea that give it in full; km in which it falls to a third
    public const double WindCools = 0.7;                       // °C a metre a second (Steadman's apparent temperature)
    public const double CrownStops = 0.5, RockStops = 0.8;     // of the wind, under a crown and under a rock shelter (ours)

    public static double WaterFeels(double celsius) => WaterNeutral - WaterTakes * (WaterNeutral - celsius);

    // How much of the body is in it, 0 to 1.
    public static double Under(double depth) => math.clamp(depth / StepRule.WadeTop, 0.0, 1.0);

    // m/s: over 0 from the sea, under 0 from the land.
    public static double Breeze(double landAir, double seaWater, double seaKm)
    {
        double drive = math.clamp((landAir - seaWater) / BreezeFull, -1.0, 1.0);
        return (drive > 0.0 ? SeaBreeze : LandBreeze) * drive / StepRule.Exp(math.clamp(seaKm / BreezeReach, 0.0, 4.0));
    }
}

public partial class NoiseLab
{
    float water = 1f, breeze = 1f;  // how much each counts: 0 = none
    float[] seaAnomaly;             // of the planet grid with its margins: RiverSeaAnomaly
    string seaAnomalyKey;
    double walkSea, walkFresh;      // °C of the water of the window: of the sea, and of rivers and lakes
    double walkBreeze, breezeX, breezeY; // m/s; and the way it goes, east and north

    void ExposureSliders()
    {
        water = R2(Slider("Water", water, 0f, 1f, "0.00", "How much the water one is in counts for what one feels: the sea as cold or as warm as its currents, rivers and lakes as the mean of the air. 0 = as if dry."));
        breeze = R2(Slider("Breeze", breeze, 0f, 2f, "0.00", "The wind between the land and the sea: from the sea by day, from the land by night, the stronger the more they differ, less inland. It cools; a crown stops half, a rock shelter most. The arrow in the corner shows it. 0 = none. 1 = as found. 2 = twice."));
    }

    // °C of the surface of the sea at a point in units, as the currents leave it.
    double SeaCelsius(long x, long y)
    {
        double baseTemp = SeaBaseTemp((float)(y / (double)UnitsPerView - LatitudeSpan));
        if (!ocean) return baseTemp;
        EnsureRivers();
        string key = $"{riverHeightKey}|{riverClimateKey}|{F(threshold)}";
        if (seaAnomaly == null || seaAnomalyKey != key) { seaAnomaly = RiverSeaAnomaly(); seaAnomalyKey = key; }
        const int w = RiverW + 2 * RiverMargin;
        double gx = x / (double)UnitsPerView * RiverPerView - 0.5, gy = System.Math.Min(System.Math.Max(y / (double)UnitsPerView * RiverPerView - 0.5, 0.0), RiverH - 1.0);
        long x0 = (long)System.Math.Floor(gx);
        int y0 = System.Math.Min((int)gy, RiverH - 2), a = (int)((x0 % RiverW + RiverW) % RiverW) + RiverMargin;
        double u = gx - x0, v = gy - y0;
        double low = seaAnomaly[y0 * w + a] * (1.0 - u) + seaAnomaly[y0 * w + a + 1] * u, high = seaAnomaly[(y0 + 1) * w + a] * (1.0 - u) + seaAnomaly[(y0 + 1) * w + a + 1] * u;
        return baseTemp + low * (1.0 - v) + high * v;
    }

    // Of the window, once its air is made.
    void MakeExposure()
    {
        walkSea = walkFresh = walkBreeze = breezeX = breezeY = 0.0;
        if (!RiversAvailable || bigTemp == null || bigMoist == null) return;
        long cx = closeX + walkAcross / 2 * WalkCell, cy = closeY + walkAcross / 2 * WalkCell;
        double mean = 0.0, moist = 0.0;
        for (int k = 0; k < bigTemp.Length; k++) { mean += bigTemp[k]; moist += bigMoist[k]; }
        mean = Celsius(mean / bigTemp.Length);
        mean += walkSeason; // NoiseLab.Season
        walkSea = System.Math.Max(-1.8, SeaCelsius(cx, cy) + seaSeason);
        walkFresh = System.Math.Max(1.0, mean);
        if (breeze <= 0f) return;
        EnsureSeaDistance();
        // The land 20 km from the sea, which is what draws the air in; the window itself may be the beach.
        double land = mean + airSwing * AirRule.Over(AirRule.Swing(20.0, moist / bigMoist.Length, 0.0), walkHour, DayHoursHere), km = SeaKm(cx, cy);
        const long cell = UnitsPerView / RiverPerView;
        double east = SeaFar(cx + cell / 2, cy) - SeaFar(cx - cell / 2, cy), north = SeaFar(cx, cy + cell / 2) - SeaFar(cx, cy - cell / 2), length = System.Math.Sqrt(east * east + north * north);
        if (length <= 0.0) return;
        walkBreeze = breeze * PlaceRule.Breeze(land, walkSea, km);
        double way = walkBreeze < 0.0 ? -1.0 : 1.0;
        breezeX = way * east / length;
        breezeY = way * north / length;
    }

    double OpenWind => PlaceRule.WindCools * System.Math.Abs(walkBreeze); // °C the breeze takes in the open

    // The wind and the water, on what the sun, the snow and the fires add.
    void AddExposure()
    {
        if (heatAdds == null || (walkBreeze == 0.0 && water <= 0f)) return;
        for (int k = 0; k < heatAdds.Length; k++)
        {
            double air = Celsius(bigTemp[k]) + walkAir;
            heatAdds[k] = (float)(Exposed(k, air + heatAdds[k], out _, out _) - air);
        }
    }

    // °C felt on a cell where it would feel `dry` without wind or water, and what each of them does to it.
    double Exposed(int k, double dry, out double byWind, out double byWater)
    {
        double wind = OpenWind * (RoofedAt(k) ? 1.0 - PlaceRule.RockStops : cellThings != null && GroundCell.Overhead(cellThings[k]) ? 1.0 - PlaceRule.CrownStops : 1.0), feels = dry - wind;
        byWind = -wind;
        byWater = 0.0;
        if (water > 0f && cellTypes[k] <= CellJob.Shallow && cellDepths[k] > 0f)
        {
            double under = water * PlaceRule.Under(cellDepths[k]);
            byWater = under * (PlaceRule.WaterFeels(WaterCelsius(k)) - feels);
            feels += byWater;
        }
        return feels;
    }

    double WaterCelsius(int k) =>
        (tideState != null ? tideState[k] != TideJob.NotSea : TideRule.IsSea(cellTypes[k], cellDepths[k], bigHeights[k], threshold, MetresPerHeight)) ? walkSea : walkFresh;

    static string BreezeFrom(double toX, double toY) => CompassNames[(Mathf.RoundToInt(Mathf.Atan2((float)-toY, (float)-toX) * Mathf.Rad2Deg / 45f) + 8) % 8];

    string BreezeLine() => !heightText || System.Math.Abs(walkBreeze) < 0.5 ? null
        : $"breeze {System.Math.Abs(walkBreeze):0.0} m/s from the {(walkBreeze > 0.0 ? "sea" : "land")} ({BreezeFrom(breezeX, breezeY)})";

    // An arrow in the upper right corner of the window, as long as the breeze is strong. It is a sign, not a thing of the ground.
    void DrawBreeze(Color32[] pixels, int wide)
    {
        if (System.Math.Abs(walkBreeze) < 0.5) return;
        double size = 0.6 * wide / 512.0, half = (9.0 + 2.6 * System.Math.Min(12.0, System.Math.Abs(walkBreeze))) * size, cx = wide - 60.0 * size, cy = wide - 60.0 * size;
        void Line(double ax, double ay, double bx, double by, double thick, Color32 c)
        {
            int x0 = (int)(System.Math.Min(ax, bx) - thick), x1 = (int)(System.Math.Max(ax, bx) + thick) + 1, y0 = (int)(System.Math.Min(ay, by) - thick), y1 = (int)(System.Math.Max(ay, by) + thick) + 1;
            double lx = bx - ax, ly = by - ay, long2 = lx * lx + ly * ly;
            for (int y = System.Math.Max(0, y0); y <= System.Math.Min(wide - 1, y1); y++)
                for (int x = System.Math.Max(0, x0); x <= System.Math.Min(wide - 1, x1); x++)
                {
                    double t = System.Math.Min(1.0, System.Math.Max(0.0, ((x - ax) * lx + (y - ay) * ly) / long2)), dx = x - ax - t * lx, dy = y - ay - t * ly;
                    if (dx * dx + dy * dy <= thick * thick) pixels[y * wide + x] = c;
                }
        }
        double tx = cx + half * breezeX, ty = cy + half * breezeY, head = 9.0 * size;
        foreach (var (thick, colour) in new[] { (4.0 * size, new Color32(0, 0, 0, 255)), (2.0 * size, new Color32(235, 250, 255, 255)) })
        {
            Line(cx - half * breezeX, cy - half * breezeY, tx, ty, thick, colour);
            Line(tx, ty, tx - head * (0.8 * breezeX - 0.6 * breezeY), ty - head * (0.8 * breezeY + 0.6 * breezeX), thick, colour);
            Line(tx, ty, tx - head * (0.8 * breezeX + 0.6 * breezeY), ty - head * (0.8 * breezeY - 0.6 * breezeX), thick, colour);
        }
    }

    string ExposureSummary() => bigTemp == null ? "water: not made"
        : $"water: the sea {walkSea:0.0} °C (its latitude's {SeaBaseTemp((float)(closeY / (double)UnitsPerView - LatitudeSpan)):0.0}), felt as {PlaceRule.WaterFeels(walkSea):0.0}; rivers and lakes {walkFresh:0.0}; " + (walkBreeze == 0.0 ? "no breeze" : BreezeLine() ?? "hardly any breeze");

    // Part of the heat check: numbers of the rules one can judge, and the coldest and the warmest sea beside land at 30° to 38°.
    string ExposureCheck()
    {
        if (!RiversAvailable) return "";
        EnsureSeaDistance();
        double cold = 99.0, warm = -99.0;
        string coldAt = "", warmAt = "";
        const long cell = UnitsPerView / RiverPerView;
        for (int y = 1; y < RiverH - 1; y++)
        {
            double lat = ((y + 0.5) / RiverPerView - LatitudeSpan) * 90.0 / LatitudeSpan;
            if (System.Math.Abs(lat) < 30.0 || System.Math.Abs(lat) > 38.0) continue;
            for (int x = 0; x < RiverW; x++)
            {
                float far = seaFar[y * RiverW + x];
                if (far >= 0f || far < -1f) continue;
                double t = SeaCelsius(x * cell + cell / 2, y * cell + cell / 2);
                string At() => $"lat {lat:0}°, x={((x + 0.5) / RiverPerView - (x >= RiverW / 2 ? PlanetPeriod : 0f) - 0.5).ToString("0.000", Inv)};y={((y + 0.5) / RiverPerView - LatitudeSpan - 0.5).ToString("0.000", Inv)}";
                if (t < cold) { cold = t; coldAt = At(); }
                if (t > warm) { warm = t; warmAt = At(); }
            }
        }
        return $"\nwater and breeze: water of 14 °C is felt as {PlaceRule.WaterFeels(14):0.0}, of 25 as {PlaceRule.WaterFeels(25):0.0}; land of 24 °C beside a sea of 14: {PlaceRule.Breeze(24, 14, 0):0.0} m/s on the coast, {PlaceRule.Breeze(24, 14, 40):0.0} at 40 km; land of 12: {PlaceRule.Breeze(12, 14, 0):0.0}; " +
               $"the sea beside land from 30° to 38°: the coldest {cold:0.0} °C ({coldAt}), the warmest {warm:0.0} °C ({warmAt})";
    }
}
