// What the chests of the lands hold beside something to wear (decision 0236; Items.cs is the hub; the owner, 29 December 2026: "Terraria has e.g., finch staff, blowpipe, boomerang, bombs, etc. We will need some of those too"): weapons one finds and does not make, things that are used
// up as they are used, and draughts. Their pictures are UsefulDrawings.g.cs (tools/mockups/usefuls.py); what they throw is Shots.cs, what a draught does Draughts.cs, and what comes of the rest Game.Sim's Sim/Kit. The numbers are starting numbers, the owner's to judge.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them, and how many there are, in the order of the script's GAME.</summary>
    public static ushort FirstUseful => (ushort)(Sunken + 1);
    public const int UsefulKinds = 16;

    public static ushort ThrowingStick => FirstUseful;
    public static ushort Slingshot => (ushort)(FirstUseful + 1);
    public static ushort ThrowingKnife => (ushort)(FirstUseful + 2);
    public static ushort LeafWand => (ushort)(FirstUseful + 3);
    public static ushort WrenStaff => (ushort)(FirstUseful + 4);
    public static ushort Bomb => (ushort)(FirstUseful + 5);
    public static ushort FireJar => (ushort)(FirstUseful + 6);
    public static ushort StrawMan => (ushort)(FirstUseful + 7);
    public static ushort GlowBerry => (ushort)(FirstUseful + 8);
    public static ushort RollBridge => (ushort)(FirstUseful + 9);
    public static ushort TornMap => (ushort)(FirstUseful + 10);
    public static ushort StoneskinDraught => (ushort)(FirstUseful + 11);
    public static ushort MinersBrew => (ushort)(FirstUseful + 12);
    public static ushort OreSightDraught => (ushort)(FirstUseful + 13);
    public static ushort WaterDraught => (ushort)(FirstUseful + 14);
    public static ushort BerserkHorn => (ushort)(FirstUseful + 15);

    static ItemKind[] Useful() =>
    [
        new() { Id = ThrowingStick, Name = "throwing-stick", Title = "Throwing stick", Stack = 1, Swing = 0.35, Shoots = "throwing-stick", Worth = 180, Says = "Flies out and comes back, and hits on both ways" },
        new() { Id = Slingshot, Name = "slingshot", Title = "Slingshot", Stack = 1, Swing = 0.4, Shoots = "pebble", Loads = "stone", Worth = 140, Says = "Shoots the stone in your bag. Each bounces once" },
        new() { Id = ThrowingKnife, Name = "throwing-knife", Title = "Throwing knife", Plural = "Throwing knives", Stack = 30, Swing = 0.4, Shoots = "throwing-knife", Throws = true, Worth = 12, Says = "Three at a time. Pick them up and throw them again" },
        new() { Id = LeafWand, Name = "leaf-wand", Title = "Leaf wand", Stack = 1, Swing = 0.5, Shoots = "leaf", Glow = 4, Worth = 260, Says = "One leaf at a time. Leaves cling: hit twice and they burst" },
        new() { Id = WrenStaff, Name = "wren-staff", Title = "Wren staff", Plural = "Wren staffs", Stack = 1, Swing = 0.6, Trick = Trick.Wren, Glow = 6, Worth = 340, Says = "Calls a wren that fights beside you for 2 minutes" },
        new() { Id = Bomb, Name = "bomb", Title = "Bomb", Stack = 20, Swing = 0.5, Shoots = "bomb", Throws = true, Worth = 20, Says = "Breaks rock and everything else, two tiles round. You too" },
        new() { Id = FireJar, Name = "fire-jar", Title = "Fire jar", Stack = 20, Swing = 0.5, Shoots = "fire-jar", Throws = true, Worth = 16, Says = "Bursts where it lands, and the floor burns for 6 seconds" },
        new() { Id = StrawMan, Name = "straw-man", Title = "Straw man", Plural = "Straw men", Stack = 9, Swing = 0.5, Trick = Trick.Draws, Worth = 30, Says = "Set him up, and they all go for him instead of you" },
        new() { Id = GlowBerry, Name = "glow-berry", Title = "Glow berry", Plural = "Glow berries", Stack = 50, Swing = 0.3, Shoots = "glow-berry", Throws = true, Worth = 3, Says = "Throw it: it sticks where it lands, and glows" },
        new() { Id = RollBridge, Name = "roll-bridge", Title = "Roll-out bridge", Stack = 9, Swing = 0.6, Trick = Trick.Bridges, Worth = 60, Says = "Rolls out over eight tiles of water or nothing. Once" },
        new() { Id = TornMap, Name = "torn-map", Title = "Torn map", Stack = 9, Swing = 0.6, Trick = Trick.Tells, Worth = 60, Says = "Read it: a cross on your map, where a chest lies buried" },
        Drunk(StoneskinDraught, "stoneskin", "Stoneskin", "Hits do half the harm for a minute and a half", Draught.Stoneskin),
        Drunk(MinersBrew, "miners-brew", "Miner's brew", "You dig half as fast again for 2 minutes", Draught.Miner),
        Drunk(OreSightDraught, "ore-sight", "Ore sight", "Ore and gems shine through the rock for a minute and a half", Draught.OreSight),
        Drunk(WaterDraught, "water-walking", "Water-walking", "Water bears you for a minute. Be on land by then", Draught.WaterWalk),
        Drunk(BerserkHorn, "berserk", "Horn of rage", "You hit half as hard again for 45 seconds, and are hurt more", Draught.Berserk),
    ];

    static ItemKind Drunk(ushort id, string name, string title, string says, Draught what) =>
        new() { Id = id, Name = name, Title = title, Plural = title, Stack = 9, Swing = 0.6, Draught = what, Worth = 40, Says = says };
}
