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
            Check.Equal(Layers.Water, Collision.At(world, x, y), $"Water at ({x}, {y}) is an edge: it stops feet and nothing else.");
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

        // And a pond generation laid: /go to its middle lands on its bank, never in its water.
        GameSession planned = NewGame.Start(1);
        Plan plan = planned.Generation.Plan!;
        Laid pond = plan.Placed.First(l => plan.Structures.All[l.Kind].Kind.Name == "pond");
        (int mx, int my) = pond.Middle;
        Check.Equal(Tiles.StillWater, pond.At(mx, my)?.Ground, "The middle of seed 1's first pond is still water.");
        Note there = Run(planned, $"/go {mx} {my}");
        (int bx, int by) = (TileOf(planned.Player.Body.X), TileOf(planned.Player.Body.Y));
        Check.That(there.Kind == NoteKind.Reply && planned.World.IsOpen(bx, by) && !Tiles.IsEdge[planned.World.GetTile(TileLayer.Ground, bx, by)],
            $"/go to a pond's middle stands the player beside its water, at ({bx}, {by}): {there.Text}");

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
            new() { Letter = '9', Wall = "turf-earth-wall" }, new() { Letter = 'n', Ground = "silt" },
            new() { Letter = 'w', Ground = "still-water" }, new() { Letter = 'l', Ground = "still-water", Object = "pale-lily" },
        ],
        Ringed = new()
        {
            Lobes = 2, Smallest = 5, Largest = 6, Step = 3, Strays = 1, Doors = 2,
            Bands = [new('9', 1), new('n', 1), new('w', 0)],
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

    static IEnumerable<StructureKind> RingedKinds => Structures.All.Where(k => k.Ringed is { Room: null }).Append(Walled).Append(Thicket);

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
        return new Read(true, band, w != Tiles.None, w == Tiles.None && !Tiles.NoFooting(g) && !blocks && !kind.Legend.Any(l => l.Letter == letter && l.CutOff), Tiles.IsSky[g], strewn != null);
    }

    // How deep each tile of a place is: one more than the fewest steps to any of eight neighbours to a tile outside it.
    // True if the tile at (x, y) may join two tiles of its band that would meet only at their corners without it: one
    // of its band beside it across and one above or below.
    static bool Joins(string[] rows, int x, int y, Func<char, int> bandOf)
    {
        int band = bandOf(rows[y][x]);
        bool Is(int i, int j) => j >= 0 && j < rows.Length && i >= 0 && i < rows[0].Length && bandOf(rows[j][i]) == band;
        return (Is(x - 1, y) || Is(x + 1, y)) && (Is(x, y - 1) || Is(x, y + 1));
    }

    // True for a tile given up by a band inside its own as a spur (review 2, N1): no more than one of its four sides is
    // of a band deeper than its own.
    static bool Spur(string[] rows, int x, int y, Func<char, int> bandOf)
    {
        int band = bandOf(rows[y][x]);
        int Deeper(int i, int j) => j >= 0 && j < rows.Length && i >= 0 && i < rows[0].Length && bandOf(rows[j][i]) > band ? 1 : 0;
        return Deeper(x - 1, y) + Deeper(x + 1, y) + Deeper(x, y - 1) + Deeper(x, y + 1) <= 1;
    }

    static int[,] DepthOf(string[] rows, Func<char, bool> place)
    {
        // The outline 1 deep; within it the least sum of steps from the outline, 3 across or down and 4 corner to corner,
        // the outline itself 3, made whole tiles to the nearest (decision 0070, review 1, S1). Worked out here by a
        // search over the steps, not by the form's sweeps.
        int w = rows[0].Length, h = rows.Length;
        var distance = new int[w, h];
        var depth = new int[w, h];
        var queue = new PriorityQueue<(int X, int Y), int>();
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                distance[x, y] = int.MaxValue;
                if (!place(rows[y][x])) continue;
                bool outline = false;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        outline |= x + dx < 0 || y + dy < 0 || x + dx >= w || y + dy >= h || !place(rows[y + dy][x + dx]);
                if (!outline) continue;
                distance[x, y] = 3;
                queue.Enqueue((x, y), 3);
            }
        while (queue.TryDequeue(out (int X, int Y) at, out int d))
        {
            if (d > distance[at.X, at.Y]) continue;
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = at.X + dx, ny = at.Y + dy, step = dx != 0 && dy != 0 ? 4 : 3;
                    if ((dx, dy) == (0, 0) || nx < 0 || ny < 0 || nx >= w || ny >= h || !place(rows[ny][nx]) || d + step >= distance[nx, ny]) continue;
                    distance[nx, ny] = d + step;
                    queue.Enqueue((nx, ny), d + step);
                }
        }
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                if (distance[x, y] != int.MaxValue) depth[x, y] = (distance[x, y] + 1) / 3;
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
            int joined = 0, spurs = 0, placed = 0;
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
                        // A tile is of the band its depth says, or of the band outside it where it joins two of that band
                        // that met only at their corners, or where it was a spur of the band inside (review 2, N1).
                        bool spur = read.Band >= 0 && read.Band < band && Spur(rows, x, y, c => reader(c).Band);
                        Check.That(read.Band < 0 || read.Band == band || (read.Band < band && read.Band >= band - 2 && (Joins(rows, x, y, c => reader(c).Band) || spur)),
                            $"A tile of a {kind.Name} at depth {depth[x, y]} is of band {band}, not {read.Band} (seed {seed}).");
                        if (spur) spurs++;
                        else if (read.Band >= 0 && read.Band != band) joined++;
                        // And no spur is left: a tile of an inner band has two sides or more on it or deeper (a way in,
                        // cut through after, counted as on it).
                        if (read.Band >= 1)
                        {
                            int On(int i, int j) => reader(rows[j][i]) is { Place: true } n && (n.Band >= read.Band || n.Band < 0) ? 1 : 0;
                            Check.That(On(x - 1, y) + On(x + 1, y) + On(x, y - 1) + On(x, y + 1) > 1, $"No tile of a {kind.Name}'s inner band {read.Band} at ({x}, {y}) is a spur (seed {seed}).");
                        }
                        byBand[read.Band >= 0 ? read.Band : band].Add((x, y));
                        deepest = Math.Max(deepest, depth[x, y]);
                    }
                tiles.Add(all.Count);
                placed += all.Count;
                Check.That(Pieces(all) == 1, $"Every tile of a {kind.Name} is joined to every other (seed {seed}).");
                Check.That(byBand[^1].Any(t => depth[t.Item1, t.Item2] == deepest), $"Its last band holds its middle (seed {seed}).");
                for (int k = 0; k < byBand.Length; k++)
                {
                    char letter = rule.Bands[k].Letter;
                    if (!reader(letter).Stands || byBand[k].Count == 0) continue;
                    Check.That(Pieces(byBand[k]) == 1, $"The band '{letter}' of a {kind.Name}, which feet stand on, is one piece joined four ways (seed {seed}).");
                }
            }
            Console.WriteLine($"    {kind.Name}: across {Median(across)}; down {Median(down)}; tiles {Median(tiles)} (least, median, most of {Lays} lays); {joined} tiles joined a band outside theirs, {spurs} given up as spurs");
            Check.That(joined * 20 < placed, $"Few tiles of a {kind.Name} join a band outside theirs ({joined} of {placed}): where a band a tile deep turns a corner.");
            Check.That(spurs * 20 < placed, $"Few tiles of a {kind.Name} are given up as spurs ({spurs} of {placed}).");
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
                    if (strewn.OneIn == 0 && put.Count < strewn.Least * Math.Max(1, strewn.GroupLeast)) shortLays[s]++;
                    // The most of a letter: every line that strews it, each its most, of things or of groups of its most.
                    int most = rule.Strewn.Where(l => l.Letter == strewn.Letter).Sum(l => (l.Most == 0 ? 100000 : l.Most * Math.Max(1, l.GroupMost)) * Math.Max(1, l.Rows.Sum(r => r.Count(c => c == l.Letter))));
                    Check.That(put.Count <= most, $"A {kind.Name} strews at most {most} '{strewn.Letter}' ({put.Count}, seed {seed}).");
                    // (And how near two of them come is the nearest any of its lines lets them.)
                    int apart = rule.Strewn.Where(l => l.Letter == strewn.Letter).Min(l => l.Apart);
                    foreach ((int x, int y) in put)
                    {
                        Check.That(!inside.Contains((x, y)), $"Nothing is strewn on the tile inside a door of a {kind.Name} (seed {seed}).");
                        foreach ((int ox, int oy) in put)
                            if ((ox, oy) != (x, y))
                                Check.That(Math.Max(Math.Abs(ox - x), Math.Abs(oy - y)) >= apart, $"No two '{strewn.Letter}' of a {kind.Name} are nearer than {apart} (seed {seed}).");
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
                // (A line with rules of nature, near this and clear of that, may find fewer: NatureTests holds those.)
                bool plain = strewn.Of == 0 && strewn.Where != RingWhere.FromBank && strewn.Near.Length == 0 && strewn.Off.Length == 0 && strewn.GroupMost == 0 && strewn.From == 0 && strewn.To == 0;
                if (strewn.OneIn == 0 && kind != Thicket && plain)
                    Check.That(shortLays[s] * 100 <= Lays && fewest[s] >= strewn.Least - 1,
                        $"A {kind.Name} strews at least {strewn.Least} '{strewn.Letter}' in all but one lay in a hundred, and never two short ({shortLays[s]} short, fewest {fewest[s]}).");
            }
        }
    }

    [Test]
    public static void AHollowInTheRockIsOneRoomShapedByItsLayer()
    {
        // The hollows in the masses of harder rock (decision 0182) are laid by the same rules, but have no door and are shaped by what the rock round them leaves of them: each is one piece of ground feet stand on, with a place to stand in it; its water
        // lies in from its walls, and nothing of it lies where the rock is shut.
        foreach (StructureKind kind in Structures.All.Where(k => k.Ringed is { Room: not null }))
        {
            Func<char, Read> reader = Reader(kind);
            int least = int.MaxValue, water = 0;
            for (int seed = 0; seed < 200; seed++)
            {
                // Whole; cut off by a layer that ends in a straight line a few tiles from its middle; and by one on either side.
                Func<int, int, bool>?[] shuts = [null, (x, _) => x > 3, (x, y) => x + y > 4 || x + y < -4];
                for (int s = 0; s < shuts.Length; s++)
                {
                    string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out _, out _, shuts[s]);
                    int w = rows[0].Length, h = rows.Length;
                    (HashSet<(int X, int Y)> stands, HashSet<(int X, int Y)> reached) = Walk(reader, rows);
                    Check.Equal(stands.Count, reached.Count, $"A {kind.Name} is one piece ({s}, seed {seed}).");
                    least = Math.Min(least, stands.Count);
                    for (int y = 0; y < h; y++)
                        for (int x = 0; x < w; x++)
                        {
                            Read here = reader(rows[y][x]);
                            Check.That(shuts[s] == null || !shuts[s]!(x - w / 2, y - h / 2) || !here.Place, $"Nothing of a {kind.Name} lies where the rock is shut ({s}, seed {seed}).");
                            if (!kind.Legend.Any(l => l.Letter == rows[y][x] && l.Ground == "rimstone-pool")) continue;
                            water++;
                            for (int oy = -1; oy <= 1; oy++)
                                for (int ox = -1; ox <= 1; ox++) Check.That(reader(rows[y + oy][x + ox]).Place, $"The water of a {kind.Name} lies in from its walls ({s}, seed {seed}).");
                        }
                }
            }
            Console.WriteLine($"    {kind.Name}: {least} tiles to stand on at the least, {water} of water in 600 lays");
            Check.That(least >= 8, $"However it is cut, a {kind.Name} is a room ({least}).");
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
        // The skywell as it was with bands of grass round its sand, whose letters its legend keeps: the cases below are of bands.
        RingedRule well = skywell.Ringed! with { Bands = [new('m', 2), new('a', 1), new('n', 0)] };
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
        Refused("Lobes that would part", With(well with { Smallest = 12, Largest = 13, Step = 22 }), "may part or pinch");
        Refused("No bands", With(well with { Bands = [] }), "has bands");
        Refused("A band 0 deep that is not the last", With(well with { Bands = [new('m', 0), new('w', 0)] }), "at least a tile deep");
        Refused("A last band with a depth", With(well with { Bands = [new('m', 2), new('w', 3)] }), "at least a tile deep");
        Refused("A band of a letter that means nothing", With(well with { Bands = [new('m', 2), new('z', 0)] }), "means nothing");
        Refused("A band of a letter relative to a biome", With(well with { Bands = [new('m', 2), new('G', 0)] }), "a letter it cannot be");
        Refused("A band that lays an object", With(well with { Bands = [new('m', 2), new('x', 0)] }), "lays an object");
        Refused("A wall inside a band that is not", skywell with { Legend = [.. skywell.Legend, new() { Letter = '9', Wall = "turf-earth-wall" }], Ringed = well with { Bands = [new('m', 2), new('9', 1), new('w', 0)] } }, "outer shell only");
        Refused("Water inside the walls, where the doors lead", With(well with { Bands = [new('w', 2), new('m', 0)], Strewn = [] }), "feet do not stand on");
        Refused("A floor named", skywell with { Floor = "grass" }, "names no floor");
        Refused("An island inside water", With(well with { Bands = [new('m', 1), new('a', 1), new('w', 1), new('a', 0)], Strewn = [] }), "an island no door reaches");
        Refused("Strewn on no band", With(well with { Strewn = [new() { Letter = 'x', On = 'z', OneIn = 3 }] }), "no band of it");
        Refused("Strewn with no object", With(well with { Strewn = [new() { Letter = 'a', On = 'a', OneIn = 3 }] }), "not an object on its band's own ground");
        Refused("Strewn on another band's ground", With(well with { Strewn = [new() { Letter = 'q', On = 'a', OneIn = 3 }] }), "not an object on its band's own ground");
        Refused("A count with its most under its least", With(well with { Strewn = [new() { Letter = 'x', On = 'n', Least = 4, Most = 2 }] }), "from its least to its most");
        // The sky of a place is whole: a bank of silt that is not under the sky, inside sky grass, is a moat.
        Refused("A skywell with silt for its bank", skywell with { Legend = [.. skywell.Legend, new() { Letter = 's', Ground = "silt" }, new() { Letter = 'i', Ground = "silt", Object = "reeds" }], Ringed = well with { Bands = [new('m', 2), new('a', 2), new('s', 1), new('w', 0)], Strewn = [] } }, "no moat");
        Check.That(StructureRules.Across(Structures.Named("meadow")!) <= Plots.Size - 2 * Plots.Reach, "A meadow fits a plot's room.");
    }

    [Test]
    public static void TheSkyOfAPlaceIsWhole()
    {
        // In every lay of the game's places, no ground that is not under the sky lies as deep as a tile that is, or deeper.
        foreach (StructureKind kind in Structures.All.Where(k => k.Ringed is { Room: null }))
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
                // (A tile outside the sky may lie as deep as the sky's rim where it joins its band at two corners.)
                Check.That(notSky.All(d => d <= least), $"In a {kind.Name}, nothing not under the sky lies deeper than its sky's rim (seed {seed}).");
            }
        }
    }

    // ---- Placed by m13's machinery ----

    [Test]
    public static void TheFirstBayDrawsItsPlaceItsDistanceAndItsRadiusApart()
    {
        // Over many rectangles, the first bay's distance out and its radius are each seen with each value of the other: they
        // are drawn apart (milestone 13's last review). Drawn from one hash, they always went together.
        var seen = new HashSet<(int Out, int Radius)>();
        var places = new HashSet<int>();
        for (int i = 0; i < 1000; i++)
        {
            int x = i * 37 - 500, y = i * 11 - 300;
            Chamber first = Clearing.BaysOf(x, y, 20, 12, 0x5A17)[0];
            int out_ = y - first.Y; // the first bay lies along the top edge, out above it
            if (first.X >= x && first.X < x + 20 && out_ > 0) seen.Add((out_, first.Radius));
            places.Add(first.X - x);
        }
        for (int o = Clearing.BayNearest; o <= Clearing.BayFarthest; o++)
            for (int r = Clearing.BaySmallest; r <= Clearing.BayLargest; r++)
                Check.That(seen.Contains((o, r)), $"A first bay {o} out with a radius of {r} is seen.");
        Check.That(places.Count > 10, $"And its place along the edge is drawn apart from both ({places.Count} places).");
    }

    [Test]
    public static void ATestPlaceFromTheTableAloneIsPlacedAndLaid()
    {
        // A pool added to tables of a test's own, with no code round it: placed in the ring's plots, laid into its chunks.
        WorldTables tables = TestTables.Ringed(1, TestTables.Earthy with { Share = 2 }, TestTables.Slate) with { Structures = [TestTables.Pool] };
        foreach (int seed in new[] { 1, 42 })
        {
            var plan = new Plan(seed, tables);
            int kind = plan.Structures.IndexOf("test-pool");
            List<Laid> pools = plan.PlacedIn(-TestTables.RingOuter - 16, -TestTables.RingOuter - 16, TestTables.RingOuter + 16, TestTables.RingOuter + 16);
            Check.That(pools.Count >= 5 && pools.All(p => p.Kind == kind), $"Seed {seed}: the test pool stands in the ring ({pools.Count}).");
            foreach (Laid laid in pools.Take(6))
            {
                var world = new World(seed);
                for (int cy = Num.FloorDiv(laid.Y, Chunk.Size); cy <= Num.FloorDiv(laid.Y + laid.Height - 1, Chunk.Size); cy++)
                    for (int cx = Num.FloorDiv(laid.X, Chunk.Size); cx <= Num.FloorDiv(laid.X + laid.Width - 1, Chunk.Size); cx++)
                        world.AddChunk(ChunkGen.Make(plan, cx, cy));
                int water = 0;
                for (int y = laid.Y; y < laid.Y + laid.Height; y++)
                    for (int x = laid.X; x < laid.X + laid.Width; x++)
                    {
                        if (laid.At(x, y) is not { } written) continue;
                        Check.Equal(written, (world.GetTile(TileLayer.Ground, x, y), world.GetTile(TileLayer.Wall, x, y), world.GetTile(TileLayer.Object, x, y)), $"Seed {seed}: the pool's tile ({x}, {y}) is in its chunk as it was laid.");
                        if (written.Ground == Tiles.SpringWater) water++;
                    }
                Check.That(water > 0, $"Seed {seed}: the pool at ({laid.X}, {laid.Y}) holds its water.");
                Check.Equal(Tiles.SkySilt, world.GetTile(TileLayer.Ground, laid.Go.X, laid.Go.Y), $"Seed {seed}: where it stands the player is its outermost band, the bank: its floor.");
                Check.Equal(2, laid.Doors.Count, $"Seed {seed}: it has its two doors.");
            }
        }
        Check.Equal(-1, new Plan(1).Structures.IndexOf("test-pool"), "With the game's own tables it is nowhere.");
    }

    [Test]
    public static void APlaceIsTheSameWhicheverChunkIsMadeFirst()
    {
        // Ponds, meadows and groves of a few seeds, as many as it takes to have some of each, each made chunk by chunk in two orders, each order with one plan of its
        // own whose plot cache fills as that order asks (and the backward one forgetting its plots between chunks), so that
        // the order could touch the cache (review 1, N2). Both are the same tile for tile, and as ChunkGen.Tile says.
        var looked = new Dictionary<string, int>();
        (string Kind, int Least)[] wanted = [("pond", 3), ("meadow", 2), ("grove", 2)];
        for (int seed = 1; seed <= 24 && wanted.Any(w => looked.GetValueOrDefault(w.Kind) < w.Least); seed++)
        {
            var plan = new Plan(seed);
            foreach (string kind in wanted.Where(w => looked.GetValueOrDefault(w.Kind) < w.Least).Select(w => w.Kind).ToArray())
                foreach (Laid place in plan.PlacedIn(-320, -320, 319, 319).Where(l => plan.Structures.All[l.Kind].Kind.Name == kind).Take(2))
                {
                    looked[kind] = looked.GetValueOrDefault(kind) + 1;
                    List<(int Cx, int Cy)> chunks = [];
                    for (int cy = Num.FloorDiv(place.Y - 2, Chunk.Size); cy <= Num.FloorDiv(place.Y + place.Height + 1, Chunk.Size); cy++)
                        for (int cx = Num.FloorDiv(place.X - 2, Chunk.Size); cx <= Num.FloorDiv(place.X + place.Width + 1, Chunk.Size); cx++)
                            chunks.Add((cx, cy));
                    World forward = new(seed), backward = new(seed);
                    Plan forwardPlan = new(seed), backwardPlan = new(seed);
                    foreach ((int cx, int cy) in chunks) forward.AddChunk(ChunkGen.Make(forwardPlan, cx, cy));
                    foreach ((int cx, int cy) in Enumerable.Reverse(chunks))
                    {
                        backward.AddChunk(ChunkGen.Make(backwardPlan, cx, cy));
                        backwardPlan.ForgetPlots();
                    }
                    for (int y = place.Y - 2; y < place.Y + place.Height + 2; y++)
                        for (int x = place.X - 2; x < place.X + place.Width + 2; x++)
                        {
                            var made = (forward.GetTile(TileLayer.Ground, x, y), forward.GetTile(TileLayer.Wall, x, y), forward.GetTile(TileLayer.Object, x, y));
                            if (made != (backward.GetTile(TileLayer.Ground, x, y), backward.GetTile(TileLayer.Wall, x, y), backward.GetTile(TileLayer.Object, x, y)))
                                Check.That(false, $"Seed {seed}: ({x}, {y}) by a {kind} is the same whichever of its chunks is made first.");
                            if (made != ChunkGen.Tile(plan, x, y)) Check.That(false, $"Seed {seed}: and ChunkGen.Tile says what Make made at ({x}, {y}).");
                        }
                }
        }
        Check.That(wanted.All(w => looked.GetValueOrDefault(w.Kind) >= w.Least),
            $"Ponds, meadows and groves were looked at ({string.Join(", ", looked.Select(kv => $"{kv.Value} {kv.Key}s"))}).");
    }

    [Test]
    public static void AReachNeverStepsOnWaterNorThroughWhatIsNotTaken()
    {
        // A bank beyond still water, a lily on it: not reached even digging. (A tree is not dug
        // through either: Reach.StandsForTheSearch.)
        // Deeprock round it, which nothing digs.
        World world = new TextMap(
            "dddddddddd",
            "d@.~~~~..d",
            "dddddddddd").ToWorld();
        world.SetTile(TileLayer.Object, 5, 1, Tiles.PaleLily);
        var dug = new Reach(world, (0, 0, 9, 2), digs: true, (1, 1));
        Check.That(dug.Reached((2, 1)), "The near bank is reached.");
        Check.That(!dug.Reached((7, 1)) && !dug.Reached((8, 1)), "The bank beyond the water is not, even digging: water is never stepped on, a lily or none.");
        Check.That(!Reach.Breaks(Tiles.PaleLily) && !Reach.Breaks(Tiles.LilyPads), "A lily and lily pads are not taken (decision 0086): they lie on water no feet reach.");
        // A tree is felled (decision 0086) and leaves nothing (0194), but the search counts on no way
        // through one, so every place is proven walked with every tree standing.
        foreach (ushort tree in new[] { Tiles.Greatfern, Tiles.BareTree, Tiles.LeafTree, Tiles.Birch, Tiles.GoldenBirch, Tiles.Spruce, Tiles.BlossomTree })
            Check.That(Reach.Breaks(tree) && Reach.StandsForTheSearch(tree), $"A {Tiles.Of(tree).Name} can be felled, and the search digs no way through it.");
    }

    [Test]
    public static void EveryPlaceStandsWhereItsRulesSay()
    {
        // How often each place stands: in the first areas of 200 seeds, and in the rings of 12, by the plots that rolled
        // it. Where each stands is held for every structure by StructureTests; here the shares, for the owner, and floors
        // two thirds of what the plan measured.
        int areas = 200, glades = 0, ponds = 0;
        for (int seed = 1; seed <= areas; seed++)
        {
            var plan = new Plan(seed);
            string Kind(Laid l) => plan.Structures.All[l.Kind].Kind.Name;
            glades += plan.Placed.Count(l => Kind(l) == "glade");
            ponds += plan.Placed.Count(l => Kind(l) == "pond");
            Check.Equal(2, plan.Placed.Count(l => Kind(l) == "shrine"), $"Seed {seed}: both shrines stand in the first area, with its places.");
        }
        Console.WriteLine($"    first areas of {areas} seeds: a glade in {glades}, a pond in {ponds}");
        Check.That(glades >= areas * 0.6 && ponds >= areas * 0.6, $"A glade and a pond each stand in at least three first areas in five ({glades}, {ponds} of {areas}).");

        var rolled = new Dictionary<string, int>();
        var stood = new Dictionary<string, int>();
        for (int seed = 1; seed <= 12; seed++)
        {
            var plan = new Plan(seed);
            for (int py = -6; py < 6; py++)
                for (int px = -6; px < 6; px++)
                {
                    Plot plot = plan.Plots.At(px, py);
                    if (plot.Biome < 0) continue;
                    foreach (StructureRule rule in plan.Structures.All)
                    {
                        if (!rule.Rolls(plan.Seed, px, py, plot.Biome)) continue;
                        rolled[rule.Kind.Name] = rolled.GetValueOrDefault(rule.Kind.Name) + 1;
                        if (plot.Placed.Any(l => l.Kind == rule.Index)) stood[rule.Kind.Name] = stood.GetValueOrDefault(rule.Kind.Name) + 1;
                    }
                }
        }
        Console.WriteLine($"    the rings of 12 seeds: {string.Join("; ", rolled.Select(r => $"{r.Key} in {stood.GetValueOrDefault(r.Key)} of {r.Value} plots that rolled it ({stood.GetValueOrDefault(r.Key) / (double)r.Value:0.00}), {stood.GetValueOrDefault(r.Key) / 12.0:0.0} a world"))}");
        Check.That(stood.GetValueOrDefault("meadow") >= rolled.GetValueOrDefault("meadow") * 0.12, $"A meadow stands in at least one plot in eight that rolls it, for all the great places, the valleys, the border of the lands and the masses of harder rock ({stood.GetValueOrDefault("meadow")} of {rolled.GetValueOrDefault("meadow")}).");
        foreach (string kind in new[] { "pond", "meadow", "grove", "skywell" })
            Check.That(stood.GetValueOrDefault(kind) > 0, $"Some {kind}s stand in the rings.");
    }

    [Test]
    public static void OfAScreenAtAMeadowsMiddleNineTenthsIsSkyGround()
    {
        // Every meadow of 12 seeds' rings, as the world was made: of the 30 by 17 tiles a 16:9 window shows round its
        // middle, at least nine in ten are ground under the sky, and none is a wall.
        int meadows = 0;
        double least = 1;
        for (int seed = 1; seed <= 12; seed++)
        {
            var plan = new Plan(seed);
            int kind = plan.Structures.IndexOf("meadow");
            foreach (Laid meadow in plan.PlacedIn(-400, -400, 399, 399).Where(l => l.Kind == kind))
            {
                meadows++;
                (int mx, int my) = meadow.Middle;
                int sky = 0, walls = 0, all = 0;
                for (int y = my - 8; y <= my + 8; y++)
                    for (int x = mx - 15; x < mx + 15; x++)
                    {
                        (ushort ground, ushort wall, _) = ChunkGen.Tile(plan, x, y);
                        all++;
                        if (wall != Tiles.None) walls++;
                        else if (Tiles.IsSky[ground]) sky++;
                    }
                least = Math.Min(least, sky / (double)all);
                Check.That(sky >= all * 0.9 && walls == 0, $"Seed {seed}: the screen at the middle of the meadow at ({meadow.X}, {meadow.Y}) is sky ground in nine tiles in ten at least, with no wall ({sky} of {all}, {walls} walls).");
            }
        }
        Console.WriteLine($"    {meadows} meadows: their screens at the middle are {least:0.00} sky ground at the least");
        Check.That(meadows >= 12, $"The rings of 12 seeds hold meadows ({meadows}).");
    }

    [Test]
    public static void LayingAPlaceVisitsABoundedNumberOfTiles()
    {
        // Laying a place is bounded by its rectangle (decisions 0070 and 0080; the plan's §8): its depth, three visits a
        // tile; for each strewn line a pass for its eligible tiles and two sweeps for each of its two maps of nearness
        // at most; and a flood of the guard for a try of a thing that blocks, only where the ring round the thing does
        // not all stand; and what a patch shaped as a pond is asks of it. So: the rectangle × (3 + 6 × the lines + 8 × the things that block + 40 × the patches + 1); and one that is to be there whatever comes is drawn again until it is. And it is quick: the
        // median of 500 lays of each place is far under a frame's worth.
        foreach (StructureKind kind in Structures.All.Where(k => k.Ringed is { Room: null }))
        {
            int blockers = 0;
            foreach (RingStrewn s in kind.Ringed!.Strewn)
            {
                bool blocks = (s.Rows.Length > 0 ? string.Concat(s.Rows).Replace("?", "") : s.Letter.ToString()).Any(l => Letters.Lay(l, null, kind.Legend)!.Value.Object is var o && Tiles.Of(o).Blocks);
                if (!blocks) continue;
                Check.That(s.Most > 0, $"A line of a {kind.Name} that strews what blocks ('{s.Letter}') has a most, so that laying it is bounded.");
                blockers += s.Most * Math.Max(1, s.GroupMost);
            }
            long most = 0, floods = 0;
            var times = new List<double>();
            for (int seed = 0; seed < 500; seed++)
            {
                long start = System.Diagnostics.Stopwatch.GetTimestamp();
                string[] rows = Ringed.Lay(kind, new Mulberry32(seed), out int visited, out int flooded);
                times.Add(System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds);
                long bound = (long)rows.Length * rows[0].Length * (3 + 6 * kind.Ringed.Strewn.Length + 8 * blockers + 1 + 40 * kind.Ringed.Patches.Concat(kind.Ringed.Pool is { Always: true } pool ? [pool] : []).Sum(p => p.Always ? Ringed.PoolsDrawn : 1));
                Check.That(visited <= bound, $"Laying a {kind.Name} visits at most {bound} tiles ({visited}, seed {seed}).");
                most = Math.Max(most, visited);
                floods += flooded;
            }
            // The middle of the 500, not the slowest: the slowest of so many measures the collector's pauses and whatever
            // else the machine is doing, and failed under load (review 2, S2). The work itself is counted above.
            times.Sort();
            double median = times[times.Count / 2];
            Console.WriteLine($"    laying a {kind.Name}: {most} tiles visited at most, {floods / 500.0:0.0} floods of the guard a lay, {median:0.00} ms the median of 500 ({times[^1]:0.00} the slowest)");
            Check.That(floods < 25 * 500, $"Laying a {kind.Name} floods the guard under 25 times a lay on the mean ({floods / 500.0:0.0}).");
            Check.That(median < 5, $"Laying a {kind.Name} takes under 5 ms at the median of 500 ({median:0.00}).");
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
