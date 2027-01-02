// The chests nearby (decision 0208; the simulation's Chests.Nearby.cs, the interface's button and its Q, the client's Scene.Tosses.cs): what the bag's rows hold goes at a stroke into those that hold some of the same already, and what is made takes out of them what the bag has too little of; their lids go up and down for it by themselves, nothing is lost, and saved in
// the middle of it all it plays on as if it had not been.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class NearbyChestTests
{
    // The player at (20, 8) with chests about them: two near, one far off, one that was found and still has its treasure in it, and one nobody has opened.
    static readonly (int X, int Y) Near = (22, 8), Second = (20, 13), Far = (37, 8), Found = (17, 6);

    static Play Home()
    {
        var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 44), 8), new string('.', 20) + "@" + new string('.', 23), .. Enumerable.Repeat(new string('.', 44), 9)]));
        foreach ((int x, int y) in new[] { Near, Second, Far }) HomeChestTests.SetDown(play.World, Tiles.OakChest, x, y);
        play.World.SetTile(TileLayer.Object, Found.X, Found.Y, Tiles.SeaChest);
        play.World.SetTile(TileLayer.Object, 24, 11, Tiles.SeaChest, Tiles.Sealed);
        play.Step(0.05);
        return play;
    }

    // Some of an item laid into a chest: opened, and shut again.
    static void Lay(Play p, (int X, int Y) at, params (ushort Item, int Count)[] with)
    {
        p.Session.Chests.Use(at.X, at.Y);
        Chest chest = p.Session.Chests.In(at.X, at.Y)!;
        for (int i = 0; i < with.Length; i++) chest.Slots[i] = new ItemStack(with[i].Item, with[i].Count);
        p.Session.Chests.Shut();
        p.Step(0.3);
    }

    static int In(Play p, (int X, int Y) at, ushort item) => p.Session.Chests.In(at.X, at.Y)?.Slots.Where(s => s.Item == item).Sum(s => s.Count) ?? 0;

    [Test]
    public static void WhatTheBagHoldsGoesToTheChestsThatHoldTheSame()
    {
        Play p = Home();
        Lay(p, Near, (Items.Wood, 5), (Items.Stone, 95));
        Lay(p, Second, (Items.Coal, 2), (Items.Wood, 1));
        Lay(p, Far, (Items.Gel, 4));
        Bag bag = p.Player.Bag;
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        bag.Put(2, new ItemStack(Items.Wood, 40));
        bag.Put(11, new ItemStack(Items.Wood, 60));
        bag.Put(12, new ItemStack(Items.Stone, 30));
        bag.Put(15, new ItemStack(Items.Coal, 7));
        bag.Put(20, new ItemStack(Items.Gel, 9));
        bag.Put(39, new ItemStack(Items.Torch, 6));
        var tossed = new List<Toss>();
        p.Session.Chests.Tossed += tossed.Add;
        Check.Equal(2, p.Session.Chests.NearbyCount, "Two chests with something of the player's in them are near.");
        p.Session.Orders.Add(Order.PutAway());
        p.Session.Step();
        Check.Equal((65, 125, 9), (In(p, Near, Items.Wood), In(p, Near, Items.Stone), In(p, Second, Items.Coal)), "Wood and stone go to the nearest that holds some, and coal to the one that has coal.");
        Check.Equal(1, In(p, Second, Items.Wood), "The one farther off is given no wood while the nearest has room.");
        Check.Equal(new ItemStack(Items.Wood, 40), bag[2], "The hotbar is left alone.");
        Check.Equal(new ItemStack(Items.Gel, 9), bag[20], "A chest too far off gets nothing,");
        Check.Equal(new ItemStack(Items.Torch, 6), bag[39], "and what no chest holds stays in the bag.");
        Check.That(bag[11].IsEmpty && bag[12].IsEmpty && bag[15].IsEmpty, "What went is gone from it.");
        Check.That(tossed.Count == 3 && tossed.All(t => !t.Back) && tossed.Select(t => t.Nth).SequenceEqual([0, 1, 2]), "Three things are seen to fly, one after another.");
        Check.Equal("Put 97 things into 2 chests", p.Notes[^1].Text, "It says how much went where.");
        // The two lids go up, and down again.
        p.Step(0.4);
        Check.That(Chests.LidAt(p.World, Near.X, Near.Y) == Tiles.LidOpen && Chests.LidAt(p.World, Second.X, Second.Y) == Tiles.LidOpen && Chests.LidAt(p.World, Far.X, Far.Y) == 0, "The lids of those two are up.");
        p.Step(0.8);
        Check.That(Chests.LidAt(p.World, Near.X, Near.Y) == 0 && Chests.LidAt(p.World, Second.X, Second.Y) == 0, "And down again by themselves.");
        // Again: nothing to put away.
        p.Session.Orders.Add(Order.PutAway());
        p.Session.Step();
        Check.Equal("No chest near holds any of that", p.Notes[^1].Text, "There is nothing more for them.");
    }

    [Test]
    public static void AFullChestSendsTheRestOnAndWhatFindsNoRoomStays()
    {
        Play p = Home();
        Lay(p, Near, [.. Enumerable.Range(0, 30).Select(i => (i == 3 ? Items.Wood : Items.Stone, i == 3 ? 90 : 99))]);
        Lay(p, Second, [.. Enumerable.Range(0, 30).Select(i => (i == 7 ? Items.Wood : Items.Coal, i == 7 ? 80 : 99))]);
        Bag bag = p.Player.Bag;
        for (int i = Bag.Hotbar; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        bag.Put(14, new ItemStack(Items.Wood, 50));
        p.Session.Orders.Add(Order.PutAway());
        p.Session.Step();
        Check.Equal((99, 99, 22), (In(p, Near, Items.Wood), In(p, Second, Items.Wood), bag[14].Count), "The nearest is filled, then the next, and the rest stays in the bag.");
    }

    [Test]
    public static void WhatWasFoundIsNotThePlayersYet()
    {
        Play p = Home();
        // One found and opened, and not emptied yet: it shines.
        p.World.SetTile(TileLayer.Object, Found.X, Found.Y, Tiles.SeaChest, Tiles.Sealed);
        p.Session.Chests.Use(Found.X, Found.Y);
        p.Step(0.6);
        Chest found = p.Session.Chests.In(Found.X, Found.Y)!;
        Check.That(found.Shines && !found.IsEmpty, "What it was found with is in it.");
        p.Session.Chests.Shut();
        p.Step(0.3);
        ushort first = found.Slots.First(s => !s.IsEmpty).Item;
        Check.That(p.Session.Chests.NearbyCount == 0 && p.Session.Chests.Stock(first) == 0, "Nothing in it is at hand.");
        p.Player.Bag.Put(15, new ItemStack(first, 1));
        p.Session.Orders.Add(Order.PutAway());
        p.Session.Step();
        Check.That(p.Player.Bag[15].Count == 1 && p.Notes[^1].Text == "No chest near", "And nothing is put into it.");
    }

    [Test]
    public static void AMakingTakesWhatTheBagHasTooLittleOfOutOfThem()
    {
        Play p = Home();
        p.World.SetTile(TileLayer.Object, 21, 7, Tiles.Workbench);
        Lay(p, Near, (Items.Wood, 4), (Items.Stone, 9));
        Lay(p, Second, (Items.Wood, 30));
        Bag bag = p.Player.Bag;
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, ItemStack.Empty);
        bag.Put(12, new ItemStack(Items.Wood, 5));
        RecipeKind chest = Recipes.All.Single(r => r.Makes == "oak-chest");
        Check.Equal(3, p.Session.Crafting.CanMake(chest, bag, 9), "Five in the bag, four in one chest and thirty in the other: three chests of twelve.");
        // What the interface shows before the tick is what there is after it.
        p.Session.Orders.Add(Order.Craft(chest.Id, 2));
        Bag shown = p.Session.Orders.Preview(bag);
        Check.That(shown.CountOf(Items.OakChest) == 2 && shown.CountOf(Items.Wood) == 0 && p.Session.Crafting.Has(shown, Items.Wood) == 15, "It is shown as it will be,");
        Check.That(In(p, Near, Items.Wood) == 4 && In(p, Second, Items.Wood) == 30, "and nothing is taken for that.");
        var tossed = new List<Toss>();
        p.Session.Chests.Tossed += tossed.Add;
        p.Session.Step();
        Check.That(bag.CountOf(Items.OakChest) == 2 && bag.CountOf(Items.Wood) == 0, "Two are made, of what the bag held first.");
        Check.Equal((0, 15, 9), (In(p, Near, Items.Wood), In(p, Second, Items.Wood), In(p, Near, Items.Stone)), "Then of the nearest chest, then of the next.");
        Check.That(tossed.Count == 2 && tossed.All(t => t.Back && t.Item == Items.Wood), "It is seen to come out of both.");
        Check.Equal(1, p.Session.Crafting.CanMake(chest, bag, 9), "There is enough for one more.");
        p.Session.Orders.Add(Order.Craft(chest.Id, 5));
        p.Session.Step();
        Check.That(bag.CountOf(Items.OakChest) == 3 && In(p, Second, Items.Wood) == 3, "Asked for five, one is made.");
        Check.That(p.Session.Crafting.Refusal(chest, bag) is { } why && why.Contains("9 more"), "And what is missing is counted with what the chests hold.");
        // Far off nothing of them counts.
        p.Stand(42.5, 8.5);
        p.Step(0.05);
        Check.Equal(0, p.Session.Crafting.Has(bag, Items.Wood), "Twenty tiles off there is none.");
    }

    [Test]
    public static void AChestEmptiedByAMakingIsEmpty()
    {
        Play p = Home();
        Lay(p, Near, (Items.Wood, 12));
        for (int i = 0; i < Bag.Slots; i++) p.Player.Bag.Put(i, ItemStack.Empty);
        p.World.SetTile(TileLayer.Object, 21, 7, Tiles.Workbench);
        p.Session.Orders.Add(Order.Craft(Recipes.All.Single(r => r.Makes == "oak-chest").Id));
        p.Session.Step();
        Check.That(p.Player.Bag.CountOf(Items.OakChest) == 1 && !p.Session.Chests.Holds(Near.X, Near.Y) && p.Session.Chests.NearbyCount == 0, "It has nothing in it any more, and can be taken up.");
        p.Step(1);
        Check.Equal(0, Chests.LidAt(p.World, Near.X, Near.Y), "Its lid is down.");
    }

    [Test]
    public static void SavedInTheMiddleItGoesOn()
    {
        Play p = Home();
        Lay(p, Near, (Items.Wood, 4));
        p.Player.Bag.Put(20, new ItemStack(Items.Wood, 9));
        p.Session.Orders.Add(Order.PutAway());
        p.Session.Step();
        p.Step(0.15);
        ChestsKept kept = WorldJson.Read(WorldJson.Write(p.Session, 1, Plan.GenVersion, "a test")).Chests;
        ChestsKept now = p.Session.Chests.Keep();
        Check.That(now.Fed.Count == 1 && kept.Fed.SequenceEqual(now.Fed) && kept.Shutting.SequenceEqual(now.Shutting), "A lid that is up by itself, since when and until when, is saved.");
    }

    [Test]
    public static void ItIsDoneFromTheBagByAButtonAndByQ()
    {
        Hands h = ChestWindowTests.Beside(Tiles.None, 0);
        (int px, int py) = ((int)Math.Floor(h.Player.Body.X / World.TS), (int)Math.Floor(h.Player.Body.Y / World.TS));
        HomeChestTests.SetDown(h.World, Tiles.OakChest, px + 1, py);
        h.For(0.1).Tap(Keys.Tab).For(0.1);
        Check.That(!h.Layout.ChestsNear, "Beside an empty chest there is no button.");
        h.Tap(Keys.Tab).Tap(Keys.E).For(0.5);
        h.Session.Chests.In(px + 1, py)!.Slots[0] = new ItemStack(Items.Moss, 2);
        h.Tap(Keys.E).For(0.5);
        Bag bag = h.Player.Bag;
        bag.Put(13, new ItemStack(Items.Moss, 5));
        h.Tap(Keys.Tab).For(0.1);
        Check.That(h.Layout.ChestsNear, "With something in it there is.");
        h.ClickAt(h.Layout.PutAway).Frame().Frame();
        Check.That(bag[13].IsEmpty && h.Session.Chests.In(px + 1, py)!.Slots[0].Count == 7, "A click on it puts the moss away.");
        h.Tap(Keys.Tab).For(0.1);
        bag.Put(22, new ItemStack(Items.Moss, 4));
        h.Tap(Keys.Q).Frame().Frame();
        Check.That(bag[22].IsEmpty && h.Session.Chests.In(px + 1, py)!.Slots[0].Count == 11, "Q does the same with the bag shut.");
        // And with the gamepad.
        bag.Put(24, new ItemStack(Items.Moss, 1));
        h.Press(Buttons.Back).Frame();
        // (Up from the bag into the pocket for arrows, along it to the button before the coins.)
        for (int k = 0; k < 16 && h.Interface.Focus.Kind != SpotKind.PutAway; k++) h.Press(Bag.IsLoad(h.Interface.Focus.Index) ? Buttons.DPadRight : Buttons.DPadUp);
        Check.Equal(SpotKind.PutAway, h.Interface.Focus.Kind, "The focus comes to it.");
        h.Press(Buttons.A).Frame().Frame();
        Check.That(bag[24].IsEmpty, "And A presses it.");
    }

    [Test]
    public static void AskingWhatIsNearMakesNothingNew()
    {
        Play p = Home();
        Lay(p, Near, (Items.Wood, 4), (Items.Stone, 9));
        Lay(p, Second, (Items.Wood, 30));
        int found = 0;
        for (int i = 0; i < 3; i++)
        {
            p.Session.Step();
            found += p.Session.Chests.Stock(Items.Wood);
        }
        long made = 0;
        for (int i = 0; i < 60; i++)
        {
            p.Session.Step();
            long before = GC.GetAllocatedBytesForCurrentThread();
            found += p.Session.Chests.Stock(Items.Wood) + p.Session.Chests.NearbyCount;
            made += GC.GetAllocatedBytesForCurrentThread() - before;
        }
        Check.That(found > 0 && made == 0, $"Counted anew each tick, what is near makes nothing new ({made} bytes in 60 ticks).");
    }
}
