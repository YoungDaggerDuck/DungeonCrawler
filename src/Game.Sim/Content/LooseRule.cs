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

    /// <summary>With Where = Beside: the wall it lies beside, by name; with AtWater: the water.</summary>
    public string Beside { get; init; } = "";

    /// <summary>One tile in this many where the condition holds has it.</summary>
    public required int OneIn { get; init; }

    /// <summary>
    /// With ClumpOneIn over 0: it lies only in one square in so many, of ClumpAcross tiles a side, and there one tile in OneIn has it: so things lie by handfuls with bare ground between, as the sea leaves them
    /// (decision 0163).
    /// </summary>
    public int ClumpAcross { get; init; }
    public int ClumpOneIn { get; init; }

    /// <summary>
    /// With ClumpOneIn over 0: the object of another rule of the biome that lies by handfuls, in squares as broad, whose squares these are chosen among; "" for squares of its own. So a crag stands only where
    /// rocks do, in a share of their handfuls (decision 0164).
    /// </summary>
    public string ClumpsWith { get; init; } = "";

    /// <summary>
    /// For a thing two tiles long (decision 0164): its east piece, by name, Object being its west; "" for a thing of one tile. It lies only where both its tiles are bare ground of the rule's Ground, which it must
    /// name, in the one biome; anywhere, whatever walls are beside it; and a biome's rules for such things come before its others.
    /// </summary>
    public string East { get; init; } = "";

    /// <summary>For ground of basalt columns (decision 0172): how hot it is where the thing lies, at the least and at the most (Basalt.Heat).</summary>
    public int HeatFrom { get; init; }
    public int HeatTo { get; init; } = Basalt.MostHeat;

    /// <summary>It lies only in drifts (decision 0271): where this field is over its threshold. None: anywhere the rest of the rule lets it. With InWith it reads the field of the rule for that object in place of one of its own, by its own threshold: a wood's young trees stand round the old.</summary>
    public NoiseRule? In { get; init; }
    public string InWith { get; init; } = "";

    /// <summary>
    /// At most one in each square of so many tiles a side, and never in the square's last row or column, so that no two of it touch: trees. 0: no such thing. With ApartWith it shares the squares of the rule for that object, so that no two of them all touch.
    /// </summary>
    public int Apart { get; init; }
    public string ApartWith { get; init; } = "";

    /// <summary>True for what keeps off a way that was planned, as a tree does.</summary>
    public bool OffWays { get; init; }

    /// <summary>True if Object is the first of a row of four kinds that differ in colour: which lies there is the neighbourhood's (Tiles.UnderglowHue).</summary>
    public bool Coloured { get; init; }

    /// <summary>On a far land's own shore and in the sea off it (FarLand.Shore): it lies only so many tiles or more inside that land's edge (BiomeAt.Inside): ice, which the warm shore beside it has none of.</summary>
    public int Past { get; init; }

    /// <summary>The salt of its roll, xored with the seed. None: the hash of its role name ("hollows.loose.roots").</summary>
    public int? Salt { get; init; }
}
