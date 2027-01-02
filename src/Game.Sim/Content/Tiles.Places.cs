// What the small places are made of (milestone 31; Tiles.cs is the hub): an old farm, a graveyard, a ring of stones, a red wood, a village nobody lives in, the bones of a dragon. What they look like is OpenDrawings.g.cs, written by tools/mockups/export_open.py; which is which, ObjectArt.Open.cs.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    /// <summary>Their grounds: a field that has been turned, pale grass and the bare earth in it under a low sky, grass late in the year, and the leaves that lie on it.</summary>
    public const ushort FirstPlace = BlackCrag + 1, Furrows = FirstPlace, PaleGrass = FirstPlace + 1, PaleEarth = FirstPlace + 2, AutumnGrass = FirstPlace + 3, LeafLitter = FirstPlace + 4;

    /// <summary>What grows and stands on a farm.</summary>
    public const ushort FirstPlaceThing = FirstPlace + 5, Pumpkins = FirstPlaceThing, Melons = FirstPlaceThing + 1, Maize = FirstPlaceThing + 2, Wheat = FirstPlaceThing + 3, TurnipTops = FirstPlaceThing + 4, Scarecrow = FirstPlaceThing + 5, HayBale = FirstPlaceThing + 6, FruitCrate = FirstPlaceThing + 7, StoneWell = FirstPlaceThing + 8, Wheelbarrow = FirstPlaceThing + 9;

    /// <summary>What stands in a graveyard. A mound's state says which it is: fresh 0, grown over 1, open 2.</summary>
    public const ushort Headstone = FirstPlaceThing + 10, GraveMound = FirstPlaceThing + 11, GraveLamp = FirstPlaceThing + 12, GraveCandles = FirstPlaceThing + 13, StoneMourner = FirstPlaceThing + 14, StoneCoffin = FirstPlaceThing + 15, GauntTree = FirstPlaceThing + 16, IronFence = FirstPlaceThing + 17;

    /// <summary>The ring of stones, and what grows in the red wood.</summary>
    public const ushort Menhir = FirstPlaceThing + 18, FallenMenhir = FirstPlaceThing + 19, MenhirGate = FirstPlaceThing + 20, OfferingTable = FirstPlaceThing + 21, Toadstools = FirstPlaceThing + 22, LeafHeap = FirstPlaceThing + 23, RedTree = FirstPlaceThing + 24, FlameTree = FirstPlaceThing + 25;

    /// <summary>What is left in a village; and the bones of a dragon, whose state says which piece a tile has (DragonPlan): those one stops at, and those one walks over.</summary>
    public const ushort BrokenTable = FirstPlaceThing + 26, ToppledChair = FirstPlaceThing + 27, OldCupboard = FirstPlaceThing + 28, ColdHearth = FirstPlaceThing + 29, FallenRoof = FirstPlaceThing + 30, BrokenCart = FirstPlaceThing + 31, LyingWheel = FirstPlaceThing + 32, OldSign = FirstPlaceThing + 33, Cobweb = FirstPlaceThing + 34, DragonBones = FirstPlaceThing + 35, DragonFingers = FirstPlaceThing + 36;

    /// <summary>Flowers of a meadow that has been let be, several to a tile.</summary>
    public const ushort WildPoppies = FirstPlaceThing + 37, Cornflowers = FirstPlaceThing + 38, Buttercups = FirstPlaceThing + 39, Lupins = FirstPlaceThing + 40, RoseLupins = FirstPlaceThing + 41, MeadowPinks = FirstPlaceThing + 42;

    public const ushort LastPlaceThing = MeadowPinks;

    /// <summary>What a house is of that nobody has mended for a lifetime: timbered walls gone grey and green, grey boards, and the stones of a crypt with moss in their joints.</summary>
    public const ushort OldTimberWall = LastPlaceThing + 1, OldBoards = LastPlaceThing + 2, OldCastleWall = LastPlaceThing + 3;

    /// <summary>The reef that came up (an idea for the islands of the people with tails): its sand, its weed underfoot, its rock; and what grows and stands on it.</summary>
    public const ushort ReefSand = OldCastleWall + 1, EelGrass = OldCastleWall + 2, CoralRockWall = OldCastleWall + 3, FirstReefThing = OldCastleWall + 4, KelpTree = FirstReefThing, KelpTuft = FirstReefThing + 1, SeaFan = FirstReefThing + 2, HornCoral = FirstReefThing + 3, PlateCoral = FirstReefThing + 4, Anemone = FirstReefThing + 5,
        PearlLamp = FirstReefThing + 6, ReefJelly = FirstReefThing + 7, ShellHouse = FirstReefThing + 8, ReefTotem = FirstReefThing + 9, SeaStar = FirstReefThing + 10, LastReefThing = SeaStar, ReefPool = SeaStar + 1;

    /// <summary>The rift, which is ground that is an edge; the ground of a place where it is always night, and the river in it that carries the sky. Heather; a nest as large as a room, and a feather that came out of it.</summary>
    public const ushort Rift = ReefPool + 1, NightGrass = ReefPool + 2, StarRiver = ReefPool + 3, FirstHeathThing = ReefPool + 4, Heather = FirstHeathThing, GreatNest = FirstHeathThing + 1, GreatFeather = FirstHeathThing + 2, LastHeathThing = GreatFeather;

    /// <summary>A wall of reeds tied between poles, and what stands about a hut of them.</summary>
    public const ushort ReedWall = LastHeathThing + 1, FirstMarshThing = LastHeathThing + 2, ReedSheaf = FirstMarshThing, EelTrap = FirstMarshThing + 1, DryingNet = FirstMarshThing + 2, LastMarshThing = DryingNet;

    /// <summary>What somebody has begun in the marble and not finished.</summary>
    public const ushort FirstMarbleThing = LastMarshThing + 1, MarbleFace = FirstMarbleThing, MarbleHand = FirstMarbleThing + 1, MarbleBust = FirstMarbleThing + 2, Scaffold = FirstMarbleThing + 3, CarversTools = FirstMarbleThing + 4, MarbleChips = FirstMarbleThing + 5, LastMarbleThing = MarbleChips;

    /// <summary>A stone to step on in the river that carries the sky: as one in the brook, but of the water it stands in.</summary>
    public const ushort StarStone = LastMarbleThing + 1;

    /// <summary>True for the ground of a place where it is always night.</summary>
    public static bool IsNight(ushort ground) => ground is NightGrass or StarRiver or StarStone;

    /// <summary>True for the ground of the reef.</summary>
    public static bool IsReef(ushort ground) => ground is ReefSand or EelGrass or ReefPool;

    /// <summary>True for the ground of a place under a low sky: a graveyard, a village that is empty.</summary>
    public static bool IsPale(ushort ground) => ground is PaleGrass or PaleEarth;

    /// <summary>True for the ground of the red wood.</summary>
    public static bool IsAutumn(ushort ground) => ground is AutumnGrass or LeafLitter;

    static TileKind[] PlaceKinds() =>
    [
        new() { Id = Furrows, Name = "furrows", Title = "Field", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = PaleGrass, Name = "pale-grass", Title = "Pale grass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 8 },
        new() { Id = PaleEarth, Name = "pale-earth", Title = "Earth", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 6 },
        new() { Id = AutumnGrass, Name = "autumn-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 8 },
        new() { Id = LeafLitter, Name = "leaf-litter", Title = "Fallen leaves", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 6 },
        new() { Id = Pumpkins, Name = "pumpkins", Title = "Pumpkins", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Melons, Name = "melons", Title = "Melons", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Maize, Name = "maize", Title = "Maize", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Wheat, Name = "wheat", Title = "Wheat", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = TurnipTops, Name = "turnip-tops", Title = "Turnips", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = Scarecrow, Name = "scarecrow", Title = "Scarecrow", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 100, Drops = "wood" },
        new() { Id = HayBale, Name = "hay-bale", Title = "Hay", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 60 },
        new() { Id = FruitCrate, Name = "fruit-crate", Title = "Crate", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 60, Drops = "wood" },
        new() { Id = StoneWell, Name = "stone-well", Title = "Well", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Deep = 2, Health = 0 },
        new() { Id = Wheelbarrow, Name = "wheelbarrow", Title = "Barrow", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 60, Drops = "wood" },
        new() { Id = Headstone, Name = "headstone", Title = "Headstone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 200, Threshold = 20, Drops = "stone" },
        new() { Id = GraveMound, Name = "grave-mound", Title = "Grave", Layer = TileLayer.Object, Family = "earth", Health = 120 },
        new() { Id = GraveLamp, Name = "grave-lamp", Title = "Lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 200, Light = new LightKind(6.4, new Rgba(226, 176, 110), 0.12) },
        new() { Id = GraveCandles, Name = "grave-candles", Title = "Candles", Layer = TileLayer.Object, Family = "stone", Health = 1, Light = new LightKind(4.4, new Rgba(218, 176, 126), 0.25) },
        new() { Id = StoneMourner, Name = "stone-mourner", Title = "Statue", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 600, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = StoneCoffin, Name = "stone-coffin", Title = "Coffin", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 2, Health = 600, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = GauntTree, Name = "gaunt-tree", Title = "Dead tree", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 3, DropsUpTo = 5 },
        new() { Id = IronFence, Name = "iron-fence", Title = "Iron fence", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Joins = true, Health = 200, Threshold = 20 },
        new() { Id = Menhir, Name = "menhir", Title = "Standing stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 0 },
        new() { Id = FallenMenhir, Name = "fallen-menhir", Title = "Fallen stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 2, Health = 0 },
        new() { Id = MenhirGate, Name = "menhir-gate", Title = "Stone gate", Layer = TileLayer.Object, Family = "stone", Wide = 3, Health = 0 },
        new() { Id = OfferingTable, Name = "offering-table", Title = "Stone table", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Wide = 2, Health = 0 },
        new() { Id = Toadstools, Name = "toadstools", Title = "Toadstools", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "mushroom" },
        new() { Id = LeafHeap, Name = "leaf-heap", Title = "Heap of leaves", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        FarTree(RedTree, "red-tree", "Red tree"), FarTree(FlameTree, "flame-tree", "Tree"),
        new() { Id = BrokenTable, Name = "broken-table", Title = "Table", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 60, Drops = "wood" },
        new() { Id = ToppledChair, Name = "toppled-chair", Title = "Chair", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 30, Drops = "wood" },
        new() { Id = OldCupboard, Name = "old-cupboard", Title = "Cupboard", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 60, Drops = "wood" },
        new() { Id = ColdHearth, Name = "cold-hearth", Title = "Hearth", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Health = 400, Threshold = 20, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = FallenRoof, Name = "fallen-roof", Title = "Beams", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 100, Drops = "wood" },
        new() { Id = BrokenCart, Name = "broken-cart", Title = "Cart", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 60, Drops = "wood" },
        new() { Id = LyingWheel, Name = "lying-wheel", Title = "Wheel", Layer = TileLayer.Object, Family = "wood", Health = 30, Drops = "wood" },
        new() { Id = OldSign, Name = "old-sign", Title = "Sign", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 30, Drops = "wood" },
        new() { Id = Cobweb, Name = "cobweb", Title = "Cobweb", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = DragonBones, Name = "dragon-bones", Title = "Bones of a dragon", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 20 },
        new() { Id = DragonFingers, Name = "dragon-fingers", Title = "Bones of a dragon", Layer = TileLayer.Object, Family = "stone", Health = 200, Threshold = 20 },
        .. new[] { ("wild-poppies", "Poppies"), ("cornflowers", "Cornflowers"), ("buttercups", "Buttercups"), ("lupins", "Lupins"), ("rose-lupins", "Rose lupins"), ("meadow-pinks", "Pinks") }.Select((f, i) => new TileKind { Id = (ushort)(WildPoppies + i), Name = f.Item1, Title = f.Item2, Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom" }),
        new() { Id = OldTimberWall, Name = "old-timber-wall", Title = "Old timbered wall", Layer = TileLayer.Wall, Family = "wood", Built = true, Blocks = true, Health = 160, Threshold = 10, Drops = "wood" },
        new() { Id = OldBoards, Name = "old-boards", Title = "Old boards", Layer = TileLayer.Floor, Family = "wood", Health = 30, Threshold = 10, Drops = "wood", Bears = true },
        new() { Id = OldCastleWall, Name = "old-castle-wall", Title = "Old stone wall", Layer = TileLayer.Wall, Family = "stone", Built = true, Blocks = true, Health = 400, Threshold = 40, Drops = "stone" },
        new() { Id = ReefSand, Name = "reef-sand", Title = "Reef sand", Layer = TileLayer.Ground, Family = "earth", Sky = true, Rank = 5 },
        new() { Id = EelGrass, Name = "eel-grass", Title = "Eelgrass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 8 },
        new() { Id = CoralRockWall, Name = "coral-rock-wall", Title = "Coral rock", Layer = TileLayer.Wall, Family = "stone", Blocks = true, Health = 400, Threshold = 20, Under = "reef-sand", Drops = "stone" },
        new() { Id = KelpTree, Name = "kelp-tree", Title = "Kelp", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Health = TreeHealth / 2, Threshold = 10 },
        new() { Id = KelpTuft, Name = "kelp-tuft", Title = "Weed", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = SeaFan, Name = "sea-fan", Title = "Sea fan", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = 120 },
        new() { Id = HornCoral, Name = "horn-coral", Title = "Coral", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 120 },
        new() { Id = PlateCoral, Name = "plate-coral", Title = "Coral", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 120 },
        new() { Id = Anemone, Name = "anemone", Title = "Anemone", Layer = TileLayer.Object, Family = "leaf", Health = 1, Light = new LightKind(2.6, new Rgba(60, 170, 150)) },
        new() { Id = PearlLamp, Name = "pearl-lamp", Title = "Pearl lamp", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 200, Light = new LightKind(6.0, new Rgba(150, 205, 226)) },
        new() { Id = ReefJelly, Name = "reef-jelly", Title = "Jelly", Layer = TileLayer.Object, Family = "leaf", Health = 0, Light = new LightKind(4.4, new Rgba(120, 150, 220), 0.1) },
        new() { Id = ShellHouse, Name = "shell-house", Title = "Shell house", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 3, Deep = 2, Health = 0 },
        new() { Id = ReefTotem, Name = "reef-totem", Title = "Reef standard", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Light = new LightKind(2.8, new Rgba(120, 180, 210)) },
        new() { Id = SeaStar, Name = "sea-star", Title = "Star", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = ReefPool, Name = "reef-pool", Title = "Reef pool", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = 4 },
        new() { Id = Rift, Name = "rift", Title = "Rift", Layer = TileLayer.Ground, Family = "earth", Edge = true, Sky = true, Rank = 0 },
        new() { Id = NightGrass, Name = "night-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Sky = true, Rank = 8 },
        new() { Id = StarRiver, Name = "star-river", Title = "Star water", Layer = TileLayer.Ground, Family = "sea", Edge = true, Sky = true, Rank = 4 },
        new() { Id = Heather, Name = "heather", Title = "Heather", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom" },
        new() { Id = GreatNest, Name = "great-nest", Title = "A great nest", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 3, Deep = 2, Health = 0 },
        new() { Id = GreatFeather, Name = "great-feather", Title = "A great feather", Layer = TileLayer.Object, Family = "leaf", Health = 1 },
        new() { Id = ReedWall, Name = "reed-wall", Title = "Wall of reeds", Layer = TileLayer.Wall, Family = "wood", Built = true, Blocks = true, Health = 120, Threshold = 10, Drops = "wood" },
        new() { Id = ReedSheaf, Name = "reed-sheaf", Title = "Cut reeds", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 20 },
        new() { Id = EelTrap, Name = "eel-trap", Title = "Eel trap", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 20 },
        new() { Id = DryingNet, Name = "drying-net", Title = "Net", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Wide = 2, Health = 30 },
        new() { Id = MarbleFace, Name = "marble-face", Title = "A face in the marble", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 4, Deep = 2, Health = 0 },
        new() { Id = MarbleHand, Name = "marble-hand", Title = "A hand of marble", Layer = TileLayer.Object, Family = "stone", Blocks = true, Wide = 2, Health = 0 },
        new() { Id = MarbleBust, Name = "marble-bust", Title = "A bust", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 200, Threshold = 20 },
        new() { Id = Scaffold, Name = "scaffold", Title = "Scaffold", Layer = TileLayer.Object, Family = "wood", Blocks = true, Wide = 3, Health = 200 },
        new() { Id = CarversTools, Name = "carvers-tools", Title = "A carver's tools", Layer = TileLayer.Object, Family = "wood", Health = 1 },
        new() { Id = MarbleChips, Name = "marble-chips", Title = "Chips of marble", Layer = TileLayer.Object, Family = "stone", Health = 1 },
        new() { Id = StarStone, Name = "star-stone", Title = "Stepping stone", Layer = TileLayer.Ground, Family = "stone", Sky = true, Rank = 4 },
    ];
}
