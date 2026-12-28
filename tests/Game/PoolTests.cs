// The meadow's pool (decision 0081; milestone 17, step 12): a wide shallow water inside the sky's band of a meadow or a
// glade, a part of its place. What it is to feet and shots, its shape, what grows by it and on it, and that it cuts no
// walk. (That the place round it is felt as a meadow, never a pond, is FeltTests' round of every place; that its water
// is never black and shows no grid is ArtLabTests'.)

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Gen.Forms;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PoolTests
{
    const int Lays = 300;

    static IEnumerable<(int Seed, string[] Rows)> LaysOf(StructureKind kind)
    {
        for (int seed = 0; seed < Lays; seed++) yield return (seed, Ringed.Lay(kind, new Mulberry32(seed * 7919 + 11), out _, out _));
    }

    static bool Water(string[] rows, int x, int y) => y >= 0 && y < rows.Length && x >= 0 && x < rows[0].Length && rows[y][x] is 'w' or 'l';

    // The pool of a lay: its box, its tiles, and how many of them a walk four ways from the first reaches. Nothing if it has none.
    static (int X0, int Y0, int X1, int Y1, int Tiles, int Joined)? PoolOf(string[] rows)
    {
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = -1, y1 = -1, tiles = 0;
        (int X, int Y) first = (-1, -1);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < rows[y].Length; x++)
            {
                if (!Water(rows, x, y)) continue;
                if (tiles++ == 0) first = (x, y);
                (x0, y0, x1, y1) = (Math.Min(x0, x), Math.Min(y0, y), Math.Max(x1, x), Math.Max(y1, y));
            }
        if (tiles == 0) return null;
        var seen = new HashSet<(int, int)> { first };
        var queue = new Queue<(int X, int Y)>([first]);
        while (queue.Count > 0)
        {
            (int x, int y) = queue.Dequeue();
            foreach ((int nx, int ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                if (Water(rows, nx, ny) && seen.Add((nx, ny))) queue.Enqueue((nx, ny));
        }
        return (x0, y0, x1, y1, tiles, seen.Count);
    }

    // True if the tile is water and makes a square of four with three others.
    static bool InASquare(string[] rows, int x, int y)
    {
        for (int oy = -1; oy <= 0; oy++)
            for (int ox = -1; ox <= 0; ox++)
                if (Water(rows, x + ox, y + oy) && Water(rows, x + ox + 1, y + oy) && Water(rows, x + ox, y + oy + 1) && Water(rows, x + ox + 1, y + oy + 1)) return true;
        return false;
    }

    [Test]
    public static void SomePlacesHaveAPoolThatReadsAsWater()
    {
        foreach ((string name, int least, int most, int inset) in new[] { ("meadow", 50, 78, 5), ("glade", 10, 40, 3) })
        {
            StructureKind kind = Structures.Named(name)!;
            int pools = 0, widest = 0, narrowest = 99, deepest = 0, shallowest = 99, padded = 0, reeded = 0;
            foreach ((int seed, string[] rows) in LaysOf(kind))
            {
                bool pads = rows.Any(r => r.Contains('l'));
                if (PoolOf(rows) is not { } pool)
                {
                    Check.That(!pads, $"No pad lies in a {name} with no pool (seed {seed}).");
                    Check.That(!rows.Any(r => r.Contains('q')), $"No reed grows in a {name} with no pool (seed {seed}).");
                    continue;
                }
                pools++;
                int wide = pool.X1 - pool.X0 + 1, high = pool.Y1 - pool.Y0 + 1;
                (widest, narrowest, deepest, shallowest) = (Math.Max(widest, wide), Math.Min(narrowest, wide), Math.Max(deepest, high), Math.Min(shallowest, high));
                Check.Equal(pool.Tiles, pool.Joined, $"A {name}'s pool is one piece (seed {seed}).");
                Check.That(pool.Tiles >= 10 && wide >= 4 && high >= 2, $"A pool is of ten tiles or more ({pool.Tiles}, {wide} by {high}, seed {seed}).");
                // Every tile of it makes a square of four with three others: no spike, no neck a tile wide (decision 0089).
                for (int y = pool.Y0; y <= pool.Y1; y++)
                    for (int x = pool.X0; x <= pool.X1; x++)
                        if (Water(rows, x, y)) Check.That(InASquare(rows, x, y), $"Every tile of a pool is in a square of four of water (seed {seed}, at ({x}, {y})).");
                // No hole: every tile of land in its box is reached from outside the box over land.
                var land = new HashSet<(int, int)>();
                var queue = new Queue<(int X, int Y)>();
                for (int y = pool.Y0 - 1; y <= pool.Y1 + 1; y++)
                    for (int x = pool.X0 - 1; x <= pool.X1 + 1; x++)
                        if ((y < pool.Y0 || y > pool.Y1 || x < pool.X0 || x > pool.X1) && land.Add((x, y))) queue.Enqueue((x, y));
                while (queue.Count > 0)
                {
                    (int x, int y) = queue.Dequeue();
                    foreach ((int nx, int ny) in new[] { (x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1) })
                        if (nx >= pool.X0 && nx <= pool.X1 && ny >= pool.Y0 && ny <= pool.Y1 && !Water(rows, nx, ny) && land.Add((nx, ny))) queue.Enqueue((nx, ny));
                }
                for (int y = pool.Y0; y <= pool.Y1; y++)
                    for (int x = pool.X0; x <= pool.X1; x++)
                        Check.That(Water(rows, x, y) || land.Contains((x, y)), $"A pool closes round no land (seed {seed}, at ({x}, {y})).");
                // It lies well inside the sky: nothing but the sky's own grass and what grows on it within its inset.
                for (int y = pool.Y0 - inset; y <= pool.Y1 + inset; y++)
                    for (int x = pool.X0 - inset; x <= pool.X1 + inset; x++)
                    {
                        if (!Enumerable.Range(-inset, 2 * inset + 1).Any(d => Water(rows, x + d, y) || Water(rows, x, y + d))) continue;
                        Check.That(y >= 0 && y < rows.Length && x >= 0 && x < rows[0].Length && !"m?+G@XEHI".Contains(rows[y][x]),
                            $"A pool keeps {inset} tiles of the sky's grass between it and the fringe (seed {seed}, at ({x}, {y})).");
                    }
                if (pads) padded++;
                if (rows.Any(r => r.Contains('q'))) reeded++;
                for (int y = 0; y < rows.Length; y++)
                    for (int x = 0; x < rows[y].Length; x++)
                    {
                        if (rows[y][x] == 'l')
                            for (int dy = -1; dy <= 1; dy++)
                                for (int dx = -1; dx <= 1; dx++)
                                    Check.That(Water(rows, x + dx, y + dy), $"A pad has water on all eight sides (seed {seed}, at ({x}, {y})).");
                        if (rows[y][x] == 'q')
                            Check.That(Water(rows, x + 1, y) || Water(rows, x - 1, y) || Water(rows, x, y + 1) || Water(rows, x, y - 1), $"A reed has water at its side (seed {seed}, at ({x}, {y})).");
                        // No tree stands at the bank: a crown would hide the water north of it.
                        if ("uyYBDNn".Contains(rows[y][x]))
                            for (int dy = -1; dy <= 1; dy++)
                                for (int dx = -1; dx <= 1; dx++)
                                    Check.That(!Water(rows, x + dx, y + dy), $"No tree stands against the pool (seed {seed}, at ({x}, {y})).");
                    }
            }
            Console.WriteLine($"    of {Lays} {name}s, {pools} have a pool ({100.0 * pools / Lays:F0} %), {narrowest} to {widest} across and {shallowest} to {deepest} down; {padded} of them with pads, {reeded} with reeds");
            Check.That(pools * 100 >= Lays * least && pools * 100 <= Lays * most, $"Of {Lays} {name}s, {least} to {most} in a hundred have a pool ({pools}).");
            Check.That(padded * 10 >= pools * (name == "meadow" ? 9 : 6), $"Most pools have pads on them ({padded} of {pools}).");
            // Where the place strews reeds (the meadow strews none for now, decision 0095), nine pools in ten have them.
            if (kind.Ringed!.Strewn.Any(s => s.Letter == 'q'))
                Check.That(reeded * 10 >= pools * 9, $"Nine pools in ten have reeds at their bank ({reeded} of {pools}).");
        }
    }

    [Test]
    public static void NoTwoPoolsAreAlike()
    {
        // The owner's word (19 December 2026): not the same pond every time. Of the meadows' pools, nearly every one has a
        // shape of its own, and they run over a spread of breadths and depths (decision 0089).
        StructureKind meadow = Structures.Named("meadow")!;
        var shapes = new HashSet<string>();
        var wides = new HashSet<int>();
        var highs = new HashSet<int>();
        int pools = 0;
        foreach ((int seed, string[] rows) in LaysOf(meadow))
        {
            if (PoolOf(rows) is not { } pool) continue;
            pools++;
            wides.Add(pool.X1 - pool.X0 + 1);
            highs.Add(pool.Y1 - pool.Y0 + 1);
            var shape = new System.Text.StringBuilder();
            for (int y = pool.Y0; y <= pool.Y1; y++)
            {
                for (int x = pool.X0; x <= pool.X1; x++) shape.Append(Water(rows, x, y) ? 'w' : '.');
                shape.Append('/');
            }
            shapes.Add(shape.ToString());
        }
        Console.WriteLine($"    {shapes.Count} shapes among {pools} pools, {wides.Min()} to {wides.Max()} across, {highs.Min()} to {highs.Max()} down");
        Check.That(shapes.Count * 10 >= pools * 8, $"Eight pools in ten or more have a shape no other has ({shapes.Count} shapes of {pools}).");
        Check.That(wides.Count >= 5 && highs.Count >= 3, $"Pools run over five breadths and three depths at least ({wides.Count}, {highs.Count}).");
    }

    [Test]
    public static void AShapeIsMadeOneThatReadsAsWater()
    {
        // A spike, a neck a tile wide, a hole and a piece apart, each mended or taken away.
        string[] drawn =
        [
            "..........",
            ".www..ww..",
            ".wwwwwww..",
            ".ww.wwww..",
            ".wwwwww.w.",
            "......w...",
            "..........",
        ];
        int wide = drawn[0].Length, high = drawn.Length;
        bool[] shape = [.. drawn.SelectMany(r => r.Select(c => c == 'w'))];
        int tiles = Ringed.Smoothed(shape, wide, high);
        string[] rows = [.. Enumerable.Range(0, high).Select(y => new string([.. Enumerable.Range(0, wide).Select(x => shape[y * wide + x] ? 'w' : '.')]))];
        Check.Equal(rows.Sum(r => r.Count(c => c == 'w')), tiles, "Smoothed gives back how many tiles the shape has.");
        Check.That(rows[3][3] == 'w', "The hole is filled.");
        Check.That(rows[5][6] == '.' && rows[4][8] == '.', "The spike and the tile apart are gone.");
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
                if (rows[y][x] == 'w') Check.That(InASquare(rows, x, y), $"Every tile left is in a square of four ({x}, {y}): {string.Join("/", rows)}");
    }

    [Test]
    public static void APoolRuleThatWillNotDoIsRefusedWithASentence()
    {
        StructureKind meadow = Structures.Named("meadow")!;
        void Refused(string why, RingPool pool, string words)
        {
            string? said = null;
            try
            {
                StructureKind kind = meadow with { Name = "test-meadow", Ringed = meadow.Ringed! with { Pool = pool } };
                _ = new StructureRules(WorldTables.Game with { Structures = [.. Structures.All, kind] }, new BiomeRules(WorldTables.Game));
            }
            catch (InvalidOperationException e)
            {
                said = e.Message;
            }
            Check.That(said != null && said.Contains(words, StringComparison.Ordinal), $"{why} is refused, with a sentence that says so: \"{said}\"");
        }
        RingPool good = meadow.Ringed!.Pool!;
        Refused("A pool on no band", good with { On = 'k' }, "no band of it that feet stand on");
        Refused("A pool of a band's own letter", good with { Letter = 'a' }, "a pool's letter is its own");
        Refused("A pool of grass", good with { Letter = 'v' }, "not water alone");
        Refused("A pool in three places of two", good with { In = 3, Of = 2 }, "in so many places of so many");
        Refused("A pool whose blobs may part", good with { StepMost = 6 }, "its steps no longer than a blob is across");
        Refused("A pool of blobs with no breadth", good with { AcrossLeast = 0 }, "each 1 or more across"); // (one of a tile to either side is three across, as the small pools of the rimstone are: decision 0182)
    }

    [Test]
    public static void FeetStopAtAPoolAndAShotCrossesIt()
    {
        var play = new Play(new TextMap(
            "^^^^^^^^^^^^",
            "^@^^&&&^^^^^",
            "^^^^&&&^^^^^",
            "^^^^^^^^^^^^"));
        TileKind water = Tiles.Of(Tiles.PoolWater);
        Check.That(water.Edge && water.Sky && water.Family == "water", "Pool water is an edge, under the sky, and of the family of water.");
        Check.That(Tiles.NoFooting(Tiles.PoolWater), "No feet stand on it.");
        play.Stand(1.5, 1.5).Walk(1, 0).Step(3);
        Check.That(play.Player.Body.X + play.Player.Body.HalfW <= 4 * World.TS + 0.001, $"Feet stop at the pool's bank ({play.Player.Body.X:0.0}).");
        play.Walk(0, 0).Give(Items.WoodBow).Hold(Items.WoodBow).AimAt(11, 1.5).Use().Step(GameSession.Tick);
        Check.Equal(1, play.Session.Flight.All.Count, "The bow looses an arrow.");
        Shot arrow = play.Session.Flight.All[0];
        play.Use(false);
        double furthest = 0;
        play.StepUntil(() =>
        {
            furthest = Math.Max(furthest, arrow.X);
            return play.Session.Flight.All.Count == 0;
        }, 3);
        Check.That(furthest > 8 * World.TS, $"The arrow crosses the pool (to {furthest:0.0}).");
        // Nothing is built on it: earth held and used on the water places nothing.
        play.Give(Items.Earth, 3).Hold(Items.Earth).Stand(3.5, 1.5).PointAt(4, 1).Use().Step(1);
        Check.Equal(Tiles.None, play.World.GetTile(TileLayer.Wall, 4, 1), "No earth is placed on the pool.");
        Check.Equal(Tiles.PoolWater, play.World.GetTile(TileLayer.Ground, 4, 1), "The water is as it was.");
        play.Use(false);
        // Its pads are never taken: no feet reach them, and a strike on one lands on nothing.
        play.World.SetTile(TileLayer.Object, 5, 1, Tiles.LilyPads);
        Check.Equal(Strike.Nothing, play.Session.Digging.Strike(5, 1, 500), "A strike on lily pads takes nothing.");
        Check.That(Tiles.Of(Tiles.LilyPads).Flat && Tiles.Of(Tiles.LilyPads).Light == null, "Pads lie flat and give no light: the day lights this water.");
    }

    [Test]
    public static void InWorldsMadeAPoolLiesWhereItsMeadowWasLaid()
    {
        // In the world as made, tile for tile: a meadow's pool is pool water, every tile feet stand on round it is walked
        // to from its door (ReachTests walks every place of 200 worlds; here the pools are counted), and the console's
        // /go never lands in water.
        int meadows = 0, pools = 0;
        for (int seed = 1; meadows < 30; seed++)
        {
            var plan = new Plan(seed);
            int kind = plan.Structures.IndexOf("meadow");
            foreach (Laid meadow in plan.PlacedIn(-400, -400, 399, 399).Where(l => l.Kind == kind))
            {
                meadows++;
                int water = 0;
                for (int y = 0; y < meadow.Height; y++)
                    for (int x = 0; x < meadow.Width; x++)
                    {
                        (ushort ground, ushort wall, ushort obj) = ChunkGen.Tile(plan, meadow.X + x, meadow.Y + y);
                        bool wet = meadow.Rows[y][x] is 'w' or 'l';
                        Check.Equal(wet, ground == Tiles.PoolWater, $"Seed {seed}: the pool of the meadow at ({meadow.X}, {meadow.Y}) is pool water, and nothing else is.");
                        if (wet) water++;
                        if (wet) Check.That(wall == Tiles.None && (obj == Tiles.None || obj == Tiles.LilyPads), $"Seed {seed}: on the pool lies nothing but pads.");
                        if (meadow.Rows[y][x] == '@') Check.That(!Tiles.NoFooting(ground), $"Seed {seed}: /go lands on ground.");
                    }
                if (water > 0) pools++;
            }
        }
        Console.WriteLine($"    of {meadows} meadows in worlds made, {pools} have a pool");
        Check.That(pools >= meadows / 3, $"Meadows in worlds made have pools ({pools} of {meadows}).");
    }
}
