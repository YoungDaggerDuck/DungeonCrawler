// Sets of what is worn (decision 0138): pieces that belong together, and what all of them worn at once give. A piece names its set (ItemKind.Set). A new set is a line here. Data only; Game.Sim's Player does it.

namespace Game.Content;

/// <summary>A set: what it is called, what is said of it, in how many pieces it is whole, how much health it gives back and how often, and whether petals spring up in its wearer's steps, which the client shows.</summary>
public sealed record WornSet(string Name, string Title, string Says, int Pieces, double Mends, double MendsEvery, bool Petals);

public static class WornSets
{
    public static readonly WornSet[] All =
    [
        new("blossom", "The Blossom set", "Every ten seconds a heart comes back, and petals follow your steps", 3, 10, 10, true),
    ];

    /// <summary>The set of this name, or nothing if there is none.</summary>
    public static WornSet? Named(string name)
    {
        foreach (WornSet set in All)
            if (set.Name == name) return set;
        return null;
    }
}
