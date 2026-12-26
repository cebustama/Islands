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
// - One way to end well: the goal (NoiseLab.Goal), some way off from the start; from there one can go on to another with the same body.
// - It begins at a coast, a summit, a shelter or a valley (NoiseLab.Start), or anywhere.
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
    bool adventureSaid;              // the picture has told that a place is being looked for
    const string Arrived = "arrived";
    string adventureCause;           // null = alive and on the way; Arrived = at the goal; or what one died of
    readonly List<string> adventureSays = new List<string>();
    int drownTicks, adventureTried;
    float adventureMs;
    double walkMetresGone;
    GUIStyle adventureStyle;

    bool AdventureOver => adventure && adventureCause != null;
    bool Drowning => adventure && adventureCause == null && body.spent && drownTicks > 0;

    static bool WideButton(bool on, string name, string says) =>
        GUILayout.Toggle(on, new GUIContent(name, says), GUI.skin.button, GUILayout.MinWidth(90f), GUILayout.MaxWidth(170f), GUILayout.Height(30f));

    // On Map > View: the game, and the same adventure with the tools at hand. It changes nothing of the map.
    void PlaySection()
    {
        bool before = GUI.changed;
        if (GUILayout.Button(new GUIContent("Play", "The adventure as a game: its start screen, with nothing of the tools on it."), GUILayout.Height(40f))) GoHome(); // NoiseLab.Game
        if (RiversAvailable && GUILayout.Button(new GUIContent("Play here", "The game, beginning in the middle of this view: move or zoom the map, or write View x and View y, and press. It opens the start screen with that place chosen."), GUILayout.Height(40f)))
        {
            ChooseHere(WalkX, WalkY); // NoiseLab.Start
            GoHome();
        }
        if (RiversAvailable && Section("adventure", "Adventure", "The same adventure with the tools at hand: where it begins, how far the goal is, and the log.")) AdventureButtons();
        SectionEnds();
        GUI.changed = before;
    }

    // Two rows of two, and the goal. From the page of the tools it opens the picture of 305 m first.
    void AdventureButtons()
    {
        GUILayout.BeginHorizontal();
        bool on = WideButton(adventure, "Adventure", "You appear on some habitable land of this planet, at eight in the morning of some day, with a fresh body and the world ten times as fast. A gold arrow leads to a place that can be reached on foot: when you get there you can go on to another; it ends when you die of cold, of heat or drowned. Off = leave it and stay here.");
        if (on && !adventure)
        {
            if (bigPicture == null) { WalkFromHere(); MakeBigPicture(WalkScale); }
            AskAdventure(PlayerPrefs.GetInt(AdventureKey, 0) + 1);
        }
        else if (!on && adventure) LeaveAdventure();
        StartButton(); // NoiseLab.Start
        GUILayout.EndHorizontal();
        GUILayout.BeginHorizontal();
        TraceButtons(); // NoiseLab.Trace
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
        adventureSaid = false;
    }

    void LeaveAdventure()
    {
        TraceSay("left", WalkerCell);
        if (AdventureOver && adventureCause != Arrived) body = Body.Fresh;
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
        if (adventureAsked != 0 && adventureSaid) // once the picture says that it is looking
        {
            int number = adventureAsked;
            adventureAsked = 0;
            StartAdventure(number);
            GameBegan(); // NoiseLab.Game
            return;
        }
        if (adventure && !WalkOn && !dirty) { adventure = false; adventureCause = null; drownTicks = 0; DropTheGoal(); } // gone to another picture
    }

    void StartAdventure(int number)
    {
        if (!RiversAvailable || bigPicture == null && !GameOn || !walking) return; // a game opens with no picture: the search makes it
        var watch = System.Diagnostics.Stopwatch.StartNew();
        TraceClose("a new adventure");
        if (!GameOn && !startSame) herePlays = (seed, WalkX, WalkY); // Start: here, from the tools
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
            if (storyOn) StoryStart(); // NoiseLab.Story
            else if (!hunting) FindGoal(number);
            viewStale = bigDirty = true;
            return;
        }
        animalsHeld = true; // NoiseLab.Animals: none is born while the place is looked for
        heatSources.Clear();
        seasons = tides = airSwing = breeze = water = 1f;
        walkCurrent = GameOn ? HardCurrent[gamePlays] : 1;
        walkTime = (float)AdventureRule.Fast;
        WhenItBegins(number); // NoiseLab.When: at eight, its date and its moon; a game may choose
        int kind = startSame ? adventureKind : StartKindOf(number); // NoiseLab.Start
        bool surprise = !startSame && startKind == StartSurprise;
        startSame = false;
        startTiles = startCold = 0;
        slopeLeast = SlopeSteep;
        bool found = kind != StartAnywhere && FindPlace(number, kind);
        if (!found && kind == StartSlope) { slopeLeast = SlopeLeast; found = FindPlace(number, kind); } // NoiseLab.Slope
        if (!found && surprise && kind != StartValley) found = FindPlace(number, kind = StartValley); // nearly every tile has one
        adventureKind = found ? kind : StartAnywhere;
        startHarsh = false;
        if (!found && !FindStart(number) && GameOn) // a world of water: back to Home, which says so
        {
            animalsHeld = adventure = false;
            LeaveGame();
            gameSays = "En este mundo no encuentro tierra firme donde empezar. Baja el nivel del mar o prueba otra semilla.";
            return;
        }
        walkNote = startHarsh ? "no mild place in this world: the least harsh" : found ? StartSays[kind] : kind != StartAnywhere ? $"no {StartNames[kind]} found: anywhere" : "";
        if (bigPicture == null) MakeBigPicture(WalkScale);
        if (storyOn) StoryStart(); // NoiseLab.Story
        else if (!hunting) FindGoal(number); // NoiseLab.Goal
        animalsHeld = false;
        ClearAnimals();
        StartKit(adventureKind); // NoiseLab.Start
        viewStale = true;
        bigDirty = true;
        adventureMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // On from the goal reached, to another: the same body, hour and weather.
    void GoOn()
    {
        if (!AdventureOver || adventureCause != Arrived) return;
        adventureCause = null;
        goalsReached++;
        if (hunting) { HuntOn(); return; } // NoiseLab.Hunt
        long x = WalkX, y = WalkY;
        double east = EastOf(goalFromX, x), north = y - goalFromY;
        FindGoal(adventureNo, goalsReached, east, north);
        walkNote = goalSet ? "" : "no way on from here: live as long as you can";
        if (TraceBegin("next goal", WalkerCell)) { TraceGoal(); TraceEnd(); }
        viewStale = bigDirty = true;
    }

    // Takes the view to the first place where one can stand and the body holds its heat. The middle of a tile, so that one tile is enough
    // for each window looked at. If none of them does, the last one with dry ground.
    bool FindStart(int number)
    {
        EnsureSeaDistance();
        adventureTried = 0;
        const long cell = UnitsPerView / RiverPerView;
        for (int look = 0; look < AdventureLooks && adventureTried < AdventureWindows; look++)
        {
            int at = (int)(AdventureRule.Draw(seed, number, 2 + look) % (uint)(RiverW * RiverH)), gx = at % RiverW, gy = at / RiverW;
            if (seaFar[at] < 0.5f || gy < 2 || gy >= RiverH - 2) continue;
            double latitude = ((gy + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan;
            WhenAt(number, latitude);
            double day = Celsius(riverTemp[at]) + seasons * SeasonRule.Air(latitude, seaFar[at] * KmPerView / RiverPerView, yearDay);
            if (day < AdventureRule.Coolest || day > AdventureRule.Warmest) continue;
            adventureTried++;
            long tx = FloorDiv((gx * cell + cell / 2) / WalkCell, WalkN), ty = FloorDiv((gy * cell + cell / 2) / WalkCell, WalkN);
            StandOn(tx * WalkN + WalkN / 2, ty * WalkN + WalkN / 2);
            MakeBigPicture(WalkScale);
            if (!WalkWindowReady || heatAdds == null) continue;
            if (!StartCell(true, out int k) && (adventureTried < AdventureWindows || !StartCell(false, out k))) continue;
            StandOn(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross);
            return true;
        }
        return FindHarsh(number);
    }

    // No mild place on the whole planet (a world made on Home may be frozen, or nearly all sea): the dry ground nearest to mild, whatever
    // the body says. Only where the search above ends with nothing, so the adventures there were begin where they did.
    bool startHarsh;

    bool FindHarsh(int number)
    {
        const long cell = UnitsPerView / RiverPerView;
        var places = new System.Collections.Generic.List<(double off, int look, int at)>();
        for (int look = 0; look < AdventureLooks; look++)
        {
            int at = (int)(AdventureRule.Draw(seed, number, 2 + look) % (uint)(RiverW * RiverH)), gy = at / RiverW;
            if (seaFar[at] < 0.5f || gy < 2 || gy >= RiverH - 2) continue;
            double latitude = ((gy + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan;
            WhenAt(number, latitude);
            double day = Celsius(riverTemp[at]) + seasons * SeasonRule.Air(latitude, seaFar[at] * KmPerView / RiverPerView, yearDay);
            places.Add((System.Math.Max(AdventureRule.Coolest - day, day - AdventureRule.Warmest), look, at));
        }
        places.Sort();
        for (int p = 0; p < places.Count && p < AdventureWindows; p++)
        {
            int gx = places[p].at % RiverW, gy = places[p].at / RiverW;
            adventureTried++;
            WhenAt(number, ((gy + 0.5) / RiverPerView - LatitudeSpan) * 0.5 * math.PI_DBL / LatitudeSpan);
            StandOn(FloorDiv((gx * cell + cell / 2) / WalkCell, WalkN) * WalkN + WalkN / 2, FloorDiv((gy * cell + cell / 2) / WalkCell, WalkN) * WalkN + WalkN / 2);
            MakeBigPicture(WalkScale);
            if (!WalkWindowReady || heatAdds == null || !StartCell(false, out int k)) continue;
            StandOn(closeX / WalkCell + k % walkAcross, closeY / WalkCell + k / walkAcross);
            return startHarsh = true;
        }
        return false;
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
        else if (GoalHere || HuntOver()) EndAdventure(Arrived, k); // NoiseLab.Hunt
    }

    void EndAdventure(string cause, int k)
    {
        adventureCause = cause;
        walkGoing = false;
        walkPath.Clear();
        restMode = 0;
        restLeft = 0.0;
        if (cause != Arrived || batteryLegs.Count == 0 || batteryLegs.Peek().Trim() != "next") batteryLegs.Clear();
        goalLegs.Clear();
        HeatParts p = HeatPartsAt(k);
        double under = UnderAt(k), wet = BodyRule.WetGives(body, under), work = BodyRule.WorkGives(walkEffort, under);
        adventureSays.Clear();
        string worst;
        if (cause == Arrived && hunting)
        {
            worst = "";
            adventureSays.Add(goalsReached == 0 ? "You touched a guanaco" : $"You touched a guanaco: herd {goalsReached + 1} with the same body");
            adventureSays.Add(huntHit ? $"You had hit it with a stone before; {stones} left." : "And without hitting any with a stone.");
            adventureSays.Add($"You are at {body.celsius:0.0} °C, with {100.0 * body.strength:0} % of your strength.");
        }
        else if (cause == Arrived)
        {
            worst = "";
            adventureSays.Add(goalsReached == 0 ? "You got there" : $"You got there: goal {goalsReached + 1} with the same body");
            adventureSays.Add($"It was {goalStraight:0} m away in a straight line, and {goalWay:0} m by the way found" + (goalClimb >= 5.0 ? $", with {goalClimb:0} m to climb" : "") + (goalWade >= 1.0 ? $"{(goalClimb >= 5.0 ? " and" : ", with")} {goalWade:0} m to wade" : "") + ".");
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
        if (GameOn) EndInSpanish(cause, worst, k); // NoiseLab.Spanish
        walkNote = adventureSays[0];
        if (TraceBegin(cause == Arrived ? "goal" : "death", k))
        {
            if (cause != Arrived) { TraceAdd("cause", cause); TraceAdd("most of it", worst); if (goalSet) TraceAdd("goalLeft", GoalDistance); }
            if (hunting) { TraceAdd("hit", huntHit ? 1 : 0); TraceAdd("stones", stones); }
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
            Big(hunting ? GameOn ? "LO TOCASTE" : "YOU TOUCHED IT" : GameOn ? "LLEGASTE" : "YOU GOT THERE");
        }
        else if (AdventureOver)
        {
            for (int i = 0; i < pixels.Length; i++) pixels[i] = Color32.Lerp(Grey(pixels[i]), new Color32(20, 16, 24, 255), 0.45f);
            Big(GameOn ? adventureCause == "drowned" ? "TE AHOGASTE" : adventureCause == "cold" ? "HIPOTERMIA" : "GOLPE DE CALOR" : adventureCause == "drowned" ? "DROWNED" : adventureCause == "cold" ? "DEAD OF COLD" : "DEAD OF HEAT");
        }
        else if (Drowning) Big($"{(GameOn ? "TE AHOGAS" : "DROWNING")} {(AdventureRule.DrownTicks - drownTicks) * RestEvery:0.0}");
        void Big(string text)
        {
            int size = 2 * wide / 256;
            DrawLabel(pixels, wide, wide, (wide - 4 * size * text.Length) / 2, wide / 4, text, size);
        }
    }

    // Over the window, once it is over: why, what would have changed it, and again.
    void AdventurePanel(Rect r)
    {
        if (adventureAsked != 0)
        {
            var says = new Rect(r.center.x - 90f, r.center.y - 14f, 180f, 28f);
            DrawRect(says, new Color(0f, 0f, 0f, 0.75f));
            GUI.Label(says, GameOn ? "Buscando un lugar…" : "Looking for a place…", new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter });
            if (Event.current.type == EventType.Repaint) adventureSaid = true;
            return;
        }
        if (!AdventureOver) return;
        adventureStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 13, wordWrap = true, alignment = TextAnchor.UpperLeft };
        float wide = Mathf.Min(r.width - 16f, 340f), inside = wide - 20f, high = adventureCause == Arrived ? 80f : 44f;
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
        if (adventureCause == Arrived)
        {
            if (GUI.Button(new Rect(box.x + 10f, y, inside, 30f), hunting ? GameOn ? "Buscar otra manada" : "Look for another herd" : GameOn ? "Seguir hacia otro destino" : "Go on to another goal")) GoOn();
            y += 36f;
        }
        float third = (inside - 12f) / 3f;
        if (GUI.Button(new Rect(box.x + 10f, y, third, 30f), GameOn ? "Otro lugar" : "Another place")) AskAdventure(adventureNo + 1);
        if (GUI.Button(new Rect(box.x + 16f + third, y, third, 30f), GameOn ? "El mismo" : "Same place")) { AskAdventure(adventureNo); startSame = true; }
        if (GUI.Button(new Rect(box.x + 22f + 2f * third, y, third, 30f), GameOn ? "Salir" : "Leave")) { if (GameOn) LeaveGame(); else LeaveAdventure(); }
    }

    string AdventureSummary() => !adventure ? "adventure: no" : $"adventure {adventureNo}: {(adventureCause ?? "alive")}; start: {StartNames[adventureKind]}, goals reached before this one: {goalsReached}; {StorySummary()}; {walkMetresGone:0} m walked; the start found in {adventureTried} windows, {startTiles} tiles of the ground and {startCold} too cold or too hot, {adventureMs:0} ms with its goal; {GoalSummary()}";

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
