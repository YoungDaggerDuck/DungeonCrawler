// A kind of the meadow's birds (decision 0101): the numbers of the approved film (tools/mockups/look_birds_behaviour.py's
// KINDS). The table is Flock's; their pictures BirdArt's.

namespace Game.Life;

public sealed record BirdKind
{
    /// <summary>Its number among BirdArt's kinds, and its name.</summary>
    public required int Art { get; init; }
    public required string Name { get; init; }

    /// <summary>How fast it flies, in art pixels a second.</summary>
    public required double Speed { get; init; }

    /// <summary>How long it sits in a tree before it chooses again, in seconds, least and most.</summary>
    public required double SitLeast { get; init; }
    public required double SitMost { get; init; }

    /// <summary>The share of its choices that take it down to the grass.</summary>
    public required double Forage { get; init; }

    /// <summary>How near the player may come before it may take fright, in tiles: on the grass, and in a tree.</summary>
    public required double OnGround { get; init; }
    public required double InTree { get; init; }

    /// <summary>Its boldness, drawn between these as it comes: the bolder, the less often it takes fright.</summary>
    public required double BoldLeast { get; init; }
    public required double BoldMost { get; init; }

    /// <summary>How long a beat of its wings takes, in seconds; whether it bounds (three beats, then its wings shut); whether it goes in a pair.</summary>
    public required double Beat { get; init; }
    public bool Bounds { get; init; }
    public bool Pairs { get; init; }

    /// <summary>How often it comes among the others, in shares.</summary>
    public required int Weight { get; init; }
}
