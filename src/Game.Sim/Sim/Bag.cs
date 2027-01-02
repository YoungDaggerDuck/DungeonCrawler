// The bag: everything the player carries, in forty slots of one kind of item each. The first row of ten is the
// hotbar, whose slots the player holds from (Player.Slot); the three rows above it are the rest of the bag,
// which the interface shows when it is opened. After the forty come the gear slots (decision 0034): head,
// body, legs, four trinkets, two artifacts and two rings, each taking only what is worn there (ItemKind.Wear), one
// at a time, and after them the small ones, for arrows, bullets and coins (Bag.Purse.cs). What is worn there is the player's armour. A stack lifted out of a slot by the pointer or the gamepad is
// the bag's too, and so the session's: it is saved and hashed, and it is put back when the bag is closed.
//
// Taking things in, giving them out and asking what is carried are here. The moves the interface asks for,
// one table of rules for lifting, putting, merging, swapping and splitting, are in Bag.Moves.cs, and those
// between the bag and a chest that is open in Bag.Chest.cs; they reach
// the bag as orders (Orders.cs), carried out at the start of a tick. Nothing here makes or loses an item:
// every move only moves stacks (BagTests says so over many runs of random moves).

using Game.Content;

namespace Game.Sim;

public sealed partial class Bag
{
    /// <summary>How many slots there are to carry in, how many of them are the hotbar (the first), and how many to a row.</summary>
    public const int Slots = 40, Hotbar = 10, Columns = 10;

    /// <summary>The gear slots, after the carrying ones: what each takes, in order.</summary>
    public static readonly Wear[] GearWear = [Wear.Head, Wear.Body, Wear.Legs, Wear.Trinket, Wear.Trinket, Wear.Trinket, Wear.Trinket, Wear.Artifact, Wear.Artifact, Wear.Ring, Wear.Ring];

    /// <summary>The first gear slot, how many there are and one past the last; and every slot there is: carrying, gear, and the small ones after them (Bag.Purse.cs).</summary>
    public const int FirstGear = Slots, GearSlots = 11, PastGear = Slots + GearSlots, AllSlots = PastGear + LoadSlots + CoinSlots;

    /// <summary>The first of the two slots for rings, the last of the gear (decision 0205).</summary>
    public const int FirstRingSlot = PastGear - 2;

    /// <summary>Rows of slots, the hotbar's among them.</summary>
    public const int Rows = Slots / Columns;

    readonly ItemStack[] slots = new ItemStack[AllSlots];

    /// <summary>What lies in a slot, or, while a chest is open, in one of the chest's (Bag.Chest.cs).</summary>
    public ItemStack this[int slot] => slot < AllSlots ? slots[slot] : slot < FirstChest + ChestRoom ? chest![slot - FirstChest] : ItemStack.Empty;

    /// <summary>The stack lifted out of a slot, held over the bag until it is put down; empty if none.</summary>
    public ItemStack Lifted { get; private set; } = ItemStack.Empty;

    /// <summary>The slot the lifted stack was lifted from, where it goes back to; −1 if nothing is lifted.</summary>
    public int LiftedFrom { get; private set; } = -1;

    /// <summary>True for a slot of the hotbar: the first row.</summary>
    public static bool IsHotbar(int slot) => slot is >= 0 and < Hotbar;

    /// <summary>True for any slot there is, carrying or gear.</summary>
    public static bool IsSlot(int slot) => slot is >= 0 and < AllSlots;

    /// <summary>True for a gear slot.</summary>
    public static bool IsGear(int slot) => slot is >= FirstGear and < PastGear;

    /// <summary>What a slot takes: None for a carrying slot, which takes anything.</summary>
    public static Wear WearOf(int slot) => IsGear(slot) ? GearWear[slot - FirstGear] : Wear.None;

    /// <summary>True if a stack may lie in a slot: anything in one of the forty, only what is worn there in a gear slot, what is shot in one for that, and each kind of coin in its own.</summary>
    public static bool Fits(int slot, ItemStack stack) => stack.IsEmpty || slot < Slots || IsChest(slot)
        || (IsGear(slot) ? Items.Of(stack.Item).Wear == WearOf(slot) : IsLoad(slot) ? Items.Of(stack.Item).LoadFor.Length > 0 : IsCoin(slot) && stack.Item == Money.Coins[slot - FirstCoin]);

    /// <summary>How much further the light the wearer carries reaches, in tiles, from what is worn (ItemKind.Light).</summary>
    public double Light
    {
        get
        {
            double light = 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty) light = Math.Max(light, Items.Of(slots[i].Item).Light);
            return light;
        }
    }

    /// <summary>The armour of everything worn, and what a set gives that is worn whole.</summary>
    public int Armour
    {
        get
        {
            int armour = WornSet?.Armour ?? 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty) armour += Items.Of(slots[i].Item).Armour;
            return armour;
        }
    }

    /// <summary>
    /// How much sooner Glow fills and from how many tiles off drops come to them, from all that is worn: the most any one piece gives. And how much faster its wearer walks: all of it together (decision 0211).
    /// </summary>
    public (double Glow, double Walks, double Draws) Gives
    {
        get
        {
            (double glow, double walks, double draws) = (0, 0, 0);
            for (int i = FirstGear; i < PastGear; i++)
            {
                if (slots[i].IsEmpty) continue;
                ItemKind kind = Items.Of(slots[i].Item);
                (glow, draws) = (Math.Max(glow, kind.GlowSooner), Math.Max(draws, kind.Draws));
            }
            walks = Of(static k => k.WalksFaster);
            return (glow, walks, draws);
        }
    }

    /// <summary>A number of what is worn, all of it together, each kind of thing once however many of it there are (decision 0211): how much harder a blade hits, how much faster its wearer digs.</summary>
    public double Of(Func<ItemKind, double> number)
    {
        double all = 0;
        for (int i = FirstGear; i < PastGear; i++)
        {
            if (slots[i].IsEmpty) continue;
            bool again = false;
            for (int j = FirstGear; j < i && !again; j++) again = !slots[j].IsEmpty && slots[j].Item == slots[i].Item;
            if (!again) all += number(Items.Of(slots[i].Item));
        }
        return all;
    }

    /// <summary>True while something with this trick is worn (Trick.cs).</summary>
    public bool Has(Trick trick)
    {
        for (int i = FirstGear; i < PastGear; i++)
            if (!slots[i].IsEmpty && Items.Of(slots[i].Item).Trick == trick) return true;
        return false;
    }

    /// <summary>One hit in how many misses whoever wears this (ItemKind.Misses): the least of what is worn; 0 for never.</summary>
    public int Misses
    {
        get
        {
            int least = 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty && Items.Of(slots[i].Item).Misses is > 0 and var misses && (least == 0 || misses < least)) least = misses;
            return least;
        }
    }

    /// <summary>True while something is worn that lets no hit push its wearer (ItemKind.Firm).</summary>
    public bool Firm => Worn(static k => k.Firm);

    /// <summary>How much of a gift the rings worn give (GemRings.cs), both together: a share, or so many hearts; of what gives a heart back every so many seconds, how much of one a second.</summary>
    public double FromRings(RingGift gift)
    {
        double all = 0;
        for (int i = FirstRingSlot; i < PastGear; i++)
        {
            if (slots[i].IsEmpty || GemRings.At(slots[i].Item) is not var (gem, metal) || GemRings.All[gem].Gift != gift) continue;
            double much = GemRings.All[gem].Much[(int)metal];
            all += gift == RingGift.Mends ? 1 / much : much;
        }
        return all;
    }

    /// <summary>How much more a fishing line holds (ItemKind.HoldsLine): the most any one piece worn gives.</summary>
    public double HoldsLine
    {
        get
        {
            double most = 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty) most = Math.Max(most, Items.Of(slots[i].Item).HoldsLine);
            return most;
        }
    }

    /// <summary>How much oftener a rare fish bites for whoever wears this (ItemKind.FishLuck): all of it together.</summary>
    public double FishLuck
    {
        get
        {
            double all = 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty) all += Items.Of(slots[i].Item).FishLuck;
            return all;
        }
    }

    /// <summary>How much health what is worn gives back now and then out of a fight (ItemKind.Mends): the most any one piece does.</summary>
    public double Mends
    {
        get
        {
            double most = 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty) most = Math.Max(most, Items.Of(slots[i].Item).Mends);
            return most;
        }
    }

    /// <summary>One time in how many a last blow leaves whoever wears this a heart (ItemKind.Spares): the least of what is worn; 0 for never.</summary>
    public int Spares
    {
        get
        {
            int least = 0;
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty && Items.Of(slots[i].Item).Spares is > 0 and var spares && (least == 0 || spares < least)) least = spares;
            return least;
        }
    }

    /// <summary>What is worn from the shore (decision 0168), all in one: how much sooner its wearer swings again, one in how many of those they beat drops coins, how much health a second water gives them, and how much more they are given for what they sell; the most any one piece does.</summary>
    public (double Swings, int Coins, double Water, double Sells) Shore
    {
        get
        {
            (double swings, int coins, double water, double sells) = (0, 0, 0, 0);
            for (int i = FirstGear; i < PastGear; i++)
            {
                if (slots[i].IsEmpty) continue;
                ItemKind kind = Items.Of(slots[i].Item);
                (swings, water, sells) = (Math.Max(swings, kind.SwingsFaster), Math.Max(water, kind.MendsInWater), Math.Max(sells, kind.SellsFor));
                if (kind.Coins > 0 && (coins == 0 || kind.Coins < coins)) coins = kind.Coins;
            }
            return (swings, coins, water, sells);
        }
    }

    /// <summary>True while something is worn that points to what nobody has found; and while a jelly floats along beside its wearer (decision 0168).</summary>
    public bool Points => Worn(static k => k.Points);
    public bool Jelly => Worn(static k => k.Jelly);

    /// <summary>Whether whatever lies in wait glints to them (decision 0265).</summary>
    public bool Uncovers => Worn(static k => k.Uncovers);

    /// <summary>Whether their head is in air of its own (decision 0268).</summary>
    public bool Breathes => Worn(static k => k.Breathes);

    /// <summary>The luck that something in the bag brings without being worn (ItemKind.Lucky, decision 0270): of several the most.</summary>
    public double Lucky
    {
        get
        {
            double most = 0;
            for (int k = 0; k < Slots; k++)
                if (!this[k].IsEmpty) most = Math.Max(most, Items.Of(this[k].Item).Lucky);
            return most;
        }
    }

    bool Worn(Func<ItemKind, bool> is_)
    {
        for (int i = FirstGear; i < PastGear; i++)
            if (!slots[i].IsEmpty && is_(Items.Of(slots[i].Item))) return true;
        return false;
    }

    /// <summary>True while something is worn in which one goes as ravens (ItemKind.Ravens).</summary>
    public bool Ravens
    {
        get
        {
            for (int i = FirstGear; i < PastGear; i++)
                if (!slots[i].IsEmpty && Items.Of(slots[i].Item).Ravens) return true;
            return false;
        }
    }

    /// <summary>The set that is worn whole (WornSets), or nothing.</summary>
    public WornSet? WornSet
    {
        get
        {
            foreach (WornSet set in WornSets.All)
            {
                int worn = 0;
                for (int i = FirstGear; i < PastGear; i++)
                    if (!slots[i].IsEmpty && Items.Of(slots[i].Item).Set == set.Name) worn++;
                if (worn >= set.Pieces) return set;
            }
            return null;
        }
    }

    /// <summary>
    /// Takes in some of an item, as it is picked up: onto stacks of the same kind first, then into the first
    /// empty slots, the hotbar's before the rest. Coins go to the coins, and what is shot into its own small slots while there is room there (Bag.Purse.cs). It gives back how many did not fit.
    /// </summary>
    public int Add(ushort item, int count)
    {
        if (item == Items.None) return 0;
        if (Money.Of(item) is > 0 and var worth) return Earn(worth * count) / worth;
        bool shot = Items.Of(item).LoadFor.Length > 0;
        if (shot) count = AddLoads(item, count, empty: false);
        int most = Items.Of(item).Stack;
        for (int i = 0; i < Slots && count > 0; i++)
        {
            if (slots[i].IsEmpty || slots[i].Item != item) continue;
            int fits = Math.Min(count, most - slots[i].Count);
            if (fits <= 0) continue;
            slots[i] = new ItemStack(item, slots[i].Count + fits);
            count -= fits;
        }
        if (shot) count = AddLoads(item, count, empty: true);
        for (int i = 0; i < Slots && count > 0; i++)
        {
            if (!slots[i].IsEmpty) continue;
            int fits = Math.Min(count, most);
            slots[i] = new ItemStack(item, fits);
            count -= fits;
        }
        return count;
    }

    /// <summary>True if at least one of an item could be taken in.</summary>
    public bool Fits(ushort item)
    {
        if (item == Items.None) return false;
        if (Money.Is(item)) return true;
        int most = Items.Of(item).Stack;
        for (int i = FirstLoad; i < FirstCoin && Items.Of(item).LoadFor.Length > 0; i++)
            if (slots[i].IsEmpty || (slots[i].Item == item && slots[i].Count < most)) return true;
        for (int i = 0; i < Slots; i++)
            if (slots[i].IsEmpty || (slots[i].Item == item && slots[i].Count < most)) return true;
        return false;
    }

    /// <summary>Puts a stack into a slot, whatever was there: for setting up and for loading. An empty stack empties it; one a gear slot does not take is not put.</summary>
    public void Put(int slot, ItemStack stack) => slots[slot] = Fits(slot, stack) ? Within(slot, stack) : slots[slot];

    /// <summary>Takes some out of a slot. It gives back how many were taken.</summary>
    public int Take(int slot, int count)
    {
        int taken = Math.Min(Math.Max(0, count), slots[slot].IsEmpty ? 0 : slots[slot].Count);
        slots[slot] = slots[slot].With(slots[slot].Count - taken);
        return taken;
    }

    /// <summary>How many of an item are carried in all, in the carrying slots and lifted; what is worn is not counted.</summary>
    public int CountOf(ushort item)
    {
        int count = Lifted.IsEmpty || Lifted.Item != item ? 0 : Lifted.Count;
        for (int i = 0; i < AllSlots; i = After(i))
            if (!slots[i].IsEmpty && slots[i].Item == item) count += slots[i].Count;
        return count;
    }

    /// <summary>
    /// How many of an item the carrying slots hold (the forty and the small ones), the lifted stack and what is worn aside: what
    /// can be made from. Worn gear is never made into anything.
    /// </summary>
    public int CountInSlots(ushort item)
    {
        int count = 0;
        for (int i = 0; i < AllSlots; i = After(i))
            if (!slots[i].IsEmpty && slots[i].Item == item) count += slots[i].Count;
        return count;
    }

    /// <summary>
    /// Takes so many of an item out of the slots, to be made into something: the small slots first, then the rows of the bag before the
    /// hotbar, the last slots first, and the slot held (`held`) last of all, so that what is in the hand is
    /// touched only when nothing else will do. It gives back how many were taken.
    /// </summary>
    public int TakeOut(ushort item, int count, int held)
    {
        int taken = 0;
        for (int i = AllSlots - 1; i >= FirstLoad && taken < count; i--)
            if (!slots[i].IsEmpty && slots[i].Item == item) taken += Take(i, count - taken);
        for (int i = Slots - 1; i >= 0 && taken < count; i--)
        {
            if (i == held || slots[i].IsEmpty || slots[i].Item != item) continue;
            taken += Take(i, count - taken);
        }
        if (taken < count && IsSlot(held) && !slots[held].IsEmpty && slots[held].Item == item) taken += Take(held, count - taken);
        return taken;
    }

    /// <summary>The first carrying slot that holds an item, or −1.</summary>
    public int SlotOf(ushort item) => Array.FindIndex(slots, 0, Slots, s => !s.IsEmpty && s.Item == item);

    /// <summary>Puts back a lifted stack as it was kept: for loading. An empty stack, or a slot there is not, lifts nothing.</summary>
    public void Resume(ItemStack lifted, int from)
    {
        Lifted = Within(-1, lifted);
        LiftedFrom = Lifted.IsEmpty ? -1 : IsSlot(from) || IsChest(from) ? from : 0;
    }

    /// <summary>How many gulps are gone out of a flask in it, for whoever shows it: the trinkets keep it (Trinkets.Aids.cs, decision 0286).</summary>
    public int Gulped { get; internal set; }

    /// <summary>A copy of the bag, lifted stack and all: what the interface shows while its moves wait for a tick.</summary>
    public Bag Copy()
    {
        var copy = new Bag();
        Array.Copy(slots, copy.slots, AllSlots);
        (copy.Lifted, copy.LiftedFrom, copy.chest, copy.Gulped) = (Lifted, LiftedFrom, (ItemStack[]?)chest?.Clone(), Gulped);
        return copy;
    }

    // In a copy alone: what makings foreseen in it will take out of the chests nearby, which are not copied with it (decision 0208).
    Dictionary<ushort, int>? owes;

    /// <summary>How many of an item makings foreseen in this copy will take out of the chests nearby; none in a bag that is somebody's.</summary>
    internal int Owed(ushort item) => owes?.GetValueOrDefault(item) ?? 0;

    internal void Owe(ushort item, int count) => (owes ??= [])[item] = Owed(item) + count;

    /// <summary>True if two bags hold the same in every slot and lift the same.</summary>
    public bool SameAs(Bag other) => slots.AsSpan().SequenceEqual(other.slots) && chest.AsSpan().SequenceEqual(other.chest) && Lifted == other.Lifted && LiftedFrom == other.LiftedFrom;

    // A stack as a slot may hold it: nothing of nothing, never more than its kind allows, and one alone in a gear slot.
    static ItemStack Within(int slot, ItemStack stack) => stack.IsEmpty ? ItemStack.Empty : stack.With(Math.Min(stack.Count, IsGear(slot) ? 1 : stack.Most));
}
