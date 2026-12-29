// What is saved of the light thieves (Wicks.Keep; decision 0217).

namespace Game.Sim;

public sealed record WicksKept(WickDen[] Dens, WickFriend? Friend)
{
    public static readonly WicksKept None = new([], null);
}
