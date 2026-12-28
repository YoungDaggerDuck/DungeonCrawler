// The front of a wall, seen again in a floor of marble before it (decision 0183; tools/mockups/marblecaves.py, `walls_over`): turned over at its foot, clear there and gone within a tile, in four steps. It is still, so it is painted with the ground; what stands and
// moves is seen in the floor by the renderer (Rendering/WorldRenderer.Polish.cs). The hub is TerrainPainter.cs.
//
// The wall is painted once more for it, by the painter of walls itself, so the two are always the same rock. A wall's front reads the tiles beside the wall and no farther, so this reads no farther than two from the floor's.

using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How far down a front is seen, and how strongly, by how far from its foot.
    const int FrontSeen = 15;

    static double FrontShare(int from) => from < 4 ? 0.42 : from < 8 ? 0.28 : from < 12 ? 0.16 : 0.07;

    static void MirrorFront(in Around a, int tx, int ty, Span<uint> pixels, int stride)
    {
        if (!Tiles.IsMarble(a.Ground(tx, ty)) || a.Wall(tx, ty - 1) is Tiles.None or Unknown || !a.IsFaced(tx, ty - 1) || TerrainLooks.Wall(a.Wall(tx, ty - 1)) is not { Rock: not null } wall) return;
        Span<uint> cell = stackalloc uint[BlockWidth * Look.BlockHigh];
        cell.Clear();
        RockWall(a, tx, ty - 1, wall, true, cell, [], BlockWidth, frontAlone: true);
        for (int lx = 0; lx < TS; lx++)
        {
            int foot = Look.BlockHigh - 1;
            while (foot > Look.TopRise && cell[foot * BlockWidth + lx] == 0) foot--;
            // (Its foot stands back from the floor's tile by a pixel or three: there it is the wall's own tile, and in its shade.)
            int back = Look.BlockHigh - 1 - foot;
            for (int ly = 0; ly + back < FrontSeen; ly++)
            {
                int row = foot - ly - back;
                if (row < Look.TopRise || cell[row * BlockWidth + lx] is not (not 0 and var front)) continue;
                ref uint pixel = ref pixels[ly * stride + lx];
                pixel = Pack(Palette.Between(Rgba.Unpack(pixel), Rgba.Unpack(front), FrontShare(ly + back + 1)));
            }
        }
    }
}
