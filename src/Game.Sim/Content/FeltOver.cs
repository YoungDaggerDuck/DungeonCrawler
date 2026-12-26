// Over what a biome's felt rule counts (FeltRule.cs, decision 0060): the 3 × 3 chunks round a place, or the place's
// own chunk alone. A band that no one can stand in reads its own chunk, so that the passage a gate cuts through it is
// felt as the band and not as the biomes on either side. A place's rule counts the tiles near, within its reach,
// read from the world (decision 0073), so that its border is its own outline and not a chunk's.

namespace Game.Content;

public enum FeltOver
{
    /// <summary>The 3 × 3 chunks round the place's own: what a biome one can walk in is felt from.</summary>
    Round,

    /// <summary>The place's own chunk alone: what a band of rock is felt from.</summary>
    Own,

    /// <summary>The square of FeltRule.Reach tiles round the place: what a natural place is felt from (decision 0073).</summary>
    Near,
}
