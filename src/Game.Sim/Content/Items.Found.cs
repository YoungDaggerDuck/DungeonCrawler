// What the chests of the lands give to wear (decision 0211; Items.cs is the hub; the pictures are TrinketDrawings.g.cs). The owner, 29 December 2026: "Some should also just give e.g., move speed and defense, etc. Think more terraria accessories." So sixteen of them are a number and
// no more, and eight have a trick (Trick.cs), each said outright. Four are worn at once (Bag.GearWear); two of a kind are no better than one, but for armour. The numbers are starting numbers, the owner's to judge.

namespace Game.Content;

public static partial class Items
{
    /// <summary>How many there are to wear (from FirstTrinket on, Items.cs): the plain ones first, then those with a trick.</summary>
    public const int PlainTrinkets = 16, TrinketKinds = 24;

    public static ushort FoxPaws => (ushort)(FirstTrinket + 0);
    public static ushort RoundShield => (ushort)(FirstTrinket + 1);
    public static ushort BeetleShell => (ushort)(FirstTrinket + 2);
    public static ushort SnailShell => (ushort)(FirstTrinket + 3);
    public static ushort BoarsTusk => (ushort)(FirstTrinket + 4);
    public static ushort Quiver => (ushort)(FirstTrinket + 5);
    public static ushort VioletCandle => (ushort)(FirstTrinket + 6);
    public static ushort CutpurseKnife => (ushort)(FirstTrinket + 7);
    public static ushort Whetstone => (ushort)(FirstTrinket + 8);
    public static ushort LongTongs => (ushort)(FirstTrinket + 9);
    public static ushort HeartLocket => (ushort)(FirstTrinket + 10);
    public static ushort WarmStone => (ushort)(FirstTrinket + 11);
    public static ushort SpeckledEgg => (ushort)(FirstTrinket + 12);
    public static ushort Dragonfly => (ushort)(FirstTrinket + 13);
    public static ushort FrogsTongue => (ushort)(FirstTrinket + 14);
    public static ushort LuckyTooth => (ushort)(FirstTrinket + 15);
    public static ushort MagpiesHook => (ushort)(FirstTrinket + 16);
    public static ushort LamplightersGlove => (ushort)(FirstTrinket + 17);
    public static ushort Canary => (ushort)(FirstTrinket + 18);
    public static ushort EchoStone => (ushort)(FirstTrinket + 19);
    public static ushort ThornCollar => (ushort)(FirstTrinket + 20);
    public static ushort SlimeButton => (ushort)(FirstTrinket + 21);
    public static ushort GreyFeather => (ushort)(FirstTrinket + 22);
    public static ushort RavenMask => (ushort)(FirstTrinket + 23);

    /// <summary>What else they hold that is used from the hand, and is worn nowhere: a bell that rings one home, again and again, and a firefly in a jar, once.</summary>
    public static ushort HomewardBell => (ushort)(FirstTrinket + TrinketKinds);
    public static ushort FireflyJar => (ushort)(FirstTrinket + TrinketKinds + 1);

    /// <summary>What opens a strongbox (decision 0212).</summary>
    public static ushort RavenKey => (ushort)(FirstTrinket + TrinketKinds + 2);

    /// <summary>What comes from the sites (decision 0213), in the order it is drawn in (tools/mockups/sites.py, HELD): honey out of a hive.</summary>
    public static ushort Honey => (ushort)(RavenKey + 1);

    /// <summary>Out of an old mine (decision 0214): a length of rail, and a cart to stand on it.</summary>
    public static ushort RailItem => (ushort)(RavenKey + 2);
    public static ushort CartItem => (ushort)(RavenKey + 3);

    /// <summary>Out of a raven camp (decision 0216), in the order of campkit.py's HELD: a feather out of a thief's mask.</summary>
    public static ushort RavenFeather => (ushort)(RavenKey + 4);

    /// <summary>A palisade to set up oneself (Tiles.Palisade; tools/mockups/palisade.py).</summary>
    public static ushort Palisade => (ushort)(RavenKey + 5);

    /// <summary>Light weed, to set wherever one likes: it shines when somebody goes by (Tiles.LightWeed; tools/mockups/lake.py); and what hangs on a line that has hold of a chest, which is never in a bag.</summary>
    public static ushort LightWeed => (ushort)(RavenKey + 6);
    public static ushort Sunken => (ushort)(RavenKey + 7);

    /// <summary>A bounce cap, to set wherever one would like to be thrown (Tiles.BounceCap; tools/mockups/caps.py).</summary>
    public static ushort BounceCap => (ushort)(RavenKey + 8);

    /// <summary>The first of the five crystals that sing (Tiles.ChimeFirst; tools/mockups/chimes.py).</summary>
    public static ushort ChimeFirst => (ushort)(RavenKey + 9);

    /// <summary>True for one of them.</summary>
    public static bool IsTrinket(ushort item) => item >= FirstTrinket && item < FirstTrinket + TrinketKinds;

    static ItemKind[] OfTheLands() =>
    [
        Worn(FoxPaws, "fox-paws", "Fox paws", "You walk 15% faster", "Fox paws") with { WalksFaster = 0.15 },
        Worn(RoundShield, "round-shield", "Round shield", "4 armour, and no hit pushes you back") with { Armour = 4, Firm = true },
        Worn(BeetleShell, "beetle-shell", "Beetle shell", "6 armour") with { Armour = 6 },
        Worn(SnailShell, "snail-shell", "Snail shell", "10 armour, but you walk 10% slower") with { Armour = 10, WalksFaster = -0.10 },
        Worn(BoarsTusk, "boars-tusk", "Boar's tusk", "Your swords and axes hit 15% harder") with { Melee = 0.15 },
        Worn(Quiver, "quiver", "Quiver", "Your bows and guns hit 15% harder") with { Ranged = 0.15 },
        Worn(VioletCandle, "violet-candle", "Violet candle", "Your wands hit 15% harder") with { Magic = 0.15 },
        Worn(CutpurseKnife, "cutpurse-knife", "Cutpurse knife", "Everything you beat drops coins", "Cutpurse knives") with { Coins = 1 },
        Worn(Whetstone, "whetstone", "Whetstone", "You dig 25% faster") with { DigsFaster = 0.25 },
        Worn(LongTongs, "long-tongs", "Long tongs", "You reach 2 tiles further to dig and build", "Long tongs") with { Reaches = 2 },
        Worn(HeartLocket, "heart-locket", "Heart locket", "One heart comes back every 8 seconds") with { HeartEvery = 8 },
        Worn(WarmStone, "warm-stone", "Warm stone", "Beside any fire, a heart comes back every 3 seconds") with { WarmsEvery = 3 },
        Worn(SpeckledEgg, "speckled-egg", "Speckled egg", "After a hit you cannot be hurt for twice as long") with { SafeLonger = 1 },
        Worn(Dragonfly, "dragonfly", "Dragonfly", "One hit in eight misses you", "Dragonflies") with { Misses = 8 },
        Worn(FrogsTongue, "frogs-tongue", "Frog's tongue", "What lies on the ground flies to you from 8 tiles") with { Draws = 8 },
        Worn(LuckyTooth, "lucky-tooth", "Lucky tooth", "Every chest has one more thing in it", "Lucky teeth") with { MoreInChests = 1 },

        Used(MagpiesHook, "magpies-hook", "Magpie's hook", "Throw it at a wall and it pulls you there, over holes and water", 0.5) with { Trick = Trick.Hauls },
        Worn(LamplightersGlove, "lamplighters-glove", "Lamplighter's glove", "Sets your torches down for you as you walk through the dark", worth: 400) with { Trick = Trick.Lights },
        Worn(Canary, "canary", "Canary", "Sings when ore or gems are hidden in the rock close to you", "Canaries", 400) with { Trick = Trick.Sings },
        Worn(EchoStone, "echo-stone", "Echo stone", "Every fifth hit does double damage", worth: 400) with { Trick = Trick.Echoes },
        Worn(ThornCollar, "thorn-collar", "Thorn collar", "Whoever hits you up close takes 15 damage", worth: 400) with { Trick = Trick.Thorns },
        Worn(SlimeButton, "slime-button", "Slime button", "Your arrows and bullets bounce off walls once", worth: 400) with { Trick = Trick.Bounces },
        Worn(GreyFeather, "grey-feather", "Grey feather", "Once a day, a hit that would kill you leaves you with 2 hearts", worth: 400) with { Trick = Trick.Feather },
        new() { Id = RavenMask, Name = "raven-mask", Title = "Raven mask", Stack = 1, Wear = Wear.Trinket, Trick = Trick.Masks, Worth = 400, Says = "The raven thieves take you for one of theirs, until you hit or rob them" },
        new() { Id = HomewardBell, Name = "homeward-bell", Title = "Homeward bell", Stack = 1, Swing = 0.8, Trick = Trick.Homeward, Worth = 500, Says = "Ring it, stand still for 3 seconds, and you are home in your bed" },
        new() { Id = FireflyJar, Name = "firefly-jar", Title = "Firefly jar", Stack = 9, Swing = 0.6, Trick = Trick.Leads, Worth = 80, Says = "Open it: the firefly leads you to the nearest chest you have not opened. Once" },
        new() { Id = RavenKey, Name = "raven-key", Title = "Raven key", Stack = 9, Worth = 40, Says = "Opens a strongbox, once" },
        // And what the sites give (decision 0213).
        new() { Id = Honey, Name = "honey", Title = "Honeycomb", Stack = 20, Swing = 0.6, Drinks = 40, Feeds = 60, Worth = 24, Says = "Four hearts, and more by themselves for a minute" },
        new() { Id = RailItem, Name = "rail", Title = "Rail", Stack = 99, Places = "rail", Worth = 5, Says = "Lay it tile by tile: it joins by itself" },
        new() { Id = CartItem, Name = "mine-cart", Title = "Mine cart", Stack = 1, Places = "mine-cart", Worth = 120, Says = "Set it on rails and get in" },
        new() { Id = RavenFeather, Name = "raven-feather", Title = "Raven feather", Stack = 99, Worth = 6, Says = "Out of a thief's mask" },
        new() { Id = Palisade, Name = "palisade", Title = "Palisade", Places = "palisade", Worth = 6, Says = "Joins by itself, and nothing shoots over it" },
        new() { Id = LightWeed, Name = "light-weed", Title = "Light weed", Places = "light-weed", Worth = 8, Says = "Set it down: it lights up when somebody goes by" },
        new() { Id = Sunken, Name = "sunken", Title = "Something heavy", Stack = 1, Worth = 1 },
        new() { Id = BounceCap, Name = "bounce-cap", Title = "Bounce cap", Places = "bounce-cap", Worth = 20, Says = "Set it down and run onto it: it throws you, over holes and water too" },
        .. Tiles.ChimeNames.Select(static (name, k) => new ItemKind { Id = (ushort)(ChimeFirst + k), Name = "chime-" + name, Title = "Singing crystal", Plural = "Singing crystals", Places = "chime-" + name, Worth = 60, Says = new[] { "The lowest of five notes. Set it down, and ring it", "The second of five notes. Set it down, and ring it", "The middle one of five notes. Set it down, and ring it", "The fourth of five notes. Set it down, and ring it", "The highest of five notes. Set it down, and ring it" }[k] }),
    ];

    static ItemKind Worn(ushort id, string name, string title, string says, string plural = "", int worth = 250) =>
        new() { Id = id, Name = name, Title = title, Plural = plural, Stack = 1, Wear = Wear.Trinket, Worth = worth, Says = says };

    static ItemKind Used(ushort id, string name, string title, string says, double swing) => new() { Id = id, Name = name, Title = title, Stack = 1, Swing = swing, Worth = 400, Says = says };
}
