// The border of two lands, resolved for generation (BiomeRules.cs, decision 0173): the lands by their places in the tables, its rock, the ground under that and its floor by id, its field along the border and that of its patches of floor, and what lies loose there.

using Game.Content;

namespace Game.Gen;

public sealed record BorderRule
{
    public required BorderKind Kind { get; init; }

    /// <summary>The damp land and the dry one, by their places in the tables.</summary>
    public required int Damp { get; init; }
    public required int Dry { get; init; }

    public required ushort Wall { get; init; }
    public required ushort WallGround { get; init; }
    public required ushort Ground { get; init; }

    /// <summary>The salts of where along the border it lies, of its ragged edge, of the patches of its floor, and of how hot it is from place to place.</summary>
    public required int Stretches { get; init; }
    public required int Edges { get; init; }
    public required int Patches { get; init; }
    public required int Heats { get; init; }

    public required Litter[] Loose { get; init; }
}
