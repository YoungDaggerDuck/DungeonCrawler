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
        // tombs where its guardians lie. Lit by the biome's light, standing on its stone floor.
        new()
        {
            Name = "barrow", Title = "Barrow", Form = StructureForm.Joined,
            Sites = [new() { Biome = "mossdeep", OneIn = 4 }],
            Spread = 36, Floor = "stone-ground",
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
        // The mouth of a way out of the first area (decision 0054): a hall at the area's edge, turned to face out, and
        // beyond it, through the band of rimstone, a short way to the outer door, sealed across with rimstone, which a
        // stone pick cannot break: the next pick opens it. (The seal is the one '%' across the way: a ';' opens it now.)
        new()
        {
            Name = "gate", Title = "Gate", Form = StructureForm.Stamp, Turns = false,
            Rows =
            [
                "????%+%????",
                "???%%;%%???",
                "???%%;%%???",
                "???%%%%%???",
                "??SSS,SSS??",
                "?SS,,,,,SS?",
                "?S,,,,,,,S?",
                "?S,L,@,L,S?",
                "?S,,,,,,,S?",
                "?SS,,,,,SS?",
                "??SSS,SSS??",
                "????S,S????",
                "????S+S????",
            ],
            // Its lights, its doors and where the player stands are on its stone floor.
            Floor = "stone-ground",
        },
    ];

    /// <summary>The key places (decision 0054): two gates out of the first area, at least 120 degrees apart.</summary>
    public static readonly KeyPlace[] Keys = [new() { Structure = "gate", Zone = "centre", Count = 2, Apart = 120, Beyond = 12 }];

    static readonly Dictionary<string, StructureKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The structure with this name, or nothing if there is none.</summary>
    public static StructureKind? Named(string name) => byName.GetValueOrDefault(name);
}
