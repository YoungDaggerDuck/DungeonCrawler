// Another ground that lies in a biome's floor where a field of noise says so (decision 0271): a pond's ice and bare earth in the snow, the pools of a marsh and the wet peat round them, a river of lava. A biome has as many as it likes, and the first of them that holds at a
// tile is what lies there (BiomeKind.Grounds). Data only, naming tiles by string.

namespace Game.Content;

public sealed record GroundPatch
{
    /// <summary>The ground, by name.</summary>
    public required string Ground { get; init; }

    /// <summary>It lies where this is over its threshold; or, with Under, where it is under it: for a ridged field the lines along its middle, a river.</summary>
    public NoiseRule? Where { get; init; }
    public bool Under { get; init; }

    /// <summary>The ground of a patch before it whose field it reads, in place of one of its own: so a ground with a lower threshold lies round the other as its bank.</summary>
    public string With { get; init; } = "";

    /// <summary>In place of a field of its own: the land, by name, whose ground of this kind goes on here by the very same fields, as lava runs down onto the beach of the isle it is from. That land comes before this one in the table.</summary>
    public string Goes { get; init; } = "";

    /// <summary>
    /// For water that moves: no piece of it is farther across than about so many tiles, since a water is drawn whole (Rendering/Water). Between two pieces there is a neck of land, some two tiles broad, which is also how one goes dry-shod. 0: as far as it likes.
    /// </summary>
    public int Within { get; init; }

    /// <summary>On a far land's own shore (FarLand.Shore): it lies only so many tiles or more from the water and from where that land ends (BiomeAt.Inside).</summary>
    public int Past { get; init; }

    /// <summary>And by how much its threshold is harder to come over where it begins there, and less and less so for eight tiles more: so it runs out in tongues toward the sea, and not along a line.</summary>
    public double Thins { get; init; }
}
