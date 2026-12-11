// Generation (engine guide §8.8; §11): the plan and its chunks are pure functions of the seed, chunks come
// out the same in any order, the golden worlds have the hashes they were pinned at, and every world keeps
// the rules a world must keep.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GenTests
{
    /// <summary>The first area reaches this many chunks each way from the centre: its disc and the rock round it.</summary>
    public const int Chunks = 7;

    static IEnumerable<(int X, int Y)> Places()
    {
        for (int cy = -Chunks; cy < Chunks; cy++)
            for (int cx = -Chunks; cx < Chunks; cx++)
                yield return (cx, cy);
    }

    /// <summary>The whole first area of a seed's world.</summary>
    public static World Whole(int seed)
    {
        var plan = new Plan(seed);
        var world = new World(seed);
        foreach ((int cx, int cy) in Places()) world.AddChunk(ChunkGen.Make(plan, cx, cy));
        return world;
    }

    // The golden worlds: every layer of the first area of each of these seeds, as one hash. They are made
    // again only on purpose, together with a rise in Plan.GenVersion: a hash that moves without one means
    // generation changed by accident. CI checks them on Linux and on Windows.
    static readonly (int Seed, ulong Hash)[] Golden =
    [
        (0, 0x20C4235189537102UL), (-1, 0xE0DAE8FA0D3DE302UL), (1, 0x32DA800E7F570702UL), (2, 0x2CA4B7586C173E02UL),
        (3, 0x6D62F9A398190402UL), (7, 0x31B88B6E15B95502UL), (42, 0x175FF09A20516A02UL), (123, 0x766552985F5B4802UL),
        (2026, 0xC889D337116D1C02UL), (31337, 0x276747A412B7C102UL), (65536, 0x133518AB851CF902UL), (int.MaxValue, 0x8C93C16DC2051002UL),
    ];

    // Two of them are kept in full (tests/Golden), a letter to a tile, so that a difference can be shown
    // tile by tile and read in a diff.
    static readonly int[] KeptInFull = [1, 42];

    [Test]
    public static void TheGoldenWorldsHaveTheHashesTheyWerePinnedAt()
    {
        Check.Equal(3, Plan.GenVersion, "These hashes are for generation version 3. If generation was changed on purpose, raise the version and pin them again.");
        var now = new List<string>();
        bool same = true;
        foreach ((int seed, ulong pinned) in Golden)
        {
            ulong hash = Whole(seed).Hash();
            now.Add($"({seed}, 0x{hash:X16}UL)");
            same &= hash == pinned;
        }
        Check.That(same, "Every golden world has its pinned hash. They are now: " + string.Join(", ", now));
    }

    /// <summary>A tile as one letter: what stands there if anything does, else what the ground is.</summary>
    public static char Letter(ushort ground, ushort wall, ushort obj) => (ground, wall, obj) switch
    {
        (Tiles.EarthGround, Tiles.EarthWall, Tiles.None) => 'e',
        (Tiles.StoneGround, Tiles.StoneWall, Tiles.None) => '#',
        (Tiles.StoneGround, Tiles.EarthWall, Tiles.None) => 'E',
        (Tiles.EarthGround, Tiles.StoneWall, Tiles.None) => 'H',
        (Tiles.EarthGround, Tiles.None, Tiles.None) => '.',
        (Tiles.StoneGround, Tiles.None, Tiles.None) => ':',
        (Tiles.None, Tiles.None, Tiles.None) => ' ',
        (Tiles.EarthGround, Tiles.None, Tiles.Torch) => 't',
        (Tiles.StoneGround, Tiles.None, Tiles.Torch) => 'T',
        (Tiles.EarthGround, Tiles.None, Tiles.Fence) => 'f',
        (Tiles.StoneGround, Tiles.None, Tiles.Fence) => 'F',
        (Tiles.EarthGround, Tiles.None, Tiles.Roots) => 'r',
        (Tiles.StoneGround, Tiles.None, Tiles.Roots) => 'R',
        (Tiles.EarthGround, Tiles.None, Tiles.LooseStones) => 'o',
        (Tiles.StoneGround, Tiles.None, Tiles.LooseStones) => 'O',
        (Tiles.RimstoneGround, Tiles.RimstoneWall, Tiles.None) => '%',
        (Tiles.RimstoneGround, Tiles.None, Tiles.None) => ';',
        (Tiles.Loam, Tiles.MossrockWall, Tiles.None) => 'k',
        (Tiles.Loam, Tiles.None, Tiles.None) => 'j',
        (Tiles.Ash, Tiles.BasaltWall, Tiles.None) => 'b',
        (Tiles.Ash, Tiles.None, Tiles.None) => 'h',
        (Tiles.RimstoneGround, Tiles.DeeprockWall, Tiles.None) => 'd',
        _ => '?',
    };

    /// <summary>The whole first area of a seed's world as text, a row of tiles to a line.</summary>
    public static string[] AsText(World world)
    {
        int tiles = Chunks * Chunk.Size;
        var rows = new string[tiles * 2];
        var row = new char[tiles * 2];
        for (int y = -tiles; y < tiles; y++)
        {
            for (int x = -tiles; x < tiles; x++)
                row[x + tiles] = Letter(world.GetTile(TileLayer.Ground, x, y), world.GetTile(TileLayer.Wall, x, y), world.GetTile(TileLayer.Object, x, y));
            rows[y + tiles] = new string(row);
        }
        return rows;
    }

    [Test]
    public static void TwoGoldenWorldsAreTheSameTileForTile()
    {
        // What generation makes now is always written out first, so that it can be looked at, and copied
        // over the kept ones when generation was changed on purpose.
        var texts = new Dictionary<int, string[]>();
        foreach (int seed in KeptInFull)
        {
            texts[seed] = AsText(Whole(seed));
            string made = Repo.PathOf("build", "golden", $"world-{seed}.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(made)!);
            File.WriteAllText(made, string.Join("\n", texts[seed]) + "\n");
        }
        foreach (int seed in KeptInFull)
        {
            string[] now = texts[seed];
            Check.That(!now.Any(row => row.Contains('?')), $"Seed {seed}: every tile of the world is one the golden text has a letter for.");
            string kept = Repo.PathOf("tests", "Golden", $"world-{seed}.txt");
            const string how = "If generation was changed on purpose, raise Plan.GenVersion, pin the hashes again and copy build/golden over tests/Golden.";
            Check.That(File.Exists(kept), $"Seed {seed}: the golden world is kept at tests/Golden/world-{seed}.txt. {how}");
            string[] was = File.ReadAllLines(kept);
            Check.Equal(now.Length, was.Length, $"Seed {seed}: the golden world has as many rows as it had.");
            int tiles = Chunks * Chunk.Size, different = 0;
            var first = new List<string>();
            for (int j = 0; j < now.Length; j++)
                for (int i = 0; i < now[j].Length; i++)
                {
                    char before = i < was[j].Length ? was[j][i] : '?';
                    if (before == now[j][i]) continue;
                    if (different++ < 6) first.Add($"({i - tiles}, {j - tiles}) was '{before}' and is '{now[j][i]}'");
                }
            Check.That(different == 0, $"Seed {seed}: {different} tiles differ from the golden world; the first are {string.Join(", ", first)}. {how}");
        }
    }

    [Test]
    public static void ChunksComeOutTheSameInAnyOrder()
    {
        foreach (int seed in new[] { 1, 42 })
        {
            ulong inOrder = Whole(seed).Hash();
            var plan = new Plan(seed);
            var shuffled = new World(seed);
            List<(int X, int Y)> places = [.. Places()];
            var random = new Mulberry32(99);
            for (int i = places.Count - 1; i > 0; i--)
            {
                int j = random.Below(i + 1);
                (places[i], places[j]) = (places[j], places[i]);
            }
            foreach ((int cx, int cy) in places) shuffled.AddChunk(ChunkGen.Make(plan, cx, cy));
            Check.Equal(inOrder, shuffled.Hash(), $"Seed {seed}: the same chunks made in another order are the same world.");

            // And a chunk made by a second plan of the same seed is the same chunk: nothing is carried over.
            Chunk again = ChunkGen.Make(new Plan(seed), 2, -3);
            Chunk first = shuffled.GetChunk(2, -3)!;
            for (int layer = 0; layer < Chunk.Layers; layer++)
                Check.That(first.Tiles((TileLayer)layer).AsSpan().SequenceEqual(again.Tiles((TileLayer)layer)), $"Seed {seed}: a chunk made again from the seed alone is the same chunk.");
        }
        Check.That(Whole(1).Hash() != Whole(2).Hash(), "Another seed is another world.");
    }

    [Test]
    public static void EveryGoldenWorldKeepsTheRulesAWorldMustKeep()
    {
        foreach ((int seed, _) in Golden)
        {
            var plan = new Plan(seed);
            World world = Whole(seed);

            // The start room is as it is written.
            for (int y = StartRoom.OriginY; y < StartRoom.OriginY + StartRoom.Map.Height; y++)
                for (int x = StartRoom.OriginX; x < StartRoom.OriginX + StartRoom.Map.Width; x++)
                {
                    if (StartRoom.At(x, y) is not { } written) continue;
                    Check.That(world.GetTile(TileLayer.Ground, x, y) == written.Ground && world.GetTile(TileLayer.Wall, x, y) == written.Wall && world.GetTile(TileLayer.Object, x, y) == written.Object,
                        $"Seed {seed}: the start room's tile ({x}, {y}) is as it is written.");
                }
            Check.That(world.IsOpen(plan.Start.X, plan.Start.Y), $"Seed {seed}: the player starts on open ground.");

            // Everything that can be walked to from the start, and what could be if the low things that
            // bar the way (the fence across the den's doorway) were taken down.
            HashSet<(int, int)> reached = Walkable(world, plan.Start, lowThingsStop: true), opened = Walkable(world, plan.Start, lowThingsStop: false);
            Check.Equal(10, plan.Chambers.Count, $"Seed {seed}: the plan has its ten chambers.");
            foreach (Chamber chamber in plan.Chambers)
                Check.That(reached.Contains((chamber.X, chamber.Y)), $"Seed {seed}: the chamber at ({chamber.X}, {chamber.Y}) has a way in that can be walked from the start.");
            foreach (Spawn spawn in plan.Spawns)
            {
                if (!StartRoom.Covers(spawn.X, spawn.Y))
                    Check.That(reached.Contains((spawn.X, spawn.Y)), $"Seed {seed}: the creature at ({spawn.X}, {spawn.Y}) stands on ground that can be walked to.");
                else
                    Check.That(!reached.Contains((spawn.X, spawn.Y)) && opened.Contains((spawn.X, spawn.Y)),
                        $"Seed {seed}: the start room's creature at ({spawn.X}, {spawn.Y}) is penned in its den until the fence is taken down.");
            }
            Check.That(plan.Spawns.Count >= 11, $"Seed {seed}: something lives in the start room and in every chamber ({plan.Spawns.Count}).");
            Check.That(reached.Count > 2500, $"Seed {seed}: there is a good deal of cave to walk ({reached.Count} tiles).");

            // Nothing open touches what is beyond the first area, and both kinds of rock are there to dig.
            int earth = 0, stone = 0;
            foreach (Chunk chunk in world.Chunks)
            {
                ushort[] walls = chunk.Tiles(TileLayer.Wall);
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                    long far2 = (long)x * x + (long)y * y;
                    if (far2 >= (long)Plan.Radius * Plan.Radius) Check.Equal(Tiles.RimstoneWall, walls[i], $"Seed {seed}: the tile ({x}, {y}), beyond the first area, is rimstone.");
                    else if (far2 >= (long)(Plan.Radius - 3) * (Plan.Radius - 3)) Check.That(walls[i] is Tiles.EarthWall or Tiles.StoneWall, $"Seed {seed}: the tile ({x}, {y}), at the rim of the area, is rock a stone pick can dig.");
                    else if (walls[i] == Tiles.EarthWall) earth++;
                    else if (walls[i] == Tiles.StoneWall) stone++;
                }
            }
            Check.That(earth > 5000 && stone > 2000, $"Seed {seed}: there is earth to dig and stone that a first pick cannot ({earth} and {stone} tiles).");
        }
    }

    [Test]
    public static void EveryGoldenWorldHasAFirstLoopNearTheStart()
    {
        foreach ((int seed, _) in Golden)
        {
            var plan = new Plan(seed);
            World world = Whole(seed);
            // How many steps each tile is from the start, walking.
            var steps = new Dictionary<(int, int), int> { [plan.Start] = 0 };
            var edge = new Queue<(int X, int Y)>();
            edge.Enqueue(plan.Start);
            while (edge.Count > 0)
            {
                (int x, int y) = edge.Dequeue();
                int here = steps[(x, y)];
                if (here == FirstLoopSteps) continue;
                foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                    if ((Collision.At(world, x + dx, y + dy) & Layers.Feet) == 0 && steps.TryAdd((x + dx, y + dy), here + 1)) edge.Enqueue((x + dx, y + dy));
            }
            int roots = steps.Keys.Count(t => world.GetTile(TileLayer.Object, t.Item1, t.Item2) == Tiles.Roots);
            int stones = steps.Keys.Count(t => world.GetTile(TileLayer.Object, t.Item1, t.Item2) == Tiles.LooseStones);
            // The start room alone holds a workbench and a stone pick (EveryWorldsStartRoomHoldsAWorkbenchAndAStonePick);
            // more lies within a short walk of it, for torches, fences and a sword.
            Check.That(roots >= 6 && stones >= 8, $"Seed {seed}: within {FirstLoopSteps} steps of the start lie roots ({roots}, 6 wanted: the start room's four and more) and loose stones ({stones}, 8: its five and more).");
            Check.Equal(4, StartRoom.Marks('r').Count(t => world.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.Roots), $"Seed {seed}: the start room has its four roots.");
            Check.Equal(5, StartRoom.Marks('o').Count(t => world.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.LooseStones), $"Seed {seed}: and its five loose stones.");

            int lying = 0, besideRock = 0;
            foreach (Chunk chunk in world.Chunks)
            {
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                    ushort obj = chunk.Tiles(TileLayer.Object)[i];
                    if (obj is not (Tiles.Roots or Tiles.LooseStones) || StartRoom.Covers(x, y)) continue;
                    lying++;
                    Check.That(world.IsOpen(x, y), $"Seed {seed}: what lies loose at ({x}, {y}) lies on open ground.");
                    ushort wanted = obj == Tiles.Roots ? Tiles.EarthWall : Tiles.StoneWall;
                    bool beside = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => world.GetTile(TileLayer.Wall, x + d.Item1, y + d.Item2) == wanted);
                    if (beside) besideRock++;
                    else Check.That(obj == Tiles.LooseStones && new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.All(d => !world.IsWall(x + d.Item1, y + d.Item2)),
                        $"Seed {seed}: roots lie beside earth and loose stones beside stone, or else loose stones on open floor away from walls ({x}, {y}).");
                }
            }
            Check.That(lying > 100 && besideRock > lying / 2, $"Seed {seed}: much lies loose in the cave ({lying}), most of it at the foot of its own rock ({besideRock}).");
        }
    }

    [Test]
    public static void EveryWorldsStartRoomHoldsAWorkbenchAndAStonePick()
    {
        // What a workbench and a stone pick need, from the tables, against what the start room's roots and loose
        // stones leave when struck: so a new player is never stuck, whatever the cave round the room holds.
        RecipeKind[] first = [Recipes.Named("workbench")!, Recipes.Named("stone-pick")!];
        int Needed(string item) => first.Sum(r => r.Needs.Where(n => n.Item == item).Sum(n => n.Count));
        int Left(ushort tile, string item) => Tiles.Of(tile).Drops == item ? Tiles.Of(tile).DropCount : 0;
        (int X, int Y)[] roots = [.. StartRoom.Marks('r')], stones = [.. StartRoom.Marks('o')];
        Check.That(roots.Length * Left(Tiles.Roots, "wood") >= Needed("wood"), $"The start room's roots leave the wood a workbench and a stone pick need ({Needed("wood")}).");
        Check.That(stones.Length * Left(Tiles.LooseStones, "stone") >= Needed("stone"), $"Its loose stones leave the stone they need ({Needed("stone")}).");

        // And every world has them: 600 seeds, each made only where the room stands.
        for (int seed = 1; seed <= 600; seed++)
        {
            var plan = new Plan(seed);
            var world = new World(seed);
            for (int cy = Floor(StartRoom.OriginY); cy <= Floor(StartRoom.OriginY + StartRoom.Map.Height - 1); cy++)
                for (int cx = Floor(StartRoom.OriginX); cx <= Floor(StartRoom.OriginX + StartRoom.Map.Width - 1); cx++)
                    world.AddChunk(ChunkGen.Make(plan, cx, cy));
            if (!roots.All(t => world.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.Roots && world.IsOpen(t.X, t.Y))
                || !stones.All(t => world.GetTile(TileLayer.Object, t.X, t.Y) == Tiles.LooseStones && world.IsOpen(t.X, t.Y)))
                Check.That(false, $"Seed {seed}: the start room has all its roots and loose stones, on open floor.");
        }
    }

    // The chunk a tile is in, along one axis.
    static int Floor(int tile) => (int)Math.Floor(tile / (double)Chunk.Size);

    /// <summary>How far from the start, in steps, the first loop must be found.</summary>
    const int FirstLoopSteps = 60;

    [Test]
    public static void AChunkMadeWholeIsItsTilesMadeOneByOne()
    {
        foreach (int seed in new[] { 1, 42, -7 })
        {
            var plan = new Plan(seed);
            foreach ((int cx, int cy) in new[] { (0, 0), (-1, 0), (2, -3), (-6, 1), (5, 5) })
            {
                Chunk chunk = ChunkGen.Make(plan, cx, cy);
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                    var tile = ChunkGen.Tile(plan, x, y);
                    Check.That(tile == (chunk.Tiles(TileLayer.Ground)[i], chunk.Tiles(TileLayer.Wall)[i], chunk.Tiles(TileLayer.Object)[i]),
                        $"Seed {seed}: the tile ({x}, {y}) of a chunk made whole is the tile made alone.");
                }
            }
        }
    }

    [Test]
    public static void EveryPlannedTorchStands()
    {
        // A planned torch stands on any tile the cave and the ways leave open, on its floor: a torch beats a pit
        // (seed 92's torch at (0, 52) is where the pit noise is high). Where its chamber leaves the rock closed,
        // the rock stands, and nothing else is there.
        int stood = 0, closed = 0;
        for (int seed = 1; seed <= 2000; seed++)
        {
            var plan = new Plan(seed);
            foreach ((int x, int y) in plan.Torches)
            {
                (ushort ground, ushort wall, ushort obj) = ChunkGen.Tile(plan, x, y);
                if (wall == Tiles.None)
                {
                    stood++;
                    if (obj != Tiles.Torch || ground == Tiles.None)
                        Check.That(false, $"Seed {seed}: the planned torch at ({x}, {y}) stands on its floor, on open ground (it is {ground}, {wall}, {obj}).");
                }
                else
                {
                    closed++;
                    if (obj != Tiles.None || ground == Tiles.None)
                        Check.That(false, $"Seed {seed}: where the planned torch at ({x}, {y}) is in rock, the rock stands whole.");
                }
            }
        }
        Check.That(stood > 8000 && closed < stood / 10, $"Most planned torches stand ({stood}; {closed} in rock).");
        (ushort, ushort, ushort) ninetyTwo = ChunkGen.Tile(new Plan(92), 0, 52);
        Check.Equal(Tiles.Torch, ninetyTwo.Item3, "Seed 92's torch at (0, 52), where the pit noise is high, stands.");
    }

    [Test]
    public static void TheStartRoomIsAsItIsWrittenAndNothingElseLiesInIt()
    {
        // Over 600 seeds, every tile of the room's rectangle is its text; where the text says '?', the cave is
        // there, and nothing lies loose on it.
        for (int seed = 1; seed <= 600; seed++)
        {
            var plan = new Plan(seed);
            for (int y = StartRoom.OriginY; y < StartRoom.OriginY + StartRoom.Map.Height; y++)
                for (int x = StartRoom.OriginX; x < StartRoom.OriginX + StartRoom.Map.Width; x++)
                {
                    var tile = ChunkGen.Tile(plan, x, y);
                    if (StartRoom.At(x, y) is { } written)
                    {
                        if (tile != written) Check.That(false, $"Seed {seed}: the start room's tile ({x}, {y}) is as it is written.");
                    }
                    else if (tile.Object != Tiles.None) Check.That(false, $"Seed {seed}: nothing lies on the start room's '?' tile ({x}, {y}).");
                }
        }
    }

    [Test]
    public static void WhatLivesInAChunkIsThePlansInItsOrder()
    {
        foreach (int seed in new[] { 1, 42, 7 })
        {
            var plan = new Plan(seed);
            var all = new List<Spawn>();
            for (int cy = -Chunks; cy < Chunks; cy++)
                for (int cx = -Chunks; cx < Chunks; cx++)
                {
                    List<Spawn> here = Life.In(plan, cx, cy);
                    Check.That(here.All(s => Num.FloorDiv(s.X, Chunk.Size) == cx && Num.FloorDiv(s.Y, Chunk.Size) == cy), $"Seed {seed}: what lives in chunk ({cx}, {cy}) stands in it.");
                    Check.That(here.SequenceEqual(plan.Spawns.Where(here.Contains)), $"Seed {seed}: in the plan's own order.");
                    all.AddRange(here);
                }
            Check.Equal(plan.Spawns.Count, all.Count, $"Seed {seed}: every creature of the plan is put in its chunk, once.");
            Check.That(Life.In(plan, 40, 40).Count == 0, $"Seed {seed}: none lives where the plan put none.");
        }
    }

    // The members of Math, MathF, double and float that give the same bits on every machine: IEEE makes square
    // roots exact, and the rest are comparisons, signs and constants. Anything else (a sine, a power, Round,
    // Atan2, an estimate) may differ by machine or by .NET, and generation may not use it.
    static readonly string[] AllowedMaths =
        ["Sqrt", "Abs", "Min", "Max", "Floor", "Clamp", "Sign", "MaxValue", "MinValue", "Epsilon", "PositiveInfinity", "NegativeInfinity", "NaN", "IsNaN", "IsFinite"];

    // Content's files of the world's tables, which generation reads.
    static readonly string[] TableFiles = ["BiomeKind.cs", "Biomes.cs", "Zone.cs", "WorldShape.cs", "WorldTables.cs", "NoiseRule.cs", "LooseRule.cs", "LooseWhere.cs", "LifeRule.cs"];

    [Test]
    public static void NothingInGenerationUsesMathsThatDiffersByMachine()
    {
        string[] files =
        [
            .. Directory.EnumerateFiles(Repo.PathOf("src", "Game.Sim", "Gen"), "*.cs", SearchOption.AllDirectories),
            .. TableFiles.Select(f => Repo.PathOf("src", "Game.Sim", "Content", f)),
        ];
        var member = new System.Text.RegularExpressions.Regex(@"\b(?:System\s*\.\s*)?(Math|MathF|double|float|Double|Single)\s*\.\s*(\w+)");
        int seen = 0;
        foreach (string file in files)
        {
            Check.That(File.Exists(file), $"{Path.GetFileName(file)} is there to be read.");
            string code = LayersTests.CodeOf(file);
            Check.That(!code.Contains("StableMath", StringComparison.Ordinal), $"{Path.GetFileName(file)} takes no sine, cosine or power, StableMath's included.");
            Check.That(!System.Text.RegularExpressions.Regex.IsMatch(code, @"using\s+static\s+System\s*\.\s*(Math|MathF|Double|Single)\b"),
                $"{Path.GetFileName(file)} does not take Math's members in by name.");
            foreach (System.Text.RegularExpressions.Match m in member.Matches(code))
            {
                seen++;
                Check.That(AllowedMaths.Contains(m.Groups[2].Value), $"{Path.GetFileName(file)} uses {m.Groups[1].Value}.{m.Groups[2].Value}, which may give other bits on another machine.");
            }
        }
        Check.That(seen > 0, "The scan finds the maths generation does use (Math.Sqrt, Math.Abs).");
    }

    [Test]
    public static void EveryPartOfGenerationDrawsFromAGeneratorOfItsOwn()
    {
        var generators = new Dictionary<int, string>();
        foreach ((string name, int number) in Parts.Generators)
            Check.That(generators.TryAdd(number, name), $"The part '{name}' draws from a generator no other part does ({number}).");
        Check.That(generators.Count >= 4, "Version 3's four generators are among them.");

        // A noise of n octaves draws with salt + i·1013 for each octave i: every one is the part's own.
        var salts = new Dictionary<int, string>();
        var rules = new BiomeRules(WorldTables.Game);
        foreach ((string name, int salt, int octaves) in Parts.Salts.Concat(rules.Salts))
            for (int i = 0; i < octaves; i++)
                Check.That(salts.TryAdd(salt + i * 1013, name), $"The salt of '{name}' (octave {i}) is its own; '{(salts.TryGetValue(salt + i * 1013, out string? other) ? other : "")}' has it too.");
        Check.That(salts.Count >= 10, $"Every rule of the first biome draws with a salt of its own ({salts.Count} salts).");

        // A biome given no salts takes the hash of each rule's role name, and a second rule of one role another.
        BiomeKind plain = Biomes.Named("hollows")! with
        {
            Name = "plain", Seam = new NoiseRule(17, 2, 0.61), Patch = new NoiseRule(13, 2, 0.64), Open = new NoiseRule(11, 3, 0.36), Pits = new NoiseRule(6, 2, 0.74),
            Loose = [.. Biomes.Named("hollows")!.Loose.Select(r => r with { Salt = null })],
        };
        var resolved = new BiomeRules(WorldTables.Game with { Biomes = [plain, .. Biomes.All.Where(b => b.Name != "hollows")] });
        BiomeRule rule = resolved.Biomes[resolved.IndexOf("plain")];
        Check.Equal(Hash.Text("plain.open"), rule.Open!.Salt, "An open rule with no salt draws with the hash of 'plain.open'.");
        Check.Equal(Hash.Text("plain.loose.loose-stones.2"), rule.Loose[2].Salt, "A second loose rule of one object draws with its own.");
        Check.Equal(resolved.Salts.Count, resolved.Salts.Select(s => s.Salt).Distinct().Count(), "No two of them share one.");
    }

    [Test]
    public static void TablesThatNameWhatIsNotThereAreRefusedWithASentence()
    {
        BiomeKind hollows = Biomes.Named("hollows")!;
        (string What, WorldTables Tables)[] wrong =
        [
            ("a wall that is no tile", WorldTables.Game with { Biomes = [hollows with { Wall = "cheese-wall" }, .. Biomes.All.Skip(1)] }),
            ("a ground as a wall", WorldTables.Game with { Biomes = [hollows with { Wall = "earth-ground" }, .. Biomes.All.Skip(1)] }),
            ("a creature that is not", WorldTables.Game with { Biomes = [hollows with { Life = [new() { Creature = "dragon", OneIn = 9 }] }, .. Biomes.All.Skip(1)] }),
            ("a zone the shape has not", WorldTables.Game with { Biomes = [.. Biomes.All, hollows with { Name = "lost", Zone = "nowhere" }] }),
            ("a zone with no biome", WorldTables.Game with { Zones = [.. WorldShape.Zones.Take(1), new Zone { Name = "empty", Outer = 200 }, .. WorldShape.Zones.Skip(1)] }),
            ("a first area of another size", WorldTables.Game with { Zones = [WorldShape.Zones[0] with { Outer = 80 }, .. WorldShape.Zones.Skip(1)] }),
            ("an edge to the world", WorldTables.Game with { Zones = [WorldShape.Zones[0], WorldShape.Zones[1] with { Outer = 400 }] }),
            ("two biomes of one name", WorldTables.Game with { Biomes = [.. Biomes.All, hollows] }),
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
    }

    // Every tile that can be walked to from a tile, a step at a time. Walls and pits stop feet always; low
    // things (a fence) do when `lowThingsStop` says so.
    static HashSet<(int, int)> Walkable(World world, (int X, int Y) from, bool lowThingsStop)
    {
        Layers stops = lowThingsStop ? Layers.Feet : Layers.Feet & ~Layers.Low;
        var reached = new HashSet<(int, int)> { from };
        var edge = new Queue<(int X, int Y)>();
        edge.Enqueue(from);
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            foreach ((int dx, int dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                if ((Collision.At(world, x + dx, y + dy) & stops) == 0 && reached.Add((x + dx, y + dy))) edge.Enqueue((x + dx, y + dy));
        }
        return reached;
    }

    [Test]
    public static void TheWorldIsMadeAsThePlayerComesNear()
    {
        GameSession session = NewGame.Start(1);
        int side = Generation.Around * 2 + 1;
        Check.Equal(side * side, session.World.ChunkCount, "A new game has made the chunks round the start and no more.");
        Check.Equal(1, session.Mobs.All.Count(m => StartRoom.Covers(Num.FloorToInt(m.Body.X / World.TS), Num.FloorToInt(m.Body.Y / World.TS))), "The start room's creature is in it.");
        int mobs = session.Mobs.All.Count;
        session.Step();
        Check.Equal(side * side, session.World.ChunkCount, "Standing still makes nothing more.");

        // Far to the east, a chunk at a time. The chunks that could be on the screen are there at once; the
        // rest come a few to a tick.
        int most = 0;
        for (int chunk = 1; chunk <= 4; chunk++)
        {
            session.Player.StandAt(chunk * Chunk.Size * World.TS + 8, 8);
            int before = session.Generation.Made;
            session.Step();
            for (int j = -Generation.AtOnce; j <= Generation.AtOnce; j++)
                for (int i = -Generation.AtOnce; i <= Generation.AtOnce; i++)
                    Check.That(session.World.GetChunk(chunk + i, j) != null, "The chunks next to the player's are there before anything happens in them.");
            most = Math.Max(most, session.Generation.Made - before);
            while (session.Generation.Waiting > 0)
            {
                before = session.Generation.Made;
                session.Step();
                most = Math.Max(most, session.Generation.Made - before);
            }
        }
        var kept = (KeptAside)session.Keeping.Keeper;
        Check.Equal(side * (side + 4), session.Generation.Made, "Four chunks east, four more columns of chunks have been made.");
        Check.Equal(2 * side, kept.Count, "The two columns now more than five chunks behind the player have been put away.");
        Check.Equal(session.Generation.Made, session.World.ChunkCount + kept.Count, "Nothing made was lost: what is not in the world is kept.");
        Check.That(session.World.Chunks.All(c => Keeping.Apart((c.Cx, c.Cy), (4, 0)) <= Keeping.Loaded), "What is in the world is within the ring kept loaded round the player.");
        Check.That(most <= Generation.PerTick, $"No tick made more than {Generation.PerTick} chunks, but one made {most}.");
        int Living() => session.Mobs.All.Count + kept.All.Sum(k => k.Mobs.Count);
        Check.That(Living() >= mobs, "What lives in them was put there as they were made.");
        int after = Living(), made = session.Generation.Made;
        session.Player.StandAt(8, 8);
        session.Step();
        session.Player.StandAt(4 * Chunk.Size * World.TS + 8, 8);
        session.Step();
        Check.Equal(made, session.Generation.Made, "Coming back makes no chunk a second time: what was put away is brought back.");
        Check.Equal(after, Living(), "And does not put its creatures there a second time.");
        Check.Equal(session.Generation.Made, session.World.ChunkCount + kept.Count, "Every chunk made is in the world or kept, once.");

        // Made as the player came near, each chunk is the chunk the whole world has: the order is free.
        var plan = new Plan(1);
        foreach (Chunk chunk in session.World.Chunks)
        {
            Chunk alone = ChunkGen.Make(plan, chunk.Cx, chunk.Cy);
            for (int layer = 0; layer < Chunk.Layers; layer++)
                Check.That(chunk.Tiles((TileLayer)layer).AsSpan().SequenceEqual(alone.Tiles((TileLayer)layer)),
                    $"The chunk ({chunk.Cx}, {chunk.Cy}), made as the player came near, is the chunk made alone.");
        }

        // A jump to somewhere far off makes what is next to the player at once, and the rest in its turn.
        session.Player.StandAt(-5 * Chunk.Size * World.TS + 8, 5 * Chunk.Size * World.TS + 8);
        session.Step();
        Check.That(session.World.GetChunk(-6, 6) != null && session.World.GetChunk(-4, 4) != null, "After a jump, the chunks round the player are there on the next tick.");
        Check.That(session.Generation.Waiting > 0, "And the ones further off are waiting their turn.");
    }
}
