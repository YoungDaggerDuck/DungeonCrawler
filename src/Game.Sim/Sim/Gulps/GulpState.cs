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

    // ---- Once it has torn loose (Gulps.Loose.cs) ----

    /// <summary>True once it has: it is no tiles any more, but where it says.</summary>
    public bool Loose { get; set; }

    /// <summary>Its middle on the floor; and from where to where it leaps, in art pixels.</summary>
    public double AtX { get; set; }
    public double AtY { get; set; }
    public double FromX { get; set; }
    public double FromY { get; set; }
    public double ToX { get; set; }
    public double ToY { get; set; }

    /// <summary>How much of its supper is out of it; how often it has leapt; how often somebody inside it has pulled at something, this time; and which tiles it lay on, a bit each.</summary>
    public int Gone { get; set; }
    public int Hops { get; set; }
    public int Tugs { get; set; }
    public int Shape { get; set; }

    /// <summary>How much of it there was the tick before, for whoever strikes it from inside.</summary>
    public double Had { get; set; }

    /// <summary>How long ago they last pulled at something in there, in seconds.</summary>
    public double Tugged { get; set; }

    /// <summary>Its middle on the floor, wherever it is.</summary>
    public (double X, double Y) At => Loose ? (AtX, AtY) : Gulps.Middle(X, Y);

    /// <summary>How large it is, against how it lay there: with a part of itself gone it is less.</summary>
    public double Size => Loose ? Gulps.Less : 1;

    /// <summary>How high off the floor it is, in art pixels.</summary>
    public double High => Act switch
    {
        GulpAct.Leaps => 4 * Gulps.LeapHigh * Math.Clamp(For / Gulps.LeapsFor, 0, 1) * (1 - Math.Clamp(For / Gulps.LeapsFor, 0, 1)),
        GulpAct.Soars => Gulps.SoarHigh * Math.Min(1, 1 - (1 - Math.Min(1, For / Gulps.RisesFor)) * (1 - Math.Min(1, For / Gulps.RisesFor))),
        GulpAct.Falls => Gulps.SoarHigh * (1 - Math.Clamp(For / Gulps.FallsFor, 0, 1) * Math.Clamp(For / Gulps.FallsFor, 0, 1)),
        _ => 0,
    };

    internal void Does(GulpAct act) => (Act, For) = (act, 0);
}
