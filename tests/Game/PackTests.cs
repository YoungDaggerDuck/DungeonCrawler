// What falling costs (decision 0210; the simulation's Packs): the three rows of the bag lie where the player fell, in a rucksack, till they come for it; the hotbar and what they wear stay with them. It is there for ever and is saved, and each thing goes back into the slot it was in, or stays till there is room.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PackTests
{
    const int Rows = Bag.Hotbar;

    static void Falls(Play p)
    {
        p.Player.SafeFor = 0;
        Check.That(p.Session.Fighting.Land(p.Player, new Hit(9999, 0, 0, null)) && !p.Player.Alive, "A blow like that is the end of anybody.");
        Check.That(p.StepUntil(() => p.Player.Alive, 6), "They wake again.");
    }

    static void E(Play p)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
        p.Session.Step();
    }

    static Play Laden()
    {
        Play p = BedTests.Room();
        Bag bag = p.Player.Bag;
        bag.Put(0, new ItemStack(Items.StonePick, 1));
        bag.Put(4, new ItemStack(Items.Torch, 12));
        bag.Put(Rows, new ItemStack(Items.Stone, 40));
        bag.Put(Rows + 13, new ItemStack(Items.Moss, 7));
        bag.Put(Rows + 29, new ItemStack(Items.Wood, 3));
        bag.Put(Bag.FirstGear, new ItemStack(Items.Named("copper-helmet")!.Id, 1));
        return p.Stand(30.5, 4.5).Step(0.1);
    }

    [Test]
    public static void TheRowsOfTheBagLieWhereTheyFellAndTheRestStays()
    {
        Play p = Laden();
        Bag bag = p.Player.Bag;
        (double x, double y) = (p.Player.Body.X, p.Player.Body.Y);
        Falls(p);
        Pack pack = p.Session.Packs.All.Single();
        Check.That(pack.X == x && pack.Y == y, "It lies where they fell.");
        Check.That(pack.Slots[0] == new ItemStack(Items.Stone, 40) && pack.Slots[13] == new ItemStack(Items.Moss, 7) && pack.Slots[29] == new ItemStack(Items.Wood, 3), "In it is what was in the rows, each in its place.");
        for (int i = Rows; i < Bag.Slots; i++) Check.That(bag[i].IsEmpty, "There is nothing left in them.");
        Check.That(bag[0].Item == Items.StonePick && bag[4].Count == 12 && !bag[Bag.FirstGear].IsEmpty, "What is at hand and what they wear stays with them.");
        Check.That(p.Notes.Any(n => n.Text == "Your bag lies where you fell"), "They are told where the rest is.");

        // A day goes by, and it is there.
        p.Step(120);
        Check.That(p.Session.Packs.All.Single() == pack, "It waits.");
        p.Stand(26.5, 4.5).Step(0.1);
        Check.That(p.Session.Wild.Chosen.Thing != WildThing.Pack, "Four tiles off, E does not reach it.");
        p.Stand(29.4, 4.6).Step(0.1);
        Check.That(p.Session.Wild.Chosen is { Thing: WildThing.Pack } chosen && chosen.Index == pack.Id, "Beside it, it does.");
        int flew = 0;
        p.Session.Packs.Tossed += toss => flew++;
        E(p);
        Check.Equal(0, p.Session.Packs.All.Count, "They take it up,");
        Check.That(bag[Rows] == new ItemStack(Items.Stone, 40) && bag[Rows + 13] == new ItemStack(Items.Moss, 7) && bag[Rows + 29] == new ItemStack(Items.Wood, 3), "and have it all again, each thing where it was.");
        Check.Equal(3, flew, "Each is seen to go.");
        Check.That(p.Notes.Any(n => n.Text == "You have it all again"), "They are told so.");
    }

    [Test]
    public static void WhoeverHadNothingInThemLeavesNothing()
    {
        Play p = BedTests.Room();
        p.Player.Bag.Put(3, new ItemStack(Items.Torch, 5));
        Falls(p);
        Check.That(p.Session.Packs.All.Count == 0 && p.Player.Bag[3].Count == 5 && p.Notes.All(n => !n.Text.Contains("bag")), "With empty rows nothing is left behind, and nothing is said of it.");
    }

    [Test]
    public static void WhatIsLiftedGoesWithIt()
    {
        Play p = Laden();
        p.Session.Orders.Add(Order.Click(Rows + 13));
        p.Session.Step();
        Check.Equal(7, p.Player.Bag.Lifted.Count, "The moss is on the pointer.");
        Falls(p);
        Check.That(p.Player.Bag.Lifted.IsEmpty && p.Session.Packs.All.Single().Slots.Sum(s => s.Item == Items.Moss ? s.Count : 0) == 7, "It is in the rucksack with the rest.");
    }

    [Test]
    public static void WhatFindsNoRoomStaysInIt()
    {
        Play p = Laden();
        Bag bag = p.Player.Bag;
        Falls(p);
        // Meanwhile the whole bag has been filled: with stone, of which there is room for some more, and with torches.
        for (int i = 0; i < Bag.Slots; i++)
            if (bag[i].IsEmpty) bag.Put(i, new ItemStack(Items.Torch, Items.Of(Items.Torch).Stack));
        int most = Items.Of(Items.Stone).Stack;
        bag.Put(Rows + 2, new ItemStack(Items.Stone, most - 15));
        p.Stand(29.4, 4.6).Step(0.1);
        E(p);
        Pack pack = p.Session.Packs.All.Single();
        Check.That(bag[Rows + 2].Count == most && pack.Slots[0].Count == 25, "As much of the stone as there was room for is taken,");
        Check.That(pack.Slots[13].Count == 7 && pack.Slots[29].Count == 3, "and the rest waits.");
        Check.That(p.Notes.Any(n => n.Text == "Your bag is too full for the rest"), "They are told why.");
        bag.Put(Rows, ItemStack.Empty);
        bag.Put(Rows + 1, ItemStack.Empty);
        bag.Put(Rows + 29, ItemStack.Empty);
        E(p);
        Check.That(p.Session.Packs.All.Count == 0 && bag.CountOf(Items.Moss) == 7 && bag[Rows + 29].Item == Items.Wood && bag.CountOf(Items.Stone) == most + 25, "With room for it, it is all taken.");
    }

    [Test]
    public static void WhoeverFallsAgainLeavesAnotherAndAllAreSaved()
    {
        Play p = Laden();
        Falls(p);
        p.Player.Bag.Put(Rows + 5, new ItemStack(Items.Earth, 9));
        p.Stand(32.5, 4.5).Step(0.1);
        Falls(p);
        Check.Equal(2, p.Session.Packs.All.Count, "There are two of them now.");
        SavedWorld saved = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test"));
        Check.Equal(2, saved.Packs.Count, "Both are saved,");
        for (int k = 0; k < 2; k++)
        {
            (Pack was, Pack kept) = (p.Session.Packs.All[k], saved.Packs[k]);
            Check.That((was.Id, was.X, was.Y) == (kept.Id, kept.X, kept.Y) && was.Slots.SequenceEqual(kept.Slots), "each with where it is and all that is in it.");
        }
        byte[] none = WorldJson.Write(BedTests.Room().Session, 1, Plan.GenVersion, "a test");
        Check.That(none.AsSpan().IndexOf("\"packs\""u8) < 0, "Where there are none, a save says nothing of them.");
        // The nearer is taken.
        p.Stand(32.3, 4.6).Step(0.1);
        E(p);
        Check.That(p.Session.Packs.All.Single().Slots[0].Item == Items.Stone && p.Player.Bag[Rows + 5].Count == 9, "E takes up the nearer, and the other stays.");
        p.Stand(30.4, 4.6).Step(0.1);
        // And with a click on it, whatever is held.
        p.Hold(Items.Torch).AimAt(30.5, 4.2);
        p.Session.Input = p.Session.Input with { UsePressed = true, UseHeld = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { UsePressed = false, UseHeld = false };
        p.Step(0.3);
        Check.That(p.Session.Packs.All.Count == 0, "A click on it takes it up as well.");
        Check.Equal(12, p.Player.Bag.CountOf(Items.Torch), "And no torch is set down by it.");
    }
}
