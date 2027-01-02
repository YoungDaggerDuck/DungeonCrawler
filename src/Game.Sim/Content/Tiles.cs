// The table of tile kinds, and flat arrays made from it once for the inner loops (engine guide §8.3).
// An id is a constant here. Tiles are not entities and have no logic.
//
// The temple's are in Tiles.Temple.cs. A new kind of tile is a line here, a picture in the client's art (Game.Client/Art), and whatever its system
// needs. A test checks that every kind has its picture.

using Engine.Graphics;

namespace Game.Content;

public static partial class Tiles
{
    public const ushort None = 0;

    // Ground
    public const ushort EarthGround = 1;
    public const ushort StoneGround = 2;

    // Walls
    public const ushort EarthWall = 3;
    public const ushort StoneWall = 4;

    // Objects
    public const ushort Torch = 5;
    public const ushort Fence = 6;
    public const ushort Roots = 7;
    public const ushort LooseStones = 8;
    public const ushort Workbench = 9;

    // The rock beyond the first area (decision 0037)
    public const ushort RimstoneGround = 10;
    public const ushort RimstoneWall = 11;

    // The ring's biomes and the great wall (decisions 0046 and 0047): a mossy rock on loam, basalt on ash, and
    // deeprock, which nothing digs; and the glowcaps that light mossdeep.
    public const ushort Loam = 12;
    public const ushort Ash = 13;
    public const ushort MossrockWall = 14;
    public const ushort BasaltWall = 15;
    public const ushort DeeprockWall = 16;
    public const ushort Glowcap = 17;

    // What a place gives back (decision 0066): what roots cut and loose stones taken leave, which come back in time.
    public const ushort RootStump = 18;
    public const ushort StoneChips = 19;

    // The plant (decision 0067): moss planted grows through a sprout and a clump into a glowcap.
    public const ushort MossSprout = 20;
    public const ushort MossClump = 21;

    // Natural places (decisions 0070 to 0072): still water and its banks, grass, and grounds open to the sky, each
    // of which looks, ranks and sounds as the ground it is the open-air kind of; the rock a turfed edge is made of;
    // and what grows in those places.
    public const ushort StillWater = 22;
    public const ushort SpringWater = 23;
    public const ushort Silt = 24;
    public const ushort SkySilt = 25;
    public const ushort Grass = 26;
    public const ushort SkyGrass = 27;
    public const ushort SkyPetalfall = 28;
    public const ushort TurfEarthWall = 29;
    public const ushort Flowers = 30;
    public const ushort FlowerStems = 31;
    public const ushort BlossomTree = 32;
    public const ushort BareTree = 33;
    public const ushort Reeds = 34;
    public const ushort PaleLily = 35;
    public const ushort Greatfern = 36;
    public const ushort LeafTree = 37;
    public const ushort Bush = 38;
    public const ushort Boulder = 39;
    public const ushort TallGrass = 40;
    public const ushort Fanleaf = 41;
    public const ushort Birch = 42;
    public const ushort GoldenBirch = 43;
    public const ushort Spruce = 44;
    public const ushort YoungTree = 45;
    public const ushort YoungSpruce = 46;
    public const ushort TreeStump = 47;
    public const ushort Fern = 48;
    public const ushort Pebbles = 49;
    public const ushort Mushrooms = 50;
    public const ushort LeafClump = 51;
    public const ushort CutGrass = 52;
    public const ushort CutFern = 53;
    public const ushort CutBush = 54;
    public const ushort MushroomSpawn = 55;
    public const ushort WhiteFlowers = 56;
    public const ushort PinkFlowers = 57;
    public const ushort VioletFlowers = 58;
    public const ushort MagentaFlowers = 59;
    public const ushort PeachFlowers = 60;
    public const ushort BlueSpikes = 61;
    public const ushort WhiteStems = 62;
    public const ushort PinkStems = 63;
    public const ushort VioletStems = 64;
    public const ushort MagentaStems = 65;
    public const ushort PeachStems = 66;
    public const ushort SpikeStems = 67;
    public const ushort LogWest = 68;
    public const ushort LogMiddle = 69;
    public const ushort LogEast = 70;
    public const ushort LogShortEast = 71;
    public const ushort LogShortWest = 72;
    public const ushort PoolWater = 73;
    public const ushort LilyPads = 74;
    public const ushort CutReeds = 75;
    public const ushort CutFanleaf = 76;
    public const ushort AmberCaps = 77;
    public const ushort AmberSpawn = 78;
    public const ushort SeedGrass = 79;
    public const ushort Pampas = 80;
    public const ushort Foxtails = 81;
    public const ushort Sedge = 82;
    public const ushort CutSeedGrass = 83;
    public const ushort CutPampas = 84;
    public const ushort CutFoxtails = 85;
    public const ushort CutSedge = 86;
    // The meadow's darker grass and bare earth, in patches (decision 0095).
    public const ushort SkyDarkGrass = 87;
    public const ushort SkyEarth = 88;
    public const ushort PicketFence = 89;
    public const ushort WattleFence = 90;
    public const ushort OakFloor = 91;
    public const ushort PalmFloor = 92;
    public const ushort CherryFloor = 93;
    public const ushort PineFloor = 94;
    public const ushort CastleWall = 95;
    public const ushort TimberWall = 96;
    // Doors (decision 0117), each a tile while it is shut and another while it is open.
    public const ushort OakDoor = 97;
    public const ushort OakDoorOpen = 98;
    public const ushort PalmDoor = 99;
    public const ushort PalmDoorOpen = 100;
    public const ushort CherryDoor = 101;
    public const ushort CherryDoorOpen = 102;
    public const ushort PineDoor = 103;
    public const ushort PineDoorOpen = 104;
    public const ushort CastleDoor = 105;
    public const ushort CastleDoorOpen = 106;

    /// <summary>
    /// The kinds of flowers, each of one colour (decision 0087): yellow (`flowers`, the first there was), white, pink,
    /// violet, magenta and peach, and blue spikes; all stand and are walked through (decision 0091). A patch of one colour is a group of one
    /// kind, and what is picked comes back from stems of its own kind, the colour it was.
    /// </summary>
    public static readonly ushort[] FlowerKinds = [Flowers, WhiteFlowers, PinkFlowers, VioletFlowers, MagentaFlowers, PeachFlowers, BlueSpikes, Daisies];

    /// <summary>The stems each kind of flowers leaves, in the order of FlowerKinds.</summary>
    public static readonly ushort[] StemKinds = [FlowerStems, WhiteStems, PinkStems, VioletStems, MagentaStems, PeachStems, SpikeStems, DaisyStems];


    /// <summary>
    /// A tree's health and what a stroke must do to mark it (decision 0086): a stone pick fells one in five strokes, a
    /// wooden pick in fourteen, and a bare hand or a sword rings off it.
    /// </summary>
    public const int TreeHealth = 650, TreeThreshold = 10;

    /// <summary>True for a pad that floats on water (Trick.Pads, decision 0283).</summary>
    public static bool IsPad(ushort thing) => thing is LilyPads or Duckweed or MereLily;

    /// <summary>True for a wall of earth or of peat, under grass or not: what a spade is for (decision 0284).</summary>
    public static bool IsEarthen(ushort wall) => wall != None && All[wall] is { Layer: TileLayer.Wall, Family: "earth" };

    /// <summary>Whether a kind is a tree, of any sort: what an axe is for (decision 0196).</summary>
    public static bool IsTree(TileKind kind) => kind.Family == "bough" && kind.Health == TreeHealth;

    public static readonly TileKind[] All =
    [
        new() { Id = None, Name = "none", Title = "Nothing", Layer = TileLayer.Ground },
        new() { Id = EarthGround, Name = "earth-ground", Title = "Earth", Layer = TileLayer.Ground, Family = "earth", Rank = 1 },
        new() { Id = StoneGround, Name = "stone-ground", Title = "Stone", Layer = TileLayer.Ground, Family = "stone", Rank = 2 },
        new() { Id = EarthWall, Name = "earth-wall", Title = "Earth wall", Layer = TileLayer.Wall, Family = "earth", Under = "earth-ground", Blocks = true, Health = 150, Threshold = 1, Drops = "earth" },
        new() { Id = StoneWall, Name = "stone-wall", Title = "Stone wall", Layer = TileLayer.Wall, Family = "stone", Under = "stone-ground", Blocks = true, Health = 445, Threshold = 81, Drops = "stone" },
        new() { Id = Torch, Name = "torch", Title = "Torch", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "torch", Light = new LightKind(7.5, new Rgba(255, 214, 160), Flicker: 0.06), Fire = true },
        // Fences join each other and walls (decision 0110). This is the ranch's, of boards with crosses.
        new() { Id = Fence, Name = "fence", Title = "Ranch fence", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Joins = true, Health = 40, Drops = "fence" },
        // Roots grow out of earth walls onto the floor beside them. A wooden pick cuts them at a stroke; bare
        // hands take twenty. They block nothing. Cut, they give two or three wood and leave a stump, from which they
        // grow back (decision 0066).
        new() { Id = Roots, Name = "roots", Title = "Roots", Layer = TileLayer.Object, Family = "wood", Health = 40, Drops = "wood", DropCount = 2, DropsUpTo = 3, Flat = true, Leaves = "root-stump" },
        // Stones lying loose at the foot of stone walls and on slate: taken up by hand at a stroke. They leave chips,
        // and in time there are stones there again.
        new() { Id = LooseStones, Name = "loose-stones", Title = "Loose stones", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "stone", Flat = true, Leaves = "stone-chips" },
        // A workbench: what is made at one needs one within reach (Recipes.cs, Crafting). It stops feet and not shots, like a fence.
        new() { Id = Workbench, Name = "workbench", Title = "Workbench", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 60, Drops = "workbench" },
        new() { Id = RimstoneGround, Name = "rimstone-ground", Title = "Rimstone", Layer = TileLayer.Ground, Family = "stone", Rank = 3 },
        // Harder than a stone pick can strike: a copper one breaks it (decision 0180). It is the band round home, and the outermost layer of every mass of rock.
        new() { Id = RimstoneWall, Name = "rimstone-wall", Title = "Rimstone", Layer = TileLayer.Wall, Family = "stone", Under = "rimstone-ground", Blocks = true, Health = RimstoneHealth, Threshold = RimstoneThreshold, Drops = "rimstone" },
        new() { Id = Loam, Name = "loam", Title = "Loam", Layer = TileLayer.Ground, Family = "earth", Rank = 4 },
        new() { Id = Ash, Name = "ash", Title = "Ash", Layer = TileLayer.Ground, Family = "earth", Rank = 5 },
        // A soft rock furred with moss: a stone pick breaks it in a few strikes.
        new() { Id = MossrockWall, Name = "mossrock-wall", Title = "Mossrock wall", Layer = TileLayer.Wall, Family = "stone", Under = "loam", Blocks = true, Health = 300, Threshold = 60, Drops = "stone" },
        // Hard dark rock: a stone pick breaks it, slowly (twenty strikes, where stone takes eight); a wooden pick
        // rings off it.
        new() { Id = BasaltWall, Name = "basalt-wall", Title = "Basalt wall", Layer = TileLayer.Wall, Family = "stone", Under = "ash", Blocks = true, Health = 600, Threshold = 110, Drops = "stone" },
        // The heart of a great mass of rock: an iron pick breaks it (decision 0180). (Tiles.Layers.cs has the ground under it, and the rest of the rock that lies in layers.)
        new() { Id = DeeprockWall, Name = "deeprock-wall", Title = "Deeprock", Layer = TileLayer.Wall, Family = "stone", Under = "deeprock-ground", Blocks = true, Health = DeeprockHealth, Threshold = DeeprockThreshold, Drops = "deeprock" },
        // Mushrooms that glow, at the foot of mossrock: mossdeep's light (decision 0049). Taken up at a stroke for one or
        // two moss (decision 0067). Moss planted grows into one.
        new() { Id = Glowcap, Name = "glowcap", Title = "Glowcap", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "moss", DropsUpTo = 2, Light = new LightKind(4.5, new Rgba(130, 225, 190)) },
        // What roots cut and stones taken leave: flat, giving nothing, and cleared at a stroke, after which nothing comes
        // back there. Left alone, they are roots and stones again in time (Growths.cs).
        new() { Id = RootStump, Name = "root-stump", Title = "Root stump", Layer = TileLayer.Object, Family = "wood", Health = 1, Flat = true },
        new() { Id = StoneChips, Name = "stone-chips", Title = "Stone chips", Layer = TileLayer.Object, Family = "stone", Health = 1, Flat = true },
        // Moss planted on earth or loam (decision 0067): a sprout that lies flat, then a clump that stands, then a glowcap.
        // Taken up before it is grown, it gives back the moss that was planted.
        new() { Id = MossSprout, Name = "moss-sprout", Title = "Moss sprout", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "moss", Flat = true },
        new() { Id = MossClump, Name = "moss-clump", Title = "Moss clump", Layer = TileLayer.Object, Family = "wood", Health = 1, Drops = "moss" },
        // Water that lies still: ground that is an edge (decision 0071). Feet stop at it as at a pit; a shot flies over
        // it; nothing is built on it. It ranks lowest, so every bank bulges over it. The pond's is dark and mossy; a
        // skywell's lies open to the sky and is clear, the sky in it.
        new() { Id = StillWater, Name = "still-water", Title = "Still water", Layer = TileLayer.Ground, Family = "water", Edge = true },
        new() { Id = SpringWater, Name = "spring-water", Title = "Spring water", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true },
        // A pale wet bank, and the same bank in the sun.
        new() { Id = Silt, Name = "silt", Title = "Silt", Layer = TileLayer.Ground, Family = "earth", Rank = 6 },
        new() { Id = SkySilt, Name = "sky-silt", Title = "Sand", Layer = TileLayer.Ground, Family = "earth", Rank = 6, Sky = true },
        // Grass at the light's edge, the same grass under the sky (decision 0072), and grass strewn with fallen petals.
        new() { Id = Grass, Name = "grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Rank = 8 },
        new() { Id = SkyGrass, Name = "sky-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Rank = 8, Sky = true },
        new() { Id = SkyPetalfall, Name = "sky-petalfall", Title = "Petalfall", Layer = TileLayer.Ground, Family = "grass", Rank = 9, Sky = true },
        // Earth with stones in it, under grass (decision 0202; the other two that grass grows on are in Tiles.Turf.cs). It is dug as earth is.
        new() { Id = TurfEarthWall, Name = "turf-earth-wall", Title = "Earth under grass", Layer = TileLayer.Wall, Family = "earth", Under = "earth-ground", Blocks = true, Health = 150, Threshold = 1, Drops = "earth", Also = "stone", AlsoOneIn = 4 },
        // A cluster of blooms on the grass, picked at a stroke for one or two blooms; and the stems picking leaves, which
        // flower again in some minutes (Growths.cs) unless they are cleared at a stroke.
        new() { Id = Flowers, Name = "flowers", Title = "Flowers", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "flower-stems" },
        new() { Id = FlowerStems, Name = "flower-stems", Title = "Flower stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // A tree in bloom, which stands and stops feet; its blossoms are gathered by striking it, one to three falling at
        // the gatherer's feet. A tree gathered is bare, stops feet all the same, and blooms again in some minutes
        // (Growths.cs, decision 0076). A bare tree is felled as any tree is (decision 0086).
        new() { Id = BlossomTree, Name = "blossom-tree", Title = "Blossom tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = 60, Drops = "blossom", DropsUpTo = 3, Leaves = "bare-tree" },
        new() { Id = BareTree, Name = "bare-tree", Title = "Bare tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "cherry-wood", DropCount = 5, DropsUpTo = 7 },
        // Tall reeds on a bank, which a figure walks through; and the pale lily on still water, a pond's own light.
        // Neither can be taken (health 0): a stray swing never puts out a pond's light.
        new() { Id = Reeds, Name = "reeds", Title = "Reeds", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-reeds" },
        new() { Id = PaleLily, Name = "pale-lily", Title = "Pale lily", Layer = TileLayer.Object, Family = "leaf", Flat = true, Light = new LightKind(4, new Rgba(150, 215, 200)) },
        // The skywell's tree, the owner's palms. Felled as a tree is, for palm wood (decision 0109).
        new() { Id = Greatfern, Name = "greatfern", Title = "Palm", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "palm-wood", DropCount = 5, DropsUpTo = 7, Also = "coconut", AlsoOneIn = 2 },
        // What stands in a meadow (review 1 of milestone 16; milestone 17): a tree in leaf, a low bush (shots fly over
        // it), a boulder, and clumps of tall grass a figure walks through. What grows is in the grass and can be taken
        // away (decision 0086): a tree is felled with a pick, slowly, gives wood and is gone, stump and all (the owner, 29 December 2026; decision 0194). (The bush, the
        // boulder and tall grass get theirs when they are repainted, step 8.)
        new() { Id = LeafTree, Name = "leaf-tree", Title = "Leaf tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 5, DropsUpTo = 7 },
        // A bush is cut with a pick for a stick of wood and leaves a cut bush, which stops feet as it did and is a bush
        // again in some minutes (Growths.cs); the cut bush struck again is gone. A boulder is broken with a stone pick
        // for its stone, for good; it stops feet and a shot flies over it. Tall grass is pulled by hand and leaves its
        // stubble, which grows back.
        new() { Id = Bush, Name = "bush", Title = "Bush", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 100, Threshold = TreeThreshold, Drops = "wood", Leaves = "cut-bush" },
        new() { Id = Boulder, Name = "boulder", Title = "Boulder", Layer = TileLayer.Object, Family = "stone", Blocks = true, Low = true, Health = 400, Threshold = 60, Drops = "stone", DropCount = 2, DropsUpTo = 4 },
        new() { Id = TallGrass, Name = "tall-grass", Title = "Tall grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-grass" },
        // The skywell's own plant at the water's edge: broad fans of leaf on short stems, walked through.
        new() { Id = Fanleaf, Name = "fanleaf", Title = "Heartleaf", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-fanleaf" },
        // The meadow's other trees (decision 0078; the owner's pictures): a birch on a white trunk, alone or in twos and
        // threes; a stand of birches turned gold, a kind of its own so that a stand agrees; a spruce, dark, in tiers; and
        // the young of the broad tree and of the spruce, which stand beside the old. Each is felled as a tree is; a
        // young one is slighter, gives less.
        new() { Id = Birch, Name = "birch", Title = "Birch", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6 },
        new() { Id = GoldenBirch, Name = "golden-birch", Title = "Golden birch", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "wood", DropCount = 4, DropsUpTo = 6 },
        new() { Id = Spruce, Name = "spruce", Title = "Spruce", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = TreeHealth, Threshold = TreeThreshold, Drops = "pine-wood", DropCount = 5, DropsUpTo = 7, Also = "fir-resin", AlsoOneIn = 4 },
        new() { Id = YoungTree, Name = "young-tree", Title = "Young tree", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropsUpTo = 2 },
        new() { Id = YoungSpruce, Name = "young-spruce", Title = "Young spruce", Layer = TileLayer.Object, Family = "bough", Blocks = true, Health = 200, Threshold = TreeThreshold, Drops = "pine-wood", DropsUpTo = 2 },
        // What a felled tree leaves: it stops feet, a shot flies over it, and a pick takes it for its wood, for good.
        new() { Id = TreeStump, Name = "tree-stump", Title = "Tree stump", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropsUpTo = 2 },
        // The meadow's undergrowth and what lies in its grass (decisions 0078 and 0086), each a thing on a tile of its own
        // that a hand takes at a stroke: a fern, walked through, which leaves its stub and grows back; pebbles, a stone
        // for the taking; mushrooms, which leave their spawn and fruit again; a clump of broad leaves, which is litter.
        new() { Id = Fern, Name = "fern", Title = "Fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-fern" },
        new() { Id = Pebbles, Name = "pebbles", Title = "Pebbles", Layer = TileLayer.Object, Family = "stone", Health = 1, Drops = "stone" },
        new() { Id = Mushrooms, Name = "mushrooms", Title = "Mushrooms", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "mushroom", DropsUpTo = 2, Flat = true, Leaves = "mushroom-spawn" },
        new() { Id = LeafClump, Name = "leaf-clump", Title = "Leaf clump", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // What they leave: stubble and spawn lie flat and are cleared at a stroke, for good; a cut bush stops feet as the
        // bush did and takes a pick.
        new() { Id = CutGrass, Name = "cut-grass", Title = "Cut grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutFern, Name = "cut-fern", Title = "Cut fern", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutBush, Name = "cut-bush", Title = "Cut bush", Layer = TileLayer.Object, Family = "leaf", Blocks = true, Low = true, Health = 60, Threshold = TreeThreshold },
        new() { Id = MushroomSpawn, Name = "mushroom-spawn", Title = "Mushroom spawn", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // Flowers of the other colours (decision 0087), each as `flowers` is: picked by hand for a bloom or two, leaving
        // stems of its own that flower again the same colour. Each stands, as blue spikes do, and is walked through (decision 0091).
        new() { Id = WhiteFlowers, Name = "flowers-white", Title = "White flowers", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "flower-stems-white" },
        new() { Id = PinkFlowers, Name = "flowers-pink", Title = "Pink flowers", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "flower-stems-pink" },
        new() { Id = VioletFlowers, Name = "flowers-violet", Title = "Violet flowers", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "flower-stems-violet" },
        new() { Id = MagentaFlowers, Name = "flowers-magenta", Title = "Magenta flowers", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "flower-stems-magenta" },
        new() { Id = PeachFlowers, Name = "flowers-peach", Title = "Peach flowers", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "flower-stems-peach" },
        new() { Id = BlueSpikes, Name = "blue-spikes", Title = "Aurora lotus", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "bloom", DropsUpTo = 2, Leaves = "spike-stems" },
        new() { Id = WhiteStems, Name = "flower-stems-white", Title = "Flower stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = PinkStems, Name = "flower-stems-pink", Title = "Flower stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = VioletStems, Name = "flower-stems-violet", Title = "Flower stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = MagentaStems, Name = "flower-stems-magenta", Title = "Flower stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = PeachStems, Name = "flower-stems-peach", Title = "Flower stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = SpikeStems, Name = "spike-stems", Title = "Lotus stems", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // A fallen log (decision 0084): three tiles in a row, or two for a short one, each piece stopping feet and
        // letting a shot over. A pick breaks it; the stroke that breaks one piece takes the whole log, two wood a piece.
        new() { Id = LogWest, Name = "log-west", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, Piece = 0 },
        new() { Id = LogMiddle, Name = "log-middle", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, Piece = 1 },
        new() { Id = LogEast, Name = "log-east", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, Piece = 2 },
        new() { Id = LogShortEast, Name = "log-short-east", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, Piece = 1 },
        new() { Id = LogShortWest, Name = "log-short-west", Title = "Fallen log", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Health = 200, Threshold = TreeThreshold, Drops = "wood", DropCount = 2, Piece = 0 },
        // The meadow's pool (decision 0081): still water under the sky, an edge as every water is, so feet stop at it,
        // a shot crosses it and nothing is built on it. Its pads lie on it and are never taken: no feet reach them.
        new() { Id = PoolWater, Name = "pool-water", Title = "Pool water", Layer = TileLayer.Ground, Family = "water", Edge = true, Sky = true },
        new() { Id = LilyPads, Name = "lily-pads", Title = "Lily pads", Layer = TileLayer.Object, Family = "leaf", Flat = true },
        // What reeds and a fanleaf pulled leave (decision 0086): their stubble, from which each grows back.
        new() { Id = CutReeds, Name = "cut-reeds", Title = "Cut reeds", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutFanleaf, Name = "cut-fanleaf", Title = "Cut heartleaf", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // Amber caps (decision 0085): mushrooms that glow warm on the dim grass round a meadow, its warm light against
        // its cool edge. They lie flat and are a light; picked, they leave their own spawn and fruit again.
        new() { Id = AmberCaps, Name = "amber-caps", Title = "Amber caps", Layer = TileLayer.Object, Family = "leaf", Health = 1, Drops = "mushroom", DropsUpTo = 2, Flat = true, Leaves = "amber-spawn", Light = new LightKind(3, new Rgba(255, 170, 80)) },
        new() { Id = AmberSpawn, Name = "amber-spawn", Title = "Amber spawn", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // The meadow's tall grasses (decision 0093), each as tall grass is: walked through, cleared by hand, leaving a
        // stubble of its own from which it grows back as it was. Sedge grows at the water.
        new() { Id = SeedGrass, Name = "seed-grass", Title = "Seed grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-seed-grass" },
        new() { Id = Pampas, Name = "pampas", Title = "Pampas", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-pampas" },
        new() { Id = Foxtails, Name = "foxtails", Title = "Foxtails", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-foxtails" },
        new() { Id = Sedge, Name = "sedge", Title = "Sedge", Layer = TileLayer.Object, Family = "leaf", Health = 1, Leaves = "cut-sedge" },
        new() { Id = CutSeedGrass, Name = "cut-seed-grass", Title = "Cut grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutPampas, Name = "cut-pampas", Title = "Cut grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutFoxtails, Name = "cut-foxtails", Title = "Cut grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        new() { Id = CutSedge, Name = "cut-sedge", Title = "Cut grass", Layer = TileLayer.Object, Family = "leaf", Health = 1, Flat = true },
        // The meadow's darker grass and bare earth (decision 0095): under the grass, which laps over both.
        new() { Id = SkyDarkGrass, Name = "sky-dark-grass", Title = "Grass", Layer = TileLayer.Ground, Family = "grass", Rank = 7, Sky = true },
        new() { Id = SkyEarth, Name = "sky-earth", Title = "Earth", Layer = TileLayer.Ground, Family = "earth", Rank = 6, Sky = true },
        // The owner's other fences (decision 0110): white pickets, and withies woven round stakes.
        new() { Id = PicketFence, Name = "picket-fence", Title = "Picket fence", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Joins = true, Health = 40, Drops = "picket-fence" },
        new() { Id = WattleFence, Name = "wattle-fence", Title = "Wattle fence", Layer = TileLayer.Object, Family = "wood", Blocks = true, Low = true, Joins = true, Health = 40, Drops = "wattle-fence" },
        // Floors, laid over the ground (decision 0109), each of a wood of its own: a pick takes one up in a stroke or two, by a
        // press begun on it. A bare hand and a sword leave it alone.
        new() { Id = OakFloor, Name = "oak-floor", Title = "Farmhouse boards", Layer = TileLayer.Floor, Family = "wood", Health = 60, Threshold = 10, Drops = "oak-floor" },
        new() { Id = PalmFloor, Name = "palm-floor", Title = "Parquet", Layer = TileLayer.Floor, Family = "wood", Health = 60, Threshold = 10, Drops = "palm-floor" },
        new() { Id = CherryFloor, Name = "cherry-floor", Title = "Herringbone", Layer = TileLayer.Floor, Family = "wood", Health = 60, Threshold = 10, Drops = "cherry-floor" },
        new() { Id = PineFloor, Name = "pine-floor", Title = "Cabin boards", Layer = TileLayer.Floor, Family = "wood", Health = 60, Threshold = 10, Drops = "pine-floor" },
        // Walls that are built (decision 0111): dressed stone, and field stone under oak beams. A wooden pick takes one down
        // slowly, a stone pick in three strokes, and it comes away whole.
        new() { Id = CastleWall, Name = "castle-wall", Title = "Castle wall", Layer = TileLayer.Wall, Family = "stone", Built = true, Blocks = true, Health = 300, Threshold = 20, Drops = "castle-wall" },
        new() { Id = TimberWall, Name = "timber-wall", Title = "Timbered wall", Layer = TileLayer.Wall, Family = "wood", Built = true, Blocks = true, Health = 240, Threshold = 20, Drops = "timber-wall" },
        // Doors (decision 0117): one to each tree's wood, and one bound in iron. Shut, one stops feet, shots, sight and light.
        new() { Id = OakDoor, Name = "oak-door", Title = "Farmhouse door", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 60, Drops = "oak-door", Opens = "oak-door-open" },
        new() { Id = OakDoorOpen, Name = "oak-door-open", Title = "Farmhouse door", Layer = TileLayer.Object, Family = "wood", Health = 60, Drops = "oak-door", Shuts = "oak-door" },
        new() { Id = PalmDoor, Name = "palm-door", Title = "Louvred door", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 60, Drops = "palm-door", Opens = "palm-door-open" },
        new() { Id = PalmDoorOpen, Name = "palm-door-open", Title = "Louvred door", Layer = TileLayer.Object, Family = "wood", Health = 60, Drops = "palm-door", Shuts = "palm-door" },
        new() { Id = CherryDoor, Name = "cherry-door", Title = "Paper door", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 60, Drops = "cherry-door", Opens = "cherry-door-open" },
        new() { Id = CherryDoorOpen, Name = "cherry-door-open", Title = "Paper door", Layer = TileLayer.Object, Family = "wood", Health = 60, Drops = "cherry-door", Shuts = "cherry-door" },
        new() { Id = PineDoor, Name = "pine-door", Title = "Cabin door", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 60, Drops = "pine-door", Opens = "pine-door-open" },
        new() { Id = PineDoorOpen, Name = "pine-door-open", Title = "Cabin door", Layer = TileLayer.Object, Family = "wood", Health = 60, Drops = "pine-door", Shuts = "pine-door" },
        new() { Id = CastleDoor, Name = "castle-door", Title = "Castle door", Layer = TileLayer.Object, Family = "wood", Blocks = true, Health = 120, Drops = "castle-door", Opens = "castle-door-open" },
        new() { Id = CastleDoorOpen, Name = "castle-door-open", Title = "Castle door", Layer = TileLayer.Object, Family = "wood", Health = 120, Drops = "castle-door", Shuts = "castle-door" },
        .. TempleKinds(),
        .. WonderKinds(),
        .. GroveKinds(),
        .. TavernKinds(),
        .. HomeKinds(),
        .. IslandKinds(),
        .. ShoreKinds(),
        .. StillfireKinds(),
        .. LagoonKinds(),
        .. SilverKinds(),
        .. LayerKinds(), .. HollowKinds(),
        .. OreKinds(),
        .. TurfKinds(),
        .. FurnitureKinds(),
        .. SiteKinds(),
        .. MineKinds(),
        .. PropKinds(),
        .. FarKinds(), .. FarThings(),
        .. PlaceKinds(),
        .. HarvestKinds(),
    ];

    static readonly Dictionary<string, TileKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>By id: true for ground no feet stand on (TileKind.Edge), such as still water. A pit is no tile, and not here.</summary>
    public static readonly bool[] IsEdge = [.. All.Select(k => k.Edge)];

    /// <summary>True for ground that is water feet go into (decision 0161).</summary>
    public static readonly bool[] IsWade = [.. All.Select(k => k.Wade)];

    /// <summary>For each kind, whether it is a floor that bears one over what has no footing (TileKind.Bears).</summary>
    public static readonly bool[] Bears = [.. All.Select(k => k.Bears)];

    /// <summary>By id: true for ground open to the sky (TileKind.Sky).</summary>
    public static readonly bool[] IsSky = [.. All.Select(k => k.Sky)];

    /// <summary>By id: what a shut door is once open, and what an open one is once shut; None for all else.</summary>
    public static readonly IReadOnlyList<ushort> OpenOf = [.. All.Select(k => k.Opens.Length > 0 ? byName[k.Opens].Id : None)];
    public static readonly IReadOnlyList<ushort> ShutOf = [.. All.Select(k => k.Shuts.Length > 0 ? byName[k.Shuts].Id : None)];

    /// <summary>By id: true for what burns with fire, which moss draws back from (TileKind.Fire, decision 0121).</summary>
    public static readonly bool[] IsFire = [.. All.Select(k => k.Fire)];

    /// <summary>By id: what a station is while something is made at it, and what one at work is at rest; None for all else (TileKind.Works).</summary>
    public static readonly IReadOnlyList<ushort> AtWorkOf = [.. All.Select(k => k.Works.Length > 0 ? byName[k.Works].Id : None)];
    public static readonly IReadOnlyList<ushort> AtRestOf = [.. All.Select(k => All.FirstOrDefault(r => r.Works == k.Name)?.Id ?? None)];

    /// <summary>By id: true for a chest, which holds things (TileKind.Stores).</summary>
    public static readonly bool[] IsChest = [.. All.Select(k => k.Stores)];

    /// <summary>By id: true for a door that is shut.</summary>
    public static readonly bool[] IsShut = [.. All.Select(k => k.Opens.Length > 0)];

    public static int Count => All.Length;

    /// <summary>True for a door, shut or open.</summary>
    public static bool IsDoor(ushort id) => IsShut[id] || ShutOf[id] != None;

    /// <summary>By id: true for an object that stands over several tiles (TileKind.Wide, Deep).</summary>
    public static readonly bool[] IsBroad = [.. All.Select(k => k.Wide > 1 || k.Deep > 1)];

    /// <summary>
    /// Which part of a thing over several tiles a tile is (decision 0172): how many tiles east of its west end, and how many north of its front
    /// row. The state holds it in its low bits, counted along the front row and then the row behind it; what is over them is the thing's own.
    /// </summary>
    public static (int East, int North) PartOf(ushort tile, byte state)
    {
        int wide = All[tile].Wide, part = state & PartMost;
        return (part % wide, part / wide);
    }

    /// <summary>The state of a part of a thing over several tiles, with what is the thing's own over it (0 to 31).</summary>
    public static byte PartState(ushort tile, int east, int north, int own = 0) => (byte)(north * All[tile].Wide + east | own << 3);

    /// <summary>What is a thing's own in the state of any of its tiles.</summary>
    public static int OwnOf(byte state) => state >> 3;

    /// <summary>The most parts a thing may have, less one.</summary>
    public const int PartMost = 7;

    /// <summary>True for ground feet cannot stand on: none (a pit), or an edge such as still water.</summary>
    public static bool NoFooting(ushort ground) => ground == None || IsEdge[ground];

    public static TileKind Of(ushort id) => All[id];

    /// <summary>The kind with this name, or nothing if there is none.</summary>
    public static TileKind? Named(string name) => byName.GetValueOrDefault(name);

    static Tiles()
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].Id != i) throw new InvalidOperationException($"The tile '{All[i].Name}' is at line {i} of the table but has id {All[i].Id}.");
    }
}
