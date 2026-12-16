using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

// H4b: the arms of one delta (see NoiseLab.Channels). One thread; the deltas run side by side. Only + − × ÷ and √, in double and
// rounded when stored, so that Burst and plain C# give the same bits: no pow, no exp, no random numbers.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct ChannelJob : IJob
{
    public const byte Wall = 0, Walk = 1, Sea = 2;

    [ReadOnly] public NativeArray<float> was, worn;   // over the sea: without and with the deltas
    public NativeArray<byte> kind;
    [ReadOnly] public NativeArray<byte> own;          // 1 = this delta may move the coast here
    public NativeArray<int> inlet;                    // the cell where each river enters …
    [ReadOnly] public NativeArray<float> inX, inY, inWater; // … the exact place, in cells, and its m³/s
    public NativeArray<float> lift;                   // what the new coast adds to the heights
    public NativeList<float> nodeX, nodeY;            // the arms: points, in cells …
    public NativeList<int> edgeA, edgeB;              // … and the stretches between them, from the rivers down
    public NativeList<float> edgeWater;
    public NativeArray<double> totals;                // Total…
    public NativeArray<int> probe;
    public int w, h, worldX, worldY, worldW;          // worldW: cells round the planet
    public double branching;                          // 0 = the strongest arm takes the water; 1 = many arms
    public double lobes;                              // cells the coast goes out before an arm
    public double least;                              // m³/s of the smallest arm
    public uint salt;

    public const int TotalIn = 0, TotalOut = 1, TotalMouths = 2, TotalLost = 3, TotalBefore = 4, TotalAfter = 5, TotalMoved = 6, Totals = 7;

    const int Passes = 40, Opening = 30;              // the land opens from the rivers outward in the first 30
    const double Memory = 0.3;                        // how fast a channel follows its water
    const double Floor = 5e-5;                        // a cell with no water still lets some through
    const float Epsilon = 1e-6f;
    const int Band = 10;                              // cells round the coast that can change
    const double Farthest = 3.5;                      // cells, 17 km: how far a lobe may ask for; past it no point crosses the level of the sea
    const double LobeReach = 7.0;
    const int Pond = 256;                             // cells, some 6000 km²: water smaller than this and closed is not the sea

    [NativeDisableContainerSafetyRestriction] NativeArray<double> level, water, next, depth, rough, trail, held, parts, near, shore, add, soft; // near: the m³/s that leave by each mouth
    [NativeDisableContainerSafetyRestriction] NativeArray<float> filled, keys;
    [NativeDisableContainerSafetyRestriction] NativeArray<int> order, items, up, on, rank, mouths, name;
    [NativeDisableContainerSafetyRestriction] NativeArray<byte> seen, isIn;
    int count, mouthCount;

    public void Dispose()
    {
        was.Dispose(); worn.Dispose(); kind.Dispose(); own.Dispose(); inlet.Dispose(); inX.Dispose(); inY.Dispose(); inWater.Dispose(); lift.Dispose();
        nodeX.Dispose(); nodeY.Dispose(); edgeA.Dispose(); edgeB.Dispose(); edgeWater.Dispose(); totals.Dispose(); probe.Dispose();
    }

    static double Far(int d) => (d & 1) == 0 ? 1.0 : 1.4142135623730951;
    int Step(int d) => RiverFlowJob.Dy(d) * w + RiverFlowJob.Dx(d);
    bool Edge(int i) => i % w == 0 || i % w == w - 1 || i < w || i >= (h - 1) * w;

    // 0 to 1, fixed to the world.
    double Hash(int x, int y, uint more)
    {
        x = (x % worldW + worldW) % worldW;
        uint n = (uint)x * 0x9E3779B1u ^ (uint)y * 0x85EBCA77u ^ (salt + more) * 0xC2B2AE3Du;
        n ^= n >> 15;
        n *= 0x2C1B3C6Du;
        n ^= n >> 12;
        n *= 0x297A2D39u;
        n ^= n >> 15;
        return (n >> 8) * (1.0 / 16777216.0);
    }

    NativeArray<double> Doubles() => new NativeArray<double>(w * h, Allocator.Temp);
    NativeArray<int> Ints() => new NativeArray<int>(w * h, Allocator.Temp);

    public void Execute()
    {
        BurstProbe.Check(probe);
        int n = w * h;
        level = Doubles(); water = Doubles(); next = Doubles(); depth = Doubles(); rough = Doubles(); trail = Doubles(); held = Doubles(); parts = Doubles();
        near = Doubles(); shore = Doubles(); add = Doubles(); soft = Doubles();
        filled = new NativeArray<float>(n, Allocator.Temp);
        keys = new NativeArray<float>(n, Allocator.Temp);
        order = Ints(); items = Ints(); up = Ints(); on = Ints(); rank = Ints(); mouths = Ints(); name = Ints();
        seen = new NativeArray<byte>(n, Allocator.Temp);
        isIn = new NativeArray<byte>(n, Allocator.Temp);
        for (int i = 0; i < Totals; i++) totals[i] = 0.0;
        for (int i = 0; i < n; i++) lift[i] = 0f;
        if (!Reach()) { totals[TotalLost] = 1.0; return; }
        double all = 0.0;
        for (int m = 0; m < inlet.Length; m++) { all += inWater[m]; isIn[inlet[m]] = 1; }
        totals[TotalIn] = all;

        Sheet(all);
        Order();
        Share(all);
        Trails();
        Mouths();
        Tree();
        Flow();
        int kept = 0; // the arms that would carry too little are left out, and the rest take their water
        for (int j = 0; j < mouthCount; j++) if (near[mouths[j]] >= least) mouths[kept++] = mouths[j];
        if (kept > 0 && kept < mouthCount)
        {
            mouthCount = kept;
            Tree();
            Flow();
        }
        for (int j = 0; j < mouthCount; j++) totals[TotalOut] += near[mouths[j]];
        totals[TotalMouths] = mouthCount;
        Coast();
        Draw();
    }

    // Leaves only the land with a way to the sea. A river that enters by a pocket without one begins at the nearest land that has it.
    bool Reach()
    {
        // A pond is not the sea: the arms cross it.
        for (int s = 0; s < w * h; s++)
        {
            if (kind[s] != Sea || seen[s] != 0) continue;
            int cells = 0;
            bool open = false;
            seen[s] = 1;
            items[cells++] = s;
            for (int j = 0; j < cells; j++)
            {
                if (Edge(items[j])) { open = true; continue; }
                for (int d = 0; d < 8; d++)
                {
                    int k = items[j] + Step(d);
                    if (kind[k] != Sea || seen[k] != 0) continue;
                    seen[k] = 1;
                    items[cells++] = k;
                }
            }
            if (open || cells >= Pond) continue;
            for (int j = 0; j < cells; j++) kind[items[j]] = own[items[j]] != 0 ? Walk : Wall;
        }
        for (int i = 0; i < w * h; i++) seen[i] = 0;
        int reached = 0;
        for (int i = 0; i < w * h; i++)
            if (kind[i] == Sea) { seen[i] = 1; if (!Edge(i)) items[reached++] = i; }
        for (int j = 0; j < reached; j++)
            for (int d = 0; d < 8; d++)
            {
                int k = items[j] + Step(d);
                if (kind[k] != Walk || seen[k] != 0) continue;
                seen[k] = 1;
                items[reached++] = k;
            }
        for (int m = 0; m < inlet.Length; m++)
        {
            if (seen[inlet[m]] != 0) continue;
            int best = -1;
            double nearest = 24.0 * 24.0; // three cells of the planet grid
            for (int j = 0; j < reached; j++)
            {
                int k = items[j];
                double dx = k % w + 0.5 - inX[m], dy = k / w + 0.5 - inY[m], far = dx * dx + dy * dy;
                if (kind[k] == Walk && (far < nearest || (far == nearest && k < best))) { nearest = far; best = k; }
            }
            if (best < 0) return false;
            inlet[m] = best;
        }
        for (int i = 0; i < w * h; i++)
        {
            if (kind[i] == Walk && seen[i] == 0) kind[i] = Wall;
            seen[i] = 0;
        }
        return true;
    }

    // The level of the water as a thin sheet over the plain, from the rivers to the sea (Laplace's equation; Ke et al. 2019). Two colours
    // of cells by turns: each only reads the other. It need not be exact: Order mends what is left.
    void Sheet(double all)
    {
        int active = 0, left = w, right = 0, low = h, high = 0;
        for (int colour = 0; colour < 2; colour++)
        {
            for (int i = 0; i < w * h; i++)
            {
                int x = i % w, y = i / w;
                if (kind[i] != Walk || ((x + y) & 1) != colour) continue;
                items[active++] = i;
                left = math.min(left, x); right = math.max(right, x); low = math.min(low, y); high = math.max(high, y);
            }
        }
        for (int m = 0; m < inlet.Length; m++) add[inlet[m]] += inWater[m] / all;
        int across = math.max(8, math.max(right - left, high - low) + 2);
        double over = 2.0 / (1.0 + 3.14159 / across);
        int sweeps = math.clamp(2 * across, 60, 600);
        for (int s = 0; s < sweeps; s++)
            for (int j = 0; j < active; j++)
            {
                int i = items[j], k = 0;
                double sum = add[i];
                if (kind[i + 1] != Wall) { sum += level[i + 1]; k++; }
                if (kind[i - 1] != Wall) { sum += level[i - 1]; k++; }
                if (kind[i + w] != Wall) { sum += level[i + w]; k++; }
                if (kind[i - w] != Wall) { sum += level[i - w]; k++; }
                if (k > 0) level[i] += over * (sum / k - level[i]);
            }
        for (int i = 0; i < w * h; i++) add[i] = 0.0;
        double top = 1e-12;
        for (int j = 0; j < active; j++) top = math.max(top, level[items[j]]);
        for (int j = 0; j < active; j++) level[items[j]] = math.max(0.0, level[items[j]] / top);
    }

    // From the sea inward, each cell a little over the one it is reached from: every cell has a lower neighbour, and the list in
    // reverse is an order in which all the water of a cell has arrived before it is handed on.
    void Order()
    {
        int heap = 0;
        count = 0;
        for (int i = 0; i < w * h; i++)
        {
            filled[i] = (float)level[i];
            if (kind[i] != Sea) continue;
            seen[i] = 1;
            filled[i] = 0f;
            if (Edge(i)) continue;
            bool shoreCell = false;
            for (int d = 0; d < 8 && !shoreCell; d++) shoreCell = kind[i + Step(d)] == Walk;
            if (shoreCell) RiverFlowJob.Push(keys, items, ref heap, 0f, i);
        }
        while (heap > 0)
        {
            int c = RiverFlowJob.Pop(keys, items, ref heap);
            if (kind[c] == Walk) { rank[c] = count; order[count++] = c; }
            for (int d = 0; d < 8; d++)
            {
                int k = c + Step(d);
                if (kind[k] != Walk || seen[k] != 0) continue;
                seen[k] = 1;
                filled[k] = math.max(filled[k], filled[c] + Epsilon);
                RiverFlowJob.Push(keys, items, ref heap, filled[k], k);
            }
        }
    }

    // m^p with p from 0.9 (many arms) to 1.38 (few), between m^¾, m and m^1½.
    double Power(double m, double p)
    {
        double half = math.sqrt(m);
        return p <= 1.0 ? math.lerp(half * math.sqrt(half), m, (p - 0.75) * 4.0) : math.lerp(m, m * half, (p - 1.0) * 2.0);
    }

    // Each cell hands its water to its lower neighbours, by how steep the way is and how deep the channel there; where much passes the
    // channel deepens. Under a power of 1 the arms live side by side; over it, the strong ones take the water of the weak.
    void Share(double all)
    {
        double p = math.lerp(1.38, 0.9, branching), open = math.lerp(0.06, 0.16, branching), uneven = math.lerp(1.0, 0.5, branching);
        for (int j = 0; j < count; j++)
        {
            int i = order[j];
            double r = 0.4 + 1.2 * Hash(worldX + i % w, worldY + i / w, 1u);
            rough[i] = math.lerp(r, r * r, uneven);
            depth[i] = open;
            seen[i] = 1;
        }
        var part = new NativeArray<double>(8, Allocator.Temp);
        for (int t = 0; t < Passes; t++)
        {
            // Cells are opened by their place in the order: the rivers first.
            int from = t + 1 >= Opening ? 0 : (int)((long)count * (Opening - t - 1) / Opening);
            for (int j = 0; j < count; j++) next[order[j]] = 0.0;
            for (int m = 0; m < inlet.Length; m++) next[inlet[m]] += inWater[m] / all;
            for (int j = count - 1; j >= 0; j--)
            {
                int i = order[j];
                double q = next[i], sum = 0.0;
                if (q <= 0.0) continue;
                for (int d = 0; d < 8; d++)
                {
                    int k = i + Step(d);
                    part[d] = 0.0;
                    if (kind[k] == Wall || filled[k] >= filled[i]) continue;
                    part[d] = ((double)filled[i] - filled[k]) / Far(d) * (kind[k] == Sea ? open : depth[k] * rough[k]);
                    sum += part[d];
                }
                if (sum <= 0.0) continue;
                q /= sum;
                for (int d = 0; d < 8; d++)
                    if (part[d] > 0.0 && kind[i + Step(d)] == Walk) next[i + Step(d)] += q * part[d];
            }
            for (int j = 0; j < count; j++)
            {
                int i = order[j];
                water[i] = seen[i] == 2 ? water[i] + Memory * (next[i] - water[i]) : next[i];
            }
            for (int j = from; j < count; j++)
            {
                int i = order[j];
                seen[i] = 2;
                double round = 0.0;
                for (int d = 0; d < 8; d++) round += water[i + Step(d)];
                depth[i] = Floor + Power(0.5 * water[i] + round / 6.0, p);
            }
        }
        for (int i = 0; i < w * h; i++) trail[i] = kind[i] == Walk ? next[i] : 0.0;
    }

    // The traffic, smoothed three times: its crests are the arms.
    void Trails()
    {
        for (int pass = 0; pass < 3; pass++)
        {
            for (int j = 0; j < count; j++) { int i = order[j]; soft[i] = 0.25 * (trail[i - 1] + trail[i + 1]) + 0.5 * trail[i]; }
            for (int j = 0; j < count; j++) { int i = order[j]; trail[i] = 0.25 * (soft[i - w] + soft[i + w]) + 0.5 * soft[i]; }
        }
    }

    bool OnCoast(int i)
    {
        for (int d = 0; d < 8; d++) if (kind[i + Step(d)] == Sea) return true;
        return false;
    }

    // Where the traffic that reaches the sea is at its highest, from the strongest; none within three cells of a stronger one.
    void Mouths()
    {
        mouthCount = 0;
        for (int j = 0; j < count; j++)
        {
            int i = order[j], x = i % w, y = i / w;
            if (trail[i] <= 0.0 || !OnCoast(i)) continue;
            bool best = true;
            for (int yy = math.max(1, y - 3); yy <= math.min(h - 2, y + 3) && best; yy++)
                for (int xx = math.max(1, x - 3); xx <= math.min(w - 2, x + 3) && best; xx++)
                {
                    int k = yy * w + xx;
                    if (k == i || kind[k] != Walk || !(trail[k] > trail[i] || (trail[k] == trail[i] && k < i))) continue;
                    best = !OnCoast(k);
                }
            if (!best) continue;
            int at = mouthCount++;
            while (at > 0 && trail[mouths[at - 1]] < trail[i]) { mouths[at] = mouths[at - 1]; at--; }
            mouths[at] = i;
        }
    }

    // From each mouth up along the crest of the traffic, until a river or an arm that is already there. A river that no arm has
    // reached goes down the crest to the first arm, or to the sea.
    void Tree()
    {
        for (int i = 0; i < w * h; i++) { up[i] = -1; on[i] = 0; name[i] = -1; parts[i] = 0.0; } // on: 1 = an arm; 2 = a river that joins one; name: where it goes
        for (int j = 0; j < mouthCount; j++)
        {
            int c = mouths[j], was1 = -1;
            parts[c] += math.max(trail[c], 1e-9);
            if (on[c] != 0) continue;
            on[c] = 1;
            while (isIn[c] == 0)
            {
                int best = -1;
                double most = -1.0;
                bool join = false;
                for (int d = 0; d < 8; d++)
                {
                    int k = c + Step(d);
                    if (kind[k] != Walk || filled[k] <= filled[c]) continue;
                    bool there = on[k] != 0 || isIn[k] != 0;
                    if (join && !there) continue;
                    double v = trail[k];
                    if (was1 >= 0 && (c % w - was1 % w) * RiverFlowJob.Dx(d) + (c / w - was1 / w) * RiverFlowJob.Dy(d) > 0) v *= 1.5;
                    if ((there && !join) || v > most) { most = v; best = k; join |= there; }
                }
                if (best < 0) break; // the top of a plain without a river: it carries nothing
                up[c] = best;
                was1 = c;
                c = best;
                if (on[c] != 0) break;
                on[c] = 1;
            }
        }
        for (int m = 0; m < inlet.Length; m++)
        {
            int c = inlet[m];
            while (on[c] == 0)
            {
                on[c] = 2;
                int best = -1;
                double most = -1.0;
                bool sea = false;
                for (int d = 0; d < 8; d++)
                {
                    int k = c + Step(d);
                    if (kind[k] == Sea) sea = true;
                    if (kind[k] != Walk || filled[k] >= filled[c]) continue;
                    double v = on[k] != 0 ? 4.0 + trail[k] : trail[k];
                    if (v > most) { most = v; best = k; }
                }
                if (sea || best < 0) { mouths[mouthCount++] = c; parts[c] = math.max(trail[c], 1e-9); break; } // its own mouth
                name[c] = best;
                c = best;
            }
        }
        for (int j = 0; j < count; j++) // from the sea up: what hangs from each cell
        {
            int i = order[j];
            if (up[i] >= 0) parts[up[i]] += parts[i];
        }
    }

    // The water of the rivers down the arms: at a split, by the traffic of what hangs from each side.
    void Flow()
    {
        for (int i = 0; i < w * h; i++) held[i] = 0.0;
        for (int m = 0; m < inlet.Length; m++) held[inlet[m]] += inWater[m];
        for (int j = count - 1; j >= 0; j--)
        {
            int i = order[j];
            if (up[i] >= 0 && parts[up[i]] > 0.0) held[i] += held[up[i]] * (parts[i] / parts[up[i]]);
            if (name[i] >= 0) held[name[i]] += held[i];
        }
        for (int j = 0; j < mouthCount; j++) // a mouth on the way to another keeps only its part
        {
            int c = mouths[j];
            near[c] = held[c] * (math.max(trail[c], 1e-9) / parts[c]);
        }
    }

    // Distance in cells to those where `to` is 0, up to Band + 2.
    void Away(NativeArray<double> to)
    {
        for (int y = 1; y < h - 1; y++)
            for (int x = 1; x < w - 1; x++)
            {
                int i = y * w + x;
                to[i] = math.min(to[i], math.min(math.min(to[i - 1], to[i - w]) + 1.0, math.min(to[i - w - 1], to[i - w + 1]) + 1.4142135623730951));
            }
        for (int y = h - 2; y > 0; y--)
            for (int x = w - 2; x > 0; x--)
            {
                int i = y * w + x;
                to[i] = math.min(to[i], math.min(math.min(to[i + 1], to[i + w]) + 1.0, math.min(to[i + w + 1], to[i + w - 1]) + 1.4142135623730951));
            }
    }

    // The height of the new coast by the distance to it: a plain just over the water, and the front of DeltaJob.
    static double Beach(double d) => d >= 0.0 ? 0.0015 * math.min(d, 2.0) : 0.004 * math.max(d, -8.0);

    // Smooth noise of −1 to 1, waves of some 6 cells, fixed to the world.
    double Wave(int x, int y)
    {
        x += worldX;
        y += worldY;
        int cx = x >= 0 ? x / 4 : -((3 - x) / 4), cy = y / 4;
        double u = (x - 4 * cx) * 0.25, v = (y - 4 * cy) * 0.25;
        u = u * u * (3.0 - 2.0 * u);
        v = v * v * (3.0 - 2.0 * v);
        return 2.0 * math.lerp(math.lerp(Hash(4 * cx, 4 * cy, 7u), Hash(4 * cx + 4, 4 * cy, 7u), u), math.lerp(Hash(4 * cx, 4 * cy + 4, 7u), Hash(4 * cx + 4, 4 * cy + 4, 7u), u), v) - 1.0;
    }

    // The coast goes out before the arms and back between them. One number for the whole delta keeps the land it had.
    void Coast()
    {
        int n = w * h, band = 0;
        double before = 0.0;
        for (int i = 0; i < n; i++)
        {
            bool land = worn[i] >= 0f, fresh = land && was[i] < 0f;
            if (fresh && own[i] != 0) before++;
            level[i] = land ? 99.0 : 0.0;             // how far inland
            shore[i] = land ? 0.0 : 99.0;             // how far out
            add[i] = was[i] >= 0f ? 0.0 : 99.0;       // from the old land
            depth[i] = fresh ? 0.0 : 99.0;            // from the new
        }
        totals[TotalBefore] = totals[TotalAfter] = before;
        Away(level);
        Away(shore);
        Away(add);
        Away(depth);
        double most = 1e-9;
        for (int j = 0; j < mouthCount; j++) most = math.max(most, near[mouths[j]]);
        for (int i = 0; i < n; i++)
        {
            double d = level[i] > 0.0 ? level[i] - 0.5 : 0.5 - shore[i], keep = math.min(math.clamp((add[i] - 2.0) / 3.0, 0.0, 1.0), math.clamp((Band - depth[i]) / 3.0, 0.0, 1.0));
            shore[i] = d;
            rough[i] = 0.0;
            if (own[i] == 0 || keep <= 0.0 || math.abs(d) >= Band || Edge(i)) continue;
            double lobe = 0.0;
            for (int j = 0; j < mouthCount; j++)
            {
                double dx = i % w - mouths[j] % w, dy = i / w - mouths[j] / w, near2 = 1.0 - (dx * dx + dy * dy) / (LobeReach * LobeReach);
                if (near2 > 0.0) lobe = math.max(lobe, near2 * near2 * (0.4 + 0.6 * math.sqrt(near[mouths[j]] / most)));
            }
            rough[i] = keep;
            water[i] = lobes * (2.0 * lobe - 1.0 + 0.35 * Wave(i % w, i / w));
            items[band++] = i;
        }
        if (lobes <= 0.0 || band == 0 || before == 0.0) return;
        double low = -Farthest, high = Farthest;
        for (int pass = 0; pass < 16; pass++)
        {
            double middle = 0.5 * (low + high);
            if (Land(middle, band) < before) low = middle; else high = middle;
        }
        totals[TotalAfter] = Land(high, band);
        for (int j = 0; j < band; j++)
        {
            int i = items[j];
            lift[i] = (float)next[i];
            bool land = worn[i] >= 0f, now = worn[i] + soft[i] >= 0.0;
            if (land != now) totals[TotalMoved] = math.max(totals[TotalMoved], math.abs(shore[i]));
        }
    }

    // How much new land there is with the coast moved by `more`; leaves what it adds in next, and in soft as the maps read it.
    double Land(double more, int band)
    {
        for (int i = 0; i < w * h; i++) next[i] = 0.0;
        for (int j = 0; j < band; j++)
        {
            int i = items[j];
            next[i] = Beach(shore[i] + rough[i] * math.clamp(water[i] + more, -Farthest, Farthest)) - Beach(shore[i]);
            if (math.abs(shore[i]) < Farthest) continue;
            next[i] = worn[i] < 0f ? math.min(next[i], -0.5 * worn[i]) : math.max(next[i], -0.5 * worn[i]); // a flat sea floor would come up far from the coast
        }
        double sum = 0.0;
        for (int i = 0; i < w * h; i++) soft[i] = 0.0;
        for (int i = w + 1; i < w * h - w - 1; i++)
        {
            if (own[i] == 0 || was[i] >= 0f) continue;
            if (math.abs(shore[i]) < Band + 2)
                soft[i] = (16.0 * next[i] + 4.0 * (next[i - 1] + next[i + 1] + next[i - w] + next[i + w]) + next[i - w - 1] + next[i - w + 1] + next[i + w - 1] + next[i + w + 1]) / 36.0;
            if (worn[i] + soft[i] >= 0.0) sum++;
        }
        return sum;
    }

    // The arms as points and stretches. Each point is pulled toward those before and after it, so that they do not follow the grid.
    void Draw()
    {
        int nodes = 0;
        for (int i = 0; i < w * h; i++) rank[i] = -1;
        for (int j = count - 1; j >= 0; j--)
        {
            int i = order[j];
            if (on[i] == 0 || held[i] <= 0.0) continue;
            rank[i] = nodes++;
            nodeX.Add((float)(i % w + 0.2 + 0.6 * Hash(worldX + i % w, worldY + i / w, 3u)));
            nodeY.Add((float)(i / w + 0.2 + 0.6 * Hash(worldX + i % w, worldY + i / w, 5u)));
        }
        for (int m = 0; m < inlet.Length; m++)
        {
            int i = rank[inlet[m]];
            if (i < 0) continue;
            nodeX[i] = inX[m];
            nodeY[i] = inY[m];
        }
        for (int i = 0; i < w * h; i++) items[i] = -1; // the strongest way on from each point
        for (int j = count - 1; j >= 0; j--)
        {
            int i = order[j];
            if (rank[i] < 0) continue;
            int a = up[i];
            if (a >= 0 && rank[a] >= 0)
            {
                edgeA.Add(rank[a]);
                edgeB.Add(rank[i]);
                edgeWater.Add((float)held[i]);
                if (items[a] < 0 || held[i] > held[items[a]]) items[a] = i;
            }
            if (name[i] >= 0 && rank[name[i]] >= 0)
            {
                edgeA.Add(rank[i]);
                edgeB.Add(rank[name[i]]);
                edgeWater.Add((float)held[i]);
                items[i] = name[i];
            }
        }
        for (int j = 0; j < count; j++) // from here on, only to smooth
        {
            int i = order[j];
            if (name[i] >= 0 && up[name[i]] < 0) up[name[i]] = i;
        }
        for (int pass = 0; pass < 4; pass++)
        {
            for (int j = 0; j < count; j++)
            {
                int i = order[j], a = up[i], b = items[i];
                if (rank[i] < 0) continue;
                bool still = isIn[i] != 0 || a < 0 || b < 0 || rank[a] < 0;
                next[i] = still ? nodeX[rank[i]] : 0.5 * nodeX[rank[i]] + 0.25 * ((double)nodeX[rank[a]] + nodeX[rank[b]]);
                soft[i] = still ? nodeY[rank[i]] : 0.5 * nodeY[rank[i]] + 0.25 * ((double)nodeY[rank[a]] + nodeY[rank[b]]);
            }
            for (int j = 0; j < count; j++)
            {
                int i = order[j];
                if (rank[i] < 0) continue;
                nodeX[rank[i]] = (float)next[i];
                nodeY[rank[i]] = (float)soft[i];
            }
        }
        // Out over its lobe the way it came, to the water; where that way finds none, by the shortest.
        for (int j = 0; j < mouthCount; j++)
        {
            int c = mouths[j], a = rank[c], back = c;
            if (a < 0 || near[c] <= 0.0) continue;
            for (int s = 0; s < 6 && up[back] >= 0 && rank[up[back]] >= 0; s++) back = up[back];
            double x = nodeX[a], y = nodeY[a], dx = x - nodeX[rank[back]], dy = y - nodeY[rank[back]], size = math.sqrt(dx * dx + dy * dy);
            int steps = 0;
            if (size > 0.0)
            {
                dx /= size;
                dy /= size;
                for (int s = 1; s <= Reaches && steps == 0; s++) if (Wet(x + s * dx, y + s * dy)) steps = s;
            }
            if (steps == 0)
            {
                double best = 1e9, toX = 0.0, toY = 0.0;
                for (int yy = -Reaches; yy <= Reaches; yy++)
                    for (int xx = -Reaches; xx <= Reaches; xx++)
                    {
                        double far = xx * xx + yy * yy;
                        if (far == 0.0 || far >= best || !Wet(x + xx, y + yy)) continue;
                        best = far;
                        toX = xx;
                        toY = yy;
                    }
                if (best > 1e8) continue;
                size = math.sqrt(best);
                dx = toX / size;
                dy = toY / size;
                steps = (int)math.ceil(size);
            }
            for (int s = 1; s <= steps + 1; s++)
            {
                nodeX.Add((float)(x + s * dx));
                nodeY.Add((float)(y + s * dy));
                edgeA.Add(a);
                edgeB.Add(nodes);
                edgeWater.Add((float)near[c]);
                a = nodes++;
            }
        }
    }

    const int Reaches = 8; // cells from a mouth to the coast after it has moved

    bool Wet(double x, double y)
    {
        int cx = (int)math.floor(x), cy = (int)math.floor(y);
        if (cx < 0 || cy < 0 || cx >= w || cy >= h) return false;
        int i = cy * w + cx;
        return kind[i] != Wall && (double)worn[i] + lift[i] < 0.0;
    }
}

// H4b: the new coast on the heights of a picture or of a tile, read with the curve of the relief. One row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct ChannelReadJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> heights;
    [ReadOnly] public NativeArray<float> lift;
    public int w, gridW, gridH;
    public double originX, originY, step; // of the first point and between points, in cells of the grid

    public void Execute(int y)
    {
        double gy = originY + y * step - 0.5;
        int y0 = (int)math.floor(gy);
        if (y0 < 1 || y0 >= gridH - 2) return;
        double4 wY = ErosionApplyJob.Weights(gy - y0);
        for (int x = 0; x < w; x++)
        {
            double gx = originX + x * step - 0.5;
            int x0 = (int)math.floor(gx);
            if (x0 < 1 || x0 >= gridW - 2) continue;
            double more = ErosionApplyJob.Read(lift, gridW, gridH, x0, y0, ErosionApplyJob.Weights(gx - x0), wY);
            if (more != 0.0) heights[y * w + x] = (float)(heights[y * w + x] + more);
        }
    }
}
