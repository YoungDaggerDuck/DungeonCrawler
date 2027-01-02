// Arms for every way of fighting, from the first day to steel (decision 0285; Items.cs is the hub, Recipes.Arsenal.cs says what each is made of): until now whoever liked to throw, or to cast, had hardly anything between the first night and the far lands, and whoever liked to shoot had bows
// alone. The owner, 2 January 2027: "stress test against tiers and progression in terraria! This also enables us to see what stages miss more and what stages miss less".
//
// Within a stage all of them do about as much (docs/decisions/0285): what differs is how. What is thrown is used up, and some of it can be fetched again. Numbers are first numbers, to be judged by feel. New ones only at the end.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them; the others after it, in the order of tools/mockups/arsenal.py.</summary>
    public static ushort FireflyTwig => (ushort)(SlimeSoles + RareKinds);
    public static ushort SharpStone => (ushort)(FireflyTwig + 1);
    public static ushort WalkingStick => (ushort)(FireflyTwig + 2);
    public static ushort SparkStones => (ushort)(FireflyTwig + 3);
    public static ushort BubbleWand => (ushort)(FireflyTwig + 4);
    public static ushort ShortBow => (ushort)(FireflyTwig + 5);
    public static ushort SlingStaff => (ushort)(FireflyTwig + 6);
    public static ushort BoneBow => (ushort)(FireflyTwig + 7);
    public static ushort Gong => (ushort)(FireflyTwig + 8);
    public static ushort IronStar => (ushort)(FireflyTwig + 9);
    public static ushort Bola => (ushort)(FireflyTwig + 10);
    public static ushort GlassKnife => (ushort)(FireflyTwig + 11);
    public static ushort LodestoneDisc => (ushort)(FireflyTwig + 12);
    public static ushort IronCrossbow => (ushort)(FireflyTwig + 13);
    public static ushort Blunderbuss => (ushort)(FireflyTwig + 14);
    public static ushort DustDevil => (ushort)(FireflyTwig + 15);
    public static ushort ThunderGlass => (ushort)(FireflyTwig + 16);
    public static ushort ThunderStone => (ushort)(FireflyTwig + 17);
    public static ushort SteelArrow => (ushort)(FireflyTwig + 18);
    public static ushort SteelGlaives => (ushort)(FireflyTwig + 19);
    public static ushort SteelJavelin => (ushort)(FireflyTwig + 20);
    public static ushort SteelRepeater => (ushort)(FireflyTwig + 21);
    public static ushort LongGun => (ushort)(FireflyTwig + 22);
    public static ushort OpalStaff => (ushort)(FireflyTwig + 23);
    public static ushort FireArrow => (ushort)(FireflyTwig + 24);
    public static ushort FeatherArrow => (ushort)(FireflyTwig + 25);
    public static ushort FrostBullet => (ushort)(FireflyTwig + 26);
    public static ushort FireBullet => (ushort)(FireflyTwig + 27);
    public static ushort CoralShot => (ushort)(FireflyTwig + 28);
    public static ushort SporeShot => (ushort)(FireflyTwig + 29);

    /// <summary>How many there are.</summary>
    public const int ArsenalKinds = 30;

    /// <summary>True for one of these.</summary>
    public static bool IsArsenal(ushort item) => item >= FireflyTwig && item < FireflyTwig + ArsenalKinds;

    static ItemKind[] OfTheArsenal() =>
    [
        // The first days: of wood, a stone and what glows in the dark.
        new() { Id = FireflyTwig, Name = "firefly-twig", Title = "Firefly twig", Stack = 1, Swing = 0.62, Shoots = "small-light", Glow = 3, Worth = 14, Says = "Three small lights at a time. They look for somebody" },
        new() { Id = SharpStone, Name = "sharp-stone", Title = "Sharp stone", Stack = 99, Swing = 0.33, Shoots = "sharp-stone", Throws = true, Says = "Throw them, one after another" },
        new() { Id = WalkingStick, Name = "walking-stick", Title = "Walking stick", Stack = 1, Swing = 0.48, Blow = "walking-stick", WalksFaster = 0.10, Worth = 8, Says = "You walk a little faster with it in your hand" },
        // Copper.
        new() { Id = SparkStones, Name = "spark-stones", Title = "Spark stones", Plural = "Spark stones", Stack = 1, Swing = 0.48, Shoots = "spark", Worth = 46, Says = "Knock them together: a short wide shower of sparks" },
        new() { Id = BubbleWand, Name = "bubble-wand", Title = "Bubble wand", Stack = 1, Swing = 0.5, Shoots = "bubble", Glow = 3, Worth = 90, Says = "Bubbles drift off, and burst on whoever they meet" },
        new() { Id = ShortBow, Name = "short-bow", Title = "Short bow", Stack = 1, Swing = 0.47, Shoots = "arrow", Loads = Arrows, Pulls = 12, PullsFar = 0.55, Worth = 80, Says = "Half as far, and twice as quick" },
        new() { Id = SlingStaff, Name = "sling-staff", Title = "Sling staff", Plural = "Sling staffs", Stack = 1, Swing = 0.95, Shoots = "slung-stone", Loads = "stone", Worth = 60, Says = "Throws the stone in your bag in a high arc, over walls too" },
        // Bronze.
        new() { Id = BoneBow, Name = "bone-bow", Title = "Bone bow", Stack = 1, Swing = 0.80, Shoots = "arrow", Loads = Arrows, Pulls = 30, PullsInto = "bone-splinter", Worth = 190, Says = "Its arrows splinter where they hit" },
        new() { Id = Gong, Name = "gong", Title = "Gong", Stack = 1, Swing = 1.05, Shoots = "gong-ring", Glow = 5, Worth = 220, Says = "Strike it: a ring of sound goes out from you, and throws them back" },
        // Iron.
        new() { Id = IronStar, Name = "iron-star", Title = "Iron star", Stack = 99, Swing = 0.26, Shoots = "iron-star", Throws = true, Worth = 6, Says = "They stick where they land. Pick them up again" },
        new() { Id = Bola, Name = "bola", Title = "Bola", Stack = 30, Swing = 0.62, Shoots = "bola", Throws = true, Worth = 14, Says = "Winds round their legs: down they go" },
        new() { Id = GlassKnife, Name = "glass-knife", Title = "Glass knife", Plural = "Glass knives", Stack = 99, Swing = 0.30, Shoots = "glass-knife", Throws = true, Worth = 5, Says = "Breaks in them, and splinters" },
        new() { Id = LodestoneDisc, Name = "lodestone-disc", Title = "Lodestone disc", Stack = 1, Swing = 0.36, Shoots = "lodestone-disc", Worth = 320, Says = "Comes back, and brings home all that lies loose on its way" },
        new() { Id = IronCrossbow, Name = "iron-crossbow", Title = "Iron crossbow", Stack = 1, Swing = 1.05, Shoots = "iron-bolt", Loads = Arrows, KeepsLoad = true, Worth = 360, Says = "Slow, and twice as hard as a bow" },
        new() { Id = Blunderbuss, Name = "blunderbuss", Title = "Blunderbuss", Plural = "Blunderbusses", Stack = 1, Swing = 1.20, Shoots = "buck-ball", Loads = Shot, Worth = 380, Says = "Six balls at once, for when they are close" },
        new() { Id = DustDevil, Name = "dust-devil", Title = "Dust devil", Stack = 1, Swing = 0.95, Shoots = "dust-devil", Glow = 6, Worth = 340, Says = "A small whirl of sand runs on ahead of you" },
        // What lightning makes of sand, and what one makes of that.
        new() { Id = ThunderGlass, Name = "thunder-glass", Title = "Thunder glass", Plural = "Thunder glass", Worth = 40, Says = "Lightning, cooled down. A small cloud leaves it where it strikes sand" },
        new() { Id = ThunderStone, Name = "thunder-stone", Title = "Thunder stone", Stack = 99, Swing = 0.60, Shoots = "thunder-stone", Throws = true, Worth = 12, Says = "Each goes off like lightning, and leaps on" },
        // Steel.
        new() { Id = SteelArrow, Name = "steel-arrow", Title = "Steel arrow", Stack = 99, LoadFor = Arrows, Flies = "steel-arrow", Worth = 2, Says = "For any bow. Goes through two" },
        new() { Id = SteelGlaives, Name = "steel-glaives", Title = "Steel glaives", Plural = "Steel glaives", Stack = 1, Swing = 0.34, Shoots = "glaive", Worth = 560, Says = "Two at once, one round either side, and both come back" },
        new() { Id = SteelJavelin, Name = "steel-javelin", Title = "Steel javelin", Stack = 99, Swing = 0.72, Shoots = "steel-javelin", Throws = true, Worth = 12, Says = "Goes through all who stand in a line" },
        new() { Id = SteelRepeater, Name = "steel-repeater", Title = "Steel repeater", Stack = 1, Swing = 0.90, Shoots = "repeater-bolt", Loads = Arrows, KeepsLoad = true, Worth = 620, Says = "Three bolts to a click, out of one arrow" },
        new() { Id = LongGun, Name = "long-gun", Title = "Long gun", Stack = 1, Swing = 1.50, Shoots = "long-ball", Loads = Shot, Worth = 680, Says = "One ball. Very far, and very hard" },
        new() { Id = OpalStaff, Name = "opal-staff", Title = "Opal staff", Plural = "Opal staffs", Stack = 1, Swing = 0.42, Shoots = "opal-light", Glow = 3, Worth = 700, Says = "Each shot another colour, and each does something else" },
        // For any bow and any gun, of what the far lands give.
        new() { Id = FireArrow, Name = "fire-arrow", Title = "Fire arrow", Stack = 99, LoadFor = Arrows, Flies = "fire-arrow", Worth = 3, Says = "For any bow. Burns on where it lands" },
        new() { Id = FeatherArrow, Name = "feather-arrow", Title = "Feather arrow", Stack = 99, LoadFor = Arrows, Flies = "feather-arrow", Worth = 3, Says = "For any bow. Flies twice as far" },
        new() { Id = FrostBullet, Name = "frost-bullet", Title = "Frost bullet", Stack = 99, LoadFor = Shot, Flies = "frost-ball", Worth = 4, Says = "For any gun. Whoever it hits goes slower for a while" },
        new() { Id = FireBullet, Name = "fire-bullet", Title = "Fire bullet", Stack = 99, LoadFor = Shot, Flies = "fire-ball", Worth = 4, Says = "For any gun. Burns on where it lands" },
        new() { Id = CoralShot, Name = "coral-shot", Title = "Coral shot", Plural = "Coral shot", Stack = 99, LoadFor = Shot, Flies = "coral-ball", Worth = 4, Says = "For any gun. Seven small ones out of each, in a fan" },
        new() { Id = SporeShot, Name = "spore-shot", Title = "Spore shot", Plural = "Spore shot", Stack = 99, LoadFor = Shot, Flies = "spore-ball", Worth = 4, Says = "For any gun. A cloud hangs where it hits" },
    ];
}
