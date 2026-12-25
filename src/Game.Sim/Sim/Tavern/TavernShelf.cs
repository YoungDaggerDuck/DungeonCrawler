// What somebody has to sell while they are at the tavern this time (decision 0146): made when the player first asks to see it, and gone with them. Saved and hashed with TavernState: a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class TavernShelf
{
    public required Folk Who { get; init; }

    /// <summary>When the stay began that it belongs to, in hours since the first midnight; for one of the house, a day.</summary>
    public required double Since { get; init; }

    /// <summary>Each ware: which item, what one costs, how many are left.</summary>
    public List<(ushort Item, int Price, int Left)> Wares { get; } = [];

    /// <summary>What they pay double for.</summary>
    public ushort Wants { get; set; }
}
