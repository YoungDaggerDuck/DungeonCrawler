// The table of hoards (decision 0168; the owner, 27 December 2026: "Chests should be interesting and generally not just gold! E.g., like terraria!", "Not everything has to have a unique 'item' so to speak! But love that some do!", and of the chests: "they also should contain maybe a few ores, some good, etc.! And also some currency"). A chest holds one thing
// nothing else gives, and beside it some ore, something to eat, what is of use on the way, and coins, in that order in its slots (decision 0169); what the sea has brought gives plain wood and iron, or parts to make something of. The numbers are starting numbers, the owner's to judge by feel.

namespace Game.Content;

public static class Hoards
{
    /// <summary>What one chest of the shore holds one of.</summary>
    static readonly string[] treasures = ["captains-hat", "cutlass", "pirates-gun", "harpoon", "captains-compass", "jelly-jar", "gull-whistle", "crab-claw", "sea-chart"];

    // The ores are the first two of the rock round home (the plan's; nothing melts them yet, and whoever trades buys them).
    static readonly HoardShare ores = new(1, new("copper-ore", 3, 6), new("tin-ore", 3, 5));

    static readonly HoardShare food = new(1, new("ship-biscuit", 2, 4, 4), new("cheese", 1, 2, 2), new("plum-jug", 1, 2, 2), new("red-pepper", 1, 2, 1));

    /// <summary>And two of these.</summary>
    static readonly HoardShare useful = new(2,
        new("torch", 6, 12, 4), new("salve", 2, 3, 4), new("tonic", 1, 2, 2), new("night-drops", 1, 2, 2), new("bullets", 6, 12, 3), new("pearl", 1, 2, 3), new("old-iron", 2, 4, 3), new("ember", 2, 4, 2),
        new("float-green", 1, 2), new("float-amber", 1, 2), new("float-blue", 1, 2));

    public static readonly Hoard[] All =
    [
        new() { Name = "sea-chest", Sure = [new("coin", 6, 14)], Some = [ores, food, useful], Treasures = treasures },
        // What the captain buried: their own things first, silver, and a pearl of the violet clam.
        new() { Name = "captains-chest", Sure = [new("moon-pearl", 1), new("pearl", 2, 3), new("silver-ore", 2, 4), new("coin", 20, 34)], Some = [ores, food, useful], Treasures = treasures, First = ["captains-hat", "cutlass", "pirates-gun"] },
        new()
        {
            Name = "cask", Sure = [new("wood", 1, 2)],
            Some =
            [
                new(2, new("ship-biscuit", 2, 3, 4), new("cheese", 1, 2, 3), new("plum-jug", 1, 2, 3), new("red-pepper", 1, 2, 2), new("torch", 3, 6, 3), new("bullets", 4, 8, 2), new("salve", 1, 1, 2), new("night-drops", 1), new("gel", 3, 5), new("old-iron", 1, 2)),
            ],
        },
        // A round stone out of deeprock (decision 0182): a gem of one colour or another, and now and then nothing but a few splinters of crystal.
        new() { Name = "round-stone", Some = [new(1, new("rose-gem", 1, 2, 4), new("violet-gem", 1, 2, 4), new("aqua-gem", 1, 2, 4), new("gold-gem", 1, 2, 3), new("rose-crystal", 1, 3, 1), new("violet-crystal", 1, 3, 1), new("aqua-crystal", 1, 3, 1))] },
        // What somebody left behind at an oasis (decision 0129).
        new() { Name = "camp-chest", Sure = [new("torch", 6), new("mushroom", 3), new("bloom", 4), new("coin", 3, 8)] },
        new() { Name = "driftwood", Sure = [new("driftwood", 3, 5)] },
        new() { Name = "great-shell", Sure = [new("shell-horn", 1)] },
        new() { Name = "net", Sure = [new("float-green", 1, 2), new("float-amber", 1), new("float-blue", 1)] },
        new() { Name = "anchor", Sure = [new("old-iron", 5, 7), new("wood", 2, 3)] },
        new() { Name = "old-boat", Sure = [new("wood", 7, 11), new("old-iron", 2, 4)] },
    ];

    static readonly Dictionary<string, Hoard> byName = All.ToDictionary(h => h.Name);

    public static Hoard? Named(string name) => byName.GetValueOrDefault(name);

    static readonly HashSet<ushort> dealt = [.. All.SelectMany(h => h.Treasures).Select(t => Items.Named(t)!.Id)];

    /// <summary>True for one of the things that chests alone give.</summary>
    public static bool IsTreasure(ushort item) => dealt.Contains(item);
}
