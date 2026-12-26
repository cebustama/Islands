using UnityEngine;

// PL-14: height, seen while walking. Research and the options compared: Documentation~/research/2026-12-22-height-in-signs.md.
//
// - The ground is one height per cell. Walk counts it (a step up costs more), but its flat picture does not show it. Here are five
//   ways to show it, each with its own button, that can be mixed: contour lines, a tint by how high a cell is against the walker,
//   z levels, relief shading, and numbers at the foot of the window. Which ones the game keeps is decided in mundo-islas.
// - Only the picture changes: no cell, no cost of a step and nothing in the code of a map.
// - Contours and levels are cut at fixed heights over the sea, so they stay in place in the world when the walker moves; only the
//   brightness of the levels and the tint are told from where the walker stands.
// - A z level here is a way to draw a slope: a step between two levels is not a wall, and one walks over it as over any other cell.
public static class HeightRule
{
    public const double LevelMetres = 1.2;   // a z level: about the size of a cell, so a cell is a cube
    public const double ContourMetres = LevelMetres; // between two lines: a line is where a level ends (at 1 m, two sets of lines that did not match)
    public const int ContourBold = 5;        // one line in five is thicker
    public const double LevelLight = 0.14;   // how much lighter each level is than the one below
    public const double TintMetres = 4.0;    // over or under the walker: the full tint
    public const double TintMost = 0.4;
    public const double ShadeBy = 3.0;       // exaggerated: the slopes of a window are 3 to 10°

    public static int Band(double metres, double step) => (int)System.Math.Floor(metres / step);

    // How many bands apart two neighbours are, and whether a line in every «bold» lies between them.
    public static int Bands(double a, double b, double step, int bold, out bool thick)
    {
        int from = Band(System.Math.Min(a, b), step), to = Band(System.Math.Max(a, b), step);
        thick = to != from && Band(from, bold) != Band(to, bold);
        return to - from;
    }

    // Light from the north-west; the slopes are metres of rise per metre to the east and to the north.
    public static double Shade(double east, double north) => Clamp(1.0 + ShadeBy * 0.70710678118654757 * (east - north), 0.55, 1.5);
    public static double Level(int above) => Clamp(1.0 + LevelLight * above, 0.4, 1.7);
    // −TintMost to TintMost: under or over the walker.
    public static double Tint(double above) => Clamp(above / TintMetres, -1.0, 1.0) * TintMost;

    static double Clamp(double v, double least, double most) => v < least ? least : v > most ? most : v;
}

public partial class NoiseLab
{
    // What Walk shows of the height; the map opens with levels and numbers.
    bool heightLines, heightTint, heightLevels = true, heightShade, heightText = true;

    static readonly Color32 HeightOver = new Color32(0xFF, 0xB4, 0x5A, 255), HeightUnder = new Color32(0x28, 0x5A, 0xD2, 255);
    static readonly Color32 ContourColour = new Color32(0xFF, 0xD2, 0x64, 255), LevelFoot = new Color32(0x0C, 0x0C, 0x12, 255);

    bool HeightDrawn => bigHeights != null && (heightLines || heightTint || heightLevels || heightShade);

    void HeightButtons()
    {
        if (!walking || !WalkAvailable) return;
        GUILayout.BeginHorizontal();
        GUILayout.Label(new GUIContent("Height", "How the height of the ground is shown while walking. The five can be mixed. They only change the picture."), GUILayout.Width(46f), GUILayout.Height(30f));
        heightLines = HeightButton(heightLines, "Lines", "Contour lines, as on a hiking map: along a line the height is the same. One every 1.2 m, where Levels goes from one to the next, thicker every five. The closer together, the steeper.");
        heightTint = HeightButton(heightTint, "Tint", "Orange = higher than where you stand, blue = lower; full at 4 m.");
        heightLevels = HeightButton(heightLevels, "Levels", "Z levels of 1.2 m, about the size of a cell: each lighter than the one below, with a dark edge at the foot of each. Only drawn: one walks over the edges.");
        heightShade = HeightButton(heightShade, "Shade", "Relief shading: light from the north-west, slopes exaggerated three times.");
        if (heightTint) heatShown = false; // both paint in blue and orange
        heightText = HeightButton(heightText, "Text", "At the foot of the window: metres over the sea, the slope, which way it goes up, and the z level; and the mean temperature of what is seen.");
        GUILayout.EndHorizontal();
    }

    static bool HeightButton(bool on, string name, string says) =>
        GUILayout.Toggle(on, new GUIContent(name, says), GUI.skin.button, GUILayout.MinWidth(40f), GUILayout.MaxWidth(80f), GUILayout.Height(30f));

    // Metres over the sea of a cell of the window.
    double HeightAt(int k) => ((double)bigHeights[k] - threshold) * MetresPerHeight;

    // Metres of rise per metre to the east and to the north; at the edge of the window, against the one neighbour there is.
    void SlopeAt(int k, out double east, out double north)
    {
        int n = walkAcross, i = k % n, j = k / n, w = i > 0 ? k - 1 : k, e = i < n - 1 ? k + 1 : k, s = j > 0 ? k - n : k, t = j < n - 1 ? k + n : k;
        east = ((double)bigHeights[e] - bigHeights[w]) * MetresPerHeight / ((e - w) * WalkMetres);
        north = ((double)bigHeights[t] - bigHeights[s]) * MetresPerHeight / ((t - s) / n * WalkMetres);
    }

    // The two colours of a cell, before it is painted.
    void HeightColours(int k, int walker, ref Color32 dark, ref Color32 light)
    {
        double f = 1.0;
        bool wet = cellTypes[k] <= CellJob.Shallow; // the bed is not seen: water has its own colours by its depth
        if (heightLevels && !wet) f *= HeightRule.Level(HeightRule.Band(HeightAt(k), HeightRule.LevelMetres) - HeightRule.Band(HeightAt(walker), HeightRule.LevelMetres));
        if (heightShade && !wet)
        {
            SlopeAt(k, out double east, out double north);
            f *= HeightRule.Shade(east, north);
        }
        if (ReliefView) f = System.Math.Min(1.25, System.Math.Max(0.75, f)); // NoiseLab.Relief: the colour has to be told
        if (f != 1.0)
        {
            dark = Times(dark, (float)f);
            light = Times(light, (float)f);
        }
        if (!heightTint) return;
        double tint = HeightRule.Tint(HeightAt(k) - HeightAt(walker));
        Color32 to = tint > 0.0 ? HeightOver : HeightUnder;
        dark = Color32.Lerp(dark, to, (float)System.Math.Abs(tint));
        light = Color32.Lerp(light, to, (float)System.Math.Abs(tint));
    }

    static Color32 Times(Color32 c, float f) => new Color32((byte)Mathf.Min(255f, c.r * f), (byte)Mathf.Min(255f, c.g * f), (byte)Mathf.Min(255f, c.b * f), 255);

    // The edges between cells, over the painted window: the foot of each level (dark, on the lower cell, thicker the more levels it
    // goes down), then the contours.
    void HeightEdges(Color32[] pixels, int across, int block, int dot)
    {
        if (!heightLines && !heightLevels) return;
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
                for (int side = 0; side < 2; side++) // the neighbour to the east, then the one to the north
                {
                    if (side == 0 ? i == across - 1 : j == across - 1) continue;
                    int k = j * across + i;
                    double a = HeightAt(k), b = HeightAt(side == 0 ? k + 1 : k + across);
                    int at = (side == 0 ? i + 1 : j + 1) * block, along = (side == 0 ? j : i) * block; // the first pixel of the neighbour
                    if (cellTypes[k] <= CellJob.Shallow && cellTypes[side == 0 ? k + 1 : k + across] <= CellJob.Shallow) continue; // no lines over water
                    if (heightLevels)
                    {
                        int down = HeightRule.Bands(a, b, HeightRule.LevelMetres, 1, out _), wide = Mathf.Min(down + 1, 3) * dot;
                        if (down > 0) EdgeLine(pixels, side, a < b ? at - wide : at, wide, along, block, LevelFoot);
                    }
                    if (heightLines && HeightRule.Bands(a, b, HeightRule.ContourMetres, HeightRule.ContourBold, out bool thick) > 0)
                        EdgeLine(pixels, side, thick ? at - dot : at, thick ? 2 * dot : dot, along, block, ContourColour);
                }
    }

    static void EdgeLine(Color32[] pixels, int side, int at, int wide, int along, int block, Color32 colour)
    {
        for (int e = at; e < at + wide; e++)
            for (int r = along; r < along + block; r++)
                pixels[side == 0 ? r * WalkPixels + e : e * WalkPixels + r] = colour;
    }

    // The last line at the foot of the window. Metres over the sea of this planet, with the sea where Sea rise puts it.
    string HeightLine(int k)
    {
        if (!heightText || bigHeights == null) return null;
        SlopeAt(k, out double east, out double north);
        double metres = HeightAt(k), slope = System.Math.Atan(System.Math.Sqrt(east * east + north * north)) * Mathf.Rad2Deg;
        string up = slope < 0.5 ? "level" : $"{slope:0}° up to {CompassNames[(Mathf.RoundToInt(Mathf.Atan2((float)north, (float)east) * Mathf.Rad2Deg / 45f) + 8) % 8]}";
        return $"{metres:0} m s. n. m. · {up} · z {HeightRule.Band(metres, HeightRule.LevelMetres)}";
    }

    // °C of the climate's 0–1 temperature, by the scale CoverJob reads the plants of Chile with: 0.25 = 5 °C, 0.75 = 23 °C. It is
    // the climate of the place: no hour (NoiseLab.Air adds it), no season, no shade and no fire.
    static double Celsius(double t) => 36.0 * t - 4.0;

    // After the height, in the same line: the mean of the window, at this hour (NoiseLab.Air).
    string WarmthLine()
    {
        if (!heightText || bigTemp == null || bigTemp.Length == 0) return null;
        double sum = 0.0;
        foreach (float t in bigTemp) sum += t;
        return $"view {Celsius(sum / bigTemp.Length) + walkAir:0.0} °C";
    }

    string HeightSummary()
    {
        string on = (heightLines ? " lines" : "") + (heightTint ? " tint" : "") + (heightLevels ? " levels" : "") + (heightShade ? " shade" : "") + (heightText ? " text" : "");
        if (bigHeights == null) return "height:" + (on == "" ? " off" : on);
        double least = double.MaxValue, most = double.MinValue;
        for (int k = 0; k < bigHeights.Length; k++)
        {
            double h = HeightAt(k);
            least = System.Math.Min(least, h);
            most = System.Math.Max(most, h);
        }
        return $"height:{(on == "" ? " off" : on)}; the window goes from {least:0.0} to {most:0.0} m over the sea; {WarmthLine() ?? "temperature not shown"}";
    }
}
