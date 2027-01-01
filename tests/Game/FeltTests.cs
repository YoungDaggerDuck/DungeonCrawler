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
        int asked = 0;
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            for (int b = 0; b < plan.Rules.Biomes.Count; b++)
            {
                if (!plan.Rules.Biomes[b].Stands) continue; // a band of rock, or the sea past its shallows: no one stands there
                if (plan.Rules.Biomes[b] is { Flat: true, Felt: null }) continue; // (an isle's own shallows: what is felt there are the sea's)
                // Where a place lies over the middle, great or small, or a mass of harder rock is near it, the nearest of its other middles that has none.
                List<(int X, int Y)> free = [.. plan.Map.MiddlesOf(b).SelectMany(m => Round(m, b, plan)).Where(m => plan.PlacedIn(m.X - 12, m.Y - 12, m.X + 12, m.Y + 12).Count() == 0 && !new[] { (0, 0), (-16, 0), (16, 0), (0, -16), (0, 16) }.Any(o => GenTests.InAVale(plan, m.X + o.Item1, m.Y + o.Item2))).Where(m => plan.Landmarks.Everywhere().All(l => m.X < l.X - 10 || m.X >= l.X + l.Width + 10 || m.Y < l.Y - 10 || m.Y >= l.Y + l.Height + 10) && plan.PlacedIn(m.X - 9, m.Y - 9, m.X + 9, m.Y + 9).Count == 0 && !plan.Masses!.Touches(m.X - 9, m.Y - 9, m.X + 9, m.Y + 9, 0))];
                if (free.Count == 0) continue;
                asked++;
                (int x, int y) = free[0];
                (_, _, Felt felt) = Made(plan, [ChunkOf((x, y))]);
                string name = plan.Rules.Biomes[b].Kind.Name;
                if (plan.Rules.Biomes[b].Felt != null) Check.Equal(b, felt.Strongest(x, y), $"Seed {seed}: {name} is felt from its tiles at its middle ({x}, {y})."); // (an isle of the meadows' own grass is felt by the map alone)
                Check.Equal(b, felt.At(x, y), $"Seed {seed}: and is the biome felt there.");
            }
        }
        Check.That(asked >= 4 * Seeds.Length, $"Most middles were asked of (a place lies over some): the hollows', each land's, the strand's and the shallows' ({asked}).");
    }

    // A middle and places farther and farther round it, eight ways, of the same biome of the map: one of them lies clear of what else is there.
    static IEnumerable<(int X, int Y)> Round((int X, int Y) middle, int biome, Plan plan)
    {
        yield return middle;
        for (int far = 24; far <= 288; far += 24)
            foreach ((int dx, int dy) in new[] { (1, 0), (0, 1), (-1, 0), (0, -1), (1, 1), (-1, 1), (-1, -1), (1, -1) })
                if (plan.Map.At(middle.X + dx * far, middle.Y + dy * far) is var at && at.Biome == biome && !at.Strewn && at.Coast == 0) yield return (middle.X + dx * far, middle.Y + dy * far);
    }

    [Test]
    public static void ABandIsFeltFromItsOwnChunk()
    {
        foreach (int seed in Seeds)
        {
            var plan = new Plan(seed);
            int rimstone = plan.Rules.IndexOf("rimstone");
            // The chunks of the rimstone band, with what lies round them.
            var wanted = new List<(int, int)>();
            for (int cy = -9; cy <= 9; cy++)
                for (int cx = -9; cx <= 9; cx++)
                {
                    long far2 = (long)(cx * 16 + 8) * (cx * 16 + 8) + (long)(cy * 16 + 8) * (cy * 16 + 8);
                    if (far2 >= 80 * 80 && far2 <= 136 * 136) wanted.Add((cx, cy));
                }
            (World world, _, Felt felt) = Made(plan, wanted);

            int bands = 0;
            foreach (Chunk chunk in world.Chunks)
            {
                (int x, int y) = (chunk.TileX + 8, chunk.TileY + 8);
                if (Walls(chunk, Tiles.RimstoneWall) * 2 >= Chunk.Area && plan.Map.At(x, y).Biome == rimstone) // (a mass of rimstone is no band, and is felt as what it is: decision 0182)
                {
                    bands++;
                    Check.Equal(rimstone, felt.At(x, y), $"Seed {seed}: chunk ({chunk.Cx}, {chunk.Cy}), at least half rimstone wall, is felt as the band.");
                }
            }
            Check.That(bands > 40, $"Seed {seed}: chunks of the band were looked at ({bands}).");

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

    // The biome of places each natural place is felt as (decision 0073): a glade is a small meadow.
    static readonly Dictionary<string, string> FeltAs = new()
    {
        ["glade"] = "meadow", ["meadow"] = "meadow", ["grove"] = "grove", ["skywell"] = "skywell", ["pond"] = "pond", ["beach"] = "beach", ["forest"] = "forest", ["blushgrove"] = "blushgrove",
        ["amberhollow"] = "amberhollow",
        ["silverlea"] = "silverlea", ["warmwater"] = "warmwater",
    };

    // Of the tiles in such rock that are felt as a place, how many there were, and how many of them as another than their own.
    [ThreadStatic] static int Around, Strange;

    // What a place is felt as whose rock that is (Girdle.cs): a structure's, or a valley's, which is felt as a meadow.
    static string FeltInside(Plan plan, GirdleRule girdle)
    {
        foreach (var structure in plan.Structures.All)
            if (structure.Girdle == girdle) return FeltAs.GetValueOrDefault(structure.Kind.Name, structure.Kind.Name);
        return "meadow";
    }

    // What is felt on and round the natural places of a seed within a square of the start: how many tiles of a place
    // with footing were asked of, how many round them off every place, and a sentence for each that was felt wrong; and
    // the least score of each place's line on its own tiles, so the lines' AtLeast can be seen against it.
    static (int Of, int Off, List<string> Wrong) FeltRound(int seed, int half, Dictionary<string, int>? least = null)
    {
        var plan = new Plan(seed);
        List<Laid> places = [.. plan.PlacedIn(-half, -half, half - 1, half - 1).Where(l => FeltAs.ContainsKey(plan.Structures.All[l.Kind].Kind.Name))];
        var wanted = new HashSet<(int, int)>();
        var ofPlaces = new HashSet<(int, int)>();
        // (The sites, decision 0213, are no biomes of their own: a clearing with hives in it is a meadow to whoever stands there, a geode the deep rock. Nothing is asked about them, nor round them.)
        var bySites = new HashSet<(int, int)>();
        foreach (Laid l in plan.PlacedIn(-half, -half, half - 1, half - 1).Where(l => l.Small))
            for (int y = l.Y - 9; y < l.Y + l.Height + 9; y++)
                for (int x = l.X - 9; x < l.X + l.Width + 9; x++) bySites.Add((x, y));
        foreach (Laid l in places)
        {
            for (int y = l.Y - 8; y < l.Y + l.Height + 8; y += 8)
                for (int x = l.X - 8; x < l.X + l.Width + 8; x += 8)
                    wanted.Add(ChunkOf((x, y)));
            for (int y = 0; y < l.Height; y++)
                for (int x = 0; x < l.Width; x++)
                    if (l.Rows[y][x] != Letters.Keep) ofPlaces.Add((l.X + x, l.Y + y));
        }
        (World world, _, Felt felt) = Made(plan, wanted);
        int of = 0, off = 0;
        var wrong = new List<string>();
        foreach (Laid l in places)
        {
            string name = plan.Structures.All[l.Kind].Kind.Name;
            int expected = plan.Rules.IndexOf(FeltAs[name]);
            for (int y = l.Y - 8; y < l.Y + l.Height + 8; y++)
                for (int x = l.X - 8; x < l.X + l.Width + 8; x++)
                {
                    int at = felt.At(x, y);
                    ushort ground = world.GetTile(TileLayer.Ground, x, y);
                    string Why(string what)
                    {
                        string counts = string.Join(", ", plan.Rules.Biomes[expected].Kind.Felt!.Counts.Select(c => $"{c.Tile} {felt.Counted(expected, x, y, Tiles.Named(c.Tile)!.Id)}"));
                        return $"seed {seed}: ({x}, {y}) {what} {name} at ({l.X}, {l.Y}), on {Tiles.Of(ground).Name}, is felt as {(at >= 0 ? plan.Rules.Biomes[at].Kind.Name : "nothing")}; {FeltAs[name]}'s counts within reach: {counts}";
                    }
                    if (ofPlaces.Contains((x, y)))
                    {
                        if (!l.Covers(x, y)) continue; // another place's, asked of with its own
                        if (Tiles.NoFooting(ground) || world.GetTile(TileLayer.Wall, x, y) != Tiles.None ||
                            Tiles.Of(world.GetTile(TileLayer.Object, x, y)).Blocks) continue;
                        of++;
                        if (at != expected) wrong.Add(Why("of the"));
                        if (least != null)
                        {
                            int score = felt.Score(expected, x, y);
                            least[FeltAs[name]] = Math.Min(least.GetValueOrDefault(FeltAs[name], int.MaxValue), score);
                        }
                    }
                    else
                    {
                        // (A valley is the ground of a place without being one that was laid: open grass under the sky is felt as a meadow wherever it lies, and sand as a skywell. Decision 0165; ValeTests holds how.)
                        if (GenTests.InAVale(plan, x, y) || bySites.Contains((x, y))) continue;
                        // (So is a mass of harder rock, which is felt from its rock wherever one stands on its ground: decision 0182.)
                        if (plan.Masses!.At(x, y) != null) continue;
                        // (Round some places lies rock of their own, with their grass before it, open to the sky as they are: who stands there is at that place already and may feel it. Another is felt there only where two lie side by side, or where a
                        // grove's grass lies farther from its petals than one feels them: AroundPlaces counts how rarely. Decision 0202.)
                        if (at >= 0 && plan.Rules.Biomes[at].OfPlaces && Girdles.At(plan, x, y) is { } round)
                        {
                            Around++;
                            if (plan.Rules.Biomes[at].Kind.Name != FeltInside(plan, round.Rule)) Strange++;
                            continue;
                        }
                        off++;
                        // (The borderland is felt from its basalt, and is no place that was laid: decision 0173.)
                        if (at >= 0 && plan.Rules.Biomes[at].OfPlaces && plan.Rules.Biomes[at].Kind.Name != "stillfire") wrong.Add(Why("off every place, beside the"));
                    }
                }
        }
        return (of, off, wrong);
    }

    [Test]
    public static void APlaceIsFeltOnItsOwnGroundAndNowhereElse()
    {
        // Every tile of a natural place that feet stand on is felt as its place, and no tile off every place is felt as
        // one, round every place of the first area and the ring beyond it.
        foreach (int seed in Seeds)
        {
            (int of, int off, List<string> wrong) = FeltRound(seed, 1024);
            Console.WriteLine($"    seed {seed}: {of} tiles of places stood on, {off} round them; {wrong.Count} felt wrong");
            foreach (string why in wrong.Take(8)) Console.WriteLine($"      {why}");
            Check.That(of > 2000, $"Seed {seed} holds places to feel ({of} tiles of them).");
            Check.That(wrong.Count == 0, $"Seed {seed}: every place is felt on its own ground and nowhere else ({wrong.Count} tiles felt wrong).");
        }

        // A field of sky grass made by hand is felt as a meadow: it is the tiles that say, not where a place was laid.
        // Grass alone, with no sky over any of it, is no meadow; sky grass with petalfall in it is a grove.
        var rows = new string[24];
        for (int y = 0; y < rows.Length; y++)
            rows[y] = y < 4 || y >= 20 ? new string('.', 42) : "...." + new string('"', 3) + new string('^', 12) + new string('"', 3) + "......" + new string('^', 6) + new string('\'', 2) + new string('^', 4) + "..";
        var play = new Play(new TextMap(rows));
        Felt field = play.Session.Felt;
        BiomeRules rules = play.Session.Rules;
        Check.Equal(rules.IndexOf("meadow"), field.At(12, 12), "A field of sky grass is felt as a meadow.");
        Check.Equal(rules.IndexOf("meadow"), field.At(5, 12), "So is the grass at its fringe.");
        Check.That(field.At(2, 12) < 0 || !rules.Biomes[field.At(2, 12)].OfPlaces, "The earth beside it is no place.");
        Check.Equal(rules.IndexOf("grove"), field.At(31, 12), "Sky grass with petalfall in it is a grove.");
        for (int y = 4; y < 20; y++)
            for (int x = 7; x < 19; x++)
                play.World.SetTile(TileLayer.Ground, x, y, Tiles.Grass);
        Check.That(field.At(12, 12) != rules.IndexOf("meadow"), "Grass with no sky over any of it is no meadow.");
    }

    [Test]
    public static void FeltRoundThePlacesOfThirtySeeds()
    {
        // The probe the felt lines' AtLeast were set from: over 30 seeds, how many tiles of a place are felt as another
        // place, or as none, each with its reason; and how many off every place are felt as one.
        int of = 0, off = 0;
        (Around, Strange) = (0, 0);
        var wrong = new List<string>();
        var least = new Dictionary<string, int>();
        for (int seed = 100; seed < 130; seed++)
        {
            (int o, int f, List<string> w) = FeltRound(seed, 512, least);
            (of, off) = (of + o, off + f);
            wrong.AddRange(w);
        }
        Console.WriteLine($"    30 seeds: {of} tiles of places stood on, {off} round them; {wrong.Count} felt wrong; {Around} in the rock round them felt as a place, {Strange} of them as another's");
        Check.That(Around > 10_000 && Strange * 100 < Around, $"In the rock round a place that place is felt, hardly ever another ({Strange} of {Around}).");
        foreach (string why in wrong.Take(20)) Console.WriteLine($"      {why}");
        var rules = new Plan(1).Rules;
        Console.WriteLine("    the least score of each line on its own place's tiles, against its AtLeast: " +
            string.Join(", ", least.Select(l => $"{l.Key} {l.Value} ({rules.Biomes[rules.IndexOf(l.Key)].Kind.Felt!.AtLeast})")));
        Check.That(wrong.Count == 0, $"Over 30 seeds no tile of a place is felt as another, or as none, and none off them as one ({wrong.Count}).");
    }
}
