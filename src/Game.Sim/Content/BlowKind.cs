// A kind of blow: one line of the table in Blows.cs (engine guide §8.5). A blow is three times and a shape:
// it winds up, which is the warning the other side reads; it then lasts a while and lands a moment in; and at
// that moment its reach, a circle a little way in front of the one who strikes, hits everything hostile it touches.

namespace Game.Content;

public sealed record BlowKind
{
    public required string Name { get; init; }

    /// <summary>The sound it makes as it begins: a swing, a bite (a name in the client's sound library; "" for none).</summary>
    public string Sound { get; init; } = "";

    /// <summary>Seconds of winding up before the blow begins.</summary>
    public double Windup { get; init; }

    /// <summary>Seconds from the blow's beginning to its landing.</summary>
    public double LandsAt { get; init; }

    /// <summary>Seconds the blow lasts, from its beginning: the one who strikes cannot turn until it is over.</summary>
    public double Lasts { get; init; } = 0.25;

    /// <summary>The reach: a circle of this radius, its middle this far in front. Both in tiles.</summary>
    public double Radius { get; init; } = 0.5;
    public double Ahead { get; init; } = 0.5;

    /// <summary>The harm it does to what it hits, before armour and chance.</summary>
    public double Harm { get; init; }

    /// <summary>The speed it throws its target back with, in art pixels a second.</summary>
    public double Push { get; init; } = 100;

    /// <summary>True for a blade: the path it cuts through the air is seen (the client's SlashArt).</summary>
    public bool Sweeps { get; init; }

    /// <summary>The speed the one who strikes is thrown forward with as the blow begins.</summary>
    public double Lunge { get; init; }
}
