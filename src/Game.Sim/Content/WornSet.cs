// One set of what is worn (decision 0138). The sets there are, are in WornSets.cs.

namespace Game.Content;

/// <summary>A set: what it is called, what is said of it, in how many pieces it is whole, how much health it gives back and how often, and whether petals spring up in its wearer's steps, which the client shows.</summary>
public sealed record WornSet(string Name, string Title, string Says, int Pieces, double Mends = 0, double MendsEvery = 0, bool Petals = false)
{
    /// <summary>How much armour it gives over that of its pieces (decision 0196).</summary>
    public int Armour { get; init; }
}
