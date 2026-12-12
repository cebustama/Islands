using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

using static Islands.Noise;

// H2a (PL-14): the relief has an age. Design and decisions:
// Documentation~/planning/active/NoiseLab_H2_Startup.md; sources:
// Documentation~/research/2026-12-12-erosion-state-of-the-art.md.
//
// - The rivers of H1 wear the land down on the planet grid (RiverW × RiverH). Each step: fill the
//   hollows, choose where each cell drains, add up the water, and lower every cell toward the one
//   it drains to (stream power law with n = 1, solved implicitly from the coast upward, so it is
//   stable with long steps): h = (h + F · h_down) / (1 + F), F = time · rock · water^m / distance.
// - What the maps get is not the new relief but the share of its height above the sea that each
//   coarse cell keeps (0–1), smoothly interpolated. So the fine noise stays, no point ever rises,
//   no land goes under the sea, and the coast (and with it the ocean) does not move.
// - The sea level, the cuts of the bands and the rank of a height are measured on the uneroded
//   relief (D-H2-7): measured again, worn mountains would still be "the top 8 %".
// - The rain that erodes is the one of the uneroded relief. What is shown (climate, biomes,
//   rivers, lakes) is computed again on the eroded one, once: no loop between the two.
// - Age only picks a moment of one run: the run keeps a copy every ErosionKeyEvery steps and Age
//   interpolates, so moving it costs no new erosion and the rivers do not jump with the step.
public partial class NoiseLab
{
    const int ErosionSteps = 16, ErosionKeyEvery = 2, ErosionKeys = ErosionSteps / ErosionKeyEvery + 1;
    const float ErosionStrength = 40f;        // Σ F at Age 1 of a cell with ErosionFlow on normal rock: how many cells a valley head moves back. Chosen by eye, not calibrated
    const float ErosionFlow = 1000f;          // m³/s at which the water term is 1 (whatever Canyons says)
    const float ErosionWeathering = 0.05f;    // per step: how much a cell above the mean of its neighbours comes down to it (no knife ridges)

    const float WanderDefault = 0.7f, CanyonsDefault = 0.5f, RockDefault = 0.5f, LayersDefault = 0f;
    [SerializeField, Range(0f, 1f)] float erosionAge;                        // 0 = off: the same bits as before H2a
    [SerializeField, Range(0f, 1f)] float erosionWander = WanderDefault;     // 0 = always the steepest of 8 directions
    [SerializeField, Range(0f, 1f)] float erosionCanyons = CanyonsDefault;   // the exponent of the water, 0.125 to 1
    [SerializeField, Range(0f, 1f)] float erosionRock = RockDefault;         // contrast between hard and soft regions
    [SerializeField, Range(0f, 1f)] float erosionLayers = LayersDefault;     // hard and soft beds by height

    float[] baseHeight, baseTemp, baseRain;   // per coarse cell, before the erosion
    string baseHeightKey, baseClimateKey, erosionRunKey, erosionKeepKey;
    float[][] erosionFrames;                  // heights above the sea at each kept moment
    float[] erosionKeep;                      // share of its height each coarse cell keeps at this Age
    float erosionMs, erosionApplyMs;
    int erosionState;

    bool ErosionOn => erosionAge > 0f && RiversAvailable;

    // Wander belongs to the erosion: at Age 0 the rivers are the ones of H1.
    float RiverWander => ErosionOn ? erosionWander : 0f;

    string ErosionCode() => $"{F(erosionAge)},{F(erosionWander)},{F(erosionCanyons)},{F(erosionRock)},{F(erosionLayers)}";

    bool ErosionIsDefault => erosionAge == 0f && erosionWander == WanderDefault && erosionCanyons == CanyonsDefault &&
                             erosionRock == RockDefault && erosionLayers == LayersDefault;

    void ResetErosion()
    {
        erosionAge = 0f;
        erosionWander = WanderDefault;
        erosionCanyons = CanyonsDefault;
        erosionRock = RockDefault;
        erosionLayers = LayersDefault;
        erosionHeld = false;
    }

    string BaseClimateKey() => $"{HeightKey()}|{F(threshold)}|{ClimateKey(false)}|{islandRule}";

    // What the eroded heights depend on besides HeightKey; "" when there is no erosion.
    string ErosionKey() => ErosionOn ? $"|er{ErosionCode()}|{F(evaporation)}|{BaseClimateKey()}" : "";

    // The uneroded planet: heights and climate on the coarse grid.
    void EnsureBase()
    {
        string heightKey = HeightKey();
        if (baseHeight == null || baseHeightKey != heightKey)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            baseHeight = RiverHeights(0f, -LatitudeSpan, RiverW, RiverH, 1f / RiverPerView);
            baseHeightKey = heightKey;
            riverHeightMs = (float)watch.Elapsed.TotalMilliseconds;
        }
        string climateKey = BaseClimateKey();
        if (baseRain == null || baseClimateKey != climateKey)
        {
            var watch = System.Diagnostics.Stopwatch.StartNew();
            RiverClimate(baseHeight, ref baseTemp, ref baseRain);
            baseClimateKey = climateKey;
            riverClimateMs = (float)watch.Elapsed.TotalMilliseconds;
        }
    }

    void EnsureErosion()
    {
        EnsureBase();
        string runKey = $"{baseClimateKey}|{F(evaporation)}|{F(erosionWander)}|{F(erosionCanyons)}|{F(erosionRock)}|{F(erosionLayers)}";
        if (erosionFrames == null || erosionRunKey != runKey)
        {
            erosionFrames = Erode(useBurst);
            erosionRunKey = runKey;
            erosionKeepKey = null;
        }
        string keepKey = $"{runKey}|{F(erosionAge)}";
        if (erosionKeep == null || erosionKeepKey != keepKey)
        {
            erosionKeep = KeepAt(erosionFrames, erosionAge);
            erosionKeepKey = keepKey;
        }
    }

    // The whole run: the heights above the sea at each kept moment (0 = before).
    float[][] Erode(bool burst)
    {
        int cells = RiverW * RiverH, landCount = 0;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        float[] noise = new float[cells];
        int keepState = burstState;
        SampleInto(noise, new NoiseField(NoiseType.SimplexPerlinOnSimplex, 1f, 4, 2, 0.5f), seed + 9 * 7919, RiverW, RiverH,
                   0.5f / RiverPerView, -LatitudeSpan + 0.5f / RiverPerView, 1f / RiverPerView);
        burstState = keepState;
        var height = new NativeArray<float>(cells, Allocator.TempJob);
        var land = new NativeArray<byte>(cells, Allocator.TempJob);
        var rock = new NativeArray<float>(noise, Allocator.TempJob);
        var soft = new NativeArray<float>(cells, Allocator.TempJob);
        for (int i = 0; i < cells; i++)
        {
            soft[i] = Mathf.Exp(-9f * erosionRock * noise[i]); // where the noise is high the rock is hard
            if (baseHeight[i] < threshold) continue;
            land[i] = 1;
            height[i] = baseHeight[i] - threshold;
            landCount++;
        }
        var rain = new NativeArray<float>(Runoff(baseHeight, baseTemp, baseRain), Allocator.TempJob);
        var filled = new NativeArray<float>(cells, Allocator.TempJob);
        var flow = new NativeArray<float>(cells, Allocator.TempJob);
        var dir = new NativeArray<int>(cells, Allocator.TempJob);
        var order = new NativeArray<int>(Mathf.Max(landCount, 1), Allocator.TempJob);
        var next = new NativeArray<float>(cells, Allocator.TempJob);
        var frames = new NativeArray<float>(cells * ErosionKeys, Allocator.TempJob);
        var probe = new NativeArray<int>(1, Allocator.TempJob);
        try
        {
            var job = new ErosionJob
            {
                height = height, next = next, land = land, runoff = rain, rock = rock, soft = soft, filled = filled, flow = flow, dir = dir, order = order,
                frames = frames, probe = probe, w = RiverW, h = RiverH, landCount = landCount, steps = ErosionSteps, every = ErosionKeyEvery,
                epsilon = RiverEpsilon, wander = erosionWander, salt = (uint)seed, canyons = erosionCanyons, layers = erosionLayers,
                weathering = ErosionWeathering, time = ErosionStrength / ErosionSteps, flowScale = CellFlow / ErosionFlow
            };
            if (burst) job.Schedule().Complete(); else job.Execute();
            erosionState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                         : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
            var result = new float[ErosionKeys][];
            for (int k = 0; k < ErosionKeys; k++) result[k] = frames.GetSubArray(k * cells, cells).ToArray();
            erosionMs = (float)watch.Elapsed.TotalMilliseconds;
            return result;
        }
        finally
        {
            height.Dispose(); next.Dispose(); land.Dispose(); rock.Dispose(); soft.Dispose(); rain.Dispose(); filled.Dispose();
            flow.Dispose(); dir.Dispose(); order.Dispose(); frames.Dispose(); probe.Dispose();
        }
    }

    // The share of its height above the sea each cell keeps at an age. A sea cell takes the mean
    // of the land around it, so the land the fine height has there follows its neighbours.
    static float[] KeepAt(float[][] frames, float age)
    {
        int cells = RiverW * RiverH;
        float t = Mathf.Clamp01(age) * (ErosionKeys - 1);
        int k = Mathf.Min((int)t, ErosionKeys - 2);
        float[] before = frames[0], a = frames[k], b = frames[k + 1];
        t -= k;
        var keep = new float[cells];
        for (int i = 0; i < cells; i++)
            keep[i] = before[i] > 1e-6f ? Mathf.Clamp01((a[i] + (b[i] - a[i]) * t) / before[i]) : -1f;
        for (int i = 0; i < cells; i++)
        {
            if (before[i] > 1e-6f) continue;
            float sum = 0f;
            int count = 0;
            for (int d = 0; d < 8; d++)
            {
                int c = RiverFlowJob.Neighbour(i % RiverW, i / RiverW, d, RiverW, RiverH, true);
                if (c < 0 || before[c] <= 1e-6f) continue;
                sum += keep[c];
                count++;
            }
            keep[i] = count > 0 ? -2f - sum / count : -1f; // marked, so it does not count as land for the next ones
        }
        for (int i = 0; i < cells; i++) if (keep[i] < 0f) keep[i] = keep[i] <= -2f ? -2f - keep[i] : 1f;
        return keep;
    }

    // Wears a w-wide grid of fine heights whose first cell centre is (x, y). Nothing at Age 0.
    void ErodeHeights(float[] heights, int w, float x, float y, float step)
    {
        if (!ErosionOn) return;
        EnsureErosion();
        ApplyKeep(heights, w, x, y, step, useBurst);
    }

    void ApplyKeep(float[] heights, int w, float x, float y, float step, bool burst)
    {
        int rows = heights.Length / w;
        var data = new NativeArray<float>(heights, Allocator.TempJob);
        var keep = new NativeArray<float>(erosionKeep, Allocator.TempJob);
        try
        {
            var job = new ErosionApplyJob
            {
                heights = data, keep = keep, w = w, gridW = RiverW, gridH = RiverH, originX = x, originY = y, step = step,
                perView = RiverPerView, period = PlanetPeriod, latitudeSpan = LatitudeSpan, sea = threshold
            };
            if (burst) job.ScheduleParallel(rows, 8, default).Complete();
            else for (int r = 0; r < rows; r++) job.Execute(r);
            data.CopyTo(heights);
        }
        finally { data.Dispose(); keep.Dispose(); }
    }

    // The view and its climate margins, after Sample and once the sea level is known.
    void ErodeView()
    {
        if (!ErosionOn) return;
        EnsureErosion();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        float step = 1f / sampleN;
        ApplyKeep(values, sampleN, offset.x + 0.5f * step, offset.y + 0.5f * step, step, useBurst);
        if (extValues != null && extValues != values)
            ApplyKeep(extValues, extW, offset.x + (0.5f - mL) * step, offset.y + (0.5f - mB) * step, step, useBurst);
        erosionApplyMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // ---------------------------------------------------------------------------------
    // Controls, summary and checks
    // ---------------------------------------------------------------------------------

    // The four sliders that need a new run (over a second on a PC) wait for the finger to lift:
    // meanwhile they only show where they will land. Age moves the map at once.
    readonly float[] erosionWaiting = new float[4];
    bool erosionHeld;

    void ErosionSliders()
    {
        erosionAge = R2(Slider("Age", erosionAge, 0f, 1f, "0.00",
            "How long the rivers have been wearing the land. 0 = young: the relief as the noise made it. Higher: valleys open from the coast inland, lakes find a way out and the mountains come down. The coast does not move."));
        GUI.enabled = erosionAge > 0f;
        if (!erosionHeld)
        {
            erosionWaiting[0] = erosionWander;
            erosionWaiting[1] = erosionCanyons;
            erosionWaiting[2] = erosionRock;
            erosionWaiting[3] = erosionLayers;
        }
        bool before = GUI.changed;
        GUI.changed = false;
        erosionWaiting[0] = R2(Slider("Wander", erosionWaiting[0], 0f, 1f, "0.00",
            "How freely the water chooses its way down. 0 = always the steepest of the eight directions: long straight rivers. High = winding ones. Applied when you let go."));
        erosionWaiting[1] = R2(Slider("Canyons", erosionWaiting[1], 0f, 1f, "0.00",
            "Who does the work. Low = every stream: the whole land is cut evenly. High = the great rivers: deep valleys through land that stays high. Applied when you let go."));
        erosionWaiting[2] = R2(Slider("Rock", erosionWaiting[2], 0f, 1f, "0.00",
            "The difference between hard and soft rock, in large regions. 0 = the same everywhere. High = old massifs that last beside plains worn flat. Applied when you let go."));
        erosionWaiting[3] = R2(Slider("Layers", erosionWaiting[3], 0f, 1f, "0.00",
            "Hard beds between soft ones, by height, as in a cake: the land wears down in steps. 0 = none. Applied when you let go."));
        if (GUI.changed) erosionHeld = true;
        GUI.changed = before;
        if (erosionHeld && GUIUtility.hotControl == 0)
        {
            erosionHeld = false;
            erosionWander = erosionWaiting[0];
            erosionCanyons = erosionWaiting[1];
            erosionRock = erosionWaiting[2];
            erosionLayers = erosionWaiting[3];
            GUI.changed = true;
        }
        GUI.enabled = true;
    }

    // ---------------------------------------------------------------------------------
    // The big pictures of the relief. The biomes only change where a valley crosses from one
    // climate to another, so most of what the erosion does is not in their colours.
    // ---------------------------------------------------------------------------------

    float[] bigRaw; // the heights of the big picture before the erosion (null = none)

    static readonly Color32[] ReliefRamp = { Hex("5F8F5B"), Hex("A9B878"), Hex("DCCB93"), Hex("B58B5E"), Hex("8A6A5A"), Hex("F2F0EE") };
    static readonly Color32 WornNone = Hex("E9E4D6"), WornHalf = Hex("E08A4B"), WornMost = Hex("6E1423");

    static Color32 Ramp(Color32[] ramp, float t)
    {
        t = Mathf.Clamp01(t) * (ramp.Length - 1);
        int k = Mathf.Min((int)t, ramp.Length - 2);
        return Color32.Lerp(ramp[k], ramp[k + 1], t - k);
    }

    // Relief: the height over the sea. Worn: the height lost since Age 0. Both with rivers.
    void BigRelief(Color32[] pixels, int n, int rows, float[] heights, bool worn)
    {
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = heights[i] < threshold ? PlainSea
                      : worn ? Ramp3(WornNone, WornHalf, WornMost, bigRaw == null ? 0f : Mathf.Clamp01((bigRaw[i] - heights[i]) / 0.4f))
                      : Ramp(ReliefRamp, (heights[i] - threshold) / 0.9f);
        BigShade(pixels, n, rows, heights, 1f);
        BigRivers(pixels, n, rows, heights);
    }

    // The shading of the view (Shade), for a picture. From far away slopes are gentler, so
    // they are drawn steeper.
    void BigShade(Color32[] pixels, int n, int rows, float[] heights, float strength)
    {
        float k = strength * 0.05f * n / bigScale * 0.5f * Mathf.Sqrt(bigScale);
        float3 light = math.normalize(new float3(-1f, 1f, 1.2f));
        for (int i = 0; i < pixels.Length; i++)
        {
            if (heights[i] < threshold) continue;
            int x = i % n, y = i / n;
            float At(int px, int py) => Mathf.Max(threshold, heights[Mathf.Clamp(py, 0, rows - 1) * n + Mathf.Clamp(px, 0, n - 1)]);
            float3 normal = math.normalize(new float3(-(At(x + 1, y) - At(x - 1, y)) * k, -(At(x, y + 1) - At(x, y - 1)) * k, 1f));
            float f = math.max(0.25f, math.dot(normal, light) / light.z);
            Color32 c = pixels[i];
            pixels[i] = new Color32((byte)math.min(255f, c.r * f), (byte)math.min(255f, c.g * f), (byte)math.min(255f, c.b * f), 255);
        }
    }

    string ErosionSummary()
    {
        if (!ErosionOn || erosionFrames == null) return "";
        double before = 0.0, after = 0.0;
        float top0 = 0f, top1 = 0f;
        int land = 0;
        float[] h0 = erosionFrames[0];
        for (int i = 0; i < h0.Length; i++)
        {
            if (h0[i] <= 0f) continue;
            float h1 = h0[i] * erosionKeep[i];
            land++;
            before += h0[i];
            after += h1;
            top0 = Mathf.Max(top0, h0[i]);
            top1 = Mathf.Max(top1, h1);
        }
        return $"erosion at age {F(erosionAge)}: mean height over the sea {before / land:0.000} → {after / land:0.000}, highest {top0:0.000} → {top1:0.000}; " +
               $"{ErosionSteps} steps in {erosionMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(erosionState)}), applied to the view in {erosionApplyMs:0.0} ms";
    }

    // Burst check, erosion: plain C# against Burst, Burst twice; nothing rises or crosses the sea;
    // more age, less height; and the same world pixels after moving the view a quarter.
    string ErosionCheck()
    {
        if (!ErosionOn) return "";
        EnsureErosion();
        int Differ(float[][] p, float[][] q)
        {
            int d = 0;
            for (int k = 0; k < p.Length; k++) for (int i = 0; i < p[k].Length; i++) if (p[k][i] != q[k][i]) d++;
            return d;
        }
        var a = Erode(false);
        float managedMs = erosionMs;
        var b = Erode(true);
        var b2 = Erode(true);
        int risen = 0, sunk = 0;
        var means = new System.Text.StringBuilder();
        double last = double.MaxValue;
        bool falling = true;
        for (int k = 0; k < b.Length; k++)
        {
            double sum = 0.0;
            for (int i = 0; i < b[k].Length; i++)
            {
                if (k > 0 && b[k][i] > b[k - 1][i]) risen++;
                if (b[k][i] < 0f) sunk++;
                sum += b[k][i];
            }
            falling &= sum < last;
            last = sum;
            means.Append(k > 0 ? " " : "").Append((sum / Mathf.Max(1, rivers != null ? rivers.land : 1)).ToString("0.000", Inv));
        }

        int n = resolution, shift = n / 4, crossed = 0, up = 0, moved1 = 0;
        float step = 1f / n, worst = 0f;
        float[] raw = RiverHeights(offset.x, offset.y, n, n, step), here = (float[])raw.Clone(), plain = (float[])raw.Clone();
        float x1 = offset.x + (float)shift / n;
        float[] there = RiverHeights(x1, offset.y, n, n, step);
        ApplyKeep(here, n, offset.x + 0.5f * step, offset.y + 0.5f * step, step, true);
        ApplyKeep(plain, n, offset.x + 0.5f * step, offset.y + 0.5f * step, step, false);
        ApplyKeep(there, n, x1 + 0.5f * step, offset.y + 0.5f * step, step, true);
        int applyDiffer = 0;
        for (int i = 0; i < raw.Length; i++)
        {
            if (raw[i] >= threshold != here[i] >= threshold) crossed++;
            if (here[i] > raw[i]) up++;
            if (here[i] != plain[i]) applyDiffer++;
        }
        for (int y = 0; y < n; y++)
            for (int x = shift; x < n; x++)
            {
                float d = Mathf.Abs(here[y * n + x] - there[y * n + x - shift]);
                worst = Mathf.Max(worst, d);
                if (d > 1e-4f) moved1++;
            }
        return $"\nerosion: managed {managedMs:0} ms, Burst {erosionMs:0} ms ({erosionMs / ErosionSteps:0.0} per step); values that differ {Differ(a, b)} of {a.Length * a[0].Length}; Burst run twice: {Differ(b, b2)} differ; " +
               $"cells that rise {risen}, below the sea {sunk}; mean height by age {means} ({(falling ? "always falling" : "NOT always falling")}); " +
               $"view: pixels that cross the coast {crossed}, that rise {up}, Burst against C# {applyDiffer} differ; moved a quarter: {moved1} change, max |Δ| {worst:G3}";
    }
}

// H2a: the erosion run (see NoiseLab.Erosion). One thread, as RiverFlowJob. Only + − × ÷, √ and
// floor, in double and rounded when stored, so that Burst and plain C# give the same bits.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true)]
struct ErosionJob : IJob
{
    public NativeArray<float> height, next;              // above the sea; next: work space
    [ReadOnly] public NativeArray<byte> land;
    [ReadOnly] public NativeArray<float> runoff, rock, soft; // rock: noise that bends the beds; soft: how fast each cell wears (1 = normal)
    public NativeArray<float> filled, flow, frames;
    public NativeArray<int> dir, order, probe;
    public int w, h, landCount, steps, every;
    public float epsilon, wander, canyons, layers, weathering, time, flowScale;
    public uint salt;

    const double MinDrop = 1e-4; // per cell
    const double BedsPerUnit = 7.0; // pairs of beds in one unit of height (the land spans about 0.9)

    public void Execute()
    {
        BurstProbe.Check(probe);
        Keep(0);
        for (int s = 1; s <= steps; s++)
        {
            new RiverFlowJob
            {
                height = height, land = land, runoff = runoff, filled = filled, flow = flow, dir = dir, order = order, probe = probe,
                w = w, h = h, landCount = landCount, wrap = true, epsilon = epsilon, wander = wander, salt = salt
            }.Execute();
            Cut();
            Weather();
            if (s % every == 0) Keep(s / every);
        }
    }

    void Keep(int k) => NativeArray<float>.Copy(height, 0, frames, k * height.Length, height.Length);

    // From the lowest cell to the highest: what a cell drains to has already been lowered.
    void Cut()
    {
        // The cells the fill raised, before any cut: they lie under water.
        for (int i = 0; i < next.Length; i++) next[i] = filled[i] > height[i] ? 1f : 0f;
        for (int j = 0; j < landCount; j++)
        {
            int i = order[j], d = dir[i];
            if (d < 0 || next[i] != 0f) continue; // under a lake nothing is cut; its way out is, and the lake drains
            int k = RiverFlowJob.Neighbour(i % w, i / w, d, w, h, true);
            float down = k < 0 || land[k] == 0 ? 0f : next[k] != 0f ? filled[k] : height[k]; // a lake: its surface
            float here = height[i];
            if (down >= here) continue;
            double far = (d & 1) == 0 ? 1.0 : 1.4142135623730951;
            double f = time * (double)soft[i] * Water(flow[i] * (double)flowScale) / far;
            if (layers > 0f) f *= Bed(here + 0.12 * rock[i]);
            // Never flatter than MinDrop toward what it drains to: a cell worn down to the very
            // height of the next one would have no way out, and its water would be lost.
            height[i] = math.min(here, (float)math.max((here + f * down) / (1.0 + f), down + MinDrop * far));
        }
    }

    // water^m: m = 0.125 (Canyons 0), 0.5 and 1 (Canyons 1) from square roots, mixed in between.
    double Water(double q)
    {
        double half = math.sqrt(q), low = math.sqrt(math.sqrt(half)), t = canyons * 2.0;
        return t < 1.0 ? low + (half - low) * t : half + (q - half) * (t - 1.0);
    }

    // At Layers 1 the soft beds wear 4 times faster than plain rock and the hard ones 16 times
    // more slowly, so the land as a whole comes down about as fast as without beds.
    double Bed(double at)
    {
        double p = at * BedsPerUnit;
        p -= math.floor(p);
        double hard = math.saturate(math.min(p, 0.35 - p) * 16.0); // 0 to 0.35 of each pair is hard, with short edges
        return (1.0 + 3.0 * layers * (1.0 - hard)) / (1.0 + 15.0 * layers * hard);
    }

    // Ridges and peaks crumble: a cell above the mean of its neighbours comes down part of the way.
    void Weather()
    {
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                next[i] = height[i];
                if (land[i] == 0) continue;
                double sum = 0.0, weight = 0.0;
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(x, y, d, w, h, true);
                    if (k < 0) continue;
                    double by = (d & 1) == 0 ? 1.0 : 0.5;
                    sum += by * height[k];
                    weight += by;
                }
                double mean = sum / weight;
                if (mean < height[i]) next[i] = (float)(height[i] + (mean - height[i]) * math.min(1.0, weathering * (double)soft[i] * (layers > 0f ? Bed(height[i] + 0.12 * rock[i]) : 1.0)));
            }
        NativeArray<float>.Copy(next, height);
    }
}

// H2a: fine heights × the share the planet grid keeps, read with a cubic B-spline: it rounds the
// coarse cells off, at the price of valleys a little shallower than on the grid. One row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true)]
struct ErosionApplyJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> heights;
    [ReadOnly] public NativeArray<float> keep;
    public int w, gridW, gridH, perView;
    public float originX, originY, step, period, latitudeSpan, sea;

    static double4 Weights(double t)
    {
        double s = 1.0 - t;
        return new double4(s * s * s, (3.0 * t - 6.0) * t * t + 4.0, (3.0 * s - 6.0) * s * s + 4.0, t * t * t) / 6.0;
    }

    public void Execute(int y)
    {
        double gy = (originY + y * (double)step + latitudeSpan) * perView - 0.5;
        int y0 = (int)math.floor(gy);
        double4 wy = Weights(gy - y0);
        for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            float above = heights[i] - sea;
            if (!(above > 0f)) continue;
            double wx = originX + x * (double)step;
            double gx = (wx - period * math.floor(wx / period)) * perView - 0.5;
            int x0 = (int)math.floor(gx);
            double4 wX = Weights(gx - x0);
            double k = 0.0;
            for (int r = 0; r < 4; r++)
            {
                int row = math.clamp(y0 - 1 + r, 0, gridH - 1) * gridW;
                double line = 0.0;
                for (int c = 0; c < 4; c++) line += wX[c] * keep[row + (x0 - 1 + c + gridW) % gridW];
                k += wy[r] * line;
            }
            heights[i] = math.min(heights[i], (float)(sea + (double)above * math.saturate(k)));
        }
    }
}
