using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

using Islands.PCG.Layout.Maps;

// H2m (PL-14): the land the river leaves. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5b.
//
// - Soil water, 0 to 1 on the planet grid: near fresh water (a river by its flow, an open lake) and
//   where the sediment is thick (deep soil keeps the water). Fertile says how much of it
//   is added to the moisture the biomes read. 0 = not computed, the same bits as before.
// - It is added after the climate, on what is shown. The rain that feeds the rivers and the
//   erosion never reads it (RiverClimate): more river would give more rain and more river.
// - A closed lake gives nothing, nor does its salt. Nor does it reach cold land: in the cold row of
//   BiomeTable more moisture means snow, not fields (the same limit as Aridity, D-PL16-2).
// - D-H2-9: fertile and rainy land are the same thing here. A field of its own when this goes to the
//   engine (crops, clay), not before.
public partial class NoiseLab
{
    const float SoilRiver = 500f;     // m³/s at which a river waters its banks half as much as a very large one. Not River from: that one only decides what is drawn
    const float SoilDepth = 0.015f;   // sediment that gives half of what deep soil gives (the one that halves the fine relief, BuryDepth)
    const float SoilOfSediment = 0.5f; // deep soil far from any river, against the bank of a very large one
    const float SoilMoisture = 0.6f;  // moisture at Fertile 1 where the soil water is 1 (0.25 = one column of BiomeTable)

    [SerializeField, Range(0f, 1f)] float fertile = 0f;

    float[] soilWater;   // per coarse cell, 0–1
    string soilKey;
    int soilLand, soilChanged; // of the view: land pixels, and those whose biome is another one

    bool FertileOn => fertile > 0f && RiversAvailable;

    void EnsureSoil()
    {
        EnsureRivers();
        if (soilWater != null && soilKey == riverFlowKey) return; // it has the heights, the climate and the erosion in it
        bool laid = ErosionOn && erosionSediment > 0f;
        var closedBytes = new byte[rivers.lakes];
        for (int k = 0; k < closedBytes.Length; k++) closedBytes[k] = rivers.closed[k] ? (byte)1 : (byte)0;
        using NativeArray<float> height = In(riverHeight), flow = In(rivers.flow), sediment = In(laid ? sedimentAt : System.Array.Empty<float>()), water = In(rivers.water), salt = In(rivers.salt);
        using NativeArray<int> lake = In(rivers.lake), body = In(seaBody ?? System.Array.Empty<int>()), dir = In(rivers.dir);
        using var closed = In(closedBytes);
        using var soil = new NativeArray<float>(RiverW * RiverH, Allocator.TempJob);
        Once(new SoilJob
        {
            height = height, flow = flow, sediment = sediment, water = water, salt = salt, lake = lake, body = body, dir = dir, closed = closed, soil = soil,
            w = RiverW, h = RiverH, threshold = threshold, cellFlow = CellFlow, river = SoilRiver, depth = SoilDepth, ofSediment = SoilOfSediment
        }, useBurst);
        soilWater = soil.ToArray();
        soilKey = riverFlowKey;
    }

    // A field of the planet grid on a w-wide grid of points whose first one is (x, y), as smooth as
    // the relief is.
    float[] ReadPlanet(float[] field, int w, int rows, float x, float y, float step, bool burst)
    {
        var result = new float[w * rows];
        var from = new NativeArray<float>(field, Allocator.TempJob);
        var to = new NativeArray<float>(result.Length, Allocator.TempJob);
        try
        {
            var job = new PlanetReadJob
            {
                field = from, result = to, w = w, gridW = RiverW, gridH = RiverH, originX = x, originY = y, step = step,
                perView = RiverPerView, period = PlanetPeriod, latitudeSpan = LatitudeSpan
            };
            if (burst) job.ScheduleParallel(rows, 8, default).Complete();
            else for (int r = 0; r < rows; r++) job.Execute(r);
            to.CopyTo(result);
        }
        finally { from.Dispose(); to.Dispose(); }
        return result;
    }

    // The moisture plus the soil water, as the biomes read it.
    float Watered(float moisture, float temperature, float soil) =>
        temperature >= AridityFrom ? Mathf.Clamp01(moisture + fertile * SoilMoisture * soil) : moisture;

    // The view, after its climate.
    void FertileView()
    {
        soilLand = soilChanged = 0;
        if (!FertileOn) return;
        EnsureSoil();
        float step = 1f / sampleN;
        var soil = ReadPlanet(soilWater, sampleN, sampleN, offset.x + 0.5f * step, offset.y + 0.5f * step, step, useBurst);
        for (int i = 0; i < moist.Length; i++)
        {
            if (values[i] < threshold) continue;
            float m = Watered(moist[i], temp[i], soil[i]);
            soilLand++;
            if (BiomeTable.Lookup(temp[i], m) != BiomeTable.Lookup(temp[i], moist[i])) soilChanged++;
            moist[i] = m;
        }
    }

    // The big pictures keep their climate without the soil water, so moving Fertile does not compute
    // it again. null = none.
    float[] BigSoil()
    {
        if (!FertileOn) return null;
        EnsureSoil();
        float step = (float)bigScale / bigW;
        return ReadPlanet(soilWater, bigW, bigH, bigOrigin.x + 0.5f * step, bigOrigin.y + 0.5f * step, step, useBurst);
    }

    // Picture Sediment: how thick the land the rivers left is, also at the bottom of a canyon, where
    // Worn only shows that the river took more than it left.
    const float SedimentMost = 0.1f; // height units at which the colour is full
    static readonly Color32 SedimentSome = Hex("D9A441"), SedimentFull = Hex("7A3E12");

    void BigSediment(Color32[] pixels, int n, int rows, float[] heights)
    {
        float step = (float)bigScale / n;
        bool laid = ErosionOn && erosionSediment > 0f;
        if (laid) EnsureErosion();
        var thick = laid ? ReadPlanet(sedimentAt, n, rows, bigOrigin.x + 0.5f * step, bigOrigin.y + 0.5f * step, step, useBurst) : null;
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = heights[i] < threshold ? PlainSea
                      : SedimentColour(thick == null ? 0f : thick[i]);
        BigShade(pixels, n, rows, heights, 1f);
        BigRivers(pixels, n, rows, heights);
    }

    static Color32 SedimentColour(float thick) => Ramp3(WornNone, SedimentSome, SedimentFull, Mathf.Sqrt(Mathf.Clamp01(thick / SedimentMost))); // √: the thin sheets show too

    void FertileSlider()
    {
        fertile = R2(Slider("Fertile", fertile, 0f, 1f, "0.00",
            "How much greener the land near fresh water and over deep sediment is: it adds to the moisture the biomes read. 0 = the biomes only know the rain. High = green banks across the desert, as the Nile, and old lake beds that are not like the land around them. It does not feed the rivers. Closed lakes leave salt and give nothing; frozen land does not change."));
    }

    string SoilSummary() => !FertileOn ? ""
        : $"fertile {F(fertile)}: the biome changes in {(soilLand > 0 ? 100f * soilChanged / soilLand : 0f):0.0}% of the view's {soilLand} land pixels";

    // Burst check, soil water: plain C# against Burst, and the same world pixels in a view moved a quarter.
    string SoilCheck()
    {
        if (!FertileOn) return "";
        EnsureSoil();
        int n = resolution, shift = n / 4, differ = 0, moved1 = 0, outside = 0;
        float step = 1f / n, x = offset.x + 0.5f * step, y = offset.y + 0.5f * step, worst = 0f;
        var a = ReadPlanet(soilWater, n, n, x, y, step, false);
        var b = ReadPlanet(soilWater, n, n, x, y, step, true);
        var there = ReadPlanet(soilWater, n, n, offset.x + (float)shift / n + 0.5f * step, y, step, true);
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) differ++;
            if (!(b[i] >= 0f && b[i] <= 1f)) outside++;
            if (i % n < shift) continue;
            float d = Mathf.Abs(b[i] - there[i - shift]);
            worst = Mathf.Max(worst, d);
            if (d > 1e-4f) moved1++;
        }
        return $"\nsoil water: Burst against C# {differ} of {a.Length} differ, outside 0–1 {outside}; moved a quarter: {moved1} change, max |Δ| {worst:G3}; {SoilSummary()}";
    }
}

// H2m: a field of the planet grid at the points of a finer one, with the cubic B-spline of the relief
// (ErosionApplyJob), so that the soil and the valley it lies in have the same shape. One row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct PlanetReadJob : IJobFor
{
    [ReadOnly] public NativeArray<float> field;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    public int w, gridW, gridH, perView;
    public float originX, originY, step, period, latitudeSpan;

    public void Execute(int y)
    {
        double gy = (originY + y * (double)step + latitudeSpan) * perView - 0.5;
        int y0 = (int)math.floor(gy);
        double4 wY = ErosionApplyJob.Weights(gy - y0);
        for (int x = 0; x < w; x++)
        {
            double wx = originX + x * (double)step;
            double gx = (wx - period * math.floor(wx / period)) * perView - 0.5;
            int x0 = (int)math.floor(gx);
            result[y * w + x] = (float)ErosionApplyJob.Read(field, gridW, gridH, x0, y0, ErosionApplyJob.Weights(gx - x0), wY);
        }
    }
}
