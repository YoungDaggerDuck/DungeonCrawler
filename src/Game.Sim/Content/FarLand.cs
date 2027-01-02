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

    /// <summary>
    /// A shore of its own (decision 0278; the owner, 1 January 2027: "Maybe also some rules so snow biome never meets sand biome straight againts each other?"), by the names of biomes with no rock: its beach, the shallows off it, and the shelf past those. "" for one that has the
    /// island's. Such a land has a beach wherever it comes to the sea, no rock of the coast's, and it keeps off sand altogether: its shore goes on for ShoreOut tiles past its edge either way, it runs into the land beside it over a narrow belt (Meets, half of it to each side), and nothing
    /// that is made of sand lies within ShoreOut of it (a valley's, an oasis's).
    /// </summary>
    public string Shore { get; init; } = "";
    public string Shallows { get; init; } = "";
    public string Shelf { get; init; } = "";
    public int ShoreOut { get; init; } = 40;
    public double Meets { get; init; } = 16;
}
