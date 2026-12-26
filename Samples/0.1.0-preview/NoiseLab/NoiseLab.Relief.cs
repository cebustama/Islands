using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

// PL-14: a slope that can be read, and a slip that is seen. Asked for by Claudio on 2026-12-26, after playing 0.14.35: he could not tell where it was steep nor
// which way, so that he could only climb by a tap, and the way that a tap found was not understood. Design: Documentation~/research/2026-12-26-reading-a-slope.md.
//
// - Until then the sign of a steep cell was one same stroke whichever way it climbed. Now it points downhill, as hachures do and as what falls goes: one point
//   where one slips straight on but not slantwise, two where one slips slantwise too.
// - Round who walks, the side of the frame (and the arrow of the cross) by which one would slip is red: the rule itself, not a drawing of the ground.
// - Relief, one more way to draw the ground: its colour is how steep it is.
// - A slip in a game: one is seen going down the cells, with dust, and the ground keeps the mark. The rules had already done it: this is only the picture.
public partial class NoiseLab
{
    const double Climbs = 0.08;                  // rise over run from which it is said that the ground climbs

    // 0 = level; 1 = it climbs; 2 = one slips straight on; 3 = and slantwise.
    static int SteepClass(double slope) => slope < Climbs ? 0 : slope < SlipFrom ? 1 : slope < SlipFrom * 1.4142135623730951 ? 2 : 3;

    static readonly Color32[] ReliefColours = { new Color32(0x6E, 0x88, 0x68, 255), new Color32(0xB4, 0xA8, 0x56, 255), new Color32(0xDC, 0x86, 0x32, 255), new Color32(0xC4, 0x40, 0x34, 255) };

    static ulong[] downOne, downTwo;             // by the way down, as CompassNames
    static ulong DownSign(double east, double north, bool two)
    {
        if (downOne == null)
        {
            downOne = Turns("........|...#....|....#...|.....#..|.....#..|....#...|...#....|........", "........|........|.....#..|.....#..|.....#..|..####..|........|........");
            downTwo = Turns("........|..#..#..|...#..#.|....#..#|....#..#|...#..#.|..#..#..|........", "......#.|...#..#.|...#..#.|.###..#.|......#.|......#.|.######.|........");
        }
        return (two ? downTwo : downOne)[(Mathf.RoundToInt(Mathf.Atan2(-(float)north, -(float)east) * Mathf.Rad2Deg / 45f) + 8) % 8];

        // Of the one to the east and the one to the south-east, the eight.
        static ulong[] Turns(string toEast, string toSouthEast)
        {
            var all = new ulong[8];
            for (int turn = 0; turn < 4; turn++)
            {
                all[(8 - 2 * turn) % 8] = Sign(toEast);
                all[(7 - 2 * turn + 8) % 8] = Sign(toSouthEast);
                toEast = Turn(toEast);
                toSouthEast = Turn(toSouthEast);
            }
            return all;
        }
        static string Turn(string sign) // a quarter, clockwise
        {
            string[] from = sign.Split('|');
            var to = new string[8];
            for (int r = 0; r < 8; r++) for (int c = 0; c < 8; c++) to[r] += from[7 - c][r];
            return string.Join("|", to);
        }
        static ulong Sign(string sign)
        {
            ulong bits = 0UL;
            foreach (char c in sign) if (c != '|') bits = bits << 1 | (c == '#' ? 1UL : 0UL);
            return bits;
        }
    }

    // From MakeWalkPicture: the sign and the colours of a cell of dry ground with no sign of its own (bare), or only the colour under what stands on it.
    void SlopeColours(int k, bool bare, Color32 c, ref ulong sign, ref Color32 dark, ref Color32 light)
    {
        SlopeAt(k, out double east, out double north);
        int steep = SteepClass(System.Math.Sqrt(east * east + north * north));
        if (ReliefView) dark = Color32.Lerp(Color.black, Color32.Lerp(ReliefColours[steep], c, 0.12f), bare ? MixedGround : 0.5f);
        long x = closeX / WalkCell + k % walkAcross, y = closeY / WalkCell + k / walkAcross;
        if (!bare || steep < (ReliefView ? 1 : 2) || (x + y & 1L) != 0L) return; // one cell in two: with all of them the ground was all noise
        sign = DownSign(east, north, steep == 3);
        light = Color32.Lerp(dark, Color.white, steep == 1 ? 0.16f : ReliefView ? 0.5f : 0.3f);
    }

    // ---- Round who walks

    // Of the eight ways, the one with this index as CompassNames.
    static readonly (int dx, int dy)[] Ways = { (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1) };

    bool SlipsBy(int dx, int dy)
    {
        if (AdventureOver || bigDirty || !WalkWindowReady || bigHeights == null || bigHeights.Length != walkMode.Length) return false;
        int k = WalkerCell, i = k % walkAcross + dx, j = k / walkAcross + dy;
        return k >= 0 && (dx != 0 || dy != 0) && i >= 0 && j >= 0 && i < walkAcross && j < walkAcross && SlipsAt(k, j * walkAcross + i);
    }

    // The frame of who walks is red on the sides and the corners where one would slip.
    void DrawSlipSides(Rect mark)
    {
        if (!GameOn) return;
        const float thick = 3f;
        float corner = mark.width / 3f;
        foreach ((int dx, int dy) in Ways)
        {
            if (!SlipsBy(dx, dy)) continue;
            if (dx != 0) Bar(dx > 0 ? mark.xMax - 1f : mark.x + 1f - thick, dy == 0 ? mark.y + corner : dy > 0 ? mark.y : mark.yMax - corner, thick, corner);
            if (dy != 0) Bar(dx == 0 ? mark.x + corner : dx > 0 ? mark.xMax - corner : mark.x, dy > 0 ? mark.y + 1f - thick : mark.yMax - 1f, corner, thick);
        }
        void Bar(float x, float y, float wide, float high) => DrawRect(new Rect(x, y, wide, high), SlipRed);
    }

    static readonly Color SlipRed = new Color(1f, 0.3f, 0.24f);

    // From here: why one would slip and, without a staff, the ways that climb and hold, the steepest first, two at most.
    string HoldsEs()
    {
        int k = WalkerCell;
        var holds = new List<(double rise, int way)>();
        bool slips = false, down = false;
        for (int w = 0; w < 8 && k >= 0; w++)
        {
            int i = k % walkAcross + Ways[w].dx, j = k / walkAcross + Ways[w].dy;
            if (i < 0 || j < 0 || i >= walkAcross || j >= walkAcross) continue;
            int n = j * walkAcross + i;
            byte cause = SlipCause(k, n, gait);
            if (cause == SlipRunning) return ": corriendo resbalas" + (StaffInHand ? ", aun con el palo" : "");
            if (cause != SlipNone) { if (cause == SlipUp) slips = true; else down = true; continue; }
            double rise = ((double)bigHeights[n] - bigHeights[k]) * MetresPerHeight / (WalkMetres * (w % 2 == 0 ? 1.0 : 1.4142135623730951));
            if (walkMode[n] == StepRule.Walk && rise > 0.02) holds.Add((rise, w));
        }
        if (StaffInHand) return "; el palo te sostiene";
        if (!slips) return down ? ": baja en Sigilo o con un palo en la mano" : "";
        holds.Sort((a, b) => a.rise != b.rise ? b.rise.CompareTo(a.rise) : a.way.CompareTo(b.way));
        return holds.Count == 0 ? ": sin un palo en la mano, por aquí no se sube" : $": sin un palo en la mano, sube por el {TowardsEs[holds[0].way]}{(holds.Count > 1 ? $" o el {TowardsEs[holds[1].way]}" : "")}";
    }

    // ---- The slip, seen

    // The rule and the picture go together: what is seen is where one is. It was worked out whole and then acted out, and it looked like a jump
    // (Claudio, 2026-12-26): the camera went first, the furrows were there before the feet.
    const float SlipFirst = 0.32f, SlipSlow = 0.16f, SlipFast = 0.07f, DustLasts = 0.7f; // s on the cell that does not hold; of each cell, first and at speed; of the dust
    bool slipping;
    int slipCells;                                // down, this time
    float slipDue;
    byte slipCause;
    readonly List<(long x, long y, int dx, int dy, double when)> slipMarks = new List<(long, long, int, int, double)>(); // from the middle of a cell to that of the next
    readonly List<(long x, long y, int dx, int dy, float at)> dust = new List<(long, long, int, int, float)>();
    const int SlipMarksMost = 400;
    const double SlipMarkFades = 3600.0, SlipMarkStays = 0.2; // seconds of the world till a furrow is at its faintest; how much of it stays (Claudio, 2026-12-26)

    bool Tumbling => slipping;

    void ForgetSlips()
    {
        slipMarks.Clear();
        dust.Clear();
        slipping = false;
    }

    // From WalkOneStep, with the step taken: the foot does not hold.
    void SlipBegins(int sx, int sy, byte cause)
    {
        slipCause = cause;
        DropGoal("slipped");
        crossHeld = crossAsked = false;
        slipping = true;
        slipCells = 0;
        slipDue = Time.unscaledTime + SlipFirst;
        dust.Add((WalkX, WalkY, -sx, -sy, Time.unscaledTime));
        walkNote = noticeSaid = SlipSays(cause);
        noticeAt = Time.unscaledTime;
    }

    // From SlideOne: what one has just come down by.
    void MarkSlip(long x, long y, int dx, int dy)
    {
        slipMarks.Add((x, y, dx, dy, walkWorld));
        if (slipMarks.Count > SlipMarksMost) slipMarks.RemoveRange(0, slipMarks.Count - SlipMarksMost);
        dust.RemoveAll(d => Time.unscaledTime - d.at > DustLasts);
        dust.Add((x, y, dx, dy, Time.unscaledTime));
    }

    // Update, before the steps. True = still going down: nothing else goes on.
    bool TumbleStep()
    {
        if (!slipping) return false;
        if (bigDirty || dirty || recordWant || !WalkWindowReady) return true; // each cell is seen
        if (Slides && Time.unscaledTime < slipDue) return true;
        if (!AdventureOver && SlideOne())
        {
            slipCells++;
            slipDue = Time.unscaledTime + Mathf.Max(SlipFast, SlipSlow - 0.02f * slipCells); // faster and faster
            return true;
        }
        slipping = crossAsked = crossHeld = false;
        DropGoal("slipped");
        if (TraceBegin("slips", WalkerCell)) { TraceAdd("cells", slipCells); TraceAdd("why", SlipSays(slipCause)); TraceAdd("strength", body.strength); TraceEnd(); }
        if (!AdventureOver) { TellNotice(); walkNote = noticeSaid = SlipSays(slipCause); noticeAt = Time.unscaledTime; }
        bigDirty = true;
        return true;
    }

    // From DrawSlides, inside its group: the dust, left behind and out to the sides. On: from a cell to a point.
    void DrawTumble(System.Func<double, double, Vector2> on, float unit, float dot)
    {
        const int grains = 9;
        double3 sky = math.max(driftSky, new double3(0.45));
        foreach ((long x, long y, int dx, int dy, float began) in dust)
        {
            float into = (Time.unscaledTime - began) / DustLasts;
            if (into < 0f || into > 1f) continue;
            for (int g = 0; g < grains; g++)
            {
                float along = (float)g / grains - 0.35f - (0.2f + 0.12f * (g * 3 % 4)) * into, side = ((g * 7 % 5) - 2) * 0.22f * (0.4f + into);
                Vector2 at = on(x + along * dx + side * dy, y + along * dy - side * dx);
                float size = (g % 3 == 0 ? 2.6f : 1.8f) * dot * (1f + 0.6f * into);
                DrawRect(new Rect(at.x - 0.5f * size, at.y - 0.5f * size - 0.35f * unit * into, size, size), new Color(0.98f * (float)sky.x, 0.92f * (float)sky.y, 0.8f * (float)sky.z, 0.95f * (1f - into * into)));
            }
        }
    }

    // Into the picture, before its light: two furrows by the way one came down, never where one is nor ahead.
    void PaintSlipMarks(Color32[] pixels, long x0, long y0, int across, int block, int walker)
    {
        foreach ((long x, long y, int dx, int dy, double when) in slipMarks)
        {
            float fresh = 0.45f * (float)System.Math.Max(SlipMarkStays, 1.0 - (1.0 - SlipMarkStays) * (walkWorld - when) / SlipMarkFades);
            long i = EastOf(x0, x), j = y - y0;
            if (i < 0 || j < 0 || i >= across || j >= across) continue;
            double length = System.Math.Sqrt(dx * dx + dy * dy), cx = (i + 0.5) * block, cy = (j + 0.5) * block;
            for (int side = -1; side <= 1; side += 2)
                for (double s = 0.0; s < block * length; s += 0.5)
                    for (double wide = 0.12; wide < 0.4; wide += 0.12)
                    {
                        int px = (int)(cx + s * dx / length - side * wide * block * dy / length), py = (int)(cy + s * dy / length + side * wide * block * dx / length);
                        if (px < 0 || py < 0 || px >= WalkPixels || py >= WalkPixels) continue;
                        int k = py / block * across + px / block;
                        if (k == walker || k >= cellTypes.Length || cellTypes[k] <= CellJob.Shallow) continue;
                        pixels[py * WalkPixels + px] = Color32.Lerp(pixels[py * WalkPixels + px], wide > 0.2 ? new Color32(0xE8, 0xD8, 0xB4, 255) : new Color32(0x18, 0x10, 0x08, 255), fresh);
                    }
        }
    }
}
