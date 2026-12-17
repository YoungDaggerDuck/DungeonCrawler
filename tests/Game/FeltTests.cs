// The biome felt at a place (decision 0060): counted from the tiles round it by each biome's felt line, the bands from
// their own chunk first, the highest rank then the strongest then the first in the table winning, and the map where
// nothing is felt. A place built over is felt as what it holds now.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class FeltTests
{
    static readonly int[] Seeds = [1, 42, 7];

    // A world of a plan's chunks, each wanted one with the eight round it, with its census and what is felt in it.
    static (World World, Census Census, Felt Felt) Made(Plan plan, IEnumerable<(int Cx, int Cy)> wanted)
    {
        var world = new World(plan.Seed);
        foreach ((int cx, int cy) in wanted)
            for (int j = cy - 1; j <= cy + 1; j++)
                for (int i = cx - 1; i <= cx + 1; i++)
                    if (world.GetChunk(i, j) == null) world.AddChunk(ChunkGen.Make(plan, i, j));
        var census = new Census(world);
        return (world, census, new Felt(census, plan.Rules, plan));
    }

    static (int Cx, int Cy) ChunkOf((int X, int Y) tile) => (Num.FloorDiv(tile.X, Chunk.Size), Num.FloorDiv(tile.Y, Chunk.Size));

    // How many of a wall a chunk holds, counted afresh from its tiles.
    static int Walls(Chunk chunk, ushort wall) => chunk.Tiles(TileLayer.Wall).Count(t => t == wall);

    [Test]
    public static void EachBiomeIsFeltAtItsMiddle()
    {
        // (This alone would still pass if the felt biome always fell back to the map: it asks Strongest too, and the
        // tests of a band and of a place built over are what fail then.)
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            for (int b = 0; b < plan.Rules.Biomes.Count; b++)
            {
                if (plan.Rules.Biomes[b].Open == null) continue;
                (int x, int y) = plan.Map.MiddleOf(b);
                (_, _, Felt felt) = Made(plan, [ChunkOf((x, y))]);
                string name = plan.Rules.Biomes[b].Kind.Name;
                Check.Equal(b, felt.Strongest(x, y), $"Seed {seed}: {name} is felt from its tiles at its middle ({x}, {y}).");
                Check.Equal(b, felt.At(x, y), $"Seed {seed}: and is the biome felt there.");
            }
        }
    }

    [Test]
    public static void ABandIsFeltFromItsOwnChunk()
    {
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            int rimstone = plan.Rules.IndexOf("rimstone"), greatWall = plan.Rules.IndexOf("great-wall");
            // The chunks of the rimstone band, and of the great wall's face along a few bearings, with what lies round them.
            var wanted = new List<(int, int)>();
            for (int cy = -9; cy <= 9; cy++)
                for (int cx = -9; cx <= 9; cx++)
                {
                    long far2 = (long)(cx * 16 + 8) * (cx * 16 + 8) + (long)(cy * 16 + 8) * (cy * 16 + 8);
                    if (far2 >= 80 * 80 && far2 <= 136 * 136) wanted.Add((cx, cy));
                }
            for (int bearing = 0; bearing < 8; bearing++)
                for (int r = 304; r <= 368; r += 16)
                    wanted.Add(ChunkOf(((int)Math.Round(r * Math.Cos(bearing * Math.PI / 4)), (int)Math.Round(r * Math.Sin(bearing * Math.PI / 4)))));
            (World world, _, Felt felt) = Made(plan, wanted);

            int bands = 0, walls = 0;
            foreach (Chunk chunk in world.Chunks)
            {
                (int x, int y) = (chunk.TileX + 8, chunk.TileY + 8);
                if (Walls(chunk, Tiles.RimstoneWall) * 2 >= Chunk.Area)
                {
                    bands++;
                    Check.Equal(rimstone, felt.At(x, y), $"Seed {seed}: chunk ({chunk.Cx}, {chunk.Cy}), at least half rimstone wall, is felt as the band.");
                }
                if (Walls(chunk, Tiles.DeeprockWall) * 2 >= Chunk.Area)
                {
                    walls++;
                    Check.Equal(greatWall, felt.At(x, y), $"Seed {seed}: chunk ({chunk.Cx}, {chunk.Cy}), at least half deeprock, is felt as the great wall.");
                }
            }
            Check.That(bands > 40 && walls > 8, $"Seed {seed}: chunks of the band ({bands}) and of the great wall ({walls}) were looked at.");

            // Round the band's middle: every place whose chunk is mostly band rock is felt as the band.
            int mostly = 0;
            for (int i = 0; i < 120; i++)
            {
                double angle = i * Math.PI * 2 / 120;
                (int x, int y) = ((int)Math.Round(106 * Math.Cos(angle)), (int)Math.Round(106 * Math.Sin(angle)));
                Chunk chunk = world.ChunkAt(x, y)!;
                if (Walls(chunk, Tiles.RimstoneWall) * 2 < Chunk.Area) continue;
                mostly++;
                Check.Equal(rimstone, felt.At(x, y), $"Seed {seed}: ({x}, {y}) in the band is felt as rimstone.");
            }
            Console.WriteLine($"  felt: seed {seed}: {mostly} of 120 places round the band's middle are in chunks mostly of band rock, each felt as rimstone");
            Check.That(mostly >= 30, $"Seed {seed}: most places round the band's middle are in chunks mostly of band rock ({mostly}).");
        }
    }

    [Test]
    public static void WhereNothingIsFeltTheMapDecides()
    {
        // Tables in which only the stony biome of the ring is ever felt: the earthy one is the map's wherever nothing is.
        BiomeKind stony = TestTables.Stony with { Felt = new() { Counts = [("stone-wall", 1), ("stone-ground", 1)], AtLeast = 900, Rank = 1 } };
        WorldTables tables = TestTables.Ringed(2, TestTables.Earthy, stony);
        tables = tables with { Biomes = [.. tables.Biomes.Select(b => b.Name == "stony" ? b : b with { Felt = null })] };
        var plan = new Plan(1, tables);
        int earthy = plan.Rules.IndexOf("earthy"), stonyAt = plan.Rules.IndexOf("stony");
        (int ex, int ey) = plan.Map.MiddleOf(earthy);
        (int sx, int sy) = plan.Map.MiddleOf(stonyAt);
        (_, _, Felt felt) = Made(plan, [ChunkOf((ex, ey)), ChunkOf((sx, sy))]);
        Check.Equal(-1, felt.Strongest(ex, ey), "Nothing is felt in a biome no felt line counts.");
        Check.Equal(earthy, felt.At(ex, ey), "There the map decides: the earthy biome.");
        Check.Equal(stonyAt, felt.Strongest(sx, sy), "The stony biome is felt from its tiles.");

        // A world made by hand, with no plan: where nothing is felt, nothing says.
        var play = new Play(new TextMap("....", ".@..", "...."));
        Check.Equal(-1, play.Session.Felt.At(1, 1), "In a world made by hand where nothing is felt, the felt biome is none.");
        Check.Equal(-1, play.Session.Felt.At(500, 500), "Nor is it where there is no world.");
    }

    [Test]
    public static void TheFeltMapOfThreeSeeds()
    {
        // The review's probe, kept: how the chunks of each map biome are felt, within 23 chunks of the centre.
        const int reach = 23;
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            var wanted = new List<(int, int)>();
            for (int cy = -reach + 1; cy <= reach - 1; cy++)
                for (int cx = -reach + 1; cx <= reach - 1; cx++)
                    wanted.Add((cx, cy));
            (World world, _, Felt felt) = Made(plan, wanted);
            int biomes = plan.Rules.Biomes.Count;
            // For each map biome, how its chunks (inside the outer ring, which has all its neighbours) are felt; the last column is none.
            var table = new int[biomes, biomes + 1];
            foreach ((int cx, int cy) in wanted)
            {
                (int x, int y) = (cx * Chunk.Size + 8, cy * Chunk.Size + 8);
                int map = plan.Map.At(x, y).Biome, strongest = felt.Strongest(x, y);
                table[map, strongest < 0 ? biomes : strongest]++;
            }
            Console.WriteLine($"  felt: seed {seed}, chunks by the map's biome (rows) and the biome felt (columns: {string.Join(", ", plan.Rules.Biomes.Select(b => b.Kind.Name))}, none):");
            for (int map = 0; map < biomes; map++)
            {
                int[] row = [.. Enumerable.Range(0, biomes + 1).Select(f => table[map, f])];
                Console.WriteLine($"    {plan.Rules.Biomes[map].Kind.Name,-12} {string.Join(" ", row.Select(n => n.ToString(System.Globalization.CultureInfo.InvariantCulture).PadLeft(5)))}");
                if (plan.Rules.Biomes[map].Open == null || row.Sum() == 0) continue;
                Check.That(row[map] * 2 > row.Sum(), $"Seed {seed}: more than half of {plan.Rules.Biomes[map].Kind.Name}'s chunks are felt as itself ({row[map]} of {row.Sum()}).");
            }
            Check.That(world.ChunkCount > 2000, "The whole world within the reach is made.");
        }
    }

    [Test]
    public static void APlaceBuiltOverIsFeltAsWhatItHoldsNow()
    {
        var plan = new Plan(1);
        int hollows = plan.Rules.IndexOf("hollows"), mossdeep = plan.Rules.IndexOf("mossdeep");
        (int x, int y) = (40, 8);
        (World world, _, Felt felt) = Made(plan, [ChunkOf((x, y))]);
        Check.Equal(hollows, felt.Strongest(x, y), "A place in the first area is felt as the hollows.");
        int hollowsBefore = felt.Score(hollows, x, y);

        // Mossrock and loam laid over it, a tile at a time through the world's one door, until mossdeep is felt.
        (int cx, int cy) = ChunkOf((x, y));
        var was = new List<(TileLayer Layer, int X, int Y, ushort Tile)>();
        bool came = false;
        for (int ty = (cy - 1) * Chunk.Size; ty < (cy + 2) * Chunk.Size && !came; ty++)
            for (int tx = (cx - 1) * Chunk.Size; tx < (cx + 2) * Chunk.Size && !came; tx++)
            {
                bool wall = world.IsWall(tx, ty);
                was.Add((TileLayer.Ground, tx, ty, world.GetTile(TileLayer.Ground, tx, ty)));
                world.SetTile(TileLayer.Ground, tx, ty, Tiles.Loam);
                if (wall)
                {
                    was.Add((TileLayer.Wall, tx, ty, world.GetTile(TileLayer.Wall, tx, ty)));
                    world.SetTile(TileLayer.Wall, tx, ty, Tiles.MossrockWall);
                }
                int score = felt.Score(mossdeep, x, y);
                came = score >= 480;
                Check.Equal(came ? mossdeep : hollows, felt.Strongest(x, y),
                    $"At a score of {score} of 480, {(came ? "mossdeep is felt, its rank over the hollows'" : "it is still the hollows")}.");
            }
        Check.That(came, "Laying mossrock and loam over the first area makes it feel like mossdeep.");

        // Dug away and put back as it was, it is the hollows again.
        for (int i = was.Count - 1; i >= 0; i--) world.SetTile(was[i].Layer, was[i].X, was[i].Y, was[i].Tile);
        Check.Equal(hollows, felt.Strongest(x, y), "Put back as it was, it is the hollows again.");
        Check.Equal(hollowsBefore, felt.Score(hollows, x, y), "With the score it had.");
        Check.Equal(0, felt.Score(mossdeep, x, y), "And nothing of mossdeep is left.");
    }

    [Test]
    public static void RankThenStrengthThenTableOrderDecide()
    {
        FeltRule earthRule = new() { Counts = [("earth-ground", 1)], AtLeast = 100, Rank = 1 };
        BiomeKind earthy = TestTables.Earthy with { Felt = earthRule };
        BiomeKind twin = TestTables.Earthy with { Name = "twin", Title = "Twin", Felt = earthRule };
        BiomeKind stony = TestTables.Stony with { Felt = new() { Counts = [("stone-ground", 1)], AtLeast = 200, Rank = 1 } };
        BiomeKind torchy = TestTables.Slate with { Felt = new() { Counts = [("torch", 1)], AtLeast = 1, Rank = 2, Over = FeltOver.Own } };
        WorldTables tables = TestTables.Ringed(1, earthy, stony, twin, torchy);
        tables = tables with { Biomes = [.. tables.Biomes.Select(b => b.Zone == "ring" ? b : b with { Felt = null })] };

        // Nine chunks: 150 tiles of earth ground and 250 of stone ground, the rest rimstone, which nothing here counts.
        var rows = new string[48];
        for (int y = 0; y < 48; y++)
            rows[y] = new string([.. Enumerable.Range(0, 48).Select(x => y * 48 + x < 150 ? '.' : y * 48 + x < 400 ? ',' : '%')]);
        var play = new Play(new TextMap(rows), tables: tables);
        Felt felt = play.Session.Felt;
        BiomeRules rules = play.Session.Rules;
        int earthyAt = rules.IndexOf("earthy"), stonyAt = rules.IndexOf("stony"), torchyAt = rules.IndexOf("slate-test");
        Check.Equal(150, felt.Score(earthyAt, 24, 24), "Earth ground scores 150 over the 3 × 3.");
        Check.Equal(250, felt.Score(stonyAt, 24, 24), "Stone ground scores 250.");
        Check.Equal(earthyAt, felt.At(24, 24),
            "Of two felt at one rank, the stronger against what it needs wins (150 of 100 over 250 of 200), and of two alike, the first in the table.");

        play.World.SetTile(TileLayer.Object, 24, 8, Tiles.Torch);
        Check.Equal(earthyAt, felt.At(24, 24), "A torch in a chunk beside the place is not in what an Own rule counts.");
        Check.Equal(torchyAt, felt.At(24, 8), "In the torch's own chunk, where the earthy biome is felt too, the higher rank wins over the stronger.");
        play.World.SetTile(TileLayer.Object, 24, 24, Tiles.Torch);
        Check.Equal(torchyAt, felt.At(24, 24), "And so at the middle once a torch is in its chunk.");

        play.World.SetTile(TileLayer.Object, 24, 24, Tiles.None);
        for (int i = 0; i < 60; i++) play.World.SetTile(TileLayer.Ground, i % 48, 47 - i / 48, Tiles.StoneGround);
        Check.Equal(stonyAt, felt.At(24, 24), "With stone ground at 310 of 200 against earth at 150 of 100, the stony biome is the stronger.");
        for (int i = 0; i < 96; i++) play.World.SetTile(TileLayer.Ground, i % 48, i / 48, Tiles.RimstoneGround);
        Check.Equal(54, felt.Score(earthyAt, 24, 24), "Earth ground is down to 54.");
        Check.Equal(stonyAt, felt.At(24, 24), "With earth under 100, only the stony biome is felt.");
        for (int i = 0; i < 48 * 8; i++) play.World.SetTile(TileLayer.Ground, i % 48, 2 + i / 48, Tiles.RimstoneGround);
        Check.Equal(-1, felt.At(24, 24), "With neither felt and no plan, none is.");
    }
}
