// What is kept of the raven camps in a save (Camps.cs; decision 0216).

namespace Game.Sim;

public sealed record CampsKept(bool Begun, IReadOnlyList<Camp> All, IReadOnlyList<double> Settles, Freed? Freed, int Seized)
{
    public static readonly CampsKept None = new(false, [], [], null, 0);

    /// <summary>How many captains have fallen who did not have their crossbow with them (decision 0247).</summary>
    public int Captains { get; init; }
}
