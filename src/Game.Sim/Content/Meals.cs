// How much each kind of meal does (MealKind.cs; decision 0157), and what is said of it. The numbers are proposed, the owner's to judge.

namespace Game.Content;

public static class Meals
{
    /// <summary>How many tiles further the light reaches; how much sooner Glow fills (1: twice as fast); how much armour it is as good as; how much harder one digs and strikes, and how much faster one walks, as shares; and every how many seconds a heart comes back.</summary>
    public const double Light = 2.5, GlowSooner = 1, Harder = 0.25, Faster = 0.15, MendsEvery = 12, Luck = 0.5;
    public const int Armour = 5;

    /// <summary>True if a meal of one kind does what another does.</summary>
    public static bool Does(MealKind eaten, MealKind what) => eaten == what || eaten == MealKind.Feast;

    /// <summary>What it does, in a few words.</summary>
    public static string Of(MealKind kind) => kind switch
    {
        MealKind.Mends => "hearts come back by themselves",
        MealKind.Sight => "your light reaches further",
        MealKind.Glow => "your Glow fills twice as fast",
        MealKind.Stout => "blows hurt you less",
        MealKind.Digs => "you dig a quarter harder",
        MealKind.Blows => "you strike a quarter harder",
        MealKind.Strides => "you walk faster",
        MealKind.Feast => "all of it at once",
        MealKind.Luck => "rare fish bite oftener",
        MealKind.Sprouts => "mushrooms grow where you walk",
        _ => "",
    };
}
