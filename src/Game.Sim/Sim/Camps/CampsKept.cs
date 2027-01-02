// What is kept of the camps in a save (Camps.cs; decisions 0216 and 0258).

namespace Game.Sim;

public sealed record CampsKept(bool Begun, IReadOnlyList<Camp> All, IReadOnlyList<(double At, Content.CampFolk Folk, bool Ashore)> Settles, Freed? Freed, int Seized)
{
    public static readonly CampsKept None = new(false, [], [], null, 0);

    /// <summary>How many captains have fallen who did not have their crossbow with them (decision 0247).</summary>
    public int Captains { get; init; }
}
