using System.Collections.Generic;
using UnityEngine;

// PL-14: things one picks up, carries and throws. Asked for by Claudio on 2026-12-24. Research and design:
// Documentation~/research/2026-12-24-items-and-torch.md.
//
// - Gravel is stones without end, dry or as the bed of a river one can wade; loose stones lie by boulders and on bare ground, sticks by the trunks and
//   under the crowns. What lies on a cell is a draw by the cell: nothing is kept but what one took and what fell.
// - Dung is that of the signs (NoiseLab.Tracks), once found.
// - One takes from where one stands or from the cells around, a thing each second. Each thing has its three reaches, how loud it falls and for how
//   much of a stone's time it stuns. Dung stuns nobody: the one it hits runs.
// - A torch is a stick that burns for 40 minutes of the world, the mean of the replicas of Isuntza; put out, what is left of it stays. Only in an adventure: the tools' torch is free.
public partial class NoiseLab
{
    const byte Stone = 0, Stick = 1, Muck = 2, Bone = 3, Rock = 4, Edge = 5, Ribs = 6, NoItem = 255;
    const int BagKinds = 4;                      // the first ones. The rock and the ribs go in the hands (NoiseLab.Roll), and the stone with an edge is a tool (NoiseLab.Thread)

    readonly struct Item
    {
        public readonly string name, es, some;   // of the log, of the button, and as one lying there
        public readonly double kilos;            // for the strength of who throws, one day
        public readonly double sure, reach, far; // metres: also at one that knows; at one that does not; sometimes
        public readonly double loud, stuns;      // at a metre, as SenseRule.Loud; of KeenStuns
        public readonly int most, given;         // that a battery gives; at the start
        public readonly bool floats;
        public Item(string name, string es, string some, double kilos, double sure, double reach, double far, double loud, double stuns, int most, int given, bool floats = false)
        {
            this.name = name; this.es = es; this.some = some; this.kilos = kilos; this.sure = sure; this.reach = reach; this.far = far;
            this.loud = loud; this.stuns = stuns; this.most = most; this.given = given; this.floats = floats;
        }
        public double Chance(double metres) => metres <= reach ? 1.0 : metres > far ? 0.0 : 0.7 - 0.4 * (metres - reach) / (far - reach);
    }

    static readonly Item[] Items = // the numbers, ours
    {
        new Item("stone", "Piedra", "una piedra suelta", 0.3, StoneSure, StoneReach, StoneFar, StoneLoud, 1.0, 6, StonesEach),
        new Item("stick", "Palo", "un palo", 0.5, 4.0, 7.0, 14.0, 500.0, 0.6, 4, 1, true),
        new Item("dung", "Bosta", "bosta de guanaco", 0.1, 3.0, 5.0, 10.0, 150.0, 0.0, 4, 0),
        new Item("bone", "Hueso", "un hueso", 0.4, 5.0, 8.0, 16.0, 1400.0, 0.9, 3, 0), // of the places: NoiseLab.Places
        new Item("rock", "Roca", "una roca grande", 20.0, 2.5, 2.5, 4.0, 3000.0, 3.0, 1, 0),
        new Item("edge", "Piedra con filo", "una piedra con filo", 0.2, 0.0, 0.0, 0.0, 800.0, 0.8, 1, 0), // neither thrown nor put down
        new Item("skeleton", "Huesos de guanaco", "un costillar de guanaco", 8.0, 3.0, 3.0, 5.0, 2500.0, 1.5, 1, 0), // breaks where it falls (Claudio, 2026-12-26)
    };

    const int ItemUse = 9000;                    // draws (AdventureRule.Draw)
    const int ItemFrom = 8;                      // cells from which one on the ground is seen by day; at night, half
    const double TorchLasts = 2400.0, TorchLow = 600.0; // seconds of the world

    readonly int[] has = { StonesEach, 1, 0, 0, 0, 0, 0 };
    int stones { get => has[Stone]; set => has[Stone] = value; }
    byte held;                                   // what the next tap would throw
    double torchLeft;                            // of the stick that is lit or was
    string torchSays = "";
    readonly HashSet<long> itemsTaken = new HashSet<long>(), itemsFound = new HashSet<long>();
    readonly Dictionary<long, (byte kind, int many)> itemsFell = new Dictionary<long, (byte, int)>();
    (int id, int step, byte with) warnedOf = (-1, 0, 0);
    byte[] lying;                                // of the window: what there is on each cell, found or not
    float itemsMs;

    bool TorchBurns => GameOn || adventure || battery != null;

    void ForgetItems()
    {
        for (int i = 0; i < has.Length; i++) has[i] = Items[i].given;
        held = Stone;
        torchLeft = torchOn ? TorchLasts : 0.0;
        torchSays = "";
        itemsTaken.Clear();
        itemsFound.Clear();
        itemsFell.Clear();
        warnedOf = (-1, 0, 0);
        broke.Clear();
        heatTold = false; // NoiseLab.Heat
        lying = null;
        flight = default;
        ForgetSlips(); // NoiseLab.Relief
        ForgetRoll();
        ForgetPlaces();
        ForgetWood();
    }

    // ---- What there is

    static bool IsTree(byte thing) => (thing & CoverRule.KindBits) != CoverRule.Palm && GroundCell.Overhead(thing);

    // Of ten thousand cells, how many have a loose stone and how many a stick. beside: next to a boulder, next to a trunk.
    static int StonesIn(byte type, bool beside)
    {
        if (type == CellJob.Snow || type == CellJob.Marsh || type == CellJob.Bog || type == CellJob.Mud) return 0;
        return beside ? 2000 : type == CellJob.Rock ? 300 : type == CellJob.Bare ? 100 : 20;
    }

    const int ShoreSticks = 500, RockSticks = 1500; // of ten thousand cells: on the bank of a river, and in it beside a boulder
    static int SticksIn(byte thing, bool beside) => beside ? 800 : IsTree(thing) ? 100 : 0;

    // A draw by the cell: the same from any window. The cells around are only asked where the draw could need them.
    byte LooseAt(long x, long y) => SmallAt(x, y) is byte small && small != NoItem ? small : RockAt(x, y) ? Rock : NoItem;
    byte SmallAt(long x, long y)
    {
        long key = CellKey(x, y);
        uint draw = AdventureRule.Draw(seed ^ (int)(key ^ key >> 32), adventure ? adventureNo : 0, ItemUse);
        int stone = (int)(draw % 10000u), stick = (int)(draw / 10000u % 10000u);
        if (stone >= 2000 && stick >= RockSticks || itemsTaken.Contains(key) || !FootAt(x, y, out Foot f)) return NoItem;
        bool river = f.type <= CellJob.Shallow, stony = f.type == CellJob.Gravel; // where there are stones without end none is loose; wood there is what the river left
        if (river ? stick >= RockSticks || f.sea || f.speed <= 0.0 || ModeOf(f) != StepRule.Wade : ModeOf(f) != StepRule.Walk) return NoItem;
        if (!river && !stony && stone < StonesIn(f.type, false)) return Stone;
        if (!river && stick < SticksIn(f.thing, false)) return Stick;
        for (int c = 0; c < 9; c++)
        {
            if (c == 4 || !FootAt(x + c % 3 - 1, y + c / 3 - 1, out Foot by)) continue;
            if (!river && by.type <= CellJob.Shallow && !by.sea && by.speed > 0.0 && stick < ShoreSticks) return Stick; // what the river left on its bank
            if (ModeOf(by) != StepRule.Blocked) continue;
            if ((by.thing & CoverRule.KindBits) == CoverRule.Boulder) { if (river ? stick < RockSticks : !stony && stone < StonesIn(f.type, true)) return river ? Stick : Stone; } // or caught on a rock of it
            else if (!river && !stony && IsTree(by.thing) && stick < SticksIn(f.thing, true)) return Stick;
        }
        return NoItem;
    }

    // Stones without end: dry gravel, and the bed of a river that is fast enough to carry all that is smaller away.
    static bool StonyAt(in Foot f) => f.type == CellJob.Gravel && ModeOf(f) != StepRule.Blocked || f.type == CellJob.Shallow && !f.sea && f.speed >= 0.5 && ModeOf(f) == StepRule.Wade;

    byte LiesAt(long x, long y)
    {
        if (itemsFell.TryGetValue(CellKey(x, y), out var fell)) return fell.kind;
        return FoundAt(x, y) is Sign s && s.kind == Dung ? Muck : LooseAt(x, y);
    }

    // With each picture, after the view: what one finds, and what the torch has to say.
    void ItemsHere()
    {
        if (!TorchBurns || !WalkWindowReady && cellTypes == null) { lying = null; return; }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        if (lying == null || lying.Length != walkAcross * walkAcross) lying = new byte[walkAcross * walkAcross];
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        byte[] seen = viewShade != null && views.Count > 0 ? views[views.Count - 1].seen : null;
        double sky = SenseRule.Light(SunHere.z, MoonLight);
        for (int k = 0; k < lying.Length; k++)
        {
            long x = x0 + k % walkAcross, y = y0 + k / walkAcross, key = CellKey(x, y);
            lying[k] = itemsFell.TryGetValue(key, out var fell) ? fell.kind : LooseAt(x, y);
            if (lying[k] == NoItem || itemsFound.Contains(key)) continue;
            long far = System.Math.Max(System.Math.Abs(EastOf(WalkX, x)), System.Math.Abs(y - WalkY));
            if (far <= 1 || far <= ItemFrom && (seen == null || seen[k] != 0) && (far <= ItemFrom / 2 || LightAt(x, y, sky) >= 0.3)) itemsFound.Add(key);
        }
        if (torchSays == "") { torchSays = fireSays; fireSays = ""; }
        if (torchSays == "") torchSays = HeatSays(); // NoiseLab.Heat
        if (torchSays != "")
        {
            walkNote = noticeSaid = torchSays;
            noticeAt = Time.unscaledTime;
            torchSays = "";
        }
        itemsMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    static readonly string[] StoneMark = { "...", ".#.", "###", "###", "..." }, StickMark = { "..#", "..#", ".#.", "#..", "#.." }, RockMark = { ".##", "###", "###", "###", "##." }, RibsMark = { "#.#", "###", "#.#", "###", ".#." };
    static readonly Color32 StoneColour = new Color32(0xE4, 0xE6, 0xEA, 255), StickColour = new Color32(0xE8, 0xB4, 0x6C, 255), RockColour = new Color32(0xB8, 0xB0, 0xA4, 255);
    static string[][] itemMarks; // made when first asked for: they are of several files, and the order in which those begin is not one to count on
    static Color32[] itemColours;
    static string[][] ItemMarks => itemMarks ??= new[] { StoneMark, StickMark, DungMark, BoneMark, RockMark, EdgeMark, RibsMark };
    static Color32[] ItemColours => itemColours ??= new[] { StoneColour, StickColour, SignDung, BoneColour, RockColour, GoalGold, BoneColour };

    // Pebbles on the cells with stones without end (Claudio, 2026-12-24: there was no way to tell them): four small dots, each cell its own; in the
    // bed of a river, fainter. Behind one, as dark as the ground they are part of (Claudio, 2026-12-26: they went out all at once with each step).
    void DrawPebbles(Color32[] pixels, int wide)
    {
        if (FarOn) return; // too small to be told
        int n = shownAcross, block = wide / n, size = Mathf.Max(1, block / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = (j + shownJ) * walkAcross + i + shownI;
                if (k == WalkerCell || cellTypes[k] != CellJob.Gravel && cellTypes[k] != CellJob.Shallow) continue;
                long x = closeX / WalkCell + i + shownI, y = closeY / WalkCell + j + shownJ;
                if (!FootAt(x, y, out Foot f) || !StonyAt(f)) continue;
                uint d = AdventureRule.Draw((int)x, (int)y, ItemUse + 1);
                float a = f.type == CellJob.Gravel ? 0.95f : 0.6f, left = viewShade != null ? 1f - viewShade[k] : 1f;
                Color32 stone = Color32.Lerp(new Color32(0, 0, 0, 255), StoneColour, left);
                for (int p = 0; p < 4; p++) // one in each quarter
                {
                    int px = i * block + (p & 1) * block / 2 + (int)(d >> 6 * p & 7u) * (block / 2 - size) / 7, py = j * block + (p >> 1) * block / 2 + (int)(d >> 6 * p + 3 & 7u) * (block / 2 - size) / 7;
                    for (int v = 0; v <= size; v++) for (int u = 0; u <= size; u++) Dot(pixels, wide, px + u, py + v, v == 0 || u == size ? SignDark : stone, v == 0 || u == size ? 0.5f * a : a);
                }
            }
    }

    void DrawItems(Color32[] pixels, int wide)
    {
        if (lying == null || lying.Length != walkAcross * walkAcross) return;
        DrawPebbles(pixels, wide);
        DrawEdge(pixels, wide); // NoiseLab.Thread
        int n = shownAcross, block = wide / n, unit = FarOn ? 2 : Mathf.Max(1, block / 8);
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                if (i + shownI < 0 || j + shownJ < 0 || i + shownI >= walkAcross || j + shownJ >= walkAcross) continue; // NoiseLab.Far
                int k = (j + shownJ) * walkAcross + i + shownI;
                long x = closeX / WalkCell + i + shownI, y = closeY / WalkCell + j + shownJ;
                if (lying[k] == NoItem || k == WalkerCell || !itemsFound.Contains(CellKey(x, y)) || Flying && (flight.lands == CellKey(x, y) || flight.kind == Ribs && broke.Contains(CellKey(x, y))) || AnimalAt(x, y) is Animal over && Shown(over)) continue;
                Mark(pixels, wide, i * block + block / 2, j * block + block / 2 - 2 * unit, ItemMarks[lying[k]], unit, ItemColours[lying[k]]);
            }
    }

    // ---- To take

    // From where one stands, or a cell away: first what lies there, then the gravel. False: nothing.
    bool Reachable(out long x, out long y, out byte kind, out bool endless)
    {
        x = WalkX; y = WalkY; kind = NoItem; endless = false;
        if (!TorchBurns || !WalkWindowReady) return false;
        for (int pass = 0; pass < 2; pass++)
        {
            if (pass == 1 && FloaterNear() is Floater w) { x = (long)System.Math.Floor(w.x); y = (long)System.Math.Floor(w.y); kind = Stick; endless = true; return true; } // one that the river brings, before the stones of its bed
            for (int c = 0; c < 9; c++)
            {
                int at = (c + 4) % 9; // one's own cell first
                x = WalkX + at % 3 - 1;
                y = WalkY + at / 3 - 1;
                if (pass == 0) kind = LiesAt(x, y);
                else kind = FootAt(x, y, out Foot f) && StonyAt(f) ? Stone : NoItem;
                if (kind == NoItem || kind == Rock) continue; // the rock, only by Interactuar; what does not fit is told, in red: NoiseLab.Bag
                endless = pass == 1;
                return true;
            }
        }
        kind = NoItem;
        return false;
    }

    void Take()
    {
        if (Reachable(out long x, out long y, out byte kind, out bool endless)) TakeFrom(x, y, kind, endless);
    }

    // From a cell beside one, that has it. endless: gravel, or a stick that the river brings.
    void TakeFrom(long x, long y, byte kind, bool endless)
    {
        if (bigDirty || BodyStops) return;
        if (!FitsBag(kind)) { walkNote = noticeSaid = "it does not fit: too heavy"; noticeAt = Time.unscaledTime; return; } // NoiseLab.Bag
        long key = CellKey(x, y);
        if (endless && kind == Stick) { if (FloaterNear() is Floater floats) floaters.Remove(floats); else return; }
        else if (!endless)
        {
            if (itemsFell.TryGetValue(key, out var fell)) { if (fell.many > 1) itemsFell[key] = (fell.kind, fell.many - 1); else itemsFell.Remove(key); }
            else if (kind == Muck) signs.Remove(key);
            else itemsTaken.Add(key);
        }
        Taken(kind, endless);
    }

    // It is one's own now: a second of the world.
    void Taken(byte kind, bool endless)
    {
        has[kind]++;
        if (has[held] == 0 || Heavy(kind)) held = kind;
        if (Heavy(kind) && gait == SenseRule.Run) gait = SenseRule.Walk;
        if (Heavy(kind)) acting = false; // with it over the head, one goes on walking (Claudio, 2026-12-26)
        if (TraceBegin("take", WalkerCell)) { TraceAdd("is", Items[kind].name); TraceAdd("endless", endless ? 1 : 0); TraceAdd("has", has[kind]); TraceEnd(); }
        Rest(0, "taking");
        DropGoal("taking");
        SpendTime(WalkerCell, 1.0, BodyRule.Still + 1.0);
        stillSince = Time.unscaledTime;
        walkNote = "";
        TellNotice();
        AdventureCheck(WalkerCell);
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
    }

    // Old bones, whole, from the ground over the head; and down again, whole too.
    void LiftBones(long x, long y)
    {
        if (bigDirty || BodyStops || !FitsBag(Ribs) || !placeMarks.Remove(CellKey(x, y))) return;
        Taken(Ribs, false);
    }

    void PutBones()
    {
        for (int c = 0; c < 9; c++)
        {
            int at = (c + 4) % 9;
            long x = WalkX + at % 3 - 1, y = WalkY + at / 3 - 1, key = CellKey(x, y);
            if (!FootAt(x, y, out Foot f) || ModeOf(f) != StepRule.Walk || f.type <= CellJob.Shallow || placeMarks.ContainsKey(key) || LiesAt(x, y) != NoItem) continue;
            placeMarks[key] = (OldBones, -1, x, y); // of no place
            itemsFound.Add(key);
            return;
        }
        Falls(Ribs, WalkX, WalkY); // no room: they break
    }

    readonly HashSet<long> broke = new HashSet<long>(); // where the pieces of the last one lie: not seen till it has landed

    // Two to four bones, each on a cell of its own.
    long Breaks(long x, long y)
    {
        broke.Clear();
        uint d = AdventureRule.Draw(seed ^ (int)(CellKey(x, y) ^ CellKey(x, y) >> 32), walkSteps, ItemUse + 2);
        int many = 2 + (int)(d % 3u), first = (int)(d >> 4 & 7u);
        for (int s = 0; s < 8 && broke.Count < many; s++)
        {
            Way((first + 3 * s) % 8, out int dx, out int dy);
            int far = 1 + (int)(d >> 8 + s & 1u);
            if (!FootAt(x + far * dx, y + far * dy, out Foot f) || f.type <= CellJob.Shallow || ModeOf(f) != StepRule.Walk) continue;
            long key = Falls(Bone, x + far * dx, y + far * dy);
            if (key != 0L) broke.Add(key);
        }
        fellWet = false;
        return 0L;
    }

    // What was thrown stays where it fell, or beside it if there is something else. Dung breaks. In water, what floats goes on (NoiseLab.Wood) and the
    // rest is lost. Gives the cell where it stays, 0 = nowhere.
    bool fellWet;                                // the last one, in water
    long Falls(byte kind, long x, long y)
    {
        fellWet = FootAt(x, y, out Foot into) && into.type <= CellJob.Shallow;
        if (fellWet)
        {
            if (Items[kind].floats) floaters.Add(new Floater { id = -++floatersMine, mine = true, x = x + 0.5, y = y + 0.5 });
            return 0L;
        }
        if (kind == Muck) return 0L;
        if (kind == Ribs) return Breaks(x, y);
        for (int c = 0; c < 9; c++)
        {
            int at = (c + 4) % 9;
            long fx = x + at % 3 - 1, fy = y + at / 3 - 1, key = CellKey(fx, fy);
            if (!FootAt(fx, fy, out Foot f) || ModeOf(f) != StepRule.Walk) 
                continue;
            bool there = itemsFell.TryGetValue(key, out var fell);
            if (there ? fell.kind != kind : LooseAt(fx, fy) != NoItem) continue;
            itemsFell[key] = (kind, there ? fell.many + 1 : 1);
            itemsFound.Add(key);
            return key;
        }
        return 0L;
    }

    // ---- To throw: which

    void Arm(bool on)
    {
        throwing = on;
        if (on && RockInHands) held = Carries;
        else if (on && Right != NoItem && Right != Edge) held = Right; // NoiseLab.Equip
        if (on && (has[held] == 0 || held == Edge)) for (byte i = 0; i < has.Length; i++) if (has[i] > 0 && i != Edge) { held = i; break; }
        bigDirty = true;
    }

    bool HandsEmpty { get { for (int i = 0; i < has.Length; i++) if (has[i] > 0 && i != Edge) return false; return true; } }

    // ---- The torch

    void SetTorch(bool on)
    {
        if (on && RockInHands) { walkNote = noticeSaid = Carries == Rock ? "both hands hold the rock" : "both hands hold the bones"; noticeAt = Time.unscaledTime; return; }
        if (on && TorchBurns && torchLeft <= 0.0)
        {
            if (has[Stick] == 0) { walkNote = noticeSaid = "no stick for a torch"; noticeAt = Time.unscaledTime; return; }
            has[Stick]--;
            torchLeft = TorchLasts;
        }
        torchOn = on;
        if (TraceBegin("torch", WalkerCell)) { TraceAdd("is", on ? "lit" : "out"); TraceAdd("left", TorchBurns ? torchLeft : 0.0); TraceAdd("sticks", has[Stick]); TraceEnd(); }
        bigDirty = true;
    }

    // world: seconds. From SpendTime, whatever one does.
    int torchCell = -1;                          // where the time goes by
    void BurnTorch(double world)
    {
        if (!torchOn || !TorchBurns) return;
        int k = WalkWindowReady ? torchCell : -1;
        if (k >= 0 && k < walkMode.Length && walkMode[k] == StepRule.Swim) // Claudio, 2026-12-24
        {
            torchOn = false;
            torchLeft = 0.0;
            torchSays = "the water put the torch out";
            if (TraceBegin("torch", WalkerCell)) { TraceAdd("is", "put out by the water"); TraceAdd("sticks", has[Stick]); TraceEnd(); }
            return;
        }
        double before = torchLeft;
        torchLeft = System.Math.Max(0.0, torchLeft - world);
        if (torchLeft <= 0.0)
        {
            torchOn = false;
            torchSays = "the torch has burnt out";
            if (TraceBegin("torch", WalkerCell)) { TraceAdd("is", "burnt out"); TraceAdd("sticks", has[Stick]); TraceEnd(); }
        }
        else if (before > TorchLow && torchLeft <= TorchLow) torchSays = "the torch is about to burn out";
    }

    // ---- In words

    string ThrowSays()
    {
        Item it = Items[held];
        Animal near = Nearest(Shown);
        double far = near == null ? 0.0 : MetresTo(near.x, near.y), odds = near == null ? 0.0 : Odds(it, near);
        string at = near == null ? "" : $" Al más cercano, a {far:0} m: {(odds > 0.0 ? $"{100.0 * odds:0} %" : far > it.far ? "no llega" : near.gait == SenseRule.Run ? "0 %, corre" : "0 %, sabe de ti")}.";
        string does = it.stuns <= 0.0 ? " No aturde: lo espanta." : it.stuns < 1.0 ? " Aturde menos que una piedra." : "";
        return $"Dorado, {it.sure:0} m: le das aunque te vea. Blanco, {it.reach:0} m: si no sabe de ti. Tenue, {it.far:0} m: a veces.{does}{at}";
    }

    // Of a cell: "" = nothing to take.
    string LyingEs(long x, long y)
    {
        if (!TorchBurns || !FootAt(x, y, out Foot f)) return "";
        if (StonyAt(f)) return "; hay piedras para recoger";
        long key = CellKey(x, y);
        if (RocksOf(x, y, out bool huge)) return huge ? "" : "; hay rocas que puedes levantar";
        if (!itemsFound.Contains(key)) return "";
        byte kind = itemsFell.TryGetValue(key, out var fell) ? fell.kind : LooseAt(x, y);
        return kind == NoItem ? "" : "; hay " + Items[kind].some;
    }

    // Of a battery: on the way to the nearest one of the window, which it knows as one would not.
    void GoToItem(string what)
    {
        double best = 1e9;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        for (int k = 0; lying != null && k < lying.Length; k++)
        {
            long x = x0 + k % walkAcross, y = y0 + k / walkAcross;
            double far = MetresTo(x, y);
            if (far >= best || !(what == "gravel" ? FootAt(x, y, out Foot f) && StonyAt(f) : lying[k] == (what == "stick" ? Stick : Stone))) continue;
            best = far;
            walkToX = x;
            walkToY = y;
        }
        if (best >= 1e9) return;
        walkGoing = true;
        walkLeft = 320;
    }

    string ItemSummary()
    {
        int s = 0, w = 0, g = 0;
        if (lying != null) foreach (byte b in lying) { if (b == Stone) s++; else if (b == Stick) w++; }
        if (cellTypes != null) foreach (byte t in cellTypes) if (t == CellJob.Gravel) g++;
        return $"things: carried {has[Stone]} stones, {has[Stick]} sticks, {has[Muck]} dung, {has[Bone]} bones; in the window {s} loose stones, {w} sticks, {g} cells of gravel; {itemsFound.Count} found, {itemsFell.Count} fallen; torch {(torchOn ? "lit" : "out")}, {torchLeft / 60.0:0} min of the world left; {itemsMs:0.00} ms";
    }

    // Of Run all tests: the draw from this window and from one ten cells away, in the cells of both; and what is taken, thrown and found again.
    string ItemCheck()
    {
        ForgetItems();
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        var here = new byte[walkAcross * walkAcross];
        for (int k = 0; k < here.Length; k++) here[k] = LooseAt(x0 + k % walkAcross, y0 + k / walkAcross);
        double ms = watch.Elapsed.TotalMilliseconds;
        int s = 0, w = 0, differ = 0, both = 0, across = walkAcross;
        foreach (byte b in here) { if (b == Stone) s++; else if (b == Stick) w++; }
        SetView(ViewX + 10L * WalkCell, ViewY);
        MakeBigPicture(WalkScale);
        for (int j = 1; j < across - 1; j++)
            for (int i = 11; i < across - 1; i++) { both++; if (LooseAt(x0 + i, y0 + j) != here[j * across + i]) differ++; }
        long fx = WalkX, fy = WalkY;
        for (int k = 0; k < here.Length; k++) // the first dry cell of the window: 20 to the east there may be none, as on the S22 on 2026-12-24
        {
            fx = x0 + 10 + k % walkAcross;
            fy = y0 + k / walkAcross;
            if (FootAt(fx, fy, out Foot f) && f.type > CellJob.Shallow && ModeOf(f) == StepRule.Walk) break;
        }
        itemsTaken.Add(CellKey(fx, fy));
        Falls(Stone, fx, fy);
        Falls(Stone, fx, fy);
        bool two = itemsFell.TryGetValue(CellKey(fx, fy), out var fell) && fell.many == 2 && LiesAt(fx, fy) == Stone;
        string odds = "";
        foreach (Item it in Items) odds += $" {it.name} {100.0 * it.Chance(it.reach):0}/{100.0 * it.Chance(0.5 * (it.reach + it.far)):0}/{100.0 * it.Chance(it.far):0} % at {it.reach:0}/{0.5 * (it.reach + it.far):0.0}/{it.far:0} m;";
        SetView(ViewX - 10L * WalkCell, ViewY);
        ForgetItems();
        return StoryCheck() + ThreadCheck() + RollCheck() + $"\nthings: {s} loose stones and {w} sticks in {here.Length} cells, {ms:0.00} ms; from a window ten cells away {differ} of {both} cells differ; two stones thrown to a cell are there: {two};{odds}" + WoodCheck() + PlaceCheck();
    }
}
