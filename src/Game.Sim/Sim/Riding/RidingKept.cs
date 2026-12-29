// What a save keeps of a cart that is moving (decision 0214; Riding.cs): the cart, and who it has run over since it last stood still.

namespace Game.Sim;

public sealed record RidingKept(Ride? Ride, int[] Over)
{
    public static readonly RidingKept None = new(null, []);
}
