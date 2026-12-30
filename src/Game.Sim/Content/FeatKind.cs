// How much of it a sword does that there is only one of: a line of the table in FeatKinds.cs (decision 0238).

namespace Game.Content;

public sealed record FeatKind
{
    public required Feat Feat { get; init; }

    /// <summary>How many of it come at once, side by side.</summary>
    public int Many { get; init; } = 1;

    /// <summary>The harm it does, before armour and chance, and how it throws whom it meets, in art pixels a second. (What flies has its own: Shots.cs.)</summary>
    public double Harm { get; init; }
    public double Push { get; init; }

    /// <summary>How far it goes, how broad it is felt, and how fast it goes, in tiles; for a ring that runs out from somebody, Fast is in how many seconds it is as far out as it goes.</summary>
    public double Far { get; init; }
    public double Broad { get; init; }
    public double Fast { get; init; }

    /// <summary>For what comes up in a row, one after another: how far out each of them is, in tiles; how long one comes after the one before it, and how long after its ground has moved it strikes, in seconds; and how much broader each is felt than the last.</summary>
    public double[] Row { get; init; } = [];
    public double Each { get; init; }
    public double Strikes { get; init; }
    public double Wider { get; init; }

    /// <summary>For how long it is yet to be seen when nothing more comes of it, in seconds.</summary>
    public double Stays { get; init; } = 0.7;

    /// <summary>What flies from it, by name (Shots.cs); "" for nothing.</summary>
    public string Shot { get; init; } = "";

    /// <summary>The light it gives as long as it is chosen, in tiles; 0 for none.</summary>
    public double Lights { get; init; }
}
