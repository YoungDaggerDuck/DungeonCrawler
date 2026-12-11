// The biome map (decision 0047): a tile's zone and biome come from the seed and the tables alone. The bearing
// is whole numbers that go round in order; the first area is an exact disc; every other edge is moved by the
// warp, at most its tiles; sectors share a ring by the shares of their biomes, turned by the seed; borders wander
// but never jump; and a biome added to the tables from its definition alone appears where its share says. Tested
// with tables of kinds the game already has (TestTables), so the map is tested apart from the game's own ring.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Tests.Game;

public static class BiomeTests
{
    [Test]
    public static void TheBearingIsWholeNumbersAndGoesRoundInOrder()
    {
        // Axes and diagonals are exact.
        (long X, long Y, int Bearing)[] exact =
        [
            (5, 0, 0), (3, 3, 8192), (0, 5, 16384), (-3, 3, 24576), (-5, 0, 32768), (-3, -3, 40960), (0, -5, 49152), (3, -3, 57344),
        ];
        foreach ((long x, long y, int b) in exact) Check.Equal(b, Bearing.Of(x, y), $"({x}, {y}) has the bearing {b}.");

        // 100,000 points sorted by their true angle never go back, and stay within 4.1° of it; a quarter turn adds 16,384.
        var random = new Mulberry32(7);
        var points = new List<(double Angle, int Bearing)>();
        double worst = 0;
        for (int i = 0; i < 100_000; i++)
        {
            long x = random.Between(-2000, 2000), y = random.Between(-2000, 2000);
            if (x == 0 && y == 0) continue;
            double angle = Math.Atan2(y, x);
            if (angle < 0) angle += 2 * Math.PI;
            int b = Bearing.Of(x, y);
            points.Add((angle, b));
            double off = Math.Abs(angle - b * 2 * Math.PI / Bearing.Turn);
            worst = Math.Max(worst, Math.Min(off, 2 * Math.PI - off));
            if (Bearing.Of(-y, x) != ((b + Bearing.Quarter) & (Bearing.Turn - 1)))
                Check.That(false, $"A quarter turn of ({x}, {y}) adds exactly {Bearing.Quarter} to its bearing.");
            if (b is < 0 or >= Bearing.Turn) Check.That(false, $"({x}, {y})'s bearing {b} is a whole number from 0 to 65535.");
        }
        points.Sort((a, b) => a.Angle.CompareTo(b.Angle));
        for (int i = 1; i < points.Count; i++)
            if (points[i].Bearing < points[i - 1].Bearing) Check.That(false, $"The bearing never goes back as the angle goes round ({points[i - 1]} then {points[i]}).");
        Check.That(worst < 4.1 * Math.PI / 180, $"A bearing is within 4.1° of the true angle ({worst * 180 / Math.PI:0.00}°).");

        // Point goes the other way.
        for (int b = 0; b < Bearing.Turn; b += 997)
        {
            (int x, int y) = Bearing.Point(b, 300);
            int back = Bearing.Of(x, y);
            int apart = Math.Min((back - b) & (Bearing.Turn - 1), (b - back) & (Bearing.Turn - 1));
            Check.That(apart <= 2 * Bearing.UnitsPerTile(x, y), $"The tile at bearing {b} and radius 300 has that bearing again, within a tile ({back}).");
            Check.That(Math.Abs(Math.Sqrt((double)x * x + (double)y * y) - 300) <= 1, $"And is 300 tiles out ({x}, {y}).");
        }
    }

    [Test]
    public static void TheBiomeMapIsTheSeedAlone()
    {
        WorldTables tables = TestTables.FourSectors;
        BiomeMap a = new Plan(1, tables).Map, b = new Plan(1, tables).Map, other = new Plan(2, tables).Map;
        var random = new Mulberry32(3);
        int differ = 0;
        for (int i = 0; i < 20_000; i++)
        {
            int x = random.Between(-340, 340), y = random.Between(-340, 340);
            if (a.At(x, y) != b.At(x, y)) Check.That(false, $"Two plans of one seed agree on the tile ({x}, {y}).");
            if (a.At(x, y).Biome != other.At(x, y).Biome) differ++;
        }
        Check.That(new Plan(1, tables).Map.TurnOf(2) != new Plan(2, tables).Map.TurnOf(2), "Another seed turns the ring's sectors elsewhere.");
        Check.That(differ > 1000, $"So another seed puts other biomes on many tiles ({differ} of 20,000).");
    }

    // Tiles of a ring between two radii, a few tiles apart, each with its biome.
    static IEnumerable<int> RingBiomes(BiomeMap map, int inner, int outer, int stride)
    {
        for (int y = -outer; y <= outer; y += stride)
            for (int x = -outer; x <= outer; x += stride)
            {
                long far2 = (long)x * x + (long)y * y;
                if (far2 >= (long)inner * inner && far2 < (long)outer * outer) yield return map.At(x, y).Biome;
            }
    }

    [Test]
    public static void EachBiomeHoldsItsShareOfItsRing()
    {
        // Two biomes, four sectors: a half each. Shares 2 to 1 in one round: two thirds and a third, within 12%.
        foreach (int seed in new[] { 1, 42, 7 })
        {
            var plan = new Plan(seed, TestTables.FourSectors);
            int earthy = plan.Rules.IndexOf("earthy");
            int[] biomes = [.. RingBiomes(plan.Map, 140, 300, 3)];
            double share = biomes.Count(b => b == earthy) / (double)biomes.Length;
            Check.That(Math.Abs(share - 0.5) < 0.03, $"Seed {seed}: each of two biomes holds half the ring ({share:0.000}).");

            var uneven = new Plan(seed, TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Stony));
            int stony = uneven.Rules.IndexOf("stony");
            biomes = [.. RingBiomes(uneven.Map, 140, 300, 3)];
            double third = biomes.Count(b => b == stony) / (double)biomes.Length;
            Check.That(Math.Abs(third / (1 / 3.0) - 1) < 0.12, $"Seed {seed}: a biome of share 1 against 2 holds a third of the ring, within 12% ({third:0.000}).");
        }
    }

    [Test]
    public static void TheZonesAreWhole()
    {
        // The first area is exact; every other edge moves by the warp, at most WorldShape.Warp tiles. The bounds
        // come from the tables: the game's own, and the test's.
        double warp = WorldShape.Warp;
        foreach (WorldTables tables in new[] { WorldTables.Game, TestTables.FourSectors })
            foreach (int seed in new[] { 1, 42 })
            {
                var plan = new Plan(seed, tables);
                int rimInner = tables.Zones[0].Outer, rimOuter = tables.Zones[1].Outer, ringOuter = tables.Zones[2].Outer;
                int seen = 0;
                for (int y = -340; y <= 340; y += 2)
                    for (int x = -340; x <= 340; x += 2)
                    {
                        double far = Math.Sqrt((double)x * x + (double)y * y);
                        int zone = plan.Rules.Biomes[plan.Map.At(x, y).Biome].Zone;
                        seen++;
                        if (far < rimInner && zone != 0) Check.That(false, $"Seed {seed}: ({x}, {y}), inside {rimInner}, is in the first area.");
                        if (far >= rimInner && zone == 0) Check.That(false, $"Seed {seed}: ({x}, {y}), at or past {rimInner}, is never in the first area.");
                        if (far >= rimInner && far < rimOuter - warp && zone != 1) Check.That(false, $"Seed {seed}: ({x}, {y}) is in the rimstone band, at least {rimOuter - warp - rimInner} tiles thick.");
                        if (zone == 2 && (far < rimOuter - warp || far >= ringOuter + warp)) Check.That(false, $"Seed {seed}: ({x}, {y}), {far:0.0} tiles out, is in the ring only between {rimOuter - warp} and {ringOuter + warp}.");
                        if (far >= ringOuter + warp && zone != 3) Check.That(false, $"Seed {seed}: ({x}, {y}), past {ringOuter + warp}, is the great wall.");
                    }
                Check.That(seen > 100_000, "Enough of the world was looked at.");
            }
    }

    // The biomes round a circle, a bearing unit at a time over a tile or less, as tile after tile.
    static List<(int X, int Y, int Biome)> Round(BiomeMap map, double radius)
    {
        var tiles = new List<(int X, int Y, int Biome)>();
        for (int b = 0; b < Bearing.Turn; b += 16)
        {
            (int x, int y) = Bearing.Point(b, radius);
            if (tiles.Count > 0 && tiles[^1].X == x && tiles[^1].Y == y) continue;
            tiles.Add((x, y, map.At(x, y).Biome));
        }
        return tiles;
    }

    [Test]
    public static void BordersWanderButNeverJump()
    {
        double radius = (TestTables.RingInner + TestTables.RingOuter) / 2.0, reach = WorldShape.Warp + WorldShape.Wobble + 1;
        Check.Equal((double)(WorldShape.Zones[1].Outer + WorldShape.Zones[2].Outer) / 2, radius, "The test's ring is the game's.");
        foreach ((int seed, WorldTables tables) in new[] { 1, 42, 7, 2026 }.SelectMany(s => new[] { (s, TestTables.FourSectors), (s, WorldTables.Game) }))
        {
            var plan = new Plan(seed, tables);
            List<(int X, int Y, int Biome)> round = Round(plan.Map, radius);
            int changes = 0;
            for (int i = 0; i < round.Count; i++)
            {
                var (x, y, biome) = round[i];
                if (round[(i + round.Count - 1) % round.Count].Biome == biome) continue;
                changes++;
                // Within warp + wobble + 1 tiles of a border before either moved it: the turn and every quarter on.
                int bearing = Bearing.Of(x, y);
                double near = Enumerable.Range(0, 4).Min(k =>
                {
                    int apart = (bearing - plan.Map.TurnOf(2) - k * Bearing.Quarter) & (Bearing.Turn - 1);
                    return Math.Min(apart, Bearing.Turn - apart) / Bearing.UnitsPerTile(x, y);
                });
                Check.That(near <= reach, $"Seed {seed}: the biome changes at ({x}, {y}), within {reach} tiles of a border before it was moved ({near:0.0}).");
            }
            Check.Equal(4, changes, $"Seed {seed}: round the middle of the ring, the biome changes four times, at its four borders, and never back and forth.");
            if (tables != TestTables.FourSectors) continue;

            // With shares 2 to 1, no border lies where the two sectors of the larger meet.
            var uneven = new Plan(seed, TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Stony));
            round = Round(uneven.Map, radius);
            changes = 0;
            for (int i = 0; i < round.Count; i++)
                if (round[(i + round.Count - 1) % round.Count].Biome != round[i].Biome) changes++;
            Check.Equal(2, changes, $"Seed {seed}: with shares 2 to 1, the biome changes twice round the ring, not where its two sectors of one biome meet.");
            (int mx, int my) = Bearing.Point(uneven.Map.TurnOf(2) + Bearing.Turn / 3, radius);
            BiomeAt meet = uneven.Map.At(mx, my);
            Check.That(meet.Weight == 0 && meet.Other == meet.Biome, $"Seed {seed}: and no blend: where one biome's two sectors meet ({mx}, {my}) there is no other biome near.");
        }
    }

    [Test]
    public static void ATestBiomeFromTheTableAloneAppearsWhereItsShareSays()
    {
        // A biome of stone walls over floors of rimstone ground, added to the ring from its definition alone, with a
        // share of 1 against 2: no code changed outside the table.
        WorldTables tables = TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Slate);
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed, tables);
            int slate = plan.Rules.IndexOf("slate-test");
            Check.That(slate >= 0, "The test biome is in the plan's tables.");
            int[] biomes = [.. RingBiomes(plan.Map, 140, 300, 3)];
            double share = biomes.Count(b => b == slate) / (double)biomes.Length;
            Check.That(Math.Abs(share / (1 / 3.0) - 1) < 0.12, $"Seed {seed}: it holds a third of the ring, within 12% ({share:0.000}).");

            // Its chunks hold its tiles: open floors of rimstone ground, walls of stone, and nothing of the other biome.
            (int x, int y) = plan.Map.MiddleOf(slate);
            Check.Equal(slate, plan.Map.At(x, y).Biome, $"Seed {seed}: its middle ({x}, {y}) is in it.");
            int floors = 0, walls = 0;
            for (int cy = Num.FloorDiv(y, Chunk.Size) - 1; cy <= Num.FloorDiv(y, Chunk.Size) + 1; cy++)
                for (int cx = Num.FloorDiv(x, Chunk.Size) - 1; cx <= Num.FloorDiv(x, Chunk.Size) + 1; cx++)
                {
                    Chunk chunk = ChunkGen.Make(plan, cx, cy);
                    for (int i = 0; i < Chunk.Area; i++)
                    {
                        ushort ground = chunk.Tiles(TileLayer.Ground)[i], wall = chunk.Tiles(TileLayer.Wall)[i];
                        if (wall == Tiles.None && ground == Tiles.RimstoneGround) floors++;
                        if (wall == Tiles.StoneWall) walls++;
                        if (wall == Tiles.EarthWall) Check.That(false, $"Seed {seed}: no earth wall of the other biome stands round the middle of the test biome.");
                    }
                }
            Check.That(floors > 100 && walls > 100, $"Seed {seed}: round its middle are its open floors of rimstone ground ({floors}) and its stone walls ({walls}).");
        }
        Check.Equal(-1, new Plan(1).Rules.IndexOf("slate-test"), "With the game's own tables it is nowhere.");
    }
}
