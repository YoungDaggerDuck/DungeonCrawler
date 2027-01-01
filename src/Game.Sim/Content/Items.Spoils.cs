// What the creatures of the wide world leave (decision 0256; Items.cs is the hub): bones, wings, arrows of bone, and now and then what one of them had in its hand. Each is good for something from the first: a recipe, or a use of its own.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them.</summary>
    public static ushort FirstSpoil => (ushort)(Arrow + 1);

    /// <summary>A bone: arrows are made of it. A bat's wing: drops are brewed from it.</summary>
    public static ushort Bone => FirstSpoil;
    public static ushort BatWing => (ushort)(FirstSpoil + 1);

    /// <summary>An arrow of bone, which goes on through the first it meets.</summary>
    public static ushort BoneArrow => (ushort)(FirstSpoil + 2);

    /// <summary>What a hexer called the dead up with: its light finds its own way.</summary>
    public static ushort HexersStaff => (ushort)(FirstSpoil + 3);

    /// <summary>Off the goblins: a rag; and what is made of two of them, with moss in it.</summary>
    public static ushort Rag => (ushort)(FirstSpoil + 4);
    public static ushort Bandage => (ushort)(FirstSpoil + 5);

    /// <summary>What a goblin chief has about it: it opens their chest. And the witch's fire in its basket, to take home (decision 0258).</summary>
    public static ushort GoblinKey => (ushort)(FirstSpoil + 6);
    public static ushort WitchFire => (ushort)(FirstSpoil + 7);

    /// <summary>Off the rest of the dead (decision 0265): the linen of a mummy; a trident, to throw and to fetch; the glass of an eye, and what a jeweller makes of two; and the keeper's lantern, to set down.</summary>
    public static ushort Linen => (ushort)(FirstSpoil + 8);
    public static ushort Trident => (ushort)(FirstSpoil + 9);
    public static ushort Lens => (ushort)(FirstSpoil + 10);
    public static ushort GlassEye => (ushort)(FirstSpoil + 11);
    public static ushort KeepersLantern => (ushort)(FirstSpoil + 12);

    /// <summary>Off the living plants (decision 0266): needles to shoot, and a cactus's flower; the jaws of a snapper, to lay out; a rootling, and one off the fire, and the cap of leaves it wears; a stumper's branch; a bulb of a pitcher's sap.</summary>
    public static ushort Needles => (ushort)(FirstSpoil + 13);
    public static ushort CactusFlower => (ushort)(FirstSpoil + 14);
    public static ushort SnapTrap => (ushort)(FirstSpoil + 15);
    public static ushort Rootling => (ushort)(FirstSpoil + 16);
    public static ushort RoastRootling => (ushort)(FirstSpoil + 17);
    public static ushort LeafCap => (ushort)(FirstSpoil + 18);
    public static ushort StumpersBranch => (ushort)(FirstSpoil + 19);
    public static ushort SourSap => (ushort)(FirstSpoil + 20);

    static ItemKind[] Spoils() =>
    [
        new() { Id = Bone, Name = "bone", Title = "Bone", Worth = 2, Says = "Good for arrows" },
        new() { Id = BatWing, Name = "bat-wing", Title = "Bat wing", Worth = 3, Says = "Brewed with a mushroom, it lets one see in the dark" },
        new() { Id = BoneArrow, Name = "bone-arrow", Title = "Bone arrow", Stack = 99, LoadFor = Arrows, Flies = "bone-arrow", Says = "Goes on through the first it hits" },
        new() { Id = HexersStaff, Name = "hexers-staff", Title = "Hexer's staff", Plural = "Hexer's staffs", Stack = 1, Swing = 0.75, Shoots = "own-hex", Glow = 4, Worth = 420, Says = "A slow light that finds its own way to them" },
        new() { Id = Rag, Name = "rag", Title = "Rag", Worth = 2, Says = "Two of them and some moss make a bandage" },
        new() { Id = Bandage, Name = "bandage", Title = "Bandage", Stack = 20, Drinks = 25, Swing = 0.8, Worth = 9, Says = "Mends two and a half hearts" },
        new() { Id = GoblinKey, Name = "goblin-key", Title = "Goblin key", Stack = 9, Worth = 30, Says = "Opens a goblin chief's chest, once" },
        new() { Id = WitchFire, Name = "witch-fire", Title = "Witch's fire", Plural = "Witch's fires", Stack = 20, Places = "witch-fire", Worth = 35, Says = "Burns green, and never goes out" },
        new() { Id = Linen, Name = "linen", Title = "Old linen", Plural = "Old linen", Worth = 5, Says = "Good for bandages, and for whoever needs wrapping up" },
        new() { Id = Trident, Name = "trident", Title = "Trident", Stack = 9, Swing = 0.75, Shoots = "own-trident", Throws = true, Worth = 140, Says = "Throw it. It goes through the first it hits. Then fetch it" },
        new() { Id = Lens, Name = "lens", Title = "Lens", Plural = "Lenses", Worth = 14, Says = "It still looks at you. A jeweller makes something of two" },
        new() { Id = GlassEye, Name = "glass-eye", Title = "Glass eye", Stack = 1, Wear = Wear.Trinket, Uncovers = true, Worth = 160, Says = "Whatever lies in wait for you glints" },
        new() { Id = KeepersLantern, Name = "keepers-lantern", Title = "Keeper's lantern", Stack = 20, Places = "keepers-lantern", Worth = 220, Says = "Burns for ever. Nobody gets up by it now" },
        new() { Id = Needles, Name = "needles", Title = "Cactus needle", Stack = 99, LoadFor = Arrows, Flies = "needles", Worth = 2, Says = "For any bow. Three fly at once" },
        new() { Id = CactusFlower, Name = "cactus-flower", Title = "Cactus flower", Stack = 1, Wear = Wear.Trinket, Trick = Trick.Braces, Worth = 320, Says = "While you stand still you have 10 more armour" },
        new() { Id = SnapTrap, Name = "snap-trap", Title = "Snapper's jaws", Plural = "Snapper's jaws", Stack = 9, Places = "snap-trap", Worth = 45, Says = "Lay it down. It bites whatever steps on it, holds on, and opens again by itself" },
        new() { Id = Rootling, Name = "rootling", Title = "Rootling", Stack = 20, Drinks = 20, Swing = 0.7, Grills = "roast-rootling", Worth = 16, Says = "Two hearts, raw. Hold it to a fire" },
        new() { Id = RoastRootling, Name = "roast-rootling", Title = "Roast rootling", Stack = 20, Drinks = 60, Feeds = 60, Swing = 0.7, Worth = 34, Says = "Six hearts, and more by themselves for a minute" },
        new() { Id = LeafCap, Name = "leaf-cap", Title = "Leaf cap", Stack = 1, Wear = Wear.Trinket, Trick = Trick.Leafs, Worth = 380, Says = "Stand quite still, and nothing sees you" },
        new() { Id = StumpersBranch, Name = "stumpers-branch", Title = "Stumper's branch", Plural = "Stumper's branches", Stack = 1, Swing = 0.95, Blow = "branch", Feat = Feat.Roots, Worth = 340, Says = "Heavy. Where it comes down, roots come up" },
        new() { Id = SourSap, Name = "sour-sap", Title = "Sour sap", Plural = "Sour sap", Stack = 20, Swing = 0.5, Shoots = "own-sap", Throws = true, Worth = 18, Says = "Throw it: a pool that burns whatever wades in it" },
    ];
}
