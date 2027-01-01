// The grounds of the island's coast (decisions 0160 and 0161; Tiles.cs is the hub): the sand of its shore, and the sea in the
// kinds a tile can be told as, from the shore out: shallows feet go into, the shelf, the deep, and three more, each darker,
// where the world ends. All lie open to the sky. Each kind of sea ranks under the one before it and under every ground
// of the land, so that sand and rock's own ground lie over the water, and the shallows over the shelf. The hidden beach keeps its own sand and sea (decision 0130), so that it
// is felt as itself.

namespace Game.Content;

public static partial class Tiles
{
    public const ushort ShoreSand = 267, SeaShallows = 268, SeaShelf = 269, SeaDeep = 270, SeaDusk = 271, SeaDark = 272, SeaNight = 273;

    /// <summary>The coast's own rock, pebbles that lie on sand, and the sand under that rock and in the caves that open through it (decision 0163).</summary>
    public const ushort SaltstoneWall = 274, ShorePebbles = 275, DriftSand = 276;

    /// <summary>A rock that stands in the shallows (decision 0163).</summary>
    public const ushort SeaRock = 277;

    /// <summary>A crag in the shallows, over two tiles, and a boulder on the strand's sand (decision 0164).</summary>
    public const ushort SeaCragWest = 278, SeaCragEast = 279, StrandBoulder = 280;

    /// <summary>True for a ground of the island's coast, its strand or any kind of its sea: under the whole sky, with no rock far overhead (the client's daylight goes by it).</summary>
    public static bool IsCoast(ushort ground) => ground is >= ShoreSand and <= SeaNight || IsColdShore(ground) || IsFireShore(ground);

    static TileKind[] IslandKinds() =>
    [
        new() { Id = ShoreSand, Name = "shore-sand", Title = "Sand", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = SeaShallows, Name = "sea-shallows", Title = "Shallows", Layer = TileLayer.Ground, Family = "sea", Wade = true, Sky = true, Rank = -1 },
        new() { Id = SeaShelf, Name = "sea-shelf", Title = "Sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -2 },
        new() { Id = SeaDeep, Name = "sea-deep", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -3 },
        new() { Id = SeaDusk, Name = "sea-dusk", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -4 },
        new() { Id = SeaDark, Name = "sea-dark", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -5 },
        new() { Id = SeaNight, Name = "sea-night", Title = "Deep sea", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = -6 },
        // The coast's own rock (decision 0163): the land's rock near the water, weathered pale by the sea, and what stands in the shallows off a shore with no beach. A stone pick breaks it as it
        // does mossrock. Sand lies under it, and on the floor of a cave that opens through it: the shore's own sand, under a roof (so not open to the sky; the look is the shore's).
        new() { Id = SaltstoneWall, Name = "saltstone-wall", Title = "Saltstone", Layer = TileLayer.Wall, Family = "stone", Under = "drift-sand", Blocks = true, Health = 300, Threshold = 60, Drops = "stone" },
        // Pebbles on sand: the meadow's own, with no grass at their foot, picked up as those are.
        new() { Id = ShorePebbles, Name = "shore-pebbles", Title = "Pebbles", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "stone" },
        new() { Id = DriftSand, Name = "drift-sand", Title = "Sand", Layer = TileLayer.Ground, Family = "earth", Rank = 6 },
        // A rock that stands in the shallows, wet at its foot, the sea breaking round it: one wades round it, a shot flies over it, a stone pick breaks it as it does any boulder.
        new() { Id = SeaRock, Name = "sea-rock", Title = "Rock", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        // A crag (decision 0164): a great rock with smaller ones against it, over two tiles, taken whole as a fallen log is. Too high for a shot to fly over.
        new() { Id = SeaCragWest, Name = "sea-crag-west", Title = "Crag", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 700, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4, Piece = 0 },
        new() { Id = SeaCragEast, Name = "sea-crag-east", Title = "Crag", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 700, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4, Piece = 1 },
        // A boulder on the strand's sand: the sea's rocks, dry.
        new() { Id = StrandBoulder, Name = "strand-boulder", Title = "Boulder", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
    ];
}
