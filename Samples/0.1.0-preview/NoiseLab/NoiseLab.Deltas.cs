using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

using static Islands.Noise;

// H4a (PL-14): the great rivers build land in the sea. Design: Documentation~/planning/active/Hydrology_Module_Design.md §7.
//
// - The erosion sends nearly all it tears off to the sea, far more than the shelves can hold. Deltas says which share of it
//   stays before the mouths: at most 1 %. With 0.1 % the largest is about the size of the Ganges'. The rest goes to the open sea.
// - It is done after the carving, with the sea where it is now (as Sea rise): nothing is carved again, and a drowned
//   valley fills from where its river enters. What is under the sea now gives nothing: it left in older times.
// - The mouths are those of the worn land under the rain that carved it (baseRain). The rain shown would need the ocean and the
//   climate of a coast that the deltas are about to move.
// - Each mouth of at least DeltaRiver m³/s fills the sea outward (DeltaJob): a plain just over the water and a front that goes
//   down from it, as large as its sediment gives for. In deep water it may all stay under the sea.
// - What is kept is the height of that surface on the planet grid. The maps read it with the curve of the relief and take the
//   higher of the two, so the new coast is smooth. Everything that asks for worn heights gets it (ErodeHeights), the ocean too.
// - With Waves (H5a), what the sea sweeps along the coast is taken from each river first. At 0 every coast keeps what its rivers bring.
// - Cost: the rivers behind it are kept apart from the surface, so moving Deltas only fills again.
public partial class NoiseLab
{
    const float DeltaMost = 0.01f;   // the share that stays at Deltas 1; it goes with the square, so 0.3 is about 0.1 %
    const float DeltaRiver = 500f;   // m³/s. Not River from: that one only decides what is drawn

    [SerializeField, Range(0f, 1f)] float deltas = 0f; // 0 = all of it goes to the open sea: the same bits as before H4a

    float[] deltaTop;                // per coarse cell, over the sea level: the surface of the deltas; DeltaJob.None = none near
    float[] deltaLaid;               // sediment of the land (sedimentAt) plus the deltas'
    float[] deltaWorn;               // the worn heights with the deltas
    float[] deltaFrom;               // and without them
    int[] deltaMouths, deltaMouthsAt; // the mouths, from the one with most sediment; and the ocean (1), land (0) or inland sea (2) of each cell
    int[] deltaMouthSea;             // the sea cell each one ends in
    double[] deltaLoad;              // the sediment each one brought
    double deltaAll;                 // and all the rivers, also the small ones
    double[] deltaLeft;              // what the waves leave of each load; with no waves, deltaLoad itself
    double deltaBrought, deltaAsked, deltaKept; // cells × height: by the rivers with deltas; their share; what is on the grid
    string deltaRiversKey, deltaKey;
    float deltaRiversMs, deltaMs;
    int deltaState, deltaLand;
    int deltaX0, deltaX1, deltaY0, deltaY1; // rows with a delta (Y), to skip the pictures without any

    double DeltaShare => (double)DeltaMost * deltas * deltas;

    bool DeltasOn => deltas > 0f && ErosionOn && !carving;

    // The coast shown is not that of the noise: the ocean reads the worn heights.
    bool CoastMoved => Drowned || DeltasOn;

    // Part of ErosionKey: with deltas, the worn heights depend on where the sea is.
    string DeltaKey() => DeltasOn ? $"|dl{F(deltas)}|{F(seaRise)}|{F(lakeDepth)}{WaveKey()}" : "";

    // The sediment on the land shown, for the pictures, the soil and the gullies.
    bool LaidOn => ErosionOn && (erosionSediment > 0f || DeltasOn);

    float[] LaidAt()
    {
        if (!DeltasOn) return sedimentAt;
        EnsureDeltas();
        return deltaLaid;
    }

    void EnsureDeltaRivers()
    {
        EnsureErosion();
        string riversKey = $"{erosionKeepKey}{RiseKey()}|{F(threshold)}|{F(lakeDepth)}";
        if (deltaLoad != null && deltaRiversKey == riversKey) return;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        DeltaRivers();
        deltaRiversKey = riversKey;
        deltaKey = null;
        deltaRiversMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    void EnsureDeltas()
    {
        EnsureDeltaRivers();
        string key = $"{deltaRiversKey}|{F(deltas)}{WaveKey()}";
        if (deltaKey == key) return;
        deltaLeft = WavesLeave(DeltaShare); // H5a
        var fillWatch = System.Diagnostics.Stopwatch.StartNew();
        deltaTop = FillDeltas(useBurst, out deltaAsked, out _);
        deltaY0 = RiverH;
        deltaY1 = -1;
        for (int i = 0; i < deltaTop.Length; i++)
        {
            if (deltaTop[i] == DeltaJob.None) continue;
            deltaY0 = Mathf.Min(deltaY0, i / RiverW);
            deltaY1 = i / RiverW;
        }
        deltaKey = key; // before reading it
        // What the maps say at the centre of each cell, so that the grid and they agree on where the sea is.
        deltaWorn = (float[])deltaFrom.Clone();
        RaiseDeltas(deltaWorn, RiverW, 0.5f / RiverPerView, -LatitudeSpan + 0.5f / RiverPerView, 1f / RiverPerView, useBurst);
        deltaLaid = (float[])sedimentAt.Clone();
        deltaKept = 0.0;
        deltaLand = 0;
        for (int i = 0; i < deltaWorn.Length; i++)
        {
            if (deltaWorn[i] == deltaFrom[i]) continue;
            float thick = deltaWorn[i] - deltaFrom[i];
            deltaLaid[i] += thick;
            deltaKept += thick;
            if (deltaFrom[i] < threshold && deltaWorn[i] >= threshold) deltaLand++;
        }
        deltaMs = (float)fillWatch.Elapsed.TotalMilliseconds;
    }

    // The rivers of the worn land under the rain that carved it, and what each of them brought to the sea.
    void DeltaRivers()
    {
        deltaFrom = WornLand();
        // As InlandOverflow: the same steps over other heights, without touching what the maps are using.
        var keep = (riverHeight, riverTemp, riverRain, lakeRain, lakeRainKey, seaBody, seaCells, seaRain, seaBodyKey);
        riverHeight = deltaFrom;
        riverTemp = baseTemp;
        riverRain = baseRain;
        seaBodyKey = lakeRainKey = null;
        EnsureInland("deltas", "deltas");
        var net = ComputeRivers(RiverRunoff(), LakeLoss(), true, useBurst);
        int cells = RiverW * RiverH;
        deltaMouthsAt = new int[cells];
        for (int i = 0; i < cells; i++) deltaMouthsAt[i] = SeaCell(i) ? 1 : deltaFrom[i] < threshold ? 2 : 0;
        (riverHeight, riverTemp, riverRain, lakeRain, lakeRainKey, seaBody, seaCells, seaRain, seaBodyKey) = keep;

        var load = new double[cells];
        float[] rock = erosionFrames[0];
        for (int i = 0; i < cells; i++) // what left each cell; where more settled than left, it is taken from the river's
            if (deltaMouthsAt[i] == 0 && net.basin[i] >= 0) load[net.basin[i]] += (double)rock[i] - erosionRockAt[i] - sedimentAt[i];
        var mouths = new System.Collections.Generic.List<int>();
        var seaOf = new int[cells];
        deltaAll = 0.0;
        for (int i = 0; i < cells; i++)
        {
            if (!(load[i] > 0.0)) continue;
            int sea = Downstream(net, i, true);
            if (sea < 0 || deltaMouthsAt[sea] != 1) continue; // a closed lake
            deltaAll += load[i];
            seaOf[i] = sea;
            if (net.flow[i] * CellFlow >= DeltaRiver) mouths.Add(i);
        }
        mouths.Sort((a, b) => load[a] != load[b] ? load[b].CompareTo(load[a]) : a.CompareTo(b));
        deltaMouths = mouths.ToArray();
        deltaMouthSea = new int[deltaMouths.Length];
        deltaLoad = new double[deltaMouths.Length];
        deltaBrought = 0.0;
        for (int k = 0; k < deltaLoad.Length; k++)
        {
            deltaMouthSea[k] = seaOf[deltaMouths[k]];
            deltaLoad[k] = load[deltaMouths[k]];
            deltaBrought += deltaLoad[k];
        }
    }

    float[] FillDeltas(bool burst, out double asked, out double laid)
    {
        int cells = RiverW * RiverH;
        var above = new float[cells];
        var kind = new byte[cells];
        for (int i = 0; i < cells; i++)
        {
            above[i] = deltaFrom[i] - threshold;
            kind[i] = (byte)deltaMouthsAt[i];
        }
        using NativeArray<float> height = In(above), top = Out<float>(cells);
        using var sea = In(kind);
        using var mouths = In(deltaMouths);
        using var load = In(deltaLeft);
        using var totals = new NativeArray<double>(2, Allocator.TempJob);
        using var probe = new NativeArray<int>(1, Allocator.TempJob);
        Once(new DeltaJob
        {
            height = height, top = top, kind = sea, mouths = mouths, load = load, totals = totals, probe = probe,
            w = RiverW, h = RiverH, share = DeltaShare, salt = (uint)seed
        }, burst);
        deltaState = !burst ? GridNoiseJob<Simplex2D<Simplex>>.Off
                   : probe[0] != 0 ? GridNoiseJob<Simplex2D<Simplex>>.Managed : GridNoiseJob<Simplex2D<Simplex>>.Compiled;
        asked = totals[0];
        laid = totals[1];
        return top.ToArray();
    }

    // The deltas on a w-wide grid of worn heights whose first point is (x, y).
    void AddDeltas(float[] heights, int w, float x, float y, float step)
    {
        if (!DeltasOn) return;
        EnsureDeltas();
        RaiseDeltas(heights, w, x, y, step, useBurst);
    }

    void RaiseDeltas(float[] heights, int w, float x, float y, float step, bool burst)
    {
        int rows = heights.Length / w;
        if (!DeltaNear(w, rows, x, y, step)) return; // most of the near pictures and tiles: nothing is copied
        using NativeArray<float> h = In(heights), top = In(deltaTop);
        Rows(new DeltaReadJob
        {
            heights = h, top = top, w = w, gridW = RiverW, gridH = RiverH, originX = x, originY = y, step = step,
            perView = RiverPerView, period = PlanetPeriod, latitudeSpan = LatitudeSpan, sea = threshold
        }, rows, burst);
        h.CopyTo(heights);
    }

    // Is there any delta in the coarse cells that a grid reads?
    bool DeltaNear(int w, int rows, float x, float y, float step)
    {
        int y0 = Mathf.Max(deltaY0, Mathf.FloorToInt((y + LatitudeSpan) * RiverPerView) - 2), y1 = Mathf.Min(deltaY1, Mathf.FloorToInt((y + rows * step + LatitudeSpan) * RiverPerView) + 2);
        int x0 = Mathf.FloorToInt(x * RiverPerView) - 2, across = Mathf.Min(RiverW, Mathf.FloorToInt((x + w * step) * RiverPerView) + 3 - x0);
        for (int cy = y0; cy <= y1; cy++)
            for (int k = 0; k < across; k++)
                if (deltaTop[cy * RiverW + ((x0 + k) % RiverW + RiverW) % RiverW] != DeltaJob.None) return true;
        return false;
    }

    // ---------------------------------------------------------------------------------
    // Control, summary and check
    // ---------------------------------------------------------------------------------

    float deltasWaiting;
    bool deltasHeld;

    // As Sea rise, it waits for the finger to lift: the coast moves, and with it the ocean, the climate and the rivers.
    void DeltasSlider()
    {
        if (!deltasHeld) deltasWaiting = deltas;
        bool before = GUI.changed, enabled = GUI.enabled;
        GUI.changed = false;
        GUI.enabled = enabled && erosionAge > 0f;
        deltasWaiting = R2(Slider("Deltas", deltasWaiting, 0f, 1f, "0.00",
            "How much of what the rivers carry to the sea stays before their mouths and becomes land. 0 = none: it is lost in the open sea. 0.3 = the largest are about the size of the Ganges'. High = whole bays filled. Only the great rivers, and where the sea is shallow. Needs Age. Applied when you let go."));
        GUI.enabled = enabled;
        if (GUI.changed) deltasHeld = true;
        GUI.changed = before;
        if (!deltasHeld || GUIUtility.hotControl != 0) return;
        deltasHeld = false;
        if (deltas == deltasWaiting) return;
        deltas = deltasWaiting;
        GUI.changed = true;
    }

    string DeltaSummary()
    {
        if (!DeltasOn || deltaKey == null) return "";
        float km2 = RiverCellKm * RiverCellKm * 1e-3f;
        return $"deltas {F(deltas)}: {(100.0 * DeltaShare).ToString("0.00", Inv)}% of what {deltaMouths.Length} rivers ≥ {DeltaRiver:0} m³/s bring stays{(WavesOn ? ", before the waves" : "")}; {deltaLand * km2:0} thousand km² of new land; " +
               $"rivers in {deltaRiversMs:0} ms, filling in {deltaMs:0} ms ({GridNoiseJob<Simplex2D<Simplex>>.StateName(deltaState)})";
    }

    // Burst check, deltas: plain C# against Burst; the sediment is all somewhere; nothing comes down and only the sea next to the
    // deltas rises; and the same world pixels after moving the view a quarter.
    string DeltaCheck()
    {
        if (!DeltasOn) return "";
        EnsureRivers();
        EnsureDeltas();
        var watch = System.Diagnostics.Stopwatch.StartNew();
        float[] a = FillDeltas(false, out _, out _);
        double managedMs = watch.Elapsed.TotalMilliseconds;
        watch.Restart();
        float[] b = FillDeltas(true, out double asked, out double laid);
        double burstMs = watch.Elapsed.TotalMilliseconds;
        int differ = 0, lower = 0, sunk = 0, apart = 0, coast = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i]) differ++;
            if (deltaWorn[i] < deltaFrom[i]) lower++;
            if (deltaFrom[i] >= threshold && deltaWorn[i] < threshold) sunk++;
            if (deltaWorn[i] != deltaFrom[i] && deltaTop[i] == DeltaJob.None) apart++;
            if (riverHeight[i] != deltaWorn[i]) coast++;
        }
        int n = resolution, shift = n / 4, moved1 = 0, plain = 0;
        float step = 1f / n, x1 = offset.x + (float)shift / n, worst = 0f;
        float[] here = RiverHeights(offset.x, offset.y, n, n, step), there = RiverHeights(x1, offset.y, n, n, step);
        ErodeHeights(there, n, x1 + 0.5f * step, offset.y + 0.5f * step, step);
        ApplyKeep(here, n, offset.x + 0.5f * step, offset.y + 0.5f * step, step, true);
        var managed = (float[])here.Clone();
        RaiseDeltas(managed, n, offset.x + 0.5f * step, offset.y + 0.5f * step, step, false);
        RaiseDeltas(here, n, offset.x + 0.5f * step, offset.y + 0.5f * step, step, true);
        for (int i = 0; i < here.Length; i++)
        {
            if (here[i] != managed[i]) plain++;
            if (i % n < shift) continue;
            float d = Mathf.Abs(here[i] - there[i - shift]);
            worst = Mathf.Max(worst, d);
            if (d > 1e-4f) moved1++;
        }
        return $"\ndeltas: fill managed {managedMs:0} ms, Burst {burstMs:0} ms, {differ} of {a.Length} cells differ; brought {deltaBrought:0.0}, asked {asked:0.000}, laid {laid:0.000}, on the grid as the maps read it {deltaKept:0.000} " +
               $"({(asked > 0.0 ? 100.0 * deltaKept / asked : 0.0):0.0}%), the rest to the open sea; cells that come down {lower}, land that sinks {sunk}, raised away from any delta {apart}, rivers on other heights {coast}; " +
               $"view: Burst against C# {plain} differ; moved a quarter: {moved1} change, max |Δ| {worst:G3}; {DeltaSummary()}";
    }
}

// H4a: the deltas, one river after another, from the one that brings most. One thread: each builds on what the others left, and all
// of them together only visit some thousands of cells. Only + − × ÷ in double, rounded when stored: the same bits as plain C#.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct DeltaJob : IJob
{
    public const float None = -4f;       // under any sea floor: reading it raises nothing
    const double Edge = 0.003;           // height of the plain at the new coast, over the sea
    const double Rise = 0.0003;          // and how much it goes up per cell toward the river's old mouth, so that the river goes on outward
    const double Front = 0.03;           // per cell: how the front goes down from the coast
    const double Deep = 0.25;            // depth at which a cell costs twice as much to cross: the shallows fill first
    const double Ahead = 3.0;            // how far past the coast the front is looked for
    const int Most = 16384;              // cells one river may visit

    [ReadOnly] public NativeArray<byte> kind;    // 1 = ocean, 0 = land, 2 = inland sea
    [ReadOnly] public NativeArray<int> mouths;
    [ReadOnly] public NativeArray<double> load;
    public NativeArray<float> height;            // over the sea level; comes out with the deltas
    public NativeArray<float> top;
    public NativeArray<double> totals;           // asked, laid
    public NativeArray<int> probe;
    public int w, h;
    public double share;
    public uint salt;

    // 0.75 to 1.25, fixed to the cell: the coast of a delta is not a circle.
    double Rough(int i)
    {
        uint n = (uint)i * 0x9E3779B1u ^ salt * 0x85EBCA77u;
        n ^= n >> 15;
        n *= 0x2C1B3C6Du;
        n ^= n >> 12;
        n *= 0x297A2D39u;
        n ^= n >> 15;
        return 0.75 + 0.5 * ((n >> 8) * (1.0 / 16777216.0));
    }

    static double Surface(double cost, double reach) => cost <= reach ? Edge + Rise * math.min(reach - cost, 40.0) : Edge - Front * (cost - reach);

    double Volume(NativeArray<int> cells, NativeArray<float> costs, int n, double reach)
    {
        double sum = 0.0;
        for (int j = 0; j < n; j++) sum += math.max(0.0, Surface(costs[j], reach) - height[cells[j]]);
        return sum;
    }

    public void Execute()
    {
        BurstProbe.Check(probe);
        int size = w * h;
        for (int i = 0; i < size; i++) top[i] = None;
        var best = new NativeArray<float>(size, Allocator.Temp);
        var seen = new NativeArray<int>(size, Allocator.Temp);    // the river that last reached each cell …
        var closed = new NativeArray<int>(size, Allocator.Temp);  // … and that last took it, + 1
        var cells = new NativeArray<int>(Most, Allocator.Temp);
        var costs = new NativeArray<float>(Most, Allocator.Temp);
        var keys = new NativeArray<float>(8 * Most + 8, Allocator.Temp);
        var items = new NativeArray<int>(8 * Most + 8, Allocator.Temp);
        var touched = new NativeList<int>(4096, Allocator.Temp);
        double asked = 0.0, laid = 0.0;

        for (int m = 0; m < mouths.Length; m++)
        {
            double mass = load[m] * share;
            asked += mass;
            int count = 0, n = 0, look = 8;
            RiverFlowJob.Push(keys, items, ref count, 0f, mouths[m]);
            while (count > 0 && n < Most)
            {
                float cost = keys[0];
                int c = RiverFlowJob.Pop(keys, items, ref count);
                if (closed[c] == m + 1) continue;
                closed[c] = m + 1;
                if (c != mouths[m])
                {
                    cells[n] = c;
                    costs[n++] = cost;
                    if (n >= look)
                    {
                        if (Volume(cells, costs, n, cost - Ahead) >= mass) break;
                        look = n + math.max(8, n / 4);
                    }
                }
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % w, c / w, d, w, h, true);
                    if (k < 0 || kind[k] != 1 || closed[k] == m + 1) continue;
                    float next = (float)(cost + ((d & 1) == 0 ? 1.0 : 1.4142135623730951) * (1.0 + math.max(0.0, -(double)height[k]) / Deep) * Rough(k));
                    if (seen[k] == m + 1 && best[k] <= next) continue;
                    seen[k] = m + 1;
                    best[k] = next;
                    RiverFlowJob.Push(keys, items, ref count, next, k);
                }
            }
            if (n == 0) continue;

            // How far out the plain reaches with this much sediment.
            double low = -1.0 / Front, high = costs[n - 1];
            if (Volume(cells, costs, n, high) <= mass) low = high; // a closed bay, full: the rest is lost
            else
                for (int pass = 0; pass < 40; pass++)
                {
                    double middle = 0.5 * (low + high);
                    if (Volume(cells, costs, n, middle) < mass) low = middle; else high = middle;
                }
            for (int j = 0; j < n; j++)
            {
                int c = cells[j];
                float s = (float)Surface(costs[j], low);
                if (s <= height[c] && top[c] == None && s < -(float)(Front * Ahead)) continue; // past the foot of the front
                if (top[c] == None) touched.Add(c);
                top[c] = math.max(top[c], s);
                if (s <= height[c]) continue;
                laid += (double)s - height[c];
                height[c] = s;
            }
        }

        // The curve that reads the surface reaches two cells away. Around it: under the land it goes on level, so that no ditch is
        // left at the old coast; in the water it goes on down.
        int from = 0;
        for (int ring = 0; ring < 3; ring++)
        {
            int to = touched.Length;
            for (int j = from; j < to; j++)
            {
                int c = touched[j];
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % w, c / w, d, w, h, true);
                    if (k < 0) continue;
                    float s = kind[k] == 0 ? top[c] : top[c] - 0.1f;
                    if (top[k] == None) { touched.Add(k); closed[k] = -1 - ring; top[k] = s; }
                    else if (closed[k] == -1 - ring) top[k] = math.max(top[k], s);
                }
            }
            from = to;
        }
        totals[0] = asked;
        totals[1] = laid;
    }
}

// H4a: the higher of each height and the surface of the deltas, read with the cubic B-spline of the relief. One row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct DeltaReadJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> heights;
    [ReadOnly] public NativeArray<float> top;
    public int w, gridW, gridH, perView;
    public float originX, originY, step, period, latitudeSpan, sea;

    const float Highest = 0.05f; // over the sea: no delta reaches it

    public void Execute(int y)
    {
        double gy = (originY + y * (double)step + latitudeSpan) * perView - 0.5;
        int y0 = (int)math.floor(gy), r0 = math.clamp(y0, 0, gridH - 1) * gridW, r1 = math.clamp(y0 + 1, 0, gridH - 1) * gridW;
        double4 wY = ErosionApplyJob.Weights(gy - y0);
        for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            if (heights[i] >= sea + Highest) continue;
            double wx = originX + x * (double)step;
            double gx = (wx - period * math.floor(wx / period)) * perView - 0.5;
            int x0 = (int)math.floor(gx), a = (x0 + gridW) % gridW, b = (x0 + 1 + gridW) % gridW;
            // The four cells around the point hold over two thirds of the curve: with none of them it stays far under the floor.
            if (top[r0 + a] == DeltaJob.None && top[r0 + b] == DeltaJob.None && top[r1 + a] == DeltaJob.None && top[r1 + b] == DeltaJob.None) continue;
            heights[i] = math.max(heights[i], (float)(sea + ErosionApplyJob.Read(top, gridW, gridH, x0, y0, ErosionApplyJob.Weights(gx - x0), wY)));
        }
    }
}
