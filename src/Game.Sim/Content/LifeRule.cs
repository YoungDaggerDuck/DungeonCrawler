// What lives in a biome (decision 0049): a creature, by name, put on one open tile of the biome in so many when
// its chunk is first made, by an integer hash of the place. Data only; Game.Gen's Life reads it.

namespace Game.Content;

public sealed record LifeRule
{
    /// <summary>The creature, by name.</summary>
    public required string Creature { get; init; }

    /// <summary>One open tile of the biome in this many has one.</summary>
    public required int OneIn { get; init; }

    /// <summary>The salt of its roll, xored with the seed. None: the hash of its role name ("cinderways.life.cinderback").</summary>
    public int? Salt { get; init; }
}
