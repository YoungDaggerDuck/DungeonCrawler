// Strewing by rules of nature (decision 0080; milestone 17, step 4): the new fields of a strewn line, each by a place
// of its own made for the test, and what holds of every natural place of the game through the change.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Gen.Forms;

namespace Tests.Game;

public static class NatureTests
{
    // A place's rows with everything strewn taken back to the band it was strewn on: its shape, bands, doors and ways in.
    static ulong ShapeOf(StructureKind kind, string[] rows)
    {
        var back = new Dictionary<char, char>();
        foreach (RingStrewn strewn in kind.Ringed!.Strewn)
        {
            back[strewn.Letter] = strewn.On;
            foreach (string row in strewn.Rows)
                foreach (char letter in row.Replace("?", "")) back[letter] = strewn.On;
        }
        // A patch (decision 0095) lies in a band, as a pool does.
        foreach (RingPool patch in kind.Ringed.Patches) back[patch.Letter] = patch.On;
        // A pool lies in a band, and what is strewn on the pool lies in it too: both go back to that band's letter.
        if (kind.Ringed.Pool is { } pool)
        {
            back[pool.Letter] = pool.On;
            foreach (char letter in back.Keys.ToArray())
                if (back[letter] == pool.Letter) back[letter] = pool.On;
        }
        ulong h = 14695981039346656037UL;
        foreach (string row in rows)
        {
            foreach (char letter in row) h = (h ^ (back.TryGetValue(letter, out char band) ? band : letter)) * 1099511628211UL;
            h = (h ^ '\n') * 1099511628211UL;
        }
        return h;
    }

    [Test]
    public static void EveryShapeAndDoorIsAsItWas()
    {
        // A place's lobes and doors are drawn as they were, in the same order, from the same generator: 500 lays of
        // each natural place give version 63's rows once what is strewn is taken back to its band. The hashes are from
        // the code before strewing changed.
        var was = new Dictionary<string, ulong>
        {
            ["glade"] = 0x0ed80d70424ce84bUL,
            ["pond"] = 0xdaf8c9abba63f291UL,
            ["meadow"] = 0x1078f1c866ce0e9dUL,
            ["grove"] = 0x55259b6a61987d2aUL,
            // The skywell grown broader for its shore of sand, its spring laid as a pond (decisions 0104, 0105), then sand to its rock (0108), and then no two of a size (0173).
            ["skywell"] = 0x62f4de5496a336e0UL,
            // Where moss and ash meet (decisions 0175 and 0176).
            ["silverlea"] = 0x3c953bfed021d74aUL,
            ["warmwater"] = 0x9866684e48aa9a3fUL,
        };
        var now = new Dictionary<string, ulong>();
        // (Not the hollows in the rock, which are shaped by the layer they lie in: decision 0182.)
        // (Nor the sites, decision 0213, which are looked at by what they must have: SiteTests.)
        foreach (StructureKind kind in Structures.All.Where(k => k.Ringed is { Room: null } && !k.Small))
        {
            ulong h = 14695981039346656037UL;
            for (int seed = 0; seed < 500; seed++) h = (h ^ ShapeOf(kind, Ringed.Lay(kind, new Mulberry32(seed), out _, out _))) * 1099511628211UL;
            now[kind.Name] = h;
        }
        foreach ((string name, ulong h) in now)
            Check.That(was.TryGetValue(name, out ulong pinned) && pinned == h, $"The shapes and doors of 500 lays of a {name} are as they were pinned (0x{h:x16}).");
    }

    [Test]
    public static void NoTwoOasesAreAlikeAndEachHasItsSpring()
    {
        // The owner, 26 December 2026, of a map with its places all over it alike: "too rigid and not random enough". So an oasis is broad or narrow, and lies this way or that; its spring it has always, and palms by it (decisions 0108 and 0173).
        StructureKind kind = Structures.Named("skywell")!;
        var sizes = new List<(int Wide, int High)>();
        int camps = 0, least = int.MaxValue;
        for (int seed = 0; seed < 400; seed++)
        {
            string[] rows = Ringed.Lay(kind, new Mulberry32(seed * 7919 + 11), out _, out _);
            int water = Of(rows, "wJH").Count, palms = Of(rows, "x").Count, sand = rows.Sum(r => r.Count(c => c != '?'));
            sizes.Add((rows[0].Length, rows.Length));
            least = Math.Min(least, water);
            if (Of(rows, "T").Count > 0) camps++;
            Check.That(water >= 30, $"Oasis {seed} has its spring ({water} tiles of water in {sand}, {rows[0].Length} by {rows.Length}).");
            Check.That(palms >= 3, $"Oasis {seed} has palms by it ({palms}).");
        }
        Console.WriteLine($"    400 oases: {sizes.Min(s => s.Wide)} to {sizes.Max(s => s.Wide)} tiles across and {sizes.Min(s => s.High)} to {sizes.Max(s => s.High)} down, {sizes.Distinct().Count()} sizes; the smallest spring {least} tiles; somebody camped at {camps}");
        Check.That(sizes.Distinct().Count() > 100, "No two of them are of a size, as good as.");
        Check.That(camps is > 200 and < 320, $"Somebody has camped at two of three ({camps} of 400).");
    }

    // ---- Places made for these tests: grass round sky grass, one of them with a bank of silt and a spring in its middle.

    static readonly StructureLetter[] Legend =
    [
        new() { Letter = 'm', Ground = "grass" }, new() { Letter = 'a', Ground = "sky-grass" },
        new() { Letter = 'n', Ground = "sky-silt" }, new() { Letter = 'w', Ground = "spring-water" },
        new() { Letter = 'u', Ground = "sky-grass", Object = "leaf-tree" }, new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" },
        new() { Letter = 'c', Ground = "sky-grass", Object = "bush" }, new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
        new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" }, new() { Letter = 'X', Ground = "grass", Object = "bush" },
        new() { Letter = 'I', Ground = "grass", Object = "flowers" }, new() { Letter = 'q', Ground = "sky-silt", Object = "reeds" },
        new() { Letter = 'l', Ground = "spring-water", Object = "pale-lily" },
        new() { Letter = '1', Ground = "sky-grass", Object = "bush" }, new() { Letter = '2', Ground = "sky-grass", Object = "boulder" },
        new() { Letter = '3', Ground = "sky-grass", Object = "bush" },
    ];

    static StructureKind Dry(params RingStrewn[] strewn) => new()
    {
        Name = "test-lea", Title = "Test lea", Form = StructureForm.Ringed, Sites = [new() { Biome = "mossdeep", OneIn = 4 }], Legend = Legend,
        Ringed = new() { Lobes = 2, Smallest = 12, Largest = 13, Step = 6, Strays = 1, Lies = RingLies.Across, Doors = 2, Bands = [new('m', 3), new('a', 0)], Strewn = strewn },
    };

    static StructureKind Wet(params RingStrewn[] strewn) => new()
    {
        Name = "test-well", Title = "Test well", Form = StructureForm.Ringed, Sites = [new() { Biome = "mossdeep", OneIn = 4 }], Legend = Legend,
        Ringed = new() { Lobes = 2, Smallest = 13, Largest = 14, Step = 6, Strays = 1, Lies = RingLies.Across, Bands = [new('m', 3), new('a', 5), new('n', 1), new('w', 0)], Strewn = strewn },
    };

    const int Lays = 200;

    // A kind the world's tables take, laid so many times: each lay's rows.
    static IEnumerable<(int Seed, string[] Rows)> LaysOf(StructureKind kind, int lays = Lays)
    {
        _ = new StructureRules(WorldTables.Game with { Structures = [.. Structures.All, kind] }, new BiomeRules(WorldTables.Game));
        for (int seed = 0; seed < lays; seed++) yield return (seed, Ringed.Lay(kind, new Mulberry32(seed * 7919 + 11), out _, out _));
    }

    static List<(int X, int Y)> Of(string[] rows, string letters)
    {
        var found = new List<(int, int)>();
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
                if (letters.Contains(rows[y][x])) found.Add((x, y));
        return found;
    }

    static int Apart((int X, int Y) a, (int X, int Y) b) => Math.Max(Math.Abs(a.X - b.X), Math.Abs(a.Y - b.Y));

    // The least distance from a tile to any tile holding one of some letters; a great number if there is none.
    static int Nearest(string[] rows, (int X, int Y) from, string letters, int within = 9)
    {
        int best = 99;
        for (int y = Math.Max(0, from.Y - within); y <= Math.Min(rows.Length - 1, from.Y + within); y++)
            for (int x = Math.Max(0, from.X - within); x <= Math.Min(rows[0].Length - 1, from.X + within); x++)
                if (letters.Contains(rows[y][x])) best = Math.Min(best, Apart(from, (x, y)));
        return best;
    }

    [Test]
    public static void ALineInGroupsLaysStandsOfItsSizeWithinItsSpread()
    {
        // Two or three stands of two or three trees, each stand's trees within 2 of its first, no two trees side by
        // side, stands 12 apart. So the trees of a lay fall into at most three knots, each of at most three trees no
        // more than 4 across, and trees of different knots are 8 and more apart. With GroupsApart dropped from Free,
        // two stands run together; with the spread ignored, a knot is wider than 4.
        StructureKind kind = Dry(new RingStrewn { Letter = 'u', On = 'a', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 3, Spread = 2, Apart = 2, GroupsApart = 12 });
        int stands = 0, trees = 0;
        foreach ((int seed, string[] rows) in LaysOf(kind))
        {
            List<(int X, int Y)> all = Of(rows, "u");
            // Knots: trees within 4 of one another, joined.
            var knot = new int[all.Count];
            for (int i = 0; i < all.Count; i++) knot[i] = i;
            for (bool joined = true; joined;)
            {
                joined = false;
                for (int i = 0; i < all.Count; i++)
                    for (int j = 0; j < all.Count; j++)
                        if (knot[i] != knot[j] && Apart(all[i], all[j]) <= 4) (knot[j], joined) = (knot[i], true);
            }
            foreach (IGrouping<int, int> g in Enumerable.Range(0, all.Count).GroupBy(i => knot[i]))
            {
                stands++;
                trees += g.Count();
                Check.That(g.Count() <= 3, $"A stand is three trees at most ({g.Count()}, seed {seed}).");
                foreach (int i in g)
                    foreach (int j in g) Check.That(Apart(all[i], all[j]) <= 4, $"The trees of a stand are within its spread of its first (seed {seed}).");
            }
            for (int i = 0; i < all.Count; i++)
                for (int j = i + 1; j < all.Count; j++)
                {
                    Check.That(Apart(all[i], all[j]) >= 2, $"No two trees of the line are nearer than its Apart (seed {seed}).");
                    if (knot[i] != knot[j]) Check.That(Apart(all[i], all[j]) >= 8, $"Trees of two stands are 8 apart and more: stands are 12 apart, a tree 2 from its first (seed {seed}).");
                }
            Check.That(all.Count > 0 && knot.Distinct().Count() <= 3, $"A lay has one to three stands (seed {seed}).");
        }
        Console.WriteLine($"    {stands / (double)Lays:F1} stands a lay, {trees / (double)stands:F1} trees a stand");
        Check.That(trees >= stands * 2, $"A stand is two trees and more on the mean ({trees / (double)stands:F1}): a member finds its tile.");
    }

    [Test]
    public static void NearAndClearOfAreKeptByEveryThingLaid()
    {
        // Boulders; pebbles (tall grass stands for them) only within 1 of a boulder; flowers never within 3 of one.
        StructureKind kind = Dry(
            new RingStrewn { Letter = 'z', On = 'a', Least = 3, Most = 5, Apart = 6 },
            new RingStrewn { Letter = 'i', On = 'a', OneIn = 2, Near = "z", Within = 1 },
            new RingStrewn { Letter = 'v', On = 'a', OneIn = 3, Off = "zi", Clear = 3 });
        int near = 0, flowers = 0;
        foreach ((int seed, string[] rows) in LaysOf(kind))
        {
            foreach ((int X, int Y) tuft in Of(rows, "i"))
            {
                near++;
                Check.That(Nearest(rows, tuft, "z") <= 1, $"Every thing strewn near boulders is within 1 of one (seed {seed}, at {tuft}).");
            }
            foreach ((int X, int Y) flower in Of(rows, "v"))
            {
                flowers++;
                Check.That(Nearest(rows, flower, "zi") > 3, $"Nothing strewn clear of boulders and tufts by 3 is within 3 of one (seed {seed}, at {flower}).");
            }
        }
        Console.WriteLine($"    {near / (double)Lays:F1} tufts by boulders a lay, {flowers / (double)Lays:F1} flowers clear of them");
        Check.That(near > Lays * 4 && flowers > Lays * 40, "Both lines lay plenty: the rules do not starve them.");
    }

    [Test]
    public static void FromAndToKeepALineToItsDepth()
    {
        // Bushes on the outermost two rings of the sky grass, boulders five deep and deeper. The grass round the sky is
        // three deep, so a bush has grass within 2 of it and a boulder none within 3.
        StructureKind kind = Dry(
            new RingStrewn { Letter = 'c', On = 'a', OneIn = 6, From = 1, To = 2 },
            new RingStrewn { Letter = 'z', On = 'a', OneIn = 12, From = 5 });
        int bushes = 0, boulders = 0;
        foreach ((int seed, string[] rows) in LaysOf(kind))
        {
            foreach ((int X, int Y) bush in Of(rows, "c"))
            {
                bushes++;
                Check.That(Nearest(rows, bush, "mG@") <= 2, $"A bush laid one or two deep has the grass round the sky within 2 of it (seed {seed}, at {bush}).");
            }
            foreach ((int X, int Y) boulder in Of(rows, "z"))
            {
                boulders++;
                Check.That(Nearest(rows, boulder, "mG@") > 3, $"A boulder laid five deep and deeper has no grass of the rim within 3 of it (seed {seed}, at {boulder}).");
            }
        }
        Check.That(bushes > Lays * 5 && boulders > Lays * 5, $"Both lines lay plenty ({bushes} and {boulders}).");
    }

    [Test]
    public static void AStampIsLaidWholeOrNotAtAll()
    {
        // A log of three tiles, west to east, among trees thick enough that many a place for it is not free.
        StructureKind kind = Dry(
            new RingStrewn { Letter = 'u', On = 'a', OneIn = 5, Most = 60, Apart = 2 },
            new RingStrewn { Letter = '1', On = 'a', Rows = ["123"], Least = 3, Most = 5, Apart = 3 });
        int logs = 0;
        foreach ((int seed, string[] rows) in LaysOf(kind))
        {
            List<(int X, int Y)> ends = Of(rows, "1");
            logs += ends.Count;
            foreach ((int x, int y) in ends)
                Check.That(rows[y][x + 1] == '2' && rows[y][x + 2] == '3', $"A log's west end has its middle and its east end beside it (seed {seed}, at ({x}, {y})).");
            Check.That(Of(rows, "2").Count == ends.Count && Of(rows, "3").Count == ends.Count, $"No piece of a log lies without the others (seed {seed}).");
            for (int i = 0; i < ends.Count; i++)
                for (int j = i + 1; j < ends.Count; j++)
                    Check.That(Apart(ends[i], ends[j]) >= 3, $"No two logs are nearer than the line's Apart (seed {seed}).");
            Walked(rows, seed);
        }
        Console.WriteLine($"    {logs / (double)Lays:F1} logs a lay");
        Check.That(logs > Lays * 2, "Logs are laid: three to five wished for, most find room.");
    }

    [Test]
    public static void AStampThatMixesWhatBlocksWithWhatIsWalkedThroughKeepsTheGuardsCount()
    {
        // A bush with flowers beside it, laid as one stamp, then boulders one tile in two (review 2, M1: the guard
        // counted the flowers' tile as taken from the walk, so every boulder after that needed a flood was refused, 63 a
        // lay where 150 are laid; or one that closed off a pocket of just that many tiles was kept). As many boulders are
        // laid after the mixed stamp as after a stamp of the bush alone, and the walk reaches every tile.
        RingStrewn boulders = new() { Letter = 'z', On = 'a', OneIn = 2, Most = 150 };
        StructureKind alone = Dry(new RingStrewn { Letter = '1', On = 'a', Rows = ["1"], Least = 6, Most = 6, Apart = 3 }, boulders);
        StructureKind mixed = Dry(new RingStrewn { Letter = '1', On = 'a', Rows = ["1v"], Least = 6, Most = 6, Apart = 3 }, boulders);
        int afterAlone = 0, afterMixed = 0;
        foreach ((int _, string[] rows) in LaysOf(alone)) afterAlone += Of(rows, "z").Count;
        foreach ((int seed, string[] rows) in LaysOf(mixed))
        {
            afterMixed += Of(rows, "z").Count;
            foreach ((int x, int y) in Of(rows, "1")) Check.That(rows[y][x + 1] == 'v', $"The stamp is whole (seed {seed}).");
            Walked(rows, seed);
        }
        Console.WriteLine($"    boulders a lay: {afterAlone / (double)Lays:F1} after a stamp of a bush alone, {afterMixed / (double)Lays:F1} after one of a bush with flowers");
        Check.That(afterMixed * 100 >= afterAlone * 95, $"As many boulders are laid after a mixed stamp as after one that only blocks ({afterMixed / (double)Lays:F1} against {afterAlone / (double)Lays:F1} a lay).");
    }

    [Test]
    public static void ByTheWaterAndOffItsShore()
    {
        // Reeds only on silt with water at a side; lilies only on water with water on all eight sides.
        StructureKind kind = Wet(
            new RingStrewn { Letter = 'q', On = 'n', OneIn = 2, Where = RingWhere.AtWater },
            new RingStrewn { Letter = 'l', On = 'w', OneIn = 3, Where = RingWhere.OffShore });
        int reeds = 0, lilies = 0;
        foreach ((int seed, string[] rows) in LaysOf(kind))
        {
            foreach ((int x, int y) in Of(rows, "q"))
            {
                reeds++;
                Check.That("wl".Contains(rows[y][x + 1]) || "wl".Contains(rows[y][x - 1]) || "wl".Contains(rows[y + 1][x]) || "wl".Contains(rows[y - 1][x]), $"A reed at the water has water at a side (seed {seed}, at ({x}, {y})).");
            }
            foreach ((int x, int y) in Of(rows, "l"))
            {
                lilies++;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        Check.That("wl".Contains(rows[y + dy][x + dx]), $"A lily off shore has water on all eight sides (seed {seed}, at ({x}, {y})).");
            }
        }
        Check.That(reeds > Lays * 5 && lilies > Lays * 5, $"Both are laid ({reeds} reeds, {lilies} lilies).");
    }

    // Every tile feet stand on is walked to from '@', four ways.
    static void Walked(string[] rows, int seed, string blocks = "")
    {
        // In the tests' own places 'n' is silt; in the game's meadow and glade it is a young spruce, which blocks.
        // What is walked through or lies flat in the game's places (ferns, mushrooms, pebbles, leaf clumps, flowers of
        // every colour, blue spikes, the tall grasses of decision 0093) stands with the grass, and so do the meadow's
        // darker grass and bare earth (decision 0095: '*' and 'Z').
        string stands = string.Concat("maGnvIiq@FEMsKHxpURJVA6780*ZQ$!".Where(l => !blocks.Contains(l)));
        int width = rows[0].Length, height = rows.Length, all = 0, reached = 0;
        var seen = new bool[width * height];
        var queue = new Queue<(int X, int Y)>();
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                if (stands.Contains(rows[y][x])) all++;
                if (rows[y][x] == '@') (seen[y * width + x], _) = (true, 0);
                if (rows[y][x] == '@') queue.Enqueue((x, y));
            }
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            reached++;
            foreach ((int nx, int ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
            {
                if (nx < 0 || ny < 0 || nx >= width || ny >= height || seen[ny * width + nx] || !stands.Contains(rows[ny][nx])) continue;
                seen[ny * width + nx] = true;
                queue.Enqueue((nx, ny));
            }
        }
        Check.Equal(all, reached, $"Every tile feet stand on is walked to from the door (seed {seed}).");
    }

    [Test]
    public static void TheCheapGuardAgreesWithTheFlood()
    {
        // Trees as thick as they will go, and logs among them: a thing is kept with no flood where the ring round it all
        // stands, and by a flood otherwise. If the ring were read as four tiles and not eight, two things corner to
        // corner would close a pocket and the walk would fail here.
        StructureKind kind = Dry(
            new RingStrewn { Letter = 'u', On = 'a', OneIn = 2, Most = 400 },
            new RingStrewn { Letter = '1', On = 'a', Rows = ["123"], Least = 6, Most = 10 },
            new RingStrewn { Letter = 'X', On = 'm', OneIn = 2, Most = 200 });
        long floods = 0, trees = 0;
        _ = new StructureRules(WorldTables.Game with { Structures = [.. Structures.All, kind] }, new BiomeRules(WorldTables.Game));
        for (int seed = 0; seed < 500; seed++)
        {
            string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out int flooded);
            floods += flooded;
            trees += Of(rows, "u").Count;
            Walked(rows, seed);
        }
        Console.WriteLine($"    {trees / 500.0:F0} trees a lay as thick as they go, {floods / 500.0:F0} floods of the guard a lay");
        Check.That(trees > 500 * 60, $"The place is thick with trees ({trees / 500.0:F0} a lay).");
    }

    [Test]
    public static void TuningOneLineMovesNoOther()
    {
        // Each line draws from a generator of its own. So with the middle line's count changed, the line before it is
        // exactly as it was, and so is the line after it, which is on another band and names none of its letters.
        // (A line after it on its own band may move: tiles are taken.) With one generator for all, the last line moves.
        RingStrewn first = new() { Letter = 'u', On = 'a', Least = 3, Most = 5, Apart = 5 }, last = new() { Letter = 'I', On = 'm', OneIn = 4 };
        StructureKind few = Dry(first, new RingStrewn { Letter = 'v', On = 'a', Least = 5, Most = 10 }, last);
        StructureKind many = Dry(first, new RingStrewn { Letter = 'v', On = 'a', Least = 40, Most = 60 }, last);
        int moved = 0;
        foreach (((int seed, string[] a), (int _, string[] b)) in LaysOf(few).Zip(LaysOf(many)))
        {
            Check.That(Of(a, "u").SequenceEqual(Of(b, "u")), $"The line before the one tuned is as it was (seed {seed}).");
            Check.That(Of(a, "I").SequenceEqual(Of(b, "I")), $"The line after it, on another band, is as it was (seed {seed}).");
            if (Of(a, "v").Count != Of(b, "v").Count) moved++;
        }
        Check.That(moved > Lays * 9 / 10, "And the line tuned did change.");
    }

    [Test]
    public static void ACappedLineIsSpreadOverThePlace()
    {
        // One tile in three, twelve at most: in reading order the twelve would all lie in the place's north. Shuffled,
        // their mean row over many lays is the mean row of the band's own tiles, to within a tenth of the place's height.
        StructureKind kind = Dry(new RingStrewn { Letter = 'c', On = 'a', OneIn = 3, Most = 12, Apart = 2 });
        double laid = 0, band = 0, height = 0;
        int count = 0;
        foreach ((int seed, string[] rows) in LaysOf(kind))
        {
            List<(int X, int Y)> bushes = Of(rows, "c"), tiles = Of(rows, "ac");
            Check.Equal(12, bushes.Count, $"The line reaches its most (seed {seed}).");
            laid += bushes.Average(t => t.Y);
            band += tiles.Average(t => t.Y);
            height += rows.Length;
            count++;
        }
        Console.WriteLine($"    a capped line's mean row is {laid / count:F1}, its band's {band / count:F1}, of {height / count:F0} rows");
        Check.That(Math.Abs(laid - band) / count < height / count / 10, $"A capped line is spread over the place: its mean row ({laid / count:F1}) is its band's ({band / count:F1}) to within a tenth of the place's height.");
    }

    [Test]
    public static void ACountLineFindsItsTiles()
    {
        // Two boulders, and three tufts wished for within 1 of a boulder: sixteen tiles of some seven hundred. With its
        // tries drawn among the tiles that will do, the line reaches its least nearly always; drawn over the whole band,
        // eight tries would find one of them one time in five.
        StructureKind kind = Dry(
            new RingStrewn { Letter = 'z', On = 'a', Least = 2, Most = 2, Apart = 6, From = 3 },
            new RingStrewn { Letter = 'i', On = 'a', Least = 3, Most = 3, Near = "z", Within = 1 });
        int full = 0;
        foreach ((int _, string[] rows) in LaysOf(kind))
            if (Of(rows, "i").Count == 3) full++;
        Console.WriteLine($"    a narrow count line reaches its least in {full} of {Lays} lays");
        Check.That(full * 100 >= Lays * 95, $"A count line with tiles enough reaches its least in 95 lays of 100 ({full} of {Lays}).");
    }

    [Test]
    public static void StrewingTakesOneDraw()
    {
        // A place draws one number for all that is strewn in it. So the structure's generator, which goes on to draw
        // where the place stands, gives the same next number whatever the lines are: tuning a line never moves a place.
        StructureKind bare = Dry(), full = Dry(
            new RingStrewn { Letter = 'u', On = 'a', Least = 2, Most = 9, GroupLeast = 1, GroupMost = 3, Spread = 2 },
            new RingStrewn { Letter = 'v', On = 'a', OneIn = 3 }, new RingStrewn { Letter = 'X', On = 'm', OneIn = 5, Most = 4 });
        for (int seed = 0; seed < 50; seed++)
        {
            Mulberry32 a = new(seed), b = new(seed);
            string[] rowsA = Ringed.Lay(bare, a, out _, out _), rowsB = Ringed.Lay(full, b, out _, out _);
            Check.Equal(a.NextUInt(), b.NextUInt(), $"After a place is laid its generator's next number is the same whatever was strewn (seed {seed}).");
            Check.Equal(ShapeOf(full, rowsA), ShapeOf(full, rowsB), "And its shape and doors are the same.");
        }
        // No two lines of a place of the game share a generator, nor any the pool's.
        foreach (StructureKind kind in Structures.All.Where(k => k.Form == StructureForm.Ringed))
        {
            int[] numbers = [.. kind.Ringed!.Strewn.Select((s, i) => Parts.Strewn(i, s.Letter)), Parts.Pool];
            Check.Equal(numbers.Length, numbers.Distinct().Count(), $"Every line of a {kind.Name} strews from a generator of its own.");
        }
    }

    [Test]
    public static void AStrewnLineThatWillNotDoIsRefusedWithASentence()
    {
        void Refused(string why, StructureKind kind, string words)
        {
            string? said = null;
            try
            {
                _ = new StructureRules(WorldTables.Game with { Structures = [.. Structures.All, kind] }, new BiomeRules(WorldTables.Game));
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.Contains(words, StringComparison.Ordinal), $"{why}, with a sentence that says so: \"{said}\"");
        }
        Refused("Near a letter that means nothing", Dry(new RingStrewn { Letter = 'i', On = 'a', OneIn = 3, Near = "Z" }), "means nothing");
        Refused("Clear of a letter that means nothing", Dry(new RingStrewn { Letter = 'i', On = 'a', OneIn = 3, Off = "Q" }), "means nothing");
        Refused("Near within none", Dry(new RingStrewn { Letter = 'i', On = 'a', OneIn = 3, Near = "u", Within = 0 }), "within 1 to 8 tiles");
        Refused("Clear by more than a map counts", Dry(new RingStrewn { Letter = 'i', On = 'a', OneIn = 3, Off = "u", Clear = 9 }), "within 1 to 8 tiles");
        Refused("From deeper than to", Dry(new RingStrewn { Letter = 'i', On = 'a', OneIn = 3, From = 4, To = 2 }), "to one no shallower");
        Refused("A stamp of rows of two lengths", Dry(new RingStrewn { Letter = '1', On = 'a', Rows = ["123", "12"], Least = 1, Most = 1 }), "rows are of one length");
        Refused("A stamp without its letter", Dry(new RingStrewn { Letter = 'z', On = 'a', Rows = ["123"], Least = 1, Most = 1 }), "its own letter among them");
        Refused("A stamp with a letter of another band's ground", Dry(new RingStrewn { Letter = '1', On = 'a', Rows = ["1X3"], Least = 1, Most = 1 }), "not an object on its band's own ground");
        Refused("A stamp that closes in a tile feet stand on", Dry(new RingStrewn { Letter = '1', On = 'a', Rows = ["121", "2v3", "131"], Least = 1, Most = 1 }), "closes in a tile of its own");
        Refused("A group whose most is under its least", Dry(new RingStrewn { Letter = 'u', On = 'a', Least = 1, Most = 2, GroupLeast = 3, GroupMost = 2 }), "in groups of 1 or more, its least first");
        Refused("At the water in a place with none", Dry(new RingStrewn { Letter = 'i', On = 'a', OneIn = 3, Where = RingWhere.AtWater }), "by the water, and has none");
        Refused("Off shore on a band that is not water", Wet(new RingStrewn { Letter = 'q', On = 'n', OneIn = 3, Where = RingWhere.OffShore }), "which is not water");
    }

    // ---- The meadow's and the glade's trees, by rule (step 6).

    const string MeadowTrees = "uyBDNn", GladeTrees = "uYBNny"; // the kinds that ever grew there: only u and B do now

    static IEnumerable<(int Seed, string[] Rows)> LaysOfTheGames(string name)
    {
        StructureKind kind = Structures.Named(name)!;
        for (int seed = 0; seed < Lays; seed++) yield return (seed, Ringed.Lay(kind, new Mulberry32(seed * 7919 + 11), out _, out _));
    }

    [Test]
    public static void AMeadowsTreesStandAsTheOwnersDo()
    {
        // Decision 0090 (the owner: "rules to ensure variance but coherence so they grow in places that make sense, next to
        // similar ones, not necessarily in clusters but in similar areas"): only the owner's broadleaf and birch; each kind
        // to a side of the place, so a tree's nearest tree is mostly of its own kind; in stands and alone, spaced; the middle
        // open but for one lone tree at most; some ten to twenty-eight trees in all, eighteen on the mean.
        int least = int.MaxValue, most = 0, all = 0, lone = 0, both = 0, nearSame = 0, nearAll = 0;
        var kinds = new Dictionary<char, int>();
        foreach ((int seed, string[] rows) in LaysOfTheGames("meadow"))
        {
            List<(int X, int Y)> trees = Of(rows, MeadowTrees);
            (least, most, all) = (Math.Min(least, trees.Count), Math.Max(most, trees.Count), all + trees.Count);
            foreach ((int x, int y) in trees) kinds[rows[y][x]] = kinds.GetValueOrDefault(rows[y][x]) + 1;
            Check.That(Of(rows, "yDNnY").Count == 0, $"A meadow grows the broadleaf and the birch alone (seed {seed}).");
            Check.That(trees.Count is >= 10 and <= 28, $"A meadow has 10 to 28 trees ({trees.Count}, seed {seed}).");
            if (Of(rows, "u").Count > 0 && Of(rows, "B").Count > 0) both++;
            for (int i = 0; i < trees.Count; i++)
            {
                for (int j = i + 1; j < trees.Count; j++)
                {
                    Check.That(Apart(trees[i], trees[j]) >= 2, $"No two trees stand side by side (seed {seed}, at {trees[i]} and {trees[j]}).");
                    if (rows[trees[i].Y][trees[i].X] == 'u' && rows[trees[j].Y][trees[j].X] == 'u')
                        Check.That(Apart(trees[i], trees[j]) >= 4, $"No two broadleaves are nearer than 4 (seed {seed}, at {trees[i]} and {trees[j]}).");
                }
                // Its nearest tree, if one is within 8: of its own kind or not.
                (int X, int Y)? nearest = trees.Where(t => t != trees[i]).OrderBy(t => Apart(t, trees[i])).Cast<(int X, int Y)?>().FirstOrDefault();
                if (nearest is { } n && Apart(n, trees[i]) <= 8)
                {
                    nearAll++;
                    if (rows[n.Y][n.X] == rows[trees[i].Y][trees[i].X]) nearSame++;
                }
            }
            int middle = trees.Count(t => Nearest(rows, t, "m@GXI", 8) > 8);
            if (middle > 0) lone++;
            Check.That(middle <= 1, $"In the open middle of a meadow there is one tree at most ({middle}, seed {seed}).");
            Walked(rows, seed, "uBzc");
        }
        Console.WriteLine($"    a meadow has {least} to {most} trees, {all / (double)Lays:F1} on the mean: {string.Join(", ", kinds.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value / (double)Lays:F1}"))}; both kinds in {both} of {Lays}; a tree's nearest is of its kind {100.0 * nearSame / nearAll:F0} % of the time; a lone tree in the middle in {lone}");
        Check.That(both * 10 >= Lays * 9, $"Nine meadows in ten have both kinds ({both} of {Lays}).");
        Check.That(nearSame * 100 >= nearAll * 70, $"A tree's nearest tree is of its own kind seven times in ten and more: they grow in areas of their own ({100.0 * nearSame / nearAll:F0} %).");
        Check.That(nearSame * 100 <= nearAll * 97, $"But the two kinds meet mixed, not along a hedge ({100.0 * nearSame / nearAll:F0} %).");
        Check.That(lone > Lays / 10, "Some meadows have a lone tree in the middle.");
    }

    [Test]
    public static void AGladesTreesAreAMeadowsInSmall()
    {
        // A broadleaf or two on one side, a birch or a stand of up to three on the other (decision 0090).
        int birches = 0;
        foreach ((int seed, string[] rows) in LaysOfTheGames("glade"))
        {
            List<(int X, int Y)> trees = Of(rows, GladeTrees);
            int birch = Of(rows, "B").Count;
            if (birch > 0) birches++;
            Check.That(Of(rows, "yNnY").Count == 0, $"A glade grows the broadleaf and the birch alone (seed {seed}).");
            Check.That(Of(rows, "u").Count <= 2 && birch <= 3, $"Two broadleaves and three birches at most (seed {seed}).");
            for (int i = 0; i < trees.Count; i++)
                for (int j = i + 1; j < trees.Count; j++)
                    Check.That(Apart(trees[i], trees[j]) >= 2, $"No two trees of a glade stand side by side (seed {seed}).");
            Check.That(trees.Count is >= 1 and <= 5, $"A glade has one to five trees ({trees.Count}, seed {seed}).");
            Walked(rows, seed, "uB");
        }
        Console.WriteLine($"    of {Lays} glades, {birches} have birches");
        Check.That(birches > Lays / 2, "Most glades have birches.");
    }

    // ---- What lies and grows among the trees, and the flowers in their patches (step 11).

    [Test]
    public static void WhatGrowsInAMeadowKeepsToWhatItGrowsBy()
    {
        // A log is whole wherever it lies; pebbles lie round boulders; ferns, mushrooms and leaf clumps keep to trees,
        // logs and stumps; bushes keep to the rim; and the things that stop feet leave every tile walked to.
        const string by = MeadowTrees + "12354T";
        var counts = new Dictionary<char, int>();
        foreach ((int seed, string[] rows) in LaysOfTheGames("meadow"))
        {
            foreach (string row in rows)
                foreach (char c in row) counts[c] = counts.GetValueOrDefault(c) + 1;
            foreach ((int x, int y) in Of(rows, "1"))
                Check.That(rows[y][(x + 1)..(x + 3)] == "23", $"A log's west piece has its middle and its east end east of it (seed {seed}, at ({x}, {y})).");
            foreach ((int x, int y) in Of(rows, "5"))
                Check.Equal('4', rows[y][x + 1], $"A short log's west piece has its east end beside it (seed {seed}).");
            Check.That(Of(rows, "2").Count == Of(rows, "1").Count && Of(rows, "3").Count == Of(rows, "1").Count && Of(rows, "4").Count == Of(rows, "5").Count, $"No piece of a log lies without its log (seed {seed}).");
            Check.That(Of(rows, "1").Count == 0 && Of(rows, "5").Count is >= 1 and <= 3 && Of(rows, "T").Count <= 2, $"One to three logs, each over two tiles (decision 0091), and two stumps at most (seed {seed}).");
            foreach ((int X, int Y) p in Of(rows, "s")) Check.That(Nearest(rows, p, "zwl") == 1, $"Pebbles lie against a boulder or at the pool's bank (seed {seed}, at {p}).");
            foreach ((int X, int Y) f in Of(rows, "F")) Check.That(Nearest(rows, f, by) <= 2, $"A fern grows within 2 of a tree, a log or a stump (seed {seed}, at {f}).");
            foreach ((int X, int Y) m in Of(rows, "M")) Check.That(Nearest(rows, m, "uBDN12354T") <= 2, $"Mushrooms grow within 2 of a grown tree, a log or a stump (seed {seed}, at {m}).");
            foreach ((int X, int Y) k in Of(rows, "K")) Check.That(Nearest(rows, k, by) <= 3, $"A leaf clump lies within 3 of a tree, a log or a stump (seed {seed}, at {k}).");
            foreach ((int X, int Y) c in Of(rows, "c")) Check.That(Nearest(rows, c, "m@GXIEHA", 5) <= 4, $"A bush on the sky's grass keeps within 4 of its rim (seed {seed}, at {c}).");
            foreach ((int X, int Y) z in Of(rows, "z12354T")) Check.That(Nearest(rows, z, MeadowTrees) >= 3, $"A boulder, a log or a stump lies clear of every tree by 2 (seed {seed}, at {z}).");
            Walked(rows, seed, "uyBDNnzc");
        }
        string Mean(string letters) => (letters.Sum(l => counts.GetValueOrDefault(l)) / (double)Lays).ToString("F1");
        Console.WriteLine($"    a meadow has, on the mean: logs {Mean("1")}, short logs {Mean("5")}, stumps {Mean("T")}, boulders {Mean("z")}, pebbles {Mean("s")}, bushes {Mean("c")} and {Mean("X")} on the fringe, ferns {Mean("F")} and {Mean("E")}, mushrooms {Mean("M")}, tall grass {Mean("i")}, leaf clumps {Mean("K")} and {Mean("H")}");
        Check.That(counts.GetValueOrDefault('5') > Lays && counts.GetValueOrDefault('z') >= 3 * Lays * 9 / 10 && counts.GetValueOrDefault('s') > Lays,
            "A meadow has a log, three boulders and more, and pebbles.");
        // What grows low is back, drawn again (decision 0127, the owner's: "less bare! Not overcrowded"): bushes, ferns and tall grass, some of each in
        // every meadow, and mushrooms and reeds in most. The older kinds are not strewn; and it has its patches of darker grass and of bare earth.
        // (No bush stands anywhere for now: the owner, 29 December 2026, decision 0194.)
        Check.That("Fi".All(c => counts.GetValueOrDefault(c) > 3 * Lays), "A meadow has ferns and tall grass, three and more of each on the mean.");
        Check.That("FiMq".Sum(c => counts.GetValueOrDefault(c)) < 45 * Lays, "And is not overcrowded.");
        Check.That(!"cXEK6780A".Any(c => counts.GetValueOrDefault(c) > 0), "A meadow strews none of the older undergrowth, and no bush.");
        Console.WriteLine($"    darker grass {Mean("*")} tiles and bare earth {Mean("Z")} on the mean");
        Check.That(counts.GetValueOrDefault('*') > 20 * Lays && counts.GetValueOrDefault('Z') > 5 * Lays, "A meadow has patches of darker grass and of bare earth.");
    }

    [Test]
    public static void FlowersStandInPatchesOfOneColour()
    {
        // The owner's flowers are patches of one kind with open grass between (review 2, S5 and S6). A species is a
        // letter (decision 0087), and a meadow's and a glade's are the starbloom and the sunburst alone (decision 0091):
        // no flower stands within 2 of the other kind; nine in ten have one of their own kind beside them (at random, at
        // this thickness, it would be about half); and they are a twelfth of the open grass or so.
        const string colours = "vx";
        foreach (string name in new[] { "meadow", "glade" })
        {
            int flowers = 0, beside = 0, open = 0, spikes = 0;
            var each = new Dictionary<char, int>();
            foreach ((int seed, string[] rows) in LaysOfTheGames(name))
            {
                List<(int X, int Y)> all = Of(rows, colours);
                open += Of(rows, "a" + colours + "ViKsFM").Count;
                spikes += Of(rows, "V").Count;
                foreach ((int X, int Y) f in all)
                {
                    char colour = rows[f.Y][f.X];
                    each[colour] = each.GetValueOrDefault(colour) + 1;
                    flowers++;
                    Check.That(Nearest(rows, f, colours.Replace(colour.ToString(), ""), 3) >= 3, $"No flower of a {name} stands within 2 of one of another colour (seed {seed}, at {f}).");
                    bool own = false;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            if ((dx != 0 || dy != 0) && f.Y + dy >= 0 && f.Y + dy < rows.Length && f.X + dx >= 0 && f.X + dx < rows[0].Length && rows[f.Y + dy][f.X + dx] == colour) own = true;
                    if (own) beside++;
                }
                Check.That(Of(rows, "pURJV").Count == 0, $"A {name} grows no other flowers (seed {seed}).");
            }
            double share = 100.0 * flowers / open, together = 100.0 * beside / flowers;
            Console.WriteLine($"    a {name} has {flowers / (double)Lays:F1} tiles of flowers on the mean, {share:F1} % of its open grass, {together:F0} % of them beside one of their own colour; {string.Join(", ", colours.Select(c => $"{c} {each.GetValueOrDefault(c) / (double)Lays:F1}"))}; blue spikes {spikes / (double)Lays:F1}");
            // (Up to 18 since art round 24: the owner's second picture, whose colouring they prefer, is strewn with flowers.)
            Check.That(share is >= 4 and <= 18, $"Flowers are 4 to 18 in a hundred of a {name}'s open grass ({share:F1}).");
            Check.That(together >= 85, $"Nine flowers in ten of a {name} have one of their own colour beside them ({together:F0} %).");
            Check.That(colours.All(c => each.GetValueOrDefault(c) > 0), $"Both kinds grow in some {name}.");
        }
    }
}
