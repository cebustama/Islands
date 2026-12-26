using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// PL-14: how to find a herd, and what it drinks. Asked for by Claudio on 2026-12-23, after a game of 1,754 steps without a guanaco. Research
// and design: Documentation~/research/2026-12-24-tracks-and-water.md.
//
// - A sign is on a cell: a footprint, a browsed branch, dung or a dust bath, with the moment it was left (the world's clock) and where the one
//   that left it was going. The newest on a cell stays. Each ground keeps a footprint for so long; rock and water keep none.
// - Animals leave them as they live. A herd is also born with the way it came by, or there would be nothing to follow: that of a hunt passes near
//   who walks, that of a tile comes from its water if there is some.
// - One finds a sign from close by, on a cell one sees; at night, from half as far. Found, it stays drawn. None is shown before.
// - Thirst: every some hours of the world a guanaco goes down to fresh water, by the shortest way over a square around the herd; there it drinks
//   for a while, and next to a river it hears less, by the rule that was there.
public partial class NoiseLab
{
    sealed class Sign
    {
        public long x, y, herd;
        public byte kind;
        public int dx, dy;      // where it was going
        public double when;     // of walkWorld; under 0, before the game
        public bool found;
    }

    const byte Print = 0, Browsed = 1, Dung = 2, Dust = 3, Paw = 4, Shoe = 5, Cairn = 6; // the last two, of who went by: NoiseLab.Thread
    static readonly string[] SignKinds = { "guanaco tracks", "branches a guanaco browsed", "guanaco dung", "a dust bath of guanacos", "puma tracks", "human footprints", "stones piled by hand" };
    static readonly int[] SignFrom = { 6, 8, 12, 12, 7, 9, 12 };       // cells from which each is found by day (ours)
    const double SignPace = 60.0;                             // seconds of the world for each cell of the way a herd came by: grazing (ours)
    const int PastCells = 220;                                // of that way, at most
    const int WaterAround = 80;                               // cells to each side in which a herd knows its water
    const double ThirstEach = 4.0 * 3600.0;                   // seconds of the world between two drinks (ours: so that a game sees one)
    const int DrinkTurns = 8;                                 // of 1.5 s

    readonly Dictionary<long, Sign> signs = new Dictionary<long, Sign>();
    readonly Dictionary<long, double> signSaid = new Dictionary<long, double>(); // herds whose signs have been told of, and when
    readonly List<(long herd, string why, int many, long x, long y, int past)> herdsToTell = new List<(long, string, int, long, long, int)>();
    int signsFound;

    sealed class Water { public long x0, y0; public int[] steps; } // to the nearest fresh water; −1 = no way
    readonly Dictionary<long, Water> waters = new Dictionary<long, Water>();
    float waterMs;

    void ForgetSigns()
    {
        signs.Clear();
        signSaid.Clear();
        herdsToTell.Clear();
        waters.Clear();
        signsFound = 0;
    }

    // Seconds of the world for which a footprint can be read. 0 = none is left.
    static double PrintLasts(byte type)
    {
        switch (type)
        {
            case CellJob.Mud: case CellJob.Marsh: case CellJob.Bog: return 48.0 * 3600.0;
            case CellJob.Snow: case CellJob.Sand: case CellJob.Bare: return 24.0 * 3600.0;
            case CellJob.Forest: case CellJob.Scrub: case CellJob.Grass: return 12.0 * 3600.0;
            case CellJob.Gravel: return 6.0 * 3600.0;
            default: return 0.0;
        }
    }

    static double SignLasts(byte kind, byte type) => kind == Print ? PrintLasts(type) : 72.0 * 3600.0;

    // On the ground one stands on. A footprint does not hide what says more.
    void Leave(long x, long y, byte kind, int dx, int dy, long herd, double when)
    {
        if (!FootAt(x, y, out Foot f) || ModeOf(f) != StepRule.Walk || walkWorld - when >= SignLasts(kind, f.type)) return;
        long key = CellKey(x, y);
        if (signs.TryGetValue(key, out Sign s) && (kind == Print && s.kind != Print || s.when > when)) return;
        signs[key] = new Sign { x = x, y = y, kind = kind, dx = dx, dy = dy, herd = herd, when = when, found = s != null && s.found };
    }

    static bool HasBranches(in Foot f)
    {
        int kind = f.thing & CoverRule.KindBits;
        return kind == CoverRule.Shrub || kind == CoverRule.Broadleaf || kind == CoverRule.Riverside || f.type == CellJob.Scrub;
    }

    // An animal has gone from one cell to the next.
    void LeavePrint(Animal a, long x, long y)
    {
        if (++a.paces % 2 == 0) Leave(x, y, Print, System.Math.Sign(EastOf(x, a.x)), System.Math.Sign(a.y - y), a.herd, walkWorld);
    }

    void LeaveBite(Animal a, in Foot f)
    {
        if (a.turns % 90 == 40) Leave(a.x, a.y, Dung, a.faceX, a.faceY, a.herd, walkWorld);
        else if (a.turns % 3 == 0 && HasBranches(f)) Leave(a.x, a.y, Browsed, a.faceX, a.faceY, a.herd, walkWorld);
    }

    // The way a herd came by, from where it is backwards: through these points, or down to its water. How many cells it has.
    int MakePast(long herd, long x, long y, List<(long x, long y)> through, Water water)
    {
        var been = new HashSet<long> { CellKey(x, y) };
        double when = walkWorld;
        int cells = 0, next = 0;
        while (cells < PastCells)
        {
            uint d = HerdDraw(herd, 1000 + cells);
            long tox = 0, toy = 0;
            if (water == null)
            {
                while (next < through.Count && System.Math.Abs(EastOf(x, through[next].x)) <= 2 && System.Math.Abs(through[next].y - y) <= 2) next++;
                if (next >= through.Count) break;
                tox = EastOf(x, through[next].x);
                toy = through[next].y - y;
            }
            FootAt(x, y, out Foot here);
            double best = double.NegativeInfinity;
            int bestX = 0, bestY = 0;
            for (int w = 0; w < 8; w++)
            {
                Way(w, out int dx, out int dy);
                if (been.Contains(CellKey(x + dx, y + dy)) || !FootAt(x + dx, y + dy, out Foot f) || ModeOf(f) != StepRule.Walk && ModeOf(f) != StepRule.Wade) continue;
                double nears;
                if (water != null)
                {
                    int now = StepsToWater(water, x, y), then = StepsToWater(water, x + dx, y + dy);
                    if (then < 0) continue;
                    nears = now - then;
                }
                else nears = math.sqrt((double)(tox * tox + toy * toy)) - math.sqrt((double)((tox - dx) * (tox - dx) + (toy - dy) * (toy - dy)));
                double value = nears + 0.9 * (d >> 3 * w & 7u) / 7.0 - (ModeOf(f) == StepRule.Wade ? 1.0 : 0.0) - 0.3 * System.Math.Abs(f.height - here.height);
                if (value > best) { best = value; bestX = dx; bestY = dy; }
            }
            if (bestX == 0 && bestY == 0) break;
            x += bestX;
            y += bestY;
            been.Add(CellKey(x, y));
            cells++;
            when -= SignPace * (0.6 + (d >> 24 & 7u) / 8.0);
            if (d % 23u == 0u) when -= 600.0; // it stopped there
            if (!FootAt(x, y, out Foot at)) break;
            byte kind = d % 31u == 5u ? Dung : d % 83u == 7u && at.type != CellJob.Forest ? Dust : HasBranches(at) && d % 5u == 1u ? Browsed : Print;
            if (kind != Print || cells % 2 == 0) Leave(x, y, kind, -bestX, -bestY, herd, when);
            if (cells % 3 == 0) Leave(x + (int)(d >> 8 & 3u) - 1, y + (int)(d >> 10 & 3u) - 1, Print, -bestX, -bestY, herd, when); // the others, beside it
            if (water != null && StepsToWater(water, x, y) == 0) break;
        }
        return cells;
    }

    // ---- Water

    bool FreshAt(long x, long y) => FootAt(x, y, out Foot f) && f.type <= CellJob.Shallow && f.depth > 0.0 && !f.sea;

    static int StepsToWater(Water w, long x, long y)
    {
        const int side = 2 * WaterAround + 1;
        long i = EastOf(w.x0, x), j = y - w.y0;
        return i < 0 || j < 0 || i >= side || j >= side ? -1 : w.steps[j * side + i];
    }

    // From every shore of the square, outwards, over what can be walked. null: no water that this herd can reach from there.
    Water MakeWater(long x, long y)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        const int side = 2 * WaterAround + 1;
        var w = new Water { x0 = x - WaterAround, y0 = y - WaterAround, steps = new int[side * side] };
        var ways = new bool[side * side];
        var fresh = new bool[side * side];
        var queue = new int[side * side];
        int from = 0, to = 0;
        for (int k = 0; k < ways.Length; k++)
        {
            w.steps[k] = -1;
            long cx = w.x0 + k % side, cy = w.y0 + k / side;
            if (!FootAt(cx, cy, out Foot f)) continue;
            byte mode = ModeOf(f);
            ways[k] = mode == StepRule.Walk;
            fresh[k] = f.type <= CellJob.Shallow && f.depth > 0.0 && !f.sea;
        }
        for (int k = 0; k < ways.Length; k++)
        {
            int i = k % side, j = k / side;
            if (!ways[k] || !(i > 0 && fresh[k - 1] || i < side - 1 && fresh[k + 1] || j > 0 && fresh[k - side] || j < side - 1 && fresh[k + side])) continue;
            w.steps[k] = 0;
            queue[to++] = k;
        }
        while (from < to)
        {
            int k = queue[from++], i = k % side, j = k / side;
            for (int d = 0; d < 8; d++)
            {
                Way(d, out int dx, out int dy);
                int ni = i + dx, nj = j + dy, n = nj * side + ni;
                if (ni < 0 || nj < 0 || ni >= side || nj >= side || !ways[n] || w.steps[n] >= 0) continue;
                w.steps[n] = w.steps[k] + 1;
                queue[to++] = n;
            }
        }
        waterMs = (float)watch.Elapsed.TotalMilliseconds;
        return StepsToWater(w, x, y) < 0 ? null : w;
    }

    // Is it going to drink? With the way there, looked for once by each herd.
    bool Thirsty(Animal a)
    {
        if (walkWorld < a.drinksAt) return false;
        if (waters.TryGetValue(a.herd, out Water w) && StepsToWater(w, a.x, a.y) >= 0) return true;
        w = MakeWater(a.x, a.y);
        if (w == null) { foreach (Animal g in animals) if (g.herd == a.herd) g.drinksAt = System.Math.Max(g.drinksAt, walkWorld + 3600.0); return false; } // none here: it looks again in an hour
        waters[a.herd] = w;
        return true;
    }

    double GoDrink(Animal a)
    {
        Water w = waters[a.herd];
        int now = StepsToWater(w, a.x, a.y);
        if (now == 0)
        {
            a.gait = SenseRule.Still;
            for (int d = 0; d < 8; d++) { Way(d, out int dx, out int dy); if (FreshAt(a.x + dx, a.y + dy)) { a.faceX = dx; a.faceY = dy; break; } }
            if (++a.drinks >= DrinkTurns)
            {
                a.drinks = 0;
                a.drinksAt = walkWorld + ThirstEach;
                if (TraceBegin("drank", WalkerCell)) { TraceAdd("animal", a.id); TraceAdd("metres", MetresTo(a.x, a.y)); TraceEnd(); }
            }
            return 1.5;
        }
        FootAt(a.x, a.y, out Foot here);
        int bestX = 0, bestY = 0, best = now + 1; // as far is as good, to go round another
        double takes = 0.0;
        for (int d = 0; d < 8; d++)
        {
            Way(d, out int dx, out int dy);
            int then = StepsToWater(w, a.x + dx, a.y + dy);
            if (then < 0 || then >= best) continue;
            double seconds = StepOf(a, here, dx, dy, SenseRule.Walk);
            if (seconds <= 0.0) continue;
            best = then;
            bestX = dx;
            bestY = dy;
            takes = seconds;
        }
        if (takes > 0.0) return Go(a, bestX, bestY, SenseRule.Walk, takes);
        a.gait = SenseRule.Still;
        return 1.0;
    }

    // ---- What one finds

    // With each window, once it is known what is seen from here.
    void FindSigns()
    {
        if (!animalsOn || signs.Count == 0 || !WalkWindowReady) return;
        double sky = SenseRule.Light(SunHere.z, MoonLight);
        byte[] seen = viewShade != null && views.Count > 0 ? views[views.Count - 1].seen : null;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        Sign best = null;
        var gone = signs.Count > 4000 ? new List<long>() : null;
        foreach (KeyValuePair<long, Sign> at in signs)
        {
            Sign s = at.Value;
            long dx = EastOf(WalkX, s.x), dy = s.y - WalkY, far = System.Math.Max(System.Math.Abs(dx), System.Math.Abs(dy));
            if (gone != null && far > 2 * WalkN) { gone.Add(at.Key); continue; }
            if (s.found || far > SignFrom[s.kind]) continue;
            if (LightAt(s.x, s.y, sky) < 0.3 && far > SignFrom[s.kind] / 2) continue;
            long i = EastOf(x0, s.x), j = s.y - y0;
            if (i < 0 || j < 0 || i >= walkAcross || j >= walkAcross || seen != null && seen[j * walkAcross + i] == 0 || !SignReads(s)) continue;
            s.found = true;
            signsFound++;
            if (s.kind < Shoe && (best == null || s.when > best.when)) best = s; // the story tells of its own
        }
        if (gone != null) foreach (long key in gone) signs.Remove(key);
        if (best == null || AdventureOver || animalsHeld) return;
        foreach (Animal a in animals) if (a.herd == best.herd && a.yours.sure >= SenseRule.Hint) return; // one knows where they are
        bool first = !signSaid.TryGetValue(best.herd, out double said);
        if (!first && animalClock - said < 60.0) return;
        if (walkNote != "" || ThreadSays(noticeSaid) != null && Time.unscaledTime - noticeAt < StaysFor(Said(noticeSaid))) return; // something else is being told: the next one
        signSaid[best.herd] = animalClock;
        string note = SignNote(best);
        if (TraceBegin("sign", WalkerCell)) { TraceAdd("is", note); TraceAdd("herd", best.herd); TraceAdd("found", signsFound); TraceEnd(); }
        walkNote = noticeSaid = note;
        noticeAt = Time.unscaledTime;
        if (first && battery == null) DropGoal("noticed");
    }

    bool SignReads(Sign s) => !FootAt(s.x, s.y, out Foot f) || walkWorld - s.when < SignLasts(s.kind, f.type);

    static string SignAge(double seconds) => seconds < 180.0 ? "just now" : seconds < 5400.0 ? $"{System.Math.Round(seconds / 300.0) * 5.0:0} min ago" : $"{seconds / 3600.0:0} h ago";
    string SignNote(Sign s) => $"{SignKinds[s.kind]}, {SignAge(walkWorld - s.when)}: {ToThe(s.dx, s.dy)}";

    Sign FoundAt(long x, long y) => animalsOn && signs.TryGetValue(CellKey(x, y), out Sign s) && s.found && SignReads(s) ? s : null;

    static readonly Color32 SignSand = new Color32(0xFF, 0xE9, 0xBE, 255), SignLeaf = new Color32(0xC6, 0xF0, 0x6A, 255), SignDung = new Color32(0xD8, 0x9A, 0x5A, 255);
    static readonly string[] BranchMark = { "#.#", "#.#", ".#.", ".#.", ".#." }, DungMark = { "...", ".#.", "###", "###", "..." }, DustMark = { "...", "###", "#.#", "###", "..." };
    static string[][] signMarks; // as ItemMarks
    static Color32[] signColours;
    static string[][] SignMarks => signMarks ??= new[] { null, BranchMark, DungMark, DustMark, PawMark, null, CairnMark };
    static Color32[] SignColours => signColours ??= new[] { SignSand, SignLeaf, SignDung, SignSand, PawColour, ShoeColour, ShoeColour };

    // Under the animals. The newer, the clearer; never quite solid, and at the end of its time next to nothing (Claudio, 2026-12-24).
    void DrawSigns(Color32[] pixels, int wide)
    {
        int n = shownAcross, block = wide / n, unit = Mathf.Max(1, block / 8);
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                if (!(FoundAt(x0 + i, y0 + j) is Sign s) || AnimalAt(s.x, s.y) is Animal over && Shown(over)) continue;
                int cx = i * block + block / 2, cy = j * block + block / 2;
                double age = walkWorld - s.when, lasts = FootAt(s.x, s.y, out Foot under) ? SignLasts(s.kind, under.type) : 12.0 * 3600.0;
                float fresh = Mathf.Clamp01(1f - (float)(age / (6.0 * 3600.0))), left = Mathf.Clamp01(1f - (float)(age / System.Math.Max(1.0, lasts))), a = s.kind == Print ? 0.08f + 0.34f * left * left : 0.24f + 0.34f * left;
                if (s.kind == Shoe) { double step = math.sqrt((double)(s.dx * s.dx + s.dy * s.dy)); if (step > 0.0) Shoes(pixels, wide, cx, cy, s.dx / step, s.dy / step, block, 0.9f); continue; } // NoiseLab.Thread
                if (s.kind != Print) { Mark(pixels, wide, cx, cy - 2 * unit, SignMarks[s.kind], unit, s.kind == Cairn ? ShoeColour : Color32.Lerp(new Color32(0x90, 0x88, 0x78, 255), SignColours[s.kind], 0.35f + 0.65f * fresh), s.kind == Cairn ? 0.95f : a); continue; }
                double length = math.sqrt((double)(s.dx * s.dx + s.dy * s.dy));
                if (length > 0.0) Chevron(pixels, wide, cx, cy, s.dx / length, s.dy / length, 0.36 * block, Color32.Lerp(new Color32(0x90, 0x88, 0x78, 255), SignSand, fresh), SignDark, a);
            }
    }

    // ---- The log: herds are born with the picture, before its file is open

    void TraceHerds()
    {
        foreach (var h in herdsToTell)
            if (TraceBegin("herd", WalkerCell)) { TraceAdd("herd", h.herd); TraceAdd("why", h.why); TraceAdd("animals", h.many); TraceAdd("atX", h.x); TraceAdd("atY", h.y); TraceAdd("metres", MetresTo(h.x, h.y)); TraceAdd("past", h.past); TraceEnd(); }
        herdsToTell.Clear();
    }

    // ---- The tracker of a battery: it knows only what one would. By the newest sign found, and on where it points; seeing one, it hunts.

    bool hunterTracks;
    int trackTurn;
    long trackedX, trackedY;

    void TrackerStep()
    {
        if (AdventureOver) { hunterSteps = 0; return; }
        if (Nearest(b => !b.touched && b.yours.sure >= SenseRule.Hint) != null) { HunterStep(); return; }
        hunterSteps--;
        gait = SenseRule.Walk;
        Sign best = null;
        foreach (Sign s in signs.Values) if (s.found && SignReads(s) && System.Math.Abs(EastOf(WalkX, s.x)) < 30 && System.Math.Abs(s.y - WalkY) < 30 && (best == null || s.when > best.when)) best = s;
        if (best != null)
        {
            if (WalkX != trackedX || WalkY != trackedY || EastOf(best.x, WalkX) != 0 || best.y != WalkY) { walkToX = best.x; walkToY = best.y; }
            if (System.Math.Abs(EastOf(best.x, WalkX)) <= 1 && System.Math.Abs(best.y - WalkY) <= 1) { walkToX = WalkX + 5 * best.dx; walkToY = WalkY + 5 * best.dy; } // there: on, where it points
            trackedX = WalkX;
            trackedY = WalkY;
        }
        else // none yet: round about, wider each time
        {
            double turn = 0.35 * trackTurn / (1.0 + 0.02 * trackTurn);
            trackTurn++;
            walkToX = WalkX + (long)System.Math.Round(12.0 * HourRule.Cosine(turn));
            walkToY = WalkY + (long)System.Math.Round(12.0 * HourRule.Sine(turn));
        }
        if (WalkPlan(out int sx, out int sy) && WalkOneStep(sx, sy, true)) return;
        walkPath.Clear();
        IdleTick(WalkerCell, SenseRule.Tick * 2.0);
    }

    string SignSummary() => $"signs: {signs.Count} left, {signsFound} found; water of {waters.Count} herds, the last looked for in {waterMs:0.0} ms";
}
