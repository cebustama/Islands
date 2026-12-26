using System.Collections.Generic;
using UnityEngine;

// PL-14: slopes that count, and a staff that is worth carrying. Asked for by Claudio on 2026-12-24, after playing 0.14.34: the staff was not noticed.
// Measured that day and design: Documentation~/research/2026-12-24-feedback-0.14.34.md.
//
// - Most of this land is gentle: in 16 starts of 0.14.34 no step climbed more than 0.26, and few more than 0.18. Asking for more, a start «cuesta» now finds
//   hillsides of up to 0.36, where one slips on half of the ground. The
//   body feels a slope as twice as steep: larger than life, and only for the strength. The ground, the seconds of a step and the ways are the same.
// - From 0.18 one slips without a staff: the step is taken, the foot does not hold, and one goes down cell by cell by the steepest way until a cell where one
//   would not slip, or against something (Claudio, 2026-12-26; it was always two cells back). Slantwise the same ground climbs less: a zigzag gets up without
//   one, so that nobody is left at the bottom of a valley for want of a stick.
// - Going down as steep a step slips too, unless one goes in stealth, that is to go down with care, or walks with a staff; running slips whichever way, even
//   with it (Claudio, 2026-12-26). A way planned takes care by itself: CarefulGait. Measured: Documentation~/research/2026-12-26-slides-and-rolling.md.
public partial class NoiseLab
{
    const double SlopeFeels = 2.0;               // times what it is, for the strength. With 3, any hillside wore one out in 80 m without a staff
    const double SlipFrom = 0.18;                // rise over run of a step from which one slips
    const int SlipPlanMs = 600000;               // what a planner counts for such a step: only if there is no other way
    const double SlipSeconds = 0.5;              // of the world, for each cell down
    const string SlipNote = "you slip: too steep without a staff", SlipDownNote = "you slip: going down without care", SlipRunNote = "you slip: running on a slope";
    const byte SlipNone = 0, SlipUp = 1, SlipCareless = 2, SlipRunning = 3;
    static string SlipSays(byte cause) => cause == SlipRunning ? SlipRunNote : cause == SlipCareless ? SlipDownNote : SlipNote;

    // Of a step between two neighbours of the window: the ground alone, up or down.
    bool TooSteep(int from, int to)
    {
        if (walkMode[to] != StepRule.Walk || walkMode[from] != StepRule.Walk) return false;
        double rise = System.Math.Abs((double)bigHeights[to] - bigHeights[from]) * MetresPerHeight;
        if (rise < SlipFrom * WalkMetres) return false;
        int by = System.Math.Abs(to - from);
        return rise >= SlipFrom * WalkMetres * (by == 1 || by == walkAcross ? 1.0 : 1.4142135623730951);
    }

    // Why one would slip taking it so. SlipNone: one holds.
    byte SlipCause(int from, int to, byte how)
    {
        if (!TooSteep(from, to)) return SlipNone;
        if (how == SenseRule.Run) return SlipRunning;
        return StaffInHand ? SlipNone : bigHeights[to] > bigHeights[from] ? SlipUp : how == SenseRule.Sneak ? SlipNone : SlipCareless;
    }

    bool SlipsAt(int from, int to) => SlipCause(from, to, gait) != SlipNone;

    // How a way planned takes that step: as one goes, or else walking, or else in stealth, the first that holds.
    byte CarefulGait(int from, int to)
    {
        if (SlipCause(from, to, gait) == SlipNone) return gait;
        if (SlipCause(from, to, SenseRule.Walk) == SlipNone) return SenseRule.Walk;
        return SlipCause(from, to, SenseRule.Sneak) == SlipNone ? SenseRule.Sneak : gait;
    }

    // The steepest way up from a cell of the window is one of those.
    bool SteepAt(int k)
    {
        if (cellTypes[k] <= CellJob.Shallow) return false;
        SlopeAt(k, out double east, out double north);
        return east * east + north * north >= SlipFrom * SlipFrom;
    }

    // From a cell where one has lost one's footing, the next one down: the steepest of the eight, if one would slip going up it. -1: here one holds
    // (it is gentle enough, or a trunk, a boulder, water, a fire or an animal is in the way).
    int SlipDown(int k)
    {
        int i = k % walkAcross, j = k / walkAcross, best = -1;
        double most = 0.0;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                int ni = i + dx, nj = j + dy, n = nj * walkAcross + ni;
                if (dx == 0 && dy == 0 || ni < 0 || nj < 0 || ni >= walkAcross || nj >= walkAcross) continue;
                double falls = ((double)bigHeights[k] - bigHeights[n]) / (dx != 0 && dy != 0 ? 1.4142135623730951 : 1.0);
                if (falls <= most || !TooSteep(n, k) && walkMode[n] == StepRule.Walk) continue;
                most = falls;
                best = walkMode[n] != StepRule.Walk || FireAt(n) || AnimalAt(closeX / WalkCell + ni, closeY / WalkCell + nj) != null ? -1 : n;
            }
        return best;
    }

    // A plant or a rock on the cell stops who comes down to it, whatever the slope: hillsides are so even that without them one went down 80 to 220 m
    // (measured on six, 2026-12-26). Of a tree, its trunk and not its crown; a tillandsia has no root.
    bool HoldsHere(int k)
    {
        return cellThings != null && HoldsThing(cellThings[k]);
    }

    static bool HoldsThing(byte thing)
    {
        int kind = thing & CoverRule.KindBits;
        return kind != CoverRule.None && kind != CoverRule.Tillandsia && (kind > CoverRule.Riverside || (thing & CoverRule.Middle) != 0);
    }

    // One cell down, as a step of its own: the picture, the camera and the furrow go with it. False: one holds.
    bool SlideOne()
    {
        int k = WalkerCell, to = k < 0 || slipCells > 0 && HoldsHere(k) ? -1 : SlipDown(k);
        if (to < 0) return false;
        long wasX = WalkX, wasY = WalkY;
        int dx = to % walkAcross - k % walkAcross, dy = to / walkAcross - k / walkAcross;
        SetView(ViewX + (long)dx * WalkCell, ViewY + (long)dy * WalkCell);
        if (WalkX == wasX && WalkY == wasY) return false;
        MarkSlip(wasX, wasY, dx, dy); // NoiseLab.Relief
        SpendTime(to, SlipSeconds, 0.5 * BodyRule.Steep, false, SenseRule.Walk);
        walkSeconds += SlipSeconds;
        AdventureCheck(to);
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
        return true;
    }

    // Of a battery: to the foot of the steepest step in sight, and then straight up, as with the arrows.
    int straightX, straightY;
    void ToSteep() => ToSteepAt(false);
    void ToSteepAt(bool top)                     // top: on its upper cell
    {
        int best = -1;
        double most = 0.0;
        for (int k = 0; k < walkMode.Length; k++)
        {
            int i = k % walkAcross, j = k / walkAcross;
            if (i < 4 || j < 4 || i >= walkAcross - 4 || j >= walkAcross - 4 || walkMode[k] != StepRule.Walk) continue;
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                int n = k + dy * walkAcross + dx;
                double rise = (double)bigHeights[n] - bigHeights[k];
                int b = k - (n - k), c = b - (n - k);
                if (walkMode[n] != StepRule.Walk || rise <= most || bigHeights[b] >= bigHeights[k] || bigHeights[c] >= bigHeights[b]) continue; // open below, to be seen going down
                most = rise;
                best = k;
                straightX = dx;
                straightY = dy;
            }
        }
        if (best < 0) return;
        batteryLines.Add($"  the steepest step in sight: {most * MetresPerHeight / WalkMetres:0.000}");
        StandOn(closeX / WalkCell + best % walkAcross + (top ? straightX : 0), closeY / WalkCell + best / walkAcross + (top ? straightY : 0));
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
    }

    // Of a battery: how steep the ground is, step by step, in the tiles kept.
    string SlopeSurvey()
    {
        var one = new List<double>();
        foreach (CellTile t in cellTiles.Values)
            for (int k = 0; k < t.heights.Length; k++)
            {
                if (k % WalkN + 1 >= WalkN || k / WalkN + 1 >= WalkN || t.types[k] <= CellJob.Shallow) continue;
                double east = ((double)t.heights[k + 1] - t.heights[k]) * MetresPerHeight / WalkMetres, north = ((double)t.heights[k + WalkN] - t.heights[k]) * MetresPerHeight / WalkMetres;
                one.Add(System.Math.Sqrt(east * east + north * north));
            }
        one.Sort();
        if (one.Count == 0) return "slopes: no dry ground";
        int slips = one.FindIndex(s => s >= SlipFrom);
        string At(double p) => one[(int)(p * (one.Count - 1))].ToString("0.000", Inv);
        return $"slopes of {one.Count} dry cells in {cellTiles.Count} tiles, at 50, 90, 99 and 100 %: {At(0.5)} {At(0.9)} {At(0.99)} {At(1.0)}; {(slips < 0 ? 0.0 : 100.0 * (one.Count - slips) / one.Count):0.0} % slip";
    }
}
