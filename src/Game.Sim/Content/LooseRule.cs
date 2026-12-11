// What a biome lays loose on its open ground (decision 0046): an object, the ground it lies on, where it lies
// (beside a kind of wall, away from every wall, or anywhere), and how often, one tile in so many, by an integer
// hash of the place. A rule applies where its condition and its roll both pass, and the first of a biome's rules
// that does wins. What a biome lays loose that glows is its light. Data only, naming tiles by string.

namespace Game.Content;

public sealed record LooseRule
{
    /// <summary>The object it lays, by name.</summary>
    public required string Object { get; init; }

    /// <summary>The ground it lies on, by name; "" for any.</summary>
    public string Ground { get; init; } = "";

    /// <summary>Where it lies, as read from the walls of the four tiles beside the tile.</summary>
    public LooseWhere Where { get; init; } = LooseWhere.Anywhere;

    /// <summary>With Where = Beside: the wall it lies beside, by name.</summary>
    public string Beside { get; init; } = "";

    /// <summary>One tile in this many where the condition holds has it.</summary>
    public required int OneIn { get; init; }

    /// <summary>The salt of its roll, xored with the seed. None: the hash of its role name ("hollows.loose.roots").</summary>
    public int? Salt { get; init; }
}
