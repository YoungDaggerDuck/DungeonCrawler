// What a save holds of the useful things (Kit.cs, decision 0236): straw men that stand, a wren that is about, a bridge that is still rolling, and the places torn maps have told of. Bombs that lie are kept no more than shots are (decision 0024): each is gone in a moment.

namespace Game.Sim;

public sealed record KitKept(IReadOnlyList<(double X, double Y, double Health, double Left)> Straw, Wren? Wren, RollingBridge? Bridge, IReadOnlyList<BuriedAt> Buried)
{
    /// <summary>The cranes in the air, and how long until the next may dive (decision 0247).</summary>
    public IReadOnlyList<PaperCrane> Cranes { get; init; } = [];
    public double CranesRest { get; init; }
}
