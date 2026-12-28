// The valleys of an island (decision 0165): ways nobody built, open to the sky. One leads away from each gate of home; the rest begin by chance; some come down to the sea. Whichever tile asks first they are the
// same valleys; nothing round home asks where the shore is; a valley's middle is walked from end to end, whatever is strewn in it; and its numbers are printed for the owner.

using System.Diagnostics;
using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class ValeTests
{
    static readonly int[] Seeds = [.. Enumerable.Range(1, 12)];

    // True for a tile feet stand on with nothing in the way.
    static bool Walked((ushort Ground, ushort Wall, ushort Object) tile) => tile.Wall == Tiles.None && !Tiles.NoFooting(tile.Ground) && (tile.Object == Tiles.None || !Tiles.Of(tile.Object).Blocks);

    [Test]
    public static void AValleyLeadsAwayFromEachGateOfHome()
    {
        // From where each gate's way out ends, a valley: open ground under the sky at its start, and from there on for a hundred tiles and more, each tile of its middle line one feet walk.
        ValeShape numbers = WorldTables.Game.Zones[^1].Island!.Vales!;
        int shortest = int.MaxValue, longest = 0;
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            Vales vales = plan.Vales!;
            Check.That(plan.Keys.Count >= 2, $"Seed {seed}: home has its gates ({plan.Keys.Count}).");
            foreach (Key key in plan.Keys)
            {
                (int ex, int ey) = key.End;
                ValeAt at = vales.At(ex, ey);
                Check.That(at.Deep > 0 && at.Mid < 1.5, $"Seed {seed}: the way out of the gate ends on a valley's middle line, at ({ex}, {ey}) ({at.Deep:0.0} deep, {at.Mid:0.0} from the middle).");
                IReadOnlyList<(double X, double Y, double Half)>? line = vales.Walked.FirstOrDefault(w => Math.Abs(w[0].X - ex - 0.5) < 0.01 && Math.Abs(w[0].Y - ey - 0.5) < 0.01);
                Check.That(line != null, $"Seed {seed}: a valley begins at ({ex}, {ey}).");
                double length = 0;
                for (int k = 0; k + 1 < line!.Count; k++)
                {
                    // Every tile along the piece of its line, a third of a tile at a time; but for its last pieces, where it closes and goes in under the rock.
                    double dx = line[k + 1].X - line[k].X, dy = line[k + 1].Y - line[k].Y, piece = Math.Sqrt(dx * dx + dy * dy);
                    length += piece;
                    if (line[k].Half < numbers.HalfLeast || line[k + 1].Half < numbers.HalfLeast) continue;
                    for (double t = 0; t <= 1; t += 1 / (3 * piece))
                    {
                        int x = (int)Math.Floor(line[k].X + dx * t), y = (int)Math.Floor(line[k].Y + dy * t);
                        var tile = ChunkGen.Tile(plan, x, y);
                        if (!Walked(tile)) Check.Fail($"Seed {seed}: the valley from the gate is walked down its middle: at ({x}, {y}) lies {Tiles.Of(tile.Wall).Name} / {Tiles.Of(tile.Object).Name} on {Tiles.Of(tile.Ground).Name}.");
                        if (!Tiles.IsSky[tile.Ground] && !GenTests.LaidAt(plan, x, y)) Check.Fail($"Seed {seed}: its middle is open to the sky: ({x}, {y}) is {Tiles.Of(tile.Ground).Name}.");
                    }
                }
                (shortest, longest) = (Math.Min(shortest, (int)length), Math.Max(longest, (int)length));
            }
        }
        Check.That(shortest >= 100, $"The valley from a gate is a hundred tiles long at the least ({shortest}).");
        Console.WriteLine($"    {Seeds.Length} worlds: the valley that leads away from a gate is {shortest} to {longest} tiles long");
    }

    [Test]
    public static void WhatLiesRoundHomeNeverAsksWhereTheShoreIs()
    {
        // The island's shore is worked out when it is first asked after, which costs: a plan that looks no further than home must not ask (decision 0160). The valleys keep to that: asked of any tile of home's
        // sure land, and of every chunk within 260 tiles of home made whole, nothing has asked.
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        foreach (int seed in Seeds.Take(6))
        {
            var plan = new Plan(seed);
            for (int y = -shape.HomeLand; y <= shape.HomeLand; y += 3)
                for (int x = -shape.HomeLand; x <= shape.HomeLand; x += 3)
                    if (plan.Map.Island!.Home(x, y)) plan.Vales!.At(x, y);
            Check.That(plan.Vales!.Laid >= 2, $"Seed {seed}: home has its valleys ({plan.Vales.Laid}).");
            const int far = 260;
            int reach = far / Chunk.Size + 1;
            for (int cy = -reach; cy <= reach; cy++)
                for (int cx = -reach; cx <= reach; cx++)
                {
                    // (The chunks any of whose tiles lies so near home, all round.)
                    long nx = Math.Max(Math.Max(cx * Chunk.Size, 0), -(cx * Chunk.Size + Chunk.Size - 1)), ny = Math.Max(Math.Max(cy * Chunk.Size, 0), -(cy * Chunk.Size + Chunk.Size - 1));
                    if (nx * nx + ny * ny <= far * far) ChunkGen.Make(plan, cx, cy);
                }
            Check.That(!plan.Map.Island!.Asked, $"Seed {seed}: nothing asked where the island's shore is.");
        }
    }

    [Test]
    public static void TheValleysAreTheSameWhicheverTileAsksFirst()
    {
        // Two plans of a seed, asked in two orders: one from home outwards, the other from the far shore in. What each tile is told is the same, tile for tile.
        foreach (int seed in Seeds.Take(3))
        {
            Plan near = new(seed), far = new(seed);
            int reach = near.Map.Island!.Reach;
            var places = new List<(int X, int Y)>();
            for (int y = -reach; y <= reach; y += 23)
                for (int x = -reach; x <= reach; x += 29) places.Add((x, y));
            var first = new Dictionary<(int, int), ValeAt>();
            foreach ((int x, int y) in places.OrderBy(p => (long)p.X * p.X + (long)p.Y * p.Y)) first[(x, y)] = near.Vales!.At(x, y);
            int inOne = 0;
            foreach ((int x, int y) in places.OrderByDescending(p => p.X + 3L * p.Y))
            {
                ValeAt at = far.Vales!.At(x, y);
                if (at != first[(x, y)]) Check.Fail($"Seed {seed}: the tile ({x}, {y}) is told the same of the valleys whichever tile asked first ({first[(x, y)]} and {at}).");
                if (at.Deep > 0) inOne++;
            }
            Check.That(inOne >= 8, $"Seed {seed}: among {places.Count} places looked at, some lie in a valley ({inOne}).");
            Check.That(near.Vales!.Laid == far.Vales!.Laid && near.Vales.Laid >= 10, $"Seed {seed}: both plans laid the same valleys ({near.Vales.Laid} and {far.Vales.Laid}).");
        }
    }

    [Test]
    public static void ValleysCrossTheIslandAndSomeComeDownToTheSea()
    {
        // Over whole islands: how many valleys, how long, how broad; how much of the land they are; and that some end at the water. None enters the band of rock round home, none crosses the edge of home's sure
        // land, and each keeps to the land.
        IslandShape shape = WorldTables.Game.Zones[^1].Island!;
        ValeShape numbers = shape.Vales!;
        int valleys = 0, toSea = 0, fewest = int.MaxValue, most = 0;
        double lengths = 0, broadest = 0;
        var clock = Stopwatch.StartNew();
        foreach (int seed in Seeds.Take(8))
        {
            var plan = new Plan(seed);
            Vales vales = plan.Vales!;
            Island island = plan.Map.Island!;
            int reach = island.Reach;
            // (Asking of a tile in every square of the island lays them all.)
            for (int y = -reach; y <= reach; y += numbers.Square / 2)
                for (int x = -reach; x <= reach; x += numbers.Square / 2) vales.At(x, y);
            (fewest, most) = (Math.Min(fewest, vales.Laid), Math.Max(most, vales.Laid));
            valleys += vales.Laid;
            toSea += vales.ToTheSea;
            double band = WorldTables.Game.Zones[^2].Outer;
            foreach (IReadOnlyList<(double X, double Y, double Half)> line in vales.Walked)
            {
                bool inner = Math.Sqrt(line[0].X * line[0].X + line[0].Y * line[0].Y) < shape.HomeLand;
                for (int k = 0; k < line.Count; k++)
                {
                    (double x, double y, double half) = line[k];
                    double from = Math.Sqrt(x * x + y * y);
                    broadest = Math.Max(broadest, half);
                    if (k > 0) lengths += Math.Sqrt((x - line[k - 1].X) * (x - line[k - 1].X) + (y - line[k - 1].Y) * (y - line[k - 1].Y));
                    if (from < band) Check.Fail($"Seed {seed}: a valley's line comes to ({x:0}, {y:0}), in the band of rock round home.");
                    if (inner != from < shape.HomeLand) Check.Fail($"Seed {seed}: a valley's line crosses the edge of home's sure land at ({x:0}, {y:0}).");
                    if (!inner && island.Shore((int)Math.Floor(x), (int)Math.Floor(y)) < 0) Check.Fail($"Seed {seed}: a valley's line runs out to sea at ({x:0}, {y:0}).");
                    if (half < 0.9 || half > numbers.HalfMost + 0.01) Check.Fail($"Seed {seed}: a valley is {half:0.0} tiles from its middle to its edge at ({x:0}, {y:0}): between 0.9 and {numbers.HalfMost}.");
                }
            }
        }
        Check.That(fewest >= 6, $"Every island has its valleys ({fewest} at the least, {most} at the most).");
        Check.That(toSea >= 8, $"Some come down to the sea ({toSea} of {valleys} over eight islands).");
        Console.WriteLine($"    8 islands: {fewest} to {most} valleys an island, {lengths / valleys:0} tiles long on the mean, {broadest:0.0} tiles from middle to edge at the broadest; {toSea} of {valleys} come down to the sea; laid in {clock.ElapsedMilliseconds / 8.0:0} ms an island with its shore");
    }

    [Test]
    public static void AValleyIsOpenGroundOfItsLandStrewnAsAMeadowIs()
    {
        // The chunks along the valleys of two islands: every tile a valley gives is one of its land's kind of valley, with no rock on it; what stands on it is a thing of that kind's legend; nothing that stops feet
        // stands on its middle line; and Make and Tile agree there. Counted for the owner.
        var grounds = new Dictionary<ushort, int>();
        var things = new Dictionary<ushort, int>();
        int tiles = 0, chunks = 0, walked = 0;
        foreach (int seed in Seeds.Take(2))
        {
            var plan = new Plan(seed);
            Vales vales = plan.Vales!;
            int reach = plan.Map.Island!.Reach;
            for (int y = -reach; y <= reach; y += 128)
                for (int x = -reach; x <= reach; x += 128) vales.At(x, y);
            var made = new HashSet<(int, int)>();
            foreach (IReadOnlyList<(double X, double Y, double Half)> line in vales.Walked.Take(12))
                foreach ((double lx, double ly, _) in line)
                {
                    (int cx, int cy) = (Num.FloorDiv((int)Math.Floor(lx), Chunk.Size), Num.FloorDiv((int)Math.Floor(ly), Chunk.Size));
                    if (!made.Add((cx, cy))) continue;
                    Chunk chunk = ChunkGen.Make(plan, cx, cy);
                    chunks++;
                    for (int i = 0; i < Chunk.Area; i++)
                    {
                        int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                        BiomeAt at = plan.Map.At(x, y);
                        if (at.Zone == 0 || at.Closing || plan.Rules.Biomes[at.Biome].Vale is not { } kind || vales.In(kind, x, y) is not var (deep, mid) || GenTests.LaidAt(plan, x, y)) continue;
                        ushort ground = chunk.Tiles(TileLayer.Ground)[i], wall = chunk.Tiles(TileLayer.Wall)[i], thing = chunk.Tiles(TileLayer.Object)[i];
                        tiles++;
                        if (wall != Tiles.None || !kind.Lays.Values.Any(l => l.Ground == ground) || (thing != Tiles.None && !kind.Lays.Values.Any(l => l.Object == thing)))
                            Check.Fail($"Seed {seed}: the valley's tile ({x}, {y}) is ground of its kind with a thing of its kind on it or none ({Tiles.Of(wall).Name} / {Tiles.Of(thing).Name} on {Tiles.Of(ground).Name}).");
                        if (mid < 1 && deep > 0)
                        {
                            walked++;
                            if (thing != Tiles.None && Tiles.Of(thing).Blocks) Check.Fail($"Seed {seed}: nothing that stops feet stands on a valley's middle line ({Tiles.Of(thing).Name} at ({x}, {y})).");
                            if (Tiles.NoFooting(ground)) Check.Fail($"Seed {seed}: nor does water lie on it ({Tiles.Of(ground).Name} at ({x}, {y})).");
                        }
                        grounds[ground] = grounds.GetValueOrDefault(ground) + 1;
                        if (thing != Tiles.None) things[thing] = things.GetValueOrDefault(thing) + 1;
                        if ((i & 63) == 0 && ChunkGen.Tile(plan, x, y) != (ground, wall, thing)) Check.Fail($"Seed {seed}: a chunk made whole and a tile asked alone agree at ({x}, {y}).");
                    }
                }
        }
        Check.That(tiles > 20000 && walked > 2000, $"Valleys were looked at ({tiles} tiles of them in {chunks} chunks, {walked} on a middle line).");
        Check.That(things.Keys.Count(t => Tiles.Of(t).Blocks) >= 4 && things.Count >= 10, $"Things of many kinds stand in them ({things.Count} kinds).");
        Console.WriteLine($"    {tiles} tiles of valley in {chunks} chunks: " + string.Join(", ", grounds.OrderByDescending(g => g.Value).Select(g => $"{g.Value} {Tiles.Of(g.Key).Name}")));
        Console.WriteLine("    on them: " + string.Join(", ", things.OrderByDescending(t => t.Value).Select(t => $"{t.Value} {Tiles.Of(t.Key).Name}")));
    }
}
