using Unity.Mathematics;
using UnityEngine;

// PL-14: from farther off, and up. Asked for by Claudio on 2026-12-24, after playing 0.14.34: that Zoom also has ×0,5, and that the condors are seen
// there. Design: Documentation~/research/2026-12-24-feedback-0.14.34.md.
//
// - 128 cells across (152 m) in the same picture. The window of the rules is the same 64 in the middle: animals, heat and ways do not change, and a tap
//   farther off walks to the edge of it and goes on.
// - What is drawn beyond comes from the tiles that are kept (at most one more on each side), with its season, its snow and its tide.
// - Ground in plain colours, with the light of its slopes three times as strong, and a dot of its colour on each plant: the mixed view, from afar.
// - The condors fly over all of it. Those called and out of the picture turn at its edge, on the side where they are.
public partial class NoiseLab
{
    const int FarAcross = 128;
    bool FarOn => walkNear == 0 && walkAcross == 64 && (GameOn || battery != null);
    string ZoomEs => walkNear == 0 ? "Zoom ×0,5" : $"Zoom ×{walkNear}";

    Color32[] farGround, farPlants, farPixels;   // of each cell; the picture without its signs
    float[] farHeights;
    byte[] farKinds;
    double3 farSky;                              // the light it was painted with
    bool farDue;
    float farMs;

    // ---- A tap out of the window of the rules (Claudio, 2026-12-26: the way was cut at its edge, and went to its corner)

    // The whole way is looked for once, over the tiles, with the search of the goals; then the window's own plan goes by it, leg by leg, and still minds
    // the fires, the slips and the current. No way without swimming: as before, to the edge and on.
    readonly System.Collections.Generic.List<long> farWay = new System.Collections.Generic.List<long>(); // x, y of each cell
    int farAt, farLegEnds;                       // of its cells: the one one is by; the last of the leg being walked
    long farToX, farToY;
    bool FarWayFits => farWay.Count > 0 && farToX == walkToX && farToY == walkToY;

    void FarWay()
    {
        farWay.Clear();
        long i = walkToX - closeX / WalkCell, j = walkToY - closeY / WalkCell;
        if (!FarOn || i >= 0 && j >= 0 && i < walkAcross && j < walkAcross) return;
        long keepX = ViewX, keepY = ViewY, gx = goalX, gy = goalY; // what the search of the goal leaves is put back
        var path = new System.Collections.Generic.List<long>(goalPath);
        var keep = (goalStraight, goalWay, goalWaySeconds, goalClimb, goalWade, goalScore);
        goalScore = double.NegativeInfinity;
        cellTileClock++;
        GoalWay(WalkX, WalkY, walkToX, walkToY, 1e9);
        if (goalScore > double.NegativeInfinity) farWay.AddRange(goalPath);
        goalPath.Clear();
        goalPath.AddRange(path);
        (goalStraight, goalWay, goalWaySeconds, goalClimb, goalWade, goalScore) = keep;
        goalX = gx;
        goalY = gy;
        SetView(keepX, keepY);
        TrimCellTiles();
        farAt = farLegEnds = 0;
        farToX = walkToX;
        farToY = walkToY;
        if (farWay.Count < 4) farWay.Clear();
    }

    // From WalkPlan: how far of it lies in the window now, from where one is.
    void FarLeg(ref long toX, ref long toY)
    {
        if (!FarWayFits) return;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell, near = long.MaxValue;
        int cells = farWay.Count / 2, from = farAt;
        for (int p = from; p < System.Math.Min(cells, from + 48); p++)
        {
            long dx = farWay[2 * p] - WalkX, dy = farWay[2 * p + 1] - WalkY, far = dx * dx + dy * dy;
            if (far < near) { near = far; farAt = p; }
        }
        bool In(int p) => farWay[2 * p] >= x0 && farWay[2 * p + 1] >= y0 && farWay[2 * p] < x0 + walkAcross && farWay[2 * p + 1] < y0 + walkAcross;
        farLegEnds = farAt;
        while (farLegEnds + 1 < cells && In(farLegEnds + 1)) farLegEnds++;
        if (farLegEnds == cells - 1) return; // the end is in sight: straight to what was asked
        toX = farWay[2 * farLegEnds];
        toY = farWay[2 * farLegEnds + 1];
    }

    // From MakeWalkPicture, before the arrays are those of the window: they pass through here. x0, y0: the corner of the window.
    void MakeFar(long x0, long y0)
    {
        if (!FarOn) { farGround = null; return; }
        var watch = System.Diagnostics.Stopwatch.StartNew();
        const int n = FarAcross;
        long fx = x0 - (n - walkAcross) / 2, fy = y0 - (n - walkAcross) / 2;
        cellTypes = CutTiles(cellTiles, fx, fy, n, t => t.types);
        cellThings = CutTiles(cellTiles, fx, fy, n, t => t.things);
        cellRoofs = CutTiles(cellTiles, fx, fy, n, t => t.roofs);
        cellDepths = CutTiles(cellTiles, fx, fy, n, t => t.depths);
        bigTemp = CutTiles(cellTiles, fx, fy, n, t => t.temp);
        bigMoist = CutTiles(cellTiles, fx, fy, n, t => t.moist);
        farHeights = CutTiles(cellTiles, fx, fy, n, t => t.heights);
        Color32[] colours = CutTiles(cellTiles, fx, fy, n, t => t.colours);
        MakeSeason();
        SeasonColours(colours, fx, fy, n);
        SeasonSnows(cellTypes, bigTemp, bigMoist, cellRoofs, colours, fx, fy, n);
        MakeTide(cellTypes, cellDepths, farHeights, colours, n, fx * WalkCell, fy * WalkCell, WalkCell);
        farGround = colours;
        farKinds = cellTypes;
        if (farPlants == null) farPlants = new Color32[n * n];
        for (int k = 0; k < farPlants.Length; k++)
        {
            int kind = cellThings != null ? cellThings[k] & CoverRule.KindBits : 0;
            if (kind == 0 || cellRoofs != null && cellRoofs[k] != GroundCell.Sky) { farPlants[k] = default; continue; }
            Color32 leaf = KindColours[kind];
            if (kind == CoverRule.Broadleaf) SeasonLeaf(k, fx, fy, n, ref leaf);
            leaf = Color32.Lerp(leaf, colours[k], 0.35f);
            leaf.a = 255;
            farPlants[k] = leaf;
        }
        farDue = true;
        farMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // From Nearer: in place of the window's picture.
    void Farther(Color32[] pixels, int wide)
    {
        const int n = FarAcross;
        shownAcross = n;
        shownI = shownJ = -(n - walkAcross) / 2;
        if (farPixels == null || farPixels.Length != pixels.Length) { farPixels = new Color32[pixels.Length]; farDue = true; }
        if (farDue || !farSky.Equals(driftSky)) PaintFar(wide);
        System.Array.Copy(farPixels, pixels, pixels.Length);
        int me = WalkerCell, block = wide / n;
        if (me >= 0) Glyph(pixels, wide, (int)((me % walkAcross - shownI + 0.5) * block), (int)((me / walkAcross - shownJ + 0.5) * block), WhoGlyph(walkMode[me]), false, System.Math.Max(1, wide / 512), new Color32(255, 255, 255, 255));
    }

    void PaintFar(int wide)
    {
        const int n = FarAcross;
        int block = wide / n, dot = block / 2;
        farDue = false;
        farSky = driftSky;
        bool lights = !driftSky.Equals(new double3(1.0)) && fireLit != null && fireLit.Length == walkAcross * walkAcross;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                int k = j * n + i, wi = i + shownI, wj = j + shownJ;
                double lit = lights && wi >= 0 && wj >= 0 && wi < walkAcross && wj < walkAcross ? fireLit[wj * walkAcross + wi] : 0.0, f = MixedGround;
                bool wet = farKinds[k] <= CellJob.Shallow;
                if (!wet)
                {
                    int w = i > 0 ? k - 1 : k, e = i < n - 1 ? k + 1 : k, s = j > 0 ? k - n : k, t = j < n - 1 ? k + n : k;
                    f *= HeightRule.Shade(SlopeFeels * ((double)farHeights[e] - farHeights[w]) * MetresPerHeight / ((e - w) * WalkMetres), SlopeFeels * ((double)farHeights[t] - farHeights[s]) * MetresPerHeight / ((t - s) / n * WalkMetres));
                }
                double3 by = HourRule.With(driftSky, lit);
                Color32 ground = Lit(farGround[k], f * by), plant = farPlants[k].a == 0 ? ground : Lit(farPlants[k], math.min(1.25, f / MixedGround) * by);
                for (int y = 0; y < block; y++)
                    for (int x = 0, p = (j * block + y) * wide + i * block; x < block; x++, p++) farPixels[p] = x >= dot / 2 && y >= dot / 2 && x < dot / 2 + dot && y < dot / 2 + dot ? plant : ground;
            }

        static Color32 Lit(Color32 c, double3 by) => new Color32((byte)math.min(255.0, c.r * by.x), (byte)math.min(255.0, c.g * by.y), (byte)math.min(255.0, c.b * by.z), 255);
    }

    // The birds of a kill, over all: where they are or, out of the picture, at its edge and smaller. All at the same pace, a third of the round from one
    // another: each at its own, they ended up in a heap (Claudio, 2026-12-26).
    const float CondorShade = 2.8f, CondorDim = 0.55f; // cells across the wings of a shadow; how much of its ink
    const float FarSpan = 0.062f, FarRound = 0.075f, FarEdge = 0.095f; // shares of the picture: the wings, the radius, and what is kept from the edge
    bool CondorsAt(Place p, double cx, double cy, double wx, double wy, double wide, out double x, out double y, out double size) // all in the same unit, from the same corner
    {
        double edge = FarEdge * wide;
        x = cx;
        y = cy;
        size = 1.0;
        if (cx >= edge && cy >= edge && cx <= wide - edge && cy <= wide - edge) return true;
        if (!p.signalled && !p.found || MetresTo(p.x, p.y) > CondorsFrom) return false;
        double dx = cx - wx, dy = cy - wy;
        double run = System.Math.Min(dx > 0.0 ? (wide - edge - wx) / dx : dx < 0.0 ? (edge - wx) / dx : 1e9, dy > 0.0 ? (wide - edge - wy) / dy : dy < 0.0 ? (edge - wy) / dy : 1e9);
        x = wx + System.Math.Min(1.0, run) * dx;
        y = wy + System.Math.Min(1.0, run) * dy;
        size = 0.7;
        return true;
    }

    // Of a battery, in the picture; in a game, DrawCondors.
    void DrawCondorsFar(Color32[] pixels, int wide, double clock, Place p, long x0, long y0, double block)
    {
        if (!CondorsAt(p, (EastOf(x0, p.x) + 0.5) * block, (p.y - y0 + 0.5) * block, (EastOf(x0, WalkX) + 0.5) * block, (WalkY - y0 + 0.5) * block, wide, out double cx, out double cy, out double size)) return;
        for (int b = 0; b < 3; b++)
        {
            double turn = 2.0 * math.PI_DBL * (clock / DriftJob.Round * 43 + b / 3.0), radius = size * FarRound * wide * (1.0 + 0.12 * b), cos = HourRule.Cosine(turn), sin = HourRule.Sine(turn), span = size * FarSpan * wide;
            Bird(pixels, wide, cx + radius * cos + 0.012 * wide, cy + radius * sin - 0.02 * wide, -sin, cos, 0.8 * span, true, false, CondorDim); // its shadow, below
            Bird(pixels, wide, cx + radius * cos, cy + radius * sin, -sin, cos, span, false, true);
        }
    }

    // From DrawSlides, in the group of the picture: they turn by one's own clock, as a fire is alive while one thinks. on: the middle of a cell.
    void DrawCondors(System.Func<double, double, Vector2> on, float unit, float wide)
    {
        if (!PlacesOn || heatShown) return;
        Vector2 me = on(WalkX, WalkY);
        foreach (Place p in System.Linq.Enumerable.Concat(places, condorsFar))
        {
            if (!CondorsOver(p)) continue;
            Vector2 at = on(p.x, p.y);
            if (!FarOn)
            {
                float reach = 10f * unit;
                if (at.x < -reach || at.y < -reach || at.x > wide + reach || at.y > wide + reach) continue;
                for (int b = 0; b < 3; b++) Condor(at, (5f + 1.5f * b) * unit, Time.unscaledTime / 40f + b / 3f, CondorShade * unit, true);
                continue;
            }
            if (!CondorsAt(p, at.x, at.y, me.x, me.y, wide, out double cx, out double cy, out double size)) continue;
            var middle = new Vector2((float)cx, (float)cy);
            float round = (float)size * FarRound * wide, span = (float)size * FarSpan * wide;
            for (int pass = 0; pass < 2; pass++) // the shadows under all of them
                for (int b = 0; b < 3; b++) Condor(pass == 0 ? middle + new Vector2(0.012f * wide, 0.02f * wide) : middle, round * (1f + 0.12f * b), Time.unscaledTime / 14f + b / 3f, pass == 0 ? 0.8f * span : span, pass == 0);
        }
    }

    // One of them on the screen, at that share of its round (against the clock) and looking where it goes. Turned by a picture for each of 32 ways, made
    // when first asked for: a turned matrix would take the edges of the group with it.
    const int CondorWays = 32;
    readonly Texture2D[] condorPictures = new Texture2D[2 * CondorWays];
    void Condor(Vector2 middle, float round, float turn, float span, bool shade)
    {
        const int n = 96;
        turn -= Mathf.Floor(turn);
        int way = (int)(turn * CondorWays + 0.5f) % CondorWays, which = way + (shade ? CondorWays : 0);
        if (condorPictures[which] == null)
        {
            var pixels = new Color32[n * n];
            double on = 2.0 * math.PI_DBL * way / CondorWays;
            Bird(pixels, n, n / 2, n / 2, -HourRule.Sine(on), HourRule.Cosine(on), 0.8 * n, shade, !shade);
            for (int i = 0; i < pixels.Length; i++) if (pixels[i].r + pixels[i].g + pixels[i].b > 0) pixels[i] = shade ? pixels[i].r > 60 ? new Color32(BoneColour.r, BoneColour.g, BoneColour.b, 140) : new Color32(SignDark.r, SignDark.g, SignDark.b, 255) : new Color32(pixels[i].r, pixels[i].g, pixels[i].b, 255);
            var made = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            made.SetPixels32(pixels);
            made.Apply();
            condorPictures[which] = made;
        }
        float rad = 2f * Mathf.PI * turn, side = span / 0.8f;
        GUI.DrawTexture(new Rect(middle.x + round * Mathf.Cos(rad) - 0.5f * side, middle.y - round * Mathf.Sin(rad) - 0.5f * side, side, side), condorPictures[which], ScaleMode.StretchToFill, true, 0f, new Color(1f, 1f, 1f, shade ? 0.72f * CondorDim : 1f), 0f, 0f);
    }

    // Some call from the sky, and one has not looked yet from where they are seen: the button of the zoom says so.
    bool CondorsCall
    {
        get
        {
            if (FarOn) return false;
            foreach (Place p in condorsFar) if (p.signalled && CondorsOver(p) && MetresTo(p.x, p.y) < CondorsFrom && !condorsLooked.Contains(p.tile)) return true;
            foreach (Place p in places) if (p.signalled && !p.found && CondorsOver(p) && !condorsLooked.Contains(p.tile)) return true;
            return false;
        }
    }

    readonly System.Collections.Generic.HashSet<long> condorsLooked = new System.Collections.Generic.HashSet<long>();

    void NextZoom()
    {
        walkNear = walkNear == 4 ? 0 : walkNear == 0 ? 1 : 2 * walkNear;
        if (CondorsCall) walkNear = 0; // straight to where they are seen
        if (walkNear == 0)
        {
            foreach (Place p in condorsFar) condorsLooked.Add(p.tile);
            foreach (Place p in places) if (p.machine == PumaKill) condorsLooked.Add(p.tile);
        }
        WriteHands();
    }

    // Over the map of 1.2 km, that stands still: they do not (Claudio, 2026-12-24: without moving they get lost). Cut at its edge.
    void DrawMapCondors(Rect r, GameMap m)
    {
        if (gameZoom != 0 || Event.current.type != EventType.Repaint) return;
        GUI.BeginGroup(r);
        foreach (Place p in System.Linq.Enumerable.Concat(places, condorsFar))
        {
            if (!CondorsOver(p) || !p.signalled && !p.found) continue;
            OnMap(m, MapScales[0], p.x, p.y, out double x, out double y);
            if (x < 0.0 || y < 0.0 || x > 1.0 || y > 1.0) continue;
            for (int b = 0; b < 3; b++) Condor(new Vector2((float)x * r.width, r.height - (float)y * r.width), (0.03f + 0.004f * b) * r.width, Time.unscaledTime / 10f + b / 3f, 0.04f * r.width, false);
        }
        GUI.EndGroup();
    }
}
