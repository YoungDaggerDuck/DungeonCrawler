// The world's shape (engine guide §8.8 [model], decision 0047): zones from the centre out, one line each, each
// filled by the biomes of the table that name it. The first zone is the first area, a disc of 96 tiles whose
// chambers and passages the plan lays out; past it is rimstone, without end. Data only.

namespace Game.Content;

public static class WorldShape
{
    /// <summary>The first area is a disc of this many tiles round the centre (decision 0019).</summary>
    public const int Centre = 96;

    public static readonly Zone[] Zones =
    [
        new() { Name = "centre", Outer = Centre, Closing = 3 },
        new() { Name = "rimstone" },
    ];
}
