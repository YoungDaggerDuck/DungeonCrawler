// A stroke the Stranger has written across the floor with his quill (decision 0152): ink first, from its beginning to its end as he flies along it, and then, a moment later, cold fire that runs the same way. Dare.Pen.cs writes them, and says whom one burns. Saved
// (Saves/DareJson.cs) and hashed (Dare.Mixed): a new field goes into both.

namespace Game.Sim;

public sealed class Stroke
{
    /// <summary>Where it begins, where it ends, and the place between that it bends towards, in art pixels.</summary>
    public required double FromX { get; init; }
    public required double FromY { get; init; }
    public required double BendX { get; init; }
    public required double BendY { get; init; }
    public required double ToX { get; init; }
    public required double ToY { get; init; }

    /// <summary>Seconds since he began it.</summary>
    public double For { get; set; }

    /// <summary>A place on it, from 0 where it begins to 1 where it ends.</summary>
    public (double X, double Y) At(double u)
    {
        double a = (1 - u) * (1 - u), b = 2 * u * (1 - u), c = u * u;
        return (a * FromX + b * BendX + c * ToX, a * FromY + b * BendY + c * ToY);
    }

    /// <summary>How much of it is written: 0 to 1.</summary>
    public double Written => Math.Clamp(For / Dare.WritesFor, 0, 1);

    /// <summary>True while a place on it burns.</summary>
    public bool Burns(double u) => For - Dare.WritesFor - Dare.InkDries - Dare.InkRuns * u is >= 0 and < Dare.InkBurns;

    public bool Out => For >= Dare.WritesFor + Dare.InkDries + Dare.InkRuns + Dare.InkBurns;
}
