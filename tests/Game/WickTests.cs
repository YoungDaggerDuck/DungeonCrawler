// The light thieves (milestone 29, decision 0217): what they want and give, a torch carried off and had back, a gift and what comes of it, and one that comes along.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class WickTests
{
    const int TS = World.TS;

    static GameSession Begun(int seed)
    {
        GameSession s = NewGame.Start(seed);
        s.Spawning.Quiet = true;
        s.Step();
        return s;
    }

    // Puts the player into a den, at a place in tiles from its corner, and lets the world round it be made.
    static WickDen Goes(GameSession s, double x = 14.5, double y = 8.7)
    {
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "wick-den");
        s.Commands.Run($"/go {laid.X + 8} {laid.Y + 8}");
        s.Step();
        s.Player.StandAt((laid.X + x) * TS, (laid.Y + y) * TS);
        for (int k = 0; k < 6; k++) s.Step();
        return s.Wicks.Dens.First(d => d.X == laid.X && d.Y == laid.Y);
    }

    static void Steps(GameSession s, double seconds, Func<bool>? until = null)
    {
        for (int k = 0; k < seconds * 60 && !(until?.Invoke() ?? false); k++) s.Step();
    }

    // Uses what is theirs, by a click on the thing itself.
    static bool Uses(GameSession s, double x, double y)
    {
        s.Step();
        return s.Wild.Pointed(x, y) is { Thing: WildThing.Wicks } use && s.Wild.Use(use);
    }

    static double HeapX(WickDen d) => d.X * TS + WickPlan.Foot.X;
    static double HeapY(WickDen d) => d.Y * TS + WickPlan.Foot.Y;

    [Test]
    public static void WhatTheyWantAndGiveIsThere()
    {
        Check.That(WickPlan.Rows.All(r => r.Length == WickPlan.Wide), "The den's rows are all as long.");
        foreach ((double x, double y) in WickPlan.Spots.Concat(WickPlan.Shows))
            Check.That(WickPlan.Rows[(int)(y / TS)][(int)(x / TS)] == ',' && !(x / TS >= WickPlan.Heap.X && x / TS < WickPlan.Heap.X + 3 && y / TS >= WickPlan.Heap.Y - 1 && y / TS < WickPlan.Heap.Y + 1), $"One of them can stand at {x}, {y}.");
        Check.Equal(2, WickPlan.Brightness(Items.Named("ruby")!.Id), "A gem is bright.");
        Check.Equal(0, WickPlan.Brightness(Items.Torch), "A torch is not: they have enough of those.");
        for (int how = 1; how <= 3; how++)
            for (int gifts = 1; gifts < 40; gifts++)
                for (int which = 0; which < 2; which++) Check.That(WickPlan.Offer(gifts, how, gifts, how, which) is (> 0, > 0), "What they set out is something.");
    }

    [Test]
    public static void ThereAreTwoOnHomesLand()
    {
        foreach (int seed in new[] { 1, 2, 3, 42 })
        {
            Plan plan = Begun(seed).Generation.Plan!;
            Check.Equal(2, plan.Landmarks.Everywhere().Count(l => plan.Structures.All[l.Kind].Kind.Name == "wick-den"), $"Seed {seed}: two dens, one in each land.");
        }
    }

    // Sets a torch somewhere outside the den to which there is a way, and says where.
    static (int X, int Y) Torched(GameSession s, WickDen d, int least, int most)
    {
        int hx = d.X + WickPlan.Heap.X + 1, hy = d.Y + WickPlan.Heap.Y + 1;
        for (int r = least; r <= most; r++)
            for (int y = d.Y - r; y <= d.Y + WickPlan.High + r; y++)
                for (int x = d.X - r; x <= d.X + WickPlan.Wide + r; x++)
                {
                    bool rim = x < d.X || y < d.Y || x >= d.X + WickPlan.Wide || y >= d.Y + WickPlan.High;
                    if (!rim || Math.Max(Math.Abs(x - hx), Math.Abs(y - hy)) != r || !Wayfinding.Open(s.World, x, y) || s.World.GetTile(TileLayer.Object, x, y) != Tiles.None) continue;
                    if (!s.Wayfinding.Next(hx, hy, x, y, out _)) continue;
                    s.World.SetTile(TileLayer.Object, x, y, Tiles.Torch);
                    return (x, y);
                }
        throw new InvalidOperationException("There is no way out of the den.");
    }

    [Test]
    public static void ATorchIsCarriedOff()
    {
        GameSession s = Begun(3);
        WickDen d = Goes(s, 4.5, 9.5);
        Check.Equal(WickPlan.Many, d.Folk.Count, "They are at home.");
        var told = new List<WickMoment>();
        s.Wicks.Told += (moment, _, _, _) => told.Add(moment);
        (int x, int y) = Torched(s, d, 13, 24);
        Steps(s, 90, () => s.World.GetTile(TileLayer.Object, x, y) != Tiles.Torch);
        Check.Equal(Tiles.None, s.World.GetTile(TileLayer.Object, x, y), "One of them has gone out and taken it.");
        Check.Equal(1, d.Folk.Count(w => w.Torch), "It carries it, burning.");
        Steps(s, 60, () => d.Taken > 0);
        Check.Equal(1, d.Taken, "It lies on their heap.");
        Check.That(told.Contains(WickMoment.Takes) && told.Contains(WickMoment.Sets), "And both could be seen and heard.");

        // At the heap, with nothing bright, one has it back.
        s.Player.StandAt(HeapX(d), HeapY(d) + 22);
        Check.That(Uses(s, HeapX(d), HeapY(d) - 6), "E at the heap.");
        Check.Equal(0, d.Taken, "They give back what was the player's.");
        Check.That(s.Drops.All.Any(k => k.Item == Items.Torch) || s.Player.Bag.CountInSlots(Items.Torch) > 0, "The torch is there.");
        Check.That(d.Folk.Any(w => w.Act == WickAct.Sorry), "And they hang their heads.");
        double quiet = d.Quiet;
        Check.That(quiet > s.Tavern.Hours, "For a while nobody goes out again.");
    }

    [Test]
    public static void CaughtItLetsGo()
    {
        GameSession s = Begun(3);
        WickDen d = Goes(s, 4.5, 9.5);
        Torched(s, d, 13, 24);
        Steps(s, 90, () => d.Folk.Any(w => w.Torch && w.Act == WickAct.Home && w.For > 0.6));
        Wick thief = d.Folk.First(w => w.Torch);
        int had = s.Player.Bag.CountInSlots(Items.Torch);
        s.Player.StandAt(thief.Self.X + 6, thief.Self.Y - s.Player.Body.HalfH);
        s.Step();
        Check.That(!thief.Torch && thief.Act == WickAct.Flees, "Whoever comes up to it has the torch, and it runs.");
        Steps(s, 2);
        Check.That(s.Player.Bag.CountInSlots(Items.Torch) == had + 1 || s.Drops.All.Any(k => k.Item == Items.Torch), "The torch is the player's again.");
        Check.Equal(0, d.Taken, "And not on their heap.");
        Steps(s, 30, () => thief.Act is WickAct.Rests or WickAct.Goes);
        Check.That(thief.Act is WickAct.Rests or WickAct.Goes, "Home, it is about as before.");
    }

    [Test]
    public static void SomethingBrightForSomethingElse()
    {
        GameSession s = Begun(3);
        WickDen d = Goes(s, 12.5, 7.7);
        ushort ruby = Items.Named("ruby")!.Id;
        s.Player.Bag.Put(0, new ItemStack(ruby, 2));
        s.Input = new PlayerInput { Slot = 0 };
        Steps(s, 4);
        Check.That(d.Folk.Count(w => w.Act == WickAct.Stares) is > 1 and <= Wicks.Come, $"They come to look at it: {d.Folk.Count(w => w.Act == WickAct.Stares)}.");
        s.Player.StandAt(HeapX(d) + 6, HeapY(d) + 24);
        Check.That(Uses(s, HeapX(d), HeapY(d) - 6), "It is given to them.");
        Check.Equal(1, s.Player.Bag.CountInSlots(ruby), "One is theirs now.");
        Check.That(d.Folk.Any(w => w.Act == WickAct.Cheers), "They are glad.");
        Steps(s, 12, () => d.Folk.Count(w => w.Act == WickAct.Shows) == 3);
        Check.Equal(3, d.Folk.Count(w => w.Act == WickAct.Shows), "Three things lie there, and somebody by each.");
        Check.That(!Uses(s, HeapX(d), HeapY(d) - 20), "Nothing more is wanted at the heap for now.");

        // They wait, even if one goes away for a time.
        s.Commands.Run("/go start");
        Steps(s, 1);
        Check.That(!d.Here, "They are not in the world while nobody is near.");
        d = Goes(s, 8.5, 8.6);
        Check.Equal(3, d.Folk.Count(w => w.Act == WickAct.Shows), "The three still lie there.");
        (ushort item, int count) = WickPlan.Offer(d.X, d.Y, d.Gifts, d.Gave, 1);
        Check.Equal(1, count, "For a gem, one thing worth having.");
        s.Player.StandAt(d.X * TS + WickPlan.Shows[1].X, d.Y * TS + WickPlan.Shows[1].Y + 14);
        Check.That(Uses(s, d.X * TS + WickPlan.Shows[1].X, d.Y * TS + WickPlan.Shows[1].Y - 6), "One is taken.");
        Check.That(!d.Owes, "That was it.");
        Steps(s, 6);
        Check.That(Enumerable.Range(0, Bag.AllSlots).Any(k => s.Player.Bag[k].Item == item), $"It is the player's: {Items.Of(item).Title}.");
        Check.That(d.Folk.All(w => w.Thing < 0), "The others have been carried back.");
    }

    [Test]
    public static void OneComesAlong()
    {
        GameSession s = Begun(3);
        WickDen d = Goes(s, 8.5, 9.4);
        (d.Gave, d.Owes, d.Gifts) = (1, true, 1);
        s.Commands.Run("/go start");
        Steps(s, 1);
        d = Goes(s, 9.6, 9.2);
        s.Player.StandAt(d.X * TS + WickPlan.Shows[2].X - 12, d.Y * TS + WickPlan.Shows[2].Y + 8);
        Check.That(Uses(s, d.X * TS + WickPlan.Shows[2].X, d.Y * TS + WickPlan.Shows[2].Y - 6), "The third of the three is one of them.");
        Check.Equal(WickPlan.Many - 1, d.Folk.Count, "There is one fewer at home.");
        Check.That(s.Wicks.Friend != null, "It comes along.");

        double Off() => Math.Sqrt(Math.Pow(s.Wicks.Friend!.Self.X - s.Player.Body.X, 2) + Math.Pow(s.Wicks.Friend.Self.Y - s.Player.Body.Y, 2)) / TS;
        double most = 0;
        for (int k = 0; k < 60 * 6; k++)
        {
            s.Input = new PlayerInput { MoveX = k < 150 ? 1 : -1, MoveY = 0.2 };
            s.Step();
            most = Math.Max(most, Off());
        }
        Check.That(most < 5, $"It keeps up with whoever walks: {most:0.0} tiles behind at the most.");
        s.Input = default;
        s.Commands.Run("/go start");
        Steps(s, 1);
        Check.That(Off() < 4, "Far away it is beside them again.");
        s.Commands.Run("/time 1d");
        Steps(s, 6);
        Check.That(s.Wicks.Friend == null, "After a day it takes its leave.");
    }

    [Test]
    public static void TheyAreSavedAsTheyStand()
    {
        SavedOn.Ends("A torch on its way home", 3, s =>
        {
            s.Step();
            WickDen d = Goes(s, 4.5, 9.5);
            Torched(s, d, 13, 24);
            Steps(s, 90, () => d.Folk.Any(w => w.Torch && w.Act == WickAct.Home && w.For > 0.4));
        }, (_, _) => { }, 60 * 12);
        SavedOn.Ends("Three things set out, and one that has come along", 3, s =>
        {
            s.Step();
            WickDen d = Goes(s, 8.5, 9.4);
            s.Player.Bag.Put(0, new ItemStack(Items.Named("ruby")!.Id, 1));
            s.Player.StandAt(HeapX(d) + 6, HeapY(d) + 24);
            s.Input = new PlayerInput { Slot = 0 };
            Uses(s, HeapX(d), HeapY(d) - 6);
            Steps(s, 3);
        }, (_, _) => { }, 60 * 12);
    }
}
