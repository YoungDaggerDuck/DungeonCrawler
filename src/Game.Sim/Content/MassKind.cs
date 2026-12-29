// A kind of mass of harder rock: a line of the table in MassKinds.cs.

namespace Game.Content;

public sealed record MassKind
{
    /// <summary>The name the console uses.</summary>
    public required string Name { get; init; }

    /// <summary>Its layers, from the outside in.</summary>
    public required MassLayer[] Layers { get; init; }

    /// <summary>For a plain kind: masses that go down as deep as this, in tiles, and no deeper than the next kind's. For a rare one 0.</summary>
    public double From { get; init; }

    /// <summary>For a rare kind: what it is in place of, by name; in how many of those one is it instead, past the sure land round home (0: never by chance); and how many of them there are near home in every world.</summary>
    public string Instead { get; init; } = "";
    public int OneIn { get; init; }
    public int NearHome { get; init; }

    /// <summary>The hollow in the middle of it, by the structure's name; "" for a mass that has nothing special at its heart.</summary>
    public string Heart { get; init; } = "";
}
