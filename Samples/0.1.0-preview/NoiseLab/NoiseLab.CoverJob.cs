using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

// PL-14, step 4: cover and objects (see NoiseLab.Cover). Only + − × ÷, in double, and whole-number hashes, so that Burst and
// plain C# give the same bits.

// The candidates of one level around a picture: one per cell of a grid fixed to the world, of 32, 16 or 8 units (19.1, 9.5 and
// 4.8 m). One row of cells per index. Its place, its rank and its numbers come from a hash of the cell; the noises that make
// clumps and stands are read at its own place, so that every pixel it covers sees the same candidate.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct CoverPointsJob : IJobFor
{
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<double> x, y, need; // units of the world; need: the density from which it exists
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> size, stand;  // 0 to 1; −1 to 1
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<uint> pick;
    [NativeDisableParallelForRestriction] public NativeArray<int> probe;
    public int level, first, across, cellX, cellY; // first: where the level starts in the arrays; cellX, cellY: its first cell
    public uint seed;

    public const int Levels = 3, LargestShift = 5; // cells of 2^5, 2^4 and 2^3 units
    const int Around = 26;                         // the planet is 2^26 units round
    const double Clumps = 0.65;                    // how much the small things gather (ours); the large ones do not: in the plots measured the big trees are spread evenly
    const double Inset = 0.15;                     // of the cell: a candidate stays this far from its edge

    public void Execute(int row)
    {
        if (row == 0 && level == 0) BurstProbe.Check(probe);
        int shift = LargestShift - level, cell = 1 << shift, round = (1 << (Around - shift)) - 1, cy = cellY + row;
        for (int c = 0; c < across; c++)
        {
            int cx = cellX + c, at = first + row * across + c;
            uint a = Hash(cx & round, cy, seed + (uint)level * 0x9E3779B1u), b = Hash(cx & round, cy, seed + (uint)level * 0x9E3779B1u + 0x632BE5ABu);
            double px = (cx + Inset + (1.0 - 2.0 * Inset) * (a & 1023u) / 1023.0) * cell, py = (cy + Inset + (1.0 - 2.0 * Inset) * (a >> 10 & 1023u) / 1023.0) * cell;
            double rank = ((b & 0xFFFFu) + 0.5) / 65536.0;
            double patch = level == 0 ? 1.0 : math.max(0.2, 1.0 + Clumps * GroundDetailJob.Wave(px, py, 8, seed + 7u)); // waves of 153 m
            x[at] = px;
            y[at] = py;
            need[at] = rank / patch;
            size[at] = (float)((a >> 20 & 1023u) / 1023.0);
            stand[at] = (float)GroundDetailJob.Wave(px, py, 10, seed + 8u); // 610 m: where the conifers gather
            pick[at] = b >> 16;
        }
    }

    static uint Hash(int x, int y, uint seed)
    {
        uint k = (uint)x * 0x9E3779B1u ^ (uint)y * 0x85EBCA77u ^ seed;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 12;
        k *= 0x297A2D39u;
        k ^= k >> 15;
        return k;
    }
}

// What stands on a pixel of land: asked by CellJob with the pixel's own type and climate, so that nothing outside the picture is
// read and a window moved gives the same pixel. A thing is true at its own middle; a crown that crosses the edge of a type is cut there.
struct CoverRule
{
    public const byte None = 0, Broadleaf = 1, Conifer = 2, Palm = 3, Riverside = 4, Shrub = 5, Cactus = 6, Reeds = 7, Boulder = 8, Puya = 9;
    public const int Kinds = 10;
    public const byte KindBits = 15, LevelShift = 4, Middle = 0x80; // of a thing's byte: its kind, its level, and whether its middle is in this pixel

    // All ours, set on the prototype (research/2026-12-18-cover-and-objects.md). Densities: with Cover at 0.5 a forest has about 380
    // things per hectare (16 large, 99 medium, 263 small), against some 390 trees of a temperate forest (Crowther et al. 2015).
    const double GalleryFull = 30.0, GalleryEnd = 50.0; // metres from the water: riverside trees in full, and none
    const double ReedsNear = 5.0;                        // metres from the water where reeds grow on any wet ground
    const double Disc = 0.75;                            // of a pixel: a thing with a smaller radius is the pixel of its middle

    public static double Ramp(double v, double from, double to) => math.clamp((v - from) / (to - from), 0.0, 1.0);

    // How many of the candidates of a level exist on each type of ground, with Cover at 0.5.
    public static double Full(byte type, int level)
    {
        switch (type)
        {
            case CellJob.Forest: return level == 0 ? 0.60 : level == 1 ? 0.90 : 0.60;
            case CellJob.Scrub: return level == 0 ? 0.03 : level == 1 ? 0.20 : 0.60;
            case CellJob.Grass: return level == 0 ? 0.012 : level == 1 ? 0.03 : 0.07;
            case CellJob.Bare: return level == 0 ? 0.0 : level == 1 ? 0.01 : 0.05;
            case CellJob.Marsh: return level == 0 ? 0.0 : level == 1 ? 0.05 : 0.65;
            case CellJob.Mud: return level == 2 ? 0.15 : 0.0;
            case CellJob.Gravel: return level == 0 ? 0.06 : level == 1 ? 0.10 : 0.30;
            case CellJob.Rock: return level == 0 ? 0.10 : level == 1 ? 0.15 : 0.30;
            case CellJob.Snow: return level == 0 ? 0.02 : level == 1 ? 0.0 : 0.03;
            case CellJob.Bog: return level == 0 ? 0.0 : level == 1 ? 0.03 : 0.20;
            default: return 0.0;
        }
    }

    // Metres across: a crown, a clump or a stone.
    public static double Across(byte kind, int level, double size)
    {
        switch (kind)
        {
            case Broadleaf: case Riverside: return level == 0 ? 9.0 + 5.0 * size : 5.0 + 3.0 * size;
            case Conifer: return level == 0 ? 7.0 + 4.0 * size : 4.0 + 2.5 * size;
            case Palm: return level == 0 ? 6.0 + 2.0 * size : 4.0 + size;
            case Shrub: return level == 1 ? 4.0 + 2.0 * size : 2.2 + 0.8 * size;
            case Cactus: return level == 0 ? 2.0 : level == 1 ? 1.5 : 1.0;
            case Reeds: return 2.0;
            case Puya: return 2.0 + size; // a clump of rosettes
            default: return level == 0 ? 4.0 + 4.0 * size : level == 1 ? 2.0 + 2.0 * size : 1.0 + 0.8 * size;
        }
    }

    static double Roll(uint pick, int which) => 0.75 + 0.5 * ((pick >> (3 * which)) & 7u) / 7.0;

    // The thing of a candidate at a pixel, and the density from which it exists there. t, m: the temperature and the moisture the
    // biome was chosen with; dry: the moisture of the climate alone; toWater: metres; sun: of the slope over flat ground's (Aspect), 0 = flat.
    public static byte Kind(byte type, int level, double t, double m, double dry, double toWater, double sun, double stand, uint pick, out double dense)
    {
        double full = Full(type, level);
        dense = full;
        if (type == CellJob.Gravel || type == CellJob.Rock || type == CellJob.Snow) return Boulder;
        if (type == CellJob.Bog) return level == 2 ? Shrub : Conifer; // Chile first: low cushions, and the stunted cypress of the bogs (ciprés de las Guaitecas)
        // Chile first (research/2026-12-18-chile-biomes-and-flora.md): the cactus and the palm of Chile live in cool climates, the
        // coastal desert at 15–18 °C, the cactus belt of the precordillera at 8–12 °C and the palm stands at 12–15 °C. Read on a
        // scale of ours, t 0.25 = 5 °C (where the forest ends) and t 0.75 = 23 °C. Palms gather in stands, as the conifers do, where
        // the stand noise is low; in a hot climate they also stand the wettest forest.
        double warm = Ramp(t, 0.25, 0.35);
        bool soaked = type == CellJob.Marsh || type == CellJob.Mud;
        double cactus = type == CellJob.Forest || soaked ? 0.0 : 1.2 * Ramp(t, 0.30, 0.40) * (1.0 - Ramp(dry, 0.20, 0.30));
        if (level == 2)
        {
            if (soaked) return Reeds;
            if (toWater < ReedsNear && dry >= 0.3) { dense = math.max(full, 0.5); return Reeds; }
            if (type == CellJob.Bare && (pick & 1u) != 0u) return Boulder;
            // Chile first: the puya (chagual) of central Chile, on the slopes that face the sun, in a mild climate neither wet nor
            // desert (research/2026-12-20-aspect-fog-waterlogging.md). With Aspect at 0 there is no sunny slope, and none grows.
            double puya = sun <= 0.0 || type == CellJob.Forest ? 0.0
                : 1.5 * Ramp(sun, 0.02, 0.10) * Ramp(t, 0.35, 0.45) * (1.0 - Ramp(t, 0.62, 0.72)) * Ramp(dry, 0.05, 0.15) * (1.0 - Ramp(dry, 0.40, 0.50));
            double spiny = cactus * Roll(pick, 1), leafy = 1.0 * Roll(pick, 2);
            if (puya * Roll(pick, 3) > math.max(spiny, leafy)) return Puya;
            return spiny > leafy ? Cactus : Shrub;
        }
        double near = 1.0 - Ramp(toWater, GalleryFull, GalleryEnd);
        double best = 1.5 * near * warm * Roll(pick, 0);
        byte kind = Riverside;
        double w = (Ramp(m, 0.35, 0.55) * warm + 0.05) * Roll(pick, 1);
        if (w > best) { best = w; kind = Broadleaf; }
        w = (1.0 - Ramp(t, 0.45, 0.60)) * math.max(0.0, 0.6 + 0.6 * stand) * Roll(pick, 2);
        if (w > best) { best = w; kind = Conifer; }
        w = 1.6 * Ramp(t, 0.38, 0.46) * Ramp(m, 0.20, 0.30) * (1.0 - Ramp(m, 0.75, 0.90) * (1.0 - Ramp(t, 0.62, 0.72))) * Ramp(-stand, 0.05, 0.35) * Roll(pick, 3);
        if (w > best) { best = w; kind = Palm; }
        w = cactus * Roll(pick, 4);
        if (w > best) { best = w; kind = Cactus; }
        if (type == CellJob.Scrub && level == 1 && 0.8 * Roll(pick, 0) > best) { best = 0.8; kind = Shrub; }
        if (kind == Riverside && type != CellJob.Forest) dense = math.max(full, (level == 0 ? 0.35 : 0.60) * near * warm); // a gallery in open land
        dense *= math.min(1.0, best / 0.25); // where nothing is at home, little grows
        return kind;
    }

    // Whether a thing of this radius whose middle is (dx, dy) away covers a pixel, all in units; middle: it lies inside the pixel.
    public static bool Covers(double dx, double dy, double radius, int pixel, out bool middle)
    {
        double half = 0.5 * pixel;
        middle = dx > -half && dx <= half && dy > -half && dy <= half;
        return middle || (radius >= Disc * pixel && dx * dx + dy * dy <= radius * radius);
    }
}
