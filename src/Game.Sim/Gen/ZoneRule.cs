// A zone of the world's shape, resolved for generation (BiomeRules.cs): where it begins and ends, in tiles from
// the centre, how many tiles before its end it closes, how many rounds its sectors go, the biomes that fill it
// with their shares, in the order of the table, and its own ways, if it has any.

using Game.Content;

namespace Game.Gen;

public sealed record ZoneRule(Zone Kind, int Inner, int Outer, int Closing, int Rounds, int[] Biomes, int[] Shares, Field? Ways)
{
    /// <summary>True if it goes on without end.</summary>
    public bool Endless => Outer == Zone.Endless;

    /// <summary>The shares of its biomes, added up.</summary>
    public int TotalShare { get; } = Shares.Sum();
}
