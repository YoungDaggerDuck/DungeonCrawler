// How much of it a sword does that there is only one of: a line of the table in FeatKinds.cs (decision 0238).

namespace Game.Content;

public sealed record FeatKind
{
    public required Feat Feat { get; init; }

    /// <summary>At every how many strokes the whole of it comes; or, for the fifth ember, how many hits it takes; for the bees', at every how many hits.</summary>
    public int Every { get; init; } = 3;

    /// <summary>The harm it does, before armour and chance, and how it throws whom it meets, in art pixels a second.</summary>
    public double Harm { get; init; }
    public double Push { get; init; }

    /// <summary>How far it goes, how broad it is felt, and how fast it goes, in tiles.</summary>
    public double Far { get; init; }
    public double Broad { get; init; }
    public double Fast { get; init; }

    /// <summary>What flies from it, by name (Shots.cs); "" for nothing.</summary>
    public string Shot { get; init; } = "";

    /// <summary>The light it gives as long as it is chosen, in tiles; 0 for none.</summary>
    public double Lights { get; init; }
}
