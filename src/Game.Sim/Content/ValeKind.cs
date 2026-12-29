// What a valley is made of in a land (decision 0165; Vales.cs has the kinds, ValeShape.cs where valleys run): its grounds in bands from its edge in, as a ringed place has them (the last, 0 deep, its ground under the sky), what
// its way is worn to along its middle, and what is strewn over it by the rules of nature a meadow is strewn by (decision 0080: RingStrewn), with patches and a pool now and then. Everything it lays is a letter of its legend.
// Data only; a biome names its kind (BiomeKind.Vale).

namespace Game.Content;

public sealed record ValeKind
{
    public required string Name { get; init; }

    /// <summary>What its letters lay.</summary>
    public required StructureLetter[] Legend { get; init; }

    /// <summary>Its bands, from its edge inwards, each so many tiles deep; the last, 0 deep, is the ground under its sky.</summary>
    public required RingBand[] Bands { get; init; }

    /// <summary>The letter of what its way is worn to along its middle, where it is (a share of a soft field), or none: bare earth in a green valley.</summary>
    public char Way { get; init; } = '\0';
    public double WayShare { get; init; } = 0.55;

    /// <summary>The rock along it, where that is not the land's own (decision 0202); null for the land's.</summary>
    public Girdle? Girdle { get; init; }

    /// <summary>A pool in a stretch of it that is broad enough, patches of another ground, and what is strewn, in this order: each as a ringed place's (RingedRule).</summary>
    public RingPool? Pool { get; init; }
    public RingPool[] Patches { get; init; } = [];
    public RingStrewn[] Strewn { get; init; } = [];
}
