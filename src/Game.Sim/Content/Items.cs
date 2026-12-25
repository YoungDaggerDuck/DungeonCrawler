// The table of item kinds (engine guide §8.2, §8.3). An id is a constant here. Content never reaches up: an
// item names the tile it places by string, and a tile names the item it drops by string. A test checks that
// every such name is answered, and that every item has its picture.
//
// A new item is a line here, an icon in the client's art (Game.Client/Art/ItemArt.cs), and whatever the
// system that uses it needs.

namespace Game.Content;

public static class Items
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
        new() { Id = WoodBow, Name = "wood-bow", Title = "Wooden bow", Stack = 1, Swing = 0.3, Shoots = "arrow", Worth = 10 },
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
        new() { Id = BlossomHat, Name = "blossom-hat", Title = "Blossom hat", Stack = 1, Wear = Wear.Head, Armour = 3, Light = 2, Set = "blossom", Says = "3 armour, and your light reaches 2 tiles further" },
        new() { Id = BlossomRobe, Name = "blossom-robe", Title = "Blossom robe", Stack = 1, Wear = Wear.Body, Armour = 5, GlowSooner = 1, Set = "blossom", Says = "5 armour, and your Glow fills twice as fast" },
        new() { Id = BlossomSandals, Name = "blossom-sandals", Title = "Blossom sandals", Plural = "Blossom sandals", Stack = 1, Wear = Wear.Legs, Armour = 4, WalksFaster = 0.1, Set = "blossom", Says = "4 armour, and you walk a tenth faster" },
        new() { Id = KoiPearl, Name = "koi-pearl", Title = "Koi pearl", Stack = 1, Wear = Wear.Trinket, Draws = 4, Says = "What you dig and drop flies to you from 4 tiles" },
        new() { Id = CherryHeart, Name = "cherry-heart", Title = "Heart of the old cherry", Stack = 1, Hearts = 1, Says = "One more heart, for good" },
        // The Sleepy Mole's (decision 0145).
        new() { Id = Coin, Name = "coin", Title = "Coin", Stack = 999, Says = "They take these at the Sleepy Mole" },
        // What those who trade there have (decision 0146). The numbers are proposed, the owner's to judge.
        new() { Id = Lantern, Name = "lantern", Title = "Travelling lantern", Stack = 1, Wear = Wear.Trinket, Light = 1.6, Says = "Your light reaches a tile and a half further", Worth = 240 },
        new() { Id = FryingPan, Name = "frying-pan", Title = "Frying pan", Stack = 1, Swing = 0.7, Blow = "pan", Says = "Not sharp. It does not have to be", Worth = 180 },
        new() { Id = Cheese, Name = "cheese", Title = "Red cheese", Stack = 9, Swing = 0.6, Drinks = 30, Says = "Eat it anywhere: three hearts back", Worth = 20 },
        new() { Id = RedPepper, Name = "red-pepper", Title = "Red pepper", Stack = 9, Swing = 0.6, Hurries = 60, Says = "You walk a third faster for a minute", Worth = 15 },
        new() { Id = PlumJug, Name = "plum-jug", Title = "Jug of plum beer", Plural = "Jugs of plum beer", Stack = 9, Swing = 0.6, Drinks = 20, Feeds = 180, Says = "Two hearts, and more by themselves for 3 minutes", Worth = 25 },
        new() { Id = GlowRing, Name = "glow-ring", Title = "Ring with a lit stone", Plural = "Rings with a lit stone", Stack = 1, Wear = Wear.Trinket, GlowSooner = 0.75, Says = "Your Glow fills three quarters faster", Worth = 600 },
        new() { Id = OldBoot, Name = "old-boot", Title = "Boot", Says = "One boot. Somebody must be missing it", Worth = 10 },
        new() { Id = WoolBall, Name = "wool-ball", Title = "Ball of wool", Plural = "Balls of wool", Says = "Red, warm, and longer than it looks", Worth = 20 },
        new() { Id = MusicBox, Name = "music-box", Title = "Music box", Plural = "Music boxes", Stack = 1, Swing = 1.2, Plays = "music.box", Says = "It knows one song. It is a good one", Worth = 300 },
        // The Stranger's, for whoever has sat down across from him and got up again (decision 0149).
        new() { Id = RavenCloak, Name = "raven-cloak", Title = "Cloak of ravens", Plural = "Cloaks of ravens", Stack = 1, Wear = Wear.Trinket, Armour = 2, Ravens = true, Says = "Go one way twice, quickly: you are ravens, and then you are there" },
        // Gudrun's own, for whoever has beaten her at it three times (decision 0150).
        new() { Id = MoleDie, Name = "mole-die", Title = "Gudrun's die", Plural = "Gudrun's dice", Stack = 1, Wear = Wear.Trinket, Spares = 6, Says = "One time in six he eats the blow that would have felled you" },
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
