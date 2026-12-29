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
    /// <summary>Rock with ore in it, a kind for each rock and each ore there is in it; and from GemWallFirst on deeprock with a gem in it, one for each of the seven (Gems.cs).</summary>
    public const ushort StoneCopper = 397, MossrockCopper = 398, BasaltCopper = 399, RimstoneTin = 400, RimstoneCoal = 401, SlateIron = 402, SlateLode = 403, GemWallFirst = 404;

    /// <summary>The first of the lumps: three sizes, and of each one that has come up through stone, through loam, through ash, through home's earth, all of copper; through rimstone, of tin and of coal; and through slate, of iron and of lodestone.</summary>
    public const ushort LumpFirst = GemWallFirst + Gems.Count;
    public const int LumpSizes = 3, LumpRocks = 8;

    public const ushort Furnace = LumpFirst + LumpSizes * LumpRocks, FurnaceLit = Furnace + 1, Anvil = Furnace + 2, AnvilLit = Furnace + 3;

    /// <summary>What iron, steel and gems take (decision 0203): a bellows, which is of use beside a furnace alone, and at work; and a jeweller's bench.</summary>
    public const ushort Bellows = Furnace + 4, BellowsAtWork = Furnace + 5, GemBench = Furnace + 6;

    /// <summary>True for rock with ore in it, or a gem.</summary>
    public static bool IsOre(ushort wall) => wall is >= StoneCopper and < LumpFirst;

    /// <summary>What ore a wall or a lump is of; none for any other tile.</summary>
    public static OreOf OreOf(ushort tile) => tile switch
    {
        >= StoneCopper and <= BasaltCopper => Content.OreOf.Copper,
        RimstoneTin => Content.OreOf.Tin,
        RimstoneCoal => Content.OreOf.Coal,
        SlateIron => Content.OreOf.Iron,
        SlateLode => Content.OreOf.Lodestone,
        >= GemWallFirst and < LumpFirst => Content.OreOf.Gem,
        >= LumpFirst and < Furnace => LumpOf(LumpRock(tile)).Ore,
        _ => Content.OreOf.None,
    };

    /// <summary>Which of the seven gems a wall of deeprock has in it (Gems.cs).</summary>
    public static int GemOf(ushort wall) => wall - GemWallFirst;

    /// <summary>The rock a wall is: of one with ore in it, the rock the ore is in; any other is itself.</summary>
    public static ushort RockOf(ushort wall) => wall switch
    {
        StoneCopper => StoneWall,
        MossrockCopper => MossrockWall,
        BasaltCopper => BasaltWall,
        RimstoneTin or RimstoneCoal => RimstoneWall,
        SlateIron or SlateLode => SlateWall,
        >= GemWallFirst and < LumpFirst => DeeprockWall,
        _ => wall,
    };

    // The lumps by what they are of and what they came up through, in their order. (Told by a function, as their names are: tables kept in two files of one class are made in no set order.)
    static (OreOf Ore, string Floor) LumpOf(int rock) => rock switch
    {
        0 => (Content.OreOf.Copper, "stone"), 1 => (Content.OreOf.Copper, "moss"), 2 => (Content.OreOf.Copper, "basalt"), 3 => (Content.OreOf.Tin, "rimstone"), 4 => (Content.OreOf.Copper, "earth"),
        5 => (Content.OreOf.Coal, "rimstone"), 6 => (Content.OreOf.Iron, "slate"), _ => (Content.OreOf.Lodestone, "slate"),
    };

    /// <summary>What an ore is called in tables.</summary>
    static string OreName(OreOf ore) => ore switch { Content.OreOf.Copper => "copper", Content.OreOf.Tin => "tin", Content.OreOf.Coal => "coal", Content.OreOf.Iron => "iron", Content.OreOf.Lodestone => "lodestone", _ => "gem" };

    /// <summary>And the item it gives.</summary>
    static string OreItem(OreOf ore) => ore is Content.OreOf.Coal or Content.OreOf.Lodestone ? OreName(ore) : OreName(ore) + "-ore";

    /// <summary>True for a lump of ore on a cave's floor; how large it is, 0 to 2; and which it is of LumpRocks, by its ore and the floor it came up through.</summary>
    public static bool IsLump(ushort thing) => thing is >= LumpFirst and < Furnace;
    public static int LumpSize(ushort lump) => (lump - LumpFirst) / LumpRocks;
    public static int LumpRock(ushort lump) => (lump - LumpFirst) % LumpRocks;

    /// <summary>What a lump is called in tables: "copper-lump-moss-great".</summary>
    static string LumpName(int size, int rock) => $"{OreName(LumpOf(rock).Ore)}-lump-{LumpOf(rock).Floor}-{size switch { 0 => "small", 1 => "middling", _ => "great" }}";

    // How hard, in the rock: a stone pick (140) breaks copper out of any rock, a copper one (240) tin and coal, a bronze one (380) iron and lodestone, an iron one gems.
    static (int Health, int Threshold) Hard(OreOf ore) => ore switch
    {
        Content.OreOf.Copper => (480, 90), Content.OreOf.Tin => (700, 165), Content.OreOf.Coal => (640, 160), Content.OreOf.Iron or Content.OreOf.Lodestone => (980, 265), _ => (1250, 400),
    };

    static TileKind[] OreKinds() =>
    [
        InRock(StoneCopper, "stone-copper-wall", "Copper ore", "stone-ground", "stone"),
        InRock(MossrockCopper, "mossrock-copper-wall", "Copper ore", "loam", "stone"),
        InRock(BasaltCopper, "basalt-copper-wall", "Copper ore", "ash", "stone"),
        InRock(RimstoneTin, "rimstone-tin-wall", "Tin ore", "rimstone-ground", "rimstone"),
        InRock(RimstoneCoal, "rimstone-coal-wall", "Coal", "rimstone-ground", "rimstone") with { DropsUpTo = 4 },
        InRock(SlateIron, "slate-iron-wall", "Iron ore", "slate-ground", "slate"),
        InRock(SlateLode, "slate-lodestone-wall", "Lodestone", "slate-ground", "slate") with { DropCount = 1, DropsUpTo = 2 },
        .. Enumerable.Range(0, Gems.Count).Select(k => InRock((ushort)(GemWallFirst + k), $"deeprock-{Gems.Names[k]}-wall", Gems.Titles[k], "deeprock-ground", "deeprock") with { Drops = Gems.Names[k], DropCount = 1, DropsUpTo = 1 }),
        .. Enumerable.Range(0, LumpSizes * LumpRocks).Select(i => Lump(i / LumpRocks, i % LumpRocks)),
        new() { Id = Furnace, Name = "furnace", Title = "Furnace", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 160, Drops = "furnace", Works = "furnace-lit" },
        new() { Id = FurnaceLit, Name = "furnace-lit", Title = "Furnace", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 160, Drops = "furnace", Fire = true, Light = new LightKind(7.5, new Rgba(255, 170, 92)) },
        new() { Id = Anvil, Name = "anvil", Title = "Anvil", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 120, Drops = "anvil", Works = "anvil-lit" },
        new() { Id = AnvilLit, Name = "anvil-lit", Title = "Anvil", Layer = TileLayer.Object, Family = "metal", Blocks = true, Low = true, Health = 120, Drops = "anvil", Light = new LightKind(2.6, new Rgba(150, 96, 48)) },
        new() { Id = Bellows, Name = "bellows", Title = "Bellows", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 100, Drops = "bellows", Works = "bellows-at-work", Beside = "furnace" },
        new() { Id = BellowsAtWork, Name = "bellows-at-work", Title = "Bellows", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 100, Drops = "bellows", Beside = "furnace" },
        new() { Id = GemBench, Name = "jewellers-bench", Title = "Jeweller's bench", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 100, Drops = "jewellers-bench" },
    ];

    static TileKind InRock(ushort id, string name, string title, string under, string rock)
    {
        (int health, int threshold) = Hard(OreOf(id));
        return new() { Id = id, Name = name, Title = title, Layer = TileLayer.Wall, Family = "ore", Under = under, Blocks = true, Health = health, Threshold = threshold, Drops = OreItem(OreOf(id)), DropCount = 2, DropsUpTo = 3, Also = rock, AlsoOneIn = 1 };
    }

    // A small one is half a tile, a middling one a tile, a great one stands over two. Shots go over all but the great.
    static TileKind Lump(int size, int rock)
    {
        OreOf ore = LumpOf(rock).Ore;
        (int inRock, int threshold) = Hard(ore);
        (double Health, int Least, int Most) of = size switch { 0 => (0.54, 2, 3), 1 => (0.875, 3, 4), _ => (1.29, 4, 6) };
        bool lode = ore == Content.OreOf.Lodestone;
        return new()
        {
            Id = (ushort)(LumpFirst + size * LumpRocks + rock), Name = LumpName(size, rock), Title = $"{(size == 0 ? "Small lump" : size == 1 ? "Lump" : "Great lump")} of {OreName(ore)}",
            Layer = TileLayer.Object, Family = "ore", Blocks = true, Low = size < 2, Health = (int)(inRock * of.Health / 10 + 0.5) * 10, Threshold = threshold,
            Drops = OreItem(ore), DropCount = lode ? 1 + size / 2 : of.Least, DropsUpTo = lode ? 2 + size / 2 : of.Most, Leaves = size == 0 ? "" : LumpName(size - 1, rock), Wide = size == 2 ? 2 : 1,
        };
    }
}
