// Generation (engine guide §8.8; §11): the plan and its chunks are pure functions of the seed, chunks come
// out the same in any order, the golden worlds have the hashes they were pinned at, and every world keeps
// the rules a world must keep.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class GenTests
{
    /// <summary>
    /// The golden area reaches this many chunks each way from the centre (128 tiles): the first area, the whole
    /// band of rimstone round it, and the island's lands beyond it, where the border between them goes by.
    /// </summary>
    public const int Chunks = 8;

    /// <summary>The border window: so many chunks square, at the island's shore where its strand lies nearest the centre (decision 0160): land, sand and the sea's kinds.</summary>
    public const int WindowChunks = 6;

    static IEnumerable<(int X, int Y)> Places()
    {
        for (int cy = -Chunks; cy < Chunks; cy++)
            for (int cx = -Chunks; cx < Chunks; cx++)
                yield return (cx, cy);
    }

    /// <summary>The golden area of a seed's world: the first area and what is round it.</summary>
    public static World Whole(int seed)
    {
        var plan = new Plan(seed);
        var world = new World(seed);
        foreach ((int cx, int cy) in Places()) world.AddChunk(ChunkGen.Make(plan, cx, cy));
        return world;
    }

    /// <summary>The chunk at the corner of a seed's border window: the window is centred on the strand's place nearest the centre.</summary>
    public static (int Cx, int Cy) WindowCorner(Plan plan)
    {
        (int x, int y) = plan.Map.MiddleOf(plan.Rules.IndexOf("strand"));
        return (Num.FloorDiv(x, Chunk.Size) - WindowChunks / 2, Num.FloorDiv(y, Chunk.Size) - WindowChunks / 2);
    }

    /// <summary>A seed's border window: where the island meets its sea.</summary>
    public static World Window(int seed)
    {
        var plan = new Plan(seed);
        var world = new World(seed);
        (int cx0, int cy0) = WindowCorner(plan);
        for (int cy = cy0; cy < cy0 + WindowChunks; cy++)
            for (int cx = cx0; cx < cx0 + WindowChunks; cx++)
                world.AddChunk(ChunkGen.Make(plan, cx, cy));
        return world;
    }

    // The golden worlds: every layer of the golden area and of the border window of each of these seeds, and what
    // lives in their chunks, as one hash. They are made again only on purpose, together with a rise in Plan.GenVersion: a hash that moves
    // without one means generation changed by accident. CI checks them on Linux and on Windows.
    static readonly (int Seed, ulong Hash)[] Golden =
    [
        (0, 0x186732CDDB9D10FDUL), (-1, 0x5EBD94FC0FB0BCDBUL), (1, 0xE7C542C3D18E8FF5UL), (2, 0x906F8D8091759367UL),
        (3, 0xE07367B5C69E7BA7UL), (7, 0x96B0C22D8814CAAEUL), (42, 0x1C5294958874B014UL), (123, 0xB0A27F05D72BEF31UL),
        (2026, 0x69182D0FC0DD4848UL), (31337, 0x0F6A2CB73D19C770UL), (65536, 0x2AF8F737CA90CF2BUL), (int.MaxValue, 0x9494A51E6BA09630UL),
    ];

    /// <summary>The version of generation the golden worlds were pinned at.</summary>
    const int PinnedAt = 315;

    // How to pin them again: said by every test that holds generation to the golden worlds.
    const string HowToPin = "If generation was changed on purpose, raise Plan.GenVersion to the next number of the milestone's range " +
        "(milestone 12: 4 to 19; milestone 13: 20 to 39; milestone 14: 40 to 59; milestone 16: 60 to 79; milestone 17: 80 to 99; milestone 18: 100 to 119; milestone 19: 120 to 139; milestone 20: 140 to 159; milestone 21: 160 to 179; milestone 23: 200 to 219; milestone 24: 220 to 239; milestone 25: 240 to 259; milestone 26: 260 to 279; milestone 27: 280 to 299; milestone 29: 300 to 319; decisions 0050, 0062, 0070, 0080, 0088 to 0091, 0120, 0125, 0140, 0160, 0173, 0181, 0187, 0202), paste the hashes printed here into GenTests.Golden, and copy build/golden over tests/Golden.";

    // Two of them are kept in full (tests/Golden), a letter to a tile, so that a difference can be shown
    // tile by tile and read in a diff.
    static readonly int[] KeptInFull = [1, 42];

    /// <summary>
    /// A seed's golden hash: every layer of its golden area and its border window, and what generation puts living in
    /// each of their chunks as it is first made (Life.In: the chambers' creatures and the structures' guardians, decision
    /// 0062; generation too, so a change to what it puts there moves it; the review of milestone 12, S3).
    /// </summary>
    static ulong GoldenHash(int seed)
    {
        var plan = new Plan(seed);
        World whole = Whole(seed), window = Window(seed);
        return Hashing.Mix(Hashing.Mix(whole.Hash(), window.Hash()), Hashing.Mix(LifeHash(plan, whole), LifeHash(plan, window)));
    }

    // What generation puts living in every chunk of a world, chunk by chunk from north to south and west to east,
    // each in the order it is put there: its creature and its tile.
    static ulong LifeHash(Plan plan, World world)
    {
        ulong hash = 0;
        foreach (Chunk chunk in world.Chunks.OrderBy(c => c.Cy).ThenBy(c => c.Cx))
            foreach (Spawn spawn in Life.In(plan, chunk))
                hash = Hashing.Mix(Hashing.Mix(Hashing.Mix(hash, spawn.Creature), (uint)spawn.X), (uint)spawn.Y);
        return hash;
    }

    [Test]
    public static void TheGoldenWorldsHaveTheHashesTheyWerePinnedAt()
    {
        Check.Equal(PinnedAt, Plan.GenVersion, $"These hashes are for generation version {PinnedAt}. {HowToPin}");
        var now = new List<string>();
        bool same = true;
        foreach ((int seed, ulong pinned) in Golden)
        {
            ulong hash = GoldenHash(seed);
            now.Add($"({seed}, 0x{hash:X16}UL)");
            same &= hash == pinned;
        }
        Check.That(same, $"Every golden world has its pinned hash. {HowToPin} They are now: " + string.Join(", ", now));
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
        (Tiles.DeeprockGround, Tiles.DeeprockWall, Tiles.None) => 'd',
        (Tiles.Loam, Tiles.None, Tiles.Glowcap) => 'g',
        (Tiles.Loam, Tiles.None, Tiles.Roots) => 'J',
        (Tiles.Loam, Tiles.None, Tiles.LooseStones) => 'Q',
        (Tiles.Ash, Tiles.None, Tiles.LooseStones) => 'A',
        (Tiles.Ash, Tiles.None, Tiles.Torch) => 'X',
        (Tiles.StoneGround, Tiles.None, Tiles.Glowcap) => 'Y',
        // Natural places (decision 0070).
        (Tiles.Silt, Tiles.None, Tiles.None) => '_',
        (Tiles.Silt, Tiles.None, Tiles.Reeds) => 'i',
        (Tiles.StillWater, Tiles.None, Tiles.None) => '~',
        (Tiles.StillWater, Tiles.None, Tiles.PaleLily) => 'l',
        (Tiles.Grass, Tiles.None, Tiles.None) => '"',
        (Tiles.SkyGrass, Tiles.None, Tiles.None) => '^',
        (Tiles.SkyGrass, Tiles.None, Tiles.Flowers) => 'v',
        (Tiles.SkyGrass, Tiles.None, Tiles.BlossomTree) => 'y',
        (Tiles.SkyGrass, Tiles.None, Tiles.Greatfern) => 'x',
        (Tiles.SkyPetalfall, Tiles.None, Tiles.None) => '\'',
        (Tiles.SkyPetalfall, Tiles.None, Tiles.BlossomTree) => 'Z',
        (Tiles.SkySilt, Tiles.None, Tiles.None) => '-',
        (Tiles.SkySilt, Tiles.None, Tiles.Reeds) => 'I',
        (Tiles.SpringWater, Tiles.None, Tiles.None) => '=',
        (Tiles.SkyGrass, Tiles.None, Tiles.LeafTree) => 'u',
        (Tiles.SkyGrass, Tiles.None, Tiles.Boulder) => 'z',
        (Tiles.SkyGrass, Tiles.None, Tiles.Bush) => 'c',
        (Tiles.SkyGrass, Tiles.None, Tiles.TallGrass) => 'w',
        (Tiles.SkySilt, Tiles.None, Tiles.Fanleaf) => 'U',
        // What grows low, drawn again (decision 0127).
        (Tiles.SkySilt, Tiles.None, Tiles.Agave) => '<',
        (Tiles.SkySilt, Tiles.None, Tiles.DwarfPalm) => '[',
        (Tiles.SkySilt, Tiles.None, Tiles.DryGrass) => ']',
        (Tiles.Loam, Tiles.None, Tiles.Fern) => 'm',
        // The Starwell's water, and what sleeps on its bottom, and what lies and grows on its shore (decision 0125).
        (Tiles.StarWater, Tiles.None, Tiles.None) => '@',
        (Tiles.SleepingStar, Tiles.None, Tiles.None) => '+',
        (Tiles.StarHeart, Tiles.None, Tiles.None) => 'C',
        (Tiles.StoneGround, Tiles.None, Tiles.Boulder) => ',',
        (Tiles.StoneGround, Tiles.None, Tiles.Fern) => '/',
        (Tiles.StoneGround, Tiles.None, Tiles.Pebbles) => 'a',
        // The skywell's palms stand on its sand (decision 0104).
        (Tiles.SkySilt, Tiles.None, Tiles.Greatfern) => 'W',
        // The meadow's trees (decisions 0078 and 0080).
        (Tiles.SkyGrass, Tiles.None, Tiles.Birch) => 'B',
        (Tiles.SkyGrass, Tiles.None, Tiles.GoldenBirch) => 'D',
        (Tiles.SkyGrass, Tiles.None, Tiles.Spruce) => 'N',
        (Tiles.SkyGrass, Tiles.None, Tiles.YoungSpruce) => 'n',
        (Tiles.SkyGrass, Tiles.None, Tiles.YoungTree) => 'p',
        // What lies and grows in the grass (decisions 0084, 0086 and 0087).
        (Tiles.SkyGrass, Tiles.None, Tiles.LogWest) => '1',
        (Tiles.SkyGrass, Tiles.None, Tiles.LogMiddle) => '2',
        (Tiles.SkyGrass, Tiles.None, Tiles.LogEast) => '3',
        (Tiles.SkyGrass, Tiles.None, Tiles.LogShortEast) => '4',
        (Tiles.SkyGrass, Tiles.None, Tiles.LogShortWest) => '5',
        (Tiles.SkyGrass, Tiles.None, Tiles.TreeStump) => '$',
        (Tiles.SkyGrass, Tiles.None, Tiles.Fern) => '*',
        (Tiles.SkyGrass, Tiles.None, Tiles.Mushrooms) => 'M',
        (Tiles.SkyGrass, Tiles.None, Tiles.Pebbles) => 's',
        (Tiles.SkyGrass, Tiles.None, Tiles.LeafClump) => 'K',
        (Tiles.SkyGrass, Tiles.None, Tiles.BlueSpikes) => 'V',
        (Tiles.SkyGrass, Tiles.None, Tiles.WhiteFlowers) => '6',
        (Tiles.SkyGrass, Tiles.None, Tiles.PinkFlowers) => '7',
        (Tiles.SkyGrass, Tiles.None, Tiles.VioletFlowers) => '8',
        (Tiles.SkyGrass, Tiles.None, Tiles.MagentaFlowers) => '9',
        (Tiles.SkyGrass, Tiles.None, Tiles.PeachFlowers) => '0',
        (Tiles.Grass, Tiles.None, Tiles.Bush) => '{',
        // The meadow's pool (decision 0081).
        (Tiles.PoolWater, Tiles.None, Tiles.None) => '&',
        (Tiles.PoolWater, Tiles.None, Tiles.LilyPads) => '}',
        (Tiles.SkyGrass, Tiles.None, Tiles.Reeds) => '|',
        (Tiles.Grass, Tiles.None, Tiles.AmberCaps) => '>',
        (Tiles.Grass, Tiles.None, Tiles.Fern) => '(',
        (Tiles.Grass, Tiles.None, Tiles.LeafClump) => ')',
        (Tiles.Grass, Tiles.None, Tiles.Flowers) => '!',
        // The meadow's tall grasses (decision 0093).
        (Tiles.SkyGrass, Tiles.None, Tiles.SeedGrass) => 'G',
        (Tiles.SkyGrass, Tiles.None, Tiles.Pampas) => 'P',
        (Tiles.SkyGrass, Tiles.None, Tiles.Foxtails) => 'L',
        (Tiles.SkyGrass, Tiles.None, Tiles.Sedge) => 'S',
        // The wonders' grounds and what stands on them (milestone 20), once the plain letters had run out: a Greek letter for a ground, and for a thing, on whatever ground, one of the Cyrillic by its number.
        (Tiles.SkyDarkGrass, Tiles.None, Tiles.None) => 'α',
        (Tiles.ForestPath, Tiles.None, Tiles.None) => 'β',
        (Tiles.BrookWater, Tiles.None, Tiles.None) => 'γ',
        (Tiles.SteppingStone, Tiles.None, Tiles.None) => 'δ',
        (Tiles.BeachSand, Tiles.None, Tiles.None) => 'ε',
        (Tiles.SeaWater, Tiles.None, Tiles.None) => 'ζ',
        (Tiles.Landing, Tiles.None, _) => 'η',
        // The island's strand and the kinds of its sea, from the shallows out to where the world ends (decisions 0160 and 0161).
        (Tiles.ShoreSand, Tiles.None, Tiles.None) => 'θ',
        (Tiles.SeaShallows, Tiles.None, Tiles.None) => 'ι',
        (Tiles.SeaShelf, Tiles.None, Tiles.None) => 'κ',
        (Tiles.SeaDeep, Tiles.None, Tiles.None) => 'λ',
        (Tiles.SeaDusk, Tiles.None, Tiles.None) => 'μ',
        (Tiles.SeaDark, Tiles.None, Tiles.None) => 'ν',
        (Tiles.SeaNight, Tiles.None, Tiles.None) => 'ξ',
        (Tiles.SkyGrass or Tiles.SkyDarkGrass or Tiles.BeachSand or Tiles.SeaWater or Tiles.SkySilt or Tiles.ShoreSand, Tiles.None, not Tiles.None) => (char)('\u0400' + obj),
        // Ore in the rock, and the lumps on the floors, small, middling and great (decision 0187).
        (_, Tiles.StoneCopper, _) => '¢',
        (_, Tiles.MossrockCopper, _) => 'ç',
        (_, Tiles.BasaltCopper, _) => '¤',
        (_, Tiles.RimstoneTin, _) => 'ŧ',
        (_, Tiles.None, >= Tiles.LumpFirst and < Tiles.LumpFirst + Tiles.LumpRocks) => '•',
        (_, Tiles.None, >= Tiles.LumpFirst + Tiles.LumpRocks and < Tiles.LumpFirst + 2 * Tiles.LumpRocks) => '●',
        (_, Tiles.None, >= Tiles.LumpFirst + 2 * Tiles.LumpRocks and < Tiles.Furnace) => '◆',
        // Whatever else there is, of the great places that may stand near home (decision 0160): a thing by its number
        // among the Cyrillic as above, a wall among the letters with marks, a ground among the signs of the Yi.
        (_, Tiles.None, not Tiles.None) => (char)('\u0400' + obj),
        (_, not Tiles.None, _) => (char)('\u1E00' + wall),
        (not Tiles.None, Tiles.None, Tiles.None) => (char)('\uA000' + ground),
    };

    /// <summary>A rectangle of a world as text, a row of tiles to a line, its first tile at (x0, y0).</summary>
    public static string[] AsText(World world, int x0, int y0, int width, int height)
    {
        var rows = new string[height];
        var row = new char[width];
        for (int j = 0; j < height; j++)
        {
            for (int i = 0; i < width; i++)
                row[i] = Letter(world.GetTile(TileLayer.Ground, x0 + i, y0 + j), world.GetTile(TileLayer.Wall, x0 + i, y0 + j), world.GetTile(TileLayer.Object, x0 + i, y0 + j));
            rows[j] = new string(row);
        }
        return rows;
    }

    [Test]
    public static void TwoGoldenWorldsAreTheSameTileForTile()
    {
        // What generation makes now is always written out first, so that it can be looked at, and copied
        // over the kept ones when generation was changed on purpose: the golden area, and the border window.
        var texts = new List<(string Name, string[] Rows, int X0, int Y0)>();
        int tiles = Chunks * Chunk.Size, window = WindowChunks * Chunk.Size;
        foreach (int seed in KeptInFull)
        {
            texts.Add(($"world-{seed}", AsText(Whole(seed), -tiles, -tiles, 2 * tiles, 2 * tiles), -tiles, -tiles));
            (int cx, int cy) = WindowCorner(new Plan(seed));
            texts.Add(($"border-{seed}", AsText(Window(seed), cx * Chunk.Size, cy * Chunk.Size, window, window), cx * Chunk.Size, cy * Chunk.Size));
        }
        foreach ((string name, string[] rows, _, _) in texts)
        {
            string made = Repo.PathOf("build", "golden", $"{name}.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(made)!);
            File.WriteAllText(made, string.Join("\n", rows) + "\n");
        }
        foreach ((string name, string[] now, int x0, int y0) in texts)
        {
            Check.That(!now.Any(row => row.Contains('?')), $"{name}: every tile is one the golden text has a letter for.");
            string kept = Repo.PathOf("tests", "Golden", $"{name}.txt");
            Check.That(File.Exists(kept), $"{name}: the golden world is kept at tests/Golden/{name}.txt. {HowToPin}");
            string[] was = File.ReadAllLines(kept);
            Check.Equal(now.Length, was.Length, $"{name}: the golden world has as many rows as it had.");
            int different = 0;
            var first = new List<string>();
            for (int j = 0; j < now.Length; j++)
                for (int i = 0; i < now[j].Length; i++)
                {
                    char before = i < was[j].Length ? was[j][i] : '?';
                    if (before == now[j][i]) continue;
                    if (different++ < 6) first.Add($"({x0 + i}, {y0 + j}) was '{before}' and is '{now[j][i]}'");
                }
            Check.That(different == 0, $"{name}: {different} tiles differ from the golden world; the first are {string.Join(", ", first)}. {HowToPin}");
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

            // And a window of 10 by 10 chunks at the island's shore: land, its strand and the kinds of its sea.
            (int bx, int by) = plan.Map.MiddleOf(plan.Rules.IndexOf("strand"));
            List<(int X, int Y)> across = [];
            for (int cy = Num.FloorDiv(by, Chunk.Size) - 5; cy < Num.FloorDiv(by, Chunk.Size) + 5; cy++)
                for (int cx = Num.FloorDiv(bx, Chunk.Size) - 5; cx < Num.FloorDiv(bx, Chunk.Size) + 5; cx++)
                    across.Add((cx, cy));
            var inTurn = new World(seed);
            foreach ((int cx, int cy) in across) inTurn.AddChunk(ChunkGen.Make(plan, cx, cy));
            for (int i = across.Count - 1; i > 0; i--)
            {
                int j = random.Below(i + 1);
                (across[i], across[j]) = (across[j], across[i]);
            }
            var otherPlan = new Plan(seed);
            var mixed = new World(seed);
            foreach ((int cx, int cy) in across) mixed.AddChunk(ChunkGen.Make(otherPlan, cx, cy));
            Check.Equal(inTurn.Hash(), mixed.Hash(), $"Seed {seed}: chunks across the island's shore, made in another order by another plan of the seed, are the same.");
            var biomes = new HashSet<int>();
            foreach ((int cx, int cy) in across) biomes.Add(plan.Map.At(cx * Chunk.Size, cy * Chunk.Size).Biome);
            Check.That(biomes.Count >= 3, $"Seed {seed}: the window holds land and more than one kind of sea ({biomes.Count} biomes).");
        }
        Check.That(Whole(1).Hash() != Whole(2).Hash(), "Another seed is another world.");
    }

    // Rock with ore in it all along the walls of a room (decision 0213: the mother lode), which is no vein.
    static bool LinesAHollow(Plan plan, int x, int y, ushort wall) =>
        plan.Masses!.In(x, y, x, y).Any(m => plan.Masses.HollowsOf(m).Any(h => h.Rule.Lined == wall && h.Laid(plan) is var room && x >= room.X - 4 && y >= room.Y - 4 && x < room.X + room.Width + 4 && y < room.Y + room.Height + 4));

    [Test]
    public static void EveryGoldenWorldKeepsTheRulesAWorldMustKeep()
    {
        foreach ((int seed, _) in Golden)
        {
            var plan = new Plan(seed);
            World world = Whole(seed);

            Check.That(world.IsOpen(plan.Start.X, plan.Start.Y), $"Seed {seed}: the player starts on open ground.");

            // Everything that can be walked to from the start.
            HashSet<(int, int)> reached = Walkable(world, plan.Start, lowThingsStop: true);
            Check.Equal(10, plan.Chambers.Count, $"Seed {seed}: the plan has its ten chambers.");
            foreach (Chamber chamber in plan.Chambers)
                Check.That(reached.Contains((chamber.X, chamber.Y)), $"Seed {seed}: the chamber at ({chamber.X}, {chamber.Y}) has a way in that can be walked from the start.");
            foreach (Spawn spawn in plan.Spawns)
            {
                Check.That(reached.Contains((spawn.X, spawn.Y)), $"Seed {seed}: the creature at ({spawn.X}, {spawn.Y}) stands on ground that can be walked to.");
                Check.That(!plan.Room.Covers(spawn.X, spawn.Y), $"Seed {seed}: and in no part of the cave a game begins in.");
            }
            Check.That(plan.Spawns.Count >= 10, $"Seed {seed}: something lives in every chamber ({plan.Spawns.Count}).");
            // Every structure of the first area is there, as it was laid, with a way in that can be walked from the start;
            // the golden area holds a gate's hall and a shrine.
            Check.That(plan.Keys.Count > 0 && plan.Keys.All(k => k.Laid.Go.X >= -Chunks * Chunk.Size && k.Laid.Go.Y >= -Chunks * Chunk.Size && k.Laid.Go.X < Chunks * Chunk.Size && k.Laid.Go.Y < Chunks * Chunk.Size),
                $"Seed {seed}: the golden area holds the halls of its gates.");
            Check.That(plan.Placed.Any(l => l.Kind == plan.Structures.IndexOf("shrine")), $"Seed {seed}: the golden area holds a shrine.");
            foreach (Laid laid in plan.Placed)
            {
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                        if (laid.At(x, y) is { } written && written != (world.GetTile(TileLayer.Ground, x, y), world.GetTile(TileLayer.Wall, x, y), world.GetTile(TileLayer.Object, x, y)))
                            Check.That(false, $"Seed {seed}: the structure at ({laid.X}, {laid.Y}) is laid at ({x}, {y}) as its letters say.");
                Check.That(reached.Contains(laid.Go), $"Seed {seed}: the {plan.Structures.All[laid.Kind].Kind.Name} at ({laid.X}, {laid.Y}) has a way in that can be walked from the start, to ({laid.Go.X}, {laid.Go.Y}).");
            }
            Check.That(reached.Count > 2500, $"Seed {seed}: there is a good deal of cave to walk ({reached.Count} tiles).");

            // Nothing open touches what is beyond the first area, the band of rimstone round it is whole, and
            // both kinds of rock are there to dig.
            int earth = 0, stone = 0, ring = 0;
            foreach (Chunk chunk in world.Chunks)
            {
                ushort[] walls = chunk.Tiles(TileLayer.Wall);
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                    long far2 = (long)x * x + (long)y * y;
                    BiomeAt at = plan.Map.At(x, y);
                    // A gate and its way out are laid and cut through the band and the rim; elsewhere they are whole.
                    if (LaidAt(plan, x, y) || OnAKeyWay(plan, x, y)) continue;
                    if (at.Zone == 1) Check.Equal(Tiles.RimstoneWall, Tiles.RockOf(walls[i]), $"Seed {seed}: the tile ({x}, {y}), in the band beyond the first area, is rimstone.");
                    else if (at.Zone > 1) ring++;
                    else if (far2 >= (long)(Plan.Radius - 3) * (Plan.Radius - 3)) Check.That(Tiles.RockOf(walls[i]) is Tiles.EarthWall or Tiles.StoneWall, $"Seed {seed}: the tile ({x}, {y}), at the rim of the area, is rock a stone pick can dig.");
                    else if (walls[i] == Tiles.EarthWall) earth++;
                    else if (walls[i] == Tiles.StoneWall) stone++;
                }
            }
            Check.That(earth > 5000 && stone > 2000, $"Seed {seed}: there is earth to dig and stone that a first pick cannot ({earth} and {stone} tiles).");
            Check.That(ring > 1000, $"Seed {seed}: the golden area reaches past the band into the ring ({ring} tiles).");

            // Every tile's rock and ground are its biome's, and what lies loose follows its biome's rules: in the golden area,
            // where each land of the island has open ground of its own (the border between them goes by home, decision 0160),
            // and in the border window, where the island's strand and its shallows lie.
            World window = Window(seed);
            Dictionary<int, int> open = TheTilesAreTheirBiomes(seed, plan, world), shore = TheTilesAreTheirBiomes(seed, plan, window);
            ZoneRule island = plan.Rules.Zones[^1];
            foreach (int biome in island.Lands)
                Check.That(open.GetValueOrDefault(biome) > 200, $"Seed {seed}: {plan.Rules.Biomes[biome].Kind.Name} has open ground in the golden area ({open.GetValueOrDefault(biome)} tiles).");
            foreach (int biome in (int[])[island.Strand, island.Sea[0].Biome, island.Sea[1].Biome])
                Check.That(shore.GetValueOrDefault(biome) > 100, $"Seed {seed}: {plan.Rules.Biomes[biome].Kind.Name} lies in the border window ({shore.GetValueOrDefault(biome)} tiles).");

            // And far out the sea is its last kind, without end: all round, well past the last of the land, the dark.
            ushort last = plan.Rules.Biomes[island.Sea[^1].Biome].Ground;
            for (int b = 0; b < Bearing.Turn; b += 64)
            {
                (int x, int y) = Bearing.Point(b, plan.Map.Island!.Reach * 1.5 + 100 + (b & 63));
                var tile = ChunkGen.Tile(plan, x, y);
                if (tile.Wall != Tiles.None || tile.Ground != last || tile.Object != Tiles.None) Check.That(false, $"Seed {seed}: ({x}, {y}), far past the island, is the sea's last kind.");
            }
        }
    }

    /// <summary>True where a key place's way out opens a tile.</summary>
    public static bool OnAKeyWay(Plan plan, int x, int y) => plan.Keys.Any(k => Ways.Covers(k.Way, x, y, Ways.Wander(plan, x, y)));

    /// <summary>True for a tile of a valley (decision 0165): of its land's kind, in its sky or its rim.</summary>
    public static bool InAVale(Plan plan, int x, int y) =>
        plan.Vales is { } vales && plan.Map.At(x, y) is { Zone: not 0, Closing: false } at && plan.Rules.Biomes[at.Biome].Vale is { } kind && vales.In(kind, x, y) != null;

    /// <summary>True where a structure the plan placed lays a tile (not its '?').</summary>
    public static bool LaidAt(Plan plan, int x, int y) =>
        plan.Grottos?.At(x, y) is not (null or ' ') || plan.Placed.Any(laid => laid.At(x, y) != null) || plan.Plots.At(Plots.Of(x), Plots.Of(y)).Placed.Any(laid => laid.At(x, y) != null);

    // Checks that every tile of a world, outside the start room, has its biome's rock or floor, and that what lies
    // loose on it is what a loose rule of its biome lays there. Gives back how many tiles of each biome are open.
    static Dictionary<int, int> TheTilesAreTheirBiomes(int seed, Plan plan, World world)
    {
        var open = new Dictionary<int, int>();
        foreach (Chunk chunk in world.Chunks)
        {
            for (int i = 0; i < Chunk.Area; i++)
            {
                int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                // What is laid as it is written keeps its own letters (StructureTests, GrottoTests): the cave a game begins in, the structures and the grottos.
                if (plan.Room.Covers(x, y) || LaidAt(plan, x, y)) continue;
                BiomeRule biome = plan.Rules.Biomes[plan.Map.At(x, y).Biome];
                ushort ground = chunk.Tiles(TileLayer.Ground)[i], wall = chunk.Tiles(TileLayer.Wall)[i], obj = chunk.Tiles(TileLayer.Object)[i];
                // Ore (decision 0187): a wall with ore in it is rock where a vein of that rock's ore runs, and is that rock to every rule here; and a lump on a floor is one of the plan's, bare floor beside it.
                if (Tiles.IsOre(wall))
                {
                    if (Veins.At(plan, Tiles.RockOf(wall), x, y) != wall && !LinesAHollow(plan, x, y, wall)) Check.That(false, $"Seed {seed}: the ore at ({x}, {y}) ({Tiles.Of(wall).Name}) lies in a vein of it.");
                    wall = Tiles.RockOf(wall);
                }
                if (Tiles.IsLump(obj) && plan.Masses?.At(x, y) == null) // (those in a hollow of harder rock are the hollow's own)
                {
                    int root = Tiles.IsBroad[obj] ? x - Tiles.PartOf(obj, world.GetState(TileLayer.Object, x, y)).East : x;
                    if (!plan.Lumps!.In(Num.FloorDiv(root, Lumps.Across), Num.FloorDiv(y, Lumps.Across)).Any(l => (l.X, l.Y, l.Tile) == (root, y, obj)))
                        Check.That(false, $"Seed {seed}: the lump at ({x}, {y}) ({Tiles.Of(obj).Name}) is one of a group the plan has there.");
                    continue;
                }
                // A valley (decision 0165): ground of its land's kind of valley with no rock on it, and on it a thing of that kind's legend or nothing.
                if (plan.Vales is { } vales && biome.Vale is { } vale && plan.Map.At(x, y) is { Zone: not 0, Closing: false } && vales.In(vale, x, y) != null)
                {
                    if (wall != Tiles.None || !vale.Lays.Values.Any(l => l.Ground == ground) || (obj != Tiles.None && !vale.Lays.Values.Any(l => l.Object == obj)))
                        Check.That(false, $"Seed {seed}: the valley's tile ({x}, {y}) is ground of its kind with a thing of its kind on it or none ({Tiles.Of(wall).Name} / {Tiles.Of(obj).Name} on {Tiles.Of(ground).Name}).");
                    continue;
                }
                // A mass of harder rock (decision 0181): the rock of the layer it is of, on that rock's own ground, or that rock with something in it; or open, where one of its hollows or a way between two is.
                if (plan.Map.At(x, y).Zone != 0 && plan.Masses?.At(x, y) is var (mass, deep))
                {
                    MassLayerRule layer = mass.Rule.Layers[plan.Masses.LayerAt(mass, deep, x, y)];
                    bool hollow = plan.Masses.HollowsIn(x, y, x, y).Any(h => h.Laid(plan).At(x, y) != null);
                    bool own = wall == layer.Wall || layer.Wall == Tiles.SlateWall && wall is Tiles.ShellWall or Tiles.OpalShellWall || layer.Wall == Tiles.DeeprockWall && wall is >= Tiles.CrystalWallFirst and < Tiles.CrystalWallFirst + Hues.Count;
                    if (!hollow && (ground != layer.Ground || wall != Tiles.None && !own || wall == Tiles.None && obj != Tiles.None))
                        Check.That(false, $"Seed {seed}: the tile ({x}, {y}) in a mass is {Tiles.Of(layer.Wall).Name} on its own ground, or a way through it ({Tiles.Of(wall).Name} / {Tiles.Of(obj).Name} on {Tiles.Of(ground).Name}).");
                    continue;
                }
                // The rock round a place that has its own (decisions 0185 and 0202): that rock on its ground; and open, if its line says what lies there, that ground or what lies over it.
                if (plan.Map.At(x, y).Coast == 0 && biome.Open != null && Girdles.At(plan, x, y) is var (girdle, _) && (wall != Tiles.None || girdle.Floor != Tiles.None))
                {
                    if (wall != Tiles.None ? wall != girdle.Wall || ground != girdle.Under : ground != Tiles.None && ground != girdle.Under && ground != girdle.Floor && ground != girdle.Fringe)
                        Check.That(false, $"Seed {seed}: the tile ({x}, {y}) lies in the rock round a place, and is of that ({Tiles.Of(wall).Name} on {Tiles.Of(ground).Name}).");
                    continue;
                }
                // The coast's own rock (decision 0163): near the water the land's rock is the coast's, on the beach's sand under the open sky and on that sand under a roof further in; and in the shallows it stands on
                // the sea's own ground.
                BiomeAt at = plan.Map.At(x, y);
                ZoneRule zone = plan.Rules.Zones[at.Zone];
                ushort coastSand = biome.Flat || at.Coast == 0 ? Tiles.None : at.Coast == BiomeMap.CoastOpen ? plan.Rules.Biomes[zone.Strand].Ground : zone.CoastGround;
                // Where two lands run into each other (decision 0173): the rock of the one or of the other, and along some of it the border's own; and the floor likewise.
                BiomeRule of = plan.Rules.Biomes[at.Of], on = plan.Rules.Biomes[at.On];
                BorderRule? border = at.Border != 0 ? plan.Rules.Borders[at.Border - 1] : null;
                if (wall != Tiles.None)
                {
                    bool rock = at.Coast == 0 ? (border != null ? wall == border.Wall : wall == of.Wall || wall == of.SeamWall) && ground == Tiles.Named(Tiles.Of(wall).Under)!.Id
                        : biome.Flat ? wall == zone.CoastWall && ground == biome.Ground
                        : (wall == zone.CoastWall || wall == of.SeamWall) && ground == coastSand;
                    if (!rock) Check.That(false, $"Seed {seed}: the wall at ({x}, {y}) is {biome.Kind.Name}'s rock on its own ground, or the coast's on its sand or in its sea ({Tiles.Of(wall).Name} on {Tiles.Of(ground).Name}).");
                    continue;
                }
                if (ground != Tiles.None && ground != on.Ground && (ground != on.PatchGround && !on.Grounds.Any(g => g.Ground == ground && g.Lies(x, y, seed)) || at.Strewn) && ground != coastSand && (border == null || ground != border.Ground))
                    Check.That(false, $"Seed {seed}: the floor at ({x}, {y}) is {biome.Kind.Name}'s ground or its patch ({Tiles.Of(ground).Name}).");
                if (ground != Tiles.None) open[plan.Map.At(x, y).Biome] = open.GetValueOrDefault(plan.Map.At(x, y).Biome) + 1;
                // What lies loose reads the four tiles beside it: at the edge of what was made, they are not all here.
                if (obj is Tiles.None or Tiles.Torch || new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) }.Any(t => world.ChunkAt(t.Item1, t.Item2) == null)) continue;
                // What the sea has brought, or somebody has hidden at it, lies where the finds' own plan says (decision 0168).
                if (obj is >= Tiles.SeaChest and <= Tiles.LastFind)
                {
                    int root = Tiles.RootOf(obj, world.GetState(TileLayer.Object, x, y), x);
                    (int sx, int sy) = Washed.SquareOf(root, y);
                    Check.That(plan.Washed!.In(sx, sy, FindLies.Sand) is { } a && (a.X, a.Y) == (root, y) || plan.Washed.In(sx, sy, FindLies.Shallows) is { } b && (b.X, b.Y) == (root, y), $"Seed {seed}: what lies at ({x}, {y}) ({Tiles.Of(obj).Name}) is a find where the plan has one.");
                    continue;
                }
                // Nor does a chest somebody left in the caves (decision 0212).
                if (Tiles.IsHomeChest(obj))
                {
                    int west = x - Tiles.PartOf(obj, world.GetState(TileLayer.Object, x, y)).East;
                    Check.That(plan.Caches!.In(Num.FloorDiv(west, Caches.Across), Num.FloorDiv(y, Caches.Across)) is { Runs: false } c && (c.X, c.Y) == (west, y), $"Seed {seed}: the chest at ({x}, {y}) lies where the plan has one.");
                    continue;
                }
                ushort[] beside = [.. new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }.Select(d => Tiles.RockOf(world.GetTile(TileLayer.Wall, x + d.Item1, y + d.Item2)))];
                // By the rules of the land whose floor it is; and where a border has things of its own, by those too (decision 0173).
                Litter[] loose = border != null ? [.. border.Loose, .. on.Loose] : on.Loose;
                ushort[] round = [.. new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }.Select(d => world.IsWall(x + d.Item1, y + d.Item2) ? Tiles.None : world.GetTile(TileLayer.Ground, x + d.Item1, y + d.Item2))];
                bool allowed = loose.Any(rule => (rule.Coloured ? rule.Object + Tiles.UnderglowHue(x, y) : rule.Object) == obj && (rule.Ground == Tiles.None || rule.Ground == ground) && (rule.In == null || rule.In.Over(x, y, seed)) && rule.Where switch
                {
                    LooseWhere.Beside => beside.Contains(rule.Beside),
                    LooseWhere.AwayFromWalls => beside.All(w => w == Tiles.None),
                    LooseWhere.AtWater => round.Contains(rule.Beside),
                    LooseWhere.AtShore => round.Any(g => g != ground),
                    LooseWhere.Within => round.All(g => g == ground),
                    _ => true,
                });
                // A thing two tiles long (decision 0164): its west piece with its east piece on the next tile, on the rule's ground both.
                foreach (Litter rule in loose)
                {
                    if (rule.East == Tiles.None || (obj != rule.Object && obj != rule.East)) continue;
                    // (Of basalt both pieces are the one kind, and which piece a tile is, its state says: decision 0172.)
                    bool west = Tiles.IsBroad[obj] ? Tiles.PartOf(obj, world.GetState(TileLayer.Object, x, y)).East == 0 : obj == rule.Object;
                    int other = west ? x + 1 : x - 1;
                    allowed = ground == rule.Ground && world.GetTile(TileLayer.Ground, other, y) == rule.Ground && world.GetTile(TileLayer.Wall, other, y) == Tiles.None
                        && world.GetTile(TileLayer.Object, other, y) == (west ? rule.East : rule.Object);
                }
                if (!allowed) Check.That(false, $"Seed {seed}: what lies at ({x}, {y}) ({Tiles.Of(obj).Name}) is laid there by a loose rule of {biome.Kind.Name}.");
            }
        }
        return open;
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
            // The first cave alone holds a workbench and a stone pick (EveryWorldBeginsInACaveOfItsOwn);
            // more lies within a short walk of it, for torches, fences and a sword.
            Check.That(roots >= 5 && stones >= 8, $"Seed {seed}: within {FirstLoopSteps} steps of the start lie roots ({roots}, 5 wanted: the first cave's own) and loose stones ({stones}, 8: its six and more).");

            int lying = 0, besideRock = 0;
            foreach (Chunk chunk in world.Chunks)
            {
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
                    ushort obj = chunk.Tiles(TileLayer.Object)[i];
                    // In the first area; the ring's own rules are held by TheTilesAreTheirBiomes.
                    if (obj is not (Tiles.Roots or Tiles.LooseStones) || plan.Room.Covers(x, y) || LaidAt(plan, x, y) || (long)x * x + (long)y * y >= (long)Plan.Radius * Plan.Radius) continue;
                    lying++;
                    Check.That(world.IsOpen(x, y), $"Seed {seed}: what lies loose at ({x}, {y}) lies on open ground.");
                    ushort wanted = obj == Tiles.Roots ? Tiles.EarthWall : Tiles.StoneWall;
                    bool beside = new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.Any(d => Tiles.RockOf(world.GetTile(TileLayer.Wall, x + d.Item1, y + d.Item2)) == wanted);
                    if (beside) besideRock++;
                    else Check.That(obj == Tiles.LooseStones && new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }.All(d => !world.IsWall(x + d.Item1, y + d.Item2)),
                        $"Seed {seed}: roots lie beside earth and loose stones beside stone, or else loose stones on open floor away from walls ({x}, {y}).");
                }
            }
            Check.That(lying > 100 && besideRock > lying / 2, $"Seed {seed}: much lies loose in the cave ({lying}), most of it at the foot of its own rock ({besideRock}).");
        }
    }

    // The owner, 31 December 2026: "Starting room should not have a fence? A little more random layout perhaps? But always some branches/roots and rocks." (decision 0248)
    [Test]
    public static void EveryWorldBeginsInACaveOfItsOwn()
    {
        // What a workbench and a stone pick need, from the tables, against what the roots and loose stones of the first cave leave when struck: so a new player is never stuck, whatever the cave round it holds (decision 0037).
        RecipeKind[] first = [Recipes.Named("workbench")!, Recipes.Named("stone-pick")!];
        int Needed(string item) => first.Sum(r => r.Needs.Where(n => n.Item == item).Sum(n => n.Count));
        int Left(ushort tile, string item) => Tiles.Of(tile).Drops == item ? Tiles.Of(tile).DropCount : 0;
        var shapes = new HashSet<string>();
        (int least, int most, double dimmest) = (int.MaxValue, 0, 0);
        for (int seed = 1; seed <= 600; seed++)
        {
            var plan = new Plan(seed);
            var world = new World(seed);
            StartRoom room = plan.Room;
            for (int cy = Floor(StartRoom.OriginY - 3); cy <= Floor(StartRoom.OriginY + StartRoom.Height + 2); cy++)
                for (int cx = Floor(StartRoom.OriginX - 3); cx <= Floor(StartRoom.OriginX + StartRoom.Width + 2); cx++)
                    world.AddChunk(ChunkGen.Make(plan, cx, cy));
            void Fails(string what) => Check.That(false, $"Seed {seed}: {what}");
            HashSet<(int, int)> open = [.. room.Open], within = Walkable(world, plan.Start, lowThingsStop: true);
            if (room.Roots.Count * Left(Tiles.Roots, "wood") < Needed("wood")) Fails($"its roots ({room.Roots.Count}) leave the wood a workbench and a stone pick need ({Needed("wood")}).");
            if (room.Stones.Count * Left(Tiles.LooseStones, "stone") < Needed("stone")) Fails($"its loose stones ({room.Stones.Count}) leave the stone they need ({Needed("stone")}).");
            foreach ((IReadOnlyList<(int X, int Y)> places, ushort what) in new[] { (room.Roots, Tiles.Roots), (room.Stones, Tiles.LooseStones), (room.Torches, Tiles.Torch) })
                foreach ((int x, int y) in places)
                    if (world.GetTile(TileLayer.Object, x, y) != what || !within.Contains((x, y)) && what != Tiles.Torch) Fails($"what lies at ({x}, {y}) is there, and can be walked to.");
            int dim = 0;
            foreach ((int x, int y) in open)
            {
                if (world.IsWall(x, y)) Fails($"its floor is open ({x}, {y}).");
                ushort lies = world.GetTile(TileLayer.Object, x, y);
                if (lies != Tiles.None && !room.Roots.Contains((x, y)) && !room.Stones.Contains((x, y)) && !room.Torches.Contains((x, y))) Fails($"nothing else lies in it ({Tiles.Of(lies).Name} at ({x}, {y})).");
                if (!room.Torches.Any(t => (t.X - x) * (t.X - x) + (t.Y - y) * (t.Y - y) <= 36)) dim++;
            }
            dimmest = Math.Max(dimmest, dim / (double)open.Count);
            if (dim > open.Count / 5) Fails($"a torch burns within six tiles of nearly all of it, but for its ways out ({dim} of {open.Count} tiles have none).");
            if (!room.Torches.Any(t => t.X * t.X + t.Y * t.Y <= 20)) Fails("and near where the player begins.");
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                    if (!open.Contains((x, y)) || world.GetTile(TileLayer.Object, x, y) != Tiles.None) Fails("the player begins on clear floor.");
            if (room.Earth.Count == 0) Fails("earth stands in it, to dig.");
            if (room.Doors.Count != 3) Fails("three ways lead out of it.");
            foreach ((int x, int y) in room.Doors.Concat(room.Outside))
                if (!within.Contains((x, y))) Fails($"the way out by ({x}, {y}) can be walked, and on past it into the cave.");
            (least, most) = (Math.Min(least, open.Count), Math.Max(most, open.Count));
            shapes.Add(string.Join(" ", open.OrderBy(t => t)));
        }
        Console.WriteLine($"  the first cave of 600 worlds: {least} to {most} tiles of floor; the dimmest has {100 * dimmest:0} % of it farther than six tiles from a torch");
        Check.Equal(600, shapes.Count, "No two worlds begin in the same cave.");
        Check.That(least >= 100 && most <= 240, $"And none is small or large, its ways out with it ({least} to {most} tiles).");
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
            // Chunks of the first area and its rim, of the band, where the island's lands meet beside it, of each land's
            // middle, of its strand and its shallows, and far out at sea.
            ZoneRule zone = plan.Rules.Zones[^1];
            List<(int X, int Y)> tiles =
            [
                (0, 0), (-16, 0), (32, -48), (-96, 16), (80, 80), (112, 0), (-60, -100), (150, 40), (-40, 170),
                .. zone.Lands.Select(plan.Map.MiddleOf), plan.Map.MiddleOf(zone.Strand), plan.Map.MiddleOf(zone.Sea[0].Biome), plan.Map.MiddleOf(zone.Sea[1].Biome),
                (plan.Map.Island!.Reach + 200, 64),
            ];
            foreach ((int cx, int cy) in tiles.Select(t => (Num.FloorDiv(t.X, Chunk.Size), Num.FloorDiv(t.Y, Chunk.Size))))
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

    // The members of Math, MathF, double and float that give the same bits on every machine: IEEE makes square
    // roots exact, and the rest are comparisons, signs and constants. Anything else (a sine, a power, Round,
    // Atan2, an estimate) may differ by machine or by .NET, and generation may not use it.
    static readonly string[] AllowedMaths =
        ["Sqrt", "Abs", "Min", "Max", "Floor", "Clamp", "Sign", "MaxValue", "MinValue", "Epsilon", "PositiveInfinity", "NegativeInfinity", "NaN", "IsNaN", "IsFinite"];

    // Content's files of the world's tables, which generation reads.
    static readonly string[] TableFiles =
    [
        "BiomeKind.cs", "Biomes.cs", "Zone.cs", "WorldShape.cs", "IslandShape.cs", "WorldTables.cs", "NoiseRule.cs", "LooseRule.cs", "LooseWhere.cs", "FeltRule.cs", "FeltOver.cs",
        "StructureKind.cs", "Structures.cs", "StructureForm.cs", "StructureSite.cs", "StructureLetter.cs", "StructurePiece.cs",
        "GrownRule.cs", "HollowRule.cs", "KeyPlace.cs",
    ];

    // What a file's code does with maths that may differ by machine: a member not allowed, Math's members taken in
    // by name, or Math under another name (an alias, which would hide M.Atan2 from the scan: the review of
    // milestone 12, N6). How many allowed members it uses is counted.
    static List<string> MathsRefused(string code, ref int seen)
    {
        var refused = new List<string>();
        if (System.Text.RegularExpressions.Regex.IsMatch(code, @"using\s+static\s+System\s*\.\s*(Math|MathF|Double|Single)\b"))
            refused.Add("takes Math's members in by name");
        if (System.Text.RegularExpressions.Regex.IsMatch(code, @"using\s+\w+\s*=\s*(global\s*::\s*)?System\s*\.\s*(Math|MathF|Double|Single)\b"))
            refused.Add("calls Math by another name");
        var member = new System.Text.RegularExpressions.Regex(@"\b(?:System\s*\.\s*)?(Math|MathF|double|float|Double|Single)\s*\.\s*(\w+)");
        foreach (System.Text.RegularExpressions.Match m in member.Matches(code))
        {
            if (AllowedMaths.Contains(m.Groups[2].Value)) seen++;
            else refused.Add($"uses {m.Groups[1].Value}.{m.Groups[2].Value}, which may give other bits on another machine");
        }
        return refused;
    }

    [Test]
    public static void NothingInGenerationUsesMathsThatDiffersByMachine()
    {
        // The scan itself sees what it is for.
        int none = 0;
        Check.Equal(1, MathsRefused("double a = Math.Atan2(y, x);", ref none).Count, "The scan refuses Math.Atan2.");
        Check.That(MathsRefused("using M = System.Math; double a = M.Atan2(y, x);", ref none).Any(r => r.Contains("another name", StringComparison.Ordinal)), "And Math under another name.");
        Check.That(MathsRefused("global using M = global::System.MathF;", ref none).Count == 1, "Global or not.");
        Check.That(MathsRefused("using static System.Math;", ref none).Count == 1, "And Math's members taken in by name.");
        Check.Equal(0, MathsRefused("double r = Math.Sqrt(x * x + y * y);", ref none).Count, "Not a square root.");

        // Generation's files and the world's tables; and an alias anywhere in Game.Sim, where a global one would
        // reach generation.
        string[] files =
        [
            .. Directory.EnumerateFiles(Repo.PathOf("src", "Game.Sim", "Gen"), "*.cs", SearchOption.AllDirectories),
            .. TableFiles.Select(f => Repo.PathOf("src", "Game.Sim", "Content", f)),
        ];
        int seen = 0;
        foreach (string file in files)
        {
            Check.That(File.Exists(file), $"{Path.GetFileName(file)} is there to be read.");
            string code = LayersTests.CodeOf(file);
            Check.That(!code.Contains("StableMath", StringComparison.Ordinal), $"{Path.GetFileName(file)} takes no sine, cosine or power, StableMath's included.");
            foreach (string refused in MathsRefused(code, ref seen)) Check.Fail($"{Path.GetFileName(file)} {refused}.");
        }
        foreach (string file in Directory.EnumerateFiles(Repo.PathOf("src", "Game.Sim"), "*.cs", SearchOption.AllDirectories))
            if (System.Text.RegularExpressions.Regex.IsMatch(LayersTests.CodeOf(file), @"using\s+\w+\s*=\s*(global\s*::\s*)?System\s*\.\s*(Math|MathF|Double|Single)\b"))
                Check.Fail($"{Path.GetFileName(file)} calls Math by another name, which a global using would carry into generation.");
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
        foreach ((string name, int salt, int octaves) in Parts.Salts.Concat(rules.Salts).Concat(new StructureRules(WorldTables.Game, rules).Salts))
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
            ("a native creature that is not", WorldTables.Game with { Biomes = [hollows with { Native = "dragon" }, .. Biomes.All.Skip(1)] }),
            ("a felt tile that is not", WorldTables.Game with { Biomes = [hollows with { Felt = new() { Counts = [("cheese", 1)], AtLeast = 9 } }, .. Biomes.All.Skip(1)] }),
            ("a felt tile weighed at none", WorldTables.Game with { Biomes = [hollows with { Felt = new() { Counts = [("earth-wall", 0)], AtLeast = 9 } }, .. Biomes.All.Skip(1)] }),
            ("a felt tile named twice", WorldTables.Game with { Biomes = [hollows with { Felt = new() { Counts = [("loam", 1), ("loam", 2)], AtLeast = 9 } }, .. Biomes.All.Skip(1)] }),
            ("a felt line of no tiles", WorldTables.Game with { Biomes = [hollows with { Felt = new() { Counts = [], AtLeast = 9 } }, .. Biomes.All.Skip(1)] }),
            ("a felt line felt at nothing", WorldTables.Game with { Biomes = [hollows with { Felt = new() { Counts = [("loam", 1)], AtLeast = 0 } }, .. Biomes.All.Skip(1)] }),
            ("a zone the shape has not", WorldTables.Game with { Biomes = [.. Biomes.All, hollows with { Name = "lost", Zone = "nowhere" }] }),
            ("a zone with no biome", WorldTables.Game with { Zones = [.. WorldShape.Zones.Take(1), new Zone { Name = "empty", Outer = 200 }, .. WorldShape.Zones.Skip(1)] }),
            ("a first area of another size", WorldTables.Game with { Zones = [WorldShape.Zones[0] with { Outer = 80 }, .. WorldShape.Zones.Skip(1)] }),
            ("an edge to the world", WorldTables.Game with { Zones = [WorldShape.Zones[0], WorldShape.Zones[1] with { Outer = 400 }] }),
            ("two biomes of one name", WorldTables.Game with { Biomes = [.. Biomes.All, hollows] }),
            ("hollows in the first area", WorldTables.Game with { Biomes = [hollows with { Hollows = new() { Count = 2 } }, .. Biomes.All.Skip(1)] }),
            ("hollows larger than a plot holds", WorldTables.Game with { Biomes = [.. Biomes.All.Select(b => b.Name == "mossdeep" ? b with { Hollows = new() { Count = 1, Smallest = 3, Largest = 40 } } : b)] }),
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

    [Test]
    public static void ATestStructureFromTheTableAloneIsPlacedAndLaid()
    {
        // A hut of rimstone, written as text, standing in every plot of a test biome: no code changed outside the table.
        StructureKind hut = new()
        {
            Name = "test-hut", Title = "Test hut", Form = StructureForm.Stamp,
            Sites = [new() { Biome = "slate-test", OneIn = 1 }],
            Rows = ["%%%%%", "%GGG%", "%G@G%", "%GLG%", "%%+%%"],
        };
        WorldTables tables = TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Slate) with { Structures = [hut] };
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed, tables);
            int slate = plan.Rules.IndexOf("slate-test"), kind = plan.Structures.IndexOf("test-hut");
            List<Laid> huts = plan.PlacedIn(-TestTables.RingOuter - 16, -TestTables.RingOuter - 16, TestTables.RingOuter + 16, TestTables.RingOuter + 16);
            Check.That(huts.Count >= 5 && huts.All(h => h.Kind == kind), $"Seed {seed}: the test hut stands in the ring, and nothing else does ({huts.Count}).");
            foreach (Laid laid in huts)
            {
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                        if (plan.Map.At(x, y).Biome != slate)
                            Check.That(false, $"Seed {seed}: the hut at ({laid.X}, {laid.Y}) stands wholly in the test biome, ({x}, {y}) too.");
                // Its chunks hold it as it was laid: rimstone walls on rimstone ground, the test biome's floor of rimstone ground, a torch.
                var world = new World(seed);
                for (int cy = Num.FloorDiv(laid.Y, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height - 1, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(laid.X, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width - 1, Chunk.Size); cx++)
                        world.AddChunk(ChunkGen.Make(plan, cx, cy));
                int torches = 0;
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                    {
                        Check.Equal(laid.At(x, y), (world.GetTile(TileLayer.Ground, x, y), world.GetTile(TileLayer.Wall, x, y), world.GetTile(TileLayer.Object, x, y)), $"Seed {seed}: the hut's tile ({x}, {y}) is in its chunk as it was laid.");
                        if (world.GetTile(TileLayer.Object, x, y) == Tiles.Torch) torches++;
                    }
                Check.Equal(Tiles.RimstoneWall, world.GetTile(TileLayer.Wall, laid.X, laid.Y), "Its corner is a rimstone wall.");
                Check.Equal(1, torches, $"Seed {seed}: the hut holds its light, a torch: the test biome lays nothing that glows.");
                Check.Equal((Tiles.RimstoneGround, Tiles.None, Tiles.None), (world.GetTile(TileLayer.Ground, laid.Go.X, laid.Go.Y), world.GetTile(TileLayer.Wall, laid.Go.X, laid.Go.Y), world.GetTile(TileLayer.Object, laid.Go.X, laid.Go.Y)),
                    $"Seed {seed}: where it stands the player is the test biome's ground.");
            }
        }
        Check.Equal(-1, new Plan(1).Structures.IndexOf("test-hut"), "With the game's own tables it is nowhere.");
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
        Check.That(!session.Mobs.All.Any(m => Beginning.Holds(session, m.Body)), "Nobody lives in the cave a game begins in.");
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
