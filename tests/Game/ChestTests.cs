// Chests as rules (decision 0169): one nobody has opened shows what it holds as its lid goes up; from then on things are taken and put as in the bag; everything out, everything in, only what is alike, in order; it shuts as one leaves it; it is taken up only empty, and nothing in it is ever lost; and all of it is saved. Its window is ChestWindowTests.cs's.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class ChestTests
{
    const int TS = World.TS, First = Bag.FirstChest;

    // The player on a floor, a chest right above them, at (12, 7).
    static Play Beside(ushort chest = Tiles.SeaChest, byte state = 0, int seed = 1)
    {
        var play = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 12) + "@" + new string('.', 27), .. Enumerable.Repeat(new string('.', 40), 9)]), seed);
        play.World.SetTile(TileLayer.Object, 12, 7, chest, state);
        play.Step(0.05);
        return play;
    }

    static void E(Play p)
    {
        p.Session.Input = p.Session.Input with { InteractPressed = true };
        p.Session.Step();
        p.Session.Input = p.Session.Input with { InteractPressed = false };
    }

    static byte Lid(Play p) => (byte)Tiles.LidOf(p.World.GetState(TileLayer.Object, 12, 7));

    static void Ask(Play p, params Order[] orders)
    {
        foreach (Order order in orders) p.Session.Orders.Add(order);
        p.Session.Step();
    }

    static List<ItemStack> InChest(Play p) => [.. Enumerable.Range(First, Bag.ChestSlots).Select(i => p.Player.Bag[i]).Where(s => !s.IsEmpty)];

    // How many of each thing there are, in the bag, on the player, lifted, in the chest and on the ground.
    static Dictionary<ushort, int> All(Play p)
    {
        var all = new Dictionary<ushort, int>();
        void Count(ItemStack s)
        {
            // (Coins are changed for others among themselves: they are counted by what they are worth.)
            ushort item = !s.IsEmpty && Money.Is(s.Item) ? Items.Coin : s.Item;
            if (!s.IsEmpty) all[item] = all.GetValueOrDefault(item) + s.Count * Math.Max(1, Money.Of(s.Item));
        }
        for (int i = 0; i < Bag.AllSlots; i++) Count(p.Player.Bag[i]);
        Count(p.Player.Bag.Lifted);
        if (p.Session.Chests.In(12, 7) is { } chest)
            foreach (ItemStack s in chest.Slots) Count(s);
        foreach (Drop d in p.Session.Drops.All) Count(new ItemStack(d.Item, d.Count));
        return all;
    }

    [Test]
    public static void AChestNobodyHasOpenedShowsWhatIsInItAsItsLidGoesUp()
    {
        Play p = Beside(state: Tiles.Sealed);
        Chests chests = p.Session.Chests;
        Check.Equal(WildThing.Chest, p.Session.Wild.Chosen.Thing, "Beside a chest, E is on it.");
        Check.That(chests.Holds(12, 7), "Nobody knows what is in it, so it is not taken for empty.");
        E(p);
        Check.That(chests.Open == (12, 7) && chests.First && !chests.Shown, "It is being opened, for the first time, and its slots cannot be reached yet.");
        Check.Equal((byte)1, Lid(p), "Its lid begins to go up.");
        Ask(p, Order.TakeAll());
        Check.That(p.Player.Bag.Coins == 0, "Nothing is taken out of a chest whose lid is not up.");
        p.Step(Chests.FoundAfter / 60.0);
        Check.That(chests.Shown && Lid(p) == Tiles.LidOpen, "And it stands open.");
        Check.Equal((byte)Tiles.LidOpen, p.World.GetState(TileLayer.Object, 12, 7), "What is in it shines.");
        List<ItemStack> holds = InChest(p);
        Check.Equal(1, p.Session.Shore.Dealt.Count, "One treasure was dealt out.");
        Check.Equal(p.Session.Shore.Dealt[0], Items.Of(p.Player.Bag[First].Item).Name, "It lies in the first slot.");
        Check.That(holds.Count is >= 6 and <= 8, $"There is more in it ({holds.Count} things).");
        Check.That(Money.Is(holds[^1].Item), "Coins last.");
        Check.That(holds.Any(s => s.Item == Items.CopperOre || s.Item == Items.TinOre), "An ore among it.");
        for (int i = 0; i < holds.Count; i++) Check.That(!p.Player.Bag[First + i].IsEmpty, "They lie one after another from the first slot on.");
        Check.Equal(0, p.Session.Drops.All.Count + p.Session.Giving.All.Count, "Nothing is thrown about, and nothing handed over.");
        E(p);
        Check.That(chests.Open == null && !chests.Shown, "E again, and it is shut.");
        p.Step(0.4);
        Check.Equal((byte)0, p.World.GetState(TileLayer.Object, 12, 7), "Its lid is down.");
        E(p);
        Check.That(chests.Shown && !chests.First, "Opened again it is open at once.");
        Check.That(InChest(p).SequenceEqual(holds), "With the same in it.");
        Check.Equal(1, p.Session.Shore.Dealt.Count, "And nothing new.");
        Ask(p, Order.TakeAll());
        Check.Equal(0, InChest(p).Count, "All of it can be taken.");
        foreach (ItemStack s in holds) Check.That(p.Player.Bag.CountOf(s.Item) >= s.Count, $"The {Items.Of(s.Item).Title} is in the bag.");
        p.Step(0.3);
        Check.Equal((byte)(Tiles.LidOpen | Tiles.Plain), p.World.GetState(TileLayer.Object, 12, 7), "Empty, nothing shines in it.");
        E(p);
        p.Step(0.4);
        Check.That(chests.In(12, 7) == null && !chests.Holds(12, 7), "An empty chest is a tile and no more.");
    }

    [Test]
    public static void NoTreasureComesTwiceUntilTheyHaveAllCome()
    {
        Play p = Beside(seed: 3);
        int many = Hoards.Named("sea-chest")!.Treasures.Length;
        for (int k = 0; k < many + 3; k++)
        {
            p.World.SetTile(TileLayer.Object, 12, 7, Tiles.None);
            p.World.SetTile(TileLayer.Object, 12, 7, Tiles.SeaChest, Tiles.Sealed);
            p.Step(0.1);
            E(p);
            p.Step(0.6);
            Check.Equal(Math.Min(k + 1, many), p.Session.Shore.Dealt.Distinct().Count(), $"After {k + 1} chests so many different treasures have been dealt out.");
            Check.Equal(Math.Min(k + 1, many), p.Session.Shore.Dealt.Count, "And none twice.");
            Check.That(k < many ? Hoards.IsTreasure(p.Player.Bag[First].Item) : p.Player.Bag[First].Item is var last && (last == Items.SeaChart || last == Items.MoonPearl), "One lies in the chest; and when all have been had, a chart or a pearl.");
        }
    }

    [Test]
    public static void TheCaptainsChestHoldsTheirOwnThingsAndACampsWhatWasLeftThere()
    {
        Play p = Beside(Tiles.CaptainsChest, Tiles.Sealed);
        E(p);
        p.Step(0.6);
        List<ItemStack> holds = InChest(p);
        Check.That(p.Session.Shore.Dealt.Count == 1 && Hoards.Named("captains-chest")!.First.Contains(p.Session.Shore.Dealt[0]), $"It holds one of the captain's own things first ({string.Join(", ", p.Session.Shore.Dealt)}).");
        Check.That(holds.Any(s => s.Item == Items.MoonPearl) && holds.Any(s => s.Item == Items.SilverOre && s.Count >= 2), "And a moon pearl, and silver.");
        Play camp = Beside(Tiles.CampChest, Tiles.Sealed);
        E(camp);
        camp.Step(0.6);
        foreach (HoardLine line in Hoards.Named("camp-chest")!.Sure) Check.That(InChest(camp).Any(s => Items.Of(s.Item).Name == line.Item && s.Count >= line.Least && s.Count <= line.Up), $"At a camp there is {line.Item}.");
        Check.Equal(0, camp.Session.Shore.Dealt.Count, "And no treasure of the sea's.");
    }

    [Test]
    public static void ThingsGoBetweenTheBagAndAChestAsWithinTheBag()
    {
        Play p = Beside();
        Bag bag = p.Player.Bag;
        bag.Put(0, new ItemStack(Items.StonePick, 1));
        bag.Put(12, new ItemStack(Items.Wood, 40));
        bag.Put(13, new ItemStack(Items.Torch, 7));
        Ask(p, Order.Click(First + 3));
        Check.That(!bag.Has(First) && bag.Lifted.IsEmpty, "With no chest open there are no such slots.");
        E(p);
        Check.That(p.Session.Chests.Shown && !p.Session.Chests.First, "A chest the player set down is open at once.");
        Ask(p, Order.Click(12), Order.Click(First + 3, right: true));
        Check.That(bag.Lifted == new ItemStack(Items.Wood, 39) && bag[First + 3] == new ItemStack(Items.Wood, 1), "Lifted out of the bag, one is put down in the chest with the right button.");
        Ask(p, Order.Click(First + 3));
        Check.That(bag.Lifted.IsEmpty && bag[First + 3] == new ItemStack(Items.Wood, 40), "And the rest with the left.");
        Ask(p, Order.QuickMove(13));
        Check.That(bag[13].IsEmpty && bag[First] == new ItemStack(Items.Torch, 7), "Shift and a click sends a stack across, into the first slot free.");
        Ask(p, Order.QuickMove(First + 3));
        Check.That(bag[First + 3].IsEmpty && bag.CountOf(Items.Wood) == 40, "And back.");
        Ask(p, Order.Swap(First, 0));
        Check.That(bag[0].Item == Items.Torch && bag[First].Item == Items.StonePick, "A number key swaps a slot of the chest with one of the hotbar.");
        Ask(p, Order.QuickMove(0));
        bag.Put(20, new ItemStack(Items.CrabClaw, 1));
        Ask(p, Order.QuickMove(20));
        Check.That(InChest(p).Any(s => s.Item == Items.CrabClaw) && Enumerable.Range(Bag.FirstGear, Bag.GearSlots).All(g => bag[g].IsEmpty), "With a chest open, a thing to wear goes into it, not on.");

        // Whatever is asked, nothing is made and nothing lost; and what the interface shows beforehand is what comes.
        var random = new Mulberry32(7);
        for (int i = 14; i < 34; i += 2) bag.Put(i, new ItemStack((ushort)(i % 3 == 0 ? Items.Stone : i % 3 == 1 ? Items.Coin : Items.Gel), 1 + random.Below(99)));
        Dictionary<ushort, int> before = All(p);
        for (int k = 0; k < 4000; k++)
        {
            int slot = random.Below(Bag.Slots + Bag.ChestSlots);
            if (slot >= Bag.Slots) slot += Bag.FirstChest - Bag.Slots;
            Order order = random.Below(14) switch
            {
                0 => Order.TakeAll(), 1 => Order.PutAll(), 2 => Order.PutAlike(), 3 => Order.SortChest(), 4 => Order.Swap(slot, random.Below(10)), 5 or 6 => Order.QuickMove(slot), 7 or 8 => Order.Click(slot, right: true), 9 => Order.PutBack(), _ => Order.Click(slot),
            };
            p.Session.Orders.Add(order);
            if (k % 3 != 0) continue;
            Bag shown = p.Session.Orders.Preview(bag).Copy();
            p.Session.Step();
            Check.That(shown.SameAs(bag), $"What is shown before the tick is what is so after it (order {k}: {order.Kind}).");
            Check.That(p.Session.Chests.Shown, "The chest stays open.");
        }
        p.Session.Step();
        Dictionary<ushort, int> after = All(p);
        Check.That(before.Count == after.Count && before.All(b => after.GetValueOrDefault(b.Key) == b.Value), "Four thousand moves have made nothing and lost nothing.");
    }

    [Test]
    public static void TheButtonsForTheWholeOfIt()
    {
        Play p = Beside();
        Bag bag = p.Player.Bag;
        E(p);
        bag.Put(2, new ItemStack(Items.Torch, 9));
        bag.Put(10, new ItemStack(Items.Stone, 60));
        bag.Put(11, new ItemStack(Items.Stone, 60));
        bag.Put(25, new ItemStack(Items.Torch, 3));
        bag.Put(39, new ItemStack(Items.Pearl, 1));
        Ask(p, Order.PutAll());
        Check.That(bag[2] == new ItemStack(Items.Torch, 9), "What is in the hotbar stays in the hand.");
        Check.That(Enumerable.Range(Bag.Hotbar, Bag.Slots - Bag.Hotbar).All(i => bag[i].IsEmpty), "All the rest of the bag is in the chest.");
        Check.That(InChest(p).SequenceEqual([new(Items.Stone, 99), new(Items.Stone, 21), new(Items.Torch, 3), new(Items.Pearl, 1)]), $"Alike on alike ({string.Join(", ", InChest(p))}).");
        bag.Put(15, new ItemStack(Items.Stone, 10));
        bag.Put(16, new ItemStack(Items.Gel, 4));
        Ask(p, Order.PutAlike());
        Check.That(bag[15].IsEmpty && bag[16] == new ItemStack(Items.Gel, 4) && bag[2].Count == 9, "Only what the chest has some of goes in.");
        Ask(p, Order.QuickMove(First), Order.QuickMove(16), Order.SortChest());
        List<ItemStack> sorted = InChest(p);
        Check.That(sorted.Zip(sorted.Skip(1)).All(s => s.First.Item <= s.Second.Item) && Enumerable.Range(0, sorted.Count).All(i => !bag[First + i].IsEmpty), $"In order it lies kind by kind from the first slot on ({string.Join(", ", sorted)}).");
        // A bag with no room left: what does not fit stays in the chest.
        for (int i = 0; i < Bag.Slots; i++) bag.Put(i, new ItemStack(Items.StonePick, 1));
        bag.Put(30, new ItemStack(Items.Stone, 90));
        int stones = InChest(p).Where(s => s.Item == Items.Stone).Sum(s => s.Count);
        Ask(p, Order.TakeAll());
        Check.Equal(99, bag[30].Count, "What there is room for is taken.");
        Check.Equal(stones - 9, InChest(p).Where(s => s.Item == Items.Stone).Sum(s => s.Count), "The rest stays where it is.");
        Check.Equal(0, p.Session.Drops.All.Count, "Nothing falls.");
    }

    [Test]
    public static void ItShutsAsOneLeavesItAndWhatWasLiftedGoesBack()
    {
        Play p = Beside();
        E(p);
        p.Player.Bag.Put(20, new ItemStack(Items.Stone, 5));
        Ask(p, Order.QuickMove(20), Order.Click(First));
        Check.Equal(new ItemStack(Items.Stone, 5), p.Player.Bag.Lifted, "A stack is lifted out of the chest.");
        p.Session.Input = new PlayerInput { MoveX = 1 };
        Check.That(p.StepUntil(() => p.Session.Chests.Open == null, 4), "Walked away from, it shuts.");
        p.Session.Input = default;
        Check.That(p.Player.Body.X > 12.5 * TS + 40 && p.Player.Body.X < 12.5 * TS + 80, $"Some steps off, not at the first ({p.Player.Body.X / TS - 12.5:0.0} tiles).");
        Check.That(p.Player.Bag.Lifted.IsEmpty && p.Session.Chests.In(12, 7)!.Slots[0] == new ItemStack(Items.Stone, 5), "And what was lifted out of it is in it again.");
        p.Player.StandAt(12.5 * TS, 8.5 * TS);
        p.Step(0.3);
        E(p);
        Check.That(p.Session.Chests.Shown, "It opens again.");
        p.World.SetTile(TileLayer.Object, 14, 8, Tiles.SeaChest);
        Check.That(p.Session.Chests.Use(14, 8) && p.Session.Chests.Open == (14, 8), "With another opened, that one is open");
        p.Step(0.3);
        Check.Equal((byte)0, Lid(p), "and the first is shut.");
        Ask(p, Order.ShutChest());
        Check.That(p.Session.Chests.Open == null, "And one can be told to shut.");
    }

    [Test]
    public static void AnEmptyOneIsTakenUpWithAPickAndAFullOneIsNot()
    {
        Play p = Beside();
        p.Player.Bag.Put(0, new ItemStack(Items.StonePick, 1));
        p.Player.Bag.Put(20, new ItemStack(Items.Stone, 5));
        void Click()
        {
            p.Session.Input = p.Session.Input with { AimX = 12.5 * TS, AimY = 7.4 * TS, UseHeld = true };
            p.Session.Step();
            p.Session.Input = p.Session.Input with { UseHeld = false };
            p.Step(0.6);
        }
        E(p);
        Ask(p, Order.QuickMove(20), Order.ShutChest());
        p.Step(0.3);
        Click();
        Check.That(p.Session.Chests.Shown && p.World.GetTile(TileLayer.Object, 12, 7) == Tiles.SeaChest, "A click with a pick on a chest with something in it opens it.");
        Check.Equal(Strike.Nothing, p.Session.Digging.Strike(12, 7, 1000), "And no blow takes it up.");
        Ask(p, Order.TakeAll(), Order.ShutChest());
        p.Step(0.3);
        Click();
        Check.Equal(Tiles.None, p.World.GetTile(TileLayer.Object, 12, 7), "Empty, it is taken up at a stroke of a stone pick.");
        p.Step(1.5);
        Check.Equal(1, p.Player.Bag.CountOf(Items.SeaChest) + p.Session.Drops.All.Count(d => d.Item == Items.SeaChest), "As a chest, to be set down somewhere else.");
        Check.That(p.Session.Building.Place(Tiles.Of(Tiles.SeaChest), 14, 8), "It is set down.");
        Check.Equal((byte)0, p.World.GetState(TileLayer.Object, 14, 8), "Nothing about it is sealed.");

        // Whatever else takes one away, what was in it lies there.
        Play q = Beside(state: Tiles.Sealed);
        E(q);
        q.Step(0.6);
        List<ItemStack> held = InChest(q);
        q.World.SetTile(TileLayer.Object, 12, 7, Tiles.None);
        Check.That(q.Session.Chests.Open == null && q.Session.Chests.Count == 0, "A chest that is gone is not open.");
        foreach (ItemStack s in held) Check.Equal(held.Where(o => o.Item == s.Item).Sum(o => o.Count), q.Session.Drops.All.Where(d => d.Item == s.Item).Sum(d => d.Count), $"The {Items.Of(s.Item).Title} that was in it lies there.");
    }

    [Test]
    public static void WhatLiesInThemIsSavedAndGoesOnAsIfNothingHadBeen()
    {
        using var temp = new TempFolder("chests");
        var storage = new Storage(temp.Folder);
        OpenedWorld world = SavedGame.Begin(storage, 1, "w");
        try
        {
            GameSession S() => world.Session;
            S().Spawning.Quiet = true;
            S().Step();
            (int px, int py) = (Num.FloorToInt(S().Player.Body.X / TS), Num.FloorToInt(S().Player.Body.Y / TS));
            S().World.SetTile(TileLayer.Object, px + 1, py, Tiles.SeaChest, Tiles.Sealed);
            S().World.SetTile(TileLayer.Object, px - 1, py, Tiles.CaptainsChest);
            S().Player.Bag.Put(20, new ItemStack(Items.Stone, 5));
            S().Chests.Use(px - 1, py);
            S().Orders.Add(Order.QuickMove(20));
            S().Step();
            S().Chests.Use(px + 1, py);
            // In the middle of all of it: a lid on its way up and another on its way down; the first tick its slots can be reached, and the one before; a stack of it in the hand.
            foreach (int wait in (ReadOnlySpan<int>)[4, Chests.FoundAfter - 5, 1, 1, 30])
            {
                for (int k = 0; k < wait; k++) S().Step();
                Check.That(world.Saving.SaveNow().Done, "It is saved.");
                ulong at = S().Hash(), later = PlayOn();
                world.Dispose();
                world = SavedGame.Open(storage, "w", newSeed: 9);
                S().Spawning.Quiet = true;
                Check.Equal(at, S().Hash(), $"Opened, it is as it was ({wait}).");
                Check.Equal(later, PlayOn(), $"And plays on the same ({wait}).");
                Check.That(S().Chests.Shown && !S().Player.Bag.Lifted.IsEmpty, "With the chest open and a stack of it in the hand.");
                Check.Equal(new ItemStack(Items.Stone, 5), S().Chests.In(px - 1, py)!.Slots[0], "What was put in the other is in it.");
                world.Dispose();
                world = SavedGame.Open(storage, "w", newSeed: 9);
                S().Spawning.Quiet = true;
            }

            ulong PlayOn()
            {
                S().Orders.Add(Order.QuickMove(First));
                for (int k = 0; k < 40; k++) S().Step();
                S().Orders.Add(Order.QuickMove(First));
                S().Orders.Add(Order.Click(First + 1));
                for (int k = 0; k < 3; k++) S().Step();
                return S().Hash();
            }
        }
        finally
        {
            world.Dispose();
        }
    }
}
