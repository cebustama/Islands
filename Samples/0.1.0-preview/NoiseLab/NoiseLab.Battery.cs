using System.Collections.Generic;
using UnityEngine;

// Battery (2026-12-20): a list of tests read from JSON; each one opens its map and its picture, plays its sliders and is recorded
// (NoiseLab.Record), one after another, without a hand on the app.
//
// {
//   "name": "chile-fields",
//   "code": "NL1;…",                      the map of every test that has no code of its own (a whole code)
//   "tests": [
//     { "name": "aspect-38n",
//       "set": "x=14.621;y=2.879;as=0",   keys of the code that this test changes (also x and y: the window)
//       "colour": "Ground",               as the Colour button names them; empty = Ground
//       "scale": "4.9 km",                as the Open buttons name them ("1.2 km", "78 km", "x4"…); empty = 4.9 km
//       "signs": "large",                 off, small, large; empty = off
//       "walk": "40,-12;rest 60;-40,12",  at 305 m: Walk on, and so many cells east and north on foot, a picture per step (no play then); then what follows,
//                                         rest = so many minutes of the world's (with body); idle = so many ticks of Idle, of half a second each
//       "body": true, "time": "60", "date": "355", "seasons": "1",   on foot; empty = no body, the hour still, 21 March and no seasons
//       "hand": true,                     on foot: as by hand: once spent the way is given up, and resting ends when it gets too hot or cold; false = it goes on, as told
//       "adventure": "3",                 at 305 m: that adventure of the map (and as by hand); its place, date and hour instead of the test's; "0" = its rules, where and when the test says
//       "goal": "300", "cold": "1", "warmth": "30",   the sliders of that name, empty = 300 (none in adventure 0), 1 and 0; a part of a walk can be goal: to the goal of the adventure, by the way found, and after it next: on to another
//       "start": "coast",                 surprise, anywhere, coast, summit, shelter, valley, rapid or here: where the adventure begins; empty = anywhere
//       "stops": "cold=35;sun",  what stops Idle: those named, and no other (NoiseLab.Sections); empty = as the app opens
//       "moonfoam": "0", "glints": "0", "flecks": "0", "driftwood": "0",  the sliders of that name; empty = as the app opens
//       "animals": "on", "hunt": true,   on foot: guanacos, and a herd near the start instead of a goal (hunt also puts them on); empty = none, and nothing goes dark
//       "dark": "0.5", "remembers": "4", "traces": true, "gait": "sneak", "torch": true,   the sliders Darkness and Remembers, My traces, how one goes, the torch; parts of a walk can be
//       "hard": "gentle", "near": "2",    how the animals are (gentle, normal, hard) and how many times larger the window is drawn (1, 2, 4); empty = normal, 1
//                                         look: on the nearest guanaco, what it gets of one, on or off; throw: a stone at the nearest one; track N: the program that has to find them by their signs
//                                         hunt N: the program that hunts, so many steps at most; creep N: the same, that does not run after a hit; gait run; torch: on or off; stone 6,2: thrown so many cells east and north
//       "fireheat": "60", "log": "off",   on foot: Fire heat, empty = as the app opens; no log of the test (empty = one, beside its pictures)
//       "current": "x2",                  on foot: how much the current of a river counts: off, x1, x2; empty = x1
//       "foot": true,                     at 305 m: Walk on, standing, and its plays run there
//       "hour": "22", "moon": "14.5", "tides": "1", "swing": "1", "breeze": "1", "water": "1",   the sliders of that name; empty = as the app opens
//       "heat": true, "fires": "1,0;-14,12", "lava": "8,0",   on foot: the button Heat; fires, and pools of lava, so many cells east and north
//       "height": "levels,text",          on foot: which of lines, tint, levels, shade, text are on; empty = levels and text; "none" = none
//       "play": [ { "slider": "Aspect", "from": 0, "to": 0.75, "steps": 15 } ] }   from = to: the whole slider; steps 0: as by hand
//   ]
// }
//
// - A test with no play is kept as one picture. Several plays go one after another; each slider stays where its play ended.
// - Where it is read: the clipboard, if it holds JSON; if not, <outputs>/battery.json (on a phone, pushed there with adb).
// - What it leaves: <outputs>/<date>/<battery>_<time>/ with a folder of pictures and, in the editor, a video per play
//   (<version>_<nn>-<test>_<slider>), battery.json as it was read and battery.txt with what each test gave.
// - It only does what a hand would: ApplyCode, the Colour and Signs buttons, Open, play. Not in the code nor in the checks.
public partial class NoiseLab
{
    [System.Serializable] sealed class BatteryFile { public string name, code; public BatteryTest[] tests; }
    [System.Serializable] sealed class BatteryTest { public string name, code, set, colour, scale, signs, walk, current, hour, moon, tides, swing, breeze, water, fires, lava, height, time, date, seasons, adventure, fireheat, log, goal, cold, warmth, start, flecks, driftwood, moonfoam, glints, stops, animals, gait, dark, remembers, near, hard, place; public bool hunt, story, torch, traces, foot, heat, body, hand; public BatteryPlay[] play; }
    [System.Serializable] sealed class BatteryPlay { public string slider; public float from, to; public int steps; }

    BatteryFile battery;              // the one running, null = none
    string batteryDir, batteryStatus = "";
    int batteryTest, batteryPlay, batteryPhase, batteryWait;
    float batteryAskedAt;
    bool batteryHand, batteryKeepLog;
    bool BatteryWaits => battery != null && batteryHand && bodyOn && body.spent && !BodyRule.Out(body) && !AdventureOver; // for the strength to come back, or to drown
    readonly Queue<string> batteryLegs = new Queue<string>(); // of the walk, those to come
    readonly List<string> batteryLines = new List<string>();
    static readonly string[] SignNames = { "off", "small", "large" };

    // The play a battery asks of a slider (NoiseLab.Play takes it when that slider is drawn).
    string playAsk;
    float playAskFrom, playAskTo;
    int playAskSteps;

    void BatteryButton()
    {
        if (GUILayout.Button(new GUIContent(battery != null ? "Stop battery" : "Run battery",
                "Runs a list of tests written in JSON, recording each play: the JSON in the clipboard or, if there is none, NoiseLab-outputs/battery.json. " +
                "Each test opens its map and its picture and plays its sliders; the pictures and the videos go to NoiseLab-outputs/<date>/<battery>_<time>."),
                GUILayout.Height(40f)))
        {
            if (battery != null) EndBattery("stopped by hand");
            else testStatus = StartBattery();
        }
    }

    // onlyFile: the editor bridge asks for the file, whatever the clipboard holds.
    string StartBattery(bool onlyFile = false)
    {
        string text = onlyFile ? null : GUIUtility.systemCopyBuffer, from = "the clipboard";
        if (text == null || !text.TrimStart().StartsWith("{"))
        {
            string path = System.IO.Path.Combine(OutputsDir(), "battery.json");
            if (!System.IO.File.Exists(path)) return $"Run battery: no JSON in the clipboard and no file\n{path}";
            try { text = System.IO.File.ReadAllText(path); } catch (System.Exception e) { return $"Run battery: {e.Message}"; }
            from = path;
        }
        BatteryFile read;
        try { read = JsonUtility.FromJson<BatteryFile>(text); } catch (System.Exception e) { return $"Run battery: the JSON of {from} is not read: {e.Message}"; }
        if (read == null || read.tests == null || read.tests.Length == 0) return $"Run battery: no tests in the JSON of {from}.";
        var now = System.DateTime.Now;
        string name = string.IsNullOrEmpty(read.name) ? "battery" : Slug(read.name);
        batteryDir = System.IO.Path.Combine(OutputsDir(), now.ToString("yyyy-MM-dd"), $"{name}_{now:HHmmss}");
        try
        {
            System.IO.Directory.CreateDirectory(batteryDir);
            System.IO.File.WriteAllText(System.IO.Path.Combine(batteryDir, "battery.json"), text);
        }
        catch (System.Exception e) { return $"Run battery: {e.Message}"; }
        GoToTools(); // NoiseLab.Game
        battery = read;
        batteryKeepLog = traceOn;
        TraceClose("a battery");
        batteryTest = batteryPlay = batteryPhase = 0;
        batteryLines.Clear();
        batteryLines.Add($"app: {Application.productName} {Application.version}");
        batteryLines.Add($"battery: {read.name}, {read.tests.Length} tests, read from {from}, {now:yyyy-MM-dd HH:mm:ss}");
        return $"Battery {read.name}: {read.tests.Length} tests, to\n{batteryDir}";
    }

    void EndBattery(string why)
    {
        if (battery == null) return;
        TraceClose("the battery ended");
        traceOn = batteryKeepLog;
        batteryLines.Add(why == null ? "done" : "ended: " + why);
        try { System.IO.File.WriteAllLines(System.IO.Path.Combine(batteryDir, "battery.txt"), batteryLines); }
        catch (System.Exception e) { Debug.LogWarning($"[NoiseLab] battery.txt not saved: {e.Message}"); }
        batteryStatus = testStatus = (why == null ? $"Battery {battery.name} done" : $"Battery {battery.name} ended ({why})") + $":\n{batteryDir}";
        Debug.Log($"[NoiseLab] {batteryStatus}\n{string.Join("\n", batteryLines)}");
        battery = null;
        stopsRead = false; // those of this device again
        playAsk = null;
        recordFolder = recordName = null;
    }

    // A code with some of its keys changed: "x=1;as=0" over "NL1;…;x=5;…".
    static string CodeWith(string code, string set)
    {
        if (string.IsNullOrWhiteSpace(set)) return code;
        var parts = new List<string>(code.Replace("\n", "").Replace("\r", "").Split(';'));
        foreach (string change in set.Split(';'))
        {
            int eq = change.IndexOf('=');
            if (eq <= 0) continue;
            string key = change.Substring(0, eq).Trim() + "=";
            int at = parts.FindIndex(p => p.TrimStart().StartsWith(key));
            if (at >= 0) parts[at] = change.Trim(); else parts.Add(change.Trim());
        }
        return string.Join(";", parts);
    }

    static bool ScaleCalled(string name, out float scale)
    {
        string Plain(string s) => s.Replace(" ", "").Replace("×", "x").ToLowerInvariant();
        foreach (float s in Scales)
            if (s != 1f && Plain(ScaleName(s)) == Plain(name)) { scale = s; return true; }
        scale = 0f;
        return false;
    }

    // The controls that are not in the code, all of them: what a test does not name is as the app opens.
    string BatteryControls(BatteryTest test)
    {
        string wrong = null;
        float Of(string text, float none, string name)
        {
            if (string.IsNullOrWhiteSpace(text)) return none;
            if (float.TryParse(text.Trim(), System.Globalization.NumberStyles.Float, Inv, out float value)) return value;
            wrong = $"{name} is a number, not {text}";
            return none;
        }
        walkHour = Mathf.Clamp(Of(test.hour, 12f, "hour"), 0f, 24f);
        moonDay = Mathf.Clamp(Of(test.moon, 0f, "moon"), 0f, 29.5f);
        tides = Mathf.Clamp(Of(test.tides, 1f, "tides"), 0f, 2f);
        airSwing = Mathf.Clamp(Of(test.swing, 1f, "swing"), 0f, 2f);
        breeze = Mathf.Clamp(Of(test.breeze, 1f, "breeze"), 0f, 2f);
        water = Mathf.Clamp01(Of(test.water, 1f, "water"));
        walkTime = Mathf.Clamp(Of(test.time, 0f, "time"), 0f, 60f);
        yearDay = Mathf.Clamp(Of(test.date, 80f, "date"), 1f, 365f);
        seasons = Mathf.Clamp(Of(test.seasons, string.IsNullOrWhiteSpace(test.date) && !(test.play != null && System.Array.Exists(test.play, p => p.slider == "Date")) ? 0f : 1f, "seasons"), 0f, 2f);
        fireWarms = Mathf.Clamp(Of(test.fireheat, (float)HeatRule.FireWarms, "fireheat"), 0f, 60f);
        goalMetres = Mathf.Clamp(Of(test.goal, (test.adventure ?? "").Trim() == "0" ? 0f : 300f, "goal"), 0f, 600f);
        coldBites = Mathf.Clamp(Of(test.cold, 1f, "cold"), 0f, 4f);
        warmth = Mathf.Clamp(Of(test.warmth, 0f, "warmth"), 0f, 60f);
        startKind = string.IsNullOrWhiteSpace(test.start) ? StartAnywhere : System.Array.IndexOf(StartNames, test.start.Trim().ToLowerInvariant());
        if (startKind < 0) { startKind = StartAnywhere; wrong = $"start is one of {string.Join(", ", StartNames)}, not {test.start}"; }
        flecks = Mathf.Clamp01(Of(test.flecks, 0.5f, "flecks"));
        driftwood = Mathf.Clamp01(Of(test.driftwood, 0.5f, "driftwood"));
        moonFoam = Mathf.Clamp01(Of(test.moonfoam, 0.7f, "moonfoam"));
        glints = Mathf.Clamp01(Of(test.glints, 0.5f, "glints"));
        ReadStops(string.IsNullOrWhiteSpace(test.stops) ? StopsOpen : test.stops);
        driftClock = 0.0;
        idleOn = false;
        idleTicks = 0;
        DropTheGoal();
        bodyOn = test.body;
        batteryHand = test.hand || !string.IsNullOrWhiteSpace(test.adventure);
        adventure = false;
        hunting = test.hunt; // NoiseLab.Hunt
        storyOn = test.story; // NoiseLab.Story
        animalsOn = hunting || storyOn || (test.animals ?? "").Trim() == "on";
        darkness = Mathf.Clamp01(Of(test.dark, 0.5f, "dark"));
        sensesOn = animalsOn || !string.IsNullOrWhiteSpace(test.dark);
        remembers = Mathf.Clamp(Of(test.remembers, 4f, "remembers"), 0f, 12f);
        showNoise = showSmell = test.traces;
        animalKeen = string.IsNullOrWhiteSpace(test.hard) ? 1 : System.Array.IndexOf(HardNames, test.hard.Trim());
        if (animalKeen < 0) { animalKeen = 1; wrong = $"hard is one of {string.Join(", ", HardNames)}, not {test.hard}"; }
        float nears = Of(test.near, 1f, "near");
        walkNear = nears == 0.5f ? 0 : (int)nears;
        if (walkNear != 0 && walkNear != 1 && walkNear != 2 && walkNear != 4) { walkNear = 1; wrong = $"near is 0.5, 1, 2 or 4, not {test.near}"; }
        torchOn = test.torch;
        groundView = ViewSigns;
        int goes = string.IsNullOrWhiteSpace(test.gait) ? SenseRule.Walk : System.Array.IndexOf(SenseRule.GaitNames, test.gait.Trim());
        if (goes < SenseRule.Sneak) { goes = SenseRule.Walk; wrong = $"gait is sneak, walk or run, not {test.gait}"; }
        gait = (byte)goes;
        hunterSteps = 0;
        ClearAnimals();
        adventureCause = null;
        drownTicks = adventureAsked = 0;
        body = Body.Fresh;
        walkEffort = BodyRule.Still;
        walkWorld = restLeft = 0.0;
        restMode = 0;
        batteryLegs.Clear();
        heatShown = test.heat;
        heatSources.Clear();
        string high = string.IsNullOrWhiteSpace(test.height) ? "levels,text" : test.height.ToLowerInvariant();
        heightLines = high.Contains("lines");
        heightTint = high.Contains("tint") && !heatShown;
        heightLevels = high.Contains("levels");
        heightShade = high.Contains("shade");
        heightText = high.Contains("text");
        return wrong;
    }

    bool BatterySources(BatteryTest test)
    {
        void Add(string list, bool lava)
        {
            foreach (string pair in (list ?? "").Split(';'))
            {
                string[] by = pair.Split(',');
                if (by.Length != 2 || !int.TryParse(by[0].Trim(), out int east) || !int.TryParse(by[1].Trim(), out int north)) continue;
                if (lava) LavaPool(WalkX + east, WalkY + north);
                else heatSources.Add((WalkX + east, WalkY + north, false));
            }
        }
        Add(test.fires, false);
        Add(test.lava, true);
        return heatSources.Count > 0;
    }

    static readonly string[] NearLegs = { "0.5", "1", "2", "4" }, ViewLegs = { "signs", "plain", "mixed" }; // as ViewSigns and the others

    static bool IdleLeg(string leg, out int ticks)
    {
        ticks = 0;
        return leg.Trim().StartsWith("idle") && int.TryParse(leg.Trim().Substring(4).Trim(), out ticks) && ticks > 0;
    }

    // Of the animals: hunt 60, gait run, torch, stone 6,2. does: it is done now, and not only read.
    bool SenseLeg(string leg, bool does)
    {
        leg = leg.Trim();
        if (leg == "torch") { if (does) SetTorch(!torchOn); return true; }
        if (leg == "take") { if (does) Take(); return true; } // NoiseLab.Items
        if (leg.StartsWith("hold ")) { int kind = System.Array.FindIndex(Items, i => i.name == leg.Substring(5).Trim()); if (kind >= 0 && does) held = (byte)kind; return kind >= 0; }
        if (leg == "to stone" || leg == "to stick" || leg == "to gravel") { if (does) GoToItem(leg.Substring(3)); return true; }
        if (leg == "fire") { if (does) LightFire(); return true; } // NoiseLab.Wood
        if (leg == "feed") { if (does) FeedFire(); return true; }
        if (leg == "load") { if (does) FeedFire(true); return true; }
        if (leg == "condors") { if (does) { for (int far = 0; far < 30; far++) { while (CondorLook()) { } if (condorsFar.Exists(p => MetresTo(p.x, p.y) < CondorsFrom)) break; StandOn(WalkX + 4 * WalkN, WalkY); } viewStale = bigDirty = true; batteryWait = 60; } return true; } // NoiseLab.Condors: to where some can be seen from afar
        if (leg == "on fire") { if (does && campfires.Count > 0) { StandOn(campfires[0].x, campfires[0].y); viewStale = bigDirty = true; if (rec != null) { playValue = walkSteps; recordWant = true; } } return true; } // NoiseLab.Act
        if (leg == "climb") { if (does) GoToTop(); return true; }
        if (leg.StartsWith("near ")) { int near = System.Array.IndexOf(NearLegs, leg.Substring(5).Trim()); if (near >= 0 && does) { walkNear = near == 3 ? 4 : near; bigDirty = true; if (rec != null) { playValue = walkSteps; recordWant = true; } } return near >= 0; } // NoiseLab.Far
        if (leg == "to steep") { if (does) ToSteep(); return true; } // NoiseLab.Slope
        if (leg == "straight") { if (does) WalkOneStep(straightX, straightY); return true; }
        if (leg == "throw on fire") { if (does && campfires.Count > 0) Throw(campfires[0].x, campfires[0].y); return true; }
        if (leg == "to steep top") { if (does) ToSteepAt(true); return true; }
        if (leg == "straight down") { if (does) WalkOneStep(-straightX, -straightY); return true; }
        if (leg == "roll stone" || leg == "roll rock") { if (does) ThrowToRoll(leg == "roll rock" ? Rock : Stone); return true; } // NoiseLab.Roll
        if (leg == "slopes") { if (does) batteryLines.Add("  " + SlopeSurvey()); return true; } // NoiseLab.Slope
        if (leg.StartsWith("view ")) { int view = System.Array.IndexOf(ViewLegs, leg.Substring(5).Trim()); if (view >= 0 && does) { groundView = view; cellGlyphs = GameGlyphs; bigDirty = true; if (rec != null) { playValue = walkSteps; recordWant = true; } } return view >= 0; } // NoiseLab.Near
        if (leg == "sit") { if (does) { Sit(!sitting); if (rec != null) { playValue = walkSteps; recordWant = true; } } return true; } // NoiseLab.Rest
        if (leg == "strike") { if (does) Strike(); return true; } // NoiseLab.Equip
        if (leg.StartsWith("right ") || leg.StartsWith("left ")) { int kind = System.Array.FindIndex(Items, i => i.name == leg.Substring(leg.IndexOf(' ') + 1).Trim()); if (kind >= 0 && does) Hold(leg[0] == 'l' ? 0 : 1, (byte)kind); return kind >= 0; }
        if (leg.StartsWith("wet ")) // into the nearest water within reach
        {
            int kind = System.Array.FindIndex(Items, i => i.name == leg.Substring(4).Trim());
            if (kind < 0 || !does) return kind >= 0;
            has[kind] = System.Math.Max(has[kind], 1);
            held = (byte)kind;
            long bx = 0, by = 0, best = 122;
            for (int j = -11; j <= 11; j++) for (int i = -11; i <= 11; i++)
            {
                long d = i * i + j * j;
                if (d < 4 || d >= best || !FootAt(WalkX + i, WalkY + j, out Foot f) || f.type > CellJob.Shallow) continue;
                best = d;
                bx = WalkX + i;
                by = WalkY + j;
            }
            if (best < 122) Throw(bx, by);
            return true;
        }
        if (leg == "meet") { if (does && Nearest(a => true) is Animal met) { met.x = WalkX + 1; met.y = WalkY; } return true; } // the nearest one, put beside: only for a battery
        if (leg == "downwind") // of the nearest place, some 40 m
        {
            if (!does || places.Count == 0) return true;
            Place near = places[0];
            foreach (Place p in places) if (MetresTo(p.x, p.y) < MetresTo(near.x, near.y)) near = p;
            double u = System.Math.Max(0.1, System.Math.Sqrt(windX * windX + windY * windY));
            StandOn(near.x + (long)System.Math.Round(34.0 * windX / u), near.y + (long)System.Math.Round(34.0 * windY / u));
            batteryWait = 60; // its window
            return true;
        }
        if (leg == "to place") { if (does) GoToPlace(); return true; } // NoiseLab.Places
        if (leg.StartsWith("give ")) { int kind = System.Array.FindIndex(Items, i => i.name == leg.Substring(5).Trim()); if (kind >= 0 && does) has[kind] = Items[kind].most; return kind >= 0; }
        if (leg == "aim") { if (does) { throwing = !throwing; bigDirty = true; if (rec != null) { playValue = walkSteps; recordWant = true; } } return true; } // the reach of the stone, on or off
        if (leg.StartsWith("gait "))
        {
            int goes = System.Array.IndexOf(SenseRule.GaitNames, leg.Substring(5).Trim());
            if (goes >= SenseRule.Sneak && does) { gait = (byte)goes; gaitTold = showNoise; bigDirty = true; if (rec != null) { playValue = walkSteps; recordWant = true; } }
            return goes >= SenseRule.Sneak;
        }
        if (leg == "throw") { if (does && Nearest(a => !a.touched) is Animal aimed) Throw(aimed.x, aimed.y); return true; } // at the nearest one, from wherever
        if (leg == "look") { if (does) { looked = looked == null ? Nearest(a => true) : null; bigDirty = true; if (rec != null) { playValue = walkSteps; recordWant = true; } } return true; } // NoiseLab.Insight
        if (leg.StartsWith("track ") && int.TryParse(leg.Substring(6).Trim(), out int turns)) { if (does) { hunterSteps = turns; hunterTracks = true; hunterCreeps = false; trackTurn = 0; } return turns > 0; } // NoiseLab.Tracks
        bool creeps = leg.StartsWith("creep ");
        if ((creeps || leg.StartsWith("hunt ")) && int.TryParse(leg.Substring(5).Trim(), out int steps)) { if (does) { hunterSteps = steps; hunterCreeps = creeps; hunterTracks = false; } return steps > 0; }
        if (!leg.StartsWith("stone ") || !WalkLeg(leg.Substring(6), out int east, out int north, out double rests) || rests > 0.0) return false;
        if (does) Throw(WalkX + east, WalkY + north);
        return true;
    }

    // A part of a walk: "40,-12" or "rest 60".
    static bool WalkLeg(string leg, out int east, out int north, out double rests)
    {
        east = north = 0;
        rests = 0.0;
        leg = leg.Trim();
        if (leg.StartsWith("rest")) return double.TryParse(leg.Substring(4).Trim(), System.Globalization.NumberStyles.Float, Inv, out rests) && rests > 0.0;
        string[] by = leg.Split(',');
        return by.Length == 2 && int.TryParse(by[0].Trim(), out east) && int.TryParse(by[1].Trim(), out north);
    }

    // Update, after the pictures and before the recording's step.
    void BatteryStep()
    {
        if (battery == null) return;
        if (batteryWait > 0) { batteryWait--; return; }
        if (batteryTest >= battery.tests.Length) { if (RecordingIdle) EndBattery(null); return; }
        BatteryTest test = battery.tests[batteryTest];
        string testName = string.IsNullOrEmpty(test.name) ? $"test{batteryTest + 1}" : Slug(test.name);
        string head = $"{batteryTest + 1:00} {testName}";
        void Skip(string why)
        {
            batteryLines.Add($"{head}: NOT RUN, {why}");
            batteryTest++;
            batteryPlay = batteryPhase = 0;
        }
        recordStatus = $"Battery {battery.name}: {batteryTest + 1} of {battery.tests.Length}, {testName}";
        switch (batteryPhase)
        {
            case 0: // the map
            {
                if (!RecordingIdle) return;
                string code = string.IsNullOrWhiteSpace(test.code) ? battery.code : test.code;
                if (string.IsNullOrWhiteSpace(code)) { Skip("no code, in the test nor in the battery"); return; }
                BigColour colour = BigColour.Ground;
                if (!string.IsNullOrEmpty(test.colour))
                {
                    int c = System.Array.FindIndex(BigColourNames, n => string.Equals(n, test.colour.Trim(), System.StringComparison.OrdinalIgnoreCase));
                    if (c < 0) { Skip($"no colour called {test.colour} ({string.Join(", ", BigColourNames)})"); return; }
                    colour = (BigColour)c;
                }
                int signs = string.IsNullOrEmpty(test.signs) ? 0 : System.Array.IndexOf(SignNames, test.signs.Trim().ToLowerInvariant());
                if (signs < 0) { Skip($"signs is off, small or large, not {test.signs}"); return; }
                if (!ScaleCalled(string.IsNullOrEmpty(test.scale) ? ScaleName(CloseScale) : test.scale, out _)) { Skip($"no picture called {test.scale}"); return; }
                if (bigPicture != null) { Destroy(bigPicture); bigPicture = null; bigDirty = false; viewStale = false; }
                playing = null;
                string error = ApplyCode(CodeWith(code, test.set));
                if (error != null) { Skip("the code is not read: " + error); return; }
                bigColour = colour;
                cellGlyphs = signs;
                TraceClose("the next test");
                traceOn = (test.log ?? "").Trim().ToLowerInvariant() != "off";
                traceTest = $"{batteryTest + 1:00}-{testName}";
                WalkReset();
                walking = test.foot || !string.IsNullOrWhiteSpace(test.walk) || !string.IsNullOrWhiteSpace(test.adventure);
                string wrong = BatteryControls(test);
                if (wrong != null) { Skip(wrong); return; }
                walkCurrent = System.Array.IndexOf(CurrentNames, (test.current ?? "").Trim()); // step 5d
                if (walkCurrent < 0) walkCurrent = 1;
                walkGoing = false;
                dirty = true;
                batteryPhase = 1;
                return;
            }
            case 1: // the picture, once the view is the one of the code
            {
                if (dirty) return;
                ScaleCalled(string.IsNullOrEmpty(test.scale) ? ScaleName(CloseScale) : test.scale, out float scale);
                MakeBigPicture(scale);
                if (bigPicture == null) { Skip("the picture could not be opened"); return; }
                if (WalkOn && int.TryParse(test.adventure, out int number)) { StartAdventure(number); MakeBigPicture(scale); bigDirty = false; }
                if (WalkOn && BatterySources(test)) MakeBigPicture(scale);
                if (WalkOn && !string.IsNullOrEmpty(test.place)) // NoiseLab.Places
                {
                    if (test.place == "survey") { batteryLines.Add($"{head}: {PlaceSurvey()}"); batteryTest++; batteryPlay = batteryPhase = 0; return; }
                    int machine = System.Array.FindIndex(Machines, m => m.name == test.place.Trim());
                    if (machine < 0) { Skip($"no place called {test.place}"); return; }
                    ForgetPlaces();
                    animalsHeld = false;
                    bool near = StandNearPlace(machine, true, 0, 9, FloorDiv(WalkX, WalkN), FloorDiv(WalkY, WalkN)) || StandNearAny(machine);
                    MakeBigPicture(scale);
                    batteryLines.Add($"  place: {(near ? "found" : "NOT found")}, {placeLooked} tiles looked at; {PlaceSummary()}");
                }
                batteryLines.Add($"{head}: {BigColourNames[(int)bigColour]} {ScaleName(bigScale)}" + (bigScale != scale ? $" (asked for {ScaleName(scale)}: not available with this map)" : ""));
                batteryLines.Add("  code: " + BuildCode());
                batteryPlay = 0;
                batteryPhase = 2;
                batteryWait = 2; // drawn once, so that its sliders exist
                return;
            }
            case 2: // ask for the next play, or keep one picture
            {
                if (bigPicture == null) { EndBattery("the picture was closed"); return; }
                if (!RecordingIdle || bigDirty) return;
                recordFolder = batteryDir;
                if (!string.IsNullOrWhiteSpace(test.walk)) // on foot: a picture per step
                {
                    if (batteryPlay > 0) { batteryPhase = 4; return; }
                    batteryPlay = 1;
                    bool read = WalkOn;
                    foreach (string leg in test.walk.Split(';')) { read &= leg.Trim() == "goal" || leg.Trim() == "next" ? goalSet || storyOn || hunting : SenseLeg(leg, false) || IdleLeg(leg, out _) || WalkLeg(leg, out _, out _, out double rests) && (rests <= 0.0 || bodyOn); batteryLegs.Enqueue(leg); }
                    if (!read)
                    {
                        batteryLegs.Clear();
                        batteryLines.Add($"  walk {test.walk}: NOT RUN, " + (WalkOn ? "each part is two whole numbers, cells east and north, or rest and its minutes (with body), or goal (in an adventure that has one)" : "walking is only in Ground at 305 m"));
                        return;
                    }
                    recordName = $"{Application.version}_{batteryTest + 1:00}-{testName}_walk";
                    walkSteps = 0;
                    walkSeconds = 0.0;
                    walkDriftX = walkDriftY = 0.0;
                    playValue = 0f;
                    StartRecording("Step", 0f, 0f, "0");
                    batteryPhase = 5;
                    return;
                }
                if (test.play == null || test.play.Length == 0)
                {
                    recordName = $"{Application.version}_{batteryTest + 1:00}-{testName}";
                    StartRecording(null, 0f, 0f, "0");
                    batteryPhase = 4;
                    return;
                }
                if (batteryPlay >= test.play.Length) { batteryPhase = 4; return; }
                BatteryPlay p = test.play[batteryPlay];
                if (string.IsNullOrWhiteSpace(p.slider)) { batteryLines.Add($"  play {batteryPlay + 1}: NOT RUN, no slider named"); batteryPlay++; return; }
                recordName = $"{Application.version}_{batteryTest + 1:00}-{testName}_{Slug(p.slider)}";
                playAsk = p.slider.Trim();
                playAskFrom = p.from;
                playAskTo = p.to;
                playAskSteps = p.steps;
                batteryAskedAt = Time.unscaledTime;
                batteryPhase = 3;
                return;
            }
            case 3: // the play
            {
                BatteryPlay p = test.play[batteryPlay];
                if (playAsk != null)
                {
                    if (Time.unscaledTime - batteryAskedAt < 3f) return;
                    playAsk = null;
                    batteryLines.Add($"  play {batteryPlay + 1}: NOT RUN, no slider called {p.slider} beside this picture");
                }
                else
                {
                    if (playing != null || !RecordingIdle || bigDirty) return;
                    batteryLines.Add($"  play {batteryPlay + 1}: {p.slider}, {recordName}" + (CellsShown ? $"\n  at its first value: {recordFirst}\n  at its last value: {CellSummary()}" : ""));
                }
                batteryPlay++;
                batteryPhase = 2;
                return;
            }
            case 5: // the walk
            {
                if (walkGoing || Tumbling || Rolling || storyLooking || restLeft > 0.0 || BatteryWaits || bigDirty || recordWant) return;
                if (goalLegs.Count > 0 && bigPicture != null)
                {
                    (long x, long y) to = goalLegs.Dequeue();
                    walkToX = WalkX + EastOf(WalkX, to.x);
                    walkToY = to.y;
                    walkGoing = true;
                    walkLeft = 256;
                    return;
                }
                if (idleTicks > 0)
                {
                    int here = WalkWindowReady && !BodyStops ? WalkerCell : -1;
                    if (here >= 0) { idleTicks--; IdleTick(here, IdleEvery * idleSpeed); return; }
                    idleTicks = 0;
                }
                if (hunterSteps > 0) { if (hunterTracks) TrackerStep(); else HunterStep(); return; }
                if (batteryLegs.Count > 0 && bigPicture != null)
                {
                    if (SenseLeg(batteryLegs.Peek(), true)) { batteryLegs.Dequeue(); return; }
                    if (IdleLeg(batteryLegs.Peek(), out int ticks)) { batteryLegs.Dequeue(); idleTicks = ticks; return; }
                    if (batteryLegs.Peek().Trim() == "goal") { batteryLegs.Dequeue(); FollowGoal(); return; }
                    if (batteryLegs.Peek().Trim() == "next") { batteryLegs.Dequeue(); GoOn(); return; }
                    WalkLeg(batteryLegs.Dequeue(), out int east, out int north, out double rests);
                    restLeft = 60.0 * rests;
                    if (rests > 0.0) return;
                    walkToX = WalkX + east;
                    walkToY = WalkY + north;
                    walkGoing = true;
                    walkLeft = 64 + 4 * Mathf.Max(Mathf.Abs(east), Mathf.Abs(north));
                    return;
                }
                if (!RecordingIdle) return;
                batteryLines.Add($"  walk {test.walk}: {recordName}\n  {WalkSummary()}\n  {CellSummary()}");
                batteryPhase = 2;
                return;
            }
            default: // the next test
                if (!RecordingIdle) return;
                if (string.IsNullOrWhiteSpace(test.walk) && (test.play == null || test.play.Length == 0)) batteryLines.Add($"  one picture: {recordName}" + (CellsShown ? "\n  " + CellSummary() : ""));
                batteryTest++;
                batteryPlay = batteryPhase = 0;
                return;
        }
    }
}
