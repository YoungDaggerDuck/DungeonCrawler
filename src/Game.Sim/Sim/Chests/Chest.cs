// What one chest holds (Chests.cs; decisions 0169 and 0207): its slots, as many as its kind has (TileKind.Room); and whether there is still something in it of what it was found with, which shines.

using Game.Content;

namespace Game.Sim;

public sealed class Chest(int room = Bag.ChestSlots)
{
    public ItemStack[] Slots { get; } = new ItemStack[Math.Clamp(room, 1, Bag.MostChest)];

    /// <summary>True from when a chest that was found is opened until it has been emptied once.</summary>
    public bool Shines { get; set; }

    public bool IsEmpty
    {
        get
        {
            foreach (ItemStack stack in Slots)
                if (!stack.IsEmpty) return false;
            return true;
        }
    }

    /// <summary>True if there is some of an item in it.</summary>
    public bool Holds(ushort item) => Holds(Slots, item);

    /// <summary>Puts a stack into it: onto stacks of its kind first, then into the first empty slots. It gives back how many found no room.</summary>
    public int PutIn(ItemStack stack) => PutIn(Slots, stack);

    internal static bool Holds(ItemStack[] slots, ushort item)
    {
        foreach (ItemStack stack in slots)
            if (!stack.IsEmpty && stack.Item == item) return true;
        return false;
    }

    internal static int PutIn(ItemStack[] slots, ItemStack stack)
    {
        int left = stack.Count, most = stack.Most;
        for (int i = 0; i < slots.Length && left > 0; i++)
        {
            if (slots[i].IsEmpty || slots[i].Item != stack.Item) continue;
            int fits = Math.Min(left, most - slots[i].Count);
            if (fits <= 0) continue;
            slots[i] = stack.With(slots[i].Count + fits);
            left -= fits;
        }
        for (int i = 0; i < slots.Length && left > 0; i++)
        {
            if (!slots[i].IsEmpty) continue;
            int fits = Math.Min(left, most);
            slots[i] = stack.With(fits);
            left -= fits;
        }
        return left;
    }
}
