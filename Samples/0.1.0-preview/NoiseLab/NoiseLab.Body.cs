using Unity.Mathematics;
using UnityEngine;

// PL-14: the body of who walks. Research: Documentation~/research/2026-12-22-body-clock-and-seasons.md.
//
// The third of the three layers: the air is of the place, what one feels is of the cell, and this is of each one. It has a memory: heat,
// how wet, strength left, hours awake. BodyRule.Pass moves it by some seconds and knows nothing of the map, so that mundo-islas can give one
// to every creature with other numbers.
//
// - Strength, the green bar: it goes with what is over a sustainable effort and comes back with what is under it (critical power, Skiba).
//   At 0 one cannot move until a quarter of it is back. Being cold, hot or without sleep lowers how full it can be.
// - Heat: between two temperatures the body holds itself; a little past them it shivers or sweats and holds; farther, it goes off 37 °C.
//   Wet clothes take heat and dry sooner in the warm and the wind. Air takes the heat of the body four times slower than water
//   (research/2026-12-23-goal-and-cold.md). What one wears is a number, warmth. Food and wounds: not here.
// - Time only passes by doing something: a step, resting, sleeping.
public struct Body
{
    public double celsius, wet, strength, awake; // °C inside; 0 to 1; 0 to 1 of a fresh body's; hours
    public double warmth;                        // °C that what it wears adds in the cold (BodyRule.WarmthGives); 0 = next to nothing on
    public bool spent;                           // at 0 and not yet back to a quarter

    public static Body Fresh => new Body { celsius = 37.0, strength = 1.0, awake = 2.0 };
}

public static class BodyRule
{
    // METs (1 = sitting still). Compendium of Physical Activities 2024, read: 2.5 mph on the level 3.0, uphill 4 to 9, water walking 2.5 to 6.8, swimming 6.0.
    public const double Sustained = 3.3, Capacity = 600.0; // the effort one can keep up; MET × seconds over it that empty the bar (220 s of swimming)
    public const double SwimEffort = 6.0, WadeLeast = 2.5, WadeMost = 6.8, Steep = 8.5, Still = 1.0, Float = 2.0, Shiver = 1.0; // Float and Shiver are ours: together under Sustained, or in cold water one never moves again
    public const double BackFrom = 0.25;                   // of the most it can have now: from here one moves again

    public const double Cold = 17.0, Hot = 32.0;           // °C felt between which the body needs nothing, lightly dressed (ours)
    public const double ShiverHolds = 8.0, SweatHolds = 6.0; // °C past them that shivering and sweating make up for (ours)
    public const double Cools = 0.35, Warms = 0.25;        // °C an hour for each degree farther, in water (ours: water of 10 °C can kill in an hour, near 0 in 15 to 45 min) and in the heat
    public const double CoolsAir = 0.095;                  // the same out of the water: from 37 to 30 °C in the hours of Tikuisis (1995, its abstract read) for who sits naked in still air of -30 to 0 °C, within 10 %
    public const double Snug = 20.0, SoakedLoses = 0.8;    // °C felt up to which clothes warm (over it one opens them); share of their warmth lost when soaked or under water (ours)
    public const double WetTakes = 6.0, EffortGives = 2.0; // °C felt: soaked, out of the water; for each MET over sitting still
    public const double Tired = 16.0, Worn = 40.0;         // hours awake from which the bar shrinks, and at which it is at its least
    public const double SleepPays = 2.0;                   // hours awake paid by each one asleep

    // Of a step: how one is on the cell, how steep it is (rise over run), the metres and the seconds of it.
    public static double Effort(byte mode, double depth, double speed, double slope, double metres, double seconds)
    {
        if (mode == StepRule.Swim) return SwimEffort;
        if (mode == StepRule.Wade) return WadeLeast + (WadeMost - WadeLeast) * math.min(1.0, depth / StepRule.WadeTop) + 2.0 * math.min(1.0, depth * speed / StepRule.SweptFrom);
        double perMinute = 60.0 * metres / math.max(0.1, seconds), up = math.max(0.0, slope);
        return math.max(1.0 + perMinute * (0.1 + 1.8 * up) / 3.5, Steep * CoverRule.Ramp(up, 0.0, 0.5)); // the ACSM equation of walking; the steep is ours
    }

    // How full the bar can be now, 0 to 1.
    public static double Most(in Body b)
    {
        double cold = b.celsius >= 35.0 ? 1.0 - 0.3 * CoverRule.Ramp(36.5 - b.celsius, 0.0, 1.5) : 0.7 - 0.55 * CoverRule.Ramp(35.0 - b.celsius, 0.0, 5.0);
        double hot = 1.0 - 0.7 * CoverRule.Ramp(b.celsius, 38.0, 40.0), sleep = 1.0 - 0.6 * CoverRule.Ramp(b.awake, Tired, Worn);
        return math.max(0.1, cold * hot * sleep);
    }

    // What this body feels, of what the place gives (felt, °C), with so much of it under water (0 to 1).
    public static double Feels(in Body b, double felt, double under, double effort)
    {
        double bare = felt - WetTakes * b.wet * (1.0 - under) + EffortGives * (effort - 1.0) * (1.0 - 0.8 * under);
        return b.warmth > 0.0 ? bare + WarmthGives(b, bare, under) : bare;
    }
    // What it wears adds, where it would feel `bare` without it: only against the cold.
    public static double WarmthGives(in Body b, double bare, double under) =>
        math.min(b.warmth * (1.0 - SoakedLoses * math.max(b.wet, under)), math.max(0.0, Snug - bare));
    public static double WetGives(in Body b, double under) => -WetTakes * b.wet * (1.0 - under); // the parts of it, for the log
    public static double WorkGives(double effort, double under) => EffortGives * (effort - 1.0) * (1.0 - 0.8 * under);

    // Resting ends here: half a degree away from 37 °C and going farther. null = one may go on.
    public const double RestLeaves = 0.5;
    public static string Leaves(double before, double now) =>
        now > 37.0 + RestLeaves && now > before ? "it is too hot to stay here" : now < 37.0 - RestLeaves && now < before ? "it is too cold to stay here" : null;

    // `seconds` of strength; `worldSeconds` of heat, wet and sleep (the same, unless a day is made shorter). `cold`: how fast the cold takes
    // the heat of the body, 1 = as measured, 0 = it does nothing. `rests`: times what comes back of the strength, and what sleepiness is slowed by.
    public static void Pass(ref Body b, double seconds, double worldSeconds, double effort, double felt, double under, double wind, bool asleep = false, double cold = 1.0, double rests = 1.0)
    {
        double cools = cold * (CoolsAir + (Cools - CoolsAir) * under);
        while (worldSeconds > 0.0 || seconds > 0.0)
        {
            double world = math.min(30.0, worldSeconds), part = worldSeconds > 0.0 ? world / worldSeconds : 1.0, now = seconds * part, hours = world / 3600.0;
            worldSeconds -= world;
            seconds -= now;
            if (under >= b.wet) b.wet = under;
            else b.wet = math.max(under, b.wet - hours * (0.4 + 0.06 * math.max(0.0, felt - 10.0)) * (1.0 + 0.15 * wind));
            double feels = Feels(b, felt, under, effort), low = Cold - feels, high = feels - Hot;
            if (low > ShiverHolds) b.celsius -= cools * (low - ShiverHolds) * hours;
            else if (high > SweatHolds && b.celsius >= 37.0) b.celsius += Warms * (high - SweatHolds) * hours;
            else if (b.celsius < 37.0 && low <= 0.0) b.celsius = math.min(37.0, b.celsius + (1.0 + 0.1 * -low) * hours);
            else if (b.celsius < 37.0 && b.celsius > 32.0) b.celsius = math.min(37.0, b.celsius + 0.3 * hours); // shivering makes a little up
            else if (b.celsius > 37.0) b.celsius = math.max(37.0, b.celsius - hours);
            b.celsius = math.clamp(b.celsius, 20.0, 43.0);
            b.awake = asleep ? math.max(0.0, b.awake - SleepPays * hours) : b.awake + hours / rests;
            double most = Most(b), work = effort + (low > 0.0 && !asleep ? Shiver * math.min(1.0, cold) * math.min(1.0, low / ShiverHolds) : 0.0);
            b.strength = math.clamp(b.strength + (Sustained - work) * (work < Sustained ? rests : 1.0) * now / Capacity, 0.0, most);
            if (b.strength <= 0.0) b.spent = true;
            else if (b.strength >= BackFrom * most) b.spent = false;
        }
    }

    // On a flame, by one's own seconds (ours: heat stroke in 12 s and unconscious in 20; a fire is crossed with a step). It never takes the last strength,
    // or one could not get off it. share: 1 = a flame, less = embers.
    public const double BurnWarms = 0.25, BurnTakes = 0.05, BurnLeaves = 0.1; // °C and strength each second; strength it does not go under
    public static void Burn(ref Body b, double seconds, double share)
    {
        b.celsius = math.min(43.0, b.celsius + BurnWarms * share * seconds);
        b.strength = math.max(math.min(b.strength, BurnLeaves), b.strength - BurnTakes * share * seconds);
    }

    public static bool Out(in Body b) => b.celsius < 28.0 || b.celsius > 42.0; // unconscious (under 28: the Swiss stages)

    public static string State(in Body b, double feels) =>
        b.celsius < 28.0 ? "unconscious with cold" : b.celsius < 32.0 ? "drowsy with cold, no longer shivering" : b.celsius < 35.0 ? "hypothermia, shivering hard"
        : b.celsius > 42.0 ? "unconscious with heat" : b.celsius > 40.0 ? "heat stroke" : b.celsius > 38.0 ? "overheating"
        : feels < Cold - ShiverHolds ? "losing heat" : feels < Cold ? "shivering" : feels > Hot + SweatHolds ? "gaining heat" : feels > Hot ? "sweating" : "at ease";
}

public partial class NoiseLab
{
    bool bodyOn = true;
    float walkTime;                  // how many times faster the world's time goes than the walker's: 0 = the hour stands still
    float coldBites = 2f, warmth;    // how fast the cold cools the body; °C of what one wears
    Body body = Body.Fresh;
    double clockHour = 12.0;         // walkHour with all its digits
    double walkEffort = BodyRule.Still, walkWorld; // METs of the last thing done; seconds of the world since Walk was turned on
    int restMode;                    // 0 = no, 1 = resting till stopped, 2 = asleep
    float restDue, stillSince;
    double restLeft;                 // world seconds a battery still rests
    const float RestEvery = 0.1f;    // s between two ticks
    const double RestTick = 2.0, LongTick = 120.0, SleepTick = 900.0, SwimTick = 5.0; // seconds in each

    static readonly Color32 BarBack = new Color32(12, 14, 20, 255), BarGreen = new Color32(0x4C, 0xD0, 0x5A, 255), BarLow = new Color32(0xF0, 0xB4, 0x2C, 255), BarSpent = new Color32(0xE0, 0x3C, 0x30, 255), BarLost = new Color32(0x54, 0x58, 0x64, 255);

    void BodyControls()
    {
        GUILayout.BeginHorizontal();
        bool on = HeightButton(bodyOn, "Body", "The one who walks gets tired, cold, hot, wet and sleepy. The green line under the walker is the strength, and shows only when it is not full: climbing, wading and swimming take it, standing still gives it back; at 0 one cannot move until a quarter is back. Grey = what cannot be filled now, for cold, heat or lack of sleep. The line under it shows when it feels cold (blue, to the left) or hot (orange, to the right), and the edges of the picture take that colour, more the worse it gets. Off and on again = a fresh body.");
        if (on != bodyOn) { body = Body.Fresh; Rest(0, "Body off or on"); walkEffort = BodyRule.Still; bigDirty = true; }
        bodyOn = on;
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && bodyOn && !AdventureOver && !BodyRule.Out(body);
        bool rest = HeightButton(restMode == 1, "Rest", "Stay here while time passes, two minutes at a time, until you press it again, walk, or the body begins to get too hot or too cold. Dry by a fire, or wait for the tide with Time over 0.");
        if (rest != (restMode == 1)) Rest(rest ? 1 : 0, "by hand");
        bool sleep = HeightButton(restMode == 2, "Sleep", "Sleep here, a quarter of an hour at a time. An hour asleep pays for two awake; after 16 awake the bar can no longer be filled. The cold and the heat wake you.");
        if (sleep != (restMode == 2)) Rest(sleep ? 2 : 0, "by hand");
        GUI.enabled = enabled;
        if (bodyOn && !adventure && BodyRule.Out(body) && GUILayout.Button(new GUIContent("Wake up", "A fresh body, here."), GUILayout.MinWidth(40f), GUILayout.MaxWidth(80f), GUILayout.Height(30f))) WakeUp(); // NoiseLab.Adventure
        GUILayout.EndHorizontal();
    }

    void TimeSlider() =>
        walkTime = Slider("Time", walkTime, 0f, 60f, "0", "Walking, resting and sleeping spend time. 0 = the hour stands still, and only the body feels it. 1 = as long as it takes. 60 = a day in 24 minutes of walking: the sun, the tides, the moon and the date move on, and one gets cold and dries that much faster; tired, no.", 1f);

    void ColdSliders()
    {
        coldBites = R2(Slider("Cold", coldBites, 0f, 4f, "0.00", "How fast the cold takes the heat of the body. 2 = twice as fast as it should, as the app opens. 1 = as published: sitting naked at -10 °C, from 37 to 30 °C in 4 hours; in water, much faster. 0 = the cold does nothing. 4 = out of the water, about as it was until 0.14.17."));
        warmth = Slider("Warmth", warmth, 0f, 60f, "0", "What you wear, in °C it adds when you feel cold; soaked, it keeps a fifth. 0 = next to nothing on. 30 = about two loose layers. 60 = harmless down to some 50 °C below zero while you are dry.", 1f);
    }

    // Begins (1 resting, 2 asleep) or ends (0) it, and says why.
    void Rest(int mode, string why)
    {
        if (mode == restMode) return;
        if (restMode != 0) TraceSay(restMode == 2 ? "sleep ends" : "rest ends", WalkerCell, "why", why);
        restMode = mode;
        waitLeft = 0.0; // NoiseLab.Rest
        if (mode != 0) TraceSay(mode == 2 ? "sleep" : "rest", WalkerCell, "why", why);
    }

    int WalkerCell
    {
        get
        {
            int i = (int)(WalkX - closeX / WalkCell), j = (int)(WalkY - closeY / WalkCell);
            return i < 0 || j < 0 || i >= walkAcross || j >= walkAcross ? -1 : j * walkAcross + i;
        }
    }

    double UnderAt(int k) => cellTypes[k] <= CellJob.Shallow && cellDepths[k] > 0f ? PlaceRule.Under(cellDepths[k]) : 0.0;

    // Time goes by for who walks and for the world. `k`: the cell where it does.
    void SpendTime(int k, double seconds, double effort, bool asleep = false, byte going = SenseRule.Still)
    {
        double fast = WorldFast, world = seconds * System.Math.Max(1.0, fast); // NoiseLab.Animals: at one's own pace while something runs
        body.warmth = warmth;
        walkEffort = effort;
        walkWorld += world;
        DriftGoesBy(seconds); // NoiseLab.Drift: what floats goes on with who swims
        if (bodyOn && heatAdds != null && bigTemp != null && k >= 0 && k < heatAdds.Length)
            BodyRule.Pass(ref body, seconds, world, effort, FeltAt(k), UnderAt(k), System.Math.Abs(walkBreeze), asleep, coldBites, asleep ? FireGains : effort <= BodyRule.Still ? RestGain : 1.0); // NoiseLab.Rest
        if (bodyOn && BurnsHere is double burns && burns > 0.0) // NoiseLab.Act
        {
            BodyRule.Burn(ref body, seconds, burns);
            if (fireSays == "") fireSays = "you are burning: get off the fire";
            TraceSay("burns", k, "celsius", body.celsius.ToString("0.0", Inv));
        }
        if (walkTime > 0f) MoveClock(seconds * fast);
        torchCell = k;
        BurnTorch(world); // NoiseLab.Items
        BurnFires(world); // NoiseLab.Wood
        WoodGoesBy(seconds);
        SlidesBegin(); // NoiseLab.Slide
        AnimalsGoBy(seconds, going, asleep); // NoiseLab.Animals
        SlidesGo();
        PlacesGoBy(going); // NoiseLab.Places
    }

    void MoveClock(double worldSeconds)
    {
        if ((float)clockHour != walkHour) clockHour = walkHour; // moved by hand
        TraceControlsMoved(true); // NoiseLab.Trace: before the clock moves them
        clockHour += worldSeconds / 3600.0;
        while (clockHour >= 24.0)
        {
            clockHour -= 24.0;
            moonDay = moonDay + 1f > (float)TideRule.MoonDays ? moonDay + 1f - (float)TideRule.MoonDays : moonDay + 1f;
            yearDay = yearDay + 1f > 365f ? 1f : yearDay + 1f;
        }
        walkHour = (float)clockHour;
        if (walkHour >= 24f) walkHour = 0f;
        TraceClockMoved();
    }

    bool BodyStops => bodyOn && (body.spent || BodyRule.Out(body) || AdventureOver);

    // Update, before a step: standing still, resting or asleep. True = the walker may not step now.
    bool BodyStep()
    {
        body.warmth = warmth;
        if (!WalkOn || !bodyOn || bigPicture == null || bigDirty || dirty || recordWant || !WalkWindowReady) return bodyOn && WalkOn && BodyStops;
        if (AdventureOver) return true;
        if (battery != null ? !walkGoing && restLeft <= 0.0 && !BatteryWaits : playing != null) return false; // a battery only rests when told, or when spent on its way
        bool spent = body.spent, byHand = battery == null || batteryHand;
        if (walkGoing && !BodyStops) { stillSince = Time.unscaledTime; Rest(0, "walking"); return false; }
        if (BodyRule.Out(body)) { DropGoal("unconscious"); Rest(0, "unconscious"); restLeft = 0.0; walkNote = BodyRule.State(body, 0.0) + ": press Wake up"; return true; }
        if (byHand) DropGoal("spent"); // getting one's breath back does not send one on again
        bool full = body.strength >= BodyRule.Most(body) - 1e-6;
        bool burning = BurnsHere > 0.0; // NoiseLab.Act
        if (burning) Rest(0, "it burns");
        if (restMode == 0 && restLeft <= 0.0 && !spent && !burning && (full || Time.unscaledTime < stillSince + 0.6f)) return false;
        if (battery == null && Time.unscaledTime < restDue) return true;
        restDue = Time.unscaledTime + RestEvery;
        int k = WalkerCell;
        if (k < 0) return false;
        bool swims = walkMode[k] == StepRule.Swim;
        bool drowns = adventure && spent && swims; // NoiseLab.Adventure: with nothing left one does not float
        if (!drowns) drownTicks = 0;
        double tick = drowns ? AdventureRule.DrownTick : swims ? SwimTick : restMode == 2 ? SleepTick : waitLeft > 7200.0 ? WaitTick : restMode == 1 || restLeft > 0.0 ? LongTick : RestTick;
        if (battery != null && spent && restLeft <= 0.0) tick = SwimTick;
        if (burning) tick = RestEvery; // in the time it takes
        // With the time made faster a long tick is as long for the world, not longer: resting is for the world's sake.
        double seconds = restMode != 0 || restLeft > 0.0 ? tick / System.Math.Max(1.0, walkTime) : tick;
        if (swims && restMode == 2) Rest(1, "afloat");
        if (drowns) { Rest(0, "drowning"); seconds = tick; }
        double before = body.celsius;
        bool up = SunHere.z >= 0.0, rests = restMode != 0 || restLeft > 0.0;
        double fast = WorldFast;
        SpendTime(k, seconds, drowns ? BodyRule.SwimEffort : swims ? BodyRule.Float : BodyRule.Still, restMode == 2);
        if (drowns) drownTicks++;
        if (restLeft > 0.0) restLeft -= seconds * System.Math.Max(1.0, fast);
        walkCarried = 0;
        string leaves = rests && byHand ? BodyRule.Leaves(before, body.celsius) : null;
        if (restMode == 2 && (body.awake <= 0.0 || body.celsius < 35.5 || leaves != null && body.celsius > 37.0))
        {
            walkNote = body.awake <= 0.0 ? "slept enough" : body.celsius < 35.5 ? "woken by the cold" : "woken by the heat";
            Rest(0, walkNote);
        }
        else if (leaves != null && restMode != 2)
        {
            if (restMode == 0) TraceSay("rest ends", k, "why", leaves); // one that a battery asked for
            Rest(0, leaves);
            restLeft = 0.0;
            walkNote = leaves;
        }
        else if (drowns) walkNote = "drowning: no strength left";
        else if (body.spent) walkNote = SpentNote;
        else if (restMode == 2) walkNote = "asleep";
        else if (rests || walkNote == SpentNote || walkNote.StartsWith("drowning")) walkNote = "";
        WaitGoesBy(seconds * System.Math.Max(1.0, fast), up); // NoiseLab.Rest
        if (senseNote != "" && restMode == 1 && byHand && waitLeft <= 0.0) Rest(0, senseNote); // one stops resting to look
        TellNotice();
        int i = k % walkAcross, j = k / walkAcross;
        if (swims && walkFlowX != null && walkCurrent > 0)
        {
            int ci = i, cj = j;
            walkCarried = Carry(ref i, ref j, k, seconds);
            SetView(ViewX + (long)(i - ci) * WalkCell, ViewY + (long)(j - cj) * WalkCell);
        }
        TraceStood(k, seconds, walkCarried); // NoiseLab.Trace
        AdventureCheck(k);
        viewStale = true;
        bigDirty = true;
        if (rec != null) { playValue = (float)(walkWorld / 60.0); recordWant = true; }
        return true;
    }

    const string SpentNote = "spent: getting the breath back";

    // The way to where a tap asked is given up.
    void DropGoal(string why)
    {
        if (why != "the cross") crossHeld = false; // NoiseLab.Near
        if (!walkGoing) return;
        walkGoing = false;
        walkPath.Clear();
        TraceSay("goal dropped", WalkerCell, "why", why);
    }

    // How cold (below 0) or hot (over 0) the one who walks is, from -1 to 1: for the most part by what it feels, and by how far its body has
    // gone from 37 °C. 0 = at ease.
    double BodyFeeling(int k, out double danger)
    {
        double feels = BodyRule.Feels(body, FeltAt(k), UnderAt(k), walkEffort), by = feels < BodyRule.Cold ? (feels - BodyRule.Cold) / 30.0 : feels > BodyRule.Hot ? (feels - BodyRule.Hot) / 20.0 : 0.0;
        double gone = body.celsius < 36.5 ? (body.celsius - 36.5) / 8.5 : body.celsius > 37.6 ? (body.celsius - 37.6) / 4.4 : 0.0;
        danger = System.Math.Min(1.0, System.Math.Abs(gone));
        double all = System.Math.Abs(gone) > 0.05 && gone * by < 0.0 ? gone : by + gone; // still cold inside beside a fire: cold
        return System.Math.Min(1.0, System.Math.Max(-1.0, all));
    }

    static readonly Color32 FeelsCold = new Color32(0x7C, 0xC4, 0xFF, 255), FeelsHot = new Color32(0xFF, 0x8A, 0x3C, 255);

    // Harm begins here: the first marks of ColdMarks and HotMarks, those that stop Idle as the app opens.
    const double HarmCold = 36.5, HarmHot = 37.5;
    static readonly Color32 SunYellow = new Color32(0xFF, 0xD2, 0x3C, 255);

    static readonly string[] Flake = { "...#...", ".#.#.#.", "..###..", "#######", "..###..", ".#.#.#.", "...#..." };
    static readonly string[] Sun = { "...#...", ".#...#.", "..###..", "#.###.#", "..###..", ".#...#.", "...#..." };

    // Nothing while all is well. Under the walker, a thin line of strength when it is not full, and a flake or a sun once the body is
    // harmed by the cold or the heat; the edges of the picture take that colour, and before it, faintly, as soon
    // as it is felt. Part of the picture, so that a recording has them. (Asked for by Claudio on 2026-12-23: elegant, not intrusive, and
    // later that day an icon in place of a bar of temperature.)
    void DrawBody(Color32[] pixels, int wide)
    {
        if (!bodyOn || AdventureOver) return;
        int k = heatAdds != null && bigTemp != null && WalkWindowReady ? WalkerCell : -1;
        double danger = 0.0, feeling = k < 0 ? 0.0 : BodyFeeling(k, out danger), most = BodyRule.Most(body);
        if (System.Math.Abs(feeling) > 0.02 && !heatShown) TintEdges(pixels, wide, feeling < 0.0 ? FeelsCold : FeelsHot, (float)(0.25 * System.Math.Abs(feeling) + 0.55 * danger));
        if (Tumbling) return; // its bar would wait where one lands (NoiseLab.Relief)

        int block = wide / shownAcross, unit = Mathf.Max(1, wide / 256), half = 10 * unit, thick = Mathf.Max(2, 3 * unit / 2);
        int cx = (int)((WalkX - closeX / WalkCell - shownI + 0.5) * block), top = (int)((WalkY - closeY / WalkCell - shownJ) * block) - 5 * unit;
        if (top < 6 * thick) top += block + 10 * unit + 5 * thick; // by the south pole: over it
        void Fill(int x0, int x1, int y0, int y1, Color32 c, float a)
        {
            for (int y = Mathf.Max(0, y0); y < Mathf.Min(wide, y1); y++)
                for (int x = Mathf.Max(0, x0); x < Mathf.Min(wide, x1); x++) pixels[y * wide + x] = Color32.Lerp(pixels[y * wide + x], c, a);
        }
        if (body.strength < 0.98 || body.spent)
        {
            int At(double part) => cx - half + (int)System.Math.Round(2 * half * System.Math.Min(1.0, System.Math.Max(0.0, part)));
            Fill(cx - half - 1, cx + half + 1, top - thick - 1, top + 1, BarBack, 0.7f);
            Fill(At(most), cx + half, top - thick, top, BarLost, 1f);
            Fill(cx - half, At(body.strength), top - thick, top, body.spent ? BarSpent : body.strength < 0.3 ? BarLow : BarGreen, 1f);
            top -= thick + 2 * unit;
        }
        bool cold = body.celsius < HarmCold;
        if (!cold && body.celsius <= HarmHot) return;
        string[] icon = cold ? Flake : Sun;
        int dot = unit, side = icon.Length, x0 = cx - side * dot / 2;
        for (int pass = 0; pass < 2; pass++) // its dark rim first, to be read over snow and over water
            for (int y = 0; y < side; y++)
                for (int x = 0; x < side; x++)
                {
                    if (icon[y][x] != '#') continue;
                    int px = x0 + x * dot, py = top - (y + 1) * dot, rim = pass == 0 ? Mathf.Max(1, unit / 2) : 0;
                    Fill(px - rim, px + dot + rim, py - rim, py + dot + rim, pass == 0 ? BarBack : cold ? FeelsCold : SunYellow, 1f);
                }
    }

    // A colour that comes in from the edges of the picture, over a seventh of it.
    static void TintEdges(Color32[] pixels, int wide, Color32 colour, float most)
    {
        int band = wide / 7;
        for (int y = 0; y < wide; y++)
            for (int x = 0; x < wide; x++)
            {
                int edge = Mathf.Min(Mathf.Min(x, wide - 1 - x), Mathf.Min(y, wide - 1 - y));
                if (edge >= band) { x = wide - 1 - band; continue; } // the middle has none: on to the other side
                float a = 1f - edge / (float)band;
                pixels[y * wide + x] = Color32.Lerp(pixels[y * wide + x], colour, most * a * a);
            }
    }

    string BodyLine(int k)
    {
        if (!bodyOn || !heightText || heatAdds == null || bigTemp == null) return null;
        double feels = BodyRule.Feels(body, FeltAt(k), UnderAt(k), walkEffort);
        return $"body {body.celsius:0.0} °C, {BodyRule.State(body, feels)} · strength {100.0 * body.strength:0}%" + (BodyRule.Most(body) < 0.995 ? $" of {100.0 * BodyRule.Most(body):0}" : "") + (body.wet >= 0.05 ? $" · wet {100.0 * body.wet:0}%" : "") + (body.awake >= BodyRule.Tired ? $" · awake {body.awake:0} h" : "");
    }

    string BodySummary() => !bodyOn ? "body: off" : $"body: {body.celsius:0.00} °C, strength {body.strength:0.00} of {BodyRule.Most(body):0.00}, wet {body.wet:0.00}, awake {body.awake:0.0} h, the last effort {walkEffort:0.0} METs; {walkWorld / 60.0:0.0} min of the world since Walk was turned on; Time ×{walkTime:0}";

    // Part of the heat check: the rule over an hour or two of things one can judge, and that cutting the time otherwise gives the same.
    string BodyCheck()
    {
        string Water(double celsius)
        {
            Body b = Body.Fresh;
            double felt = PlaceRule.WaterFeels(celsius), mild = 0.0, outAt = 0.0;
            for (int s = 10; s <= 6 * 3600 && outAt == 0.0; s += 10)
            {
                BodyRule.Pass(ref b, 10, 10, BodyRule.Float, felt, 1.0, 0.0);
                if (mild == 0.0 && b.celsius < 35.0) mild = s / 60.0;
                if (b.celsius < 28.0) outAt = s / 60.0;
            }
            return $"{celsius:0} °C " + (mild == 0.0 ? "no harm in 6 h" : $"under 35 in {mild:0} min, unconscious in " + (outAt == 0.0 ? "over 6 h" : $"{outAt:0} min"));
        }
        double Till(double effort) { Body b = Body.Fresh; int s = 0; while (!b.spent && s < 7200) { BodyRule.Pass(ref b, 1, 1, effort, 22, 0, 0); s++; } return b.spent ? s : -1; }
        Body tired = Body.Fresh, one = Body.Fresh, many = Body.Fresh;
        tired.strength = 0.0;
        tired.spent = true;
        int back = 0, all = 0;
        while (all < 7200 && tired.strength < 0.999) { BodyRule.Pass(ref tired, 1, 1, BodyRule.Still, 22, 0, 0); all++; if (tired.spent) back++; }
        BodyRule.Pass(ref one, 3600, 3600, 3.0, 2.0, 0.5, 3.0);
        for (int s = 0; s < 1200; s++) BodyRule.Pass(ref many, 3, 3, 3.0, 2.0, 0.5, 3.0);
        Body wet = Body.Fresh;
        wet.wet = 1.0;
        int dry = 0;
        while (wet.wet > 0.05 && dry < 1440) { BodyRule.Pass(ref wet, 60, 60, 1.0, 45.0, 0.0, 0.0); dry++; }
        // Out of the water, sitting still: hours from 37 to 30 °C, against Tikuisis (1995).
        string Air(double celsius, double wears)
        {
            Body b = Body.Fresh;
            b.warmth = wears;
            int s = 0;
            while (b.celsius > 30.0 && s < 24 * 3600) { BodyRule.Pass(ref b, 60, 60, BodyRule.Still, celsius, 0.0, 0.0); s += 60; }
            return b.celsius > 30.0 ? "over 24" : (s / 3600.0).ToString("0.0", Inv);
        }
        // Spent in the water: how long until one can swim again, in seconds of the body and of the screen.
        string Back(double celsius)
        {
            Body b = Body.Fresh;
            b.strength = 0.0;
            b.spent = true;
            b.wet = 1.0;
            int s = 0;
            while (b.spent && s < 7200) { BodyRule.Pass(ref b, SwimTick, SwimTick, BodyRule.Float, PlaceRule.WaterFeels(celsius), 1.0, 0.0); s += (int)SwimTick; }
            return $"{celsius:0} °C " + (b.spent ? "never" : $"{s} s ({s / SwimTick * RestEvery:0.0} on the screen), then at {b.celsius:0.0} °C");
        }
        // Resting where it feels so hot or cold: when it ends, and how far it has gone.
        string Stay(double felt)
        {
            Body b = Body.Fresh;
            for (int s = 1; s <= 720; s++)
            {
                double was = b.celsius;
                BodyRule.Pass(ref b, LongTick, LongTick, BodyRule.Still, felt, 0.0, 0.0);
                if (BodyRule.Leaves(was, b.celsius) != null) return $"{felt:0} °C ends after {s * LongTick / 60.0:0} min at {b.celsius:0.0} °C";
            }
            return $"{felt:0} °C goes on for a day";
        }
        return $"\ncold, hours sitting still to 30 °C inside, with nothing on at -30, -20, -10, 0 and 10 °C: {Air(-30, 0)}, {Air(-20, 0)}, {Air(-10, 0)}, {Air(0, 0)}, {Air(10, 0)} (published 1.8, 2.5, 4.1, 9.0, over 24); with Warmth 30 at -50, -40, -30, -20, -10: {Air(-50, 30)}, {Air(-40, 30)}, {Air(-30, 30)}, {Air(-20, 30)}, {Air(-10, 30)} (two loose layers 4.0, 5.6, 8.6, 15.4, over 24)" +
               $"\nspent in water of {Back(11)}; {Back(14)}; {Back(18)}; {Back(24)}; resting where it feels {Stay(-5)}; {Stay(10)}; {Stay(36)}; {Stay(45)}; {Stay(60)}; a fire adds {HeatRule.Source(fireWarms, WalkMetres * WalkMetres):0.0} °C on the next cell, {HeatRule.Source(fireWarms, 4 * WalkMetres * WalkMetres):0.0} two cells away and {HeatRule.Source(fireWarms, 9 * WalkMetres * WalkMetres):0.0} three" +
               $"\nbody, afloat in water of {Water(2)}; {Water(10)}; {Water(14)}; {Water(18)}; {Water(25)}; the bar lasts {Till(BodyRule.SwimEffort):0} s of swimming, {Till(BodyRule.Effort(StepRule.Walk, 0, 0, 0.3, 1, StepRule.Milliseconds(StepRule.Walk, CellJob.Grass, 0, 0, 0, 0.3, 1) / 1000.0)):0} s up a slope of 30 % and {(Till(BodyRule.Effort(StepRule.Walk, 0, 0, 0, 1, 1.23)) < 0 ? "for ever" : "not for ever")} on the level; " +
               $"empty, one moves again after {back} s and is full in {all}; soaked, dry by a fire in {dry} min; an hour at once or in 1,200 parts: {System.Math.Abs(one.celsius - many.celsius):0.0e+0} °C and {System.Math.Abs(one.strength - many.strength):0.0e+0} apart";
    }
}
