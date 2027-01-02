// Five things that shoot which there is only one of (decision 0247; Items.cs is the hub; the owner, 30 December 2026: "Nice up some unique wands and ranged weapons as well!", and of the ones he picked: "Nice weapons! Only in hand when using like sword! Maybe a tad smaller!").
// None of them shoots as another does: a bolt that nails whoever it meets to the rock behind them, a bow that is held until there is a moth of light on it, a plate that leaps from one to the next, cranes of paper that dive by themselves, and an arrow that
// binds their legs with silk (it left a web on the ground for a day; the owner, the same evening: "Remove web from spider bow."). What each does is in its shot's numbers (Shots.cs) and in Game.Sim's Flight.Nails.cs, Flight.Skips.cs, Player.Draws.cs, Mob.cs (BoundFor) and Kit.Cranes.cs. Their pictures are ShooterDrawings.g.cs (tools/mockups/shooterart). The numbers are starting numbers.

namespace Game.Content;

public static partial class Items
{
    /// <summary>The first of them, and how many there are, in the order of the script (designs.py).</summary>
    public static ushort FirstShooter => (ushort)(FirstRelic + RelicKinds);
    public const int ShooterKinds = 5;

    /// <summary>The raven captain's crossbow, of black iron.</summary>
    public static ushort Blackbeak => FirstShooter;

    /// <summary>A bow with the wings of a moon moth, out of a chest that opens at night.</summary>
    public static ushort Moonbow => (ushort)(FirstShooter + 1);

    /// <summary>A plate off the old shell.</summary>
    public static ushort Skimmer => (ushort)(FirstShooter + 2);

    /// <summary>Cranes of lantern paper, folded by the old man of the Blushgrove.</summary>
    public static ushort PaperCranes => (ushort)(FirstShooter + 3);

    /// <summary>A bow of a spider's two legs.</summary>
    public static ushort WeaversBow => (ushort)(FirstShooter + 4);

    /// <summary>True for one of them.</summary>
    public static bool IsShooter(ushort item) => item >= FirstShooter && item < FirstShooter + ShooterKinds;

    static ItemKind[] Shooters() =>
    [
        new() { Id = Blackbeak, Name = "blackbeak", Title = "Blackbeak", Plural = "Blackbeaks", Stack = 1, Swing = 1.25, Shoots = "black-bolt", Loads = Arrows, Worth = 900, Says = "Its bolt carries them to the rock behind, and nails them there" },
        new() { Id = Moonbow, Name = "moonbow", Title = "Moonbow", Stack = 1, Swing = 0.45, Shoots = "moon-arrow", Loads = Arrows, FullAfter = 0.95, FullShot = "moon-moth", Worth = 1000, Says = "Hold to draw. Drawn full, it goes through them all" },
        new() { Id = Skimmer, Name = "skimmer", Title = "Skimmer", Stack = 1, Swing = 0.32, Shoots = "skimmer", Worth = 800, Says = "Leaps from one to the next, off rock too, and back to your hand" },
        new() { Id = PaperCranes, Name = "paper-cranes", Title = "Paper cranes", Plural = "Paper cranes", Stack = 1, Swing = 0.85, Trick = Trick.Cranes, Worth = 700, Says = "Three circle you, then dive one by one at whoever is near" },
        new() { Id = WeaversBow, Name = "weavers-bow", Title = "Weaver's bow", Stack = 1, Swing = 0.85, Shoots = "silk-arrow", Loads = Arrows, Worth = 800, Says = "Silk winds round the legs of whoever it hits. They can only crawl" },
    ];
}
