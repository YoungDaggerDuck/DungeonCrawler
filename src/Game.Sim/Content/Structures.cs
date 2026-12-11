// The table of structures (decisions 0052 and 0053). A new structure is a line here, naming its form, its letters and
// where it stands by string; no code round it changes. A test checks that every name is answered and that every
// letter means something.
//
// Their names, looks and how often they stand are the owner's to judge by feel.

namespace Game.Content;

public static class Structures
{
    public static readonly StructureKind[] All =
    [
        // A small room cut into the rock, lit by two lights, with a floor of the biome's patch (slate in the first
        // area) round a pillar of its seam, and loose stones at the pillar's foot. One door.
        new()
        {
            Name = "shrine", Title = "Shrine", Form = StructureForm.Stamp,
            Sites = [new() { Biome = "hollows", Count = 2 }, new() { Biome = "mossdeep", OneIn = 6 }],
            Rows =
            [
                "??WWWWW??",
                "?WWGGGWW?",
                "WWLGPGLWW",
                "WGGPsPGGW",
                "WGPsSsPGW",
                "WGGPsPGGW",
                "WWGGPGGWW",
                "?WWG@GWW?",
                "??WW+WW??",
            ],
            Legend = [new() { Letter = 's', Ground = "P", Object = "loose-stones" }],
        },
    ];

    static readonly Dictionary<string, StructureKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The structure with this name, or nothing if there is none.</summary>
    public static StructureKind? Named(string name) => byName.GetValueOrDefault(name);
}
