using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

// HZb: one tile of fine erosion (see NoiseLab.Gullies). One thread; the tiles run side by side. Only + − × ÷ and √, in double
// and rounded when stored, so that Burst and plain C# give the same bits.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct FineErosionJob : IJob
{
    [ReadOnly] public NativeArray<float> heights, detail, rock, runoff, laid; // the smooth relief; the two noises; water and sediment of the planet grid
    [ReadOnly] public NativeArray<float> floor;       // above the sea: under this a point is water
    [ReadOnly] public NativeArray<float> bed, inflow; // the planet's rivers: their height above the sea and their m³/s (0 = none)
    [WriteOnly] public NativeArray<float> delta, water;
    [WriteOnly] public NativeArray<float> drain;      // PL-14 cells: the height of the water each cell drains to
    [WriteOnly] public NativeArray<float> level;      // PL-14 streams: each cell's own height (its water's, where it is water): the slope of a stream
    [WriteOnly] public NativeArray<byte> dir;
    public NativeArray<int> probe;
    public int side, margin, core;
    public float sea, strength, contrast, cellFlow;   // cellFlow: m³/s of one fine cell at runoff 1

    const int Steps = 8, Reach = 12;     // the land keeps its mean height over two boxes of 2 · Reach + 1 cells: some 15 km across
    const int RouteEvery = 2;            // filling and choosing the ways down is most of the time
    const double MostRelief = 4.0;       // at Gullies 1, against what the ground climbs in half a wave
    const double MostCut = 0.1;          // at Gullies 1, F of one cell of water and step
    const double HalfWave = 12.8;        // cells, of the longest wave of the fine relief
    const double Flat = 0.004;           // relief where there is no slope
    const double Tallest = 0.11;         // of the fine relief, however steep the land
    const double Deepest = 0.04;         // at Gullies 1, a river's bed under the smooth relief: on the planet grid some run 0.18 under what the maps show, and a slit that deep bristled with gullies
    const int Near = 3;                  // a cell of the view is 8 fine cells across
    const double Drift = 0.012;          // how far the mean of that many may go from the smooth relief
    const double Crumble = 0.1;          // share of the way to the mean of the neighbours, per step
    const double DryShare = 0.25;        // D-HZ-7: the water that cuts where none runs
    const double WetFrom = 0.15;         // runoff from which it cuts in full
    const double BuryDepth = 0.015;      // as ErosionApplyJob, but only half of the fine relief goes: on a bare plain the water would run in parallel lines
    const double Shore = 0.01;           // height over the water from which the fine relief is whole
    const double Least = 1e-4;           // dry land stays this much over the water beside it
    const float Epsilon = 1e-6f;
    const double StreamFrom = 1.0;       // m³/s: from here on a cell is water for the land that drains to it (PL-14 cells; 85 cells of rain at runoff 1)

    const byte Land = 0, Water = 1, River = 2;

    // Work space, made inside the job: the attribute lets it be scheduled with them empty.
    [NativeDisableContainerSafetyRestriction] NativeArray<double> h, smooth, rain, flow, work, lack, soft;
    [NativeDisableContainerSafetyRestriction] NativeArray<float> filled, keys;
    [NativeDisableContainerSafetyRestriction] NativeArray<int> order, items;
    [NativeDisableContainerSafetyRestriction] NativeArray<byte> kind, seen;
    [NativeDisableContainerSafetyRestriction] NativeArray<sbyte> down; // where each cell drains; −1 = an end: water, a river or the edge of the tile
    int count;

    public void Dispose()
    {
        heights.Dispose(); detail.Dispose(); rock.Dispose(); runoff.Dispose(); laid.Dispose(); floor.Dispose();
        bed.Dispose(); inflow.Dispose(); delta.Dispose(); water.Dispose(); dir.Dispose(); drain.Dispose(); level.Dispose(); probe.Dispose();
    }

    public void Execute()
    {
        BurstProbe.Check(probe);
        int n = side * side;
        h = new NativeArray<double>(n, Allocator.Temp);
        smooth = new NativeArray<double>(n, Allocator.Temp);
        rain = new NativeArray<double>(n, Allocator.Temp);
        flow = new NativeArray<double>(n, Allocator.Temp);
        work = new NativeArray<double>(n, Allocator.Temp);
        lack = new NativeArray<double>(n, Allocator.Temp);
        soft = new NativeArray<double>(n, Allocator.Temp);
        filled = new NativeArray<float>(n, Allocator.Temp);
        keys = new NativeArray<float>(n, Allocator.Temp);
        order = new NativeArray<int>(n, Allocator.Temp);
        items = new NativeArray<int>(n, Allocator.Temp);
        kind = new NativeArray<byte>(n, Allocator.Temp);
        seen = new NativeArray<byte>(n, Allocator.Temp);
        down = new NativeArray<sbyte>(n, Allocator.Temp);
        Begin();
        for (int s = 0; s < Steps; s++)
        {
            if (s % RouteEvery == 0)
            {
                Route();
                AddUp(false);
            }
            Cut();
            Wear();
            if (s < Steps - 1) Lift(); // not after the last cut, so the valleys end open
        }
        Hold();
        Route();
        AddUp(true);
        double fade = math.min(1.0, 4.0 * (double)strength); // toward Gullies 0 everything goes, the beds of the rivers too
        for (int y = 0; y < core; y++)
            for (int x = 0; x < core; x++)
            {
                int i = (y + margin) * side + x + margin, o = y * core + x;
                bool wet = kind[i] == Water;
                delta[o] = wet ? 0f : (float)((h[i] - smooth[i]) * fade);
                water[o] = wet ? 0f : (float)(kind[i] == River ? math.max((double)inflow[i], flow[i]) : flow[i]);
                dir[o] = wet || down[i] < 0 ? (byte)255 : (byte)down[i];
            }
        // PL-14 cells: the level of the water each cell drains to (the height above the nearest drainage of Rennó et al. 2008 is the
        // land's height minus this). Water, the rivers, any stream and the edge of the tile are their own level; the rest take
        // that of the cell they drain to, which comes before them in the order of the filling.
        for (int i = 0; i < n; i++) work[i] = kind[i] == Water ? h[i] : smooth[i] + (h[i] - smooth[i]) * fade;
        for (int y = 0; y < core; y++)
            for (int x = 0; x < core; x++)
                level[y * core + x] = (float)(work[(y + margin) * side + x + margin] + sea);
        for (int j = 0; j < count; j++)
        {
            int i = order[j];
            if (down[i] >= 0 && flow[i] < StreamFrom) work[i] = work[i + Step(down[i])];
        }
        for (int y = 0; y < core; y++)
            for (int x = 0; x < core; x++)
                drain[y * core + x] = (float)(work[(y + margin) * side + x + margin] + sea);
    }

    // The relief the water will carve: the smooth one, the fine noise over it, and the rivers in their beds.
    void Begin()
    {
        for (int i = 0; i < h.Length; i++) smooth[i] = (double)heights[i] - sea;
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                int i = y * side + x, xa = math.max(0, x - 1), xb = math.min(side - 1, x + 1), ya = math.max(0, y - 1), yb = math.min(side - 1, y + 1);
                double over = smooth[i] - floor[i], hard = math.clamp(3.0 * contrast * rock[i], -0.6, 0.6);
                rain[i] = math.max(0.0, (double)runoff[i]);
                soft[i] = 1.0 - hard;
                if (over < 0.0)
                {
                    kind[i] = Water;
                    h[i] = floor[i];
                    continue;
                }
                double gx = (smooth[y * side + xb] - smooth[y * side + xa]) / (xb - xa), gy = (smooth[yb * side + x] - smooth[ya * side + x]) / (yb - ya);
                double size = MostRelief * strength * math.min(1.0, over / Shore) * (Flat + HalfWave * math.sqrt(gx * gx + gy * gy)) * (1.0 + hard)
                            * (0.5 + 0.5 * BuryDepth / (BuryDepth + math.max(0.0, (double)laid[i])));
                size = size * Tallest / (size + Tallest);
                h[i] = math.max(floor[i] + Least, smooth[i] + size * detail[i]);
                if (inflow[i] <= 0f) continue;
                kind[i] = River;
                h[i] = math.max(floor[i] + Least, math.min(smooth[i], math.max((double)bed[i], smooth[i] - Deepest * strength)));
            }
    }

    // To the neighbour in direction d of a cell that is not on the edge.
    int Step(int d) => RiverFlowJob.Dy(d) * side + RiverFlowJob.Dx(d);

    bool Edge(int x, int y) => x == 0 || y == 0 || x == side - 1 || y == side - 1;

    // Fill the hollows from the water, the rivers and the edge of the tile inward, and give each cell its steepest way down.
    void Route()
    {
        count = 0;
        int heap = 0;
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                int i = y * side + x;
                filled[i] = (float)h[i];
                down[i] = -1;
                seen[i] = 0;
                if (kind[i] == Land && !Edge(x, y)) continue;
                seen[i] = 1;
                bool shore = kind[i] != Water; // of the water only its edge matters
                for (int d = 0; d < 8 && !shore; d++)
                {
                    int k = RiverFlowJob.Neighbour(x, y, d, side, side, false);
                    shore = k >= 0 && kind[k] != Water;
                }
                if (shore) RiverFlowJob.Push(keys, items, ref heap, filled[i], i);
            }
        while (heap > 0)
        {
            int c = RiverFlowJob.Pop(keys, items, ref heap), x = c % side, y = c / side;
            order[count++] = c;
            bool edge = Edge(x, y);
            for (int d = 0; d < 8; d++)
            {
                int k = edge ? RiverFlowJob.Neighbour(x, y, d, side, side, false) : c + Step(d);
                if (k < 0 || seen[k] != 0) continue;
                seen[k] = 1;
                filled[k] = math.max(filled[k], filled[c] + Epsilon);
                RiverFlowJob.Push(keys, items, ref heap, filled[k], k);
            }
        }
        for (int j = 0; j < count; j++)
        {
            int i = order[j], x = i % side, y = i / side;
            if (kind[i] != Land || Edge(x, y)) continue;
            double best = 0.0;
            for (int d = 0; d < 8; d++)
            {
                double slope = ((double)filled[i] - filled[i + Step(d)]) / Far(d);
                if (slope > best) { best = slope; down[i] = (sbyte)d; }
            }
        }
    }

    static double Far(int d) => (d & 1) == 0 ? 1.0 : 1.4142135623730951;

    // The water through each cell: the one that cuts, in cells; or the one there is, in m³/s.
    void AddUp(bool real)
    {
        for (int i = 0; i < flow.Length; i++) flow[i] = real ? rain[i] * cellFlow : DryShare + (1.0 - DryShare) * math.min(1.0, rain[i] / WetFrom);
        for (int j = count - 1; j >= 0; j--)
        {
            int i = order[j];
            if (down[i] < 0) continue;
            int k = i + Step(down[i]); // only cells off the edge drain
            flow[k] += flow[i];
        }
    }

    // From the lowest cell up, as ErosionJob.Cut with the square root of the water.
    void Cut()
    {
        for (int j = 0; j < count; j++)
        {
            int i = order[j], d = down[i];
            if (d < 0) continue;
            double to = h[i + Step(d)];
            if (to >= h[i]) continue;
            double f = MostCut * strength * soft[i] * math.sqrt(flow[i]) / Far(d);
            h[i] = math.max(floor[i] + Least, (h[i] + f * to) / (1.0 + f));
        }
    }

    // Slopes crumble toward the mean of their neighbours.
    void Wear()
    {
        for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                int i = y * side + x;
                work[i] = h[i];
                if (kind[i] != Land || Edge(x, y)) continue;
                double sum = 0.0;
                for (int d = 0; d < 8; d++) sum += ((d & 1) == 0 ? 1.0 : 0.5) * h[i + Step(d)];
                work[i] = math.max(floor[i] + Least, h[i] + Crumble * soft[i] * (sum / 6.0 - h[i]));
            }
        NativeArray<double>.Copy(work, h);
    }

    // What the land lacks against the smooth relief, on average around each cell, is given back to it.
    void Lift()
    {
        for (int i = 0; i < h.Length; i++) lack[i] = kind[i] == Water ? 0.0 : smooth[i] - h[i];
        for (int pass = 0; pass < 2; pass++)
        {
            for (int r = 0; r < side; r++) Box(lack, work, r * side, 1, Reach);
            for (int c = 0; c < side; c++) Box(work, lack, c, side, Reach);
        }
        for (int i = 0; i < h.Length; i++)
            if (kind[i] == Land) h[i] = math.max(floor[i] + Least, h[i] + lack[i]);
    }

    // Coming closer does not change the world, also on the steepest land: where the mean of a cell of the view has gone farther
    // than Drift from the smooth relief, what is over it is given back.
    void Hold()
    {
        for (int i = 0; i < h.Length; i++) lack[i] = kind[i] == Water ? 0.0 : smooth[i] - h[i];
        for (int r = 0; r < side; r++) Box(lack, work, r * side, 1, Near);
        for (int c = 0; c < side; c++) Box(work, lack, c, side, Near);
        for (int i = 0; i < h.Length; i++)
            if (kind[i] != Water) h[i] = math.max(floor[i] + Least, h[i] + lack[i] - math.clamp(lack[i], -Drift, Drift));
    }

    // The mean of 2 · reach + 1 values along a line; past the ends, the last one.
    void Box(NativeArray<double> from, NativeArray<double> to, int start, int stride, int reach)
    {
        double sum = 0.0;
        for (int k = -reach; k <= reach; k++) sum += from[start + math.clamp(k, 0, side - 1) * stride];
        for (int k = 0; k < side; k++)
        {
            to[start + k * stride] = sum / (2 * reach + 1);
            sum += from[start + math.min(side - 1, k + reach + 1) * stride] - from[start + math.max(0, k - reach) * stride];
        }
    }
}

// HZb: the fine relief on the heights of a picture, whose pixels are the fine cells (perCell 1) or parts of them, read with the
// curve of ReadPlanet. Land stays land. One row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct FineAddJob : IJobFor
{
    [ReadOnly] public NativeArray<float> patch, heights;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    public int n, patchW, edge, perCell;
    public float sea;

    public void Execute(int y)
    {
        double gy = (y + 0.5) / perCell - 0.5 + edge;
        int y0 = (int)math.floor(gy);
        double4 wY = ErosionApplyJob.Weights(gy - y0);
        for (int x = 0; x < n; x++)
        {
            int i = y * n + x;
            result[i] = heights[i];
            if (heights[i] < sea) continue;
            double add;
            if (perCell == 1) add = patch[(y + edge) * patchW + x + edge];
            else
            {
                double gx = (x + 0.5) / perCell - 0.5 + edge;
                int x0 = (int)math.floor(gx);
                add = ErosionApplyJob.Read(patch, patchW, patch.Length / patchW, x0, y0, ErosionApplyJob.Weights(gx - x0), wY);
            }
            result[i] = (float)math.max((double)sea, heights[i] + add);
        }
    }
}
