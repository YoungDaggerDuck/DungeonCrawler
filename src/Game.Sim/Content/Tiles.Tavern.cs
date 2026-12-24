// The tiles of Amberhollow and its tavern, the Sleepy Mole (milestone 21, decision 0140; the owner, 24 December 2026: "Super engaging, nice, amazing and cozy place! Social and alive with NPCs"), drawn whole in tools/mockups/tavern.py. Its grass, whose
// state says how many leaves lie on it; trodden earth; the stones of its court and the floors of the house, a picture to a tile, laid over the ground as floors are; the walls; what stands there; and what moves or shines, unseen as a tile, for the
// client draws it (Rendering/Scene.Tavern.cs). A floor of the house has its picture by the ground's state and its own together, for there are more than one of them can tell apart. Tiles.cs is the hub; Structures.Amberhollow.cs lays them.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort TavernGrass = 230, TavernEarth = 231, TavernRoom = 232, TavernWall1 = 233, TavernWall2 = 234;

    /// <summary>What is laid on the ground: the stones of the court and the way (more than one kind can count), and the floors of the house.</summary>
    public const ushort TavernPath1 = 235, TavernPath2 = 236, TavernBoards = 237;

    /// <summary>What stands there, by its state: what stops feet, what does not, what has a candle on it, a stand of candles, and the other tiles of a broad thing.</summary>
    public const ushort TavernThing = 238, TavernBit = 239, TavernCandle = 240, TavernBright = 241, TavernSide = 242;

    public const ushort AmberTree = 243, TavernBush = 244;

    // What moves, shines or can be used.
    public const ushort TavernHearth = 245, TavernMole = 246, TavernStove = 247, TavernTub = 248, TavernLute = 249, TavernBed = 250, TavernFire = 251, TavernDonkey = 252, TavernSign = 253, TavernMaple = 254, TavernStall = 255, TavernLamp = 256, TavernLampLit = 257;

    /// <summary>The one table in the dark end of the hall, whose candle burns blue.</summary>
    public const ushort TavernCold = 258;

    static TileKind[] TavernKinds() =>
    [
        new() { Id = TavernGrass, Name = "tavern-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 8 },
        new() { Id = TavernEarth, Name = "tavern-earth", Title = "Earth", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = TavernRoom, Name = "tavern-room", Title = "Floor", Layer = TileLayer.Ground, Family = "wood", Sky = true, Rank = 5 },
        new() { Id = TavernWall1, Name = "tavern-wall-1", Title = "Timbered wall", Layer = TileLayer.Wall, Family = "wood", Blocks = true, Built = true },
        new() { Id = TavernWall2, Name = "tavern-wall-2", Title = "Timbered wall", Layer = TileLayer.Wall, Family = "wood", Blocks = true, Built = true },
        GroveLaid(TavernPath1, "tavern-path", "Paving", "stone"),
        GroveLaid(TavernPath2, "tavern-path-2", "Paving", "stone"),
        GroveLaid(TavernBoards, "tavern-boards", "Floor", "wood"),
        GroveObject(TavernThing, "tavern-thing", "The Sleepy Mole", "wood"),
        GroveObject(TavernBit, "tavern-bit", "The Sleepy Mole", "wood", blocks: false),
        GroveObject(TavernCandle, "tavern-candle", "The Sleepy Mole", "wood", light: new LightKind(3.8, new Rgba(255, 192, 112), Flicker: 0.06)),
        GroveObject(TavernBright, "tavern-bright", "Candles", "stone", light: new LightKind(5.2, new Rgba(255, 192, 112), Flicker: 0.05)),
        GroveObject(TavernSide, "tavern-side", "The Sleepy Mole", "wood") with { Unseen = true },
        new() { Id = AmberTree, Name = "amber-tree", Title = "Amber tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6, Leaves = "tree-stump" },
        new() { Id = TavernBush, Name = "tavern-bush", Title = "Bush", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 100, Threshold = TreeThreshold, Drops = "wood" },
        GroveObject(TavernHearth, "tavern-hearth", "The great hearth", "stone", light: new LightKind(11, new Rgba(255, 178, 100), Flicker: 0.07), fire: true) with { Unseen = true },
        GroveObject(TavernMole, "tavern-mole", "The Sleepy Mole", "wood") with { Unseen = true },
        GroveObject(TavernStove, "tavern-stove", "Stove", "stone", light: new LightKind(4.6, new Rgba(255, 170, 96), Flicker: 0.07), fire: true) with { Unseen = true },
        GroveObject(TavernTub, "tavern-tub", "Tub", "wood") with { Unseen = true },
        GroveObject(TavernLute, "tavern-lute", "A lute", "wood") with { Unseen = true },
        GroveObject(TavernBed, "tavern-bed", "Bed", "wood") with { Unseen = true },
        GroveObject(TavernFire, "tavern-fire", "The fire in the yard", "stone", light: new LightKind(8, new Rgba(255, 172, 92), Flicker: 0.08), fire: true) with { Unseen = true },
        GroveObject(TavernDonkey, "tavern-donkey", "Donkey", "leaf") with { Unseen = true },
        GroveObject(TavernSign, "tavern-sign", "The Sleepy Mole", "wood") with { Unseen = true },
        GroveObject(TavernMaple, "tavern-maple", "The old maple", "bough") with { Unseen = true },
        GroveObject(TavernStall, "tavern-stall", "Stall", "wood") with { Unseen = true },
        GroveObject(TavernLamp, "tavern-lamp", "Lamp", "wood"),
        GroveObject(TavernLampLit, "tavern-lamp-lit", "Lamp", "wood", light: new LightKind(5.6, new Rgba(255, 192, 112), Flicker: 0.04)),
        GroveObject(TavernCold, "tavern-cold", "A blue candle", "wood", light: new LightKind(3.6, new Rgba(120, 168, 255), Flicker: 0.10)),
    ];

    /// <summary>True for ground of Amberhollow: under its open sky, or a floor of its house.</summary>
    public static bool IsTavernGround(ushort ground) => ground is >= TavernGrass and <= TavernRoom;

    public static bool IsTavernWall(ushort wall) => wall is TavernWall1 or TavernWall2;

    /// <summary>True for what stands there and has its picture by its state.</summary>
    public static bool IsTavernObject(ushort kind) => kind is >= TavernThing and <= TavernCold;

    /// <summary>True for what is laid over the ground there, a picture to a tile by its state.</summary>
    public static bool IsTavernLaid(ushort floor) => floor is >= TavernPath1 and <= TavernBoards;
}
