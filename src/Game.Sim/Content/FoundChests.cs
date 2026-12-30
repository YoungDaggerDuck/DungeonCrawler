// The chests one finds out in the lands (decision 0212; the owner, 29 December 2026: "more chests around these with eg accessories and other stuff (think of terraria many accessories and natural chests)"). Each is one of the chests for a home (HomeChests.cs) that nobody has
// opened: what is in it is drawn from its hoard as its lid goes up for the first time, and once it is empty it can be dug up and taken home. A tile of one says by its state which line of this table it is (Tiles.SealOf), so that one look can hold different things in different
// places. Lines are only ever added at the end.

namespace Game.Content;

/// <summary>`Name` is the line's own; `Chest` the look of it (HomeChests); `Hoard` what is in it; `Lock` what keeps it shut.</summary>
public sealed record FoundChest(string Name, string Chest, string Hoard, ChestLock Lock = ChestLock.None)
{
    /// <summary>The line it looks like, by name, if it has no look of its own; "" for one that has.</summary>
    public string Looks { get; init; } = "";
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
        // What the watchers stand round (decision 0219).
        new("watchers", "deep", "watchers-chest") { Looks = "deep" },
        // From the bottom of the blind lake, by a line (decision 0221).
        new("lake", "deep", "lake-chest") { Looks = "deep" },
        // What a torn map tells of (decision 0236).
        new("buried", "strong", "buried-chest") { Looks = "strongbox" },
        // Where the rails of the old mine end (decision 0238).
        new("mine", "oak", "mine-chest") { Looks = "cave" },
    ];

    public const int MoonByDay = 6, MoonByNight = 7;

    /// <summary>Which line's look a line has: its own, or another's.</summary>
    public static int LookOf(int line) => All[line].Looks is { Length: > 0 } other ? Of(other) : line;

    /// <summary>Which line has this name; -1 for none.</summary>
    public static int Of(string name) => Array.FindIndex(All, c => c.Name == name);
}
