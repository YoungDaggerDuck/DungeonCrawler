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
}
