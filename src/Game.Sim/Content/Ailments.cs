// The numbers of what ails the player (decision 0256; Ailment.cs says what each is), all by feel and the owner's to judge.

namespace Game.Content;

public static class Ailments
{
    /// <summary>How many kinds there are, none among them; how a save calls each.</summary>
    public const int Count = 4;
    public static readonly string[] Names = ["none", "burns", "poisoned", "slowed"];

    /// <summary>How much harm burning does, and how often, in seconds; and the same of poison.</summary>
    public const double BurnHarm = 2.5, BurnEvery = 0.5, PoisonHarm = 2, PoisonEvery = 1;

    /// <summary>Poison leaves so much health at the least.</summary>
    public const double PoisonLeaves = 1;

    /// <summary>How fast whoever is slowed goes, as a share of their pace.</summary>
    public const double SlowPace = 0.62;

    /// <summary>For how long one of them lasts at the most, in seconds, however often it is laid on.</summary>
    public const double Longest = 12;
}
