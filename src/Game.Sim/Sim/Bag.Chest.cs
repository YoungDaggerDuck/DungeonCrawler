// The chest that is open before the player, as the bag's moves reach into it (Bag.cs is the hub; decision 0169).
// While one is open its slots are numbered on from the gear's, so every move there is, a click, a stack dragged, a
// number key over a slot, a stack moved across, goes between the two by the one table of rules (Bag.Moves.cs), and
// what the interface shows (Orders.Preview) is both as they will be. The slots are the chest's own (Chest.cs): it
// lends them as it opens and has them back as it shuts.
//
// Besides those moves there are four for the whole of it: everything out, everything in, only what the chest has some
// of already, and the chest put in order. What goes in comes from the three rows of the bag, never from the hotbar,
// which is what the player has in their hands.

using Game.Content;

namespace Game.Sim;

public sealed partial class Bag
{
    /// <summary>How many slots a chest of wood has, three rows of the bag's ten, which is what its window shows at once; how many any chest may have; the number of the first; and one past the last there may be.</summary>
    public const int ChestSlots = 30, MostChest = 80, FirstChest = AllSlots, PastChest = AllSlots + MostChest;

    ItemStack[]? chest;

    /// <summary>True while a chest is open, and its slots can be reached.</summary>
    public bool AtChest => chest != null;

    /// <summary>How many slots the chest that is open has; none while none is.</summary>
    public int ChestRoom => chest?.Length ?? 0;

    /// <summary>True for a number that is a chest's slot, whether or not one is open.</summary>
    public static bool IsChest(int slot) => slot is >= FirstChest and < PastChest;

    /// <summary>True for a slot that can be reached now: any of the bag's, and an open chest's.</summary>
    public bool Has(int slot) => IsSlot(slot) || slot >= FirstChest && slot < FirstChest + ChestRoom;

    internal void Reach(ItemStack[] of) => chest = of;

    internal void LetGo() => chest = null;

    ref ItemStack At(int slot) => ref slot < AllSlots ? ref slots[slot] : ref chest![slot - FirstChest];

    /// <summary>Everything in the chest into the bag, as it would be picked up, in the order it lies; what finds no room stays.</summary>
    public void TakeAll()
    {
        if (chest == null) return;
        for (int i = 0; i < chest.Length; i++)
            if (!chest[i].IsEmpty) chest[i] = chest[i].With(Add(chest[i].Item, chest[i].Count));
    }

    /// <summary>Everything in the rows of the bag into the chest; or only what the chest has some of already.</summary>
    public void PutAll(bool alike)
    {
        if (chest == null) return;
        for (int i = Hotbar; i < Slots; i++)
            if (!slots[i].IsEmpty && (!alike || InChest(slots[i].Item))) slots[i] = slots[i].With(PutIn(slots[i]));
    }

    /// <summary>The chest put in order: each kind of thing together, in as few slots as hold it, in the order of the table of items, from the first slot on.</summary>
    public void SortChest()
    {
        if (chest == null) return;
        var all = new SortedDictionary<ushort, int>();
        foreach (ItemStack stack in chest)
            if (!stack.IsEmpty) all[stack.Item] = all.GetValueOrDefault(stack.Item) + stack.Count;
        int at = 0;
        Array.Fill(chest, ItemStack.Empty);
        foreach ((ushort item, int count) in all)
            for (int left = count, most = Items.Of(item).Stack; left > 0; left -= most) chest[at++] = new ItemStack(item, Math.Min(left, most));
    }

    bool InChest(ushort item)
    {
        foreach (ItemStack stack in chest!)
            if (!stack.IsEmpty && stack.Item == item) return true;
        return false;
    }

    // Puts a stack into the chest: onto stacks of its kind first, then into the first empty slots. It gives back how many found no room.
    int PutIn(ItemStack stack)
    {
        int left = stack.Count, most = stack.Most;
        for (int i = 0; i < chest!.Length && left > 0; i++)
        {
            if (chest[i].IsEmpty || chest[i].Item != stack.Item) continue;
            int fits = Math.Min(left, most - chest[i].Count);
            if (fits <= 0) continue;
            chest[i] = stack.With(chest[i].Count + fits);
            left -= fits;
        }
        for (int i = 0; i < chest.Length && left > 0; i++)
        {
            if (!chest[i].IsEmpty) continue;
            int fits = Math.Min(left, most);
            chest[i] = stack.With(fits);
            left -= fits;
        }
        return left;
    }
}
