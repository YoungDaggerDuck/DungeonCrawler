// What the player left where they fell (Packs.cs; decision 0210): a rucksack with what was in the three rows of their bag, slot for slot, and a lantern beside it.

namespace Game.Sim;

public sealed class Pack
{
    /// <summary>How many things one holds: as many as the rows of the bag over the hotbar.</summary>
    public const int Room = Bag.Slots - Bag.Hotbar;

    /// <summary>Its own number, and where its foot stands in the world, in art pixels.</summary>
    public required int Id { get; init; }
    public required double X { get; init; }
    public required double Y { get; init; }

    public ItemStack[] Slots { get; } = new ItemStack[Room];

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
