// What one chest holds (Chests.cs; decision 0169): its slots; and whether there is still something in it of what it was found with, which shines.

namespace Game.Sim;

public sealed class Chest
{
    public ItemStack[] Slots { get; } = new ItemStack[Bag.ChestSlots];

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
