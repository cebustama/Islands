using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;

// H3: one stretch of river that wanders over its plain (see NoiseLab.Meanders). One thread; the stretches run side by side.
//
// The model of Howard and Knutson (1984) as meanderpy writes it (Z. Sylvester, Apache-2.0), already in the web lab (meander.js): each
// point moves sideways by its curvature and by that of the river above it, which counts less the farther it is; a bend that closes on
// itself is cut and left as an oxbow.
// The model is chaotic: one bit of difference ends in another river. So only + − × ÷ and √, in double. The points keep an even
// distance, so what comes from above is a running sum with one fixed factor, and no exp is needed.
[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct MeanderJob : IJob
{
    [ReadOnly] public NativeArray<double> startX, startY, startU; // the course before: cells of the planet grid from the corner; U = along it
    [ReadOnly] public NativeArray<float> heights;                 // over the sea, per points in a cell
    [ReadOnly] public NativeArray<byte> still;                    // per cell of the planet grid: 1 = a lake, where no river wanders
    public NativeList<float> x, y, u;                             // the course now
    public NativeList<float> loopX, loopY;                        // the oxbows, one after another …
    public NativeList<int> loopEnd, loopStep;                     // … where each ends and when it was cut
    public NativeList<float> oldX, oldY;                          // the course every Every steps
    public NativeList<int> oldEnd;
    public NativeArray<double> totals;
    public NativeArray<int> probe;
    public int w, h, per, steps;                                  // of heights, and points in a cell
    public double width;                                          // of the river, in cells of the planet grid
    public double belt;                                           // how far from its first line it can go: free up to here, and not at all at twice this
    public uint salt;

    public const int TotalBefore = 0, TotalAfter = 1, TotalFree = 2, TotalPoints = 3, Totals = 4;
    public const int Every = 20;

    const double Spacing = 0.5;                 // between points, in widths
    const double Carry = 0.6929882;             // exp(−2·Cf·W/D·Spacing), with Cf 0.011 and W/D 33.3 (the lab's river)
    const double Rate = 0.1;                    // widths a step, per unit of curvature × width: a third of a year of the lab's river
    const double Own = -1.0, Above = 2.5;       // of the curvature here, and of that above
    const double Neck = 1.6;                    // widths: closer than this, the river cuts through
    const int Apart = 26;                       // points along the river that do not count as a neck
    const int Held = 8;                         // points by which each end gets free
    const double Flat = 0.0008, Steep = 0.003;  // height in 1.2 km: all the movement, and none
    const double Shore = 0.0008;                // height over the sea from which it moves freely

    [NativeDisableContainerSafetyRestriction] NativeArray<double> px, py, pu, qx, qy, qu, curve, along;
    [NativeDisableContainerSafetyRestriction] NativeArray<float> ease;
    [NativeDisableContainerSafetyRestriction] NativeArray<int> head, next;
    int n, most;

    public void Dispose()
    {
        startX.Dispose(); startY.Dispose(); startU.Dispose(); heights.Dispose(); still.Dispose(); x.Dispose(); y.Dispose(); u.Dispose(); loopX.Dispose(); loopY.Dispose();
        loopEnd.Dispose(); loopStep.Dispose(); oldX.Dispose(); oldY.Dispose(); oldEnd.Dispose(); totals.Dispose(); probe.Dispose();
    }

    public void Execute()
    {
        BurstProbe.Check(probe);
        double length = 0.0;
        for (int i = 1; i < startX.Length; i++) length += Away(startX[i] - startX[i - 1], startY[i] - startY[i - 1]);
        int first = math.max(startX.Length, (int)(length / (Spacing * width)) + 2);
        most = 6 * first + 64;
        px = Doubles(); py = Doubles(); pu = Doubles(); qx = Doubles(); qy = Doubles(); qu = Doubles(); curve = Doubles(); along = Doubles();
        next = new NativeArray<int>(most, Allocator.Temp);
        int table = 1024;
        while (table < most) table *= 2;
        head = new NativeArray<int>(table, Allocator.Temp);
        Ease();

        n = startX.Length;
        for (int i = 0; i < n; i++) { px[i] = startX[i]; py[i] = startY[i]; pu[i] = startU[i]; }
        Even();
        totals[TotalBefore] = length;
        double free = 0.0;
        for (int i = 0; i < n; i++) free += EaseAt(px[i], py[i]);
        totals[TotalFree] = free / n;
        if (free > 0.02 * n)
        {
            for (int i = 1; i < n - 1; i++) // the first unevenness, that grows into bends
            {
                double dx = px[i + 1] - px[i - 1], dy = py[i + 1] - py[i - 1], l = Away(dx, dy), push = 0.3 * width * (Hash(i / 3) - 0.5) * Ends(i);
                if (l <= 0.0) continue;
                qx[i] = push * dy / l;
                qy[i] = -push * dx / l;
            }
            for (int i = 1; i < n - 1; i++) { px[i] += qx[i]; py[i] += qy[i]; }
            for (int s = 1; s <= steps; s++)
            {
                Move();
                if (s % 4 == 0) Necks(s);
                Even();
                if (s % Every == 0 && s < steps) Keep();
                if (n > most - 32) break;
            }
        }
        for (int i = 0; i < n; i++) { x.Add((float)px[i]); y.Add((float)py[i]); u.Add((float)pu[i]); }
        double after = 0.0;
        for (int i = 1; i < n; i++) after += Away(px[i] - px[i - 1], py[i] - py[i - 1]);
        totals[TotalAfter] = after;
        totals[TotalPoints] = n;
    }

    NativeArray<double> Doubles() => new NativeArray<double>(most, Allocator.Temp);
    static double Away(double dx, double dy) => math.sqrt(dx * dx + dy * dy);
    double Ends(int i) => math.min(1.0, math.min(i, n - 1 - i) / (double)Held);

    double Hash(int i)
    {
        uint k = (uint)i * 0x9E3779B1u ^ salt * 0xC2B2AE3Du;
        k ^= k >> 15;
        k *= 0x2C1B3C6Du;
        k ^= k >> 12;
        k *= 0x297A2D39u;
        k ^= k >> 15;
        return (k >> 8) * (1.0 / 16777216.0);
    }

    // How freely a river moves at each point: all on a plain, nothing on a slope, at the shore or in a lake.
    void Ease()
    {
        ease = new NativeArray<float>(w * h, Allocator.Temp);
        double run = 32.0 / per; // the slope is asked in 1.2 km
        for (int j = 1; j < h - 1; j++)
            for (int i = 1; i < w - 1; i++)
            {
                int k = j * w + i;
                if (heights[k] <= 0f || still[j / per * (w / per) + i / per] != 0) continue;
                double slope = Away(0.5 * ((double)heights[k + 1] - heights[k - 1]), 0.5 * ((double)heights[k + w] - heights[k - w])) / run;
                double far = double.MaxValue, cx = (i + 0.5) / per, cy = (j + 0.5) / per;
                for (int s = 1; s < startX.Length; s++) far = math.min(far, Beside(cx, cy, startX[s - 1], startY[s - 1], startX[s], startY[s]));
                double near = math.clamp(2.0 - math.sqrt(far) / belt, 0.0, 1.0);
                if (near <= 0.0) continue;
                ease[k] = (float)(near * math.clamp((Steep - slope) / (Steep - Flat), 0.0, 1.0) * math.clamp(heights[k] / Shore, 0.0, 1.0));
            }
    }

    // Squared distance from a point to a stretch.
    static double Beside(double cx, double cy, double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy, t = l > 0.0 ? math.clamp(((cx - ax) * dx + (cy - ay) * dy) / l, 0.0, 1.0) : 0.0;
        dx = cx - ax - t * dx;
        dy = cy - ay - t * dy;
        return dx * dx + dy * dy;
    }

    double EaseAt(double cx, double cy)
    {
        double gx = math.clamp(cx * per - 0.5, 0.0, w - 1.001), gy = math.clamp(cy * per - 0.5, 0.0, h - 1.001);
        int x0 = (int)gx, y0 = (int)gy, k = y0 * w + x0;
        double a = gx - x0, b = gy - y0;
        return (1.0 - b) * ((1.0 - a) * ease[k] + a * ease[k + 1]) + b * ((1.0 - a) * ease[k + w] + a * ease[k + w + 1]);
    }

    // One step: every point sideways, by its curvature and by what comes from above.
    void Move()
    {
        double length = 0.0;
        for (int i = 1; i < n; i++) length += Away(px[i] - px[i - 1], py[i] - py[i - 1]);
        double straight = math.max(1e-9, Away(px[n - 1] - px[0], py[n - 1] - py[0])), bent = math.clamp(length / straight, 1.0, 20.0);
        double root = bent; // its cube root, by Newton
        for (int k = 0; k < 8; k++) root = (2.0 * root + bent / (root * root)) / 3.0;
        double rate = Rate * width / (root * root), cap = 0.5 * Spacing * width; // slower the more it winds: sinuosity^(−2/3)
        for (int i = 1; i < n - 1; i++)
        {
            double dx = 0.5 * (px[i + 1] - px[i - 1]), dy = 0.5 * (py[i + 1] - py[i - 1]);
            double ddx = px[i + 1] - 2.0 * px[i] + px[i - 1], ddy = py[i + 1] - 2.0 * py[i] + py[i - 1], q = dx * dx + dy * dy;
            curve[i] = q > 0.0 ? width * (dx * ddy - dy * ddx) / (q * math.sqrt(q)) : 0.0;
        }
        curve[0] = curve[n - 1] = 0.0;
        double sum = 0.0, weight = 0.0;
        for (int i = 0; i < n; i++)
        {
            sum = sum * Carry + curve[i];
            weight = weight * Carry + 1.0;
            along[i] = Own * curve[i] + Above * sum / weight;
        }
        for (int i = 1; i < n - 1; i++)
        {
            double m = along[i] * rate * Ends(i) * EaseAt(px[i], py[i]);
            m = math.clamp(m, -cap, cap);
            double dx = px[i + 1] - px[i - 1], dy = py[i + 1] - py[i - 1], l = Away(dx, dy);
            qx[i] = l > 0.0 ? m * dy / l : 0.0;
            qy[i] = l > 0.0 ? -m * dx / l : 0.0;
        }
        for (int i = 1; i < n - 1; i++) { px[i] += qx[i]; py[i] += qy[i]; }
    }

    int Slot(double cx, double cy, double size)
    {
        int a = (int)math.floor(cx / size), b = (int)math.floor(cy / size);
        uint k = (uint)a * 0x9E3779B1u ^ (uint)b * 0x85EBCA77u;
        return (int)((k ^ (k >> 15)) & (uint)(head.Length - 1));
    }

    // Where two parts of the river have come together, it cuts through, and the bend between them is left behind.
    void Necks(int step)
    {
        double size = Neck * width, near = size * size;
        for (int i = 0; i < head.Length; i++) head[i] = -1;
        for (int i = n - 1; i >= 0; i--) // each list in the order of the river
        {
            int k = Slot(px[i], py[i], size);
            next[i] = head[k];
            head[k] = i;
        }
        int kept = 0;
        for (int i = 0; i < n; i++)
        {
            px[kept] = px[i]; py[kept] = py[i]; pu[kept] = pu[i]; // kept ≤ i: what is ahead is not touched
            kept++;
            int cut = -1;
            for (int b = -1; b <= 1; b++)
                for (int a = -1; a <= 1; a++)
                    for (int j = head[Slot(px[i] + a * size, py[i] + b * size, size)]; j >= 0; j = next[j])
                    {
                        if (j <= i + Apart || cut >= 0 && j >= cut) continue;
                        double dx = px[j] - px[i], dy = py[j] - py[i];
                        if (dx * dx + dy * dy < near) cut = j;
                    }
            if (cut < 0) continue;
            for (int j = i; j <= cut; j++) { loopX.Add((float)px[j]); loopY.Add((float)py[j]); }
            loopEnd.Add(loopX.Length);
            loopStep.Add(step);
            i = cut - 1;
        }
        n = kept;
    }

    // The points again at an even distance, on a curve through the old ones (Catmull and Rom).
    void Even()
    {
        along[0] = 0.0;
        for (int i = 1; i < n; i++) along[i] = along[i - 1] + Away(px[i] - px[i - 1], py[i] - py[i - 1]);
        double all = along[n - 1];
        int m = math.min(most, math.max(2, (int)(all / (Spacing * width) + 0.5) + 1)), s = 0;
        double step = all / (m - 1);
        for (int k = 1; k < m - 1; k++)
        {
            double at = k * step;
            while (s < n - 2 && along[s + 1] < at) s++;
            double part = along[s + 1] - along[s], t = part > 0.0 ? (at - along[s]) / part : 0.0;
            int a = math.max(0, s - 1), d = math.min(n - 1, s + 2);
            qx[k] = Through(px[a], px[s], px[s + 1], px[d], t);
            qy[k] = Through(py[a], py[s], py[s + 1], py[d], t);
            qu[k] = pu[s] + t * (pu[s + 1] - pu[s]);
        }
        qx[0] = px[0]; qy[0] = py[0]; qu[0] = pu[0];
        qx[m - 1] = px[n - 1]; qy[m - 1] = py[n - 1]; qu[m - 1] = pu[n - 1];
        n = m;
        NativeArray<double> keep = px; px = qx; qx = keep;
        keep = py; py = qy; qy = keep;
        keep = pu; pu = qu; qu = keep;
    }

    static double Through(double a, double b, double c, double d, double t) =>
        0.5 * (2.0 * b + (c - a) * t + (2.0 * a - 5.0 * b + 4.0 * c - d) * t * t + (3.0 * b - a - 3.0 * c + d) * t * t * t);

    void Keep()
    {
        for (int i = 0; i < n; i++) { oldX.Add((float)px[i]); oldY.Add((float)py[i]); }
        oldEnd.Add(oldX.Length);
    }
}
