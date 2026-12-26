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
    const int StoryNear = 9, StoryTiles = 25;    // tiles looked at, and if there is nothing in them, at most
    const double StoryLeast = 54.0, StoryMost = 480.0, StoryLikes = 200.0; // metres to the next place
    const float StoryEach = 0.35f, StoryStays = 9f; // s between two tiles; that what it says stays

    static readonly (int from, int to)[] StoryPairs = { (PumaKill, Hearth), (DungHeap, Blind), (Thirst, Lagoon), (Blind, DungHeap), (Winter, Hearth), (Lagoon, Giants), (Hearth, PumaKill) };

    bool storyOn, storyLooking, storyTells;
    int storyFound, storyLooked, storyFrom = -1, storyTo = -1; // places found; tiles looked at; the kinds of the last one and of the next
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
        storyFound = 0;
        storyFrom = -1;
        storyDone.Clear();
        System.Array.Clear(storySeen, 0, storySeen.Length);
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
        else if (opening == "" && storyTells && now >= storyTellAt && now >= noticeAt + NoticeStays && !walkGoing && !crossHeld)
        {
            storyTells = false;
            walkNote = noticeSaid = $"the story goes on {storyFrom} {storyTo}: {ToThe(EastOf(WalkX, goalX), goalY - WalkY)}";
            noticeAt = now + StoryStays - NoticeStays;
        }
        else if (!goalSet && (System.Math.Abs(EastOf(storyAskedX, WalkX)) > 128 || System.Math.Abs(WalkY - storyAskedY) > 128)) StoryAsk(); // there was nothing: farther on, again
    }

    // One tile more, round and round. With one of the pairs, or once the near ones are all looked at, it chooses.
    void StoryLook()
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        long keepX = ViewX, keepY = ViewY;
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
                if (metres >= StoryLeast && metres <= StoryMost && !storyDone.Contains((id, p.machine))) storyCan.Add((id, p.machine, p.x, p.y, metres));
            }
        }
        if (storyCan.Exists(c => PairsWell(storyFrom, c.machine)) || storyLooked >= StoryNear && storyCan.Count > 0 || storyLooked >= StoryTiles) StoryChoose();
        SetView(keepX, keepY);
        TrimCellTiles();
        storyMs += (float)watch.Elapsed.TotalMilliseconds;
    }

    // Of a tile that may be far from here. Whoever asks puts the view back after it.
    List<Place> PlacesOfTile(long tx, long ty)
    {
        PrepareNear();
        string key = CellTileKey();
        if (cellTileKey != key) { cellTiles.Clear(); cellTileKey = key; }
        cellTileClock++;
        long id = CellTileId(tx, ty);
        if (!cellTiles.TryGetValue(id, out CellTile t)) cellTiles[id] = t = MakeCellTile(tx, ty);
        t.used = cellTileClock;
        return MakePlaces(tx, ty, t);
    }

    static bool PairsWell(int from, int to) => System.Array.Exists(StoryPairs, p => p.from == from && p.to == to);

    double StoryScore((long tile, int machine, long x, long y, double metres) c) =>
        (PairsWell(storyFrom, c.machine) ? -1000.0 : 0.0) + 300.0 * storySeen[c.machine] + System.Math.Abs(c.metres - StoryLikes);

    // The best of them that can be reached. None: it goes on looking, up to the last tile.
    void StoryChoose()
    {
        cellTileClock++;
        storyCan.Sort((a, b) => StoryScore(a) != StoryScore(b) ? StoryScore(a).CompareTo(StoryScore(b)) : a.tile != b.tile ? a.tile.CompareTo(b.tile) : a.machine.CompareTo(b.machine));
        while (storyCan.Count > 0)
        {
            var c = storyCan[0];
            storyCan.RemoveAt(0);
            DropTheGoal();
            if (!GoalWay(WalkX, WalkY, WalkX + EastOf(WalkX, c.x), c.y, 1e9)) continue;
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
            if (TraceBegin("chapter", WalkerCell)) { TraceAdd("to", Machines[c.machine].name); TraceAdd("after", storyFrom < 0 ? "" : Machines[storyFrom].name); TraceAdd("metres", c.metres); TraceAdd("way", goalWay); TraceAdd("tiles", storyLooked); TraceAdd("found", storyFound); TraceEnd(); }
            return;
        }
        DropTheGoal();
        if (storyLooked >= StoryTiles) storyLooking = false;
    }

    // From PlacesSeen: any place counts; the one looked for leads on.
    void StoryFinds(Place p)
    {
        if (!storyOn || !adventure || AdventureOver || !storyDone.Add((p.tile, p.machine))) return;
        storyFound++;
        storySeen[p.machine]++;
        if (goalSet && (p.tile != storyTile || p.machine != storyTo)) return;
        storyFrom = p.machine;
        StoryAsk();
        storyTellAt = Time.unscaledTime + NoticeStays;
        storyDue = Time.unscaledTime + 1f;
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
        string[] by = note.StartsWith(goes) && at > 0 ? note.Substring(goes.Length, at - goes.Length).Split(' ') : null;
        int to = by == null ? -1 : System.Array.IndexOf(CompassNames, note.Substring(at + 2));
        if (to < 0 || by.Length != 2 || !int.TryParse(by[0], out int from) || !int.TryParse(by[1], out int next)) return null;
        string way = TowardsEs[to], look = " Busca en la zona dorada.";
        if (from < 0) return $"Algo hay al {way}.{look}";
        if (!PairsWell(from, next)) return $"Hay algo más al {way}.{look}";
        switch (from)
        {
            case PumaKill: return $"Con un puma cerca conviene un fuego: hay un fogón viejo al {way}.{look}";
            case DungHeap: return $"Donde vuelven las manadas, alguien las esperaba: al {way}.{look}";
            case Thirst: return $"Le faltó poco: hay agua al {way}.{look}";
            case Blind: return $"Desde aquí se esperaba a las manadas. Vuelven siempre al {way}.{look}";
            case Winter: return $"Un invierno así pide fuego: hay un fogón viejo al {way}.{look}";
            case Lagoon: return $"Junto al agua hay algo mucho más viejo, al {way}.{look}";
            default: return $"Quien durmió aquí no estaba solo: mira al {way}.{look}";
        }
    }

    string StorySays() => InStoryArea ? StoryGold("Estás en la zona: el lugar está cerca.") + " " : "";

    string StorySummary() => !storyOn ? "story: off" : $"story: {storyFound} places found; the next one {(goalSet ? $"{Machines[storyTo].name}, {GoalDistance:0} m to the middle of its area, {goalWay:0} m by the way" : storyLooking ? "being looked for" : "none")}; {storyLooked} tiles, {storyMs:0} ms";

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
            storyLooking = storyTells = false;
            DropTheGoal();
            SetView(keepX, keepY);
        }
    }
}
