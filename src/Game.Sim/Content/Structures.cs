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
        // A den grown in the rock: small rooms off one another, cut into a mass of the biome's rock, joined by short ways,
        // one way out. Its creatures' places are in a room in two, and a light burns in a room in three.
        new()
        {
            Name = "warren", Title = "Warren", Form = StructureForm.Grown,
            Sites = [new() { Biome = "cinderways", OneIn = 3 }],
            Grown = new() { Slots = 4, SlotSize = 8, FewestRooms = 4, MostRooms = 7, Smallest = 3, Largest = 5, LightOneIn = 3, LifeOneIn = 2 },
        },
        // A tomb built of stone: a hall to enter by, and halls, turns and crossings joined at their doors, ending in
        // tombs where its guardians lie. Lit by the biome's light.
        new()
        {
            Name = "barrow", Title = "Barrow", Form = StructureForm.Joined,
            Sites = [new() { Biome = "mossdeep", OneIn = 4 }],
            Spread = 36,
            Pieces =
            [
                new()
                {
                    Entry = true,
                    Rows = ["###+###", "#,,,,,#", "#,L,,,#", "+,,@,,+", "#,,,,,#", "#,,,L,#", "###+###"],
                },
                new() { Weight = 3, Rows = ["#+#", "#,#", "#,#", "#,#", "#+#"] },
                new() { Weight = 2, Rows = ["##+##", "#,,,#", "#,,,+", "#,,,#", "#####"] },
                new() { Weight = 1, Rows = ["##+##", "#,,,#", "+,L,+", "#,,,#", "##+##"] },
                new() { Weight = 3, Rows = ["###+###", "#,,,,,#", "#,C,C,#", "#,,,,,#", "#######"] },
            ],
        },
    ];

    static readonly Dictionary<string, StructureKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The structure with this name, or nothing if there is none.</summary>
    public static StructureKind? Named(string name) => byName.GetValueOrDefault(name);
}
