// A chest that is being opened (Shore.Chests.cs; decision 0168): the tile it stands on, and how many ticks ago the player put their hands to it.

namespace Game.Sim;

public sealed class ShoreChest
{
    public required int X { get; init; }
    public required int Y { get; init; }
    public int For { get; set; }
}
