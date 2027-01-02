// The old mine and its cart (milestone 29, decision 0214; Gen/Forms/Mined.cs, Game.Sim's Riding): every one is laid whole, its line of one piece from the station to the last chamber; a cart takes whoever gets in from one end to the other, wakes the jars it goes by and runs over whoever stands in its way; rails join by themselves
// wherever they are laid; and all of it is saved as it is.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class MineTests
{
    const int TS = World.TS;

    static Play Field() => new(new TextMap([.. Enumerable.Repeat(new string('.', 44), 26)]));

    static void E(Play p, double then = 0.1)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Step(then);
    }

    // Rails along a way of tiles, corner to corner, and a cart on the first but one.
    static Play Track(params (int X, int Y)[] corners)
    {
        Play p = Field();
        (int x, int y) = corners[0];
        p.World.SetTile(TileLayer.Floor, x, y, Tiles.Rail);
        foreach ((int tx, int ty) in corners[1..])
            while ((x, y) != (tx, ty))
            {
                (x, y) = (x + Math.Sign(tx - x), y + Math.Sign(ty - y));
                p.World.SetTile(TileLayer.Floor, x, y, Tiles.Rail);
            }
        return p;
    }

    static void Cart(Play p, int x, int y) => p.World.SetTile(TileLayer.Object, x, y, Tiles.MineCart, Rails.YawAt(p.World, x, y));

    [Test]
    public static void EveryMineIsLaidWhole()
    {
        var plan = new Plan(1);
        StructureRule rule = plan.Structures.All[plan.Structures.IndexOf("old-mine")];
        const string rails = "RxyXYpJ", stops = "xyXYEDVHcsu12lmKN? ";
        const int lays = 400;
        (int shortest, int longest, int props, int wide, int high) = (int.MaxValue, 0, 0, 0, 0);
        long all = 0;
        int given = 0;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        for (int k = 1; k <= lays; k++)
        {
            string[] rows = Laid.LettersOf(rule, new Mulberry32(k * 7919));
            (wide, high) = (Math.Max(wide, rows[0].Length), Math.Max(high, rows.Length));
            int Count(string letters) => rows.Sum(r => r.Count(letters.Contains));
            Check.That(Count("+") == 1 && Count("@") == 1 && Count("xy") == 1 && Count("XY") == 1 && Count("12") == 2, $"Mine {k} has a way in, a place to stand, a cart, a full one and a chest.");
            // Where it was given up (decision 0232): boards, and six tiles of nothing behind them, or neither.
            Check.That((Count("J"), Count("I"), Count("v"), Count(" ")) is (1, 2, 5, 6) or (0, 0, 0, 0), $"Mine {k} was given up whole or not at all.");
            given += Count("J");
            // Its line: one piece, two ends, no tile of it with more than two beside it.
            var line = new List<(int X, int Y)>();
            for (int y = 0; y < rows.Length; y++)
                for (int x = 0; x < rows[y].Length; x++)
                    if (rails.Contains(rows[y][x])) line.Add((x, y));
            int Beside((int X, int Y) t) => Rails.Ways.Count(w => rails.Contains(rows[t.Y + w.Y][t.X + w.X]));
            Check.That(line.Count(t => Beside(t) == 1) == (Count("J") > 0 ? 4 : 2) && line.All(t => Beside(t) is 1 or 2), $"The rails of mine {k} are one line, or two with nothing between.");
            (shortest, longest, all) = (Math.Min(shortest, line.Count), Math.Max(longest, line.Count), all + line.Count);
            props += Count("pqz");
            // And everything one can stand on is walked to from the way in.
            int door = rows[0].Contains('+') ? 0 : rows.Length - 1;
            var seen = new HashSet<(int, int)> { (rows[door].IndexOf('+'), door) };
            var queue = new Queue<(int X, int Y)>(seen);
            while (queue.TryDequeue(out (int X, int Y) at))
                foreach ((int dx, int dy) in Rails.Ways)
                {
                    (int x, int y) = (at.X + dx, at.Y + dy);
                    if (y >= 0 && y < rows.Length && x >= 0 && x < rows[0].Length && !stops.Contains(rows[y][x]) && seen.Add((x, y))) queue.Enqueue((x, y));
                }
            Check.Equal(rows.Sum(r => r.Count(c => !stops.Contains(c))), seen.Count, $"All of mine {k} is walked to.");
        }
        Console.WriteLine($"  {given} of {lays} were given up");
        Check.That(given > lays * 3 / 4, "Most were given up somewhere.");
        Console.WriteLine($"  {lays} mines: {shortest} to {longest} tiles of rail, {all / (double)lays:0} on the mean; {props / (double)lays:0.0} pairs of props; {wide} by {high} tiles at the most; {clock.Elapsed.TotalMilliseconds / lays:0.00} ms each");
        Check.That(shortest >= 40, "No line is too short to ride.");
    }

    [Test]
    public static void ItTakesThemFromOneEndToTheOther()
    {
        Play p = Track((6, 6), (24, 6), (24, 16), (10, 16), (10, 20));
        Cart(p, 7, 6);
        p.Stand(7.5, 7.6).Step(0.1);
        Check.That(p.Session.Wild.Chosen.Thing == WildThing.Site, "Beside a cart E gets in.");
        E(p);
        Check.That(p.Session.Riding.Holds && p.World.GetTile(TileLayer.Object, 7, 6) == Tiles.None, "They are in it, and it is a tile no longer.");
        Ride first = p.Session.Riding.Now!;
        Check.That(first.Out == 0, "It starts off the longer way.");
        double fastest = 0, furthest = 0;
        (double X, double Y) was = (p.Player.Body.X, p.Player.Body.Y);
        double took = 0;
        while (took < 20 && p.Session.Riding.Now is not { Stands: true, Speed: 0 })
        {
            p.Session.Step();
            took += GameSession.Tick;
            fastest = Math.Max(fastest, p.Session.Riding.Now!.Speed);
            furthest = Math.Max(furthest, Math.Sqrt(Math.Pow(p.Player.Body.X - was.X, 2) + Math.Pow(p.Player.Body.Y - was.Y, 2)));
            was = (p.Player.Body.X, p.Player.Body.Y);
        }
        Console.WriteLine($"  46 tiles of rail in {took:0.0} s, {fastest / TS:0.0} tiles a second at the fastest");
        Check.That(took < 12 && Math.Abs(p.Player.Body.X / TS - 10.5) < 0.6 && Math.Abs(p.Player.Body.Y / TS - 20.2) < 1.2, "It comes to the other end of its rails by itself.");
        Check.That(furthest < Riding.Fastest * GameSession.Tick * 1.2 + 2.5, "Nobody leaps on the way, not at a corner either.");
        Check.That(p.Sounds.Contains(Cues.CartRolls) && p.Sounds.Contains(Cues.CartBumps), "One hears it roll, and the bump at the end.");
        E(p, 0.4);
        Check.That(!p.Session.Riding.Holds && p.Session.Riding.Now == null && Enumerable.Range(16, 6).Any(y => p.World.GetTile(TileLayer.Object, 10, y) == Tiles.MineCart), "E gets them out, and the cart stands there, a tile again.");
        Check.That(Math.Abs(p.Player.Body.X / TS - 10.5) > 0.6 && !Body.Blocked(p.World, (int)(p.Player.Body.X / TS), (int)(p.Player.Body.Y / TS)), "They stand beside it.");
    }

    // A line across with three tiles of nothing in it, and boards some way before them.
    static Play GivenUp()
    {
        Play p = Track((4, 8), (40, 8));
        for (int x = 28; x <= 30; x++)
        {
            p.World.SetTile(TileLayer.Floor, x, 8, Tiles.None);
            for (int y = 8; y <= 9; y++) p.World.SetTile(TileLayer.Ground, x, y, Tiles.None);
        }
        p.World.SetTile(TileLayer.Object, 20, 8, Tiles.MineBoards);
        p.World.SetTile(TileLayer.Object, 19, 8, Tiles.None);
        Cart(p, 5, 8);
        p.Stand(5.5, 9.6).Step(0.1);
        return p;
    }

    [Test]
    public static void PushedItGoesThroughBoardsAndFliesOverNothing()
    {
        Play p = GivenUp();
        var told = new List<RideMoment>();
        p.Session.Riding.Told += (moment, _, _, _) => told.Add(moment);
        E(p);
        p.Walk(1, 0);
        double highest = 0;
        for (int tick = 0; tick < 60 * 8 && p.Player.Body.X < 35 * TS; tick++)
        {
            p.Session.Step();
            highest = Math.Max(highest, p.Session.Riding.Now?.High ?? 0);
        }
        Check.That(told.Contains(RideMoment.Crashes) && !told.Contains(RideMoment.Cracks), "Pushed all the way it goes through them at once.");
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 20, 8), "and they are gone.");
        Check.That(told.Count(m => m == RideMoment.Leaps) == 1 && told.Count(m => m == RideMoment.Lands) == 1 && highest > 9, $"It flies once, {highest:0} high, and comes down once.");
        Check.That(p.Session.Riding.Holds && p.Player.Body.X >= 35 * TS && p.Session.Riding.Now!.Flies == 0, "They are over, and still in it.");
        // And back the same way, from a standing start.
        p.Walk(0, 0).Step(4);
        p.Walk(-1, 0);
        for (int tick = 0; tick < 60 * 12 && p.Player.Body.X > 24 * TS; tick++) p.Session.Step();
        Check.That(p.Player.Body.X <= 24 * TS && told.Count(m => m == RideMoment.Leaps) == 2, "It flies back as well.");
    }

    [Test]
    public static void ByItselfItOnlyCracksThemAndTheSecondTimeTheyGive()
    {
        Play p = GivenUp();
        var told = new List<RideMoment>();
        p.Session.Riding.Told += (moment, _, _, _) => told.Add(moment);
        E(p, 6);
        Check.That(told.Contains(RideMoment.Cracks) && !told.Contains(RideMoment.Crashes) && p.World.GetState(TileLayer.Object, 20, 8) == 1, "By itself it runs into them, and they have cracked.");
        p.Walk(-1, 0).Step(1.6);
        p.Walk(1, 0);
        for (int tick = 0; tick < 60 * 6 && !told.Contains(RideMoment.Crashes); tick++) p.Session.Step();
        Check.That(told.Contains(RideMoment.Crashes), "The second time it goes through.");
        // Too slow for what comes after, it stops where its rails end.
        for (int tick = 0; tick < 60 * 6 && p.Session.Riding.Now is not { Stands: true, Speed: 0 }; tick++)
        {
            p.Walk(p.Session.Riding.Now!.Speed > 80 ? -1 : 0, 0);
            p.Session.Step();
        }
        Check.That(!told.Contains(RideMoment.Leaps) && p.Player.Body.X < 28 * TS, "Held back it goes no further than its rails.");
    }

    [Test]
    public static void ItIsPushedAndHeldBackAndTurnsWhereTheRailsPart()
    {
        // A side line leaves the main one in the middle.
        Play p = Track((4, 8), (34, 8));
        for (int y = 9; y < 20; y++) p.World.SetTile(TileLayer.Floor, 20, y, Tiles.Rail);
        Cart(p, 5, 8);
        p.Stand(5.5, 9.6).Step(0.1);
        E(p);
        p.Walk(1, 0).Step(2.2);
        Check.That(p.Session.Riding.Now!.Speed > Riding.Runs + 10, $"Pushed along it is faster than by itself ({p.Session.Riding.Now!.Speed:0}).");
        double at = p.Player.Body.X;
        p.Walk(-1, 0).Step(1.4);
        Check.That(p.Session.Riding.Now!.Out == 2, "Held back it stops, and goes the other way.");
        p.Walk(0, 0).Step(1.6);
        p = Track((4, 8), (34, 8));
        for (int y = 9; y < 20; y++) p.World.SetTile(TileLayer.Floor, 20, y, Tiles.Rail);
        Cart(p, 5, 8);
        p.Stand(5.5, 9.6).Step(0.1);
        E(p);
        p.StepUntil(() => p.Session.Riding.Now!.X >= 17, 8);
        p.Walk(0, 1);
        p.StepUntil(() => p.Session.Riding.Now!.Y >= 11, 4);
        Check.That(p.Session.Riding.Now is { X: 20, Out: 1 }, "Where the rails part it takes the way that is pressed.");
        _ = at;
    }

    [Test]
    public static void WhoeverStandsOnTheRailsIsRunOver()
    {
        Play p = Track((4, 8), (30, 8));
        Cart(p, 5, 8);
        Mob beast = p.Spawn(Creatures.Mossback, 17.5, 8.5);
        beast.Health = beast.MaxHealth;
        p.Stand(5.5, 9.6).Step(0.1);
        E(p);
        double had = beast.Health;
        Check.That(p.StepUntil(() => beast.Health < had, 6), "It is run over.");
        double hit = had - beast.Health;
        p.Step(0.5);
        Check.That(hit is > 12 and < 60 && beast.Health >= had - hit - 0.01, $"Once, and hard ({hit:0} of {had:0}).");
        Check.That(p.Session.Riding.Holds && p.Sounds.Contains(Cues.CartHits), "And the cart goes on.");
    }

    [Test]
    public static void JarsWakeAsItGoesByAndFallAsleepAgain()
    {
        Play p = Track((4, 8), (30, 8));
        Cart(p, 5, 8);
        p.World.SetTile(TileLayer.Object, 16, 7, Tiles.MineProp);
        p.World.SetTile(TileLayer.Object, 24, 7, Tiles.MineProp);
        p.Stand(5.5, 9.6).Step(0.1);
        E(p);
        p.StepUntil(() => p.Session.Riding.Now!.X >= 17, 8);
        Check.That(p.World.GetTile(TileLayer.Object, 16, 7) == Tiles.MinePropLit && p.World.GetTile(TileLayer.Object, 24, 7) == Tiles.MineProp, "One wakes, and the next is still asleep.");
        p.Step(180);
        Check.That(p.World.GetTile(TileLayer.Object, 16, 7) == Tiles.MineProp && p.World.GetTile(TileLayer.Object, 24, 7) == Tiles.MineProp, "After some minutes both are asleep.");
    }

    [Test]
    public static void OneThatIsFullIsTippedOutFirst()
    {
        Play p = Track((4, 8), (30, 8));
        p.World.SetTile(TileLayer.Object, 6, 8, Tiles.MineCartFull);
        p.Stand(6.5, 9.6).Step(0.1);
        E(p, 2.0);
        Check.That(p.World.GetTile(TileLayer.Object, 6, 8) == Tiles.MineCart && p.Player.Bag.CountInSlots(Items.IronOre) + p.Session.Drops.All.Where(d => d.Item == Items.IronOre).Sum(d => d.Count) >= 9, "Its ore is theirs, and it is a cart like any other.");
        E(p);
        Check.That(p.Session.Riding.Holds, "And then one gets in.");
        p.World.SetTile(TileLayer.Object, 12, 12, Tiles.StuckPick);
        p = Field();
        p.World.SetTile(TileLayer.Object, 12, 12, Tiles.StuckPick);
        p.Stand(12.5, 13.5).Step(0.1);
        E(p, 3);
        Check.That(p.Player.Bag.CountInSlots(Items.CopperPick) == 1 && p.World.GetTile(TileLayer.Object, 12, 12) == Tiles.LooseStones, "A pick comes out of its stone.");
    }

    [Test]
    public static void RailsAndCartsCanBeTakenUpAndLaidAgain()
    {
        Play p = Track((10, 10), (16, 10));
        p.Give(Items.IronPick).Hold(Items.IronPick).Stand(13.5, 11.5).PointAt(13, 10).Use().Step(1.2).Use(false).Step(0.8);
        Check.That(p.World.GetTile(TileLayer.Floor, 13, 10) == Tiles.None && p.Player.Bag.CountInSlots(Items.RailItem) == 1, "A pick takes up a length of rail, and only that.");
        p.Hold(Items.RailItem).PointAt(13, 10).Use().Step(0.3).Use(false).Step(0.3);
        Check.Equal(Tiles.Rail, p.World.GetTile(TileLayer.Floor, 13, 10), "It is laid again.");
        p.Give(Items.CartItem).Hold(Items.CartItem).PointAt(13, 12).Use().Step(0.3).Use(false).Step(0.3);
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 13, 12), "A cart stands nowhere but on rails.");
        p.PointAt(14, 10).Use().Step(0.3).Use(false).Step(0.3);
        Check.Equal(Tiles.MineCart, p.World.GetTile(TileLayer.Object, 14, 10), "On them it does.");
        p.Hold(Items.IronPick).PointAt(14, 10).Use().Step(1.6).Use(false).Step(0.8);
        Check.That(p.World.GetTile(TileLayer.Object, 14, 10) == Tiles.None && p.Player.Bag.CountInSlots(Items.CartItem) == 1 && p.World.GetTile(TileLayer.Floor, 14, 10) == Tiles.Rail, $"And it is taken up with a pick, the rail under it left ({p.World.GetTile(TileLayer.Object, 14, 10)}, {p.Player.Bag.CountInSlots(Items.CartItem)}, {p.World.GetTile(TileLayer.Floor, 14, 10)}, {p.Player.Held.Item}, {p.Session.Drops.All.Count}).");
    }

    [Test]
    public static void ARideIsSavedAsItIs()
    {
        Play p = Track((6, 6), (24, 6), (24, 16));
        Cart(p, 7, 6);
        p.Stand(7.5, 7.6).Step(0.1);
        E(p, 1.5);
        SavedWorld saved = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test"));
        Check.Equal(p.Session.Riding.Now, saved.Riding.Ride, "The cart is saved where it is, as fast as it is.");
        Check.That(saved.Riding.Ride is { Ridden: true, Speed: > 40 }, "With whoever is in it.");
    }
}
