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

    [Test]
    public static void TwoMeadowsInThreeHaveAPoolWideAndShallow()
    {
        foreach ((string name, int least, int most, int inset) in new[] { ("meadow", 55, 78, 5), ("glade", 10, 40, 3) })
        {
            StructureKind kind = Structures.Named(name)!;
            int pools = 0, widest = 0, narrowest = 99, deepest = 0, padded = 0, reeded = 0;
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
                (widest, narrowest, deepest) = (Math.Max(widest, wide), Math.Min(narrowest, wide), Math.Max(deepest, high));
                Check.Equal(pool.Tiles, pool.Joined, $"A {name}'s pool is one piece (seed {seed}).");
                Check.That(wide is >= 7 and <= 12 && high == 4, $"A pool is 7 to 12 across and 4 down ({wide} by {high}, seed {seed}).");
                // A capsule: no notch in its shore. Every row is one run of water, and the two middle rows are its longest.
                for (int y = pool.Y0; y <= pool.Y1; y++)
                {
                    int runs = 0;
                    for (int x = pool.X0; x <= pool.X1 + 1; x++)
                        if (Water(rows, x, y) && !Water(rows, x - 1, y)) runs++;
                    Check.Equal(1, runs, $"Each row of a pool is one stretch of water (seed {seed}, row {y}).");
                }
                Check.That(Enumerable.Range(pool.X0, wide).All(x => Water(rows, x, pool.Y0 + 1) && Water(rows, x, pool.Y0 + 2)), $"A pool's two middle rows run its whole length: it has no notch (seed {seed}).");
                // No end is a tip: every tile of water has water on two of its four sides at least.
                for (int y = pool.Y0; y <= pool.Y1; y++)
                    for (int x = pool.X0; x <= pool.X1; x++)
                        if (Water(rows, x, y))
                            Check.That((Water(rows, x - 1, y) ? 1 : 0) + (Water(rows, x + 1, y) ? 1 : 0) + (Water(rows, x, y - 1) ? 1 : 0) + (Water(rows, x, y + 1) ? 1 : 0) >= 2, $"A pool has no spur (seed {seed}, at ({x}, {y})).");
                Check.That(wide * 10 >= high * 17, $"A pool is wide and shallow, not round ({wide} by {high}, seed {seed}).");
                // Each end is rounded: its outermost column is shorter than the pool is deep.
                foreach (int x in new[] { pool.X0, pool.X1 })
                {
                    int column = Enumerable.Range(pool.Y0, high).Count(y => Water(rows, x, y));
                    Check.That(column < high, $"The end of a pool is shorter than the pool is deep ({column} of {high}, seed {seed}).");
                }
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
            Console.WriteLine($"    of {Lays} {name}s, {pools} have a pool ({100.0 * pools / Lays:F0} %), {narrowest} to {widest} across and {deepest} down at the most; {padded} of them with pads, {reeded} with reeds");
            Check.That(pools * 100 >= Lays * least && pools * 100 <= Lays * most, $"Of {Lays} {name}s, {least} to {most} in a hundred have a pool ({pools}).");
            Check.That(padded * 10 >= pools * 9, $"Nine pools in ten have pads on them ({padded} of {pools}).");
            Check.That(reeded * 10 >= pools * 9, $"Nine pools in ten have reeds at their bank ({reeded} of {pools}).");
        }
    }

    [Test]
    public static void ADiscIsNoPoolOfOurs()
    {
        // The shape is the rule's squash: at 2 a lobe is a disc, and the same pool is as deep as it is wide.
        StructureKind meadow = Structures.Named("meadow")!;
        StructureKind round = meadow with { Name = "round-meadow", Ringed = meadow.Ringed! with { Pool = meadow.Ringed.Pool! with { Squash = 2, In = 1, Of = 1 } } };
        _ = new StructureRules(WorldTables.Game with { Structures = [.. Structures.All, round] }, new BiomeRules(WorldTables.Game));
        int discs = 0, pools = 0;
        for (int seed = 0; seed < 100; seed++)
        {
            if (PoolOf(Ringed.Lay(round, new Mulberry32(seed * 7919 + 11), out _, out _)) is not { } pool) continue;
            pools++;
            if ((pool.X1 - pool.X0 + 1) * 10 < (pool.Y1 - pool.Y0 + 1) * 17) discs++;
        }
        Check.That(pools > 30 && discs > pools / 3, $"With a squash of 2, a disc, a pool is as deep as it is wide ({discs} of {pools}): the test of the shape would fail.");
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
        Refused("A pool whose lobes may part", good with { StepMost = 6 }, "their steps less than a lobe is wide");
        Refused("A pool with no squash", good with { Squash = 0 }, "squashed by 1 or more");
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
