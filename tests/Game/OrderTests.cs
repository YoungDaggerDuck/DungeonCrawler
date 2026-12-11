// Tests of orders (Game.Sim's Orders.cs): what the interface asks of the session is carried out at the start of
// the next tick, in the order given, before the player acts; the interface's preview is the bag as that tick
// will make it; the same intents and orders give the same world; and a world saved with a stack lifted, time
// passing and commands given, then loaded and played on, ends as the world played straight through.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class OrderTests
{
    const int TS = World.TS;

    [Test]
    public static void AnOrderIsCarriedOutAtTheStartOfTheNextTickInTheOrderGiven()
    {
        var play = new Play(new TextMap("#######", "#.@...#", "#######")).Give(Items.Earth, 20);
        play.Ask(Order.Click(0)).Ask(Order.Click(5));
        Check.Equal(new ItemStack(Items.Earth, 20), play.Player.Bag[0], "Asked for, nothing has moved yet.");
        play.Session.Step();
        Check.That(play.Player.Bag[0].IsEmpty && play.Player.Bag[5] == new ItemStack(Items.Earth, 20), "A tick later the stack was lifted and put down, in that order.");

        play.Ask(Order.Click(0)).Ask(Order.Click(5)); // the other way round: lifting from 0 lifts nothing
        play.Session.Step();
        Check.That(play.Player.Bag[5].IsEmpty && play.Player.Bag.Lifted == new ItemStack(Items.Earth, 20), "Given the other way round, the second lifts what the first could not put: order matters.");
    }

    [Test]
    public static void AStackMovedIntoTheHeldSlotIsHeldThatSameTick()
    {
        var play = new Play(new TextMap("#######", "#.@...#", "#######"));
        play.Player.Bag.Put(15, new ItemStack(Items.Earth, 3));
        play.Session.Input.Slot = 0;
        play.Session.Step();
        play.PointAt(3, 1).Use();
        play.Ask(Order.Click(15)).Ask(Order.Click(0));
        play.Session.Step();
        Check.Equal(Tiles.EarthWall, play.World.GetTile(TileLayer.Wall, 3, 1), "Orders run before the player steps: the earth moved into the held slot is placed in the same tick.");
        Check.Equal(2, play.Player.Bag[0].Count, "And one was spent.");
    }

    [Test]
    public static void ThePreviewIsTheBagAsTheNextTickWillMakeIt()
    {
        var play = new Play(new TextMap("#########", "#..@....#", "#########")).AimAt(7, 1.5);
        play.Give(Items.Earth, 150).Give(Items.Stone, 40).Give(Items.WoodPick);
        var dice = new Mulberry32(7);
        for (int round = 0; round < 400; round++)
        {
            for (int n = dice.Below(4); n > 0; n--)
            {
                int slot = dice.Below(Bag.Slots);
                play.Ask(dice.Below(6) switch
                {
                    0 => Order.QuickMove(slot),
                    1 => Order.Swap(slot, dice.Below(Bag.Hotbar)),
                    2 => Order.PutBack(),
                    3 => Order.Throw(dice.Chance(0.5)),
                    _ => Order.Click(slot, dice.Chance(0.3)),
                });
            }
            Bag before = play.Player.Bag.Copy();
            Bag preview = play.Session.Orders.Preview(play.Player.Bag);
            Check.That(play.Player.Bag.SameAs(before), "Looking ahead leaves the bag itself as it was.");
            // The orders are the first thing a tick does (what is taken up from the ground comes later in it).
            play.Session.Orders.Step();
            Check.That(play.Player.Bag.SameAs(preview), $"Once the orders are carried out, the bag is the preview (round {round}).");
            Check.Equal(0, play.Session.Orders.Waiting.Count, "And none is left waiting.");
        }
    }

    [Test]
    public static void TheSameIntentsAndOrdersForTenThousandTicksGiveTheSameWorld()
    {
        ulong Run()
        {
            GameSession s = NewGame.Start(1);
            var dice = new Mulberry32(99);
            for (int tick = 0; tick < 10_000; tick++)
            {
                if (tick % 15 == 0)
                {
                    s.Input = new PlayerInput
                    {
                        MoveX = dice.Below(3) - 1, MoveY = dice.Below(3) - 1,
                        AimX = s.Player.Body.X + dice.Between(-40.0, 40.0), AimY = s.Player.Body.Y + dice.Between(-40.0, 40.0),
                        UseHeld = dice.Chance(0.5), Slot = dice.Below(Bag.Hotbar),
                    };
                    // Home is kept near, so that the run stays where there is something to do.
                    if (Math.Abs(s.Player.Body.X) > 6 * TS) s.Input.MoveX = -Math.Sign(s.Player.Body.X);
                    if (Math.Abs(s.Player.Body.Y) > 5 * TS) s.Input.MoveY = -Math.Sign(s.Player.Body.Y);
                }
                if (tick % 40 == 7) s.Orders.Add(Order.Click(dice.Below(Bag.Slots), dice.Chance(0.3)));
                if (tick % 90 == 11) s.Orders.Add(Order.Throw(dice.Chance(0.5)));
                if (tick % 120 == 13) s.Orders.Add(Order.PutBack());
                if (tick % 700 == 5) s.Orders.Add(Order.Command(dice.Chance(0.5) ? "/give earth 12" : "/spawn mossback"));
                if (tick == 5000) s.Orders.Add(Order.Command("/time pass 20s"));
                s.Step();
            }
            return s.Hash();
        }
        Check.Equal(Run(), Run(), "The same seed, intents and orders give the same world after 10,000 ticks.");
    }

    [Test]
    public static void SavingAndLoadingMidMoveEqualsPlayingStraightThrough()
    {
        const int Ticks = 2400;
        // At each tick, the same intents and orders whichever session is played: a stack lifted and left lifted
        // across the saves, things given, thrown and put back, creatures spawned, and time let pass.
        static void Script(GameSession s, int tick)
        {
            var dice = new Mulberry32((uint)(tick / 20 * 104729 + 3));
            s.Input = new PlayerInput
            {
                MoveX = dice.Below(3) - 1, MoveY = dice.Below(3) - 1,
                AimX = s.Player.Body.X + dice.Between(-30.0, 30.0), AimY = s.Player.Body.Y + dice.Between(-30.0, 30.0),
                UseHeld = dice.Chance(0.4), Slot = tick % 20 == 0 ? dice.Below(4) : null,
            };
            // Nothing is struck from tick 380 to 820, nor from 1000 to 1500, so that the tiles struck before have
            // healed (5 s) while the drop thrown at 700 still waits to be taken up (2 s), and while the time let
            // pass at 1300 runs: there are moments to save each.
            if (tick is (>= 380 and <= 820) or (>= 1000 and <= 1500)) s.Input.UseHeld = false;
            if (Math.Abs(s.Player.Body.X) > 5 * TS) s.Input.MoveX = -Math.Sign(s.Player.Body.X);
            if (Math.Abs(s.Player.Body.Y) > 4 * TS) s.Input.MoveY = -Math.Sign(s.Player.Body.Y);
            if (tick == 10) s.Orders.Add(Order.Command("/give stone 30"));
            if (tick == 15) s.Orders.Add(Order.Command("/give moss 7"));
            if (tick % 200 == 50) s.Orders.Add(Order.Click(4 + tick / 200 % 3));      // lifts, and leaves it lifted for a while
            if (tick % 200 == 170) s.Orders.Add(Order.Click(20 + tick / 200 % 7));    // puts it down in the bag
            if (tick == 650 && s.Player.Bag.Lifted.IsEmpty && s.Player.Bag.SlotOf(Items.Stone) is int stone and >= 0)
                s.Orders.Add(Order.Click(stone));                                          // the stones lifted
            if (tick == 700) s.Orders.Add(Order.Throw(one: true));                         // and one of them thrown
            if (tick == 900) s.Orders.Add(Order.Command("/spawn mossback 2"));
            if (tick == 1300) s.Orders.Add(Order.Command("/time pass 3s"));
            if (tick == 1700) s.Orders.Add(Order.PutBack());
        }

        GameSession straight = NewGame.Start(1);
        var hashes = new Dictionary<int, (ulong Hash, bool Lifted, bool Passing, bool Thrown)>();
        for (int tick = 0; tick < Ticks; tick++)
        {
            Script(straight, tick);
            straight.Step();
            if (straight.Flight.All.Count == 0 && straight.Digging.Count == 0 && straight.Orders.Waiting.Count == 0)
                hashes[tick + 1] = (straight.Hash(), !straight.Player.Bag.Lifted.IsEmpty, straight.Passing > 0,
                    straight.Drops.All.Any(d => d.TakenAfter == Drops.ThrownTakenAfter && d.Age < d.TakenAfter));
        }
        ulong end = straight.Hash();
        // A moment with a stack lifted, one while time passes, one while a thrown drop still waits to be taken
        // up, and one plain.
        int lifted = hashes.Where(h => h.Value.Lifted && h.Key > 300).Select(h => h.Key).Min();
        int thrown = hashes.Where(h => h.Value.Thrown).Select(h => h.Key).Min();
        int passing = hashes.Where(h => h.Value.Passing).Select(h => h.Key).Min();
        int plain = hashes.Where(h => !h.Value.Lifted && !h.Value.Passing && h.Key > 1800).Select(h => h.Key).Min();
        foreach (int at in new[] { lifted, thrown, passing, plain })
        {
            using var temp = new TempFolder("orders");
            var storage = new Storage(temp.Folder);
            OpenedWorld first = SavedGame.Begin(storage, 1, "w");
            for (int tick = 0; tick < at; tick++)
            {
                Script(first.Session, tick);
                first.Session.Step();
            }
            Check.Equal(hashes[at].Hash, first.Session.Hash(), $"Up to tick {at} the saved world plays as the one never saved.");
            SaveResult saved = first.Saving.SaveNow();
            Check.That(saved.Done, $"The save at tick {at} was written: {saved.Problem}");
            first.Dispose(); // the window closes, and lets go of the world
            using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
            Check.Equal(hashes[at].Hash, again.Session.Hash(), $"Opened again at tick {at} (lifted: {hashes[at].Lifted}, passing: {hashes[at].Passing}), it is the world played straight through: the bag, what is lifted and time still to pass came back.");
            for (int tick = at; tick < Ticks; tick++)
            {
                Script(again.Session, tick);
                again.Session.Step();
            }
            Check.Equal(end, again.Session.Hash(), $"Saved at tick {at}, loaded and played on, it ends as the world played straight through.");
        }
    }
}
