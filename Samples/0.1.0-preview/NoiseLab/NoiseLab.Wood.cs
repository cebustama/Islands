using System.Collections.Generic;
using UnityEngine;

// PL-14: wood that the river brings, and the campfire. Asked for by Claudio on 2026-12-24, after playing 0.14.30. Design:
// Documentation~/research/2026-12-24-places-and-machines.md, 5.
//
// - A stick goes down with the current of its cell, a little to one side and to the other. Against the bank it is left there; against a boulder it
//   stays in the water, beside it. Then it is one more thing to take. They come in by the edge of the window where the water comes in.
// - They live by the seconds of who walks, as animals do, and only in the window. The logs and leaves of NoiseLab.Drift are only drawn; these are not.
// - A campfire: three sticks (two on an old hearth), an hour of the world. It warms and dries by the rules there were (NoiseLab.Heat, BodyRule.Pass), and
//   at night it shows one from afar. It spreads to nothing: that is another day's work.
// - The more wood it holds, the slower each stick burns, and at the end there are embers, which warm less and hardly light: lit and loaded with a full
//   bag, a night (Claudio, 2026-12-24). Research and numbers: Documentation~/research/2026-12-24-a-night-by-the-fire.md.
public partial class NoiseLab
{
    sealed class Floater { public double x, y; public int id; public double still; public bool mine, runs; public readonly Slide slide = new Slide(); } // cells, with their part

    const int FloatersMost = 6, FloaterUse = 9100;   // draws (AdventureRule.Draw)
    const double FloaterEach = 24.0;                 // seconds of who walks between two that come in, with Driftwood at 0.5
    readonly List<Floater> floaters = new List<Floater>();
    int floatersBorn, floatersMine; // those of the river; those one has thrown, that do not strand but on the bank and wait while one is away
    const double WindDrags = 0.03;   // of the speed of the wind, on still water: from 0.02 to 0.04 for what floats (Wagner and others, 2022, its abstract)
    double floaterDue;

    const int FireTakes = 3, HearthTakes = 2;
    const double FireLasts = 3600.0, HearthTimes = 1.5;             // seconds of the world, of flame, of the sticks it takes
    const double DungFeeds = 0.5, FireHolds = 10.0;                 // sticks: what a dung is worth; that fit in it
    const double EmbersShare = 0.5, EmbersMost = 10800.0;           // of the time it has burnt; seconds (all of it ours)
    sealed class Campfire
    {
        public long x, y;
        public double left, coals;                                  // seconds of flame to come; of embers already made
        public bool Embers => left <= 0.0;
        public double Lasts => left + System.Math.Min(EmbersMost, coals + EmbersShare * left);
        // The flame goes with the square of the wood. On embers a stick catches as on a stick more.
        public double Wood => System.Math.Max(1.0, FireTakes * System.Math.Sqrt(left / FireLasts));
        public void Feed(double sticks) => left = FlameOf(System.Math.Min(FireHolds, Wood + sticks));
        public static double FlameOf(double sticks) => FireLasts * sticks * sticks / (FireTakes * FireTakes);
    }
    readonly List<Campfire> campfires = new List<Campfire>();
    string fireSays = "";

    void ForgetWood()
    {
        floaters.Clear();
        floatersBorn = floatersMine = 0;
        floaterDue = 0.0;
        foreach (Campfire f in campfires) heatSources.Remove((f.x, f.y, false));
        campfires.Clear();
        fireSays = "";
    }

    // ---- The river

    int WindowCell(double x, double y)
    {
        long i = EastOf(closeX / WalkCell, (long)System.Math.Floor(x)), j = (long)System.Math.Floor(y) - closeY / WalkCell;
        return i < 0 || j < 0 || i >= walkAcross || j >= walkAcross ? -1 : (int)(j * walkAcross + i);
    }

    bool RunsAt(int k) => cellTypes[k] <= CellJob.Shallow && walkMode[k] != StepRule.Blocked && WalkSpeedAt(k) > 0.15;

    // edge: where the water comes in; if not, anywhere in the river farther than ten cells.
    void FloaterComes(bool edge)
    {
        var can = new List<int>();
        int n = walkAcross, me = WalkerCell;
        for (int k = 0; k < walkMode.Length; k++)
        {
            int i = k % n, j = k / n;
            if (edge && i > 0 && j > 0 && i < n - 1 && j < n - 1 || !RunsAt(k)) continue;
            if (edge ? !(i == 0 && walkFlowX[k] > 0f || i == n - 1 && walkFlowX[k] < 0f || j == 0 && walkFlowY[k] > 0f || j == n - 1 && walkFlowY[k] < 0f)
                     : System.Math.Abs(i - me % n) <= 10 && System.Math.Abs(j - me / n) <= 10) continue;
            can.Add(k);
        }
        if (can.Count == 0) return;
        int at = can[(int)(AdventureRule.Draw(seed ^ adventureNo * 7919, floatersBorn, FloaterUse) % (uint)can.Count)];
        floaters.Add(new Floater { id = ++floatersBorn, x = closeX / WalkCell + at % n + 0.5, y = closeY / WalkCell + at / n + 0.5 });
    }

    // From SpendTime.
    void WoodGoesBy(double seconds)
    {
        if (!TorchBurns || !WalkWindowReady || WalkerCell < 0) { floaters.Clear(); return; }
        bool river = walkFlowX != null && walkCurrent != 0;
        if (!river || driftwood <= 0f) floaters.RemoveAll(w => !w.mine);
        else
        {
            if (floatersBorn == 0) for (int f = 0; f < 3; f++) FloaterComes(false);
            floaterDue -= seconds;
            if (floaterDue <= 0.0)
            {
                floaterDue = FloaterEach * 0.5 / driftwood;
                if (floaters.FindAll(w => !w.mine).Count < FloatersMost) FloaterComes(true);
            }
        }
        for (int f = floaters.Count - 1; f >= 0; f--)
        {
            Floater w = floaters[f];
            w.slide.Begin(w.x, w.y);
            for (double left = System.Math.Min(seconds, 180.0); left > 0.0; left -= 0.5)
            {
                int k = WindowCell(w.x, w.y);
                if (k < 0) { if (!w.mine || w.runs) floaters.RemoveAt(f); break; }
                double dt = System.Math.Min(0.5, left) / WalkMetres, vx = river ? walkCurrent * walkFlowX[k] : 0.0, vy = river ? walkCurrent * walkFlowY[k] : 0.0;
                w.runs = WalkSpeedAt(k) >= 0.05;
                if (w.mine && !w.runs) { vx += WindDrags * windX; vy += WindDrags * windY; }
                double side = 0.25 * ((AdventureRule.Draw(w.id, (int)(driftClock / 6.0), FloaterUse + 1) & 0xFFFFu) / 32768.0 - 1.0);
                double nx = w.x + dt * (vx - side * vy), ny = w.y + dt * (vy + side * vx);
                int to = WindowCell(nx, ny);
                if (to < 0) { if (!w.mine || w.runs) floaters.RemoveAt(f); break; }
                w.still = !w.mine && WalkSpeedAt(k) < 0.05 ? w.still + 0.5 : 0.0;
                bool bank = cellTypes[to] > CellJob.Shallow, rock = !bank && walkMode[to] == StepRule.Blocked;
                if (!bank && !rock && w.still < 20.0) { w.x = nx; w.y = ny; continue; }
                Strand(w, bank && walkMode[to] == StepRule.Walk ? to : k);
                floaters.RemoveAt(f);
                break;
            }
            w.slide.Add(w.x, w.y);
            w.slide.Go();
        }
    }

    void Strand(Floater w, int k)
    {
        long x = closeX / WalkCell + k % walkAcross, y = closeY / WalkCell + k / walkAcross, key = CellKey(x, y);
        bool there = itemsFell.TryGetValue(key, out var fell);
        if (there && (fell.kind != Stick || fell.many >= 3)) return; // it goes on, out of the story
        itemsFell[key] = (Stick, there ? fell.many + 1 : 1);
    }

    // In the picture itself, for recordings; in a game they are drawn over it, moving (NoiseLab.Slide).
    void DrawFloaters(Color32[] pixels, int wide)
    {
        if (Slides || heatShown || !WalkWindowReady || floaters.Count == 0 && splash.kind == NoItem) return;
        double block = wide / (double)shownAcross;
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        if (splash.kind != NoItem && System.Math.Abs(driftClock - splash.clock) < 1.5) // NoiseLab.Slide
        {
            int cx = (int)((EastOf(x0, splash.x) + 0.5) * block), cy = (int)((splash.y - y0 + 0.5) * block), half = Mathf.Max(1, (int)(block / 16));
            for (int d = 0; d < SplashDrops; d++)
            {
                SplashWay(d, out float dx, out float dy, out float far);
                for (int v = -half; v < half; v++) for (int u = -half; u < half; u++) Dot(pixels, wide, cx + (int)(0.6 * far * dx * block) + u, cy + (int)(0.6 * far * dy * block) + v, SplashColour, 0.9f);
            }
        }
        foreach (Floater w in floaters)
        {
            long cell = (long)System.Math.Floor(w.x);
            double px = (EastOf(x0, cell) + w.x - cell) * block, py = (w.y - y0) * block;
            int k = WindowCell(w.x, w.y);
            if (px < 0.0 || py < 0.0 || px >= wide || py >= wide || k < 0 || viewShade != null && k < viewShade.Length && viewShade[k] > 0.35f * darkness) continue;
            Mark(pixels, wide, (int)px, (int)py - 2, StickMark, Mathf.Max(1, (int)(block / 8)), StickColour, 0.9f);
        }
    }

    Floater FloaterNear()
    {
        foreach (Floater w in floaters) if (System.Math.Abs(EastOf(WalkX, (long)System.Math.Floor(w.x))) <= 1 && System.Math.Abs((long)System.Math.Floor(w.y) - WalkY) <= 1) return w;
        return null;
    }

    // ---- The campfire

    Campfire FireNear(int cells = 2)
    {
        foreach (Campfire f in campfires) if (System.Math.Abs(EastOf(WalkX, f.x)) <= cells && System.Math.Abs(f.y - WalkY) <= cells) return f;
        return null;
    }

    bool HearthAt(long x, long y) => placeMarks.TryGetValue(CellKey(x, y), out var at) && at.what == Ash && at.machine == Hearth;

    // Where it would be: an old hearth beside one, the cell one faces, or another around. False: no dry ground.
    bool FireSpot(out long x, out long y, out bool hearth)
    {
        x = y = 0;
        hearth = false;
        if (!TorchBurns || !WalkWindowReady || WalkerCell < 0 || walkMode[WalkerCell] != StepRule.Walk) return false;
        bool Fits(long cx, long cy) => FootAt(cx, cy, out Foot f) && f.type > CellJob.Shallow && ModeOf(f) == StepRule.Walk && AnimalAt(cx, cy) == null && !campfires.Exists(c => EastOf(c.x, cx) == 0 && c.y == cy);
        for (int d = 0; d < 9; d++) if (d != 4 && HearthAt(WalkX + d % 3 - 1, WalkY + d / 3 - 1) && Fits(WalkX + d % 3 - 1, WalkY + d / 3 - 1)) { x = WalkX + d % 3 - 1; y = WalkY + d / 3 - 1; return hearth = true; }
        if ((faceX != 0 || faceY != 0) && Fits(WalkX + faceX, WalkY + faceY)) { x = WalkX + faceX; y = WalkY + faceY; return true; }
        for (int d = 0; d < 8; d++) { Way(d, out int dx, out int dy); if (Fits(WalkX + dx, WalkY + dy)) { x = WalkX + dx; y = WalkY + dy; return true; } }
        return false;
    }

    int FireCosts => FireSpot(out _, out _, out bool hearth) && hearth ? HearthTakes : FireTakes;

    void LightFire()
    {
        if (bigDirty || BodyStops) return;
        void No(string why) { walkNote = noticeSaid = why; noticeAt = Time.unscaledTime; }
        if (!FireSpot(out long x, out long y, out bool hearth)) { No("no dry ground for a fire"); return; }
        int takes = hearth ? HearthTakes : FireTakes;
        if (has[Stick] < takes) { No("not enough sticks for a fire"); return; }
        has[Stick] -= takes;
        campfires.Add(new Campfire { x = x, y = y, left = FireLasts * (hearth ? HearthTimes : 1.0) });
        heatSources.Add((x, y, false));
        if (TraceBegin("fire", WalkerCell)) { TraceAdd("is", hearth ? "lit on a hearth" : "lit"); TraceAdd("sticks", has[Stick]); TraceEnd(); }
        AtTheFire(20.0);
        walkNote = noticeSaid = "a fire: stay beside it to get warm and dry";
        noticeAt = Time.unscaledTime;
    }

    // all: whatever fits of what one carries, for the night.
    void FeedFire(bool all = false)
    {
        Campfire f = FireNear();
        if (f == null || bigDirty || BodyStops || has[Muck] + has[Stick] == 0) return;
        if (f.Wood > FireHolds - DungFeeds) { walkNote = noticeSaid = "the fire holds no more"; noticeAt = Time.unscaledTime; return; }
        int fed = 0;
        do
        {
            byte with = has[Muck] > 0 ? Muck : Stick; // dung is good for little else
            has[with]--;
            f.Feed(with == Muck ? DungFeeds : 1.0);
            fed++;
        }
        while (all && has[Muck] + has[Stick] > 0 && f.Wood <= FireHolds - DungFeeds);
        Fed(f, fed);
    }

    void Fed(Campfire f, int fed)
    {
        if (TraceBegin("fire", WalkerCell)) { TraceAdd("is", "fed"); TraceAdd("with", fed); TraceAdd("left", f.left); TraceAdd("lasts", f.Lasts); TraceEnd(); }
        AtTheFire(2.0);
    }

    void AtTheFire(double seconds)
    {
        Rest(0, "the fire");
        DropGoal("the fire");
        SpendTime(WalkerCell, seconds, BodyRule.Still + 1.0);
        stillSince = Time.unscaledTime;
        walkNote = "";
        TellNotice();
        AdventureCheck(WalkerCell);
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
    }

    // world: seconds. From SpendTime.
    void BurnFires(double world)
    {
        for (int f = campfires.Count - 1; f >= 0; f--)
        {
            Campfire c = campfires[f];
            double flame = System.Math.Min(c.left, world), before = c.coals;
            bool burnt = c.left > 0.0;
            c.left -= flame;
            c.coals = System.Math.Min(EmbersMost, c.coals + EmbersShare * flame);
            if (c.left > 0.0) continue;
            c.left = 0.0;
            if (burnt)
            {
                before = c.coals;
                if (MetresTo(c.x, c.y) < 25.0) fireSays = "only embers are left of the fire";
                if (TraceBegin("fire", WalkerCell)) { TraceAdd("is", "embers"); TraceAdd("left", c.coals); TraceEnd(); }
            }
            c.coals -= world - flame;
            if (c.coals > 0.0) { if (before > TorchLow && c.coals <= TorchLow && MetresTo(c.x, c.y) < 25.0) fireSays = "the fire is about to go out"; continue; }
            campfires.RemoveAt(f);
            heatSources.Remove((c.x, c.y, false));
            if (!placeMarks.ContainsKey(CellKey(c.x, c.y))) placeMarks[CellKey(c.x, c.y)] = (Ash, -1, c.x, c.y);
            itemsFound.Add(CellKey(c.x, c.y));
            if (MetresTo(c.x, c.y) < 25.0) fireSays = "the fire has gone out";
            if (TraceBegin("fire", WalkerCell)) { TraceAdd("is", "burnt out"); TraceEnd(); }
        }
    }

    string WoodSummary() => $"wood: {floaters.Count} sticks afloat of {floatersBorn} that came; {campfires.Count} fires" + (campfires.Count > 0 ? $", {campfires[0].left / 60.0:0} min of flame left and {(campfires[0].Lasts - campfires[0].left) / 60.0:0} of embers" : "");

    // Of Run all tests: how long one takes to dry and to be warm again a cell from a fire, soaked at 34 °C on a night of 5 °C; and with no fire.
    string WoodCheck()
    {
        double Dries(double fire, out double warm)
        {
            Body b = Body.Fresh;
            b.wet = 1.0;
            b.celsius = 34.0;
            double minutes = 0.0, dry = -1.0;
            warm = -1.0;
            while (minutes < 600.0 && (dry < 0.0 || warm < 0.0))
            {
                BodyRule.Pass(ref b, 6.0, 60.0, BodyRule.Still, 5.0 + fire, 0.0, 0.0, false, 2.0);
                minutes++;
                if (dry < 0.0 && b.wet <= 0.02) dry = minutes;
                if (warm < 0.0 && b.celsius >= 36.5) warm = minutes;
            }
            return dry;
        }
        double by = Dries(HeatRule.Source(HeatRule.FireWarms, WalkMetres * WalkMetres), out double warms), without = Dries(0.0, out double never);
        string nights = "";
        for (int sticks = 0; sticks <= 7; sticks++)
        {
            var f = new Campfire { left = FireLasts };
            for (int s = 0; s < sticks; s++) f.Feed(1.0);
            nights += $"{(sticks == 0 ? "" : ", ")}{FireTakes + sticks}: {f.left / 3600.0:0.0} + {(f.Lasts - f.left) / 3600.0:0.0}";
        }
        return $"\nfire, hours of flame and of embers by its sticks: {nights}\nwood: soaked, at 34 °C and in a night of 5 °C, a cell from a fire (+{HeatRule.Source(HeatRule.FireWarms, WalkMetres * WalkMetres):0} °C): dry in {by:0} min and at 36.5 °C in {warms:0}; without it, {(without < 0.0 ? "not dry in ten hours" : $"dry in {without:0}")} and {(never < 0.0 ? "never warm" : $"warm in {never:0}")}";
    }
}
