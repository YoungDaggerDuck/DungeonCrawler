// A leaf falling from a crown, or lying where it fell (decision 0102). Leaves moves and draws them.

using Game.Art;

namespace Game.Life;

public sealed class Leaf
{
    public required int Id { get; init; }

    /// <summary>Its pictures: flat one way, flat the other, edge on.</summary>
    public required Picture[] Pictures { get; init; }

    /// <summary>Where it is: across from where it began, the base line of where it will lie, and its height, in art pixels.</summary>
    public double X, Y, H;

    /// <summary>Where it began across, how fast it falls, how far and how fast it swings, the swing's phase.</summary>
    public double StartX, Fall, Swing, Pace, Phase;

    /// <summary>How long it has fallen, and how long it lies once down; 0 while it falls.</summary>
    public double Age, Lies;

    /// <summary>Whether it is down.</summary>
    public bool Down;
}
