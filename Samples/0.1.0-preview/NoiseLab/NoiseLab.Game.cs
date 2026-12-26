using System.Globalization;
using UnityEngine;

// PL-14: the adventure as a game, apart from the tools. Asked for by Claudio on 2026-12-23, and decided that day: the app opens on a
// start screen; three difficulties, by the cold and the current; a button for the map, which stops the time while it is open.
//
// - Three screens: Home (Play, Again, and the tools one tap away), the game, and the tools as they were. Home and the game are drawn by
//   hand, without the sliders: OnGUI goes no further.
// - The rules of a game are set as it begins and nothing on its screen moves them. The place, the date and the hour are those of
//   StartAdventure: a game and an adventure of the tools with the same number, start, goal and difficulty are the same one.
// - What the tools had (the place, the hour, every slider that a game sets) is kept as the game begins and given back as it ends.
// - The planet of Home and of the map is one picture, made once for each map and kept.
// - A battery and Run all tests are of the tools: they close the game first.
// - Second round, the same day: in Spanish (NoiseLab.Spanish); when it begins (NoiseLab.When); a map with the way walked (NoiseLab.GameMap);
//   a line with what one stands on, and Mirar, which reads the cell tapped instead of walking to it.
public partial class NoiseLab
{
    enum Screens { Home, Game, Tools }
    Screens screenNow = Screens.Home;
    bool GameOn => screenNow == Screens.Game;

    const string GameKey = "NoiseLab.game", GameLastKey = "NoiseLab.gameLast";
    static readonly int[] GameStarts = { StartSurprise, StartCoast, StartSummit, StartShelter, StartValley, StartSlope, StartRapid, StartAnywhere, StartStory, StartHere };
    static readonly int[] GameGoals = { GoalStory }; // the only one to choose since 0.14.32 (NoiseLab.Story); the last game may be of the others
    const int GoalHunt = -1;       // no place: a guanaco (NoiseLab.Hunt)
    static readonly string[] HardNames = { "gentle", "normal", "hard" };
    static readonly float[] HardCold = { 1f, 2f, 3f };
    static readonly int[] HardCurrent = { 1, 1, 2 };

    int gameStart = StartSurprise, gameGoal = GoalStory, gameHard = 1; // chosen on Home
    bool gameRead, gameAgain;      // the choices of this device are read; the one asked for is the last one again
    bool gameMapOpen;
    float gameLeaveAt = -10f;      // when Leave was pressed once: a second time, within some seconds, leaves
    const float LeaveAsks = 3f;
    string gameSays = "";          // on Home: why it could not begin

    bool gameLooks;                // Mirar: a tap reads a cell
    long lookX, lookY;             // that cell
    bool lookSet;

    // The last game: its map's seed, number, start as chosen and as found, goal, difficulty, hour, season and moon.
    int[] gameLast;

    Texture2D planetMap;
    string planetMapKey;
    float planetMapLeft, planetMapMs; // views: the west edge of the picture
    bool homeSeen;                    // drawn once: now the planet may take its time

    static readonly Color32 MapShallow = new Color32(0x3E, 0x7C, 0x9C, 255), MapDeep = new Color32(0x10, 0x22, 0x3A, 255);
    static readonly Color GameGold = new Color(1f, 0.82f, 0.19f), GameInk = new Color(0.05f, 0.06f, 0.09f), GameLine = new Color(1f, 1f, 1f, 0.28f);
    GUIStyle gameText, gameTitle, gameSmall, gameSays2;

    // ---- What the tools had

    sealed class ToolsKept
    {
        public Vector2 offset;
        public int nudgeX, nudgeY;
        public float cold, warm, fire, goal, time, hour, day, moon, seasons, tides, swing, breeze, water, idle, wanted, scale;
        public int current, start, glyphs;
        public bool body, walking, heat, lines, tint, levels, shade, read, animals, senses, noise, smell, torch, hunt;
        public int near, keen;
        public float dark, remembers;
        public byte gait;
        public BigColour colour;
        public (long, long, bool)[] sources;
    }

    ToolsKept toolsKept;

    void KeepTools() => toolsKept = new ToolsKept
    {
        offset = offset, nudgeX = nudgeX, nudgeY = nudgeY, cold = coldBites, warm = warmth, fire = fireWarms, goal = goalMetres, time = walkTime, hour = walkHour, day = yearDay, moon = moonDay,
        seasons = seasons, tides = tides, swing = airSwing, breeze = breeze, water = water, idle = idleSpeed, wanted = bigWanted, scale = bigScale,
        current = walkCurrent, start = startKind, glyphs = cellGlyphs, body = bodyOn, walking = walking, heat = heatShown, lines = heightLines, tint = heightTint,
        levels = heightLevels, shade = heightShade, read = cellRead, colour = bigColour, animals = animalsOn, senses = sensesOn, noise = showNoise, smell = showSmell, near = walkNear, keen = animalKeen, torch = torchOn, hunt = hunting, dark = darkness, remembers = remembers, gait = gait, sources = heatSources.ToArray()
    };

    void GiveToolsBack()
    {
        ToolsKept t = toolsKept;
        toolsKept = null;
        if (t == null) return;
        offset = t.offset; nudgeX = t.nudgeX; nudgeY = t.nudgeY;
        coldBites = t.cold; warmth = t.warm; fireWarms = t.fire; goalMetres = t.goal; walkTime = t.time; walkHour = t.hour; clockHour = t.hour; yearDay = t.day; moonDay = t.moon;
        seasons = t.seasons; tides = t.tides; airSwing = t.swing; breeze = t.breeze; water = t.water; idleSpeed = t.idle; bigWanted = t.wanted; bigScale = t.scale;
        walkCurrent = t.current; startKind = t.start; cellGlyphs = t.glyphs; bodyOn = t.body; walking = t.walking; heatShown = t.heat; heightLines = t.lines; heightTint = t.tint;
        heightLevels = t.levels; heightShade = t.shade; cellRead = t.read; bigColour = t.colour;
        animalsOn = t.animals; sensesOn = t.senses; showNoise = t.noise; showSmell = t.smell; walkNear = t.near; animalKeen = t.keen; torchOn = t.torch; hunting = t.hunt; darkness = t.dark; remembers = t.remembers; gait = t.gait;
        heatSources.Clear();
        heatSources.AddRange(t.sources);
        stopsRead = false; // those of this device again
    }

    // ---- From one screen to another

    void ReadGame()
    {
        gameRead = true;
        int[] Numbers(string key, int count)
        {
            string[] by = PlayerPrefs.GetString(key, "").Split(';');
            var n = new int[count];
            if (by.Length != count) return null;
            for (int i = 0; i < count; i++) if (!int.TryParse(by[i], NumberStyles.Integer, Inv, out n[i])) return null;
            return n;
        }
        bool Fits(int start, int hard) => start >= 0 && start < StartNames.Length && hard >= 0 && hard < HardNames.Length;
        // Those of 0.14.25 had no hour, season nor moon.
        int[] With(string key, int count)
        {
            if (Numbers(key, count + 3) is int[] all) return When(all[count], all[count + 1], all[count + 2]) ? all : null;
            if (!(Numbers(key, count) is int[] old)) return null;
            System.Array.Resize(ref old, count + 3);
            old[count] = HourMorning;
            return old;
        }
        bool When(int hour, int season, int moon) => hour >= 0 && hour < HourNamesEs.Length && season >= 0 && season < SeasonNamesEs.Length && moon >= 0 && moon < MoonNamesEs.Length;
        if (With(GameKey, 3) is int[] c && Fits(c[0], c[2])) { gameStart = c[0]; gameGoal = GoalStory; gameHard = c[2]; gameHour = c[3]; gameSeason = c[4]; gameMoon = c[5]; }
        hereChosen = ReadHere(HereKey) is var here && here.Item1 == 0 && here.Item2 == 0 ? hereChosen : here;
        gameLast = With(GameLastKey, 6);
        gameLastWorld = PlayerPrefs.GetString(GameLastWorldKey, "");
        if (gameLast != null && (!Fits(gameLast[2], gameLast[5]) || !Fits(gameLast[3], 0) || gameLast[1] <= 0)) gameLast = null;
    }

    static void WriteGame(string key, params int[] numbers)
    {
        PlayerPrefs.SetString(key, string.Join(";", System.Array.ConvertAll(numbers, n => n.ToString(Inv))));
        PlayerPrefs.Save();
    }

    bool GameLastHere => gameLast != null && gameLast[0] == seed && (gameLastWorld == "" ? WorldIsFirst() : gameLastWorld == WorldText()); // of this planet, as it was

    void GoHome()
    {
        if (GameOn) LeaveGame();
        if (bigPicture != null) // the tools had one open: closed as Back does
        {
            Destroy(bigPicture);
            bigPicture = null;
            bigDirty = false;
            if (viewStale) { viewStale = false; dirty = true; }
        }
        screenNow = Screens.Home;
        gameSays = "";
    }

    void GoToTools()
    {
        if (GameOn) LeaveGame();
        if (screenNow != Screens.Tools) adventureAsked = 0;
        screenNow = Screens.Tools;
    }

    // Home: it says that it looks for a place, and once that has been drawn Update opens the game.
    void AskGame(bool again)
    {
        if (!RiversAvailable || adventureAsked != 0 || again && !GameLastHere) return;
        gameSays = "";
        if (!again && gameStart == StartHere && !HereSet) { gameSays = "Toca el planeta donde quieras empezar, o en Herramientas pulsa Play here."; return; }
        gameAgain = again;
        if (!again) { WriteGame(GameKey, gameStart, gameGoal, gameHard, gameHour, gameSeason, gameMoon); AskAdventure(PlayerPrefs.GetInt(AdventureKey, 0) + 1); }
        else { adventureAsked = gameLast[1]; adventureSaid = false; } // the counter goes on from where it was
    }

    // Update, before AdventureStep, which then begins the adventure asked for.
    void GameStep()
    {
        if (GameOn && gameMapOpen) GameMapStep(); // NoiseLab.GameMap
        if (screenNow != Screens.Home || dirty) return;
        if (!homeSeen || WorldStep()) return; // NoiseLab.World
        MakePlanetMap();
        if (worldStep == 3) WorldDone();
        HomeMapStep(); // NoiseLab.HomeMap
        if (adventureAsked == 0 || !adventureSaid) return;
        KeepTools();
        screenNow = Screens.Game;
        gameMapOpen = gameLooks = lookSet = sensesOpen = acting = false;
        ClosePanel();
        gameLeaveAt = -10f;
        if (gameAgain) { startSame = true; adventureKind = gameLast[3]; }
        startKind = gameAgain ? gameLast[2] : gameStart;
        herePlays = gameAgain ? ReadHere(HereLastKey) : hereChosen; // NoiseLab.Start
        int goal = gameAgain ? gameLast[4] : gameGoal;
        hunting = goal == GoalHunt;
        storyOn = goal == GoalStory;
        goalMetres = Mathf.Max(0, goal);
        animalsOn = true;
        ReadHands(); // NoiseLab.Near: also which senses are drawn
        torchOn = throwing = crossAsked = crossHeld = false;
        darkness = 0.5f;
        remembers = 4f;
        gait = SenseRule.Walk;
        gamePlays = gameAgain ? gameLast[5] : gameHard;
        playHour = gameAgain ? gameLast[6] : gameHour;
        playSeason = gameAgain ? gameLast[7] : gameSeason;
        playMoon = gameAgain ? gameLast[8] : gameMoon;
        animalKeen = gamePlays;
        coldBites = HardCold[gamePlays];
        warmth = 0f;
        fireWarms = (float)HeatRule.FireWarms;
        idleSpeed = 1f;
        idleOn = false;
        idleWhy = "";
        ReadStops(StopsOpen);
        cellRead = readPinned = false;
        heatShown = heightLines = heightTint = heightShade = false;
        heightLevels = true;
        bigColour = BigColour.Ground;
        cellGlyphs = GameGlyphs; // NoiseLab.Near
        walking = true;
        bigScale = bigWanted = WalkScale;
    }

    int gamePlays = 1; // the difficulty of the game being played

    // After StartAdventure, also from the panel at the end (another place, the same one).
    void GameBegan()
    {
        if (!GameOn) return;
        cellGlyphs = GameGlyphs; // WalkFromHere puts signs
        gameLast = new[] { seed, adventureNo, startKind, adventureKind, storyOn ? GoalStory : hunting ? GoalHunt : (int)goalMetres, gamePlays, playHour, playSeason, playMoon };
        gameLooks = lookSet = acting = false;
        DropGameMaps();
        WriteGame(GameLastKey, gameLast);
        PlayerPrefs.SetString(GameLastWorldKey, gameLastWorld = WorldText());
        if (startKind == StartHere) WriteHere(HereLastKey, herePlays);
        noticeSaid = "";
        looked = null;
        opening = walkNote; // it stays till one does something (Claudio, 2026-12-26: it went too soon to be read)
        openingWorld = walkWorld;
    }

    string opening = "";
    double openingWorld;

    static float StaysFor(string text) => Mathf.Max(NoticeStays, 1.5f + text.Length / 16f); // s, for who reads calmly

    // Of the story, all in its gold (Claudio, 2026-12-26), as its area and its point: nothing else is told in it.
    static readonly string StoryInk = ColorUtility.ToHtmlStringRGB(new Color(1f, 0.82f, 0.19f)); // GameGold
    static string StoryGold(string text) => text == "" ? "" : $"<color=#{StoryInk}>{text}</color>";
    static bool IsStory(string note)
    {
        if (note == "") return false;
        if (note.StartsWith("you wake") || note.StartsWith(CondorsCircle) || note.StartsWith("lights blink") || note.StartsWith("stones set by hand") || note.EndsWith(" found: anywhere") || note == "a lagoon among trees" || note == "a dead guanaco under condors") return true;
        foreach (Machine m in Machines) if (m.note == note) return true;
        return StoryEs(note) != null;
    }

    // What happens, and under it what one stands on or looks at: all of it, in smaller letters if there is much (Claudio, 2026-12-26: it was cut by the buttons).
    GUIStyle[] gameFits;
    void DrawWords(Rect words, string note, Color ink, string ground)
    {
        gameFits ??= System.Array.ConvertAll(new[] { 12, 11, 10, 9 }, size => new GUIStyle(gameSays2) { fontSize = size });
        ground = ground == "" ? "" : $"<color=#FFFFFFC0>{ground}</color>";
        foreach (GUIStyle style in gameFits)
        {
            float tallNote = note == "" ? 0f : style.CalcHeight(new GUIContent(note), words.width), tallGround = ground == "" ? 0f : style.CalcHeight(new GUIContent(ground), words.width);
            if (tallNote + tallGround > words.height && style != gameFits[gameFits.Length - 1]) continue;
            if (note != "") Tell(new Rect(words.x, words.y, words.width, tallNote), note, style, ink);
            if (ground != "") Tell(new Rect(words.x, words.y + tallNote, words.width, tallGround), ground, style, Color.white);
            return;
        }
    }

    void LeaveGame()
    {
        FilmEnd(); // NoiseLab.Film
        if (!GameOn) return;
        idleOn = false;
        if (adventure) LeaveAdventure();
        storyOn = storyLooking = sitting = false;
        ClosePanel();
        TraceClose("left the game");
        WalkReset();
        body = Body.Fresh;
        walkEffort = BodyRule.Still;
        adventureAsked = 0;
        gameMapOpen = gameLooks = lookSet = acting = false;
        DropGameMaps();
        if (bigPicture != null) { Destroy(bigPicture); bigPicture = null; }
        GiveToolsBack();
        bigDirty = viewStale = false; // the view is again the one the panels were made for
        screenNow = Screens.Home;
    }

    // Off the map, the time goes on from now.
    void OpenGameMap(bool open)
    {
        gameMapOpen = open;
        if (open) ZoomGameMap(gameZoom);
        idleAt = Time.unscaledTime;
    }

    // ---- The planet

    // The picture ×32 of the rivers and biomes, taken from the pictures of the tools, with a plain sea. Only while none of them is open.
    void MakePlanetMap()
    {
        if (!RiversAvailable || bigPicture != null) return;
        string key = CellTileKey();
        if (planetMap != null && planetMapKey == key) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        BigColour colour = bigColour;
        float wanted = bigWanted, scale = bigScale;
        bigColour = BigColour.Rivers;
        MakeBigPicture(PlanetScale);
        if (planetMap != null) Destroy(planetMap);
        planetMap = bigPicture;
        Color32[] pixels = planetMap.GetPixels32();
        for (int i = 0; i < pixels.Length; i++) // the sea of a map: by its depth, without the temperatures and the currents of the tools
            if (bigHeights[i] < threshold) pixels[i] = Color32.Lerp(MapShallow, MapDeep, Mathf.Clamp01((threshold - bigHeights[i]) * 1.6f));
        planetMap.SetPixels32(pixels);
        planetMap.Apply();
        planetMapLeft = bigOrigin.x;
        WorldMade(); // NoiseLab.World
        planetMapKey = key;
        bigPicture = null;
        bigColour = colour;
        bigWanted = wanted;
        bigScale = scale;
        bigDirty = false;
        planetMapMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // ---- Drawing

    void GameStyles()
    {
        if (gameText != null) return;
        gameText = new GUIStyle(GUI.skin.label) { fontSize = 14, alignment = TextAnchor.MiddleCenter, wordWrap = false, padding = new RectOffset(0, 0, 0, 0) };
        gameSmall = new GUIStyle(gameText) { fontSize = 12, wordWrap = true };
        gameTitle = new GUIStyle(gameText) { fontSize = 26 };
        gameSays2 = new GUIStyle(gameSmall) { alignment = TextAnchor.UpperLeft, richText = true }; // a fire says its hours in its colour
    }

    static void Tell(Rect r, string text, GUIStyle style, Color colour)
    {
        Color before = GUI.contentColor;
        GUI.contentColor = colour;
        GUI.Label(r, text, style);
        GUI.contentColor = before;
    }

    // Dark, with a thin edge; gold while it is on.
    bool GameButton(Rect r, string text, bool lit, bool can = true, bool full = false, bool small = false)
    {
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && can;
        bool pressed = GUI.Button(r, GUIContent.none, GUIStyle.none);
        GUI.enabled = enabled;
        float a = can ? 1f : 0.35f;
        DrawRect(r, full ? new Color(GameGold.r, GameGold.g, GameGold.b, a) : new Color(1f, 1f, 1f, lit ? 0.12f : 0.05f));
        if (!full) Outline(r, lit ? GameGold : new Color(GameLine.r, GameLine.g, GameLine.b, GameLine.a * a));
        Color ink = full ? GameInk : lit ? GameGold : Color.white;
        Tell(r, text, small ? gameSmall : gameText, new Color(ink.r, ink.g, ink.b, a));
        return pressed;
    }

    // A row of choices, so many across; gives the one pressed or the one there was.
    int GameChoice(ref float y, float x, float wide, string name, string[] names, int chosen, int across)
    {
        const float high = 32f, gap = 6f;
        Tell(new Rect(x, y, wide, 18f), name, gameSmall, new Color(1f, 1f, 1f, 0.6f));
        y += 21f;
        float each = (wide - gap * (across - 1)) / across;
        for (int i = 0; i < names.Length; i++)
        {
            int row = i / across, last = names.Length % across;
            float left = row == names.Length / across && last > 0 ? 0.5f * (across - last) * (each + gap) : 0f; // a row that is not full, in the middle
            if (GameButton(new Rect(x + left + i % across * (each + gap), y + row * (high + gap), each, high), names[i], i == chosen)) chosen = i;
        }
        y += (names.Length + across - 1) / across * (high + gap) + 8f;
        return chosen;
    }

    // OnGUI: true = this screen is drawn and there is nothing else to draw.
    bool DrawGameScreens(float width, float height)
    {
        if (screenNow == Screens.Tools) return false;
        GameStyles();
        DrawRect(new Rect(0f, 0f, width, height), GameInk);
        if (GameOn) DrawGame(width, height); else DrawHome(width, height);
        return true;
    }

    void DrawHome(float width, float height)
    {
        if (!gameRead) ReadGame();
        if (Event.current.type == EventType.Repaint) homeSeen = true;
        const float margin = 16f;
        bool tall = width < height * 0.9f;
        float column = Mathf.Min(380f, width - 2f * margin), x = tall ? 0.5f * (width - column) : width - column - 3f * margin, y = tall ? 34f : 90f;
        Tell(new Rect(x, y, column, 34f), Application.productName, gameTitle, Color.white);
        y += 46f;
        float mapWide = tall ? column : Mathf.Min(x - 5f * margin, 2f * (height - 4f * margin));
        var map = tall ? new Rect(x, y, mapWide, 0.5f * mapWide) : new Rect(0.5f * (x - mapWide), 0.5f * height - 0.25f * mapWide, mapWide, 0.5f * mapWide);
        WorldStyles();
        DrawHomeMap(map, adventureAsked == 0 && worldStep == 0 && worldHeld < 0); // NoiseLab.HomeMap
        if (tall) y += map.height + 16f;

        WorldVeil(map);
        bool looking = adventureAsked != 0, enabled = GUI.enabled, busy = looking || worldStep != 0;
        GUI.enabled = enabled && !busy;
        WorldTab(map);
        padPanel = new Rect(x, y, column, height - y - margin);
        if (worldOpen && RiversAvailable) { y += tall ? 18f : 0f; DrawWorld(ref y, x, column); } else HomeChoices(ref y, x, column);
        if (GameButton(new Rect(x, y, column, 52f), looking ? "Buscando un lugar…" : "Jugar", false, RiversAvailable && !busy, true)) AskGame(false);
        y += 60f;
        if (GameLastHere)
        {
            string goal = gameLast[4] == GoalStory ? "historia" : gameLast[4] > 0 ? $"{gameLast[4]} m" : gameLast[4] == GoalHunt ? "guanaco" : "sin destino";
            if (GameButton(new Rect(x, y, column, 36f), $"La misma: {StartNamesEs[gameLast[3]]} · {goal} · {HardNamesEs[gameLast[5]]} · {HourNamesEs[gameLast[6]]}", false, RiversAvailable && !busy)) AskGame(true);
            y += 44f;
        }
        string says = !RiversAvailable ? "Este mapa no tiene planeta donde caminar. En Herramientas: Code, Test map." : gameSays;
        if (says != "") Tell(new Rect(x, y, column, 34f), says, gameSmall, GameGold);
        if (GameButton(new Rect(width - margin - 110f, height - margin - 32f, 110f, 32f), "Herramientas", false)) GoToTools();
        GUI.enabled = enabled;
        DrawPad(); // the keys of the seed
        if (looking && Event.current.type == EventType.Repaint) adventureSaid = true;
    }

    // How the game begins.
    void HomeChoices(ref float down, float x, float column)
    {
        float y = down;
        int start = GameChoice(ref y, x, column, "Comienzo", System.Array.ConvertAll(GameStarts, s => StartNamesEs[s]), System.Array.IndexOf(GameStarts, gameStart), 4);
        gameStart = GameStarts[start];
        gameHard = GameChoice(ref y, x, column, "Dificultad", HardNamesEs, gameHard, 3);
        Tell(new Rect(x, y - 6f, column, 18f), HardSays[gameHard], gameSmall, new Color(1f, 1f, 1f, 0.6f));
        y += 20f;
        const float three = 6f;
        float third = (column - 2f * three) / 3f;
        int Turn(int i, string name, string[] names, int chosen) // each tap, the next one
        {
            float left = x + i * (third + three);
            Tell(new Rect(left, y, third, 18f), name, gameSmall, new Color(1f, 1f, 1f, 0.6f));
            return GameButton(new Rect(left, y + 21f, third, 32f), names[chosen], false) ? (chosen + 1) % names.Length : chosen;
        }
        gameHour = Turn(0, "Hora", HourNamesEs, gameHour);
        gameSeason = Turn(1, "Estación", SeasonNamesEs, gameSeason);
        gameMoon = Turn(2, "Luna", MoonNamesEs, gameMoon);
        down = y + 65f;
    }

    void DrawGame(float width, float height)
    {
        if (bigPicture == null) return;
        const float margin = 12f, high = 44f, gap = 8f, strip = 62f, low = 32f;
        const int buttons = 5;
        bool tall = width < height * 0.9f;
        float below = strip + 1.5f * margin + high + gap + low + gap + (crossOn ? CrossTall : low); // what goes under the picture
        float side = tall ? Mathf.Min(width - 2f * margin, height - below - 2f * margin) : height - 2f * margin;
        var r = tall ? new Rect(0.5f * (width - side), Mathf.Max(margin, 0.42f * (height - side - below)), side, side) : new Rect(0.5f * (width - side), margin, side, side); // over it, where it fits, the tab of the data
        FilmStep(r); // NoiseLab.Film
        GUI.DrawTexture(r, bigPicture);
        bool busyNow = adventureAsked != 0;
        if (!gameMapOpen)
        {
            DrawWalker(r); // NoiseLab.Walk
            DrawSlides(r); // NoiseLab.Slide
            DrawLook(r);
            DrawTargets(r); // NoiseLab.Act
            DrawData(r, !busyNow); // NoiseLab.Bag
            AdventurePanel(r); // NoiseLab.Adventure
            FilmButtons(r, !busyNow); // NoiseLab.Film
        }

        // Five, in a row under the picture and its words, or in a column to its right.
        Rect Place(int i)
        {
            if (!tall) return new Rect(r.xMax + margin, r.yMax - (buttons - i) * (high + gap) + gap, Mathf.Min(96f, width - r.xMax - 2f * margin), high);
            float each = (r.width - (buttons - 1) * gap) / buttons;
            return new Rect(r.x + i * (each + gap), r.yMax + strip + 1.5f * margin, each, high);
        }
        if (AdventureOver) { ClosePanel(); sensesOpen = false; }
        bool busy = adventureAsked != 0, alive = !AdventureOver && !busy && !bagOpen;
        if (GameButton(Place(0), "Esperar", idleOn, alive && !gameMapOpen, false, true))
        {
            SetIdle(!idleOn, "by hand"); // NoiseLab.Drift
            if (idleWhy != "") walkNote = idleWhy;
        }
        if (GameButton(Place(1), restMode != 0 ? "Parar" : sitting ? "Sentado" : "Descansar", restMode != 0 || sitting, alive && !gameMapOpen && !BodyRule.Out(body), false, true)) { if (restMode != 0) Rest(0, "by hand"); else OpenPanel(PanelRest); } // NoiseLab.Rest
        if (GameButton(Place(2), acting ? "Interactuar" : "Mirar", gameLooks || acting, (alive || acting && panel == PanelAct && !busy) && !gameMapOpen, false, true)) // Mirar, Interactuar, neither
        {
            ClosePanel();
            bool next = gameLooks;
            gameLooks = !gameLooks && !acting;
            acting = next;
            lookSet = throwing = false;
            looked = null;
            bigDirty = true;
        }
        if (GameButton(Place(3), "Mapa", gameMapOpen, !busy && !bagOpen, false, true)) OpenGameMap(!gameMapOpen);
        bool asks = Time.unscaledTime - gameLeaveAt < LeaveAsks, leaves = GameButton(Place(4), asks ? "¿Seguro?" : "Salir", asks, !busy, false, true);

        // How one goes, the torch, the stone, the closer view and the cross: smaller, under the others, or to the left of the picture. With the
        // map open, its distance.
        Rect Lower(int i)
        {
            if (!tall) return new Rect(r.x - margin - Mathf.Min(96f, r.x - 2f * margin), r.y + i * (low + gap), Mathf.Min(96f, r.x - 2f * margin), low);
            float each = (r.width - 4f * gap) / 5f;
            return new Rect(r.x + i * (each + gap), r.yMax + strip + 1.5f * margin + high + gap, each, low);
        }
        // The cross under them, in the middle, or in the corner; to its left the senses, the hands and the bag; to its right how the ground is
        // drawn. Without it, the five in a row where it would be.
        float crossLeft = tall ? r.center.x - 0.5f * CrossAcross : Mathf.Max(margin, 0.5f * (r.x - CrossAcross)), crossTop = tall ? r.yMax + strip + 1.5f * margin + high + low + 2f * gap : r.yMax - CrossTall;
        Rect Sense(int i)
        {
            if (!tall) { Rect by = Lower(i); float wide = Mathf.Min(96f, by.x - gap - margin); return new Rect(by.x - gap - wide, by.y, wide, low); }
            if (crossOn)
            {
                float across = Mathf.Min(80f, crossLeft - r.x - gap);
                return new Rect(i < 3 ? r.x : r.xMax - across, crossTop + i % 3 * (CrossHigh + CrossGap) + 0.5f * (CrossHigh - low), across, low);
            }
            float fifth = (r.width - 4f * gap) / 5f;
            return new Rect(r.x + i * (fifth + gap), crossTop, fifth, low);
        }
        if (gameMapOpen)
        {
            Rect a = Lower(0), b = Lower(tall ? 1 : 0);
            if (goalSet && !ByTrail && GameButton(new Rect(a.x, a.y, b.xMax - a.x, low), "Distancia", MapMetres, !busy, false, true)) MapMetres = !MapMetres; // NoiseLab.GameMap
        }
        else
        {
            StunSays(); // whether one has to run: NoiseLab.Near
            if (GameButton(Lower(0), GaitNamesEs[gait], gait != SenseRule.Walk, alive, stunRun, true)) NextGait();
            if (GameButton(Lower(1), torchOn ? $"Craft · {System.Math.Ceiling(torchLeft / 60.0):0} min" : "Craft", torchOn || panel == PanelCraft, alive || panel == PanelCraft, false, true)) OpenPanel(panel == PanelCraft ? PanelNone : PanelCraft); // NoiseLab.Equip
            if (GameButton(Lower(2), "Arrojar", throwing, alive && (throwing || !HandsEmpty), false, true)) { Arm(!throwing); gameLooks = lookSet = gaitTold = acting = false; looked = null; bigDirty = true; }
            if (GameButton(Lower(3), ZoomEs, walkNear != 1, !busy, CondorsCall, true)) NextZoom(); // NoiseLab.Far
            if (GameButton(Lower(4), "Cruceta", crossOn, !busy, false, true)) { crossOn = !crossOn; WriteHands(); }
            if (GameButton(Sense(0), sensesOpen ? "Sentidos −" : "Sentidos +", sensesOpen, alive || sensesOpen, false, true)) { sensesOpen = !sensesOpen; ClosePanel(); }
            if (GameButton(Sense(1), "Equipo", panel == PanelHands, !AdventureOver && !busy, false, true)) OpenPanel(panel == PanelHands ? PanelNone : PanelHands);
            if (GameButton(Sense(2), "Bolsa", panel == PanelBag, !AdventureOver && !busy, false, true)) OpenBag(panel != PanelBag); // NoiseLab.Bag
            if (GameButton(Sense(3), ViewNamesEs[groundView], groundView != ViewMixed, !busy, false, true)) { groundView = (groundView + 1) % ViewNamesEs.Length; WriteHands(); }
            if (crossOn) DrawCross(crossLeft, crossTop, alive);
            if (sensesOpen) DrawSensesPanel(r, !busy);
            if (alive) DrawChips(sensesOpen ? new Rect(r.x, r.y, r.width, sensesAt.y - r.y) : r);
            bool can = !AdventureOver && !busy;
            if (panel == PanelBag) DrawBag(r, can);
            else if (panel == PanelHands) DrawHands(r, can);
            else if (panel == PanelCraft) DrawCraft(r, can);
            else if (panel == PanelRest) DrawRestPanel(r, can);
            else if (panel == PanelAct) DrawAct(r, can); // NoiseLab.Act
        }

        // Under the picture, or at the top of its right: the zooms of the map, or what happens and what one stands on or looks at.
        var words = tall ? new Rect(r.x, r.yMax + 0.5f * margin, r.width, strip) : new Rect(r.xMax + margin, r.y, Mathf.Min(300f, width - r.xMax - 2f * margin), 120f);
        if (gameMapOpen)
        {
            float each = tall ? (words.width - 4f * 6f) / 5f : 90f;
            for (int z = 0; z < MapScales.Length; z++)
            {
                var at = tall ? new Rect(words.x + z * (each + 6f), words.y, each, 32f) : new Rect(words.x, words.y + z * 38f, each, 32f);
                if (GameButton(at, MapScaleNames[z], z == gameZoom, z != MapPlanet || planetMap != null, false, true) && z != gameZoom) ZoomGameMap(z);
            }
        }
        else if (!busy && !AdventureOver && Event.current.type == EventType.Repaint)
        {
            if (opening != "" && walkWorld != openingWorld) { opening = ""; storyTellAt = Mathf.Max(storyTellAt, Time.unscaledTime + 1f); } // what one did first has passed
            string raw = walkNote != "" ? walkNote : opening != "" && !gameLooks && !acting && !throwing ? opening : noticeSaid != "" && Time.unscaledTime - noticeAt < StaysFor(Said(noticeSaid)) ? noticeSaid : "";
            string stun = StunSays(), note = Flying ? "" : stun != "" ? stun : raw != "" ? Said(raw) : gameLooks || throwing ? "" : pinnedSays, ground = WaitSays() is string waits ? waits : throwing ? ThrowSays() : gaitTold && !gameLooks ? NoiseSays() : gameLooks ? lookSet ? looked != null && lookedSays != "" ? lookedSays : LookSays(LookCell) : "Toca una celda para saber qué es, o un guanaco para saber si te ve. Pulsa Mirar otra vez para interactuar." : acting ? ActsHere().Count > 0 ? "Toca lo que quieras usar: está marcado." : "No tienes nada a tu alcance: acércate a una cosa, a un fuego o a un animal." : (FireSays() is string burns && burns != "" ? burns : StorySays()) + TreadSays(); // NoiseLab.Spanish
            if (gameLooks && looked != null && stun == "") note = ""; // its three senses need the room
            if (panel != PanelAct) DrawWords(words, note, stun == "" && IsStory(raw) ? GameGold : Color.white, ground);
        }

        Event e = Event.current;
        if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape) // on the phone, also its Back
        {
            e.Use();
            if (gameMapOpen) OpenGameMap(false); else if (bagOpen) ClosePanel(); else if (sensesOpen) sensesOpen = false; else if (gameLooks || acting || throwing) { gameLooks = lookSet = throwing = acting = false; bigDirty = true; } else leaves = !busy;
        }
        if (leaves)
        {
            if (asks || AdventureOver) { LeaveGame(); return; }
            gameLeaveAt = Time.unscaledTime;
        }
        if (gameMapOpen)
        {
            DrawGameMap(r); // NoiseLab.GameMap
            if (GameMapSays() is string says && says != "" && !gameMapPaint)
            {
                var foot = new Rect(r.x, r.yMax - 22f, r.width, 22f);
                DrawRect(foot, new Color(GameInk.r, GameInk.g, GameInk.b, 0.7f));
                Tell(foot, says, gameSmall, Color.white);
            }
            if (e.type == EventType.MouseUp && r.Contains(e.mousePosition)) { OpenGameMap(false); e.Use(); }
            return;
        }
        if (busy) return;
        if (sensesOpen && sensesAt.Contains(e.mousePosition) && (e.type == EventType.MouseUp || e.type == EventType.MouseDown)) { pressedGround = false; e.Use(); return; }
        if (e.type == EventType.MouseDown) pressedGround = r.Contains(e.mousePosition); // one that a button took does not come here
        if (e.type == EventType.MouseUp && r.Contains(e.mousePosition))
        {
            bool chips = chipsAt.Contains(e.mousePosition) && Time.unscaledTime - chipsSeen < ChipHolds, ground = pressedGround && !chips;
            pressedGround = false;
            if (!ground) { e.Use(); return; }
            float fx = (e.mousePosition.x - r.x) / r.width, fy = (r.yMax - e.mousePosition.y) / r.width;
            if (gameLooks) LookAt(fx, fy); else if (acting) ActAt(fx, fy); else WalkTap(fx, fy);
            e.Use();
        }
        else if (IdleKey(e)) { }
        else if (MoveByKey(e, bigScale)) viewStale = bigDirty = true;
    }

    // A tap meant for a chip that has just gone (the second of two on «Recoger») is not one on the ground under it (Claudio, 2026-12-24).
    const float ChipHolds = 0.9f; // s
    Rect chipsAt;
    float chipsSeen = -10f;
    bool pressedGround;

    // At the foot of the picture, only when there is something to choose: what to throw, whose senses to see, or what to take.
    void DrawChips(Rect r)
    {
        if (acting) return; // what there is, is marked
        const float high = 32f, gap = 6f;
        float wide = Mathf.Min(120f, (r.width - 4f * gap) / 3f), y = r.yMax - high - gap;
        bool Chip(float x, string text, bool lit, string under = null, bool can = true)
        {
            var at = under == null ? new Rect(x, y, wide, high) : new Rect(x, y - 10f, wide, high + 10f);
            if (Time.unscaledTime != chipsSeen) chipsAt = at; // all those of this frame
            else chipsAt = Rect.MinMaxRect(Mathf.Min(chipsAt.xMin, at.xMin), at.yMin, Mathf.Max(chipsAt.xMax, at.xMax), at.yMax);
            chipsSeen = Time.unscaledTime;
            DrawRect(at, new Color(GameInk.r, GameInk.g, GameInk.b, 0.8f));
            if (under == null) return GameButton(at, text, lit, true, false, true);
            bool pressed = can && GameButton(at, "", lit, true, false, true);
            if (!can) ShutButton(at, "");
            Tell(new Rect(at.x, at.y + 4f, at.width, 17f), text, gameSmall, can ? Color.white : NoRed);
            Tell(new Rect(at.x - 10f, at.y + 21f, at.width + 20f, 17f), under, gameSmall, can ? new Color(1f, 1f, 1f, 0.65f) : NoRed);
            return pressed;
        }
        if (throwing)
        {
            int many = 0, i = 0;
            for (int h = 0; h < has.Length; h++) if (has[h] > 0 && h != Edge) many++;
            if (RockInHands) many = 1;
            if (many == 0) return;
            wide = Mathf.Min(120f, (r.width - (many + 1) * gap) / many);
            float x = r.center.x - 0.5f * (many * (wide + gap) - gap);
            for (byte kind = 0; kind < has.Length; kind++)
                if (has[kind] > 0 && kind != Edge && (Heavy(kind) || !RockInHands) && Chip(x + i++ * (wide + gap), $"{Items[kind].es} {has[kind]}", kind == held)) { held = kind; bigDirty = true; }
        }
        else if (gameLooks)
        {
            bool same = looked == null || looked == pinned;
            if (looked == null && pinned == null || !Chip(r.center.x - 0.5f * wide, same ? "Soltar sentidos" : "Ver sentidos", same)) return;
            pinned = same ? null : looked;
            pinnedAt = animalClock;
            TraceSay("pin", WalkerCell, "is", pinned == null ? "off" : "on");
            bigDirty = true;
        }
        else
        {
            bool cold = bodyOn && (body.celsius < 36.5 || body.wet > 0.2), takes = Reachable(out _, out _, out byte kind, out bool endless) && !(endless && kind == Stone) && !RockInHands, hearth = FireNear() == null && has[Stick] >= HearthTakes && FireSpot(out _, out _, out bool old) && old, feeds = FireNear() is Campfire f && f.left < FireOffers && has[Stick] + has[Muck] > 0, lights = !feeds && !hearth && cold && FireNear(4) == null && has[Stick] >= FireCosts;
            Animal near = StrikeHere(); // NoiseLab.Equip
            bool cuts = !takes && Right == Edge && FitsBag(Stick) && BranchesNear(out _, out _); // the tool in hand: NoiseLab.Thread
            int chips = (cuts ? 1 : 0) + (takes ? 1 : 0) + (feeds || lights || hearth ? 1 : 0) + (near != null ? 1 : 0);
            if (takes) wide = Mathf.Min(132f, (r.width - 4f * gap) / 3f);
            float x = r.center.x - 0.5f * (chips * (wide + gap) - gap);
            if (near != null && Chip(x, $"Golpear ({Items[StrikesWith].es.ToLowerInvariant()})", true)) { Strike(); return; }
            if (near != null) x += wide + gap;
            if (feeds && Chip(x, "Avivar el fuego", true)) { OpenAct(); return; } // first: it is what cannot wait
            if (feeds) x += wide + gap;
            if (takes && Chip(x, $"Recoger {Items[kind].es.ToLowerInvariant()}", false, WeighsEs(kind), FitsBag(kind))) { Take(); return; } // NoiseLab.Items; of gravel, only by Interactuar (Claudio, 2026-12-24)
            if (takes) x += wide + gap;
            if (cuts && Chip(x, "Cortar una rama", false)) { if (BranchesNear(out long bx, out long by)) TakeFrom(bx, by, Stick, false); return; }
            if (cuts) x += wide + gap;
            if (lights && Chip(x, "Hacer fogata", false) || hearth && Chip(x, "Encender el fogón", false)) LightFire();
        }
    }

    const float NoticeStays = 4f; // s: a notice is not lost with the next step

    // ---- Looking: no time goes by, and nobody walks

    void LookAt(float fx, float fy)
    {
        CellAt(fx, fy, out lookX, out lookY); // NoiseLab.Near
        looked = null;
        bigDirty = true;
        foreach (Animal a in animals) // a finger is no finer
            if (Shown(a) && System.Math.Abs(EastOf(lookX, a.x)) <= FingerCells && System.Math.Abs(a.y - lookY) <= FingerCells) { lookX = a.x; lookY = a.y; looked = a; break; } // NoiseLab.Insight
        lookSet = LookCell >= 0;
        if (lookSet) return;
        walkNote = noticeSaid = "too far to tell"; // NoiseLab.Far
        noticeAt = Time.unscaledTime;
    }

    // Of the window; -1 = it is out of it now.
    int LookCell
    {
        get
        {
            long i = EastOf(closeX / WalkCell, lookX), j = lookY - closeY / WalkCell;
            return i < 0 || j < 0 || i >= walkAcross || j >= walkAcross ? -1 : (int)(j * walkAcross + i);
        }
    }

    void DrawLook(Rect r)
    {
        if (!gameLooks || !lookSet || AdventureOver || Event.current.type != EventType.Repaint || !WalkWindowReady) return;
        int k = LookCell;
        if (k < 0) { lookSet = false; return; }
        int i = k % walkAcross - shownI, j = k / walkAcross - shownJ;
        if (i < 0 || j < 0 || i >= shownAcross || j >= shownAcross) return; // in the window, but not drawn
        float unit = r.width / shownAcross, w = Mathf.Max(9f, unit) + 2f, cx = r.x + (i + 0.5f) * unit, cy = r.yMax - (j + 0.5f) * unit;
        Outline(new Rect(cx - 0.5f * w - 1f, cy - 0.5f * w - 1f, w + 2f, w + 2f), new Color(0f, 0f, 0f, 0.8f));
        Outline(new Rect(cx - 0.5f * w, cy - 0.5f * w, w, w), GameGold);
    }

    // From a cell to the picture of the planet.
    Vector2 OnPlanet(Rect map, long x, long y)
    {
        double across = ((x + 0.5) * WalkCell / UnitsPerView - planetMapLeft) / PlanetScale, up = (y + 0.5) * WalkCell / (double)UnitsPerView / (2.0 * LatitudeSpan);
        across -= System.Math.Floor(across);
        return new Vector2(map.x + (float)across * map.width, map.yMax - (float)up * map.height);
    }

    // Over the window, which waits: the whole planet and where one is.
    void DrawPlanetMap(Rect r)
    {
        if (planetMap == null) return;
        DrawRect(r, new Color(GameInk.r, GameInk.g, GameInk.b, 0.88f));
        var map = new Rect(r.x + 6f, r.center.y - 0.25f * (r.width - 12f), r.width - 12f, 0.5f * (r.width - 12f));
        GUI.DrawTexture(map, planetMap);
        Outline(map, GameLine);
        double viewsX = (WalkX + 0.5) * WalkCell / UnitsPerView, viewsY = (WalkY + 0.5) * WalkCell / (double)UnitsPerView;
        double across = (viewsX - planetMapLeft) / PlanetScale, up = viewsY / (2.0 * LatitudeSpan);
        across -= System.Math.Floor(across);
        float cx = map.x + (float)across * map.width, cy = map.yMax - (float)up * map.height;
        Outline(new Rect(cx - 7f, cy - 7f, 14f, 14f), new Color(0f, 0f, 0f, 0.8f));
        Outline(new Rect(cx - 6f, cy - 6f, 12f, 12f), GameGold);
        DrawRect(new Rect(cx - 1f, cy - 1f, 2f, 2f), GameGold);
        Tell(new Rect(map.x, map.yMax + 8f, map.width, 20f), $"Estás aquí: latitud {LatitudeName((float)(viewsY - LatitudeSpan))}", gameText, Color.white);
    }

    string GameSummary() => $"screen: {screenNow}" + (GameOn ? $", {HardNames[gamePlays]}" : "") + $"; the planet of the map: {(planetMap == null ? "not made" : $"{planetMapMs:0} ms")}; {GameMapSummary()}";
}
