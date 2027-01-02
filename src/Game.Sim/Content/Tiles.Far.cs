// The far lands (milestone 30; Tiles.cs is the hub): what the ground and the rock are of in Whitefell, the snow land; in Reedmere, the marsh; and in the Underglow, the land of mushrooms. What grows and stands there is in the files named for each.

using Engine;
using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    const ushort FirstFar = LastProp + 1;

    /// <summary>Whitefell: snow, the ice of a pond, and pale grass with rime on it where the wind has laid it bare; rock with snow on its back, and ice, which is rock there.</summary>
    public const ushort Snow = FirstFar, PondIce = FirstFar + 1, FrozenEarth = FirstFar + 2, SnowRockWall = FirstFar + 3, IceWall = FirstFar + 4;

    /// <summary>Reedmere: the sedge of the marsh, wet peat, and water feet go into; banks of peat with sedge on them.</summary>
    public const ushort MarshGrass = FirstFar + 5, Peat = FirstFar + 6, BogWater = FirstFar + 7, PeatWall = FirstFar + 8;

    /// <summary>The Underglow: earth with pale threads all through it, and its rock.</summary>
    public const ushort Threadsoil = FirstFar + 9, GillrockWall = FirstFar + 10;

    /// <summary>What grows and stands in Whitefell: firs bowed under snow, old and young; rocks, a log (two tiles) and a stump with snow on them; ice in spikes; dead grass with rime on it, crocuses of two colours, and a sprig with berries.</summary>
    public const ushort FirstFarThing = FirstFar + 11 + IsleGrounds, SnowFir = FirstFarThing, YoungSnowFir = FirstFarThing + 1, SnowBoulder = FirstFarThing + 2, IceSpikes = FirstFarThing + 3, SnowLog = FirstFarThing + 4, SnowStump = FirstFarThing + 5, RimeGrass = FirstFarThing + 6,
        Crocus = FirstFarThing + 7, BlueCrocus = FirstFarThing + 8, Frostberry = FirstFarThing + 9, SnowTree = FirstFarThing + 10, IceHole = FirstFarThing + 11, Igloo = FirstFarThing + 12, LoadedSled = FirstFarThing + 13, Snowman = FirstFarThing + 14;

    /// <summary>And in Reedmere: willows, drowned trees, a log and a stump, cattails, long grass, broad leaves, flowers of four sorts, and duckweed on the water.</summary>
    public const ushort Willow = FirstFarThing + 15, DrownedTree = FirstFarThing + 16, MarshLog = FirstFarThing + 17, MarshStump = FirstFarThing + 18, Cattails = FirstFarThing + 19, MarshTuft = FirstFarThing + 20, MarshDock = FirstFarThing + 21, Loosestrife = FirstFarThing + 22,
        BlueFlag = FirstFarThing + 23, MarshMarigold = FirstFarThing + 24, CottonGrass = FirstFarThing + 25, Duckweed = FirstFarThing + 26, MereLily = FirstFarThing + 27, Punt = FirstFarThing + 28;

    /// <summary>And in the Underglow, each in four colours, blue, violet, teal and rose: mushrooms as high as trees, middling ones, small ones; and puffballs, lanterns on bent stalks (teal, violet) and pale ferns.</summary>
    public const ushort GreatCap = FirstFarThing + 29, MiddlingCap = GreatCap + 4, SmallCaps = MiddlingCap + 4, Puffball = SmallCaps + 4, LanternStalk = Puffball + 1, LanternStalkViolet = LanternStalk + 1, PaleFern = LanternStalk + 2;

    /// <summary>The grounds and the rock of the islands that have a land of their own: cinder, lava and obsidian.</summary>
    public const ushort IsleGrounds = 10, Cinder = FirstFar + 11, Lava = FirstFar + 12, ObsidianWall = FirstFar + 13, CityPaving = FirstFar + 14, Mosaic = FirstFar + 15, CityWall = FirstFar + 16, IvoryRock = FirstFar + 17, CityGrass = FirstFar + 18, JungleGrass = FirstFar + 19, JungleWall = FirstFar + 20;

    /// <summary>And what stands on them: burnt trees, black glass, a cone that breathes, a skull with horns, and a sword for somebody as high as a house.</summary>
    public const ushort BurntTree = PaleFern + 1, GlassSpikes = PaleFern + 2, Vent = PaleFern + 3, HornedSkull = PaleFern + 4, GreatSword = PaleFern + 5,
        Column = PaleFern + 6, BrokenColumn = PaleFern + 7, FallenColumn = PaleFern + 8, CityGate = PaleFern + 9, StoneFace = PaleFern + 10, CityBasin = PaleFern + 11, Cypress = PaleFern + 12,
        Banana = PaleFern + 13, ShieldLeaf = PaleFern + 14, Pineapple = PaleFern + 15, Banyan = PaleFern + 16, RedCoral = PaleFern + 17, BrainCoral = PaleFern + 18, TubeCoral = PaleFern + 19, Hammock = PaleFern + 20, Hibiscus = PaleFern + 21, GoldHibiscus = PaleFern + 22, Lighthouse = PaleFern + 23, SeaBench = PaleFern + 24;

    /// <summary>Which of its four colours the Underglow has at a tile, blue, violet, teal or rose: a neighbourhood's, some nine tiles across, so that what grows there, the threads in the ground and the light are of one.</summary>
    public static int UnderglowHue(int tx, int ty) => Math.Clamp((int)(Noise.VNoise(tx / 9.0, ty / 9.0, 0x3EA1) * 5.2 - 0.6), 0, 3);

    /// <summary>The last of what stands in the far lands.</summary>
    public const ushort LastFarThing = SeaBench;

    /// <summary>Boards out into the water of Reedmere: a landing as the oasis has one (Tiles.Landing), that stands in another water.</summary>
    public const ushort BogLanding = LastFarThing + 1;

    /// <summary>The middle of a gate of the ruined city, which one walks through: the gate's own picture, whose feet stand on the tiles to either side of it (CityGate).</summary>
    public const ushort CityArch = LastFarThing + 2;

    /// <summary>Rocks that stand in the magma of the isle of fire, on one tile, and great ones over two.</summary>
    public const ushort LavaRock = LastFarThing + 3, LavaCrag = LastFarThing + 4;

    /// <summary>Where Whitefell comes down to the sea (Biomes.Far.cs): black sand, and the shallows over it; on the sand ice the sea has thrown up, splinters, pieces, and great ones over two tiles; in the water plates of it, on one tile and over two, and hills of ice over two.</summary>
    public const ushort RimeSand = LastFarThing + 5, RimeShallows = LastFarThing + 6, ShoreIce = LastFarThing + 7, IcePiece = LastFarThing + 8, GreatIce = LastFarThing + 9, Floe = LastFarThing + 10, GreatFloe = LastFarThing + 11, Iceberg = LastFarThing + 12;

    /// <summary>More trees of the far lands, built as the broadleaf is (decision 0276): one that snow lies on, one that moss hangs from, and three that bear fruit.</summary>
    public const ushort SnowyTree = LastFarThing + 13, MossyTree = LastFarThing + 14, AppleTree = LastFarThing + 15, PearTree = LastFarThing + 16, PlumTree = LastFarThing + 17;

    /// <summary>And what grows low under the sky, in the meadows at home as on the isles (decision 0279): dock, long leaves each with a pale rib, and daisies; and what is left of each that is taken.</summary>
    public const ushort LongLeaf = LastFarThing + 18, CutLongLeaf = LastFarThing + 19, Daisies = LastFarThing + 20, DaisyStems = LastFarThing + 21;

    /// <summary>Where the isle of fire comes down to the sea (Biomes.Far.cs): sand of black glass and cinders, and the shallows over it; on it pale stones so light that they float, and black rock of the isle's own, on one tile and great over two, there and in the water.</summary>
    public const ushort CinderSand = LastFarThing + 22, CinderShallows = LastFarThing + 23, Pumice = LastFarThing + 24, BlackRock = LastFarThing + 25, BlackCrag = LastFarThing + 26;

    /// <summary>True for a ground of any of the far lands, the isles and the shores of their own.</summary>
    public static bool IsFarGround(ushort ground) => ground is >= FirstFar and < FirstFarThing or RimeSand or CinderSand;

    /// <summary>True for a ground of the fire's shore: of the coast as the others are.</summary>
    public static bool IsFireShore(ushort ground) => ground is CinderSand or CinderShallows;

    /// <summary>True for a ground of the cold shore: of the coast as the warm one's are.</summary>
    public static bool IsColdShore(ushort ground) => ground is RimeSand or RimeShallows;

    /// <summary>True for a ground of warm sand, a beach's, a valley's, an oasis's or what lies under a coast's rock: where there is snow there is none (decision 0278).</summary>
    public static bool IsWarmSand(ushort ground) => ground is ShoreSand or DriftSand or SkySilt or SkySandstone or BeachSand;

    /// <summary>True for shallows of the open sea, over whichever sand.</summary>
    public static bool IsShallows(ushort ground) => ground is SeaShallows or RimeShallows or CinderShallows;

    public static bool IsLanding(ushort ground) => ground is Landing or BogLanding;

    /// <summary>True for a ground of Whitefell, which has a cold day of its own.</summary>
    public static bool IsRuinIsle(ushort ground) => ground is CityPaving or Mosaic or CityGrass;

    /// <summary>True for a ground of the isle of fire.</summary>
    public static bool IsFireIsle(ushort ground) => ground is Cinder or Lava;

    /// <summary>True for a ground of Reedmere.</summary>
    public static bool IsReedmere(ushort ground) => ground is MarshGrass or Peat or BogWater or BogLanding;

    /// <summary>True for a ground of Whitefell.</summary>
    public static bool IsWhitefell(ushort ground) => ground is Snow or PondIce or FrozenEarth;

    static TileKind[] FarKinds() =>
    [
        new() { Id = Snow, Name = "snow", Title = "Snow", Layer = TileLayer.Ground, Family = "snow", Rank = 9, Sky = true },
        new() { Id = PondIce, Name = "pond-ice", Title = "Ice", Layer = TileLayer.Ground, Family = "ice", Rank = 1, Sky = true },
        new() { Id = FrozenEarth, Name = "frozen-earth", Title = "Frozen earth", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = SnowRockWall, Name = "snow-rock-wall", Title = "Rock under snow", Layer = TileLayer.Wall, Family = "snow", Under = "snow", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
        new() { Id = IceWall, Name = "ice-wall", Title = "Ice", Layer = TileLayer.Wall, Family = "ice", Under = "pond-ice", Blocks = true, Health = 300, Threshold = 60, Drops = "ice" },

        new() { Id = MarshGrass, Name = "marsh-grass", Title = "Sedge", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = Peat, Name = "peat", Title = "Peat", Layer = TileLayer.Ground, Family = "mud", Rank = 5, Sky = true },
        new() { Id = BogWater, Name = "bog-water", Title = "Bog water", Layer = TileLayer.Ground, Family = "bog", Wade = true, Sky = true },
        new() { Id = PeatWall, Name = "peat-wall", Title = "Peat bank", Layer = TileLayer.Wall, Family = "earth", Under = "peat", Blocks = true, Health = 150, Threshold = 1, Drops = "peat", Also = "amber", AlsoOneIn = 26 },

        new() { Id = Threadsoil, Name = "threadsoil", Title = "Threadsoil", Layer = TileLayer.Ground, Family = "threads", Rank = 5 },
        new() { Id = GillrockWall, Name = "gillrock-wall", Title = "Gillrock", Layer = TileLayer.Wall, Family = "stone", Under = "threadsoil", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
        new() { Id = Cinder, Name = "cinder", Title = "Cinder", Layer = TileLayer.Ground, Family = "cinder", Rank = 6, Sky = true },
        new() { Id = Lava, Name = "lava", Title = "Lava", Layer = TileLayer.Ground, Family = "lava", Edge = true, Rank = 1, Sky = true },
        new() { Id = ObsidianWall, Name = "obsidian-wall", Title = "Obsidian", Layer = TileLayer.Wall, Family = "stone", Under = "cinder", Blocks = true, Health = 900, Threshold = 140, Drops = "obsidian" },
        new() { Id = CityPaving, Name = "city-paving", Title = "City paving", Layer = TileLayer.Ground, Family = "stone", Rank = 5, Sky = true },
        new() { Id = Mosaic, Name = "mosaic", Title = "Mosaic", Layer = TileLayer.Ground, Family = "stone", Rank = 4, Sky = true },
        new() { Id = CityWall, Name = "city-wall", Title = "City wall", Layer = TileLayer.Wall, Family = "stone", Built = true, Blocks = true, Health = 600, Threshold = 60, Drops = "stone" },
        new() { Id = IvoryRock, Name = "ivory-rock", Title = "Ivory stone", Layer = TileLayer.Wall, Family = "stone", Under = "city-paving", Blocks = true, Health = 500, Threshold = 60, Drops = "ivory-stone" },
        new() { Id = CityGrass, Name = "city-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = JungleGrass, Name = "jungle-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = JungleWall, Name = "jungle-wall", Title = "Overgrown rock", Layer = TileLayer.Wall, Family = "stone", Under = "jungle-grass", Blocks = true, Health = 500, Threshold = 60, Drops = "stone" },
    ];

    // One sort of mushroom in its four colours, each with the light it gives.
    static IEnumerable<TileKind> Caps(ushort first, string name, string title, double reach, int health, int threshold, bool blocks, string drops, int count, int upTo, string also = "", bool again = false) => new[] { ("blue", new Rgba(128, 202, 252)), ("violet", new Rgba(192, 154, 255)), ("teal", new Rgba(118, 240, 208)), ("rose", new Rgba(255, 156, 206)) }
        .Select((c, k) => new TileKind { Id = (ushort)(first + k), Name = $"{c.Item1}-{name}", Title = $"{char.ToUpperInvariant(c.Item1[0])}{c.Item1[1..]} {title.ToLowerInvariant()}", Layer = TileLayer.Object, Family = blocks ? "wood" : "leaf", Blocks = blocks, Health = health, Threshold = threshold, Light = new LightKind(reach, c.Item2), Drops = drops, DropCount = count, DropsUpTo = upTo, Also = also, AlsoOneIn = 1, Leaves = again ? $"cut-{c.Item1}-{name}" : "" });

    // What stands there, in the order of their numbers.
    static TileKind[] FarThings() =>
    [
        new() { Id = SnowFir, Name = "snow-fir", Title = "Fir", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 5, DropsUpTo = 7, Also = "fir-resin", AlsoOneIn = 2 },
        new() { Id = YoungSnowFir, Name = "young-snow-fir", Title = "Young fir", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth / 2, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 2, DropsUpTo = 3, Also = "fir-resin", AlsoOneIn = 5 },
        new() { Id = SnowBoulder, Name = "snow-boulder", Title = "Boulder", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4, Also = "snowball", AlsoOneIn = 2 },
        new() { Id = IceSpikes, Name = "ice-spikes", Title = "Ice", Layer = TileLayer.Object, Family = "ice", Blocks = true, Low = true, Health = 200, Threshold = 20, Drops = "frost-shard", Light = new LightKind(1.8, new Rgba(16, 36, 56)), DropsUpTo = 2 },
        new() { Id = SnowLog, Name = "snow-log", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 200, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = SnowStump, Name = "snow-stump", Title = "Stump", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "pine-wood" },
        new() { Id = RimeGrass, Name = "rime-grass", Title = "Frosted grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-rime-grass" },
        new() { Id = Crocus, Name = "crocus", Title = "Crocuses", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Also = "saffron", AlsoOneIn = 2, Leaves = "cut-crocus" },
        new() { Id = BlueCrocus, Name = "blue-crocus", Title = "Blue crocuses", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Also = "saffron", AlsoOneIn = 2, Leaves = "cut-blue-crocus" },
        new() { Id = Frostberry, Name = "frostberry", Title = "Frostberries", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "frostberries", DropsUpTo = 3, Leaves = "picked-frostberry" },
        new() { Id = SnowTree, Name = "snow-tree", Title = "Bare tree", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6 },
        new() { Id = IceHole, Name = "ice-hole", Title = "Hole in the ice", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Flat = true, Health = 0 },
        new() { Id = Igloo, Name = "igloo", Title = "Snow house", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Deep = 2, Health = 0, Light = new LightKind(3.4, new Rgba(190, 120, 60), 0.25) },
        new() { Id = LoadedSled, Name = "loaded-sled", Title = "Sled", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 200, Drops = "pine-wood" },
        new() { Id = Snowman, Name = "snowman", Title = "Snowman", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 120, Drops = "snowball", DropCount = 5, DropsUpTo = 8 },
        new() { Id = Willow, Name = "willow", Title = "Willow", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 5, DropsUpTo = 7 },
        new() { Id = DrownedTree, Name = "drowned-tree", Title = "Dead tree", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 3, DropsUpTo = 5 },
        new() { Id = MarshLog, Name = "marsh-log", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = MarshStump, Name = "marsh-stump", Title = "Stump", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood" },
        new() { Id = Cattails, Name = "cattails", Title = "Cattails", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "cattail", DropsUpTo = 2, Leaves = "cut-cattails" },
        new() { Id = MarshTuft, Name = "marsh-tuft", Title = "Marsh grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-marsh-tuft" },
        new() { Id = MarshDock, Name = "marsh-dock", Title = "Dock", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-marsh-dock" },
        new() { Id = Loosestrife, Name = "loosestrife", Title = "Loosestrife", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "cut-loosestrife" },
        new() { Id = BlueFlag, Name = "blue-flag", Title = "Blue flag", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "cut-blue-flag" },
        new() { Id = MarshMarigold, Name = "marsh-marigold", Title = "Marsh marigold", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "cut-marsh-marigold" },
        new() { Id = CottonGrass, Name = "cotton-grass", Title = "Cotton grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "cotton-grass", DropsUpTo = 2, Leaves = "cut-cotton-grass" },
        new() { Id = Duckweed, Name = "duckweed", Title = "Duckweed", Layer = TileLayer.Object, Family = "leaf", Flat = true, Health = 0 },
        new() { Id = MereLily, Name = "mere-lily", Title = "Water lily", Layer = TileLayer.Object, Family = "leaf", Flat = true, Health = 0 },
        new() { Id = Punt, Name = "punt", Title = "Punt", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 0, Light = new LightKind(3.0, new Rgba(210, 160, 80)) },
        // (A great one is felled as a tree is, for the wood of its stalk and the skin of its hat; small ones are picked, and come again.)
        .. Caps(GreatCap, "great-cap", "Great cap", 6.2, TreeHealth, TreeThreshold, true, "stalk-wood", 3, 5, "cap-leather"), .. Caps(MiddlingCap, "cap", "Cap", 4.2, 200, 20, true, "mushroom", 1, 2, "stalk-wood"),
        .. Caps(SmallCaps, "small-caps", "Small caps", 2.8, 1, 0, false, "mushroom", 1, 2, again: true),
        new() { Id = Puffball, Name = "puffball", Title = "Puffballs", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "spore-dust", DropsUpTo = 2, Leaves = "cut-puffball" },
        new() { Id = LanternStalk, Name = "lantern-stalk", Title = "Lantern stalk", Layer = TileLayer.Object, Family = "leaf", Health = 1, Light = new LightKind(4.4, new Rgba(90, 240, 200)), Drops = "lantern-bulb", Leaves = "cut-lantern-stalk" },
        new() { Id = LanternStalkViolet, Name = "lantern-stalk-violet", Title = "Violet lantern stalk", Layer = TileLayer.Object, Family = "leaf", Health = 1, Light = new LightKind(4.4, new Rgba(186, 140, 255)), Drops = "lantern-bulb", Leaves = "cut-lantern-stalk-violet" },
        new() { Id = PaleFern, Name = "pale-fern", Title = "Pale fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "fiddleheads", Leaves = "cut-pale-fern" },
        new() { Id = BurntTree, Name = "burnt-tree", Title = "Burnt tree", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "charwood", DropCount = 2, DropsUpTo = 4, Light = new LightKind(2.2, new Rgba(120, 48, 20)) },
        new() { Id = GlassSpikes, Name = "glass-spikes", Title = "Obsidian", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "obsidian", DropsUpTo = 2 },
        new() { Id = Vent, Name = "vent", Title = "Vent", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Light = new LightKind(3.0, new Rgba(140, 56, 22)), Drops = "sulphur", DropsUpTo = 2 },
        new() { Id = HornedSkull, Name = "horned-skull", Title = "Horned skull", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 200 },
        new() { Id = GreatSword, Name = "great-sword", Title = "A giant's sword", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Health = 0 },
        new() { Id = Column, Name = "column", Title = "Column", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 800, Threshold = 100, Drops = "ivory-stone", DropCount = 3, DropsUpTo = 5, Also = "marble-dust", AlsoOneIn = 2 },
        new() { Id = BrokenColumn, Name = "broken-column", Title = "Broken column", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 100, Drops = "ivory-stone", DropCount = 2, DropsUpTo = 3, Also = "marble-dust", AlsoOneIn = 2 },
        new() { Id = FallenColumn, Name = "fallen-column", Title = "Fallen column", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 2, Health = 400, Threshold = 100, Drops = "ivory-stone", DropCount = 2, DropsUpTo = 3, Also = "old-gold", AlsoOneIn = 9 },
        new() { Id = CityGate, Name = "city-gate", Title = "Gate", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Health = 0 },
        new() { Id = StoneFace, Name = "stone-face", Title = "A great stone face", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Deep = 2, Health = 0 },
        new() { Id = CityBasin, Name = "city-basin", Title = "Basin", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 3, Deep = 2, Health = 0 },
        new() { Id = Cypress, Name = "cypress", Title = "Cypress", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "cypress-wood", DropCount = 4, DropsUpTo = 6 },
        new() { Id = Banana, Name = "banana", Title = "Banana plant", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Health = 1, Drops = "bananas", DropCount = 2, DropsUpTo = 4, Leaves = "picked-banana" },
        new() { Id = ShieldLeaf, Name = "shield-leaf", Title = "Shield leaf", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-shield-leaf" },
        new() { Id = Pineapple, Name = "pineapple", Title = "Pineapple", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "pineapple", Leaves = "cut-pineapple" },
        new() { Id = Banyan, Name = "banyan", Title = "Banyan", Layer = TileLayer.Object, Family = "wood", Blocks = true, Wide = 4, Deep = 2, Health = 0 },
        new() { Id = RedCoral, Name = "red-coral", Title = "Red coral", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true, Health = 100, Drops = "coral", DropsUpTo = 2 },
        new() { Id = BrainCoral, Name = "brain-coral", Title = "Brain coral", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true, Health = 100, Drops = "coral", DropsUpTo = 2 },
        new() { Id = TubeCoral, Name = "tube-coral", Title = "Tube coral", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Sunk = true, Health = 100, Drops = "coral", DropsUpTo = 2 },
        new() { Id = Hammock, Name = "hammock", Title = "Hammock", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 3, Health = 0 },
        new() { Id = Hibiscus, Name = "hibiscus", Title = "Hibiscus", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "cut-hibiscus" },
        new() { Id = GoldHibiscus, Name = "gold-hibiscus", Title = "Golden hibiscus", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "cut-gold-hibiscus" },
        new() { Id = Lighthouse, Name = "lighthouse", Title = "Lighthouse", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Deep = 2, Health = 0 },
        new() { Id = SeaBench, Name = "sea-bench", Title = "Bench", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 100, Threshold = TreeThreshold, Drops = "wood" },
        new() { Id = BogLanding, Name = "bog-landing", Title = "Landing", Layer = TileLayer.Ground, Family = "wood", Sky = true, Rank = 5 },
        new() { Id = CityArch, Name = "city-arch", Title = "Gate", Layer = TileLayer.Object, Family = "stone", Wide = 3, Health = 0 },
        new() { Id = LavaRock, Name = "lava-rock", Title = "Rock", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = LavaCrag, Name = "lava-crag", Title = "Crag", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Health = 700, Threshold = 60, Drops = "stone", DropCount = 3, DropsUpTo = 6 },
        new() { Id = RimeSand, Name = "rime-sand", Title = "Black sand", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 5 },
        new() { Id = RimeShallows, Name = "rime-shallows", Title = "Shallows", Layer = TileLayer.Ground, Family = "sea", Wade = true, Sky = true, Rank = -1 },
        new() { Id = ShoreIce, Name = "shore-ice", Title = "Splinters of ice", Layer = TileLayer.Object, Family = "ice", Health = 1, Drops = "frost-shard" },
        new() { Id = IcePiece, Name = "ice-piece", Title = "Ice", Layer = TileLayer.Object, Family = "ice", Blocks = true, Low = true, Health = 200, Threshold = 20, Drops = "ice" },
        new() { Id = GreatIce, Name = "great-ice", Title = "Ice", Layer = TileLayer.Object, Family = "ice", Blocks = true, Low = true, Wide = 2, Health = 400, Threshold = 20, Drops = "ice", DropCount = 2, DropsUpTo = 3 },
        new() { Id = Floe, Name = "floe", Title = "Floe", Layer = TileLayer.Object, Family = "ice", Blocks = true, Low = true, Health = 200, Threshold = 20, Drops = "ice" },
        new() { Id = GreatFloe, Name = "great-floe", Title = "Floe", Layer = TileLayer.Object, Family = "ice", Blocks = true, Low = true, Wide = 2, Health = 400, Threshold = 20 },
        new() { Id = Iceberg, Name = "iceberg", Title = "Iceberg", Layer = TileLayer.Object, Family = "ice", Blocks = true, Wide = 2, Health = 700, Threshold = 20 },
        FarTree(SnowyTree, "snowy-tree", "Tree under snow"), FarTree(MossyTree, "mossy-tree", "Mossy tree"), Bearing(AppleTree, "apple-tree", "Apple tree", "apple"), Bearing(PearTree, "pear-tree", "Pear tree", "pear"), Bearing(PlumTree, "plum-tree", "Plum tree", "plum"),
        new() { Id = LongLeaf, Name = "long-leaf", Title = "Dock", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-long-leaf" },
        new() { Id = CutLongLeaf, Name = "cut-long-leaf", Title = "Cut dock", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = Daisies, Name = "daisies", Title = "Daisies", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", Leaves = "daisy-stems" },
        new() { Id = DaisyStems, Name = "daisy-stems", Title = "Daisy stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CinderSand, Name = "cinder-sand", Title = "Black sand", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 5 },
        new() { Id = CinderShallows, Name = "cinder-shallows", Title = "Shallows", Layer = TileLayer.Ground, Family = "sea", Wade = true, Sky = true, Rank = -1 },
        new() { Id = Pumice, Name = "pumice", Title = "Pumice", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "pumice", DropCount = 1 },
        new() { Id = BlackRock, Name = "black-rock", Title = "Rock", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = BlackCrag, Name = "black-crag", Title = "Crag", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Health = 700, Threshold = 60, Drops = "stone", DropCount = 3, DropsUpTo = 6 },
    ];

    // One that bears fruit: that is picked by hand, and the tree stands on without it until it has more (decision 0282), as a blossom tree does.
    static TileKind Bearing(ushort id, string name, string title, string fruit) => FarTree(id, name, title) with { Health = 1, Threshold = 0, Drops = fruit, DropCount = 2, DropsUpTo = 4, Leaves = "picked-" + name };

    static TileKind FarTree(ushort id, string name, string title) => new() { Id = id, Name = name, Title = title, Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 5, DropsUpTo = 7 };
}
