using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// PL-14: animals. The first is the guanaco. The rule of the senses: NoiseLab.SenseRule. What one sees of them: NoiseLab.Senses. The
// stone and the hunt: NoiseLab.Hunt. Design: Documentation~/research/2026-12-23-senses-view-and-guanaco.md.
//
// - Two clocks (Claudio, 2026-12-23): animals live by the seconds of who walks; the sun, the cold and the tides may go ten times as fast.
//   While one runs away, the world goes at their pace too. No time goes by with the map open, nor while one thinks.
// - They stand on the cells of the world, on the tiles that the window touches and nowhere else: so what they do depends on where one has
//   walked and not on which tiles happen to be kept. One that is off them waits there.
// - A herd belongs to its tile: whether there is one, and where, comes from the seed, the number of the adventure and the tile.
// - Each action is worth from 0 to 1, by fear and by what the animal believes; the greatest wins. Nothing else decides.
// - Nobody is told what is not theirs to know: an animal acts on its Belief about you, and you are shown yours about it.
public partial class NoiseLab
{
    sealed class Belief
    {
        public double sure;      // 0 to 100: SenseRule.Hint, SenseRule.Sure
        public long x, y;        // where it is thought to be
        public double doubt;     // cells around it
        public byte with;        // all the senses that have told of it since the first hint: 1 sight, 2 hearing, 4 smell
        public byte by;          // SenseRule.Sees…: what it was last known by
        public bool looks;       // it is being seen now
    }

    sealed class Animal
    {
        public int id, turns, paces, drinks;
        public long herd, x, y;
        public int faceX, faceY = -1;
        public byte gait, does;
        public double wait, stunned, drinksAt; // when it is thirsty again, of walkWorld: NoiseLab.Tracks
        public bool warned, touched, saw;
        public readonly Slide slide = new Slide(); // as it is seen going: NoiseLab.Slide
        public readonly Belief ofYou = new Belief(), yours = new Belief(); // what it knows of who walks; what who walks knows of it
    }

    const byte Grazing = 0, Looking = 1, Watching = 2, Warning = 3, Fleeing = 4, Stunned = 5, Drinking = 6;
    static readonly string[] DoesNames = { "grazing", "looking", "watching", "warning", "fleeing", "stunned", "going to drink" };

    const int AnimalUse = 8000;            // draws (AdventureRule.Draw)
    const uint HerdIn = 2, HerdOf = 3;     // tiles of 305 m: two of each three have one (ours; one of three until 0.14.28, and none in a forest)
    const double HerdEats = 0.25;          // Food, at least, where a herd is born: also the floor of a forest, where it browses
    const double HerdLost = 110.0, HerdAgain = 240.0; // of a hunt: metres to the nearest one over which another comes by, and seconds of theirs between two
    const int HerdLeast = 3, HerdMore = 3, HerdReach = 5; // animals; cells around the first
    const int HerdFar = 34;                // cells: none appears nearer than this to who walks
    const double HerdWarmest = 22.0;       // °C of the place: over it there are none but in a hunt (ours)
    // By the difficulty (Claudio, 2026-12-23; the numbers, ours). The middle one is that of 0.14.27.
    static readonly double[] KeenLearns = { 0.7, 1.0, 1.4 };   // times as fast sure of one
    static readonly double[] KeenFlees = { 34.0, 42.0, 52.0 }; // metres in which fear fades
    static readonly double[] KeenStuns = { 8.0, 5.0, 3.5 };    // seconds that a stone stuns for
    int animalKeen = 1;                    // as HardNames
    const double KeepsFleeing = 0.3;       // more worth to go on running than to begin: it stops some 40 m off and not at 13, to turn and run again (ours)
    const double EatenFor = 3.0 * 86400.0; // seconds of the world until a cell grows back (ours)
    const double WindInland = 3.0;         // m/s near the ground, of the wind of the map (ours); it turns a little every day

    bool animalsOn = true, animalsHeld;    // held: a place is being looked for, and none is born meanwhile
    readonly List<Animal> animals = new List<Animal>();
    readonly HashSet<long> herdsDone = new HashSet<long>();
    readonly Dictionary<long, double> eaten = new Dictionary<long, double>();
    double animalClock, animalRest;        // seconds since they were born; what is left of the last tick
    int animalsBorn;
    byte gait = SenseRule.Walk, gaitNow;   // the one chosen; how one went the last seconds
    int faceX, faceY = 1;                  // of who walks
    double windX, windY;                   // m/s, to the east and to the north
    float[] riverLoud;                     // of the window
    float animalMs;
    string senseNote = "";                 // what one has just noticed, or has been noticed by
    readonly double[] saidAt = new double[5];
    string noticeSaid = "";               // the last one told, and when: the game keeps it for some seconds
    float noticeAt = -100f;
    int herdsAgain;                        // of a hunt: herds that came by after the first
    double herdAgainAt;

    void ClearAnimals()
    {
        animals.Clear();
        herdsDone.Clear();
        eaten.Clear();
        animalClock = animalRest = 0.0;
        animalsBorn = 0;
        gaitNow = SenseRule.Still;
        senseNote = "";
        for (int s = 0; s < saidAt.Length; s++) saidAt[s] = -1e9;
        ForgetItems(); // NoiseLab.Items
        huntPlaced = huntHit = throwing = gaitTold = false;
        huntsDone = herdsAgain = 0;
        herdAgainAt = HerdAgain;
        noticeSaid = "";
        looked = pinned = null;
        ClosePanel(); // NoiseLab.Equip
        rightHand = leftHand = NoItem;
        sitting = false;
        splash.kind = NoItem;
        ForgetSigns(); // NoiseLab.Tracks
        ownNoise = ownSmell = -1.0;
        ForgetViews();
    }

    // How many times faster the world goes than who walks: at the same pace while something runs.
    double WorldFast => walkTime > 1f && AnimalsRun ? 1.0 : walkTime;

    bool AnimalsRun
    {
        get
        {
            if (!animalsOn) return false;
            foreach (Animal a in animals) if (a.does == Fleeing && OnGround(a.x, a.y)) return true;
            return false;
        }
    }

    // ---- The ground they stand on

    struct Foot { public byte type, thing; public bool sea; public double depth, height, speed, warm; } // height in metres, from any zero

    bool OnGround(long x, long y)
    {
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell, east = x0 + EastOf(x0, x);
        return FloorDiv(east, WalkN) >= FloorDiv(x0, WalkN) && FloorDiv(east, WalkN) <= FloorDiv(x0 + walkAcross - 1, WalkN) && FloorDiv(y, WalkN) >= FloorDiv(y0, WalkN) && FloorDiv(y, WalkN) <= FloorDiv(y0 + walkAcross - 1, WalkN);
    }

    // The window first, with its tide and its snow; past it, its tiles. False: not on them.
    bool FootAt(long x, long y, out Foot f)
    {
        f = default;
        long x0 = closeX / WalkCell, i = EastOf(x0, x), j = y - closeY / WalkCell;
        if (i >= 0 && j >= 0 && i < walkAcross && j < walkAcross)
        {
            int k = (int)(j * walkAcross + i);
            f.type = cellTypes[k];
            f.thing = cellThings != null ? cellThings[k] : CoverRule.None;
            f.depth = cellDepths[k];
            f.height = bigHeights[k] * MetresPerHeight;
            f.speed = WalkSpeedAt(k);
            f.warm = bigTemp[k];
            f.sea = f.type <= CellJob.Shallow && (tideState != null && k < tideState.Length && tideState[k] != TideJob.NotSea || TideRule.IsSea(f.type, cellDepths[k], bigHeights[k], threshold, MetresPerHeight));
            return true;
        }
        if (!OnGround(x, y)) return false;
        long east = x0 + i, tx = FloorDiv(east, WalkN), ty = FloorDiv(y, WalkN);
        if (!cellTiles.TryGetValue(CellTileId(tx, ty), out CellTile t)) return false;
        int c = (int)((y - ty * WalkN) * WalkN + east - tx * WalkN);
        f.type = t.types[c];
        f.thing = t.things != null ? t.things[c] : CoverRule.None;
        f.depth = t.depths[c];
        f.height = t.heights[c] * MetresPerHeight;
        f.speed = t.flowX == null || walkCurrent == 0 ? 0.0 : walkCurrent * System.Math.Sqrt((double)t.flowX[c] * t.flowX[c] + (double)t.flowY[c] * t.flowY[c]);
        f.warm = t.temp[c];
        f.sea = TideRule.IsSea(f.type, t.depths[c], t.heights[c], threshold, MetresPerHeight);
        return true;
    }

    static byte ModeOf(in Foot f) => StepRule.Mode(f.type, f.thing, f.depth, f.speed);

    struct WalkGround : SenseRule.IGround // from the first cell of the window
    {
        public NoiseLab app;
        public long x0, y0;
        public void At(int x, int y, out double lets, out double height)
        {
            if (app.FootAt(x0 + x, y0 + y, out Foot f)) { lets = SenseRule.Lets(f.type, f.thing); height = f.height; }
            else { lets = 1.0; height = -1e9; }
        }
    }

    double LineBetween(long ax, long ay, double aHigh, long bx, long by, double bHigh)
    {
        var g = new WalkGround { app = this, x0 = closeX / WalkCell, y0 = closeY / WalkCell };
        return SenseRule.Line(ref g, (int)EastOf(g.x0, ax), (int)(ay - g.y0), aHigh, (int)EastOf(g.x0, bx), (int)(by - g.y0), bHigh);
    }

    Animal AnimalAt(long x, long y, Animal but = null)
    {
        foreach (Animal a in animals) if (a != but && a.y == y && EastOf(a.x, x) == 0) return a;
        return null;
    }

    // ---- The air of the window: the wind that carries a smell, and what the river drowns

    // The breeze of the coast, and the wind of the map, that turns some degrees from one day to the next. It cools nobody yet: only noses read it.
    void MakeWind()
    {
        double turn = (AdventureRule.Draw(seed, (int)yearDay, AnimalUse) % 1201u / 10.0 - 60.0 + windAngle) * math.PI_DBL / 180.0;
        windX = System.Math.Abs(walkBreeze) * breezeX + WindInland * HourRule.Cosine(turn);
        windY = System.Math.Abs(walkBreeze) * breezeY + WindInland * HourRule.Sine(turn);
    }

    // The loudest water for each cell of the window: two passes there and back, each cell asking its neighbours for theirs.
    void MakeRiverLoud()
    {
        int n = walkAcross;
        if (riverLoud == null || riverLoud.Length != n * n) riverLoud = new float[n * n];
        System.Array.Clear(riverLoud, 0, riverLoud.Length);
        if (walkFlowX != null) LoudOfRiver(n);
        FrogsLoud(); // NoiseLab.Places
    }

    void LoudOfRiver(int n)
    {
        var from = new int[n * n];
        double metres2 = WalkMetres * WalkMetres;
        for (int k = 0; k < from.Length; k++)
        {
            double speed = WalkSpeedAt(k);
            from[k] = speed > 0.1 ? k : -1;
            if (speed > 0.1) riverLoud[k] = (float)(SenseRule.RiverLoud * speed * speed);
        }
        void Ask(int k, int i, int j, int ni, int nj)
        {
            if (ni < 0 || nj < 0 || ni >= n || nj >= n || from[nj * n + ni] < 0) return;
            int s = from[nj * n + ni], dx = s % n - i, dy = s / n - j;
            double speed = WalkSpeedAt(s), loud = SenseRule.RiverLoud * speed * speed / System.Math.Max(1.0, (dx * dx + dy * dy) * metres2);
            if (loud <= riverLoud[k]) return;
            riverLoud[k] = (float)loud;
            from[k] = s;
        }
        for (int pass = 0; pass < 2; pass++)
        {
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int k = j * n + i; Ask(k, i, j, i - 1, j); Ask(k, i, j, i - 1, j - 1); Ask(k, i, j, i, j - 1); Ask(k, i, j, i + 1, j - 1); }
            for (int j = n - 1; j >= 0; j--) for (int i = n - 1; i >= 0; i--) { int k = j * n + i; Ask(k, i, j, i + 1, j); Ask(k, i, j, i + 1, j + 1); Ask(k, i, j, i, j + 1); Ask(k, i, j, i - 1, j + 1); }
        }
    }

    double RiverAt(long x, long y) // past the window, as at its nearest edge
    {
        if (riverLoud == null || riverLoud.Length != walkAcross * walkAcross) return 0.0;
        long i = System.Math.Min(System.Math.Max(EastOf(closeX / WalkCell, x), 0L), walkAcross - 1L), j = System.Math.Min(System.Math.Max(y - closeY / WalkCell, 0L), walkAcross - 1L);
        return riverLoud[j * walkAcross + i];
    }

    double LightAt(long x, long y, double sky)
    {
        long i = EastOf(closeX / WalkCell, x), j = y - closeY / WalkCell;
        return fireLit == null || fireLit.Length != walkAcross * walkAcross || i < 0 || j < 0 || i >= walkAcross || j >= walkAcross ? sky : System.Math.Max(sky, fireLit[j * walkAcross + i]);
    }

    // ---- Herds

    uint HerdDraw(long herd, int use) => AdventureRule.Draw(seed ^ (int)(herd ^ herd >> 32), adventure ? adventureNo : 0, AnimalUse + 1 + use);

    // With each window made: the herd of a hunt, and those of the tiles it touches for the first time.
    void HerdsHere()
    {
        if (!animalsOn || animalsHeld || !WalkWindowReady || bigHeights == null || bigTemp == null) return;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        if (hunting && !huntPlaced)
        {
            huntPlaced = true;
            Animal first = HerdNear(-1 - huntsDone, "hunt");
            walkNote = first == null ? "no guanacos found near here" : $"there are guanacos: {ToThe(EastOf(WalkX, first.x), first.y - WalkY)}";
            herdAgainAt = animalClock + HerdAgain;
        }
        else if (hunting && !AdventureOver && animalClock >= herdAgainAt) // all of them far: another has come by, unseen; its signs pass near one
        {
            Animal near = Nearest(b => !b.touched);
            herdAgainAt = animalClock + (near == null || MetresTo(near.x, near.y) > HerdLost ? HerdAgain : 20.0);
            if (near == null || MetresTo(near.x, near.y) > HerdLost) HerdNear(-100000 - ++herdsAgain, "again");
        }
        for (long ty = FloorDiv(y0, WalkN); ty <= FloorDiv(y0 + walkAcross - 1, WalkN); ty++)
            for (long tx = FloorDiv(x0, WalkN); tx <= FloorDiv(x0 + walkAcross - 1, WalkN); tx++)
            {
                long id = CellTileId(tx, ty);
                if (!herdsDone.Add(id)) continue;
                Place heap = places.Find(p => p.tile == id && p.machine == DungHeap); // where there is one, its herd is near: NoiseLab.Places
                if (heap == null && HerdDraw(id, 0) % HerdOf >= HerdIn) continue;
                for (int t = 0; t < 24; t++)
                {
                    uint d = HerdDraw(id, 1 + t);
                    long x = tx * WalkN + (d & 0xFFu), y = ty * WalkN + (d >> 8 & 0xFFu);
                    if (heap != null && t < 16) { x = heap.x + (d >> 16 & 63u) - 32; y = heap.y + (d >> 22 & 63u) - 32; }
                    int before = animals.Count;
                    if (!Herd(id, x, y, HerdEats, !hunting)) continue;
                    Water water = MakeWater(x, y); // it came from there, if there is some
                    if (water != null) waters[id] = water;
                    double turn = (HerdDraw(id, 201) & 0xFFFFu) / 65536.0 * 2.0 * math.PI_DBL;
                    int past = MakePast(id, x, y, new List<(long, long)> { (x + (long)(90.0 * HourRule.Cosine(turn)), y + (long)(90.0 * HourRule.Sine(turn))) }, water);
                    herdsToTell.Add((id, "tile", animals.Count - before, x, y, past));
                    break;
                }
            }
    }

    // Some 45 to 75 m off, and first where there is something to eat. The way it came by passes some 12 m from who walks, and goes on. Its first animal.
    Animal HerdNear(long id, string why)
    {
        int before = animals.Count;
        for (int t = 0; t < 96; t++)
        {
            uint d = HerdDraw(id, 10 + t);
            double turn = (d & 0xFFFFu) / 65536.0 * 2.0 * math.PI_DBL, far = 38.0 + (d >> 16 & 0xFFu) / 255.0 * 24.0, cos = HourRule.Cosine(turn), sin = HourRule.Sine(turn);
            long x = WalkX + (long)System.Math.Floor(far * cos + 0.5), y = WalkY + (long)System.Math.Floor(far * sin + 0.5);
            if (!Herd(id, x, y, t < 64 ? HerdEats : 0.0, false)) continue;
            double side = (d >> 24 & 1u) == 0u ? 10.0 : -10.0;
            (long, long) At(double along, double off) => (WalkX + (long)System.Math.Round(along * cos - off * sin), WalkY + (long)System.Math.Round(along * sin + off * cos));
            int past = MakePast(id, x, y, new List<(long, long)> { At(0.0, side), At(-45.0, 2.0 * side) }, null);
            herdsToTell.Add((id, why, animals.Count - before, x, y, past));
            return animals[before];
        }
        herdsToTell.Add((id, why + ", no place", 0, WalkX, WalkY, 0));
        return null;
    }

    bool Herd(long id, long x, long y, double food, bool climate)
    {
        if (System.Math.Max(System.Math.Abs(EastOf(WalkX, x)), System.Math.Abs(y - WalkY)) < HerdFar) return false;
        if (!FootAt(x, y, out Foot f) || ModeOf(f) != StepRule.Walk || SenseRule.Food(f.type, f.thing) < food || climate && Celsius(f.warm) > HerdWarmest) return false;
        int many = HerdLeast + (int)(HerdDraw(id, 200) % HerdMore), born = 0;
        double drinks = walkWorld + (HerdDraw(id, 202) & 0xFFFFu) / 65536.0 * ThirstEach;
        for (int t = 0; t < 40 && born < many; t++)
        {
            uint d = HerdDraw(id, 210 + t);
            long ax = x + (t == 0 ? 0L : (long)(d % (2u * HerdReach + 1u)) - HerdReach), ay = y + (t == 0 ? 0L : (long)((d >> 8) % (2u * HerdReach + 1u)) - HerdReach);
            if (!FootAt(ax, ay, out Foot g) || ModeOf(g) != StepRule.Walk || AnimalAt(ax, ay) != null) continue;
            animals.Add(new Animal { id = ++animalsBorn, herd = id, x = ax, y = ay, faceX = (int)(d >> 16 & 1u) * 2 - 1, faceY = 0, turns = (int)(d >> 20 & 7u), wait = (d >> 24) / 128.0, drinksAt = drinks + 30.0 * born });
            born++;
        }
        return born > 0;
    }

    double MetresTo(long x, long y) { double dx = EastOf(WalkX, x), dy = y - WalkY; return WalkMetres * System.Math.Sqrt(dx * dx + dy * dy); }
    static string ToThe(double east, double north) => CompassNames[(Mathf.RoundToInt(Mathf.Atan2((float)north, (float)east) * Mathf.Rad2Deg / 45f) + 8) % 8];

    // ---- Time goes by: from SpendTime (NoiseLab.Body), with the window and who walks where they are now

    void AnimalsGoBy(double seconds, byte going, bool asleep)
    {
        gaitNow = going;
        if (!animalsOn || !WalkWindowReady || bigHeights == null || bigTemp == null) return;
        if (animals.Count == 0) { animalClock += seconds; return; }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        double sky = SenseRule.Light(SunHere.z, MoonLight), calm = SenseRule.Calm(System.Math.Sqrt(windX * windX + windY * windY));
        FootAt(WalkX, WalkY, out Foot me);
        animalRest += seconds;
        while (animalRest >= SenseRule.Tick - 1e-9)
        {
            animalRest -= SenseRule.Tick;
            animalClock += SenseRule.Tick;
            foreach (Animal a in animals) if (OnGround(a.x, a.y)) Attend(a, me, sky, calm, asleep);
            foreach (Animal a in animals)
            {
                if (!OnGround(a.x, a.y)) { a.yours.looks = false; a.yours.sure = System.Math.Max(0.0, a.yours.sure - 1.0); continue; }
                if (a.stunned > 0.0)
                {
                    a.stunned -= SenseRule.Tick;
                    a.gait = SenseRule.Still;
                    a.does = Stunned;
                    if (a.stunned <= 0.0) { a.does = Looking; a.wait = 0.0; }
                    continue;
                }
                a.wait -= SenseRule.Tick;
                for (int turns = 0; a.wait <= 0.0 && turns < 4; turns++) a.wait += Act(a);
            }
        }
        animalMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // What each of the two gets of the other in this tick.
    void Attend(Animal a, in Foot me, double sky, double calm, bool asleep)
    {
        FootAt(a.x, a.y, out Foot it);
        double dx = EastOf(WalkX, a.x) * WalkMetres, dy = (a.y - WalkY) * WalkMetres, far = System.Math.Max(WalkMetres, System.Math.Sqrt(dx * dx + dy * dy));
        double myEye = me.height + (sitting || gaitNow == SenseRule.Sneak ? 0.9 : Species.Person.eye), itsEye = it.height + Species.Guanaco.eye;
        double mySteps = SenseRule.Loud(me.type, me.thing) * SenseRule.Sounds(gaitNow) * Species.Person.treads, itsSteps = SenseRule.Loud(it.type, it.thing) * SenseRule.Sounds(a.gait) * Species.Guanaco.treads;
        SensesOf(a, it, me, WalkX, WalkY, dx, dy, gaitNow, sky, calm, out double seesMe, out double hearsMe, out double smellsMe); // NoiseLab.Insight
        double seesIt = !asleep && SenseRule.Faces(Species.Person.field, gaitNow == SenseRule.Still, faceX, faceY, dx, dy) ? SenseRule.Sight(Species.Person, Species.Guanaco, a.gait, SenseRule.Cover(it.type, it.thing, false), LightAt(a.x, a.y, sky)) : 0.0;
        double line = seesMe > far || seesIt > far ? LineBetween(WalkX, WalkY, myEye, a.x, a.y, itsEye) : 0.0; // the dear part, only when it can matter
        double hearsIt = asleep ? 0.0 : SenseRule.Hearing(Species.Person, itsSteps, calm, RiverAt(WalkX, WalkY), mySteps);
        if (a.stunned <= 0.0)
        {
            byte was = Learn(a.ofYou, seesMe * line / far, hearsMe / far, smellsMe / far, far, WalkX, WalkY, Species.Guanaco.memory, KeenLearns[animalKeen], out byte by);
            if (by == SenseRule.Hears && a.ofYou.sure >= SenseRule.Hint) ownNoise = animalClock + OwnShows;
            if (by == SenseRule.Smells && a.ofYou.sure >= SenseRule.Hint) ownSmell = animalClock + OwnShows;
            if (was < 2 && a.ofYou.sure >= SenseRule.Sure)
            {
                if (TraceBegin("noticed", WalkerCell)) { TraceAdd("animal", a.id); TraceAdd("by", SenseNames[by]); TraceAdd("with", a.ofYou.with); TraceAdd("shown", Shown(a) ? 1 : 0); TraceAdd("metres", far); TraceAdd("gait", SenseRule.GaitNames[gaitNow]); TraceEnd(); }
                // Who it is, only if one sees it. Since 0.14.29 one is also told of an unseen one that sees (Claudio, 2026-12-23: say why it knew).
                Notice(2, NoticedNote(Shown(a), a.ofYou.with));
            }
        }
        byte knew = Learn(a.yours, seesIt * line / far, hearsIt / far, 0.0, far, a.x, a.y, Species.Person.memory, 1.0, out byte mine);
        bool sees = a.yours.looks && a.yours.sure >= SenseRule.Sure;
        if (sees && !a.saw)
        {
            a.saw = true;
            if (TraceBegin("sees", WalkerCell)) { TraceAdd("animal", a.id); TraceAdd("metres", far); TraceAdd("does", DoesNames[a.does]); TraceEnd(); }
            Notice(0, "you see a guanaco: " + ToThe(dx, dy));
        }
        else if (knew < 1 && mine == SenseRule.Hears && a.yours.sure >= SenseRule.Hint) Notice(1, "you hear something: " + ToThe(dx, dy));
    }

    static readonly string[] SenseNames = { "none", "sight", "hearing", "smell", "the others" };

    static string NoticedNote(bool shown, byte with)
    {
        string who = shown ? "a guanaco" : "something";
        switch (with)
        {
            case 1: return who + " has seen you";
            case 2: return who + " has heard you";
            case 4: return who + " smells you";
        }
        return who + " knows of you: " + ((with & 1) != 0 ? "sight" : "") + ((with & 2) != 0 ? (with & 1) != 0 ? ", hearing" : "hearing" : "") + ((with & 4) != 0 ? ", smell" : "");
    }

    // The rule of the certainty. How sure it was before: 0 = not, 1 = of something, 2 = that it is there. by: the sense that tells it now, or None.
    static byte Learn(Belief k, double see, double hear, double smell, double far, long x, long y, double memory, double quick, out byte by)
    {
        double most = System.Math.Max(see, System.Math.Max(hear, smell)), before = k.sure;
        by = SenseRule.None;
        if (most > 1.0)
        {
            byte now = (byte)((see > 1.0 ? 1 : 0) | (hear > 1.0 ? 2 : 0) | (smell > 1.0 ? 4 : 0));
            k.with = before < SenseRule.Hint ? now : (byte)(k.with | now);
            by = see > 1.0 ? SenseRule.Sees : hear >= smell ? SenseRule.Hears : SenseRule.Smells;
            double doubt = by == SenseRule.Sees ? 0.0 : by == SenseRule.Smells ? 6.0 : System.Math.Min(5.0, System.Math.Max(1.0, System.Math.Floor(far / WalkMetres * 0.35 / System.Math.Min(hear, 3.0) + 0.5)));
            k.sure = System.Math.Min(100.0, k.sure + 28.0 * quick * System.Math.Min(most - 1.0, 2.0) * SenseRule.Tick);
            if (by == SenseRule.Sees) { k.x = x; k.y = y; }
            else
            {
                k.sure = System.Math.Min(k.sure, System.Math.Max(before, SenseRule.Sure + 5.0));
                if (doubt <= k.doubt || k.sure < SenseRule.Sure || k.by != SenseRule.Sees) // a zone, not the cell
                {
                    long side = 2 * (long)doubt + 1;
                    k.x = FloorDiv(x, side) * side + (long)doubt;
                    k.y = FloorDiv(y, side) * side + (long)doubt;
                }
            }
            k.doubt = doubt;
            k.by = by;
            k.looks = by == SenseRule.Sees && k.sure >= SenseRule.Hint;
        }
        else
        {
            k.looks = false;
            k.sure = System.Math.Max(0.0, k.sure - 100.0 / memory * SenseRule.Tick);
            k.doubt = System.Math.Min(9.0, k.doubt + 0.25 * SenseRule.Tick);
        }
        return (byte)(before >= SenseRule.Sure ? 2 : before >= SenseRule.Hint ? 1 : 0);
    }

    // Told once in a while for each kind of news, and it stops who goes on their own to where a tap asked.
    void Notice(int kind, string note)
    {
        if (animalClock - saidAt[kind] < 30.0) return;
        saidAt[kind] = animalClock;
        senseNote = note;
        if (battery == null) DropGoal("noticed");
    }

    // The note, once: after what a step or a tick has written.
    void TellNotice()
    {
        if (senseNote == "") return;
        walkNote = noticeSaid = senseNote;
        noticeAt = Time.unscaledTime;
        senseNote = "";
    }

    // ---- What it does, and how many seconds that takes

    double Act(Animal a)
    {
        Belief k = a.ofYou;
        double own = 0.28, best = own, sure = System.Math.Min(1.0, k.sure / 100.0), fears = Species.Guanaco.fears;
        bool thirsty = k.sure < SenseRule.Hint && Thirsty(a); // NoiseLab.Tracks
        byte does = thirsty ? Drinking : Grazing;
        void Worth(byte what, double value) { if (value > best) { best = value; does = what; } }
        if (k.sure >= SenseRule.Hint)
        {
            double dx = EastOf(a.x, k.x), dy = k.y - a.y, far = System.Math.Max(WalkMetres, WalkMetres * System.Math.Sqrt(dx * dx + dy * dy)), near = System.Math.Min(1.0, System.Math.Max(0.0, 1.25 - far / KeenFlees[animalKeen]));
            if (k.sure < SenseRule.Sure) Worth(Looking, 0.3 + 0.35 * sure);
            else
            {
                Worth(Watching, 0.5 * fears * sure + 0.12);
                if (!a.warned) Worth(Warning, 0.98 * fears * sure);
            }
            Worth(Fleeing, fears * sure * near + (a.does == Fleeing ? KeepsFleeing : 0.0));
        }
        if (does != a.does)
        {
            if (TraceBegin("animal", WalkerCell)) { TraceAdd("animal", a.id); TraceAdd("does", DoesNames[does]); TraceAdd("was", DoesNames[a.does]); TraceAdd("metres", MetresTo(a.x, a.y)); TraceAdd("sure", k.sure); TraceEnd(); }
            a.does = does;
        }
        switch (does)
        {
            case Looking: case Watching:
                TurnTo(a, k);
                a.gait = SenseRule.Still;
                return 1.0;
            case Warning:
                TurnTo(a, k);
                a.gait = SenseRule.Still;
                a.warned = true;
                foreach (Animal g in animals)
                {
                    if (g == a || g.herd != a.herd || g.stunned > 0.0) continue;
                    g.warned = true;
                    if (g.ofYou.sure >= SenseRule.Sure) continue;
                    g.ofYou.sure = SenseRule.Sure + 5.0;
                    g.ofYou.x = k.x;
                    g.ofYou.y = k.y;
                    g.ofYou.doubt = k.doubt;
                    g.ofYou.by = SenseRule.Told;
                }
                if (restMode != 2 && MetresTo(a.x, a.y) < 60.0) // its call carries
                {
                    if (!a.yours.looks) { a.yours.x = a.x; a.yours.y = a.y; a.yours.doubt = 2.0; a.yours.by = SenseRule.Hears; }
                    a.yours.sure = System.Math.Max(a.yours.sure, SenseRule.Sure);
                    Notice(3, "a guanaco calls: " + ToThe(EastOf(WalkX, a.x), a.y - WalkY));
                }
                return 1.0;
            case Fleeing:
                return Flee(a, k);
            case Drinking:
                a.warned = false;
                return GoDrink(a);
            default:
                a.warned = false;
                return Graze(a);
        }
    }

    void TurnTo(Animal a, Belief k)
    {
        int dx = System.Math.Sign(EastOf(a.x, k.x)), dy = System.Math.Sign(k.y - a.y);
        if (dx != 0 || dy != 0) { a.faceX = dx; a.faceY = dy; }
    }

    static void Way(int d, out int dx, out int dy) { dx = d == 0 || d == 3 || d == 5 ? -1 : d == 2 || d == 4 || d == 7 ? 1 : 0; dy = d < 3 ? -1 : d < 5 ? 0 : 1; }

    // Seconds of its step to a neighbour; 0 = it does not go there.
    double StepOf(Animal a, in Foot from, int dx, int dy, byte how)
    {
        long x = a.x + dx, y = a.y + dy;
        if (!FootAt(x, y, out Foot f) || AnimalAt(x, y, a) != null || y == WalkY && EastOf(x, WalkX) == 0) return 0.0;
        byte mode = ModeOf(f);
        if (mode == StepRule.Blocked || mode == StepRule.Swim) return 0.0;
        double run = WalkMetres * (dx != 0 && dy != 0 ? 1.4142135623730951 : 1.0);
        return StepRule.Milliseconds(mode, f.type, f.thing, f.depth, f.speed, f.height - from.height, run) * SenseRule.Takes(how) / 1000.0 / Species.Guanaco.speed;
    }

    double Go(Animal a, int dx, int dy, byte how, double seconds)
    {
        long x = a.x, y = a.y;
        a.x += dx;
        a.y += dy;
        a.slide.Add(a.x, a.y);
        LeavePrint(a, x, y); // NoiseLab.Tracks
        a.faceX = dx;
        a.faceY = dy;
        a.gait = how;
        return seconds;
    }

    // To the neighbour that takes it farthest for its time, with a look at the cells behind it so as not to run against a wood.
    double Flee(Animal a, Belief k)
    {
        FootAt(a.x, a.y, out Foot here);
        double kx = EastOf(a.x, k.x), ky = k.y - a.y, now = System.Math.Sqrt(kx * kx + ky * ky), best = double.NegativeInfinity, takes = 0.0;
        int bestX = 0, bestY = 0;
        for (int d = 0; d < 8; d++)
        {
            Way(d, out int dx, out int dy);
            double seconds = StepOf(a, here, dx, dy, SenseRule.Run);
            if (seconds <= 0.0) continue;
            int shut = 0;
            for (int s = 2; s <= 4; s++) if (!FootAt(a.x + dx * s, a.y + dy * s, out Foot f) || ModeOf(f) == StepRule.Blocked || ModeOf(f) == StepRule.Swim) shut++;
            double gains = System.Math.Sqrt((kx - dx) * (kx - dx) + (ky - dy) * (ky - dy)) - now - 0.4 * seconds - 0.3 * shut + (dx == a.faceX && dy == a.faceY ? 0.15 : 0.0);
            if (gains > best) { best = gains; bestX = dx; bestY = dy; takes = seconds; }
        }
        if (takes > 0.0) return Go(a, bestX, bestY, SenseRule.Run, takes);
        a.gait = SenseRule.Still;
        return 0.5;
    }

    static long CellKey(long x, long y) => y * CellsAround + (x % CellsAround + CellsAround) % CellsAround;

    // Four bites and a step, to where there is more to eat and not far from the others.
    double Graze(Animal a)
    {
        a.turns++;
        if (a.turns % 5 != 0)
        {
            a.gait = SenseRule.Still;
            eaten[CellKey(a.x, a.y)] = walkWorld;
            if (FootAt(a.x, a.y, out Foot bitten)) LeaveBite(a, bitten);
            return 1.5;
        }
        FootAt(a.x, a.y, out Foot here);
        double midX = 0.0, midY = 0.0, best = double.NegativeInfinity, takes = 0.0;
        int many = 0, bestX = 0, bestY = 0;
        foreach (Animal g in animals) if (g.herd == a.herd) { midX += EastOf(a.x, g.x); midY += g.y - a.y; many++; }
        midX /= many;
        midY /= many;
        uint draw = AdventureRule.Draw(seed ^ a.id * 7919, a.turns, AnimalUse - 1);
        for (int d = 0; d < 8; d++)
        {
            Way(d, out int dx, out int dy);
            double seconds = StepOf(a, here, dx, dy, SenseRule.Walk);
            if (seconds <= 0.0) continue;
            FootAt(a.x + dx, a.y + dy, out Foot f);
            double food = SenseRule.Food(f.type, f.thing), away = System.Math.Sqrt((midX - dx) * (midX - dx) + (midY - dy) * (midY - dy));
            if (eaten.TryGetValue(CellKey(a.x + dx, a.y + dy), out double when)) food *= 0.2 + 0.8 * System.Math.Min(1.0, (walkWorld - when) / EatenFor);
            double value = food + 0.6 * (draw >> 4 * d & 15u) / 15.0 - 0.15 * System.Math.Max(0.0, away - HerdReach) - 0.1 * seconds;
            if (value > best) { best = value; bestX = dx; bestY = dy; takes = seconds; }
        }
        if (takes > 0.0) return Go(a, bestX, bestY, SenseRule.Walk, takes);
        a.gait = SenseRule.Still;
        return 1.0;
    }

    string AnimalSummary()
    {
        if (!animalsOn) return "animals: off";
        int here = 0;
        foreach (Animal a in animals) if (OnGround(a.x, a.y)) here++;
        return $"animals: {animals.Count} born, {here} on this ground; {animalClock:0.0} s of theirs, the last ones in {animalMs:0.00} ms; wind {System.Math.Sqrt(windX * windX + windY * windY):0.0} m/s to the {ToThe(windX, windY)}; {SenseSummary()}; {SignSummary()}; {ItemSummary()}; {PlaceSummary()}; {WoodSummary()}";
    }
}
