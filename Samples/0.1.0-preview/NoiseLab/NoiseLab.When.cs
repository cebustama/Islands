using Unity.Mathematics;

// PL-14: when a game begins: the hour, the season and the moon, chosen on its start screen. Asked for by Claudio on 2026-12-23.
//
// - As it opens (morning; any season; any moon) a game begins when it always did: at eight, on the date and with the moon of its number.
// - A season is of the half of the planet where one wakes, and dawn and dusk are of its latitude and date: so they are set for each place
//   looked at, before asking whether the body holds its heat there.
// - The tools do not read any of this: an adventure of theirs begins in the morning of the date of its number.
public partial class NoiseLab
{
    const int HourDawn = 0, HourMorning = 1, HourNoon = 2, HourAfternoon = 3, HourDusk = 4, HourNight = 5;
    static readonly string[] HourNamesEs = { "amanecer", "mañana", "mediodía", "tarde", "atardecer", "noche" };
    static readonly double[] HourStarts = { 6.0, AdventureRule.Hour, 12.0, 16.0, 18.0, 23.0 }; // dawn and dusk: of an equinox, until there is a place
    static readonly string[] SeasonNamesEs = { "cualquiera", "primavera", "verano", "otoño", "invierno" };
    static readonly double[] SeasonMiddles = { 0.0, 288.0, 15.0, 105.0, 196.0 }; // day of the year in the south, by its warmest and coldest weeks (LandLate): in the north, half a year on
    static readonly string[] MoonNamesEs = { "cualquiera", "nueva", "creciente", "llena", "menguante" };
    static readonly float[] MoonStarts = { 0f, 0f, 7.4f, 14.8f, 22.1f };
    const int SeasonSpread = 61; // days, around the middle of a season

    int gameHour = HourMorning, gameSeason, gameMoon; // chosen on Home
    int playHour = HourMorning, playSeason, playMoon; // of the game being played

    // Of an adventure about to be looked for: its hour, its date and its moon.
    void WhenItBegins(int number)
    {
        walkHour = (float)AdventureRule.Hour;
        clockHour = AdventureRule.Hour;
        yearDay = 1 + AdventureRule.Draw(seed, number, 0) % 365;
        moonDay = AdventureRule.Draw(seed, number, 1) % 295 / 10f;
        if (!GameOn) return;
        clockHour = HourStarts[playHour];
        walkHour = (float)clockHour;
        if (playMoon > 0) moonDay = MoonStarts[playMoon];
    }

    // The same at a place, by its latitude in radians: before its temperature is asked for.
    void WhenAt(int number, double latitude)
    {
        if (!GameOn) return;
        if (playSeason > 0) yearDay = SeasonDay(number, latitude);
        if (playHour != HourDawn && playHour != HourDusk) return;
        double half = 0.5 * math.clamp(SeasonRule.DayHours(latitude, SunTilt), 4.0, 20.0);
        clockHour = playHour == HourDawn ? 12.0 - half : 12.0 + half;
        walkHour = (float)clockHour;
    }

    float SeasonDay(int number, double latitude)
    {
        double day = SeasonMiddles[playSeason] + (latitude < 0.0 ? 0.0 : 182.0) + AdventureRule.Draw(seed, number, 0) % SeasonSpread - SeasonSpread / 2;
        return (float)(1.0 + ((day - 1.0) % 365.0 + 365.0) % 365.0);
    }
}
