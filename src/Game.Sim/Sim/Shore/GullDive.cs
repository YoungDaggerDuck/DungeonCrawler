// One of the gulls a whistle has called (Shore.Calls.cs; decision 0168): where it comes down, in art pixels, how many ticks until it does (less than nothing once it has, while it flies off again), and from which side it comes. The client draws its way through the air from these alone.

namespace Game.Sim;

public sealed class GullDive
{
    public required double X { get; set; }
    public required double Y { get; set; }
    public required int In { get; set; }

    /// <summary>1 if it comes out of the west and goes on to the east, −1 the other way.</summary>
    public required int Way { get; init; }

    /// <summary>The creature it is after, by its number; 0 for none yet.</summary>
    public int After { get; set; }
}
