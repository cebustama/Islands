using Unity.Mathematics;
using UnityEngine;

// PL-14: a fire that is alive, and how long it will last in words. Asked for by Claudio on 2026-12-24, after playing 0.14.32. Research:
// Documentation~/research/2026-12-24-a-night-by-the-fire.md.
//
// - Only the picture. The heat and the light of each cell are made once with the window (NoiseLab.Heat); here the light that is already painted goes a
//   little down and up, cell by cell, and the flame is painted again. Nothing of it changes what an animal sees.
// - It moves by turns too, by the clock of the screen: a fire that stands still looks painted. In a recording it goes with the clock of what floats.
// - Embers do not move: that is how one tells them.
public partial class NoiseLab
{
    const double FireSways = 0.22;                // of the light, that it loses at the most
    const ulong EmbersGlyph = 0x00000000245A3C00UL;
    static readonly Color32 EmbersColour = new Color32(0xE0, 0x4A, 0x1C, 255), FlameLow = new Color32(0xFF, 0xE6, 0x7A, 255), FlameMid = new Color32(0xFF, 0x9A, 0x2C, 255), FlameTip = new Color32(0xD8, 0x3C, 0x14, 255), FlameDark = new Color32(0x38, 0x14, 0x08, 255);
    static readonly double[] FlameTall = { 0.6, 2.2, 4.0, 5.4, 5.8, 4.4, 2.6, 0.8 }; // dots of eight, of each column

    bool EmbersAt(long x, long y) { foreach (Campfire f in campfires) if (f.x == x && f.y == y) return f.Embers; return false; }

    // One with a flame, that lights or is in this window.
    bool FiresMove
    {
        get
        {
            if (heatShown || !WalkOn) return false;
            long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
            foreach (var s in heatSources) if (!s.lava && InReach(EastOf(x0, s.x), s.y - y0) && !EmbersAt(s.x, s.y)) return true;
            return false;
        }
    }

    bool InReach(long i, long j) => i > -11 && j > -11 && i < walkAcross + 11 && j < walkAcross + 11; // HourRule.FireLights, in cells

    // Update: by turns nothing else would paint it again.
    void FiresStep()
    {
        if (!Slides || idleOn || bigDirty || dirty || gameMapOpen || driftBase == null || Time.unscaledTime < driftDue || !WalkWindowReady || !FiresMove) return;
        DriftAgain(0.0);
    }

    static double Wave(double clock, int turns, double from) => HourRule.Sine(2.0 * math.PI_DBL * (clock / DriftJob.Round * turns) + from); // a whole number of times in the round of the clock

    // Over the window at its own size, already lit. By day With gives the same with any light, and nothing is done.
    void FiresTremble(Color32[] pixels, double clock)
    {
        if (fireLit == null || heatShown || !WalkWindowReady || fireLit.Length != walkAcross * walkAcross || driftSky.x >= 1.0 && driftSky.y >= 1.0 && driftSky.z >= 1.0) return;
        int across = walkAcross, block = WalkPixels / across, walker = WalkerCell;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        double reach2 = HourRule.FireLights * HourRule.FireLights / (WalkMetres * WalkMetres), beats = 0.55 * Wave(clock, 1260, 0.0) + 0.45 * Wave(clock, 430, 1.0); // 2.1 and 0.7 a second
        foreach (var s in heatSources)
        {
            long si = EastOf(x0, s.x), sj = s.y - y0;
            if (s.lava || !InReach(si, sj) || EmbersAt(s.x, s.y)) continue;
            for (int j = Mathf.Max(0, (int)sj - 11); j < System.Math.Min(across, sj + 12); j++)
                for (int i = Mathf.Max(0, (int)si - 11); i < System.Math.Min(across, si + 12); i++)
                {
                    int k = j * across + i;
                    double lit = fireLit[k], di = i - si, dj = j - sj;
                    if (lit <= 0.0 || k == walker || di * di + dj * dj > reach2) continue;
                    double sways = 0.5 * beats + 0.5 * Wave(clock, 660, 0.55 * di + 0.35 * dj); // the edge does not move as one
                    double3 by = HourRule.With(driftSky, lit * (1.0 - FireSways * (0.5 + 0.5 * sways))) / HourRule.With(driftSky, lit);
                    int rx = (int)(by.x * 256.0), ry = (int)(by.y * 256.0), rz = (int)(by.z * 256.0);
                    for (int y = 0; y < block; y++)
                        for (int x = 0, p = (j * block + y) * WalkPixels + i * block; x < block; x++, p++)
                        {
                            Color32 c = pixels[p];
                            pixels[p] = new Color32((byte)(c.r * rx >> 8), (byte)(c.g * ry >> 8), (byte)(c.b * rz >> 8), 255);
                        }
                }
        }
    }

    // The flame itself, over its cell, in the dots of the signs: columns that go up and down each at its own time. Lower as it runs out.
    void DrawFlames(Color32[] pixels, int wide, double clock)
    {
        if (heatShown || !WalkWindowReady || heatSources.Count == 0) return;
        int block = wide / shownAcross;
        long x0 = closeX / WalkCell + shownI, y0 = closeY / WalkCell + shownJ;
        foreach (var s in heatSources)
        {
            long i = EastOf(x0, s.x), j = s.y - y0;
            int k = WindowCell(s.x, s.y);
            if (s.lava || i < 0 || j < 0 || i >= shownAcross || j >= shownAcross || k < 0 || k == WalkerCell || EmbersAt(s.x, s.y) || viewShade != null && k < viewShade.Length && viewShade[k] > 0.35f * darkness) continue;
            if (block < GlyphSize) { Mark(pixels, wide, (int)i * block + block / 2, (int)j * block - 2, FireMark, Mathf.Max(1, wide / 256), TorchColour); continue; } // from afar
            double strong = 1.0, own = (s.x * 7 + s.y * 13) % 16;
            foreach (Campfire f in campfires) if (f.x == s.x && f.y == s.y) strong = 0.6 + 0.4 * System.Math.Min(1.0, f.left / FireLasts);
            for (int x = 0; x < block; x++)
            {
                int column = x * GlyphSize / block;
                double tall = strong * FlameTall[column] + 0.9 * Wave(clock, 1260, own + 1.1 * column) + 0.6 * Wave(clock, 1890, own - 0.8 * column);
                for (int y = 0; y < block; y++)
                {
                    int row = y * GlyphSize / block;
                    double part = (row + 0.5) / System.Math.Max(0.5, tall);
                    pixels[((int)j * block + y) * wide + (int)i * block + x] = row >= tall ? FlameDark : part < 0.4 ? FlameLow : part < 0.75 ? FlameMid : FlameTip;
                }
            }
        }
    }

    // ---- In words

    static string Hours(double seconds)
    {
        int minutes = (int)(seconds / 60.0 + 0.5);
        return minutes < 60 ? $"{minutes} min" : minutes % 60 == 0 ? $"{minutes / 60} h" : $"{minutes / 60} h {minutes % 60} min";
    }

    // Seconds that it would last with so much more.
    static double Loaded(Campfire f, double sticks)
    {
        var with = new Campfire { left = f.left, coals = f.coals };
        with.Feed(sticks);
        return with.Lasts;
    }

    // Of the panel of rest: until when, and at night whether it is enough. null = no fire beside one.
    string FireLastsEs()
    {
        if (!(FireNear(3) is Campfire f)) return null;
        string At(double seconds) => HourText((float)(walkHour + seconds / 3600.0));
        string says = f.Embers ? $"Quedan brasas hasta las {At(f.Lasts)}." : $"El fuego arde hasta las {At(f.left)}, y las brasas duran hasta las {At(f.Lasts)}.";
        if (SunHere.z >= 0.0) return says;
        double dawn = 3600.0 * HoursToSunrise();
        if (f.Lasts >= dawn) return says + " Llega al amanecer.";
        for (int sticks = 1; sticks <= (int)FireHolds; sticks++)
            if (Loaded(f, sticks) >= dawn) return says + $" No llega al amanecer: le {(sticks == 1 ? "falta 1 palo" : $"faltan {sticks} palos")}.";
        return says + " Ni lleno llega al amanecer: habrá que echarle leña de noche.";
    }
}
