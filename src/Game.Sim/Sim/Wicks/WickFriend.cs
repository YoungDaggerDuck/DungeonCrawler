// A light thief that has come along with the player (Wicks.Along.cs; decision 0217): until which hour, and where it is.

namespace Game.Sim;

public sealed class WickFriend
{
    public Walker Self { get; init; } = new();

    /// <summary>Until which hour of the world it stays; and for how long it has been taking its leave, in seconds: 0 while it does not.</summary>
    public required double Until { get; init; }
    public double Leaves { get; set; }

    internal ulong Mixed(ulong h) => Hashing.Mix(Hashing.Mix(Self.Mixed(h), Until), Leaves);
}
