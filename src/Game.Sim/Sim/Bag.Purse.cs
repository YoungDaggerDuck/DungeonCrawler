// The small slots beside the bag (Bag.cs is the hub; decision 0250; the owner, 31 December 2026: "Have dedicated inventory slots for e.g., coins ... Arrows and bullets similarly have "ammo" slots"): six for what is shot out of something, and one for each kind of coin, the dearest first. They come after the
// gear's. What is picked up goes there of itself: coins always, and changed for dearer ones as soon as there are enough of them; arrows and bullets as long as there is room, and then into the bag as anything else. Either can be laid anywhere else in the bag by hand. They are carried like all the rest: made from, paid from, counted. But they stay with
// whoever falls, and nothing put away in passing (Q) is taken out of them.

using Game.Content;

namespace Game.Sim;

public sealed partial class Bag
{
    /// <summary>The first slot for what is shot and how many there are; the first for coins and how many, one for each kind (Money.Coins).</summary>
    public const int FirstLoad = PastGear, LoadSlots = 6, FirstCoin = FirstLoad + LoadSlots, CoinSlots = 3;

    /// <summary>True for one of those for what is shot; for one of those for coins; for either.</summary>
    public static bool IsLoad(int slot) => slot is >= FirstLoad and < FirstLoad + LoadSlots;
    public static bool IsCoin(int slot) => slot is >= FirstCoin and < FirstCoin + CoinSlots;
    public static bool IsSmall(int slot) => slot is >= FirstLoad and < AllSlots;

    /// <summary>True for a slot that something is carried in: the forty, and the small ones.</summary>
    static bool Carries(int slot) => slot is >= 0 and < Slots || IsSmall(slot);

    // The next slot something is carried in, from the first of the forty to the last of the small ones.
    static int After(int slot) => slot + 1 == Slots ? FirstLoad : slot + 1;

    /// <summary>All the money carried, in coppers (Money.cs), wherever in the bag it is.</summary>
    public int Coins
    {
        get
        {
            int all = 0;
            for (int i = 0; i < AllSlots; i = After(i))
                if (!slots[i].IsEmpty) all += Money.Of(slots[i].Item) * slots[i].Count;
            return all;
        }
    }

    /// <summary>Takes money in, in as few coins as make it with what is there. It gives back what found no room, in coppers: nothing, but for whoever has a thousand gold.</summary>
    public int Earn(int coppers)
    {
        if (coppers <= 0) return 0;
        int all = coppers;
        for (int i = 0; i < CoinSlots; i++) all += slots[FirstCoin + i].IsEmpty ? 0 : slots[FirstCoin + i].Count * Money.Of(slots[FirstCoin + i].Item);
        return Shows(all);
    }

    /// <summary>Pays so much, if there is so much: out of the slots for coins first, with change. It says whether it was paid.</summary>
    public bool Pay(int coppers)
    {
        if (coppers < 0 || Coins < coppers) return false;
        int all = -coppers;
        for (int i = 0; i < CoinSlots; i++) all += slots[FirstCoin + i].IsEmpty ? 0 : slots[FirstCoin + i].Count * Money.Of(slots[FirstCoin + i].Item);
        // What lies about in the rows, the cheapest first, only as far as it is needed.
        for (int kind = Money.Coins.Length - 1; kind >= 0 && all < 0; kind--)
            for (int i = Slots - 1; i >= 0 && all < 0; i--)
                while (all < 0 && !slots[i].IsEmpty && slots[i].Item == Money.Coins[kind]) all += Money.Of(slots[i].Item) * Take(i, 1);
        Shows(all);
        return true;
    }

    // The slots for coins as they are with so much in them.
    int Shows(int coppers)
    {
        (int gold, int silver, int copper) = Money.Parts(coppers);
        int most = Items.Of(Items.GoldCoin).Stack, over = Math.Max(0, gold - most) * Money.Gold;
        int[] many = [Math.Min(gold, most), silver, copper];
        for (int i = 0; i < CoinSlots; i++) slots[FirstCoin + i] = many[i] == 0 ? ItemStack.Empty : new ItemStack(Money.Coins[i], many[i]);
        return over;
    }

    /// <summary>The slot whose content goes into a thing that shoots (ItemKind.Loads): the first of the small ones that fits, then the first of the forty; −1 if there is none.</summary>
    public int LoadOf(ItemKind held)
    {
        if (held.Loads.Length == 0) return -1;
        for (int i = FirstLoad; i < FirstCoin; i++)
            if (Takes(i)) return i;
        for (int i = 0; i < Slots; i++)
            if (Takes(i)) return i;
        return -1;

        bool Takes(int slot) => !slots[slot].IsEmpty && Items.Of(slots[slot].Item) is var kind && (kind.LoadFor == held.Loads || kind.Name == held.Loads);
    }

    /// <summary>How many of what goes into a thing that shoots are carried, of any kind.</summary>
    public int LoadsFor(ItemKind held)
    {
        int all = 0;
        if (held.Loads.Length > 0)
            for (int i = 0; i < AllSlots; i = After(i))
                if (!slots[i].IsEmpty && Items.Of(slots[i].Item) is var kind && (kind.LoadFor == held.Loads || kind.Name == held.Loads)) all += slots[i].Count;
        return all;
    }

    // Takes into the small slots what belongs there: onto a stack of its kind, or into an empty one if asked. It gives back how many are left.
    int AddLoads(ushort item, int count, bool empty)
    {
        int most = Items.Of(item).Stack;
        for (int i = FirstLoad; i < FirstCoin && count > 0; i++)
        {
            if (empty ? !slots[i].IsEmpty : slots[i].IsEmpty || slots[i].Item != item) continue;
            int fits = Math.Min(count, most - (slots[i].IsEmpty ? 0 : slots[i].Count));
            if (fits <= 0) continue;
            slots[i] = new ItemStack(item, (slots[i].IsEmpty ? 0 : slots[i].Count) + fits);
            count -= fits;
        }
        return count;
    }
}
