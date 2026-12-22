// A kind of blow: one line of the table in Blows.cs (engine guide §8.5). A blow is three times and a shape:
// it winds up, which is the warning the other side reads; it then lasts a while and lands a moment in; and at
// that moment its reach, a circle a little way in front of the one who strikes, hits everything hostile it touches.

namespace Game.Content;

public sealed record BlowKind
{
    public required string Name { get; init; }

    /// <summary>The sound it makes as it begins: a swing, a bite (a name in the client's sound library; "" for none).</summary>
    public string Sound { get; init; } = "";

    /// <summary>The sound of the warning, as the winding up begins, and of its landing; "" for none.</summary>
    public string Warns { get; init; } = "";
    public string Lands { get; init; } = "";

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

    /// <summary>
    /// Seconds in the air for a blow that is a leap (decision 0114): the one who strikes goes, over this time, to where its
    /// target was as it left the ground, and the blow lands as it does. 0 for a blow struck where it stands.
    /// </summary>
    public double Leaps { get; init; }

    /// <summary>
    /// How far a leap leads one who walks on, as a share of the way they go while it is in the air: 0 comes down where they were,
    /// 1 where they will be.
    /// </summary>
    public double Leads { get; init; }

    /// <summary>True for a blow that hits all round, what is behind the striker too.</summary>
    public bool Round { get; init; }

    /// <summary>True for a blow that takes the player in and holds them (Game.Sim's Hold), its harm done at each squeeze.</summary>
    public bool Swallows { get; init; }

    /// <summary>True for a blow the one who strikes does not outlive.</summary>
    public bool Ends { get; init; }

    /// <summary>The speed the one who strikes is thrown forward with as the blow begins.</summary>
    public double Lunge { get; init; }
}
