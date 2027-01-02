// What lies in the chests of the far lands and nowhere else (decision 0283; Items.cs is the hub, Hoards.cs says which land has what): four weapons and things to wear of Whitefell, two of Reedmere, three each of the Underglow, the isle of fire, the isle of ruins and the quiet isles, two of the palm
// isle. Some are as strong as what one makes there, some are only another way of doing it. The owner, 2 January 2027: "we need MANY MANY MANY more ... native to each land", and of the sheets these are on: "an AMAZING - starting point".
//
// Worn ones do what they do by themselves: a number on the line, or a trick (Trick.cs; Sim/Trinkets/Trinkets.Far.cs). Numbers are first numbers, to be judged by feel. New ones only at the end.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them; the others after it, a land at a time, in the order of tools/mockups/farfinds.py.</summary>
    public static ushort SnowSling => (ushort)(Snowball + 40);
    public static ushort IceSkates => (ushort)(SnowSling + 1);
    public static ushort FrostMirror => (ushort)(SnowSling + 2);
    public static ushort WarmMittens => (ushort)(SnowSling + 3);
    public static ushort BogClub => (ushort)(SnowSling + 4);
    public static ushort LilySandals => (ushort)(SnowSling + 5);
    public static ushort BulbPendant => (ushort)(SnowSling + 6);
    public static ushort SporeSatchel => (ushort)(SnowSling + 7);
    public static ushort LightLash => (ushort)(SnowSling + 8);
    public static ushort HandCannon => (ushort)(SnowSling + 9);
    public static ushort PumiceSoles => (ushort)(SnowSling + 10);
    public static ushort SmithsApron => (ushort)(SnowSling + 11);
    public static ushort Discus => (ushort)(SnowSling + 12);
    public static ushort MessengersSandals => (ushort)(SnowSling + 13);
    public static ushort SunStone => (ushort)(SnowSling + 14);
    public static ushort TwinBoomerangs => (ushort)(SnowSling + 15);
    public static ushort FeatherAnklet => (ushort)(SnowSling + 16);
    public static ushort GrannysNeedles => (ushort)(SnowSling + 17);
    public static ushort Horseshoe => (ushort)(SnowSling + 18);
    public static ushort Hourglass => (ushort)(SnowSling + 19);

    /// <summary>How many there are.</summary>
    public const int FarFindKinds = 20;

    /// <summary>True for one of these.</summary>
    public static bool IsFarFind(ushort item) => item >= SnowSling && item < SnowSling + FarFindKinds;

    static ItemKind[] OfTheFarChests() =>
    [
        // Whitefell.
        new() { Id = SnowSling, Name = "snow-sling", Title = "Snow sling", Stack = 1, Swing = 0.30, Shoots = "slung-snow", Loads = "snowball", Worth = 460, Says = "Shoots the snowballs in your bag, fast. Each slows whoever it hits" },
        Worn(IceSkates, "ice-skates", "Ice skates", "You go nearly twice as fast on ice", "Ice skates", 400) with { Trick = Trick.Skates },
        Worn(FrostMirror, "frost-mirror", "Frost mirror", "One shot in four goes back to whoever shot it", worth: 480) with { Trick = Trick.Mirrors },
        Worn(WarmMittens, "warm-mittens", "Warm mittens", "You swing and draw a tenth faster", "Warm mittens", 420) with { SwingsFaster = 0.10, BowsSooner = 0.10 },
        // Reedmere.
        new() { Id = BogClub, Name = "bog-club", Title = "Bog-oak club", Stack = 1, Swing = 0.78, Blow = "bog-club", Worth = 520, Says = "Older than the marsh. Whoever it hits forgets what they were about to do" },
        Worn(LilySandals, "lily-sandals", "Lily sandals", "Lily pads bear you", "Lily sandals", 380) with { Trick = Trick.Pads },
        // The Underglow.
        Worn(BulbPendant, "bulb-pendant", "Bulb pendant", "Your Glow fills a third faster", worth: 420) with { GlowSooner = 0.33 },
        Worn(SporeSatchel, "spore-satchel", "Spore satchel", "Spores hang behind you as you walk, and whoever comes after you walks into them", worth: 460) with { Trick = Trick.Trails },
        new() { Id = LightLash, Name = "light-lash", Title = "Lash of light", Plural = "Lashes of light", Stack = 1, Swing = 0.46, Blow = "light-lash", Worth = 620, Says = "Four tiles long, and it goes through all of them" },
        // The isle of fire.
        new() { Id = HandCannon, Name = "hand-cannon", Title = "Hand cannon", Stack = 1, Swing = 1.35, Shoots = "cannon-shot", Loads = "bullets", Worth = 620, Says = "Loud and slow. Throws whoever it hits a long way back" },
        Worn(PumiceSoles, "pumice-soles", "Pumice soles", "Fire on the ground does not burn you", "Pumice soles", 400) with { Trick = Trick.Soles },
        Worn(SmithsApron, "smiths-apron", "Smith's apron", "What you make of bars takes one bar in four less", worth: 480) with { Trick = Trick.Smiths },
        // The isle of ruins.
        new() { Id = Discus, Name = "discus", Title = "Discus", Plural = "Discuses", Stack = 1, Swing = 0.34, Shoots = "discus", Worth = 560, Says = "From one to the next, and back to your hand" },
        Worn(MessengersSandals, "messengers-sandals", "Messenger's sandals", "Three seconds without a stop, and you go a third faster", "Messenger's sandals", 460) with { Trick = Trick.Runs },
        Worn(SunStone, "sun-stone", "Sun stone", "Under the open sky you hit and dig 15% better, and hearts come back", worth: 560) with { Trick = Trick.Suns },
        // The palm isle.
        new() { Id = TwinBoomerangs, Name = "twin-boomerangs", Title = "Twin boomerangs", Plural = "Twin boomerangs", Stack = 1, Swing = 0.36, Shoots = "twin-stick", Worth = 560, Says = "One flies ahead of you and one behind, and both come back" },
        Worn(FeatherAnklet, "feather-anklet", "Feather anklet", "Nothing slows you: no web, no spores, no cold", worth: 420) with { Trick = Trick.Treads },
        // The quiet isles.
        new() { Id = GrannysNeedles, Name = "grannys-needles", Title = "Granny's needles", Plural = "Granny's needles", Stack = 1, Swing = 0.17, Blow = "yarn-stab", Worth = 500, Says = "Very quick. Whoever they hit is all tied up in yarn" },
        Worn(Horseshoe, "horseshoe", "Horseshoe", "What creatures leave only now and then, they leave a fifth more often", worth: 420) with { Lucks = 0.20 },
        Worn(Hourglass, "hourglass", "Hourglass", "Draughts and meals last a third longer", "Hourglasses", 440) with { Trick = Trick.Hours },
    ];
}
