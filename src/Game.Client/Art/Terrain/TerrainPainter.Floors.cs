// Floors laid over the ground (decision 0109, the owner's choice of tools/mockups/look_house.py): boards from their place in
// the world, so they run on from tile to tile with no seam, right over whatever ground is under them. Where a floor ends on
// open ground it has an edge: a board along it lit on its north and west sides, and on its south side the boards' ends, a
// step down to the ground. It ends without one against a wall, and against another floor, whose boards it meets.
//
// A wall's shadow falls on it as on the ground (Shadow, TerrainPainter.Ground.cs), a tone of the wood a step. It reads the
// tiles beside it.

using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    static void Floors(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        Span<uint> pixels = into.Edit();
        for (int ty = ty0; ty <= ty1; ty++)
        {
            for (int tx = tx0; tx <= tx1; tx++)
            {
                ushort floor = world.GetTile(TileLayer.Floor, tx, ty);
                if (floor is Tiles.None or Tiles.MossCarpet or Tiles.Rail or Tiles.RollBridge || Tiles.IsGroveLaid(floor) || Tiles.IsTavernLaid(floor) || world.IsWall(tx, ty)) continue; // moss moves, and is drawn over the ground (MossCover)
                FloorLook look = TerrainLooks.Floor(floor);
                bool north = Ends(world, tx, ty - 1), east = Ends(world, tx + 1, ty), south = Ends(world, tx, ty + 1), west = Ends(world, tx - 1, ty);
                int walls = (world.IsWall(tx, ty - 1) ? North : 0) | (world.IsWall(tx - 1, ty) ? West : 0) | (world.IsWall(tx + 1, ty) ? East : 0)
                    | (world.IsWall(tx - 1, ty - 1) ? NorthWest : 0) | (world.IsWall(tx + 1, ty - 1) ? NorthEast : 0);
                for (int y = 0; y < TS; y++)
                {
                    for (int x = 0; x < TS; x++)
                    {
                        int wx = tx * TS + x, wy = ty * TS + y, tone = look.At(wx, wy);
                        if (west && x < 2) tone = x == 0 ? 5 : 3;
                        if (east && x >= TS - 2) tone = x == TS - 2 ? 4 : 2;
                        if (north && y < 2) tone = y == 0 ? 5 : 3;
                        if (south && y >= TS - 4)
                        {
                            tone = (y - (TS - 4)) switch { 0 => 6, 1 => 4, 2 => 2, _ => 1 };
                            if (y > TS - 4 && (wx & 7) == 7) tone = 1; // between two boards' ends
                        }
                        if (walls != 0) tone = Math.Max(0, tone - Shadow(x, y, walls, wx, wy));
                        pixels[((ty - originTy) * TS + y) * into.Width + (tx - originTx) * TS + x] = Pack(look.Wood[tone]);
                    }
                }
            }
        }
    }

    // True if a floor beside this place ends here: open ground, with no floor and no wall on it.
    static bool Ends(World world, int tx, int ty) => world.GetTile(TileLayer.Floor, tx, ty) is Tiles.None or Tiles.Rail && !world.IsWall(tx, ty);
}
