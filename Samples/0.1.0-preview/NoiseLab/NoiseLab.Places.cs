using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// PL-14: places with a story. Asked for by Claudio on 2026-12-24. Research and design: Documentation~/research/2026-12-24-places-and-machines.md;
// the catalogue, with the real places each one comes from: Documentation~/reference/places-catalog.md.
//
// - After the machines of Brogue (Brian Walker, 2018): a place is a table, not a plan. Where it may be, and its parts, each with how many, how far from
//   the middle, on what ground and how far from one another. A part that does not reach its least undoes the whole, and another spot is tried, ten times.
// - It takes a ground that was there and is found fit; nothing of it is dug. Its parts are laid over the cells (things, items, signs, marks): the tiles,
//   the Door and the maps are the same with places or without.
// - A place belongs to the world and not to the game: its draw is the seed's and the tile's. What one does there is of the game.
// - Each one has a signal, seen or heard from afar, and a reaction: something of the game that it changes.
// - Whole within one tile of 305 m, so that it does not depend on which others are kept.
public partial class NoiseLab
{
    // What a part puts on its cell; Needs puts nothing: it only asks that so many are there.
    enum Puts { Needs, Mark, Item, Thing, Sign, Fly, Frog }

    const byte Carcass = 1, OldBones = 2, GiantBones = 3, Ash = 4, Heap = 5, Flakes = 6, Leaves = 7;
    const int Lagoon = 0, PumaKill = 1, Thirst = 2, Winter = 3, Giants = 4, DungHeap = 5, Blind = 6, Hearth = 7, Apacheta = 8, Knapping = 9, Bed = 10;

    sealed class Part
    {
        public Puts puts;
        public byte what;
        public int least, most;
        public double near, far, apart;                     // cells from the middle; from one another
        public bool toWater;                                // only on the side of the water
        public double newest, oldest;                       // hours, of a sign
        public System.Func<PlaceGround, int, bool> on;      // null = where one can stand
    }

    sealed class Machine
    {
        public string name, note;
        public int oneIn;                                   // it is tried in one of so many tiles
        public System.Func<PlaceGround, int, bool> from;    // where its middle may be
        public Part[] parts;
    }

    static readonly Machine[] Machines = // the numbers, ours, but for what the research says
    {
        new Machine { name = "lagoon", note = "a lagoon with fireflies", oneIn = 1, from = (g, k) => g.pond[k] == 1 && g.Stands(k) && g.Warm(k) > 6.0, parts = new[]
        {
            new Part { puts = Puts.Needs, least = 40, most = 40, near = 0, far = 13, on = (g, k) => g.pond[k] == 0 },
            new Part { puts = Puts.Needs, least = 5, most = 5, near = 0, far = 15, on = (g, k) => IsTree(g.Thing(k)) },
            new Part { puts = Puts.Fly, least = 12, most = 34, near = 1, far = 15, apart = 1.5, on = (g, k) => g.pond[k] <= 6 && g.mode[k] != StepRule.Blocked && g.mode[k] != StepRule.Swim },
            new Part { puts = Puts.Frog, least = 3, most = 6, near = 0, far = 14, apart = 4, on = (g, k) => g.pond[k] <= 1 && g.Stands(k) },
        } },
        new Machine { name = "puma kill", note = "a dead guanaco", oneIn = 6, from = (g, k) => g.Stands(k) && g.water[k] > 4 && g.Warm(k) < 22.0 && (g.t.types[k] == CellJob.Scrub || g.t.types[k] == CellJob.Forest || (g.Thing(k) & CoverRule.KindBits) == CoverRule.Shrub), parts = new[]
        {
            new Part { puts = Puts.Mark, what = Carcass, least = 1, most = 1 },
            new Part { puts = Puts.Item, what = Stick, least = 2, most = 3, near = 1, far = 1.5 },
            new Part { puts = Puts.Item, what = Bone, least = 1, most = 1, near = 1, far = 2.5 },
            new Part { puts = Puts.Sign, what = Paw, least = 5, most = 9, near = 2, far = 15, apart = 1.5, newest = 2, oldest = 20 },
        } },
        new Machine { name = "thirst", note = "a dead guanaco", oneIn = 6, from = (g, k) => g.Stands(k) && g.water[k] > 60 && g.Warm(k) > 13.0 && g.Open(k), parts = new[]
        {
            new Part { puts = Puts.Mark, what = OldBones, least = 1, most = 1 },
            new Part { puts = Puts.Item, what = Bone, least = 1, most = 2, near = 1, far = 2.5 },
        } },
        new Machine { name = "winter", note = "several dead guanacos", oneIn = 2, from = (g, k) => g.Stands(k) && g.water[k] >= 3 && g.water[k] <= 9 && g.Warm(k) < 8.0, parts = new[]
        {
            new Part { puts = Puts.Mark, what = OldBones, least = 3, most = 6, near = 0, far = 9, apart = 2.5 },
            new Part { puts = Puts.Item, what = Bone, least = 1, most = 3, near = 0, far = 10 },
        } },
        new Machine { name = "giants", note = "huge bones", oneIn = 4, from = (g, k) => g.Stands(k) && g.pond[k] >= 3 && g.pond[k] <= 9, parts = new[]
        {
            new Part { puts = Puts.Needs, least = 30, most = 30, near = 0, far = 15, on = (g, k) => g.pond[k] == 0 },
            new Part { puts = Puts.Mark, what = GiantBones, least = 3, most = 5, near = 0, far = 9, apart = 3 },
        } },
        new Machine { name = "dung heap", note = "a dung heap of guanacos", oneIn = 3, from = (g, k) => g.Stands(k) && g.Open(k) && g.t.types[k] != CellJob.Sand && g.Warm(k) < HerdWarmest, parts = new[]
        {
            new Part { puts = Puts.Needs, least = 60, most = 60, near = 0, far = 7, on = (g, k) => g.Open(k) },
            new Part { puts = Puts.Sign, what = Dung, least = 8, most = 14, near = 0, far = 3.2, newest = 0.2, oldest = 20 },
            new Part { puts = Puts.Sign, what = Dust, least = 1, most = 3, near = 5, far = 11, apart = 4, newest = 1, oldest = 30, on = (g, k) => g.Open(k) },
            new Part { puts = Puts.Sign, what = Print, least = 5, most = 10, near = 4, far = 14, apart = 1.5, newest = 0.2, oldest = 5 },
        } },
        new Machine { name = "blind", note = "a hunter's blind", oneIn = 2, from = (g, k) => g.Stands(k) && g.Open(k) && g.water[k] >= 8 && g.water[k] <= 18, parts = new[]
        {
            new Part { puts = Puts.Thing, what = CoverRule.Boulder | 1 << CoverRule.LevelShift, least = 4, most = 7, near = 1.5, far = 2.5, toWater = true },
            new Part { puts = Puts.Item, what = Stone, least = 2, most = 3, near = 0, far = 1.4 },
        } },
        new Machine { name = "hearth", note = "an old hearth", oneIn = 2, from = (g, k) => g.Stands(k) && (g.t.roofs != null && g.t.roofs[k] != GroundCell.Sky || g.InLee(k)), parts = new[]
        {
            new Part { puts = Puts.Mark, what = Ash, least = 1, most = 1 },
            new Part { puts = Puts.Item, what = Stick, least = 2, most = 4, near = 1, far = 4 },
        } },
        // The two of 2026-12-26, for the grounds where a story had one kind only (Claudio: «demasiados iguales seguidos»). After the rest, so that no other place moves.
        new Machine { name = "apacheta", note = "a heap of stones by the way", oneIn = 2, from = (g, k) => g.Stands(k) && g.water[k] > 6 && (g.t.types[k] == CellJob.Rock || g.t.types[k] == CellJob.Gravel || g.Open(k)), parts = new[]
        {
            new Part { puts = Puts.Needs, least = 45, most = 45, near = 0, far = 5, on = (g, k) => g.mode[k] == StepRule.Walk && !IsTree(g.Thing(k)) },
            new Part { puts = Puts.Mark, what = Heap, least = 1, most = 1 },
            new Part { puts = Puts.Item, what = Stone, least = 2, most = 4, near = 1, far = 3 },
        } },
        new Machine { name = "knapping", note = "a place where stone was worked", oneIn = 2, from = (g, k) => g.Stands(k) && g.water[k] >= 3 && g.t.types[k] != CellJob.Snow, parts = new[]
        {
            new Part { puts = Puts.Mark, what = Flakes, least = 3, most = 5, near = 0, far = 2.5 },
            new Part { puts = Puts.Item, what = Stone, least = 1, most = 3, near = 1, far = 4 },
        } },
        new Machine { name = "bed", note = "a bed of branches", oneIn = 2, from = (g, k) => g.Stands(k) && g.ByTree(k), parts = new[] // of the woods, where there was only the puma's
        {
            new Part { puts = Puts.Mark, what = Leaves, least = 1, most = 1 },
            new Part { puts = Puts.Item, what = Stick, least = 1, most = 3, near = 1, far = 3 },
        } },
    };

    const int PlaceUse = 40000, PlaceTries = 10; // draws (AdventureRule.Draw); spots tried for each
    const int PlaceRoom = 17;                    // cells between a middle and the edge of its tile: no part goes farther
    const double PlacesApart = 45.0;             // cells between two middles
    const int MarkFrom = 12;     // cells from which one of its marks is seen, by day
    // Cells from which each place is found and what happened there is told: beside it, and nearer the smaller it is (Claudio, 2026-12-26: it was told from
    // ten cells, before one had seen of what). As Machines.
    static readonly int[] PlaceTold = { 9, 5, 5, 7, 7, 5, 5, 4, 5, 4, 4 };
    const double CondorsFrom = 300.0, LightsFrom = 90.0, FrogsFrom = 60.0; // metres to its signal
    const double CarrionFrom = 90.0, DungFrom = 70.0; // metres down a good wind from which one smells it (ours: larger than life)
    const int BlindFrom = 32;                    // cells from which stones set by hand stand out by day
    const double FliesHush = 15.0, FrogsHush = 30.0;  // seconds of the animals' clock
    const double FrogLoud = 1e5;                 // at a metre: 50 dB each, as a river at 1 m/s (ours: they are louder)

    // A tile as a machine asks for it: only what is the ground's, without the tide or the snow of the day.
    sealed class PlaceGround
    {
        public CellTile t;
        public byte[] mode, water, pond;         // how one is on it; cells to the nearest fresh water, and to the nearest that is still or a marsh. 255 = far
        public byte Thing(int k) => t.things != null ? t.things[k] : CoverRule.None;
        public bool Stands(int k) => mode[k] == StepRule.Walk && t.types[k] > CellJob.Shallow;
        public double Warm(int k) => Celsius(t.temp[k]);
        public bool Open(int k) => mode[k] == StepRule.Walk && Thing(k) == CoverRule.None && (t.types[k] == CellJob.Grass || t.types[k] == CellJob.Bare || t.types[k] == CellJob.Scrub || t.types[k] == CellJob.Sand);
        public bool ByTree(int k)
        {
            foreach (int n in new[] { k - 1, k + 1, k - WalkN, k + WalkN }) if (mode[n] == StepRule.Blocked && IsTree(Thing(n))) return true;
            return false;
        }
        public bool InLee(int k)                 // beside a boulder that shuts the way
        {
            foreach (int n in new[] { k - 1, k + 1, k - WalkN, k + WalkN }) if (mode[n] == StepRule.Blocked && (Thing(n) & CoverRule.KindBits) == CoverRule.Boulder) return true;
            return false;
        }
    }

    sealed class Fly { public long x, y, waterX, waterY; public bool water; public uint own; public double hush = -1.0; }

    sealed class Place
    {
        public int machine;
        public long tile, x, y;
        public bool found, signalled;
        public double frogsHush = -1.0;
        public readonly List<(Part part, long x, long y, int dx, int dy, double hours)> pieces = new List<(Part, long, long, int, int, double)>();
        public readonly List<Fly> flies = new List<Fly>();
        public readonly List<(long x, long y)> frogs = new List<(long, long)>();
    }

    readonly List<Place> places = new List<Place>();
    readonly HashSet<long> placesDone = new HashSet<long>();
    readonly Dictionary<long, byte> placeThings = new Dictionary<long, byte>();
    readonly Dictionary<long, (byte what, int machine, long x, long y)> placeMarks = new Dictionary<long, (byte, int, long, long)>();
    bool fliesOut;
    float placeMs;

    bool PlacesOn => TorchBurns && animalsOn; // NoiseLab.Items: of a game, an adventure or a battery

    void ForgetPlaces()
    {
        places.Clear();
        placesDone.Clear();
        placeThings.Clear();
        placeMarks.Clear();
        ForgetCondors(); // NoiseLab.Condors
        fliesOut = false;
    }

    // ---- To make them

    uint PlaceDraw(long tile, int use) => AdventureRule.Draw(seed ^ (int)(tile ^ tile >> 32), 0, PlaceUse + use);

    PlaceGround PlaceGroundOf(CellTile t)
    {
        var g = new PlaceGround { t = t, mode = new byte[WalkN * WalkN], water = new byte[WalkN * WalkN], pond = new byte[WalkN * WalkN] };
        for (int k = 0; k < g.mode.Length; k++)
        {
            double speed = t.flowX == null ? 0.0 : System.Math.Sqrt((double)t.flowX[k] * t.flowX[k] + (double)t.flowY[k] * t.flowY[k]);
            g.mode[k] = StepRule.Mode(t.types[k], g.Thing(k), t.depths[k], speed);
            bool fresh = t.types[k] <= CellJob.Shallow && t.depths[k] > 0f && !TideRule.IsSea(t.types[k], t.depths[k], t.heights[k], threshold, MetresPerHeight);
            g.water[k] = (byte)(fresh ? 0 : 255);
            g.pond[k] = (byte)(fresh && speed < 0.15 || t.types[k] == CellJob.Marsh ? 0 : 255); // still water or wetland: the fireflies of the genus Chile has live in both
        }
        foreach (byte[] far in new[] { g.water, g.pond }) // there and back: a cell is one more than the nearest around it
        {
            for (int j = 0; j < WalkN; j++) for (int i = 0; i < WalkN; i++) { Ask(far, i, j, i - 1, j); Ask(far, i, j, i, j - 1); Ask(far, i, j, i - 1, j - 1); Ask(far, i, j, i + 1, j - 1); }
            for (int j = WalkN - 1; j >= 0; j--) for (int i = WalkN - 1; i >= 0; i--) { Ask(far, i, j, i + 1, j); Ask(far, i, j, i, j + 1); Ask(far, i, j, i + 1, j + 1); Ask(far, i, j, i - 1, j + 1); }
        }
        return g;

        void Ask(byte[] far, int i, int j, int ni, int nj)
        {
            if (ni < 0 || nj < 0 || ni >= WalkN || nj >= WalkN) return;
            int by = far[nj * WalkN + ni] + 1, k = j * WalkN + i;
            if (by < far[k]) far[k] = (byte)by;
        }
    }

    // Those of a tile. The same from anywhere and at any time.
    List<Place> MakePlaces(long tx, long ty, CellTile t)
    {
        var made = new List<Place>();
        long id = CellTileId(tx, ty);
        PlaceGround g = null;
        var can = new List<int>();
        for (int m = 0; m < Machines.Length; m++)
        {
            Machine how = Machines[m];
            if (PlaceDraw(id, m * 4000) % (uint)how.oneIn != 0u) continue;
            g ??= PlaceGroundOf(t);
            can.Clear();
            for (int j = PlaceRoom; j < WalkN - PlaceRoom; j += 2) // one of each two rows and columns is enough to look at
                for (int i = PlaceRoom; i < WalkN - PlaceRoom; i += 2) if (how.from(g, j * WalkN + i)) can.Add(j * WalkN + i);
            for (int s = 0; s < PlaceTries && can.Count > 0; s++)
            {
                int k = can[(int)(PlaceDraw(id, m * 4000 + 1 + s) % (uint)can.Count)], i = k % WalkN, j = k / WalkN;
                long x = tx * WalkN + i, y = ty * WalkN + j;
                if (made.Exists(p => (p.x - x) * (p.x - x) + (p.y - y) * (p.y - y) < PlacesApart * PlacesApart)) continue;
                var place = new Place { machine = m, tile = id, x = x, y = y };
                if (!BuildPlace(place, g, id, k, m * 4000 + 100 + s * 390)) continue;
                made.Add(place);
                break;
            }
        }
        return made;
    }

    // Its parts, in their order, each on cells that none has taken. False: one of them is not enough.
    bool BuildPlace(Place place, PlaceGround g, long id, int middle, int use)
    {
        int mi = middle % WalkN, mj = middle / WalkN;
        var taken = new HashSet<int>();
        var can = new List<int>();
        double waterX = 0.0, waterY = 0.0;
        for (int b = -PlaceRoom, best = int.MaxValue; b <= PlaceRoom; b++)
            for (int a = -PlaceRoom; a <= PlaceRoom; a++)
                if (g.water[(mj + b) * WalkN + mi + a] == 0 && a * a + b * b < best) { best = a * a + b * b; waterX = a; waterY = b; }
        foreach (Part part in Machines[place.machine].parts)
        {
            can.Clear();
            int reach = (int)System.Math.Ceiling(part.far);
            for (int b = -reach; b <= reach; b++)
                for (int a = -reach; a <= reach; a++)
                {
                    double far = math.sqrt((double)(a * a + b * b));
                    int k = (mj + b) * WalkN + mi + a;
                    if (far < part.near || far > part.far || part.toWater && a * waterX + b * waterY <= 0.0) continue;
                    if (part.on != null ? !part.on(g, k) : !g.Stands(k)) continue;
                    if (part.puts == Puts.Needs || !taken.Contains(k)) can.Add(k);
                }
            if (can.Count < part.least) return false;
            if (part.puts == Puts.Needs) continue;
            int many = part.least + (int)(PlaceDraw(id, use++) % (uint)(part.most - part.least + 1)), laid = 0;
            var laidAt = new List<int>();
            while (laid < many && can.Count > 0)
            {
                uint d = PlaceDraw(id, use++);
                int at = (int)(d % (uint)can.Count), k = can[at], i = k % WalkN, j = k / WalkN;
                can[at] = can[can.Count - 1];
                can.RemoveAt(can.Count - 1);
                if (laidAt.Exists(o => (o % WalkN - i) * (o % WalkN - i) + (o / WalkN - j) * (o / WalkN - j) < part.apart * part.apart)) continue;
                laid++;
                laidAt.Add(k);
                if (part.puts != Puts.Fly) taken.Add(k);
                long x = place.x + i - mi, y = place.y + j - mj;
                if (part.puts == Puts.Frog) place.frogs.Add((x, y));
                else if (part.puts == Puts.Fly) place.flies.Add(FlyAt(g, x, y, i, j, d));
                else place.pieces.Add((part, x, y, System.Math.Sign(i - mi), System.Math.Sign(j - mj), part.newest + (part.oldest - part.newest) * (d >> 20) / 4095.0));
            }
            if (laid < part.least) return false;
        }
        return true;
    }

    // Its light in the water: on the nearest of the pond, if there is some within three cells.
    static Fly FlyAt(PlaceGround g, long x, long y, int i, int j, uint own)
    {
        var fly = new Fly { x = x, y = y, own = own };
        int best = 14;
        for (int b = -3; b <= 3; b++)
            for (int a = -3; a <= 3; a++)
                if ((a != 0 || b != 0) && g.pond[(j + b) * WalkN + i + a] == 0 && g.t.types[(j + b) * WalkN + i + a] <= CellJob.Shallow && a * a + b * b < best) { best = a * a + b * b; fly.waterX = x + a; fly.waterY = y + b; fly.water = true; }
        return fly;
    }

    // With each window, once cut out of its tiles: those of the tiles it touches for the first time, and the stones they lay on its cells.
    void PlacesHere(long x0, long y0, int across, Color32[] colours)
    {
        if (!PlacesOn || animalsHeld) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        for (long ty = FloorDiv(y0, WalkN); ty <= FloorDiv(y0 + across - 1, WalkN); ty++)
            for (long tx = FloorDiv(x0, WalkN); tx <= FloorDiv(x0 + across - 1, WalkN); tx++)
            {
                if (!cellTiles.TryGetValue(CellTileId(tx, ty), out CellTile t) || !placesDone.Add(CellTileId(tx, ty))) continue;
                foreach (Place p in MakePlaces(tx, ty, t)) { CondorsNear(p); Lay(p); }
            }
        if (cellThings != null)
            foreach (KeyValuePair<long, byte> at in placeThings)
            {
                long y = FloorDiv(at.Key, CellsAround), i = EastOf(x0, at.Key - y * CellsAround), j = y - y0;
                if (i < 0 || j < 0 || i >= across || j >= across) continue;
                cellThings[j * across + i] = at.Value;
                colours[j * across + i] = Color32.Lerp(colours[j * across + i], new Color32(0xA8, 0xA6, 0x9C, 255), 0.7f);
            }
        placeMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    void Lay(Place p)
    {
        places.Add(p);
        foreach (var piece in p.pieces)
        {
            long key = CellKey(piece.x, piece.y);
            switch (piece.part.puts)
            {
                case Puts.Mark: placeMarks[key] = (piece.part.what, p.machine, piece.x, piece.y); break;
                case Puts.Thing: placeThings[key] = piece.part.what; break;
                case Puts.Item: if (!itemsFell.ContainsKey(key)) itemsFell[key] = (piece.part.what, 1); break;
                case Puts.Sign: signs[key] = new Sign { x = piece.x, y = piece.y, kind = piece.part.what, dx = piece.dx, dy = piece.dy, herd = piece.part.what == Paw ? -7 - p.tile : p.tile, when = walkWorld - 3600.0 * piece.hours }; break;
            }
        }
        if (TraceBegin("place", WalkerCell)) { TraceAdd("is", Machines[p.machine].name); TraceAdd("metres", MetresTo(p.x, p.y)); TraceAdd("atX", p.x); TraceAdd("atY", p.y); TraceEnd(); }
    }

    // ---- What they do

    bool FrogsSing(Place p) => p.frogs.Count > 0 && fliesOut && animalClock >= p.frogsHush;
    bool CondorsOver(Place p) => p.machine == PumaKill && SunHere.z > 0.05;

    // From SpendTime, after the animals: who goes by puts the lights out around, hushes the frogs and drives the condors off.
    void PlacesGoBy(byte going)
    {
        foreach (Place p in places)
        {
            if (p.flies.Count == 0 || !fliesOut) continue;
            Startles(p, WalkX, WalkY, going == SenseRule.Sneak ? 2 : going == SenseRule.Walk ? 5 : going == SenseRule.Run ? 10 : 0, true);
            foreach (Animal a in animals) if (OnGround(a.x, a.y)) Startles(p, a.x, a.y, a.gait == SenseRule.Run ? 10 : a.gait == SenseRule.Walk ? 4 : 0, false);
        }
    }

    void Startles(Place p, long x, long y, int cells, bool me)
    {
        if (cells == 0) return;
        foreach (Fly f in p.flies)
        {
            long dx = EastOf(f.x, x), dy = y - f.y;
            if (dx * dx + dy * dy <= cells * cells) f.hush = animalClock + FliesHush;
        }
        foreach ((long fx, long fy) in p.frogs)
        {
            long dx = EastOf(fx, x), dy = y - fy;
            if (4 * (dx * dx + dy * dy) > 9 * cells * cells) continue; // half as far again: they feel the ground
            if (!me && FrogsSing(p) && MetresTo(p.x, p.y) < FrogsFrom) Notice(4, "the frogs go quiet: " + ToThe(EastOf(WalkX, p.x), p.y - WalkY));
            p.frogsHush = animalClock + FrogsHush;
            break;
        }
    }

    // On what the river drowns (MakeRiverLoud): the frogs drown as much.
    void FrogsLoud()
    {
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        double metres2 = WalkMetres * WalkMetres;
        foreach (Place p in places)
        {
            if (!FrogsSing(p)) continue;
            foreach ((long fx, long fy) in p.frogs)
            {
                long i = EastOf(x0, fx), j = fy - y0;
                if (i < -40 || j < -40 || i > walkAcross + 40 || j > walkAcross + 40) continue;
                for (int k = 0; k < riverLoud.Length; k++)
                {
                    double dx = k % walkAcross - i, dy = k / walkAcross - j;
                    riverLoud[k] += (float)(FrogLoud / System.Math.Max(1.0, (dx * dx + dy * dy) * metres2));
                }
            }
        }
    }

    // With each window, after the view: what one finds, or what calls from afar. One thing told at a time.
    void PlacesSeen()
    {
        int me = WalkWindowReady ? WalkerCell : -1;
        if (!PlacesOn || me < 0 || bigTemp == null) return;
        fliesOut = SunHere.z < -0.02 && Celsius(bigTemp[me]) + walkAir > 6.0;
        if (places.Count == 0 && placeMarks.Count == 0 && condorsFar.Count == 0) return;
        byte[] seen = viewShade != null && views.Count > 0 ? views[views.Count - 1].seen : null;
        double sky = SenseRule.Light(SunHere.z, MoonLight);
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        bool Sees(long x, long y, int from)
        {
            long far = System.Math.Max(System.Math.Abs(EastOf(WalkX, x)), System.Math.Abs(y - WalkY)), i = EastOf(x0, x), j = y - y0;
            return far <= 1 || far <= from && i >= 0 && j >= 0 && i < walkAcross && j < walkAcross && (seen == null || seen[j * walkAcross + i] != 0) && (far <= System.Math.Max(from / 2, 5) || LightAt(x, y, sky) >= 0.3);
        }
        bool InPicture(long x, long y) // of what is on the screen now, by the zoom, and off its edge; one stands in the middle of it
        {
            int half = (FarOn ? walkAcross : walkAcross / Near) / 2 - 2;
            return System.Math.Abs(EastOf(WalkX, x)) <= half && System.Math.Abs(y - WalkY) <= half;
        }
        foreach (KeyValuePair<long, (byte what, int machine, long x, long y)> at in placeMarks)
            if (!itemsFound.Contains(at.Key) && Sees(at.Value.x, at.Value.y, at.Value.what == GiantBones || at.Value.what == Heap ? 2 * MarkFrom : MarkFrom)) itemsFound.Add(at.Key);
        if (AdventureOver) return;
        foreach (Place p in places)
        {
            if (p.found) continue;
            double metres = MetresTo(p.x, p.y);
            string note = null;
            if (Sees(p.x, p.y, PlaceTold[p.machine]) && InPicture(p.x, p.y)) note = p.machine == Lagoon && !fliesOut ? "a lagoon among trees" : CondorsOver(p) ? "a dead guanaco under condors" : Machines[p.machine].note;
            else if (!p.signalled)
            {
                string at = ": " + ToThe(EastOf(WalkX, p.x), p.y - WalkY);
                if (CondorsOver(p) && metres < CondorsFrom) note = CondorsNote(p);
                else if (p.flies.Count > 0 && fliesOut && metres < LightsFrom) note = "lights blink" + at;
                else if (p.machine == Blind && Sees(p.x, p.y, BlindFrom)) note = "stones set by hand" + at;
                else if (OdourOf(p) > 0.0) note = (p.machine == PumaKill ? "a smell of carrion" : "a smell of dung") + at;
            }
            if (note == null || walkNote != "") continue; // something else is being told: the next time
            bool here = !note.Contains(": ");
            if (here) { p.found = true; note = StoryFinds(p) ?? note; } else p.signalled = true; // NoiseLab.Story
            walkNote = noticeSaid = note;
            noticeAt = Time.unscaledTime;
            if (TraceBegin(here ? "found place" : "signal", WalkerCell)) { TraceAdd("is", Machines[p.machine].name); TraceAdd("metres", metres); TraceEnd(); }
            if (battery == null) DropGoal("noticed");
        }
        CondorsSeen();
    }

    // ---- What one smells (Claudio, 2026-12-24: a way to tell that it is you who does)

    // 0 = nothing; 1 = strong. As a guanaco smells one: down the wind of it (SenseRule.Smell).
    double OdourOf(Place p)
    {
        double from = p.machine == PumaKill ? CarrionFrom : p.machine == DungHeap ? DungFrom : 0.0;
        if (from <= 0.0) return 0.0;
        double dx = EastOf(p.x, WalkX) * WalkMetres, dy = (WalkY - p.y) * WalkMetres, far = System.Math.Sqrt(dx * dx + dy * dy);
        if (far > from) return 0.0;
        double reach = SenseRule.Smell(new Species { nose = from }, dx, dy, windX, windY);
        return reach <= far ? 0.0 : 0.4 + 0.6 * (1.0 - far / reach);
    }

    // Three threads that the wind brings from its side to one, waving, and that never quite arrive. They go away once the place is found.
    void DrawOdours(Color32[] pixels, int wide, double clock)
    {
        if (!PlacesOn || heatShown || !WalkWindowReady || AdventureOver) return;
        double block = wide / (double)shownAcross, unit = System.Math.Max(1.0, wide / 400.0);
        foreach (Place p in places)
        {
            double odour = p.found ? 0.0 : OdourOf(p);
            if (odour <= 0.0) continue;
            double u = System.Math.Sqrt(windX * windX + windY * windY), tx = u < 0.5 ? EastOf(WalkX, p.x) : -windX, ty = u < 0.5 ? p.y - WalkY : -windY, length = System.Math.Sqrt(tx * tx + ty * ty);
            if (length <= 0.0) continue;
            tx /= length;
            ty /= length;
            double wx = (EastOf(closeX / WalkCell + shownI, WalkX) + 0.5) * block, wy = (WalkY - closeY / WalkCell - shownJ + 0.5) * block, from = wide / 25.0, runs = 0.30 * wide, flows = clock / DriftJob.Round * 150.0;
            Color32 colour = p.machine == PumaKill ? CarrionColour : SignDung;
            for (int t = 0; t < 3; t++)
                for (double s = 0.0; s < 1.0; s += 0.006)
                {
                    double along = from + s * runs, off = ((t - 1) * (0.35 + 0.8 * s) + 0.45 * HourRule.Sine(2.0 * math.PI_DBL * (1.4 * s + flows + t / 3.0))) * from, pulse = 0.55 + 0.45 * HourRule.Sine(2.0 * math.PI_DBL * (2.0 * s + 2.0 * flows + 0.37 * t));
                    float a = (float)(0.75 * odour * pulse * math.min(1.0, 5.0 * s) * math.min(1.0, 2.0 * (1.0 - s)));
                    int px = (int)(wx + along * tx - off * ty), py = (int)(wy + along * ty + off * tx), dot = (int)unit;
                    for (int b = -dot; b <= dot; b++) for (int c = -dot; c <= dot; c++) Dot(pixels, wide, px + c, py + b, colour, a);
                }
        }
    }

    static readonly Color32 CarrionColour = new Color32(0xC8, 0xD8, 0x5A, 255);

    // ---- On the picture

    const ulong CarcassGlyph = 0x004A2A3FFFDE8000UL, RibsGlyph = 0x00AAAAFFAAAA0000UL, LeavesGlyph = 0x006DFFB6FF6DFF00UL;
    static readonly string[] FlakesMark = { "#..", "..#", ".#.", "#..", ".##" }, AshMark = { "...", "#.#", ".#.", "#.#", "..." }, BoneMark = { "#.#", ".#.", ".#.", ".#.", "#.#" }, PawMark = { "#.#", "...", ".#.", "###", "..." };
    static readonly Color32 CarcassColour = new Color32(0xB8, 0x6A, 0x4A, 255), BoneColour = new Color32(0xF2, 0xEA, 0xD6, 255), AshColour = new Color32(0x8E, 0x88, 0x84, 255), FlakeColour = new Color32(0xD6, 0xDC, 0xE2, 255), PawColour = new Color32(0xF0, 0x8A, 0x6A, 255), FlyColour = new Color32(0xD8, 0xFF, 0x62, 255), CondorDark = new Color32(0x18, 0x18, 0x1C, 255);

    // An apacheta: stones of the hills, each of its own colour and size, that people who went by laid one on another; the last one, pale, on the top.
    static readonly string[] ApachetaStones =
    {
        "........ww......",
        ".......wwww.....",
        "................",
        ".....ccc.bbb....",
        "....cccc.bbbb...",
        "................",
        "...dd.aaaaa.cc..",
        "..ddd.aaaaa.ccc.",
        "..ddd..aaa..ccc.",
        "................",
        ".bbbb.ccc.ddd.aa",
        "bbbbb.cccc.dd.aa",
        "bbbb..cccc.dd.aa",
    };

    static void DrawApacheta(Color32[] pixels, int wide, int cx, int cy, int dot)
    {
        int rows = ApachetaStones.Length, across = ApachetaStones[0].Length;
        for (int pass = 0; pass < 2; pass++)
            for (int r = 0; r < rows; r++)
                for (int b = 0; b < across; b++)
                {
                    char of = ApachetaStones[r][b];
                    if (of == '.') continue;
                    Color32 stone = of == 'a' ? new Color32(0xA0, 0x7C, 0x5A, 255) : of == 'b' ? new Color32(0x7C, 0x62, 0x50, 255) : of == 'c' ? new Color32(0xB8, 0x98, 0x70, 255) : of == 'd' ? new Color32(0x86, 0x80, 0x78, 255) : new Color32(0xEC, 0xE2, 0xCC, 255);
                    if (r > 0 && ApachetaStones[r - 1][b] == '.') stone = Color32.Lerp(stone, new Color32(255, 246, 224, 255), 0.28f); // the light, from above
                    int x = cx + (b - across / 2) * dot, y = cy + (rows / 2 - r) * dot, rim = pass == 0 ? Mathf.Max(1, dot / 2 + 1) : 0;
                    for (int v = -rim; v < dot + rim; v++) for (int u = -rim; u < dot + rim; u++) Dot(pixels, wide, x + u, y + v, pass == 0 ? SignDark : stone, 1f);
                }
    }

    // Under what lies and lives there.
    void DrawPlaceMarks(Color32[] pixels, int wide)
    {
        if (!PlacesOn || heatShown || !WalkWindowReady || placeMarks.Count == 0) return;
        int n = shownAcross, block = wide / n, dot = Mathf.Max(Mathf.Max(1, wide / 256), block / GlyphSize);
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        foreach (KeyValuePair<long, (byte what, int machine, long x, long y)> at in placeMarks)
        {
            long i = EastOf(x0, at.Value.x), j = at.Value.y - y0;
            if (i < 0 || j < 0 || i >= n || j >= n || !itemsFound.Contains(at.Key)) continue;
            int cx = (int)i * block + block / 2, cy = (int)j * block + block / 2;
            if (at.Value.what == Ash) { if (campfires.Exists(f => f.x == at.Value.x && f.y == at.Value.y)) continue; Mark(pixels, wide, cx, cy - 2 * dot, AshMark, dot, AshColour); } // under a fire there is none to be seen
            else if (at.Value.what == Heap) DrawApacheta(pixels, wide, cx, cy, dot);
            else if (at.Value.what == Leaves) Glyph(pixels, wide, cx, cy, LeavesGlyph, false, dot, StickColour);
            else if (at.Value.what == Flakes) Mark(pixels, wide, cx, cy - 2 * dot, FlakesMark, dot, FlakeColour);
            else Glyph(pixels, wide, cx, cy, at.Value.what == Carcass ? CarcassGlyph : RibsGlyph, false, at.Value.what == GiantBones ? 2 * dot : dot, at.Value.what == Carcass ? CarcassColour : BoneColour);
        }
    }

    // Over all of it: the lights and those in the sky. No state but who has been startled; the rest is the clock of what floats, so that by turns they wait too.
    void DrawPlacesOver(Color32[] pixels, int wide, double clock)
    {
        if (!PlacesOn || heatShown || !WalkWindowReady || places.Count == 0 && condorsFar.Count == 0) return;
        double block = wide / (double)shownAcross;
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        foreach (Place p in places)
        {
            double cx = (EastOf(x0, p.x) + 0.5) * block, cy = (p.y - y0 + 0.5) * block;
            if (FarOn && CondorsOver(p) && !Slides) DrawCondorsFar(pixels, wide, clock, p, x0, y0, block); // NoiseLab.Far
            if (cx < -30.0 * block || cy < -30.0 * block || cx > wide + 30.0 * block || cy > wide + 30.0 * block)
            {
                PointAt(p);
                continue;
            }
            if (fliesOut) foreach (Fly f in p.flies) Light(f);
            if (CondorsOver(p) && !FarOn && !Slides) // in a game they fly over the picture: NoiseLab.Far
                for (int b = 0; b < 3; b++)
                {
                    double turn = 2.0 * math.PI_DBL * (clock / DriftJob.Round * 15 + b / 3.0), radius = (5.0 + 1.5 * b) * block, cos = HourRule.Cosine(turn), sin = HourRule.Sine(turn);
                    Bird(pixels, wide, cx + radius * cos, cy + radius * sin, -sin, cos, CondorShade * block, true, false, CondorDim); // only the shadow, and it stays when one comes. They fly higher than the eye here, and are seen on the map (Claudio, 2026-12-24); smaller and fainter since 2026-12-26
                }
            if (cx < 0.0 || cy < 0.0 || cx >= wide || cy >= wide) PointAt(p);
        }
        foreach (Place p in condorsFar) if (CondorsOver(p)) { if (FarOn && !Slides) DrawCondorsFar(pixels, wide, clock, p, x0, y0, block); PointAt(p); }

        // One that called and has not been found: a point on the edge.
        void PointAt(Place p)
        {
            if (!p.signalled || p.found || cleanDraw) return;
            double dx = EastOf(WalkX, p.x), dy = p.y - WalkY, far = System.Math.Sqrt(dx * dx + dy * dy), wx = (EastOf(x0, WalkX) + 0.5) * block, wy = (WalkY - y0 + 0.5) * block, size = wide / 80.0, side = 1.5 * size;
            if (far <= 0.0) return;
            dx /= far;
            dy /= far;
            double run = System.Math.Min(dx > 0.0 ? (wide - side - wx) / dx : dx < 0.0 ? (side - wx) / dx : 1e9, dy > 0.0 ? (wide - side - wy) / dy : dy < 0.0 ? (side - wy) / dy : 1e9);
            Chevron(pixels, wide, wx + run * dx, wy + run * dy, dx, dy, size, p.machine == PumaKill ? BoneColour : p.machine == Blind ? StoneColour : p.machine == DungHeap ? SignDung : FlyColour, SignDark, 0.8f);
        }

        void Light(Fly f)
        {
            if (animalClock < f.hush) return;
            int turns = 75 + (int)(f.own % 75u);                       // 4 to 8 s, a whole number of times in the round of the clock
            double t = clock / DriftJob.Round * turns + (f.own >> 16) / 65536.0, into = (t - System.Math.Floor(t)) / 0.45;
            if (into >= 1.0) return;
            double shine = 1.0 - System.Math.Abs(2.0 * into - 1.0), sway = 2.0 * math.PI_DBL * (clock / DriftJob.Round * (40 + f.own % 9u) + (f.own >> 8 & 255u) / 256.0);
            shine = 0.35 + 0.65 * shine * shine * (3.0 - 2.0 * shine);
            double px = (EastOf(x0, f.x) + 0.5 + 0.45 * HourRule.Cosine(sway)) * block, py = (f.y - y0 + 0.6 + 0.3 * HourRule.Sine(sway)) * block;
            int core = Mathf.Max(1, (int)(0.2 * block)), halo = (int)(1.3 * block) + 1;
            for (int b = -halo; b <= halo; b++)
                for (int a = -halo; a <= halo; a++)
                {
                    double far = System.Math.Sqrt(a * a + b * b);
                    if (far <= core) Dot(pixels, wide, (int)px + a, (int)py + b, FlyColour, (float)shine);
                    else if (far < halo) Dot(pixels, wide, (int)px + a, (int)py + b, FlyColour, (float)(0.4 * shine * (1.0 - far / halo) * (1.0 - far / halo)));
                }
            if (!f.water) return;
            int rx = (int)((EastOf(x0, f.waterX) + 0.5 + 0.3 * HourRule.Cosine(sway)) * block), ry = (int)((f.waterY - y0 + 0.5) * block), dash = Mathf.Max(1, (int)(0.12 * block)); // broken by the water: three dashes
            for (int d = 0; d < 3; d++)
                for (int b = 0; b < dash; b++)
                    for (int a = -(3 - d) * dash; a < (3 - d) * dash; a++) Dot(pixels, wide, rx + a + (d == 1 ? dash : 0), ry - 2 * d * dash + b, FlyColour, (float)(0.5 * shine * (1.0 - 0.25 * d)));
        }
    }

    // From above, flying to (hx, hy): wings, tail, a white collar and white on the wings, as a condor's. shade: only its shadow.
    static void Bird(Color32[] pixels, int wide, double cx, double cy, double hx, double hy, double span, bool shade, bool rim = false, float dim = 1f)
    {
        int reach = (int)(0.6 * span) + 2, fingers = span > 60.0 ? 5 : 3; // of each wing: five as a condor's, three where five do not fit
        for (int y = -reach; y <= reach; y++)
            for (int x = -reach; x <= reach; x++)
            {
                double along = (x * hx + y * hy) / span, off = System.Math.Abs(-x * hy + y * hx) / span; // shares of the wings
                double front = 0.10 - 0.07 * off, back = -0.125 + 0.03 * off, middle = 0.5 * (front + back), fan = 1.0 + 3.0 * System.Math.Max(0.0, off - 0.36); // its feathers open like fingers
                double finger = ((along - middle) / fan + 0.5 * (front - back)) / (front - back) * fingers, which = System.Math.Floor(finger), tip = 0.57 - 0.09 * (2.0 * which / (fingers - 1) - 1.0) * (2.0 * which / (fingers - 1) - 1.0);
                bool within = finger >= 0.0 && finger < fingers, wing = within && (off <= 0.36 || finger - which < 0.62 && off <= tip), body = off <= 0.055 && along <= 0.17 && along >= -0.26, tail = along < -0.13 && along >= -0.27 && off <= 0.05 - 0.35 * (along + 0.13);
                if (!wing && !body && !tail)
                {
                    if ((shade || rim) && (off <= 0.36 ? along <= 0.135 - 0.07 * off && along >= -0.16 + 0.03 * off : within && off <= tip - 0.05)) Dot(pixels, wide, (int)cx + x, (int)cy + y, BoneColour, rim ? 0.75f : 0.4f * dim); // a pale rim: on a dark forest a shadow alone is not seen
                    continue;
                }
                bool white = wing && off > 0.09 && off < 0.33 && along < -0.02 || body && along > 0.10 && along < 0.135;
                Dot(pixels, wide, (int)cx + x, (int)cy + y, shade ? SignDark : white ? BoneColour : CondorDark, shade ? 0.72f * dim : 0.95f);
            }
    }

    // Does something of a place move by itself in this window? Then its picture is made again while time goes by, as that of a river.
    bool PlacesMove
    {
        get
        {
            if (!PlacesOn) return false;
            if (FarOn) foreach (Place p in condorsFar) if (CondorsOver(p) && MetresTo(p.x, p.y) < CondorsFrom) return true; // NoiseLab.Far
            foreach (Place p in places) if (FarOn && CondorsOver(p) && MetresTo(p.x, p.y) < CondorsFrom || (CondorsOver(p) || p.flies.Count > 0 && fliesOut) && MetresTo(p.x, p.y) < 80.0 || !p.found && OdourOf(p) > 0.0) return true;
            return false;
        }
    }

    // ---- In words: what one reads on the spot. The cause of a death is not told on finding it: one looks

    static readonly string[] ThirstEs = { "huesos secos de guanaco, sin marcas de dientes. No hay agua en ninguna dirección: murió de sed", "huesos de guanaco, junto a los de otros y al lado del agua: un invierno demasiado duro" };

    string PlaceEs(long x, long y)
    {
        if (placeMarks.Count == 0 || !placeMarks.TryGetValue(CellKey(x, y), out var at) || !itemsFound.Contains(CellKey(x, y))) return "";
        switch (at.what)
        {
            case Carcass: return "un guanaco muerto hace poco, medio tapado con ramas: así guarda un puma su presa";
            case OldBones: return at.machine < 0 ? "los huesos que dejaste" : ThirstEs[at.machine == Winter ? 1 : 0];
            case Heap: return "una apacheta: cada persona que pasaba dejaba una piedra";
            case Leaves: return "un lecho de ramas y hojas, todavía aplastado: alguien durmió aquí";
            case Flakes: return "lascas de piedra: aquí alguien talló un filo";
            case GiantBones: return "un hueso más largo que tú: de un gigante, o de un animal que ya no existe";
            default: return at.machine == Hearth ? "un fogón viejo: con dos palos basta, y el fuego dura más" : "cenizas de una fogata";
        }
    }

    // ---- To begin beside one, and for the batteries

    // The nearest in the tiles around one, of that machine (only: or else any): one stands some 20 cells from it.
    bool StandNearPlace(int wanted, bool only, int number, int most, long tx, long ty)
    {
        PrepareNear();
        long bestX = 0, bestY = 0;
        int x = 0, y = 0, dx = 0, dy = -1;
        bool any = false;
        placeLooked = 0;
        for (int s = 0; s < most; s++)
        {
            string key = CellTileKey();
            if (cellTileKey != key) { cellTiles.Clear(); cellTileKey = key; }
            long id = CellTileId(tx + x, ty + y);
            if (!cellTiles.TryGetValue(id, out CellTile t)) { cellTiles[id] = t = MakeCellTile(tx + x, ty + y); t.used = ++cellTileClock; TrimCellTiles(); }
            placeLooked++;
            foreach (Place p in MakePlaces(tx + x, ty + y, t))
            {
                if ((only || any) && p.machine != wanted) continue;
                PlaceGround g = PlaceGroundOf(t);
                for (int d = 0; d < 40; d++)
                {
                    uint draw = PlaceDraw(id, d + 7 * number);
                    double turn = (draw & 0xFFFFu) / 65536.0 * 2.0 * math.PI_DBL, far = 16.0 + (draw >> 16 & 7u);
                    int i = (int)(p.x - (tx + x) * WalkN + far * HourRule.Cosine(turn)), j = (int)(p.y - (ty + y) * WalkN + far * HourRule.Sine(turn));
                    if (i < 0 || j < 0 || i >= WalkN || j >= WalkN || !g.Stands(j * WalkN + i)) continue;
                    bestX = (tx + x) * WalkN + i;
                    bestY = (ty + y) * WalkN + j;
                    any = true;
                    if (p.machine == wanted) { s = most; }
                    break;
                }
            }
            if (x == y || x < 0 && x == -y || x > 0 && x == 1 - y) (dx, dy) = (-dy, dx); // round and round, wider each time
            x += dx;
            y += dy;
        }
        if (!any) return false;
        StandOn(bestX, bestY);
        return true;
    }

    // Of a battery: one of that machine from anywhere of the planet.
    bool StandNearAny(int machine)
    {
        int all = 0;
        for (int n = 0; n < 160; n++)
        {
            long tx = (long)(AdventureRule.Draw(seed, n, PlaceUse - 2) % (uint)WalkTilesAround), ty = (long)((0.12 + 0.76 * (AdventureRule.Draw(seed, n, PlaceUse - 3) & 0xFFFFu) / 65536.0) * 2.0 * LatitudeSpan * UnitsPerView / WalkCell / WalkN);
            bool near = StandNearPlace(machine, true, 0, 3, tx, ty);
            all += placeLooked;
            placeLooked = all;
            if (near) return true;
        }
        return false;
    }

    int placeLooked;

    // Of a battery: how many of each there are in the 25 tiles around, and in how many of those that tried there was a cell to begin from.
    string PlaceSurvey()
    {
        PrepareNear();
        long tx = FloorDiv(WalkX, WalkN), ty = FloorDiv(WalkY, WalkN);
        var made = new int[Machines.Length];
        var could = new int[Machines.Length];
        int land = 0;
        for (int n = 0; n < 25; n++)
        {
            long x = tx + n % 5 - 2, y = ty + n / 5 - 2;
            CellTile t = MakeCellTile(x, y);
            PlaceGround g = PlaceGroundOf(t);
            int dry = 0;
            for (int k = 0; k < g.mode.Length; k += 7) if (g.Stands(k)) dry++;
            if (dry * 7 * 4 < g.mode.Length) continue; // most of it is water or shut
            land++;
            for (int m = 0; m < Machines.Length; m++)
                for (int k = PlaceRoom * WalkN + PlaceRoom; k < g.mode.Length - PlaceRoom * WalkN; k += 2)
                    if (k % WalkN >= PlaceRoom && k % WalkN < WalkN - PlaceRoom && Machines[m].from(g, k)) { could[m]++; break; }
            foreach (Place p in MakePlaces(x, y, t)) made[p.machine]++;
        }
        string by = "";
        for (int m = 0; m < made.Length; m++) by += $"; {Machines[m].name} {made[m]}/{could[m]}";
        return $"survey: {land} tiles of land{by}";
    }

    // Of a battery: on the way to the nearest place of this ground.
    void GoToPlace()
    {
        Place best = null;
        foreach (Place p in places) if (best == null || MetresTo(p.x, p.y) < MetresTo(best.x, best.y)) best = p;
        if (best == null) return;
        walkToX = best.x + (best.machine == Lagoon || best.machine == Blind ? 0 : 1);
        walkToY = best.y;
        walkGoing = true;
        walkLeft = 320;
    }

    string PlaceSummary()
    {
        string all = "";
        foreach (Place p in places) all += (all == "" ? "" : ", ") + $"{Machines[p.machine].name} at {MetresTo(p.x, p.y):0} m" + (p.found ? " (found)" : p.signalled ? " (signalled)" : "");
        return $"places: {(all == "" ? "none" : all)}; in {placeMs:0.0} ms";
    }

    // Of Run all tests: those of the tiles around the view, made twice; that each part is where its table says; and what they cost.
    string PlaceCheck()
    {
        var many = new int[Machines.Length];
        int tiles = 0, all = 0, differ = 0, wrong = 0;
        double ms = 0.0, slowest = 0.0;
        PrepareNear();
        long tx = FloorDiv(WalkX, WalkN), ty = FloorDiv(WalkY, WalkN);
        foreach (KeyValuePair<long, CellTile> at in new List<KeyValuePair<long, CellTile>>(cellTiles))
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            long y = FloorDiv(at.Key, WalkTilesAround), x = at.Key - y * WalkTilesAround;
            List<Place> once = MakePlaces(x, y, at.Value);
            double took = watch.Elapsed.TotalMilliseconds;
            ms += took;
            slowest = System.Math.Max(slowest, took);
            tiles++;
            List<Place> twice = MakePlaces(x, y, at.Value);
            PlaceGround g = PlaceGroundOf(at.Value);
            if (once.Count != twice.Count) differ++;
            for (int p = 0; p < once.Count && p < twice.Count; p++)
            {
                all++;
                many[once[p].machine]++;
                if (once[p].x != twice[p].x || once[p].y != twice[p].y || once[p].pieces.Count != twice[p].pieces.Count || once[p].flies.Count != twice[p].flies.Count) differ++;
                foreach (var piece in once[p].pieces)
                {
                    long i = piece.x - x * WalkN, j = piece.y - y * WalkN;
                    double far = System.Math.Sqrt((piece.x - once[p].x) * (piece.x - once[p].x) + (piece.y - once[p].y) * (piece.y - once[p].y));
                    if (i < 0 || j < 0 || i >= WalkN || j >= WalkN || far > piece.part.far || far < piece.part.near || !g.Stands((int)(j * WalkN + i))) wrong++;
                }
            }
        }
        string by = "";
        for (int m = 0; m < many.Length; m++) if (many[m] > 0) by += $" {many[m]} {Machines[m].name},";
        return $"\nplaces: {all} in {tiles} tiles of 305 m:{(by == "" ? " none," : by)} made twice {differ} differ, {wrong} parts out of their table; {ms / System.Math.Max(1, tiles):0.0} ms a tile, {slowest:0.0} the slowest";
    }
}
