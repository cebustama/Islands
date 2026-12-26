using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

// PL-14, R2b: water one can read. Asked for by Claudio on 2026-12-23. Research: Documentation~/research/2026-12-23-river-legible.md.
//
// - Flecks of foam, leaves and logs go down with the current: in the window one walks in, and in the pictures of 305 m and 1.2 km.
//   Only drawn: the cells, the current and the code of the map are the same with them or without. Where each is: DriftJob.
// - Their clock is the seconds of the one who walks, the same that carry a swimmer: by turns, nobody moves and the water stands still.
// - Idle (the button, or the space bar): time goes by on its own, at Idle speed, until something happens to the body. Then by turns again.
// - They read a field of the current of their own, fixed to the world and with room around: the tiles one walks on would need their
//   neighbours made, some 250 ms each.
public partial class NoiseLab
{
    float flecks = 0.5f, driftwood = 0.5f, idleSpeed = 1f, moonFoam = 0.7f, glints = 0.5f; // not of the map: as the hour
    double driftClock;               // s, 0 to DriftJob.Round
    bool idleOn;
    int idleTicks;                   // those a battery still asks for
    float idleAt, driftDue;

    const int DriftAround = 128, DriftGrid = 128; // units: the room around a picture, and where a field may begin
    const double DriftReach = 96.0;               // units, 57 m: the farthest from its anchor
    const float IdleEvery = 0.5f, DriftEvery = 0.1f; // s between two ticks of the body, and between two pictures of the water

    sealed class DriftField
    {
        public string key;
        public long x, y;
        public int pixel, n;
        public float[] flowX, flowY, white;       // null = no river near
    }

    DriftField drift;
    float driftFieldMs, driftJobMs, driftDrawMs;
    int driftSeen, driftLogs;
    Color32[] driftBase, driftPixels;             // the picture with nothing afloat nor over it; and the one shown
    double3 driftSky = new double3(1.0);
    double driftMoon;                             // 0 to 1: how much the foam shines over what is lit
    bool driftHeat;

    bool DriftWanted => (flecks > 0f || driftwood > 0f) && CellsShown && RiversAvailable && !makingTile && bigScale <= 1f / 1024f && (WalkOn || cellGlyphs == 0);

    bool IdleAvailable => CellsShown && bigScale <= 1f / 1024f;

    void DriftSliders()
    {
        if (!IdleAvailable) return;
        flecks = R2(Slider("Flecks", flecks, 0f, 1f, "0.00", "Foam and leaves that go down with the water of a river, to see where it runs and how fast; more of them in a rapid. Only drawn. 0 = none."));
        driftwood = R2(Slider("Driftwood", driftwood, 0f, 1f, "0.00", "Logs, 3 to 12 m long, that go down with the river, along the current, and turn where it does. They do not block nor carry anyone yet. 0 = none."));
        if (WalkOn) moonFoam = R2(Slider("Moon foam", moonFoam, 0f, 1f, "0.00", "At night, how much the foam and the white water shine with the moon, over what the moon lights the rest: a rapid can be told by its foam. By the light of the moon: none with a new one. 0 = as dark as all the rest."));
        if (WalkOn) glints = R2(Slider("Glints", glints, 0f, 1f, "0.00", "At night, sparks of the moon on the river: many on the white water, a few where it is calm. They come and go while time goes by, with Idle or walking. By the light of the moon: none with a new one. 0 = none."));
    }

    void DriftTime()
    {
        idleSpeed = R2(Slider("Idle speed", idleSpeed, 0.5f, 20f, "0.0", "How many seconds go by in each of yours with Idle on. 1 = the water at its own speed.", 0.5f));
        driftClock = Slider("Drift time", (float)driftClock, 0f, (float)DriftJob.Round, "0.0", "The clock of what floats, in seconds: play it to see the water run with nobody moving. Walking, resting and Idle move it too.", 0.5f);
    }

    void IdleButton()
    {
        if (!IdleAvailable) return;
        bool before = GUI.changed;
        GUILayout.BeginHorizontal();
        if (GUILayout.Button(new GUIContent(idleOn ? "Idle: on" : "Idle: off", "Off, by turns: time goes by only with what you do. On: it goes by on its own until something that matters happens; then it is by turns again. What matters is chosen in Time and stops. Also the space bar."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f))) SetIdle(!idleOn, "by hand");
        GUILayout.Label(idleWhy, GUILayout.Height(30f));
        GUILayout.EndHorizontal();
        GUI.changed = before;
    }

    void SetIdle(bool on, string why)
    {
        if (on == idleOn) return;
        if (on && WalkOn && BodyStops) { idleWhy = AdventureOver ? "the adventure is over" : "no strength: wait for it to come back"; return; }
        if (on && battery != null) return;
        idleOn = on;
        idleAt = Time.unscaledTime;
        idleWhy = "";
        idleHere = false;
        if (WalkOn) TraceSay(on ? "idle" : "by turns", WalkerCell, "why", why);
    }

    // OnGUI: the space bar, but while a number is being written.
    bool IdleKey(Event e)
    {
        if (e.type != EventType.KeyDown || e.keyCode != KeyCode.Space || typing != null || !CellsShown || bigScale > 1f / 1024f) return false;
        SetIdle(!idleOn, "the space bar");
        e.Use();
        return true;
    }

    // A warning is given once, when the body goes past one of these, and not for as long as it lasts. The first is chosen: NoiseLab.Sections.
    static readonly double[] ColdMarks = { 36.5, 35.0, 32.0, 29.0 }, HotMarks = { 37.5, 38.5, 40.0, 41.5 };

    void DriftGoesBy(double seconds)
    {
        driftClock += seconds;
        driftClock -= DriftJob.Round * System.Math.Floor(driftClock / DriftJob.Round);
    }

    // Update, before the body and the steps. True = time went by, or is going by, on its own.
    bool IdleStep()
    {
        if (!idleOn) return false;
        float now = Time.unscaledTime;
        if (bigPicture == null || battery != null || !CellsShown || bigScale > 1f / 1024f) { idleOn = false; return false; }
        if (WalkOn && BodyStops) { SetIdle(false, "spent"); return false; }
        if (walkGoing || restMode != 0 || restLeft > 0.0 || playing != null || GUIUtility.hotControl != 0) { idleAt = now; return false; }
        if (bigDirty || dirty || recordWant) return true;
        double gone = System.Math.Min(1.0, now - idleAt) * idleSpeed;
        if (!WalkOn)
        {
            if (now >= driftDue) { idleAt = now; DriftGoesBy(gone); DriftAgain(0.0); }
            return true;
        }
        int k = WalkWindowReady ? WalkerCell : -1;
        if (k < 0) return true;
        if (now < idleAt + IdleEvery)
        {
            if (now >= driftDue) DriftAgain(gone);
            return true;
        }
        idleAt = now;
        IdleTick(k, gone);
        return true;
    }

    // So many seconds of the one who walks, still or afloat. Something that matters: by turns again, and the line under the picture says what.
    void IdleTick(int k, double gone)
    {
        bool swims = walkMode[k] == StepRule.Swim, wasSpent = body.spent;
        double before = body.celsius, strong = body.strength, slow = swims ? CurrentAt(k) : 0.0, fast = slow;
        bool day = SunHere.z >= 0.0;
        if (!stopsRead) ReadStops(null);
        SpendTime(k, gone, swims ? BodyRule.Float : BodyRule.Still);
        walkCarried = 0;
        walkNote = "";
        if (swims && walkFlowX != null && walkCurrent > 0)
        {
            int i = k % walkAcross, j = k / walkAcross, ci = i, cj = j;
            walkCarried = Carry(ref i, ref j, k, gone);
            fast = CurrentAt(j * walkAcross + i);
            SetView(ViewX + (long)(i - ci) * WalkCell, ViewY + (long)(j - cj) * WalkCell);
        }
        TraceStood(k, gone, walkCarried);
        AdventureCheck(k);
        string tide = TideStop(k, walkCarried != 0), why = !bodyOn ? null : body.spent && !wasSpent ? "no strength left" : BodyStop(before, body.celsius);
        if (why == null && bodyOn && stopRested && strong < BodyRule.Most(body) - 1e-6 && body.strength >= BodyRule.Most(body) - 1e-6) why = "your strength is back";
        if (why == null && stopCurrent && slow <= stopCurrentAt && fast > stopCurrentAt) why = $"the river takes you at {fast:0.0} m/s";
        if (why == null) why = tide;
        if (why == null && stopNoticed && senseNote != "") why = senseNote; // NoiseLab.Animals
        if (why == null && stopSun && day != SunHere.z >= 0.0) why = day ? "the sun has set" : "the sun has risen";
        TellNotice();
        if (AdventureOver) { SetIdle(false, "the end"); idleTicks = 0; }
        else if (why != null) { SetIdle(false, why); idleWhy = why; walkNote = "by turns: " + why; idleTicks = 0; }
        viewStale = true;
        bigDirty = true;
        if (rec != null) { playValue = (float)driftClock; recordWant = true; } // NoiseLab.Record
    }

    // ---------------------------------------------------------------------------------
    // The field
    // ---------------------------------------------------------------------------------

    // The current around a picture whose corner is (x, y) and is `span` units wide. Kept until the picture leaves it or the map changes.
    DriftField MakeDriftField(long x, long y, int span, bool burst)
    {
        int pixel = span <= 1024 ? WalkCell : 4 * WalkCell, n = (span + 2 * DriftAround + DriftGrid) / pixel;
        long fx = FloorDiv(x - DriftAround, DriftGrid) * DriftGrid, fy = FloorDiv(y - DriftAround, DriftGrid) * DriftGrid;
        string key = $"{CellTileKey()}|{fx}|{fy}|{pixel}|{n}";
        if (drift != null && drift.key == key) return drift;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        bool keepFlow = bedFlowWanted;
        float[] keepX = bedFlowX, keepY = bedFlowY, keepWhite = bedWhite;
        try
        {
            bedFlowWanted = true;
            var land = new float[n * n];
            for (int i = 0; i < land.Length; i++) land[i] = threshold + 1f; // the sea is left out when drawing
            RiverBed(fx, fy, pixel, n, n, burst, land, out _, out _);
            drift = new DriftField { key = key, x = fx, y = fy, pixel = pixel, n = n, flowX = bedFlowX, flowY = bedFlowY, white = bedWhite };
        }
        finally
        {
            bedFlowWanted = keepFlow;
            bedFlowX = keepX;
            bedFlowY = keepY;
            bedWhite = keepWhite;
        }
        driftFieldMs = (float)watch.Elapsed.TotalMilliseconds;
        return drift;
    }

    sealed class Afloat { public double[] x, y; public float[] shown, dirX, dirY, size; public byte[] leaf; }

    // What floats over a rectangle of the world, at a time of the clock.
    Afloat AfloatAt(DriftField f, long x, long y, int span, double clock, bool logs, bool burst)
    {
        int side = logs ? 48 : f.pixel == WalkCell ? 8 : 16, room = (int)DriftReach + 16;
        long cellX = FloorDiv(x - room, side), cellY = FloorDiv(y - room, side);
        int across = (int)(FloorDiv(x + span + room, side) - cellX) + 1, rows = (int)(FloorDiv(y + span + room, side) - cellY) + 1, count = across * rows;
        using NativeArray<float> fx = In(f.flowX), fy = In(f.flowY), white = In(f.white ?? new float[1]);
        using NativeArray<double> ox = new NativeArray<double>(count, Allocator.TempJob), oy = new NativeArray<double>(count, Allocator.TempJob);
        using NativeArray<float> shown = new NativeArray<float>(count, Allocator.TempJob), dx = new NativeArray<float>(count, Allocator.TempJob), dy = new NativeArray<float>(count, Allocator.TempJob), size = new NativeArray<float>(count, Allocator.TempJob);
        using NativeArray<byte> leaf = new NativeArray<byte>(count, Allocator.TempJob);
        Rows(new DriftJob
        {
            flowX = fx, flowY = fy, white = white, fieldX = f.x, fieldY = f.y, fieldPixel = f.pixel, wide = f.n, high = f.n,
            x = ox, y = oy, shown = shown, dirX = dx, dirY = dy, size = size, leaf = leaf, across = across, side = side, cellX = cellX, cellY = cellY,
            clock = clock, life = logs ? 60.0 : 15.0, fades = logs ? 4.0 : 2.0, reach = DriftReach, metres = KmPerView * 1000.0 / UnitsPerView, by = walkCurrent,
            share = logs ? 0.25 * driftwood : (f.pixel == WalkCell ? 0.7 : 0.35) * flecks, logs = logs, seed = (uint)seed * 0x9E3779B1u + (logs ? 16u : 15u) * 7919u
        }, rows, burst);
        return new Afloat { x = ox.ToArray(), y = oy.ToArray(), shown = shown.ToArray(), dirX = dx.ToArray(), dirY = dy.ToArray(), size = size.ToArray(), leaf = leaf.ToArray() };
    }

    // ---------------------------------------------------------------------------------
    // The picture
    // ---------------------------------------------------------------------------------

    static readonly Color32 FoamColour = new Color32(0xF4, 0xFA, 0xFC, 255), LeafColour = new Color32(0xE0, 0xA8, 0x3C, 255), LogColour = new Color32(0x9A, 0x6E, 0x42, 255), LogEdge = new Color32(0x3A, 0x26, 0x16, 255);

    // Whether what floats shows on this cell of the picture: water that runs, with no stone on it, and not under who walks.
    bool DriftCell(int k, int walker)
    {
        if (k == walker || cellTypes[k] > CellJob.Shallow || cellThings != null && (cellThings[k] & CoverRule.KindBits) == CoverRule.Boulder) return false;
        return WalkOn ? walkFlowX != null && (walkFlowX[k] != 0f || walkFlowY[k] != 0f) : bigHeights[k] >= threshold;
    }

    // Flecks and logs over a square picture of `wide` pixels and `across` cells, at this time of the clock.
    void DrawDrift(Color32[] pixels, int wide, int across, double clock)
    {
        driftSeen = driftLogs = 0;
        if (!DriftWanted || drift == null || drift.flowX == null || cellTypes == null || cellTypes.Length != across * across) return;
        int span = across * closePixel, block = wide / across, walker = WalkOn ? WalkerCell : -1;
        double perPixel = span / (double)wide, metres = KmPerView * 1000.0 / UnitsPerView;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        Afloat small = flecks > 0f ? AfloatAt(drift, closeX, closeY, span, clock, false, useBurst) : null, logs = driftwood > 0f ? AfloatAt(drift, closeX, closeY, span, clock, true, useBurst) : null;
        driftJobMs = (float)watch.Elapsed.TotalMilliseconds;
        void Put(int px, int py, Color32 c, float a, double shines = 0.0)
        {
            if (px < 0 || py < 0 || px >= wide || py >= wide) return;
            int k = py / block * across + px / block;
            if (!DriftCell(k, walker)) return;
            if (driftSky.x < 1.0 || driftSky.y < 1.0 || driftSky.z < 1.0)
            {
                double3 by = HourRule.With(math.lerp(driftSky, math.max(driftSky, MoonOnFoam), shines), fireLit != null && k < fireLit.Length ? fireLit[k] : 0.0);
                c = new Color32((byte)(c.r * by.x), (byte)(c.g * by.y), (byte)(c.b * by.z), 255);
            }
            pixels[py * wide + px] = Color32.Lerp(pixels[py * wide + px], c, a);
        }
        if (small != null)
        {
            int dot = Mathf.Max(1, 3 * block / 8);
            for (int o = 0; o < small.shown.Length; o++)
            {
                if (small.shown[o] <= 0f) continue;
                int px = (int)System.Math.Floor((small.x[o] - closeX) / perPixel - 0.5 * (dot - 1)), py = (int)System.Math.Floor((small.y[o] - closeY) / perPixel - 0.5 * (dot - 1));
                if (px <= -dot || py <= -dot || px >= wide || py >= wide) continue;
                driftSeen++;
                for (int j = 0; j < dot; j++)
                    for (int i = 0; i < dot; i++) Put(px + i, py + j, small.leaf[o] != 0 ? LeafColour : FoamColour, 0.9f * small.shown[o], small.leaf[o] != 0 ? 0.0 : driftMoon);
            }
        }
        if (logs != null)
        {
            double thick = System.Math.Max(0.6, 0.32 / metres / perPixel), edge = block > 1 ? 1.2 : 0.0; // half: thicker than they are, to be seen
            for (int o = 0; o < logs.shown.Length; o++)
            {
                if (logs.shown[o] <= 0f) continue;
                double cx = (logs.x[o] - closeX) / perPixel, cy = (logs.y[o] - closeY) / perPixel, half = 0.5 * logs.size[o] / metres / perPixel, dx = logs.dirX[o], dy = logs.dirY[o];
                double rx = System.Math.Abs(dx) * half + thick + edge, ry = System.Math.Abs(dy) * half + thick + edge;
                if (cx + rx < 0 || cy + ry < 0 || cx - rx > wide || cy - ry > wide) continue;
                driftLogs++;
                for (int py = (int)(cy - ry) - 1; py <= (int)(cy + ry) + 1; py++)
                    for (int px = (int)(cx - rx) - 1; px <= (int)(cx + rx) + 1; px++)
                    {
                        double ex = px + 0.5 - cx, ey = py + 0.5 - cy, along = ex * dx + ey * dy, off = System.Math.Abs(ey * dx - ex * dy), past = System.Math.Max(0.0, System.Math.Abs(along) - half), far = System.Math.Sqrt(off * off + past * past);
                        if (far <= thick) Put(px, py, LogColour, logs.shown[o]);
                        else if (far <= thick + edge) Put(px, py, LogEdge, 0.8f * logs.shown[o]);
                    }
            }
        }
        driftDrawMs = (float)watch.Elapsed.TotalMilliseconds;
    }

    // The end of a window one walks in: what floats, and over it the signs. `pixels`: with the light of the hour.
    void FinishWalk(Color32[] pixels, bool heat, bool dim)
    {
        driftHeat = heat;
        driftSky = dim ? HourRule.Light(SunHere.z, MoonLight) : new double3(1.0);
        driftBase = null;
        driftMoon = dim ? moonFoam * MoonLight : 0.0;
        glintMoon = dim && glints > 0f ? MoonLight * CoverRule.Ramp(-SunHere.z, 0.0, 0.1) : 0.0; // none before the sun is down
        glintWhite = null;
        if ((driftMoon > 0.0 || glintMoon > 0.0) && walkFlowX != null) MoonOnWhite(pixels);
        if (DriftWanted && walkFlowX != null)
        {
            MakeDriftField(closeX, closeY, walkAcross * WalkCell, useBurst);
            driftBase = (Color32[])pixels.Clone();
            DrawDrift(pixels, WalkPixels, walkAcross, driftClock);
        }
        if (driftBase == null && (PlacesMove || FiresMove)) driftBase = (Color32[])pixels.Clone(); // no river, but lights, condors or a fire
        DrawGlints(pixels, driftClock);
        WalkSigns(pixels, driftClock);
    }

    // Sparks of the moon on the river (Claudio, 2026-12-23: «más místico, como con destellos»). No state: each cell has a rhythm of its own, 2 to 4 s,
    // a whole number of times in the round of the clock, and a die in each of its turns says whether there is one, where in the cell and how large.
    double glintMoon;                // 0 to 1: the light of the moon there is for them
    float[] glintWhite;              // of each cell of the window: −1 = no river to see, 0 = calm, 1 = all white
    int glintsSeen;
    static readonly Color32 GlintColour = new Color32(0xF2, 0xF8, 0xFF, 255);
    const int GlintUse = 7001;       // draws (AdventureRule.Draw)

    void DrawGlints(Color32[] pixels, double clock)
    {
        glintsSeen = 0;
        int across = walkAcross, block = WalkPixels / across;
        if (glintMoon <= 0.0 || glintWhite == null || glintWhite.Length != across * across) return;
        long left = FloorDiv(closeX, WalkCell), low = FloorDiv(closeY, WalkCell);
        for (int k = 0; k < glintWhite.Length; k++)
        {
            if (glintWhite[k] < 0f) continue;
            int x = (int)(left + k % across), y = (int)(low + k / across);
            uint own = AdventureRule.Draw(x, y, GlintUse);
            int turns = 150 + (int)(own % 150u);
            double t = clock / DriftJob.Round * turns + (own >> 16) / 65536.0;
            int turn = (int)System.Math.Floor(t);
            double into = (t - turn) / 0.35; // it shines in the first third of its turn: up, and down
            if (into >= 1.0) continue;
            uint die = AdventureRule.Draw(x, y, GlintUse + 1 + turn % turns);
            if ((die & 0xFFFFu) / 65536.0 >= glints * glintMoon * (0.04 + 0.4 * glintWhite[k])) continue;
            double shine = 1.0 - System.Math.Abs(2.0 * into - 1.0);
            shine = shine * shine * (3.0 - 2.0 * shine);
            int cx = k % across * block + (int)((die >> 16 & 0xFFu) * (uint)block >> 8), cy = k / across * block + (int)((die >> 24) * (uint)block >> 8);
            double large = (AdventureRule.Draw(x, y, GlintUse + 301 + turn % turns) & 0xFFu) / 255.0, arm = (0.4 + 1.6 * large * large * large) * block * shine, halo = 0.5 * arm; // most of them small, a few that call the eye
            glintsSeen++;
            Spark(cx, cy, shine);
            for (int b = -(int)halo; b <= (int)halo; b++)
                for (int a = -(int)halo; a <= (int)halo; a++)
                {
                    double far = System.Math.Sqrt(a * a + b * b) / (halo + 1.0);
                    if (far < 1.0) Spark(cx + a, cy + b, 0.6 * shine * (1.0 - far));
                }
            for (int a = 1; a <= arm; a++) // a star of four points
            {
                double fades = shine * (1.0 - a / (arm + 1.0));
                Spark(cx + a, cy, fades);
                Spark(cx - a, cy, fades);
                Spark(cx, cy + a, fades);
                Spark(cx, cy - a, fades);
            }
        }

        void Spark(int px, int py, double a)
        {
            if (px < 0 || py < 0 || px >= WalkPixels || py >= WalkPixels || glintWhite[py / block * across + px / block] < 0f) return;
            pixels[py * WalkPixels + px] = Color32.Lerp(pixels[py * WalkPixels + px], GlintColour, (float)a);
        }
    }

    static readonly double3 MoonOnFoam = new double3(0.86, 0.93, 1.0);

    // The white water of a window already dark: what was white before the night is lit again, as far as the moon goes.
    void MoonOnWhite(Color32[] pixels)
    {
        int across = walkAcross, block = WalkPixels / across, walker = WalkerCell;
        double3 most = math.max(driftSky, MoonOnFoam);
        glintWhite = new float[across * across];
        for (int k = 0; k < across * across; k++)
        {
            if (!DriftCell(k, walker)) { glintWhite[k] = -1f; continue; }
            double foam = 0.0;
            double3 by = HourRule.With(driftSky, fireLit != null && k < fireLit.Length ? fireLit[k] : 0.0);
            for (int y = 0; y < block; y++)
                for (int x = 0, p = (k / across * block + y) * WalkPixels + k % across * block; x < block; x++, p++)
                {
                    double3 day = math.min(new double3(pixels[p].r, pixels[p].g, pixels[p].b) / by, 255.0);
                    double white = CoverRule.Ramp(day.x, 110.0, 190.0); // water is blue: only foam has this much red
                    foam += white;
                    white *= driftMoon;
                    if (white <= 0.0) continue;
                    double3 lit = math.lerp(day * by, day * math.max(by, most), white);
                    pixels[p] = new Color32((byte)(lit.x + 0.5), (byte)(lit.y + 0.5), (byte)(lit.z + 0.5), 255);
                }
            glintWhite[k] = (float)(foam / (block * block));
        }
    }

    void WalkSigns(Color32[] pixels, double clock)
    {
        if (CleanWanted) CleanPicture(pixels, clock); // NoiseLab.Film
        double fires = Slides ? Time.unscaledTime % DriftJob.Round : clock; // a fire is alive by turns too: NoiseLab.Flames
        FiresTremble(pixels, fires);
        DrawDark(pixels, WalkPixels); // NoiseLab.Senses
        Nearer(pixels, WalkPixels); // NoiseLab.Near: from here on, by the cells that are shown
        DrawFlames(pixels, WalkPixels, fires);
        DrawPlaceMarks(pixels, WalkPixels); // NoiseLab.Places
        DrawFloaters(pixels, WalkPixels); // NoiseLab.Wood
        DrawSenses(pixels, WalkPixels);
        DrawPlacesOver(pixels, WalkPixels, clock);
        if (cleanDraw) return; // the world alone: NoiseLab.Film
        DrawOdours(pixels, WalkPixels, clock);
        if (GameOn || battery != null && hunting) DrawWind(pixels, WalkPixels); // NoiseLab.Bag
        else DrawBreeze(pixels, WalkPixels);
        DrawGoal(pixels, WalkPixels); // NoiseLab.Goal
        DrawAdventure(pixels, WalkPixels); // NoiseLab.Adventure
        DrawBody(pixels, WalkPixels); // NoiseLab.Body
        if (driftHeat) DrawHeatScale(pixels, WalkPixels);
    }

    // The same for a picture one does not walk in.
    void FinishClose(Color32[] pixels, int n, int rows)
    {
        driftBase = null;
        driftSky = new double3(1.0);
        driftMoon = 0.0;
        if (!DriftWanted || WalkOn || n != rows) return;
        MakeDriftField(closeX, closeY, n * closePixel, useBurst);
        if (drift.flowX == null) return;
        driftBase = (Color32[])pixels.Clone();
        DrawDrift(pixels, n, n, driftClock);
    }

    // The same picture with the water farther on: nothing else is made again.
    void DriftAgain(double ahead)
    {
        driftDue = Time.unscaledTime + DriftEvery;
        if (driftBase == null || bigPicture == null || bigPicture.width * bigPicture.height != driftBase.Length) return;
        if (driftPixels == null || driftPixels.Length != driftBase.Length) driftPixels = new Color32[driftBase.Length];
        System.Array.Copy(driftBase, driftPixels, driftBase.Length);
        DrawDrift(driftPixels, bigPicture.width, WalkOn ? walkAcross : bigW, driftClock + ahead);
        if (WalkOn) { DrawGlints(driftPixels, driftClock + ahead); WalkSigns(driftPixels, driftClock + ahead); }
        bigPicture.SetPixels32(driftPixels);
        bigPicture.Apply();
    }

    string DriftSummary() => !DriftWanted || drift == null || drift.flowX == null ? "" :
        $"; afloat {driftSeen} flecks and {driftLogs} logs, the field {driftFieldMs:0.0} ms, followed in {driftJobMs:0.0}, drawn in {driftDrawMs:0.0}, {glintsSeen} glints; {(idleOn ? "idle" : "by turns")}";

    // Part of the narrows' check, over a square of the world: plain C# against Burst, the field and the window moved, and the clock gone round.
    string DriftCheck(long x, long y, int span)
    {
        float keepFlecks = flecks, keepWood = driftwood;
        DriftField keep = drift;
        try
        {
            flecks = driftwood = 1f;
            var says = new System.Text.StringBuilder("; afloat: ");
            DriftField a = MakeDriftField(x, y, span, true), b = MakeDriftField(x + 160, y + 160, span, true);
            if (a.flowX == null || b.flowX == null) return "; afloat: no river";
            foreach (bool logs in new[] { false, true })
            {
                int differ = 0, moved = 0, round = 0, seen = 0, side = logs ? 48 : a.pixel == WalkCell ? 8 : 16;
                var best = new float[9];
                foreach (double clock in new[] { 0.0, 7.3, 211.9, 598.2 })
                {
                    Afloat plain = AfloatAt(a, x, y, span, clock, logs, false), fast = AfloatAt(a, x, y, span, clock, logs, true), again = AfloatAt(a, x, y, span, clock + DriftJob.Round, logs, true), other = AfloatAt(b, x + 160, y + 160, span, clock, logs, true);
                    var there = new System.Collections.Generic.HashSet<(double, double, float, float)>();
                    for (int o = 0; o < other.shown.Length; o++) if (other.shown[o] > 0f) there.Add((other.x[o], other.y[o], other.shown[o], other.dirX[o]));
                    for (int o = 0; o < fast.shown.Length; o++)
                    {
                        if (plain.shown[o] != fast.shown[o] || plain.x[o] != fast.x[o] || plain.y[o] != fast.y[o] || plain.dirX[o] != fast.dirX[o]) differ++;
                        if (fast.shown[o] <= 0f) continue;
                        seen++;
                        if (System.Math.Abs(again.x[o] - fast.x[o]) + System.Math.Abs(again.y[o] - fast.y[o]) > 1e-3) round++;
                        bool inBoth = fast.x[o] > x + 176 && fast.y[o] > y + 176 && fast.x[o] < x + span - 16 && fast.y[o] < y + span - 16;
                        if (inBoth && !there.Contains((fast.x[o], fast.y[o], fast.shown[o], fast.dirX[o]))) moved++;
                    }
                }
                for (int s = 0; s < best.Length; s++)
                {
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    AfloatAt(a, x, y, span, 100.0 + s, logs, true);
                    best[s] = (float)watch.Elapsed.TotalMilliseconds;
                }
                System.Array.Sort(best);
                says.Append($"{(logs ? ", logs" : "flecks")} {seen} at 4 times, {differ} differ, moved {moved} change, a round of the clock {round} change, {best[4]:0.00} ms");
            }
            return says + $", the field {driftFieldMs:0.0} ms";
        }
        finally { flecks = keepFlecks; driftwood = keepWood; drift = keep; }
    }
}
