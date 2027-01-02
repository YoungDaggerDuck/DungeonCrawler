// A kind of structure, resolved for generation (StructureRules.cs): its line of the table, its place in it, its sites
// with their biomes by their places in the tables, and the generator and salts it draws with in a plot, worked out
// once from its StructureKind.

using Engine;
using Game.Content;

namespace Game.Gen;

public sealed record StructureRule
{
    public StructureKind Kind { get; }

    /// <summary>Its place in the table of structures.</summary>
    public required int Index { get; init; }

    /// <summary>The ground its floors are of (StructureKind.Floor), or none for the biome's.</summary>
    public ushort Floor { get; init; }

    /// <summary>Where it stands: a biome by its place in the tables, how many in the first area, one plot in how many elsewhere.</summary>
    public required (int Biome, int Count, int OneIn)[] Sites { get; init; }

    /// <summary>Those there are a set number of in the world (StructureSite.InWorld): the biome by its place in the tables, how many, and how many plots apart.</summary>
    public (int Biome, int Many, int Apart)[] InWorld { get; init; } = [];

    /// <summary>Those each isle of a land has a number of (StructureSite.OnIsle): the biome by its place in the tables, and how many.</summary>
    public (int Biome, int Many)[] OnIsle { get; init; } = [];

    /// <summary>From how near the sea to how far off its middle may lie, in tiles; (0, 0) for anywhere.</summary>
    public (int From, int To) ByShore { get; init; }

    /// <summary>True for one that lies as near as it can to where a gate's way out ends (StructureSite.ByTheGate).</summary>
    public bool ByTheGate { get; init; }

    /// <summary>What most of the rock along a hollow's walls is (StructureKind.Lined); none for the layer's own.</summary>
    public ushort Lined { get; init; }

    /// <summary>True for one that has sand in it: none stands near snow (BiomeMap.OffSand, decision 0278).</summary>
    public bool Sandy { get; init; }

    /// <summary>True for one that stands only where two lands run into each other (StructureSite.OnBorder).</summary>
    public bool OnBorder { get; init; }

    /// <summary>The rock round it, for one that has its own (Girdles.cs); null for one in the land's.</summary>
    public GirdleRule? Girdle { get; init; }

    /// <summary>For one that is a hollow in a mass of harder rock (StructureSite.InMass, decision 0181): the biome of places its layer is, by its place in the tables; -1 for any other.</summary>
    public int InMass { get; init; } = -1;

    /// <summary>
    /// The number its generator in a plot is drawn with, mixed with the seed and the plot (Plot.cs): the hash of
    /// "structures." and its name, so that a structure added later moves none of the others. Worked out once.
    /// </summary>
    public int Generator { get; }

    /// <summary>The salt of its roll in a plot (one plot in so many), of where there are many of it and where none (Rolls), and of its cost there, to break ties.</summary>
    public int Roll { get; }
    public int Plenty { get; }
    public int Cost { get; }

    public StructureRule(StructureKind kind)
    {
        Kind = kind;
        Generator = Hash.Text($"structures.{kind.Name}");
        Roll = Hash.Text($"structures.{kind.Name}.plots");
        Plenty = Hash.Text($"structures.{kind.Name}.plenty");
        Cost = Hash.Text($"structures.{kind.Name}.cost");
    }

    /// <summary>How many in one plot in so many it stands in a biome, by the biome's place in the tables; 0 if it does not stand there by plots.</summary>
    public int OneInPlotsOf(int biome)
    {
        foreach ((int b, _, int oneIn) in Sites)
            if (b == biome) return oneIn;
        return 0;
    }

    /// <summary>
    /// True if a plot is given it by its roll: one plot in OneInPlotsOf over the world, but nearly twice as many in some stretches, a few plots across, and none in others (decision 0173; the owner, 26 December 2026, of a map with places all over it alike: "too
    /// rigid and not random enough"). Each kind has stretches of its own.
    /// </summary>
    public bool Rolls(int seed, int px, int py, int biome)
    {
        int oneIn = OneInPlotsOf(biome);
        if (oneIn == 0) return false;
        double many = MostPlenty * Num.Clamp((Noise.VNoise(px / PlentyPlots + 0.37, py / PlentyPlots + 0.61, seed ^ Plenty) - PlentyFrom) / (PlentyTo - PlentyFrom), 0, 1);
        return many > 0 && Hash.Hash2(px, py, seed ^ Roll) * oneIn < many;
    }

    // How far across those stretches are, in plots; between which two values of their field a stretch goes from none to all it can have; and how many times its share that is, so that over the whole world it comes to the share.
    const double PlentyPlots = 2.7, PlentyFrom = 0.36, PlentyTo = 0.60, MostPlenty = 1.9;

    /// <summary>True if it may stand in a biome, by the biome's place in the tables.</summary>
    public bool StandsIn(int biome)
    {
        foreach ((int b, _, _) in Sites)
            if (b == biome) return true;
        return false;
    }
}
