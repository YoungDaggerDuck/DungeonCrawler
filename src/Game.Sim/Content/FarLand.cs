// A far land of the great island (decision 0271): one that has no side of it as the lands round home do, but lies out past them in one great piece, as large as its line says whatever shape the seed gave the island. Numbers and names only; Game.Gen's
// Island grows it out of the seed (Island.Far.cs), and the map runs its edge into the land beside it as any two lands run together (Meeting).

namespace Game.Content;

public enum FarLies
{
    /// <summary>At a shore, along a good stretch of it.</summary>
    Shore,

    /// <summary>Out at an end of the island, over against the one at the shore.</summary>
    End,

    /// <summary>Inland, between the two.</summary>
    Inland,
}

public sealed record FarLand
{
    /// <summary>Its biome, by name.</summary>
    public required string Biome { get; init; }

    /// <summary>How much of all the island's land it is.</summary>
    public required double Share { get; init; }

    public required FarLies Lies { get; init; }

    /// <summary>Of the masses of harder rock that would lie in it, so many in a hundred do: an open land is to stay open.</summary>
    public int Masses { get; init; } = 100;
}
