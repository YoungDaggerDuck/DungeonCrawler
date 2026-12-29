// Amberhollow as whoever walks there knows it (decision 0141): which of its tiles feet go over, and how far every tile is from a place, along the way one walks. Read from the plan, never from the world, so that it is whole however little of the hollow is in the world
// just now: nothing there can be taken away or built. How far it is from a place is worked out when somebody first goes there, and kept.

using Game.Content;

namespace Game.Sim;

public sealed class TavernMap
{
    public const int Wide = AmberhollowPlan.Wide, High = AmberhollowPlan.High;

    /// <summary>How far a tile is that cannot be come from.</summary>
    public const ushort Never = ushort.MaxValue;

    // Whether feet go over a tile: the same for every world, made as the program starts.
    static readonly bool[] walks = Walkable();

    readonly ushort[]?[] fields = new ushort[Wide * High][];
    readonly Queue<int> edge = new();

    static bool[] Walkable()
    {
        var open = new bool[Wide * High];
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++) open[y * Wide + x] = AmberhollowPlan.Rows[y][x] is 'a' or 'A' or 'x' or 'e' or '@' or '+';
        foreach ((string tile, (int X, int Y, int State)[] at) in Structures.AmberhollowSets)
        {
            TileKind kind = Array.Find(Tiles.All, k => k.Name == tile) ?? throw new InvalidOperationException($"Amberhollow lays a tile {tile}, and there is none.");
            if (!kind.Blocks && !kind.Low) continue;
            foreach ((int x, int y, _) in at) open[y * Wide + x] = false;
        }
        return open;
    }

    /// <summary>True where feet go.</summary>
    public static bool Walks(int x, int y) => x >= 0 && y >= 0 && x < Wide && y < High && walks[y * Wide + x];

    /// <summary>True where feet go, at a place in pixels.</summary>
    public static bool WalksAt(double x, double y) => Walks((int)Math.Floor(x / 16), (int)Math.Floor(y / 16));

    /// <summary>How far every tile is from one, in tenths of a tile along the shortest way; Never where there is none.</summary>
    public ushort[] From(int tx, int ty)
    {
        int goal = ty * Wide + tx;
        if (fields[goal] is { } known) return known;
        var far = new ushort[Wide * High];
        Array.Fill(far, Never);
        far[goal] = 0;
        // Ten a step, fourteen aslant: no two steps differ so much that going round by the queue again costs anything to speak of.
        edge.Clear();
        edge.Enqueue(goal);
        while (edge.TryDequeue(out int at))
        {
            int x = at % Wide, y = at / Wide;
            for (int j = -1; j <= 1; j++)
                for (int i = -1; i <= 1; i++)
                {
                    if ((i == 0 && j == 0) || !Walks(x + i, y + j) || (i != 0 && j != 0 && (!Walks(x + i, y) || !Walks(x, y + j)))) continue;
                    int to = (y + j) * Wide + x + i, cost = far[at] + (i != 0 && j != 0 ? 14 : 10);
                    if (cost >= far[to]) continue;
                    far[to] = (ushort)cost;
                    edge.Enqueue(to);
                }
        }
        return fields[goal] = far;
    }

    /// <summary>True if one can walk straight from a place to another, in pixels: no tile under the line, nor under a line a little to either side of it, is closed.</summary>
    public static bool Straight(double ax, double ay, double bx, double by)
    {
        double dx = bx - ax, dy = by - ay, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1) return true;
        double sx = -dy / far * 5, sy = dx / far * 5;
        int steps = (int)(far / 5) + 1;
        for (int k = 0; k <= steps; k++)
        {
            double u = (double)k / steps, x = ax + dx * u, y = ay + dy * u;
            if (!WalksAt(x + sx, y + sy) || !WalksAt(x - sx, y - sy)) return false;
        }
        return true;
    }
}
