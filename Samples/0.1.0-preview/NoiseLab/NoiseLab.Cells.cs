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
    float[] cellFlowX, cellFlowY; // step 5d: the current of each cell, m/s east and north; null = not asked, or no river near
    const int CellFineUnits = (int)(UnitsPerView / FinePerView); // 1024: units in a cell of the gullies

    static readonly string[] CellNames = { "deep water", "shallow water", "sand", "gravel", "mud", "marsh", "bare soil", "grass", "scrub", "forest", "rock", "snow", "bog" };
    static readonly Color32[] CellColours =
    {
        Hex("26548C"), Hex("5696C4"), Hex("E2D096"), Hex("A0988C"), Hex("7A6248"), Hex("46604E"),
        Hex("C8B084"), Hex("B0C46E"), Hex("969660"), Hex("3A683E"), Hex("787470"), Hex("F0F4F8"), Hex("8A7A4C")
    };
    // Sand, stone, mud, snow and water have a colour of their own; what grows takes most of its biome's (a tundra's grass is not a meadow's).
    static readonly float[] CellShare = { 1f, 1f, 1f, 1f, 1f, 0.6f, 0.5f, 0.45f, 0.45f, 0f, 1f, 1f, 0.8f };
    // What covers each biome, by BiomeType: snow; grass on the tundra and the grasslands; bare deserts; scrub; forests; and the beach.
    static readonly byte[] CellCover =
    {
        CellJob.Bare, CellJob.Snow, CellJob.Grass, CellJob.Forest, CellJob.Bare, CellJob.Scrub, CellJob.Forest,
        CellJob.Forest, CellJob.Bare, CellJob.Grass, CellJob.Forest, CellJob.Forest, CellJob.Sand
    };

    bool CellsShown => bigColour == BigColour.Ground && CloseOn;

    // Aspect (2026-12-20, research/2026-12-20-aspect-fog-waterlogging.md): which way a slope faces. The noon sun of the equinox
    // on the slope against the same sun on flat ground makes it drier and warmer (facing the equator) or wetter and cooler (facing
    // the pole); nothing at the equator, more with the latitude. 0 = off, the bits of before; 0.5 = what the sun gives; over it,
    // more than the sun gives, up to five times at 1: our land is gentle (4° in a mountain) and the true effect hardly shows.
    [SerializeField, Range(0f, 1f)] float aspect = 0f;
    const double AspectSun = 0.85;           // of the tangent: the noon sun of the equinox overshoots the sum of the year by 15–20 % (computed, the note)
    const double AspectTopLatitude = 60.0;   // degrees: beyond it the tangent runs away

    double AspectBy => aspect <= 0.5f ? 2.0 * aspect : 1.0 + 8.0 * (aspect - 0.5);

    // Per row of a picture whose lower edge is y, in units: AspectSun × tan(latitude), north positive.
    static double[] SunTangents(long y, int pixel, int rows)
    {
        var tan = new double[rows];
        for (int r = 0; r < rows; r++)
        {
            double latitude = ((y + pixel * (r + 0.5)) / UnitsPerView - LatitudeSpan) * (90.0 / LatitudeSpan);
            tan[r] = AspectSun * System.Math.Tan(System.Math.Min(AspectTopLatitude, System.Math.Max(-AspectTopLatitude, latitude)) * System.Math.PI / 180.0);
        }
        return tan;
    }

    // Waterlogging (2026-12-20, the same note): ground that does not drain, away from the rivers too. A thirteenth type, the bog
    // that lives on rain (cool, wet, flat, badly drained); and the wet meadow of a dry cool valley floor, which is marsh.
    // 0 = off, the bits of before; 0.5 = the rule as it is; 1 = twice as ready.
    [SerializeField, Range(0f, 1f)] float soak = 0f;

    void SoakSlider()
    {
        if (!CellsShown) return;
        soak = R2(Slider("Waterlogging", soak, 0f, 1f, "0.00",
            "Ground that does not drain. In a cool and wet climate, on flat land that drains badly: bog, far from any river too, as the moors of the far south of Chile. In a dry and cool climate, a strip of marsh along the floor of a valley, beside its stream, as a bofedal. 0 = off. 0.5 = as found. 1 = more bog, and the strips at their widest from 0.5. Only in Colour: Ground, closer than 20 km."));
    }

    // Fog (2026-12-20, the same note): the camanchaca. The planet says how much fog a place could have and which way its sea
    // lies: land beside a sea colder than its latitude's, in the latitudes of the dry belt. The cell says whether it is in the
    // band of the cloud deck (by its altitude and its latitude) and whether it faces that sea (by its slope). Fog is moisture
    // for the ground, not for the cactus. 0 = off, the bits of before; 0.5 = the rule as it is; 1 = twice the fog.
    [SerializeField, Range(0f, 1f)] float fog = 0f;
    const float FogColdFull = 3f;            // °C under its latitude's at which a sea gives all its fog (ours)
    const float FogFromLatitude = 4f, FogFullLatitude = 12f, FogLastLatitude = 33f, FogEndLatitude = 40f; // lomas from 5°S (Peru) to 33°S (Santa Inés)

    float[] fogX, fogY;    // per cell of the planet grid: the way to its cold sea, as long as the fog it could have (0 to 1)
    string fogKey;
    int fogCells;          // cells of the planet's land with half the fog or more
    float[] cellFogX, cellFogY; // of the picture being made; null = no fog
    float fogMost;

    void EnsureFog()
    {
        EnsureRivers();
        string key = $"{riverClimateKey}|{F(threshold)}|{ocean}";
        if (fogX != null && fogKey == key) return;
        fogKey = key;
        fogX = new float[RiverW * RiverH];
        fogY = new float[RiverW * RiverH];
        fogCells = 0;
        if (!ocean) return; // no currents, no cold sea
        float[] sea = RiverSeaAnomaly();
        const int w = RiverW + 2 * RiverMargin;
        for (int y = 0; y < RiverH; y++)
        {
            float latitude = Mathf.Abs(((y + 0.5f) / RiverPerView - LatitudeSpan) * (90f / LatitudeSpan));
            float belt = Mathf.Clamp01((latitude - FogFromLatitude) / (FogFullLatitude - FogFromLatitude)) * (1f - Mathf.Clamp01((latitude - FogLastLatitude) / (FogEndLatitude - FogLastLatitude)));
            if (belt <= 0f) continue;
            for (int x = 0; x < RiverW; x++)
            {
                int i = y * RiverW + x;
                if (riverHeight[i] < threshold) continue;
                float vx = 0f, vy = 0f, most = 0f;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int ny = y + dy;
                        if (ny < 0 || ny >= RiverH || riverHeight[ny * RiverW + (x + dx + RiverW) % RiverW] >= threshold) continue;
                        float cold = Mathf.Clamp01(-sea[ny * w + x + dx + RiverMargin] / FogColdFull);
                        vx += dx * cold;
                        vy += dy * cold;
                        most = Mathf.Max(most, cold);
                    }
                float length = Mathf.Sqrt(vx * vx + vy * vy);
                if (length <= 0f) continue;
                fogX[i] = vx / length * most * belt;
                fogY[i] = vy / length * most * belt;
                if (most * belt >= 0.5f) fogCells++;
            }
        }
    }

    // Per row of a picture whose lower edge is y, in units: the top of the cloud deck, in metres. From about 1,100 m at 22° to
    // 450 m at 33° (Garreaud et al. 2008); the line between them, and 1,200 m as the most, are ours.
    static double[] FogTops(long y, int pixel, int rows)
    {
        var top = new double[rows];
        for (int r = 0; r < rows; r++)
        {
            double latitude = System.Math.Abs(((y + pixel * (r + 0.5)) / UnitsPerView - LatitudeSpan) * (90.0 / LatitudeSpan));
            top[r] = System.Math.Min(1200.0, System.Math.Max(450.0, 1100.0 - 59.0 * (latitude - 22.0)));
        }
        return top;
    }

    void FogSlider()
    {
        if (!CellsShown) return;
        fog = R2(Slider("Fog", fog, 0f, 1f, "0.00",
            "The fog of a cold sea, as the camanchaca of the north of Chile. Where the sea beside the land is colder than its latitude's (Currents on), between 4° and 40° of latitude, the slopes that face it are wet inside the band of the cloud: under about 1,100 m at 22° and 450 m at 33°, and some 400 m down from there. Above the band and below it, the desert. 0 = off. 0.5 = as found. 1 = twice the fog. Only in Colour: Ground, closer than 20 km."));
    }

    void AspectSlider()
    {
        if (!CellsShown) return;
        aspect = R2(Slider("Aspect", aspect, 0f, 1f, "0.00",
            "Which way a slope faces. The slope that faces the equator gets more sun: drier and warmer, with scrub, cactus and puya where the other side has forest. The one that faces the pole: wetter and cooler. Nothing at the equator, more towards the poles. 0 = off. 0.5 = what the sun really gives: little, the land here is gentle. 1 = five times that, as the hills of central Chile look. Only in Colour: Ground, closer than 20 km."));
    }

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
        cellFogX = cellFogY = null;
        fogMost = 0f;
        if (fog > 0f)
        {
            EnsureFog();
            float step = bigScale / n, fx = bigOrigin.x + 0.5f * step, fy = bigOrigin.y + 0.5f * step; // as NearClimate reads the planet
            cellFogX = ReadPlanet(fogX, n, rows, fx, fy, step, useBurst);
            cellFogY = ReadPlanet(fogY, n, rows, fx, fy, step, useBurst);
            for (int i = 0; i < cellFogX.Length; i++) fogMost = Mathf.Max(fogMost, cellFogX[i] * cellFogX[i] + cellFogY[i] * cellFogY[i]);
            fogMost = Mathf.Sqrt(fogMost);
        }
        cellTypes = CellTypes(closeX, closeY, closePixel, n, rows, useBurst, heights, bigTemp, moist, bigSand, out Color32[] colours, out float[] water);
        cellFogX = cellFogY = null;
        MakeTide(cellTypes, cellDepths, heights, colours, n, closeX, closeY, closePixel); // NoiseLab.Tide
        if (tideState != null && water != null)
            for (int i = 0; i < water.Length; i++) if (tideState[i] == TideJob.Bare) water[i] = 0f;
        System.Array.Copy(colours, pixels, pixels.Length);
        System.Array.Clear(cellCount, 0, cellCount.Length);
        foreach (byte t in cellTypes) cellCount[t]++;
        CountThings(closePixel); // step 4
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
        0x0054387C38540000UL, // snow: a flake
        0x00245A007E003C00UL  // bog: tufts over standing water
    };
    static readonly string[] CellSigns = { "waves", "wave", "dot", "ring", "bars", "reeds", "comma", "blades", "twig", "tree", "peak", "flake", "tufts" };

    // types: what each pixel is, as CellJob; things: CoverRule's byte per pixel, or null.
    void PaintGlyphs(Color32[] pixels, int n, int rows, byte[] types, byte[] things, int least)
    {
        int dot = cellGlyphs, square = GlyphSize * dot;
        for (int ty = 0; ty < rows / square; ty++)
            for (int tx = 0; tx < n / square; tx++)
            {
                int middle = (ty * square + square / 2) * n + tx * square + square / 2;
                Color32 c = pixels[middle], dark = Color32.Lerp(Color.black, c, 0.55f), light = Color32.Lerp(c, Color.white, 0.45f);
                int shown = SquareSign(types, things, tx * square, ty * square, square, n, least, out int found);
                ulong sign = shown < CellJob.Types ? CellGlyphs[shown] : shown == CellJob.Types ? CellGlyphs[1] : KindGlyphs[shown - CellJob.Types];
                if (shown == CellJob.Types) light = Color32.Lerp(pixels[found], Color.white, 0.45f);
                else if (shown > CellJob.Types) light = Color32.Lerp(KindColours[shown - CellJob.Types], Color.white, 0.45f);
                for (int r = 0; r < square; r++)
                {
                    int line = (int)(sign >> (8 * (GlyphSize - 1 - r / dot))) & 0xFF, at = (ty * square + square - 1 - r) * n + tx * square; // the texture's rows go up
                    for (int b = 0; b < square; b++) pixels[at + b] = (line >> (GlyphSize - 1 - b / dot) & 1) != 0 ? light : dark;
                }
            }
    }

    // What the square of signs whose corner is (left, low) shows. Under CellJob.Types: that ground, the one of the pixel in its
    // middle. CellJob.Types: the wave of a stream, in the water's colour (step 3: a stream is thinner than a square and its middle
    // misses it, so it showed as water in pieces; a square of land that water crosses keeps its ground and carries the wave).
    // Over it: a thing that says what its ground does not (step 4), CellJob.Types + its kind. found: a pixel of that water.
    // least: the pixels of water that make the wave, a quarter of the side of the square (CloseWave). From 20 km out the water
    // is the lakes and the rivers alone, without the fine streams: a river that crosses the square, however thin.
    int SquareSign(byte[] types, byte[] things, int left, int low, int square, int n, int least, out int found)
    {
        byte ground = types[(low + square / 2) * n + left + square / 2];
        found = -1;
        if (ground <= 1) return ground;
        int wet = 0;
        for (int r = 0; r < square; r++)
            for (int b = 0, at = (low + r) * n + left; b < square; b++)
                if (types[at + b] <= 1) { wet++; if (found < 0) found = at + b; }
        if (wet >= least) return CellJob.Types;
        return things != null && SquareThing(things, left, low, square, n, ground, out int kind) ? CellJob.Types + kind : ground;
    }

    // The thing a square of signs shows: of the largest level there is in it, the kind with most pixels, and only if it says
    // something the sign of its ground does not (a conifer in a forest, a tree on grass, a boulder: D-HZ-30).
    bool SquareThing(byte[] things, int left, int low, int square, int n, byte ground, out int kind)
    {
        var count = new int[CoverRule.Kinds];
        int level = CoverPointsJob.Levels;
        for (int r = 0; r < square; r++)
            for (int b = 0, at = (low + r) * n + left; b < square; b++)
            {
                byte t = things[at + b];
                if (t == CoverRule.None) continue;
                int l = t >> CoverRule.LevelShift & 3;
                if (l > level) continue;
                if (l < level) { level = l; System.Array.Clear(count, 0, count.Length); }
                count[t & CoverRule.KindBits]++;
            }
        kind = 0;
        for (int k = 1; k < CoverRule.Kinds; k++)
            if (count[k] > count[kind]) kind = k;
        if (kind == 0) return false;
        return ThingSays(kind, level, ground);
    }

    // Whether a thing of this kind and level says something the sign of its ground does not (D-HZ-30).
    static bool ThingSays(int kind, int level, byte ground)
    {
        switch (kind)
        {
            case CoverRule.Broadleaf: case CoverRule.Riverside: return ground != CellJob.Forest;
            case CoverRule.Shrub: return ground != CellJob.Scrub && ground != CellJob.Forest && ground != CellJob.Marsh && ground != CellJob.Bog;
            case CoverRule.Reeds: return ground != CellJob.Marsh;
            case CoverRule.Cushion: return ground != CellJob.Bog;
            case CoverRule.Boulder: return level < 2 ? ground != CellJob.Rock : ground != CellJob.Rock && ground != CellJob.Gravel;
            default: return true; // a conifer, a palm, a cactus
        }
    }

    int CloseWave => GlyphSize * cellGlyphs / 4;

    static readonly string[] GlyphNames = { "Signs: off", "Signs: small", "Signs: large" };

    void GlyphsButton()
    {
        if (!SignsAvailable) return;
        if (GUILayout.Button(new GUIContent(GlyphNames[cellGlyphs], "Draws the cells as signs, a light sign on a dark square of the colour of the ground: waves (water), dot (sand), ring (gravel), bars (mud), reeds (marsh), comma (bare soil), blades (grass), twig (scrub), tree (forest), peak (rock), flake (snow), tufts (bog). Small: 64 squares across, of 8 pixels; large: 32 across, of 16. Each square is what the pixel in its middle is; a square of land that a stream crosses keeps its ground and carries a blue wave. No shading. From 20 km out: the sea, lakes and rivers, and what covers each biome."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) cellGlyphs = (cellGlyphs + 1) % GlyphNames.Length;
        if (cellGlyphs == 0) return;
        bool before = GUI.changed; // the legend lies over the picture: showing it does not redraw the picture
        if (GUILayout.Button(new GUIContent(glyphLegend ? "Legend: on" : "Legend: off", "Shows what each sign means: beside the picture where there is room for it, under these buttons where there is not. It never covers the picture."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) glyphLegend = !glyphLegend;
        GUI.changed = before;
    }

    // ---------------------------------------------------------------------------------
    // The legend of the signs: each sign as the picture draws it (a light sign on a dark square, in the colour of its ground
    // before the biome tints it) and its name. The last ground is the wave of a stream: on a square of land, in the water's colour.
    // It never lies over the picture (2026-12-20): it goes to the left of it, in one column or in two, when that room is free
    // without making the picture smaller; if not (the phone), in the panel, under the buttons of the signs.
    // ---------------------------------------------------------------------------------

    bool glyphLegend;
    Texture2D legendTexture; // the signs, one over another: 8 pixels wide, 8 per sign
    const float LegendRow = 20f, LegendSign = 16f, LegendColumn = 124f;

    bool SignsAvailable => bigColour == BigColour.Ground && bigScale < 1f; // the cells, closer than 20 km; from there to 313 km, what covers each biome
    bool LegendShown => glyphLegend && SignsAvailable && cellGlyphs != 0;
    int LegendCount => CellJob.Types + 1 + (CoverOn && CellsShown ? CoverRule.Kinds - 1 : 0); // step 4: and the things, where there are any

    static Vector2 LegendSize(int count, int columns) => new Vector2(columns * LegendColumn + 8f, (count + columns - 1) / columns * LegendRow + 8f);

    // The columns of a legend beside a picture `high` tall with `free` of width to spare: 1, 2, or 0 = it does not fit there.
    int LegendColumnsBeside(float free, float high)
    {
        if (!LegendShown) return 0;
        for (int columns = 1; columns <= 2; columns++)
        {
            Vector2 size = LegendSize(LegendCount, columns);
            if (size.x <= free && size.y <= high) return columns;
        }
        return 0;
    }

    // In the panel: as many columns as its width takes.
    void GlyphLegendInPanel(float width)
    {
        if (!LegendShown) return;
        int columns = Mathf.Clamp((int)((width - 8f) / LegendColumn), 1, 4);
        Vector2 size = LegendSize(LegendCount, columns);
        Rect box = GUILayoutUtility.GetRect(size.x, size.y, GUILayout.ExpandWidth(false));
        DrawGlyphLegend(new Rect(box.x, box.y, size.x, size.y), columns);
    }

    void DrawGlyphLegend(Rect box, int columns)
    {
        if (!LegendShown || columns < 1) return;
        int count = LegendCount;
        if (legendTexture != null && legendTexture.height != GlyphSize * count) { Destroy(legendTexture); legendTexture = null; }
        if (legendTexture == null)
        {
            var pixels = new Color32[GlyphSize * GlyphSize * count];
            for (int i = 0; i < count; i++)
            {
                bool stream = i == CellJob.Types;
                int thing = i - CellJob.Types; // from 1 on: a thing, on grass
                Color32 c = CellColours[i >= CellJob.Types ? CellJob.Grass : i], dark = Color32.Lerp(Color.black, c, 0.55f);
                Color32 light = Color32.Lerp(stream ? CellColours[1] : thing > 0 ? KindColours[thing] : c, Color.white, 0.45f);
                ulong sign = stream ? CellGlyphs[1] : thing > 0 ? KindGlyphs[thing] : CellGlyphs[i];
                for (int r = 0; r < GlyphSize; r++) // r from the top; the texture's rows go up, and the first sign is the highest
                {
                    int line = (int)(sign >> (8 * (GlyphSize - 1 - r))) & 0xFF, at = ((count - 1 - i) * GlyphSize + GlyphSize - 1 - r) * GlyphSize;
                    for (int b = 0; b < GlyphSize; b++) pixels[at + b] = (line >> (GlyphSize - 1 - b) & 1) != 0 ? light : dark;
                }
            }
            legendTexture = new Texture2D(GlyphSize, GlyphSize * count, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            legendTexture.SetPixels32(pixels);
            legendTexture.Apply(false);
        }
        const float Row = LegendRow, Sign = LegendSign, Column = LegendColumn;
        int rows = (count + columns - 1) / columns;
        DrawRect(box, new Color(0f, 0f, 0f, 0.6f));
        for (int i = 0; i < count; i++)
        {
            float x = box.x + 4f + (i / rows) * Column, y = box.y + 4f + (i % rows) * Row;
            GUI.DrawTextureWithTexCoords(new Rect(x, y + 2f, Sign, Sign), legendTexture, new Rect(0f, (count - 1 - i) / (float)count, 1f, 1f / count));
            GUI.Label(new Rect(x + Sign + 5f, y - 1f, Column - Sign - 7f, Row + 2f), i == CellJob.Types ? "stream" : i > CellJob.Types ? KindNames[i - CellJob.Types] : CellNames[i]);
        }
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

        // Step 4: the candidates of the things, around the picture.
        int levels = CoverOn ? CoverLevels(pixel) : 0;
        double[] pointX = null, pointY = null, pointNeed = null;
        float[] pointSize = null, pointStand = null;
        uint[] pointPick = null;
        int[] pointLevel = null;
        coverMs = 0f;
        if (levels > 0) CoverPoints(x, y, pixel, n, rows, burst, levels, out pointX, out pointY, out pointNeed, out pointSize, out pointStand, out pointPick, out pointLevel);
        using NativeArray<double> nPointX = In(pointX ?? new double[1]), nPointY = In(pointY ?? new double[1]), nPointNeed = In(pointNeed ?? new double[1]);
        using NativeArray<float> nPointSize = In(pointSize ?? new float[1]), nPointStand = In(pointStand ?? new float[1]);
        using NativeArray<uint> nPointPick = In(pointPick ?? new uint[1]);
        using NativeArray<int> nPointLevel = In(pointLevel ?? new int[1]);
        using NativeArray<Color32> nKindColour = In(KindColours);
        using NativeArray<byte> nThings = Out<byte>(cells);
        using NativeArray<float> nFacts = Out<float>(cellRead ? cells * CellJob.Facts : 1); // Read: only while it is on

        var jobWatch = System.Diagnostics.Stopwatch.StartNew();
        using NativeArray<float> nSmooth = In(smooth), nHeight = In(heights), nTemp = In(temp), nMoist = In(moist),
                                 nSand = In(sand ?? new float[1]), nDrain = In(drain ?? new float[1]), nDensity = In(density), nShare = In(CellShare);
        using NativeArray<byte> nKind = In(kind), nTable = In(table), nCover = In(CellCover), nTypes = Out<byte>(cells), nBed = In(bed ?? new byte[1]);
        using NativeArray<float> nBedDepth = In(bedDepth ?? new float[1]), nBedLevee = In(bedLevee ?? new float[1]), nBedWhite = In(bedWhite ?? new float[1]), nDepths = Out<float>(cells);
        using NativeArray<Color32> nBiome = In(BiomeColours), nType = In(CellColours), nPixels = Out<Color32>(cells);
        using var probe = new NativeArray<int>(1, Allocator.TempJob);
        using NativeArray<double> nSunTan = In(SunTangents(y, pixel, rows)), nFogTop = In(FogTops(y, pixel, rows));
        using NativeArray<float> nFogX = In(cellFogX ?? new float[1]), nFogY = In(cellFogY ?? new float[1]);
        Rows(new CellJob
        {
            smooth = nSmooth, height = nHeight, temp = nTemp, moist = nMoist, near = nNear, shore = nShore, inside = nInside, sand = nSand, drain = nDrain, kind = nKind,
            table = nTable, cover = nCover, density = nDensity, biomeColour = nBiome, typeColour = nType, typeShare = nShare, types = nTypes, pixels = nPixels, probe = probe,
            bed = nBed, bedDepth = nBedDepth, bedLevee = nBedLevee, bedWhite = nBedWhite, depths = nDepths,
            pointX = nPointX, pointY = nPointY, pointNeed = nPointNeed, pointSize = nPointSize, pointStand = nPointStand, pointPick = nPointPick, pointLevel = nPointLevel,
            kindColour = nKindColour, things = nThings, levels = levels, coverBy = 2.0 * this.cover, paintThings = cellGlyphs == 0, sunTan = nSunTan, aspectBy = AspectBy, soakBy = 2.0 * soak, fogX = nFogX, fogY = nFogY, fogTop = nFogTop, fogBy = 2.0 * fog, facts = nFacts,
            n = n, wide = wide, margin = margin, pixel = pixel, drainW = drainW, drainX = drainX, drainY = drainY, originX = x, originY = y,
            metres = KmPerView * 1000.0 / UnitsPerView, tall = MetresPerHeight, sea = threshold, seed = (uint)seed + 12u * 7919u
        }, rows, burst);
        cellState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
        cellJobMs = (float)jobWatch.Elapsed.TotalMilliseconds;
        colours = nPixels.ToArray();
        cellDepths = nDepths.ToArray();
        cellThings = levels > 0 || rocks > 0f && bedWhite != null ? nThings.ToArray() : null; // R2b: the rocks of a rapid are there with Cover at 0
        cellFacts = cellRead ? nFacts.ToArray() : null;
        MakeRoofs(nSmooth, nAround, nNear, x, y, pixel, n, rows, wide, margin, burst); // what is overhead but a thing (NoiseLab.Roof)
        // Step 5d: the current of the picture's own pixels, out of the rivers' rectangle (wider by the margin).
        cellFlowX = cellFlowY = null;
        if (bedFlowWanted && bedFlowX != null)
        {
            cellFlowX = new float[cells];
            cellFlowY = new float[cells];
            for (int j = 0; j < rows; j++)
            {
                System.Array.Copy(bedFlowX, (j + margin) * wide + margin, cellFlowX, j * n, n);
                System.Array.Copy(bedFlowY, (j + margin) * wide + margin, cellFlowY, j * n, n);
            }
        }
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
               $"types {cellJobMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(cellState)})" + (FineOn ? "" : "; Gullies is 0: no height over the water") + (aspect > 0f ? $"; aspect {F(aspect)}: {AspectBy:0.0#} of the sun's" : "") + (soak > 0f ? $"; waterlogging {F(soak)}" : "") + (fog > 0f ? $"; fog {F(fog)}: here the sea could give {fogMost:0.00} of its fog at most ({fogCells} cells of the planet's land with half or more)" : "") + RoofSummary() + NarrowsSummary() + DriftSummary() + CoverSummary() + (tideRange > 0.0 ? "; " + TideSummary() : "");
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
            cellFogX = new float[n * n]; // and the fog: all of it, from a sea to the west
            cellFogY = new float[n * n];
            for (int i = 0; i < cellFogX.Length; i++) cellFogX[i] = -1f;
            byte[] types = CellTypes(left, y, (int)pixel, n, n, burst, heights, temp, moist, sand, out colours, out _);
            cellFogX = cellFogY = null;
            return types;
        }
        // Step 4: the things too; with Cover at 0, at half, to check the rule all the same.
        float keepCover = cover, keepAspect = aspect, keepSoak = soak, keepFog = fog;
        if (fog == 0f) fog = 0.5f;
        if (soak == 0f) soak = 0.5f; // and the bogs
        if (cover == 0f) cover = 0.5f;
        if (aspect == 0f) aspect = 0.5f; // and the slopes
        float keepMs = groundReadMs;
        byte[] a = At(x, false, out Color32[] ca);
        float plainMs = cellJobMs;
        byte[] ta = cellThings;
        byte[] b = At(x, true, out Color32[] cb);
        byte[] tb = cellThings;
        float burstMs = cellJobMs, allMs = cellMs, aroundMs = cellAroundMs, farMs = cellFarMs, bedMs = cellBedMs;
        int pieces = bedPiecesMade;
        int state = cellState, differ = 0, moved1 = 0, kinds = 0;
        byte[] c = At(x + shift * pixel, true, out Color32[] cc);
        byte[] tc = cellThings;
        int thingsMoved = 0, thingsThere = 0;
        cover = keepCover;
        aspect = keepAspect;
        soak = keepSoak;
        fog = keepFog;
        var seen = new bool[CellJob.Types];
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i] || !ca[i].Equals(cb[i]) || ta[i] != tb[i]) differ++;
            if (i % n >= shift && b[i] != c[i - shift]) moved1++;
            if (i % n >= shift && (tb[i] != tc[i - shift] || !cb[i].Equals(cc[i - shift]))) thingsMoved++;
            if ((tb[i] & CoverRule.Middle) != 0) thingsThere++;
            if (!seen[b[i]]) { seen[b[i]] = true; kinds++; }
        }
        groundReadMs = keepMs;
        cellState = state;
        return $"\ncells: the {KmPerView * CloseScale:0.0} km picture in {allMs:0} ms (ground and water around {aroundMs:0}, the inside of the rivers {bedMs:0} with {pieces} pieces of curve, distances {farMs:0}); types in plain C# {plainMs:0} ms, Burst {burstMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(state)}), " +
               $"{differ} of {a.Length} cells differ; moved a quarter: {moved1} change; {kinds} of {CellJob.Types} types there; things and colours moved a quarter: {thingsMoved} change, {thingsThere} things there";
    }
}
