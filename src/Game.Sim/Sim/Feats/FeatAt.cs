// Something a sword has begun that there is only one of, and that goes on by itself (Feats.cs; decision 0238): a row of teeth of rock, a wave of fire, a star on its way down, a cart, a whale, petals that are about to cut. Like a shot in the air it is hashed and not saved: it is over within a second.

using Game.Content;

namespace Game.Sim;

public sealed class FeatAt
{
    public required int Id { get; init; }
    public required FeatKind Of { get; init; }

    /// <summary>Where it begins and which way it goes (a length of 1), in art pixels; and how far.</summary>
    public required double X { get; init; }
    public required double Y { get; init; }
    public required double DirX { get; init; }
    public required double DirY { get; init; }
    public double Far { get; set; }

    /// <summary>How long it has been, below nothing while it is yet to come; and how far on it is, in steps of its own.</summary>
    public double Since { get; set; }
    public int Steps { get; set; }

    /// <summary>What it does to whom it meets, before armour and chance.</summary>
    public double Harm { get; init; }

    /// <summary>True once nothing more comes of it, though it is still to be seen for a moment.</summary>
    public bool Over { get; set; }

    internal List<Being> Struck { get; } = [];

    /// <summary>Where it has got to.</summary>
    public (double X, double Y) At(double far) => (X + DirX * far, Y + DirY * far);
}
