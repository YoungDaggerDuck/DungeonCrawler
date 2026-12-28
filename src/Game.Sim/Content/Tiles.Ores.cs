// Ore, and what metal is made with (milestone 26, decision 0187; Tiles.cs is the hub). Ore lies in the rock's own blocks, copper in every land's own rock and tin in rimstone, a vein of it here and there (Ores.cs says how often, Gen/Veins.cs lays it); and in lumps that have come up through the floor
// of a cave, of three sizes: a great one gives some of its ore and is a middling one, that a small one, that nothing. The looks are the owner's choice of 28 December 2026.
//
// A block with ore in it is its rock to all that asks what rock it is (RockOf): it is dug as that rock is, a little harder, and gives the ore, and the rock with it.
//
// The furnace and the anvil are stations, each on one tile (decision 0189). While something is made at one it is at work for some seconds: a kind of tile of its own (Works), which time turns back (Growths.cs).

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>Rock with ore in it, a kind for each rock there is ore in.</summary>
    public const ushort StoneCopper = 397, MossrockCopper = 398, BasaltCopper = 399, RimstoneTin = 400;

    /// <summary>The first of the lumps: three sizes, and of each one that has come up through stone, through loam, through ash, through rimstone, which alone is of tin, and through home's earth.</summary>
    public const ushort LumpFirst = 401;
    public const int LumpSizes = 3, LumpRocks = 5, TinRock = 3;

    public const ushort Furnace = LumpFirst + LumpSizes * LumpRocks, FurnaceLit = Furnace + 1, Anvil = Furnace + 2, AnvilLit = Furnace + 3;

    /// <summary>True for rock with ore in it.</summary>
    public static bool IsOre(ushort wall) => wall is >= StoneCopper and <= RimstoneTin;

    /// <summary>True for ore of tin, in rock or in a lump; all the rest is copper.</summary>
    public static bool IsTin(ushort tile) => tile == RimstoneTin || IsLump(tile) && LumpRock(tile) == TinRock;

    /// <summary>The rock a wall is: of one with ore in it, the rock the ore is in; any other is itself.</summary>
    public static ushort RockOf(ushort wall) => wall switch
    {
        StoneCopper => StoneWall,
        MossrockCopper => MossrockWall,
        BasaltCopper => BasaltWall,
        RimstoneTin => RimstoneWall,
        _ => wall,
    };

    /// <summary>True for a lump of ore on a cave's floor; how large it is, 0 to 2; and which floor it came up through, 0 to 4.</summary>
    public static bool IsLump(ushort thing) => thing is >= LumpFirst and < Furnace;
    public static int LumpSize(ushort lump) => (lump - LumpFirst) / LumpRocks;
    public static int LumpRock(ushort lump) => (lump - LumpFirst) % LumpRocks;

    /// <summary>What a lump is called in tables: "copper-lump-moss-great". (Told by a function: tables kept in two files of one class are made in no set order.)</summary>
    static string LumpName(int size, int rock) => $"{(rock == TinRock ? "tin" : "copper")}-lump-{rock switch { 0 => "stone", 1 => "moss", 2 => "basalt", 3 => "rimstone", _ => "earth" }}-{size switch { 0 => "small", 1 => "middling", _ => "great" }}";

    // How hard: a stone pick (140) breaks copper out of any rock, a copper one (240) tin.
    const int CopperHealth = 480, CopperThreshold = 90, TinHealth = 700, TinThreshold = 165;

    static TileKind[] OreKinds() =>
    [
        InRock(StoneCopper, "stone-copper-wall", "Copper ore", "stone-ground", "copper-ore", "stone", CopperHealth, CopperThreshold),
        InRock(MossrockCopper, "mossrock-copper-wall", "Copper ore", "loam", "copper-ore", "stone", CopperHealth, CopperThreshold),
        InRock(BasaltCopper, "basalt-copper-wall", "Copper ore", "ash", "copper-ore", "stone", CopperHealth, CopperThreshold),
        InRock(RimstoneTin, "rimstone-tin-wall", "Tin ore", "rimstone-ground", "tin-ore", "rimstone", TinHealth, TinThreshold),
        .. Enumerable.Range(0, LumpSizes * LumpRocks).Select(i => Lump(i / LumpRocks, i % LumpRocks)),
        new() { Id = Furnace, Name = "furnace", Title = "Furnace", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 160, Drops = "furnace", Works = "furnace-lit" },
        new() { Id = FurnaceLit, Name = "furnace-lit", Title = "Furnace", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 160, Drops = "furnace", Fire = true, Light = new LightKind(7.5, new Rgba(255, 170, 92)) },
        new() { Id = Anvil, Name = "anvil", Title = "Anvil", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 120, Drops = "anvil", Works = "anvil-lit" },
        new() { Id = AnvilLit, Name = "anvil-lit", Title = "Anvil", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 120, Drops = "anvil", Light = new LightKind(2.6, new Rgba(150, 96, 48)) },
    ];

    static TileKind InRock(ushort id, string name, string title, string under, string ore, string rock, int health, int threshold) =>
        new() { Id = id, Name = name, Title = title, Layer = TileLayer.Wall, Family = "ore", Under = under, Blocks = true, Health = health, Threshold = threshold, Drops = ore, DropCount = 2, DropsUpTo = 3, Also = rock, AlsoOneIn = 1 };

    // A small one is half a tile, a middling one a tile, a great one stands over two. Shots go over all but the great.
    static TileKind Lump(int size, int rock)
    {
        bool tin = rock == TinRock;
        (int Health, int Least, int Most) of = size switch { 0 => (260, 2, 3), 1 => (420, 3, 4), _ => (620, 4, 6) };
        return new()
        {
            Id = (ushort)(LumpFirst + size * LumpRocks + rock), Name = LumpName(size, rock), Title = $"{(size == 0 ? "Small lump" : size == 1 ? "Lump" : "Great lump")} of {(tin ? "tin" : "copper")}",
            Layer = TileLayer.Object, Family = "ore", Blocks = true, Low = size < 2, Health = tin ? of.Health * 3 / 2 : of.Health, Threshold = tin ? TinThreshold : CopperThreshold,
            Drops = tin ? "tin-ore" : "copper-ore", DropCount = of.Least, DropsUpTo = of.Most, Leaves = size == 0 ? "" : LumpName(size - 1, rock), Wide = size == 2 ? 2 : 1,
        };
    }
}
