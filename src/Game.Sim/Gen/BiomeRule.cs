// A biome, resolved for generation (BiomeRules.cs): its tiles by id, its rules of noise as fields with their
// salts, what lies loose, its native creature and how it is felt, worked out once from its BiomeKind.

using Game.Content;

namespace Game.Gen;

public sealed record BiomeRule
{
    public required BiomeKind Kind { get; init; }

    /// <summary>The zone it is in, by its place in the tables; -1 for a biome of places (decision 0073), which no map has.</summary>
    public required int Zone { get; init; }

    /// <summary>True for a biome of places: never on the map, only felt where a natural place's ground is (decision 0073).</summary>
    public bool OfPlaces => Zone < 0;

    /// <summary>Its rock and the ground under it; its seam's, where the seam's field is over its threshold.</summary>
    public required ushort Wall { get; init; }
    public required ushort WallGround { get; init; }
    public ushort SeamWall { get; init; }
    public ushort SeamGround { get; init; }
    public Field? Seam { get; init; }

    /// <summary>Its floor, and a patch of another ground where the patch's field is over its threshold.</summary>
    public required ushort Ground { get; init; }
    public ushort PatchGround { get; init; }
    public Field? Patch { get; init; }

    /// <summary>Open where its margin is over 0; none for solid rock.</summary>
    public Field? Open { get; init; }

    public Field? Pits { get; init; }

    public Litter[] Loose { get; init; } = [];

    /// <summary>Its light, as a structure lays it (Letters' L): the first thing it lays loose that glows, else a torch.</summary>
    public ushort Light { get; init; } = Tiles.Torch;

    /// <summary>The hollows a plot whose middle is in it has, if any (Plot.cs).</summary>
    public HollowRule? Hollows { get; init; }

    /// <summary>
    /// Its native creature, by id (0 for none): what a structure's places for a creature ('C') hold when laid in it,
    /// from its line of the table (BiomeKind.Native), resolved in BiomeRules alone.
    /// </summary>
    public ushort Native { get; init; }

    /// <summary>How it is felt from the tiles round a place (Feeling.cs, decision 0060); none if it is never felt.</summary>
    public Feeling? Felt { get; init; }
}
