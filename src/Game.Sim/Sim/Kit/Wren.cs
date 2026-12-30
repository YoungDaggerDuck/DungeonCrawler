// A wren out of a staff (Kit.Wren.cs, decision 0236): where it is, how it goes, and what it is at.

namespace Game.Sim;

public readonly record struct Wren
{
    /// <summary>Its place over the ground, where it was a tick ago, and its speed, in art pixels and art pixels a second.</summary>
    public double X { get; init; }
    public double Y { get; init; }
    public double PreviousX { get; init; }
    public double PreviousY { get; init; }
    public double VX { get; init; }
    public double VY { get; init; }

    /// <summary>For how many seconds it stays yet; and how long it is on its way up again after a peck.</summary>
    public double Left { get; init; }
    public double Up { get; init; }

    /// <summary>The number of the creature it is after; 0 for none.</summary>
    public int After { get; init; }

    /// <summary>For how long it has been there, in seconds.</summary>
    public double Since { get; init; }
}
