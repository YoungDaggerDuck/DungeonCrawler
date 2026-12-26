// A feather the Stranger has thrown (decision 0149): out it flies straight, stands in the floor for a moment, and comes home to him by the shortest way, whoever is on it. Dare.Tricks.cs moves them. Saved (Saves/DareJson.cs) and hashed (Dare.Mixed): a new field goes into both.

namespace Game.Sim;

public sealed class Quill
{
    public QuillAct Act;
    public double For;

    /// <summary>Where it is, and was a tick ago, in art pixels; the way it flies, a length of 1; and how far it still has to go before it comes down.</summary>
    public double X, Y, PreviousX, PreviousY, WayX, WayY, Left;

    /// <summary>Whether it has met somebody on this way.</summary>
    public bool Landed;

    /// <summary>One that has been flung out of the whirlwind (Dare.Whirl.cs): it does not stand in the floor, and does not come home.</summary>
    public bool Flung;
}
