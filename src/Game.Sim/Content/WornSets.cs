// Sets of what is worn (decision 0138): pieces that belong together, and what all of them worn at once give. A piece names its set (ItemKind.Set). A new set is a line here. Data only; Game.Sim's Player does it.

namespace Game.Content;

public static class WornSets
{
    public static readonly WornSet[] All =
    [
        new("blossom", "The Blossom set", "Every ten seconds a heart comes back, and petals follow your steps", 3, 10, 10, true),
        // The two of the first metals (decision 0196).
        new("miner", "The Miner's set", "You dig a quarter faster, and ore comes in larger handfuls", 3) { DigsFaster = 0.25, Ore = 1 },
        new("guard", "The Guard's set", "The first blow of a fight glances off you", 3) { Glances = true },
    ];

    /// <summary>The set of this name, or nothing if there is none.</summary>
    public static WornSet? Named(string name)
    {
        foreach (WornSet set in All)
            if (set.Name == name) return set;
        return null;
    }
}
