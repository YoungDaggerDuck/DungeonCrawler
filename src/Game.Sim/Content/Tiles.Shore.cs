// What lies along the shore to be found (decision 0168; Finds.cs has the table of it, Tiles.cs is the hub): each is taken, opened or dug for with E or a click on the thing itself (Game.Sim's Shore), never with a blow, so none has any health but a chest that has been emptied.
//
// A chest's state is how far it is open: 0 shut, 1 to 3 as its lid goes up, 4 open with all that is in it. A cross's is how often it has been dug at. A thing that lies over several tiles of a row is one of them, whose picture is all of it, and FindSide on the others, whose state says where
// that one is. And what is made of what is found: three lamps, and boards of driftwood.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort SeaChest = 282, CaptainsChest = 283, SunkenChest = 284, BareChest = 285, BareSunkenChest = 286, SeaCask = 287, LetterBottle = 288, BuriedCross = 289, CoralClam = 290, VioletClam = 291, CoralClamBare = 292, VioletClamBare = 293,
        GreatShell = 294, NetFloats = 295, OldBoat = 296, OldAnchor = 297, Driftlog = 298, FindSide = 299, LastFind = FindSide;

    /// <summary>The three lamps made of a glass float, and boards of driftwood.</summary>
    public const ushort FloatLampGreen = 300, FloatLampAmber = 301, FloatLampBlue = 302, DriftFloor = 303;

    /// <summary>What a FindSide's state is more than how many tiles west of it the thing itself is: so that a side to the west of it can be told too.</summary>
    public const int SideMiddle = 8;

    /// <summary>The tile of a row where the thing itself is, for any tile it lies over.</summary>
    public static int RootOf(ushort tile, byte state, int x) => tile == FindSide ? x - (state - SideMiddle) : x;

    /// <summary>True for a clam, with its pearl or without.</summary>
    public static bool IsClam(ushort tile) => tile is >= CoralClam and <= VioletClamBare;

    static TileKind[] ShoreKinds() =>
    [
        new() { Id = SeaChest, Name = "sea-chest", Title = "Sea chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = CaptainsChest, Name = "captains-chest", Title = "Captain's chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = SunkenChest, Name = "sunken-chest", Title = "Sunken chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Sunk = true },
        // Emptied, it is taken to pieces as anything else is. (Its state: 1 for the captain's.)
        new() { Id = BareChest, Name = "bare-chest", Title = "Empty chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 120, Threshold = 10, Drops = "wood", DropCount = 2, DropsUpTo = 3 },
        new() { Id = BareSunkenChest, Name = "bare-sunken-chest", Title = "Empty chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Sunk = true, Health = 120, Threshold = 10, Drops = "wood", DropCount = 2, DropsUpTo = 3 },
        new() { Id = SeaCask, Name = "sea-cask", Title = "Cask", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = LetterBottle, Name = "letter-bottle", Title = "Letter in a bottle", Layer = TileLayer.Object, Family = "stone" },
        new() { Id = BuriedCross, Name = "buried-cross", Title = "A cross in the sand", Layer = TileLayer.Object, Family = "wood" },
        new() { Id = CoralClam, Name = "coral-clam", Title = "Clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = VioletClam, Name = "violet-clam", Title = "Violet clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = CoralClamBare, Name = "coral-clam-bare", Title = "Clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = VioletClamBare, Name = "violet-clam-bare", Title = "Violet clam", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = GreatShell, Name = "great-shell", Title = "Great shell", Layer = TileLayer.Object, Family = "stone" },
        new() { Id = NetFloats, Name = "net-floats", Title = "Net and glass floats", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = OldBoat, Name = "old-boat", Title = "Old boat", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = OldAnchor, Name = "old-anchor", Title = "Anchor", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = Driftlog, Name = "driftlog", Title = "Driftwood", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = FindSide, Name = "find-side", Title = "", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Unseen = true },
        // A glass float hung from a crook of driftwood, a torch's fire in it: its light is the glass's.
        new() { Id = FloatLampGreen, Name = "float-lamp-green", Title = "Green float lamp", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Drops = "float-lamp-green", Light = new LightKind(7, new Rgba(84, 255, 182), Flicker: 0.03) },
        new() { Id = FloatLampAmber, Name = "float-lamp-amber", Title = "Amber float lamp", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Drops = "float-lamp-amber", Light = new LightKind(7, new Rgba(255, 182, 84), Flicker: 0.03) },
        new() { Id = FloatLampBlue, Name = "float-lamp-blue", Title = "Blue float lamp", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Drops = "float-lamp-blue", Light = new LightKind(7, new Rgba(92, 170, 255), Flicker: 0.03) },
        new() { Id = DriftFloor, Name = "drift-floor", Title = "Beach boards", Layer = TileLayer.Floor, Family = "wood", Health = 60, Threshold = 10, Drops = "drift-floor" },
    ];
}
