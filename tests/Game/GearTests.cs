// The gear slots above the inventory (decision 0034): each takes only what is worn there, by the bag's own
// moves; shift and a click puts a thing on and takes it off; worn armour counts where a hit lands, as the
// guide's §8.5 has it; and what is worn is saved and hashed. The bag's moves in general are BagTests'.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class GearTests
{
    static readonly TextMap Room = new(
        "##########",
        "#........#",
        "#.@......#",
        "#........#",
        "##########");

    static int GearSlot(Wear wear, int nth = 0) =>
        Enumerable.Range(Bag.FirstGear, Bag.GearSlots).Where(s => Bag.WearOf(s) == wear).ElementAt(nth);

    [Test]
    public static void ThereIsAPlaceForEachThingWorn()
    {
        int Count(Wear wear) => Enumerable.Range(Bag.FirstGear, Bag.GearSlots).Count(s => Bag.WearOf(s) == wear);
        Check.Equal(1, Count(Wear.Head), "One slot for the head.");
        Check.Equal(1, Count(Wear.Body), "One for the body.");
        Check.Equal(1, Count(Wear.Legs), "One for the legs.");
        Check.Equal(2, Count(Wear.Trinket), "Two for trinkets.");
        Check.Equal(4, Count(Wear.Enchantment), "Four for enchantments.");
        Check.That(Enumerable.Range(0, Bag.FirstGear).All(s => Bag.WearOf(s) == Wear.None), "The hotbar and the bag are worn nowhere.");
        foreach (Wear wear in new[] { Wear.Head, Wear.Body, Wear.Legs, Wear.Trinket })
            Check.That(Items.All.Any(i => i.Wear == wear && i.Armour > 0), $"There is something to wear on the {wear.ToString().ToLowerInvariant()} that gives armour.");
        Check.That(Items.All.All(i => i.Wear != Wear.Enchantment), "There are no enchantments yet: their slots stay empty.");
        Check.That(Items.All.Where(i => i.Wear != Wear.None).All(i => i.Stack == 1), "A thing worn does not stack.");
    }

    [Test]
    public static void AGearSlotTakesOnlyWhatIsWornThereByClicking()
    {
        var play = new Play(Room).Give(Items.Stone, 5).Give(Items.MossHood);
        Bag bag = play.Player.Bag;
        int stone = bag.SlotOf(Items.Stone), hood = bag.SlotOf(Items.MossHood);
        int head = GearSlot(Wear.Head), body = GearSlot(Wear.Body), enchantment = GearSlot(Wear.Enchantment);

        play.Ask(Order.Click(stone)).Ask(Order.Click(head)).Step(GameSession.Tick);
        Check.That(bag[head].IsEmpty && bag.Lifted == new ItemStack(Items.Stone, 5), "Stone put on the head is refused: the slot stays empty and the stone stays lifted.");
        play.Ask(Order.Click(enchantment)).Step(GameSession.Tick);
        Check.That(bag[enchantment].IsEmpty && bag.Lifted.Count == 5, "An enchantment slot refuses it too.");
        play.Ask(Order.Click(stone)).Step(GameSession.Tick);
        Check.Equal(new ItemStack(Items.Stone, 5), bag[stone], "Put back where it came from.");

        play.Ask(Order.Click(hood)).Ask(Order.Click(body)).Step(GameSession.Tick);
        Check.That(bag[body].IsEmpty && bag.Lifted.Item == Items.MossHood, "A hood is refused by the body's slot.");
        play.Ask(Order.Click(head)).Step(GameSession.Tick);
        Check.That(bag[head] == new ItemStack(Items.MossHood, 1) && bag.Lifted.IsEmpty, "And worn on the head.");

        // A number key over a gear slot swaps it with the hotbar's slot only if what comes from the hotbar is worn there.
        int hotbarStone = bag.SlotOf(Items.Stone);
        Check.That(hotbarStone is >= 0 and < Bag.Hotbar, "The stone is in the hotbar.");
        play.Ask(Order.Swap(head, hotbarStone)).Step(GameSession.Tick);
        Check.That(bag[head].Item == Items.MossHood && bag[hotbarStone].Item == Items.Stone, "Stone is never swapped onto the head.");
    }

    [Test]
    public static void ShiftAndAClickPutsOnAndTakesOff()
    {
        var play = new Play(Room).Give(Items.MossTunic).Give(Items.PebbleCharm, 3);
        Bag bag = play.Player.Bag;
        int tunic = bag.SlotOf(Items.MossTunic), body = GearSlot(Wear.Body);
        play.Ask(Order.QuickMove(tunic)).Step(GameSession.Tick);
        Check.That(bag[body].Item == Items.MossTunic && bag.SlotOf(Items.MossTunic) < 0, "Shift and a click on the tunic puts it on: it is worn, and carried no more.");
        play.Ask(Order.QuickMove(body)).Step(GameSession.Tick);
        Check.That(bag[body].IsEmpty && bag.SlotOf(Items.MossTunic) is >= 0 and < Bag.Slots, "And on the slot it is worn in, takes it off into the bag.");

        for (int i = 0; i < 3; i++)
        {
            int charm = Enumerable.Range(0, Bag.Slots).First(s => bag[s].Item == Items.PebbleCharm);
            play.Ask(Order.QuickMove(charm)).Step(GameSession.Tick);
        }
        int worn = Enumerable.Range(Bag.FirstGear, Bag.GearSlots).Count(s => bag[s].Item == Items.PebbleCharm);
        int carried = Enumerable.Range(0, Bag.Slots).Count(s => bag[s].Item == Items.PebbleCharm);
        Check.That(worn == 2 && carried == 1, $"Two charms are worn, one in each trinket slot, and the third stays carried ({worn} worn, {carried} carried).");
    }

    [Test]
    public static void WornArmourTakesThreeQuartersOfItselfFromAHit()
    {
        // Worn: 2 + 4 + 3 + 1 armour. A hit of 20 then harms 20 - 7.5, give or take a tenth.
        var dressed = new Play(Room).Give(Items.MossHood).Give(Items.MossTunic).Give(Items.MossLeggings).Give(Items.PebbleCharm);
        Bag bag = dressed.Player.Bag;
        foreach (ushort piece in new[] { Items.MossHood, Items.MossTunic, Items.MossLeggings, Items.PebbleCharm })
            dressed.Ask(Order.QuickMove(bag.SlotOf(piece)));
        dressed.Step(GameSession.Tick);
        Check.Equal(10.0, dressed.Player.Armour, "What is worn adds up to the player's armour by the next tick.");
        double before = dressed.Player.Health;
        dressed.Session.Fighting.Land(dressed.Player, new Hit(20, 0, 0, null));
        double harm = before - dressed.Player.Health;
        Check.That(harm >= 12.5 * 0.9 - 1e-9 && harm <= 12.5 * 1.1 + 1e-9, $"A hit of 20 harms 12.5, give or take a tenth ({harm:0.##}).");

        var bare = new Play(Room);
        bare.Step(GameSession.Tick);
        Check.Equal(0.0, bare.Player.Armour, "With nothing worn there is none.");
        before = bare.Player.Health;
        bare.Session.Fighting.Land(bare.Player, new Hit(20, 0, 0, null));
        harm = before - bare.Player.Health;
        Check.That(harm >= 18 - 1e-9 && harm <= 22 + 1e-9, $"Unarmoured, a hit of 20 harms 20, give or take a tenth ({harm:0.##}).");

        // A small hit is never taken to less than a quarter of itself.
        var small = new Play(Room).Give(Items.MossHood).Give(Items.MossTunic).Give(Items.MossLeggings).Give(Items.PebbleCharm);
        foreach (ushort piece in new[] { Items.MossHood, Items.MossTunic, Items.MossLeggings, Items.PebbleCharm })
            small.Ask(Order.QuickMove(small.Player.Bag.SlotOf(piece)));
        small.Step(GameSession.Tick);
        before = small.Player.Health;
        small.Session.Fighting.Land(small.Player, new Hit(8, 0, 0, null));
        harm = before - small.Player.Health;
        Check.That(harm >= 2 * 0.9 - 1e-9 && harm <= 2 * 1.1 + 1e-9, $"A hit of 8 against 10 armour still harms a quarter of itself, 2 ({harm:0.##}).");

        // Taken off, the armour goes at the next tick.
        dressed.Ask(Order.QuickMove(GearSlot(Wear.Body)));
        dressed.Step(GameSession.Tick);
        Check.Equal(6.0, dressed.Player.Armour, "The tunic taken off, its 4 armour go with it.");
    }

    [Test]
    public static void WhatIsWornIsSavedAndHashed()
    {
        Play Dressed(bool wear)
        {
            var play = new Play(Room).Give(Items.MossHood);
            if (wear) play.Ask(Order.QuickMove(play.Player.Bag.SlotOf(Items.MossHood)));
            play.Step(GameSession.Tick);
            return play;
        }
        Play worn = Dressed(true), carried = Dressed(false);
        Check.That(worn.Session.Hash() != carried.Session.Hash(), "A hood worn and a hood carried make two different sessions.");

        SavedWorld saved = WorldJson.Read(WorldJson.Write(worn.Session, 1, 1, "a test"));
        int head = GearSlot(Wear.Head);
        Check.Equal(new ItemStack(Items.MossHood, 1), saved.Player.Slots[head], "The hood is saved on the head.");
        Check.Equal(Bag.AllSlots, saved.Player.Slots.Length, "Every slot is saved, the gear's too.");
    }
}
