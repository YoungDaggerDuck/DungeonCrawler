// The far lands (milestone 30; Tiles.cs is the hub): what the ground and the rock are of in Whitefell, the snow land; in Reedmere, the marsh; and in the Underglow, the land of mushrooms. What grows and stands there is in the files named for each.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    const ushort FirstFar = LastProp + 1;

    /// <summary>Whitefell: snow, the ice of a pond, and pale grass with rime on it where the wind has laid it bare; rock with snow on its back, and ice, which is rock there.</summary>
    public const ushort Snow = FirstFar, PondIce = FirstFar + 1, FrozenEarth = FirstFar + 2, SnowRockWall = FirstFar + 3, IceWall = FirstFar + 4;

    /// <summary>Reedmere: the sedge of the marsh, wet peat, and water feet go into; banks of peat with sedge on them.</summary>
    public const ushort MarshGrass = FirstFar + 5, Peat = FirstFar + 6, BogWater = FirstFar + 7, PeatWall = FirstFar + 8;

    /// <summary>The Underglow: earth with pale threads all through it, and its rock.</summary>
    public const ushort Threadsoil = FirstFar + 9, GillrockWall = FirstFar + 10;

    /// <summary>What grows and stands in Whitefell: firs bowed under snow, old and young; rocks, a log (two tiles) and a stump with snow on them; ice in spikes; dead grass with rime on it, crocuses of two colours, and a sprig with berries.</summary>
    public const ushort FirstFarThing = FirstFar + 11, SnowFir = FirstFarThing, YoungSnowFir = FirstFarThing + 1, SnowBoulder = FirstFarThing + 2, IceSpikes = FirstFarThing + 3, SnowLog = FirstFarThing + 4, SnowStump = FirstFarThing + 5, RimeGrass = FirstFarThing + 6,
        Crocus = FirstFarThing + 7, BlueCrocus = FirstFarThing + 8, Frostberry = FirstFarThing + 9, SnowTree = FirstFarThing + 10, IceHole = FirstFarThing + 11, Igloo = FirstFarThing + 12, LoadedSled = FirstFarThing + 13, Snowman = FirstFarThing + 14;

    /// <summary>And in Reedmere: willows, drowned trees, a log and a stump, cattails, long grass, broad leaves, flowers of four sorts, and duckweed on the water.</summary>
    public const ushort Willow = FirstFarThing + 15, DrownedTree = FirstFarThing + 16, MarshLog = FirstFarThing + 17, MarshStump = FirstFarThing + 18, Cattails = FirstFarThing + 19, MarshTuft = FirstFarThing + 20, MarshDock = FirstFarThing + 21, Loosestrife = FirstFarThing + 22,
        BlueFlag = FirstFarThing + 23, MarshMarigold = FirstFarThing + 24, CottonGrass = FirstFarThing + 25, Duckweed = FirstFarThing + 26, MereLily = FirstFarThing + 27, Punt = FirstFarThing + 28;

    /// <summary>The last of what stands in the far lands.</summary>
    public const ushort LastFarThing = Punt;

    /// <summary>True for a ground of Whitefell, which has a cold day of its own.</summary>
    public static bool IsReedmere(ushort ground) => ground is MarshGrass or Peat or BogWater;

    /// <summary>True for a ground of Whitefell.</summary>
    public static bool IsWhitefell(ushort ground) => ground is Snow or PondIce or FrozenEarth;

    static TileKind[] FarKinds() =>
    [
        new() { Id = Snow, Name = "snow", Title = "Snow", Layer = TileLayer.Ground, Family = "earth", Rank = 9, Sky = true },
        new() { Id = PondIce, Name = "pond-ice", Title = "Ice", Layer = TileLayer.Ground, Family = "stone", Rank = 1, Sky = true },
        new() { Id = FrozenEarth, Name = "frozen-earth", Title = "Frozen earth", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = SnowRockWall, Name = "snow-rock-wall", Title = "Rock under snow", Layer = TileLayer.Wall, Family = "stone", Under = "snow", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
        new() { Id = IceWall, Name = "ice-wall", Title = "Ice", Layer = TileLayer.Wall, Family = "stone", Under = "pond-ice", Blocks = true, Health = 300, Threshold = 60, Drops = "stone" },

        new() { Id = MarshGrass, Name = "marsh-grass", Title = "Sedge", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = Peat, Name = "peat", Title = "Peat", Layer = TileLayer.Ground, Family = "earth", Rank = 5, Sky = true },
        new() { Id = BogWater, Name = "bog-water", Title = "Bog water", Layer = TileLayer.Ground, Family = "water", Wade = true, Sky = true },
        new() { Id = PeatWall, Name = "peat-wall", Title = "Peat bank", Layer = TileLayer.Wall, Family = "earth", Under = "peat", Blocks = true, Health = 150, Threshold = 1, Drops = "earth" },

        new() { Id = Threadsoil, Name = "threadsoil", Title = "Threadsoil", Layer = TileLayer.Ground, Family = "earth", Rank = 5 },
        new() { Id = GillrockWall, Name = "gillrock-wall", Title = "Gillrock", Layer = TileLayer.Wall, Family = "stone", Under = "threadsoil", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
    ];

    // What stands there, in the order of their numbers.
    static TileKind[] FarThings() =>
    [
        new() { Id = SnowFir, Name = "snow-fir", Title = "Fir", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 5, DropsUpTo = 7 },
        new() { Id = YoungSnowFir, Name = "young-snow-fir", Title = "Young fir", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth / 2, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 2, DropsUpTo = 3 },
        new() { Id = SnowBoulder, Name = "snow-boulder", Title = "Boulder", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = IceSpikes, Name = "ice-spikes", Title = "Ice", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 200, Threshold = 20, Drops = "stone", Light = new LightKind(2.2, new Rgba(70, 120, 170)) },
        new() { Id = SnowLog, Name = "snow-log", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 200, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = SnowStump, Name = "snow-stump", Title = "Stump", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "pine-wood" },
        new() { Id = RimeGrass, Name = "rime-grass", Title = "Frosted grass", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Crocus, Name = "crocus", Title = "Crocuses", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2 },
        new() { Id = BlueCrocus, Name = "blue-crocus", Title = "Blue crocuses", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2 },
        new() { Id = Frostberry, Name = "frostberry", Title = "Frostberries", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = SnowTree, Name = "snow-tree", Title = "Bare tree", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6 },
        new() { Id = IceHole, Name = "ice-hole", Title = "Hole in the ice", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Flat = true, Health = 0 },
        new() { Id = Igloo, Name = "igloo", Title = "Snow house", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Deep = 2, Health = 0, Light = new LightKind(3.4, new Rgba(190, 120, 60)) },
        new() { Id = LoadedSled, Name = "loaded-sled", Title = "Sled", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 200, Drops = "pine-wood" },
        new() { Id = Snowman, Name = "snowman", Title = "Snowman", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 120 },
        new() { Id = Willow, Name = "willow", Title = "Willow", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 5, DropsUpTo = 7 },
        new() { Id = DrownedTree, Name = "drowned-tree", Title = "Dead tree", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 3, DropsUpTo = 5 },
        new() { Id = MarshLog, Name = "marsh-log", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = MarshStump, Name = "marsh-stump", Title = "Stump", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood" },
        new() { Id = Cattails, Name = "cattails", Title = "Cattails", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = MarshTuft, Name = "marsh-tuft", Title = "Marsh grass", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = MarshDock, Name = "marsh-dock", Title = "Dock", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Loosestrife, Name = "loosestrife", Title = "Loosestrife", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2 },
        new() { Id = BlueFlag, Name = "blue-flag", Title = "Blue flag", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2 },
        new() { Id = MarshMarigold, Name = "marsh-marigold", Title = "Marsh marigold", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2 },
        new() { Id = CottonGrass, Name = "cotton-grass", Title = "Cotton grass", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Duckweed, Name = "duckweed", Title = "Duckweed", Layer = TileLayer.Object, Family = "leaf", Flat = true, Health = 0 },
        new() { Id = MereLily, Name = "mere-lily", Title = "Water lily", Layer = TileLayer.Object, Family = "leaf", Flat = true, Health = 0 },
        new() { Id = Punt, Name = "punt", Title = "Punt", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 0, Light = new LightKind(3.0, new Rgba(210, 160, 80)) },
    ];
}
