using Unity.Collections;
using UnityEngine;

// PL-14, step 4 of the detail one walks on: cover and objects. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c;
// research and prototype: Documentation~/research/2026-12-18-cover-and-objects.md.
//
// - Only for the cells (Colour: Ground, closer than 20 km). The twelve types of ground do not change: the things are a layer over
//   them, and with Cover at 0 every picture has the bits it had.
// - Candidates on three grids fixed to the world, of 19.1, 9.5 and 4.8 m: large, medium and small things. Each has a place inside
//   its cell, a rank and a size from a hash. It exists where its rank is under the density of the place, so that a picture from
//   farther shows fewer things and none of them moves: at 4.9 km only the large ones, a pixel each; at 1.2 km the three levels.
// - Which thing it is: the one most at home in the type of ground, the temperature, the moisture and the distance to the water.
// - Every pixel asks with its own ground and climate (NoiseLab.CoverJob): nothing outside the picture is read.
public partial class NoiseLab
{
    [SerializeField, Range(0f, 1f)] float cover = 0f; // 0 = no things: the same bits as before step 4; 0.5 = the densities of CoverRule

    static readonly string[] KindNames = { "", "broadleaf", "conifer", "palm", "riverside tree", "shrub", "cactus", "reeds", "boulder", "puya", "tussock", "cushion", "bamboo", "tillandsia", "nalca" };
    static readonly Color32[] KindColours =
    {
        Hex("000000"), Hex("26582C"), Hex("183E34"), Hex("467832"), Hex("62923E"), Hex("5C763A"), Hex("466E50"), Hex("B0AC5C"), Hex("807C78"), Hex("93A27A"),
        Hex("A87E22"), Hex("9CC43C"), Hex("7FB84A"), Hex("A8A79C"), Hex("2E7D46") // dry gold (darker than the ground it grows on), the chartreuse of the llareta, cane green, the grey of the tillandsia, the dark green of a big leaf
    };
    // As CellGlyphs: one row per byte, from the top.
    static readonly ulong[] KindGlyphs =
    {
        0UL,
        0x00183C7E18180000UL, // broadleaf: the tree of the forest
        0x103810387C101000UL, // conifer: two tiers
        0x006C921010101000UL, // palm: fronds on a bare trunk
        0x00387C5454101000UL, // riverside tree: a crown that hangs
        0x0000287C38100000UL, // shrub: low and wide
        0x1014545C70101000UL, // cactus: a column with arms
        0x0044545454540000UL, // reeds: stalks
        0x0000387C7E3C0000UL, // boulder: a lump
        0x10105438FE385400UL, // puya: a rosette of spikes under its stalk
        0x0092545438387C00UL, // tussock: blades that fan out of a base
        0x0000003C7EFFFF00UL, // cushion: a low dome
        0x446644CC44664400UL, // bamboo: two canes with their knots
        0x0054387C38540000UL, // tillandsia: a ball of spikes, with no stalk
        0x007EFFFF7E181800UL  // nalca: one great leaf on its stalk
    };

    bool CoverOn => cover > 0f;

    byte[] cellThings;     // of the picture shown: CoverRule's byte per pixel
    float coverMs;
    readonly int[] kindCount = new int[CoverRule.Kinds * CoverPointsJob.Levels]; // things whose middle is in the picture, by level and kind

    // How many levels of things a picture of this pixel shows: a level whose largest thing is under a pixel is left out, but the
    // largest level, which then is a pixel each.
    static int CoverLevels(int pixel) => pixel >= 16 ? 1 : CoverPointsJob.Levels;

    // The candidates around a picture whose corner is (x, y), in units. info: four numbers per level, as CellJob reads them.
    void CoverPoints(long x, long y, int pixel, int n, int rows, bool burst, int levels,
        out double[] px, out double[] py, out double[] need, out float[] size, out float[] stand, out uint[] pick, out int[] info)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        info = new int[4 * CoverPointsJob.Levels];
        int total = 0;
        for (int level = 0; level < levels; level++)
        {
            int shift = CoverPointsJob.LargestShift - level;
            long cellX = FloorDiv(x, 1L << shift) - 1, cellY = FloorDiv(y, 1L << shift) - 1;
            int across = (int)(FloorDiv(x + (long)n * pixel, 1L << shift) + 1 - cellX) + 1, high = (int)(FloorDiv(y + (long)rows * pixel, 1L << shift) + 1 - cellY) + 1;
            info[4 * level] = total;
            info[4 * level + 1] = across;
            info[4 * level + 2] = (int)cellX;
            info[4 * level + 3] = (int)cellY;
            total += across * high;
        }
        using NativeArray<double> nX = Out<double>(total), nY = Out<double>(total), nNeed = Out<double>(total);
        using NativeArray<float> nSize = Out<float>(total), nStand = Out<float>(total);
        using NativeArray<uint> nPick = Out<uint>(total);
        using var probe = new NativeArray<int>(1, Allocator.TempJob);
        for (int level = 0; level < levels; level++)
        {
            int first = info[4 * level], across = info[4 * level + 1], high = ((level + 1 < levels ? info[4 * level + 4] : total) - first) / across;
            Rows(new CoverPointsJob
            {
                x = nX, y = nY, need = nNeed, size = nSize, stand = nStand, pick = nPick, probe = probe,
                level = level, first = first, across = across, cellX = info[4 * level + 2], cellY = info[4 * level + 3], seed = (uint)seed + 14u * 7919u
            }, high, burst);
        }
        px = nX.ToArray();
        py = nY.ToArray();
        need = nNeed.ToArray();
        size = nSize.ToArray();
        stand = nStand.ToArray();
        pick = nPick.ToArray();
        coverMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    void CountThings(int pixel)
    {
        System.Array.Clear(kindCount, 0, kindCount.Length);
        if (cellThings == null) return;
        foreach (byte t in cellThings)
            if ((t & CoverRule.Middle) != 0) kindCount[(t >> CoverRule.LevelShift & 3) * CoverRule.Kinds + (t & CoverRule.KindBits)]++;
    }

    // "; things per hectare of land: 14 large, 71 medium, 145 small (broadleaf 62%, …), candidates in 1.2 ms"
    string CoverSummary()
    {
        if (!CoverOn || cellThings == null || cellTypes == null) return CoverOn ? "" : "; Cover is 0: no things";
        int land = 0, all = 0;
        foreach (byte t in cellTypes)
            if (t > CellJob.Shallow) land++;
        double side = closePixel * KmPerView * 1000.0 / UnitsPerView, hectares = System.Math.Max(1e-9, land * side * side / 1e4);
        var levels = new System.Collections.Generic.List<string>();
        var kinds = new int[CoverRule.Kinds];
        string[] names = { "large", "medium", "small" };
        for (int level = 0; level < CoverLevels(closePixel); level++)
        {
            int count = 0;
            for (int k = 1; k < CoverRule.Kinds; k++) { count += kindCount[level * CoverRule.Kinds + k]; kinds[k] += kindCount[level * CoverRule.Kinds + k]; }
            all += count;
            levels.Add($"{count / hectares:0.#} {names[level]}");
        }
        var parts = new System.Collections.Generic.List<string>();
        for (int k = 1; k < CoverRule.Kinds; k++)
            if (kinds[k] * 100 >= all && all > 0) parts.Add($"{KindNames[k]} {100f * kinds[k] / all:0}%");
        return $"; cover {F(cover)}: per hectare of land {string.Join(", ", levels)} ({string.Join(", ", parts)}), candidates in {coverMs:0.0} ms";
    }

    void CoverSlider()
    {
        if (!CellsShown) return;
        cover = R2(Slider("Cover", cover, 0f, 1f, "0.00",
            "The things that stand on the ground, one by one: trees, shrubs, cacti, reeds, boulders and the forms of Chile (puya, tussock, cushion, bamboo, tillandsia, nalca), each at a place fixed to the world. 0 = none. 0.5 = as on the Earth: some 380 to the hectare in a forest. 1 = twice as many. Which one grows where: by the ground, the temperature, the moisture and how near the water is. At 4.9 km only the large ones show, a pixel each; at 1.2 km all of them. Only in Colour: Ground, closer than 20 km; nothing else changes."));
    }
}
