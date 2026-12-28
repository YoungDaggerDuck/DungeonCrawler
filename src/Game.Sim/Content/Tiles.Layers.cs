// The rock that lies in layers (milestone 25, decision 0180; Tiles.cs is the hub). A mass of rock is rimstone outside, then slate, then deeprock at its heart (Gen/Masses.cs); in a few of them there is marble where others have slate; and round the desert's
// oasis the rock is sandstone. Every one of them is a wall, the ground that is under it, and a block one carries home. The looks are the owner's choice of 28 December 2026.
//
// Until there are veins of ore to be seen in the rock, each kind gives an ore now and then with its block (TileKind.Also): copper out of every land's own rock, tin out of rimstone, iron out of slate.
//
// Each needs a better pick than the one before (Items.cs has how strong a pick is): rimstone rings off stone, slate off copper, deeprock off bronze. The pick a rock wants takes seven strokes or so to a block, and a better one fewer.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort SlateWall = 330, SlateGround = 331, DeeprockGround = 332, SandstoneWall = 333, SandstoneGround = 334;

    /// <summary>The marbles: white, rose, and navy, which is the rarest.</summary>
    public const ushort WhiteMarbleWall = 335, WhiteMarble = 336, RoseMarbleWall = 337, RoseMarble = 338, NavyMarbleWall = 339, NavyMarble = 340;

    /// <summary>True for a floor of marble: so smooth that what stands on it is seen in it (the client's Polish).</summary>
    public static bool IsMarble(ushort ground) => ground is WhiteMarble or RoseMarble or NavyMarble || IsHall(ground);

    /// <summary>True for the floor of a hall of marble, which has light in it (Tiles.Hollows.cs).</summary>
    public static bool IsHall(ushort ground) => ground is >= WhiteMarbleHall and <= NavyMarbleHall;

    // How hard each is: its health, and what a stroke must beat.
    const int RimstoneHealth = 630, RimstoneThreshold = 150, SlateHealth = 910, SlateThreshold = 250, MarbleHealth = 780, DeeprockHealth = 1190, DeeprockThreshold = 390;

    static TileKind[] LayerKinds() =>
    [
        new() { Id = SlateWall, Name = "slate-wall", Title = "Slate", Layer = TileLayer.Wall, Family = "stone", Under = "slate-ground", Blocks = true, Health = SlateHealth, Threshold = SlateThreshold, Drops = "slate", Also = "iron-ore", AlsoOneIn = 8 },
        new() { Id = SlateGround, Name = "slate-ground", Title = "Slate", Layer = TileLayer.Ground, Family = "stone", Rank = 4 },
        new() { Id = DeeprockGround, Name = "deeprock-ground", Title = "Deeprock", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        // Soft, as rock goes: a stone pick breaks it.
        new() { Id = SandstoneWall, Name = "sandstone-wall", Title = "Sandstone", Layer = TileLayer.Wall, Family = "stone", Under = "sandstone-ground", Blocks = true, Health = 360, Threshold = 60, Drops = "sandstone" },
        new() { Id = SandstoneGround, Name = "sandstone-ground", Title = "Sandstone", Layer = TileLayer.Ground, Family = "stone", Rank = 3 },
        Marble(WhiteMarbleWall, "white-marble", "White marble"), MarbleFloor(WhiteMarble, "white-marble", "White marble"),
        Marble(RoseMarbleWall, "rose-marble", "Rose marble"), MarbleFloor(RoseMarble, "rose-marble", "Rose marble"),
        Marble(NavyMarbleWall, "navy-marble", "Navy marble"), MarbleFloor(NavyMarble, "navy-marble", "Navy marble"),
    ];

    static TileKind Marble(ushort id, string name, string title) => new() { Id = id, Name = name + "-wall", Title = title, Layer = TileLayer.Wall, Family = "stone", Under = name + "-ground", Blocks = true, Health = MarbleHealth, Threshold = SlateThreshold, Drops = name };
    static TileKind MarbleFloor(ushort id, string name, string title) => new() { Id = id, Name = name + "-ground", Title = title, Layer = TileLayer.Ground, Family = "stone", Rank = 6 };
}
