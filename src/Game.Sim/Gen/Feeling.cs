// A biome's felt rule, resolved (BiomeRules.cs, decision 0060): the tiles that make it by id, each with its weight,
// the score that makes it felt, its rank and what it counts over, worked out once from its FeltRule. Game.Sim's Felt
// reads it with the census.

using Game.Content;

namespace Game.Gen;

public sealed record Feeling(ushort[] Tiles, int[] Weights, int AtLeast, int Rank, FeltOver Over);
