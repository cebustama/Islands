using System.Collections.Generic;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

// PL-14: what one feels, cell by cell. Research and prototype: Documentation~/research/2026-12-22-heat-map.md.
//
// Shade hardly changes the air (in an espinal of central Chile, half a degree over the year): it changes what one feels. So this is
// not the temperature of the air but of who stands there: the air of the place, plus the sun that reaches the cell, less the snow
// nearby, plus what burns nearby.
//
// - One closed rule, HeatRule, with no state: whoever keeps the fires and the hour (mundo-islas) asks the same one. It is made for
//   the window at every step and kept nowhere, so that a fire can go out and the sun can move.
// - The sun comes in as a direction (east, north, up). NoiseLab.Hour says where it is.
// - The degrees are ours, set by what is seen (the measured ones that were found are in the note).
// - Fires and lava are only to try it: put by hand, drawn, and with no other effect. A trunk or a large boulder hides them.
public static class HeatRule
{
    public const double SunMost = 12.0;       // °C that a sun overhead adds on flat open ground
    public const double CrownLets = 0.25;     // of the sun, through a crown (crowns take 60 to 90 % of it)
    public const double SnowCools = 3.0, SnowFades = 2.5; // °C on snow; metres in which it falls to a third (e to the −1, by StepRule.Exp: the same bits everywhere)
    public const int SnowReach = 6;           // cells: over them it has faded
    public const double FireWarms = 25.0, LavaWarms = 14.0; // °C at a metre, of a fire (Fire heat) and of each cell of lava; with the square of the distance
    public const double EmbersWarm = 0.8;     // of a fire (ours: at half, the cold woke one before dawn beside a fire on the snow)
    public const double SourceReach = 20.0;   // metres
    public const double SourceMost = 45.0;    // °C, all the sources together

    // Of the sun on a slope (rise per metre to the east and to the north), under what part of the sky. The sun is a unit vector.
    public static double Sun(double sky, double riseEast, double riseNorth, double sunEast, double sunNorth, double sunUp)
    {
        if (sunUp <= 0.0) return 0.0;
        double on = (sunUp - riseEast * sunEast - riseNorth * sunNorth) / math.sqrt(1.0 + riseEast * riseEast + riseNorth * riseNorth);
        return on > 0.0 ? SunMost * sky * on : 0.0;
    }

    // Of the nearest snow, at this square of the distance in cells.
    public static double Snow(double cells2, double metres)
    {
        double reach2 = (SnowReach + 1.0) * (SnowReach + 1.0);
        return cells2 >= reach2 ? 0.0 : -SnowCools / StepRule.Exp(math.sqrt(cells2) * metres / SnowFades) * (1.0 - cells2 / reach2);
    }

    // Of one source, at this square of the distance in metres; it ends smoothly at SourceReach.
    public static double Source(double warms, double metres2)
    {
        double left = 1.0 - metres2 / (SourceReach * SourceReach);
        return left <= 0.0 ? 0.0 : warms / math.max(1.0, metres2) * left * left;
    }

    // How much of the sky is over a cell: a roof of rock hides all of it.
    public static double Sky(byte thing, byte roof) => roof != GroundCell.Sky ? 0.0 : GroundCell.Overhead(thing) ? CrownLets : 1.0;
}

[BurstCompile(FloatPrecision.Standard, FloatMode.Strict, CompileSynchronously = true, DisableSafetyChecks = true)]
struct HeatJob : IJobFor
{
    [ReadOnly] public NativeArray<byte> ground;    // with a margin of SnowReach on each side: bit 0 snow, bit 1 hides a fire, bit 2 a crown over it, bit 3 a roof
    [ReadOnly] public NativeArray<float> height;   // the same
    [ReadOnly] public NativeArray<int3> sources;   // cells from the window's first one, and 1 = lava, 2 = a torch, which only lights, 3 = embers
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> adds; // °C over the air of the place
    [WriteOnly, NativeDisableParallelForRestriction] public NativeArray<float> lit;  // light of the sources, 0 to 1 (HourRule)
    public int n, wide, margin;
    public double metres, tall, sunEast, sunNorth, sunUp, fireWarms;

    public const byte Snow = 1, Hides = 2, Crown = 4, Roof = 8;

    // Nothing that hides between the two, their own cells left out.
    bool Sees(int x, int y, int tx, int ty)
    {
        int steps = math.max(math.abs(tx - x), math.abs(ty - y));
        for (int s = 1; s < steps; s++)
        {
            int cx = x + (int)math.floor((double)((tx - x) * s) / steps + 0.5), cy = y + (int)math.floor((double)((ty - y) * s) / steps + 0.5);
            if (cx < -margin || cy < -margin || cx >= n + margin || cy >= n + margin) continue; // out of what is read: nothing known there
            if ((ground[(cy + margin) * wide + cx + margin] & Hides) != 0) return false;
        }
        return true;
    }

    public void Execute(int y)
    {
        for (int x = 0; x < n; x++)
        {
            Cell(x, y, out double sun, out double snow, out double warm, out double light);
            adds[y * n + x] = (float)(sun + snow + warm);
            lit[y * n + x] = (float)light;
        }
    }

    // One cell, by its parts, °C: NoiseLab.Trace asks for them too.
    public void Cell(int x, int y, out double sun, out double snow, out double warm, out double light)
    {
        int e = (y + margin) * wide + x + margin;
        double east = ((double)height[e + 1] - height[e - 1]) * tall / (2.0 * metres), north = ((double)height[e + wide] - height[e - wide]) * tall / (2.0 * metres);
        byte g = ground[e];
        sun = HeatRule.Sun((g & Roof) != 0 ? 0.0 : (g & Crown) != 0 ? HeatRule.CrownLets : 1.0, east, north, sunEast, sunNorth, sunUp);
        int best = int.MaxValue;
        for (int dy = -margin; dy <= margin; dy++)
            for (int dx = -margin; dx <= margin; dx++)
                if ((ground[e + dy * wide + dx] & Snow) != 0) best = math.min(best, dx * dx + dy * dy);
        snow = best != int.MaxValue ? HeatRule.Snow(best, metres) : 0.0;
        warm = light = 0.0;
        for (int s = 0; s < sources.Length; s++)
        {
            int3 at = sources[s];
            double dx = (at.x - x) * metres, dy = (at.y - y) * metres;
            if (at.z == 2)
            {
                double torch = HourRule.Lit(false, dx * dx + dy * dy);
                if (torch > light && Sees(x, y, at.x, at.y)) light = torch;
                continue;
            }
            double w = HeatRule.Source(at.z == 1 ? HeatRule.LavaWarms : at.z == 3 ? HeatRule.EmbersWarm * fireWarms : fireWarms, dx * dx + dy * dy);
            if (w <= 0.0 || !Sees(x, y, at.x, at.y)) continue; // the light ends nearer than the heat
            warm += w;
            light = math.max(light, at.z == 3 ? 0.6 * HourRule.Lit(false, 16.0 * (dx * dx + dy * dy)) : HourRule.Lit(at.z == 1, dx * dx + dy * dy)); // embers: three metres, and faint
        }
        warm = math.min(warm, HeatRule.SourceMost);
    }
}

public partial class NoiseLab
{
    // Once a game, when the body begins to be harmed by the heat: what there is against it (Claudio, 2026-12-26: there seemed to be nothing).
    bool heatTold;
    string HeatSays()
    {
        if (heatTold || !bodyOn || !GameOn || AdventureOver || body.celsius <= HarmHot || walkNote != "") return "";
        heatTold = true;
        return SunHere.z > 0.05 ? "the heat harms you, by day" : "the heat harms you, at night";
    }

    bool heatShown;
    float[] heatAdds;      // °C over the air, of each cell of the window; null = not made
    float heatMs;
    float fireWarms = (float)HeatRule.FireWarms; // °C of a fire at a metre
    // What the last window was made of: HeatPartsAt asks a cell again, by its parts.
    byte[] heatGround;
    float[] heatHeights;
    int3[] heatNear;
    double3 heatSun;
    readonly List<(long x, long y, bool lava)> heatSources = new List<(long, long, bool)>(); // cells of the world

    // °C felt, and its colour: the same everywhere and at every hour (at first it was against open ground at the same hour, and noon looked like night).
    static readonly double[] HeatAt = { -15.0, 0.0, 10.0, 17.0, 24.0, 30.0, 37.0, 46.0, 60.0 };
    static readonly Color32[] HeatIs = { Hex("E8F6FF"), Hex("2E5CF0"), Hex("4E9CF0"), Hex("B4C4C0"), Hex("C8C8A8"), Hex("FFD23C"), Hex("FF8C28"), Hex("FF3214"), Hex("8C0A28") };
    static readonly float[] HeatBy = { 0.9f, 0.8f, 0.65f, 0.15f, 0.15f, 0.6f, 0.75f, 0.85f, 0.95f }; // over the cell's own colours in grey
    static readonly Color32 LavaDark = new Color32(0xB4, 0x28, 0x08, 255), LavaLight = new Color32(0xFF, 0xB0, 0x30, 255);
    const ulong FireGlyph = 0x0810183C7E7E3C00UL, LavaGlyph = 0x0062940C62940C00UL;

    bool HeatWanted => heatShown || heightText;

    // The sky and the sea: also from farther than one walks, for the tides.
    void SkySliders()
    {
        HourSlider(); // NoiseLab.Hour
        SeasonSliders(); // NoiseLab.Season
        MoonSliders(); // NoiseLab.Tide
        if (!walking || !WalkAvailable) return;
        SwingSlider(); // NoiseLab.Air
        ExposureSliders(); // NoiseLab.Exposure
    }

    void HeatButtons()
    {
        GUILayout.BeginHorizontal();
        bool on = HeightButton(heatShown, "Heat", "What one feels on each cell, in °C: grey = at ease (17 to 24), blue to white = cold, yellow, orange and red = hot. The scale is over the window and never changes, so two places or two hours can be compared. Turns Tint off.");
        if (on && !heatShown) heightTint = false;
        heatShown = on;
        if (GUILayout.Button(new GUIContent("Fire", "To try Heat: a fire on the cell to the east of you. It only warms, lights and is drawn. Trunks and large boulders hide it."), GUILayout.MinWidth(40f), GUILayout.MaxWidth(80f), GUILayout.Height(30f)))
        {
            heatSources.Add((WalkX + 1, WalkY, false));
            TraceSay("source", WalkerCell, "what", "fire");
            bigDirty = true;
        }
        if (GUILayout.Button(new GUIContent("Lava", "To try Heat: a pool of lava 6 m across, 10 m to the east of you. It only warms, lights and is drawn."), GUILayout.MinWidth(40f), GUILayout.MaxWidth(80f), GUILayout.Height(30f)))
        {
            LavaPool(WalkX + 8, WalkY);
            TraceSay("source", WalkerCell, "what", "lava");
            bigDirty = true;
        }
        if (heatSources.Count > 0 && GUILayout.Button(new GUIContent("Put out", "Takes every fire and all the lava away."), GUILayout.MinWidth(40f), GUILayout.MaxWidth(80f), GUILayout.Height(30f)))
        {
            heatSources.Clear();
            TraceSay("put out", WalkerCell);
            bigDirty = true;
        }
        GUILayout.EndHorizontal();
        BodyControls(); // NoiseLab.Body
        ColdSliders();
        fireWarms = Slider("Fire heat", fireWarms, 0f, 60f, "0", "°C that a fire adds at one metre; it falls with the square of the distance. 25 = a campfire of some 30 kW (at a metre, about the heat of a sun overhead on who faces it). 0 = it only gives light. 60 = as it was before.", 1f);
        fireTells = Slider("Fire tells", fireTells, 0f, 20f, "0", "Metres from which a fire says, under the picture of the game, how long it has left. 0 = never.", 1f); // NoiseLab.Act
    }

    void LavaPool(long x, long y)
    {
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
                if (i * i + j * j <= 5) heatSources.Add((x + i, y + j, true));
    }

    // Of the window whose first cell is x0, y0, out of the tiles kept. What lies past them (a pole) counts as open and flat.
    float[] MakeHeat(long x0, long y0, int across, bool burst, out float[] lit)
    {
        lit = null;
        const int margin = HeatRule.SnowReach;
        int wide = across + 2 * margin;
        long left = x0 - margin, low = y0 - margin;
        byte[] types = CutTiles(cellTiles, left, low, wide, t => t.types), things = CutTiles(cellTiles, left, low, wide, t => t.things), roofs = CutTiles(cellTiles, left, low, wide, t => t.roofs);
        float[] heights = CutTiles(cellTiles, left, low, wide, t => t.heights);
        if (types == null || heights == null) return null;
        if (walkSeason < 0.0) SeasonSnows(types, CutTiles(cellTiles, left, low, wide, t => t.temp), CutTiles(cellTiles, left, low, wide, t => t.moist), roofs, null, left, low, wide); // NoiseLab.Season
        var ground = new byte[wide * wide];
        for (int k = 0; k < ground.Length; k++)
        {
            byte thing = things != null ? things[k] : CoverRule.None;
            ground[k] = (byte)((types[k] == CellJob.Snow ? HeatJob.Snow : 0) | (StepRule.Mode(types[k], thing, 0.0, 0.0) == StepRule.Blocked ? HeatJob.Hides : 0)
                               | (GroundCell.Overhead(thing) ? HeatJob.Crown : 0) | (roofs != null && roofs[k] != GroundCell.Sky ? HeatJob.Roof : 0));
        }
        var near = new List<int3>();
        int reach = (int)(HeatRule.SourceReach / WalkMetres) + 1;
        long round = WalkTilesAround * WalkN;
        foreach (var s in heatSources)
        {
            long dx = ((s.x - x0) % round + round) % round, dy = s.y - y0;
            if (dx > round / 2) dx -= round;
            if (dx > -reach && dy > -reach && dx < across + reach && dy < across + reach) near.Add(new int3((int)dx, (int)dy, s.lava ? 1 : EmbersAt(s.x, s.y) ? 3 : 0));
        }
        if (torchOn) // NoiseLab.Hunt
        {
            long dx = EastOf(x0, WalkX), dy = WalkY - y0;
            if (dx > -reach && dy > -reach && dx < across + reach && dy < across + reach) near.Add(new int3((int)dx, (int)dy, 2));
        }
        double3 sun = SunOver(y0 + across / 2);
        using var nGround = new NativeArray<byte>(ground, Allocator.TempJob);
        using var nHeight = new NativeArray<float>(heights, Allocator.TempJob);
        heatGround = ground;
        heatHeights = heights;
        heatNear = near.ToArray();
        heatSun = sun;
        using var nSources = new NativeArray<int3>(heatNear, Allocator.TempJob);
        using NativeArray<float> nAdds = Out<float>(across * across), nLit = Out<float>(across * across);
        Rows(new HeatJob { ground = nGround, height = nHeight, sources = nSources, adds = nAdds, lit = nLit, n = across, wide = wide, margin = margin, metres = WalkMetres, tall = MetresPerHeight, sunEast = sun.x, sunNorth = sun.y, sunUp = sun.z, fireWarms = fireWarms }, across, burst);
        lit = nLit.ToArray();
        return nAdds.ToArray();
    }

    double FeltAt(int k) => Celsius(bigTemp[k]) + walkAir + heatAdds[k];

    // Where the heat of a cell of the window comes from, °C: they add up to FeltAt.
    struct HeatParts
    {
        public double air, sun, snow, fire, wind, water;
        public double Sum => air + sun + snow + fire + wind + water;
    }

    HeatParts HeatPartsAt(int k)
    {
        const int margin = HeatRule.SnowReach;
        int wide = walkAcross + 2 * margin;
        var p = new HeatParts();
        if (bigTemp == null || k < 0 || k >= bigTemp.Length) return p;
        p.air = Celsius(bigTemp[k]) + walkAir;
        if (heatGround == null || heatGround.Length != wide * wide || heatHeights.Length != wide * wide) return p;
        using var ground = new NativeArray<byte>(heatGround, Allocator.Temp);
        using var heights = new NativeArray<float>(heatHeights, Allocator.Temp);
        using var near = new NativeArray<int3>(heatNear, Allocator.Temp);
        var job = new HeatJob { ground = ground, height = heights, sources = near, n = walkAcross, wide = wide, margin = margin, metres = WalkMetres, tall = MetresPerHeight, sunEast = heatSun.x, sunNorth = heatSun.y, sunUp = heatSun.z, fireWarms = fireWarms };
        job.Cell(k % walkAcross, k / walkAcross, out p.sun, out p.snow, out p.fire, out _);
        Exposed(k, p.air + p.sun + p.snow + p.fire, out p.wind, out p.water); // NoiseLab.Exposure
        return p;
    }

    // The two colours of a cell: its own in grey, and over it how it feels.
    static void HeatColours(double felt, ref Color32 dark, ref Color32 light)
    {
        Color32 to = HeatColour(felt, out float by);
        dark = Color32.Lerp(Grey(dark), Color32.Lerp(Color.black, to, 0.65f), by);
        light = Color32.Lerp(Grey(light), Color32.Lerp(to, Color.white, 0.15f), by);
    }

    static Color32 HeatColour(double felt, out float by)
    {
        int s = 0;
        while (s < HeatAt.Length - 2 && felt >= HeatAt[s + 1]) s++;
        float t = Mathf.Clamp01((float)((felt - HeatAt[s]) / (HeatAt[s + 1] - HeatAt[s])));
        by = Mathf.Lerp(HeatBy[s], HeatBy[s + 1], t);
        return Color32.Lerp(HeatIs[s], HeatIs[s + 1], t);
    }

    // The scale, over the upper edge of the window, −10 to 60 °C.
    static void DrawHeatScale(Color32[] pixels, int wide)
    {
        int left = wide * 100 / 256, across = wide * 104 / 256, high = wide / 64, top = wide - wide / 64, unit = wide / 256;
        for (int y = top - high - 11 * unit; y < top + 2 * unit; y++)
            for (int x = left - 3 * unit; x < left + across + 8 * unit; x++) pixels[y * wide + x] = new Color32(12, 14, 20, 255);
        for (int x = 0; x < across; x++)
        {
            Color32 c = HeatColour(-10.0 + 70.0 * x / across, out _);
            for (int y = top - high; y < top; y++) pixels[y * wide + left + x] = c;
        }
        for (int d = 0; d <= 60; d += 10) DrawLabel(pixels, wide, wide, left + across * (d + 10) / 70 - (d == 0 ? 3 : 6) * unit, wide - top + high + 2 * unit, d.ToString(Inv), unit);
    }

    static Color32 Grey(Color32 c)
    {
        byte g = (byte)(20 + (c.r * 54 + c.g * 183 + c.b * 19) * 5 / 8 / 256);
        return new Color32(g, g, g, 255);
    }

    // Fires and lava over the window: what each cell carries (0 = nothing, 1 = a fire, 2 = lava, 3 = embers); null = none here.
    byte[] SourcesHere(long x0, long y0, int across)
    {
        byte[] here = null;
        long round = WalkTilesAround * WalkN;
        foreach (var s in heatSources)
        {
            long dx = ((s.x - x0) % round + round) % round, dy = s.y - y0;
            if (dx >= across || dy < 0 || dy >= across) continue;
            here ??= new byte[across * across];
            here[dy * across + dx] = (byte)(s.lava ? 2 : EmbersAt(s.x, s.y) ? 3 : 1);
        }
        return here;
    }

    // At the foot of the window.
    string FeelsLine(int k)
    {
        if (!heightText || heatAdds == null || bigTemp == null) return null;
        string why = water > 0f && cellTypes[k] <= CellJob.Shallow && cellDepths[k] > 0f ? $" (water {WaterCelsius(k):0} °C)" : SunHere.z <= 0.0 ? "" : RoofedAt(k) ? " (shade of rock)" : cellThings != null && GroundCell.Overhead(cellThings[k]) ? " (shade)" : "";
        return $"{(seasons > 0f ? DateText(yearDay) + " " : "")}{HourText(walkHour)} · feels {FeltAt(k):0} °C{why}";
    }

    string HeatSummary()
    {
        if (heatAdds == null || bigTemp == null) return "heat: not made";
        double least = double.MaxValue, most = double.MinValue;
        for (int k = 0; k < heatAdds.Length; k++)
        {
            double f = FeltAt(k);
            least = System.Math.Min(least, f);
            most = System.Math.Max(most, f);
        }
        return $"heat{(heatShown ? "" : " (not shown)")}: at {HourText(walkHour)} it feels from {least:0.0} to {most:0.0} °C over the window; {heatSources.Count} cells of fire or lava; {heatMs:0.0} ms";
    }

    // Burst check, heat: the window of Walk with a fire and a pool of lava: plain C# against Burst; the same cells from a window
    // moved by 5; and how much each part does.
    string HeatCheck()
    {
        if (!RiversAvailable) return "";
        bool hadPicture = bigPicture != null, keepWalking = walking;
        BigColour keepColour = bigColour;
        float keepWanted = bigWanted, keepScale = bigScale, keepHour = walkHour, keepDay = yearDay;
        long keepX = ViewX, keepY = ViewY;
        var keepSources = new List<(long, long, bool)>(heatSources);
        try
        {
            bigColour = BigColour.Ground;
            walking = true;
            walkHour = 9f; // a sun from one side
            yearDay = ViewY < (long)LatitudeSpan * UnitsPerView ? 200f : 20f; // the winter of this half: with its snow, if it has any
            heatSources.Clear();
            MakeBigPicture(WalkScale);
            int across = walkAcross, moved = 0, differ = 0, cooler = 0, crowns = 0, roofed = 0, snow = 0;
            const int by = 5;
            long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
            for (long ty = FloorDiv(y0 - 8, WalkN); ty <= FloorDiv(y0 + across + 8, WalkN); ty++)
                for (long tx = FloorDiv(x0 - 8, WalkN); tx <= FloorDiv(x0 + across + 16, WalkN); tx++)
                    if (ty >= 0 && ty < WalkTilesHigh && !cellTiles.ContainsKey(CellTileId(tx, ty))) cellTiles[CellTileId(tx, ty)] = MakeCellTile(tx, ty);
            SetView(keepX, keepY);
            MakeBigPicture(WalkScale);
            float[] none = MakeHeat(x0, y0, across, true, out _);
            for (int k = 0; k < none.Length; k++)
            {
                if (RoofedAt(k)) roofed++;
                else if (OverheadAt(k)) crowns++;
                if (cellTypes[k] == CellJob.Snow) snow++;
            }
            heatSources.Add((x0 + across / 3, y0 + across / 2, false));
            for (int j = -2; j <= 2; j++) for (int i = -2; i <= 2; i++) heatSources.Add((x0 + 2 * across / 3 + i, y0 + across / 2 + j, true));
            float[] a = MakeHeat(x0, y0, across, false, out float[] la), lb = null;
            var ms = new float[9];
            float[] b = null;
            for (int s = 0; s < ms.Length; s++)
            {
                var watch = System.Diagnostics.Stopwatch.StartNew();
                b = MakeHeat(x0, y0, across, true, out lb);
                ms[s] = (float)watch.Elapsed.TotalMilliseconds;
            }
            System.Array.Sort(ms);
            float[] c = MakeHeat(x0 + by, y0, across, true, out float[] lc);
            double most = 0.0;
            for (int k = 0; k < a.Length; k++)
            {
                if (a[k] != b[k] || la[k] != lb[k]) differ++;
                if (k % across >= by && (b[k] != c[k - by] || lb[k] != lc[k - by])) moved++;
                if (b[k] < none[k]) cooler++;
                most = System.Math.Max(most, b[k] - none[k]);
            }
            return $"\nheat at 9:00: a window of {across} cells with a fire and 25 cells of lava: plain C# against Burst {differ} of {a.Length} cells differ; from a window moved by {by} cells {moved} change; {ms[4]:0.00} ms (median of 9, with its copies); " +
                   $"the sources add {most:0.0} °C at most and make {cooler} cells colder; {crowns} cells under a crown, {roofed} under rock, {snow} of snow" + HourCheck(lb, across) + AirCheck() + TideCheck() + ExposureCheck() + SeasonCheck() + BodyCheck() + TraceCheck() + AdventureCheck();
        }
        finally
        {
            heatSources.Clear();
            heatSources.AddRange(keepSources);
            walking = keepWalking;
            walkHour = keepHour;
            yearDay = keepDay;
            bigColour = keepColour;
            SetView(keepX, keepY);
            bigWanted = keepWanted;
            bigScale = keepScale;
            bigHeightsKey = bigClimateKey = null;
            if (!hadPicture && bigPicture != null) { Destroy(bigPicture); bigPicture = null; }
            else if (hadPicture) bigDirty = true;
        }
    }
}
