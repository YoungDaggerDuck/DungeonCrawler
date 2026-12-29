// How it stands with the slime that ate a chest, while somebody is near it (Gulps.cs; decision 0218). What it has spat out is in its tile, and stays so; the rest is forgotten when nobody is there any more.

namespace Game.Sim;

public sealed class GulpState
{
    /// <summary>The tile in the middle of it.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    public required Gulper Self { get; init; }

    public GulpAct Act { get; set; }

    /// <summary>For how many seconds it has been at that; how long it waits yet before it does something; for how long somebody has stood right by it; and for how long nobody has been about.</summary>
    public double For { get; set; }
    public double Rest { get; set; }
    public double Near { get; set; }
    public double Alone { get; set; }

    /// <summary>How many small ones have come off it, by how much of it is gone; and how often it has spat, waking.</summary>
    public int Budded { get; set; }
    public int Spits { get; set; }

    public List<Spat> InAir { get; init; } = [];

    internal void Does(GulpAct act) => (Act, For) = (act, 0);
}
