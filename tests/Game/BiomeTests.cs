// The biome map (decision 0047): a tile's zone and biome come from the seed and the tables alone. The bearing
// is whole numbers that go round in order; the first area is an exact disc; every other edge is moved by the
// warp, at most its tiles; sectors share a ring by the shares of their biomes, turned by the seed; borders wander
// but never jump; and a biome added to the tables from its definition alone appears where its share says. Tested
// with tables of kinds the game already has (TestTables), so the map is tested apart from the game's own ring.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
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
        // Far out, just short of a whole turn, it is still under 65536 (the review of milestone 12, N1).
        foreach ((long x, long y) in new (long, long)[] { (8193, -1), (100000, -1), (20000, -2), (2_000_000_000, -1) })
            Check.That(Bearing.Of(x, y) is >= 0 and < Bearing.Turn, $"({x}, {y})'s bearing is a whole number from 0 to 65535 ({Bearing.Of(x, y)}).");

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
        // come from the tables: the game's own, whose last zone is its island and has no end (decision 0160), and the
        // test's, a ring and a wall past it.
        double warp = WorldShape.Warp;
        foreach (WorldTables tables in new[] { WorldTables.Game, TestTables.FourSectors })
            foreach (int seed in new[] { 1, 42 })
            {
                var plan = new Plan(seed, tables);
                bool island = tables.Zones[2].Island != null;
                int rimInner = tables.Zones[0].Outer, rimOuter = tables.Zones[1].Outer, ringOuter = island ? 1_000_000 : tables.Zones[2].Outer;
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
    public static void TheNearestTileOfABiomeIsFoundToWithinAFewTiles()
    {
        // /find of a biome (BiomeMap.NearestOf) looks four tiles apart far out, and on until no further square can
        // hold a nearer tile: against every tile of the map looked at one by one, what it finds from the start is
        // the nearest, or within the gap it looked with (the review of milestone 12, N10: it stopped at the first
        // square that held one, and named a tile 116.7 away where the nearest was 110).
        int exact = 0, cases = 0;
        double worst = 0;
        for (int seed = 1; seed <= 30; seed++)
        {
            var plan = new Plan(seed);
            foreach (string name in new[] { "mossdeep", "cinderways" })
            {
                int biome = plan.Rules.IndexOf(name);
                (int X, int Y)? found = plan.Map.NearestOf(biome, 0, 0, Commands.FindsBiomesWithin);
                Check.That(found is { } f && plan.Map.At(f.X, f.Y).Biome == biome, $"Seed {seed}: /find {name} names a tile of it.");
                long far = (long)found!.Value.X * found.Value.X + (long)found.Value.Y * found.Value.Y;
                // Every tile no further than that, but for the first area and the band, where the ring never is.
                long nearest = far;
                int reach = (int)Math.Ceiling(Math.Sqrt(far));
                for (int y = -reach; y <= reach; y++)
                    for (int x = -reach; x <= reach; x++)
                    {
                        long f2 = (long)x * x + (long)y * y;
                        if (f2 >= nearest || f2 < 100L * 100 || plan.Map.At(x, y).Biome != biome) continue;
                        nearest = f2;
                    }
                double off = Math.Sqrt(far) - Math.Sqrt(nearest);
                worst = Math.Max(worst, off);
                cases++;
                if (off == 0) exact++;
                if (off > BiomeMap.Stride(reach)) Check.Fail($"Seed {seed}: /find {name} names a tile {Math.Sqrt(far):0.0} away, where the nearest is {Math.Sqrt(nearest):0.0}.");
            }
        }
        Console.WriteLine($"  /find of a biome: the nearest in {exact} of {cases}, {worst:0.00} tiles further at worst");
    }

    [Test]
    public static void ABearingTurnsByUnitsPerTileAcrossATile()
    {
        // The slope of the bearing (decision 0047): a step of tiles square to the radius turns the bearing by
        // UnitsPerTile a tile, at an axis, a diagonal and between, so that a wobble and a blend are their tiles all round.
        // Measured at a large scale, where the bearing's whole numbers are fine enough.
        for (int k = 0; k < 64; k++)
        {
            double angle = k * Math.PI / 32 + 0.01, r = 200;
            double x = r * Math.Cos(angle), y = r * Math.Sin(angle), tx = -Math.Sin(angle), ty = Math.Cos(angle);
            const double scale = 1000, step = 2;
            long ax = (long)Math.Round(x * scale), ay = (long)Math.Round(y * scale);
            long bx = (long)Math.Round((x + tx * step) * scale), by = (long)Math.Round((y + ty * step) * scale);
            double turned = ((Bearing.Of(bx, by) - Bearing.Of(ax, ay)) & (Bearing.Turn - 1)) / step, said = Bearing.UnitsPerTile(x, y);
            Check.That(Math.Abs(turned - said) <= 0.03 * said, $"At {angle * 180 / Math.PI:0}°, a tile across turns the bearing by {turned:0.0} units, as UnitsPerTile says ({said:0.0}).");
        }
    }

    [Test]
    public static void TheBlendIsAHalfAtABorderAndReachesItsTiles()
    {
        // Eight sectors, so that the ring's borders lie at the axes and the diagonals alike, of a seed whose turn
        // puts them there.
        WorldTables tables = TestTables.Ringed(4, TestTables.Earthy, TestTables.Stony);
        Plan plan = Enumerable.Range(1, 200).Select(seed => new Plan(seed, tables))
            .First(p => Math.Min(p.Map.TurnOf(2) % Bearing.Eighth, Bearing.Eighth - p.Map.TurnOf(2) % Bearing.Eighth) < 600);
        double worstAtBorder = 0, worstStep = 0, fewest = double.MaxValue, most = 0;
        for (int k = 0; k < 8; k++)
        {
            int border = (plan.Map.TurnOf(2) + k * Bearing.Eighth) & (Bearing.Turn - 1);
            (int fx, int fy) = Bearing.Point(border, 1000);
            double angle = Math.Atan2(fy, fx);

            // Side by side across the border: each names the other, at about a half, and the cave's openness is
            // the same on both sides within what the noise moves in a tile.
            for (int r = 140; r <= 300; r += 40)
            {
                int cx = (int)Math.Round(r * Math.Cos(angle)), cy = (int)Math.Round(r * Math.Sin(angle));
                for (int j = -30; j <= 30; j++)
                    for (int i = -30; i <= 30; i++)
                        foreach ((int di, int dj) in new[] { (1, 0), (0, 1) })
                        {
                            int ax = cx + i, ay = cy + j, bx = ax + di, by = ay + dj;
                            BiomeAt a = plan.Map.At(ax, ay), b = plan.Map.At(bx, by);
                            if (a.Zone != 2 || b.Zone != 2 || a.Biome == b.Biome) continue;
                            Check.That(a.Other == b.Biome && b.Other == a.Biome, $"Across a border at ({ax}, {ay}), each tile names the other's biome.");
                            worstAtBorder = Math.Max(worstAtBorder, Math.Max(Math.Abs(a.Weight - 0.5), Math.Abs(b.Weight - 0.5)));
                            worstStep = Math.Max(worstStep, Math.Abs(Cave.Margin(plan, ax, ay, a)!.Value - Cave.Margin(plan, bx, by, b)!.Value));
                        }
            }

            // Round the ring a tile at a time, by the true angle (not the bearing), at every other radius across the
            // ring: the tiles weighted toward the other biome are about twice the blend's tiles a radius, one blend
            // on each side, at the axes and the diagonals alike. The wobble moves the border and widens or narrows
            // the band here and there; over the ring's width it comes out even.
            int weighted = 0, radii = 0;
            for (int r = 130; r <= 306; r += 2, radii++)
                for (int n = -45; n <= 45; n++)
                {
                    double at = angle + n / (double)r;
                    if (plan.Map.At((int)Math.Round(r * Math.Cos(at)), (int)Math.Round(r * Math.Sin(at))).Weight > 0) weighted++;
                }
            double band = weighted / (double)radii;
            (fewest, most) = (Math.Min(fewest, band), Math.Max(most, band));
            Check.That(Math.Abs(band - 2 * WorldShape.Blend) <= 0.3 * 2 * WorldShape.Blend,
                $"Round the border at bearing {border}, about {2 * WorldShape.Blend} tiles a radius are weighted toward the other biome ({band:0.0}).");
        }
        Check.That(worstAtBorder <= 0.15, $"Side by side across a border, the weights are a half within 0.15 ({worstAtBorder:0.000}).");
        Check.That(worstStep <= 0.15, $"And the cave's openness steps by no more than 0.15 across it ({worstStep:0.000}).");
        Console.WriteLine($"  the blend: weights at a border within {worstAtBorder:0.000} of a half, openness steps {worstStep:0.000} across it at most; " +
            $"{fewest:0.0} to {most:0.0} tiles a radius weighted round a border");
    }

    // Where the biome changes round a circle of tiles, as indices into it, once runs of a tile or two are taken
    // into the run before them: the circle's own path zig-zags over a step of a border's staircase, and a tile
    // here and there pokes over a border (the review of milestone 12, S2). A change is between runs of three or more.
    static List<int> Changes(List<(int X, int Y, int Biome)> round)
    {
        int n = round.Count, first = Enumerable.Range(0, n).FirstOrDefault(i => round[i].Biome != round[(i + n - 1) % n].Biome, -1);
        if (first < 0) return [];
        // The runs round the circle, from a change.
        var runs = new List<(int Biome, int Length, int Start)>();
        for (int k = 0; k < n; k++)
        {
            int i = (first + k) % n;
            if (runs.Count > 0 && runs[^1].Biome == round[i].Biome) runs[^1] = runs[^1] with { Length = runs[^1].Length + 1 };
            else runs.Add((round[i].Biome, 1, i));
        }
        // A run of one or two tiles is taken into the one before it, and runs of one biome that then meet are one.
        for (bool merged = true; merged && runs.Count > 1;)
        {
            merged = false;
            int short_ = runs.FindIndex(r => r.Length <= 2);
            if (short_ < 0) break;
            int before = (short_ + runs.Count - 1) % runs.Count;
            runs[before] = runs[before] with { Length = runs[before].Length + runs[short_].Length };
            runs.RemoveAt(short_);
            for (int i = 0; i < runs.Count && runs.Count > 1; i++)
            {
                int next = (i + 1) % runs.Count;
                if (runs[i].Biome != runs[next].Biome) continue;
                runs[i] = runs[i] with { Length = runs[i].Length + runs[next].Length };
                runs.RemoveAt(next);
                i--;
            }
            merged = true;
        }
        return runs.Count > 1 ? [.. runs.Select(r => r.Start)] : [];
    }

    [Test]
    public static void BordersWanderButNeverJump()
    {
        double reach = WorldShape.Warp + WorldShape.Wobble + 1;
        Check.Equal(218.0, (TestTables.RingInner + TestTables.RingOuter) / 2.0, "The test's ring is from 116 tiles to 320.");
        // A hundred seeds of the test's tables at three radii across its ring: the game's own world has no sectors (an
        // island's lands share it by a field, decision 0160; IslandTests).
        var circles = Enumerable.Range(1, 100).SelectMany(seed => new[] { 140.0, 218.0, 296.0 }.Select(r => (seed, TestTables.FourSectors, r)));
        foreach ((int seed, WorldTables tables, double radius) in circles)
        {
            var plan = new Plan(seed, tables);
            List<(int X, int Y, int Biome)> round = Round(plan.Map, radius);
            List<int> changes = Changes(round);
            foreach (int i in changes)
            {
                var (x, y, _) = round[i];
                // Within warp + wobble + 1 tiles of a border before either moved it: the turn and every quarter on.
                int bearing = Bearing.Of(x, y);
                double near = Enumerable.Range(0, 4).Min(k =>
                {
                    int apart = (bearing - plan.Map.TurnOf(2) - k * Bearing.Quarter) & (Bearing.Turn - 1);
                    return Math.Min(apart, Bearing.Turn - apart) / Bearing.UnitsPerTile(x, y);
                });
                if (near > reach) Check.Fail($"Seed {seed}: the biome changes at ({x}, {y}), more than {reach} tiles from a border before it was moved ({near:0.0}).");
            }
            if (changes.Count != 4)
                Check.Fail($"Seed {seed}, {radius} tiles out: round the ring the biome changes four times, at its four borders, and never back and forth over more than a tile or two ({changes.Count}).");
        }
        // With shares 2 to 1, no border lies where the two sectors of the larger meet.
        foreach (int seed in new[] { 1, 42, 7, 2026 })
        {
            const double radius = 218;
            var uneven = new Plan(seed, TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Stony));
            Check.Equal(2, Changes(Round(uneven.Map, radius)).Count, $"Seed {seed}: with shares 2 to 1, the biome changes twice round the ring, not where its two sectors of one biome meet.");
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

    [Test]
    public static void ABiomeOfPlacesIsNeverOnTheMap()
    {
        // A biome of no zone is felt where a place is, and nothing else (decision 0073): tables that would give one a map,
        // a way to be felt off its own ground, or a structure standing in it, are refused with a sentence.
        BiomeKind meadow = Biomes.Named("meadow")!;
        FeltRule felt = meadow.Felt!;
        WorldTables With(BiomeKind changed) => WorldTables.Game with { Biomes = [.. Biomes.All.Select(b => b.Name == "meadow" ? changed : b)] };
        StructureKind glade = Structures.All.First(k => k.Name == "glade");
        (string What, WorldTables Tables)[] wrong =
        [
            ("a biome of places with no felt line", With(meadow with { Felt = null })),
            ("a biome of places felt off its own ground", With(meadow with { Felt = felt with { Underfoot = [] } })),
            ("a biome of places with rock", With(meadow with { Wall = "earth-wall" })),
            ("a biome of places with ground", With(meadow with { Ground = "earth-ground" })),
            ("a biome of places with hollows", With(meadow with { Hollows = new() { Count = 1 } })),
            ("a biome of places with a share", With(meadow with { Share = 2 })),
            ("a biome of places with loose things", With(meadow with { Loose = [new() { Object = "loose-stones", OneIn = 9 }] })),
            ("a biome of places with open ground", With(meadow with { Open = new NoiseRule(12, 2, 0.5) })),
            ("a biome of places with pits", With(meadow with { Pits = new NoiseRule(6, 2, 0.74) })),
            ("a biome of places with a seam", With(meadow with { Seam = new NoiseRule(17, 2, 0.61) })),
            ("a biome of places with a seam's wall", With(meadow with { SeamWall = "stone-wall" })),
            ("a biome of places with a patch", With(meadow with { Patch = new NoiseRule(13, 2, 0.64) })),
            ("a biome of places with a patch's ground", With(meadow with { PatchGround = "stone-ground" })),
            ("a biome of places with a native", With(meadow with { Native = "mossback" })),
            ("a felt line near with no reach", With(meadow with { Felt = felt with { Reach = 0 } })),
            ("a felt line near with a reach past the chunks round it", With(meadow with { Felt = felt with { Reach = 16 } })),
            ("a felt line on a ground that is a wall", With(meadow with { Felt = felt with { Underfoot = ["earth-wall"] } })),
            ("a structure standing in a biome of places", WorldTables.Game with
            {
                Structures = [.. Structures.All.Select(k => k.Name == "glade" ? k with { Sites = [new() { Biome = "meadow", OneIn = 1 }] } : k)],
            }),
        ];
        foreach ((string what, WorldTables tables) in wrong)
        {
            string? said = null;
            try
            {
                _ = new Plan(1, tables);
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.StartsWith("The world's tables will not do: ", StringComparison.Ordinal) && said.EndsWith('.'), $"Tables with {what} are refused with a sentence: {said}");
        }
        Check.That(glade.Sites.All(site => Biomes.Named(site.Biome)!.Zone.Length > 0), "The game's own glade stands in a biome of the map.");

        // In the game's tables, no map, no search for a biome and no list of biomes' names holds one; /go and /find take
        // its name as the structure of that name.
        var plan = new Plan(1);
        var places = plan.Rules.Biomes.Select((b, i) => (b, i)).Where(p => p.b.OfPlaces).ToList();
        Check.Equal(24, places.Count, "The meadow, the grove, the skywell, the pond, the temple, the keepers' house, the hidden beach, the forest path, the Blushgrove, the Starwell and Amberhollow are biomes of places, and so are the silver meadow, the warm lagoon and the basalt where two lands meet, and the ten there are in the masses of harder rock, the mother lode and the blind lake among them.");
        foreach ((BiomeRule biome, int index) in places)
        {
            Check.Equal(-1, biome.Zone, $"{biome.Kind.Name} is in no zone.");
            Check.That(plan.Map.MiddlesOf(index).Count == 0 && plan.Map.NearestOf(index, 0, 0, 480) == null, $"No map holds {biome.Kind.Name}.");
            for (int y = -600; y < 600; y += 37)
                for (int x = -600; x < 600; x += 37)
                    if (plan.Map.At(x, y).Biome == index) Check.That(false, $"The map never gives {biome.Kind.Name} ({x}, {y}).");
            // (What is felt in a mass of harder rock is its rock: one goes there by the name of a room, decision 0182.)
            if (Structures.All.All(k => k.Name != biome.Kind.Name) && biome.Kind.Name != "stillfire") continue;
            Check.That(Commands.Complete($"/go {biome.Kind.Name[..^1]}", plan).Count(c => c == $"/go {biome.Kind.Name}") == 1, $"/go {biome.Kind.Name} is offered once: the structure's.");
            if (biome.Kind.Name == "stillfire") continue; // the rock of a border, which one is taken to and no list of places holds
            Check.That(Commands.Complete($"/find {biome.Kind.Name[..^1]}", plan).Count(c => c == $"/find {biome.Kind.Name}") == 1, $"/find {biome.Kind.Name} is offered once: the structure's.");
        }
        foreach (string name in new[] { "meadow", "grove", "skywell", "pond" })
        {
            GameSession session = NewGame.Start(1);
            session.Spawning.Quiet = true;
            var notes = new List<Note>();
            session.Noted += notes.Add;
            Note Command(string line)
            {
                session.Orders.Add(Order.Command(line));
                session.Step();
                return notes.Last(n => n.Kind is NoteKind.Reply or NoteKind.Refused or NoteKind.Found);
            }
            Note went = Command($"/go {name}");
            Check.That(went.Kind == NoteKind.Reply, $"/go {name} goes to the {name} that stands nearest: {went.Text}");
            int px = Num.FloorToInt(session.Player.Body.X / World.TS), py = Num.FloorToInt(session.Player.Body.Y / World.TS);
            Check.Equal(session.Rules.IndexOf(name), session.Felt.At(px, py), $"Where /go {name} stands the player, {name} is felt.");
            Note found = Command($"/find {name}");
            Check.That(found.Kind == NoteKind.Found, $"/find {name} finds the structure: {found.Text}");
        }
    }
}
