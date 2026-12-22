using Unity.Mathematics;
using UnityEngine;

// PL-14: the seasons. Research: Documentation~/research/2026-12-22-body-clock-and-seasons.md.
//
// - The climate of the map is the mean of the year. The day of the year moves it with one wave: the sun's declination, the air of the
//   land (warmest four weeks after the longest day) and the sea (eight weeks). South and north are opposite; at the equator, nothing.
// - Closed formulas of the day and the place: any day can be asked for, and nothing of the map, its tiles or its code changes.
// - What is seen, on the window only: snow where the day's mean is under 0 °C, dry gold grass in the summer of a mild climate, and in a cold
//   one the autumn of the lenga. Snow counts for the step and for Heat; the colours count for nothing.
public static class SeasonRule
{
    public const double Year = 365.0, Tilt = 0.4091;      // days; radians: 23.44°
    public const double LandLate = 28.0, SeaLate = 56.0;  // days from the longest day to the warmest one
    public const double AirShore = 6.5, AirInland = 12.0; // °C over the mean in the warmest month, by the sine of the latitude: by the sea, and more far inland
    public const double InlandReach = 400.0;              // km in which what the sea holds back falls to a third
    public const double SeaOpen = 2.5, SeaEnclosed = 7.0; // °C over the mean: an open coast (Valparaíso 2.4), an inner sea (Valencia 6.7)
    const double LongestSouth = 355.0;                    // 21 December

    // 1 on the longest day of the south, −1 on its shortest, so many days late.
    static double Wave(double day, double late) => HourRule.Cosine(2.0 * math.PI_DBL * (day - LongestSouth - late) / Year);

    public static double Declination(double day) => -Tilt * Wave(day, 0.0);

    // Hours of day: from sunrise to sunset. Radians.
    public static double DayHours(double latitude, double declination)
    {
        double c = HourRule.Cosine(latitude) * HourRule.Cosine(declination), t = c <= 1e-9 ? (latitude * declination > 0.0 ? -1.0 : 1.0) : -HourRule.Sine(latitude) * HourRule.Sine(declination) / c;
        if (t <= -1.0) return 24.0;
        if (t >= 1.0) return 0.0;
        double low = 0.0, high = math.PI_DBL; // the angle of this cosine, by halves: the same bits on every machine
        for (int s = 0; s < 40; s++) { double middle = 0.5 * (low + high); if (HourRule.Cosine(middle) > t) low = middle; else high = middle; }
        return 24.0 / math.PI_DBL * high;
    }

    // 1 = the middle of the summer of this half of the planet, −1 = of its winter; and whether it is getting warmer.
    public static double Warm(double latitude, double day) => latitude < 0.0 ? Wave(day, LandLate) : -Wave(day, LandLate);
    public static bool Rising(double latitude, double day) => Warm(latitude, day + 1.0) > Warm(latitude, day - 1.0);

    // °C over the mean of the year.
    public static double Air(double latitude, double seaKm, double day) =>
        -HourRule.Sine(latitude) * Wave(day, LandLate) * (AirShore + AirInland * (1.0 - 1.0 / StepRule.Exp(math.clamp(seaKm / InlandReach, 0.0, 4.0))));

    public static double Sea(double latitude, double enclosed, double day) =>
        -HourRule.Sine(2.0 * latitude) * Wave(day, SeaLate) * (SeaOpen + (SeaEnclosed - SeaOpen) * enclosed);

    // Of the seasons' snow on a cell: the mean of the day in °C, the moisture 0 to 1, and a noise of −1 to 1 that breaks its edge.
    public static bool Snows(double celsius, double moisture, double noise) => moisture > 0.15 && celsius + 1.5 * noise < 0.0;

    // How dry the grass is, 0 to 1: where the year is mild and neither a desert nor always wet.
    public static double Dry(double yearCelsius, double moisture, double warm) =>
        CoverRule.Ramp(warm, -0.1, 0.7) * CoverRule.Ramp(yearCelsius, 9.0, 13.0) * (1.0 - CoverRule.Ramp(moisture, 0.5, 0.75));

    // The leaves of a tree of the cold (lenga, ñirre), at its own pace of −1 to 1. Red, 0 to 1; and how many have fallen, 0 to 1.
    public static void Leaves(double yearCelsius, double warm, bool rising, double pace, out double red, out double fallen)
    {
        double cold = 1.0 - CoverRule.Ramp(yearCelsius, 9.0, 12.0), w = warm + 0.15 * pace;
        red = rising ? 0.0 : cold * (1.0 - CoverRule.Ramp(w, 0.1, 0.45));
        fallen = cold * (1.0 - (rising ? CoverRule.Ramp(w, -0.35, 0.05) : CoverRule.Ramp(w, -0.75, -0.45)));
    }
}

public partial class NoiseLab
{
    float yearDay = 355f;        // 1 = 1 January; the app opens on 21 December
    float seasons = 1f;          // how much they count: 0 = none, the mean of the year and always an equinox
    double walkSeason, seaSeason; // °C over the mean of the year: of the air and of the sea of the window

    static readonly string[] MonthNames = { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
    static readonly int[] MonthDays = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };

    void SeasonSliders()
    {
        yearDay = Slider("Date", yearDay, 1f, 365f, "0", "The day of the year: 1 = 1 January, 80 = 21 March, 172 = 21 June, 355 = 21 December. It moves the sun, the length of the day, the air and the sea; the south and the north are opposite. Snow comes and goes, grass turns gold and the trees of the cold turn red. Seasons says how much.", 7f);
        seasons = R2(Slider("Seasons", seasons, 0f, 2f, "0.00", "How much the seasons count: little by the sea and near the equator, much inland and towards the poles. 0 = none: the mean of the year, and days of 12 hours. 1 = as found. 2 = twice (the length of the day stays as with 1)."));
    }

    static string DateText(double day)
    {
        int d = (int)(((System.Math.Floor(day) - 1.0) % 365.0 + 365.0) % 365.0);
        for (int m = 0; ; d -= MonthDays[m++]) if (d < MonthDays[m]) return $"{d + 1} {MonthNames[m]}";
    }

    static double LatitudeOfCell(double cellY) => System.Math.Min(System.Math.Max((cellY + 0.5) * WalkCell / UnitsPerView / LatitudeSpan - 1.0, -1.0), 1.0) * System.Math.PI / 2.0;
    double LatitudeHere => LatitudeOfCell(closeY / WalkCell + walkAcross / 2);
    double SunTilt => seasons > 0f ? SeasonRule.Declination(yearDay) : 0.0;
    double DayHoursHere => System.Math.Min(20.0, System.Math.Max(4.0, SeasonRule.DayHours(LatitudeHere, SunTilt))); // the curve of the air needs a day and a night

    // Of the window, before its air.
    void MakeSeason()
    {
        walkSeason = seaSeason = 0.0;
        if (seasons <= 0f || !RiversAvailable) return;
        EnsureSeaDistance();
        long cx = closeX + walkAcross / 2 * WalkCell, cy = closeY + walkAcross / 2 * WalkCell;
        walkSeason = seasons * SeasonRule.Air(LatitudeHere, SeaKm(cx, cy), yearDay);
        seaSeason = seasons * SeasonRule.Sea(LatitudeHere, CoverRule.Ramp(LandShare(cx, cy), TideRule.OpenShare, TideRule.EnclosedShare), yearDay);
    }

    bool SeasonSnow(long cellX, long cellY, byte type, float temp, float moist) =>
        type > CellJob.Shallow && type != CellJob.Snow && Celsius(temp) + walkSeason < 1.5
        && SeasonRule.Snows(Celsius(temp) + walkSeason, moist, 0.7 * GroundDetailJob.Wave((cellX + 0.5) * WalkCell, (cellY + 0.5) * WalkCell, 5, (uint)seed + 977u) + 0.3 * GroundDetailJob.Wave((cellX + 0.5) * WalkCell, (cellY + 0.5) * WalkCell, 3, (uint)seed + 978u));

    // The snow of the season over cells cut out of the tiles, whose first one is x0, y0: `types` changes in place.
    void SeasonSnows(byte[] types, float[] temp, float[] moist, byte[] roofs, Color32[] colours, long x0, long y0, int wide)
    {
        if (seasons <= 0f || walkSeason >= 0.0 || types == null || temp == null || moist == null) return;
        for (int k = 0; k < types.Length; k++)
        {
            if (roofs != null && roofs[k] != GroundCell.Sky) continue;
            if (!SeasonSnow(x0 + k % wide, y0 + k / wide, types[k], temp[k], moist[k])) continue;
            types[k] = CellJob.Snow;
            if (colours != null) colours[k] = Color32.Lerp(colours[k], CellColours[CellJob.Snow], cellThings != null && cellThings[k] != CoverRule.None ? 0.6f : 0.92f);
        }
    }

    static readonly Color32 DryGrass = Hex("D9B65C"), RedLeaf = Hex("C23A1E"), GoldLeaf = Hex("E09A2C"), BareTree = Hex("8A7A6C");

    // The colours of grass and leaves, on the window. The colour of a thing's sign follows by SeasonLeaf.
    void SeasonColours(Color32[] colours, long x0, long y0, int wide)
    {
        if (seasons <= 0f || bigTemp == null || bigMoist == null) return;
        double warm = SeasonRule.Warm(LatitudeHere, yearDay);
        for (int k = 0; k < colours.Length; k++)
        {
            byte type = cellTypes[k];
            int kind = cellThings != null ? cellThings[k] & CoverRule.KindBits : 0;
            if (kind == CoverRule.Broadleaf || type == CellJob.Forest && kind == 0) { SeasonLeaf(k, x0, y0, wide, ref colours[k]); continue; }
            if (type != CellJob.Grass && type != CellJob.Scrub || kind != 0) continue;
            double dry = SeasonRule.Dry(Celsius(bigTemp[k]), bigMoist[k], warm) * (type == CellJob.Grass ? 0.75 : 0.35);
            if (dry > 0.0) colours[k] = Color32.Lerp(colours[k], DryGrass, (float)dry);
        }
    }

    void SeasonLeaf(int k, long x0, long y0, int wide, ref Color32 c)
    {
        double year = Celsius(bigTemp[k]);
        if (seasons <= 0f || year >= 12.0) return;
        double px = (x0 + k % wide + 0.5) * WalkCell, py = (y0 + k / wide + 0.5) * WalkCell, pace = GroundDetailJob.Wave(px, py, 4, (uint)seed + 979u);
        SeasonRule.Leaves(year, SeasonRule.Warm(LatitudeHere, yearDay), SeasonRule.Rising(LatitudeHere, yearDay), pace, out double red, out double fallen);
        c = Color32.Lerp(c, Color32.Lerp(RedLeaf, GoldLeaf, (float)System.Math.Min(1.0, System.Math.Max(0.0, 0.5 + 0.9 * pace))), 0.85f * (float)red);
        c = Color32.Lerp(c, BareTree, 0.8f * (float)fallen);
    }

    string SeasonSummary() => seasons <= 0f ? "seasons: off, the mean of the year"
        : $"seasons: {DateText(yearDay)}, days of {SeasonRule.DayHours(LatitudeHere, SunTilt):0.0} h; the air {walkSeason:+0.0;-0.0} °C over the year's mean, the sea {seaSeason:+0.0;-0.0}";

    // Part of the heat check: the rule at places one knows, and how smooth and how opposite the halves are.
    string SeasonCheck()
    {
        const double rad = System.Math.PI / 180.0;
        double Range(double lat, double km) { double least = 99.0, most = -99.0; for (int d = 1; d <= 365; d++) { double t = SeasonRule.Air(lat * rad, km, d); least = System.Math.Min(least, t); most = System.Math.Max(most, t); } return most - least; }
        double off = 0.0, jump = 0.0;
        for (int d = 1; d <= 365; d++)
        {
            off = System.Math.Max(off, System.Math.Abs(SeasonRule.Air(35 * rad, 50, d) + SeasonRule.Air(-35 * rad, 50, d)));
            jump = System.Math.Max(jump, System.Math.Abs(SeasonRule.Air(-60 * rad, 1000, d + 1) - SeasonRule.Air(-60 * rad, 1000, d)));
        }
        return $"\nseasons, °C from the coldest month to the warmest (measured): Antofagasta {Range(-23.6, 1):0.0} (6.4), Santiago {Range(-33.4, 85):0.0} (12.2), Valdivia {Range(-39.8, 20):0.0} (9.0), Punta Arenas {Range(-53, 1):0.0} (9.0), Moscow {Range(55.8, 640):0.0} (25.9), Yakutsk {Range(62, 1000):0.0} (56.8); " +
               $"longest day at 33° S {SeasonRule.DayHours(-33.4 * rad, SeasonRule.Declination(355)):0.0} h, at 53° S {SeasonRule.DayHours(-53 * rad, SeasonRule.Declination(355)):0.0} h; the halves are opposite to {off:0.0e+0} °C; {jump:0.00} °C at most from one day to the next";
    }
}
