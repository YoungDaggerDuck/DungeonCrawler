// Key places (decision 0054): the gates out of the first area stand at bearings the seed chooses, at least so far apart,
// each a hall at the area's edge turned to face out, sealed across its way out with rimstone, whose way runs on through
// the band into the ring, never through the start room nor into the great wall.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class KeyPlaceTests
{
    [Test]
    public static void TheGatesStandAtTheirBearings()
    {
        for (int seed = 1; seed <= 600; seed++)
        {
            var plan = new Plan(seed);
            Check.Equal(2, plan.Keys.Count, $"Seed {seed}: the world has its two gates.");
            int gate = plan.Structures.IndexOf("gate");
            double[] angles = [.. plan.Keys.Select(k => Math.Atan2(k.Outer.Y, k.Outer.X))];
            double apart = Math.Abs(angles[0] - angles[1]) * 180 / Math.PI;
            apart = Math.Min(apart, 360 - apart);
            Check.That(apart >= 120, $"Seed {seed}: the gates stand at least 120 degrees apart round the centre ({apart:0.0}).");
            foreach (Key key in plan.Keys)
            {
                string name = $"Seed {seed}: the gate at bearing {key.Bearing}";
                Check.That(key.Laid.Kind == gate && plan.Placed.Contains(key.Laid), $"{name} is a gate the plan placed.");
                double hall = Math.Sqrt((double)key.Laid.Go.X * key.Laid.Go.X + (double)key.Laid.Go.Y * key.Laid.Go.Y);
                double inner = Math.Sqrt((double)key.Inner.X * key.Inner.X + (double)key.Inner.Y * key.Inner.Y);
                Check.That(hall < 100 && inner < 100, $"{name}: its hall lies within 100 tiles of the centre ({hall:0.0}, its inner door {inner:0.0}).");
                Check.Equal(1, plan.Map.At(key.Outer.X, key.Outer.Y).Zone, $"{name}: its outer door is in the band of rimstone.");
                Check.That(key.Outer.Dx * key.Outer.X + key.Outer.Dy * key.Outer.Y > 0, $"{name} faces out: its way out leads away from the centre.");

                // Its seal: from where /go stands the player, its letters lead to the outer door only with the seal opened.
                Check.That(!Reaches(key.Laid.Rows, Local(key.Laid, key.Laid.Go), Local(key.Laid, (key.Outer.X, key.Outer.Y)), opened: null),
                    $"{name}: its seal of rimstone is across its way out.");
                Check.That(Reaches(key.Laid.Rows, Local(key.Laid, key.Laid.Go), Local(key.Laid, (key.Outer.X, key.Outer.Y)), opened: Local(key.Laid, Seal(key))),
                    $"{name}: with the seal opened, the way out is clear.");

                // Its way out never comes near the start room, nor into the great wall, and ends in the ring.
                Passage way = key.Way;
                for (int y = Math.Min(way.Y0, Math.Min(way.BendY, way.Y1)) - 3; y <= Math.Max(way.Y0, Math.Max(way.BendY, way.Y1)) + 3; y++)
                    for (int x = Math.Min(way.X0, Math.Min(way.BendX, way.X1)) - 3; x <= Math.Max(way.X0, Math.Max(way.BendX, way.X1)) + 3; x++)
                    {
                        if (!Ways.Covers(way, x, y, 1.1)) continue;
                        if (Plan.NearStart(x, y, 12) || plan.Map.At(x, y).Zone == plan.Rules.Zones.Count - 1)
                            Check.That(false, $"{name}: its way out at ({x}, {y}) keeps from the start room and out of the great wall.");
                    }
                Check.That(Plot.Ground(plan, key.End.X, key.End.Y), $"{name}: its way out ends on ground of the ring ({key.End.X}, {key.End.Y}).");
            }
        }
    }

    [Test]
    public static void AGateIsSealedUntilItsSealIsBrokenAndThenLeadsIntoTheRing()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed);
            foreach (Key key in plan.Keys)
            {
                // The gate and its way out, as the chunks a fresh plan makes them.
                var world = new World(seed);
                int x0 = Math.Min(key.Laid.X, key.End.X) - 8, x1 = Math.Max(key.Laid.X + key.Laid.Width, key.End.X) + 8;
                int y0 = Math.Min(key.Laid.Y, key.End.Y) - 8, y1 = Math.Max(key.Laid.Y + key.Laid.Height, key.End.Y) + 8;
                for (int cy = Num.FloorDiv(y0, Chunk.Size); cy <= Num.FloorDiv(y1, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(x0, Chunk.Size); cx <= Num.FloorDiv(x1, Chunk.Size); cx++)
                        world.AddChunk(ChunkGen.Make(plan, cx, cy));
                string name = $"Seed {seed}: the gate at ({key.Laid.X}, {key.Laid.Y})";
                Check.That(!Walked(world, key.Laid.Go).Contains(key.End), $"{name} is sealed: its hall does not lead to the ring.");

                // Break the seal (the rimstone wall the way out crosses inside the gate), and the hall leads to the ring.
                (int sx, int sy) = Seal(key);
                Check.Equal(Tiles.RimstoneWall, world.GetTile(TileLayer.Wall, sx, sy), $"{name}: its seal at ({sx}, {sy}) is rimstone.");
                world.SetTile(TileLayer.Wall, sx, sy, Tiles.None);
                Check.That(Walked(world, key.Laid.Go).Contains(key.End), $"{name}, its seal broken, leads through the band into the ring.");
            }
        }
    }

    // The tile of a gate's seal: the rimstone wall on the line from its place to stand to its outer door.
    internal static (int X, int Y) Seal(Key key)
    {
        for (int k = 1; k < 20; k++)
        {
            (int x, int y) = (key.Outer.X - key.Outer.Dx * k, key.Outer.Y - key.Outer.Dy * k);
            if (key.Laid.At(x, y) is { Wall: Tiles.RimstoneWall }) return (x, y);
        }
        return (key.Outer.X, key.Outer.Y);
    }

    static (int X, int Y) Local(Laid laid, (int X, int Y) at) => (at.X - laid.X, at.Y - laid.Y);

    // True if, in a structure's letters, one tile is reached from another through its floors, and through one tile opened.
    static bool Reaches(IReadOnlyList<string> rows, (int X, int Y) from, (int X, int Y) to, (int X, int Y)? opened)
    {
        bool Floor(int x, int y) => x >= 0 && y >= 0 && y < rows.Count && x < rows[y].Length &&
            (rows[y][x] is ',' or ';' or 'L' or '@' or '+' or 'G' || opened == (x, y));
        var reached = new HashSet<(int, int)> { from };
        var edge = new Queue<(int X, int Y)>([from]);
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                if (Floor(x + dx, y + dy) && reached.Add((x + dx, y + dy))) edge.Enqueue((x + dx, y + dy));
        }
        return reached.Contains(to);
    }

    // Every tile walked to from one, over the chunks a world holds.
    static HashSet<(int, int)> Walked(World world, (int X, int Y) from)
    {
        var reached = new HashSet<(int, int)> { from };
        var edge = new Queue<(int X, int Y)>([from]);
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                if (world.ChunkAt(x + dx, y + dy) != null && (Collision.At(world, x + dx, y + dy) & Layers.Feet) == 0 && reached.Add((x + dx, y + dy))) edge.Enqueue((x + dx, y + dy));
        }
        return reached;
    }
}
