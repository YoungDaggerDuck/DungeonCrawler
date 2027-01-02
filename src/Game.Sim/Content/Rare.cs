// Something that only some creatures leave, and seldom: a line of the table in Rares.cs (decision 0284).

namespace Game.Content;

/// <param name="Item">What it is, by name (Items.cs).</param>
/// <param name="OneIn">One time in how many it is left; and for certain once twice as many have fallen in vain.</param>
/// <param name="From">Whose it is, by name (Creatures.cs). They are counted together: what any slime may have comes as soon from five kinds of them as from one.</param>
public sealed record Rare(string Item, int OneIn, params string[] From)
{
    /// <summary>How far from the middle of the world it is left, in tiles, at the least: nearer than that they have it not, and are not counted. 0 for everywhere.</summary>
    public double Beyond { get; init; }
}
