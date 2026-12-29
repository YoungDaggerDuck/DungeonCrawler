// The beds one sleeps in at home, and one to take along (decision 0209; the owner, 29 December 2026, of six he was shown: all six), in the order of their tiles and of their items: over how many tiles each lies, what it takes, and where it is made. The two made by hand are the first there are. The numbers are proposed, the owner's to judge.

namespace Game.Content;

/// <summary>One of them. `Wide`: two tiles, or one for what is rolled up and carried; each is two deep.</summary>
public sealed record BedKind(string Name, string Title, int Wide, (string Item, int Count)[] Needs, string Station);

public static class Beds
{
    public static readonly BedKind[] All =
    [
        new("moss-bed", "Moss bed", 2, [("wood", 8), ("moss", 6)], ""),
        new("straw-bed", "Straw bed", 2, [("palm-wood", 10), ("moss", 4)], "workbench"),
        new("patchwork-bed", "Patchwork bed", 2, [("wood", 16), ("moss", 12)], "workbench"),
        new("log-bed", "Log bed", 2, [("pine-wood", 16), ("moss", 8)], "workbench"),
        new("iron-bed", "Iron bed", 2, [("iron-bar", 8), ("moss", 12)], "anvil"),
        new("bedroll", "Bedroll", 1, [("wood", 2), ("moss", 10)], ""),
    ];
}
