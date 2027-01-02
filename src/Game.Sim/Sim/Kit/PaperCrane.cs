// A crane of lantern paper in the air (Kit.Cranes.cs, decision 0247): where it goes round, where it is, and whom it dives at.

namespace Game.Sim;

public readonly record struct PaperCrane
{
    /// <summary>Which of the three it is: a third of the ring from the next.</summary>
    public int Place { get; init; }

    /// <summary>The place on the ground it is over, and how high, and all of it a tick ago, in art pixels.</summary>
    public double X { get; init; }
    public double Y { get; init; }
    public double H { get; init; }
    public double PreviousX { get; init; }
    public double PreviousY { get; init; }
    public double PreviousH { get; init; }

    /// <summary>For how long it has been up, in seconds.</summary>
    public double Since { get; init; }

    /// <summary>For how long it has been diving, in seconds, or under 0 while it goes round; at whom, by number; from where; and to where, should there be nobody any more.</summary>
    public double Dives { get; init; }
    public int After { get; init; }
    public double FromX { get; init; }
    public double FromY { get; init; }
    public double FromH { get; init; }
    public double ToX { get; init; }
    public double ToY { get; init; }
}
