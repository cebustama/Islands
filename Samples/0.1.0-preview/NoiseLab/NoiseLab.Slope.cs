using System.Collections.Generic;
using UnityEngine;

// PL-14: slopes that count, and a staff that is worth carrying. Asked for by Claudio on 2026-12-24, after playing 0.14.34: the staff was not noticed.
// Measured that day and design: Documentation~/research/2026-12-24-feedback-0.14.34.md.
//
// - Most of this land is gentle: in 16 starts of 0.14.34 no step climbed more than 0.26, and few more than 0.18. Asking for more, a start «cuesta» now finds
//   hillsides of up to 0.36, where one slips on half of the ground. The
//   body feels a slope as twice as steep: larger than life, and only for the strength. The ground, the seconds of a step and the ways are the same.
// - From 0.18 one slips without a staff: down two cells, and it is said why. Slantwise the same ground climbs less: a zigzag gets up without one,
//   so that nobody is left at the bottom of a valley for want of a stick. Going down, never.
public partial class NoiseLab
{
    const double SlopeFeels = 2.0;               // times what it is, for the strength. With 3, any hillside wore one out in 80 m without a staff
    const double SlipFrom = 0.18;                // rise over run of a step from which one slips
    const int SlipCells = 2, SlipPlanMs = 30000; // how far down; what a planner counts for such a step
    const string SlipNote = "you slip: too steep without a staff";

    // Of a step between two neighbours of the window.
    bool SlipsAt(int from, int to)
    {
        if (StaffInHand || walkMode[to] != StepRule.Walk || walkMode[from] != StepRule.Walk) return false;
        double rise = ((double)bigHeights[to] - bigHeights[from]) * MetresPerHeight;
        if (rise < SlipFrom * WalkMetres) return false;
        int by = System.Math.Abs(to - from);
        return rise >= SlipFrom * WalkMetres * (by == 1 || by == walkAcross ? 1.0 : 1.4142135623730951);
    }

    // The steepest way up from a cell of the window is one of those.
    bool SteepAt(int k)
    {
        if (cellTypes[k] <= CellJob.Shallow) return false;
        SlopeAt(k, out double east, out double north);
        return east * east + north * north >= SlipFrom * SlipFrom;
    }

    // The step that is not taken: its time and its effort, and down the way one came.
    bool Slip(int from, int sx, int sy, double seconds, double effort)
    {
        int i = from % walkAcross, j = from / walkAcross, slid = 0;
        while (slid < SlipCells)
        {
            int ni = i - sx, nj = j - sy;
            if (ni < 0 || nj < 0 || ni >= walkAcross || nj >= walkAcross) break;
            int n = nj * walkAcross + ni;
            if (walkMode[n] != StepRule.Walk || bigHeights[n] > bigHeights[j * walkAcross + i] || FireAt(n) || AnimalAt(closeX / WalkCell + ni, closeY / WalkCell + nj) != null) break;
            i = ni;
            j = nj;
            slid++;
        }
        int to = j * walkAcross + i;
        SetView(ViewX + (long)(i - from % walkAcross) * WalkCell, ViewY + (long)(j - from / walkAcross) * WalkCell);
        faceX = sx;
        faceY = sy;
        SpendTime(to, seconds + 1.0, effort, false, SenseRule.Walk);
        walkSteps++;
        walkSeconds += seconds + 1.0;
        walkDriftX = walkDriftY = 0.0;
        walkCarried = 0;
        walkNote = "";
        TellNotice();
        if (TraceBegin("slips", to)) { TraceAdd("cells", slid); TraceAdd("strength", body.strength); TraceEnd(); }
        TumbleBegins(-sx, -sy, slid); // NoiseLab.Relief
        AdventureCheck(to);
        if (!AdventureOver) { walkNote = noticeSaid = SlipNote; noticeAt = Time.unscaledTime; }
        DropGoal("slipped");
        viewStale = bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; }
        return true;
    }

    // Of a battery: to the foot of the steepest step in sight, and then straight up, as with the arrows.
    int straightX, straightY;
    void ToSteep()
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
        StandOn(closeX / WalkCell + best % walkAcross, closeY / WalkCell + best / walkAcross);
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
