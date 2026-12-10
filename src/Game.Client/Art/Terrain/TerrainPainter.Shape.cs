// The shape of rock, seen from above. The hub is TerrainPainter.cs.
//
// A mass of walls is not drawn out to the edges of its tiles. Its outer corners are rounded, its outline sways
// a little in long curves, and the stones it is made of give the outline its bumps: where two stones meet,
// the outline draws in between them. A wall's top, its face and the ground at its foot all ask here, so their
// edges agree wherever they meet (docs/art/walls.md, "How edges run").
//
//   Opens           which of the eight tiles round a wall are not walls, as bits
//   Depth           how far inside the mass a pixel is, from an outline whose outer corners are rounded by a radius
//   FootDepth       the same for a face, whose sides are straight: from its foot and its two lower corners
//   ShoulderDepth   and for a small top: from its far edge and its two far corners
//   Sideways        whether the edge nearest a pixel runs north to south
//   StoneOfRow      the stone a place belongs to, of the row of stones along an edge
//   NotchOutside, NotchInside   how far a stone's edge draws in at its ends
//
// Everything is in whole numbers: distances in eighths of a pixel, places in half pixels (TerrainPainter.cs).

using Engine;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int West = 1, East = 2, North = 4, South = 8, NorthWest = 16, NorthEast = 32, SouthWest = 64, SouthEast = 128;

    // For a top: the wall west or east of it has a face. A face covers the near half of its own wall's top,
    // so to the top beside it that wall is rock in its far half and open in its near half: the lit rim of
    // the one runs up beside the face of the other and turns into the lip above it (docs/art/walls.md).
    const int HalfWest = 256, HalfEast = 512;

    /// <summary>What Depth gives where no open tile is near enough to matter.</summary>
    const int Deep = 255;

    /// <summary>The radius the outer corners of a mass of rock are rounded with, in pixels.</summary>
    const int CornerRadius = 4;

    /// <summary>How many rows down from a block's top, and up from its foot, its rounded corners reach: between them its sides are straight.</summary>
    public const int CornerReach = CornerRadius + 1;

    /// <summary>
    /// The radius the dark inside a top is rounded with at the mass's outer corners. It is larger than the
    /// outline's own, so the dark is a soft rounded shape and the rim is widest at a corner.
    /// </summary>
    const int BlobRadius = 8;

    /// <summary>A stone of a wall's top is about this many pixels long: the references' bumps come one to 6 or 7.</summary>
    const int StoneSize = 7;

    // Which of the tiles round (tx, ty) are open: not walls. (What is beyond the edge of the world counts as rock.)
    static int Opens(in Around a, int tx, int ty)
    {
        int opens = 0;
        if (!a.IsWall(tx - 1, ty)) opens |= West;
        if (!a.IsWall(tx + 1, ty)) opens |= East;
        if (!a.IsWall(tx, ty - 1)) opens |= North;
        if (!a.IsWall(tx, ty + 1)) opens |= South;
        if (!a.IsWall(tx - 1, ty - 1)) opens |= NorthWest;
        if (!a.IsWall(tx + 1, ty - 1)) opens |= NorthEast;
        if (!a.IsWall(tx - 1, ty + 1)) opens |= SouthWest;
        if (!a.IsWall(tx + 1, ty + 1)) opens |= SouthEast;
        return opens;
    }

    /// <summary>
    /// How far inside the rock the middle of the pixel (lx, ly) of a wall's tile is, in eighths of a pixel,
    /// measured from an outline that follows the tile's open sides with its outer corners rounded by
    /// `radius` pixels. Less than nothing outside a rounded corner; Deep where nothing open is near.
    /// </summary>
    static int Depth(int lx, int ly, int opens, int radius)
    {
        if (opens == 0) return Deep;
        int w = 2 * lx + 1, e = 31 - 2 * lx, n = 2 * ly + 1, s = 31 - 2 * ly; // to each side of the tile, in half pixels
        int r = radius * 2, depth = Deep;
        if ((opens & West) != 0) depth = Math.Min(depth, w * 4);
        if ((opens & East) != 0) depth = Math.Min(depth, e * 4);
        if ((opens & North) != 0) depth = Math.Min(depth, n * 4);
        if ((opens & South) != 0) depth = Math.Min(depth, s * 4);
        // An outer corner, where two sides that meet are both open, is an arc.
        if ((opens & (West | North)) == (West | North)) depth = Math.Min(depth, Arc(w, n, r));
        if ((opens & (East | North)) == (East | North)) depth = Math.Min(depth, Arc(e, n, r));
        if ((opens & (West | South)) == (West | South)) depth = Math.Min(depth, Arc(w, s, r));
        if ((opens & (East | South)) == (East | South)) depth = Math.Min(depth, Arc(e, s, r));
        // Beside a wall with a face: open from half way down the tile, and round the corner where its lip begins.
        if ((opens & HalfWest) != 0) depth = Math.Min(depth, ly >= TS / 2 ? w * 4 : Root[w * w + (TS - 1 - 2 * ly) * (TS - 1 - 2 * ly)]);
        if ((opens & HalfEast) != 0) depth = Math.Min(depth, ly >= TS / 2 ? e * 4 : Root[e * e + (TS - 1 - 2 * ly) * (TS - 1 - 2 * ly)]);
        // An inner corner, where only the tile across the corner is open: the rock turns round that corner.
        if ((opens & (NorthWest | West | North)) == NorthWest) depth = Math.Min(depth, Root[w * w + n * n]);
        if ((opens & (NorthEast | East | North)) == NorthEast) depth = Math.Min(depth, Root[e * e + n * n]);
        if ((opens & (SouthWest | West | South)) == SouthWest) depth = Math.Min(depth, Root[w * w + s * s]);
        if ((opens & (SouthEast | East | South)) == SouthEast) depth = Math.Min(depth, Root[e * e + s * s]);
        return depth;
    }

    /// <summary>
    /// True if the edge of the rock that the pixel (lx, ly) lies along runs north to south: the open side
    /// nearest it is west or east of it. False if that edge runs east to west.
    /// </summary>
    static bool Sideways(int lx, int ly, int opens)
    {
        bool beside = (opens & (West | East | HalfWest | HalfEast)) != 0, ahead = (opens & (North | South)) != 0;
        if (beside != ahead) return beside;
        // Open both ways, or only across a corner: the nearer way says.
        int w = 2 * lx + 1, e = 31 - 2 * lx, n = 2 * ly + 1, s = 31 - 2 * ly;
        int x = Math.Min((opens & (West | NorthWest | SouthWest | HalfWest)) != 0 ? w : int.MaxValue, (opens & (East | NorthEast | SouthEast | HalfEast)) != 0 ? e : int.MaxValue);
        int y = Math.Min((opens & (North | NorthWest | NorthEast)) != 0 ? n : int.MaxValue, (opens & (South | SouthWest | SouthEast)) != 0 ? s : int.MaxValue);
        return x < y;
    }

    /// <summary>
    /// How far in from the foot of a wall's face the pixel (lx, ly) of its tile is, in eighths: from the south
    /// side of the tile, with the two lower corners rounded where the face has a free end. The sides of a face
    /// are straight: a block is rounded at its shoulders and at its foot, and nowhere between.
    /// </summary>
    static int FootDepth(int lx, int ly, int opens)
    {
        int w = 2 * lx + 1, e = 31 - 2 * lx, s = 31 - 2 * ly, depth = s * 4;
        if ((opens & West) != 0) depth = Math.Min(depth, Arc(w, s, CornerRadius * 2));
        if ((opens & East) != 0) depth = Math.Min(depth, Arc(e, s, CornerRadius * 2));
        return depth;
    }

    /// <summary>
    /// How far in from the far edge of a small top the pixel (lx, ly) is, in eighths: from the north side of
    /// the tile, with the two far corners rounded where the top has a free end. These are a block's shoulders.
    /// </summary>
    static int ShoulderDepth(int lx, int ly, int opens)
    {
        int w = 2 * lx + 1, e = 31 - 2 * lx, n = 2 * ly + 1, depth = n * 4;
        if ((opens & West) != 0) depth = Math.Min(depth, Arc(w, n, CornerRadius * 2));
        if ((opens & East) != 0) depth = Math.Min(depth, Arc(e, n, CornerRadius * 2));
        return depth;
    }

    // A place a and b half pixels in from two open sides that meet, in a corner rounded with a radius of r
    // half pixels: how far in from the arc it is, in eighths. Away from the corner the sides themselves say.
    static int Arc(int a, int b, int r) => a < r && b < r ? r * 4 - Root[(r - a) * (r - a) + (r - b) * (r - b)] : Deep;

    /// <summary>
    /// The stone a place belongs to, of the stones that lie in a row along an edge of the rock. `t` is how far
    /// along the edge the place is, in pixels. A stone is from StoneSize − 2 to StoneSize + 2 pixels long.
    /// </summary>
    /// <param name="fromEnd">How many pixels the place is from the nearer end of its stone: 0 at an end.</param>
    /// <param name="last">True for the last pixel of a stone: the line between it and the next.</param>
    /// <param name="middle">The stone's middle, along the edge.</param>
    /// <param name="bits">Chance of the stone's own, the same all over it.</param>
    static void StoneOfRow(int t, int salt, out int fromEnd, out bool last, out int middle, out uint bits)
    {
        int stone = Num.FloorDiv(t, StoneSize);
        int from = stone * StoneSize + Hash.Below(stone, salt, 0x570E, 3);
        if (t < from) from = --stone * StoneSize + Hash.Below(stone, salt, 0x570E, 3);
        int to = (stone + 1) * StoneSize + Hash.Below(stone + 1, salt, 0x570E, 3); // the next stone's first pixel
        fromEnd = Math.Min(t - from, to - 1 - t);
        last = t == to - 1;
        middle = (from + to) / 2;
        bits = (Hash.Bits(stone, salt, 0x570F) >> 16) & 0xFFFF;
    }

    // A stone is a level stretch, and at each of its ends its edge draws in. On the side of the open ground
    // that is by NotchReach: a pixel there, and two where the outline's sway is already standing back. So an
    // outline is level for a few pixels, steps in for two where one stone ends and the next begins, and is
    // level again: the references' edges step every three pixels or so, and have a bump every six or seven.
    // On the side of the dark it is a pixel, and each stone reaches a little further into the dark or a
    // little less, by its own chance, so that a row is cobbles of different sizes (docs/art/walls.md).
    static int NotchOutside(int fromEnd) => fromEnd == 0 ? NotchReach : 0;

    static int NotchInside(int fromEnd, uint bits) => (fromEnd == 0 ? 9 : 0) + (int)((bits >> 2) & 3) * 3;

    /// <summary>How far an outline draws in at the end of a stone, in eighths of a pixel.</summary>
    const int NotchReach = 6;
}
