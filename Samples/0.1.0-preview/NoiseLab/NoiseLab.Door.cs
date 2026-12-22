using System.Collections.Generic;
using UnityEngine;

// PL-14, H0b of mundo-islas: the door. Design: Documentation~/planning/active/Hydrology_Module_Design.md §5c, step 5 («la puerta»).
//
// What another assembly needs to walk over NoiseLab's planet, and nothing else: «the tile (tx, ty)», «what is this cell» and,
// with StepRule (NoiseLab.StepRule), «can one step there and what does it cost». No code has moved: NoiseLab makes the tile as
// Walk does (the view is taken to the tile's corner and brought back) and the door hides it. When the planet moves to the
// engine (H6), the game keeps asking the same interface.
//
// - The cells of a tile are fixed to the world: 256 × 256 of 1.19 m, row-major, the first row the southernmost.
// - A tile is the same object while the world is the same; its arrays are the ones Walk reads: whoever asks must not write them.
// - Key changes when anything of the map but the place changes: tiles kept from another Key are of another world.
// - A new tile is made in the main thread, at once (77 to 130 ms measured on the PC): ask ahead of who walks.

// One tile of cells, as the door gives it.
public sealed class GroundCellTile
{
    public long tx, ty;            // tx from 0 to TilesAround − 1 (east), ty from 0 to TilesHigh − 1 (north)
    public byte[] types;           // the ground of each cell: an index of TypeNames
    public byte[] things;          // what stands on it (GroundCell.Kind, GroundCell.Level); null = nothing anywhere
    public float[] depths;         // metres of water; 0 or less = none
    public float[] heights;        // of the ground; times HeightMetres, metres
    public float[] flowX, flowY;   // the current, m/s to the east and to the north; null = no river near
    public byte[] roofs;           // what is overhead that is not a thing: GroundCell.Sky or GroundCell.Shelter; null = none anywhere (Shelters at 0)
}

public interface IGroundSource
{
    int TileCells { get; }         // cells across a tile
    double CellMetres { get; }     // metres across a cell
    long TilesAround { get; }      // tiles round the planet: tx wraps
    long TilesHigh { get; }        // tiles from pole to pole
    double HeightMetres { get; }   // metres of one unit of GroundCellTile.heights
    IReadOnlyList<string> TypeNames { get; }
    IReadOnlyList<string> KindNames { get; }
    string Key { get; }            // of the world the tiles are of; null = there is no ground to give (no planet, no biomes)
    GroundCellTile Tile(long tx, long ty); // null = no such tile (past a pole), or no ground to give
}

// What the byte of GroundCellTile.things says.
public static class GroundCell
{
    public static int Kind(byte thing) => thing & CoverRule.KindBits;          // an index of KindNames; 0 = nothing
    public static int Level(byte thing) => thing >> CoverRule.LevelShift & 3;  // 0 = large, 1 = medium, 2 = small
    public static bool Middle(byte thing) => (thing & CoverRule.Middle) != 0;  // the cell that holds its trunk
    public const byte Sky = RoofJob.Sky, Shelter = RoofJob.Shelter;           // of GroundCellTile.roofs: open sky; a rock shelter (alero)

    // The thing is over the head of who stands on the cell: one is under it, not among it: the crown of a tree. The rest (shrubs,
    // reeds, bamboo, nalca) is walked through. Rock overhead is not a thing: it is in GroundCellTile.roofs (the second form).
    public static bool Overhead(byte thing)
    {
        int kind = thing & CoverRule.KindBits;
        return kind == CoverRule.Broadleaf || kind == CoverRule.Conifer || kind == CoverRule.Palm || kind == CoverRule.Riverside;
    }

    // Anything over the head: a crown, or a roof of rock.
    public static bool Overhead(byte thing, byte roof) => roof != Sky || Overhead(thing);
}

public partial class NoiseLab : IGroundSource
{
    const long WalkTilesHigh = (long)(2f * LatitudeSpan) * UnitsPerView / (WalkN * WalkCell);

    int IGroundSource.TileCells => WalkN;
    double IGroundSource.CellMetres => WalkMetres;
    long IGroundSource.TilesAround => WalkTilesAround;
    long IGroundSource.TilesHigh => WalkTilesHigh;
    double IGroundSource.HeightMetres => MetresPerHeight;
    IReadOnlyList<string> IGroundSource.TypeNames => CellNames;
    IReadOnlyList<string> IGroundSource.KindNames => KindNames;
    string IGroundSource.Key => RiversAvailable ? CellTileKey() : null;

    GroundCellTile IGroundSource.Tile(long tx, long ty)
    {
        if (!RiversAvailable || makingTile) return null;
        tx = (tx % WalkTilesAround + WalkTilesAround) % WalkTilesAround;
        // A tile is made with the view centred on it, and a view does not pass a pole: the half view next to each pole has no tiles.
        long y = ty * WalkN * WalkCell + WalkN * WalkCell / 2 - UnitsPerView / 2;
        if (ty < 0 || ty >= WalkTilesHigh || y < 0 || y > (long)(2f * LatitudeSpan - 1f) * UnitsPerView) return null;

        string key = CellTileKey();
        if (cellTileKey != key) { cellTiles.Clear(); cellTileKey = key; }
        long id = CellTileId(tx, ty);
        if (!cellTiles.TryGetValue(id, out var tile))
        {
            // Making a tile takes the view and the arrays of the picture: all of it is put back, and a picture that is open is made again.
            bool hadPicture = bigPicture != null;
            BigColour keepColour = bigColour;
            float keepWanted = bigWanted, keepScale = bigScale;
            long keepX = ViewX, keepY = ViewY;
            try
            {
                bigColour = BigColour.Ground;
                cellTiles[id] = tile = MakeCellTile(tx, ty);
            }
            finally
            {
                bigColour = keepColour;
                SetView(keepX, keepY);
                bigWanted = keepWanted;
                bigScale = keepScale;
                bigHeightsKey = bigClimateKey = null;
                if (!hadPicture && bigPicture != null) { Destroy(bigPicture); bigPicture = null; }
                else if (hadPicture) bigDirty = true;
            }
        }
        tile.used = ++cellTileClock;
        TrimCellTiles();
        return tile.ground ??= new GroundCellTile
        {
            tx = tx, ty = ty, types = tile.types, things = tile.things, depths = tile.depths, heights = tile.heights, flowX = tile.flowX, flowY = tile.flowY, roofs = tile.roofs
        };
    }

    // No more than WalkTilesKept: the one not looked at for longest goes, never one of this turn of the clock.
    void TrimCellTiles()
    {
        while (cellTiles.Count > WalkTilesKept)
        {
            long oldest = -1;
            foreach (var pair in cellTiles)
                if (pair.Value.used < cellTileClock && (oldest < 0 || pair.Value.used < cellTiles[oldest].used)) oldest = pair.Key;
            if (oldest < 0) break;
            cellTiles.Remove(oldest);
        }
    }

    // Burst check, the door: Walk makes its window; its tiles are thrown away; DoorCheck, which knows nothing of NoiseLab, asks
    // the same cells through IGroundSource (so they are made again) and compares.
    string DoorCheckLine()
    {
        if (!RiversAvailable) return "";
        bool hadPicture = bigPicture != null, keepWalking = walking;
        BigColour keepColour = bigColour;
        float keepWanted = bigWanted, keepScale = bigScale;
        long keepX = ViewX, keepY = ViewY;
        try
        {
            bigColour = BigColour.Ground;
            cellTiles.Clear();
            walking = true;
            MakeBigPicture(WalkScale);
            int across = walkAcross;
            long x0 = closeX / WalkCell, y0 = closeY / WalkCell;
            byte[] types = cellTypes, things = cellThings, roofs = cellRoofs;
            float[] depths = cellDepths, heights = bigHeights, flowX = walkFlowX, flowY = walkFlowY;
            walking = false;
            cellTiles.Clear();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            string line = DoorCheck.Run(this, x0, y0, across, types, things, depths, heights, flowX, flowY, roofs);
            return $"\ndoor: {line}; asked in {watch.Elapsed.TotalMilliseconds:0} ms; the view {(ViewX == keepX && ViewY == keepY ? "where it was" : "MOVED")}";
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

// The proof of H0b: a class that is not NoiseLab reads a window of cells through the door and compares it with the window of Walk.
// It is also the smallest example of how a game reads the ground.
public static class DoorCheck
{
    static long FloorDiv(long a, long b) => a >= 0 ? a / b : -((b - 1 - a) / b);

    // The window of `across` cells whose south-west cell is x0, y0 (cells of the world), against the layers Walk had of it.
    public static string Run(IGroundSource source, long x0, long y0, int across, byte[] types, byte[] things, float[] depths, float[] heights, float[] flowX, float[] flowY, byte[] roofs = null)
    {
        if (source.Key == null) return "no ground to give";
        int n = source.TileCells, missing = 0, typesDiffer = 0, thingsDiffer = 0, depthsDiffer = 0, heightsDiffer = 0, flowDiffer = 0, roofsDiffer = 0, under = 0;
        var modes = new int[4];
        var asked = new HashSet<long>();
        GroundCellTile tile = null;
        long lastX = long.MinValue, lastY = long.MinValue;
        for (int j = 0; j < across; j++)
            for (int i = 0; i < across; i++)
            {
                long cx = x0 + i, cy = y0 + j, tx = FloorDiv(cx, n), ty = FloorDiv(cy, n);
                if (tx != lastX || ty != lastY)
                {
                    tile = source.Tile(tx, ty);
                    lastX = tx;
                    lastY = ty;
                    asked.Add(ty * source.TilesAround + (tx % source.TilesAround + source.TilesAround) % source.TilesAround);
                }
                if (tile == null) { missing++; continue; }
                int at = (int)(cy - ty * n) * n + (int)(cx - tx * n), k = j * across + i;
                byte thing = tile.things != null ? tile.things[at] : (byte)0;
                double fx = tile.flowX != null ? tile.flowX[at] : 0.0, fy = tile.flowY != null ? tile.flowY[at] : 0.0;
                if (tile.types[at] != types[k]) typesDiffer++;
                if (thing != (things != null ? things[k] : (byte)0)) thingsDiffer++;
                if (tile.depths[at] != depths[k]) depthsDiffer++;
                if (tile.heights[at] != heights[k]) heightsDiffer++;
                if (fx != (flowX != null ? flowX[k] : 0.0) || fy != (flowY != null ? flowY[k] : 0.0)) flowDiffer++;
                byte roof = tile.roofs != null ? tile.roofs[at] : GroundCell.Sky;
                if (roof != (roofs != null ? roofs[k] : GroundCell.Sky)) roofsDiffer++;
                if (GroundCell.Overhead(thing, roof)) under++;
                modes[StepRule.Mode(tile.types[at], thing, tile.depths[at], System.Math.Sqrt(fx * fx + fy * fy))]++;
            }
        string last = tile != null ? $"; the last cell is {source.TypeNames[tile.types[n * n - 1]]}" : "";
        return $"{asked.Count} tiles of {n} cells of {source.CellMetres:0.00} m asked through IGroundSource by a class that is not NoiseLab; against the window of Walk, of {across * across} cells: " +
               $"{typesDiffer} types, {thingsDiffer} things, {depthsDiffer} depths, {heightsDiffer} heights, {flowDiffer} currents and {roofsDiffer} roofs differ, {missing} cells without a tile; " +
               $"by StepRule {modes[StepRule.Walk]} walked, {modes[StepRule.Wade]} waded, {modes[StepRule.Swim]} swum, {modes[StepRule.Blocked]} blocked, {under} with something overhead{last}";
    }
}
