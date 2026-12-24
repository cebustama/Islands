using System.Collections.Generic;
using UnityEngine;

// PL-14: the condors are seen from afar. Asked for by Claudio on 2026-12-24, after playing 0.14.32: he never found them, and whoever walks there can
// look up. Research: Documentation~/research/2026-12-24-a-night-by-the-fire.md, 4.
//
// - A place was only known once its tile came into the window, some 40 m from who walks: the call from 130 m could hardly ever be given.
// - So the tiles around are asked, one at a time while one plays, only for a puma's kill. Its draw is asked first, and only one in six has to be made.
// - What is found is kept apart (condorsFar), with nothing laid on the ground: that is done as ever, when its tile comes into the window.
public partial class NoiseLab
{
    const int CondorTiles = 3;                    // to each side: 230 m at least
    const float CondorEach = 0.5f;                // s between two tiles that are made
    const string CondorsCircle = "condors circle, some ";

    readonly List<Place> condorsFar = new List<Place>();
    readonly HashSet<long> condorsAsked = new HashSet<long>();
    float condorDue, condorMs;                    // when the next; ms of the dearest

    void ForgetCondors()
    {
        condorsFar.Clear();
        condorsAsked.Clear();
        condorsLooked.Clear(); // NoiseLab.Far
        condorMs = 0f;
    }

    // Update.
    void CondorsStep()
    {
        if (battery != null || !PlacesOn || !WalkOn || AdventureOver || adventureAsked != 0 || storyLooking || bigDirty || dirty || gameMapOpen || bagOpen || bigPicture == null || recordWant || !WalkWindowReady) return;
        if (Time.unscaledTime < condorDue || SunHere.z <= 0.05) return;
        condorDue = Time.unscaledTime + CondorEach;
        if (CondorLook()) viewStale = bigDirty = true;
    }

    // The nearest tile not asked yet that may have one. False: there is none left around here.
    bool CondorLook()
    {
        long mx = FloorDiv(WalkX, WalkN), my = FloorDiv(WalkY, WalkN);
        for (int ring = 0; ring <= CondorTiles; ring++)
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i++)
                {
                    long ty = my + j;
                    if (System.Math.Max(System.Math.Abs(i), System.Math.Abs(j)) != ring || ty <= 0 || ty >= WalkTilesHigh - 1) continue;
                    long id = CellTileId(mx + i, ty);
                    if (!condorsAsked.Add(id) || placesDone.Contains(id) || PlaceDraw(id, PumaKill * 4000) % (uint)Machines[PumaKill].oneIn != 0u) continue; // as MakePlaces draws it
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    long keepX = ViewX, keepY = ViewY;
                    foreach (Place p in PlacesOfTile(mx + i, ty)) if (p.machine == PumaKill) condorsFar.Add(p); // NoiseLab.Story
                    SetView(keepX, keepY);
                    TrimCellTiles();
                    condorMs = Mathf.Max(condorMs, (float)watch.Elapsed.TotalMilliseconds);
                    return true;
                }
        return false;
    }

    // From PlacesHere: its tile has come into the window. What was told stays told.
    void CondorsNear(Place p)
    {
        if (p.machine != PumaKill) return;
        foreach (Place far in condorsFar) if (far.tile == p.tile) p.signalled |= far.signalled;
        condorsFar.RemoveAll(far => far.tile == p.tile);
    }

    string CondorsNote(Place p) => $"{CondorsCircle}{System.Math.Max(50.0, 50.0 * System.Math.Round(MetresTo(p.x, p.y) / 50.0)):0} m: {ToThe(EastOf(WalkX, p.x), p.y - WalkY)}";

    // From PlacesSeen: of those farther than the window.
    void CondorsSeen()
    {
        foreach (Place p in condorsFar)
        {
            if (p.signalled || walkNote != "" || !CondorsOver(p) || MetresTo(p.x, p.y) >= CondorsFrom) continue;
            p.signalled = true;
            walkNote = noticeSaid = CondorsNote(p);
            noticeAt = Time.unscaledTime;
            if (TraceBegin("signal", WalkerCell)) { TraceAdd("is", Machines[p.machine].name); TraceAdd("metres", MetresTo(p.x, p.y)); TraceEnd(); }
            if (battery == null) DropGoal("noticed");
        }
    }
}
