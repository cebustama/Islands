using System.Collections.Generic;
using UnityEngine;

// PL-14: somewhere to go. Each adventure has a goal, a point some way off, with a sign that leads to it; getting there ends it.
// Design: Documentation~/research/2026-12-23-goal-and-cold.md. Asked for by Claudio (2026-12-22): a visible goal, before survival.
//
// - It comes out of the map's seed, the number of the adventure and the slider Goal (metres in a straight line; 0 = none): the same start
//   and the same slider are the same goal.
// - It can be reached on foot: the way is looked for over the tiles between the two (A*, with the costs of StepRule), walking and wading,
//   never swimming. The tiles have the sea at its highest, so no tide closes the way. The strength and the heat are not looked at.
// - Of the first two directions with a way, the one with more to overcome: climbing, wading, going round (asked for on 2026-12-23).
// - Where a way does not reach, another direction; if none does, the farthest dry cell that any of them reached.
// - Once there one can go on (NoiseLab.Adventure.GoOn) to another goal, never back the way one came.
public partial class NoiseLab
{
    const int GoalTries = 6, GoalWays = 2, GoalUse = 5000, GoalUses = 200;  // directions tried; the first of its draws (AdventureRule.Draw)
    const int GoalNear = 1, GoalSnap = 12;    // cells: from here one has arrived; how far from the point drawn a dry cell is looked for
    const double GoalLeast = 30.0;            // metres: nearer than this it is no goal
    static readonly Color32 GoalGold = new Color32(0xFF, 0xD0, 0x30, 255);

    float goalMetres = 500f;     // of the next adventure; 0 = none
    bool goalSet;
    long goalX, goalY;           // its cell
    int goalTried, goalsReached; // goals reached before this one with the same body
    long goalFromX, goalFromY;   // where one stood when it was set
    double goalClimb, goalWade, goalScore; // metres of the way that go up, and in the water; what it has to overcome
    float goalMs;
    double goalStraight, goalWay, goalWaySeconds; // from the start: in a straight line, by the way found, and its seconds
    readonly List<long> goalPath = new List<long>(); // that way, from the start: x, y of each cell
    readonly Queue<(long x, long y)> goalLegs = new Queue<(long, long)>(); // a battery follows it by parts

    static long CellsAround => WalkTilesAround * WalkN;

    // Cells to the east from one column to another, the short way round the planet.
    static long EastOf(long from, long to)
    {
        long round = CellsAround, d = ((to - from) % round + round) % round;
        return d > round / 2 ? d - round : d;
    }

    double GoalDistance => WalkMetres * System.Math.Sqrt((double)EastOf(WalkX, goalX) * EastOf(WalkX, goalX) + (double)(goalY - WalkY) * (goalY - WalkY));
    bool GoalHere => !storyOn && goalSet && System.Math.Abs(EastOf(WalkX, goalX)) <= GoalNear && System.Math.Abs(goalY - WalkY) <= GoalNear;

    void DropTheGoal()
    {
        goalSet = false;
        goalPath.Clear();
        goalLegs.Clear();
        goalTried = 0;
        goalMs = 0f;
        goalStraight = goalWay = goalWaySeconds = goalClimb = goalWade = 0.0;
        goalScore = double.NegativeInfinity;
        goalsReached = 0;
    }

    // From where one stands, once the start is found.
    void FindGoal(int number) => FindGoal(number, 0, 0.0, 0.0);

    // The goal after so many reached: not back towards where one came from (cameX, cameY: the way one came, in cells).
    void FindGoal(int number, int reached, double cameX, double cameY)
    {
        DropTheGoal();
        goalsReached = reached;
        goalFromX = WalkX;
        goalFromY = WalkY;
        if (goalMetres < GoalLeast) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        long keepX = ViewX, keepY = ViewY, x = WalkX, y = WalkY;
        int use = GoalUse + reached * GoalUses, ways = 0;
        double far = goalMetres / WalkMetres;
        cellTileClock++; // the tiles of this search are not thrown away while it lasts
        while (goalTried < GoalTries)
        {
            goalTried++;
            double a, b, length;
            do // a direction: a point in the circle, by whole draws and a root
            {
                a = AdventureRule.Draw(seed, number, use++) / 2147483648.0 - 1.0;
                b = AdventureRule.Draw(seed, number, use++) / 2147483648.0 - 1.0;
                length = System.Math.Sqrt(a * a + b * b);
            } while (length < 0.1 || length > 1.0 || a * cameX + b * cameY < -0.3 * length * System.Math.Sqrt(cameX * cameX + cameY * cameY));
            long toX = x + (long)System.Math.Floor(far * a / length + 0.5), toY = y + (long)System.Math.Floor(far * b / length + 0.5);
            if (!Walkable(toY)) continue;
            if (GoalWay(x, y, toX, toY, 0.6 * far) && ++ways == GoalWays) break;
        }
        SetView(keepX, keepY);
        TrimCellTiles();
        goalSet = goalStraight >= GoalLeast;
        if (!goalSet) goalPath.Clear();
        goalMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // The quickest way on foot, over the tiles that hold both ends, to a dry cell by that point. What it finds is kept if there is more to
    // overcome than in what there was, or, while none got there, if it is farther. True: it got there, or at least so many cells away.
    bool GoalWay(long x, long y, long toX, long toY, double enough)
    {
        long tx0 = FloorDiv(System.Math.Min(x, toX - GoalSnap), WalkN), tx1 = FloorDiv(System.Math.Max(x, toX + GoalSnap), WalkN);
        long ty0 = FloorDiv(System.Math.Min(y, toY - GoalSnap), WalkN), ty1 = FloorDiv(System.Math.Max(y, toY + GoalSnap), WalkN);
        int cols = (int)(tx1 - tx0 + 1), rows = (int)(ty1 - ty0 + 1), w = cols * WalkN, h = rows * WalkN;
        var tiles = new CellTile[cols * rows];
        for (int t = 0; t < tiles.Length; t++)
        {
            long tx = tx0 + t % cols, ty = ty0 + t / cols, id = CellTileId(tx, ty);
            if (!cellTiles.TryGetValue(id, out tiles[t])) cellTiles[id] = tiles[t] = MakeCellTile(tx, ty);
            tiles[t].used = cellTileClock;
        }
        CellTile Tile(int k, out int c)
        {
            int i = k % w, j = k / w;
            c = j % WalkN * WalkN + i % WalkN;
            return tiles[j / WalkN * cols + i / WalkN];
        }
        double Speed(CellTile t, int c) => t.flowX == null || walkCurrent == 0 ? 0.0 : walkCurrent * System.Math.Sqrt((double)t.flowX[c] * t.flowX[c] + (double)t.flowY[c] * t.flowY[c]);
        byte Thing(CellTile t, int c) => t.things != null ? t.things[c] : CoverRule.None;
        byte Mode(int k) { CellTile t = Tile(k, out int c); return StepRule.Mode(t.types[c], Thing(t, c), t.depths[c], Speed(t, c)); }
        bool Dry(int k) { CellTile t = Tile(k, out int c); return t.types[c] > CellJob.Shallow && StepRule.Mode(t.types[c], Thing(t, c), t.depths[c], 0.0) == StepRule.Walk; }

        int start = (int)(y - ty0 * WalkN) * w + (int)(x - tx0 * WalkN), ti = (int)(toX - tx0 * WalkN), tj = (int)(toY - ty0 * WalkN), nearest = int.MaxValue, goal = -1;
        for (int dy = -GoalSnap; dy <= GoalSnap; dy++)
            for (int dx = -GoalSnap; dx <= GoalSnap; dx++)
                if (dx * dx + dy * dy < nearest && Dry((tj + dy) * w + ti + dx)) { nearest = dx * dx + dy * dy; goal = (tj + dy) * w + ti + dx; }
        if (goal < 0) return false; // water, or a cliff of trunks
        ti = goal % w;
        tj = goal / w;

        double metres = WalkMetres;
        int Left(int k)
        {
            int dx = System.Math.Abs(k % w - ti), dy = System.Math.Abs(k / w - tj);
            return (int)(metres * (System.Math.Max(dx, dy) + 0.41421356 * System.Math.Min(dx, dy)) * StepRule.LeastMs);
        }
        var cost = new int[w * h];
        var from = new int[w * h];
        for (int k = 0; k < cost.Length; k++) cost[k] = int.MaxValue;
        var heap = new long[1 << 14];
        int size = 0;
        void Push(long key)
        {
            if (size == heap.Length) System.Array.Resize(ref heap, 2 * size);
            int at = size++;
            while (at > 0 && heap[(at - 1) / 2] > key) { heap[at] = heap[(at - 1) / 2]; at = (at - 1) / 2; }
            heap[at] = key;
        }
        long Pop()
        {
            long top = heap[0], last = heap[--size];
            int at = 0;
            while (true)
            {
                int child = 2 * at + 1;
                if (child >= size) break;
                if (child + 1 < size && heap[child + 1] < heap[child]) child++;
                if (heap[child] >= last) break;
                heap[at] = heap[child];
                at = child;
            }
            heap[at] = last;
            return top;
        }
        double Straight(int k) { double dx = k % w - start % w, dy = k / w - start / w; return System.Math.Sqrt(dx * dx + dy * dy); }

        cost[start] = 0;
        from[start] = -1;
        Push((long)Left(start) << 24 | (uint)start);
        int best = start, bestLeft = Left(start);
        while (size > 0)
        {
            long key = Pop();
            int k = (int)(key & 0xFFFFFF), left = Left(k), so = cost[k];
            if (key >> 24 != (long)so + left) continue; // an older, dearer way to this cell
            if (left < bestLeft && Dry(k)) { best = k; bestLeft = left; }
            if (k == goal) break;
            int i = k % w, j = k / w;
            float height = Tile(k, out int here).heights[here];
            for (int d = 0; d < 8; d++)
            {
                int ni = i + (d == 0 || d == 3 || d == 5 ? -1 : d == 2 || d == 4 || d == 7 ? 1 : 0), nj = j + (d < 3 ? -1 : d < 5 ? 0 : 1);
                if (ni < 0 || nj < 0 || ni >= w || nj >= h) continue;
                int n = nj * w + ni;
                if (!Walkable(ty0 * WalkN + nj)) continue; // NoiseLab.Start
                byte mode = Mode(n);
                if (mode == StepRule.Blocked || mode == StepRule.Swim) continue;
                CellTile t = Tile(n, out int c);
                int takes = StepRule.Milliseconds(mode, t.types[c], Thing(t, c), t.depths[c], Speed(t, c), ((double)t.heights[c] - height) * MetresPerHeight, metres * (ni == i || nj == j ? 1.0 : 1.4142135623730951));
                if (so + takes >= cost[n]) continue;
                int there = leanTo < 0 ? so + takes : so + takes * LeanOf(leanTo, t, c) / 100; // NoiseLab.Thread
                if (there >= cost[n]) continue;
                cost[n] = there;
                from[n] = k;
                Push((long)(there + Left(n)) << 24 | (uint)n);
            }
        }

        double got = Straight(best), way = 0.0, climb = 0.0, wade = 0.0;
        bool reached = best == goal || got >= enough;
        for (int k = best; from[k] >= 0; k = from[k])
        {
            double run = metres * (k % w == from[k] % w || k / w == from[k] / w ? 1.0 : 1.4142135623730951);
            way += run;
            climb += System.Math.Max(0.0, ((double)Tile(k, out int c).heights[c] - Tile(from[k], out int b).heights[b]) * MetresPerHeight);
            if (Mode(k) == StepRule.Wade) wade += run;
        }
        double score = reached ? 1e6 + 2.0 * climb + 3.0 * wade + way - got * metres : got * metres; // ours
        if (score <= goalScore) return reached;
        goalScore = score;
        goalStraight = got * metres;
        goalWaySeconds = cost[best] / 1000.0;
        goalWay = way;
        goalClimb = climb;
        goalWade = wade;
        goalPath.Clear();
        for (int k = best; k >= 0; k = from[k])
        {
            goalPath.Add(ty0 * WalkN + k / w); // y, x: turned round below
            goalPath.Add(tx0 * WalkN + k % w);
        }
        goalPath.Reverse();
        goalX = tx0 * WalkN + best % w;
        goalY = ty0 * WalkN + best / w;
        return reached;
    }

    // A battery's: along the way found, by parts that fit in the window.
    void FollowGoal()
    {
        const int part = 12;
        goalLegs.Clear();
        for (int p = 2 * part; p < goalPath.Count - 2; p += 2 * part) goalLegs.Enqueue((goalPath[p], goalPath[p + 1]));
        if (goalSet) goalLegs.Enqueue(storyOn ? (storyX, storyY) : (goalX, goalY));
    }

    // On the picture, so that a recording has it: the goal's cell in a thin gold frame or, while it is out of the window, a small gold point
    // at the edge, where the way to it leaves. How far it is, in the lines at the foot. (Small and at the edge: Claudio, 2026-12-23.)
    void DrawGoal(Color32[] pixels, int wide)
    {
        if (!goalSet || AdventureOver || ByTrail) return; // NoiseLab.Thread
        int across = shownAcross, block = wide / across; // NoiseLab.Near
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        long gi = EastOf(x0, goalX), gj = goalY - y0;
        void Put(int x, int y, Color32 c, float a) { if (x >= 0 && y >= 0 && x < wide && y < wide) pixels[y * wide + x] = Color32.Lerp(pixels[y * wide + x], c, a); }
        var dark = new Color32(20, 16, 8, 255);
        if (storyOn) // an area and not a cell: NoiseLab.Story
        {
            bool inside = InStoryArea;
            DrawStoryArea(pixels, wide, (gi + 0.5) * block, (gj + 0.5) * block, (StoryRadius + 0.5) * block, inside ? 0.35f : 0.7f);
            if (inside || gi >= 0 && gj >= 0 && gi < across && gj < across) return;
        }
        else if (gi >= 0 && gj >= 0 && gi < across && gj < across)
        {
            int left = (int)gi * block, low = (int)gj * block, thick = Mathf.Max(2, wide / 256);
            for (int y = -thick - 1; y < block + thick + 1; y++)
                for (int x = -thick - 1; x < block + thick + 1; x++)
                {
                    int outside = Mathf.Max(Mathf.Max(-x, x - block + 1), Mathf.Max(-y, y - block + 1));
                    if (outside > 0) Put(left + x, low + y, outside <= thick ? GoalGold : dark, outside <= thick ? 1f : 0.6f);
                }
            return;
        }
        double wx = (EastOf(x0, WalkX) + 0.5) * block, wy = (WalkY - y0 + 0.5) * block, dx = EastOf(WalkX, goalX), dy = goalY - WalkY, length = System.Math.Sqrt(dx * dx + dy * dy);
        dx /= length;
        dy /= length;
        double size = wide / 56.0, side = 1.4 * size, head = 0.075 * wide, foot = 0.13 * wide; // the title and the lines at the foot are over the picture
        double run = System.Math.Min(dx > 0.0 ? (wide - side - wx) / dx : dx < 0.0 ? (side - wx) / dx : 1e9, dy > 0.0 ? (wide - head - wy) / dy : dy < 0.0 ? (foot - wy) / dy : 1e9);
        Chevron(pixels, wide, wx + run * dx, wy + run * dy, dx, dy, size, GoalGold, dark); // NoiseLab.Near
    }

    string GoalLine()
    {
        if (!goalSet || AdventureOver) return null;
        double dx = EastOf(WalkX, goalX), dy = goalY - WalkY;
        return $"goal: {GoalDistance:0} m to the {CompassNames[(Mathf.RoundToInt(Mathf.Atan2((float)dy, (float)dx) * Mathf.Rad2Deg / 45f) + 8) % 8]}";
    }

    string GoalSummary() => !goalSet ? $"goal: none ({goalTried} directions tried, {goalMs:0} ms)"
        : $"goal: {goalStraight:0} m away in a straight line, {goalWay:0} m and {goalWaySeconds / 60.0:0.0} min by the way found, {goalClimb:0} m up and {goalWade:0} m in the water, in {goalTried} directions and {goalMs:0} ms; now {GoalDistance:0} m";
}
