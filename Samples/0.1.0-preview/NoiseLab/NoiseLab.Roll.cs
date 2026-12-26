using System.Collections.Generic;
using UnityEngine;

// PL-14: things that roll, and a rock too large for the bag. Asked for by Claudio on 2026-12-26. Measures and sources:
// Documentation~/research/2026-12-26-slides-and-rolling.md.
//
// - An energy line (Heim 1932): what rolls carries a head of metres; each metre down adds to it, each metre gone takes RollGives, a plant takes some more.
//   With none left it stops. No speed is kept nor worked out step by step in time: the way is a list of cells, the same from the same place and world.
// - It takes the steepest way down that is not backwards; where nothing falls enough it goes straight on, on what it has left: its inertia.
// - The way is known when it is thrown, but nothing of it happens before it is seen: each cell sounds, startles and stops against an animal in its turn.
//   It takes no time of the world, nor stops who threw it. In a battery it is all done at once.
// - The rock takes both hands: no staff, no torch, no running, and every step half as long again. Not in the bag; thrown some 3 m, or put down.
public partial class NoiseLab
{
    const double RollGives = 0.14;               // metres of head for each metre gone (ours: rockfalls keep to 0.42 to 0.5, and nothing would roll here)
    const double RollCap = 1.0;                  // metres of head at most: 4.4 m/s
    const double RollPlant = 0.5, RollPlantRock = 0.2; // that a plant or stones on a cell take, from a stone and from the rock
    const int RollMost = 80, RollSounds = 4;     // cells; cells between two sounds
    const float RollEach = 0.05f;                // s of one's own for each cell
    const int RollTail = 7;                      // cells of dust behind it
    const double RockSlows = 1.5;

    static bool Rolls(byte kind) => kind == Stone || kind == Rock;
    static bool Heavy(byte kind) => kind == Rock || kind == Ribs; // over the head, with both hands
    byte Carries => has[Rock] > 0 ? Rock : has[Ribs] > 0 ? Ribs : NoItem;
    bool RockInHands => Carries != NoItem;       // or the ribs

    // The cells it goes by from where it lands, without that one. Empty: it stays.
    List<(long x, long y)> RollFrom(byte kind, long x, long y)
    {
        var way = new List<(long, long)>();
        if (!Rolls(kind) || !FootAt(x, y, out Foot here) || ModeOf(here) != StepRule.Walk) return way;
        double head = 0.0;
        int px = 0, py = 0;
        while (way.Count < RollMost)
        {
            int bx = 0, by = 0;
            double most = RollGives;
            Foot to = default;
            for (int c = 0; c < 9; c++)
            {
                int dx = c % 3 - 1, dy = c / 3 - 1;
                if (c == 4 || px * dx + py * dy < 0 || !FootAt(x + dx, y + dy, out Foot f)) continue;
                double falls = (here.height - f.height) / (WalkMetres * (dx != 0 && dy != 0 ? 1.4142135623730951 : 1.0));
                if (falls <= most) continue;
                most = falls;
                bx = dx;
                by = dy;
                to = f;
            }
            if (bx == 0 && by == 0)
            {
                if (head <= 0.0 || !FootAt(x + px, y + py, out to)) break;
                bx = px;
                by = py;
            }
            head = System.Math.Min(RollCap, head + here.height - to.height - RollGives * WalkMetres * (bx != 0 && by != 0 ? 1.4142135623730951 : 1.0));
            byte mode = ModeOf(to);
            if (head < 0.0 || mode == StepRule.Blocked) break;
            x += bx;
            y += by;
            px = bx;
            py = by;
            here = to;
            way.Add((x, y));
            if (mode != StepRule.Walk || BurnsAt(x, y)) break; // into the water, or a fire
            if (HoldsThing(to.thing) && (head -= kind == Rock ? RollPlantRock : RollPlant) <= 0.0) break;
        }
        return way;
    }

    bool BurnsAt(long x, long y)
    {
        foreach (var s in heatSources) if (s.y == y && EastOf(s.x, x) == 0) return true;
        return false;
    }

    // ---- On its way

    byte rollKind = NoItem;
    List<(long x, long y)> rollWay;              // the first: where it landed
    int rollAt;                                  // of them, the one it is on
    float rollBegan;
    bool Rolling => rollWay != null;

    void ForgetRoll() { rollWay = null; rollKind = NoItem; }

    // From Throw, with its way. It begins when what was thrown has landed.
    void RollBegins(byte kind, long x, long y, List<(long x, long y)> way)
    {
        way.Insert(0, (x, y));
        rollKind = kind;
        rollWay = way;
        rollAt = 0;
        rollBegan = Slides ? flight.began + flight.lasts : 0f;
        if (!Slides) RollStep();
    }

    // Update: the cells it has gone by since the last picture. now: all that is left, before another is thrown.
    void RollStep(bool now = false)
    {
        while (Rolling)
        {
            if (!now && Slides && Time.unscaledTime < rollBegan + RollEach * (rollAt + 1)) return;
            Animal met = rollAt + 1 < rollWay.Count ? AnimalAt(rollWay[rollAt + 1].x, rollWay[rollAt + 1].y) : null;
            if (met != null && met.stunned <= 0.0) // it does not hurt: it runs
            {
                met.ofYou.sure = 100.0;
                met.ofYou.x = rollWay[rollAt].x;
                met.ofYou.y = rollWay[rollAt].y;
            }
            if (met != null || rollAt + 1 >= rollWay.Count) { RollEnds(); return; }
            rollAt++;
            (long x, long y) = rollWay[rollAt];
            if (rollAt % RollSounds == 0) SoundsAt(x, y, 0.5 * Items[rollKind].loud);
            FallStartles(x, y);
        }
    }

    void RollEnds()
    {
        (long x, long y) = rollWay[rollAt];
        byte kind = rollKind;
        if (TraceBegin("rolls", WalkerCell)) { TraceAdd("is", Items[kind].name); TraceAdd("cells", rollAt); TraceAdd("x", x); TraceAdd("y", y); TraceEnd(); }
        ForgetRoll();
        SoundsAt(x, y, 0.5 * Items[kind].loud);
        Falls(kind, x, y);
        if (fellWet) splash = (kind, x, y, Time.unscaledTime, driftClock);
        viewStale = bigDirty = true;
    }

    // From DrawSlides, as its flight.
    void DrawRoll(System.Func<double, double, Vector2> on, System.Action<Texture2D, Vector2, float> put, float dot)
    {
        if (!Rolling || Flying) return;
        float part = Mathf.Clamp01((Time.unscaledTime - rollBegan) / RollEach - rollAt);
        (long x, long y) a = rollWay[rollAt], b = rollWay[Mathf.Min(rollAt + 1, rollWay.Count - 1)];
        Vector2 at = Vector2.Lerp(on(a.x, a.y), on(a.x + EastOf(a.x, b.x), b.y), part);
        for (int back = 0; back < RollTail && back <= rollAt; back++) // its dust, or it is one more of the stones of the ground
        {
            (long x, long y) p = rollWay[rollAt - back];
            float fades = 1f - (back + part) / RollTail, size = (1.2f + 1.6f * (1f - fades)) * dot;
            Vector2 puff = on(p.x, p.y) + new Vector2((back * 5 % 3 - 1) * dot, -2f * dot * (1f - fades));
            DrawRect(new Rect(puff.x - size, puff.y - size, 2f * size, 2f * size), new Color(0.98f, 0.92f, 0.8f, 0.6f * fades));
        }
        dot *= 1.5f;
        DrawRect(new Rect(at.x - dot, at.y, 2f * dot, 2f * dot), new Color(0f, 0f, 0f, 0.5f)); // its shadow
        put(Sprite(0UL, false, ItemMarks[rollKind], ItemColours[rollKind]), at - new Vector2(0f, 1.5f * dot * (rollAt % 2 == 0 ? part : 1f - part)), dot);
    }

    // ---- What hears it

    // Who does not know of one yet looks there.
    void SoundsAt(long x, long y, double loud)
    {
        double calm = SenseRule.Calm(System.Math.Sqrt(windX * windX + windY * windY));
        foreach (Animal a in animals)
        {
            if (a.stunned > 0.0 || !OnGround(a.x, a.y) || a.ofYou.sure >= SenseRule.Sure) continue;
            double dx = EastOf(x, a.x), dy = a.y - y, off = System.Math.Max(WalkMetres, WalkMetres * System.Math.Sqrt(dx * dx + dy * dy));
            if (SenseRule.Hearing(Species.Guanaco, loud, calm, RiverAt(a.x, a.y), 0.0) <= off) continue;
            a.ofYou.sure = System.Math.Max(a.ofYou.sure, 50.0);
            a.ofYou.x = x;
            a.ofYou.y = y;
            a.ofYou.doubt = 1.0;
            a.ofYou.by = SenseRule.Hears;
        }
    }

    // What falls or rolls by hushes the frogs and puts the fireflies out, as who walks (accepted on 2026-12-24).
    void FallStartles(long x, long y)
    {
        if (fliesOut) foreach (Place p in places) if (p.flies.Count > 0) Startles(p, x, y, 4, false);
    }

    // What burns, thrown on a fire that has room for it, feeds it.
    bool FeedsFire(byte kind, long x, long y)
    {
        if (FeedsOf(kind) <= 0.0) return false;
        foreach (Campfire f in campfires)
        {
            if (f.y != y || EastOf(f.x, x) != 0 || f.Wood + FeedsOf(kind) > FireHolds + 1e-6) continue;
            f.Feed(FeedsOf(kind));
            if (TraceBegin("fire", WalkerCell)) { TraceAdd("is", "fed by a throw"); TraceAdd("left", f.left); TraceAdd("lasts", f.Lasts); TraceEnd(); }
            return true;
        }
        return false;
    }

    // ---- The rock

    // By a draw of its own, so that the stones and the sticks are where they were.
    bool RockAt(long x, long y)
    {
        long key = CellKey(x, y);
        uint draw = AdventureRule.Draw(seed ^ (int)(key ^ key >> 32), adventure ? adventureNo : 0, ItemUse + 2) % 10000u;
        if (draw >= 600u || itemsTaken.Contains(key) || !FootAt(x, y, out Foot f) || f.type <= CellJob.Shallow || ModeOf(f) != StepRule.Walk) return false;
        if (draw < (f.type == CellJob.Rock ? 25u : f.type == CellJob.Bare ? 20u : 0u)) return true;
        for (int c = 0; c < 9; c++)
            if (c != 4 && FootAt(x + c % 3 - 1, y + c / 3 - 1, out Foot by) && ModeOf(by) == StepRule.Blocked && (by.thing & CoverRule.KindBits) == CoverRule.Boulder) return true;
        return false;
    }

    // The rocks of the ground itself (the pale shapes on a hillside): one is lifted from them as a stone from gravel, without end. Those that
    // block the way are too large. Claudio, 2026-12-26: he walked 413 steps over them and found none to lift.
    bool RocksOf(long x, long y, out bool huge)
    {
        huge = false;
        if (!FootAt(x, y, out Foot f) || f.type <= CellJob.Shallow || (f.thing & CoverRule.KindBits) != CoverRule.Boulder) return false;
        huge = ModeOf(f) == StepRule.Blocked;
        return true;
    }

    // Who swims cannot hold it.
    void LoseRock()
    {
        byte what = Carries;
        has[what] = 0;
        Falls(what, WalkX, WalkY);
        if (held == what) held = Stone;
        if (TraceBegin("leave", WalkerCell)) { TraceAdd("is", Items[what].name); TraceAdd("why", "to swim"); TraceEnd(); }
    }

    // ---- Of a battery and Run all tests

    // To where a stone would roll the farthest, within a throw of here: the place, and it is thrown.
    void ThrowToRoll(byte kind)
    {
        has[kind] = System.Math.Max(has[kind], 1);
        held = kind;
        int reach = (int)(Items[kind].reach / WalkMetres), far = 0;
        long bx = 0, by = 0;
        for (int j = -reach; j <= reach; j++)
            for (int i = -reach; i <= reach; i++)
            {
                if (i == 0 && j == 0 || MetresTo(WalkX + i, WalkY + j) > Items[kind].reach) continue;
                int cells = RollFrom(kind, WalkX + i, WalkY + j).Count;
                if (cells <= far) continue;
                far = cells;
                bx = WalkX + i;
                by = WalkY + j;
            }
        if (far == 0) { batteryLines.Add($"  nowhere to roll a {Items[kind].name}"); return; }
        var way = RollFrom(kind, bx, by);
        var again = RollFrom(kind, bx, by);
        Throw(bx, by);
        batteryLines.Add($"  a {Items[kind].name} thrown to {bx - WalkX},{by - WalkY} rolls {far} cells, to {way[far - 1].x - WalkX},{way[far - 1].y - WalkY}; twice the same {way[far - 1] == again[again.Count - 1]}");
    }

    // The same rolls from a window ten cells away, of those that stay inside of both.
    string RollCheck()
    {
        MakeBigPicture(WalkScale); // the check before leaves the window where it looked
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        var ends = new List<(long x, long y, long toX, long toY, int cells)>();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int rolls = 0, most = 0;
        for (int j = 2; j < walkAcross - 2; j += 3)
            for (int i = 12; i < walkAcross - 2; i += 3)
            {
                var way = RollFrom(Stone, x0 + i, y0 + j);
                rolls++;
                most = System.Math.Max(most, way.Count);
                bool inside = way.Count > 0 && way.Count < RollMost;
                foreach ((long x, long y) in way) if (x < x0 + 12 || x >= x0 + walkAcross - 2 || y < y0 + 2 || y >= y0 + walkAcross - 2) inside = false;
                if (inside) ends.Add((x0 + i, y0 + j, way[way.Count - 1].x, way[way.Count - 1].y, way.Count));
            }
        double ms = watch.Elapsed.TotalMilliseconds;
        SetView(ViewX + 10L * WalkCell, ViewY);
        MakeBigPicture(WalkScale);
        int differ = 0;
        foreach (var e in ends)
        {
            var way = RollFrom(Stone, e.x, e.y);
            if (way.Count != e.cells || way[way.Count - 1] != (e.toX, e.toY)) differ++;
        }
        SetView(ViewX - 10L * WalkCell, ViewY);
        MakeBigPicture(WalkScale);
        return $"\nrolling: {rolls} stones, {ms:0.0} ms, the farthest {most} cells; from a window ten cells away {differ} of {ends.Count} end elsewhere";
    }
}
