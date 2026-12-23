using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// PL-14: the least of an adventure: one appears somewhere on the planet, and lives until one dies. Design:
// Documentation~/research/2026-12-22-telemetry-and-adventure.md. Decided by Claudio (2026-12-22): any habitable land, some seconds of
// warning before drowning, the world ten times as fast.
//
// - Where, the date and the moon come out of the map's seed and the number of the adventure: the same number is the same start.
// - Habitable: the planet's grid says dry land, neither freezing nor burning on that date; then the window itself is made and the body
//   must hold its own heat on the very cell, at the hour of the start. It says nothing of the night to come.
// - Three deaths, all of rules that were there: cold (under 28 °C), heat (over 42), and drowning: with no strength left where one cannot
//   stand, 130 s of the body (6.5 s of ours) in which only the current can save, by taking one to where the feet touch.
// - One way to end well: the goal (NoiseLab.Goal), some way off from the start.
// - It only uses what walking has. No hunger, thirst, shelter or fights yet.
public static class AdventureRule
{
    public const double Hour = 8.0, Fast = 10.0;            // of the start; how many times faster the world goes
    public const double Coolest = 6.0, Warmest = 26.0;      // °C of the day's mean, to look at a place at all (ours)
    public const double DrownTick = 2.0;                    // seconds of the body in each tick of drowning
    public const int DrownTicks = 65;                       // 130 s from going under to the heart stopping (Golden & Tipton, through a search summary)

    // A number for each use of each adventure of each map: whole numbers only.
    public static uint Draw(int seed, int number, int use)
    {
        uint h = (uint)seed * 0x9E3779B1u ^ (uint)number * 0x85EBCA77u ^ (uint)use * 0xC2B2AE3Du;
        h ^= h >> 15; h *= 0x2C1B3C6Du; h ^= h >> 12; h *= 0x297A2D39u; h ^= h >> 15;
        return h;
    }
}

public partial class NoiseLab
{
    const string AdventureKey = "NoiseLab.adventure";
    const int AdventureLooks = 4096, AdventureWindows = 10; // places looked at on the planet's grid; windows made, at most

    bool adventure;
    int adventureNo, adventureAsked; // asked: Update starts it; 0 = none
    const string Arrived = "arrived";
    string adventureCause;           // null = alive and on the way; Arrived = at the goal; or what one died of
    readonly List<string> adventureSays = new List<string>();
    int drownTicks, adventureTried;
    float adventureMs;
    double walkMetresGone;
    GUIStyle adventureStyle;

    bool AdventureOver => adventure && adventureCause != null;
    bool Drowning => adventure && adventureCause == null && body.spent && drownTicks > 0;

    void AdventureButtons()
    {
        GUILayout.BeginHorizontal();
        bool on = HeightButton(adventure, "Adventure", "You appear on some habitable land of this planet, at eight in the morning of some day, with a fresh body and the world ten times as fast. A gold arrow leads to a place that can be reached on foot: it ends when you get there, or when you die of cold, of heat or drowned. Off = leave it and stay here.");
        if (on && !adventure) AskAdventure(PlayerPrefs.GetInt(AdventureKey, 0) + 1);
        else if (!on && adventure) LeaveAdventure();
        TraceButtons(); // NoiseLab.Trace
        if (bodyOn && !adventure && BodyRule.Out(body) && GUILayout.Button(new GUIContent("Wake up", "A fresh body, here."), GUILayout.MinWidth(40f), GUILayout.MaxWidth(80f), GUILayout.Height(30f))) WakeUp();
        GUILayout.EndHorizontal();
        goalMetres = Mathf.Round(Slider("Goal", goalMetres, 0f, 600f, "0", "How far off the goal of the next adventure is, in metres in a straight line. It can be reached walking and wading. 0 = none: one only lives as long as one can.", 50f));
    }

    void WakeUp()
    {
        body = Body.Fresh;
        walkEffort = BodyRule.Still;
        walkNote = "";
        TraceSay("woken", WalkerCell);
        bigDirty = true;
    }

    void AskAdventure(int number)
    {
        PlayerPrefs.SetInt(AdventureKey, number);
        PlayerPrefs.Save();
        adventureAsked = number;
    }

    void LeaveAdventure()
    {
        TraceSay("left", WalkerCell);
        if (AdventureOver) body = Body.Fresh;
        adventure = false;
        adventureCause = null;
        DropTheGoal();
        drownTicks = 0;
        traceNew = true;
        bigDirty = true;
    }

    // Update, before the body and the steps.
    void AdventureStep()
    {
        if (adventureAsked != 0)
        {
            int number = adventureAsked;
            adventureAsked = 0;
            StartAdventure(number);
            return;
        }
        if (adventure && !WalkOn && !dirty) { adventure = false; adventureCause = null; drownTicks = 0; DropTheGoal(); } // gone to another picture
    }

    void StartAdventure(int number)
    {
        if (!RiversAvailable || bigPicture == null || !walking) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        TraceClose("a new adventure");
        DropTheGoal();
        WalkReset();
        adventure = true;
        adventureNo = number;
        adventureCause = null;
        drownTicks = 0;
        bodyOn = true;
        body = Body.Fresh;
        walkEffort = BodyRule.Still;
        if (number == 0) // a battery's: the rules of an adventure in the place and at the hour of the test, and a goal if it asks for one
        {
            FindGoal(number);
            viewStale = bigDirty = true;
            return;
        }
        heatSources.Clear();
        seasons = tides = airSwing = breeze = water = 1f;
        walkCurrent = 1;
        walkTime = (float)AdventureRule.Fast;
        walkHour = (float)AdventureRule.Hour;
        clockHour = AdventureRule.Hour;
        yearDay = 1 + AdventureRule.Draw(seed, number, 0) % 365;
        moonDay = AdventureRule.Draw(seed, number, 1) % 295 / 10f;
        FindStart(number);
        FindGoal(number); // NoiseLab.Goal
        viewStale = true;
        bigDirty = true;
        adventureMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // Takes the view to the first place where one can stand and the body holds its heat. The middle of a tile, so that one tile is enough
    // for each window looked at. If none of them does, the last one with dry ground.
    void FindStart(int number)
    {
        EnsureSeaDistance();
        adventureTried = 0;
        const long cell = UnitsPerView / RiverPerView;
        for (int look = 0; look < AdventureLooks && adventureTried < AdventureWindows; look++)
        {
            int at = (int)(AdventureRule.Draw(seed, number, 2 + look) % (uint)(RiverW * RiverH)), gx = at % RiverW, gy = at / RiverW;
            if (seaFar[at] < 0.5f || gy < 2 || gy >= RiverH - 2) continue;
            double latitude = ((gy + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan;
            double day = Celsius(riverTemp[at]) + seasons * SeasonRule.Air(latitude, seaFar[at] * KmPerView / RiverPerView, yearDay);
            if (day < AdventureRule.Coolest || day > AdventureRule.Warmest) continue;
            adventureTried++;
            long tx = FloorDiv((gx * cell + cell / 2) / WalkCell, WalkN), ty = FloorDiv((gy * cell + cell / 2) / WalkCell, WalkN);
            StandOn(tx * WalkN + WalkN / 2, ty * WalkN + WalkN / 2);
            MakeBigPicture(WalkScale);
            if (!WalkWindowReady || heatAdds == null) continue;
            if (!StartCell(true, out int k) && (adventureTried < AdventureWindows || !StartCell(false, out k))) continue;
            StandOn(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross);
            return;
        }
    }

    void StandOn(long x, long y) => SetView(x * WalkCell + WalkCell / 2 - UnitsPerView / 2, y * WalkCell + WalkCell / 2 - UnitsPerView / 2);

    // The cell of the window nearest to its middle where one stands dry and, if asked, neither gains nor loses heat.
    bool StartCell(bool holds, out int best)
    {
        best = -1;
        int nearest = int.MaxValue;
        for (int k = 0; k < walkMode.Length; k++)
        {
            int dx = k % walkAcross - walkAcross / 2, dy = k / walkAcross - walkAcross / 2, far = dx * dx + dy * dy;
            if (far >= nearest || walkMode[k] != StepRule.Walk || cellTypes[k] <= CellJob.Shallow) continue;
            if (holds)
            {
                double feels = BodyRule.Feels(Body.Fresh, FeltAt(k), 0.0, BodyRule.Still);
                if (feels < BodyRule.Cold - BodyRule.ShiverHolds || feels > BodyRule.Hot + BodyRule.SweatHolds) continue;
            }
            nearest = far;
            best = k;
        }
        return best >= 0;
    }

    // Once time has passed: is it over? k: the cell where it did.
    void AdventureCheck(int k)
    {
        if (!adventure || adventureCause != null) return;
        if (body.celsius < 28.0) EndAdventure("cold", k);
        else if (body.celsius > 42.0) EndAdventure("heat", k);
        else if (drownTicks >= AdventureRule.DrownTicks) EndAdventure("drowned", k);
        else if (GoalHere) EndAdventure(Arrived, k);
    }

    void EndAdventure(string cause, int k)
    {
        adventureCause = cause;
        walkGoing = false;
        walkPath.Clear();
        restMode = 0;
        restLeft = 0.0;
        batteryLegs.Clear();
        goalLegs.Clear();
        HeatParts p = HeatPartsAt(k);
        double under = UnderAt(k), wet = BodyRule.WetGives(body, under), work = BodyRule.WorkGives(walkEffort, under);
        adventureSays.Clear();
        string worst;
        if (cause == Arrived)
        {
            worst = "";
            adventureSays.Add("You got there");
            adventureSays.Add($"It was {goalStraight:0} m away in a straight line, and {goalWay:0} m by the quickest dry way there was at the start.");
            adventureSays.Add($"You arrive at {body.celsius:0.0} °C, with {100.0 * body.strength:0} % of your strength.");
        }
        else if (cause == "drowned")
        {
            int near = NearestStanding(k);
            worst = "strength";
            adventureSays.Add("You drowned");
            adventureSays.Add("Your strength ran out in water " + (near < 0 ? "with nowhere to stand in sight." : $"{near * WalkMetres:0} m from where you could stand."));
            adventureSays.Add("The way back costs as much as the way out: turn round with half the bar left.");
        }
        else if (cause == "cold")
        {
            worst = p.water <= wet && p.water <= p.wind && p.water < -2.0 ? "water" : wet <= p.wind && wet < -2.0 ? "wet clothes" : p.wind < -2.0 ? "wind" : "air";
            adventureSays.Add("The cold took you");
            adventureSays.Add($"It felt like {BodyRule.Feels(body, p.Sum, under, walkEffort):0} °C, and what took most heat was the {worst}.");
            adventureSays.Add(worst == "water" ? "Get out before you shiver hard: water takes heat much faster than air." : worst == "wet clothes" ? "Dry by a fire before going on." : worst == "wind" ? "Under trees or rock the wind is weaker." : "A fire, or lower ground, before night.");
        }
        else
        {
            worst = p.fire >= p.sun && p.fire >= work && p.fire > 2.0 ? "fire" : p.sun >= work && p.sun > 2.0 ? "sun" : work > 2.0 ? "effort" : "air";
            adventureSays.Add("The heat took you");
            adventureSays.Add($"It felt like {BodyRule.Feels(body, p.Sum, under, walkEffort):0} °C, and what gave most heat was the {worst}.");
            adventureSays.Add(worst == "fire" ? "Two or three steps from a fire are enough to warm you." : worst == "sun" ? "Look for shade at noon, or for water." : worst == "effort" ? "Rest in the shade before climbing on." : "Water cools at any hour.");
        }
        int minutes = (int)(walkWorld / 60.0);
        adventureSays.Add($"You lived {minutes / 1440} d {minutes / 60 % 24} h {minutes % 60} min and walked {walkMetresGone:0} m in {walkSteps} steps. Adventure {adventureNo}.");
        walkNote = adventureSays[0];
        if (TraceBegin(cause == Arrived ? "goal" : "death", k))
        {
            if (cause != Arrived) { TraceAdd("cause", cause); TraceAdd("most of it", worst); if (goalSet) TraceAdd("goalLeft", GoalDistance); }
            TraceAdd("lived", walkWorld);
            TraceAdd("metres", walkMetresGone);
            TraceAdd("steps", walkSteps);
            TraceEnd();
        }
        bigDirty = true;
        if (rec != null) recordWant = true;
    }

    // Cells to the nearest of the window where the feet touch; -1 = none.
    int NearestStanding(int from)
    {
        int best = int.MaxValue;
        for (int k = 0; k < walkMode.Length; k++)
            if (walkMode[k] == StepRule.Walk || walkMode[k] == StepRule.Wade) best = math.min(best, math.max(math.abs(k % walkAcross - from % walkAcross), math.abs(k / walkAcross - from / walkAcross)));
        return best == int.MaxValue ? -1 : best;
    }

    // On the picture, so that a recording has it: the warning while one drowns, and the grey of the end.
    void DrawAdventure(Color32[] pixels, int wide)
    {
        if (AdventureOver && adventureCause == Arrived)
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color32.Lerp(pixels[i], GoalGold, 0.3f);
            Big("YOU GOT THERE");
        }
        else if (AdventureOver)
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color32.Lerp(Grey(pixels[i]), new Color32(20, 16, 24, 255), 0.45f);
            Big(adventureCause == "drowned" ? "DROWNED" : adventureCause == "cold" ? "DEAD OF COLD" : "DEAD OF HEAT");
        }
        else if (Drowning) Big($"DROWNING {(AdventureRule.DrownTicks - drownTicks) * RestEvery:0.0}");
        void Big(string text)
        {
            int size = 2 * wide / 256;
            DrawLabel(pixels, wide, wide, (wide - 4 * size * text.Length) / 2, wide / 4, text, size);
        }
    }

    // Over the window, once it is over: why, what would have changed it, and again.
    void AdventurePanel(Rect r)
    {
        if (!AdventureOver) return;
        adventureStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, alignment = TextAnchor.UpperLeft };
        float wide = Mathf.Min(r.width - 16f, 340f), inside = wide - 20f, high = 44f;
        foreach (string text in adventureSays) high += adventureStyle.CalcHeight(new GUIContent(text), inside) + 4f;
        var box = new Rect(r.center.x - 0.5f * wide, Mathf.Min(r.y + 0.36f * r.height, r.yMax - high - 4f), wide, high);
        DrawRect(box, new Color(0f, 0f, 0f, 0.85f));
        float y = box.y + 6f;
        foreach (string text in adventureSays)
        {
            float tall = adventureStyle.CalcHeight(new GUIContent(text), inside);
            GUI.Label(new Rect(box.x + 10f, y, inside, tall), text, adventureStyle);
            y += tall + 4f;
        }
        float third = (inside - 12f) / 3f;
        if (GUI.Button(new Rect(box.x + 10f, y, third, 30f), "Another place")) AskAdventure(adventureNo + 1);
        if (GUI.Button(new Rect(box.x + 16f + third, y, third, 30f), "Same place")) adventureAsked = adventureNo;
        if (GUI.Button(new Rect(box.x + 22f + 2f * third, y, third, 30f), "Leave")) LeaveAdventure();
    }

    string AdventureSummary() => !adventure ? "adventure: no" : $"adventure {adventureNo}: {(adventureCause ?? "alive")}; {walkMetresGone:0} m walked; the start found in {adventureTried} windows, {adventureMs:0} ms with its goal; {GoalSummary()}";

    // Part of the heat check: the starts of the first adventures, on the planet's grid only: how many places it takes, and that they differ.
    string AdventureCheck()
    {
        EnsureSeaDistance();
        var places = new HashSet<int>();
        int looks = 0, none = 0;
        const int adventures = 200;
        for (int number = 1; number <= adventures; number++)
        {
            double date = 1 + AdventureRule.Draw(seed, number, 0) % 365;
            bool found = false;
            for (int look = 0; look < AdventureLooks && !found; look++)
            {
                looks++;
                int at = (int)(AdventureRule.Draw(seed, number, 2 + look) % (uint)(RiverW * RiverH)), gy = at / RiverW;
                if (seaFar[at] < 0.5f || gy < 2 || gy >= RiverH - 2) continue;
                double latitude = ((gy + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan;
                double day = Celsius(riverTemp[at]) + SeasonRule.Air(latitude, seaFar[at] * KmPerView / RiverPerView, date);
                if (day < AdventureRule.Coolest || day > AdventureRule.Warmest) continue;
                found = places.Add(at) || true;
            }
            if (!found) none++;
        }
        return $"\nadventure: {adventures} starts on the planet's grid: {places.Count} different places, {none} not found, {looks / (double)adventures:0.0} looked at for each";
    }
}
