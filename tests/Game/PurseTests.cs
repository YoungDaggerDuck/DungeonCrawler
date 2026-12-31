// The small slots beside the bag (decision 0250; the simulation's Bag.Purse.cs, Content's Money.cs, Bowshots.cs and Items.Small.cs): coins of three kinds that change by themselves, arrows and bullets in slots of their own, and a bow
// that takes an arrow for each shot, at a pace of its own. How they look and are clicked in the window is CraftingWindowTests' and LayoutTests'.
//
// The owner, 31 December 2026: "regular bow shoots way too fast. And it should use arrows", "Have dedicated inventory slots for e.g., coins (and have different types of coins for value ...). Arrows and bullets similarly have "ammo" slots",
// and "you can drag and drop. Coins automatically go into the coin slot etc. but you can technically move to regular inventory slot".

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class PurseTests
{
    static readonly TextMap Field = new([.. Enumerable.Repeat(new string('.', 40), 8), new string('.', 6) + "@" + new string('.', 33), .. Enumerable.Repeat(new string('.', 40), 8)]);

    static (int Gold, int Silver, int Copper) In(Bag bag)
    {
        int Count(int slot, ushort item) => bag[slot].IsEmpty ? 0 : bag[slot].Item == item ? bag[slot].Count : throw new CheckFailedException($"Slot {slot} holds {Items.Of(bag[slot].Item).Name}.");
        return (Count(Bag.FirstCoin, Items.GoldCoin), Count(Bag.FirstCoin + 1, Items.SilverCoin), Count(Bag.FirstCoin + 2, Items.Coin));
    }

    [Test]
    public static void TenOfACoinAreOneOfTheNext()
    {
        Check.Equal((12, 4, 7), Money.Parts(1247), "1,247 coppers are twelve gold, four silver and seven copper.");
        Check.Equal("2 gold 4 silver", Money.Says(240), "Nothing is said of a kind there is none of.");
        Check.Equal("nothing", Money.Says(0), "None is nothing.");
        Check.Equal(1247, Money.Coined(1247).Sum(static c => Money.Of(c.Item) * c.Count), "The same in coins is worth the same.");
        foreach (ushort coin in Money.Coins) Check.That(Money.Is(coin) && Items.Of(coin).Wear == Wear.None, "Each kind is a coin.");

        var bag = new Bag();
        Check.Equal(0, bag.Add(Items.Coin, 37), "Coins picked up find room.");
        Check.Equal((0, 3, 7), In(bag), "Thirty-seven coppers are three silver and seven, in the slots of their own.");
        bag.Add(Items.Coin, 95);
        Check.Equal((1, 3, 2), In(bag), "And with ninety-five more they are a gold, three silver and two.");
        bag.Add(Items.SilverCoin, 8);
        Check.Equal((2, 1, 2), In(bag), "A silver coin picked up is counted as one.");
        Check.Equal(212, bag.Coins, "All of it is told in coppers.");
        Check.That(Enumerable.Range(0, Bag.Slots).All(i => bag[i].IsEmpty), "None of it takes a slot of the bag.");
    }

    [Test]
    public static void WhatIsPaidIsPaidWithChange()
    {
        var bag = new Bag();
        bag.Add(Items.GoldCoin, 1);
        Check.That(!bag.Pay(101) && bag.Coins == 100, "What one has not got is not paid, and nothing is taken.");
        Check.That(bag.Pay(1), "One copper of a gold coin:");
        Check.Equal((0, 9, 9), In(bag), "nine silver and nine come back.");
        // Coins laid among the rest by hand are money all the same, and are used last.
        bag.Put(17, new ItemStack(Items.SilverCoin, 5));
        Check.Equal(149, bag.Coins, "They count.");
        Check.That(bag.Pay(60) && bag[17].Count == 5, "What is in its own slots is enough: the others stay where they were laid.");
        Check.That(bag.Pay(70), "Then it is not:");
        Check.Equal(19, bag.Coins, "it is paid,");
        Check.That(bag[17].Count == 1, "and only as many of them go as it takes.");
        Check.That(bag.Pay(19) && bag.Coins == 0 && bag[17].IsEmpty, "To the last copper.");
        Check.That(!bag.Pay(-5) && bag.Pay(0), "Nobody pays less than nothing.");
    }

    [Test]
    public static void ACoinMayBeLaidAnywhereByHandAndNothingElseWhereCoinsGo()
    {
        var play = new Play(Field).Give(Items.Coin, 34).Give(Items.Stone, 5);
        Bag bag = play.Player.Bag;
        play.Ask(Order.Click(Bag.FirstCoin + 1)).Ask(Order.Click(12)).Step(GameSession.Tick);
        Check.That(bag[12] == new ItemStack(Items.SilverCoin, 3) && bag[Bag.FirstCoin + 1].IsEmpty && bag.Coins == 34, "Three silver carried over into the rows lie there, and are worth what they were.");
        play.Give(Items.Coin, 8).Step(GameSession.Tick);
        Check.That(bag[12].Count == 3 && In(bag) == (0, 1, 2), "What is picked up after that goes where coins go.");
        play.Ask(Order.QuickMove(12)).Step(GameSession.Tick);
        Check.That(bag[12].IsEmpty && In(bag) == (0, 4, 2), "Shift and a click puts them back.");

        int stone = bag.SlotOf(Items.Stone);
        foreach (int slot in new[] { Bag.FirstCoin, Bag.FirstLoad })
        {
            play.Ask(Order.Click(stone)).Ask(Order.Click(slot)).Step(GameSession.Tick);
            Check.That(bag.Lifted == new ItemStack(Items.Stone, 5) && (bag[slot].IsEmpty || bag[slot].Item != Items.Stone), "Stone is refused there.");
            play.Ask(Order.Click(stone)).Step(GameSession.Tick);
        }
    }

    [Test]
    public static void WhateverIsDoneWithThemMoneyIsWorthWhatItWas()
    {
        var random = new Mulberry32(7);
        var bag = new Bag();
        int worth = 0;
        for (int turn = 0; turn < 20000; turn++)
        {
            switch (random.Below(5))
            {
                case 0:
                    int more = random.Between(1, 130);
                    worth += more - bag.Earn(more);
                    break;
                case 1:
                    int cost = random.Between(1, 200);
                    bool could = worth - Lifted(bag) >= cost;
                    Check.Equal(could, bag.Pay(cost), "It is paid if there is so much.");
                    if (could) worth -= cost;
                    break;
                case 2:
                    bag.Click(random.Chance(0.5) ? random.Between(Bag.FirstCoin, Bag.AllSlots - 1) : random.Below(Bag.Slots), random.Chance(0.3));
                    break;
                case 3:
                    bag.QuickMove(random.Chance(0.5) ? random.Between(Bag.FirstCoin, Bag.AllSlots - 1) : random.Below(Bag.Slots));
                    break;
                default:
                    bag.SwapWithHotbar(random.Between(Bag.FirstLoad, Bag.AllSlots - 1), random.Below(Bag.Hotbar));
                    break;
            }
            if (worth > 60000) Check.That(bag.Pay(bag.Coins), "All of it is given away now and then.");
            worth = Math.Min(worth, bag.Coins + Lifted(bag));
            Check.Equal(worth, bag.Coins + Lifted(bag), $"After turn {turn} there is as much as there was.");
        }

        static int Lifted(Bag bag) => bag.Lifted.IsEmpty ? 0 : Money.Of(bag.Lifted.Item) * bag.Lifted.Count;
    }

    [Test]
    public static void WhatIsShotHasSixSlotsAndThenTheBag()
    {
        var bag = new Bag();
        int most = Items.Of(Items.Arrow).Stack;
        Check.Equal(0, bag.Add(Items.Arrow, 30), "Arrows picked up find room,");
        Check.That(bag[Bag.FirstLoad] == new ItemStack(Items.Arrow, 30), "in a slot of their own;");
        bag.Add(Items.Bullets, 5);
        Check.That(bag[Bag.FirstLoad + 1].Item == Items.Bullets, "bullets in the next;");
        bag.Add(Items.Arrow, most);
        Check.That(bag[Bag.FirstLoad].Count == most && bag[Bag.FirstLoad + 2].Count == 30, "more arrows onto the first, and what is over into the third.");
        ItemKind bow = Items.Of(Items.WoodBow), gun = Items.Of(Items.Named("pirates-gun")!.Id);
        Check.Equal(Bag.FirstLoad, bag.LoadOf(bow), "A bow takes the first of them,");
        Check.Equal(Bag.FirstLoad + 1, bag.LoadOf(gun), "and a gun the bullets.");
        Check.Equal(most + 30, bag.LoadsFor(bow), "How many are left is told of them all.");
        bag.Add(Items.Arrow, most * 4);
        Check.That(Enumerable.Range(Bag.FirstLoad, Bag.LoadSlots).All(i => !bag[i].IsEmpty) && bag.CountInSlots(Items.Arrow) == most * 5 + 30, "All six full, the rest lies in the bag as anything does, and is counted.");
        for (int i = Bag.FirstLoad; i < Bag.FirstCoin; i++) bag.Put(i, ItemStack.Empty);
        Check.That(bag.LoadOf(bow) is >= 0 and < Bag.Slots, "With none in the small slots a bow takes them out of the bag.");
    }

    [Test]
    public static void ABowTakesAnArrowForEachShotAtAPaceOfItsOwn()
    {
        var play = new Play(Field).Give(Items.WoodBow);
        Bag bag = play.Player.Bag;
        play.Session.Input.Slot = bag.SlotOf(Items.WoodBow);
        play.PointAt(30, 8).Use().Step(2);
        Check.That(play.Session.Flight.All.Count == 0 && !play.Sounds.Contains("loose.bow"), "With no arrows it shoots nothing,");
        Check.Equal(1, play.Notes.Count(static n => n.Text.Contains("arrow", StringComparison.OrdinalIgnoreCase)), "and says why, once.");
        play.Use(false).Step(0.5);

        bag.Add(Items.Arrow, 6);
        int shots = 0;
        play.Sounds.Clear();
        play.Use().Step(4);
        shots = play.Sounds.Count(static s => s == "loose.bow");
        Check.Equal(5, shots, "Held for four seconds it shoots five times: at once, and every nine tenths of a second.");
        play.Step(2.5);
        Check.Equal(6, play.Sounds.Count(static s => s == "loose.bow"), "Then the sixth, and there are none left.");
        Check.Equal(0, bag.LoadsFor(Items.Of(Items.WoodBow)), "Each shot took one.");
    }

    [Test]
    public static void OneInThreeThatMissesMayBeFoundAgain()
    {
        var play = new Play(Field, seed: 3).Give(Items.WoodBow);
        Bag bag = play.Player.Bag;
        play.Session.Input.Slot = bag.SlotOf(Items.WoodBow);
        // Far off to the east there is nothing to hit: they fly out and fall.
        const int Shot = 240;
        bag.Add(Items.Arrow, Shot);
        play.PointAt(30, 8).Use();
        Check.That(play.StepUntil(() => bag.LoadsFor(Items.Of(Items.WoodBow)) == 0, 300), "They are all shot.");
        play.Step(1.5);
        int lie = play.Session.Drops.All.Where(static d => d.Item == Items.Arrow).Sum(static d => d.Count);
        Check.That(lie is > Shot / 5 and < Shot / 2, $"Some eighty of {Shot} lie there ({lie}).");
    }

    [Test]
    public static void EveryArrowFliesFromEveryBow()
    {
        ItemKind[] bows = [.. Items.All.Where(static i => i.Loads == Items.Arrows)], arrows = [.. Items.All.Where(static i => i.LoadFor == Items.Arrows)];
        Check.That(bows.Length >= 6 && arrows.Length >= 1, "There are bows, and there are arrows.");
        foreach (ItemKind bow in bows)
            foreach (ItemKind arrow in arrows)
                Check.That(Bowshots.Looses(bow, arrow.Id) is { Harm: > 0 }, $"The {bow.Name} shoots {arrow.Name}s.");
        // A bow of a better metal shoots harder and no slower than the one before it.
        ItemKind[] row = [.. ((string[])["wood-bow", "copper-bow", "bronze-bow", "iron-bow", "steel-bow"]).Select(static n => Items.Named(n)!)];
        for (int i = 1; i < row.Length; i++)
        {
            (ShotKind was, ShotKind now) = (Bowshots.Looses(row[i - 1], Items.Arrow)!, Bowshots.Looses(row[i], Items.Arrow)!);
            Check.That(now.Harm / row[i].Swing > was.Harm / row[i - 1].Swing * 1.15 && now.Speed >= was.Speed && row[i].Swing <= row[i - 1].Swing, $"The {row[i].Name} is better than the {row[i - 1].Name} ({now.Harm} harm every {row[i].Swing} s).");
        }
        Check.That(row.All(static b => b.Swing >= 0.75), "None of them is a machine gun: three quarters of a second between two shots at the least.");
    }

    [Test]
    public static void ANewWorldBeginsWithFortyArrowsAndTheyAreSaved()
    {
        using var folder = new TempFolder("purse");
        var storage = new Storage(folder.Folder);
        ulong hash;
        using (OpenedWorld begun = SavedGame.Begin(storage, 1, "w"))
        {
            Bag bag = begun.Session.Player.Bag;
            Check.That(bag[Bag.FirstLoad] == new ItemStack(Items.Arrow, 40), "A new player has forty.");
            ulong before = begun.Session.Hash();
            bag.Add(Items.Coin, 256);
            bag.Put(33, new ItemStack(Items.SilverCoin, 4));
            Check.That(begun.Session.Hash() != before, "What is in the small slots is part of what the game is.");
            begun.Session.Step();
            hash = begun.Session.Hash();
            begun.Saving.SaveNow();
        }
        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Bag again = opened.Session.Player.Bag;
        Check.That(again[Bag.FirstLoad].Count == 40 && again.Coins == 296 && again[33].Count == 4, "It is all there again.");
        Check.Equal(hash, opened.Session.Hash(), "And to the last bit.");
    }

    [Test]
    public static void ArrowsAreMadeByHandAndLieInChests()
    {
        RecipeKind arrows = Recipes.Named("arrows")!;
        Check.That(arrows.ByHand && arrows.Count >= 8 && arrows.Needs.Length == 2, "A handful of arrows is made of a little wood and stone, anywhere.");
        var play = new Play(Field).Give(Items.Wood, 3).Give(Items.Stone, 3);
        play.Ask(Order.Craft(arrows.Id, 3)).Step(GameSession.Tick);
        Check.That(play.Player.Bag[Bag.FirstLoad].Count == arrows.Count * 3, "They go straight into the slot for them.");
        Check.That(Hoards.All.Count(static h => h.Some.Any(static s => s.Of.Any(static l => l.Item == "arrow"))) >= 6, "Many a chest has some in it.");
        Check.That(Items.Of(Items.Arrow).Worth == 0, "Nobody pays for what is made ten at a time out of a branch and a stone.");
    }
}
