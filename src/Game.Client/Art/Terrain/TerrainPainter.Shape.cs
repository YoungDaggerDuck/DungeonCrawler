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
//   ShoulderDepth   and for the band of top above a face: from its far edge and its two far corners
//   Sideways        whether the edge nearest a pixel runs north to south
//   NearOpen, Edges, Far   how far a place on a top is from the edge it shows, up to two tiles away: what of a top is seen
//
// Everything is in whole numbers: distances in eighths of a pixel, places in half pixels (TerrainPainter.cs).

using Engine;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int West = 1, East = 2, North = 4, South = 8, NorthWest = 16, NorthEast = 32, SouthWest = 64, SouthEast = 128;

    // For a top: the wall west or east of it has a face. A face covers the near half of its own wall's top,
    // so to the top beside it that wall is rock in its far half and open in its near half: the stones of the
    // one run up beside the face of the other, as far as the band above it (docs/art/walls.md).
    const int HalfWest = 256, HalfEast = 512;

    /// <summary>What Depth gives where no open tile is near enough to matter.</summary>
    const int Deep = 255;

    /// <summary>The radius the outer corners of a mass of rock are rounded with, in pixels.</summary>
    const int CornerRadius = 4;

    /// <summary>How many rows down from a block's top, and up from its foot, its rounded corners reach: between them its sides are straight.</summary>
    public const int CornerReach = CornerRadius + 1;

    /// <summary>
    /// How far in from the edge it shows a wall's top is seen, in eighths of a pixel: six pixels, from open ground or from the top line of a front alike, and of every rock of the game
    /// (decision 0190; the owner, 28 December 2026: "Should match across different blocks! Middle between these and the new dirt/rock"). Beyond it the top fades into black.
    /// </summary>
    const int Seen = 6 * 8;

    /// <summary>The radius the rows of stones of a top are rounded with at an outer corner, in pixels.</summary>
    const int RowCorner = TS / 2;

    /// <summary>What Far gives where no edge of a top is within two tiles.</summary>
    const int FarAway = 1 << 12;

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
        // Beside a wall with a face: open from half way down the tile, and round the corner where its band begins.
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
    /// How far in from the far edge of the band of top above a face the pixel (lx, ly) is, in eighths: from
    /// the north side of the tile, with the two far corners rounded where the top has a free end. These are a
    /// block's shoulders.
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

    // What is round a wall, up to two tiles away, as bits: bit (j + 2) · 5 + (i + 2) of `open` for the tile i
    // east and j south of it if it is open, and of `faced` if it is a wall with a face. (What is not known
    // counts as rock without a face. The faces of the walls two tiles south are too far below to matter, and
    // are not asked for: what is south of them is further away than a painter reads.)
    static void NearOpen(in Around a, int tx, int ty, out int open, out int faced)
    {
        (open, faced) = (0, 0);
        for (int j = -2; j <= 2; j++)
        {
            for (int i = -2; i <= 2; i++)
            {
                int bit = 1 << ((j + 2) * 5 + i + 2);
                if (!a.IsWall(tx + i, ty + j)) open |= bit;
                else if (j < 2 && a.IsFaced(tx + i, ty + j)) faced |= bit;
            }
        }
    }

    static bool Has(int bits, int i, int j) => ((bits >> ((j + 2) * 5 + i + 2)) & 1) != 0;

    // The edges Far measures to, from the bits NearOpen gives: each a rectangle, west, north, east and south,
    // in half pixels from the wall's corner, four numbers to an edge. How many numbers it wrote is given back.
    // An open tile is open all over; a wall with a face is open, to the tops round it, from where its front begins (BandHigh).
    static int Edges(int open, int faced, Span<int> edges)
    {
        int n = 0;
        for (int j = -2; j <= 2; j++)
        {
            for (int i = -2; i <= 2; i++)
            {
                int top;
                if (Has(open, i, j)) top = 32 * j;
                else if (Has(faced, i, j)) top = 32 * j + 2 * BandHigh;
                else continue;
                edges[n++] = 32 * i;
                edges[n++] = top;
                edges[n++] = 32 * i + 32;
                edges[n++] = 32 * j + 32;
            }
        }
        return n;
    }

    /// <summary>
    /// How far a place on a wall's top is from the edge of the tops as they show, in eighths of a pixel: from
    /// open ground, or from the top line of a face, below which the near half of that wall's top is hidden.
    /// It is measured in a straight line to the nearest such edge within two tiles of the wall, so round the
    /// corner of a room it is measured round the corner. The place is (px, py) half pixels from the wall's own
    /// corner and may lie in a tile beside it: a place no more than half a tile from an edge is measured alike
    /// from either tile. The edges are laid out once a wall by Edges. FarAway if no edge is within two tiles.
    /// (towardX, towardY) is the way to the nearest point of that edge, in half pixels.
    /// </summary>
    static int Far(int px, int py, ReadOnlySpan<int> edges, out int towardX, out int towardY)
    {
        int best = int.MaxValue;
        (towardX, towardY) = (0, 0);
        for (int k = 0; k < edges.Length; k += 4)
        {
            int dx = px < edges[k] ? edges[k] - px : px > edges[k + 2] ? edges[k + 2] - px : 0;
            int dy = py < edges[k + 1] ? edges[k + 1] - py : py > edges[k + 3] ? edges[k + 3] - py : 0;
            if (dx * dx + dy * dy < best)
            {
                best = dx * dx + dy * dy;
                (towardX, towardY) = (dx, dy);
            }
        }
        return best < FarRoot.Length ? FarRoot[best] : FarAway;
    }

    // Which corners of the nine tiles about a wall's own lie in rock on all four sides, bit 4 · (j + 1) + i + 1 for the corner at the north-west of the tile i east and j south, from the bits NearOpen gives.
    static int Thick(int open)
    {
        int thick = 0;
        for (int j = -1; j <= 2; j++)
            for (int i = -1; i <= 2; i++)
                if (!Has(open, i - 1, j - 1) && !Has(open, i, j - 1) && !Has(open, i - 1, j) && !Has(open, i, j)) thick |= 1 << (4 * (j + 1) + i + 1);
        return thick;
    }

    // How far into the dark a pixel of a top may lie at the most, in eighths of a pixel; under 0 where it may not. The black ridge is on every rock of two blocks by three and more (the owner, 28 December 2026: "still want to keep the black
    // ridge on top"). A smaller one has none, a single block, a wall one block broad, four that stand together: their top is seen whole, or it is a trough and no top ("some of these solo nubbins now dont have a real top").
    // So what counts are the corners of the wall's own tile that lie in rock on all sides, and have another such corner beside them.
    static int DarkBy(int thick, int lx, int v)
    {
        float best = float.MaxValue, x = lx + 0.5f, y = v + 0.5f;
        for (int k = 0; k < 4 && thick != 0; k++)
        {
            int i = 1 + (k & 1), j = 1 + (k >> 1), at = 4 * j + i;
            if ((thick >> at & 1) == 0 || (thick & (1 << at - 1 | 1 << at + 1 | 1 << at - 4 | 1 << at + 4)) == 0) continue;
            float dx = x - (i - 1) * TS, dy = y - (j - 1) * TS;
            best = Math.Min(best, dx * dx + dy * dy);
        }
        return best > 15 * 15 ? -FarAway : (int)(8 * (15 - MathF.Sqrt(best))) + 1;
    }

    // Square roots for Far: of a distance squared in half pixels, the distance in eighths.
    static readonly short[] FarRoot = MakeFarRoots();

    static short[] MakeFarRoots()
    {
        var roots = new short[64 * 64 * 2 + 1];
        for (int i = 0; i < roots.Length; i++) roots[i] = (short)Math.Round(Math.Sqrt(i) * 4);
        return roots;
    }
}
