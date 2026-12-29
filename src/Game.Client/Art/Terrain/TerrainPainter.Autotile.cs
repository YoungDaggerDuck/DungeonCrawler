// How a ground drawn as a tile meets the grounds beside it (decision 0088; the hub is TerrainPainter.cs). The way tile
// games blend terrain: each tile reads its eight neighbours, and a ground of higher rank laps over a lower one by a
// few pixels, its edge picked by the neighbours as a blob tileset picks one of its 47 pieces. Here no piece is drawn by
// hand: the tile is cut in quarters, and each quarter reads the three tiles it faces (the side across, the side up or
// down, and the corner between), which gives every case a blob set has:
//   neither side, the corner        an outer corner: a rounded tip of the higher ground in the quarter's corner
//   one side                        a straight edge along that side
//   both sides                      an inner corner: both edges and the corner between them filled round
//   (the corner alone never lies over a side: a corner bit counts only as a blob set counts it)
// How far an edge reaches is a few pixels and a tooth, the tooth hashed from the pixel's place along the line between
// the two tiles and from that line, so it is the same whichever tile asks, and an edge runs on from tile to tile with no
// seam. The higher ground's own tile picture shows where it laps over, so its texture runs on unbroken; and the lower
// ground under its edge, to the south and east, away from the light, is in its shade for a pixel.
//
// Only a ground with a Tile laps over so: a neighbour of the same texture (grass, grass under the sky, fallen petals on
// grass) never does, and grounds drawn from the world keep their bulge (TerrainPainter.Ground.cs).

using Engine;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>How far a tiled ground laps over a lower one at the least, and how much further a tooth may reach.</summary>
    public const int LapLeast = 2, LapTooth = 3;

    // True if the tile holds a ground drawn as a tile that ranks over `rank` and is not of the texture `texture`.
    static bool Laps(in Around a, int tx, int ty, int rank, ushort texture, out ushort ground)
    {
        ground = Tiles.None;
        if (a.Wall(tx, ty) != Tiles.None) return false;
        ushort g = a.Ground(tx, ty);
        if (g == Tiles.None || Tiles.Of(g).Rank <= rank || TerrainLooks.Texture(g) == texture) return false;
        GroundLook look = TerrainLooks.Ground(g);
        if (look.Tile == null || look.Water != null || look.Over != Tiles.None && look.Over == texture) return false; // (sand does not lap over the stone it is blown over: TerrainPainter.Blown.cs)
        ground = g;
        return true;
    }

    // How far an edge reaches into the lower tile at a place along the line between two tiles: the least and a tooth.
    // (Grass ends in blades, each a pixel's own; sand has none, and is blown out over what lies lower in soft tongues.)
    static int Reach(int along, int line, ushort ground) => TerrainLooks.Ground(ground).Tile!.Style == TileStyle.Dunes
        ? (int)(LapLeast - 1.4f + (LapTooth + 2.8f) * Value(along / 7f, line * 1.7f, 0x1A9 + (int)TerrainLooks.Material(ground)))
        : LapLeast + Hash.Below(along, line, 0x1A9 + ground, LapTooth + 1);

    /// <summary>
    /// The ground of higher rank, drawn as a tile, that laps over the pixel (lx, ly) of the open tile (tx, ty), or
    /// Tiles.None. Of two that both do, the higher ranking.
    /// </summary>
    static ushort LappedBy(in Around a, int tx, int ty, int lx, int ly)
    {
        if (a.Wall(tx, ty) != Tiles.None) return Tiles.None;
        ushort own = a.Ground(tx, ty);
        // A pit keeps its lip, and water its own banks: nothing laps over either.
        if (own == Tiles.None || TerrainLooks.Ground(own).Water != null) return Tiles.None;
        int rank = Tiles.Of(own).Rank;
        ushort texture = TerrainLooks.Texture(own);
        // The quarter: which way across and which way up or down it faces, and how far the pixel is from those sides.
        int qx = lx < TS / 2 ? -1 : 1, qy = ly < TS / 2 ? -1 : 1;
        int dx = qx < 0 ? lx : TS - 1 - lx, dy = qy < 0 ? ly : TS - 1 - ly;
        int wx = tx * TS + lx, wy = ty * TS + ly;
        int lineX = tx + (qx > 0 ? 1 : 0), lineY = ty + (qy > 0 ? 1 : 0);
        bool across = Laps(a, tx + qx, ty, rank, texture, out ushort acrossGround);
        bool upDown = Laps(a, tx, ty + qy, rank, texture, out ushort upDownGround);
        bool corner = Laps(a, tx + qx, ty + qy, rank, texture, out ushort cornerGround);
        ushort best = Tiles.None;
        int bestRank = int.MinValue;
        void Take(ushort g)
        {
            int r = Tiles.Of(g).Rank;
            if (r > bestRank) (best, bestRank) = (g, r);
        }
        if (across && dx < Reach(wy, lineX * 2 + 1, acrossGround)) Take(acrossGround);
        if (upDown && dy < Reach(wx, lineY * 2, upDownGround)) Take(upDownGround);
        if (across && upDown && acrossGround == upDownGround && dx + dy < 2 * LapLeast + 2) Take(acrossGround);
        if (corner && !across && !upDown)
        {
            int r = Reach(wx + wy, lineX * 4 + lineY, cornerGround);
            if (dx * dx + dy * dy < r * r) Take(cornerGround);
        }
        return best;
    }

    /// <summary>
    /// The ground showing at the world pixel (wx, wy) by the tiles alone: its tile's ground, or the tiled ground that laps
    /// over it. Read for the shade under an edge.
    /// </summary>
    static ushort ShowingAt(in Around a, int wx, int wy)
    {
        int tx = wx >> 4, ty = wy >> 4;
        if (a.Wall(tx, ty) != Tiles.None) return Tiles.None;
        ushort lapped = LappedBy(a, tx, ty, wx & (TS - 1), wy & (TS - 1));
        return lapped != Tiles.None ? lapped : a.Ground(tx, ty);
    }

    /// <summary>
    /// True if the pixel (lx, ly) of the open tile (tx, ty), which nothing laps over, lies just south or east of a tiled
    /// ground that laps over or stands beside it: in that ground's shade.
    /// </summary>
    static bool UnderLap(in Around a, int tx, int ty, int lx, int ly, ushort own)
    {
        int wx = tx * TS + lx, wy = ty * TS + ly;
        int rank = Tiles.Of(own).Rank;
        ushort texture = TerrainLooks.Texture(own);
        foreach ((int ox, int oy) in ShadeFrom)
        {
            ushort g = ShowingAt(a, wx + ox, wy + oy);
            if (g == Tiles.None || g == own) continue;
            if (Tiles.Of(g).Rank > rank && TerrainLooks.Texture(g) != texture && TerrainLooks.Ground(g).Tile != null && TerrainLooks.Ground(g).Water == null) return true;
        }
        return false;
    }

    // Where a pixel's shade comes from: the pixel above it and the pixel to its left (the light is from the upper left).
    static readonly (int X, int Y)[] ShadeFrom = [(0, -1), (-1, 0)];

    // True if any of the eight tiles round (tx, ty) holds a tiled ground that would lap over this one.
    static bool AnyLaps(in Around a, int tx, int ty)
    {
        ushort own = a.Ground(tx, ty);
        if (own == Tiles.None || TerrainLooks.Ground(own).Water != null) return false;
        int rank = Tiles.Of(own).Rank;
        ushort texture = TerrainLooks.Texture(own);
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
                if ((ox != 0 || oy != 0) && Laps(a, tx + ox, ty + oy, rank, texture, out _)) return true;
        return false;
    }
}
