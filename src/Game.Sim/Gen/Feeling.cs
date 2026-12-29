// A biome's felt rule, resolved (BiomeRules.cs, decision 0060): the tiles that make it by id, each with its weight,
// the score that makes it felt, its rank and what it counts over, worked out once from its FeltRule; and, for a rule
// gated by the ground underfoot (decision 0073), which grounds it is felt on, by tile id, and how far round a place it
// counts. Game.Sim's Felt reads it with the census and the world.

using Game.Content;

namespace Game.Gen;

public sealed record Feeling(ushort[] Tiles, int[] Weights, int AtLeast, int Rank, FeltOver Over)
{
    /// <summary>By tile id: true for a ground it is felt on. None: it is felt on any ground.</summary>
    public bool[]? Underfoot { get; init; }

    /// <summary>The biome of the map, by its place in the tables, where it is not felt; -1 for none.</summary>
    public int Unless { get; init; } = -1;

    /// <summary>For a rule counted near: how many tiles round the place, across or down.</summary>
    public int Reach { get; init; }
}
