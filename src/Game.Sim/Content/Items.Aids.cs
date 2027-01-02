// Ten useful things for iron and steel that are no weapon (decision 0286; Items.cs is the hub, Recipes.Arsenal.cs says what each is made of): to see farther, to get somewhere, to find what lies in the rock, to keep whole. What one does is a number on its line or a trick (Trick.cs); what comes of a trick is
// Game.Sim's (Trinkets.Aids.cs, Player.Hook.cs, Dowsing.cs).
//
// New ones only at the end.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them; the others after it, in the order of tools/mockups/aids.py.</summary>
    public static ushort Spyglass => (ushort)(FireflyTwig + ArsenalKinds);
    public static ushort Grapnel => (ushort)(Spyglass + 1);
    public static ushort OreHammer => (ushort)(Spyglass + 2);
    public static ushort RunnersBelt => (ushort)(Spyglass + 3);
    public static ushort KiteShield => (ushort)(Spyglass + 4);
    public static ushort NightBoots => (ushort)(Spyglass + 5);
    public static ushort DowsingRod => (ushort)(Spyglass + 6);
    public static ushort ChestBell => (ushort)(Spyglass + 7);
    public static ushort BigFlask => (ushort)(Spyglass + 8);
    public static ushort SilverBandage => (ushort)(Spyglass + 9);

    /// <summary>How many there are.</summary>
    public const int AidKinds = 10;

    /// <summary>True for one of these.</summary>
    public static bool IsAid(ushort item) => item >= Spyglass && item < Spyglass + AidKinds;

    static ItemKind[] OfTheAids() =>
    [
        // Iron.
        Used(Spyglass, "spyglass", "Spyglass", "Hold it up, and you see twice as far that way", 0.1) with { Plural = "Spyglasses", Trick = Trick.Looks, Worth = 220 },
        Used(Grapnel, "grapnel", "Grapnel", "Pulls you to any wall. Throw it again while you are in the air", 0.35) with { Trick = Trick.Hauls, Lines = 2, HookFar = 12, Worth = 420 },
        Used(OreHammer, "ore-hammer", "Ore hammer", "A lump of ore on the ground, in a single blow", 0.66) with { Blow = "ore-hammer", Lumps = true, Worth = 300 },
        // Steel.
        Worn(RunnersBelt, "runners-belt", "Runner's belt", "Straight on you get faster, and faster again", worth: 520) with { Trick = Trick.Races },
        Worn(KiteShield, "kite-shield", "Kite shield", "7 armour, no hit pushes you back, and every fourth does nothing", worth: 560) with { Armour = 7, Firm = true, Trick = Trick.Blocks },
        Worn(NightBoots, "night-boots", "Night boots", "In the dark you are much quicker", "Night boots", 480) with { Trick = Trick.Nights },
        Used(DowsingRod, "dowsing-rod", "Dowsing rod", "Hold it up: it turns to the nearest ore, or to the one in the slot beside it", 0.1) with { Trick = Trick.Dowses, Worth = 360 },
        new() { Id = ChestBell, Name = "chest-bell", Title = "Chest bell", Stack = 1, Trick = Trick.Tolls, Worth = 380, Says = "Rings softly in your bag when a chest nobody has opened is near" },
        new() { Id = BigFlask, Name = "big-flask", Title = "Big flask", Stack = 1, Swing = 0.9, Drinks = 25, Gulps = 6, Worth = 340, Says = "Six gulps, two and a half hearts each. Fill it again at any fresh water" },
        new() { Id = SilverBandage, Name = "silver-bandage", Title = "Silver bandage", Stack = 20, Drinks = 20, Medicine = true, Clears = 14, Swing = 0.8, Worth = 34, Says = "Two hearts, and for a while nothing burns or poisons you" },
    ];
}
