// Tests of natural places (milestone 16, decisions 0070 to 0076): their tiles first. Still water is ground that is an
// edge (decision 0071): feet stop at it as at a pit, a shot flies over it, nothing is built on it, and /go never lands
// in it. Every new letter lays what the table says. Then the ringed form (decision 0070): a place is whole, its bands
// lie in order and are each one piece, what blocks never cuts the walk from the door, what is strewn keeps its rule,
// its doors are on its edge with the place to stand just inside, and a rule that will not do is refused.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Gen.Forms;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PlaceTests
{
    const int TS = World.TS;

    // A bank of earth, a pool of still water two tiles across, and a bank beyond it; a skywell's spring below.
    static readonly TextMap Pool = new(
        "##################",
        "#.......~~.......#",
        "#..@....~~.......#",
        "#.......~~.......#",
        "#.......==.......#",
        "##################");

    [Test]
    public static void FeetStopAtStillWaterAndAShotFliesOverIt()
    {
        World world = Pool.ToWorld();
        foreach ((int x, int y) in new[] { (8, 1), (9, 2), (8, 4) })
        {
            Check.Equal(Layers.Edge, Collision.At(world, x, y), $"Water at ({x}, {y}) is an edge: it stops feet and nothing else.");
            Check.That(Body.Blocked(world, x, y), $"And a body cannot step onto it at ({x}, {y}).");
            Check.That(!world.IsOpen(x, y), $"And it is nowhere to stand ({x}, {y}).");
        }
        Check.That(Tiles.IsEdge[Tiles.StillWater] && Tiles.IsEdge[Tiles.SpringWater] && !Tiles.IsEdge[Tiles.Silt], "Both waters are edges, and their banks are not.");

        var body = new Body { X = 3.5 * TS, Y = 2.5 * TS, HalfW = 4, HalfH = 3 };
        for (int i = 0; i < 180; i++) body.Step(world, 72 * Body.Drag, 0, Body.Drag, GameSession.Tick);
        Check.Near(8 * TS - 4, body.X, 0.01, "Walking east into the pool, a body stops at the water's edge.");

        var play = new Play(Pool).Give(Items.WoodBow).Hold(Items.WoodBow).AimAt(16, 2.5).Use();
        play.Step(GameSession.Tick);
        Check.Equal(1, play.Session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = play.Session.Flight.All[0];
        play.Use(false);
        double furthest = 0;
        Check.That(play.StepUntil(() =>
        {
            furthest = Math.Max(furthest, arrow.X);
            return play.Session.Flight.All.Count == 0;
        }, 3), "The arrow comes to an end.");
        Check.That(furthest > 11 * TS, $"It flew over the water and on beyond it (to {furthest / TS:0.0} tiles).");
    }

    [Test]
    public static void NothingIsPlacedOnWaterAndGoNeverLandsInIt()
    {
        var play = new Play(Pool);
        foreach (ushort kind in new[] { Tiles.StoneWall, Tiles.Torch, Tiles.Workbench })
        {
            Check.That(!play.Session.Building.CanPlace(Tiles.Of(kind), 8, 2), $"No {Tiles.Of(kind).Name} is placed on still water.");
            Check.That(!play.Session.Building.CanPlace(Tiles.Of(kind), 9, 4), $"Nor on spring water.");
            Check.That(play.Session.Building.CanPlace(Tiles.Of(kind), 6, 2), $"A {Tiles.Of(kind).Name} is placed on the bank.");
        }

        // A pool in a world made from a plan: /go to its middle stands the player on its bank, never in it.
        GameSession s = NewGame.Start(1);
        (int px, int py) = (TileOf(s.Player.Body.X), TileOf(s.Player.Body.Y));
        // Generation's ground near the start, flooded with water: the world is what /go stands the player on.
        (int wx, int wy) = ChunkGen.OpenNear(s.Generation.Plan!, s.Generation.Plan!.Map.At(px, py).Biome, px + 4, py + 4, 8)!.Value;
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
                if (s.World.IsOpen(wx + i, wy + j)) s.World.SetTile(TileLayer.Ground, wx + i, wy + j, Tiles.StillWater);
        Note went = Run(s, $"/go {wx} {wy}");
        (int lx, int ly) = (TileOf(s.Player.Body.X), TileOf(s.Player.Body.Y));
        Check.That(went.Kind == NoteKind.Reply, $"/go to a pool's middle goes: {went.Text}");
        Check.That(s.World.GetTile(TileLayer.Ground, lx, ly) != Tiles.StillWater && s.World.IsOpen(lx, ly), $"It stands the player on its bank ({lx}, {ly}), not in the water.");
        Check.That(Math.Max(Math.Abs(lx - wx), Math.Abs(ly - wy)) >= 3, "Past the water, which reaches two tiles from the middle.");

        static int TileOf(double at) => (int)Math.Floor(at / TS);
    }

    [Test]
    public static void EveryNewLetterLaysWhatTheTableSays()
    {
        (char Letter, ushort Ground)[] grounds =
        [
            ('~', Tiles.StillWater), ('=', Tiles.SpringWater), ('_', Tiles.Silt), ('-', Tiles.SkySilt),
            ('"', Tiles.Grass), ('^', Tiles.SkyGrass), ('\'', Tiles.SkyPetalfall),
        ];
        foreach ((char letter, ushort ground) in grounds)
        {
            Check.Equal((ground, Tiles.None, Tiles.None), Letters.Fixed(letter), $"'{letter}' lays {Tiles.Of(ground).Name}, and nothing on it.");
            Check.Equal((ground, Tiles.None, Tiles.None), TextMap.Meaning(letter), $"A text map reads '{letter}' as {Tiles.Of(ground).Name}.");
            Check.That(Letters.Known(letter), $"'{letter}' is a letter of the table, which a structure's legend may not take.");
        }
        // Under the sky or not: one fact of one tile, which a band chooses by naming its ground.
        foreach ((char letter, ushort ground) in grounds)
            Check.Equal("=-^'".Contains(letter), Tiles.IsSky[ground], $"'{letter}' is {(Tiles.IsSky[ground] ? "" : "not ")}open to the sky.");
        Check.That(TileSounds.ByFamily.ContainsKey("grass") && TileSounds.ByFamily.ContainsKey("water") && TileSounds.ByFamily.ContainsKey("leaf") && TileSounds.ByFamily.ContainsKey("bough"),
            "The new families have their sounds, with names that exist.");
    }

    // ---- The ringed form ----

    // A walled pool: a shell of turfrock cut through at its door, a bank, still water; and a bank one deep with a tree
    // strewn on every tile of it, which would cut the walk at once but for the guard.
    static readonly StructureKind Walled = new()
    {
        Name = "walled-pool", Title = "Walled pool", Form = StructureForm.Ringed,
        Legend =
        [
            new() { Letter = 'T', Wall = "turfrock-wall" }, new() { Letter = 'n', Ground = "silt" },
            new() { Letter = 'w', Ground = "still-water" }, new() { Letter = 'l', Ground = "still-water", Object = "pale-lily" },
        ],
        Ringed = new()
        {
            Lobes = 2, Smallest = 5, Largest = 6, Step = 3, Strays = 1, Doors = 2,
            Bands = [new('T', 1), new('n', 1), new('w', 0)],
            Strewn = [new() { Letter = 'l', On = 'w', OneIn = 4, Most = 3 }],
        },
    };

    static readonly StructureKind Thicket = new()
    {
        Name = "thicket", Title = "Thicket", Form = StructureForm.Ringed,
        Legend =
        [
            new() { Letter = 'n', Ground = "grass" }, new() { Letter = 'w', Ground = "still-water" },
            new() { Letter = 'y', Ground = "grass", Object = "blossom-tree" },
        ],
        Ringed = new()
        {
            Lobes = 3, Smallest = 5, Largest = 6, Step = 3, Strays = 1, Doors = 2,
            Bands = [new('n', 1), new('w', 0)],
            Strewn = [new() { Letter = 'y', On = 'n', OneIn = 1 }],
        },
    };

    static IEnumerable<StructureKind> RingedKinds => Structures.All.Where(k => k.Form == StructureForm.Ringed).Append(Walled).Append(Thicket);

    const int Lays = 2000;

    // What a laid place's letter is: '?' outside it, a door, or a tile of it with its band (by its letter, or -1 for a
    // way in or the place to stand), whether it is a wall, whether feet stand on it, and whether it is under the sky.
    readonly record struct Read(bool Place, int Band, bool Wall, bool Stands, bool Sky, bool Strewn);

    // A reader of one kind's letters, each worked out once.
    static Func<char, Read> Reader(StructureKind kind)
    {
        var known = new Dictionary<char, Read>();
        return letter => known.TryGetValue(letter, out Read read) ? read : known[letter] = ReadOf(kind, letter);
    }

    static Read ReadOf(StructureKind kind, char letter)
    {
        RingedRule rule = kind.Ringed!;
        if (letter is '?' or '+') return new Read(false, -1, false, false, false, false);
        if (letter is 'G' or '@') return new Read(true, -1, false, true, false, false);
        int band = Array.FindIndex(rule.Bands, b => b.Letter == letter);
        RingStrewn? strewn = rule.Strewn.FirstOrDefault(s => s.Letter == letter);
        if (strewn != null) band = Array.FindIndex(rule.Bands, b => b.Letter == strewn.On);
        (ushort g, ushort w, ushort o) = Letters.Lay(letter, null, kind.Legend)!.Value;
        bool blocks = o != Tiles.None && Tiles.Of(o).Blocks;
        return new Read(true, band, w != Tiles.None, w == Tiles.None && !Tiles.NoFooting(g) && !blocks, Tiles.IsSky[g], strewn != null);
    }

    // How deep each tile of a place is: one more than the fewest steps to any of eight neighbours to a tile outside it.
    static int[,] DepthOf(string[] rows, Func<char, bool> place)
    {
        int w = rows[0].Length, h = rows.Length;
        var depth = new int[w, h];
        var edge = new Queue<(int, int)>();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (!place(rows[y][x])) continue;
                bool outline = false;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        outline |= x + dx < 0 || y + dy < 0 || x + dx >= w || y + dy >= h || !place(rows[y + dy][x + dx]);
                if (outline)
                {
                    depth[x, y] = 1;
                    edge.Enqueue((x, y));
                }
            }
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, ny = y + dy;
                    if (nx < 0 || ny < 0 || nx >= w || ny >= h || !place(rows[ny][nx]) || depth[nx, ny] != 0) continue;
                    depth[nx, ny] = depth[x, y] + 1;
                    edge.Enqueue((nx, ny));
                }
        }
        return depth;
    }

    // How many pieces a set of tiles is in, joined four ways.
    static int Pieces(HashSet<(int X, int Y)> tiles)
    {
        var left = new HashSet<(int, int)>(tiles);
        int pieces = 0;
        while (left.Count > 0)
        {
            pieces++;
            var stack = new Stack<(int X, int Y)>();
            (int, int) first = left.First();
            left.Remove(first);
            stack.Push(first);
            while (stack.Count > 0)
            {
                (int x, int y) = stack.Pop();
                foreach ((int, int) n in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                    if (left.Remove(n)) stack.Push(n);
            }
        }
        return pieces;
    }

    static string Median(List<int> values)
    {
        values.Sort();
        return $"{values[0]}, {values[values.Count / 2]}, {values[^1]}";
    }

    [Test]
    public static void ARingedPlaceIsWholeAndItsBandsLieInOrder()
    {
        _ = new StructureRules(WorldTables.Game with { Structures = [.. Structures.All, Walled, Thicket] }, new BiomeRules(WorldTables.Game));
        foreach (StructureKind kind in RingedKinds)
        {
            Func<char, Read> reader = Reader(kind);
            RingedRule rule = kind.Ringed!;
            List<int> across = [], down = [], tiles = [];
            for (int seed = 0; seed < Lays; seed++)
            {
                string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out _);
                int w = rows[0].Length, h = rows.Length;
                across.Add(w);
                down.Add(h);
                Check.That(w <= StructureRules.Across(kind) && h <= StructureRules.Across(kind), $"A {kind.Name} is never wider nor higher than Across says ({w} by {h}).");
                bool Place(char c) => reader(c).Place;
                // The rectangle is the place's box and a ring of '?' (or a door) round it.
                for (int x = 0; x < w; x++)
                    Check.That(!Place(rows[0][x]) && !Place(rows[h - 1][x]), "The rectangle's top and bottom rows hold nothing of the place.");
                for (int y = 0; y < h; y++)
                    Check.That(!Place(rows[y][0]) && !Place(rows[y][w - 1]), "Nor its first and last columns.");
                Check.That(Enumerable.Range(0, w).Any(x => Place(rows[1][x])) && Enumerable.Range(0, w).Any(x => Place(rows[h - 2][x]))
                    && Enumerable.Range(0, h).Any(y => Place(rows[y][1])) && Enumerable.Range(0, h).Any(y => Place(rows[y][w - 2])), "And the place touches the ring on every side: the rectangle is its box and a tile.");

                int[,] depth = DepthOf(rows, Place);
                var all = new HashSet<(int, int)>();
                var byBand = new HashSet<(int, int)>[rule.Bands.Length];
                for (int k = 0; k < byBand.Length; k++) byBand[k] = [];
                int deepest = 0;
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        Read read = reader(rows[y][x]);
                        if (!read.Place) continue;
                        all.Add((x, y));
                        int band = Ringed.BandOf(rule.Bands, depth[x, y]);
                        Check.That(read.Band < 0 || read.Band == band, $"A tile of a {kind.Name} at depth {depth[x, y]} is of band {band}, not {read.Band} (seed {seed}).");
                        byBand[band].Add((x, y));
                        deepest = Math.Max(deepest, depth[x, y]);
                    }
                tiles.Add(all.Count);
                Check.That(Pieces(all) == 1, $"Every tile of a {kind.Name} is joined to every other (seed {seed}).");
                Check.That(byBand[^1].Any(t => depth[t.Item1, t.Item2] == deepest), $"Its last band holds its middle (seed {seed}).");
                for (int k = 0; k < byBand.Length; k++)
                {
                    char letter = rule.Bands[k].Letter;
                    if (!reader(letter).Stands || byBand[k].Count == 0) continue;
                    Check.That(Pieces(byBand[k]) == 1, $"The band '{letter}' of a {kind.Name}, which feet stand on, is one piece joined four ways (seed {seed}).");
                }
            }
            Console.WriteLine($"    {kind.Name}: across {Median(across)}; down {Median(down)}; tiles {Median(tiles)} (least, median, most of {Lays} lays)");
        }
    }

    // The tiles feet stand on in a laid place, and those reached from '@' four ways over them.
    static (HashSet<(int X, int Y)> Stands, HashSet<(int X, int Y)> Reached) Walk(Func<char, Read> reader, string[] rows)
    {
        var stands = new HashSet<(int X, int Y)>();
        (int, int) go = (-1, -1);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[0].Length; x++)
            {
                if (rows[y][x] == '@') go = (x, y);
                if (reader(rows[y][x]) is { Place: true, Stands: true }) stands.Add((x, y));
            }
        var reached = new HashSet<(int X, int Y)> { go };
        var stack = new Stack<(int X, int Y)>([go]);
        while (stack.Count > 0)
        {
            (int x, int y) = stack.Pop();
            foreach ((int, int) n in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                if (stands.Contains(n) && reached.Add(n)) stack.Push(n);
        }
        return (stands, reached);
    }

    [Test]
    public static void WhatBlocksNeverCutsTheWalk()
    {
        foreach (StructureKind kind in RingedKinds)
        {
            Func<char, Read> reader = Reader(kind);
            int strewnBlocking = 0, floods = 0, lays = 0;
            for (int seed = 0; seed < Lays; seed++)
            {
                string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out int flooded);
                floods += flooded;
                lays++;
                (HashSet<(int X, int Y)> stands, HashSet<(int X, int Y)> reached) = Walk(reader, rows);
                Check.That(reached.Count == stands.Count, $"Every tile of a {kind.Name} feet stand on is walked to from its door's place to stand, water and what blocks never stepped on (seed {seed}: {reached.Count} of {stands.Count}).");
                foreach (string row in rows)
                    foreach (char c in row)
                        if (reader(c) is { Strewn: true, Stands: false, Band: >= 0 } read && reader(kind.Ringed!.Bands[read.Band].Letter).Stands) strewnBlocking++;
            }
            if (kind == Thicket) Check.That(strewnBlocking > 0, $"A bank one deep, a tree strewn on every tile of it, still has some trees ({strewnBlocking}), the walk kept whole by giving up the rest.");
            Console.WriteLine($"    {kind.Name}: {strewnBlocking / (double)lays:0.0} things that block strewn a lay, {floods / (double)lays:0.0} floods of the guard");
        }
    }

    [Test]
    public static void WhatIsStrewnKeepsItsRule()
    {
        foreach (StructureKind kind in RingedKinds)
        {
            Func<char, Read> reader = Reader(kind);
            RingedRule rule = kind.Ringed!;
            var fewest = new int[rule.Strewn.Length];
            var shortLays = new int[rule.Strewn.Length];
            Array.Fill(fewest, int.MaxValue);
            for (int seed = 0; seed < Lays; seed++)
            {
                string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out _);
                int w = rows[0].Length, h = rows.Length;
                // The tiles inside each door: never strewn.
                var inside = new HashSet<(int, int)>();
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        if (rows[y][x] == '+') inside.Add(x == 0 ? (1, y) : x == w - 1 ? (w - 2, y) : y == 0 ? (x, 1) : (x, h - 2));
                for (int s = 0; s < rule.Strewn.Length; s++)
                {
                    RingStrewn strewn = rule.Strewn[s];
                    var put = new List<(int X, int Y)>();
                    for (int y = 0; y < h; y++)
                        for (int x = 0; x < w; x++)
                            if (rows[y][x] == strewn.Letter) put.Add((x, y));
                    fewest[s] = Math.Min(fewest[s], put.Count);
                    if (strewn.OneIn == 0 && put.Count < strewn.Least) shortLays[s]++;
                    if (strewn.Most > 0) Check.That(put.Count <= strewn.Most, $"A {kind.Name} strews at most {strewn.Most} '{strewn.Letter}' ({put.Count}, seed {seed}).");
                    foreach ((int x, int y) in put)
                    {
                        Check.That(!inside.Contains((x, y)), $"Nothing is strewn on the tile inside a door of a {kind.Name} (seed {seed}).");
                        foreach ((int ox, int oy) in put)
                            if ((ox, oy) != (x, y))
                                Check.That(Math.Max(Math.Abs(ox - x), Math.Abs(oy - y)) >= strewn.Apart, $"No two '{strewn.Letter}' of a {kind.Name} are nearer than {strewn.Apart} (seed {seed}).");
                    }
                }
                // Nothing is strewn off its band: every strewn letter's tile is of its band by depth (ARingedPlaceIsWhole...
                // reads that); here, '@' and the ways in are never written over.
                Check.That(rows.Sum(r => r.Count(c => c == '@')) == 1, $"A {kind.Name} keeps its one place to stand (seed {seed}).");
            }
            for (int s = 0; s < rule.Strewn.Length; s++)
            {
                RingStrewn strewn = rule.Strewn[s];
                Console.WriteLine($"    {kind.Name}: '{strewn.Letter}' at fewest {fewest[s]} in a lay, under its least in {shortLays[s]} of {Lays}");
                // A count is given Ringed.Tries tiles a thing: in a crowded band one may find none, seldom, and never two.
                if (strewn.OneIn == 0 && kind != Thicket)
                    Check.That(shortLays[s] * 100 <= Lays && fewest[s] >= strewn.Least - 1,
                        $"A {kind.Name} strews at least {strewn.Least} '{strewn.Letter}' in all but one lay in a hundred, and never two short ({shortLays[s]} short, fewest {fewest[s]}).");
            }
        }
    }

    [Test]
    public static void ADoorIsOnTheEdgeAndThePlaceToStandIsJustInside()
    {
        foreach (StructureKind kind in RingedKinds)
        {
            Func<char, Read> reader = Reader(kind);
            RingedRule rule = kind.Ringed!;
            bool walled = rule.Bands.Any(b => reader(b.Letter).Wall);
            for (int seed = 0; seed < Lays; seed++)
            {
                string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out _);
                int w = rows[0].Length, h = rows.Length;
                List<Door> doors = Door.In(rows);
                int plus = rows.Sum(r => r.Count(c => c == '+'));
                Check.Equal(rule.Doors, plus, $"A {kind.Name} has {rule.Doors} door(s) (seed {seed}).");
                Check.Equal(plus, doors.Count, $"Each on the rectangle's edge and none at a corner (seed {seed}).");
                Check.That(doors.Select(d => (d.Dx, d.Dy)).Distinct().Count() == doors.Count, $"Two doors are on two sides (seed {seed}).");
                (HashSet<(int X, int Y)> stands, HashSet<(int X, int Y)> reached) = Walk(reader, rows);
                (int gx, int gy) = Enumerable.Range(0, h).SelectMany(y => Enumerable.Range(0, w).Select(x => (x, y))).Single(t => rows[t.y][t.x] == '@');
                Check.That(stands.Contains((gx, gy)), $"The place to stand is on ground feet stand on (seed {seed}).");
                foreach (Door door in doors)
                {
                    // Inward from the door: ways cut through any wall band, then ground feet stand on, which the walk reaches.
                    int x = door.X - door.Dx, y = door.Y - door.Dy;
                    while (rows[y][x] == 'G' && !reached.Contains((x, y)))
                    {
                        Check.That(walled, $"A way is cut in only through a band of wall (seed {seed}).");
                        (x, y) = (x - door.Dx, y - door.Dy);
                    }
                    Check.That(reached.Contains((x, y)), $"From each door of a {kind.Name}, a way in leads onto ground the place to stand is walked to from (seed {seed}).");
                }
                if (walled)
                    Check.That(doors.All(d => rows[d.Y - d.Dy][d.X - d.Dx] == 'G'), $"The wall of a {kind.Name} is cut through inside each door (seed {seed}).");
                else
                    Check.That(doors.Any(d => rows[d.Y - d.Dy][d.X - d.Dx] == '@'), $"With no wall, the place to stand is the tile just inside a door (seed {seed}).");
            }
        }
    }

    [Test]
    public static void ARingedRuleThatWillNotDoIsRefusedWithASentence()
    {
        StructureKind skywell = Structures.Named("skywell")!;
        RingedRule well = skywell.Ringed!;
        void Refused(string why, StructureKind kind, string words)
        {
            string? said = null;
            try
            {
                _ = new StructureRules(WorldTables.Game with { Structures = [kind] }, new BiomeRules(WorldTables.Game));
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.Contains(words, StringComparison.Ordinal), $"{why}, with a sentence that says so: \"{said}\"");
        }
        StructureKind With(RingedRule rule) => skywell with { Ringed = rule };
        Refused("A ringed place with no rule is refused", skywell with { Ringed = null }, "says how it grows");
        Refused("No lobes", With(well with { Lobes = 0 }), "a lobe at least");
        Refused("A lobe of a tile", With(well with { Smallest = 1 }), "a lobe at least");
        Refused("Its largest under its smallest", With(well with { Largest = 6 }), "a lobe at least");
        Refused("A step under 0", With(well with { Step = -1 }), "a lobe at least");
        Refused("Three doors", With(well with { Doors = 3 }), "one door or two");
        Refused("Lobes that would part", With(well with { Step = 14 }), "may part or pinch");
        Refused("No bands", With(well with { Bands = [] }), "has bands");
        Refused("A band 0 deep that is not the last", With(well with { Bands = [new('m', 0), new('w', 0)] }), "at least a tile deep");
        Refused("A last band with a depth", With(well with { Bands = [new('m', 2), new('w', 3)] }), "at least a tile deep");
        Refused("A band of a letter that means nothing", With(well with { Bands = [new('m', 2), new('z', 0)] }), "means nothing");
        Refused("A band of a letter relative to a biome", With(well with { Bands = [new('m', 2), new('G', 0)] }), "a letter it cannot be");
        Refused("A band that lays an object", With(well with { Bands = [new('m', 2), new('x', 0)] }), "lays an object");
        Refused("A wall inside a band that is not", skywell with { Legend = [.. skywell.Legend, new() { Letter = 'T', Wall = "turfrock-wall" }], Ringed = well with { Bands = [new('m', 2), new('T', 1), new('w', 0)] } }, "outer shell only");
        Refused("Water inside the walls, where the doors lead", With(well with { Bands = [new('w', 2), new('m', 0)], Strewn = [] }), "feet do not stand on");
        Refused("A floor named", skywell with { Floor = "grass" }, "names no floor");
        Refused("Strewn on no band", With(well with { Strewn = [new() { Letter = 'x', On = 'z', OneIn = 3 }] }), "no band of it");
        Refused("Strewn with no object", With(well with { Strewn = [new() { Letter = 'a', On = 'a', OneIn = 3 }] }), "not an object on its band's own ground");
        Refused("Strewn on another band's ground", With(well with { Strewn = [new() { Letter = 'q', On = 'a', OneIn = 3 }] }), "not an object on its band's own ground");
        Refused("A count with its most under its least", With(well with { Strewn = [new() { Letter = 'x', On = 'a', Least = 4, Most = 2 }] }), "from its least to its most");
        // The sky of a place is whole: a bank of silt that is not under the sky, inside sky grass, is a moat.
        Refused("A skywell with silt for its bank", skywell with { Legend = [.. skywell.Legend, new() { Letter = 'u', Ground = "silt" }, new() { Letter = 'U', Ground = "silt", Object = "reeds" }], Ringed = well with { Bands = [new('m', 2), new('a', 2), new('u', 1), new('w', 0)], Strewn = [] } }, "no moat");
        Check.That(StructureRules.Across(Structures.Named("meadow")!) <= Plots.Size - 2 * Plots.Reach, "A meadow fits a plot's room.");
    }

    [Test]
    public static void TheSkyOfAPlaceIsWhole()
    {
        // In every lay of the game's places, no ground that is not under the sky lies as deep as a tile that is, or deeper.
        foreach (StructureKind kind in Structures.All.Where(k => k.Form == StructureForm.Ringed))
        {
            Func<char, Read> reader = Reader(kind);
            for (int seed = 0; seed < Lays; seed++)
            {
                string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out _);
                int[,] depth = DepthOf(rows, c => reader(c).Place);
                int least = int.MaxValue;
                var notSky = new List<int>();
                for (int y = 0; y < rows.Length; y++)
                    for (int x = 0; x < rows[0].Length; x++)
                    {
                        Read read = reader(rows[y][x]);
                        if (!read.Place || rows[y][x] is 'G' or '@') continue;
                        if (read.Sky) least = Math.Min(least, depth[x, y]);
                        else notSky.Add(depth[x, y]);
                    }
                if (least == int.MaxValue) continue;
                Check.That(notSky.All(d => d < least), $"In a {kind.Name}, nothing not under the sky lies as deep as its sky (seed {seed}).");
            }
        }
    }

    static Note Run(GameSession s, string line)
    {
        Note? answer = null;
        void Heard(Note note) => answer = note;
        s.Noted += Heard;
        s.Commands.Run(line);
        s.Noted -= Heard;
        return answer ?? throw new InvalidOperationException($"'{line}' was not answered.");
    }
}
