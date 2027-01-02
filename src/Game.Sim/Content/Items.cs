// The table of item kinds (engine guide §8.2, §8.3). An id is a constant here. Content never reaches up: an
// item names the tile it places by string, and a tile names the item it drops by string. A test checks that
// every such name is answered, and that every item has its picture.
//
// A new item is a line here, an icon in the client's art (Game.Client/Art/ItemArt.cs), and whatever the
// system that uses it needs.

namespace Game.Content;

public static partial class Items
{
    public const ushort None = 0;
    public const ushort WoodPick = 1;
    public const ushort Earth = 2;
    public const ushort Stone = 3;
    public const ushort Torch = 4;
    public const ushort Fence = 5;
    public const ushort WoodSword = 6;
    public const ushort WoodBow = 7;
    public const ushort Moss = 8;
    public const ushort MossHood = 9;
    public const ushort MossTunic = 10;
    public const ushort MossLeggings = 11;
    public const ushort PebbleCharm = 12;
    public const ushort Wood = 13;
    public const ushort StonePick = 14;
    public const ushort StoneSword = 15;
    public const ushort Workbench = 16;
    public const ushort Bloom = 17;
    public const ushort Blossom = 18;
    public const ushort Mushroom = 19;
    public const ushort PalmWood = 20;
    public const ushort CherryWood = 21;
    public const ushort PineWood = 22;
    public const ushort PicketFence = 23;
    public const ushort WattleFence = 24;
    public const ushort OakFloor = 25;
    public const ushort PalmFloor = 26;
    public const ushort CherryFloor = 27;
    public const ushort PineFloor = 28;
    public const ushort CastleWall = 29;
    public const ushort TimberWall = 30;
    public const ushort Gel = 31;
    public const ushort Ember = 32;
    public const ushort OakDoor = 33;
    public const ushort PalmDoor = 34;
    public const ushort CherryDoor = 35;
    public const ushort PineDoor = 36;
    public const ushort CastleDoor = 37;
    public const ushort TempleWall = 38;
    public const ushort GlowcapCrown = 39;
    public const ushort StoneMask = 40;
    public const ushort BloomWand = 41;
    public const ushort BreachWand = 42;

    // What the Blushgrove gives (decision 0138): new tea leaves, picked there; the old man's flask; the Blossom set; what the koi bring; and the old cherry's heart, taken in as it is given.
    public const ushort TeaLeaves = 43;
    public const ushort TeaFlask = 44;
    public const ushort BlossomHat = 45;
    public const ushort BlossomRobe = 46;
    public const ushort BlossomSandals = 47;
    public const ushort KoiPearl = 48;
    public const ushort CherryHeart = 49;
    public const ushort Coin = 50;
    public const ushort Lantern = 51;
    public const ushort FryingPan = 52;
    public const ushort Cheese = 53;
    public const ushort RedPepper = 54;
    public const ushort PlumJug = 55;
    public const ushort GlowRing = 56;
    public const ushort OldBoot = 57;
    public const ushort WoolBall = 58;
    public const ushort MusicBox = 59;
    public const ushort RavenCloak = 60;
    public const ushort MoleDie = 61;

    // What the lines of errands have to do with (decision 0156), and the fish, raw and grilled, a line each of Fishes.cs (decision 0157).
    public const ushort OldRod = 62;
    public const ushort GoodRod = 63;
    public const ushort ShipsBell = 64;
    public const ushort Whisker = 65;
    public const ushort Campfire = 66;
    public const ushort SailorsKnot = 67;
    public const ushort FirstFish = 68;
    public static readonly ushort FirstGrilled = (ushort)(FirstFish + Fishes.All.Length);

    // What Birger's twenty errands give (decision 0159): seven things for the line, what he wore, his father's coin, soup, a bowl for one fish, and at last his own rod.
    public static readonly ushort FirstTackle = (ushort)(FirstGrilled + Fishes.All.Length), FishersHat = (ushort)(FirstTackle + 7), Waders = (ushort)(FirstTackle + 8), LuckyCoin = (ushort)(FirstTackle + 9), FishSoup = (ushort)(FirstTackle + 10), FishBowl = (ushort)(FirstTackle + 11), BirgersRod = (ushort)(FirstTackle + 12);

    // What the green book has to do with (decision 0158): the flowers, a line each of Flowers.cs, and then the book itself, what Agnete brews, and her wreath.
    public static readonly ushort FirstFlower = (ushort)(BirgersRod + 1);
    public static readonly ushort GreenBook = (ushort)(FirstFlower + Flowers.All.Length), Salve = (ushort)(GreenBook + 1), Tonic = (ushort)(GreenBook + 2), NightDrops = (ushort)(GreenBook + 3), FlowerWreath = (ushort)(GreenBook + 4), OldLetter = (ushort)(GreenBook + 5), EarHorn = (ushort)(GreenBook + 6), FirstPot = (ushort)(GreenBook + 7);

    // What the shore gives, and what is made of that (decision 0168).
    public static readonly ushort SeaLetter = (ushort)(FirstPot + Flowers.All.Length), FloatGreen = (ushort)(SeaLetter + 1), FloatAmber = (ushort)(SeaLetter + 2), FloatBlue = (ushort)(SeaLetter + 3), OldIron = (ushort)(SeaLetter + 4), Driftwood = (ushort)(SeaLetter + 5), Pearl = (ushort)(SeaLetter + 6),
        MoonPearl = (ushort)(SeaLetter + 7), CaptainsHat = (ushort)(SeaLetter + 8), Cutlass = (ushort)(SeaLetter + 9), Harpoon = (ushort)(SeaLetter + 10), CaptainsCompass = (ushort)(SeaLetter + 11), JellyJar = (ushort)(SeaLetter + 12), GullWhistle = (ushort)(SeaLetter + 13), CrabClaw = (ushort)(SeaLetter + 14),
        SeaChart = (ushort)(SeaLetter + 15), ShellHorn = (ushort)(SeaLetter + 16), PearlString = (ushort)(SeaLetter + 17), MoonPendant = (ushort)(SeaLetter + 18), LampGreen = (ushort)(SeaLetter + 19), LampAmber = (ushort)(SeaLetter + 20), LampBlue = (ushort)(SeaLetter + 21), DriftFloor = (ushort)(SeaLetter + 22),
        CopperOre = (ushort)(SeaLetter + 23), TinOre = (ushort)(SeaLetter + 24), SilverOre = (ushort)(SeaLetter + 25), ShipBiscuit = (ushort)(SeaLetter + 26), PiratesGun = (ushort)(SeaLetter + 27), Bullets = (ushort)(SeaLetter + 28),
        SeaChest = (ushort)(SeaLetter + 29), CaptainsChest = (ushort)(SeaLetter + 30);

    // What the border of Mossdeep and the Cinderways gives (decisions 0172 to 0176).
    public static readonly ushort BasaltColumn = (ushort)(CaptainsChest + 1);
    public static readonly ushort SpringStone = (ushort)(CaptainsChest + 2), Emberheart = (ushort)(CaptainsChest + 3), Moonheart = (ushort)(CaptainsChest + 4);

    // What the layers of rock give, and the picks that break them (decision 0180).
    public static readonly ushort CopperPick = (ushort)(CaptainsChest + 5), BronzePick = (ushort)(CaptainsChest + 6), IronPick = (ushort)(CaptainsChest + 7), Rimstone = (ushort)(CaptainsChest + 8), Slate = (ushort)(CaptainsChest + 9), Deeprock = (ushort)(CaptainsChest + 10),
        Sandstone = (ushort)(CaptainsChest + 11), WhiteMarble = (ushort)(CaptainsChest + 12), RoseMarble = (ushort)(CaptainsChest + 13), NavyMarble = (ushort)(CaptainsChest + 14), IronOre = (ushort)(CaptainsChest + 15);

    /// <summary>And what their hollows give (decision 0182; Items.Hollows.cs): what grows there, what lies in the stone, and four kinds of each thing of crystal, a colour each, in the order of Hues.</summary>
    public static readonly ushort CavePearl = (ushort)(CaptainsChest + 16), Dewleaf = (ushort)(CaptainsChest + 17), Cupleaf = (ushort)(CaptainsChest + 18), CoralCup = (ushort)(CaptainsChest + 19), Curlfern = (ushort)(CaptainsChest + 20),
        StoneShell = (ushort)(CaptainsChest + 21), OpalShell = (ushort)(CaptainsChest + 22), StonePrint = (ushort)(CaptainsChest + 23), GreatFossil = (ushort)(CaptainsChest + 24), Stonewood = (ushort)(CaptainsChest + 25), Opal = (ushort)(CaptainsChest + 26),
        StonewoodFloor = (ushort)(CaptainsChest + 27), StonewoodWall = (ushort)(CaptainsChest + 28), CrystalFirst = (ushort)(CaptainsChest + 29), StoneFlowerFirst = (ushort)(CaptainsChest + 33);

    // Bars, and what melts and beats them (decisions 0189 and 0203; Items.Ores.cs).
    public static readonly ushort CopperBar = (ushort)(CaptainsChest + 37), BronzeBar = (ushort)(CaptainsChest + 38), IronBar = (ushort)(CaptainsChest + 39), SteelBar = (ushort)(CaptainsChest + 40),
        Furnace = (ushort)(CaptainsChest + 41), Anvil = (ushort)(CaptainsChest + 42), Bellows = (ushort)(CaptainsChest + 43), GemBench = (ushort)(CaptainsChest + 44);

    // What lies in rimstone, slate and deeprock beside tin and iron (decision 0203): coal, lodestone, and the seven gems, one after another in the order of Gems.
    public static readonly ushort Coal = (ushort)(CaptainsChest + 45), Lodestone = (ushort)(CaptainsChest + 46), FirstGem = (ushort)(CaptainsChest + 47);

    /// <summary>Armour of plain metal (decisions 0196 and 0204; Items.Metal.cs): a helmet, a breastplate and leggings of each metal, one after another.</summary>
    public static readonly ushort FirstPlate = (ushort)(FirstGem + Gems.Count);
    public const int PlatesASet = 3;
    public static readonly ushort CopperHelmet = Plate(Metal.Copper, 0), CopperBreastplate = Plate(Metal.Copper, 1), CopperLeggings = Plate(Metal.Copper, 2),
        BronzeHelmet = Plate(Metal.Bronze, 0), BronzeBreastplate = Plate(Metal.Bronze, 1), BronzeLeggings = Plate(Metal.Bronze, 2),
        IronHelmet = Plate(Metal.Iron, 0), IronBreastplate = Plate(Metal.Iron, 1), IronLeggings = Plate(Metal.Iron, 2),
        SteelHelmet = Plate(Metal.Steel, 0), SteelBreastplate = Plate(Metal.Steel, 1), SteelLeggings = Plate(Metal.Steel, 2);

    /// <summary>And what is swung of them: each kind (ArmKind) in copper, then in bronze, in iron and in steel.</summary>
    public static readonly ushort FirstArm = (ushort)(FirstPlate + Metals * PlatesASet);
    public const int ArmKinds = 6, Metals = 4;

    /// <summary>The pick that comes after the iron one.</summary>
    public static readonly ushort SteelPick = (ushort)(FirstArm + Metals * ArmKinds);

    /// <summary>What is made at the jeweller's bench (decision 0205; Items.Rings.cs): the rings, each gem's in every metal, one after another; a charm; a compass.</summary>
    public static readonly ushort FirstRing = (ushort)(SteelPick + 1), LodeCharm = (ushort)(FirstRing + Gems.Count * Metals), Compass = (ushort)(LodeCharm + 1);

    /// <summary>The first of the chests for a home (HomeChests.cs; decision 0207).</summary>
    public static readonly ushort OakChest = (ushort)(Compass + 1);

    /// <summary>The beds, in the order of Beds (decision 0209).</summary>
    public static readonly ushort MossBed = (ushort)(OakChest + HomeChests.All.Length);

    /// <summary>The first of what the chests of the lands give, to wear or to use (Items.Found.cs; decision 0211).</summary>
    public static readonly ushort FirstTrinket = (ushort)(MossBed + Beds.All.Length);

    /// <summary>Whether an item is ore, of any metal.</summary>
    public static bool IsOre(ushort item) => item == CopperOre || item == TinOre || item == SilverOre || item == IronOre;

    /// <summary>A piece of plain armour: of a metal, and over the head (0), the chest (1) or the legs (2).</summary>
    public static ushort Plate(Metal metal, int piece) => (ushort)(FirstPlate + (int)metal * PlatesASet + piece);

    /// <summary>A weapon of a metal.</summary>
    public static ushort Arm(ArmKind kind, Metal metal) => (ushort)(FirstArm + (int)metal * ArmKinds + (int)kind);

    /// <summary>Which kind of weapon an item is, and of which metal; null for what is none.</summary>
    public static (ArmKind Kind, Metal Metal)? ArmOf(ushort item) => item >= FirstArm && item < FirstArm + Metals * ArmKinds ? ((ArmKind)((item - FirstArm) % ArmKinds), (Metal)((item - FirstArm) / ArmKinds)) : null;

    public static readonly ItemKind[] All =
    [
        // An empty hand: enough to take up a torch, nothing to a wall worth the name, and a weak blow.
        new() { Id = None, Name = "none", Title = "Nothing", Stack = 0, Harm = 2, Swing = 0.4, Blow = "fist" },
        // Earth takes four strikes of it. Stone's threshold is 81, so it does nothing to stone.
        new() { Id = WoodPick, Name = "wood-pick", Title = "Wooden pick", Stack = 1, Harm = 50, Swing = 0.35, Blow = "pick", Worth = 10 },
        new() { Id = Earth, Name = "earth", Title = "Earth", Plural = "Earth", Places = "earth-wall" },
        new() { Id = Stone, Name = "stone", Title = "Stone", Plural = "Stone", Places = "stone-wall", Worth = 1 },
        new() { Id = Torch, Name = "torch", Title = "Torch", Plural = "Torches", Places = "torch", Worth = 3 },
        new() { Id = Fence, Name = "fence", Title = "Ranch fence", Places = "fence", Worth = 4 },
        new() { Id = WoodSword, Name = "wood-sword", Title = "Wooden sword", Stack = 1, Swing = 0.6, Blow = "sword", Worth = 10 },
        new() { Id = WoodBow, Name = "wood-bow", Title = "Wooden bow", Stack = 1, Swing = 0.90, Shoots = "arrow", Loads = Arrows, Pulls = 17, Worth = 10, Says = "Takes an arrow for each shot" },
        // Planted on earth or loam, it grows into a glowcap (decision 0067).
        new() { Id = Moss, Name = "moss", Title = "Moss", Plural = "Moss", Places = "moss-sprout", Worth = 3 },
        // The first things to wear (decision 0034): moss felted thick, and a charm. Armour by feel.
        new() { Id = MossHood, Name = "moss-hood", Title = "Moss hood", Stack = 1, Wear = Wear.Head, Armour = 2, Worth = 60 },
        new() { Id = MossTunic, Name = "moss-tunic", Title = "Moss tunic", Stack = 1, Wear = Wear.Body, Armour = 4, Worth = 100 },
        new() { Id = MossLeggings, Name = "moss-leggings", Title = "Moss leggings", Plural = "Moss leggings", Stack = 1, Wear = Wear.Legs, Armour = 3, Worth = 80 },
        new() { Id = PebbleCharm, Name = "pebble-charm", Title = "Pebble charm", Stack = 1, Wear = Wear.Trinket, Armour = 1, Worth = 60 },
        // Cut from roots: what a workbench, torches, fences and the handles of tools are made of (Recipes.cs).
        new() { Id = Wood, Name = "wood", Title = "Wood", Plural = "Wood", Worth = 2 },
        // Each strike takes 140 less stone's threshold of 81 from its health of 445: stone in eight strikes, earth
        // in two. Rimstone's threshold is above it, so the first area stays closed (decision 0037).
        new() { Id = StonePick, Name = "stone-pick", Title = "Stone pick", Stack = 1, Harm = 140, Swing = 0.35, Blow = "pick", Worth = 20 },
        new() { Id = StoneSword, Name = "stone-sword", Title = "Stone sword", Stack = 1, Swing = 0.6, Blow = "stone-sword", Worth = 20 },
        new() { Id = Workbench, Name = "workbench", Title = "Workbench", Places = "workbench", Worth = 10 },
        // What natural places give (decision 0076): flowers picked, and the blossoms of a tree in bloom. No use yet, and
        // never planted (farming beyond the one plant is not yet).
        new() { Id = Bloom, Name = "bloom", Title = "Bloom", Plural = "Blooms", Worth = 5 },
        new() { Id = Blossom, Name = "blossom", Title = "Blossom", Plural = "Blossoms", Worth = 5 },
        // A meadow's mushroom, picked (decision 0086). No use yet.
        new() { Id = Mushroom, Name = "mushroom", Title = "Mushroom", Plural = "Mushrooms", Worth = 10 },
        // The other woods (decision 0109, the owner: each tree its own floor): palms', the blossom tree's and the spruce's.
        new() { Id = PalmWood, Name = "palm-wood", Title = "Palm wood", Plural = "Palm wood", Worth = 3 },
        new() { Id = CherryWood, Name = "cherry-wood", Title = "Cherry wood", Plural = "Cherry wood", Worth = 4 },
        new() { Id = PineWood, Name = "pine-wood", Title = "Pine wood", Plural = "Pine wood", Worth = 3 },
        // What a farm and a house are built of (decisions 0109 to 0111).
        new() { Id = PicketFence, Name = "picket-fence", Title = "Picket fence", Places = "picket-fence", Worth = 4 },
        new() { Id = WattleFence, Name = "wattle-fence", Title = "Wattle fence", Places = "wattle-fence", Worth = 4 },
        new() { Id = OakFloor, Name = "oak-floor", Title = "Farmhouse boards", Plural = "Farmhouse boards", Places = "oak-floor", Worth = 3 },
        new() { Id = PalmFloor, Name = "palm-floor", Title = "Parquet", Plural = "Parquet", Places = "palm-floor", Worth = 4 },
        new() { Id = CherryFloor, Name = "cherry-floor", Title = "Herringbone", Plural = "Herringbone", Places = "cherry-floor", Worth = 5 },
        new() { Id = PineFloor, Name = "pine-floor", Title = "Cabin boards", Plural = "Cabin boards", Places = "pine-floor", Worth = 4 },
        new() { Id = CastleWall, Name = "castle-wall", Title = "Castle wall", Places = "castle-wall", Worth = 4 },
        new() { Id = TimberWall, Name = "timber-wall", Title = "Timbered wall", Places = "timber-wall", Worth = 4 },
        // What slimes leave (decision 0114): gel burns, and an ember burns better, so both make torches.
        new() { Id = Gel, Name = "gel", Title = "Gel", Plural = "Gel", Worth = 6 },
        new() { Id = Ember, Name = "ember", Title = "Ember", Plural = "Embers", Worth = 14 },
        // Doors (decision 0117).
        new() { Id = OakDoor, Name = "oak-door", Title = "Farmhouse door", Places = "oak-door", Worth = 10 },
        new() { Id = PalmDoor, Name = "palm-door", Title = "Louvred door", Places = "palm-door", Worth = 10 },
        new() { Id = CherryDoor, Name = "cherry-door", Title = "Paper door", Places = "cherry-door", Worth = 12 },
        new() { Id = PineDoor, Name = "pine-door", Title = "Cabin door", Places = "pine-door", Worth = 10 },
        new() { Id = CastleDoor, Name = "castle-door", Title = "Castle door", Places = "castle-door", Worth = 12 },
        // The temple's (milestone 19). Its wall comes away whole. The crown lies in its coffer once the stone is free: glowcaps that go on
        // glowing, so whoever wears it carries a broader light. The mask is carved to be laid in the altar's dish: it wakes the stone again.
        new() { Id = TempleWall, Name = "temple-wall", Title = "Temple wall", Places = "temple-wall", Worth = 6 },
        new() { Id = GlowcapCrown, Name = "glowcap-crown", Title = "Glowcap crown", Stack = 1, Wear = Wear.Head, Armour = 3, Light = 3.4 },
        new() { Id = StoneMask, Name = "stone-mask", Title = "Altar mask", Offered = "temple-altar" },
        // The two wands (decision 0124): the keepers' house gives the one, the Starwell the other. A use takes a droplet of Glow, or a little more.
        new() { Id = BloomWand, Name = "bloom-wand", Title = "Bloom wand", Stack = 1, Swing = 0.42, Shoots = "bloom-seed", Glow = 3 },
        new() { Id = BreachWand, Name = "breach-wand", Title = "Breach wand", Stack = 1, Swing = 0.60, Shoots = "star-calf", Glow = 5 },
        // The Blushgrove's (decision 0138). The numbers are proposed, the owner's to judge.
        new() { Id = TeaLeaves, Name = "tea-leaves", Title = "Tea leaves", Plural = "Tea leaves", Worth = 8 },
        new() { Id = TeaFlask, Name = "tea-flask", Title = "Flask of tea", Plural = "Flasks of tea", Stack = 9, Swing = 0.6, Drinks = 40, Says = "Drink it anywhere: four hearts back", Worth = 30 },
        new() { Id = BlossomHat, Name = "blossom-hat", Title = "Blossom hat", Stack = 1, Wear = Wear.Head, Armour = 3, Light = 2, Set = "blossom", Says = "3 armour, and it glows: you see five tiles about you" },
        new() { Id = BlossomRobe, Name = "blossom-robe", Title = "Blossom robe", Stack = 1, Wear = Wear.Body, Armour = 5, GlowSooner = 1, Set = "blossom", Says = "5 armour, and your Glow fills twice as fast" },
        new() { Id = BlossomSandals, Name = "blossom-sandals", Title = "Blossom sandals", Plural = "Blossom sandals", Stack = 1, Wear = Wear.Legs, Armour = 4, WalksFaster = 0.1, Set = "blossom", Says = "4 armour, and you walk a tenth faster" },
        new() { Id = KoiPearl, Name = "koi-pearl", Title = "Koi pearl", Stack = 1, Wear = Wear.Trinket, Draws = 4, Says = "What you dig and drop flies to you from 4 tiles" },
        new() { Id = CherryHeart, Name = "cherry-heart", Title = "Heart of the old cherry", Stack = 1, Hearts = 1, Says = "One more heart, for good" },
        // The Sleepy Mole's (decision 0145).
        new() { Id = Coin, Name = "coin", Title = "Copper coin", Stack = 100, Says = "Ten make a silver one" },
        // What those who trade there have (decision 0146). The numbers are proposed, the owner's to judge.
        new() { Id = Lantern, Name = "lantern", Title = "Travelling lantern", Stack = 1, Wear = Wear.Trinket, Light = 1.6, Says = "Lights five tiles about you as you go", Worth = 240 },
        new() { Id = FryingPan, Name = "frying-pan", Title = "Frying pan", Stack = 1, Swing = 0.7, Blow = "pan", Says = "Not sharp. One knock, and they forget their attack", Worth = 180 },
        new() { Id = Cheese, Name = "cheese", Title = "Red cheese", Stack = 9, Swing = 0.6, Drinks = 30, Says = "Eat it anywhere: three hearts back", Worth = 20 },
        new() { Id = RedPepper, Name = "red-pepper", Title = "Red pepper", Stack = 9, Swing = 0.6, Hurries = 60, Says = "You walk a third faster for a minute", Worth = 15 },
        new() { Id = PlumJug, Name = "plum-jug", Title = "Jug of plum beer", Plural = "Jugs of plum beer", Stack = 9, Swing = 0.6, Drinks = 20, Feeds = 180, Says = "Two hearts, and more by themselves for 3 minutes", Worth = 25 },
        new() { Id = GlowRing, Name = "glow-ring", Title = "Ring with a lit stone", Plural = "Rings with a lit stone", Stack = 1, Wear = Wear.Ring, GlowSooner = 0.75, Says = "Your Glow fills three quarters faster", Worth = 600 },
        new() { Id = OldBoot, Name = "old-boot", Title = "Boot", Says = "One boot. Somebody must be missing it", Worth = 10 },
        new() { Id = WoolBall, Name = "wool-ball", Title = "Ball of wool", Plural = "Balls of wool", Says = "Red, warm, and longer than it looks", Worth = 20 },
        new() { Id = MusicBox, Name = "music-box", Title = "Music box", Plural = "Music boxes", Stack = 1, Swing = 1.2, Plays = "music.box", Says = "It knows one song. It is a good one", Worth = 300 },
        // The Stranger's, for whoever has sat down across from him and got up again (decision 0149).
        new() { Id = RavenCloak, Name = "raven-cloak", Title = "Cloak of ravens", Plural = "Cloaks of ravens", Stack = 1, Wear = Wear.Trinket, Armour = 2, Ravens = true, Says = "Go one way twice, quickly: you are ravens, and then you are there" },
        // Gudrun's own, for whoever has beaten her at it three times (decision 0150).
        new() { Id = MoleDie, Name = "mole-die", Title = "Gudrun's die", Plural = "Gudrun's dice", Stack = 1, Wear = Wear.Trinket, Spares = 6, Says = "One time in six he eats the blow that would have felled you" },
        // Fishing (decision 0157): Birger's old rod, and the one he kept for whoever would meet Grandfather; what lay in the sea; what was left in the hand; and a fire to sit at.
        new() { Id = OldRod, Name = "old-rod", Title = "Old fishing rod", Stack = 1, Swing = 0.4, Rod = 5.5, Says = "Throw it into any water. Its float is red by day and blue by night" },
        new() { Id = GoodRod, Name = "good-rod", Title = "Good fishing rod", Stack = 1, Swing = 0.4, Rod = 8, RodHolds = 0.5, RodSooner = 0.35, Says = "Throws further, holds more, and they bite sooner" },
        new() { Id = ShipsBell, Name = "ships-bell", Title = "Ship's bell", Stack = 1, Says = "Green with salt. There is a name on it, nearly gone" },
        new() { Id = Whisker, Name = "whisker", Title = "Grandfather's whisker", Stack = 1, Says = "As long as your arm. He let you have it" },
        new() { Id = Campfire, Name = "campfire", Title = "Campfire", Places = "campfire", Worth = 8, Says = "A fire to sit at, and to hold a fish over" },
        new() { Id = SailorsKnot, Name = "sailors-knot", Title = "Sailor's knot", Stack = 1, Wear = Wear.Trinket, HoldsLine = 0.3, Armour = 1, Says = "Worn, your line holds a third more. 1 armour" },
        .. Fishes.Raw(FirstFish), .. Fishes.Grilled((ushort)(FirstFish + Fishes.All.Length)),
        new() { Id = FirstTackle, Name = "cork-float", Title = "Cork float", Stack = 1, Booked = true, Tackle = Tackle.CorkFloat, Says = "On your line for good: they bite a quarter sooner" },
        new() { Id = (ushort)(FirstTackle + 1), Name = "sharp-hook", Title = "Sharp hook", Stack = 1, Booked = true, Tackle = Tackle.SharpHook, Says = "On your line for good: more time to strike" },
        new() { Id = (ushort)(FirstTackle + 2), Name = "lead-sinker", Title = "Lead for the line", Stack = 1, Booked = true, Tackle = Tackle.LeadSinker, Says = "On your line for good: it goes out much further" },
        new() { Id = (ushort)(FirstTackle + 3), Name = "silver-hook", Title = "Silver hook", Stack = 1, Booked = true, Tackle = Tackle.SilverHook, Says = "On your line for good: rare fish bite oftener" },
        new() { Id = (ushort)(FirstTackle + 4), Name = "whisker-line", Title = "Whisker line", Stack = 1, Booked = true, Tackle = Tackle.WhiskerLine, Says = "Your line for good: it holds nearly half as much again" },
        new() { Id = (ushort)(FirstTackle + 5), Name = "landing-net", Title = "Landing net", Stack = 1, Booked = true, Tackle = Tackle.LandingNet, Says = "Yours for good: what is nearly at the bank is had" },
        new() { Id = (ushort)(FirstTackle + 6), Name = "rod-bell", Title = "Little bell", Stack = 1, Booked = true, Tackle = Tackle.RodBell, Says = "On your rod for good: it rings when something rare comes" },
        new() { Id = FishersHat, Name = "fishers-hat", Title = "Fisher's hat", Stack = 1, Wear = Wear.Head, Armour = 2, FishLuck = 0.15, Says = "It has been inside a pike. Rare fish bite oftener. 2 armour" },
        new() { Id = Waders, Name = "waders", Title = "Birger's waders", Plural = "Birger's waders", Stack = 1, Wear = Wear.Legs, Armour = 3, WalksFaster = 0.08, HoldsLine = 0.15, Says = "You walk faster, your line holds more. 3 armour" },
        new() { Id = LuckyCoin, Name = "lucky-coin", Title = "Coin with a hole", Plural = "Coins with a hole", Stack = 1, Wear = Wear.Trinket, FishLuck = 0.2, Says = "Rare fish can hear it. They bite oftener" },
        new() { Id = FishSoup, Name = "fish-soup", Title = "Bowl of fish soup", Plural = "Bowls of fish soup", Stack = 9, Swing = 0.6, Drinks = 40, Meal = MealKind.Feast, MealFor = 480, Worth = 60, Says = "Four hearts, and eight minutes of everything at once" },
        new() { Id = FishBowl, Name = "fish-bowl", Title = "Fish bowl", Places = "fish-bowl", Stack = 9, Worth = 40, Says = "Set it down and put a fish in it. It will live there" },
        new() { Id = BirgersRod, Name = "birgers-rod", Title = "Birger's rod", Plural = "Birger's rods", Stack = 1, Swing = 0.4, Rod = 9.5, RodHolds = 1, RodSooner = 0.6, FishLuck = 0.2, Says = "The one nobody has ever touched. There is no better" },
        .. OfTheGreenBook(), .. OfTheShore(), .. OfTheBorders(), .. OfTheLayers(), .. OfTheHollows(), .. OfTheOres(), .. OfTheMetals(), .. OfTheJeweller(), .. OfTheHome(), .. OfTheLands(), .. Useful(), .. Relics(), .. Shooters(), .. Small(), .. Spoils(), .. OfTheNets(), .. OfTheFarLands(), .. OfTheFarChests(), .. OfTheRares(), .. OfTheArsenal(), .. OfTheAids(),
    ];

    /// <summary>What the shore gives (decision 0168; Hoards.cs says what lies where): a letter that goes with the map; parts, plain wood and iron; the eight things of the chests; and what is made of shells, pearls and floats. The numbers are starting numbers, the owner's to judge.</summary>
    static ItemKind[] OfTheShore() =>
    [
        new() { Id = SeaLetter, Name = "sea-letter", Title = "Letter from a bottle", Plural = "Letters from a bottle", Stack = 1, Booked = true, Says = "No name. Only a shore, and a cross. It lies on your map now" },
        new() { Id = FloatGreen, Name = "float-green", Title = "Green glass float", Worth = 40, Says = "It carried a net once. With a torch in it, it would be a lamp" },
        new() { Id = FloatAmber, Name = "float-amber", Title = "Amber glass float", Worth = 40, Says = "It carried a net once. With a torch in it, it would be a lamp" },
        new() { Id = FloatBlue, Name = "float-blue", Title = "Blue glass float", Worth = 40, Says = "It carried a net once. With a torch in it, it would be a lamp" },
        new() { Id = OldIron, Name = "old-iron", Title = "Old iron", Plural = "Old iron", Worth = 20 },
        new() { Id = Driftwood, Name = "driftwood", Title = "Driftwood", Plural = "Driftwood", Worth = 3 },
        new() { Id = Pearl, Name = "pearl", Title = "Pearl", Worth = 150, Says = "Out of a clam that looked the other way" },
        new() { Id = MoonPearl, Name = "moon-pearl", Title = "Moon pearl", Worth = 600, Says = "There is a moon in it, and it is not the same one every night" },
        // The eight of the chests.
        new() { Id = CaptainsHat, Name = "captains-hat", Title = "Captain's hat", Stack = 1, Wear = Wear.Head, Armour = 3, Coins = 2, Worth = 400, Says = "Every other one you beat drops coins. 3 armour" },
        new() { Id = Cutlass, Name = "cutlass", Title = "Tidecutter", Stack = 1, Swing = 0.4, Blow = "cutlass", Feat = Feat.Tide, Worth = 400, Says = "Every second cut throws a ball of water that bursts. Harder when you stand in water" },
        new() { Id = Harpoon, Name = "harpoon", Title = "Harpoon", Stack = 1, Swing = 0.45, Shoots = "harpoon", Worth = 300, Says = "Throw it. What it hits comes back to you with it" },
        new() { Id = CaptainsCompass, Name = "captains-compass", Title = "Captain's compass", Plural = "Captain's compasses", Stack = 1, Wear = Wear.Trinket, Points = true, Worth = 300, Says = "By the sea it points to the nearest thing nobody has found" },
        new() { Id = JellyJar, Name = "jelly-jar", Title = "Jelly in a jar", Plural = "Jellies in jars", Stack = 1, Wear = Wear.Trinket, Light = 2.6, Jelly = true, Worth = 300, Says = "It floats along with you and lights the way" },
        new() { Id = GullWhistle, Name = "gull-whistle", Title = "Gull whistle", Stack = 1, Swing = 0.9, Calls = "gulls", Glow = 6, Worth = 300, Says = "Three gulls dive at whatever you point at" },
        new() { Id = CrabClaw, Name = "crab-claw", Title = "Crab claw", Stack = 1, Wear = Wear.Trinket, SwingsFaster = 0.2, Armour = 1, Worth = 300, Says = "You swing everything a fifth faster. 1 armour" },
        new() { Id = SeaChart, Name = "sea-chart", Title = "Sea chart", Stack = 9, Swing = 0.8, Calls = "chart", Worth = 100, Says = "Unroll it by the sea: the coast round about goes on your map" },
        // Made of shells and pearls, and a horn as it is found.
        new() { Id = ShellHorn, Name = "shell-horn", Title = "Shell horn", Stack = 1, Swing = 1.4, Calls = "horn", Glow = 10, Worth = 120, Says = "Blow it: whatever hunts you stands still for a while" },
        new() { Id = PearlString, Name = "pearl-string", Title = "String of pearls", Plural = "Strings of pearls", Stack = 1, Wear = Wear.Trinket, SellsFor = 0.25, Worth = 700, Says = "Whoever trades gives you a quarter more" },
        new() { Id = MoonPendant, Name = "moon-pendant", Title = "Moon pendant", Stack = 1, Wear = Wear.Trinket, MendsInWater = 4, Worth = 800, Says = "Standing in water, you heal" },
        new() { Id = LampGreen, Name = "float-lamp-green", Title = "Green float lamp", Places = "float-lamp-green", Worth = 60 },
        new() { Id = LampAmber, Name = "float-lamp-amber", Title = "Amber float lamp", Places = "float-lamp-amber", Worth = 60 },
        new() { Id = LampBlue, Name = "float-lamp-blue", Title = "Blue float lamp", Places = "float-lamp-blue", Worth = 60 },
        new() { Id = DriftFloor, Name = "drift-floor", Title = "Beach boards", Plural = "Beach boards", Places = "drift-floor", Worth = 4 },
        // And what else the chests hold (the owner: "maybe a few ores, some good, etc."); copper and tin are dug out of the rock too (Ores.cs).
        new() { Id = CopperOre, Name = "copper-ore", Title = "Copper ore", Plural = "Copper ore", Worth = 15 },
        new() { Id = TinOre, Name = "tin-ore", Title = "Tin ore", Plural = "Tin ore", Worth = 20 },
        new() { Id = SilverOre, Name = "silver-ore", Title = "Silver ore", Plural = "Silver ore", Worth = 80 },
        new() { Id = ShipBiscuit, Name = "ship-biscuit", Title = "Ship's biscuit", Plural = "Ship's biscuits", Stack = 20, Swing = 0.6, Drinks = 20, Worth = 10, Says = "Hard as a board, and keeps as long: two hearts back" },
        new() { Id = PiratesGun, Name = "pirates-gun", Title = "Pirate's gun", Stack = 1, Swing = 1.25, Shoots = "small-ball", Loads = "bullets", Worth = 400, Says = "Five small balls in a fan, for a bullet. Slow, and it knocks them back" },
        new() { Id = Bullets, Name = "bullets", Title = "Bullet", LoadFor = Shot, Worth = 3 },
        // The chests themselves, taken home to put things in (decision 0169).
        new() { Id = SeaChest, Name = "sea-chest", Title = "Chest", Places = "sea-chest", Stack = 20, Worth = 30 },
        new() { Id = CaptainsChest, Name = "captains-chest", Title = "Captain's chest", Places = "captains-chest", Stack = 20, Worth = 200 },
    ];

    /// <summary>What belongs to the green book. They go to the end of the table with its line (ErrandLines.Agnete.cs), once they have their pictures.</summary>
    static ItemKind[] OfTheGreenBook() =>
    [
        .. Flowers.Pressed(FirstFlower),
        new() { Id = GreenBook, Name = "green-book", Title = "The green book", Stack = 1, Booked = true, Says = "Eight empty pages. It lies with your map now" },
        new() { Id = Salve, Name = "salve", Title = "Agnete's salve", Plural = "Agnete's salves", Stack = 20, Drinks = 45, Medicine = true, Swing = 0.5, Worth = 30, Says = "Smells terrible. Mends 45 at once" },
        new() { Id = Tonic, Name = "tonic", Title = "Tonic", Stack = 20, Drinks = 12, Hurries = 180, Swing = 0.5, Worth = 30, Says = "Three minutes of very quick legs" },
        new() { Id = NightDrops, Name = "night-drops", Title = "Night drops", Plural = "Night drops", Stack = 20, Meal = MealKind.Sight, MealFor = 900, Swing = 0.5, Worth = 40, Says = "For the eyes. A quarter of an hour of seeing far in the dark" },
        new() { Id = FlowerWreath, Name = "flower-wreath", Title = "Wreath of eight", Stack = 1, Wear = Wear.Head, Armour = 4, Mends = 5, Says = "Out of a fight its wearer mends by themselves. 4 armour" },
        new() { Id = OldLetter, Name = "old-letter", Title = "Old letter", Stack = 1, Says = "Sixty years late. It smells of tea" },
        new() { Id = EarHorn, Name = "ear-horn", Title = "Ear horn", Stack = 1, Says = "Held to the rock, it says where a heart beats" },
        .. Flowers.Potted(FirstPot),
    ];

    static readonly Dictionary<string, ItemKind> byName = All.ToDictionary(k => k.Name);

    public static int Count => All.Length;

    public static ItemKind Of(ushort id) => All[id];

    /// <summary>The kind with this name, or nothing if there is none.</summary>
    public static ItemKind? Named(string name) => byName.GetValueOrDefault(name);

    static Items()
    {
        for (int i = 0; i < All.Length; i++)
            if (All[i].Id != i) throw new InvalidOperationException($"The item '{All[i].Name}' is at line {i} of the table but has id {All[i].Id}.");
    }
}
