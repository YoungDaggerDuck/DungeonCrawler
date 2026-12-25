// The tiles of the wonders (milestone 20): the water of the Starwell (decision 0125), which is a hand deep, so that whoever comes there walks on it and rings run out from every step; the five that sleep on its
// bottom, and its middle; and what the keepers' house has that no other place has (decision 0126). Tiles.cs is the hub.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort StarWater = 151;

    /// <summary>Star water with a star asleep on its bottom: its state is which of the five. Woken, it is the next kind: the star is up, over its place.</summary>
    public const ushort SleepingStar = 152;
    public const ushort WokenStar = 153;

    /// <summary>The middle of a Starwell, and the same once its gift has been given.</summary>
    public const ushort StarHeart = 154;
    public const ushort StarHeartGiven = 155;

    // The keepers' house: the middle of the stone flower in its hall, and the same once it has opened; the court's water, the way across it under the water and out of it; the three murals, each three to five tiles broad; the mirror in the
    // garden, whose state is how many turns it still has to go; the stones that stop the grate and the sluice; and its chest.
    public const ushort BloomHeart = 156;
    public const ushort BloomHeartGiven = 157;
    public const ushort CourtWater = 158;
    public const ushort CourtWay = 159;
    public const ushort CourtWayDry = 160;
    public const ushort MuralGarden = 161;
    public const ushort MuralSun = 162;
    public const ushort MuralCourt = 163;
    public const ushort MuralSide = 164;
    public const ushort SunGlass = 165;
    public const ushort GrateLid = 166;
    public const ushort SluiceStone = 167;
    public const ushort HouseCoffer = 168;
    public const ushort HouseCofferOpen = 169;

    // Where a room's light runs to the hall: as the temple's channels, under a roof.
    public const ushort HouseChannelAcross = 170;
    public const ushort HouseChannelDown = 171;

    // What grows in the desert (decision 0127): taken by hand or with a pick, and gone.
    public const ushort Agave = 172;
    public const ushort DwarfPalm = 173;
    public const ushort DryGrass = 174;

    // Somebody camped at an oasis (decision 0129): a landing of planks over the water, feet stand on it as on any ground; a tent, whose other tiles are its
    // sides; a fire; and a chest, a blow opens it.
    public const ushort Landing = 175;
    public const ushort Tent = 176;
    public const ushort TentSide = 177;
    public const ushort Campfire = 178;
    public const ushort CampChest = 179;
    public const ushort CampChestOpen = 180;

    // The hidden beach (decision 0130): its sand and its sea, whose waves are the client's; the old whale, its skull and its ribs a piece to a tile, by its state, and the bones of its back flat on the
    // sand; and the shore's rocks.
    public const ushort BeachSand = 181;
    public const ushort SeaWater = 182;
    public const ushort WhaleSkull = 183;
    public const ushort WhaleSide = 184;
    public const ushort WhaleRib = 185;
    public const ushort WhaleBone = 186;
    public const ushort ShoreRock = 187;

    // The forest path (decision 0131): trodden earth, a brook, and stones to step over it on; trees of the broadleaf's shape, deep green and gold; and the keepers' waystones, which light as somebody comes by.
    public const ushort ForestPath = 188;
    public const ushort BrookWater = 189;
    public const ushort SteppingStone = 190;
    public const ushort DeepTree = 191;
    public const ushort GoldTree = 192;
    public const ushort Waystone = 193;

    // A mural: it shines once its room is awake, in the room's own colour (TempleView.Source).
    static TileKind Mural(ushort id, string name, string title, Rgba light) => new()
    {
        Id = id, Name = name, Title = title, Layer = TileLayer.Object, Family = "stone", Blocks = true, Light = new LightKind(5, light),
    };

    static TileKind[] WonderKinds() =>
    [
        new() { Id = StarWater, Name = "star-water", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = SleepingStar, Name = "sleeping-star", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = WokenStar, Name = "woken-star", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = StarHeart, Name = "star-heart", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = StarHeartGiven, Name = "star-heart-given", Title = "Star water", Layer = TileLayer.Ground, Family = "shallows" },
        new() { Id = BloomHeart, Name = "bloom-heart", Title = "Stone flower", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = BloomHeartGiven, Name = "bloom-heart-given", Title = "Stone flower", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = CourtWater, Name = "court-water", Title = "Water", Layer = TileLayer.Ground, Family = "water", Edge = true, Rank = 5 },
        new() { Id = CourtWay, Name = "court-way", Title = "Water", Layer = TileLayer.Ground, Family = "water", Edge = true, Rank = 5 },
        new() { Id = CourtWayDry, Name = "court-way-dry", Title = "Stepping stones", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        Mural(MuralGarden, "mural-garden", "Mural of a garden", new Rgba(150, 236, 130)),
        Mural(MuralSun, "mural-sun", "Mural of the sun", new Rgba(255, 206, 110)),
        Mural(MuralCourt, "mural-court", "Mural of water", new Rgba(110, 190, 255)),
        new() { Id = MuralSide, Name = "mural-side", Title = "Mural", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        // Daylight falls on the mirror through a crack in the roof, whatever way it is turned.
        new() { Id = SunGlass, Name = "sun-glass", Title = "Mirror", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = new LightKind(4.5, new Rgba(255, 244, 200)) },
        new() { Id = GrateLid, Name = "grate-lid", Title = "Stone lid", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 260, Drops = "stone" },
        new() { Id = SluiceStone, Name = "sluice-stone", Title = "Sluice stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 260, Drops = "stone" },
        new() { Id = HouseCoffer, Name = "house-coffer", Title = "Stone coffer", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = HouseCofferOpen, Name = "house-coffer-open", Title = "Open coffer", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = HouseChannelAcross, Name = "house-channel-across", Title = "Channel", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = HouseChannelDown, Name = "house-channel-down", Title = "Channel", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = Agave, Name = "agave", Title = "Agave", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 60, Threshold = TreeThreshold },
        new() { Id = DwarfPalm, Name = "dwarf-palm", Title = "Dwarf palm", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 100, Threshold = TreeThreshold, Drops = "palm-wood" },
        new() { Id = DryGrass, Name = "dry-grass", Title = "Dry grass", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Landing, Name = "landing", Title = "Landing", Layer = TileLayer.Ground, Family = "wood", Sky = true, Rank = 5 },
        new() { Id = Tent, Name = "tent", Title = "Tent", Layer = TileLayer.Object, Family = "leaf", Blocks = true },
        new() { Id = TentSide, Name = "tent-side", Title = "Tent", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Unseen = true },
        new() { Id = Campfire, Name = "campfire", Title = "Campfire", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Light = new LightKind(8, new Rgba(255, 190, 120), Flicker: 0.10), Fire = true, Health = 100, Drops = "campfire" },
        new() { Id = CampChest, Name = "camp-chest", Title = "Chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 1, Leaves = "camp-chest-open", Holds = [("torch", 6), ("mushroom", 3), ("bloom", 4)] },
        new() { Id = CampChestOpen, Name = "camp-chest-open", Title = "Open chest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true },
        new() { Id = BeachSand, Name = "beach-sand", Title = "Beach sand", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = SeaWater, Name = "sea-water", Title = "Sea", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true, Rank = 3 },
        new() { Id = WhaleSkull, Name = "whale-skull", Title = "Whale's skull", Layer = TileLayer.Object, Family = "stone", Blocks = true },
        new() { Id = WhaleSide, Name = "whale-side", Title = "Whale's skull", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = WhaleRib, Name = "whale-rib", Title = "Whale's rib", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = WhaleBone, Name = "whale-bone", Title = "Whale's back", Layer = TileLayer.Object, Family = "stone", Flat = true },
        new() { Id = ShoreRock, Name = "shore-rock", Title = "Rock", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = ForestPath, Name = "forest-path", Title = "Trodden earth", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = BrookWater, Name = "brook-water", Title = "Brook", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true, Rank = 3 },
        new() { Id = SteppingStone, Name = "stepping-stone", Title = "Stepping stone", Layer = TileLayer.Ground, Family = "stone", Sky = true, Rank = 3 },
        new() { Id = DeepTree, Name = "deep-tree", Title = "Leaf tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6, Leaves = "tree-stump" },
        new() { Id = GoldTree, Name = "gold-tree", Title = "Golden tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6, Leaves = "tree-stump" },
        new() { Id = Waystone, Name = "waystone", Title = "Waystone", Layer = TileLayer.Object, Family = "stone", Blocks = true },
    ];

    /// <summary>True for a ground of the keepers' house that is laid of the temple's slabs.</summary>
    public static bool IsHouseFloor(ushort ground) => ground is >= BloomHeart and <= CourtWayDry or HouseChannelAcross or HouseChannelDown;

    /// <summary>True for the water of a Starwell, whatever lies on its bottom: walked on, and nothing is built on it.</summary>
    public static bool IsStarWater(ushort ground) => ground is >= StarWater and <= StarHeartGiven;
}
