// A crab of the shore, as it is just now (decision 0168; Crabs.cs has what it does).

namespace Game.Life;

public enum CrabState
{
    /// <summary>Under the sand and on its way out of it; about; on the run from somebody; digging itself in; gone.</summary>
    Comes,
    Stands,
    Runs,
    Flees,
    Digs,
    Gone,
}

public sealed class Crab
{
    public required int Id { get; init; }

    /// <summary>The middle of its feet, in art pixels.</summary>
    public required double X { get; set; }
    public required double Y { get; set; }

    public CrabState State { get; set; }

    /// <summary>How long it has done that, and how long it means to, in seconds.</summary>
    public double For { get; set; }
    public double Until { get; set; }

    /// <summary>Which way it runs, sideways as it always does: 1 east, −1 west; and how much down or up the beach with it.</summary>
    public int Way { get; set; } = 1;
    public double Slants { get; set; }

    /// <summary>True while it holds up its claws.</summary>
    public bool Waves { get; set; }

    /// <summary>How far it has run since it came, in pixels: its legs go by that.</summary>
    public double Ran { get; set; }
}
