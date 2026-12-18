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
        // Natural places (decision 0070): a ringed place each, round lobes in a row, its bands from the outline inwards and
        // things strewn by rule, laid the same in any biome. The edge of one under the sky is its outer band, a fringe of
        // grass the day does not reach (the owner's to choose: black tops and turfed rock are a line each). The two the
        // first area may hold come first, the larger first, because the first area places in table order.

        // A first taste of outside: a pocket of sky about 20 tiles by 15, grass falling off into the dark round it.
        new()
        {
            Name = "glade", Title = "Dayglade", Form = StructureForm.Ringed,
            Sites = [new() { Biome = "hollows", Count = 1 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'y', Ground = "sky-grass", Object = "blossom-tree" },
                new() { Letter = 'u', Ground = "sky-grass", Object = "leaf-tree" },
                new() { Letter = 'Y', Ground = "sky-grass", Object = "young-tree" },
                new() { Letter = 'B', Ground = "sky-grass", Object = "birch" },
                new() { Letter = 'N', Ground = "sky-grass", Object = "spruce" },
                new() { Letter = 'n', Ground = "sky-grass", Object = "young-spruce" },
            ],
            // A meadow in small (decision 0080; the plan's §3.4): at most one spruce with a young one beside it, at most
            // one pair of birches well clear of it, one broad tree, a young tree or two, and its one blossom tree, a
            // foretaste of the grove. Trees first, then what grows among them.
            Ringed = new()
            {
                Lobes = 2, Smallest = 9, Largest = 10, Step = 6, Strays = 1, Lies = RingLies.Across,
                Bands = [new('m', 3), new('a', 0)],
                Strewn =
                [
                    new() { Letter = 'N', On = 'a', Least = 0, Most = 1, From = 1, To = 4 },
                    new() { Letter = 'n', On = 'a', Least = 0, Most = 1, Near = "N", Within = 3, Off = "N", Clear = 1 },
                    new() { Letter = 'B', On = 'a', Least = 0, Most = 1, GroupLeast = 2, GroupMost = 2, Spread = 2, Apart = 2, From = 1, To = 4, Off = "Nn", Clear = 5 },
                    new() { Letter = 'u', On = 'a', Least = 1, Most = 1, From = 2, Off = "NnB", Clear = 3 },
                    new() { Letter = 'Y', On = 'a', Least = 1, Most = 2, Apart = 3, Off = "uBNn", Clear = 2 },
                    new() { Letter = 'y', On = 'a', Least = 1, Most = 1, Off = "uBNnY", Clear = 2 },
                    new() { Letter = 'v', On = 'a', OneIn = 6 },
                ],
            },
        },
        // A dark pond lit by its own lilies, never under the sky: a bank of silt, reeds on it, still water.
        new()
        {
            Name = "pond", Title = "Hushpool", Form = StructureForm.Ringed,
            Sites = [new() { Biome = "hollows", Count = 1 }, new() { Biome = "mossdeep", OneIn = 3 }],
            Legend =
            [
                new() { Letter = 'n', Ground = "silt" },
                new() { Letter = 'w', Ground = "still-water" },
                new() { Letter = 'q', Ground = "silt", Object = "reeds" },
                new() { Letter = 'l', Ground = "still-water", Object = "pale-lily" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 4, Largest = 5, Step = 3, Strays = 1,
                Bands = [new('n', 1), new('w', 0)],
                Strewn = [new() { Letter = 'q', On = 'n', OneIn = 3 }, new() { Letter = 'l', On = 'w', Least = 2, Most = 4, Apart = 2 }],
            },
        },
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
        // A broad meadow under the sky, about 42 tiles by 26: a screen at its middle is all daylight and grass.
        new()
        {
            Name = "meadow", Title = "Brightlea", Form = StructureForm.Ringed,
            Sites = [new() { Biome = "mossdeep", OneIn = 4 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'u', Ground = "sky-grass", Object = "leaf-tree" },
                new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" },
                new() { Letter = 'c', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" },
                new() { Letter = 'y', Ground = "sky-grass", Object = "young-tree" },
                new() { Letter = 'B', Ground = "sky-grass", Object = "birch" },
                new() { Letter = 'D', Ground = "sky-grass", Object = "golden-birch" },
                new() { Letter = 'N', Ground = "sky-grass", Object = "spruce" },
                new() { Letter = 'n', Ground = "sky-grass", Object = "young-spruce" },
            ],
            // The owner's meadow, by rules of nature (decision 0080; the plan's §3.4). Trees first and far apart, in the
            // order they grow in: spruces in small stands, each with its young beside it; birches alone and in twos and
            // threes; at most one stand turned gold, all of it gold; broad trees spaced; at most one lone tree in the
            // open middle; young trees between. All but that one stand within eight tiles of the rim of the sky, so the
            // middle stays open: a screen there is grass, flowers and sky. (What grows by the trees, the stones and the
            // flowers by rule follow, step 11; until then milestone 16's lines stand.)
            Ringed = new()
            {
                Lobes = 3, Smallest = 14, Largest = 15, Step = 9, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('m', 3), new('a', 0)],
                Strewn =
                [
                    new() { Letter = 'N', On = 'a', Least = 2, Most = 3, GroupLeast = 1, GroupMost = 2, Spread = 3, Apart = 3, GroupsApart = 10, From = 1, To = 7 },
                    new() { Letter = 'n', On = 'a', Least = 2, Most = 4, Near = "N", Within = 3, Off = "N", Clear = 1, Apart = 2, To = 8 },
                    new() { Letter = 'B', On = 'a', Least = 1, Most = 2, GroupLeast = 1, GroupMost = 3, Spread = 2, Apart = 2, GroupsApart = 12, From = 1, To = 6, Off = "Nn", Clear = 3 },
                    new() { Letter = 'D', On = 'a', Least = 0, Most = 1, GroupLeast = 2, GroupMost = 3, Spread = 2, Apart = 2, From = 1, To = 6, Off = "NnB", Clear = 5 },
                    new() { Letter = 'u', On = 'a', Least = 3, Most = 5, Apart = 7, From = 2, To = 7, Off = "NnBD", Clear = 3 },
                    new() { Letter = 'u', On = 'a', Least = 0, Most = 1, From = 9, Off = "uNnBD", Clear = 6 },
                    new() { Letter = 'y', On = 'a', Least = 4, Most = 5, Apart = 3, From = 1, To = 7, Off = "uBDNn", Clear = 2 },
                    new() { Letter = 'z', On = 'a', Least = 1, Most = 3, Apart = 8 },
                    new() { Letter = 'c', On = 'a', Least = 2, Most = 4, Apart = 6 },
                    new() { Letter = 'i', On = 'a', OneIn = 28 },
                    new() { Letter = 'v', On = 'a', OneIn = 5 },
                ],
            },
        },
        // A grove of blossom trees under the sky: grass round it, then sky grass with flowers, then fallen petals under trees.
        new()
        {
            Name = "grove", Title = "Blushgrove", Form = StructureForm.Ringed,
            Sites = [new() { Biome = "mossdeep", OneIn = 5 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'p', Ground = "sky-petalfall" },
                new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'y', Ground = "sky-petalfall", Object = "blossom-tree" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 11, Largest = 13, Step = 7, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('m', 3), new('a', 2), new('p', 0)],
                Strewn = [new() { Letter = 'y', On = 'p', Least = 20, Most = 28, Apart = 2 }, new() { Letter = 'v', On = 'a', OneIn = 6 }],
            },
        },
        // The oasis: a shaft of day in the dark, a clear spring under the sky, its rim of pale silt grown with fanleaves and
        // reeds, greatferns round it.
        new()
        {
            Name = "skywell", Title = "Skywell", Form = StructureForm.Ringed,
            Sites = [new() { Biome = "cinderways", OneIn = 4 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'n', Ground = "sky-silt" },
                new() { Letter = 'w', Ground = "spring-water" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "greatfern" },
                new() { Letter = 'q', Ground = "sky-silt", Object = "reeds" },
                new() { Letter = 'u', Ground = "sky-silt", Object = "fanleaf" },
            ],
            // A round pool under the opening (review 1, S1: the depth is round, and the lobes are broad enough that the
            // pool is a pool), a rim of pale silt with fanleaves and reeds at the water, greatferns round it.
            Ringed = new()
            {
                Lobes = 2, Smallest = 8, Largest = 9, Step = 3, Strays = 1,
                Bands = [new('m', 2), new('a', 2), new('n', 1), new('w', 0)],
                Strewn =
                [
                    new() { Letter = 'x', On = 'a', Least = 3, Most = 5, Apart = 3 },
                    new() { Letter = 'u', On = 'n', OneIn = 3 },
                    new() { Letter = 'q', On = 'n', OneIn = 4 },
                ],
            },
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
