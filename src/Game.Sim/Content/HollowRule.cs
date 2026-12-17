// A biome's hollows (decision 0053): open rooms of the cave that the plots of its zone plan, as the plan lays out the
// first area's chambers, joined to each other and to the plot's neighbours by passages. How many a plot whose middle
// is in the biome has, how large (a radius in tiles), and how many are floored with the biome's patch. Data only;
// Game.Gen's Plot reads it.

namespace Game.Content;

public sealed record HollowRule
{
    /// <summary>How many to a plot.</summary>
    public int Count { get; init; }

    /// <summary>The smallest and largest radius, in tiles.</summary>
    public int Smallest { get; init; } = 3;
    public int Largest { get; init; } = 6;

    /// <summary>One in so many is floored with the biome's patch; 0 for none.</summary>
    public int PatchOneIn { get; init; }
}
