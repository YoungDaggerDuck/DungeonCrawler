// The nearest tile to a place: one rule for everything that looks for one (the review of milestone 12, N2). Nearer
// by the square of the distance; of two as near, the one in the lower row (further north), then the one in the
// column further west. Tile looks in squares growing outwards round the place and stops only when no further
// square can hold a tile as near as the best: a corner of one square is further than the middle of a side of the
// next. Used by /go's ground and landing (ChunkGen.OpenNear, Commands.Go) and /find (Commands.Find). The biome
// map's search for /find of a biome (BiomeMap.NearestOf) keeps the rule for ties and the same stop, but looks a
// few tiles apart far out, so it is nearest to within that gap.

namespace Engine;

public static class Nearest
{
    /// <summary>The square of the distance from (fromX, fromY) to (x, y).</summary>
    public static long Far(int x, int y, int fromX, int fromY) => (long)(x - fromX) * (x - fromX) + (long)(y - fromY) * (y - fromY);

    /// <summary>Whether a tile `far` from the place, at (x, y), comes before the best so far, `bestFar` from it at (bestX, bestY).</summary>
    public static bool Before(long far, int x, int y, long bestFar, int bestX, int bestY) =>
        far < bestFar || (far == bestFar && (y < bestY || (y == bestY && x < bestX)));

    /// <summary>
    /// The nearest tile to (x, y), at most `within` tiles across and down, that `ok` accepts; nothing if none is.
    /// `ok` is asked of the squares round the place from the inside out, and of no square past the one that
    /// settles it.
    /// </summary>
    public static (int X, int Y)? Tile(int x, int y, int within, Func<int, int, bool> ok)
    {
        (int X, int Y, long Far)? best = null;
        for (int r = 0; r <= within; r++)
        {
            // Every tile of this square and those beyond is at least r away.
            if (best is { } settled && (long)r * r > settled.Far) break;
            for (int j = -r; j <= r; j++)
            {
                int step = j == -r || j == r ? 1 : 2 * r;
                for (int i = -r; i <= r; i += step)
                {
                    long far = (long)i * i + (long)j * j;
                    if (best is { } b && !Before(far, x + i, y + j, b.Far, b.X, b.Y)) continue;
                    if (ok(x + i, y + j)) best = (x + i, y + j, far);
                }
            }
        }
        return best is { } found ? (found.X, found.Y) : null;
    }
}
