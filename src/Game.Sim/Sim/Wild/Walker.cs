// Somebody on their feet out in the world who is no beast and no player (Wayfinding.cs moves them; decision 0215): where they stand, which way they look, which tile they are on their way to, and how far they have walked, for the picture of a step.

using Game.Content;

namespace Game.Sim;

public sealed class Walker
{
    /// <summary>Where their feet are, in art pixels, and where they were a tick ago.</summary>
    public double X { get; set; }
    public double Y { get; set; }
    public double PreviousX { get; set; }
    public double PreviousY { get; set; }

    public SpotWay Way { get; set; }

    /// <summary>The tile they are walking to, if they walk.</summary>
    public bool Walks { get; set; }
    public int NextX { get; set; }
    public int NextY { get; set; }

    /// <summary>How far they have come, in art pixels.</summary>
    public double Walked { get; set; }

    public void Put(double x, double y, SpotWay way) => (X, Y, PreviousX, PreviousY, Way, Walks) = (x, y, x, y, way, false);

    /// <summary>They look the way they go; one who goes aslant keeps to the side they looked to already.</summary>
    public void Turn(double dx, double dy)
    {
        double ax = Math.Abs(dx), ay = Math.Abs(dy);
        if (ax + ay < 1e-6) return;
        bool aside = Way is SpotWay.East or SpotWay.West ? ax > ay * 0.72 : ax > ay * 1.3;
        Way = aside ? dx < 0 ? SpotWay.West : SpotWay.East : dy < 0 ? SpotWay.North : SpotWay.South;
    }

    internal ulong Mixed(ulong h)
    {
        foreach (double v in (ReadOnlySpan<double>)[X, Y, Walked]) h = Hashing.Mix(h, v);
        // (Where one is going is nothing while one stands, and is not saved then.)
        return Walks ? Hashing.Mix(Hashing.Mix(h, (ulong)(uint)NextX << 32 | (uint)NextY), (uint)Way << 1 | 1u) : Hashing.Mix(h, (uint)Way << 1);
    }
}
