// What is worn and swung of copper and of bronze (milestone 26, decision 0196; Items.cs is the hub, and has their numbers): armour of plain metal, which is the baseline of all armour, three pieces to a metal and a little more for all three (WornSets.cs); and six kinds of weapon, each a way to fight.
// What does something of its own is kept for armour that is found or won.

namespace Game.Content;

public static partial class Items
{
    static ItemKind[] OfTheMetals() =>
    [
        .. ArmourOf("copper", "Copper", CopperHelmet, (3, 4, 3), worth: 90), .. ArmourOf("bronze", "Bronze", BronzeHelmet, (5, 7, 5), worth: 200),
        .. ArmsOf("copper", "Copper", bronze: false, worth: 90), .. ArmsOf("bronze", "Bronze", bronze: true, worth: 210),
    ];

    // The three of one metal: over the head, over the chest and the arms, over the legs and the feet.
    static ItemKind[] ArmourOf(string metal, string title, ushort first, (int Head, int Body, int Legs) armour, int worth) =>
    [
        new() { Id = first, Name = metal + "-helmet", Title = title + " helmet", Stack = 1, Set = metal, Wear = Wear.Head, Armour = armour.Head, Worth = worth, Says = armour.Head + " armour" },
        new() { Id = (ushort)(first + 1), Name = metal + "-breastplate", Title = title + " breastplate", Stack = 1, Set = metal, Wear = Wear.Body, Armour = armour.Body, Worth = worth * 4 / 3, Says = armour.Body + " armour" },
        new() { Id = (ushort)(first + 2), Name = metal + "-leggings", Title = title + " leggings", Plural = title + " leggings", Stack = 1, Set = metal, Wear = Wear.Legs, Armour = armour.Legs, Worth = worth, Says = armour.Legs + " armour" },
    ];

    // The six weapons of one metal, in the order ArmKind has them.
    static ItemKind[] ArmsOf(string metal, string title, bool bronze, int worth) =>
    [
        new() { Id = Arm(ArmKind.Sword, bronze), Name = metal + "-sword", Title = title + " sword", Stack = 1, Swing = 0.55, Blow = metal + "-sword", Worth = worth, Says = "Sweeps all before you" },
        new() { Id = Arm(ArmKind.Dagger, bronze), Name = metal + "-dagger", Title = title + " dagger", Stack = 1, Swing = 0.28, Blow = metal + "-dagger", Worth = worth / 2, Says = "Quick, and twice as deep in a back" },
        new() { Id = Arm(ArmKind.Spear, bronze), Name = metal + "-spear", Title = title + " spear", Stack = 1, Swing = 0.62, Blow = metal + "-spear", Worth = worth, Says = "Reaches two tiles, and all who stand in line" },
        new() { Id = Arm(ArmKind.Hammer, bronze), Name = metal + "-hammer", Title = title + " hammer", Stack = 1, Swing = 0.95, Blow = metal + "-hammer", Worth = worth + 20, Says = "Slow. Whoever it meets forgets their attack" },
        new() { Id = Arm(ArmKind.Axe, bronze), Name = metal + "-axe", Title = title + " axe", Stack = 1, Swing = 0.6, Fells = bronze ? 700 : 345, Blow = metal + "-axe", Worth = worth, Says = bronze ? "Fells a tree in one stroke" : "Fells a tree in two strokes" },
        new() { Id = Arm(ArmKind.Bow, bronze), Name = metal + "-bow", Title = title + " bow", Stack = 1, Swing = 0.34, Shoots = metal + "-arrow", Worth = worth, Says = "Farther and harder than a wooden one" },
    ];
}
