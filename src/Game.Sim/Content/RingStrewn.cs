// What is strewn over a band of a ringed place (decision 0070; RingedRule.cs): a letter that lays the band's own ground
// with an object on it, strewn over the tiles of one band, one tile in so many or a count, no two nearer than so much.
// Data only; Game.Gen's Forms/Ringed.cs strews it, and never so that what blocks cuts the walk from the door.

namespace Game.Content;

public sealed record RingStrewn
{
    /// <summary>What is strewn: a letter that lays its band's ground, with an object.</summary>
    public required char Letter { get; init; }

    /// <summary>On the tiles of the band of this letter.</summary>
    public required char On { get; init; }

    /// <summary>One such tile in so many; 0 for a count instead.</summary>
    public int OneIn { get; init; }

    /// <summary>A count drawn from Least to Most (with OneIn 0).</summary>
    public int Least { get; init; }

    /// <summary>With a count, its most; with OneIn, the most of them, or 0 for no bound.</summary>
    public int Most { get; init; }

    /// <summary>No two of them nearer than this, across or down; 0 or 1 for no bound.</summary>
    public int Apart { get; init; }
}
