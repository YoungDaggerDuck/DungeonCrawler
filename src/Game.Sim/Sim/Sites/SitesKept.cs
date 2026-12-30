// What the sites have under way, for a save (Sites.cs; decision 0213): the bath somebody sits in; fire poppies that have been brushed and are about to spit, each with the tick it does; and how stirred up the bees are, in seconds until they have forgotten.

namespace Game.Sim;

public sealed record SitesKept(SiteBath? Bath, IReadOnlyList<(int X, int Y, long At)> Fuses, double Stirred)
{
    /// <summary>What has been thrown into the springs.</summary>
    public IReadOnlyList<SiteSteep> Steeps { get; init; } = [];

    /// <summary>How many caps one has been thrown by without a foot on the ground between, and for how long they have been down since the last.</summary>
    public int Bounces { get; init; }
    public double LandedFor { get; init; } = 99;

    /// <summary>The stones in the water that have been stepped on and are not up again (decision 0230).</summary>
    public IReadOnlyList<SiteStep> Stepped { get; init; } = [];

    /// <summary>The roofs that have lost some of what holds them up, and the stones on their way down (decision 0231).</summary>
    public IReadOnlyList<SiteRoof> Roofs { get; init; } = [];
    public IReadOnlyList<SiteStone> Falling { get; init; } = [];

    /// <summary>The bees that have come along with the player (decision 0233).</summary>
    public SiteSwarm? Swarm { get; init; }

    /// <summary>The great bells that still hum (decision 0234).</summary>
    public IReadOnlyList<SiteBell> Bells { get; init; } = [];

    public static readonly SitesKept None = new(null, [], 0);

    public bool IsNone => Bath == null && Fuses.Count == 0 && Stirred <= 0 && Steeps.Count == 0 && Bounces == 0 && Stepped.Count == 0 && Roofs.Count == 0 && Falling.Count == 0 && Swarm == null && Bells.Count == 0;
}
