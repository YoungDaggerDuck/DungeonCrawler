// What the player carries for now: ten slots, each holding one kind of item and how many. The bag and
// crafting come with the interface's milestone; until then what is picked up goes here.

using Game.Content;

namespace Game.Sim;

/// <summary>Some of one kind of item. An empty slot is none of nothing.</summary>
public readonly record struct ItemStack(ushort Item, int Count)
{
    public static readonly ItemStack Empty = new(Items.None, 0);

    public bool IsEmpty => Count <= 0 || Item == Items.None;
}

public sealed class Hotbar
{
    public const int Slots = 10;

    readonly ItemStack[] slots = new ItemStack[Slots];

    public ItemStack this[int slot] => slots[slot];

    /// <summary>
    /// Takes in some of an item: onto stacks of the same kind first, then into the first empty slots.
    /// It gives back how many did not fit.
    /// </summary>
    public int Add(ushort item, int count)
    {
        int most = Items.Of(item).Stack;
        for (int i = 0; i < Slots && count > 0; i++)
        {
            if (slots[i].IsEmpty || slots[i].Item != item) continue;
            int fits = Math.Min(count, most - slots[i].Count);
            if (fits <= 0) continue;
            slots[i] = new ItemStack(item, slots[i].Count + fits);
            count -= fits;
        }
        for (int i = 0; i < Slots && count > 0; i++)
        {
            if (!slots[i].IsEmpty) continue;
            int fits = Math.Min(count, most);
            slots[i] = new ItemStack(item, fits);
            count -= fits;
        }
        return count;
    }

    /// <summary>Puts a stack into a slot, whatever was there. An empty stack empties it.</summary>
    public void Put(int slot, ItemStack stack) => slots[slot] = stack.IsEmpty ? ItemStack.Empty : stack;

    /// <summary>Takes some out of a slot. It gives back how many were taken.</summary>
    public int Take(int slot, int count)
    {
        int taken = Math.Min(count, slots[slot].IsEmpty ? 0 : slots[slot].Count);
        slots[slot] = slots[slot].Count - taken <= 0 ? ItemStack.Empty : new ItemStack(slots[slot].Item, slots[slot].Count - taken);
        return taken;
    }

    /// <summary>How many of an item are carried in all.</summary>
    public int CountOf(ushort item) => slots.Where(s => !s.IsEmpty && s.Item == item).Sum(s => s.Count);

    /// <summary>The first slot that holds an item, or −1.</summary>
    public int SlotOf(ushort item) => Array.FindIndex(slots, s => !s.IsEmpty && s.Item == item);
}
