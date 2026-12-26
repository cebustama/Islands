using UnityEngine;

// PL-14: every tree has its trunk. Claudio, 2026-12-26: why were there so many crowns without one? Only the large trees, whose trunk shuts the way, had it drawn;
// the medium ones, that one walks past, are the most in open land. Now both: thin in those, and in the large the thicker the wider the crown.
// Only the picture: what shuts the way is the same (StepRule).
public partial class NoiseLab
{
    const ulong ThinTrunk = 0x0000001818000000UL, SlimTrunk = 0x0000183C3C180000UL, WideTrunk = 0x3C7EFFFFFFFF7E3CUL; // BlockGlyph is between the last two
    static readonly Color32 TrunkLight = new Color32(0x8A, 0x58, 0x2E, 255);

    static bool IsTree(int kind) => kind == CoverRule.Broadleaf || kind == CoverRule.Conifer || kind == CoverRule.Palm || kind == CoverRule.Riverside;
    static bool TrunkHere(byte thing) => (thing & CoverRule.Middle) != 0 && IsTree(thing & CoverRule.KindBits);

    // Of a large tree, by its crown as its tile has it: 5 to 12 cells across.
    ulong TrunkGlyph(long x, long y)
    {
        long tx = FloorDiv(x, WalkN), ty = FloorDiv(y, WalkN);
        if (!cellTiles.TryGetValue(CellTileId(tx, ty), out CellTile t) || t.things == null) return BlockGlyph;
        int i = (int)(x - tx * WalkN), j = (int)(y - ty * WalkN), crown = Mathf.Min(Run(1, 0), Run(0, 1));
        return crown <= 8 ? SlimTrunk : crown <= 10 ? BlockGlyph : WideTrunk;

        int Run(int dx, int dy)
        {
            int kind = t.things[j * WalkN + i] & CoverRule.KindBits, many = 1;
            for (int way = -1; way <= 1; way += 2)
                for (int s = 1; s < 8; s++)
                {
                    int a = i + way * s * dx, b = j + way * s * dy;
                    if (a < 0 || b < 0 || a >= WalkN || b >= WalkN || (t.things[b * WalkN + a] & CoverRule.KindBits) != kind) break;
                    many++;
                }
            return many;
        }
    }
}
