using UnityEngine;

using Islands.PCG.Layout.Maps;

// PL-14, reading the map (2026-12-20): what the cell under the pointer is, and what its rules read there. With 14 things and 13
// grounds a colour no longer says which one a point is.
//
// - One button beside the pictures closer than the view, "Tap: moves / Tap: reads". Reads: with a mouse, the cell under it; a tap
//   pins a cell and does not move the picture (the arrow keys and View x / View y still do). On a touch screen, only the tap.
// - Closer than 20 km (the cells): the ground, the thing on it, and the numbers the rules decided with: temperature and moisture
//   as the cell has them (after the noise, the aspect and the fog), sun, fog, slope, the distance to the water and the height
//   over it. CellJob writes them (facts) only while this is on: off, a picture costs what it did.
// - From 20 to 313 km: the biome, its temperature and moisture, the height.
// - With Signs on, a square is read whole: its sign, and the pixel in its middle.
// - Nothing here is in the code of a map nor in the checks, and the picture's pixels do not change.
public partial class NoiseLab
{
    bool cellRead;            // a tap on a near picture reads the cell and does not move the picture
    float[] cellFacts;        // CellJob.Facts numbers per pixel of the close picture shown; null = not kept
    bool readPinned;          // a cell was tapped: at these shares of the picture, from its lower left corner
    float readFx, readFy, readScale;
    Vector2 readOrigin;       // the picture it was tapped on: another one, and the pin is dropped
    GUIStyle readStyle;

    bool ReadAvailable => bigScale < 1f && BigLand;
    bool ReadOn => cellRead && ReadAvailable && bigTemp != null && bigHeights != null && bigTemp.Length == bigW * bigH && bigHeights.Length == bigW * bigH;

    void ReadButton()
    {
        if (!ReadAvailable) return;
        if (GUILayout.Button(new GUIContent(cellRead ? "Tap: reads" : "Tap: moves", "What a tap on the picture does. Moves: the picture goes there. Reads: it says what that cell is (its ground, the thing on it) and what its rules read there: temperature, moisture, sun, fog, slope, how far the water is. With a mouse, the cell under it is read without a tap, and a tap pins one. The arrow keys still move the picture."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f)))
        {
            cellRead = !cellRead;
            readPinned = false;
        }
    }

    // A tap on the picture while Read is on: it pins the cell. True = the tap was taken.
    bool ReadTap(Event e, Rect r)
    {
        if (e.type != EventType.MouseUp || !r.Contains(e.mousePosition) || !ReadOn) return false;
        readPinned = true;
        readFx = (e.mousePosition.x - r.x) / r.width;
        readFy = (r.yMax - e.mousePosition.y) / r.height;
        readOrigin = bigOrigin;
        readScale = bigScale;
        e.Use();
        return true;
    }

    // Over the picture: the cell read, outlined, and its text beside it.
    void DrawRead(Rect r, float width, float height)
    {
        if (!ReadOn || Event.current.type != EventType.Repaint) return;
        if (readPinned && (readOrigin != bigOrigin || readScale != bigScale)) readPinned = false;
        Vector2 pointer = Event.current.mousePosition;
        bool hover = !Application.isMobilePlatform && r.Contains(pointer);
        if (hover && readPinned) Outline(ReadSquare(r, readFx, readFy, out _, out _), new Color(1f, 1f, 1f, 0.5f)); // the pin stays marked
        if (!hover && !readPinned) return;
        float fx = hover ? (pointer.x - r.x) / r.width : readFx, fy = hover ? (r.yMax - pointer.y) / r.height : readFy;
        Rect mark = ReadSquare(r, fx, fy, out int ix, out int iy);
        Outline(new Rect(mark.x - 1f, mark.y - 1f, mark.width + 2f, mark.height + 2f), new Color(0f, 0f, 0f, 0.8f));
        Outline(mark, Color.white);

        readStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = false, padding = new RectOffset(8, 8, 6, 6) };
        readStyle.normal.textColor = Color.white;
        var content = new GUIContent(ReadText(ix, iy));
        Vector2 size = readStyle.CalcSize(content);
        float x = mark.xMax + 12f, y = mark.yMax + 12f;
        if (x + size.x > Mathf.Min(r.xMax, width - 8f)) x = mark.x - 12f - size.x; // inside the picture: the panel is drawn after it
        if (y + size.y > Mathf.Min(r.yMax, height - 8f)) y = mark.y - 12f - size.y;
        var box = new Rect(Mathf.Max(8f, x), Mathf.Max(8f, y), size.x, size.y);
        DrawRect(new Rect(box.x - 1f, box.y - 1f, box.width + 2f, box.height + 2f), new Color(1f, 1f, 1f, 0.5f));
        DrawRect(box, new Color(0.08f, 0.09f, 0.11f, 0.92f));
        GUI.Label(box, content, readStyle);
    }

    static void Outline(Rect r, Color colour)
    {
        DrawRect(new Rect(r.x, r.y, r.width, 1f), colour);
        DrawRect(new Rect(r.x, r.yMax - 1f, r.width, 1f), colour);
        DrawRect(new Rect(r.x, r.y, 1f, r.height), colour);
        DrawRect(new Rect(r.xMax - 1f, r.y, 1f, r.height), colour);
    }

    // The pixel read at these shares of the picture and its outline on the screen, no smaller than 9 units. With signs: the
    // square, and the pixel in its middle.
    Rect ReadSquare(Rect r, float fx, float fy, out int ix, out int iy)
    {
        ix = Mathf.Clamp((int)(fx * bigW), 0, bigW - 1);
        iy = Mathf.Clamp((int)(fy * bigH), 0, bigH - 1);
        int side = 1, left = ix, low = iy;
        if (SignsAvailable && cellGlyphs > 0 && !WalkOn) // walking, a sign is one cell
        {
            side = GlyphSize * cellGlyphs;
            left = Mathf.Min(ix / side, bigW / side - 1) * side;
            low = Mathf.Min(iy / side, bigH / side - 1) * side;
            ix = left + side / 2;
            iy = low + side / 2;
        }
        float unit = r.width / bigW, w = Mathf.Max(9f, side * unit);
        float cx = r.x + (left + 0.5f * side) * unit, cy = r.yMax - (low + 0.5f * side) * unit;
        return new Rect(cx - 0.5f * w, cy - 0.5f * w, w, w);
    }

    static readonly string[] LevelNames = { "large", "medium", "small" };

    string ReadText(int ix, int iy)
    {
        int n = bigW, i = iy * n + ix;
        var lines = new System.Collections.Generic.List<string>();
        double high = ((double)bigHeights[i] - threshold) * MetresPerHeight;
        int tBands = BiomeTable.TemperatureBands, mBands = BiomeTable.MoistureBands;
        bool signs = SignsAvailable && cellGlyphs > 0 && !WalkOn;
        int side = GlyphSize * cellGlyphs, left = signs ? ix - side / 2 : 0, low = signs ? iy - side / 2 : 0;
        if (CellsShown && cellTypes != null && cellTypes.Length == n * bigH)
        {
            byte type = cellTypes[i];
            string what = CellNames[type];
            float depth = cellDepths != null ? cellDepths[i] : 0f;
            if (type <= CellJob.Shallow) what += $", {depth:0.0} m deep";
            else if (depth < 0f) what += $": a bar of the river, {-depth:0.0} m over its water";
            byte thing = cellThings != null ? cellThings[i] : CoverRule.None;
            if (thing != CoverRule.None) what += $" · {KindNames[thing & CoverRule.KindBits]} ({LevelNames[thing >> CoverRule.LevelShift & 3]}{((thing & CoverRule.Middle) != 0 ? ", its middle" : "")})";
            lines.Add(what);
            if (WalkOn && WalkReads(i) is string onFoot) lines.Add(onFoot); // step 5d
            if (signs)
            {
                int shown = SquareSign(cellTypes, cellThings, left, low, side, n, CloseWave, out _);
                lines.Add("sign: " + (shown < CellJob.Types ? $"{CellSigns[shown]} = {CellNames[shown]}" : shown == CellJob.Types ? "wave = a stream crosses the square" : KindNames[shown - CellJob.Types]));
            }
            if (type > CellJob.Shallow && cellFacts != null && cellFacts.Length == n * bigH * CellJob.Facts)
            {
                int f = i * CellJob.Facts;
                float t = cellFacts[f + CellJob.FactTemp], m = cellFacts[f + CellJob.FactMoist], over = cellFacts[f + CellJob.FactOver], toWater = cellFacts[f + CellJob.FactToWater];
                lines.Add($"{BiomeTable.WhittakerTable[(int)(t * tBands) * mBands + (int)(m * mBands)]}: t {t:0.00}, moisture {m:0.00}");
                string sky = (aspect > 0f ? $"sun {cellFacts[f + CellJob.FactSun]:+0.00;−0.00;0.00}" : "") + (aspect > 0f && fog > 0f ? ", " : "") + (fog > 0f ? $"fog {cellFacts[f + CellJob.FactFog]:0.00}" : "");
                if (sky.Length > 0) lines.Add(sky);
                lines.Add($"slope {Mathf.Atan(cellFacts[f + CellJob.FactSlope]) * Mathf.Rad2Deg:0.0}°, {high:0} m over the sea");
                double reach = KmPerView * 1000.0 * CellReach / UnitsPerView;
                lines.Add((toWater >= reach - 0.5 ? $"water: farther than {reach:0} m" : $"water: at {toWater:0} m") + (over < 1e8f ? $"; {over:0.0} m over the water it drains to" : ""));
            }
        }
        else if (bigHeights[i] < threshold) lines.Add($"sea, {-high:0} m deep");
        else
        {
            var soil = BigSoil();
            float m = bigInland != null && bigInland[i] > 0 ? BedMoisture(bigInland[i], bigTemp[i]) : bigMoist[i]; // as BigBiomes
            if (soil != null) m = Watered(m, bigTemp[i], soil[i]);
            int t = Mathf.Clamp((int)(bigTemp[i] * tBands), 0, tBands - 1), w = Mathf.Clamp((int)(m * mBands), 0, mBands - 1);
            BiomeType biome = BiomeTable.WhittakerTable[t * mBands + w];
            lines.Add($"{biome}: t {bigTemp[i]:0.00}, moisture {m:0.00}");
            if (signs && farTypes != null && farTypes.Length == n * bigH)
            {
                int shown = SquareSign(farTypes, null, left, low, side, n, CloseWave, out _);
                lines.Add("sign: " + (shown == CellJob.Types ? "wave = a river crosses the square" : shown == CellJob.Shallow ? "wave = a lake or a river" : $"{CellSigns[shown]} = {CellNames[shown]}"));
            }
            lines.Add($"{high:0} m over the sea");
        }
        // Where it is: the latitude, and the x and y of a code whose view has this point in its middle.
        double px = CloseOn ? (closeX + (ix + 0.5) * closePixel) / UnitsPerView : bigOrigin.x + (ix + 0.5) * bigScale / n;
        double py = CloseOn ? (closeY + (iy + 0.5) * closePixel) / UnitsPerView - LatitudeSpan : bigOrigin.y + (iy + 0.5) * bigScale / n;
        lines.Add($"lat {LatitudeName((float)py)}; x={(px - 0.5).ToString("0.00000", Inv)};y={(py - 0.5).ToString("0.00000", Inv)}");
        return string.Join("\n", lines);
    }
}
