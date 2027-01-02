// An island out at sea, off the great one (decision 0272; the owner, 31 December 2026: "Maybe have some more unique "lands" on islands. One being like its own unique ruin land biome, one being more tropical, one being more lava island etc. And some
// are more chill as main land."): one land of its own, all of it. Numbers and names only; Game.Gen's Island finds it a place in the sea (Island.Isles.cs).

namespace Game.Content;

public sealed record IsleShape
{
    /// <summary>The land it is, by name: a biome of the zone with rock.</summary>
    public required string Biome { get; init; }

    /// <summary>About how many tiles across it is, shore to shore, and how many of its kind a world has.</summary>
    public required int Across { get; init; }
    public int Count { get; init; } = 1;

    /// <summary>At the least so many tiles of sea lie between it and the great island, and between it and any other.</summary>
    public int Off { get; init; } = 150;

    /// <summary>The biome of its beach, by name, in place of the great island's: another sand, with other things on it. "" for that.</summary>
    public string Strand { get; init; } = "";

    /// <summary>The biome of its shallows, by name, in place of the great island's: the same water with other things in it. "" for that.</summary>
    public string Shallows { get; init; } = "";

    /// <summary>How broad its beach is, in tiles, some places more and some less; 0 for none: its rock and its ground go down to the water.</summary>
    public double Beach { get; init; } = 7;
}
