using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

// H5b: the sand of one river along its coast (see NoiseLab.Sand). One thread; the rivers run side by side. Only + − × ÷ and √ in
// double, and whole numbers for the distances, so that Burst and plain C# give the same bits.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct SandJob : IJob
{
    [ReadOnly] public NativeArray<float> heights;             // over the sea, n × n
    [ReadOnly] public NativeArray<double> otherX, otherY, otherPull; // the other rivers: where, in cells, and how much the waves take from each
    [ReadOnly] public NativeArray<float> mouthX, mouthY;      // where water comes out
    [ReadOnly] public NativeArray<float> energy;              // the waves, direction after direction, on the planet grid with one cell more round the window
    public NativeArray<float> cover;                          // core × core: the part of each cell that is sand
    public NativeArray<double> totals;
    public NativeArray<int> probe;
    public int n, core, per, energyW, worldX, worldY, worldW;
    public double pull, budget, uneven;                       // budget: cells × height; uneven: 0 = a beach of one width
    public uint salt;

    public const int TotalAsked = 0, TotalLaid = 1, TotalLeft = 2, TotalCells = 3, TotalLagoon = 4, TotalFarthest = 5, Totals = 6;

    const int Disk = 64;                                      // cells, 78 km: a bay narrower than this disk is closed by a bar
    const int Wide = 4;                                       // cells, 4.9 km: the beach
    const int Head = 7;                                       // cells: the corners that fill once the bars are done
    const double Deepest = 0.04;                              // of the sea that can be filled
    const int Farthest = 32;                                  // cells, 39 km: how far from the land sand can be
    const double Crest = 0.003;                               // height of the beach
    const double Against = 5.0;                               // effort to go against the waves
    public const int Gap = 2;                                 // cells: how far sand holds on to other sand
    const double Touching = 3.2;                              // cells: closer than this to the land, the beach joins it

    const float All = 1000f;
    const byte Done = 1, Sand = 2, Way = 4, Loose = 8;        // Way: a river's way out, always water; Loose: passed by, with nothing to hold on to yet

    [NativeDisableContainerSafetyRestriction] NativeArray<int> toLand, toOpen, toBay, heapCell, column;
    [NativeDisableContainerSafetyRestriction] NativeArray<double> heapKey, reached;
    [NativeDisableContainerSafetyRestriction] NativeArray<float> push, breadth;       // breadth: of the beach at each cell with sand; All = the whole cell
    [NativeDisableContainerSafetyRestriction] NativeArray<byte> state;
    int heapCount;

    public void Dispose()
    {
        heights.Dispose(); otherX.Dispose(); otherY.Dispose(); otherPull.Dispose(); mouthX.Dispose(); mouthY.Dispose(); energy.Dispose(); cover.Dispose(); totals.Dispose(); probe.Dispose();
    }

    public void Execute()
    {
        BurstProbe.Check(probe);
        int cells = n * n;
        toLand = new NativeArray<int>(cells, Allocator.Temp);
        toOpen = new NativeArray<int>(cells, Allocator.Temp);
        toBay = new NativeArray<int>(cells, Allocator.Temp);
        column = new NativeArray<int>(3 * n, Allocator.Temp);
        state = new NativeArray<byte>(cells, Allocator.Temp);
        push = new NativeArray<float>(cells, Allocator.Temp);
        breadth = new NativeArray<float>(cells, Allocator.Temp);
        reached = new NativeArray<double>(cells, Allocator.Temp);
        heapCell = new NativeArray<int>(cells, Allocator.Temp);
        heapKey = new NativeArray<double>(cells, Allocator.Temp);

        // The closing of the land by a disk: first how far each cell is from the land, then from where the disk fits.
        for (int i = 0; i < cells; i++) toLand[i] = heights[i] >= 0f ? 0 : 1;
        Distances(toLand);
        for (int i = 0; i < cells; i++) toOpen[i] = toLand[i] >= (Disk + Wide) * (Disk + Wide) ? 0 : 1;
        Distances(toOpen);
        for (int i = 0; i < cells; i++) toBay[i] = toLand[i] >= Head * Head ? 0 : 1;
        Distances(toBay);

        WaysOut();
        int a = (n - core) / 2, b = a + core;
        for (int y = a - 8; y < b + 8; y++)
            for (int x = a - 8; x < b + 8; x++)
            {
                int i = y * n + x;
                if (toOpen[i] > (Disk - 8) * (Disk - 8) && toOpen[i] < (Disk + 4 * Wide) * (Disk + 4 * Wide)) push[i] = (float)Drift(x, y, out _, out _);
            }

        totals[TotalAsked] = budget;
        double left = budget;
        int start = Nearest(a, b);
        if (start >= 0)
        {
            Push(0.0, start);
            left = Lay(left, false, a, b, out bool spent);
            if (!spent) // the bars are done: the corners of the bays
            {
                heapCount = 0;
                for (int i = 0; i < cells; i++) reached[i] = 0.0;
                for (int i = 0; i < cells; i++)
                    if ((state[i] & Done) != 0) { state[i] = (byte)(state[i] & ~(Done | Loose)); Push(0.0, i); }
                left = Lay(left, true, a, b, out _);
            }
        }
        totals[TotalLeft] = left;
        Write(a, b);
    }

    // ---------------------------------------------------------------------------------
    // Distances: to the nearest cell with a 0, squared and exact (Meijster, Roerdink and Hesselink 2000)
    // ---------------------------------------------------------------------------------

    void Distances(NativeArray<int> d)
    {
        int most = 2 * n;
        for (int x = 0; x < n; x++) d[x] = d[x] == 0 ? 0 : most; // along the columns, in cells; row by row, as the memory goes
        for (int i = n; i < d.Length; i++) d[i] = d[i] == 0 ? 0 : math.min(most, d[i - n] + 1);
        for (int i = d.Length - n - 1; i >= 0; i--) d[i] = math.min(d[i], d[i + n] + 1);
        for (int y = 0; y < n; y++) // along the rows, the lowest of the parabolas
        {
            int q = 0, row = y * n; // column: which parabola, from where it is the lowest, and the row as it was
            column[0] = 0;
            column[n] = 0;
            for (int x = 0; x < n; x++) column[2 * n + x] = d[row + x];
            for (int u = 1; u < n; u++)
            {
                while (q >= 0 && Parabola(column[n + q], column[q]) > Parabola(column[n + q], u)) q--;
                if (q < 0) { q = 0; column[0] = u; continue; }
                int s = column[q], gu = column[2 * n + u], gs = column[2 * n + s];
                int top = u * u - s * s + gu * gu - gs * gs, under = 2 * (u - s); // 4 n² at most: far from the end of an int
                int w = 1 + (top >= 0 ? top / under : -((-top + under - 1) / under));
                if (w >= n) continue;
                q++;
                column[q] = u;
                column[n + q] = math.max(0, w);
            }
            for (int x = n - 1; x >= 0; x--)
            {
                d[row + x] = Parabola(x, column[q]);
                if (x == column[n + q]) q--;
            }
        }
    }

    int Parabola(int x, int i)
    {
        int g = column[2 * n + i];
        return (x - i) * (x - i) + g * g;
    }

    // ---------------------------------------------------------------------------------
    // The waves
    // ---------------------------------------------------------------------------------

    // Toward the open sea, from how far it is.
    bool Seaward(int i, out double gx, out double gy)
    {
        const int r = 3;
        gx = math.sqrt((double)toOpen[i - r]) - math.sqrt((double)toOpen[i + r]);
        gy = math.sqrt((double)toOpen[i - r * n]) - math.sqrt((double)toOpen[i + r * n]);
        double g = math.sqrt(gx * gx + gy * gy);
        if (g < 1e-9) return false;
        gx /= g;
        gy /= g;
        return true;
    }

    // Which way the sand goes along the coast at a cell and how hard, −1 to 1 along (tx, ty): the sum over the directions of the
    // waves of energy × cos^1.2 × sin, with that power written as a product that needs no pow.
    double Drift(int x, int y, out double tx, out double ty)
    {
        tx = ty = 0.0;
        if (!Seaward(y * n + x, out double gx, out double gy)) return 0.0;
        tx = -gy;
        ty = gx;
        double cx = (x + 0.5) / per + 0.5, cy = (y + 0.5) / per + 0.5; // the energy has one cell more on each side
        int x0 = math.clamp((int)cx, 0, energyW - 2), y0 = math.clamp((int)cy, 0, energyW - 2);
        double u = cx - x0, v = cy - y0, sum = 0.0, all = 0.0;
        for (int d = 0; d < WavePassJob.Ways; d++)
        {
            int k = d * energyW * energyW + y0 * energyW + x0;
            double e = (1.0 - v) * ((1.0 - u) * energy[k] + u * energy[k + 1]) + v * ((1.0 - u) * energy[k + energyW] + u * energy[k + energyW + 1]);
            double dx = WavePassJob.Dx(d), dy = WavePassJob.Dy(d), l = math.sqrt(dx * dx + dy * dy);
            double cos = -(dx * gx + dy * gy) / l, sin = (dx * tx + dy * ty) / l;
            all += e;
            if (cos > 0.0) sum += e * cos * (0.8 + 0.2 * cos) * sin;
        }
        return all > 0.0 ? math.clamp(sum / (0.3 * all), -1.0, 1.0) : 0.0;
    }

    // How wide the beach is here: wider where more sand arrives than leaves, and a little uneven.
    double Width(int x, int y, double tx, double ty)
    {
        int bx = (int)math.floor(5.0 * tx + 0.5), by = (int)math.floor(5.0 * ty + 0.5);
        double piles = (double)push[(y - by) * n + x - bx] - push[(y + by) * n + x + bx];
        return Wide * math.clamp(0.7 + uneven * (0.35 * piles + 0.5 * (Rough(x, y) - 0.5)), 0.5, 1.3);
    }

    // Smooth noise fixed to the world, 0 to 1, waves of some 16 cells.
    double Rough(int x, int y)
    {
        const int size = 16;
        int wx = ((x + worldX) % worldW + worldW) % worldW, wy = y + worldY + 1024 * size;
        int x0 = wx / size, y0 = wy / size, x1 = (x0 + 1) * size >= worldW ? 0 : x0 + 1;
        double u = (wx - x0 * size + 0.5) / size, v = (wy - y0 * size + 0.5) / size;
        u = u * u * (3.0 - 2.0 * u);
        v = v * v * (3.0 - 2.0 * v);
        return (1.0 - v) * ((1.0 - u) * Hash(x0, y0) + u * Hash(x1, y0)) + v * ((1.0 - u) * Hash(x0, y0 + 1) + u * Hash(x1, y0 + 1));
    }

    double Hash(int x, int y)
    {
        uint k = (uint)x * 0x9E3779B1u ^ (uint)y * 0x85EBCA77u ^ (salt + 77u) * 0xC2B2AE3Du;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 12;
        k *= 0x297A2D39u;
        k ^= k >> 15;
        return (k >> 8) * (1.0 / 16777216.0);
    }

    // ---------------------------------------------------------------------------------
    // The sand
    // ---------------------------------------------------------------------------------

    static double Long(int d) => (d & 1) == 0 ? 1.0 : 1.4142135623730951;

    // From each mouth, the shortest way to the open sea stays water.
    void WaysOut()
    {
        for (int m = 0; m < mouthX.Length; m++)
        {
            int x = (int)math.floor((double)mouthX[m]), y = (int)math.floor((double)mouthY[m]);
            for (int s = 0; s < 4 * Disk; s++)
            {
                if (x < 1 || y < 1 || x >= n - 1 || y >= n - 1) break;
                int i = y * n + x, best = -1;
                state[i] |= Way;
                if (toOpen[i] < Disk * Disk) break;
                double steepest = 0.0, here = math.sqrt((double)toOpen[i]);
                for (int d = 0; d < 8; d++)
                {
                    int k = i + RiverFlowJob.Dy(d) * n + RiverFlowJob.Dx(d);
                    double fall = (here - math.sqrt((double)toOpen[k])) / Long(d);
                    if (fall > steepest) { steepest = fall; best = d; }
                }
                if (best < 0) break;
                if ((best & 1) != 0) state[i + RiverFlowJob.Dx(best)] |= Way; // no closed corner
                x += RiverFlowJob.Dx(best);
                y += RiverFlowJob.Dy(best);
            }
        }
    }

    // Does this coast belong to this river? To the nearest, each distance divided by the root of its sand.
    bool Mine(int x, int y)
    {
        double dx = x + 0.5 - 0.5 * n, dy = y + 0.5 - 0.5 * n, mine = (dx * dx + dy * dy) / pull;
        for (int k = 0; k < otherX.Length; k++)
        {
            dx = x + 0.5 - otherX[k];
            dy = y + 0.5 - otherY[k];
            if (dx * dx + dy * dy < mine * otherPull[k]) return false;
        }
        return true;
    }

    bool OnLine(int i) => toOpen[i] >= Disk * Disk && toOpen[i] < (Disk + 2 * Wide) * (Disk + 2 * Wide) && heights[i] < 0f;

    // Where a river's sand begins: the nearest place of the line that touches the land, so that a spit grows from a headland; if there
    // is none, the nearest place.
    int Nearest(int a, int b)
    {
        int best = -1;
        bool held = false;
        double nearest = double.MaxValue;
        for (int y = a; y < b; y++)
            for (int x = a; x < b; x++)
            {
                double dx = x + 0.5 - 0.5 * n, dy = y + 0.5 - 0.5 * n, far = dx * dx + dy * dy;
                bool holds = toLand[y * n + x] < Touching * Touching;
                if (held && !holds || held == holds && far >= nearest || !OnLine(y * n + x) || !Mine(x, y)) continue;
                held = holds;
                nearest = far;
                best = y * n + x;
            }
        return best;
    }

    // From the cells in the heap outward, the easiest first, until the sand is spent: less than the next cell needs. What is left is
    // returned. corners: the second round, through the water behind the line.
    double Lay(double left, bool corners, int a, int b, out bool spent)
    {
        spent = false;
        while (heapCount > 0)
        {
            int i = Pop(out double cost);
            if ((state[i] & Done) != 0) continue;
            state[i] |= Done;
            int x = i % n, y = i / n;
            double tx = 0.0, ty = 0.0, hard = 0.0;
            if (!corners) hard = Drift(x, y, out tx, out ty);
            if ((state[i] & (Sand | Way)) == 0 && heights[i] < 0f && heights[i] > -Deepest && toLand[i] <= Farthest * Farthest)
            {
                bool lay;
                double wide = All;
                if (corners) lay = toBay[i] >= Head * Head;
                else
                {
                    double line = math.sqrt((double)toOpen[i]) - Disk, thin = math.clamp(left / (0.18 * budget), 0.5, 1.0); // a spit ends in a point
                    wide = math.max(2.0, Width(x, y, tx, ty) * thin);
                    lay = line < wide;
                    if (line < wide + Touching && toLand[i] < Touching * Touching) { lay = true; wide = All; } // next to the land: no strip of water between
                }
                if (lay && !Held(i)) state[i] |= Loose; // a bar grows from the land: never alone in the sea
                else if (lay)
                {
                    double need = Crest - heights[i];
                    if (need > left) { spent = true; return left; }
                    left -= need;
                    state[i] |= Sand;
                    breadth[i] = (float)wide;
                    totals[TotalLaid] += need;
                    totals[TotalCells] += 1.0;
                    totals[TotalFarthest] = math.max(totals[TotalFarthest], math.sqrt((double)toLand[i]));
                    for (int dy = -Gap; dy <= Gap; dy++) // what had nothing to hold on to has it now
                        for (int dx = -Gap; dx <= Gap; dx++)
                        {
                            int k = i + dy * n + dx;
                            if ((state[k] & Loose) == 0) continue;
                            state[k] = (byte)(state[k] & ~(Loose | Done));
                            reached[k] = 0.0;
                            Push(cost + math.sqrt((double)(dx * dx + dy * dy)), k);
                        }
                }
            }
            for (int d = 0; d < 8; d++)
            {
                int dx = RiverFlowJob.Dx(d), dy = RiverFlowJob.Dy(d), X = x + dx, Y = y + dy, k = Y * n + X;
                if (X < a || Y < a || X >= b || Y >= b || (state[k] & Done) != 0 || heights[k] >= 0f) continue;
                if (corners ? toOpen[k] < Disk * Disk : !OnLine(k)) continue;
                if (!Mine(X, Y)) continue;
                double l = Long(d), with = corners ? 0.0 : (dx * tx + dy * ty) / l * hard;
                Push(cost + l * (with < 0.0 ? 1.0 - Against * with : 1.0), k);
            }
        }
        return left;
    }

    // Beside the land, or near sand that is: over the way out of a river too, so that a bar goes on past it.
    bool Held(int i)
    {
        if (toLand[i] <= 2) return true;
        for (int dy = -Gap; dy <= Gap; dy++)
            for (int dx = -Gap; dx <= Gap; dx++)
                if ((state[i + dy * n + dx] & Sand) != 0) return true;
        return false;
    }

    void Write(int a, int b)
    {
        for (int y = a; y < b; y++)
            for (int x = a; x < b; x++)
            {
                int i = y * n + x;
                cover[(y - a) * core + x - a] = Covered(i);
                if (heights[i] >= 0f || (state[i] & Sand) != 0 || toOpen[i] < (Disk + 2) * (Disk + 2)) continue;
                if (!Seaward(i, out double gx, out double gy)) continue;
                int steps = (int)(math.sqrt((double)toOpen[i]) - Disk); // a lagoon: water behind the line, with sand straight before it
                for (int s = 1; s <= steps; s++)
                {
                    int k = (y + (int)math.floor(s * gy + 0.5)) * n + x + (int)math.floor(s * gx + 0.5);
                    if ((state[k] & Sand) == 0) continue;
                    totals[TotalLagoon] += 1.0;
                    break;
                }
            }
    }

    // How much of a cell is sand. The edge of the beach is at an exact distance from the line, not at the side of a cell: without this
    // a bar seen from 78 km has steps.
    float Covered(int i)
    {
        if ((state[i] & Way) != 0) return 0f;
        bool land = heights[i] >= 0f;
        double wide = 0.0;        // the widest of the free bars that touch this cell …
        bool whole = false;       // … and whether there is sand that reaches the land
        int r = land ? 2 : 1;     // under the land beside the sand too, so that no water is left between them
        for (int dy = -r; dy <= r; dy++)
            for (int dx = -r; dx <= r; dx++)
            {
                float there = breadth[i + dy * n + dx];
                if (there == All) whole = true; else wide = math.max(wide, (double)there);
            }
        if (!whole && wide <= 0.0) return 0f;
        if (land) return 1f;
        double line = math.sqrt((double)toOpen[i]) - Disk, sea = math.clamp(0.5 + line, 0.0, 1.0); // its edge on the side of the sea
        if (whole && (line < 0.0 || (state[i] & Sand) != 0)) return (float)sea;
        return wide > 0.0 ? (float)math.min(sea, math.clamp(0.5 + wide - line, 0.0, 1.0)) : 0f;
    }

    // ---------------------------------------------------------------------------------
    // The heap: the least cost first, and of two equal the lower cell
    // ---------------------------------------------------------------------------------

    static bool Before(double ka, int ca, double kb, int cb) => ka < kb || ka == kb && ca < cb;

    void Push(double key, int cell)
    {
        if (reached[cell] > 0.0 && reached[cell] <= key + 1.0 || heapCount >= heapCell.Length) return; // a shorter way is waiting
        reached[cell] = key + 1.0;
        int i = heapCount++;
        while (i > 0)
        {
            int up = (i - 1) >> 1;
            if (!Before(key, cell, heapKey[up], heapCell[up])) break;
            heapKey[i] = heapKey[up];
            heapCell[i] = heapCell[up];
            i = up;
        }
        heapKey[i] = key;
        heapCell[i] = cell;
    }

    int Pop(out double key)
    {
        int top = heapCell[0], cell = heapCell[--heapCount], i = 0;
        key = heapKey[0];
        double k = heapKey[heapCount];
        while (true)
        {
            int c = 2 * i + 1;
            if (c >= heapCount) break;
            if (c + 1 < heapCount && Before(heapKey[c + 1], heapCell[c + 1], heapKey[c], heapCell[c])) c++;
            if (!Before(heapKey[c], heapCell[c], k, cell)) break;
            heapKey[i] = heapKey[c];
            heapCell[i] = heapCell[c];
            i = c;
        }
        heapKey[i] = k;
        heapCell[i] = cell;
        return top;
    }
}

// H5b: one river's sand added to the cover of a picture. The coasts of two rivers do not overlap, so their sum has no seam.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct SandReadJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> cover;
    [ReadOnly] public NativeArray<float> from;
    public int w, gridW;
    public double originX, originY, step; // of the first point and between points, in cells of the grid

    float At(int x, int y) => x < 0 || y < 0 || x >= gridW || y >= gridW ? 0f : from[y * gridW + x];

    public void Execute(int y)
    {
        double gy = originY + y * step - 0.5;
        int y0 = (int)math.floor(gy);
        if (y0 < -2 || y0 > gridW) return;
        double4 wY = ErosionApplyJob.Weights(gy - y0);
        for (int x = 0; x < w; x++)
        {
            double gx = originX + x * step - 0.5;
            int x0 = (int)math.floor(gx);
            if (x0 < -2 || x0 > gridW) continue;
            double4 wX = ErosionApplyJob.Weights(gx - x0);
            double sum = 0.0;
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++) sum += wY[r] * wX[c] * At(x0 - 1 + c, y0 - 1 + r);
            if (sum != 0.0) cover[y * w + x] = (float)(cover[y * w + x] + sum);
        }
    }
}

// H5b: the sea becomes a beach where more than half is covered, and gets shallow beside it. Land stays as it was.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct SandLayJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> cover;
    [ReadOnly] public NativeArray<float> heights;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    public int w;
    public float sea;

    public void Execute(int y)
    {
        for (int i = y * w; i < (y + 1) * w; i++)
        {
            float h = heights[i];
            double c = cover[i];
            if (h >= sea) { result[i] = h; cover[i] = 0f; }
            else if (c >= 0.5) result[i] = (float)(sea + 0.0001 + 0.006 * math.min(0.5, c - 0.5));
            else result[i] = (float)(h + ((double)sea - h) * math.min(0.98, 4.0 * c * c));
        }
    }
}
