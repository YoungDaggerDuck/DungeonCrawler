// What is left of one great foe, as it is shown (BossBars.cs, decision 0253).

using Game.Art;

namespace Game.Ui;

public sealed class BossBar
{
    /// <summary>The most parts a bar is in, each filled by itself.</summary>
    public const int MostParts = 3, MostMarks = 3;

    /// <summary>Which foe it is, among those that are there: a creature's number, or a number of its own for a fight there is one of. 0 for none.</summary>
    public int Key { get; internal set; }

    public string Name { get; internal set; } = "";
    public BossLook Look { get; internal set; }

    /// <summary>How many parts it is in, how much of the bar each takes, how much of each is left, and how much was left a moment ago: what lies between the two is pale.</summary>
    public int Parts { get; internal set; }
    public readonly double[] Weight = new double[MostParts], Left = new double[MostParts], Pale = new double[MostParts];

    /// <summary>Where along it something changes, as shares of all of it: a line across the bar each.</summary>
    public int Marks { get; internal set; }
    public readonly double[] At = new double[MostMarks];

    /// <summary>How clearly it is seen, from 0 to 1: it comes and goes in a moment.</summary>
    public double Seen { get; internal set; }

    // For how long nothing has been taken from it; for how long whoever it is of has been gone; and whether they are there this frame.
    internal double Quiet, GoneFor;
    internal bool Here;

    internal void Clear() => (Key, Parts, Marks, Seen, Quiet, GoneFor, Here) = (0, 0, 0, 0, 0, 0, false);
}
