using System.Collections.Generic;
using UnityEngine;

// PL-14, step 5c: walking. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c;
// research and what was measured: Documentation~/research/2026-12-20-cell-view-and-walking.md.
//
// - The walker is the middle of the view: a step moves the view by one cell (2 units, 1.19 m). There is no other place to keep.
// - The cells come from tiles of 256 × 256 fixed to the world, kept. A tile is the zone of 305 m made as a picture at the tile's
//   own corner (MakeBigPicture, flat and without signs): the same cells from any window, as measured in 5a. So no rule runs for
//   a step: a window of 64 × 64 cells (32 × 32 with large signs) is copied out of the tiles and painted, one sign per cell.
// - A new tile is made only when the window reaches it. Changing anything of the map (its code, but for the place) or turning
//   Tap: reads on or off makes them again.
// - While walking, the arrays of a picture (cellTypes, cellThings, cellDepths, cellFacts, bigTemp, bigMoist, bigHeights) are the
//   window's, and bigW × bigH its cells: so Tap: reads and the summaries read it with no change of theirs.
// - Nothing blocks the way: gameplay is not here. Nothing of this is in the code of a map.
public partial class NoiseLab
{
    const int WalkCell = (int)(UnitsPerView / 4096 / WalkN);   // 2 units, 1.19 m: WalkScale is 1 / 4096
    const int WalkPixels = 512;                                // the picture of the window
    const int WalkTilesKept = 9;                               // about 1.9 MB each (5.5 with what Tap: reads keeps)
    const long WalkTilesAround = (long)PlanetPeriod * UnitsPerView / (WalkN * WalkCell);
    const float WalkStepsPerSecond = 12f;                      // after a tap, by hand; a battery walks a step per picture
    const ulong WalkerGlyph = 0x18183C5A18242400UL;

    sealed class CellTile
    {
        public byte[] types, things;                   // things: null with Cover at 0
        public float[] depths, facts, temp, moist, heights; // facts: null while Tap: reads is off
        public Color32[] colours;
        public int used;
    }

    bool walking;
    bool makingTile;
    readonly Dictionary<long, CellTile> cellTiles = new Dictionary<long, CellTile>();
    string cellTileKey;
    int cellTileClock, walkTilesMade, walkSteps, walkAcross = 64;
    float walkTileMs, walkStepMs;
    bool walkGoing;
    long walkToX, walkToY;  // the cell a tap asked for
    float walkDue;

    bool WalkAvailable => bigScale == WalkScale && bigColour == BigColour.Ground && RiversAvailable;
    bool WalkOn => walking && WalkAvailable && !makingTile;
    float BigSpan => WalkOn ? WalkScale * walkAcross / WalkN : bigScale; // of a view: what the picture shows across

    void WalkButton()
    {
        if (!WalkAvailable) return;
        if (GUILayout.Button(new GUIContent(walking ? "Walk: on" : "Walk: off", "Walking over the cells of 1.19 m. The figure in the middle is where you stand; the arrow keys move it one cell, a tap walks it there (with Tap: reads, a tap reads a cell instead). The window is 64 cells across, 76 m, each with its sign or its colour; 32 cells with large signs. Nothing blocks the way."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f)))
        {
            walking = !walking;
            walkGoing = false;
            readPinned = false;
        }
    }

    // The cell that holds the middle of the view.
    long WalkX => FloorDiv(ViewX + UnitsPerView / 2, WalkCell);
    long WalkY => FloorDiv(ViewY + UnitsPerView / 2, WalkCell);

    // A tap on the window, at this share of its width from its lower left corner: walk to that cell.
    void WalkTap(float fx, float fy)
    {
        walkToX = closeX / WalkCell + Mathf.Clamp((int)(fx * walkAcross), 0, walkAcross - 1);
        walkToY = closeY / WalkCell + Mathf.Clamp((int)(fy * walkAcross), 0, walkAcross - 1);
        walkGoing = true;
        walkDue = 0f;
    }

    // Update, before the picture is made again: one step towards where a tap asked, once the last one has been drawn.
    void WalkStep()
    {
        if (!walkGoing) return;
        if (!WalkOn || bigPicture == null) { walkGoing = false; return; }
        if (bigDirty || dirty || recordWant || (battery == null && Time.unscaledTime < walkDue)) return;
        long dx = walkToX - WalkX, dy = walkToY - WalkY, ax = System.Math.Abs(dx), ay = System.Math.Abs(dy);
        if (dx == 0 && dy == 0) { walkGoing = false; return; }
        // Straight or diagonal, whichever is nearer to the line to the cell asked for.
        int sx = ax * 2 > ay ? System.Math.Sign(dx) : 0, sy = ay * 2 > ax ? System.Math.Sign(dy) : 0;
        long beforeX = ViewX, beforeY = ViewY;
        SetView(ViewX + sx * WalkCell, ViewY + sy * WalkCell);
        if (ViewX == beforeX && ViewY == beforeY) { walkGoing = false; return; } // a pole
        walkSteps++;
        walkDue = Time.unscaledTime + 1f / WalkStepsPerSecond;
        viewStale = true;
        bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; } // NoiseLab.Record: a picture per step
    }

    // ---------------------------------------------------------------------------------
    // The tiles
    // ---------------------------------------------------------------------------------

    // What the cells depend on: the code of the map but for the place, and whether the numbers of Tap: reads are kept.
    string CellTileKey()
    {
        var parts = new List<string>(BuildCode().Split(';'));
        parts.RemoveAll(p => p.StartsWith("x=") || p.StartsWith("y=") || p.StartsWith("xf="));
        return string.Join(";", parts) + (cellRead ? "|read" : "");
    }

    static long CellTileId(long tx, long ty) => ty * WalkTilesAround + (tx % WalkTilesAround + WalkTilesAround) % WalkTilesAround;

    // One tile: the zone of 305 m as a picture, at the tile's corner. The view is taken there; MakeWalkPicture brings it back.
    CellTile MakeCellTile(long tx, long ty)
    {
        tx = (tx % WalkTilesAround + WalkTilesAround) % WalkTilesAround;
        if (tx >= WalkTilesAround / 2) tx -= WalkTilesAround;
        long x = tx * WalkN * WalkCell, y = ty * WalkN * WalkCell, half = WalkN * WalkCell / 2;
        int keepGlyphs = cellGlyphs;
        bool keepShade = shade;
        makingTile = true;
        try
        {
            cellGlyphs = 0; // the colours of the cells, things and all, flat
            shade = false;
            SetView(x + half - UnitsPerView / 2, y + half - UnitsPerView / 2);
            MakeBigPicture(WalkScale);
            if (closeX != x || closeY != y) Debug.LogWarning($"[NoiseLab] walk: the tile {tx}, {ty} was made at {closeX}, {closeY} and not at {x}, {y}");
            return new CellTile
            {
                types = cellTypes, things = cellThings, depths = cellDepths, facts = cellFacts,
                temp = (float[])bigTemp.Clone(), moist = (float[])bigMoist.Clone(), heights = (float[])bigHeights.Clone(),
                colours = bigPicture.GetPixels32()
            };
        }
        finally
        {
            cellGlyphs = keepGlyphs;
            shade = keepShade;
            makingTile = false;
        }
    }

    // ---------------------------------------------------------------------------------
    // The window
    // ---------------------------------------------------------------------------------

    static T[] CutTiles<T>(Dictionary<long, CellTile> tiles, long x0, long y0, int across, System.Func<CellTile, T[]> layer, int per = 1)
    {
        T[] window = null;
        for (int j = 0; j < across; j++)
        {
            long ty = FloorDiv(y0 + j, WalkN);
            int row = (int)(y0 + j - ty * WalkN);
            for (int i = 0, run; i < across; i += run)
            {
                long tx = FloorDiv(x0 + i, WalkN);
                int col = (int)(x0 + i - tx * WalkN);
                run = Mathf.Min(WalkN - col, across - i);
                T[] from = tiles.TryGetValue(CellTileId(tx, ty), out var tile) ? layer(tile) : null;
                if (from == null) continue;
                window ??= new T[across * across * per];
                System.Array.Copy(from, (row * WalkN + col) * per, window, (j * across + i) * per, run * per);
            }
        }
        return window;
    }

    // In place of MakeBigPicture while walking.
    void MakeWalkPicture(System.Diagnostics.Stopwatch watch)
    {
        int across = walkAcross = cellGlyphs == 2 ? 32 : 64, block = WalkPixels / across, dot = block / GlyphSize;
        long wx = WalkX, wy = WalkY, top = (long)(2f * LatitudeSpan) * UnitsPerView / WalkCell;
        long x0 = wx - across / 2, y0 = System.Math.Min(System.Math.Max(wy - across / 2, 0L), top - across);

        string key = CellTileKey();
        if (cellTileKey != key) { cellTiles.Clear(); cellTileKey = key; }
        cellTileClock++;
        long keepX = ViewX, keepY = ViewY;
        int made = 0;
        for (long ty = FloorDiv(y0, WalkN); ty <= FloorDiv(y0 + across - 1, WalkN); ty++)
            for (long tx = FloorDiv(x0, WalkN); tx <= FloorDiv(x0 + across - 1, WalkN); tx++)
            {
                long id = CellTileId(tx, ty);
                if (!cellTiles.TryGetValue(id, out var tile))
                {
                    cellTiles[id] = tile = MakeCellTile(tx, ty);
                    made++;
                }
                tile.used = cellTileClock;
            }
        if (made > 0)
        {
            SetView(keepX, keepY);
            walkTilesMade = made;
            walkTileMs = (float)watch.Elapsed.TotalMilliseconds;
            while (cellTiles.Count > WalkTilesKept) // the one not looked at for longest
            {
                long oldest = -1;
                foreach (var pair in cellTiles)
                    if (pair.Value.used < cellTileClock && (oldest < 0 || pair.Value.used < cellTiles[oldest].used)) oldest = pair.Key;
                if (oldest < 0) break;
                cellTiles.Remove(oldest);
            }
        }
        var stepWatch = System.Diagnostics.Stopwatch.StartNew();

        // The arrays of a picture are the window's: what reads a picture reads the window.
        bigScale = WalkScale;
        bigW = bigH = across;
        closeX = x0 * WalkCell;
        closeY = y0 * WalkCell;
        closePixel = WalkCell;
        bigOrigin = new Vector2((float)(closeX / (double)UnitsPerView), (float)(closeY / (double)UnitsPerView - LatitudeSpan));
        cellTypes = CutTiles(cellTiles, x0, y0, across, t => t.types);
        cellThings = CutTiles(cellTiles, x0, y0, across, t => t.things);
        cellDepths = CutTiles(cellTiles, x0, y0, across, t => t.depths);
        cellFacts = CutTiles(cellTiles, x0, y0, across, t => t.facts, CellJob.Facts);
        bigTemp = CutTiles(cellTiles, x0, y0, across, t => t.temp);
        bigMoist = CutTiles(cellTiles, x0, y0, across, t => t.moist);
        bigHeights = CutTiles(cellTiles, x0, y0, across, t => t.heights);
        Color32[] colours = CutTiles(cellTiles, x0, y0, across, t => t.colours);
        bigHeightsKey = bigClimateKey = null; // the next picture that is not a window makes its own
        bigInland = null;
        bigBed = null;
        System.Array.Clear(cellCount, 0, cellCount.Length);
        foreach (byte t in cellTypes) cellCount[t]++;
        CountThings(closePixel);

        var pixels = new Color32[WalkPixels * WalkPixels];
        int walker = (int)(wy - y0) * across + (int)(wx - x0);
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
            {
                int k = j * across + i;
                Color32 c = colours[k], dark = c, light = c;
                ulong sign = 0UL;
                if (cellGlyphs > 0)
                {
                    dark = Color32.Lerp(Color.black, c, 0.55f);
                    light = Color32.Lerp(c, Color.white, 0.45f);
                    byte type = cellTypes[k], thing = cellThings != null ? cellThings[k] : CoverRule.None;
                    int kind = thing & CoverRule.KindBits;
                    sign = CellGlyphs[type];
                    if (kind != 0 && ThingSays(kind, thing >> CoverRule.LevelShift & 3, type))
                    {
                        sign = KindGlyphs[kind];
                        light = Color32.Lerp(KindColours[kind], Color.white, 0.45f);
                    }
                }
                if (k == walker)
                {
                    sign = WalkerGlyph;
                    dark = new Color32(0, 0, 0, 255);
                    light = new Color32(255, 255, 255, 255);
                }
                for (int r = 0; r < block; r++)
                {
                    int line = (int)(sign >> (8 * (GlyphSize - 1 - r / dot))) & 0xFF, at = (j * block + block - 1 - r) * WalkPixels + i * block; // the texture's rows go up
                    for (int b = 0; b < block; b++) pixels[at + b] = (line >> (GlyphSize - 1 - b / dot) & 1) != 0 ? light : dark;
                }
            }
        if (bigPicture != null && (bigPicture.width != WalkPixels || bigPicture.height != WalkPixels)) { Destroy(bigPicture); bigPicture = null; }
        if (bigPicture == null)
            bigPicture = new Texture2D(WalkPixels, WalkPixels, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        bigPicture.filterMode = FilterMode.Point;
        bigPicture.SetPixels32(pixels);
        bigPicture.Apply();
        bigMs = (float)watch.Elapsed.TotalMilliseconds;
        walkStepMs = (float)stepWatch.Elapsed.TotalMilliseconds;
    }

    // Over the window: the cell one stands on, outlined, no smaller than 9 units (a sign of 8 pixels is hard to find among 4,096).
    void DrawWalker(Rect r)
    {
        if (!WalkOn || Event.current.type != EventType.Repaint) return;
        float unit = r.width / walkAcross, w = Mathf.Max(9f, unit) + 4f;
        float cx = r.x + (WalkX - closeX / WalkCell + 0.5f) * unit, cy = r.yMax - (WalkY - closeY / WalkCell + 0.5f) * unit;
        var mark = new Rect(cx - 0.5f * w, cy - 0.5f * w, w, w);
        Outline(new Rect(mark.x - 1f, mark.y - 1f, mark.width + 2f, mark.height + 2f), new Color(0f, 0f, 0f, 0.8f));
        Outline(mark, Color.white);
    }

    // ---------------------------------------------------------------------------------
    // Summary and check
    // ---------------------------------------------------------------------------------

    string WalkSummary()
    {
        if (cellTypes == null || cellTypes.Length != walkAcross * walkAcross) return "walk: on";
        int k = (int)(WalkY - closeY / WalkCell) * walkAcross + (int)(WalkX - closeX / WalkCell);
        string on = "";
        if (k >= 0 && k < cellTypes.Length)
        {
            byte thing = cellThings != null ? cellThings[k] : CoverRule.None;
            on = $"standing on {CellNames[cellTypes[k]]}" + (thing != CoverRule.None ? $", under a {KindNames[thing & CoverRule.KindBits]}" : "") + "; ";
        }
        return $"walk: {on}{walkSteps} steps; a window of {walkAcross} cells of {KmPerView * 1000f * WalkCell / UnitsPerView:0.00} m; the last step {walkStepMs:0.0} ms; " +
               $"{cellTiles.Count} tiles of {WalkN} cells kept, the last {walkTilesMade} new in {walkTileMs:0} ms";
    }

    // Burst check, walking: the window cut out of the tiles against the same cells of the zone made as a picture around the
    // view; and what a step costs, over 32 steps to the east.
    string WalkCheck()
    {
        if (!RiversAvailable) return "";
        bool hadPicture = bigPicture != null, keepWalking = walking;
        BigColour keepColour = bigColour;
        float keepWanted = bigWanted, keepScale = bigScale;
        long keepX = ViewX, keepY = ViewY;
        try
        {
            bigColour = BigColour.Ground;
            walking = false;
            MakeBigPicture(WalkScale);
            byte[] types = cellTypes, things = cellThings;
            long zx = closeX, zy = closeY;
            cellTiles.Clear();
            walking = true;
            MakeBigPicture(WalkScale);
            int tiles = walkTilesMade, across = walkAcross, differ = 0, thingsDiffer = 0, seen = 0;
            float tileMs = walkTileMs;
            for (int j = 0; j < across; j++)
                for (int i = 0; i < across; i++)
                {
                    long zi = (closeX - zx) / WalkCell + i, zj = (closeY - zy) / WalkCell + j;
                    if (zi < 0 || zj < 0 || zi >= WalkN || zj >= WalkN) continue;
                    int a = j * across + i, b = (int)(zj * WalkN + zi);
                    seen++;
                    if (cellTypes[a] != types[b]) differ++;
                    if (things != null && cellThings != null && cellThings[a] != things[b]) thingsDiffer++;
                }
            const int steps = 32;
            var ms = new float[steps];
            int newTiles = 0;
            for (int s = 0; s < steps; s++)
            {
                SetView(ViewX + WalkCell, ViewY);
                int before = cellTiles.Count;
                MakeBigPicture(WalkScale);
                ms[s] = bigMs;
                newTiles += cellTiles.Count - before;
            }
            System.Array.Sort(ms);
            return $"\nwalk: a window of {across} cells from {tiles} tiles of {WalkN} made in {tileMs:0} ms; against the zone made as a picture: {differ} types and {thingsDiffer} things differ of {seen} cells; " +
                   $"{steps} steps to the east: median {ms[steps / 2]:0.0} ms, the slowest {ms[steps - 1]:0.0} ms, {newTiles} new tiles";
        }
        finally
        {
            walking = keepWalking;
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
