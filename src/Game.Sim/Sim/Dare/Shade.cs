// One of the three the Stranger is for a moment (decision 0152): two of them are nothing but feathers, and each goes through where somebody stands, one after the other. Dare.Three.cs moves them. Saved (Saves/DareJson.cs) and hashed (Dare.Mixed): a new field goes into
// both.

namespace Game.Sim;

public sealed class Shade
{
    /// <summary>Which of them it is, in the order they go; the last is he himself.</summary>
    public required int Number { get; init; }

    /// <summary>Where it is, and was a tick ago, in art pixels.</summary>
    public double X, Y, PreviousX, PreviousY;

    /// <summary>The way it goes, a length of 1; from where to where.</summary>
    public double WayX, WayY = 1, FromX, FromY, ToX, ToY;

    /// <summary>Whether it has gone, and whether it has met somebody on its way.</summary>
    public bool Gone, Landed;
}
