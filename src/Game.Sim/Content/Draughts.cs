// How much each draught does (Draught.cs; decision 0236). The numbers are starting numbers, the owner's to judge.

namespace Game.Content;

public static class Draughts
{
    /// <summary>How many kinds there are, counting none.</summary>
    public const int Count = 6;

    /// <summary>For how many seconds each works.</summary>
    public static double Lasts(Draught what) => what switch { Draught.Stoneskin => 90, Draught.Miner => 120, Draught.OreSight => 90, Draught.WaterWalk => 60, Draught.Berserk => 45, _ => 0 };

    /// <summary>What a hit still does to somebody of stone, as a share; how much sooner a pick comes down again; how far off ore is seen through rock, in tiles; how much harder whoever is berserk hits, and is hit.</summary>
    public const double StoneTakes = 0.5, MinerSooner = 0.5, SightReach = 11, BerserkHits = 1.5, BerserkTakes = 1.35;

    /// <summary>How long before it is over one is told that it soon will be, in seconds.</summary>
    public const double Warns = 5;

    /// <summary>What it does, in a few words.</summary>
    public static string Of(Draught what) => what switch
    {
        Draught.Stoneskin => "hits do half the harm",
        Draught.Miner => "you dig half as fast again",
        Draught.OreSight => "ore shines through the rock",
        Draught.WaterWalk => "water bears you",
        Draught.Berserk => "you hit half as hard again, and are hurt more",
        _ => "",
    };
}
