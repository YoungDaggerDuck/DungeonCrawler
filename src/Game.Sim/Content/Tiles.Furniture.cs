// What a home is furnished with (decisions 0207 and 0209; Tiles.cs is the hub): beds, of which each lies over two tiles by two, but for the one that is rolled up and carried; and a chest of each wood, and four bound in metal, which hold more. Each stands over two tiles, side by side. Its owner may have a logo laid into its lid (Logos.cs): what is a thing's own in the state of its west tile says which, and in that of its east tile how far its lid is up.

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>The chests for a home: of oak, palm, cherry, pine and driftwood; and bound in copper, bronze, iron and steel.</summary>
    public const ushort OakChest = TurfBlockWall + 1, SteelChest = OakChest + 8;

    /// <summary>The beds, in the order of Beds.</summary>
    public const ushort MossBed = SteelChest + 1, StrawBed = MossBed + 1, PatchworkBed = MossBed + 2, LogBed = MossBed + 3, IronBed = MossBed + 4, Bedroll = MossBed + 5;

    /// <summary>True for a bed of one's own.</summary>
    public static bool IsBed(ushort tile) => tile is >= MossBed and <= Bedroll;

    /// <summary>True for a chest one makes for a home, into whose lid a logo can be laid.</summary>
    public static bool IsHomeChest(ushort tile) => tile is >= OakChest and <= SteelChest;

    /// <summary>True for a chest nobody has opened yet, by its state: never one that was made.</summary>
    public static bool IsSealed(ushort tile, byte state) => IsChest[tile] && !IsHomeChest(tile) && (state & Sealed) != 0;

    static TileKind[] FurnitureKinds() =>
    [
        .. HomeChests.All.Select((c, k) => new TileKind { Id = (ushort)(OakChest + k), Name = c.Name + "-chest", Title = c.Title, Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Stores = true, Room = c.Room, Health = ChestHealth, Threshold = 10, Drops = c.Name + "-chest" }),
        .. Beds.All.Select((b, k) => new TileKind { Id = (ushort)(MossBed + k), Name = b.Name, Title = b.Title, Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = b.Wide, Deep = 2, Health = ChestHealth, Threshold = 10, Drops = b.Name }),
    ];
}
