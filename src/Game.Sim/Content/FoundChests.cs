// The chests one finds out in the lands (decision 0212; the owner, 29 December 2026: "more chests around these with eg accessories and other stuff (think of terraria many accessories and natural chests)"). Each is one of the chests for a home (HomeChests.cs) that nobody has
// opened: what is in it is drawn from its hoard as its lid goes up for the first time, and once it is empty it can be dug up and taken home. A tile of one says by its state which line of this table it is (Tiles.SealOf), so that one look can hold different things in different
// places. Lines are only ever added at the end.

namespace Game.Content;

/// <summary>`Name` is the line's own; `Chest` the look of it (HomeChests); `Hoard` what is in it; `Lock` what keeps it shut.</summary>
public sealed record FoundChest(string Name, string Chest, string Hoard, ChestLock Lock = ChestLock.None)
{
    /// <summary>The line it looks like, by name, if it has no look of its own; "" for one that has.</summary>
    public string Looks { get; init; } = "";

    /// <summary>What opens it, if it has a lock; and what is said to whoever has none: whose it is, and so where the key is.</summary>
    public string Key { get; init; } = "raven-key";
    public string Holds { get; init; } = "It is locked. Their captain has the key";
}

public static class FoundChests
{
    public static readonly FoundChest[] All =
    [
        new("cave", "oak", "cave-chest"),
        new("mossy", "mossy", "mossy-chest"),
        new("ember", "ember", "ember-chest"),
        new("deep", "deep", "deep-chest"),
        new("golden", "golden", "golden-chest"),
        new("strongbox", "strong", "strongbox", ChestLock.Key),
        // The moon's, by day and by night: as the hour comes one becomes the other (Chests.Found.cs).
        new("moon-day", "moon", "moon-chest", ChestLock.Night),
        new("moon-night", "moon", "moon-chest"),
        new("restless", "restless", "restless-chest"),
        // What stands in a raven camp that has been there a while (decision 0216): any oak chest, to look at.
        new("raven", "oak", "raven-chest") { Looks = "cave" },
        // What a slime had for supper (decision 0218).
        new("gulp", "mossy", "gulp-chest") { Looks = "mossy" },
        // From the bottom of the blind lake, by a line (decision 0221).
        new("lake", "deep", "lake-chest") { Looks = "deep" },
        // What a torn map tells of (decision 0236).
        new("buried", "strong", "buried-chest") { Looks = "strongbox" },
        // Where the rails of the old mine end (decision 0238).
        new("mine", "oak", "mine-chest") { Looks = "cave" },
        // In a goblin camp (decision 0258): until there is a chief anybody may open it, and then nobody without the key it has about it.
        new("goblin", "goblin", "goblin-chest"),
        new("goblin-hoard", "goblin", "goblin-hoard", ChestLock.Key) { Key = "goblin-key", Holds = "It is locked. Their chief has the key" },
        // Of the far lands, one to each (milestone 30): what its people had their chests of.
        new("whitefell", "frosted", "whitefell-chest"),
        new("reedmere", "reed", "reedmere-chest"),
        new("underglow", "mushroom", "underglow-chest"),
        new("isle-of-fire", "cinder", "fire-chest"),
        new("isle-of-ruins", "marble", "ruins-chest"),
        new("palm-isle", "bamboo", "palms-chest"),
        new("quiet-isle", "painted", "quiet-chest"),
    ];

    public const int MoonByDay = 6, MoonByNight = 7;

    /// <summary>Which line's look a line has: its own, or another's.</summary>
    public static int LookOf(int line) => All[line].Looks is { Length: > 0 } other ? Of(other) : line;

    /// <summary>Which picture a line has among those of chests nobody has opened (HomeDrawings.ChestsSealed): they are drawn for the lines with a look of their own, one after another.</summary>
    public static int PictureOf(int line)
    {
        int look = LookOf(line), before = 0;
        for (int k = 0; k < look; k++)
            if (All[k].Looks.Length == 0) before++;
        return before;
    }

    /// <summary>Which line has this name; -1 for none.</summary>
    public static int Of(string name) => Array.FindIndex(All, c => c.Name == name);
}
