// The temple's tiles (milestone 19, decisions 0120 and 0121; the owner's choice of tools/mockups/sanctuary.py): its floor, its walls,
// what stands in it, the moss that grows over it, and the waking stone while it sleeps. Tiles.cs is the hub.
//
// Two of them move of themselves. Moss (`moss-carpet`, `moss-thicket`) draws back from fire and grows again in the dark: its state
// says how far it has grown and how far it would (Game.Sim's Overgrowth). And a failing lamp flares and dies by the clock.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    // The floor, open to the sky, and the paving of the way up to it, which is not.
    public const ushort TempleFloor = 107;
    public const ushort TempleFloorBroken = 108;
    public const ushort TempleFloorRuined = 109;
    public const ushort TempleSign = 110;
    public const ushort TempleStar = 111;
    public const ushort TempleChannelAcross = 112;
    public const ushort TempleChannelDown = 113;
    public const ushort TempleSillDown = 114;
    public const ushort TempleSillAcross = 115;
    public const ushort TempleBasin = 116;
    public const ushort OldPaving = 117;
    public const ushort OldPavingBroken = 118;
    // Its walls.
    public const ushort TempleWall = 119;
    // What stands in it.
    public const ushort TempleStub = 120;
    public const ushort TempleKeeper = 121;
    public const ushort TempleKeeperSide = 122;
    public const ushort TempleAltar = 123;
    public const ushort TempleAltarSide = 124;
    public const ushort TemplePillar = 125;
    public const ushort TemplePillarBroken = 126;
    public const ushort TempleLamp = 127;
    public const ushort FireLamp = 128;
    public const ushort DeadLamp = 129;
    public const ushort FailingLamp = 130;
    public const ushort FailingLampOut = 131;
    public const ushort PotRound = 132;
    public const ushort PotTall = 133;
    public const ushort PotWide = 134;
    public const ushort PotSmall = 135;
    public const ushort Potsherds = 136;
    public const ushort FallenStone = 137;
    public const ushort FallenPillarWest = 138;
    public const ushort FallenPillarEast = 139;
    public const ushort TempleCoffer = 140;
    public const ushort TempleCofferOpen = 141;
    // Moss.
    public const ushort MossCarpet = 142;
    public const ushort MossThicket = 143;
    public const ushort MossThicketLow = 144;
    // The waking stone asleep, and free; and a block of the floor it has sent up.
    public const ushort WakingStone = 145;
    public const ushort WakingStoneSide = 146;
    public const ushort FreedStone = 147;
    public const ushort FloorBlock = 148;
    // A pot with torches in it, seen before it is broken; and a torch the stone has drunk the fire of.
    public const ushort PotOfTorches = 149;
    public const ushort SpentTorch = 150;

    // The light of the temple's lamps, and of fire in them.
    static LightKind LampLight => new(5, new Rgba(120, 230, 210));
    static LightKind LampFire => new(6, new Rgba(255, 200, 130), Flicker: 0.05);

    // A pot: one stroke of anything breaks it.
    static TileKind Pot(ushort id, string name, string title, string drops, int least, int most) => new()
    {
        Id = id, Name = name, Title = title, Layer = TileLayer.Object, Family = "clay", Blocks = true, Low = true, Health = 1, Leaves = "potsherds", Drops = drops, DropCount = least, DropsUpTo = most,
    };

    static TileKind[] TempleKinds() =>
    [
        // A slab to a tile, or one over two or four (its look says which, by its place); then in pieces; then mostly gone.
        new() { Id = TempleFloor, Name = "temple-floor", Title = "Temple floor", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = TempleFloorBroken, Name = "temple-floor-broken", Title = "Broken floor", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = TempleFloorRuined, Name = "temple-floor-ruined", Title = "Ruined floor", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        // The lock: a slab with one of four signs (its state says which), and the star in the middle, one picture over seven tiles by seven.
        new() { Id = TempleSign, Name = "temple-sign", Title = "Carved slab", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = TempleStar, Name = "temple-star", Title = "Star in the floor", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true, Across = 7, Down = 7 },
        new() { Id = TempleChannelAcross, Name = "temple-channel-across", Title = "Channel", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = TempleChannelDown, Name = "temple-channel-down", Title = "Channel", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = TempleSillDown, Name = "temple-sill-down", Title = "Sill", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = TempleSillAcross, Name = "temple-sill-across", Title = "Sill", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        // A pool let into the floor: an edge, as every water is.
        new() { Id = TempleBasin, Name = "temple-basin", Title = "Basin", Layer = TileLayer.Ground, Family = "water", Rank = 5, Sky = true, Edge = true, Across = 3, Down = 3 },
        new() { Id = OldPaving, Name = "old-paving", Title = "Old paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        new() { Id = OldPavingBroken, Name = "old-paving-broken", Title = "Broken paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5 },
        // Built as castle stone is (decision 0111), and it comes away whole.
        new() { Id = TempleWall, Name = "temple-wall", Title = "Temple wall", Layer = TileLayer.Wall, Family = "stone", Built = true, Blocks = true, Health = 445, Threshold = 81, Drops = "temple-wall" },
        // A wall that has come down in part: its state says which piece of one it is.
        new() { Id = TempleStub, Name = "temple-stub", Title = "Fallen wall", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 445, Threshold = 81, Drops = "stone", DropCount = 1, DropsUpTo = 2 },
        // The lamp keepers and the altar cannot be taken. Each stands over several tiles: the picture and the light are one tile's, the rest only stop feet.
        new() { Id = TempleKeeper, Name = "temple-keeper", Title = "Lamp keeper", Layer = TileLayer.Object, Family = "stone", Blocks = true, Light = LampLight },
        new() { Id = TempleKeeperSide, Name = "temple-keeper-side", Title = "Lamp keeper", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = TempleAltar, Name = "temple-altar", Title = "Altar", Layer = TileLayer.Object, Family = "stone", Blocks = true, Light = new LightKind(3.5, new Rgba(120, 230, 210)) },
        new() { Id = TempleAltarSide, Name = "temple-altar-side", Title = "Altar", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = TemplePillar, Name = "temple-pillar", Title = "Pillar", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 600, Threshold = 81, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = TemplePillarBroken, Name = "temple-pillar-broken", Title = "Broken pillar", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 445, Threshold = 81, Drops = "stone", DropCount = 1, DropsUpTo = 3 },
        new() { Id = TempleLamp, Name = "temple-lamp", Title = "Temple lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = LampLight },
        // Lamps with fire in them, on the way up: one that burns, one long out, and one that is failing, which is two kinds by turns. Out, its embers are
        // left: they light the moss as it comes back, and are no fire to it.
        new() { Id = FireLamp, Name = "fire-lamp", Title = "Fire lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = LampFire, Fire = true },
        new() { Id = DeadLamp, Name = "dead-lamp", Title = "Dead lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = FailingLamp, Name = "failing-lamp", Title = "Failing lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = LampFire with { Flicker = 0.16 }, Fire = true },
        new() { Id = FailingLampOut, Name = "failing-lamp-out", Title = "Failing lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Light = new LightKind(3.6, new Rgba(118, 62, 38)) },
        // Pots, with something in each.
        Pot(PotRound, "pot-round", "Pot", "gel", 1, 2),
        Pot(PotTall, "pot-tall", "Tall pot", "torch", 1, 3),
        Pot(PotWide, "pot-wide", "Wide pot", "mushroom", 1, 2),
        Pot(PotSmall, "pot-small", "Small pot", "bloom", 1, 2),
        new() { Id = Potsherds, Name = "potsherds", Title = "Potsherds", Layer = TileLayer.Object, Family = "clay", Health = 1, Flat = true },
        new() { Id = FallenStone, Name = "fallen-stone", Title = "Fallen stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 300, Threshold = 60, Drops = "stone", DropCount = 1, DropsUpTo = 2 },
        new() { Id = FallenPillarWest, Name = "fallen-pillar-west", Title = "Fallen pillar", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 445, Threshold = 81, Drops = "stone", DropCount = 2, Piece = 0 },
        new() { Id = FallenPillarEast, Name = "fallen-pillar-east", Title = "Fallen pillar", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 445, Threshold = 81, Drops = "stone", DropCount = 2, Piece = 1 },
        new() { Id = TempleCoffer, Name = "temple-coffer", Title = "Stone coffer", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        new() { Id = TempleCofferOpen, Name = "temple-coffer-open", Title = "Open coffer", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true },
        // Moss over a floor, laid as boards are, over whatever is under it (Overgrowth). A press begun on it clears a tile of it.
        new() { Id = MossCarpet, Name = "moss-carpet", Title = "Moss", Layer = TileLayer.Floor, Family = "moss", Health = 1 },
        // Moss heaped in a way until nobody passes. No tool clears it: it springs back. Fire does; then it is low, and stepped over. It shines a very little, so that what bars the way is seen in the dark.
        new() { Id = MossThicket, Name = "moss-thicket", Title = "Moss thicket", Layer = TileLayer.Object, Family = "moss", Blocks = true, Low = true, Health = 1, Threshold = 1_000_000, Light = new LightKind(2.2, new Rgba(46, 66, 54)) },
        new() { Id = MossThicketLow, Name = "moss-thicket-low", Title = "Moss", Layer = TileLayer.Object, Family = "moss", Unseen = true },
        // The stone while it sleeps (three tiles by two), and once it is free. The fight itself is no tile (Game.Sim's Waking); the blocks it sends up are, for a moment, and are drawn as they rise.
        new() { Id = WakingStone, Name = "waking-stone", Title = "Mossy stone", Layer = TileLayer.Object, Family = "stone", Blocks = true },
        new() { Id = WakingStoneSide, Name = "waking-stone-side", Title = "Mossy stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        new() { Id = FreedStone, Name = "freed-stone", Title = "Freed stone", Layer = TileLayer.Object, Family = "stone", Blocks = true },
        new() { Id = FloorBlock, Name = "floor-block", Title = "Risen slab", Layer = TileLayer.Object, Family = "stone", Blocks = true, Unseen = true },
        Pot(PotOfTorches, "pot-of-torches", "Pot of torches", "torch", 3, 5),
        new() { Id = SpentTorch, Name = "spent-torch", Title = "Spent torch", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "torch" },
    ];

    /// <summary>True for a pot that is whole.</summary>
    public static bool IsPot(ushort obj) => obj is >= PotRound and <= PotSmall or PotOfTorches;

    /// <summary>True for ground moss can spread over: a floor of the temple's, but for its star, its signs and the light in it, which it covers all the same.</summary>
    public static bool IsTempleFloor(ushort ground) => ground is >= TempleFloor and <= TempleSillAcross;
}
