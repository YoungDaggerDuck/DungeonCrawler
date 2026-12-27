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
                (int sealX, int sealY) = Seal(key);
                Check.Equal(1, plan.Map.At(sealX, sealY).Zone, $"{name}: its seal ({sealX}, {sealY}) is in the band too.");
                // Its floor is stone: where the player stands and its way in are not squares of the biome's ground; its way
                // out lies on the rimstone of the way inside it, not a threshold of another ground.
                foreach ((int x, int y) in new[] { key.Laid.Go, (key.Inner.X, key.Inner.Y) })
                    Check.Equal(Tiles.StoneGround, key.Laid.At(x, y)!.Value.Ground, $"{name}: ({x}, {y}) is its stone floor.");
                Check.Equal(Tiles.RimstoneGround, key.Laid.At(key.Outer.X, key.Outer.Y)!.Value.Ground, $"{name}: its way out lies on the rimstone of its way.");
                Check.That(key.Outer.Dx * key.Outer.X + key.Outer.Dy * key.Outer.Y > 0, $"{name} faces out: its way out leads away from the centre.");

                // Its seal: from where /go stands the player, its letters lead to the outer door only with the seal opened.
                Check.That(!Reaches(key.Laid.Rows, Local(key.Laid, key.Laid.Go), Local(key.Laid, (key.Outer.X, key.Outer.Y)), opened: null),
                    $"{name}: its seal of rimstone is across its way out.");
                Check.That(Reaches(key.Laid.Rows, Local(key.Laid, key.Laid.Go), Local(key.Laid, (key.Outer.X, key.Outer.Y)), opened: Local(key.Laid, Seal(key))),
                    $"{name}: with the seal opened, the way out is clear.");

                // Its way out never comes near the start room, nor onto the strand or into the sea, and ends in the island's rock.
                Passage way = key.Way;
                for (int y = Math.Min(way.Y0, Math.Min(way.BendY, way.Y1)) - 3; y <= Math.Max(way.Y0, Math.Max(way.BendY, way.Y1)) + 3; y++)
                    for (int x = Math.Min(way.X0, Math.Min(way.BendX, way.X1)) - 3; x <= Math.Max(way.X0, Math.Max(way.BendX, way.X1)) + 3; x++)
                    {
                        if (!Ways.Covers(way, x, y, Ways.MostWander)) continue;
                        if (Plan.NearStart(x, y, 12) || plan.Rules.Biomes[plan.Map.At(x, y).Biome].Flat)
                            Check.That(false, $"{name}: its way out at ({x}, {y}) keeps from the start room and on the island's land.");
                    }
                Check.That(Plot.Ground(plan, key.End.X, key.End.Y), $"{name}: its way out ends on ground of the ring ({key.End.X}, {key.End.Y}).");

                // No structure of a plot lays anything where the way opens, as far as its edge can wander, and a tile more.
                double clear = way.Width / 2.0 + Ways.PassageWanders + 1;
                int wx0 = Math.Min(way.X0, Math.Min(way.BendX, way.X1)), wy0 = Math.Min(way.Y0, Math.Min(way.BendY, way.Y1));
                int wx1 = Math.Max(way.X0, Math.Max(way.BendX, way.X1)), wy1 = Math.Max(way.Y0, Math.Max(way.BendY, way.Y1));
                foreach (Laid laid in plan.PlacedIn(wx0 - Plots.Size, wy0 - Plots.Size, wx1 + Plots.Size, wy1 + Plots.Size).Where(l => !plan.Placed.Contains(l)))
                    for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                        for (int x = laid.X; x < laid.X + laid.Width; x++)
                            if (laid.At(x, y) != null && (Ways.FromSegment(x, y, way.X0, way.Y0, way.BendX, way.BendY) <= clear || Ways.FromSegment(x, y, way.BendX, way.BendY, way.X1, way.Y1) <= clear))
                                Check.That(false, $"{name}: the {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y}) lays nothing within {clear:0.0} tiles of its way ({x}, {y}).");
            }
        }
    }

    [Test]
    public static void KeyPlacesKeepTheirDegreesApartWhateverTheBearingsRoundTo()
    {
        // A bearing is a whole number, and a door stands on the tile nearest its point: at the radius of a gate's outer
        // door, the true angle of that tile is never further from the bearing than half the margin two must keep.
        int radius = WorldTables.Game.Zones[0].Outer + Plan.KeyDoorPast;
        double worst = 0;
        for (int bearing = 0; bearing < Bearing.Turn; bearing++)
        {
            (int x, int y) = Bearing.Point(bearing, radius);
            double off = Math.Abs(Math.Atan2(y, x) * 180 / Math.PI - bearing * 360.0 / Bearing.Turn);
            worst = Math.Max(worst, Math.Min(off, 360 - off));
        }
        double margin = StructureRules.KeyMargin * 360.0 / Bearing.Turn;
        Console.WriteLine($"    a door's true angle is within {worst:0.000} degrees of its bearing; the margin is {margin:0.000}");
        Check.That(2 * worst <= margin, $"Two doors' angles together are off their bearings by no more than the margin ({2 * worst:0.000} of {margin:0.000} degrees).");

        // Where few bearings fit, the ones round the turn are tried after those drawn: two gates 160 degrees apart (the
        // second has 40 degrees of the turn to stand in, less the margin) stand in every world.
        WorldTables wide = WorldTables.Game with { Keys = [Structures.Keys[0] with { Apart = 160 }] };
        for (int seed = 1; seed <= 40; seed++)
        {
            var plan = new Plan(seed, wide);
            Check.Equal(2, plan.Keys.Count, $"Seed {seed}: two gates 160 degrees apart both stand.");
            double a = Math.Atan2(plan.Keys[0].Outer.Y, plan.Keys[0].Outer.X), b = Math.Atan2(plan.Keys[1].Outer.Y, plan.Keys[1].Outer.X);
            double degrees = Math.Abs(a - b) * 180 / Math.PI;
            Check.That(Math.Min(degrees, 360 - degrees) >= 160, $"Seed {seed}: they stand at least 160 degrees apart ({Math.Min(degrees, 360 - degrees):0.0}).");
        }
    }

    [Test]
    public static void EveryWorldHasItsTwoGatesAtLeast120DegreesApart()
    {
        // The plan alone, over many seeds, a few at a time side by side: every one places both gates (none is left out
        // when no bearing drawn fits), their outer doors at least 120 degrees apart round the centre as tiles round them.
        const int seeds = 20_000;
        var apart = new double[seeds];
        var count = new int[seeds];
        Parallel.For(1, seeds + 1, new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount }, seed =>
        {
            var plan = new Plan(seed);
            count[seed - 1] = plan.Keys.Count;
            if (plan.Keys.Count != 2) return;
            double a = Math.Atan2(plan.Keys[0].Outer.Y, plan.Keys[0].Outer.X), b = Math.Atan2(plan.Keys[1].Outer.Y, plan.Keys[1].Outer.X);
            double degrees = Math.Abs(a - b) * 180 / Math.PI;
            apart[seed - 1] = Math.Min(degrees, 360 - degrees);
        });
        for (int i = 0; i < seeds; i++)
        {
            Check.Equal(2, count[i], $"Seed {i + 1}: the world has its two gates.");
            Check.That(apart[i] >= 120, $"Seed {i + 1}: the gates stand at least 120 degrees apart round the centre ({apart[i]:0.000}).");
        }
        Console.WriteLine($"    {seeds} worlds, each with two gates, the nearest {apart.Min():0.000} degrees apart.");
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
                var inside = (Num.FloorDiv(x0, Chunk.Size) * Chunk.Size, Num.FloorDiv(y0, Chunk.Size) * Chunk.Size, (Num.FloorDiv(x1, Chunk.Size) + 1) * Chunk.Size - 1, (Num.FloorDiv(y1, Chunk.Size) + 1) * Chunk.Size - 1);
                Check.That(!new Reach(world, inside, digs: false, key.Laid.Go).Reached(key.End), $"{name} is sealed: its hall does not lead to the ring.");

                // Break the seal (the rimstone wall the way out crosses inside the gate), and the hall leads to the ring.
                (int sx, int sy) = Seal(key);
                Check.Equal(Tiles.RimstoneWall, world.GetTile(TileLayer.Wall, sx, sy), $"{name}: its seal at ({sx}, {sy}) is rimstone.");
                world.SetTile(TileLayer.Wall, sx, sy, Tiles.None);
                Check.That(new Reach(world, inside, digs: false, key.Laid.Go).Reached(key.End), $"{name}, its seal broken, leads through the band into the ring.");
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
        return new Reach((0, 0, rows[0].Length - 1, rows.Count - 1), (x, y) => Floor(x, y) ? Reach.Free : Reach.Never, from).Reached(to);
    }

}
