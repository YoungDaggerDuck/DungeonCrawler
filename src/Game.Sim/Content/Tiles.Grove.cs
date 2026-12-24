// The tiles of the Blushgrove (milestone 20, decision 0137): the place the owner asked to be "so insanely cozy", drawn whole in tools/mockups/blushgrove.py. Its grass, whose state says how many petals lie on it; its brook and pond, its hot
// spring, the bridge and the stepping stones; what lies on the ground, a picture to a tile, which is a layer over it as a floor is; the old man's house, its walls and its floors; what stands there; and what one can use, each a kind of its own.
// Whatever one lights is two kinds, dark and alight, so that what was done for good is written in the tiles. What moves is unseen as a tile: the client draws it (Rendering/Scene.Grove.cs). Tiles.cs is the hub; Structures.Blushgrove.cs lays them.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort GroveGrass = 194, GroveDarkGrass = 195, GroveWater = 196, GroveSpring = 197, GroveBridge = 198, GroveStep = 199, GroveRoom = 200, GroveWall = 201;

    /// <summary>What lies on the ground, each tile a picture by its state: stones to step on (more than one kind can count), the banks of the waters, the floors of the house, the mats under the old cherry.</summary>
    public const ushort GrovePath1 = 202, GrovePath2 = 203, GroveBank = 204, GroveBoards = 205, GroveMats = 206;

    /// <summary>What stands there, by its state: what stops feet, what does not, the other tiles of a broad thing, and the great stones.</summary>
    public const ushort GroveThing = 207, GroveBit = 208, GroveSide = 209, GroveBoulder = 210, GroveBush = 211;

    // What one can use.
    public const ushort GroveLantern = 212, GroveLanternLit = 213, GrovePole = 214, GrovePoleLit = 215, GroveAltar = 216, GroveAltarLit = 217, GroveTea = 218, GroveTeaPicked = 219, GroveBell = 220, GroveHearth = 221, GroveStove = 222,
        GroveBedLamp = 223, GroveCrock = 224, GroveSpout = 225, GroveChest = 226, GroveChestOpen = 227, OldCherry = 228, OldCherryAwake = 229;

    static TileKind GroveObject(ushort id, string name, string title, string family, bool blocks = true, LightKind? light = null, bool fire = false) => new()
    {
        Id = id, Name = name, Title = title, Layer = TileLayer.Object, Family = family, Blocks = blocks, Low = blocks, Light = light, Fire = fire,
    };

    static TileKind GroveLaid(ushort id, string name, string title, string family) => new() { Id = id, Name = name, Title = title, Layer = TileLayer.Floor, Family = family };

    static TileKind[] GroveKinds() =>
    [
        new() { Id = GroveGrass, Name = "grove-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 8 },
        new() { Id = GroveDarkGrass, Name = "grove-dark-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 7 },
        new() { Id = GroveWater, Name = "grove-water", Title = "Koi pond", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true, Rank = 3 },
        new() { Id = GroveSpring, Name = "grove-spring", Title = "Hot spring", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true, Rank = 3 },
        new() { Id = GroveBridge, Name = "grove-bridge", Title = "Bridge", Layer = TileLayer.Ground, Family = "wood", Sky = true, Rank = 3 },
        new() { Id = GroveStep, Name = "grove-step", Title = "Stepping stone", Layer = TileLayer.Ground, Family = "stone", Sky = true, Rank = 3 },
        new() { Id = GroveRoom, Name = "grove-room", Title = "Floor", Layer = TileLayer.Ground, Family = "wood", Sky = true, Rank = 5 },
        new() { Id = GroveWall, Name = "grove-wall", Title = "Cedar wall", Layer = TileLayer.Wall, Family = "wood", Blocks = true, Built = true },
        GroveLaid(GrovePath1, "grove-path-1", "Stepping stones", "stone"),
        GroveLaid(GrovePath2, "grove-path-2", "Stepping stones", "stone"),
        GroveLaid(GroveBank, "grove-bank", "Bank", "grass"),
        GroveLaid(GroveBoards, "grove-boards", "Floor", "wood"),
        GroveLaid(GroveMats, "grove-mats", "Mats", "grass"),
        GroveObject(GroveThing, "grove-thing", "Blushgrove", "wood"),
        GroveObject(GroveBit, "grove-bit", "Blushgrove", "leaf", blocks: false),
        GroveObject(GroveSide, "grove-side", "Blushgrove", "wood") with { Unseen = true },
        GroveObject(GroveBoulder, "grove-boulder", "Rock", "stone"),
        new() { Id = GroveBush, Name = "grove-bush", Title = "Bush", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 100, Threshold = TreeThreshold, Drops = "wood" },
        GroveObject(GroveLantern, "grove-lantern", "Stone lantern", "stone"),
        GroveObject(GroveLanternLit, "grove-lantern-lit", "Stone lantern", "stone", light: new LightKind(5.0, new Rgba(255, 180, 102), Flicker: 0.05)),
        GroveObject(GrovePole, "grove-pole", "Paper lanterns", "wood"),
        GroveObject(GrovePoleLit, "grove-pole-lit", "Paper lanterns", "wood"),
        GroveObject(GroveAltar, "grove-altar", "Altar", "stone"),
        GroveObject(GroveAltarLit, "grove-altar-lit", "Altar", "stone", light: new LightKind(6.2, new Rgba(255, 190, 104), Flicker: 0.08), fire: true),
        new() { Id = GroveTea, Name = "grove-tea", Title = "Tea", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true },
        new() { Id = GroveTeaPicked, Name = "grove-tea-picked", Title = "Tea, picked", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true },
        GroveObject(GroveBell, "grove-bell", "Bellflower", "leaf") with { Unseen = true },
        GroveObject(GroveHearth, "grove-hearth", "Hearth", "stone", light: new LightKind(9, new Rgba(255, 184, 108), Flicker: 0.07), fire: true) with { Unseen = true },
        GroveObject(GroveStove, "grove-stove", "Stove", "stone", light: new LightKind(5, new Rgba(255, 172, 96), Flicker: 0.07), fire: true) with { Unseen = true },
        GroveObject(GroveBedLamp, "grove-bed-lamp", "Paper lamp", "wood", light: new LightKind(5.4, new Rgba(255, 208, 134))),
        GroveObject(GroveCrock, "grove-crock", "Crock of crumbs", "clay"),
        GroveObject(GroveSpout, "grove-spout", "Bamboo", "wood") with { Unseen = true },
        GroveObject(GroveChest, "grove-chest", "Lacquered chest", "wood") with { Unseen = true },
        GroveObject(GroveChestOpen, "grove-chest-open", "Lacquered chest", "wood") with { Unseen = true },
        GroveObject(OldCherry, "old-cherry", "The old cherry", "bough") with { Unseen = true },
        GroveObject(OldCherryAwake, "old-cherry-awake", "The old cherry", "bough", light: new LightKind(9.5, new Rgba(255, 150, 190))) with { Unseen = true },
    ];

    /// <summary>True for ground of the Blushgrove that lies under its open sky, by day and of an evening (Sim/Blushgrove/Blushgrove.Hours.cs says which it is).</summary>
    public static bool IsGroveGround(ushort ground) => ground is >= GroveGrass and <= GroveRoom;

    /// <summary>True for what stands there and has its picture by its state.</summary>
    public static bool IsGroveObject(ushort kind) => kind is >= GroveThing and <= OldCherryAwake;

    /// <summary>True for what is laid over the ground there, a picture to a tile by its state.</summary>
    public static bool IsGroveLaid(ushort floor) => floor is >= GrovePath1 and <= GroveMats;
}
