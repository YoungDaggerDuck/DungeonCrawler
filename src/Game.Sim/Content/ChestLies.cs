// Where chests lie about in the caves of a land (decision 0212): a line for each biome that has some, by name: how many of a hundred squares of its caves have one, if there is room (Game.Gen's Caches.cs), and which, by the names of FoundChests, each with its share. How many and which are the
// owner's to judge: "One in fifty golden", and now and then one with a catch.

namespace Game.Content;

public sealed record ChestLies(string Biome, int In, (string Chest, int Share)[] Of)
{
    /// <summary>The game's own.</summary>
    public static readonly ChestLies[] All =
    [
        new("hollows", 30, [("cave", 100)]),
        new("mossdeep", 32, [("cave", 44), ("mossy", 43), ("moon-day", 7), ("restless", 4), ("golden", 2)]),
        new("cinderways", 32, [("cave", 36), ("ember", 51), ("moon-day", 7), ("restless", 4), ("golden", 2)]),
    ];
}
