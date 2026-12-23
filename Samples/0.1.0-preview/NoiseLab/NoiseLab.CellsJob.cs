using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// PL-14, step 1: what each cell of a close picture is (see NoiseLab.Cells). One row per index. Only + − × ÷ and √, in double,
// so that Burst and plain C# give the same bits.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct CellJob : IJobFor
{
    [ReadOnly] public NativeArray<float> smooth;                // the ground before the relief of Ground: `wide` across, `margin` pixels more on each side
    [ReadOnly] public NativeArray<float> height, temp, moist;   // of the picture, n across
    [ReadOnly] public NativeArray<float> near, shore, inside;   // pixels to the nearest water, to the sea, and from water to land
    [ReadOnly] public NativeArray<float> sand;                  // from 0.5 on there is sand; one value = none
    [ReadOnly] public NativeArray<float> drain;                 // the level of the water each cell of the gullies drains to; one value = unknown
    [ReadOnly] public NativeArray<byte> kind;                   // Land, Sea, River or Lake
    [ReadOnly] public NativeArray<byte> bed;                    // step 2, of RiverBedJob, `wide` across as smooth: what the rivers make of each pixel; one value = no river
    [ReadOnly] public NativeArray<float> bedWhite;              // R2: 0 to 1, broken water; one value = none, the colours of before
    [ReadOnly] public NativeArray<float> bedDepth, bedLevee;    // metres of its water (a bar: under 0), and of its levee
    [ReadOnly] public NativeArray<byte> table, cover;           // the biome of each band of temperature and moisture; the type each biome is covered with
    [ReadOnly] public NativeArray<float> density;               // how much of a biome is covered
    [ReadOnly] public NativeArray<Color32> biomeColour, typeColour;
    [ReadOnly] public NativeArray<float> typeShare;             // how much of its own colour a type takes; the rest is its biome's
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> types;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<Color32> pixels;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> depths;   // metres of water; a bar of a river: under 0, its height
    [NativeDisableParallelForRestriction] public NativeArray<int> probe;
    // Step 4 (NoiseLab.Cover): the candidates of every level, as CoverPointsJob made them, and per level four numbers: where it
    // starts, its cells across, and its first cell. One value each = no cover.
    [ReadOnly] public NativeArray<double> pointX, pointY, pointNeed;
    [ReadOnly] public NativeArray<float> pointSize, pointStand;
    [ReadOnly] public NativeArray<uint> pointPick;
    [ReadOnly] public NativeArray<int> pointLevel;
    [ReadOnly] public NativeArray<Color32> kindColour;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> things;     // CoverRule: kind, level and middle; 0 = nothing
    public int levels;                       // how many levels of things this picture shows; 0 = none
    public double coverBy;                   // twice Cover: 1 = the densities of CoverRule
    public bool paintThings;                 // false: the colours stay the ground's (the signs draw the things)
    // Aspect (NoiseLab.Aspect): per row of the picture, 0.85 times the tangent of its latitude, north positive; and how much of the
    // sun's excess over flat ground is taken. 0 = none: the same bits as before.
    [ReadOnly] public NativeArray<double> sunTan;
    public double aspectBy;
    // Fog (NoiseLab.Cells): per pixel, which way the cold sea lies and how much fog it could give (the length), from the planet;
    // per row, the top of the cloud deck in metres; and twice the control. One value, or 0 = none: the same bits as before.
    [ReadOnly] public NativeArray<float> fogX, fogY;
    [ReadOnly] public NativeArray<double> fogTop;
    public double fogBy;
    public double soakBy;                    // Waterlogging (NoiseLab.Cells): twice the control; 0 = none, the same bits as before
    // Read (NoiseLab.Read): what the rules read at each pixel, to show it: Facts numbers per pixel. One value = not kept. Nothing reads them here.
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> facts;
    public const int Facts = 7, FactTemp = 0, FactMoist = 1, FactSun = 2, FactFog = 3, FactSlope = 4, FactToWater = 5, FactOver = 6;
    public int n, wide, margin, pixel;       // pixel: units in one
    public int drainW, drainX, drainY;       // the patch of the gullies: cells across; units from the middle of its first cell to the corner of the picture
    public double originX, originY;          // the corner of the picture, in units
    public double metres, tall;              // metres in a unit, and in one unit of height
    public float sea;
    public uint seed;

    public const byte Land = 0, Sea = 1, River = 2, Lake = 3;
    public const byte Deep = 0, Shallow = 1, Sand = 2, Gravel = 3, Mud = 4, Marsh = 5, Bare = 6, Grass = 7, Scrub = 8, Forest = 9, Rock = 10, Snow = 11, Bog = 12;
    public const int Types = 13;

    const int FineUnits = 1024;              // units in a cell of the gullies
    // All of these are ours, set on the prototype (research/2026-12-17-detail-at-walking-scale.md); slopes are rise over run.
    const double DeepFrom = 2.0;             // metres of water
    const double BedSlope = 0.15;            // of a lake, an arm, a stream or a mouth from its shore: step 2 gave a bed to the rivers only
    const double FlatDeep = 1.0, FlatBar = 0.3; // metres of water over the flats of a wide mouth, and over a bar of the river under them (ours)
    const double DarkFrom = 20.0;            // metres of water from which it is as dark as it gets
    const double LeveeFull = 2.0, LeveeTint = 0.35; // metres of levee that show in full; and how much, towards the colour of dry grass
    const double WetTop = 15.0;              // metres over the water it drains to at which the land is no wetter than its climate (Rennó's upper class)
    const double WetGain = 0.3;              // of the moisture a cell lacks, at the level of the water
    const double WetFrom = 0.10, WetFull = 0.25; // moisture of the climate under which low land gains nothing, and from which it gains in full: in a desert the small water is dry
    const double MoistNoise = 0.10, TempNoise = 0.04;
    const double MarshTop = 2.0, MarshSlope = 0.0105, MarshMoist = 0.5, MarshTemp = 0.25; // 0.6°
    const double MudNear = 8.0, MudWander = 6.0, MudTop = 3.0, MudMoist = 0.3;            // metres from the water
    public const double GravelSlope = 0.0875, RockSlope = 0.1228, SlopeWander = 0.0175; // public: RoofJob reads rock as this does          // 5°, 7° and 1°: the land is gentle (99 % of a mountain under 11°)
    const double DryBank = 10.0;             // metres of stones beside the water of dry land
    const double Beach = 25.0, BeachWander = 15.0, BeachTop = 2.0, BeachTemp = 0.25;      // metres from the sea, and over it
    const double Thin = 0.25, Thinner = 0.55, Thinnest = 0.78;                            // over the density of a biome: forest to scrub, to grass, to bare
    const double Tone = 0.07;                // of the colour, by the noise
    // Aspect, all ours (research/2026-12-20-aspect-fog-waterlogging.md): the most the sun of a slope counts, over or under flat
    // ground's; the moisture a slope loses and the temperature it gains per unit of it (0.2 of 0.4 = 0.08, some 3 °C on our scale).
    const double SunMost = 0.4, SunDries = 0.6, SunWarms = 0.2;
    // Fog, ours on read numbers (the same note): the deck is 200 m thick under its top (Garreaud et al. 2008); with its edges, the
    // land from 400 m under the top to 150 m over it. Flat ground gets 0.35 of what a slope that faces the sea gets. In full it
    // gives 0.45 of the moisture a place lacks: on this table of biomes, a warm desert turns to forest in patches (Fray Jorge). What
    // the planet gives fades from the coast over a cell of its grid, 39 km; twice that counts, so the first 20 km have it all.
    const double FogUnder = 400.0, FogFull = 200.0, FogOver = 150.0, FogFlat = 0.35, FogGain = 0.45, FogNear = 2.0;
    // Waterlogging, all ours but where said (the same note). The bog that lives on rain: a wet and cool climate (PeatStash: the
    // warmest month under 14.5 °C and rain over 2.1 times the evaporation; read here as moisture from 0.60–0.75 and t under
    // 0.36–0.44, over 0.08–0.14), on land the flatter the less it rains (2° at the dry end, Zoige; 5° at the wet one, where our
    // gravel starts), and where the ground drains badly: a noise of 2.4 km and 610 m, as the drainage of Dwarf Fortress.
    const double BogFrom = 0.60, BogFull = 0.75, BogCold = 0.08, BogCool = 0.14, BogMild = 0.36, BogWarm = 0.44;
    const double BogFlat = 0.035, BogSteeper = 0.05, BogWettest = 0.95, BogOver = 0.5;
    // The wet meadow that lives on the water of the ground in a dry and cool climate (bofedal, vega, mallín): the floor of a
    // valley, up to 6° along it. Where there is a stream, under 1.5 m over it and within 15 to 60 m of it (Squeo et al. 2006:
    // tens of metres wide). Dry land has few streams, so also a hollow: ground 0.3 m or more under the mean of four points 76 m
    // away, measured on two windows of high dry land, where that is one twentieth of the land (mallines: 3.5 % of theirs).
    const double MeadowDry = 0.30, MeadowCool = 0.45, MeadowTop = 1.5, MeadowNear = 15.0, MeadowWider = 45.0, MeadowSlope = 0.105, MeadowHollow = 0.3;

    public void Execute(int y)
    {
        if (y == 0) BurstProbe.Check(probe);
        double py = originY + pixel * (y + 0.5), size = pixel * metres, perRun = tall / (2.0 * size);
        for (int x = 0; x < n; x++)
        {
            int i = y * n + x;
            double px = originX + pixel * (x + 0.5), h = height[i];
            // The noise that moves the edges: waves of 610, 153 and 76 m, fixed to the world. None shorter: at 4.9 km a pixel is 9.5 m.
            double wander = 0.5 * GroundDetailJob.Wave(px, py, 10, seed) + 0.3 * GroundDetailJob.Wave(px, py, 8, seed + 1u) + 0.2 * GroundDetailJob.Wave(px, py, 7, seed + 2u);
            byte k = kind[i], type;
            int biome = 0, e = (y + margin) * wide + x + margin;
            byte made = bed.Length > 1 ? bed[e] : RiverBedJob.None;
            double deep = 0.0, levee = 0.0, t = 0.0, m = 0.0, dry = 0.0, toWater = 0.0, sun = 0.0, fog = 0.0, slope = 0.0, over = 0.0;
            if (k != Land)
            {
                // The sea by its bed; a river by its own (step 2); a lake by how far its shore is; and the water drawn beside a river
                // (a wide mouth, a stream) is shallow: flats, with the river's channel through them.
                deep = k == Sea ? ((double)sea - h) * tall : k == Lake ? inside[i] * size * BedSlope
                     : made == RiverBedJob.Water || made == RiverBedJob.Pond ? bedDepth[e] : made == RiverBedJob.Bar ? FlatBar : math.min(FlatDeep, inside[i] * size * BedSlope);
                type = deep > DeepFrom ? Deep : Shallow;
            }
            else
            {
                if (bed.Length > 1) levee = bedLevee[e];
                double gx = ((double)smooth[e + 1] - smooth[e - 1]) * perRun, gy = ((double)smooth[e + wide] - smooth[e - wide]) * perRun;
                slope = math.sqrt(gx * gx + gy * gy);
                over = Over(x, y, h) + levee;
                toWater = near[i] * size;
                dry = moist[i];
                // The noon sun of the equinox on this slope over the same sun on flat ground: (1 + rise to the north × tan latitude)
                // / the length of the normal. A slope that faces the equator is drier and warmer; one that faces the pole, wetter and cooler.
                if (aspectBy > 0.0)
                {
                    sun = math.clamp(aspectBy * ((1.0 + gy * sunTan[y]) / math.sqrt(1.0 + gx * gx + gy * gy) - 1.0), -SunMost, SunMost);
                    dry = math.clamp(dry - SunDries * sun, 0.0, 1.0);
                }
                double wet = math.clamp(1.0 - over / WetTop, 0.0, 1.0);
                double fogWet = 0.0;
                fog = 0.0;
                if (fogBy > 0.0 && fogX.Length > 1)
                {
                    double fx = fogX[i], fy = fogY[i], could = math.sqrt(fx * fx + fy * fy);
                    if (could > 0.0)
                    {
                        double top = fogTop[y], high = ((double)h - sea) * tall;
                        double band = CoverRule.Ramp(high, top - FogUnder, top - FogFull) * (1.0 - CoverRule.Ramp(high, top, top + FogOver));
                        double facing = slope > 0.0 ? math.clamp(FogFlat - (1.0 - FogFlat) * (gx * fx + gy * fy) / (slope * could), 0.0, 1.0) : FogFlat;
                        fog = math.min(1.0, band * facing * math.min(1.0, FogNear * could) * fogBy);
                        fogWet = FogGain * fog * (1.0 - dry);
                    }
                }
                m = math.clamp(dry + WetGain * wet * (1.0 - dry) * CoverRule.Ramp(dry, WetFrom, WetFull) + fogWet + MoistNoise * wander, 0.0, 0.999);
                t = math.clamp(temp[i] + SunWarms * sun + TempNoise * GroundDetailJob.Wave(px, py, 11, seed + 3u), 0.0, 0.999);
                biome = table[(int)(t * 4.0) * 4 + (int)(m * 4.0)];
                type = cover[biome];
                // Clearings: the less a biome is covered, the more of it is open.
                double open = 0.5 + 0.5 * (0.6 * GroundDetailJob.Wave(px, py, 9, seed + 4u) + 0.4 * GroundDetailJob.Wave(px, py, 7, seed + 5u)) - density[biome];
                if (type == Forest && open > Thin) type = Scrub;
                if (type == Scrub && open > Thinner) type = Grass;
                if (type == Grass && open > Thinnest) type = Bare;
                if (soakBy > 0.0 && (type == Bare || type == Grass || type == Scrub || type == Forest))
                {
                    double drains = 0.5 + 0.5 * (0.7 * GroundDetailJob.Wave(px, py, 12, seed + 6u) + 0.3 * GroundDetailJob.Wave(px, py, 10, seed + 7u)); // 0 = well
                    double steepest = BogFlat + BogSteeper * CoverRule.Ramp(dry, BogFull, BogWettest);
                    double bog = CoverRule.Ramp(dry, BogFrom, BogFull) * CoverRule.Ramp(t, BogCold, BogCool) * (1.0 - CoverRule.Ramp(t, BogMild, BogWarm))
                               * (1.0 - CoverRule.Ramp(slope, 0.6 * steepest, steepest));
                    if (bog * (0.1 + 1.4 * drains) * soakBy > BogOver) type = Bog; // the noise stays within 0.25–0.75: the better drained third keeps its forest
                    else if (dry < MeadowDry && t < MeadowCool && slope < MeadowSlope)
                    {
                        int far = margin * wide; // the reach of the cells, 76 m, whatever the pixel
                        double hollow = (0.25 * ((double)smooth[e + margin] + smooth[e - margin] + smooth[e + far] + smooth[e - far]) - smooth[e]) * tall;
                        if (hollow * soakBy > MeadowHollow * (1.5 - drains)
                            || (over < MeadowTop && toWater < (MeadowNear + MeadowWider * drains) * math.min(1.0, soakBy))) type = Marsh;
                    }
                }
                if (over < MarshTop && slope < MarshSlope && dry >= MarshMoist && t >= MarshTemp && wander > -0.2) type = Marsh;
                if (toWater < MudNear + MudWander * wander && over < MudTop && dry >= MudMoist) type = Mud;
                if (made == RiverBedJob.Soaked) type = dry >= MudMoist ? Marsh : Bare; // an old course, an old oxbow: wet ground, where the land is not dry
                if (slope > GravelSlope + SlopeWander * wander) type = t < 0.25 && m >= 0.5 ? Snow : Gravel; // under the snow line the scree is white too
                if (slope > RockSlope + SlopeWander * wander) type = Rock;
                if (toWater < DryBank + MudWander * wander && dry < MudMoist) type = Gravel;
                if (sand.Length > 1 && sand[i] >= 0.5f) type = Sand;
                if (shore[i] * size < Beach + BeachWander * wander && (h - sea) * tall < BeachTop && temp[i] >= BeachTemp) type = Sand;
                if (made == RiverBedJob.Bar && k == Land) { type = Sand; deep = bedDepth[e]; } // dry inside the banks of a river
            }
            types[i] = type;
            depths[i] = (float)deep;
            if (facts.Length > 1)
            {
                int f = i * Facts;
                facts[f + FactTemp] = (float)t;
                facts[f + FactMoist] = (float)m;
                facts[f + FactSun] = (float)sun;
                facts[f + FactFog] = (float)fog;
                facts[f + FactSlope] = (float)slope;
                facts[f + FactToWater] = (float)toWater;
                facts[f + FactOver] = (float)math.min(over, 1e9);
            }
            if (k != Land)
            {
                // All water, paler the shallower: the root of its depth, so that the first metres show most.
                double dark = math.sqrt(math.clamp(deep / DarkFrom, 0.0, 1.0));
                var water = new Color32(Mix(0x6C, 0x1E, dark, 1.0, 0, 0.0), Mix(0xAE, 0x46, dark, 1.0, 0, 0.0), Mix(0xD2, 0x7C, dark, 1.0, 0, 0.0), 255);
                double foam = bedWhite.Length > 1 && made == RiverBedJob.Water ? bedWhite[e] : 0.0;
                if (foam >= RiverBedJob.Stone) // R2b: a rock that stands out of a rapid
                {
                    double lit = 1.0 + 0.25 * GroundDetailJob.Wave(px, py, 3, seed + 9u);
                    Color32 stone = kindColour[CoverRule.Boulder];
                    pixels[i] = new Color32(Mix(0, stone.r, 1.0, lit), Mix(0, stone.g, 1.0, lit), Mix(0, stone.b, 1.0, lit), 255);
                    things[i] = CoverRule.Boulder; // of the largest level: it blocks the way
                    continue;
                }
                if (foam > 0.0) // in patches some 5 and 10 m long, fixed to the world
                {
                    double patch = 0.5 + 0.5 * (0.6 * GroundDetailJob.Wave(px, py, 4, seed + 8u) + 0.4 * GroundDetailJob.Wave(px, py, 3, seed + 9u));
                    double by = 0.9 * foam * CoverRule.Ramp(patch + 0.35 * foam, 0.5, 0.85);
                    water = new Color32(Mix(water.r, 0xF4, by, 1.0), Mix(water.g, 0xFA, by, 1.0), Mix(water.b, 0xFC, by, 1.0), 255);
                }
                pixels[i] = water;
                things[i] = CoverRule.None;
                continue;
            }
            Color32 own = typeColour[type], of = biomeColour[biome];
            double share = typeShare[type], tone = 1.0 + Tone * wander;
            // A levee is drier and paler than the plain behind it; not where it is sand, stone or snow.
            double pale = type == Sand || type == Gravel || type == Rock || type == Snow ? 0.0 : LeveeTint * math.min(1.0, levee / LeveeFull);
            var colour = new Color32(Mix(of.r, own.r, share, tone, 0xB8, pale), Mix(of.g, own.g, share, tone, 0xC8, pale), Mix(of.b, own.b, share, tone, 0x78, pale), 255);
            things[i] = levels > 0 ? Thing(px, py, type, t, m, dry, toWater, sun, fog, ref colour) : CoverRule.None;
            pixels[i] = colour;
        }
    }

    // Step 4: what stands on this pixel of land, the largest first, and its colour over the ground's. The four nearest candidates
    // of each level are asked: none reaches farther than 0.65 of its cell.
    byte Thing(double px, double py, byte type, double t, double m, double dry, double toWater, double sun, double fog, ref Color32 colour)
    {
        if (type == Sand) return CoverRule.None;
        for (int level = 0; level < levels; level++)
        {
            int cell = 1 << (CoverPointsJob.LargestShift - level), first = pointLevel[4 * level], across = pointLevel[4 * level + 1];
            int i0 = (int)math.floor(px / cell - 0.5) - pointLevel[4 * level + 2], j0 = (int)math.floor(py / cell - 0.5) - pointLevel[4 * level + 3];
            for (int c = 0; c < 4; c++)
            {
                int at = first + (j0 + (c >> 1)) * across + i0 + (c & 1);
                // A band of tillandsia: across the wind of the fog, which comes from the west, and a little oblique (one in eight).
                bool band = (((long)math.floor(pointX[at]) + ((long)math.floor(pointY[at]) >> 3)) & (CoverRule.BandEvery - 1)) < CoverRule.BandWide;
                byte kind = CoverRule.Kind(type, level, t, m, dry, toWater, sun, fog, band, pointStand[at], pointPick[at], out double dense);
                if (pointNeed[at] >= dense * coverBy) continue;
                double grown = pointSize[at], radius = 0.5 * CoverRule.Across(kind, level, grown) / metres, dx = px - pointX[at], dy = py - pointY[at];
                if (!CoverRule.Covers(dx, dy, radius, pixel, out bool middle)) continue;
                if (paintThings)
                {
                    // Lit from the upper left, as the relief; a thing of one pixel lets the ground through.
                    double side = radius >= 0.75 * pixel ? (dx - dy) / radius : 0.0, lit = (side < -0.4 ? 1.18 : side > 0.6 ? 0.85 : 1.0) * (0.92 + 0.16 * grown);
                    double by = radius >= 0.75 * pixel ? 0.9 : 0.6;
                    Color32 own = kindColour[kind];
                    colour = new Color32(Mix(colour.r, own.r, by, lit), Mix(colour.g, own.g, by, lit), Mix(colour.b, own.b, by, lit), 255);
                }
                return (byte)(kind | level << CoverRule.LevelShift | (middle ? CoverRule.Middle : 0));
            }
        }
        return CoverRule.None;
    }

    // from, with `by` of it replaced by `to` lit by `lit`.
    static byte Mix(byte from, byte to, double by, double lit) => (byte)math.clamp(from + (math.min(255.0, to * lit) - from) * by + 0.5, 0.0, 255.0);

    static byte Mix(byte from, byte to, double share, double tone, byte towards, double by)
    {
        double c = (from + (to - (double)from) * share) * tone;
        return (byte)math.clamp(c + (towards - c) * by + 0.5, 0.0, 255.0);
    }

    // Metres over the water this point drains to: its level is read between the middles of four cells of the gullies.
    double Over(int x, int y, double h)
    {
        if (drain.Length <= 1) return 1e9;
        int u = 2 * drainX + pixel * (2 * x + 1), v = 2 * drainY + pixel * (2 * y + 1); // half units from the middle of the first cell
        int x0 = u / (2 * FineUnits), y0 = v / (2 * FineUnits), at = y0 * drainW + x0;
        double fx = (u - x0 * 2 * FineUnits) / (2.0 * FineUnits), fy = (v - y0 * 2 * FineUnits) / (2.0 * FineUnits);
        double low = drain[at] + fx * ((double)drain[at + 1] - drain[at]), high = drain[at + drainW] + fx * ((double)drain[at + drainW + 1] - drain[at + drainW]);
        return math.max(0.0, (h - (low + fy * (high - low))) * tall);
    }
}

// How far each pixel is from the nearest one of a kind, in pixels, exactly (Felzenszwalb and Huttenlocher 2012, as CoastDistance):
// first down each column (one per index, squared distances), then along each row (one per index, their root). A line is worked
// out in the job's own memory, so that the lines run side by side.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct DistanceJob : IJobFor
{
    [ReadOnly] public NativeArray<byte> kind;   // as CellJob
    [NativeDisableParallelForRestriction] public NativeArray<float> grid;                // w × h: the squares, after the columns
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;   // n × rows, the middle: `margin` pixels in from each side, and no farther than that
    public int w, h, n, rows, margin;
    public byte to;
    public bool along;                          // false: the columns, first; true: the rows

    public const byte ToWater = 0, ToSea = 1, ToLand = 2;
    const double Far = 1e20;

    bool There(byte k) => to == ToWater ? k != CellJob.Land : to == ToSea ? k == CellJob.Sea : k == CellJob.Land;

    public void Execute(int line)
    {
        if (along && (line < margin || line >= margin + rows)) return;
        int n = along ? w : h, stride = along ? 1 : w, start = along ? line * w : line;
        var f = new NativeArray<double>(n, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        var z = new NativeArray<double>(n + 1, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        var v = new NativeArray<int>(n, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        for (int q = 0; q < n; q++) f[q] = along ? grid[start + q] : There(kind[start + q * stride]) ? 0.0 : Far;
        int k = 0;
        v[0] = 0;
        z[0] = double.NegativeInfinity;
        z[1] = double.PositiveInfinity;
        for (int q = 1; q < n; q++)
        {
            double s = Cross(f, q, v[k]);
            while (s <= z[k]) { k--; s = Cross(f, q, v[k]); }
            k++;
            v[k] = q;
            z[k] = s;
            z[k + 1] = double.PositiveInfinity;
        }
        k = 0;
        for (int q = 0; q < n; q++)
        {
            while (z[k + 1] < q) k++;
            double d = q - v[k], square = d * d + f[v[k]];
            if (!along) grid[start + q * stride] = (float)square;
            else if (q >= margin && q < margin + this.n) result[(line - margin) * this.n + q - margin] = (float)math.min((double)margin, math.sqrt(square));
        }
        f.Dispose();
        z.Dispose();
        v.Dispose();
    }

    // Where the parabolas rooted at q and p cross.
    static double Cross(NativeArray<double> f, int q, int p) => ((f[q] + (double)q * q) - (f[p] + (double)p * p)) / (2.0 * q - 2.0 * p);
}
