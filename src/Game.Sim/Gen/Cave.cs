// Generation's second pass (ChunkGen.cs, decision 0045): the cave's own rock, from noise by position alone. A
// tile's rock is a wall and the ground under it; where the cave is open by its own noise, the tile is its floor
// instead (a ground, or a patch of another). In a zone's closing edge nothing opens. Beyond the first area the
// rock is rimstone, which never opens (decision 0037).
//
// The formulas are version 3's, written as they were: a scale is divided by, never multiplied by its inverse,
// so that every machine gets the same bits.

using Engine;
using Game.Content;

namespace Game.Gen;

public static class Cave
{
    /// <summary>The cave's rock and floor at a tile, and whether its own noise leaves it open.</summary>
    public static void Apply(Plan plan, int x, int y, ref Cell cell)
    {
        int seed = plan.Seed;
        long far2 = (long)x * x + (long)y * y;
        if (far2 >= (long)Plan.Radius * Plan.Radius)
        {
            (cell.Ground, cell.Wall, cell.Floor, cell.Closing) = (Tiles.RimstoneGround, Tiles.RimstoneWall, Tiles.RimstoneGround, true);
            return;
        }

        // Stone runs through the earth in seams; the floor has patches of slate.
        bool stone = Noise.Fbm(x / 17.0, y / 17.0, seed ^ 0x570E, 2) > 0.61;
        (cell.Ground, cell.Wall) = stone ? (Tiles.StoneGround, Tiles.StoneWall) : (Tiles.EarthGround, Tiles.EarthWall);
        cell.Floor = Noise.Fbm(x / 13.0, y / 13.0, seed ^ 0x51A7, 2) > 0.64 ? Tiles.StoneGround : Tiles.EarthGround;

        // Near the edge of the area the rock closes in, so that nothing open touches what is beyond.
        cell.Closing = far2 >= (long)(Plan.Radius - 3) * (Plan.Radius - 3);
        if (!cell.Closing && Noise.Fbm(x / 11.0, y / 11.0, seed ^ 0xCA7E, 3) < 0.36) cell.OpenOnto(cell.Floor);
    }
}
