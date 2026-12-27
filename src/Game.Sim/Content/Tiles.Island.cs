// The grounds of the island's coast (decisions 0160 and 0161; Tiles.cs is the hub): the sand of its shore, and the sea in the
// kinds a tile can be told as, from the shore out: shallows feet go into, the shelf, the deep, and three more, each darker,
// where the world ends. All lie open to the sky. Each kind of sea ranks under the one before it and under every ground
// of the land, so that sand and rock's own ground lie over the water, and the shallows over the shelf. The hidden beach keeps its own sand and sea (decision 0130), so that it
// is felt as itself.

namespace Game.Content;

public static partial class Tiles
{
    public const ushort ShoreSand = 268, SeaShallows = 269, SeaShelf = 270, SeaDeep = 271, SeaDusk = 272, SeaDark = 273, SeaNight = 274;

    /// <summary>True for a ground of the island's coast, its strand or any kind of its sea: under the whole sky, with no rock far overhead (the client's daylight goes by it).</summary>
    public static bool IsCoast(ushort ground) => ground is >= ShoreSand and <= SeaNight;

    static TileKind[] IslandKinds() =>
    [
        new() { Id = ShoreSand, Name = "shore-sand", Title = "Sand", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = SeaShallows, Name = "sea-shallows", Title = "Shallows", Layer = TileLayer.Ground, Family = "sea", Wade = true, Sky = true, Rank = -1 },
        new() { Id = SeaShelf, Name = "sea-shelf", Title = "Sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -2 },
        new() { Id = SeaDeep, Name = "sea-deep", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -3 },
        new() { Id = SeaDusk, Name = "sea-dusk", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -4 },
        new() { Id = SeaDark, Name = "sea-dark", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -5 },
        new() { Id = SeaNight, Name = "sea-night", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -6 },
    ];
}
