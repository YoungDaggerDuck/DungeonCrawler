// What the sites have under way, for a save (Sites.cs; decision 0213): the bath somebody sits in; fire poppies that have been brushed and are about to spit, each with the tick it does; and how stirred up the bees are, in seconds until they have forgotten.

namespace Game.Sim;

public sealed record SitesKept(SiteBath? Bath, IReadOnlyList<(int X, int Y, long At)> Fuses, double Stirred)
{
    /// <summary>What has been thrown into the springs.</summary>
    public IReadOnlyList<SiteSteep> Steeps { get; init; } = [];

    public static readonly SitesKept None = new(null, [], 0);

    public bool IsNone => Bath == null && Fuses.Count == 0 && Stirred <= 0 && Steeps.Count == 0;
}
