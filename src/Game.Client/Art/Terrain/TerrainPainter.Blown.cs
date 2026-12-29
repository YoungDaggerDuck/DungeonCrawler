// Sand blown over the floor of its own rock (decision 0185; tools/mockups/sandstone_oasis.py): the two lie in each other by whole plates. A plate that lies mostly in the bare tiles is bare, all of it, and any other is under the sand, all of it: so there is no line
// round a patch, the stone only comes out of the sand and goes under it again ("should blend better with the plates", the owner, 28 December 2026). Neither lies over the other, so there is no rim, no blade and no shade between them.
//
// Which plate a pixel is of is the plain ground's own (PlainLook.PieceAt), and how far the middle of that lies inside the bare tiles is weighed with the brush every meeting of two grounds is (TerrainPainter.Plain.cs). A plate is broad, so a pixel here asks after tiles two
// away, and no farther. The hub is TerrainPainter.cs.

using Engine;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // The sand and the plates that lie in each other at a tile of either; none, unless the other lies within two tiles of it.
    static bool Blown(in Around a, int tx, int ty, out ushort sand, out ushort plates)
    {
        sand = plates = Tiles.None;
        ushort own = a.Ground(tx, ty);
        if (own == Tiles.None || a.IsWall(tx, ty)) return false;
        GroundLook look = TerrainLooks.Ground(own);
        if (look.Over != Tiles.None) (sand, plates) = (own, look.Over);
        else if (look.Plain is { Whole: true }) plates = TerrainLooks.Material(own);
        else return false;
        for (int oy = -2; oy <= 2; oy++)
            for (int ox = -2; ox <= 2; ox++)
            {
                if (a.IsWall(tx + ox, ty + oy) || a.Ground(tx + ox, ty + oy) is var other && other == Tiles.None) continue;
                if (sand != Tiles.None ? TerrainLooks.Material(other) == plates : TerrainLooks.Ground(other).Over == plates)
                {
                    if (sand == Tiles.None) sand = other;
                    return true;
                }
            }
        return false;
    }

    // True if the plate whose middle is given lies bare. (Asked at a tile, whose neighbours' neighbours are the farthest it may read; under a wall there is neither, and where there is nothing to go by it is as the tile is.)
    static bool Bare(in Around a, int tx, int ty, ushort plates, int mx, int my)
    {
        (mx, my) = (Math.Clamp(mx, (tx - 1) * TS, (tx + 2) * TS - 1), Math.Clamp(my, (ty - 1) * TS, (ty + 2) * TS - 1));
        int cx = mx >> 4, cy = my >> 4, u = 3 * ((mx & (TS - 1)) + 1), v = 3 * ((my & (TS - 1)) + 1);
        double bare = 0, all = 0;
        for (int oy = 0; oy < 3; oy++)
            for (int ox = 0; ox < 3; ox++)
            {
                int x = cx + ox - 1, y = cy + oy - 1;
                if (a.IsWall(x, y) || a.Ground(x, y) is var ground && ground == Tiles.None) continue;
                bool stone = TerrainLooks.Material(ground) == plates;
                if (!stone && TerrainLooks.Ground(ground).Over != plates) continue;
                double weighs = brush[u + ox] * brush[v + oy];
                all += weighs;
                if (stone) bare += weighs;
            }
        return all <= 0 ? TerrainLooks.Material(a.Ground(tx, ty)) == plates : Inside(bare / all) + Restless(mx, my, 0xA7D0) > -1.0;
    }
}
