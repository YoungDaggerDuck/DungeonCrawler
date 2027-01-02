// What a home is furnished with (decisions 0207 and 0209; Tiles.cs is the hub): beds, of which each lies over two tiles by two, but for the one that is rolled up and carried; and a chest of each wood, and four bound in metal, which hold more. Each stands over two tiles, side by side. Its owner may have a logo laid into its lid (Logos.cs): what is a thing's own in the state of its west tile says which, and in that of its east tile how far its lid is up.

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>The chests for a home: of oak, palm, cherry, pine and driftwood; and bound in copper, bronze, iron and steel.</summary>
    public const ushort OakChest = TurfBlockWall + 1, SteelChest = OakChest + 8;

    /// <summary>And those of the lands, which nobody makes (decision 0212): mossy, ember, deep, golden, the strongbox, the moon's, the one with legs, and the goblins' with a skull on it (decision 0258).</summary>
    public const ushort MossyChest = SteelChest + 1, RestlessChest = SteelChest + 7, GoblinChest = SteelChest + 8;

    /// <summary>And those of the far lands: the first and the last of seven (milestone 30).</summary>
    public const ushort FrostedChest = GoblinChest + 1, PaintedChest = GoblinChest + 7;

    /// <summary>The beds, in the order of Beds.</summary>
    public const ushort MossBed = PaintedChest + 1, StrawBed = MossBed + 1, PatchworkBed = MossBed + 2, LogBed = MossBed + 3, IronBed = MossBed + 4, Bedroll = MossBed + 5;

    /// <summary>True for a bed of one's own.</summary>
    public static bool IsBed(ushort tile) => tile is >= MossBed and <= Bedroll;

    /// <summary>True for a chest for a home, made or found, into whose lid a logo can be laid.</summary>
    public static bool IsHomeChest(ushort tile) => tile is >= OakChest and <= PaintedChest;

    /// <summary>
    /// What the east tile of such a chest says over its part: how far its lid is up, from 0 to LidOpen; or, for one nobody has opened, from FirstSeal on, which line of FoundChests it is.
    /// </summary>
    public const int FirstSeal = 8;

    /// <summary>The state of the east tile of a chest of the lands that nobody has opened, by its line of FoundChests; and which line a state says, -1 for none.</summary>
    public static byte SealedState(ushort chest, int line) => PartState(chest, 1, 0, FirstSeal + line);
    public static int SealOf(byte state) => OwnOf(state) >= FirstSeal ? OwnOf(state) - FirstSeal : -1;

    /// <summary>True for a chest of the shore nobody has opened yet, by its state. (Of one of the lands it is the east tile that says so: SealOf, Chests.SealAt.)</summary>
    public static bool IsSealed(ushort tile, byte state) => IsChest[tile] && !IsHomeChest(tile) && (state & Sealed) != 0;

    static TileKind[] FurnitureKinds() =>
    [
        .. HomeChests.All.Select((c, k) => new TileKind { Id = (ushort)(OakChest + k), Name = c.Name + "-chest", Title = c.Title, Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Stores = true, Room = c.Room, Health = ChestHealth, Threshold = 10, Drops = c.Name + "-chest" }),
        .. Beds.All.Select((b, k) => new TileKind { Id = (ushort)(MossBed + k), Name = b.Name, Title = b.Title, Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = b.Wide, Deep = 2, Health = ChestHealth, Threshold = 10, Drops = b.Name }),
    ];
}
