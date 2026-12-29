// Ore in one kind of rock (milestone 26, decision 0187): a line of the table in Ores.cs. It names tiles by string, as all tables do; Gen/BiomeRules.cs looks them up, and Gen/Veins.cs and Gen/Lumps.cs lay them.

namespace Game.Content;

public sealed record OreKind
{
    /// <summary>The rock it lies in, and that rock with the ore in it: two walls, by name. "" for ore that only comes up through a floor.</summary>
    public string Rock { get; init; } = "";
    public string Vein { get; init; } = "";

    /// <summary>For one that is of several kinds (the gems, decision 0203): the others, by the names of their walls. Which of them all lies in a vein goes by its neighbourhood (Veins.Around), so whoever has found one kind finds more of it near by.</summary>
    public string[] OrElse { get; init; } = [];

    /// <summary>One square of rock in so many has a vein (Veins.Across tiles a side), of so many blocks at the least and at the most.</summary>
    public int VeinOneIn { get; init; }
    public int Least { get; init; } = 4;
    public int Most { get; init; } = 9;

    /// <summary>The floor its lumps come up through, by name, and the lumps: the name all three sizes begin with (Tiles.Ores.cs). "" for none on the floors of caves.</summary>
    public string Floor { get; init; } = "";
    public string Lump { get; init; } = "";

    /// <summary>One square of caves in so many has a group of lumps (Lumps.Across tiles a side), if there is room in it.</summary>
    public int LumpsOneIn { get; init; }
}
