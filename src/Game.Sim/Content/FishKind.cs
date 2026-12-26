// One kind of fish (decision 0157): a line of Fishes.cs. Where and when it bites, how it fights, how large it gets, and what it is good for over a fire. Raw and grilled it is an item each, made from this line (Fishes.Raw, Fishes.Grilled).

namespace Game.Content;

/// <param name="Name">What saves and tables call it, and the item it is.</param>
/// <param name="Title">What the player is shown.</param>
/// <param name="Plural">And of more than one.</param>
/// <param name="Waters">Where it lives.</param>
/// <param name="Often">How often it bites beside the others there: two hundred for what is there all the time.</param>
/// <param name="Least">How long it is at the least, in centimetres.</param>
/// <param name="Most">And at the most.</param>
public sealed record FishKind(string Name, string Title, string Plural, FishWater Waters, double Often, int Least, int Most)
{
    /// <summary>How rare it is.</summary>
    public FishGrade Grade { get; init; }

    /// <summary>True for one that nobody holds over a fire: it is looked at once, and that is that. All that hardly anybody has seen are, and one that smiles.</summary>
    public bool Spared => Grade == FishGrade.Legend || Smiles;
    public bool Smiles { get; init; }

    /// <summary>True for one that keeps to the bottom and hardly moves: in a bowl it lies on the stones.</summary>
    public bool Creeps { get; init; }

    /// <summary>For one that keeps far from every shore: how many tiles of water there must be round the float, every way (Angling.Deep); 0 for one that does not mind.</summary>
    public int Deep { get; init; }

    /// <summary>True for one that comes only where no flame burns near.</summary>
    public bool Unlit { get; init; }

    /// <summary>From which hour of the day until which it bites; past midnight if it ends before it begins. All day if they are the same.</summary>
    public double From { get; init; }
    public double Until { get; init; }

    /// <summary>How fast the line tightens while one pulls against its fight, in shares of what it holds, a second; and how heavy it is: twice as heavy comes in half as fast.</summary>
    public double Strength { get; init; } = 1;
    public double Weight { get; init; } = 1;

    /// <summary>How broad its back is seen from above, as a share of its length: a needle, or a ray.</summary>
    public double Broad { get; init; } = 0.40;

    /// <summary>For how long it rests between two fights, and for how long it fights, at the least and at the most, in seconds.</summary>
    public (double Least, double Most) Rests { get; init; } = (1.2, 2.0);
    public (double Least, double Most) Fights { get; init; } = (0.7, 1.2);

    /// <summary>True if it leaps out of the water as it fights.</summary>
    public bool Leaps { get; init; }

    /// <summary>How many times it goes down to the bottom again when one thinks one has it.</summary>
    public int Dives { get; init; }

    /// <summary>How many times it nibbles before it bites, at the most.</summary>
    public int Nibbles { get; init; } = 2;

    /// <summary>What whoever trades gives for ten of them; what it does for whoever eats it grilled, for how many minutes, and how much health it gives back at once.</summary>
    public int Worth { get; init; }
    public MealKind Meal { get; init; }
    public double Minutes { get; init; }
    public double Heals { get; init; } = 20;

    /// <summary>What the book says of where it is to be found, before one has caught it; and of the fish, after.</summary>
    public required string Hint { get; init; }
    public required string Says { get; init; }

    /// <summary>True if it bites at an hour of the day.</summary>
    public bool BitesAt(double hour) => From == Until || (From < Until ? hour >= From && hour < Until : hour >= From || hour < Until);
}
