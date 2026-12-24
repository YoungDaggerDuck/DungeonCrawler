// One thing as it is being given to the player (Giving.cs).

namespace Game.Sim;

/// <summary>Something being given: what, from where in the world, in art pixels, and for how long it has been.</summary>
public sealed class Given
{
    public required ushort Item { get; init; }
    public required double FromX { get; init; }
    public required double FromY { get; init; }
    public double For { get; set; }
}
