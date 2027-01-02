// What only one kind of creature leaves, and seldom (decision 0284; Items.cs is the hub, Rares.cs says whose each is and how seldom): weapons, things to wear and a few tools, eighteen of those one meets round home and fifteen of those in the far lands. As strong as what one makes
// at that time, or a little more so, and each with something nobody makes. The owner, 2 January 2027: "Some items are good and rare, some are fun alternatives to the classic with slightly different effects!"
//
// Worn ones do what they do by themselves: a number on the line, or a trick (Trick.cs; Sim/Trinkets/Trinkets.Rares.cs, Sim/Player.Rares.cs). Numbers are first numbers, to be judged by feel. New ones only at the end.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them; the others after it, in the order of tools/mockups/rarefinds.py.</summary>
    public static ushort SlimeSoles => (ushort)(SnowSling + FarFindKinds);
    public static ushort MossBack => (ushort)(SlimeSoles + 1);
    public static ushort OrebacksTooth => (ushort)(SlimeSoles + 2);
    public static ushort RattleClub => (ushort)(SlimeSoles + 3);
    public static ushort OldWraps => (ushort)(SlimeSoles + 4);
    public static ushort GreyVeil => (ushort)(SlimeSoles + 5);
    public static ushort Nightcap => (ushort)(SlimeSoles + 6);
    public static ushort CrookedBow => (ushort)(SlimeSoles + 7);
    public static ushort BrutesMaul => (ushort)(SlimeSoles + 8);
    public static ushort WitchsBrew => (ushort)(SlimeSoles + 9);
    public static ushort RuntsSack => (ushort)(SlimeSoles + 10);
    public static ushort PowderPick => (ushort)(SlimeSoles + 11);
    public static ushort GoblinOar => (ushort)(SlimeSoles + 12);
    public static ushort RavenDarts => (ushort)(SlimeSoles + 13);
    public static ushort CaptainsFoil => (ushort)(SlimeSoles + 14);
    public static ushort FangDagger => (ushort)(SlimeSoles + 15);
    public static ushort GluedVase => (ushort)(SlimeSoles + 16);
    public static ushort BigJar => (ushort)(SlimeSoles + 17);
    public static ushort Icicles => (ushort)(SlimeSoles + 18);
    public static ushort IceHatchet => (ushort)(SlimeSoles + 19);
    public static ushort ShroudOfRime => (ushort)(SlimeSoles + 20);
    public static ushort EelSpear => (ushort)(SlimeSoles + 21);
    public static ushort MistCloak => (ushort)(SlimeSoles + 22);
    public static ushort WeaversNeedle => (ushort)(SlimeSoles + 23);
    public static ushort MantleOfEmbers => (ushort)(SlimeSoles + 24);
    public static ushort BoneCrossbow => (ushort)(SlimeSoles + 25);
    public static ushort BurialMask => (ushort)(SlimeSoles + 26);
    public static ushort StoneSkin => (ushort)(SlimeSoles + 27);
    public static ushort BoardingAxe => (ushort)(SlimeSoles + 28);
    public static ushort PetalKnives => (ushort)(SlimeSoles + 29);
    public static ushort AnchorAndChain => (ushort)(SlimeSoles + 30);
    public static ushort HaresScarf => (ushort)(SlimeSoles + 31);
    public static ushort GravediggersSpade => (ushort)(SlimeSoles + 32);

    /// <summary>How many there are.</summary>
    public const int RareKinds = 33;

    /// <summary>True for one of these.</summary>
    public static bool IsRare(ushort item) => item >= SlimeSoles && item < SlimeSoles + RareKinds;

    static ItemKind[] OfTheRares() =>
    [
        // Slimes, the backs.
        Worn(SlimeSoles, "slime-soles", "Slime soles", "Shallow water no longer slows you", "Slime soles", 180) with { Trick = Trick.Wades },
        Worn(MossBack, "moss-back", "Moss back", "What hits you from behind hurts half as much", worth: 240) with { Trick = Trick.Backs },
        Worn(OrebacksTooth, "orebacks-tooth", "Oreback's tooth", "One lump of ore in four is two", "Oreback's teeth", 420) with { Trick = Trick.Teeth },
        // The dead.
        new() { Id = RattleClub, Name = "rattle-club", Title = "Rattle club", Stack = 1, Swing = 0.66, Blow = "rattle-club", Feat = Feat.Rattle, Worth = 260, Says = "It hits, and then its bits hit again" },
        Worn(OldWraps, "old-wraps", "Old wraps", "Salves and bandages mend half as much again", "Old wraps", 320) with { Trick = Trick.Wraps },
        Worn(GreyVeil, "grey-veil", "Grey veil", "Stand still for a moment, and nobody sees you", worth: 460) with { Trick = Trick.Veils },
        Worn(Nightcap, "nightcap", "Nightcap", "Sleep in it, and you dream of a place you have not found. It is on your map", worth: 420) with { Trick = Trick.Dreams },
        // Goblins.
        new() { Id = CrookedBow, Name = "crooked-bow", Title = "Crooked bow", Stack = 1, Swing = 0.84, Shoots = "arrow", Loads = Arrows, Pulls = 30, Strays = 0.34, Worth = 300, Says = "Two arrows for one. The other goes where it likes" },
        new() { Id = BrutesMaul, Name = "brutes-maul", Title = "Brute's maul", Stack = 1, Swing = 1.25, Blow = "brutes-maul", Worth = 440, Says = "Very slow. The ground shakes, and they fall over" },
        new() { Id = WitchsBrew, Name = "witchs-brew", Title = "Witch's brew", Plural = "Witch's brews", Stack = 1, Swing = 0.85, Shoots = "brew", Worth = 420, Says = "It is never empty, and each throw does something else to them" },
        Worn(RuntsSack, "runts-sack", "Runt's sack", "Now and then, as you walk, there is a coin in it", worth: 260) with { Trick = Trick.Sack },
        new() { Id = PowderPick, Name = "powder-pick", Title = "Powder pick", Stack = 1, Harm = 380, Swing = 0.35, Blow = "pick", BurstsEvery = 10, Worth = 460, Says = "Breaks slate. Every tenth stroke takes eight blocks more along" },
        new() { Id = GoblinOar, Name = "goblin-oar", Title = "Goblin oar", Stack = 1, Swing = 0.72, Blow = "goblin-oar", Worth = 280, Says = "Broad and slow. Knocks them a long way back" },
        // Ravens, spiders, pots.
        new() { Id = RavenDarts, Name = "raven-darts", Title = "Raven darts", Plural = "Raven darts", Stack = 1, Swing = 0.34, Shoots = "raven-dart", Worth = 320, Says = "Three at a throw. They come back by themselves" },
        new() { Id = CaptainsFoil, Name = "captains-foil", Title = "Captain's foil", Stack = 1, Swing = 0.62, Blow = "captains-foil", Feat = Feat.Lunge, Worth = 520, Says = "One lunge right through him, and you stand behind" },
        new() { Id = FangDagger, Name = "fang-dagger", Title = "Fang dagger", Stack = 1, Swing = 0.28, Blow = "fang-dagger", Worth = 220, Says = "Poisons. Twice as deep in a back" },
        Worn(GluedVase, "glued-vase", "Glued vase", "Takes one blow for you, and is whole again in a minute", worth: 280) with { Trick = Trick.Vase },
        new() { Id = BigJar, Name = "big-jar", Title = "Big jar", Stack = 1, Swing = 0.4, Trick = Trick.Jar, Worth = 300, Says = "Get in. Nobody knows that you are there, as long as nothing hits it" },
        // Whitefell.
        new() { Id = Icicles, Name = "icicles", Title = "Icicles", Plural = "Icicles", Stack = 1, Swing = 0.52, Shoots = "icicle", Worth = 460, Says = "Five at once, in a fan. They make slow" },
        new() { Id = IceHatchet, Name = "ice-hatchet", Title = "Ice hatchet", Stack = 1, Swing = 0.44, Shoots = "ice-hatchet", Worth = 520, Says = "Stays in them, and bursts with the next one" },
        Worn(ShroudOfRime, "shroud-of-rime", "Shroud of rime", "When something hits you, cold goes out all round", "Shrouds of rime", 620) with { Trick = Trick.Rimes },
        // Reedmere.
        new() { Id = EelSpear, Name = "eel-spear", Title = "Eel spear", Stack = 1, Swing = 0.4, Shoots = "eel-spear", Worth = 540, Says = "Throw it, and lightning leaps to two more. It comes back" },
        Worn(MistCloak, "mist-cloak", "Mist cloak", "After a hit you are mist for a second, and quick", worth: 620) with { SafeLonger = 1.2, Trick = Trick.Mists },
        // The Underglow.
        new() { Id = WeaversNeedle, Name = "weavers-needle", Title = "Weaver's needle", Stack = 1, Swing = 0.5, Shoots = "weavers-needle", Worth = 500, Says = "Goes through two, and ties them together" },
        // The isle of fire.
        Worn(MantleOfEmbers, "mantle-of-embers", "Mantle of embers", "Three embers go round you, and burn whoever comes close", "Mantles of embers", 640) with { Trick = Trick.Embers },
        // The isle of ruins.
        new() { Id = BoneCrossbow, Name = "bone-crossbow", Title = "Bone crossbow", Stack = 1, Swing = 1.05, Shoots = "bone-bolt", Loads = Arrows, KeepsLoad = true, Worth = 540, Says = "Slow to draw. Its bolt goes through four" },
        Worn(BurialMask, "burial-mask", "Burial mask", "The dead take you for one of theirs, until you strike one", worth: 620) with { Trick = Trick.Buried },
        Worn(StoneSkin, "stone-skin", "Stone skin", "Stand still, and you are a statue. Nothing hurts you", worth: 680) with { Trick = Trick.Statue },
        // The palm isle.
        new() { Id = BoardingAxe, Name = "boarding-axe", Title = "Boarding axe", Stack = 1, Swing = 0.56, Blow = "boarding-axe", Worth = 540, Says = "Armour, shields and shells are nothing to it" },
        new() { Id = PetalKnives, Name = "petal-knives", Title = "Petal knives", Plural = "Petal knives", Stack = 1, Swing = 0.42, Shoots = "petal-knife", Worth = 500, Says = "Three at once. They drift, and come at them from the side" },
        // The quiet isles.
        new() { Id = AnchorAndChain, Name = "anchor-and-chain", Title = "Anchor and chain", Plural = "Anchors and chains", Stack = 1, Swing = 0.45, Shoots = "small-anchor", Worth = 560, Says = "Throw it through all of them, and pull them back to you" },
        Worn(HaresScarf, "hares-scarf", "Hare's scarf", "Once in six seconds you hop out of a shot's way", "Hare's scarves", 560) with { Trick = Trick.Hops },
        new() { Id = GravediggersSpade, Name = "gravediggers-spade", Title = "Gravedigger's spade", Stack = 1, Swing = 0.35, Harm = 20, Spade = true, Blow = "pick", Worth = 360, Says = "Earth and peat, three blocks at once. Nothing harder" },
    ];
}
