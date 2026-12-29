// Sets of what is worn (decision 0138): pieces that belong together, and what all of them worn at once give. A piece names its set (ItemKind.Set). A new set is a line here. Data only; Game.Sim's Player does it.

namespace Game.Content;

public static class WornSets
{
    public static readonly WornSet[] All =
    [
        new("blossom", "The Blossom set", "Every ten seconds a heart comes back, and petals follow your steps", 3, 10, 10, true),
        // Plain metal (decision 0196): a little more armour, and nothing else. What is special is kept for armour that is found or won.
        new("copper", "Copper from head to foot", "2 more armour", 3) { Armour = 2 },
        new("bronze", "Bronze from head to foot", "3 more armour", 3) { Armour = 3 },
        new("iron", "Iron from head to foot", "4 more armour", 3) { Armour = 4 },
        new("steel", "Steel from head to foot", "5 more armour", 3) { Armour = 5 },
    ];

    /// <summary>The set of this name, or nothing if there is none.</summary>
    public static WornSet? Named(string name)
    {
        foreach (WornSet set in All)
            if (set.Name == name) return set;
        return null;
    }
}
