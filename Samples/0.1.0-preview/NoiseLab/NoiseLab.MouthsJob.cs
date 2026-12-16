using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

// H5d: the muddy water of one mouth over the sea (see NoiseLab.Mouths). One thread; the mouths run side by side. Only + − × ÷ and √
// in double, so that Burst and plain C# give the same bits.
//
// The water spreads on its own at speed 1 while the sea carries it along: the first moment at which it can be at each cell, round
// capes and through the gaps of the bars. What it still carries falls with that time.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct PlumeJob : IJob
{
    [ReadOnly] public NativeArray<float> heights;             // over the sea, n × n
    public NativeArray<float> mud;                            // 0 to 1
    public NativeArray<double> totals;
    public NativeArray<int> probe;
    public int n;
    public double x, y;                                       // the mouth, in cells
    public double axisX, axisY;                               // which way the water comes out
    public double core;                                       // cells that the jet goes before it slows down
    public double carryX, carryY;                             // of the sea, in speeds of the spreading: under 1
    public double far;                                        // cells: how far it goes by itself before all has settled
    public double strength;
    public uint salt;

    public const int TotalCells = 0, TotalFarthest = 1, Totals = 2;

    const double Jet = 3.0;                                   // speed of the jet, in speeds of the spreading (chosen)
    const double Least = 0.65, Ragged = 1.3;                  // the time of a step goes from the first to both together, one and a bit on average: an uneven front (chosen)

    [NativeDisableContainerSafetyRestriction] NativeArray<int> heapCell;
    [NativeDisableContainerSafetyRestriction] NativeArray<double> heapKey, when;
    int heapCount;

    public void Dispose() { heights.Dispose(); mud.Dispose(); totals.Dispose(); probe.Dispose(); }

    public void Execute()
    {
        BurstProbe.Check(probe);
        int cells = n * n;
        when = new NativeArray<double>(cells, Allocator.Temp);
        heapCell = new NativeArray<int>(4 * cells, Allocator.Temp);
        heapKey = new NativeArray<double>(4 * cells, Allocator.Temp);
        for (int i = 0; i < cells; i++) { when[i] = double.MaxValue; mud[i] = 0f; }

        // The time of a step in each of the 16 directions: with the sea's help or against it, as a swimmer in a river.
        var time = new NativeArray<double>(WavePassJob.Ways, Allocator.Temp);
        double carried = carryX * carryX + carryY * carryY;
        for (int d = 0; d < WavePassJob.Ways; d++)
        {
            double dx = WavePassJob.Dx(d), dy = WavePassJob.Dy(d), l = math.sqrt(dx * dx + dy * dy), along = (dx * carryX + dy * carryY) / l;
            time[d] = l / (along + math.sqrt(along * along + 1.0 - carried));
        }

        Start();
        while (heapCount > 0)
        {
            int i = Pop(out double t);
            if (t > when[i]) continue;
            if (t > far) break;
            int cx = i % n, cy = i / n;
            double slow = Least + Ragged * Rough(cx, cy);
            for (int d = 0; d < WavePassJob.Ways; d++)
            {
                int dx = WavePassJob.Dx(d), dy = WavePassJob.Dy(d), X = cx + dx, Y = cy + dy, k = Y * n + X;
                if (X < 0 || Y < 0 || X >= n || Y >= n || heights[k] >= 0f || !Open(cx, cy, dx, dy)) continue;
                double then = t + time[d] * slow;
                if (then >= when[k]) continue;
                when[k] = then;
                Push(then, k);
            }
        }

        // A jet thins out with the root of the distance once past its core; the rest is what has settled.
        double body = 0.35 * far + core;
        for (int i = 0; i < cells; i++)
        {
            if (when[i] >= far) continue;
            double left = 1.0 - when[i] / far, thin = math.sqrt(body / (body + when[i]));
            mud[i] = (float)(strength * thin * math.sqrt(math.min(1.0, 3.0 * left)) * (0.45 + 0.55 * left)); // it ends in a front, as they do, and not little by little
            int edge = math.min(math.min(i % n, n - 1 - i % n), math.min(i / n, n - 1 - i / n));
            if (edge < 6) mud[i] = (float)(mud[i] * (edge / 6.0)); // if the sea takes it out of the grid, not cut straight
            totals[TotalCells] += 1.0;
            double ex = i % n + 0.5 - x, ey = i / n + 0.5 - y;
            totals[TotalFarthest] = math.max(totals[TotalFarthest], math.sqrt(ex * ex + ey * ey));
        }
        for (int pass = 0; pass < 2; pass++) UnderShore();
    }

    // Under the shore too, or the water beside it would look clean.
    void UnderShore()
    {
        for (int i = 0; i < n * n; i++)
        {
            if (heights[i] < 0f || mud[i] != 0f) continue;
            int cx = i % n, cy = i / n, count = 0;
            double sum = 0.0;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int X = cx + dx, Y = cy + dy;
                    if (X < 0 || Y < 0 || X >= n || Y >= n || mud[Y * n + X] <= 0f) continue;
                    sum += mud[Y * n + X];
                    count++;
                }
            if (count > 0) mud[i] = (float)(-sum / count); // under 0 until all are done: it does not feed the next one
        }
        for (int i = 0; i < n * n; i++) if (mud[i] < 0f) mud[i] = -mud[i];
    }

    // The first water: along the jet while there is sea before it; with none, the nearest cell of sea.
    void Start()
    {
        bool wet = false;
        int steps = (int)math.ceil(2.0 * core) + 1;
        for (int s = 0; s <= steps; s++)
        {
            double l = 0.5 * s;
            int X = (int)math.floor(x + l * axisX), Y = (int)math.floor(y + l * axisY);
            if (X < 0 || Y < 0 || X >= n || Y >= n) break;
            if (heights[Y * n + X] >= 0f) { if (wet) break; continue; }
            wet = true;
            Seed(l / Jet, Y * n + X);
        }
        if (wet) return;
        const int near = 12;
        int best = -1;
        double nearest = near * near;
        for (int Y = math.max(0, (int)y - near); Y < math.min(n, (int)y + near + 1); Y++)
            for (int X = math.max(0, (int)x - near); X < math.min(n, (int)x + near + 1); X++)
            {
                double ex = X + 0.5 - x, ey = Y + 0.5 - y, q = ex * ex + ey * ey;
                if (heights[Y * n + X] >= 0f || q >= nearest) continue;
                nearest = q;
                best = Y * n + X;
            }
        if (best >= 0) Seed(0.0, best);
    }

    void Seed(double t, int cell)
    {
        if (t >= when[cell]) return;
        when[cell] = t;
        Push(t, cell);
    }

    // Nothing goes between two cells of land that touch by a corner, nor over the side of a long step.
    bool Open(int cx, int cy, int dx, int dy)
    {
        if (dx == 0 || dy == 0) return true;
        int ax = dx > 0 ? 1 : -1, ay = dy > 0 ? 1 : -1;
        if (dx * dx + dy * dy == 2) return heights[cy * n + cx + ax] < 0f || heights[(cy + ay) * n + cx] < 0f;
        int bx = dx == 2 || dx == -2 ? ax : 0, by = dy == 2 || dy == -2 ? ay : 0;
        return heights[(cy + ay) * n + cx + ax] < 0f && heights[(cy + by) * n + cx + bx] < 0f;
    }

    // Two smooth noises, waves of 16 and 6 cells, 0 to 1. The grid is tied to the mouth, so they do not move with the picture.
    double Rough(int cx, int cy) => 0.6 * Smooth.Noise(cx / 14.0, cy / 14.0, salt) + 0.4 * Smooth.Noise(cx / 6.0, cy / 6.0, salt + 101u);

    static bool Before(double ka, int ca, double kb, int cb) => ka < kb || ka == kb && ca < cb;

    void Push(double key, int cell)
    {
        if (heapCount >= heapCell.Length) return;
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

    // Noise of one value per whole point, 0 to 1.
    internal static class Smooth
    {
        public static double Noise(double x, double y, uint salt)
        {
            int x0 = (int)math.floor(x), y0 = (int)math.floor(y);
            double u = x - x0, v = y - y0;
            u = u * u * (3.0 - 2.0 * u);
            v = v * v * (3.0 - 2.0 * v);
            return (1.0 - v) * ((1.0 - u) * Hash(x0, y0, salt) + u * Hash(x0 + 1, y0, salt)) + v * ((1.0 - u) * Hash(x0, y0 + 1, salt) + u * Hash(x0 + 1, y0 + 1, salt));
        }

        static double Hash(int x, int y, uint salt)
        {
            uint k = (uint)x * 0x9E3779B1u ^ (uint)y * 0x85EBCA77u ^ (salt + 77u) * 0xC2B2AE3Du;
            k ^= k >> 15;
            k *= 0x2C1B3C6Du;
            k ^= k >> 12;
            k *= 0x297A2D39u;
            k ^= k >> 15;
            return (k >> 8) * (1.0 / 16777216.0);
        }
    }
}

// H5d: one mouth's mud over the rows of a picture that it touches. Where two meet, the water is as muddy as both together.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct PlumeReadJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> mud;
    [ReadOnly] public NativeArray<float> from;
    public int w, n, row, left, right;                        // the rectangle: from this row, between these columns
    public double originX, originY, step;                     // of the picture's first point and between points, in cells of the grid

    public void Execute(int j)
    {
        int y = row + j;
        double gy = originY + y * step - 0.5;
        int y0 = (int)math.floor(gy);
        if (y0 < 0 || y0 >= n - 1) return;
        double v = gy - y0;
        for (int x = left; x < right; x++)
        {
            double gx = originX + x * step - 0.5;
            int x0 = (int)math.floor(gx);
            if (x0 < 0 || x0 >= n - 1) continue;
            double u = gx - x0;
            int k = y0 * n + x0;
            double s = (1.0 - v) * ((1.0 - u) * from[k] + u * from[k + 1]) + v * ((1.0 - u) * from[k + n] + u * from[k + n + 1]);
            if (s <= 0.0) continue;
            int i = y * w + x;
            mud[i] = (float)(1.0 - (1.0 - mud[i]) * (1.0 - s));
        }
    }
}

// H5d: the bar of sand before one mouth, where its jet slows down: a half moon under the water. It only raises the bottom, and never
// up to the surface.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct BarJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> heights, bar;
    public int w, row, left, right;
    public double originX, originY, step;                     // of the picture's first point from the mouth, in distances to the bar
    public double axisX, axisY, strength;
    public float sea;
    public uint salt;

    const double Crest = 0.0004;                              // of the water left over it
    const double Deepest = 0.04;                              // of the sea where a bar can stand, as the beaches of H5b
    const double Thick = 0.42, Edge = 0.55;                   // half of it, in distances; and the cosine at its two ends

    public void Execute(int j)
    {
        int y = row + j;
        double py = originY + y * step;
        for (int x = left; x < right; x++)
        {
            int i = y * w + x;
            double h = heights[i], deep = (double)sea - h;
            if (deep <= Crest || deep >= Deepest) continue;
            double px = originX + x * step, r = math.sqrt(px * px + py * py);
            if (r < 0.3 || r > 1.5) continue;
            double cos = (px * axisX + py * axisY) / r;
            if (cos <= Edge) continue;
            double uneven = PlumeJob.Smooth.Noise(4.0 * px, 4.0 * py, salt) - 0.5;
            double off = (r - 1.0 + 0.35 * (1.0 - cos) + 0.22 * uneven) / Thick, across = 1.0 - off * off; // its ends bend back to the shore
            if (across <= 0.0) continue;
            double along = (cos - Edge) / (1.0 - Edge), s = math.min(1.0, 1.4 * strength * across * math.min(1.0, 2.5 * along) * (1.0 - deep / Deepest));
            if (s <= 0.0) continue;
            heights[i] = (float)(h + (deep - Crest) * s);
            bar[i] = math.max(bar[i], (float)s);
        }
    }
}
