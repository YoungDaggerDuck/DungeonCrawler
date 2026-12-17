// A door of a laid structure (Laid.cs, decision 0052): a '+' on the edge of its rectangle, in the world's tiles, and
// the way out of it, a step across or down. A passage joins it from a few steps outside (Plan's joining, a plot's).
// The one way doors are found in rows of letters (In), for a stamp, a piece, a key place and a laid structure alike.

namespace Game.Gen;

public readonly record struct Door(int X, int Y, int Dx, int Dy)
{
    /// <summary>
    /// The doors of rows of letters, counted from their first letter: each '+' on their edge but at a corner, out across
    /// that edge, in reading order. A '+' inside them, or at a corner, is no door.
    /// </summary>
    public static List<Door> In(IReadOnlyList<string> rows)
    {
        var doors = new List<Door>();
        int width = rows[0].Length, height = rows.Count;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (rows[y][x] != Letters.Door) continue;
                int dx = x == 0 ? -1 : x == width - 1 ? 1 : 0, dy = y == 0 ? -1 : y == height - 1 ? 1 : 0;
                if ((dx == 0) != (dy == 0)) doors.Add(new Door(x, y, dx, dy));
            }
        return doors;
    }

    /// <summary>The same door so far across and down.</summary>
    public Door Moved(int x, int y) => this with { X = X + x, Y = Y + y };

    /// <summary>The tile so many steps out of the door.</summary>
    public (int X, int Y) Out(int steps) => (X + Dx * steps, Y + Dy * steps);
}
