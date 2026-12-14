using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// The loops over a whole grid that were still plain C# (2026-12-14, PL-14). Found by timing every method:
// a picture from closer spent most of its time reading the sea and the climate point by point, and a change of
// Age, going over the planet grid eight times and scheduling 3,600 tiny jobs for the ocean.
//
// - Same bits: each Execute is the formula it replaces, in double and rounded when stored. The editor's plain C# does its
//   float sums in double between one store and the next, and Burst and the phone's compiler do not; written out, all three agree.
// - DisableSafetyChecks, in every job of NoiseLab: the editor's range checks took half of the time and the phone does not have
//   them, so the editor now measures what matters. They are still made with Burst off, and so in half of the Burst check.
// - A solver whose passes are a few microseconds each is ONE job with its passes inside, four cells at a time: handing every
//   pass to the workers cost more than the pass. The ocean's solves do not depend on one another, so they run at once.
public partial class NoiseLab
{
    // Rows in parallel with Burst, or one after the other in plain C#.
    static void Rows<T>(T job, int rows, bool burst) where T : struct, IJobFor
    {
        if (burst) job.ScheduleParallel(rows, 8, default).Complete();
        else for (int r = 0; r < rows; r++) job.Execute(r);
    }

    static void Once<T>(T job, bool burst) where T : struct, IJob
    {
        if (burst) job.Schedule().Complete(); else job.Execute();
    }

    static NativeArray<T> In<T>(T[] a) where T : struct => new NativeArray<T>(a, Allocator.TempJob);
    static NativeArray<T> Out<T>(int length) where T : struct => new NativeArray<T>(length, Allocator.TempJob, NativeArrayOptions.UninitializedMemory);

    // C + E · PV with the three curves (CombineHeight).
    void CombineSplines(float[] target, float[] c, float[] e, float[] p, int w)
    {
        (NativeArray<float>, NativeArray<float>) Knots(System.Collections.Generic.List<Vector2> points)
        {
            var xs = new NativeArray<float>(points.Count, Allocator.TempJob);
            var ys = new NativeArray<float>(points.Count, Allocator.TempJob);
            for (int i = 0; i < points.Count; i++) { xs[i] = points[i].x; ys[i] = points[i].y; }
            return (xs, ys);
        }
        var (cx, cy) = Knots(curves[0]);
        var (ex, ey) = Knots(curves[1]);
        var (px, py) = Knots(curves[2]);
        using NativeArray<float> nc = In(c), ne = In(e), np = In(p), result = Out<float>(target.Length);
        Rows(new CombineJob { c = nc, e = ne, p = np, cx = cx, cy = cy, ex = ex, ey = ey, px = px, py = py, result = result, w = w }, target.Length / w, useBurst);
        result.CopyTo(target);
        cx.Dispose(); cy.Dispose(); ex.Dispose(); ey.Dispose(); px.Dispose(); py.Dispose();
    }

    // A field of the ocean's regions at the points of a big picture.
    float[] ReadRegions(OceanRegion[] regions, System.Func<OceanRegion, float[]> pick, int first, int cols, int rows, Vector2 origin, float step)
    {
        int cells = regions[0].nx * regions[0].ny;
        var result = new float[cols * rows];
        using NativeArray<float> field = Out<float>(regions.Length * cells), output = Out<float>(result.Length);
        for (int k = 0; k < regions.Length; k++) NativeArray<float>.Copy(pick(regions[k]), 0, field, k * cells, cells);
        Rows(new RegionPictureJob
        {
            field = field, output = output, first = first, cols = cols, originX = origin.x, originY = origin.y, step = step,
            oceanN = OceanN, perView = OceanPerView, stride = OceanStride, latitudeSpan = LatitudeSpan,
            wrapW = planet ? regions[0].nx : 0, period = PlanetPeriod
        }, rows, useBurst);
        output.CopyTo(result);
        return result;
    }

    // Lakes at every point of a grid whose points are (x + (i + half)·step, …): LakeIn, and NoLake where `shown` is sea.
    // which: the lake of each point, −1 = none.
    void ReadLakes(byte[] lakes, int[] which, float[] shown, float[] ground, int w, float x, float y, float half, float step)
    {
        if (rivers.lakes == 0)
        {
            System.Array.Clear(lakes, 0, lakes.Length);
            if (which != null) for (int i = 0; i < which.Length; i++) which[i] = -1;
            return;
        }
        var closedBytes = new byte[rivers.lakes];
        for (int k = 0; k < closedBytes.Length; k++) closedBytes[k] = rivers.closed[k] ? (byte)1 : (byte)0;
        using NativeArray<float> s = In(shown), g = In(ground), water = In(rivers.water), salt = In(rivers.salt);
        using NativeArray<byte> closed = In(closedBytes), result = Out<byte>(lakes.Length);
        using NativeArray<int> lake = In(rivers.lake), id = Out<int>(lakes.Length);
        Rows(new LakeReadJob
        {
            shown = s, ground = g, water = water, salt = salt, closed = closed, lake = lake, result = result, which = id, w = w, gridW = RiverW, gridH = RiverH,
            x0 = x, y0 = y, half = half, step = step, threshold = threshold, period = PlanetPeriod, latitudeSpan = LatitudeSpan, perView = RiverPerView
        }, lakes.Length / w, useBurst);
        result.CopyTo(lakes);
        if (which != null) id.CopyTo(which);
    }

    // The frames around an age, mixed: what the maps read of the erosion.
    void MixFrames(float age)
    {
        int cells = RiverW * RiverH;
        float t = Mathf.Clamp01(age) * (ErosionKeys - 1);
        int k = Mathf.Min((int)t, ErosionKeys - 2);
        t -= k;
        using NativeArray<float> before = In(erosionFrames[0]), a = In(erosionFrames[k]), b = In(erosionFrames[k + 1]),
            sa = In(sedimentFrames[k]), sb = In(sedimentFrames[k + 1]), keep = Out<float>(cells), rock = Out<float>(cells), laid = Out<float>(cells);
        Rows(new KeepLandJob { before = before, a = a, b = b, sa = sa, sb = sb, keep = keep, rock = rock, laid = laid, w = RiverW, t = t }, RiverH, useBurst);
        Rows(new KeepSeaJob { before = before, keep = keep, w = RiverW, h = RiverH }, RiverH, useBurst);
        // New arrays: the keys of what reads them say when they change, but a caller may still hold the old ones.
        erosionKeep = keep.ToArray();
        erosionRockAt = rock.ToArray();
        sedimentAt = laid.ToArray();
    }
}

[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct CombineJob : IJobFor
{
    [ReadOnly] public NativeArray<float> c, e, p, cx, cy, ex, ey, px, py;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    public int w;

    // ScalarSpline.Evaluate (Islands.PCG.Fields), over NativeArrays.
    static float Evaluate(NativeArray<float> xs, NativeArray<float> ys, float t)
    {
        int n = xs.Length;
        if (t <= xs[0]) return ys[0];
        if (t >= xs[n - 1]) return ys[n - 1];
        int lo = 0, hi = n - 1;
        while (lo < hi - 1)
        {
            int mid = (lo + hi) >> 1;
            if (t < xs[mid]) hi = mid; else lo = mid;
        }
        float span = (float)((double)xs[hi] - xs[lo]);
        if (span <= 0f) return ys[lo];
        float at = (float)(((double)t - xs[lo]) / span);
        return (float)(ys[lo] + at * ((double)ys[hi] - ys[lo]));
    }

    public void Execute(int y)
    {
        for (int i = y * w; i < (y + 1) * w; i++)
            result[i] = (float)(Evaluate(cx, cy, c[i]) + (double)Evaluate(ex, ey, e[i]) * Evaluate(px, py, p[i]));
    }
}

// A field of the ocean's regions at the points of a big picture, as RegionSampleJob at those of the view. One row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RegionPictureJob : IJobFor
{
    [ReadOnly] public NativeArray<float> field;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> output;
    public int first, cols, oceanN, perView, wrapW; // wrapW > 0 on a planet: one region wrapW × oceanN, read round it
    public float originX, originY, step, stride, latitudeSpan, period;

    static float Mix(float a, float b, float t) => (float)(a + ((double)b - a) * t);

    public void Execute(int row)
    {
        float y = (float)(originY + (row + 0.5) * step), gy = math.clamp((float)(((double)y + latitudeSpan) * perView - 0.5), 0f, oceanN - 1);
        int y0 = math.min((int)gy, oceanN - 2);
        float ty = (float)((double)gy - y0);
        for (int col = 0; col < cols; col++)
        {
            float x = (float)(originX + (col + 0.5) * step);
            if (wrapW > 0)
            {
                float gx = PlanetGrid.X(x, period, perView);
                int ix = (int)math.floor(gx), xa = (ix + wrapW) % wrapW, xb = (ix + 1) % wrapW, a = y0 * wrapW, b = a + wrapW;
                float tx = (float)((double)gx - ix);
                output[row * cols + col] = Mix(Mix(field[a + xa], field[a + xb], tx), Mix(field[b + xa], field[b + xb], tx), ty);
                continue;
            }
            float t = (float)((double)x / stride);
            int k = (int)math.floor(t);
            output[row * cols + col] = Mix(Region(k - first, x, y0, ty), Region(k + 1 - first, x, y0, ty), (float)((double)t - k));
        }
    }

    float Region(int k, float x, int y0, float ty)
    {
        int n = oceanN;
        float gx = math.clamp((float)((x - ((double)stride * (first + k) - 8.0)) * perView - 0.5), 0f, n - 1);
        int x0 = math.min((int)gx, n - 2), i = k * n * n + y0 * n + x0;
        float tx = (float)((double)gx - x0);
        return Mix(Mix(field[i], field[i + 1], tx), Mix(field[i + n], field[i + n + 1], tx), ty);
    }
}

// NearClimate (NoiseLab.Zoom), one row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct NearClimateJob : IJobFor
{
    [ReadOnly] public NativeArray<float> heights, smooth, warm, rain, sorted;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> temp, moist;
    public int w, below, land;
    public float lapseRate, aridity, aridityFrom;

    float Rank(float v)
    {
        int lo = 0, hi = sorted.Length;
        while (lo < hi)
        {
            int mid = (lo + hi) >> 1;
            if (sorted[mid] < v) lo = mid + 1; else hi = mid;
        }
        return math.saturate((float)((double)(lo - below) / land));
    }

    public void Execute(int y)
    {
        for (int i = y * w; i < (y + 1) * w; i++)
        {
            float t = math.saturate((float)(warm[i] - lapseRate * ((double)Rank(heights[i]) - Rank(smooth[i]))));
            temp[i] = t;
            moist[i] = math.saturate((float)(rain[i] + (t >= aridityFrom ? aridity * (0.5 - t) : 0.0)));
        }
    }
}

// ShadeHeights (NoiseLab.Erosion), one row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct ShadeJob : IJobFor
{
    [ReadOnly] public NativeArray<float> heights;
    [NativeDisableParallelForRestriction] public NativeArray<Color32> pixels;
    public int w, rows;
    public float threshold, k;

    static float Dot(float3 a, float3 b) => (float)((double)a.x * b.x + (double)a.y * b.y + (double)a.z * b.z);

    static float3 Unit(float x, float y, float z)
    {
        var v = new float3(x, y, z);
        float by = (float)(1.0 / (float)math.sqrt((double)Dot(v, v)));
        return new float3((float)((double)by * x), (float)((double)by * y), (float)((double)by * z));
    }

    float At(int x, int y) => math.max(threshold, heights[math.clamp(y, 0, rows - 1) * w + math.clamp(x, 0, w - 1)]);

    public void Execute(int y)
    {
        float3 light = Unit(-1f, 1f, 1.2f);
        for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            if (heights[i] < threshold) continue;
            float3 normal = Unit((float)(-((double)At(x + 1, y) - At(x - 1, y)) * k), (float)(-((double)At(x, y + 1) - At(x, y - 1)) * k), 1f);
            float f = math.max(0.25f, (float)((double)Dot(normal, light) / light.z));
            Color32 c = pixels[i];
            pixels[i] = new Color32((byte)math.min(255f, (float)((double)c.r * f)), (byte)math.min(255f, (float)((double)c.g * f)), (byte)math.min(255f, (float)((double)c.b * f)), 255);
        }
    }
}

static class PlanetGrid
{
    // x in view widths → column of a planet grid, 0 = the centre of the first one.
    public static float X(float x, float period, int perView) => (float)((x - (double)period * math.floor((float)((double)x / period))) * perView - 0.5);
}

// LakeIn (NoiseLab.Rivers), one row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct LakeReadJob : IJobFor
{
    [ReadOnly] public NativeArray<float> shown, ground, water, salt;
    [ReadOnly] public NativeArray<byte> closed;
    [ReadOnly] public NativeArray<int> lake;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<byte> result;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<int> which;
    public int w, gridW, gridH, perView;
    public float x0, y0, half, step, threshold, period, latitudeSpan;

    public void Execute(int row)
    {
        float y = (float)(y0 + ((double)row + half) * step);
        float gy = (float)(((double)y + latitudeSpan) * perView - 0.5);
        int cy0 = (int)math.floor(gy);
        for (int col = 0; col < w; col++)
        {
            int i = row * w + col, id = -1;
            byte found = 0;
            if (shown[i] >= threshold)
            {
                float above = (float)((double)ground[i] - threshold), x = (float)(x0 + ((double)col + half) * step);
                float gx = PlanetGrid.X(x, period, perView);
                int cx0 = (int)math.floor(gx);
                for (int k = 0; k < 4; k++)
                {
                    int cy = cy0 + (k >> 1);
                    if (cy < 0 || cy >= gridH) continue;
                    int l = lake[cy * gridW + (cx0 + (k & 1) + gridW) % gridW];
                    if (l < 0) continue;
                    if (above < water[l]) { id = l; found = closed[l] != 0 ? (byte)2 : (byte)1; break; } // ClosedLake, OpenLake
                    if (above < salt[l]) { id = l; found = 3; } // Salt
                }
            }
            result[i] = found;
            which[i] = id;
        }
    }
}

// RaiseInland (NoiseLab.Seas) with InlandAt, one row per index.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RaiseInlandJob : IJobFor
{
    [NativeDisableParallelForRestriction] public NativeArray<float> heights;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<int> which;
    [ReadOnly] public NativeArray<int> lake, lakeSea, body;
    public int w, gridW, gridH, perView;
    public float x0, y0, step, threshold, raised, period, latitudeSpan;

    public void Execute(int row)
    {
        float y = (float)(y0 + (double)row * step);
        for (int col = 0; col < w; col++)
        {
            int i = row * w + col, sea = heights[i] >= threshold ? 0 : At((float)(x0 + (double)col * step), y);
            which[i] = sea;
            if (sea > 0) heights[i] = raised;
        }
    }

    int At(float x, float y)
    {
        float gx = PlanetGrid.X(x, period, perView);
        float gy = (float)(((double)y + latitudeSpan) * perView - 0.5);
        int cx0 = (int)math.floor(gx), cy0 = (int)math.floor(gy), found = -1, flooded = 0;
        float nearest = float.MaxValue;
        for (int k = 0; k < 4; k++)
        {
            int cx = cx0 + (k & 1), cy = cy0 + (k >> 1);
            if (cy < 0 || cy >= gridH) continue;
            int c = cy * gridW + (cx + gridW) % gridW, id = lake[c];
            if (id >= 0) flooded = math.max(flooded, lakeSea[id]);
            if (body[c] < 0) continue;
            float dx = (float)((double)gx - cx), dy = (float)((double)gy - cy), far = (float)((double)dx * dx + (double)dy * dy);
            if (far < nearest) { nearest = far; found = body[c]; }
        }
        if (found >= 0) return found;
        if (flooded > 0) return flooded;
        for (int cy = math.max(0, cy0 - 2); cy <= math.min(gridH - 1, cy0 + 3); cy++)
            for (int cx = cx0 - 2; cx <= cx0 + 3; cx++)
            {
                int c = cy * gridW + (cx + gridW) % gridW;
                float dx = (float)((double)gx - cx), dy = (float)((double)gy - cy), far = (float)((double)dx * dx + (double)dy * dy);
                if (body[c] >= 0 && far < nearest) { nearest = far; found = body[c]; }
            }
        return math.max(0, found);
    }
}

// MixFrames, the land: the share of its height each cell keeps, its rock and its sediment at an age.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct KeepLandJob : IJobFor
{
    [ReadOnly] public NativeArray<float> before, a, b, sa, sb;
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> keep, rock, laid;
    public int w;
    public float t;

    public void Execute(int y)
    {
        for (int i = y * w; i < (y + 1) * w; i++)
        {
            double now = a[i] + ((double)b[i] - a[i]) * t;
            rock[i] = (float)now;
            laid[i] = (float)(sa[i] + ((double)sb[i] - sa[i]) * t);
            keep[i] = before[i] > 1e-6f ? math.saturate((float)(now / before[i])) : 1f;
        }
    }
}

// And the sea: a sea cell takes the mean of the land around it, so the land the fine height has there follows its
// neighbours. It only reads land cells and only writes sea cells, so the rows do not depend on one another.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct KeepSeaJob : IJobFor
{
    [ReadOnly] public NativeArray<float> before;
    [NativeDisableParallelForRestriction] public NativeArray<float> keep;
    public int w, h;

    public void Execute(int y)
    {
        for (int x = 0; x < w; x++)
        {
            int i = y * w + x;
            if (before[i] > 1e-6f) continue;
            float sum = 0f;
            int count = 0;
            for (int d = 0; d < 8; d++)
            {
                int c = RiverFlowJob.Neighbour(x, y, d, w, h, true);
                if (c < 0 || before[c] <= 1e-6f) continue;
                sum = (float)((double)sum + keep[c]);
                count++;
            }
            if (count == 0) continue;
            float marked = (float)(-2.0 - (double)sum / count); // as it was written first, for the same bits
            keep[i] = (float)(-2.0 - marked);
        }
    }
}

// The Stommel solve, whole: every pass, and the error left (NoiseLab.SolveStommel, OceanResidual).
//
// Within a row each cell waits for the one before it, so row by row there is nothing to do at once. The rows of one
// parity do not read one another, though: Solve keeps them apart and goes up the columns, four rows at a time. The same
// sums in the same order as OceanSorJob, which is what runs (and is compared with this) with Burst off.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct OceanSolveJob : IJob
{
    public OceanSorJob sor;                      // omega is set here
    [ReadOnly] public NativeArray<float> init;   // length 0 = all 0
    public NativeArray<float> stats;             // the error, the ω used
    public float omega, safeOmega, tolerance;
    public int passes;

    public void Execute() => Attempts(true);

    public void Attempts(bool wide)
    {
        Attempt(omega, passes, wide);
        if (!(stats[0] < tolerance)) Attempt(safeOmega, 2 * passes, wide);
    }

    void Attempt(float w, int count, bool wide)
    {
        if (init.Length == 0) for (int i = 0; i < sor.psi.Length; i++) sor.psi[i] = 0f;
        else NativeArray<float>.Copy(init, sor.psi);
        sor.omega = w;
        if (wide && sor.n % 8 == 0)
        {
            BurstProbe.Check(sor.probe);
            Solve(count);
        }
        else
        {
            int rows = (sor.n + 1) / 2;
            for (int p = 0; p < count; p++)
            {
                sor.parity = 0;
                for (int r = 0; r < rows; r++) sor.Execute(r);
                sor.parity = 1;
                for (int r = 0; r < rows; r++) sor.Execute(r);
            }
        }
        stats[0] = Residual();
        stats[1] = w;
    }

    const int Pad = 4;

    void Solve(int count)
    {
        // Column x of one parity: its rows one after the other, from x·stride + Pad. The cell before the first of the odd
        // rows is the south wall, the one after the last of the even rows the north's (0). Column nx: 0, the edge when nothing wraps.
        int nx = sor.nx, half = sor.n / 2, stride = half + 2 * Pad;
        var even = new NativeArray<float>((nx + 1) * stride, Allocator.Temp);
        var odd = new NativeArray<float>((nx + 1) * stride, Allocator.Temp);
        var evenSea = new NativeArray<float>(nx * half, Allocator.Temp);
        var oddSea = new NativeArray<float>(nx * half, Allocator.Temp);
        var evenBeta = new NativeArray<float>(half, Allocator.Temp);
        var oddBeta = new NativeArray<float>(half, Allocator.Temp);
        var evenForce = new NativeArray<float>(half, Allocator.Temp);
        var oddForce = new NativeArray<float>(half, Allocator.Temp);
        for (int r = 0; r < half; r++)
        {
            evenBeta[r] = sor.beta[2 * r]; oddBeta[r] = sor.beta[2 * r + 1];
            evenForce[r] = sor.force[2 * r]; oddForce[r] = sor.force[2 * r + 1];
        }
        for (int x = 0; x < nx; x++)
        {
            odd[x * stride + Pad - 1] = sor.south;
            for (int r = 0; r < half; r++)
            {
                int a = 2 * r * nx + x, b = a + nx;
                even[x * stride + Pad + r] = sor.psi[a];
                odd[x * stride + Pad + r] = sor.psi[b];
                evenSea[x * half + r] = sor.sea[a];
                oddSea[x * half + r] = sor.sea[b];
            }
        }
        for (int p = 0; p < count; p++)
        {
            Half(even, odd, 0, evenSea, evenBeta, evenForce, half, stride);
            Half(odd, even, 1, oddSea, oddBeta, oddForce, half, stride);
        }
        for (int x = 0; x < nx; x++)
            for (int r = 0; r < half; r++)
            {
                sor.psi[2 * r * nx + x] = even[x * stride + Pad + r];
                sor.psi[(2 * r + 1) * nx + x] = odd[x * stride + Pad + r];
            }
    }

    // One parity. north: where the row above lies in the other parity (the same place for the even rows, one more for the odd).
    void Half(NativeArray<float> own, [ReadOnly] NativeArray<float> other, int north, [ReadOnly] NativeArray<float> sea,
              [ReadOnly] NativeArray<float> beta, [ReadOnly] NativeArray<float> force, int half, int stride)
    {
        float h = sor.h, k = sor.eps / (h * h), omega = sor.omega;
        int nx = sor.nx;
        for (int x = nx - 1; x >= 0; x--)
        {
            int at = x * stride + Pad, right = (x < nx - 1 ? x + 1 : sor.wrap ? 0 : nx) * stride + Pad, left = (x > 0 ? x - 1 : sor.wrap ? nx - 1 : nx) * stride + Pad;
            for (int r = 0; r < half; r += 4)
            {
                float4 wet = sea.ReinterpretLoad<float4>(x * half + r);
                if (!math.any(wet != 0f)) continue;
                float4 b = beta.ReinterpretLoad<float4>(r), f = force.ReinterpretLoad<float4>(r), psi = own.ReinterpretLoad<float4>(at + r);
                float4 e = own.ReinterpretLoad<float4>(right + r), w = own.ReinterpretLoad<float4>(left + r);
                float4 no = other.ReinterpretLoad<float4>(at + r + north), so = other.ReinterpretLoad<float4>(at + r + north - 1);
                float4 diag = 4f * k + b / h;
                float4 target = (k * (e + w + no + so) + b * e / h - f) / diag;
                own.ReinterpretStore(at + r, math.select(psi, psi + omega * (target - psi), wet != 0f));
            }
        }
    }

    float P(int x, int y)
    {
        int nx = sor.nx;
        if (sor.wrap) x = x < 0 ? x + nx : x >= nx ? x - nx : x;
        return y < 0 ? sor.south : x < 0 || x >= nx || y >= sor.n ? 0f : sor.psi[y * nx + x];
    }

    // Mean |error of the equation| over the sea, relative to the mean |wind curl|.
    float Residual()
    {
        float eps = sor.eps, h = sor.h;
        double res = 0.0, scale = 0.0;
        for (int y = 0; y < sor.n; y++)
            for (int x = 0; x < sor.nx; x++)
            {
                if (sor.sea[y * sor.nx + x] == 0) continue;
                float c = P(x, y), e = P(x + 1, y), w = P(x - 1, y), no = P(x, y + 1), so = P(x, y - 1);
                res += math.abs(eps * (e + w + no + so - 4f * c) / (h * h) + sor.beta[y] * (e - c) / h - sor.force[y]);
                scale += math.abs(sor.force[y]);
            }
        return scale > 0.0 ? (float)(res / scale) : 0f;
    }
}

// The wind's pressure, whole (NoiseLab.Flow): the two colours of the board apart, four cells of a row at a time. The same
// sums as FlowSorJob, which is what runs with Burst off. A wall and the outside hold pressure 0, so adding them changes nothing.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct FlowSolveJob : IJob
{
    public FlowSorJob sor;
    public int passes;

    const int Pad = 4;

    public void Execute()
    {
        BurstProbe.Check(sor.probe);
        int fw = sor.fw, fh = sor.fh, stride = ((fw + 1) / 2 + 3) / 4 * 4 + 2 * Pad, size = (fh + 2) * stride;
        // Cell (x, y) is in the colour (x + y) & 1, at (y + 1)·stride + Pad + x / 2.
        var p0 = new NativeArray<float>(size, Allocator.Temp);
        var p1 = new NativeArray<float>(size, Allocator.Temp);
        var div0 = new NativeArray<float>(size, Allocator.Temp);
        var div1 = new NativeArray<float>(size, Allocator.Temp);
        var open0 = new NativeArray<float>(size, Allocator.Temp); // neighbours that are not walls; 0 = leave the cell as it is
        var open1 = new NativeArray<float>(size, Allocator.Temp);
        for (int y = 0; y < fh; y++)
            for (int x = 0; x < fw; x++)
            {
                int c = y * fw + x, to = (y + 1) * stride + Pad + x / 2;
                if (sor.solid[c] != 0) continue;
                int n = 0;
                if (x == 0 || sor.solid[c - 1] == 0) n++;
                if (x == fw - 1 || sor.solid[c + 1] == 0) n++;
                if (y == 0 || sor.solid[c - fw] == 0) n++;
                if (y == fh - 1 || sor.solid[c + fw] == 0) n++;
                if (((x + y) & 1) == 0) { p0[to] = sor.p[c]; div0[to] = sor.div[c]; open0[to] = n; }
                else { p1[to] = sor.p[c]; div1[to] = sor.div[c]; open1[to] = n; }
            }
        for (int k = 0; k < passes; k++)
        {
            Colour(p0, p1, div0, open0, 0, stride);
            Colour(p1, p0, div1, open1, 1, stride);
        }
        for (int y = 0; y < fh; y++)
            for (int x = 0; x < fw; x++)
            {
                int at = (y + 1) * stride + Pad + x / 2;
                if (sor.solid[y * fw + x] == 0) sor.p[y * fw + x] = ((x + y) & 1) == 0 ? p0[at] : p1[at];
            }
    }

    void Colour(NativeArray<float> own, [ReadOnly] NativeArray<float> other, [ReadOnly] NativeArray<float> div, [ReadOnly] NativeArray<float> open, int colour, int stride)
    {
        float omega = sor.omega;
        for (int y = 0; y < sor.fh; y++)
        {
            int row = (y + 1) * stride + Pad, first = (y + colour) & 1; // x of the row's first cell of this colour
            for (int i = 0; i < (sor.fw + 1) / 2; i += 4)
            {
                int at = row + i;
                float4 n = open.ReinterpretLoad<float4>(at), p = own.ReinterpretLoad<float4>(at);
                float4 sum = other.ReinterpretLoad<float4>(at - 1 + first) + other.ReinterpretLoad<float4>(at + first)
                           + other.ReinterpretLoad<float4>(at - stride) + other.ReinterpretLoad<float4>(at + stride);
                float4 next = (sum - div.ReinterpretLoad<float4>(at)) / math.max(n, 1f);
                own.ReinterpretStore(at, math.select(p, p + omega * (next - p), n != 0f));
            }
        }
    }
}

// What each cell adds to the rivers (Runoff, RiverRunoff) or, with `lakes`, what it takes from a lake (LakeLoss).
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RunoffJob : IJobFor
{
    [ReadOnly] public NativeArray<float> heights, temps, rains;
    [ReadOnly] public NativeArray<int> body;      // length 0 = no inland seas
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> result;
    public int w;
    public float threshold, evaporation, frozenBelow, lakeEvaporation;
    public bool lakes;

    public void Execute(int y)
    {
        for (int i = y * w; i < (y + 1) * w; i++)
        {
            float thawed = math.saturate((float)((double)temps[i] / frozenBelow));
            if (lakes) result[i] = (float)((double)lakeEvaporation * evaporation * temps[i] - (double)rains[i] * thawed);
            else result[i] = heights[i] >= threshold || (body.Length > 0 && body[i] > 0) ? (float)((double)math.max(0f, (float)(rains[i] - (double)evaporation * temps[i])) * thawed) : 0f;
        }
    }
}

// Where the water of each cell ends, following it down (Basins). counts: land cells that end in a closed lake.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct BasinsJob : IJob
{
    [ReadOnly] public NativeArray<int> dir;
    public NativeArray<int> basin, counts;
    public int w, h;
    public bool wrap;

    public void Execute()
    {
        for (int i = 0; i < basin.Length; i++) basin[i] = dir[i] == -1 ? -1 : -2; // −2: not known yet
        var path = new NativeList<int>(1024, Allocator.Temp);
        for (int i = 0; i < basin.Length; i++)
        {
            if (basin[i] != -2) continue;
            path.Clear();
            int c = i;
            while (true)
            {
                path.Add(c);
                int down = dir[c] < 0 ? -1 : RiverFlowJob.Neighbour(c % w, c / w, dir[c], w, h, wrap);
                if (down < 0 || dir[down] == -1) break; // a closed lake's bottom, or a mouth
                c = down;
                if (basin[c] != -2) { c = basin[c]; break; }
            }
            for (int p = 0; p < path.Length; p++) basin[path[p]] = c;
        }
        int inland = 0;
        for (int i = 0; i < basin.Length; i++) if (basin[i] >= 0 && dir[basin[i]] == RiverLakesJob.Sink) inland++;
        counts[0] = inland;
    }
}

// The bodies of water under a level, joined by any of the eight neighbours (LabelSeas gives them their names).
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct LabelJob : IJob
{
    [ReadOnly] public NativeArray<float> height;
    public NativeArray<int> body;
    public NativeList<int> size;
    public NativeList<byte> pole;
    public int w, h;
    public float level;

    public void Execute()
    {
        var stack = new NativeArray<int>(body.Length, Allocator.Temp, NativeArrayOptions.UninitializedMemory);
        for (int i = 0; i < body.Length; i++) body[i] = height[i] < level ? -2 : -1; // −2: not known yet
        for (int s = 0; s < body.Length; s++)
        {
            if (body[s] != -2) continue;
            int id = size.Length, top = 0, n = 0;
            byte atPole = 0;
            body[s] = id;
            stack[top++] = s;
            while (top > 0)
            {
                int c = stack[--top];
                n++;
                for (int d = 0; d < 8; d++)
                {
                    int k = RiverFlowJob.Neighbour(c % w, c / w, d, w, h, true);
                    if (k < 0) { atPole = 1; continue; }
                    if (body[k] != -2) continue;
                    body[k] = id;
                    stack[top++] = k;
                }
            }
            size.Add(n);
            pole.Add(atPole);
        }
    }
}

// The statistics of ComputeRivers, and the balance: what rains is what reaches the sea or evaporates in the lakes.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct RiverStatsJob : IJob
{
    [ReadOnly] public NativeArray<float> height, filled, flow, runoff;
    [ReadOnly] public NativeArray<byte> land;
    [ReadOnly] public NativeArray<int> dir;
    public NativeArray<double> sums; // fallen, arrived
    public NativeArray<float> tops;  // the deepest hollow, the largest mouth
    public NativeArray<int> counts;  // dry, raised, mouths, the cell of the largest
    public int w, h;
    public bool wrap;
    public float cellFlow, riverFrom;

    public void Execute()
    {
        double fallen = 0.0, arrived = 0.0;
        float deepest = 0f, biggest = 0f;
        int dry = 0, raised = 0, mouths = 0, cell = -1;
        for (int i = 0; i < land.Length; i++)
        {
            if (land[i] == 0) continue;
            fallen += runoff[i];
            if (runoff[i] <= 0f) dry++;
            float depth = (float)((double)filled[i] - height[i]);
            if (depth > 0f) raised++;
            deepest = math.max(deepest, depth);
            int down = dir[i] < 0 ? -1 : RiverFlowJob.Neighbour(i % w, i / w, dir[i], w, h, wrap);
            if (dir[i] == RiverLakesJob.Sink || (down >= 0 && dir[down] != -1)) continue;
            arrived += flow[i]; // a mouth: the next cell is sea
            if ((double)flow[i] * cellFlow >= riverFrom) mouths++;
            if (flow[i] > biggest) { biggest = flow[i]; cell = i; }
        }
        sums[0] = fallen; sums[1] = arrived;
        tops[0] = deepest; tops[1] = biggest;
        counts[0] = dry; counts[1] = raised; counts[2] = mouths; counts[3] = cell;
    }
}

// The soil water of the planet grid (EnsureSoil).
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct SoilJob : IJob
{
    [ReadOnly] public NativeArray<float> height, flow, sediment, water, salt; // sediment: length 0 = none
    [ReadOnly] public NativeArray<int> lake, body, dir;                        // body: length 0 = no inland seas
    [ReadOnly] public NativeArray<byte> closed;
    public NativeArray<float> soil;
    public int w, h;
    public float threshold, cellFlow, river, depth, ofSediment;

    bool Sea(int i) => height[i] < threshold && (body.Length == 0 || body[i] == 0);

    public void Execute()
    {
        for (int i = 0; i < soil.Length; i++)
        {
            if (Sea(i)) continue;
            int id = lake[i];
            float above = (float)((double)height[i] - threshold);
            if (id >= 0 && closed[id] != 0 && above < math.max(water[id], salt[id])) continue; // salt
            float q = (float)((double)flow[i] * cellFlow / river);
            float wet = id >= 0 && closed[id] == 0 && above < water[id] ? 1f : (float)((double)q * q / (1.0 + (double)q * q));
            float deep = sediment.Length > 0 ? (float)((double)ofSediment * sediment[i] / ((double)sediment[i] + depth)) : 0f;
            soil[i] = (float)(1.0 - (1.0 - wet) * (1.0 - deep));
            // The sea cell of a mouth takes the most of the rivers that reach it: without it the
            // banks would fade before the coast.
            int down = dir[i] < 0 ? -1 : RiverFlowJob.Neighbour(i % w, i / w, dir[i], w, h, true);
            if (down >= 0 && Sea(down)) soil[down] = math.max(soil[down], soil[i]);
        }
    }
}
