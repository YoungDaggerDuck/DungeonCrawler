// Tests of the bag (Game.Sim's Bag.cs and Bag.Moves.cs): its table of rules for clicks on slots, row by row;
// moving a stack between the hotbar and the rest of the bag; swapping with a slot of the hotbar; putting a
// lifted stack back; taking things up onto stacks, then into the hotbar, then the bag; throwing; and that no
// run of moves, however long and however random, makes or loses an item.

using System.Buffers;
using System.Text.Json;
using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class BagTests
{
    static ItemStack Earth(int n) => new(Items.Earth, n);
    static ItemStack Stone(int n) => new(Items.Stone, n);
    static readonly ItemStack Pick = new(Items.WoodPick, 1), Sword = new(Items.WoodSword, 1);

    static Bag With(params (int Slot, ItemStack Stack)[] stacks)
    {
        var bag = new Bag();
        foreach ((int slot, ItemStack stack) in stacks) bag.Put(slot, stack);
        return bag;
    }

    [Test]
    public static void TheRulesOfStacks()
    {
        // Nothing lifted, a stack in the slot: the left button lifts all of it, the right half, rounded up.
        Bag bag = With((12, Earth(7)));
        bag.Click(12, right: false);
        Check.That(bag.Lifted == Earth(7) && bag[12].IsEmpty && bag.LiftedFrom == 12, "A left click lifts the whole stack, from its slot.");
        bag = With((12, Earth(7)));
        bag.Click(12, right: true);
        Check.That(bag.Lifted == Earth(4) && bag[12] == Earth(3), "A right click lifts half of seven, rounded up: four, leaving three.");
        bag = With((12, Earth(1)));
        bag.Click(12, right: true);
        Check.That(bag.Lifted == Earth(1) && bag[12].IsEmpty, "Half of one is that one.");

        // Nothing lifted, an empty slot: nothing, by either button.
        foreach (bool right in new[] { false, true })
        {
            bag = With((0, Earth(5)));
            Bag before = bag.Copy();
            bag.Click(20, right);
            Check.That(bag.SameAs(before) && bag.LiftedFrom == -1, $"A click of the {(right ? "right" : "left")} button on an empty slot with nothing lifted does nothing.");
        }

        // A stack lifted, an empty slot: the left button puts it all down, the right one.
        bag = With((3, Earth(9)));
        bag.Click(3, false);
        bag.Click(25, false);
        Check.That(bag[25] == Earth(9) && bag.Lifted.IsEmpty && bag.LiftedFrom == -1, "A left click on an empty slot puts all of what is lifted down, and nothing is lifted after.");
        bag = With((3, Earth(9)));
        bag.Click(3, false);
        bag.Click(25, true);
        Check.That(bag[25] == Earth(1) && bag.Lifted == Earth(8) && bag.LiftedFrom == 3, "A right click puts one down and keeps the rest lifted, from where it came.");

        // A stack lifted, the same kind with room: as many as fit, or one.
        bag = With((3, Earth(10)), (30, Earth(95)));
        bag.Click(3, false);
        bag.Click(30, false);
        Check.That(bag[30] == Earth(99) && bag.Lifted == Earth(6), "A left click on a stack of its kind puts as many as fit; the rest stays lifted.");
        bag = With((3, Earth(10)), (30, Earth(95)));
        bag.Click(3, false);
        bag.Click(30, true);
        Check.That(bag[30] == Earth(96) && bag.Lifted == Earth(9), "A right click puts one.");

        // A stack lifted, the same kind and full: the left button swaps, the right does nothing.
        bag = With((3, Earth(6)), (30, Earth(99)));
        bag.Click(3, false);
        bag.Click(30, false);
        Check.That(bag[30] == Earth(6) && bag.Lifted == Earth(99) && bag.LiftedFrom == 30, "A left click on a full stack of its kind swaps the two.");
        bag = With((3, Earth(6)), (30, Earth(99)));
        bag.Click(3, false);
        Bag lifting = bag.Copy();
        bag.Click(30, true);
        Check.That(bag.SameAs(lifting), "A right click on a full stack of its kind does nothing.");
        bag = With((1, Pick), (2, Pick));
        bag.Click(1, false);
        bag.Click(2, false);
        Check.That(bag[2] == Pick && bag.Lifted == Pick && bag[1].IsEmpty, "A tool on a tool of its kind: each is a full stack of one, so they swap.");

        // A stack lifted, another kind: either button swaps.
        foreach (bool right in new[] { false, true })
        {
            bag = With((3, Earth(6)), (30, Stone(40)));
            bag.Click(3, false);
            bag.Click(30, right);
            Check.That(bag[30] == Earth(6) && bag.Lifted == Stone(40) && bag.LiftedFrom == 30, $"A click of the {(right ? "right" : "left")} button on another kind swaps the two.");
        }
        bag = With((3, Sword), (30, Earth(50)));
        bag.Click(3, false);
        bag.Click(30, true);
        Check.That(bag[30] == Sword && bag.Lifted == Earth(50), "A tool lifted onto a stack of another kind swaps too, whole.");
    }

    [Test]
    public static void ShiftMovesAStackBetweenTheHotbarAndTheRestOfTheBag()
    {
        Bag bag = With((2, Earth(30)), (15, Earth(90)), (17, Stone(5)));
        bag.QuickMove(2);
        Check.That(bag[15] == Earth(99) && bag[10] == Earth(21) && bag[2].IsEmpty, "From the hotbar, a stack goes onto its kind in the bag first, then into the bag's first empty slot.");
        bag.QuickMove(17);
        Check.That(bag[0] == Stone(5) && bag[17].IsEmpty, "From the bag, it goes into the hotbar's first empty slot.");

        bag = new Bag();
        for (int i = Bag.Hotbar; i < Bag.Slots; i++) bag.Put(i, Earth(99));
        bag.Put(4, Earth(50));
        bag.QuickMove(4);
        Check.Equal(Earth(50), bag[4], "When the bag has no room, the stack stays where it was.");

        bag = With((4, Earth(8)), (5, Stone(3)));
        bag.Click(5, false);
        bag.QuickMove(4);
        Check.That(bag[4] == Stone(3) && bag.Lifted == Earth(8), "With a stack lifted, shift and a click is a plain click: here a swap.");
    }

    [Test]
    public static void ANumberKeyOverASlotSwapsItWithThatSlotOfTheHotbar()
    {
        Bag bag = With((25, Earth(12)), (2, Pick));
        bag.SwapWithHotbar(25, 2);
        Check.That(bag[2] == Earth(12) && bag[25] == Pick, "The slot under the pointer and the hotbar's slot change places.");
        Bag before = bag.Copy();
        bag.SwapWithHotbar(2, 2);
        Check.That(bag.SameAs(before), "A slot swapped with itself stays as it is.");
        bag.Click(25, false);
        Bag lifting = bag.Copy();
        bag.SwapWithHotbar(30, 1);
        Check.That(bag.SameAs(lifting), "Nothing is swapped while a stack is lifted.");
    }

    [Test]
    public static void ALiftedStackGoesBackWhereItCameFromOrWhereThereIsRoom()
    {
        Bag bag = With((22, Earth(40)));
        bag.Click(22, false);
        Check.That(bag.PutBack().IsEmpty && bag[22] == Earth(40) && bag.Lifted.IsEmpty && bag.LiftedFrom == -1, "Put back, a stack goes to the slot it came from.");

        bag = With((22, Earth(40)));
        bag.Click(22, false);
        bag.Put(22, Stone(1)); // its slot was filled meanwhile (by loading, say)
        bag.PutBack();
        Check.That(bag[0] == Earth(40) && bag[22] == Stone(1), "If that slot holds another kind, it goes as anything taken up goes: the hotbar's first empty slot.");

        bag = new Bag();
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, Stone(99));
        bag.Put(5, Earth(90));
        bag.Click(5, false);
        bag.Put(5, Stone(99));
        ItemStack left = bag.PutBack();
        Check.Equal(Earth(90), left, "What finds no room is given back, for the order to lay at the player's feet.");
        Check.That(bag.Lifted.IsEmpty, "Nothing is lifted after.");
    }

    [Test]
    public static void WhatIsTakenUpGoesOntoStacksThenTheHotbarThenTheBag()
    {
        Bag bag = With((0, Pick), (13, Earth(98)));
        Check.Equal(0, bag.Add(Items.Earth, 3), "Three of earth fit.");
        Check.That(bag[13] == Earth(99) && bag[1] == Earth(2), "Onto the stack of their kind first, though it is in the bag, then into the hotbar's first empty slot.");
        for (int i = 0; i < Bag.Hotbar; i++)
            if (bag[i].IsEmpty) bag.Put(i, Sword);
        bag.Add(Items.Stone, 5);
        Check.Equal(Stone(5), bag[10], "With the hotbar full, the bag's first empty slot.");
        Check.Equal(5, bag.CountOf(Items.Stone), "All of it is carried.");
    }

    [Test]
    public static void ThrownDropsWaitBeforeTheyAreTakenUp()
    {
        var play = new Play(new TextMap("##########", "#........#", "#.@......#", "#........#", "##########"));
        play.Give(Items.Earth, 10).AimAt(8.5, 2.5);
        play.Ask(Order.Click(0)).Ask(Order.Throw());
        play.Step(GameSession.Tick);
        Check.Equal(0, play.Player.Bag.CountOf(Items.Earth), "The lifted stack left the bag when it was thrown.");
        Drop drop = play.Session.Drops.All.Single();
        Check.That(drop.Count == 10 && drop.TakenAfter == Drops.ThrownTakenAfter, "It is one drop of all ten, which waits longer than a dug one before it can be taken up.");
        play.Step(1);
        double far = drop.Body.X - play.Player.Body.X;
        Check.That(far > Drops.ThrowReach * 0.8 && far < Drops.ThrowReach * 1.05, $"It was thrown a tile and a half ahead, towards the aim: {far / World.TS:0.00} tiles.");
        play.Walk(1, 0).Step(0.3).Walk(0, 0).Step(0.3);
        Check.Equal(0, play.Player.Bag.CountOf(Items.Earth), "Walked onto before it has waited, it is not taken up.");
        Check.That(play.StepUntil(() => play.Player.Bag.CountOf(Items.Earth) == 10, 3), "Once it has waited, it is.");

        play.Ask(Order.Click(0)).Ask(Order.Throw(one: true)).Step(GameSession.Tick);
        Check.That(play.Session.Drops.All.Count == 1 && play.Session.Drops.All[0].Count == 1 && play.Player.Bag.Lifted.Count == 9, "Thrown with the right button, only one goes, and the rest stays lifted.");
    }

    [Test]
    public static void AFullBagLeavesWhatItCannotHoldAndSaysSo()
    {
        var play = new Play(new TextMap("#######", "#.@...#", "#######"));
        for (int i = 0; i < Bag.Slots; i++) play.Player.Bag.Put(i, Stone(99));
        play.Session.Drops.Spawn(Items.Earth, 4, 2.5 * World.TS, 1.5 * World.TS);
        play.Step(1);
        Check.Equal(4, play.Session.Drops.All.Single().Count, "A drop with no room in the bag stays on the ground.");
        Check.That(play.Notes.Any(n => n.Kind == NoteKind.NoRoom && n.Item == Items.Earth && n.Count == 4), "And the player is told there is no room for it.");
        Check.Equal(1, play.Notes.Count(n => n.Kind == NoteKind.NoRoom), "Once, though they stand by it for a second: not every tick.");
        play.Walk(1, 0).Step(0.5).Walk(-1, 0).Step(0.5).Walk(0, 0).Step(0.2);
        Check.Equal(2, play.Notes.Count(n => n.Kind == NoteKind.NoRoom), "Gone out of reach of it and come back, they are told again.");
        play.Player.Bag.Take(7, 99);
        Check.That(play.StepUntil(() => play.Session.Drops.All.Count == 0, 2), "Once there is room, it is taken up.");
        Check.That(play.Notes.Any(n => n.Kind == NoteKind.Took && n.Item == Items.Earth && n.Count == 4), "And the player is told what they took.");
    }

    [Test]
    public static void NoRunOfMovesMakesOrLosesAnItem()
    {
        var map = new TextMap("############", "#..........#", "#....@.....#", "#..........#", "############");
        int moves = 0, thrown = 0, putBack = 0;
        for (int seed = 1; seed <= 300; seed++)
        {
            var play = new Play(map, seed);
            var dice = new Mulberry32((uint)seed * 2654435761u);
            // A bag of a few kinds, some of them tools, with some space left.
            foreach (ushort item in new[] { Items.Earth, Items.Stone, Items.Torch, Items.Moss })
                play.Player.Bag.Add(item, dice.Below(250) + 1);
            for (int i = dice.Below(4); i >= 0; i--) play.Player.Bag.Add(Items.WoodPick, 1);
            var totals = Totals(play);
            for (int step = 0; step < 300; step++)
            {
                int what = dice.Below(10);
                int slot = dice.Below(Bag.Slots + 2) - 1; // now and then a slot there is not
                Order order = what switch
                {
                    < 5 => Order.Click(slot, dice.Chance(0.4)),
                    5 => Order.QuickMove(slot),
                    6 => Order.Swap(slot, dice.Below(Bag.Hotbar + 1)),
                    7 => Order.Throw(dice.Chance(0.5)),
                    8 => Order.PutBack(),
                    _ => Order.Click(dice.Below(Bag.Slots), false),
                };
                if (order.Kind == OrderKind.Throw && !play.Player.Bag.Lifted.IsEmpty) thrown++;
                if (order.Kind == OrderKind.PutBack && !play.Player.Bag.Lifted.IsEmpty) putBack++;
                play.Walk(dice.Below(3) - 1, dice.Below(3) - 1).AimAt(dice.Between(1.0, 11.0), dice.Between(1.0, 4.0));
                play.Ask(order);
                play.Session.Step();
                moves++;
                Bag bag = play.Player.Bag;
                for (int i = 0; i < Bag.Slots; i++)
                {
                    ItemStack s = bag[i];
                    if (s.IsEmpty) Check.That(s == ItemStack.Empty, $"An empty slot holds none of nothing (seed {seed}, move {step}).");
                    else Check.That(s.Count <= s.Most, $"No slot holds more than its kind allows (seed {seed}, move {step}, slot {i}: {s}).");
                }
                Check.That(bag.Lifted.IsEmpty == (bag.LiftedFrom == -1), $"A stack is lifted exactly when it says where from (seed {seed}, move {step}).");
                Check.That(bag.Lifted.IsEmpty || bag.Lifted.Count <= bag.Lifted.Most, $"Nor is more lifted than a slot would hold (seed {seed}, move {step}).");
                var now = Totals(play);
                foreach (var (item, count) in totals)
                    Check.Equal(count, now.GetValueOrDefault(item), $"Of {Items.Of(item).Name}, the bag, what is lifted and the drops hold as many as at first (seed {seed}, move {step}, {order}).");
                Check.Equal(totals.Count, now.Count, $"And nothing of a kind there was not (seed {seed}, move {step}).");
            }
        }
        Check.That(moves == 90_000 && thrown > 1000 && putBack > 1000, $"The runs moved {moves} times, threw {thrown} times and put back {putBack} times.");

    }

    [Test]
    public static void NoRunOfManyMovesATickNearlyFullAndWornMakesOrLosesAnItem()
    {
        var map = new TextMap("############", "#..........#", "#....@.....#", "#..........#", "############");
        ushort[] kinds = [Items.Earth, Items.Stone, Items.Torch, Items.Moss, Items.WoodPick, Items.WoodSword, Items.MossHood, Items.MossTunic, Items.MossLeggings, Items.PebbleCharm];
        int ticks = 0, orders = 0, given = 0, deaths = 0, reloaded = 0, onGear = 0, worn = 0;
        for (int seed = 1; seed <= 120; seed++)
        {
            var play = new Play(map, seed);
            var dice = new Mulberry32((uint)seed * 2246822519u);
            Bag bag = play.Player.Bag;
            // All but a few slots full, of every kind there is to carry, and some pieces worn.
            int free = dice.Below(4);
            for (int i = 0; i < Bag.Slots - free; i++)
            {
                ushort item = kinds[dice.Below(kinds.Length)];
                bag.Put(i, new ItemStack(item, dice.Below(Items.Of(item).Stack) + 1));
            }
            for (int g = 0; g < Bag.GearSlots; g++)
                if (dice.Chance(0.4) && Piece(Bag.GearWear[g]) is { } piece) bag.Put(Bag.FirstGear + g, new ItemStack(piece, 1));
            var totals = Totals(play);
            for (int step = 0; step < 250; step++)
            {
                // One to four orders a tick, on any slot, the gear's too; now and then a command that gives.
                for (int n = dice.Below(4); n >= 0; n--)
                {
                    int slot = dice.Below(Bag.AllSlots + 2) - 1;
                    if (slot >= Bag.FirstGear) onGear++;
                    Order order = dice.Below(12) switch
                    {
                        < 4 => Order.Click(slot, dice.Chance(0.4)),
                        4 or 5 => Order.QuickMove(slot),
                        6 => Order.Swap(slot, dice.Below(Bag.Hotbar + 1)),
                        7 => Order.Throw(dice.Chance(0.5)),
                        8 => Order.PutBack(),
                        9 => Order.Click(Bag.FirstGear + dice.Below(Bag.GearSlots), dice.Chance(0.3)),
                        10 => Order.Click(dice.Below(Bag.Slots), false),
                        _ => Give(),
                    };
                    play.Ask(order);
                    orders++;
                }
                // Now and then the player dies, and wakes later; now and then the bag is saved and read back.
                if (dice.Chance(0.004) && play.Player.Alive)
                {
                    play.Player.Health = 0;
                    deaths++;
                }
                play.Walk(dice.Below(3) - 1, dice.Below(3) - 1).AimAt(dice.Between(1.0, 11.0), dice.Between(1.0, 4.0));
                play.Session.Step();
                ticks++;
                if (dice.Chance(0.02))
                {
                    SaveAndReadBack(play.Player);
                    reloaded++;
                }

                for (int i = 0; i < Bag.AllSlots; i++)
                {
                    ItemStack s = bag[i];
                    if (s.IsEmpty) Check.That(s == ItemStack.Empty, $"An empty slot holds none of nothing (seed {seed}, tick {step}).");
                    else Check.That(s.Count <= s.Most, $"No slot holds more than its kind allows (seed {seed}, tick {step}, slot {i}: {s}).");
                    if (i >= Bag.FirstGear && !s.IsEmpty)
                    {
                        worn++;
                        Check.That(Items.Of(s.Item).Wear == Bag.GearWear[i - Bag.FirstGear] && s.Count == 1,
                            $"A slot of gear holds one piece of its own kind, or nothing (seed {seed}, tick {step}, slot {i}: {s}).");
                    }
                }
                Check.That(bag.Lifted.IsEmpty == (bag.LiftedFrom == -1), $"A stack is lifted exactly when it says where from (seed {seed}, tick {step}).");
                var now = Totals(play);
                foreach (var (item, count) in totals)
                    Check.Equal(count, now.GetValueOrDefault(item), $"Of {Items.Of(item).Name}, the bag, its gear, what is lifted and the drops hold as many as at first and as given (seed {seed}, tick {step}).");
                Check.Equal(totals.Count, now.Count, $"And nothing of a kind there was not (seed {seed}, tick {step}).");
            }

            // A command giving some of a kind: what it gives is counted in, whether it fits or lies at the feet.
            Order Give()
            {
                ushort item = kinds[dice.Below(kinds.Length)];
                int count = dice.Below(40) + 1;
                totals[item] = totals.GetValueOrDefault(item) + count;
                given++;
                return Order.Command($"/give {Items.Of(item).Name} {count}");
            }
        }
        Check.That(ticks == 30_000 && orders > 60_000 && given > 4000 && deaths > 50 && reloaded > 400 && onGear > 5000 && worn > 10_000,
            $"The runs played {ticks} ticks of {orders} orders, {given} of them giving; died {deaths} times and were read back {reloaded} times; {onGear} orders were on gear, and gear was worn {worn} times over.");
    }

    // The piece of the first gear to be worn in a slot of a kind; none for an artifact's, of which there are none yet.
    static ushort? Piece(Wear wear) => wear switch
    {
        Wear.Head => Items.MossHood,
        Wear.Body => Items.MossTunic,
        Wear.Legs => Items.MossLeggings,
        Wear.Trinket => Items.PebbleCharm,
        _ => null,
    };

    // The player written as a save writes them and read back into them: the bag, what is lifted, the gear.
    static void SaveAndReadBack(Player player)
    {
        var buffer = new ArrayBufferWriter<byte>();
        using (var w = new Utf8JsonWriter(buffer))
        {
            w.WriteStartObject();
            ThingsJson.WritePlayer(w, player.Keep(), player.Wake);
            w.WriteEndObject();
        }
        var notes = new JsonNotes();
        (PlayerState state, _) = ThingsJson.ReadPlayer(JsonFields.Parse(buffer.WrittenSpan.ToArray(), notes, "the test").Object("player"), (0, 0));
        Check.That(notes.Wrong.Count == 0 && notes.Missing.Count == 0 && notes.Unknown.Count == 0,
            $"What was written is read back whole: {string.Join(" ", notes.Wrong.Concat(notes.Missing).Concat(notes.Unknown))}");
        player.Resume(state);
    }

    // What the bag, its gear, what is lifted and the drops hold of each kind.
    static Dictionary<ushort, int> Totals(Play play)
    {
        var totals = new Dictionary<ushort, int>();
        Bag bag = play.Player.Bag;
        for (int i = 0; i < Bag.AllSlots; i++)
            if (!bag[i].IsEmpty) totals[bag[i].Item] = totals.GetValueOrDefault(bag[i].Item) + bag[i].Count;
        if (!bag.Lifted.IsEmpty) totals[bag.Lifted.Item] = totals.GetValueOrDefault(bag.Lifted.Item) + bag.Lifted.Count;
        foreach (Drop drop in play.Session.Drops.All)
            totals[drop.Item] = totals.GetValueOrDefault(drop.Item) + drop.Count;
        return totals;
    }
}
