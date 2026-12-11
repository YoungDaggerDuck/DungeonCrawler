// The plan of a world (engine guide §8.8): made once, from the seed. It says where the chambers of the first
// area are, which passages join them, and what lives where. Chunks are then made from the seed, the plan and
// their position alone (ChunkGen.cs), so they come out the same in any order.
//
// What generation places is kept here as lists, so that the simulation can ask without searching.
//
// Everything a seed decides is drawn from Mulberry32 and Hash, in whole numbers, and no sine or cosine is
// taken anywhere, so a plan is the same on every machine.

using Engine;
using Game.Content;

namespace Game.Gen;

/// <summary>A chamber: an open blob round a tile, of a radius in tiles. A slate one has stone ground.</summary>
public sealed record Chamber(int X, int Y, int Radius, bool Slate);

/// <summary>A passage from one tile to another by way of a bend, so many tiles wide.</summary>
public sealed record Passage(int X0, int Y0, int BendX, int BendY, int X1, int Y1, int Width);

/// <summary>A creature to be put in the world when its chunk is first made.</summary>
public sealed record Spawn(ushort Creature, int X, int Y);

public sealed class Plan
{
    /// <summary>
    /// Goes up whenever generation is changed on purpose, from the range of the milestone that changes it
    /// (decision 0050: milestone 12 takes 4 to 19, milestone 13 from 20). The golden worlds are made again with
    /// it, and a world opens only in the version that began it. 2: rimstone past the first area, roots and loose
    /// stones, and the start room's own (decision 0037). 3: the start room's four roots and five loose stones,
    /// changed after a build of 2 with two roots was published (0037). 4: the band of rimstone, the ring of
    /// mossdeep and cinderways, and the great wall (decisions 0046 and 0047). 5: the ring's glowcaps, roots and
    /// stones, and what lives there (decision 0049). 6: the ring's own ways, which join its caves and cross its
    /// borders (decision 0047).
    /// </summary>
    public const int GenVersion = 6;

    /// <summary>The first area is a disc of this many tiles round the world's centre. Beyond it is rimstone, which no pick yet made breaks (decision 0037).</summary>
    public const int Radius = WorldShape.Centre;

    public int Seed { get; }

    /// <summary>The tables the world is generated from, resolved (decision 0046), and the map of its biomes they make (decision 0047).</summary>
    public WorldTables Tables { get; }
    public BiomeRules Rules { get; }
    public BiomeMap Map { get; }

    /// <summary>The tile the player starts on: the world's centre.</summary>
    public (int X, int Y) Start => (0, 0);

    public IReadOnlyList<Chamber> Chambers { get; }
    public IReadOnlyList<Passage> Passages { get; }
    public IReadOnlyList<Spawn> Spawns { get; }

    /// <summary>Torches generation stands in the chambers, by tile. (The start room has its own.)</summary>
    public IReadOnlySet<(int X, int Y)> Torches { get; }

    // Each part of the plan draws from a generator of its own, seeded from the world's seed and the part's
    // number (Parts.cs), so that a part added later leaves the numbers drawn by the earlier ones as they were.

    /// <summary>The plan of a seed's world, from the game's own tables or, for a test, from tables of its own.</summary>
    public Plan(int seed, WorldTables? tables = null)
    {
        Seed = seed;
        Tables = tables ?? WorldTables.Game;
        Rules = new BiomeRules(Tables);
        Map = new BiomeMap(Rules, seed);
        var random = new Mulberry32(Hash.Mix(seed, Parts.Chambers));

        // Chambers. The candidates are one to a square of a grid, each moved about within its square. Each
        // gets a cost: how far it is from a ring half way out, with a little noise to break ties. The
        // cheapest are taken, in a stable order.
        const int square = 30, reach = 2;
        var candidates = new List<(int Cost, int Order, int X, int Y)>();
        for (int gy = -reach; gy <= reach; gy++)
        {
            for (int gx = -reach; gx <= reach; gx++)
            {
                int x = gx * square + random.Between(-9, 9), y = gy * square + random.Between(-9, 9);
                long far2 = (long)x * x + (long)y * y;
                if (far2 > (Radius - 14) * (Radius - 14) || NearStart(x, y, 12)) continue;
                int far = (int)Math.Sqrt(far2);
                candidates.Add((Math.Abs(far - 50) * 10 + Hash.Below(x, y, seed ^ Parts.ChamberCost, 60), candidates.Count, x, y));
            }
        }
        candidates.Sort(static (a, b) => a.Cost != b.Cost ? a.Cost.CompareTo(b.Cost) : a.Order.CompareTo(b.Order));
        var chambers = new List<Chamber>();
        foreach (var c in candidates.Take(10))
            chambers.Add(new Chamber(c.X, c.Y, random.Between(3, 6), random.Below(3) == 0));
        Chambers = chambers;

        // Passages. Each chamber in turn is joined to the nearest thing already joined: a door of the start
        // room, or a chamber joined before it. So every chamber has a way in that can be walked.
        random = new Mulberry32(Hash.Mix(seed, Parts.Passages));
        var joined = new List<(int X, int Y)>(StartRoom.Doors.Select(Outside));
        var passages = new List<Passage>();
        foreach ((int x, int y) door in StartRoom.Doors)
        {
            // A stub out of each door, so that a door is never a dead end in the rock.
            (int ox, int oy) = Outside(door);
            passages.Add(new Passage(door.x, door.y, door.x, door.y, ox, oy, 2));
        }
        var waiting = new List<Chamber>(chambers);
        while (waiting.Count > 0)
        {
            // The chamber nearest anything joined. Ties go to the earlier.
            (long Far, int Chamber) best = (long.MaxValue, 0);
            for (int i = 0; i < waiting.Count; i++)
                for (int j = 0; j < joined.Count; j++)
                {
                    long dx = waiting[i].X - joined[j].X, dy = waiting[i].Y - joined[j].Y, far = dx * dx + dy * dy;
                    if (far < best.Far) best = (far, i);
                }
            Chamber next = waiting[best.Chamber];

            // By way of a bend: across first or down first, as chance has it, and moved about a little.
            bool acrossFirst = random.Below(2) == 0;
            int moveX = random.Between(-3, 3), moveY = random.Between(-3, 3), width = random.Between(2, 3);

            // A passage that ran through the start room would be cut by its walls. So: from the nearest
            // thing joined, by the bend chance chose; if that crosses the room, by the other bend; if
            // that does too, from the next nearest thing; and so on. The first that goes clear is taken.
            List<(int X, int Y)> from = [.. joined.OrderBy(j => Far2(j, next))]; // a stable sort: ties go to the earlier joined
            Passage? made = null;
            foreach ((int fx, int fy) in from)
            {
                foreach (bool across in new[] { acrossFirst, !acrossFirst })
                {
                    int bx = (across ? next.X : fx) + moveX, by = (across ? fy : next.Y) + moveY;
                    if (CrossesStart(fx, fy, bx, by) || CrossesStart(bx, by, next.X, next.Y)) continue;
                    made = new Passage(fx, fy, bx, by, next.X, next.Y, width);
                    break;
                }
                if (made != null) break;
            }
            // (Every chamber is far enough from the room for one of these to go clear; the rules every
            // world must keep say so for each golden seed.)
            (int nx, int ny) = from[0];
            passages.Add(made ?? new Passage(nx, ny, next.X + moveX, ny + moveY, next.X, next.Y, width));
            joined.Add((next.X, next.Y));
            waiting.RemoveAt(best.Chamber);
        }
        Passages = passages;

        // What lives where: the start room's own creature first, then one or two to a chamber.
        random = new Mulberry32(Hash.Mix(seed, Parts.Life));
        var spawns = new List<Spawn>();
        foreach ((int x, int y) in StartRoom.Marks('m')) spawns.Add(new Spawn(Creatures.Mossback, x, y));
        var torches = new HashSet<(int, int)>();
        foreach (Chamber chamber in chambers)
        {
            int count = random.Between(1, 2);
            for (int i = 0; i < count; i++)
                spawns.Add(new Spawn(Creatures.Mossback, chamber.X + random.Between(-1, 1), chamber.Y + random.Between(-1, 1)));
            // Every other chamber has a torch burning in it: something to steer by in the dark.
            if (random.Below(2) == 0) torches.Add((chamber.X + 2, chamber.Y - 2));
        }
        Spawns = spawns;
        Torches = torches;
    }

    static long Far2((int X, int Y) from, Chamber to) => (long)(to.X - from.X) * (to.X - from.X) + (long)(to.Y - from.Y) * (to.Y - from.Y);

    // True if a straight line between two tiles comes within a tile of the start room.
    static bool CrossesStart(int x0, int y0, int x1, int y1)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) * 2;
        for (int i = 0; i <= steps; i++)
        {
            // Whole numbers only: the point i / steps of the way along, rounded to the nearest tile.
            int x = steps == 0 ? x0 : x0 + Num.FloorDiv((x1 - x0) * 2 * i + steps, steps * 2);
            int y = steps == 0 ? y0 : y0 + Num.FloorDiv((y1 - y0) * 2 * i + steps, steps * 2);
            if (NearStart(x, y, 1)) return true;
        }
        return false;
    }

    // A step out of a door, away from the room: where passages to it end.
    static (int X, int Y) Outside((int X, int Y) door)
    {
        if (door.Y == StartRoom.OriginY) return (door.X, door.Y - 3);
        if (door.Y == StartRoom.OriginY + StartRoom.Map.Height - 1) return (door.X, door.Y + 3);
        return door.X == StartRoom.OriginX ? (door.X - 3, door.Y) : (door.X + 3, door.Y);
    }

    /// <summary>True within so many tiles of the start room's rectangle.</summary>
    public static bool NearStart(int x, int y, int within) =>
        x >= StartRoom.OriginX - within && x < StartRoom.OriginX + StartRoom.Map.Width + within &&
        y >= StartRoom.OriginY - within && y < StartRoom.OriginY + StartRoom.Map.Height + within;
}
