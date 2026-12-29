// What stands, grows and lies in the hollows of the harder rock (milestone 25, decision 0182; Tiles.cs is the hub, Tiles.Layers.cs has the rock itself). The looks are the owner's choice of 28 December 2026 (tools/mockups/shells.py), and the names are theirs to give anew.
//
//   rimstone   still water in small pools, level with the floor; dripstone; nests of cave pearls; two mint-green plants with water in them, and few flowers
//   slate      shells and prints in the stone of the floor, and shells in the front of a wall; leaves of slate; a fern rolled up like the shells
//   deeprock   crystals out of the floor and the walls, in four colours; round stones, shut and broken open
//   and two rare rooms: a forest that turned to stone, with leaves of opal, and a garden of flowers of stone
//
// Whatever is of stone is taken with a pick, a stone one at the least, so that what one sets down at home can be taken up again with any; whatever grows is taken by hand and comes back (Growths.cs).

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort RimstonePool = 341, Dripstone = 342, CavePearls = 343, PearlNest = 344, Dewleaf = 345, CutDewleaf = 346, Cupleaf = 347, CutCupleaf = 348, CoralCup = 349, CutCoralCup = 350, FloatingDewleaf = 351;
    public const ushort ShellWall = 352, OpalShellWall = 353, StoneShell = 354, OpalShell = 355, StonePrint = 356, GreatFossil = 357, SlateLeaf = 358, Curlfern = 359, CutCurlfern = 360;
    public const ushort OpalTree = 361, StoneTrunk = 362, StoneLength = 363, StoneStump = 364, StonewoodFloor = 365, StonewoodWall = 366;
    public const ushort RoundStone = 367;

    /// <summary>The kinds there are four of, a colour each (Hues.cs), one number after another from these.</summary>
    public const ushort CrystalFirst = 368, SmallCrystalFirst = 372, CrystalSeedFirst = 376, CrystalWallFirst = 380, GeodeFirst = 384, StoneFlowerFirst = 388;

    /// <summary>The marbles where they lie in a hall of their own: the same floor, with light in it (decision 0183).</summary>
    public const ushort WhiteMarbleHall = 392, RoseMarbleHall = 393, NavyMarbleHall = 394;

    /// <summary>Sandstone laid bare under the open sky, along the walls of an oasis (decision 0185).</summary>
    public const ushort SkySandstone = 395;

    /// <summary>The sand of an oasis where the wind has carried it in under the rock round it (decision 0185).</summary>
    public const ushort BlownSand = 396;

    /// <summary>The state of the floor of a hollow in harder rock, as generation laid it: it has a faint light of its own there (the client's Glimmer), which what is dug out has not.</summary>
    public const byte OfAHollow = 1;

    /// <summary>The grounds of rock, by name, on which a crystal grows.</summary>
    public static readonly string[] RockGrounds = ["stone-ground", "rimstone-ground", "slate-ground", "deeprock-ground", "sandstone-ground", "sky-sandstone", "column-ground", "white-marble-ground", "rose-marble-ground", "navy-marble-ground", "sky-white-marble", "sky-rose-marble", "sky-navy-marble"];

    /// <summary>True for one of the kinds there are four of, a colour each, that begin with this one; and which colour it is.</summary>
    public static bool OfHues(ushort kind, ushort first) => kind >= first && kind < first + 4;

    // What is of stone: a stone pick breaks it in a stroke or three.
    const int StoneThreshold = 60, StoneHealth = 200;

    static TileKind[] HollowKinds() =>
    [
        // Rimstone. The pool is still water: feet stop at it, and it glows, as if there were day under it.
        new() { Id = RimstonePool, Name = "rimstone-pool", Title = "Rimstone pool", Layer = TileLayer.Ground, Family = "water", Rank = 1, Edge = true, Light = new LightKind(2.7, new Rgba(24, 62, 64)) },
        new() { Id = Dripstone, Name = "dripstone", Title = "Dripstone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = StoneHealth, Threshold = StoneThreshold, Drops = "rimstone", DropsUpTo = 2 },
        new() { Id = CavePearls, Name = "cave-pearls", Title = "Cave pearls", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "cave-pearl", DropsUpTo = 3, Leaves = "pearl-nest", Light = new LightKind(2.6, new Rgba(96, 116, 112)) },
        new() { Id = PearlNest, Name = "pearl-nest", Title = "Empty nest", Layer = TileLayer.Object, Family = "stone", Health = 1 },
        Plant(Dewleaf, "dewleaf", "Dewleaf"), Cut(CutDewleaf, "dewleaf", "Dewleaf"), Plant(Cupleaf, "cupleaf", "Cupleaf"), Cut(CutCupleaf, "cupleaf", "Cupleaf"),
        Plant(CoralCup, "coral-cup", "Coral cup") with { Light = new LightKind(1.8, new Rgba(88, 70, 62)) }, Cut(CutCoralCup, "coral-cup", "Coral cup"),
        new() { Id = FloatingDewleaf, Name = "floating-dewleaf", Title = "Dewleaf", Layer = TileLayer.Object, Family = "leaf" },

        // Slate. A shell is in the stone, whether of the floor, where one walks over it, or of a wall, which gives it up with the block.
        new() { Id = ShellWall, Name = "slate-shell-wall", Title = "Slate with a shell", Layer = TileLayer.Wall, Family = "stone", Under = "slate-ground", Blocks = true, Health = SlateHealth, Threshold = SlateThreshold, Drops = "slate", Also = "stone-shell", AlsoOneIn = 1 },
        new() { Id = OpalShellWall, Name = "slate-opal-wall", Title = "Slate with an opal shell", Layer = TileLayer.Wall, Family = "stone", Under = "slate-ground", Blocks = true, Health = SlateHealth, Threshold = SlateThreshold, Drops = "slate", Also = "opal-shell", AlsoOneIn = 1 },
        InStone(StoneShell, "stone-shell", "Stone shell"), InStone(OpalShell, "opal-shell", "Opal shell") with { Light = new LightKind(1.6, new Rgba(44, 62, 78)) }, InStone(StonePrint, "stone-print", "Print in stone"),
        InStone(GreatFossil, "great-fossil", "Great fossil") with { Wide = 2, Deep = 2, Health = 2 * StoneHealth, Light = new LightKind(3.2, new Rgba(56, 70, 96)) },
        new() { Id = SlateLeaf, Name = "slate-leaf", Title = "Leaf of slate", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = StoneHealth, Threshold = StoneThreshold, Drops = "slate", DropsUpTo = 2 },
        Plant(Curlfern, "curlfern", "Curlfern"), Cut(CutCurlfern, "curlfern", "Curlfern"),

        // The stone forest: what stands there is felled as a tree is, with a pick that breaks slate.
        new() { Id = OpalTree, Name = "opal-tree", Title = "Opal tree", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = SlateHealth, Threshold = SlateThreshold, Drops = "stonewood", DropCount = 4, DropsUpTo = 6, Also = "opal", AlsoOneIn = 2, Leaves = "stone-stump", Light = new LightKind(5.2, new Rgba(66, 108, 114)) },
        new() { Id = StoneTrunk, Name = "stone-trunk", Title = "Stone trunk", Layer = TileLayer.Object, Family = "stone", Blocks = true, Health = SlateHealth, Threshold = SlateThreshold, Drops = "stonewood", DropCount = 2, DropsUpTo = 4 },
        new() { Id = StoneLength, Name = "stone-length", Title = "Length of stone trunk", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = SlateHealth / 2, Threshold = SlateThreshold, Drops = "stonewood", DropsUpTo = 2 },
        new() { Id = StoneStump, Name = "stone-stump", Title = "Stone stump", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = SlateHealth / 2, Threshold = SlateThreshold, Drops = "stonewood" },
        new() { Id = StonewoodFloor, Name = "stonewood-floor", Title = "Stonewood floor", Layer = TileLayer.Floor, Family = "stone", Health = 60, Drops = "stonewood-floor" },
        new() { Id = StonewoodWall, Name = "stonewood-wall", Title = "Stonewood wall", Layer = TileLayer.Wall, Family = "stone", Built = true, Blocks = true, Health = 500, Threshold = StoneThreshold, Drops = "stonewood-wall" },

        // Deeprock. What is in a round stone nobody knows before it is broken (Hoards.cs).
        new() { Id = RoundStone, Name = "round-stone", Title = "Round stone", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = StoneHealth, Threshold = StoneThreshold, Hoard = "round-stone" },
        .. Hues.Names.SelectMany(OfHue).OrderBy(k => k.Id), // (kind by kind, and in each its four colours)

        Hall(WhiteMarbleHall, "white-marble", "White marble"), Hall(RoseMarbleHall, "rose-marble", "Rose marble"), Hall(NavyMarbleHall, "navy-marble", "Navy marble"),
        new() { Id = SkySandstone, Name = "sky-sandstone", Title = "Sandstone", Layer = TileLayer.Ground, Family = "stone", Rank = 3, Sky = true },
        new() { Id = BlownSand, Name = "blown-sand", Title = "Sand", Layer = TileLayer.Ground, Family = "earth", Rank = 6 },
    ];

    // A crystal large, small and just come up, out of a wall, in a round stone that lies open, and at the heart of a flower of stone: all of one colour. The small one is what a seed grows into, and neither stops feet; the large ones grew where no one was.
    static TileKind[] OfHue(string hue, int k)
    {
        string title = Hues.Titles[k], item = hue + "-crystal";
        Rgba light = Hues.Lights[k];
        return
        [
            new() { Id = (ushort)(CrystalFirst + k), Name = "crystal-" + hue, Title = title + " crystal", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = StoneHealth, Threshold = StoneThreshold, Drops = item, DropCount = 2, DropsUpTo = 3, Light = new LightKind(3.8, light) },
            new() { Id = (ushort)(SmallCrystalFirst + k), Name = "crystal-small-" + hue, Title = title + " crystal", Layer = TileLayer.Object, Family = "stone", Health = StoneHealth / 2, Threshold = StoneThreshold, Drops = item, DropsUpTo = 2, Light = new LightKind(3.0, light) },
            new() { Id = (ushort)(CrystalSeedFirst + k), Name = "crystal-seed-" + hue, Title = "Young crystal", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = item, Light = new LightKind(1.4, Hues.Dimmed(k, 4)) },
            new() { Id = (ushort)(CrystalWallFirst + k), Name = "deeprock-crystal-wall-" + hue, Title = "Deeprock with crystals", Layer = TileLayer.Wall, Family = "stone", Under = "deeprock-ground", Blocks = true, Health = DeeprockHealth, Threshold = DeeprockThreshold, Drops = "deeprock", Also = item, AlsoOneIn = 1, Light = new LightKind(3.4, light) },
            new() { Id = (ushort)(GeodeFirst + k), Name = "geode-" + hue, Title = "Geode", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = StoneHealth, Threshold = StoneThreshold, Drops = Gems.InHue(k), DropsUpTo = 2, Light = new LightKind(2.2, Hues.Dimmed(k, 6)) },
            new() { Id = (ushort)(StoneFlowerFirst + k), Name = "stone-flower-" + hue, Title = title + " stone flower", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "stone-flower-" + hue, Light = new LightKind(1.9, Hues.Dimmed(k, 5)) },
        ];
    }

    // What grows is taken by hand, gives itself, and leaves something that grows back.
    static TileKind Plant(ushort id, string name, string title) => new() { Id = id, Name = name, Title = title, Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = name, Leaves = "cut-" + name };
    static TileKind Cut(ushort id, string name, string title) => new() { Id = id, Name = "cut-" + name, Title = "Cut " + title.ToLowerInvariant(), Layer = TileLayer.Object, Family = "leaf", Health = 1 };

    // What lies in the stone of a floor: one walks over it.
    static TileKind InStone(ushort id, string name, string title) => new() { Id = id, Name = name, Title = title, Layer = TileLayer.Object, Family = "stone", Health = StoneHealth, Threshold = StoneThreshold, Drops = name };

    static TileKind Hall(ushort id, string name, string title) => new() { Id = id, Name = "sky-" + name, Title = title, Layer = TileLayer.Ground, Family = "stone", Rank = 6, Sky = true };
}
