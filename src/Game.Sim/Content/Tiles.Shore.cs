// What lies along the shore to be found (decisions 0168 and 0169; Finds.cs has the table of it, Tiles.cs is the hub). Most of it is struck to pieces as anything is, and throws out what is in it (TileKind.Hoard); a cross is dug at, a stroke a spade's depth, its state how often it has been. A
// bottle and a clam are taken with E or a click (Game.Sim's Shore), a chest is opened so (Game.Sim's Chests), and none of the three is broken.
//
// A thing that lies over several tiles of a row is one of them, whose picture is all of it, and FindSide on the others, whose state says where that one is. And what is made of what is found: three lamps, and boards of driftwood.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort SeaChest = 281, CaptainsChest = 282, SeaCask = 283, LetterBottle = 284, BuriedCross = 285, CoralClam = 286, VioletClam = 287, CoralClamBare = 288, VioletClamBare = 289,
        GreatShell = 290, NetFloats = 291, OldBoat = 292, OldAnchor = 293, Driftlog = 294, FindSide = 295, LastFind = FindSide;

    /// <summary>The three lamps made of a glass float, and boards of driftwood.</summary>
    public const ushort FloatLampGreen = 296, FloatLampAmber = 297, FloatLampBlue = 298, DriftFloor = 299;

    /// <summary>What a chest's state says over how far its lid is up: that nobody has opened it yet, and that nothing shines in it, as in one that was emptied or that the player fills themselves. And how far up a lid goes.</summary>
    public const byte Sealed = 8, Plain = 16, LidOpen = 4;

    /// <summary>How far a chest's lid is up, by its state: 0 shut, LidOpen wide open.</summary>
    public static int LidOf(byte state) => state & 7;

    /// <summary>How often one digs at a cross before what lies under it is free.</summary>
    public const int CrossDigs = 4;

    /// <summary>What a FindSide's state is more than how many tiles west of it the thing itself is: so that a side to the west of it can be told too.</summary>
    public const int SideMiddle = 8;

    /// <summary>The tile of a row where the thing itself is, for any tile it lies over.</summary>
    public static int RootOf(ushort tile, byte state, int x) => tile == FindSide ? x - (state - SideMiddle) : x;

    /// <summary>True for a clam, with its pearl or without.</summary>
    public static bool IsClam(ushort tile) => tile is >= CoralClam and <= VioletClamBare;

    /// <summary>What a chest takes to be taken up: two strokes of a wooden pick, one of a stone one.</summary>
    const int ChestHealth = 60;

    static TileKind[] ShoreKinds() =>
    [
        // Chests: opened by hand, and taken up with a pick once they are empty.
        new() { Id = SeaChest, Name = "sea-chest", Title = "Chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Stores = true, Hoard = "sea-chest", Health = ChestHealth, Threshold = 10, Drops = "sea-chest" },
        new() { Id = CaptainsChest, Name = "captains-chest", Title = "Captain's chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Stores = true, Hoard = "captains-chest", Health = ChestHealth, Threshold = 10, Drops = "captains-chest" },
        // Struck to pieces: a cask, a net and a shell at a blow, whatever it is struck with; an anchor by a stone pick alone.
        new() { Id = SeaCask, Name = "sea-cask", Title = "Cask", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Hoard = "cask" },
        // Taken by hand.
        new() { Id = LetterBottle, Name = "letter-bottle", Title = "Letter in a bottle", Layer = TileLayer.Object, Family = "stone" },
        // Dug at, whatever is in the hand: four strokes, and nothing it is struck with takes more of it than another.
        new() { Id = BuriedCross, Name = "buried-cross", Title = "A cross in the sand", Layer = TileLayer.Object, Family = "wood", Health = CrossDigs },
        new() { Id = CoralClam, Name = "coral-clam", Title = "Clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true },
        new() { Id = VioletClam, Name = "violet-clam", Title = "Violet clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true },
        new() { Id = CoralClamBare, Name = "coral-clam-bare", Title = "Clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true },
        new() { Id = VioletClamBare, Name = "violet-clam-bare", Title = "Violet clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true },
        new() { Id = GreatShell, Name = "great-shell", Title = "Great shell", Layer = TileLayer.Object, Family = "stone", Health = 1, Hoard = "great-shell" },
        new() { Id = NetFloats, Name = "net-floats", Title = "Net and glass floats", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Hoard = "net" },
        new() { Id = OldBoat, Name = "old-boat", Title = "Old boat", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 400, Threshold = TreeThreshold, Hoard = "old-boat" },
        new() { Id = OldAnchor, Name = "old-anchor", Title = "Anchor", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 240, Threshold = 60, Hoard = "anchor" },
        new() { Id = Driftlog, Name = "driftlog", Title = "Driftwood", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 240, Threshold = TreeThreshold, Hoard = "driftwood" },
        new() { Id = FindSide, Name = "find-side", Title = "", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Unseen = true },
        // A glass float hung from a crook of driftwood, a torch's fire in it: its light is the glass's.
        new() { Id = FloatLampGreen, Name = "float-lamp-green", Title = "Green float lamp", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Drops = "float-lamp-green", Light = new LightKind(7, new Rgba(84, 255, 182), Flicker: 0.03) },
        new() { Id = FloatLampAmber, Name = "float-lamp-amber", Title = "Amber float lamp", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Drops = "float-lamp-amber", Light = new LightKind(7, new Rgba(255, 182, 84), Flicker: 0.03) },
        new() { Id = FloatLampBlue, Name = "float-lamp-blue", Title = "Blue float lamp", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Drops = "float-lamp-blue", Light = new LightKind(7, new Rgba(92, 170, 255), Flicker: 0.03) },
        new() { Id = DriftFloor, Name = "drift-floor", Title = "Beach boards", Layer = TileLayer.Floor, Family = "wood", Health = 60, Threshold = 10, Drops = "drift-floor" },
    ];
}
