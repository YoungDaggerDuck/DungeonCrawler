// What a home is furnished with (decision 0207; Tiles.cs is the hub): a chest of each wood, and four bound in metal, which hold more. Each stands over two tiles, side by side. Its owner may have a logo laid into its lid (Logos.cs): what is a thing's own in the state of its west tile says which, and in that of its east tile how far its lid is up.

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>The chests for a home: of oak, palm, cherry, pine and driftwood; and bound in copper, bronze, iron and steel.</summary>
    public const ushort OakChest = TurfBlockWall + 1, SteelChest = OakChest + 8;

    /// <summary>True for a chest one makes for a home, into whose lid a logo can be laid.</summary>
    public static bool IsHomeChest(ushort tile) => tile is >= OakChest and <= SteelChest;

    /// <summary>True for a chest nobody has opened yet, by its state: never one that was made.</summary>
    public static bool IsSealed(ushort tile, byte state) => IsChest[tile] && !IsHomeChest(tile) && (state & Sealed) != 0;

    static TileKind[] FurnitureKinds() =>
    [
        .. HomeChests.All.Select((c, k) => new TileKind { Id = (ushort)(OakChest + k), Name = c.Name + "-chest", Title = c.Title, Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Stores = true, Room = c.Room, Health = ChestHealth, Threshold = 10, Drops = c.Name + "-chest" }),
    ];
}
