using System.IO;
using System.Text;
using UnityEngine;

// PL-14: what happened in a game, written down as it happens. Design: Documentation~/research/2026-12-22-telemetry-and-adventure.md.
//
// - One file per game (from Walk on to Walk off, or an adventure), one JSON object per line, given to the system at once: if the app
//   is closed or falls, what was written stays. Nothing leaves the device.
// - Where: <outputs>/partidas/<date>_<time>_<version>.jsonl; those of a battery, in the battery's folder.
// - Every line: n (its number), e (the event), t (real seconds), w (seconds of the world), hour, day, the cell, what is on it, the
//   whole body, and the heat by its parts: air + sun + snow + fire + wind + water = felt; + wet + work + clothes = feels.
// - It only reads: with Log off, or on, the map and the body are the same to the bit. But for t, two passes of a battery write the same.
// - Reading it: Documentation~/research/2026-12-22-telemetry-and-adventure/partida.py.
public partial class NoiseLab
{
    const int TraceVersion = 1, TracePassEvery = 5; // of the ticks standing still, one in so many is written; a change is always written

    bool traceOn = true, traceNew;
    GameLog trace; // the game being written, null = none
    string traceTest; // a battery's: what its file is called

    static readonly string[] TraceControlNames = { "Time", "Hour", "Date", "Moon", "Seasons", "Tides", "Swing", "Breeze", "Water", "Current", "Fire heat", "Body", "Goal", "Cold", "Warmth", "Start", "Idle" };
    const int TraceClock = 1, TraceClocks = 3; // Hour, Date and Moon also move by themselves

    sealed class GameLog
    {
        public StreamWriter file;
        public string path, mapKey, state;
        public float startAt;
        public int lines, passes, marks, errors;
        public long x, y;
        public bool spent, first; // first = the next field has no comma before it
        public double spentFor;   // seconds of the body unable to move
        public double[] controls, seen;
        public readonly StringBuilder line = new StringBuilder(1024);
        public readonly System.Diagnostics.Stopwatch cost = new System.Diagnostics.Stopwatch();
    }

    double[] TraceControls() => new double[] { walkTime, walkHour, yearDay, moonDay, seasons, tides, airSwing, breeze, water, walkCurrent, fireWarms, bodyOn ? 1.0 : 0.0, goalMetres, coldBites, warmth, startKind, idleOn ? idleSpeed : 0.0 };

    // ---- One line: TraceBegin, its own fields with TraceAdd, TraceEnd.

    static void TraceText(StringBuilder to, string text)
    {
        to.Append('"');
        foreach (char c in text)
            if (c == '"' || c == '\\') to.Append('\\').Append(c);
            else if (c == '\n') to.Append("\\n");
            else if (c < ' ') to.Append(' ');
            else to.Append(c);
        to.Append('"');
    }

    void TraceName(string name)
    {
        if (!trace.first) trace.line.Append(',');
        trace.first = false;
        trace.line.Append('"').Append(name).Append("\":");
    }

    void TraceAdd(string name, double value)
    {
        TraceName(name);
        trace.line.Append(double.IsNaN(value) || double.IsInfinity(value) ? "null" : value.ToString("0.####", Inv));
    }

    void TraceAdd(string name, string value) { TraceName(name); TraceText(trace.line, value ?? ""); }

    void TraceOpenObject(string name) { TraceName(name); trace.line.Append('{'); trace.first = true; }
    void TraceCloseObject() { trace.line.Append('}'); trace.first = false; }

    // k: the cell of the window it is about; under 0 = none.
    bool TraceBegin(string what, int k)
    {
        if (trace == null) return false;
        trace.cost.Start();
        trace.line.Clear().Append('{');
        trace.first = true;
        TraceAdd("n", trace.lines);
        TraceAdd("e", what);
        TraceAdd("t", Time.realtimeSinceStartup - trace.startAt);
        TraceAdd("w", walkWorld);
        TraceAdd("hour", walkHour);
        TraceAdd("day", yearDay);
        TraceAdd("x", WalkX);
        TraceAdd("y", WalkY);
        TraceAdd("body", body.celsius);
        TraceAdd("strength", body.strength);
        TraceAdd("most", BodyRule.Most(body));
        TraceAdd("wetness", body.wet);
        TraceAdd("awake", body.awake);
        TraceAdd("spent", body.spent ? 1 : 0);
        TraceAdd("effort", walkEffort);
        if (!WalkWindowReady || k < 0 || k >= walkMode.Length) return true;
        byte thing = cellThings != null ? cellThings[k] : CoverRule.None;
        TraceAdd("how", StepRule.Names[walkMode[k]]);
        TraceAdd("ground", CellNames[cellTypes[k]]);
        if (thing != CoverRule.None) TraceAdd("thing", KindNames[thing & CoverRule.KindBits]);
        if (RoofedAt(k)) TraceAdd("roof", 1);
        if (cellTypes[k] <= CellJob.Shallow && cellDepths[k] > 0f)
        {
            TraceAdd("depth", cellDepths[k]);
            TraceAdd("current", WalkSpeedAt(k));
            TraceAdd("waterC", WaterCelsius(k));
        }
        if (heatAdds == null || bigTemp == null || k >= heatAdds.Length) return true;
        HeatParts p = HeatPartsAt(k);
        double under = UnderAt(k);
        TraceOpenObject("heat");
        TraceAdd("air", p.air);
        TraceAdd("sun", p.sun);
        TraceAdd("snow", p.snow);
        TraceAdd("fire", p.fire);
        TraceAdd("wind", p.wind);
        TraceAdd("water", p.water);
        TraceAdd("felt", FeltAt(k));
        TraceAdd("wet", BodyRule.WetGives(body, under));
        TraceAdd("work", BodyRule.WorkGives(walkEffort, under));
        if (body.warmth > 0.0) TraceAdd("clothes", BodyRule.WarmthGives(body, FeltAt(k) + BodyRule.WetGives(body, under) + BodyRule.WorkGives(walkEffort, under), under));
        TraceAdd("feels", BodyRule.Feels(body, FeltAt(k), under, walkEffort));
        TraceCloseObject();
        return true;
    }

    void TraceEnd()
    {
        trace.line.Append('}');
        try { trace.file.WriteLine(trace.line.ToString()); }
        catch (System.Exception e) // a full disk must not stop a game
        {
            Debug.LogWarning($"[NoiseLab] the log of this game stops here: {e.Message}");
            try { trace.file.Dispose(); } catch (System.Exception) { }
            trace = null;
            traceOn = false;
            return;
        }
        trace.lines++;
        trace.cost.Stop();
    }

    // An event with one thing to say about it, or none.
    void TraceSay(string what, int k, string name = null, string says = null)
    {
        if (!TraceBegin(what, k)) return;
        if (name != null) TraceAdd(name, says);
        TraceEnd();
    }

    // ---- The game

    void TraceOpen()
    {
        try
        {
            string dir = battery != null ? batteryDir : Path.Combine(OutputsDir(), "partidas");
            string name = battery != null ? traceTest ?? "test" : $"{System.DateTime.Now:yyyy-MM-dd_HHmmss}_{Application.version}", path = Path.Combine(dir, name + ".jsonl");
            Directory.CreateDirectory(dir);
            for (int more = 2; File.Exists(path); more++) path = Path.Combine(dir, $"{name}_{more}.jsonl");
            trace = new GameLog { file = new StreamWriter(path, false, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" }, path = path, startAt = Time.realtimeSinceStartup };
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"[NoiseLab] this game is not logged: {e.Message}");
            trace = null;
            traceOn = false;
            return;
        }
        trace.mapKey = cellTileKey;
        trace.x = WalkX;
        trace.y = WalkY;
        trace.spent = body.spent;
        trace.controls = TraceControls();
        trace.seen = TraceControls();
        TraceBegin("start", WalkerCell);
        TraceAdd("format", TraceVersion);
        TraceAdd("app", $"{Application.productName} {Application.version}");
        TraceAdd("device", SystemInfo.deviceModel);
        TraceAdd("when", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", Inv));
        TraceAdd("metresPerCell", WalkMetres);
        if (battery != null) TraceAdd("battery", $"{battery.name}: {traceTest}");
        TraceAdd("mode", GameOn ? "game" : "tools"); // NoiseLab.Game
        if (GameOn)
        {
            TraceAdd("difficulty", HardNames[gamePlays]);
            TraceAdd("chosenHour", playHour); // NoiseLab.When: indexes of its lists; season and moon, 0 = any
            TraceAdd("chosenSeason", playSeason);
            TraceAdd("chosenMoon", playMoon);
        }
        if (adventure) TraceAdd("adventure", adventureNo);
        TraceAdd("animals", animalsOn ? 1 : 0); // NoiseLab.Animals
        if (hunting) TraceAdd("hunt", 1);
        if (animalsOn) TraceAdd("animalsAre", HardNames[animalKeen]);
        TraceAdd("near", FarOn ? 0.5 : Near); // NoiseLab.Near
        if (adventure)
        {
            TraceAdd("place", StartNames[adventureKind]);
            TraceAdd("startMs", adventureMs);
            TraceAdd("startTiles", startTiles);
            TraceAdd("startCold", startCold);
        }
        TraceGoal();
        TraceOpenObject("controls");
        for (int c = 0; c < TraceControlNames.Length; c++) TraceAdd(TraceControlNames[c], trace.controls[c]);
        TraceCloseObject();
        TraceAdd("code", BuildCode());
        TraceEnd();
    }

    void TraceGoal()
    {
        if (!goalSet) return;
        TraceOpenObject("goal");
        TraceAdd("x", goalX);
        TraceAdd("y", goalY);
        TraceAdd("straight", goalStraight);
        TraceAdd("way", goalWay);
        TraceAdd("climb", goalClimb);
        TraceAdd("wade", goalWade);
        TraceAdd("seconds", goalWaySeconds);
        TraceAdd("tried", goalTried);
        TraceAdd("before", goalsReached);
        TraceCloseObject();
    }

    void TraceClose(string why)
    {
        if (trace == null) return;
        TraceBegin("end", bigPicture != null && WalkOn ? WalkerCell : -1);
        TraceAdd("why", why);
        TraceAdd("steps", walkSteps);
        TraceAdd("metres", walkMetresGone);
        TraceAdd("onFoot", walkSeconds);
        TraceAdd("spentFor", trace.spentFor);
        TraceEnd();
        if (trace == null) return;
        try { trace.file.Dispose(); } catch (System.Exception) { }
        trace = null;
    }

    // Update, once the picture is the one of where one stands: begins and ends the file, and writes what no other place tells of.
    void TraceStep()
    {
        bool here = traceOn && WalkOn && bigPicture != null;
        if (trace != null && (!here || traceNew)) TraceClose(!traceOn ? "Log off" : traceNew ? "begun again" : "Walk off");
        if (!here || bigDirty || dirty || !WalkWindowReady) return;
        traceNew = false;
        if (trace == null) { TraceOpen(); return; }
        if (herdsToTell.Count > 0) TraceHerds(); // NoiseLab.Tracks
        if (trace.mapKey != cellTileKey) { trace.mapKey = cellTileKey; TraceSay("map", WalkerCell, "code", BuildCode()); }
        if (trace == null) return;
        if (trace.x != WalkX || trace.y != WalkY) // taken there without walking: the sliders of the place, another code
        {
            trace.x = WalkX;
            trace.y = WalkY;
            TraceSay("moved", WalkerCell);
        }
        TraceControlsMoved(false);
    }

    // A slider that is being dragged is written when it stops.
    void TraceControlsMoved(bool atOnce)
    {
        if (trace == null) return;
        double[] now = TraceControls();
        for (int c = 0; c < now.Length && trace != null; c++)
        {
            bool still = now[c] == trace.seen[c];
            trace.seen[c] = now[c];
            if (now[c] == trace.controls[c] || !still && !atOnce) continue;
            double was = trace.controls[c];
            trace.controls[c] = now[c];
            TraceBegin("control", WalkerCell);
            TraceAdd("name", TraceControlNames[c]);
            TraceAdd("from", was);
            TraceAdd("to", now[c]);
            TraceEnd();
        }
    }

    // The clock has moved by itself: that is not a hand on the slider.
    void TraceClockMoved()
    {
        if (trace == null) return;
        double[] now = TraceControls();
        for (int c = TraceClock; c < TraceClock + TraceClocks; c++) trace.controls[c] = trace.seen[c] = now[c];
    }

    // After a step: what it cost, and what the body made of it.
    void TraceWalked(int k, int ms, int carried, double rise)
    {
        if (trace == null) return;
        trace.x = WalkX;
        trace.y = WalkY;
        TraceBegin("step", k);
        TraceAdd("ms", ms);
        TraceAdd("rise", rise);
        if (gait != SenseRule.Walk) TraceAdd("gait", SenseRule.GaitNames[gait]);
        if (carried > 0) TraceAdd("carried", carried);
        TraceEnd();
        TraceBody(k);
    }

    // After some seconds without a step.
    void TraceStood(int k, double seconds, int carried)
    {
        if (trace == null) return;
        trace.x = WalkX;
        trace.y = WalkY;
        if (body.spent) trace.spentFor += seconds;
        if (trace.passes++ % TracePassEvery == 0 || carried > 0)
        {
            TraceBegin("stand", k);
            TraceAdd("seconds", seconds);
            TraceAdd("doing", restMode == 2 ? "asleep" : restMode == 1 || restLeft > 0.0 ? "resting" : body.spent ? "spent" : "standing");
            if (carried > 0) TraceAdd("carried", carried);
            TraceEnd();
        }
        TraceBody(k);
    }

    void TraceBody(int k)
    {
        if (trace == null || !bodyOn || heatAdds == null || k < 0 || k >= heatAdds.Length) return;
        if (body.spent != trace.spent)
        {
            trace.spent = body.spent;
            TraceSay(body.spent ? "spent" : "recovered", k);
            if (trace == null) return;
        }
        string state = BodyRule.State(body, BodyRule.Feels(body, FeltAt(k), UnderAt(k), walkEffort));
        if (state == trace.state) return;
        string was = trace.state;
        trace.state = state;
        if (was == null) return;
        TraceBegin("state", k);
        TraceAdd("from", was);
        TraceAdd("to", state);
        TraceEnd();
    }

    void TraceButtons()
    {
        traceOn = WideButton(traceOn, "Log", "Writes down everything that happens on foot, one line per event: steps, taps, the body, where the heat comes from, the sliders. One file per game in NoiseLab-outputs/partidas. It stays on this device and changes nothing of the game.");
        bool enabled = GUI.enabled;
        GUI.enabled = enabled && trace != null;
        if (GUILayout.Button(new GUIContent(trace != null && trace.marks > 0 ? $"Mark {trace.marks}" : "Mark", "Something odd just happened: the moment is marked in the log, to look for it afterwards."), GUILayout.MinWidth(90f), GUILayout.MaxWidth(170f), GUILayout.Height(30f)) && trace != null)
        {
            trace.marks++;
            TraceBegin("mark", WalkerCell);
            TraceAdd("mark", trace.marks);
            TraceAdd("note", walkNote);
            TraceEnd();
        }
        GUI.enabled = enabled;
    }

    string TraceSummary() => trace == null ? "log: " + (traceOn ? "waiting" : "off")
        : $"log: {trace.lines} lines, {(trace.lines > 0 ? 1000.0 * trace.cost.Elapsed.TotalMilliseconds / trace.lines : 0.0):0} µs each; {Path.GetFileName(trace.path)}";

    // Part of the heat check, with the window made: the parts of the heat against what is felt, over the window, and what a line costs.
    string TraceCheck()
    {
        MakeBigPicture(WalkScale); // with the fire and the lava of the check: what HeatPartsAt reads is of the last window made
        if (heatAdds == null || !WalkWindowReady || heatAdds.Length != walkMode.Length) return "\nlog: NOT CHECKED, no window";
        double worst = 0.0;
        for (int k = 0; k < heatAdds.Length; k += 7) worst = System.Math.Max(worst, System.Math.Abs(HeatPartsAt(k).Sum - FeltAt(k)));
        GameLog keep = trace;
        string path = Path.Combine(Application.temporaryCachePath, "trace-check.jsonl");
        try
        {
            trace = new GameLog { file = new StreamWriter(path, false, new UTF8Encoding(false)) { AutoFlush = true }, path = path, startAt = Time.realtimeSinceStartup };
            const int lines = 200;
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int l = 0; l < lines && trace != null; l++) TraceSay("check", walkMode.Length / 2);
            double us = 1000.0 * watch.Elapsed.TotalMilliseconds / lines;
            if (trace == null) return "\nlog: the file could not be written";
            trace.file.Dispose();
            long bytes = new FileInfo(path).Length / lines;
            File.Delete(path);
            return $"\nlog: the parts of the heat add up to what is felt within {worst:0.0e+0} °C; a line takes {us:0} µs and {bytes} bytes";
        }
        catch (System.Exception e) { return $"\nlog: NOT CHECKED, {e.Message}"; }
        finally { trace = keep; }
    }
}
