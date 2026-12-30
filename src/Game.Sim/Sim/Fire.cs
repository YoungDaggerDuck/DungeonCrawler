// A patch of burning ground (Fires.cs): where it is, on the ground in art pixels, and how long it has burnt.

namespace Game.Sim;

public sealed class Fire
{
    public int Id { get; init; }
    public double X { get; init; }
    public double Y { get; init; }

    /// <summary>Seconds it has burnt.</summary>
    public double Age { get; internal set; }

    /// <summary>Seconds it burns in all.</summary>
    public double Lasts { get; init; }

    /// <summary>True for one out of a jar somebody has thrown (decision 0236): it burns creatures too.</summary>
    public bool Thrown { get; init; }
}
