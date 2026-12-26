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
// - Step 5d: the ground counts. StepRule (NoiseLab.StepRule) says how one is on each cell (walking, wading, swimming, blocked)
//   and the seconds of a step; a tap looks for the quickest way over the window (A*, planned again at every step); the current
//   of a river carries who swims. Nothing of this is in the code of a map.
public partial class NoiseLab
{
    const int WalkCell = (int)(UnitsPerView / 4096 / WalkN);   // 2 units, 1.19 m: WalkScale is 1 / 4096
    const int WalkPixels = 512;                                // the picture of the window
    const int WalkTilesKept = 9;                               // about 1.9 MB each (5.5 with what Tap: reads keeps)
    const long WalkTilesAround = (long)PlanetPeriod * UnitsPerView / (WalkN * WalkCell);
    const float WalkStepsPerSecond = 12f;                      // after a tap, by hand; a battery walks a step per picture
    const ulong WalkerGlyph = 0x18183C5A18242400UL;
    const ulong CarrierGlyph = 0x5A5A3C1818242400UL;           // both arms up, under what is carried (Claudio, 2026-12-26)
    ulong WhoGlyph(byte mode) => mode == StepRule.Swim ? SwimmerGlyph : RockInHands ? CarrierGlyph : sitting ? SitGlyph : gait == SenseRule.Sneak ? SneakGlyph : WalkerGlyph;
    const ulong SwimmerGlyph = 0x0000185A3C00A55AUL;           // head and arms over two waves
    const ulong BlockGlyph = 0x003C7E7E7E7E3C00UL;             // step 5d: a cell that blocks the way: a trunk seen from above, a stone
    static readonly string[] CurrentNames = { "off", "x1", "x2" };
    const int WalkCrownRadius = 4;                             // cells (4.8 m) around who walks where what is overhead is seen through
    static readonly Color32 ForestFloor = new Color32(0x5C, 0x46, 0x2E, 255); // leaf litter: what the floor of a Valdivian forest is under its crowns
    static readonly Color32 CanopyEdge = new Color32(0xE6, 0xEE, 0xB4, 255);  // where what is overhead ends

    // The floor under what is overhead: leaf litter under a forest, any other ground in its own colour, in shade.
    static Color32 UnderFloor(byte type) => type == CellJob.Forest ? ForestFloor : Color32.Lerp(Color.black, CellColours[type], 0.8f);
    // Under rock: the floor in deeper shade than under a crown.
    static Color32 UnderRock(byte type) => Color32.Lerp(Color.black, CellColours[type], 0.6f);

    // What is overhead at a cell of the window: a crown, or a roof of rock (NoiseLab.Roof).
    bool OverheadAt(int k) => GroundCell.Overhead(cellThings != null ? cellThings[k] : CoverRule.None, cellRoofs != null ? cellRoofs[k] : GroundCell.Sky);
    bool RoofedAt(int k) => cellRoofs != null && cellRoofs[k] != GroundCell.Sky;

    sealed class CellTile
    {
        public byte[] types, things;                   // things: null with Cover at 0
        public byte[] roofs;                           // NoiseLab.Roof: null with Shelters at 0
        public float[] depths, facts, temp, moist, heights; // facts: null while Tap: reads is off
        public float[] flowX, flowY;                   // step 5d: the current, m/s east and north; null = no river near
        public Color32[] colours;
        public int used;
        public GroundCellTile ground;                      // H0b: the same arrays, as the door gives them (NoiseLab.Door)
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
    // Step 5d
    int walkCurrent = 1;                 // how much of the current counts: 0 = none (nothing carries the swimmer), 1 = as the river gives it, 2 = twice
    byte[] walkMode;                     // of each cell of the window, as StepRule
    float[] walkFlowX, walkFlowY;        // of the window; null = no river
    double walkSeconds, walkDriftX, walkDriftY; // on foot since Walk was turned on; cells the current has carried and no step has shown yet
    int walkLastMs, walkCarried, walkLeft;      // of the last step: its milliseconds and the cells the current carried; steps a walk may still take
    float walkPlanMs;
    string walkNote = "";
    readonly List<long> walkPath = new List<long>(); // the way last planned: x, y of each cell
    int[] planCost, planFrom;
    long[] planHeap;

    bool WalkAvailable => bigScale == WalkScale && bigColour == BigColour.Ground && RiversAvailable;
    bool WalkOn => walking && WalkAvailable && !makingTile;
    float BigSpan => WalkOn ? WalkScale * walkAcross / WalkN / Near * (FarOn ? 2f : 1f) : bigScale; // of a view: what the picture shows across

    void WalkReset()
    {
        walkGoing = false;
        restMode = 0; // NoiseLab.Body
        walkWorld = 0.0;
        walkMetresGone = 0.0;
        traceNew = true; // NoiseLab.Trace: another game
        readPinned = false;
        walkSeconds = walkDriftX = walkDriftY = 0.0;
        walkSteps = 0;
        walkPath.Clear();
        walkNote = "";
        ClearAnimals(); // NoiseLab.Animals
    }

    // The zone of 305 m, opened or reached with the scale's arrows: on foot and with signs (large ones stay). Walk: off is one tap away.
    void WalkFromHere()
    {
        bigColour = BigColour.Ground;
        if (cellGlyphs == 0) cellGlyphs = 1;
        walking = true;
        WalkReset();
    }

    void WalkButton()
    {
        if (!WalkAvailable) return;
        if (GUILayout.Button(new GUIContent(walking ? "Walk: on" : "Walk: off", "Walking over the cells of 1.19 m. The figure in the middle is where you stand; the arrow keys move it one cell, a tap walks it there (with Tap: reads, a tap reads a cell instead). The window is 64 cells across, 76 m, each with its sign or its colour; 32 cells with large signs. Nothing blocks the way."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f)))
        {
            walking = !walking;
            WalkReset();
        }
        if (walking && GUILayout.Button(new GUIContent("Current: " + CurrentNames[walkCurrent], "How much the current of a river counts on foot. x1 = as the river gives it: who swims is carried downstream, and fast shallow water takes the footing (depth × speed over 0.8 m²/s). x2 = twice as fast. off = still water: nothing carries."),
                GUILayout.MinWidth(60f), GUILayout.MaxWidth(130f), GUILayout.Height(30f)))
        {
            walkCurrent = (walkCurrent + 1) % CurrentNames.Length;
            bigDirty = true;
        }
    }

    // The cell that holds the middle of the view.
    long WalkX => FloorDiv(ViewX + UnitsPerView / 2, WalkCell);
    long WalkY => FloorDiv(ViewY + UnitsPerView / 2, WalkCell);

    // A tap on the window, at this share of its width from its lower left corner: walk to that cell.
    void WalkTap(float fx, float fy)
    {
        CellAt(fx, fy, out long toX, out long toY); // NoiseLab.Near
        if (throwing) { Throw(toX, toY); return; } // NoiseLab.Hunt
        // On oneself (or a cell or two away: a finger is no finer) while on the way: stop here.
        bool stops = (walkGoing || restMode != 0) && System.Math.Abs(toX - WalkX) <= FingerCells && System.Math.Abs(toY - WalkY) <= FingerCells;
        if (TraceBegin("tap", WalkerCell))
        {
            TraceAdd("toX", toX);
            TraceAdd("toY", toY);
            TraceAdd("does", stops ? "stop" : BodyStops ? "nothing" : "walk");
            TraceEnd();
        }
        if (stops) { DropGoal("a tap on oneself"); Rest(0, "a tap on oneself"); return; }
        farWay.Clear();
        if (BodyStops) return; // spent or worse: no goal waits for the strength to come back
        walkToX = toX;
        walkToY = toY;
        FarWay(); // NoiseLab.Far
        walkGoing = true;
        walkDue = 0f;
        walkLeft = 64 + 4 * (int)System.Math.Max(System.Math.Abs(walkToX - WalkX), System.Math.Abs(walkToY - WalkY)); // a walk that does not arrive ends
    }

    // Update, before the picture is made again: one step towards where a tap asked, once the last one has been drawn.
    void WalkStep()
    {
        if (!walkGoing) return;
        if (!WalkOn || bigPicture == null) { walkGoing = false; return; }
        if (bigDirty || dirty || recordWant || (battery == null && Time.unscaledTime < walkDue)) return;
        if (walkToX == WalkX && walkToY == WalkY) { walkGoing = false; walkPath.Clear(); TraceSay("arrived", WalkerCell); return; }
        // Step 5d: the quickest way over the window, looked for again at every step (the current may have carried the walker).
        if (walkLeft-- <= 0) { DropGoal("too many steps"); return; }
        if (!WalkPlan(out int sx, out int sy)) { DropGoal("no way nearer"); return; }
        if (!WalkOneStep(sx, sy, true)) { DropGoal(walkNote == "" ? "no step" : walkNote); return; }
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
            bedFlowWanted = true; // step 5d: the current of the rivers, kept with the tile
            SetView(x + half - UnitsPerView / 2, y + half - UnitsPerView / 2);
            MakeBigPicture(WalkScale);
            if (closeX != x || closeY != y) Debug.LogWarning($"[NoiseLab] walk: the tile {tx}, {ty} was made at {closeX}, {closeY} and not at {x}, {y}");
            return new CellTile
            {
                types = cellTypes, things = cellThings, roofs = cellRoofs, depths = cellDepths, facts = cellFacts, flowX = cellFlowX, flowY = cellFlowY,
                temp = (float[])bigTemp.Clone(), moist = (float[])bigMoist.Clone(), heights = (float[])bigHeights.Clone(),
                colours = bigPicture.GetPixels32()
            };
        }
        finally
        {
            cellGlyphs = keepGlyphs;
            shade = keepShade;
            bedFlowWanted = false;
            cellFlowX = cellFlowY = null;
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
        bool dim = LightWanted(SunOver(y0 + across / 2)), heatMade = HeatWanted || dim || bodyOn;
        int pad = System.Math.Max(heatMade ? HeatRule.SnowReach : 0, FarOn ? (FarAcross - across) / 2 : 0); // NoiseLab.Heat reads a little past the window, and NoiseLab.Far is wider
        for (long ty = System.Math.Max(0L, FloorDiv(y0 - pad, WalkN)); ty <= System.Math.Min(WalkTilesHigh - 1L, FloorDiv(y0 + across - 1 + pad, WalkN)); ty++)
            for (long tx = FloorDiv(x0 - pad, WalkN); tx <= FloorDiv(x0 + across - 1 + pad, WalkN); tx++)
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
            TrimCellTiles(); // the one not looked at for longest goes (NoiseLab.Door)
        }
        var stepWatch = System.Diagnostics.Stopwatch.StartNew();

        // The arrays of a picture are the window's: what reads a picture reads the window.
        bigScale = WalkScale;
        bigW = bigH = across;
        closeX = x0 * WalkCell;
        closeY = y0 * WalkCell;
        closePixel = WalkCell;
        bigOrigin = new Vector2((float)(closeX / (double)UnitsPerView), (float)(closeY / (double)UnitsPerView - LatitudeSpan));
        MakeFar(x0, y0); // NoiseLab.Far
        cellTypes = CutTiles(cellTiles, x0, y0, across, t => t.types);
        cellThings = CutTiles(cellTiles, x0, y0, across, t => t.things);
        cellRoofs = CutTiles(cellTiles, x0, y0, across, t => t.roofs);
        cellDepths = CutTiles(cellTiles, x0, y0, across, t => t.depths);
        cellFacts = CutTiles(cellTiles, x0, y0, across, t => t.facts, CellJob.Facts);
        bigTemp = CutTiles(cellTiles, x0, y0, across, t => t.temp);
        bigMoist = CutTiles(cellTiles, x0, y0, across, t => t.moist);
        bigHeights = CutTiles(cellTiles, x0, y0, across, t => t.heights);
        walkFlowX = CutTiles(cellTiles, x0, y0, across, t => t.flowX);
        walkFlowY = CutTiles(cellTiles, x0, y0, across, t => t.flowY);
        Color32[] colours = CutTiles(cellTiles, x0, y0, across, t => t.colours);
        PlacesHere(x0, y0, across, colours); // NoiseLab.Places
        MakeSeason(); // NoiseLab.Season
        SeasonColours(colours, x0, y0, across);
        SeasonSnows(cellTypes, bigTemp, bigMoist, cellRoofs, colours, x0, y0, across);
        MakeTide(cellTypes, cellDepths, bigHeights, colours, across, closeX, closeY, WalkCell); // NoiseLab.Tide
        if (walkMode == null || walkMode.Length != across * across) walkMode = new byte[across * across];
        for (int k = 0; k < walkMode.Length; k++)
            walkMode[k] = StepRule.Mode(cellTypes[k], cellThings != null ? cellThings[k] : CoverRule.None, cellDepths[k], WalkSpeedAt(k));
        bigHeightsKey = bigClimateKey = null; // the next picture that is not a window makes its own
        bigInland = null;
        bigBed = null;
        System.Array.Clear(cellCount, 0, cellCount.Length);
        foreach (byte t in cellTypes) cellCount[t]++;
        CountThings(closePixel);

        var pixels = new Color32[WalkPixels * WalkPixels];
        bool heights = HeightDrawn;
        MakeAir();
        MakeExposure(); // NoiseLab.Exposure
        var heatWatch = System.Diagnostics.Stopwatch.StartNew();
        heatAdds = heatMade ? MakeHeat(x0, y0, across, useBurst, out fireLit) : null;
        AddExposure();
        MakeWind(); // NoiseLab.Animals
        if (animalsOn) MakeRiverLoud();
        HerdsHere();
        MakeView(useBurst); // NoiseLab.Senses
        PlacesSeen(); // NoiseLab.Places
        FindSigns(); // NoiseLab.Tracks
        ItemsHere(); // NoiseLab.Items
        heatMs = (float)heatWatch.Elapsed.TotalMilliseconds;
        int walker = (int)(wy - y0) * across + (int)(wx - x0);
        bool heat = heatShown && heatAdds != null;
        byte[] sources = SourcesHere(x0, y0, across);
        // What is overhead (today the crown of a tree) lets the ground show through around the walker, the more the nearer, under it or not
        // yet: one sees where one is about to go in. Only the picture: the cells are the same.
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
            {
                int k = j * across + i;
                Color32 c = colours[k];
                bool seenThrough = false;
                bool rock = RoofedAt(k);
                if (walkMode[k] != StepRule.Blocked && OverheadAt(k))
                {
                    int di = i - walker % across, dj = j - walker / across, far = di * di + dj * dj;
                    if (far <= WalkCrownRadius * WalkCrownRadius)
                    {
                        seenThrough = true;
                        c = Color32.Lerp(c, rock ? UnderRock(cellTypes[k]) : UnderFloor(cellTypes[k]), 0.95f - 0.35f * far / (WalkCrownRadius * WalkCrownRadius));
                    }
                    else if (rock) c = Color32.Lerp(c, CellColours[CellJob.Rock], 0.85f); // from above, the rock that hangs over the floor
                }
                Color32 dark = c, light = c;
                ulong sign = 0UL;
                if (cellGlyphs > 0)
                {
                    dark = Color32.Lerp(Color.black, c, 0.55f);
                    light = Color32.Lerp(c, Color.white, 0.45f);
                    byte type = cellTypes[k], thing = cellThings != null ? cellThings[k] : CoverRule.None;
                    int kind = thing & CoverRule.KindBits;
                    sign = rock && !seenThrough ? CellGlyphs[CellJob.Rock] : CellGlyphs[type];
                    if (kind != 0 && !seenThrough && !rock && (MixedView || ThingSays(kind, thing >> CoverRule.LevelShift & 3, type))) // under a crown, the sign of the ground
                    {
                        sign = KindGlyphs[kind];
                        Color32 leaf = KindColours[kind];
                        if (kind == CoverRule.Broadleaf) SeasonLeaf(k, x0, y0, across, ref leaf); // NoiseLab.Season
                        light = Color32.Lerp(leaf, Color.white, 0.45f);
                    }
                    else if (MixedView && type > CellJob.Shallow && !(rock && !seenThrough)) { sign = 0UL; dark = Color32.Lerp(Color.black, c, MixedGround); SlopeColours(k, true, c, ref sign, ref dark, ref light); } // NoiseLab.Near; and which way it falls, NoiseLab.Relief
                    if (ReliefView && kind != 0 && type > CellJob.Shallow) { ulong own = 0UL; SlopeColours(k, false, c, ref own, ref dark, ref light); }
                    if (kind != 0 && !rock && TrunkHere(thing)) { sign = ThinTrunk; light = TrunkLight; } // of a tree that lets one by: NoiseLab.Trunks
                }
                if (walkMode[k] == StepRule.Blocked) // step 5d: what blocks is seen, in colours and with signs
                {
                    bool stone = cellThings != null && (cellThings[k] & CoverRule.KindBits) == CoverRule.Boulder;
                    sign = stone ? BlockGlyph : TrunkGlyph(x0 + i, y0 + j); // the wider its crown, the thicker
                    light = stone ? new Color32(0xD8, 0xD8, 0xD0, 255) : new Color32(0x6E, 0x44, 0x22, 255);
                    dark = stone ? new Color32(0x50, 0x50, 0x4C, 255) : new Color32(0x1C, 0x12, 0x08, 255);
                }
                if (sources != null && sources[k] != 0)
                {
                    sign = sources[k] == 2 ? LavaGlyph : sources[k] == 3 ? EmbersGlyph : FireGlyph;
                    dark = sources[k] == 2 ? LavaDark : new Color32(0x38, 0x14, 0x08, 255);
                    light = sources[k] == 3 ? EmbersColour : LavaLight;
                }
                else if (heat) HeatColours(FeltAt(k), ref dark, ref light);
                if (heights) HeightColours(k, walker, ref dark, ref light); // NoiseLab.Height
                if (k == walker)
                {
                    sign = WhoGlyph(walkMode[k]);
                    dark = new Color32(0, 0, 0, 255);
                    light = new Color32(255, 255, 255, 255);
                }
                for (int r = 0; r < block; r++)
                {
                    int line = (int)(sign >> (8 * (GlyphSize - 1 - r / dot))) & 0xFF, at = (j * block + block - 1 - r) * WalkPixels + i * block; // the texture's rows go up
                    for (int b = 0; b < block; b++) pixels[at + b] = (line >> (GlyphSize - 1 - b / dot) & 1) != 0 ? light : dark;
                }
                if (seenThrough && k != walker) // the edge of what is overhead: a light line on each side where it ends
                {
                    int edge = Mathf.Max(1, dot), x = i * block, y = j * block;
                    for (int side = 0; side < 4; side++)
                    {
                        int ni = i + (side == 0 ? 1 : side == 1 ? -1 : 0), nj = j + (side == 2 ? 1 : side == 3 ? -1 : 0);
                        if (ni >= 0 && nj >= 0 && ni < across && nj < across && OverheadAt(nj * across + ni)) continue;
                        for (int r = 0; r < block; r++)
                            for (int e = 0; e < edge; e++)
                            {
                                int px = side == 0 ? x + block - 1 - e : side == 1 ? x + e : x + r, py = side == 2 ? y + block - 1 - e : side == 3 ? y + e : y + r;
                                pixels[py * WalkPixels + px] = CanopyEdge;
                            }
                    }
                }
            }
        if (heights && walker >= 0) // no line over who walks (Claudio, 2026-12-26)
        {
            var who = new Color32[block * block];
            int from = walker / across * block * WalkPixels + walker % across * block;
            for (int y = 0; y < block; y++) System.Array.Copy(pixels, from + y * WalkPixels, who, y * block, block);
            HeightEdges(pixels, across, block, dot);
            for (int y = 0; y < block; y++) System.Array.Copy(who, y * block, pixels, from + y * WalkPixels, block);
        }
        PaintSlipMarks(pixels, x0, y0, across, block, walker); // NoiseLab.Relief
        if (dim && fireLit != null) // NoiseLab.Hour
        {
            var lightWatch = System.Diagnostics.Stopwatch.StartNew();
            LightWindow(pixels, fireLit, HourRule.Light(SunHere.z, MoonLight), across, walker, useBurst);
            lightMs = (float)lightWatch.Elapsed.TotalMilliseconds;
        }
        if (bigPicture != null && (bigPicture.width != WalkPixels || bigPicture.height != WalkPixels)) { Destroy(bigPicture); bigPicture = null; }
        if (bigPicture == null)
            bigPicture = new Texture2D(WalkPixels, WalkPixels, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        FinishWalk(pixels, heat, dim && fireLit != null); // NoiseLab.Drift: what floats, and the signs over it
        bigPicture.filterMode = FilterMode.Point;
        bigPicture.SetPixels32(pixels);
        bigPicture.Apply();
        bigMs = (float)watch.Elapsed.TotalMilliseconds;
        walkStepMs = (float)stepWatch.Elapsed.TotalMilliseconds;
    }

    // ---------------------------------------------------------------------------------
    // Step 5d: the rule of the step, the current and the way
    // ---------------------------------------------------------------------------------

    static double WalkMetres => KmPerView * 1000.0 * WalkCell / UnitsPerView; // 1.19 m

    // m/s of the current at a cell of the window, as Current counts it.
    double WalkSpeedAt(int k)
    {
        if (walkFlowX == null || walkFlowY == null || walkCurrent == 0) return 0.0;
        double x = walkFlowX[k], y = walkFlowY[k];
        return walkCurrent * System.Math.Sqrt(x * x + y * y);
    }

    // For Tap: reads, while walking: how one would be on this cell of the window, and what a step onto it costs on the level.
    string WalkReads(int k)
    {
        if (!WalkWindowReady || k < 0 || k >= walkMode.Length) return null;
        byte mode = walkMode[k], thing = cellThings != null ? cellThings[k] : CoverRule.None;
        double speed = WalkSpeedAt(k);
        if (mode == StepRule.Blocked)
            return "on foot: BLOCKED, " + ((thing & CoverRule.KindBits) == CoverRule.Boulder ? "a large boulder" : $"the trunk of this large {KindNames[thing & CoverRule.KindBits]}");
        int ms = StepRule.Milliseconds(mode, cellTypes[k], thing, cellDepths[k], speed, 0.0, WalkMetres);
        string water = mode == StepRule.Walk ? "" : speed > 0.0 ? $", current {speed:0.00} m/s to {Mathf.Atan2(walkFlowY[k], walkFlowX[k]) * Mathf.Rad2Deg:0}° (0 = east, 90 = north), depth × speed {cellDepths[k] * speed:0.00} m²/s" : ", still water";
        return $"on foot: {StepRule.Names[mode]}, {ms / 1000f:0.00} s a step on the level{water}";
    }

    // Milliseconds of the step between two neighbours of the window, by StepRule. 0 = blocked.
    int WalkMs(int from, int to, out byte mode)
    {
        mode = walkMode[to];
        int by = to > from ? to - from : from - to;
        double run = WalkMetres * (by == 1 || by == walkAcross ? 1.0 : 1.4142135623730951);
        double rise = bigHeights != null ? ((double)bigHeights[to] - bigHeights[from]) * MetresPerHeight : 0.0;
        return StepRule.Milliseconds(mode, cellTypes[to], cellThings != null ? cellThings[to] : CoverRule.None, cellDepths[to], WalkSpeedAt(to), rise, run);
    }

    bool WalkWindowReady => walkMode != null && cellTypes != null && cellDepths != null && walkMode.Length == walkAcross * walkAcross && cellTypes.Length == walkMode.Length;

    // One step to a neighbour: an arrow key, or a step of the way to where a tap asked. False: no step (blocked, or the edge of the world).
    // Who swims is carried: the current times the seconds of the step, in cells; what does not make a whole cell is kept for the next.
    // careful: a step of a way planned, that slows down where one would slip (NoiseLab.Slope).
    bool walkCareful;
    bool WalkOneStep(int sx, int sy, bool careful = false)
    {
        if (!WalkWindowReady || (sx == 0 && sy == 0)) return false;
        stillSince = Time.unscaledTime;
        if (BodyStops) { walkNote = body.spent && !AdventureOver ? SpentNote : walkNote; return false; } // NoiseLab.Body
        Rest(0, "walking");
        sitting = false; // NoiseLab.Rest
        int across = walkAcross, ci = (int)(WalkX - closeX / WalkCell), cj = (int)(WalkY - closeY / WalkCell), i = ci + sx, j = cj + sy;
        if (ci < 0 || cj < 0 || ci >= across || cj >= across || i < 0 || j < 0 || i >= across || j >= across) return false;
        if (!Walkable(WalkY + sy) && Walkable(WalkY)) // NoiseLab.Start
        {
            walkNote = noticeSaid = "the world ends here";
            noticeAt = Time.unscaledTime;
            return false;
        }
        int to = j * across + i, ms = WalkMs(cj * across + ci, to, out byte mode), carried = 0;
        if (ms == 0)
        {
            byte thing = cellThings != null ? cellThings[to] : CoverRule.None;
            walkNote = $"blocked by a large {KindNames[thing & CoverRule.KindBits]}";
            TraceSay("blocked", cj * across + ci, "by", KindNames[thing & CoverRule.KindBits]);
            return false;
        }
        byte goes = careful ? CarefulGait(cj * across + ci, to) : gait, slips = SlipCause(cj * across + ci, to, goes); // NoiseLab.Slope
        walkCareful = goes != gait;
        if (RockInHands && mode == StepRule.Swim) LoseRock(); // NoiseLab.Roll
        ms = SenseRule.Paced(ms, mode, goes); // the way is looked for as if walking
        if (RockInHands) ms = (int)(ms * RockSlows + 0.5);
        if (mode == StepRule.Swim && walkFlowX != null && walkCurrent > 0) carried = Carry(ref i, ref j, to, ms / 1000.0);
        else walkDriftX = walkDriftY = 0.0;
        long beforeX = ViewX, beforeY = ViewY;
        SetView(ViewX + (long)(i - ci) * WalkCell, ViewY + (long)(j - cj) * WalkCell);
        if (ViewX == beforeX && ViewY == beforeY && carried == 0) return false; // a pole; carried back to where it was, a stroke counts all the same
        double run = WalkMetres * (sx != 0 && sy != 0 ? 1.4142135623730951 : 1.0), rise = bigHeights != null ? ((double)bigHeights[to] - bigHeights[cj * across + ci]) * MetresPerHeight : 0.0;
        double feels = SlopeFeels * rise / run, effort = BodyRule.Effort(mode, cellDepths[to], WalkSpeedAt(to), feels, run, ms / 1000.0); // NoiseLab.Slope
        if (mode == StepRule.Wade && StaffInHand) effort = System.Math.Max(BodyRule.WadeLeast, StaffSaves * effort); // NoiseLab.Equip
        byte how = GoesAs(mode, goes); // NoiseLab.Near
        if (mode == StepRule.Walk && how != SenseRule.Run && StaffInHand && (rise / run >= StaffSlope || StepRule.Rough(cellTypes[to], cellThings != null ? cellThings[to] : CoverRule.None) >= StaffRough)) effort = System.Math.Max(BodyRule.Still, (rise / run >= StaffSlope ? StaffClimbs : StaffEases) * effort);
        if (how == SenseRule.Run) effort = System.Math.Max(effort, SenseRule.RunEffort(feels, run, ms / 1000.0));
        else if (how == SenseRule.Sneak) effort += SenseRule.SneakEffort;
        if (slips != SlipNone) effort = System.Math.Max(effort, BodyRule.Steep); // NoiseLab.Slope
        effort = Laden(effort); // NoiseLab.Bag
        faceX = sx;
        faceY = sy;
        lookedRound = gaitTold = false;
        SpendTime(to, ms / 1000.0, effort, false, how); // NoiseLab.Body
        drownTicks = 0;
        walkMetresGone += run;
        walkSteps++;
        walkSeconds += ms / 1000.0;
        walkLastMs = ms;
        walkCarried = carried;
        walkNote = "";
        TellNotice(); // NoiseLab.Animals
        TraceWalked(to, ms, carried, rise); // NoiseLab.Trace
        AdventureCheck(to); // NoiseLab.Adventure
        if (slips != SlipNone && !AdventureOver) SlipBegins(sx, sy, slips); // NoiseLab.Relief
        viewStale = true;
        bigDirty = true;
        if (rec != null) { playValue = walkSteps; recordWant = true; } // NoiseLab.Record: a picture per step
        return true;
    }

    // The current of the cell `at` carries who swims for so many seconds from i, j, which change; how many cells.
    int Carry(ref int i, ref int j, int at, double seconds)
    {
        int across = walkAcross, carried = 0;
        walkDriftX += walkCurrent * walkFlowX[at] * seconds / WalkMetres;
        walkDriftY += walkCurrent * walkFlowY[at] * seconds / WalkMetres;
        while (true)
        {
            int hx = (int)walkDriftX, hy = (int)walkDriftY, ax = System.Math.Abs(hx), ay = System.Math.Abs(hy);
            if (hx == 0 && hy == 0) break;
            int mx = ax >= ay ? System.Math.Sign(hx) : 0, my = ay >= ax ? System.Math.Sign(hy) : 0, ni = i + mx, nj = j + my;
            byte next = ni < 0 || nj < 0 || ni >= across || nj >= across ? StepRule.Blocked : walkMode[nj * across + ni];
            if (next == StepRule.Walk || next == StepRule.Blocked) { walkDriftX = walkDriftY = 0.0; break; } // against the bank, or out of what is seen
            i = ni;
            j = nj;
            carried++;
            walkDriftX -= mx;
            walkDriftY -= my;
            if (next == StepRule.Wade) { walkDriftX = walkDriftY = 0.0; break; } // the feet touch the bed
        }
        return carried;
    }

    // The quickest way over the window from where one stands to the cell a tap asked for (the nearest of the window, if it lies
    // outside), and its first step. A*: each step costs what StepRule says, so going up is not going down; the least a metre
    // takes anywhere, a second, times the distance left is never more than the truth. Where no way reaches, to the cell reached
    // that lies nearest. False: there is no step to take.
    bool WalkPlan(out int sx, out int sy)
    {
        sx = sy = 0;
        if (!WalkWindowReady) return false;
        var watch = System.Diagnostics.Stopwatch.StartNew();
        int across = walkAcross, count = across * across;
        long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
        int si = (int)(WalkX - x0), sj = (int)(WalkY - y0);
        if (si < 0 || sj < 0 || si >= across || sj >= across) return false;
        long toX = walkToX, toY = walkToY;
        FarLeg(ref toX, ref toY); // NoiseLab.Far
        int ti = (int)System.Math.Min(System.Math.Max(toX - x0, 0L), across - 1L), tj = (int)System.Math.Min(System.Math.Max(toY - y0, 0L), across - 1L);
        int start = sj * across + si, goal = tj * across + ti;
        if (planCost == null || planCost.Length != count) { planCost = new int[count]; planFrom = new int[count]; }
        if (planHeap == null || planHeap.Length < 8 * count + 8) planHeap = new long[8 * count + 8];
        for (int k = 0; k < count; k++) planCost[k] = int.MaxValue;
        double metres = WalkMetres;
        int Left(int k)
        {
            int dx = System.Math.Abs(k % across - ti), dy = System.Math.Abs(k / across - tj);
            return (int)(metres * (System.Math.Max(dx, dy) + 0.41421356 * System.Math.Min(dx, dy)) * StepRule.LeastMs);
        }
        long[] heap = planHeap;
        int size = 0;
        void Push(long key)
        {
            int at = size++;
            while (at > 0 && heap[(at - 1) / 2] > key) { heap[at] = heap[(at - 1) / 2]; at = (at - 1) / 2; }
            heap[at] = key;
        }
        long Pop()
        {
            long top = heap[0], last = heap[--size];
            int at = 0;
            while (true)
            {
                int child = 2 * at + 1;
                if (child >= size) break;
                if (child + 1 < size && heap[child + 1] < heap[child]) child++;
                if (heap[child] >= last) break;
                heap[at] = heap[child];
                at = child;
            }
            heap[at] = last;
            return top;
        }
        planCost[start] = 0;
        planFrom[start] = -1;
        Push((long)Left(start) << 12 | (uint)start);
        int best = start, bestLeft = Left(start);
        bool reached = false;
        while (size > 0)
        {
            long key = Pop();
            int k = (int)(key & 4095), left = Left(k), cost = planCost[k];
            if (key >> 12 != (long)cost + left) continue; // an older, dearer way to this cell
            if (k == goal) { reached = true; break; }
            if (left < bestLeft) { best = k; bestLeft = left; }
            int i = k % across, j = k / across;
            for (int d = 0; d < 8; d++)
            {
                int ni = i + (d == 0 || d == 3 || d == 5 ? -1 : d == 2 || d == 4 || d == 7 ? 1 : 0), nj = j + (d < 3 ? -1 : d < 5 ? 0 : 1);
                if (ni < 0 || nj < 0 || ni >= across || nj >= across) continue;
                int n = nj * across + ni, ms = WalkMs(k, n, out byte mode);
                if (ms == 0 || n != goal && heatSources.Count > 0 && FireAt(n)) continue; // NoiseLab.Act: round a fire
                byte goes = CarefulGait(k, n); // NoiseLab.Slope
                if (goes == SenseRule.Sneak && gait != SenseRule.Sneak) ms = SenseRule.Paced(ms, mode, goes);
                int there = cost + StepRule.PlanMilliseconds(mode, ms, WalkSpeedAt(n)) + (goes == gait && SlipsAt(k, n) ? SlipPlanMs : 0);
                if (there >= planCost[n]) continue;
                planCost[n] = there;
                planFrom[n] = k;
                Push((long)(there + Left(n)) << 12 | (uint)n);
            }
        }
        int end = reached ? goal : best;
        walkPath.Clear();
        walkZigzags = false;
        walkPlanMs = (float)watch.Elapsed.TotalMilliseconds;
        if (end == start)
        {
            if (goal != start) walkNote = "no way from here to there";
            return false;
        }
        int first = end;
        for (int k = end; k != start; k = planFrom[k])
        {
            walkPath.Add(x0 + k % across);
            walkPath.Add(y0 + k / across);
            if (!StaffInHand && bigHeights[end] > bigHeights[start] && SteepAt(k)) walkZigzags = true;
            first = k;
        }
        sx = first % across - si;
        sy = first / across - sj;
        walkPlanMs = (float)watch.Elapsed.TotalMilliseconds;
        return true;
    }

    // Over the window: the cell one stands on, outlined, no smaller than 9 units (a sign of 8 pixels is hard to find among 4,096).
    bool walkZigzags; // the way planned climbs where, straight on, one would slip

    void DrawWalker(Rect r)
    {
        if (!WalkOn || Event.current.type != EventType.Repaint) return;
        float unit = r.width / shownAcross, w = Mathf.Max(9f, unit) + 4f; // NoiseLab.Near
        long left = closeX / WalkCell + shownI, low = closeY / WalkCell + shownJ;
        if (walkGoing) // step 5d: the way planned, a dot per cell
        {
            float dot = Mathf.Max(2f, 0.35f * unit);
            void Dots(List<long> way, int from)
            {
                for (int p = from; p + 1 < way.Count; p += 2)
                {
                    float px = r.x + (way[p] - left + 0.5f) * unit, py = r.yMax - (way[p + 1] - low + 0.5f) * unit;
                    if (px < r.x || py < r.y || px > r.xMax || py > r.yMax) continue;
                    DrawRect(new Rect(px - 0.5f * dot, py - 0.5f * dot, dot, dot), new Color(1f, 1f, 1f, 0.85f));
                }
            }
            Dots(walkPath, 0);
            if (FarWayFits) Dots(farWay, 2 * farLegEnds + 2); // the rest of a long one: NoiseLab.Far
        }
        float cx = r.x + (WalkX - left + 0.5f) * unit, cy = r.yMax - (WalkY - low + 0.5f) * unit;
        var mark = new Rect(cx - 0.5f * w, cy - 0.5f * w, w, w);
        Outline(new Rect(mark.x - 1f, mark.y - 1f, mark.width + 2f, mark.height + 2f), new Color(0f, 0f, 0f, 0.8f));
        Outline(mark, Color.white);
        if (!Tumbling) DrawSlipSides(mark); // NoiseLab.Relief

        // What one stands on, at the foot of the window and new at every step: up to three short lines, in small letters.
        string[] lines = AdventureOver ? null : WalkLines(); // at the end, its panel goes there
        if (lines == null) return;
        const float lineHigh = 14f;
        footStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = false, clipping = TextClipping.Clip, padding = new RectOffset(0, 0, 0, 0), margin = new RectOffset(0, 0, 0, 0), alignment = TextAnchor.MiddleLeft };
        float longest = 0f;
        foreach (string text in lines) longest = Mathf.Max(longest, footStyle.CalcSize(new GUIContent(text)).x);
        float high = lines.Length * lineHigh;
        DrawRect(new Rect(r.x, r.yMax - high - 4f, Mathf.Min(longest + 8f, r.width), high + 4f), new Color(0f, 0f, 0f, 0.6f));
        for (int l = 0; l < lines.Length; l++) GUI.Label(new Rect(r.x + 4f, r.yMax - high - 2f + l * lineHigh, r.width - 4f, lineHigh), lines[l], footStyle);
    }

    GUIStyle footStyle;
    static readonly string[] CompassNames = { "E", "NE", "N", "NW", "W", "SW", "S", "SE" };

    // The cell under the walker: how one is and on what; the water and its current, the last step and what stopped it; its height (NoiseLab.Height).
    string[] WalkLines()
    {
        if (!WalkWindowReady) return null;
        if (GameOn) return null; // it has its own words, under the window: NoiseLab.Game
        int k = (int)(WalkY - closeY / WalkCell) * walkAcross + (int)(WalkX - closeX / WalkCell);
        if (k < 0 || k >= walkMode.Length) return null;
        byte type = cellTypes[k], thing = cellThings != null ? cellThings[k] : CoverRule.None;
        string first = $"{StepRule.Names[walkMode[k]]} · {CellNames[type]}" + (thing != CoverRule.None ? $" · {(GroundCell.Overhead(thing) ? "under a " : "")}{KindNames[thing & CoverRule.KindBits]}" : "") + (RoofedAt(k) ? " · under a rock shelter" : "");
        string second;
        if (cellDepths[k] > 0f && type <= CellJob.Shallow)
        {
            double speed = WalkSpeedAt(k);
            second = $"water {cellDepths[k]:0.00} m · " + (speed > 0.0 ? $"{speed:0.00} m/s {CompassNames[(Mathf.RoundToInt(Mathf.Atan2(walkFlowY[k], walkFlowX[k]) * Mathf.Rad2Deg / 45f) + 8) % 8]}" : "still");
        }
        else second = ""; // dry
        if (walkSteps > 0) second += (second == "" ? "" : " · ") + $"step {walkLastMs / 1000f:0.00} s" + (walkCarried > 0 ? $" · carried {walkCarried}" : "");
        if (walkNote != "") second = walkNote;
        var lines = new List<string> { first };
        if (GoalLine() is string goal) lines.Insert(0, goal);
        if (FeelsLine(k) is string feels) second = second == "" ? feels : feels + " · " + second;
        if (second != "") lines.Add(second);
        if (HeightLine(k) is string high) lines.Add(high + (WarmthLine() is string warm ? " · " + warm : ""));
        if (TideLine() is string tide) lines.Add(tide);
        if (BreezeLine() is string blows) lines.Add(blows);
        if (BodyLine(k) is string body) lines.Add(body);
        if (SenseLine() is string senses) lines.Add(senses); // NoiseLab.Senses
        return lines.ToArray();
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
            on = $"standing on {CellNames[cellTypes[k]]}" + (thing != CoverRule.None ? $", under a {KindNames[thing & CoverRule.KindBits]}" : "") + (RoofedAt(k) ? ", under a rock shelter" : "") + "; ";
            if (WalkWindowReady) // step 5d
            {
                double speed = WalkSpeedAt(k);
                on = $"{StepRule.Names[walkMode[k]]}, " + on;
                if (cellDepths[k] > 0f && cellTypes[k] <= CellJob.Shallow)
                    on += $"water {cellDepths[k]:0.00} m deep" + (speed > 0.0 ? $", current {speed:0.00} m/s to {Mathf.Atan2(walkFlowY[k], walkFlowX[k]) * Mathf.Rad2Deg:0}° (0 = east, 90 = north)" : ", still") + "; ";
                on += $"{(int)(walkSeconds / 60.0)} min {walkSeconds % 60.0:00.0} s on foot, the last step {walkLastMs / 1000f:0.00} s" + (walkCarried > 0 ? $" and {walkCarried} cells carried by the current" : "") + "; "
                    + (walkNote != "" ? walkNote + "; " : "") + (walkPlanMs > 0f ? $"the way looked for in {walkPlanMs:0.00} ms; " : "") + $"current {CurrentNames[walkCurrent]}; ";
            }
        }
        return $"walk: {on}{walkSteps} steps; a window of {walkAcross} cells of {KmPerView * 1000f * WalkCell / UnitsPerView:0.00} m; the last step {walkStepMs:0.0} ms; " +
               $"{cellTiles.Count} tiles of {WalkN} cells kept, the last {walkTilesMade} new in {walkTileMs:0} ms\n{HeightSummary()}\n{HeatSummary()}\n{HourSummary()}\n{AirSummary()}\n{TideSummary()}\n{ExposureSummary()}\n{SeasonSummary()}\n{AnimalSummary()}\n{BodySummary()}\n{AdventureSummary()}\n{TraceSummary()}";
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
            byte[] types = cellTypes, things = cellThings, roofs = cellRoofs;
            long zx = closeX, zy = closeY;
            cellTiles.Clear();
            walking = true;
            MakeBigPicture(WalkScale);
            int tiles = walkTilesMade, across = walkAcross, differ = 0, thingsDiffer = 0, roofsDiffer = 0, roofed = 0, seen = 0;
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
                    if ((roofs != null ? roofs[b] : GroundCell.Sky) != (cellRoofs != null ? cellRoofs[a] : GroundCell.Sky)) roofsDiffer++;
                    if (RoofedAt(a)) roofed++;
                }
            // Step 5d: how one is on the cells of the window, and the way to its far corner.
            var modes = new int[4];
            foreach (byte m in walkMode) modes[m]++;
            float fastest = 0f;
            if (walkFlowX != null) for (int k = 0; k < walkFlowX.Length; k++) fastest = Mathf.Max(fastest, (float)WalkSpeedAt(k));
            long keepToX = walkToX, keepToY = walkToY;
            walkToX = closeX / WalkCell + across - 1;
            walkToY = closeY / WalkCell + across - 1;
            var planMs = new float[9];
            bool found = false;
            for (int s = 0; s < planMs.Length; s++) { found = WalkPlan(out _, out _); planMs[s] = walkPlanMs; }
            System.Array.Sort(planMs);
            int wayCells = walkPath.Count / 2;
            walkToX = keepToX;
            walkToY = keepToY;
            walkPath.Clear();
            walkNote = "";
            string ground = $"\nstep: of {across * across} cells, {modes[StepRule.Walk]} walked, {modes[StepRule.Wade]} waded, {modes[StepRule.Swim]} swum, {modes[StepRule.Blocked]} blocked; the fastest current {fastest:0.00} m/s; " +
                            $"a way to the far corner: {(found ? $"{wayCells} steps" : "none")}, looked for in {planMs[planMs.Length / 2]:0.00} ms (median of {planMs.Length}); e^3.5 by our own sum {StepRule.Exp(3.5):R}, by the machine's {System.Math.Exp(3.5):R}";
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
            return $"\nwalk: a window of {across} cells from {tiles} tiles of {WalkN} made in {tileMs:0} ms; against the zone made as a picture: {differ} types, {thingsDiffer} things and {roofsDiffer} roofs differ of {seen} cells ({roofed} under rock); " +
                   $"{steps} steps to the east: median {ms[steps / 2]:0.0} ms, the slowest {ms[steps - 1]:0.0} ms, {newTiles} new tiles" + ground;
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
