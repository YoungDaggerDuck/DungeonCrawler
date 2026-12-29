// How far a player gets over tiles, for tests of what can be reached (decision 0053): a search a step across or down
// at a time inside a rectangle of tiles, by what a step onto each tile costs: nothing, a tile dug, or never. Over a
// world, a step onto what does not stop feet is free, and, if the search may dig, one through what a stone pick breaks
// (a wall or a thing in the way) costs a tile dug; a wall no pick of the time breaks (rimstone, deeprock), a pit, ground
// no feet stand on (still water, decision 0071), a thing that leaves a thing that blocks (a blossom tree, which leaves a
// bare tree) and a tile of no chunk the world holds are never stepped onto. Each tile reached is given the fewest tiles dug to reach
// it. The one flood fill the tests share, over worlds and over a structure's letters alike.

using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests;

public sealed class Reach
{
    /// <summary>What a step onto a tile costs: nothing, a tile dug, or it cannot be taken.</summary>
    public const int Free = 0, Dug = 1, Never = -1;

    readonly int x0, y0, wide, high;
    readonly int[] cost;

    /// <summary>The tiles the search reached.</summary>
    public int Count { get; }

    /// <summary>A search over a world inside a rectangle of tiles (both corners in it), on foot or digging too.</summary>
    public Reach(World world, (int X0, int Y0, int X1, int Y1) inside, bool digs, params (int X, int Y)[] from)
        : this(inside, (x, y) => Step(world, x, y, digs), from) { }

    /// <summary>A search inside a rectangle of tiles (both corners in it), by what a step onto each costs (Free, Dug or Never).</summary>
    public Reach((int X0, int Y0, int X1, int Y1) inside, Func<int, int, int> step, params (int X, int Y)[] from)
    {
        (x0, y0, wide, high) = (inside.X0, inside.Y0, inside.X1 - inside.X0 + 1, inside.Y1 - inside.Y0 + 1);
        cost = new int[wide * high];
        Array.Fill(cost, int.MaxValue);
        var now = new Queue<int>();
        foreach ((int x, int y) in from)
        {
            if (!Inside(x, y)) continue;
            cost[Index(x, y)] = 0;
            now.Enqueue(Index(x, y));
        }
        int dug = 0, count = 0;
        while (now.Count > 0)
        {
            // Every tile reached digging so many: those stepped to for nothing join this round, those dug the next.
            var next = new Queue<int>();
            while (now.Count > 0)
            {
                int at = now.Dequeue();
                if (cost[at] < dug) continue; // reached for less since
                count++;
                int x = at % wide + x0, y = at / wide + y0;
                foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
                {
                    int nx = x + dx, ny = y + dy;
                    if (!Inside(nx, ny)) continue;
                    int n = Index(nx, ny), price = step(nx, ny);
                    if (price < 0 || dug + price >= cost[n]) continue;
                    cost[n] = dug + price;
                    (price == 0 ? now : next).Enqueue(n);
                }
            }
            now = next;
            dug++;
        }
        Count = count;
    }

    /// <summary>A search over the whole square of a world round its centre, as far as so many tiles out, on foot or digging too.</summary>
    public static Reach Round(World world, int half, bool digs, params (int X, int Y)[] from) => new(world, (-half, -half, half - 1, half - 1), digs, from);

    /// <summary>True if the search reached a tile.</summary>
    public bool Reached((int X, int Y) tile) => Inside(tile.X, tile.Y) && cost[Index(tile.X, tile.Y)] != int.MaxValue;

    /// <summary>The fewest tiles dug to reach a tile; int.MaxValue if it was not reached.</summary>
    public int DugTo((int X, int Y) tile) => Inside(tile.X, tile.Y) ? cost[Index(tile.X, tile.Y)] : int.MaxValue;

    /// <summary>
    /// What a step onto a tile of a world costs: nothing if it does not stop feet; a tile dug if what stops them is a
    /// wall or a thing a stone pick breaks, and digging is allowed; else it cannot be taken.
    /// </summary>
    public static int Step(World world, int x, int y, bool digs)
    {
        if (world.ChunkAt(x, y) == null) return Never;
        if ((Collision.At(world, x, y) & Layers.Feet) == 0) return Free;
        if (!digs) return Never;
        ushort wall = world.GetTile(TileLayer.Wall, x, y);
        if (wall != Tiles.None) return Breaks(wall) ? Dug : Never;
        if (Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y))) return Never; // a pit, or water
        ushort thing = world.GetTile(TileLayer.Object, x, y);
        return thing != Tiles.None && Breaks(thing) && !StandsForTheSearch(thing) ? Dug : Never;
    }

    /// <summary>True if a stone pick, the best a player has before the gates, breaks a wall or a thing (Digging.Strike).</summary>
    public static bool Breaks(ushort tile) => Tiles.Of(tile).Health > 0 && Items.Of(Items.StonePick).Harm > Tiles.Of(tile).Threshold;

    /// <summary>
    /// True for a thing the search never counts on taking out of the way: one that, broken, leaves a thing that blocks in its place (TileKind.Leaves), which opens no way; and a tree, which leaves nothing (decision 0194): every place is to be walked with all its trees standing.
    /// </summary>
    public static bool StandsForTheSearch(ushort tile) => Tiles.Of(tile).Family == "bough" || Tiles.Named(Tiles.Of(tile).Leaves) is { Blocks: true };

    bool Inside(int x, int y) => x >= x0 && y >= y0 && x < x0 + wide && y < y0 + high;

    int Index(int x, int y) => (y - y0) * wide + x - x0;
}
