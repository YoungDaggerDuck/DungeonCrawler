// A loose rule, resolved for generation (BiomeRules.cs): the object, the ground it lies on (0 for any), where it
// lies, the wall it lies beside, how often and its salt, worked out once from its LooseRule; and for a thing two
// tiles long, its east piece.

using Game.Content;

namespace Game.Gen;

public sealed record Litter(ushort Object, ushort Ground, LooseWhere Where, ushort Beside, int OneIn, int Salt)
{
    /// <summary>With ClumpOneIn over 0: only in one square in so many, of ClumpAcross tiles a side (LooseRule).</summary>
    public int ClumpAcross { get; init; }
    public int ClumpOneIn { get; init; }

    /// <summary>How far inside a far land's edge it lies at the least (LooseRule.Past).</summary>
    public int Past { get; init; }

    /// <summary>The salt its squares are chosen by: its own, or that of the rule it lies in handfuls with (LooseRule.ClumpsWith).</summary>
    public int ClumpSalt { get; init; } = Salt;

    /// <summary>For a thing two tiles long: its east piece (LooseRule.East); none for a thing of one tile. A thing that stands over two tiles by its state (TileKind.Wide) is its own.</summary>
    public ushort East { get; init; }

    /// <summary>How hot the ground is where it lies, at the least and at the most (LooseRule.HeatFrom).</summary>
    public int HeatFrom { get; init; }
    public int HeatTo { get; init; } = Basalt.MostHeat;

    /// <summary>The field it lies in drifts by, its own or another rule's with its own threshold (LooseRule.In); the squares it stands apart in and the salt they are told by (LooseRule.Apart); whether it keeps off planned ways; and whether its colour is the neighbourhood's.</summary>
    public Field? In { get; init; }
    public int Apart { get; init; }
    public int ApartSalt { get; init; } = Salt;
    public bool OffWays { get; init; }
    public bool Coloured { get; init; }

    /// <summary>True for a thing that stops feet: it lies on no way that was planned.</summary>
    public bool Blocks { get; } = Tiles.Of(Object).Blocks;
}
