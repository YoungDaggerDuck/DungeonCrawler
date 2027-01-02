// Where a kind of structure stands, and how often (decision 0053): a line of its Sites, naming a biome by string. In
// the first area, whose ground the plan lays out, the plan places Count of them; in a zone planned by plots (the
// ring), a plot whose middle is in the biome has one as a candidate one time in OneIn, or there are InWorld of them in all. Every tile of a structure's
// edge must be in a biome it names. Data only; Game.Gen's StructureRules reads it.

namespace Game.Content;

public sealed record StructureSite
{
    /// <summary>The biome it may stand in, by name (Biomes.cs).</summary>
    public required string Biome { get; init; }

    /// <summary>
    /// In a mass of harder rock (decision 0181), in its layer of this wall, by name: a hollow in the rock, that no way leads to. The biome is then the layer's own, one of places. Of a layer's hollows it is as many as its Weight is of all their weights. A
    /// rare one has none: it is in one mass of so many that have such a layer broad enough for it, once, and in one near home in every world. One that is the heart of a mass is named there (MassKind.Heart), and has neither. "" for one that stands in the open land.
    /// </summary>
    public string InMass { get; init; } = "";
    public int Weight { get; init; }
    public int RareOneIn { get; init; }

    /// <summary>In the first area: how many the plan places.</summary>
    public int Count { get; init; }

    /// <summary>In a zone planned by plots: a candidate in one plot in so many whose middle is in the biome. 0: none.</summary>
    public int OneIn { get; init; }

    /// <summary>
    /// In a zone planned by plots, in place of OneIn: how many there are in the whole world, for one too large to find room in most plots and worth looking for (decision 0120), and how many plots lie from
    /// one to the next at the least.
    /// </summary>
    public int InWorld { get; init; }
    public int Apart { get; init; } = 2;

    /// <summary>On the isles of a land (milestone 30): how many of it each isle has, in place of OneIn and InWorld. 0 for one that is not told so.</summary>
    public int OnIsle { get; init; }

    /// <summary>Only so near the sea: its middle from so many tiles of the shore to so many (Island.Shore). (0, 0) for anywhere.</summary>
    public (int From, int To) ByShore { get; init; }

    /// <summary>Only where two lands run into each other (decision 0173): its middle well inside the belt in which they lie strewn in each other, so that it has something of both round it.</summary>
    public bool OnBorder { get; init; }

    /// <summary>Of those there are a set number of in the world: as near as there is room to where a gate's way out ends, and chosen before the others, instead of anywhere (decision 0140): the first house one comes to.</summary>
    public bool ByTheGate { get; init; }
}
