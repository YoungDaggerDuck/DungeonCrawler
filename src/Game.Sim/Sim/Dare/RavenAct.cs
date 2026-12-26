// What one of the Stranger's ravens is doing (Raven.cs; decision 0149). Saved by its name.

namespace Game.Sim;

public enum RavenAct : byte
{
    /// <summary>It goes round with the others.</summary>
    Rounds,

    /// <summary>It hangs in the air and looks at somebody.</summary>
    Turns,

    /// <summary>It dives at where they stood.</summary>
    Dives,

    /// <summary>It climbs back to its place among the others.</summary>
    Climbs,

    /// <summary>It hangs at one side of the hall, wing to wing with others; and flies across it with them (Dare.Lines.cs).</summary>
    Abreast, Rushes,
}
