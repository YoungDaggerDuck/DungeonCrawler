// A line in the water (Angling.cs; decision 0157), from the swing that throws it until it is in again. Places are in the world's art pixels. Saved (Saves/AnglingJson.cs) and hashed (Angling.Mixed): a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class AnglingState
{
    public AngleAct Act { get; set; }

    /// <summary>For how long it has been at that, in seconds; and how long until what comes next.</summary>
    public double For { get; set; }
    public double Next { get; set; }

    /// <summary>Where it was thrown to; the last of the water on the way back to whoever threw it; and where the float is now, or what is on the line.</summary>
    public required double ToX { get; init; }
    public required double ToY { get; init; }
    public required double BankX { get; init; }
    public required double BankY { get; init; }
    public double X { get; set; }
    public double Y { get; set; }

    /// <summary>The water it lies in; and with which rod it was thrown.</summary>
    public required FishWater Water { get; init; }
    public required ushort Rod { get; init; }

    /// <summary>What is coming, or on the line: a fish and its length in centimetres; or some thing and how many. Neither while nothing is.</summary>
    public FishKind? Fish { get; set; }
    public double Long { get; set; }
    public ushort Thing { get; set; }
    public int Count { get; set; }

    /// <summary>How many times it nibbles yet before it bites.</summary>
    public int Nibbles { get; set; }

    /// <summary>On the line: how far out it still is, 1 where it was struck and 0 at the bank; how tight the line is, 1 being all it holds; whether it fights now, and whether that is a leap; how many times it has, and how many times it has dived.</summary>
    public double Far { get; set; }
    public double Tight { get; set; }
    public bool Fighting { get; set; }
    public bool Leaping { get; set; }
    public int Fought { get; set; }
    public int Dived { get; set; }

    /// <summary>To which side it runs, seen from the bank (−1, 1), and how far aside it is.</summary>
    public int Side { get; set; } = 1;
    public double Aside { get; set; }

    /// <summary>True once whoever fishes has stood still: from then on, to walk is to pull in the line.</summary>
    public bool Stood { get; set; }
}
