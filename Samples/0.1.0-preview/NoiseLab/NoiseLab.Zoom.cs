using Unity.Collections;
using UnityEngine;

// HZa (PL-14): the same world from closer than the view. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c.
//
// - It is one more scale of the big pictures (MakeBigPicture), under 1: 313, 78 and 20 km across.
// - Rule: coming closer does not change the world. The heights are the view's, read at more points; what
//   the planet grid has already settled (share of rock left, sediment, sea level, rivers, lakes) is read from it.
// - The climate is read from it too. Computed inside the picture, as the far ones do, a piece of land with no
//   sea in it would be taken for the middle of a continent, and the wind would enter it loaded from any side.
//   What changes from point to point is the height: higher than the smooth land of the grid, colder.
// - No new detail yet: gullies and fine valleys are HZb. The finest noise is tens of km long, so the
//   nearest picture is smooth on purpose.
public partial class NoiseLab
{
    const float NearScale = 0.25f, NearestScale = 0.0625f, ClosestScale = 0.015625f; // of a view: 313, 78 and 19.5 km; four times closer each

    static string ScaleName(float scale) => scale >= 1f ? $"×{scale:0}" : KmPerView * scale < 10f ? (KmPerView * scale).ToString("0.0", Inv) + " km" : $"{KmPerView * scale:0} km";

    // The arrow keys move the map an eighth of what is on screen: the view, and any picture. Not while a text is being written, nor
    // before the last step has been drawn.
    bool MoveByKey(Event e, float span)
    {
        if (e.type != EventType.KeyDown || GUIUtility.keyboardControl != 0) return false;
        Vector2 way = e.keyCode switch
        {
            KeyCode.LeftArrow => Vector2.left, KeyCode.RightArrow => Vector2.right, KeyCode.UpArrow => Vector2.up, KeyCode.DownArrow => Vector2.down, _ => Vector2.zero
        };
        if (way == Vector2.zero) return false;
        e.Use();
        if (dirty || bigDirty) return false;
        if (span < 1f) // HZc: from closer than the view, a whole number of units
        {
            long by = (long)System.Math.Round(0.125 * span * UnitsPerView);
            SetView(ViewX + by * (long)way.x, ViewY + by * (long)way.y);
            return true;
        }
        Vector2 to = offset + 0.125f * span * way;
        if (planet)
        {
            to.x -= PlanetPeriod * Mathf.Floor((to.x + 0.5f * PlanetPeriod) / PlanetPeriod);
            to.y = Mathf.Clamp(to.y, -LatitudeSpan, LatitudeSpan - 1f);
        }
        offset = new Vector2(Mathf.Round(to.x * 1000f) / 1000f, Mathf.Round(to.y * 1000f) / 1000f);
        return true;
    }

    // From closer smaller rivers show, down to what one wet cell of the grid gives.
    float BigRiverFrom() => bigScale < 1f ? Mathf.Min(riverFrom, Mathf.Max(100f, riverFrom * bigScale)) : riverFrom * Mathf.Max(1f, 0.25f * bigScale);

    // Width of a river from its water, w = 5 √Q (the exponent of Leopold & Maddock 1953, not read; 5 by eye).
    static float RiverMetres(float flow) => 5f * Mathf.Sqrt(Mathf.Max(0f, flow));

    // bigTemp and bigMoist of a near picture.
    void NearClimate(float[] heights, int n, int rows)
    {
        EnsureRivers();
        float step = bigScale / n, x = bigOrigin.x + 0.5f * step, y = bigOrigin.y + 0.5f * step;
        float[] warm = ReadPlanet(riverTemp, n, rows, x, y, step, useBurst), rain = ReadPlanet(riverRain, n, rows, x, y, step, useBurst),
                smooth = ReadPlanet(riverHeight, n, rows, x, y, step, useBurst);
        float[] source = CutSource;
        int below = LowerBound(source, carveLevel), land = Mathf.Max(1, source.Length - below);
        using NativeArray<float> h = In(heights), s = In(smooth), t = In(warm), r = In(rain), sorted = In(source), outT = Out<float>(heights.Length), outM = Out<float>(heights.Length);
        Rows(new NearClimateJob
        {
            heights = h, smooth = s, warm = t, rain = r, sorted = sorted, temp = outT, moist = outM, w = n, below = below, land = land,
            lapseRate = lapseRate, aridity = aridity, aridityFrom = AridityFrom // the grid's rain goes without Aridity
        }, rows, useBurst);
        outT.CopyTo(bigTemp);
        outM.CopyTo(bigMoist);
    }

    // Biomes and Rivers of a near picture. The sea takes the map's blues, not its temperature anomaly as
    // in the far pictures: at this size nearly all of it is at its latitude's temperature, so it came out white.
    void NearLand(Color32[] pixels, int n, int rows, float[] heights)
    {
        var bands = Bands;
        for (int i = 0; i < pixels.Length; i++)
            if (heights[i] < threshold) pixels[i] = bands[Mathf.Min(BandOf(heights[i]), WaterBands - 1)];
        BigBiomes(pixels, heights, null, CellsShown); // the cells only read its climate
        if (CellsShown) // PL-14: what each cell is, in place of the biomes and of the water drawn over them
        {
            float[] water = PaintCells(pixels, n, rows, heights);
            if (cellGlyphs > 0) PaintGlyphs(pixels, n, rows); // step 1b: flat, without shading
            else if (shade) BigShade(pixels, n, rows, Banked(heights, water), relief);
            return;
        }
        PaintMeanders(pixels, n, rows, heights); // H3
        PaintSand(pixels); // H5b
        PaintMouths(pixels, n, rows, heights); // H5d
        float[] cover = CloseOn && GroundOn && BigRiversShown ? RiverCover(n, rows) : null; // HZc: the banks
        float[] mud = cover != null ? WidenMouths(cover, n, rows, BigRiverFrom()) : null; // before the shading: the wide mouths are water too
        if (shade) BigShade(pixels, n, rows, cover != null ? Banked(heights, cover) : heights, relief);
        if (BigRiversShown) BigRivers(pixels, n, rows, heights, cover, mud);
    }

    // Burst check, zoom: four near points averaged against the view's point they surround, and the
    // same points read from a window moved a quarter.
    string ZoomCheck()
    {
        if (!RiversAvailable) return "";
        EnsureRivers();
        int n = resolution, coast = 0, land = 0, moved1 = 0, shift = n / 4;
        float fine = 1f / (4 * n), x = offset.x + 0.375f, y = offset.y + 0.375f; // the middle quarter of the view
        float[] Near(float left)
        {
            float[] h = RiverHeights(left, y, n, n, fine);
            ErodeHeights(h, n, left + 0.5f * fine, y + 0.5f * fine, fine);
            return h;
        }
        float[] near = Near(x), there = Near(x + shift * fine);
        int m = n / 4;
        float[] view = RiverHeights(x, y, m, m, 1f / n);
        ErodeHeights(view, m, x + 0.5f / n, y + 0.5f / n, 1f / n);
        double sum = 0.0;
        float worst = 0f;
        for (int j = 0; j < m; j++)
            for (int i = 0; i < m; i++)
            {
                float mean = 0f;
                for (int k = 0; k < 16; k++) mean += near[(4 * j + k / 4) * n + 4 * i + k % 4];
                mean /= 16f;
                float v = view[j * m + i], d = Mathf.Abs(mean - v);
                if (v >= threshold != mean >= threshold) coast++;
                if (v >= threshold) land++;
                sum += d;
                worst = Mathf.Max(worst, d);
            }
        for (int i = 0; i < near.Length; i++)
            if (i % n >= shift && Mathf.Abs(near[i] - there[i - shift]) > 1e-4f) moved1++;
        return $"\nzoom: the {KmPerView * NearScale:0} km window averaged against the view: mean |Δ| {sum / (m * m):G3}, max {worst:G3}, {coast} of {m * m} points change between land and sea ({land} of land); moved a quarter: {moved1} change";
    }
}
