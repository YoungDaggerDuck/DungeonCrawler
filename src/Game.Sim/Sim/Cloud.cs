// One cloud that hangs somewhere, or a pool that lies there (Clouds.cs; decision 0266).

using Game.Content;

namespace Game.Sim;

public sealed class Cloud
{
    public required int Id { get; init; }
    public required CloudKind Kind { get; init; }

    /// <summary>The middle of it, on the ground, in art pixels.</summary>
    public required double X { get; init; }
    public required double Y { get; init; }

    /// <summary>Whose it is: it does nothing to them nor to their side.</summary>
    public required Being Of { get; init; }

    /// <summary>How long there has been something of it, in seconds.</summary>
    public double Age { get; internal set; }

    /// <summary>Whether it does anything yet: at its end it is only seen to go.</summary>
    public bool Bites => Age < Kind.Lasts - Kind.Thins;
}
