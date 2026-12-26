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
        if (me >= 0 && !Tumbling) Glyph(pixels, wide, (int)((me % walkAcross - shownI + 0.5) * block), (int)((me / walkAcross - shownJ + 0.5) * block), walkMode[me] == StepRule.Swim ? SwimmerGlyph : sitting ? SitGlyph : gait == SenseRule.Sneak ? SneakGlyph : WalkerGlyph, false, System.Math.Max(1, wide / 512), new Color32(255, 255, 255, 255));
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

    // The birds of a kill, over all: where they are or, out of the picture, at its edge and smaller.
    void DrawCondorsFar(Color32[] pixels, int wide, double clock, Place p, long x0, long y0, double block)
    {
        double cx = (EastOf(x0, p.x) + 0.5) * block, cy = (p.y - y0 + 0.5) * block, edge = 0.07 * wide, span = 0.085 * wide, round = 0.055 * wide;
        bool outside = cx < edge || cy < edge || cx > wide - edge || cy > wide - edge;
        if (outside)
        {
            if (!p.signalled && !p.found || MetresTo(p.x, p.y) > CondorsFrom) return;
            double wx = (EastOf(x0, WalkX) + 0.5) * block, wy = (WalkY - y0 + 0.5) * block, dx = cx - wx, dy = cy - wy;
            double run = System.Math.Min(dx > 0.0 ? (wide - edge - wx) / dx : dx < 0.0 ? (edge - wx) / dx : 1e9, dy > 0.0 ? (wide - edge - wy) / dy : dy < 0.0 ? (edge - wy) / dy : 1e9);
            cx = wx + System.Math.Min(1.0, run) * dx;
            cy = wy + System.Math.Min(1.0, run) * dy;
            span *= 0.7;
            round *= 0.6;
        }
        for (int b = 0; b < 3; b++)
        {
            double turn = 2.0 * math.PI_DBL * (clock / DriftJob.Round * (45 + 3 * b) + b / 3.0), radius = round * (1.0 + 0.25 * b), cos = HourRule.Cosine(turn), sin = HourRule.Sine(turn);
            Bird(pixels, wide, cx + radius * cos + 0.012 * wide, cy + radius * sin - 0.02 * wide, -sin, cos, 0.8 * span, true); // its shadow, below
            Bird(pixels, wide, cx + radius * cos, cy + radius * sin, -sin, cos, span, false, true);
        }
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

    // Over the map of 1.2 km, that stands still: they do not (Claudio, 2026-12-24: without moving they get lost).
    Texture2D birdPicture;
    void DrawMapCondors(Rect r, GameMap m)
    {
        if (gameZoom != 0 || Event.current.type != EventType.Repaint) return;
        if (birdPicture == null)
        {
            const int n = 96;
            var pixels = new Color32[n * n];
            Bird(pixels, n, n / 2, n / 2, 0.0, 1.0, 0.8 * n, false, true);
            for (int i = 0; i < pixels.Length; i++) if (pixels[i].r + pixels[i].g + pixels[i].b > 0) pixels[i].a = 255;
            birdPicture = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            birdPicture.SetPixels32(pixels);
            birdPicture.Apply();
        }
        foreach (Place p in System.Linq.Enumerable.Concat(places, condorsFar))
        {
            if (!CondorsOver(p) || !p.signalled && !p.found) continue;
            OnMap(m, MapScales[0], p.x, p.y, out double x, out double y);
            if (x < 0.0 || y < 0.0 || x > 1.0 || y > 1.0) continue;
            for (int b = 0; b < 3; b++)
            {
                float turn = 360f * (Time.unscaledTime / (9f + b) + b / 3f), rad = turn * Mathf.Deg2Rad, round = (0.024f + 0.005f * b) * r.width, size = 0.075f * r.width;
                var at = new Vector2(r.x + (float)x * r.width + round * Mathf.Cos(rad), r.yMax - (float)y * r.width - round * Mathf.Sin(rad));
                Matrix4x4 keep = GUI.matrix;
                GUIUtility.RotateAroundPivot(-turn, at); // it flies along its round
                GUI.DrawTexture(new Rect(at.x - 0.5f * size, at.y - 0.5f * size, size, size), birdPicture);
                GUI.matrix = keep;
            }
        }
    }
}
