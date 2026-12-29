// Whoever has just been let out of a cage (Camps.Cage.cs; decision 0216): somebody who thanks the player and goes, or a beast that runs down whoever put it in there. There is one of it at the most.

namespace Game.Sim;

public sealed class Freed
{
    /// <summary>The camp it was let out in, by its number; and what it is, as Camp.Captive says it.</summary>
    public required int Camp { get; init; }
    public required int What { get; init; }

    public Walker Self { get; init; } = new();

    /// <summary>For how long it has been out, in seconds; and whether it has said what it has to say, or is on its way out.</summary>
    public double For { get; set; }
    public bool Leaves { get; set; }

    /// <summary>For a beast: which way it runs, and how many it has run down.</summary>
    public double DX { get; set; }
    public double DY { get; set; }
    public int Met { get; set; }
}
