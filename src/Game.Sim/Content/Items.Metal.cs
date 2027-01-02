// What is worn and swung of the metals (decisions 0196 and 0204; Items.cs is the hub, and has their numbers): armour of plain metal, which is the baseline of all armour, three pieces to a metal and a little more for all three (WornSets.cs); and six kinds of weapon, each a way to
// fight (Blows.cs). What does something of its own is kept for armour that is found or won. The numbers are proposed, the owner's to judge.

namespace Game.Content;

public static partial class Items
{
    /// <summary>A metal as names of items have it, and as the player reads it.</summary>
    public static string NameOf(Metal metal) => metal switch { Metal.Copper => "copper", Metal.Bronze => "bronze", Metal.Iron => "iron", _ => "steel" };
    public static string TitleOf(Metal metal) => metal switch { Metal.Copper => "Copper", Metal.Bronze => "Bronze", Metal.Iron => "Iron", _ => "Steel" };

    static ItemKind[] OfTheMetals() =>
    [
        .. ArmourOf(Metal.Copper, (3, 4, 3), worth: 90), .. ArmourOf(Metal.Bronze, (5, 7, 5), worth: 200), .. ArmourOf(Metal.Iron, (6, 9, 6), worth: 340), .. ArmourOf(Metal.Steel, (8, 11, 8), worth: 560),
        .. ArmsOf(Metal.Copper, worth: 90), .. ArmsOf(Metal.Bronze, worth: 210), .. ArmsOf(Metal.Iron, worth: 350), .. ArmsOf(Metal.Steel, worth: 580),
        new() { Id = SteelPick, Name = "steel-pick", Title = "Steel pick", Stack = 1, Harm = 780, Swing = 0.35, Blow = "pick", Worth = 760, Says = "Through deeprock in half the time" },
    ];

    // The three of one metal: over the head, over the chest and the arms, over the legs and the feet.
    static ItemKind[] ArmourOf(Metal of, (int Head, int Body, int Legs) armour, int worth)
    {
        (string metal, string title) = (NameOf(of), TitleOf(of));
        return
        [
            new() { Id = Plate(of, 0), Name = metal + "-helmet", Title = title + " helmet", Stack = 1, Set = metal, Wear = Wear.Head, Armour = armour.Head, Worth = worth, Says = armour.Head + " armour" },
            new() { Id = Plate(of, 1), Name = metal + "-breastplate", Title = title + " breastplate", Stack = 1, Set = metal, Wear = Wear.Body, Armour = armour.Body, Worth = worth * 4 / 3, Says = armour.Body + " armour" },
            new() { Id = Plate(of, 2), Name = metal + "-leggings", Title = title + " leggings", Plural = title + " leggings", Stack = 1, Set = metal, Wear = Wear.Legs, Armour = armour.Legs, Worth = worth, Says = armour.Legs + " armour" },
        ];
    }

    // The six weapons of one metal, in the order ArmKind has them.
    static ItemKind[] ArmsOf(Metal of, int worth)
    {
        (string metal, string title) = (NameOf(of), TitleOf(of));
        bool one = of >= Metal.Bronze;
        return
        [
            new() { Id = Arm(ArmKind.Sword, of), Name = metal + "-sword", Title = title + " sword", Stack = 1, Swing = 0.55, Blow = metal + "-sword", Worth = worth, Says = "Sweeps all before you" },
            new() { Id = Arm(ArmKind.Dagger, of), Name = metal + "-dagger", Title = title + " dagger", Stack = 1, Swing = 0.28, Blow = metal + "-dagger", Worth = worth / 2, Says = "Quick, and twice as deep in a back" },
            new() { Id = Arm(ArmKind.Spear, of), Name = metal + "-spear", Title = title + " spear", Stack = 1, Swing = 0.62, Blow = metal + "-spear", Worth = worth, Says = "Reaches two tiles, and all who stand in line" },
            new() { Id = Arm(ArmKind.Hammer, of), Name = metal + "-hammer", Title = title + " hammer", Stack = 1, Swing = 0.95, Blow = metal + "-hammer", Worth = worth + 20, Says = "Slow. Whoever it meets forgets their attack" },
            new() { Id = Arm(ArmKind.Axe, of), Name = metal + "-axe", Title = title + " axe", Stack = 1, Swing = 0.6, Fells = one ? 700 : 345, Blow = metal + "-axe", Worth = worth, Says = one ? "Fells a tree in one stroke" : "Fells a tree in two strokes" },
            new() { Id = Arm(ArmKind.Bow, of), Name = metal + "-bow", Title = title + " bow", Stack = 1, Swing = 0.88 - 0.03 * (int)of, Shoots = "arrow", Loads = Arrows, Pulls = of switch { Metal.Copper => 26, Metal.Bronze => 35, Metal.Iron => 45, _ => 57 }, PullsFaster = 1.1 + 0.1 * (int)of, Worth = worth,
                Says = "Sends an arrow farther and harder than wood does" },
        ];
    }
}
