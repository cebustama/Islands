using System.Collections.Generic;
using UnityEngine;

// PL-14: the story, the only way to play a game. Asked for by Claudio on 2026-12-24, after playing 0.14.31: what leads one on is the next place, and
// not its cell but the area where to look for it. Design: Documentation~/research/2026-12-24-story-hands-and-rest.md.
//
// - The next place is one of those that the world has anyway (NoiseLab.Places), in the tiles around the one just found. Nothing is put there for it.
// - Which one: first the pairs that tell something together (planning/exploration/Chained_Places_Seed.md), then the kinds one has seen least: so the
//   kinds even out by where one is led, and the world stays the seed's.
// - It can be reached on foot (NoiseLab.Goal, the same search). The area is a circle that always holds the place, its middle moved by a draw.
// - The tiles are looked at one at a time while one plays, in a fixed order: the same place found from the same cell leads to the same next one.
public partial class NoiseLab
{
    const int GoalStory = -2;                    // among the goals of a game (NoiseLab.Game)
    const int StoryRadius = 20, StoryOff = 12;   // cells: of the area; how far its middle may be from the place
    const int StoryNear = 9, StoryWide = 25, StoryTiles = 49; // tiles looked at for a kind that the story has not had; for any; at most
    const double StoryLeast = 54.0, StoryMost = 800.0, StoryLikes = 200.0; // metres to the next place
    const double HardClimb = 25.0, HardWade = 6.0; // metres of a leg after which a rest is better (ours)
    const int GoesFirst = 0, GoesByTrail = 1, GoesOn = 2, GoesAnew = 3, GoesBlind = 4; // how the next place is told
    const float StoryEach = 0.35f, StoryStays = 9f; // s between two tiles; that what it says stays

    static readonly (int from, int to)[] StoryPairs = { (PumaKill, Hearth), (DungHeap, Blind), (Thirst, Lagoon), (Blind, DungHeap), (Winter, Hearth), (Lagoon, Giants), (Hearth, PumaKill), (Knapping, Blind), (Blind, Knapping), (Giants, Apacheta), (Apacheta, Hearth), (PumaKill, Bed), (Bed, Knapping) };

    bool storyOn, storyLooking, storyTells, storyTries;
    int storyFound, storyLooked, storyFrom = -1, storyTo = -1, storyLast = -1; // places found; tiles looked at; the kinds of the last one and of the next
    long storyTile, storyX, storyY;              // of the next place, which nothing on the screen tells
    long storyAskedX, storyAskedY;               // where one stood when it was looked for
    float storyDue, storyTellAt;
    float storyMs;
    readonly List<(long tile, int machine, long x, long y, double metres)> storyCan = new List<(long, int, long, long, double)>();
    readonly HashSet<(long, int)> storyDone = new HashSet<(long, int)>();
    readonly int[] storySeen = new int[Machines.Length];

    bool InStoryArea => storyOn && goalSet && WalkMetres * StoryRadius >= GoalDistance;

    void StoryStart()
    {
        storyFound = storiesTold = 0;
        storyFrom = storyLast = -1;
        storyHard = hasEdge = edgeLies = false;
        storyDone.Clear();
        System.Array.Clear(storySeen, 0, storySeen.Length);
        System.Array.Clear(storyTimes, 0, storyTimes.Length);
        ThreadBegins(0, -1); // NoiseLab.Thread
        StoryAsk();
        while (storyLooking) StoryLook();
        storyTellAt = Time.unscaledTime + 5f;
    }

    void StoryAsk()
    {
        DropTheGoal();
        storyCan.Clear();
        storyLooked = 0;
        storyTo = -1;
        storyMs = 0f;
        storyLooking = true;
        storyTries = false;
        storyTells = false;
        storyAskedX = WalkX;
        storyAskedY = WalkY;
        storyDue = 0f;
    }

    // Update.
    void StoryStep()
    {
        if (!storyOn || !adventure || AdventureOver || adventureAsked != 0 || bigDirty || dirty || gameMapOpen || bagOpen || bigPicture == null || recordWant) return;
        float now = Time.unscaledTime;
        if (storyLooking)
        {
            if (battery == null && now < storyDue) return;
            storyDue = now + StoryEach;
            StoryLook();
            viewStale = bigDirty = true;
        }
        else if (opening == "" && storyTells && now >= storyTellAt && now >= noticeAt + StaysFor(Said(noticeSaid)) && !walkGoing && !crossHeld)
        {
            storyTells = false;
            walkNote = noticeSaid = $"the story goes on {(thread.step > 0 ? ByTrail ? GoesBlind : trailSigns > 0 ? GoesByTrail : GoesOn : thread.story == 0 ? GoesFirst : GoesAnew)}: {ToThe(EastOf(WalkX, goalX), goalY - WalkY)}";
            noticeAt = now + StoryStays - StaysFor(Said(noticeSaid));
        }
        else if (ByTrail) TrailStrays(); // NoiseLab.Thread
        else if (!goalSet && (System.Math.Abs(EastOf(storyAskedX, WalkX)) > 128 || System.Math.Abs(WalkY - storyAskedY) > 128)) StoryAsk(); // there was nothing: farther on, again
    }

    // One tile more, round and round. With one of the pairs, or once the near ones are all looked at and there is a kind that this story has not had, it chooses.
    void StoryLook()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        long keepX = ViewX, keepY = ViewY;
        if (storyTries && storyCan.Count > 0) // one way looked for at a time: each may ask for some new tiles
        {
            StoryChoose();
            TrimCellTiles();
            storyMs += (float)watch.Elapsed.TotalMilliseconds;
            return;
        }
        int x = 0, y = 0, dx = 0, dy = -1;
        for (int s = 0; s < storyLooked; s++)
        {
            if (x == y || x < 0 && x == -y || x > 0 && x == 1 - y) (dx, dy) = (-dy, dx);
            x += dx;
            y += dy;
        }
        storyLooked++;
        long tx = FloorDiv(storyAskedX, WalkN) + x, ty = FloorDiv(storyAskedY, WalkN) + y;
        if (ty > 0 && ty < WalkTilesHigh - 1)
        {
            long id = CellTileId(tx, ty);
            foreach (Place p in PlacesOfTile(tx, ty))
            {
                double ex = EastOf(storyAskedX, p.x), ey = p.y - storyAskedY, metres = WalkMetres * System.Math.Sqrt(ex * ex + ey * ey);
                if (Walkable(p.y) && metres >= StoryLeast && metres <= StoryMost && !storyDone.Contains((id, p.machine))) storyCan.Add((id, p.machine, p.x, p.y, metres));
            }
        }
        SetView(keepX, keepY); // a tile made far away took it there, and the way begins where one stands
        if (storyCan.Exists(c => !Repeats(c.machine) && (storyLooked >= StoryNear || PairsWell(storyFrom, c.machine))) || storyLooked >= StoryWide && storyCan.Exists(c => c.machine != storyLast && SeenTimes(c.machine) < 2) || storyLooked >= StoryTiles) StoryChoose();
        SetView(keepX, keepY);
        TrimCellTiles();
        storyMs += (float)watch.Elapsed.TotalMilliseconds;
    }

    // Of a tile that may be far from here. Whoever asks puts the view back after it.
    List<Place> PlacesOfTile(long tx, long ty)
    {
        CellTile t = StoryTile(tx, ty);
        return MakePlaces(tx, ty, t);
    }

    CellTile StoryTile(long tx, long ty)
    {
        PrepareNear();
        string key = CellTileKey();
        if (cellTileKey != key) { cellTiles.Clear(); cellTileKey = key; }
        cellTileClock++;
        long id = CellTileId(tx, ty);
        if (!cellTiles.TryGetValue(id, out CellTile t)) cellTiles[id] = t = MakeCellTile(tx, ty);
        t.used = cellTileClock;
        return t;
    }

    bool Repeats(int machine) => (thread.seen >> machine & 1) != 0; // in this story: NoiseLab.Thread

    int SeenTimes(int machine) => Repeats(machine) ? storyTimes[machine] : 0;
    readonly int[] storyTimes = new int[Machines.Length]; // of each kind, in this story

    static bool PairsWell(int from, int to) => System.Array.Exists(StoryPairs, p => p.from == from && p.to == to);

    double StoryScore((long tile, int machine, long x, long y, double metres) c) =>
        (Repeats(c.machine) ? 1500.0 * SeenTimes(c.machine) : 0.0) + (c.machine == storyLast ? 3000.0 : 0.0) + // never the same twice running, if there is anything else within reach (Claudio, 2026-12-26)
         (PairsWell(storyFrom, c.machine) ? -1000.0 : 0.0) + (storyHard && (c.machine == Hearth || c.machine == Lagoon) ? -500.0 : 0.0) // a rest after a hard leg, for less than a pair
        + 100.0 * storySeen[c.machine] + System.Math.Abs(c.metres - StoryLikes);

    // The best of them that can be reached. None: it goes on looking, up to the last tile.
    void StoryChoose()
    {
        long keepX = ViewX, keepY = ViewY;
        cellTileClock++;
        storyCan.Sort((a, b) => StoryScore(a) != StoryScore(b) ? StoryScore(a).CompareTo(StoryScore(b)) : a.tile != b.tile ? a.tile.CompareTo(b.tile) : a.machine.CompareTo(b.machine));
        if (storyCan.Count > 0)
        {
            var c = storyCan[0];
            storyCan.RemoveAt(0);
            DropTheGoal();
            leanTo = thread.step > 0 ? thread.thread : -1; // NoiseLab.Thread
            bool gets = GoalWay(WalkX, WalkY, WalkX + EastOf(WalkX, c.x), c.y, 1e9);
            leanTo = -1;
            SetView(keepX, keepY);
            storyTries = !gets && storyCan.Count > 0;
            if (!gets)
            {
                if (storyCan.Count == 0 && storyLooked >= StoryTiles) storyLooking = false;
                return;
            }
            goalSet = true;
            storyLooking = false;
            storyTile = c.tile;
            storyTo = c.machine;
            storyX = c.x;
            storyY = c.y;
            uint d = PlaceDraw(c.tile, 3900 + c.machine);
            double turn = (d & 0xFFFFu) / 65536.0 * 2.0 * System.Math.PI, off = StoryOff * System.Math.Sqrt((d >> 16) / 65536.0);
            goalX = c.x + (long)System.Math.Round(off * HourRule.Cosine(turn));
            goalY = c.y + (long)System.Math.Round(off * HourRule.Sine(turn));
            storyTells = true;
            trailSigns = 0;
            if (thread.step > 0 && System.Math.Abs(EastOf(storyAskedX, WalkX)) + System.Math.Abs(WalkY - storyAskedY) <= 40) LayTrail();
            if (TraceBegin("chapter", WalkerCell)) { TraceAdd("to", Machines[c.machine].name); TraceAdd("after", storyFrom < 0 ? "" : Machines[storyFrom].name); TraceAdd("metres", c.metres); TraceAdd("way", goalWay); TraceAdd("tiles", storyLooked); TraceAdd("found", storyFound); TraceAdd("trail", trailSigns); TraceAdd("rest", storyHard ? 1 : 0); TraceEnd(); }
            return;
        }
        DropTheGoal();
        if (storyLooked >= StoryTiles) storyLooking = false;
    }

    // From PlacesSeen: any place counts; the one looked for leads on, and what the thread says of it is what is told. null: nothing.
    string StoryFinds(Place p)
    {
        if (!storyOn || !adventure || AdventureOver || !storyDone.Add((p.tile, p.machine))) return null;
        storyFound++;
        storySeen[p.machine]++;
        if (goalSet && (p.tile != storyTile || p.machine != storyTo)) return null;
        storyHard = goalSet && (goalClimb >= HardClimb || goalWade >= HardWade); // of the way and not of the body: the same each time
        int story = thread.story;
        storyTimes[p.machine]++;
        storyLast = p.machine;
        string says = ThreadTells(p);
        if (thread.story != story) System.Array.Clear(storyTimes, 0, storyTimes.Length);
        storyFrom = thread.step > 0 ? p.machine : -1;
        StoryAsk();
        storyTellAt = Time.unscaledTime + NoticeStays;
        storyDue = Time.unscaledTime + 1f;
        return says;
    }

    // ---- On the picture: the edge of the area, and while one is not in it, the point at the edge (NoiseLab.Goal)

    void DrawStoryArea(Color32[] pixels, int wide, double cx, double cy, double radius, float a)
    {
        double thick = System.Math.Max(1.5, wide / 320.0);
        void Span(double from, double to, int y) { for (int x = Mathf.Max(0, (int)System.Math.Ceiling(from)); x < System.Math.Min(wide, to); x++) Dot(pixels, wide, x, y, GoalGold, a); }
        for (int y = Mathf.Max(0, (int)(cy - radius)); y < System.Math.Min(wide, cy + radius); y++)
        {
            double dy = y + 0.5 - cy, outer = radius * radius - dy * dy, inner = (radius - thick) * (radius - thick) - dy * dy;
            if (outer <= 0.0) continue;
            outer = System.Math.Sqrt(outer);
            if (inner <= 0.0) { Span(cx - outer, cx + outer, y); continue; }
            inner = System.Math.Sqrt(inner);
            Span(cx - outer, cx - inner, y);
            Span(cx + inner, cx + outer, y);
        }
    }

    // ---- In words

    static string StoryEs(string note)
    {
        const string goes = "the story goes on ";
        int at = note.LastIndexOf(": ");
        if (!note.StartsWith(goes) || at < 0 || !int.TryParse(note.Substring(goes.Length, at - goes.Length), out int how)) return ThreadSays(note); // NoiseLab.Thread
        int to = System.Array.IndexOf(CompassNames, note.Substring(at + 2));
        if (to < 0) return null;
        string way = TowardsEs[to];
        switch (how)
        {
            case GoesFirst: return $"Alguien pasó por aquí antes que tú. Hay algo al {way}: busca en la zona dorada.";
            case GoesByTrail: return $"Siguió hacia el {way}. Busca sus huellas; en la roca, piedras apiladas.";
            case GoesBlind: return $"Siguió hacia el {way}. Esta vez no hay flecha: sigue el rastro.";
            case GoesOn: return $"Siguió hacia el {way}. Busca en la zona dorada.";
            default: return $"Ahí empieza la historia de otra persona, al {way}. Busca en la zona dorada.";
        }
    }

    string StorySays() => InStoryArea ? StoryGold("Estás en la zona: el lugar está cerca.") + " " : "";

    string StorySummary() => !storyOn ? "story: off" : $"story {thread.story + 1}: thread {thread.thread}, {thread.step} of {ThreadPlaces} told, {trailSigns} signs on the way; {storyFound} places found; the next one {(goalSet ? $"{Machines[storyTo].name}, {GoalDistance:0} m to the middle of its area, {goalWay:0} m by the way" : storyLooking ? "being looked for" : "none")}; {storyLooked} tiles, {storyMs:0} ms";

    // Of Run all tests: chains from here, twice; each next place inside its area, and none twice.
    string StoryCheck()
    {
        bool keepOn = storyOn, keepAdventure = adventure;
        long keepX = ViewX, keepY = ViewY;
        string Chain(out int outside, out int again, out float ms)
        {
            SetView(keepX, keepY);
            outside = again = 0;
            ms = 0f;
            var seen = new HashSet<(long, int)>();
            string says = "";
            storyOn = adventure = true;
            StoryStart();
            for (int c = 0; c < 5 && goalSet; c++)
            {
                double dx = EastOf(goalX, storyX), dy = storyY - goalY;
                if (dx * dx + dy * dy > StoryRadius * StoryRadius) outside++;
                if (!seen.Add((storyTile, storyTo))) again++;
                says += $"{(says == "" ? "" : ", ")}{Machines[storyTo].name} at {WalkMetres * System.Math.Sqrt(EastOf(WalkX, storyX) * (double)EastOf(WalkX, storyX) + (storyY - WalkY) * (double)(storyY - WalkY)):0} m";
                ms = Mathf.Max(ms, storyMs);
                StandOn(storyX, storyY);
                StoryFinds(new Place { tile = storyTile, machine = storyTo, x = storyX, y = storyY });
                while (storyLooking) StoryLook();
            }
            return says;
        }
        try
        {
            string once = Chain(out int outside, out int again, out float ms), twice = Chain(out _, out _, out _);
            return $"\nstory: from here {(once == "" ? "nothing within reach" : once)}; twice {(once == twice ? "the same" : "DIFFER")}, {outside} out of their area, {again} repeated; {ms:0} ms the dearest";
        }
        finally
        {
            storyOn = keepOn;
            adventure = keepAdventure;
            storyLooking = storyTells = hasEdge = edgeLies = storyHard = false;
            thread = default;
            foreach (long key in new List<long>(signs.Keys)) if (signs[key].herd == TrailHerd) signs.Remove(key);
            DropTheGoal();
            SetView(keepX, keepY);
        }
    }
}
