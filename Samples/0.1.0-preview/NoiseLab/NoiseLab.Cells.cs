using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

using Islands.PCG.Layout.Maps;
using static Islands.Noise;

// PL-14, step 1 of the detail one walks on: what each cell is. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c;
// research and prototype: Documentation~/research/2026-12-17-detail-at-walking-scale.md. The job is in NoiseLab.CellsJob.
//
// - Colour Ground of the pictures closer than 20 km: each pixel is one of twelve types of ground. Nothing else reads them yet,
//   and the other colours do not change.
// - Fields no pixel had: its slope over the smooth ground (cells of 38 m, so the same from any picture); how far the water is, up
//   to 305 m (a distance transform of the water of the picture and of a margin that wide, so the same in any window); and its
//   height over the water it drains to, which the tiles of the gullies keep (FineTile.drain).
// - The biome is looked up per cell in the package's table, with the temperature and the moisture of the 39 km grid moved by a
//   noise fixed to the world and by how low the land lies over its water. Then the first rule that holds wins: water, sand, rock
//   and gravel by slope, mud by the water, marsh on low flat wet land, and the cover of the biome with its clearings.
// - Heights in metres: one unit is 8,800 m, so that the tallest land of the planet (1.01) is an Everest. A convention of ours.
public partial class NoiseLab
{
    const int CellReach = 128;               // units, 76 m: farther from the water than this, a cell only knows that it is far. No rule reads beyond 40 m; with 512 a picture took twice as long
    const double MetresPerHeight = 8800.0;
    const int CellFineUnits = (int)(UnitsPerView / FinePerView); // 1024: units in a cell of the gullies

    static readonly string[] CellNames = { "deep water", "shallow water", "sand", "gravel", "mud", "marsh", "bare soil", "grass", "scrub", "forest", "rock", "snow" };
    static readonly Color32[] CellColours =
    {
        Hex("26548C"), Hex("5696C4"), Hex("E2D096"), Hex("A0988C"), Hex("7A6248"), Hex("46604E"),
        Hex("C8B084"), Hex("B0C46E"), Hex("969660"), Hex("3A683E"), Hex("787470"), Hex("F0F4F8")
    };
    // Sand, stone, mud, snow and water have a colour of their own; what grows takes most of its biome's (a tundra's grass is not a meadow's).
    static readonly float[] CellShare = { 1f, 1f, 1f, 1f, 1f, 0.6f, 0.5f, 0.45f, 0.45f, 0f, 1f, 1f };
    // What covers each biome, by BiomeType: snow; grass on the tundra and the grasslands; bare deserts; scrub; forests; and the beach.
    static readonly byte[] CellCover =
    {
        CellJob.Bare, CellJob.Snow, CellJob.Grass, CellJob.Forest, CellJob.Bare, CellJob.Scrub, CellJob.Forest,
        CellJob.Forest, CellJob.Bare, CellJob.Grass, CellJob.Forest, CellJob.Forest, CellJob.Sand
    };

    bool CellsShown => bigColour == BigColour.Ground && CloseOn;

    byte[] cellTypes;      // of the picture shown
    float[] cellDepths;    // metres of water over each cell; a bar of a river: under 0, its height over the water
    readonly int[] cellCount = new int[CellJob.Types];
    float cellMs, cellAroundMs, cellFarMs, cellJobMs;
    int cellState;

    // The colours of a close picture, by what each cell is. After BigBiomes: its climate is read. Returns the water drawn, for the shading.
    float[] PaintCells(Color32[] pixels, int n, int rows, float[] heights)
    {
        var soil = BigSoil(); // the moisture the biomes read
        var moist = new float[pixels.Length];
        for (int i = 0; i < moist.Length; i++)
        {
            float m = bigInland != null && bigInland[i] > 0 ? BedMoisture(bigInland[i], bigTemp[i]) : bigMoist[i];
            moist[i] = soil == null ? m : Watered(m, bigTemp[i], soil[i]);
        }
        cellTypes = CellTypes(closeX, closeY, closePixel, n, rows, useBurst, heights, bigTemp, moist, bigSand, out Color32[] colours, out float[] water);
        System.Array.Copy(colours, pixels, pixels.Length);
        System.Array.Clear(cellCount, 0, cellCount.Length);
        foreach (byte t in cellTypes) cellCount[t]++;
        return water;
    }

    // ---------------------------------------------------------------------------------
    // Step 1b: the cells as symbols, as Dwarf Fortress or Brogue draw theirs: a light sign on a dark square, so that a new type
    // of ground or of thing needs a sign and not a drawing. A square is 8 pixels, and it is what the pixel in its middle is.
    // ---------------------------------------------------------------------------------

    const int GlyphSize = 8;
    int cellGlyphs;        // 0 = colours; 1 = signs in squares of 8 pixels; 2 = of 16, each dot of the sign four pixels

    // One row per byte, from the top; the highest bit is the left pixel. By type of cell.
    static readonly ulong[] CellGlyphs =
    {
        0x00324C00324C0000UL, // deep water: two waves
        0x000000324C000000UL, // shallow water: one
        0x0000000000181800UL, // sand: a dot
        0x0000182424180000UL, // gravel: a pebble
        0x00007E007E000000UL, // mud: two bars
        0x2424240000007E00UL, // marsh: reeds over water
        0x0000000000180810UL, // bare soil: a comma
        0x0024242400000000UL, // grass: two blades
        0x00082A1C08080000UL, // scrub: a twig
        0x00183C7E18180000UL, // forest: a tree
        0x0000182442810000UL, // rock: a peak
        0x0054387C38540000UL  // snow: a flake
    };
    static readonly string[] CellSigns = { "waves", "wave", "dot", "ring", "bars", "reeds", "comma", "blades", "twig", "tree", "peak", "flake" };

    void PaintGlyphs(Color32[] pixels, int n, int rows)
    {
        int dot = cellGlyphs, square = GlyphSize * dot;
        for (int ty = 0; ty < rows / square; ty++)
            for (int tx = 0; tx < n / square; tx++)
            {
                int middle = (ty * square + square / 2) * n + tx * square + square / 2;
                Color32 c = pixels[middle], dark = Color32.Lerp(Color.black, c, 0.55f), light = Color32.Lerp(c, Color.white, 0.45f);
                ulong sign = CellGlyphs[cellTypes[middle]];
                if (cellTypes[middle] > 1) // step 3: a stream is thinner than a square and its middle misses it, so it showed as water in
                {                          // pieces. A square of land that water crosses keeps its ground and carries the wave, in the water's colour
                    int wet = 0, found = -1;
                    for (int r = 0; r < square; r++)
                        for (int b = 0, at = (ty * square + r) * n + tx * square; b < square; b++)
                            if (cellTypes[at + b] <= 1) { wet++; if (found < 0) found = at + b; }
                    if (wet * 4 >= square) { sign = CellGlyphs[1]; light = Color32.Lerp(pixels[found], Color.white, 0.45f); }
                }
                for (int r = 0; r < square; r++)
                {
                    int line = (int)(sign >> (8 * (GlyphSize - 1 - r / dot))) & 0xFF, at = (ty * square + square - 1 - r) * n + tx * square; // the texture's rows go up
                    for (int b = 0; b < square; b++) pixels[at + b] = (line >> (GlyphSize - 1 - b / dot) & 1) != 0 ? light : dark;
                }
            }
    }

    static readonly string[] GlyphNames = { "Signs: off", "Signs: small", "Signs: large" };

    void GlyphsButton()
    {
        if (!CellsShown) return;
        if (GUILayout.Button(new GUIContent(GlyphNames[cellGlyphs], "Draws the cells as signs, a light sign on a dark square of the colour of the ground: waves (water), dot (sand), ring (gravel), bars (mud), reeds (marsh), comma (bare soil), blades (grass), twig (scrub), tree (forest), peak (rock), flake (snow). Small: 64 squares across, of 8 pixels; large: 32 across, of 16. Each square is what the pixel in its middle is; a square of land that a stream crosses keeps its ground and carries a blue wave. No shading."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) cellGlyphs = (cellGlyphs + 1) % GlyphNames.Length;
    }

    // ---------------------------------------------------------------------------------
    // Where the view is, to write it: its lower left corner in view widths, as x and y of a code. Beside the pictures closer than the view.
    // ---------------------------------------------------------------------------------

    float placeX, placeY;
    bool placeHeld;

    void PlaceSliders()
    {
        float x = (float)(ViewX / (double)UnitsPerView), y = (float)(ViewY / (double)UnitsPerView - LatitudeSpan);
        if (!placeHeld) { placeX = x; placeY = y; }
        bool before = GUI.changed;
        GUI.changed = false;
        placeX = Slider("View x", placeX, -0.5f * PlanetPeriod, 0.5f * PlanetPeriod, "0.00000",
            "Where the view is, east to west, in view widths (1,251 km each): the x of a code. Write a number in the box to go there; 0.00001 is 12 m. Applied when you let go.");
        placeY = Slider("View y", placeY, -LatitudeSpan, LatitudeSpan - 1f, "0.00000",
            "Where the view is, south to north, in view widths: the y of a code; 0 is the equator, −8 the south pole. Write a number in the box to go there. Applied when you let go.");
        if (GUI.changed) placeHeld = true;
        GUI.changed = before;
        if (!placeHeld || GUIUtility.hotControl != 0) return;
        placeHeld = false;
        if (placeX == x && placeY == y) return;
        SetView(placeX == x ? ViewX : (long)System.Math.Round((double)placeX * UnitsPerView), placeY == y ? ViewY : (long)System.Math.Round(((double)placeY + LatitudeSpan) * UnitsPerView));
        GUI.changed = true;
    }

    // What each pixel of a close picture is, whose corner is (x, y) in units. heights, temp, moist and sand are the picture's.
    // water: 1 where a river, an arm or a stream is drawn.
    byte[] CellTypes(long x, long y, int pixel, int n, int rows, bool burst, float[] heights, float[] temp, float[] moist, float[] sand, out Color32[] colours, out float[] water)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        // The ground and the water of the picture and of a margin as wide as the reach, so that a window moved sees the same water.
        int margin = CellReach / pixel, wide = n + 2 * margin, high = rows + 2 * margin, cells = n * rows;
        long wx = x - (long)margin * pixel, wy = y - (long)margin * pixel;
        float keepRead = groundReadMs;
        int keepState = groundState;
        float[] smooth = CloseRead(wx, wy, pixel, wide, high, burst, out _, out _, out _, out _, true); // the relief of Ground never crosses the sea's level
        groundReadMs = keepRead;
        groundState = keepState;
        float[] cover = WideCover(wx, wy, pixel, wide, high, smooth, out byte[] lakes);
        cellAroundMs = (float)watch.Elapsed.TotalMilliseconds;
        // Step 2: the rivers of the planet from the inside. Their water is not in the cover.
        byte[] bed = RiverBed(wx, wy, pixel, wide, high, burst, smooth, out float[] bedDepth, out float[] bedLevee);
        cellBedMs = (float)watch.Elapsed.TotalMilliseconds - cellAroundMs;

        // Distances, in pixels: to any water, to the sea, and from the water to its shore.
        var kind = new byte[cells];
        var kindAround = new byte[wide * high];
        water = new float[cells];
        bool anySea = false, anyWater = false;
        for (int j = 0, i = 0; j < high; j++)
            for (int c = 0; c < wide; c++, i++)
            {
                bool isSea = smooth[i] < threshold, lake = lakes[i] == OpenLake || lakes[i] == ClosedLake;
                bool flows = bed != null && (bed[i] == RiverBedJob.Water || bed[i] == RiverBedJob.Pond);
                byte k = isSea ? CellJob.Sea : lake ? CellJob.Lake : flows || cover[i] >= 0.5f ? CellJob.River : CellJob.Land;
                kindAround[i] = k;
                anySea |= isSea;
                anyWater |= k != CellJob.Land;
                int px = c - margin, py = j - margin;
                if (px < 0 || py < 0 || px >= n || py >= rows) continue;
                kind[py * n + px] = k;
                water[py * n + px] = k == CellJob.River ? 1f : 0f;
            }
        // The three at once: each is two passes of lines side by side, and the middle of the second one is all that is kept.
        float[] far = null;
        if (!anyWater || !anySea)
        {
            far = new float[cells];
            for (int i = 0; i < far.Length; i++) far[i] = margin;
        }
        using NativeArray<byte> nAround = In(kindAround);
        using NativeArray<float> nNear = anyWater ? Out<float>(cells) : In(far), nShore = anySea ? Out<float>(cells) : In(far),
                                 nInside = anyWater ? Out<float>(cells) : new NativeArray<float>(cells, Allocator.TempJob);
        using NativeArray<float> gridNear = Out<float>(anyWater ? wide * high : 1), gridShore = Out<float>(anySea ? wide * high : 1), gridInside = Out<float>(anyWater ? wide * high : 1);
        {
            DistanceJob Job(byte to, NativeArray<float> grid, NativeArray<float> result, bool along) =>
                new DistanceJob { kind = nAround, grid = grid, result = result, w = wide, h = high, n = n, rows = rows, margin = margin, to = to, along = along };
            for (int pass = 0; pass < 2; pass++)
            {
                bool along = pass == 1;
                int lines = along ? high : wide;
                var a = Job(DistanceJob.ToWater, gridNear, nNear, along);
                var s = Job(DistanceJob.ToSea, gridShore, nShore, along);
                var l = Job(DistanceJob.ToLand, gridInside, nInside, along);
                if (burst)
                {
                    Unity.Jobs.JobHandle ha = anyWater ? a.ScheduleParallel(lines, 8, default) : default, hs = anySea ? s.ScheduleParallel(lines, 8, default) : default, hl = anyWater ? l.ScheduleParallel(lines, 8, default) : default;
                    Unity.Jobs.JobHandle.CombineDependencies(ha, hs, hl).Complete();
                }
                else
                    for (int r = 0; r < lines; r++)
                    {
                        if (anyWater) { a.Execute(r); l.Execute(r); }
                        if (anySea) s.Execute(r);
                    }
            }
        }
        cellFarMs = (float)watch.Elapsed.TotalMilliseconds - cellAroundMs - cellBedMs;

        // The level of the water each cell of the gullies drains to, around the picture.
        float[] drain = null;
        int drainW = 1, drainX = 0, drainY = 0;
        if (FineOn)
        {
            const int f = CellFineUnits;
            int x0 = (int)FloorDiv(x - f / 2, f), y0 = (int)FloorDiv(y - f / 2, f);
            int x1 = (int)FloorDiv(x + (long)n * pixel - f / 2, f) + 1, y1 = (int)FloorDiv(y + (long)rows * pixel - f / 2, f) + 1;
            drainW = x1 - x0 + 1;
            drain = CutDrain(x0, y0, drainW, y1 - y0 + 1);
            drainX = (int)(x - ((long)x0 * f + f / 2));
            drainY = (int)(y - ((long)y0 * f + f / 2));
        }

        var table = new byte[BiomeTable.WhittakerTable.Length];
        for (int k = 0; k < table.Length; k++) table[k] = (byte)BiomeTable.WhittakerTable[k];
        var density = new float[BiomeTable.Definitions.Length];
        for (int k = 0; k < density.Length; k++) density[k] = BiomeTable.Definitions[k].vegetationDensity;

        var jobWatch = System.Diagnostics.Stopwatch.StartNew();
        using NativeArray<float> nSmooth = In(smooth), nHeight = In(heights), nTemp = In(temp), nMoist = In(moist),
                                 nSand = In(sand ?? new float[1]), nDrain = In(drain ?? new float[1]), nDensity = In(density), nShare = In(CellShare);
        using NativeArray<byte> nKind = In(kind), nTable = In(table), nCover = In(CellCover), nTypes = Out<byte>(cells), nBed = In(bed ?? new byte[1]);
        using NativeArray<float> nBedDepth = In(bedDepth ?? new float[1]), nBedLevee = In(bedLevee ?? new float[1]), nDepths = Out<float>(cells);
        using NativeArray<Color32> nBiome = In(BiomeColours), nType = In(CellColours), nPixels = Out<Color32>(cells);
        using var probe = new NativeArray<int>(1, Allocator.TempJob);
        Rows(new CellJob
        {
            smooth = nSmooth, height = nHeight, temp = nTemp, moist = nMoist, near = nNear, shore = nShore, inside = nInside, sand = nSand, drain = nDrain, kind = nKind,
            table = nTable, cover = nCover, density = nDensity, biomeColour = nBiome, typeColour = nType, typeShare = nShare, types = nTypes, pixels = nPixels, probe = probe,
            bed = nBed, bedDepth = nBedDepth, bedLevee = nBedLevee, depths = nDepths,
            n = n, wide = wide, margin = margin, pixel = pixel, drainW = drainW, drainX = drainX, drainY = drainY, originX = x, originY = y,
            metres = KmPerView * 1000.0 / UnitsPerView, tall = MetresPerHeight, sea = threshold, seed = (uint)seed + 12u * 7919u
        }, rows, burst);
        cellState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
        cellJobMs = (float)jobWatch.Elapsed.TotalMilliseconds;
        colours = nPixels.ToArray();
        cellDepths = nDepths.ToArray();
        cellMs = (float)watch.Elapsed.TotalMilliseconds;
        return nTypes.ToArray();
    }

    // The rivers, arms and streams drawn over a rectangle of pixels that is not the picture's, and its lakes. What draws them reads
    // the place of the picture, so it is moved there and back.
    float[] WideCover(long x, long y, int pixel, int n, int rows, float[] heights, out byte[] lakes)
    {
        long keepX = closeX, keepY = closeY;
        int keepPixel = closePixel;
        Vector2 keepOrigin = bigOrigin;
        float keepScale = bigScale;
        try
        {
            closeX = x;
            closeY = y;
            closePixel = pixel;
            coverLeavesBeds = true; // step 2: the rivers of the planet are made from the inside (NoiseLab.RiverBed)
            EnsureReaches();
            bigScale = (float)((double)pixel * n / UnitsPerView);
            bigOrigin = new Vector2((float)(x / (double)UnitsPerView), (float)(y / (double)UnitsPerView - LatitudeSpan));
            float[] cover = RiverCover(n, rows);
            WidenMouths(cover, n, rows, BigRiverFrom()); // the wide mouths are water too
            lakes = new byte[n * rows];
            ReadLakes(lakes, null, heights, heights, n, bigOrigin.x, bigOrigin.y, 0.5f, bigScale / n);
            return cover;
        }
        finally
        {
            closeX = keepX;
            closeY = keepY;
            closePixel = keepPixel;
            coverLeavesBeds = false;
            bigOrigin = keepOrigin;
            bigScale = keepScale;
        }
    }

    // ---------------------------------------------------------------------------------
    // Summary and check
    // ---------------------------------------------------------------------------------

    string CellSummary()
    {
        if (cellTypes == null) return "cells: shown with Colour: Ground in the pictures closer than 20 km";
        var parts = new System.Collections.Generic.List<string>();
        for (int t = 0; t < CellJob.Types; t++)
            if (cellCount[t] * 200 >= cellTypes.Length) parts.Add($"{CellNames[t]}{(cellGlyphs > 0 ? $" ({CellSigns[t]})" : "")} {100f * cellCount[t] / cellTypes.Length:0}%");
        int bars = 0;
        float deepest = 0f;
        foreach (float d in cellDepths)
        {
            if (d < 0f) bars++;
            deepest = Mathf.Max(deepest, d);
        }
        return $"cells: {string.Join(", ", parts)}; bars of the rivers {100f * bars / cellTypes.Length:0.0}%, deepest water {deepest:0.0} m; " +
               $"{cellMs:0} ms: ground and water with a margin of {KmPerView * 1000f * CellReach / UnitsPerView:0} m {cellAroundMs:0} ms, the inside of the rivers {cellBedMs:0} ms ({bedPiecesMade} pieces of curve: {bedNew} stretches new {bedNewMs:0.0}, lines {bedLinesMs:0.0}, squares {bedSquaresMs:0.0}; {streamPieces} stretches of stream in {streamPoints} points {streamMs:0.0}), distances {cellFarMs:0} ms, " +
               $"types {cellJobMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(cellState)})" + (FineOn ? "" : "; Gullies is 0: no height over the water");
    }

    // Burst check, cells: the 4.9 km picture in plain C# and with Burst, and moved a quarter. The climate is not the place's: the
    // temperature grows to the east and the moisture to the north, over a width of the picture, so that every biome is there.
    string CellCheck()
    {
        if (!RiversAvailable) return "";
        PrepareNear();
        const int n = BigN;
        long span = (long)System.Math.Round((double)CloseScale * UnitsPerView), pixel = span / n;
        long x = FloorDiv(ViewX + UnitsPerView / 2 - span / 2, pixel) * pixel, y = FloorDiv(ViewY + UnitsPerView / 2 - span / 2, pixel) * pixel;
        y = System.Math.Min(System.Math.Max(y, 0L), (long)(2f * LatitudeSpan) * UnitsPerView - span);
        int shift = n / 4;
        byte[] At(long left, bool burst, out Color32[] colours)
        {
            float[] heights = CloseRead(left, y, (int)pixel, n, n, true, out _, out _, out float[] sand, out _);
            float[] temp = new float[n * n], moist = new float[n * n];
            long column = FloorDiv(left, pixel), row = FloorDiv(y, pixel);
            for (int i = 0; i < temp.Length; i++)
            {
                temp[i] = (((column + i % n) % n + n) % n + 0.5f) / n;
                moist[i] = (((row + i / n) % n + n) % n + 0.5f) / n;
            }
            return CellTypes(left, y, (int)pixel, n, n, burst, heights, temp, moist, sand, out colours, out _);
        }
        float keepMs = groundReadMs;
        byte[] a = At(x, false, out Color32[] ca);
        float plainMs = cellJobMs;
        byte[] b = At(x, true, out Color32[] cb);
        float burstMs = cellJobMs, allMs = cellMs, aroundMs = cellAroundMs, farMs = cellFarMs, bedMs = cellBedMs;
        int pieces = bedPiecesMade;
        int state = cellState, differ = 0, moved1 = 0, kinds = 0;
        byte[] c = At(x + shift * pixel, true, out _);
        var seen = new bool[CellJob.Types];
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i] || !ca[i].Equals(cb[i])) differ++;
            if (i % n >= shift && b[i] != c[i - shift]) moved1++;
            if (!seen[b[i]]) { seen[b[i]] = true; kinds++; }
        }
        groundReadMs = keepMs;
        cellState = state;
        return $"\ncells: the {KmPerView * CloseScale:0.0} km picture in {allMs:0} ms (ground and water around {aroundMs:0}, the inside of the rivers {bedMs:0} with {pieces} pieces of curve, distances {farMs:0}); types in plain C# {plainMs:0} ms, Burst {burstMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(state)}), " +
               $"{differ} of {a.Length} cells differ; moved a quarter: {moved1} change; {kinds} of {CellJob.Types} types there";
    }
}
