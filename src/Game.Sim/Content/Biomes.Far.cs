// The far lands of the island and the isles out at sea (decisions 0271 and 0272; the table's hub is Biomes.cs): biomes as the others are, but that the island's shape says where each lies (IslandShape.Far, Isles). They lie under the open sky, or under a roof so broad that
// one forgets it, and so there is no rock to hide how things are strewn: what grows in them grows in drifts and stands apart (LooseRule.In, Apart), and what lies in their floor are grounds of their own with a bank round them (Grounds).
//
// How each looks was drawn first, with the game's own painters, and shown to the owner; the numbers here are those the pictures were strewn by.

namespace Game.Content;

public static partial class Biomes
{
    static NoiseRule Drift(double over, double across = 2.4, int octaves = 1) => new(across, octaves, over) { Turned = true };

    static IEnumerable<BiomeKind> Far() =>
    [
        // Whitefell, the snow land: the roof is gone over it. Snow over frozen earth, ponds one walks on, ridges of rock with snow on their backs, and ice in them, which is rock there.
        new()
        {
            Name = "whitefell", Title = "Whitefell", Zone = "ring", Song = "daylight",
            Wall = "snow-rock-wall", SeamWall = "ice-wall", Seam = new NoiseRule(12, 2, 0.61),
            Ground = "snow",
            Grounds =
            [
                new() { Ground = "pond-ice", Where = new NoiseRule(15, 2, 0.655) { Turned = true } },
                new() { Ground = "frozen-earth", Where = new NoiseRule(9, 2, 0.685) { Turned = true } },
            ],
            // Its rock stands in ridges, with gaps in them.
            Open = new NoiseRule(30, 2, 0.11) { Ridged = true, Ridges = true, Turned = true }, Breaks = new NoiseRule(13, 2, 0.57) { Turned = true },
            Loose =
            [
                new() { Object = "snow-log", Ground = "snow", OneIn = 9, ClumpAcross = 5, ClumpOneIn = 26 },
                // Woods of fir, the young ones round the old, a stump now and then; and a tree by itself here and there.
                new() { Object = "snow-fir", Ground = "snow", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(15, 2, 0.54) { Turned = true }, Apart = 3, OneIn = 2, OffWays = true },
                new() { Object = "young-snow-fir", Ground = "snow", Where = LooseWhere.AwayFromWalls, In = Drift(0.48), InWith = "snow-fir", Apart = 3, ApartWith = "snow-fir", OneIn = 3, OffWays = true },
                new() { Object = "snow-stump", Ground = "snow", Where = LooseWhere.AwayFromWalls, In = Drift(0.50), InWith = "snow-fir", Apart = 7, OneIn = 3, OffWays = true },
                new() { Object = "snow-fir", Ground = "snow", Where = LooseWhere.AwayFromWalls, Apart = 8, OneIn = 4, OffWays = true },
                new() { Object = "snow-tree", Ground = "snow", Where = LooseWhere.AwayFromWalls, Apart = 10, OneIn = 4, OffWays = true },
                new() { Object = "snowy-tree", Ground = "snow", Where = LooseWhere.AwayFromWalls, Apart = 11, OneIn = 3, OffWays = true },
                new() { Object = "snow-boulder", Ground = "snow", Where = LooseWhere.AwayFromWalls, OneIn = 6, ClumpAcross = 4, ClumpOneIn = 30, OffWays = true },
                new() { Object = "ice-spikes", Where = LooseWhere.Beside, Beside = "ice-wall", OneIn = 7 },
                new() { Object = "ice-spikes", Ground = "snow", Where = LooseWhere.AwayFromWalls, OneIn = 330 },
                // What is left of the summer's grass, most of it where the earth is bare; and what comes up through snow.
                new() { Object = "rime-grass", Ground = "frozen-earth", In = Drift(0.46), OneIn = 2 },
                new() { Object = "rime-grass", Ground = "snow", In = Drift(0.80), OneIn = 3 },
                new() { Object = "crocus", Ground = "snow", Where = LooseWhere.AwayFromWalls, In = Drift(0.72, 6, 2), OneIn = 4 },
                new() { Object = "blue-crocus", Ground = "snow", Where = LooseWhere.AwayFromWalls, In = Drift(0.73, 6, 2), OneIn = 4 },
                new() { Object = "frostberry", Ground = "snow", Where = LooseWhere.AwayFromWalls, OneIn = 210 },
            ],
            Hollows = new() { Count = 3, Smallest = 5, Largest = 9 },
            Felt = new() { Counts = [("snow", 1), ("snow-rock-wall", 1), ("ice-wall", 1), ("pond-ice", 1), ("frozen-earth", 1)], AtLeast = 480, Rank = 2 },
        },
        // Reedmere, the marsh: low land under a grey-green sky, grass that has stood in water half the year, pools and channels one wades, wet peat round them; its rock is banks of peat.
        new()
        {
            Name = "reedmere", Title = "Reedmere", Zone = "ring", Song = "daylight",
            Wall = "peat-wall", Ground = "marsh-grass",
            Grounds =
            [
                new() { Ground = "bog-water", Where = new NoiseRule(9.5, 2, 0.585) { Turned = true }, Within = 34 },
                new() { Ground = "peat", Where = new NoiseRule(9.5, 2, 0.545), With = "bog-water" },
                new() { Ground = "peat", Where = new NoiseRule(6, 2, 0.70) { Turned = true } },
            ],
            Open = new NoiseRule(31, 2, 0.095) { Ridged = true, Ridges = true, Turned = true }, Breaks = new NoiseRule(12, 2, 0.54) { Turned = true },
            Loose =
            [
                new() { Object = "marsh-log", Ground = "marsh-grass", OneIn = 9, ClumpAcross = 5, ClumpOneIn = 24 },
                new() { Object = "willow", Ground = "marsh-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(14, 2, 0.56) { Turned = true }, Apart = 4, OneIn = 2, OffWays = true },
                new() { Object = "willow", Ground = "marsh-grass", Where = LooseWhere.AwayFromWalls, Apart = 9, OneIn = 4, OffWays = true },
                new() { Object = "mossy-tree", Ground = "marsh-grass", Where = LooseWhere.AwayFromWalls, Apart = 11, OneIn = 4, OffWays = true },
                new() { Object = "drowned-tree", Ground = "bog-water", Apart = 6, OneIn = 5 },
                new() { Object = "drowned-tree", Ground = "marsh-grass", Where = LooseWhere.AwayFromWalls, Apart = 10, OneIn = 4, OffWays = true },
                new() { Object = "marsh-stump", Ground = "peat", Where = LooseWhere.AwayFromWalls, Apart = 8, OneIn = 5, OffWays = true },
                // At the water's edge, in it and by it; and on it.
                new() { Object = "cattails", Ground = "bog-water", Where = LooseWhere.AtShore, In = Drift(0.62, 2.2), OneIn = 2 },
                new() { Object = "cattails", Where = LooseWhere.AtWater, Beside = "bog-water", In = Drift(0.64), InWith = "cattails", OneIn = 3 },
                new() { Object = "duckweed", Ground = "bog-water", In = Drift(0.63), OneIn = 1 },
                new() { Object = "mere-lily", Ground = "bog-water", Where = LooseWhere.Within, In = Drift(0.77, 2.0), OneIn = 2 },
                new() { Object = "marsh-tuft", Ground = "marsh-grass", In = Drift(0.68, 2.5), OneIn = 3 },
                new() { Object = "marsh-tuft", Ground = "peat", In = Drift(0.66), InWith = "marsh-tuft", OneIn = 3 },
                new() { Object = "loosestrife", Ground = "marsh-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "blue-flag", Ground = "marsh-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "marsh-marigold", Ground = "marsh-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "cotton-grass", Ground = "marsh-grass", In = Drift(0.73, 5, 2), OneIn = 3 },
                new() { Object = "marsh-dock", Ground = "marsh-grass", OneIn = 45 },
            ],
            Hollows = new() { Count = 3, Smallest = 5, Largest = 9 },
            Felt = new() { Counts = [("marsh-grass", 1), ("bog-water", 1), ("peat", 1), ("peat-wall", 1)], AtLeast = 480, Rank = 2 },
        },
        // The Underglow, the land of mushrooms: dark, under the thickest roof there is, and lit by what grows in it, each neighbourhood in a colour of its own.
        new()
        {
            Name = "underglow", Title = "The Underglow", Zone = "ring",
            Wall = "gillrock-wall", Ground = "threadsoil",
            Grounds = [new() { Ground = "blind-water", Where = new NoiseRule(11, 2, 0.685) { Turned = true }, Within = 34 }],
            Open = new NoiseRule(17, 2, 0.52),
            Pits = new NoiseRule(6, 2, 0.81),
            Loose =
            [
                new() { Object = "blue-great-cap", Ground = "threadsoil", Where = LooseWhere.AwayFromWalls, Apart = 5, OneIn = 2, OffWays = true, Coloured = true },
                new() { Object = "blue-cap", Ground = "threadsoil", In = Drift(0.66, 2.6), OneIn = 6, OffWays = true, Coloured = true },
                new() { Object = "blue-small-caps", Ground = "threadsoil", In = Drift(0.60), InWith = "blue-cap", OneIn = 3, Coloured = true },
                new() { Object = "blue-small-caps", Ground = "threadsoil", Where = LooseWhere.Beside, Beside = "gillrock-wall", OneIn = 5, Coloured = true },
                new() { Object = "lantern-stalk", Ground = "threadsoil", Where = LooseWhere.AtWater, Beside = "blind-water", OneIn = 4 },
                new() { Object = "lantern-stalk", Ground = "threadsoil", In = Drift(0.79), OneIn = 3 },
                new() { Object = "lantern-stalk-violet", Ground = "threadsoil", In = Drift(0.81), OneIn = 3 },
                new() { Object = "pale-fern", Ground = "threadsoil", In = Drift(0.70, 2.2), OneIn = 2 },
                new() { Object = "puffball", Ground = "threadsoil", In = Drift(0.75), OneIn = 2 },
            ],
            Hollows = new() { Count = 3, Smallest = 4, Largest = 8 },
            Felt = new() { Counts = [("threadsoil", 1), ("gillrock-wall", 1)], AtLeast = 480, Rank = 2 },
        },

        // ---- The isles out at sea. The isle of fire: black rough ground, black glass for rock, and rivers of lava that breathe; the hardest of them.
        new()
        {
            Name = "isle-of-fire", Title = "Isle of Fire", Zone = "ring",
            Wall = "obsidian-wall", Ground = "cinder",
            Grounds =
            [
                new() { Ground = "lava", Under = true, Where = new NoiseRule(27, 2, 0.085) { Ridged = true, Turned = true }, Within = 40 },
                new() { Ground = "lava", Where = new NoiseRule(14, 2, 0.70) { Turned = true }, Within = 40 },
            ],
            Open = new NoiseRule(28, 2, 0.16) { Ridged = true, Ridges = true, Turned = true }, Breaks = new NoiseRule(12, 2, 0.57) { Turned = true },
            Loose =
            [
                // (In the magma: rocks by handfuls, here and there a great one among them.)
                new() { Object = "lava-crag", Ground = "lava", OneIn = 8, ClumpAcross = 5, ClumpOneIn = 7, ClumpsWith = "lava-rock" },
                new() { Object = "lava-rock", Ground = "lava", Where = LooseWhere.Within, OneIn = 6, ClumpAcross = 5, ClumpOneIn = 4 },
                new() { Object = "burnt-tree", Ground = "cinder", Where = LooseWhere.AwayFromWalls, Apart = 5, OneIn = 2, OffWays = true },
                new() { Object = "vent", Ground = "cinder", Where = LooseWhere.AwayFromWalls, Apart = 8, OneIn = 3, OffWays = true },
                new() { Object = "glass-spikes", Ground = "cinder", Where = LooseWhere.Beside, Beside = "obsidian-wall", OneIn = 9 },
                new() { Object = "glass-spikes", Ground = "cinder", Where = LooseWhere.AwayFromWalls, In = Drift(0.76), OneIn = 3, OffWays = true },
                new() { Object = "fire-poppy", Ground = "cinder", Where = LooseWhere.AwayFromWalls, In = Drift(0.74, 6, 2), OneIn = 5 },
                new() { Object = "horned-skull", Ground = "cinder", Where = LooseWhere.AwayFromWalls, OneIn = 420, OffWays = true },
            ],
            Hollows = new() { Count = 3, Smallest = 5, Largest = 8 },
            Felt = new() { Counts = [("cinder", 1), ("lava", 1), ("obsidian-wall", 1)], AtLeast = 480, Rank = 2 },
        },
        // Where the isle of fire comes down to the sea (decision 0280; the owner, 1 January 2027: "Can you confirm if fire biome goes out into water any places/can happen? If so maybe we have a blend biome there too?"): a beach of black sand, the isle's
        // own lava running down onto it and giving out before the water, rock of it on the sand and in the shallows, and pale stones the sea has carried up.
        new()
        {
            Name = "cinderstrand", Title = "Cinderstrand", Zone = "ring", Flat = true, Ground = "cinder-sand",
            Grounds = [new() { Ground = "lava", Goes = "isle-of-fire", Past = 4, Thins = 0.055 }, new() { Ground = "cinder", Where = new NoiseRule(6.5, 2, 0.63) { Turned = true }, Past = 4 }],
            Loose =
            [
                new() { Object = "lava-crag", Ground = "lava", OneIn = 8, ClumpAcross = 5, ClumpOneIn = 7, ClumpsWith = "lava-rock", Past = 4 },
                new() { Object = "black-crag", Ground = "cinder-sand", OneIn = 26, ClumpAcross = 6, ClumpOneIn = 9, ClumpsWith = "black-rock", Past = 1 },
                new() { Object = "lava-rock", Ground = "lava", Where = LooseWhere.Within, OneIn = 6, ClumpAcross = 5, ClumpOneIn = 4, Past = 4 },
                new() { Object = "black-rock", Ground = "cinder-sand", OneIn = 9, ClumpAcross = 6, ClumpOneIn = 7, Past = 1 },
                new() { Object = "pumice", Ground = "cinder-sand", OneIn = 7, ClumpAcross = 6, ClumpOneIn = 4, Past = 1 },
                new() { Object = "burnt-tree", Ground = "cinder", Where = LooseWhere.Within, Apart = 6, OneIn = 3, Past = 4 },
                new() { Object = "fire-poppy", Ground = "cinder", Where = LooseWhere.Within, OneIn = 7, Past = 4 },
            ],
            Felt = new() { Counts = [("cinder-sand", 1), ("cinder-shallows", 1)], AtLeast = 24, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["cinder-sand"] },
        },
        new()
        {
            Name = "cinder-sea", Title = "The Shallows", Zone = "ring", Flat = true, Ground = "cinder-shallows",
            Loose =
            [
                new() { Object = "black-crag", Ground = "cinder-shallows", OneIn = 14, ClumpAcross = 6, ClumpOneIn = 7, ClumpsWith = "black-rock", Past = 1 },
                new() { Object = "black-rock", Ground = "cinder-shallows", OneIn = 7, ClumpAcross = 6, ClumpOneIn = 5, Past = 1 },
            ],
            Felt = new() { Counts = [("cinder-shallows", 1), ("sea-shelf", 1)], AtLeast = 24, Rank = 5, Over = FeltOver.Near, Reach = 8, Underfoot = ["cinder-shallows"] },
        },
        // The isle of ruins: a city stood on all of it (Game.Gen's City), and grass has come up through it.
        new()
        {
            Name = "isle-of-ruins", Title = "Isle of Ruins", Zone = "ring", Song = "daylight", City = true,
            Wall = "ivory-rock", Ground = "city-grass",
            Open = new NoiseRule(28, 2, 0.15) { Ridged = true, Ridges = true, Turned = true }, Breaks = new NoiseRule(12, 2, 0.56) { Turned = true },
            Loose =
            [
                new() { Object = "fallen-column", Ground = "city-grass", OneIn = 8, ClumpAcross = 5, ClumpOneIn = 26 },
                new() { Object = "cypress", Ground = "city-grass", Where = LooseWhere.AwayFromWalls, Apart = 7, OneIn = 4, OffWays = true },
                new() { Object = "broken-column", Ground = "city-grass", Where = LooseWhere.AwayFromWalls, Apart = 9, OneIn = 4, OffWays = true },
                new() { Object = "flowers-pink", Ground = "city-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "flowers-violet", Ground = "city-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "flowers-white", Ground = "city-grass", In = Drift(0.71, 5, 2), OneIn = 3 },
                new() { Object = "tall-grass", Ground = "city-grass", In = Drift(0.74), OneIn = 3 },
                new() { Object = "fern", Ground = "city-grass", In = Drift(0.76), OneIn = 3 },
                new() { Object = "long-leaf", Ground = "city-grass", In = Drift(0.77), OneIn = 4 },
                new() { Object = "fanleaf", Ground = "city-grass", In = Drift(0.77), OneIn = 4 },
            ],
            Felt = new() { Counts = [("city-grass", 1), ("city-paving", 1), ("mosaic", 1), ("city-wall", 1), ("ivory-rock", 1)], AtLeast = 480, Rank = 2 },
        },
        // The palm isle: wet grass, rock that everything grows on, and no winter.
        new()
        {
            Name = "palm-isle", Title = "Palm Isle", Zone = "ring", Song = "daylight",
            Wall = "jungle-wall", Ground = "jungle-grass",
            Grounds = [new() { Ground = "spring-water", Where = new NoiseRule(12, 2, 0.70) { Turned = true }, Within = 30 }],
            Open = new NoiseRule(27, 2, 0.13) { Ridged = true, Ridges = true, Turned = true }, Breaks = new NoiseRule(12, 2, 0.56) { Turned = true },
            Loose =
            [
                new() { Object = "greatfern", Ground = "jungle-grass", Where = LooseWhere.AwayFromWalls, Apart = 5, OneIn = 2, OffWays = true },
                new() { Object = "mossy-tree", Ground = "jungle-grass", Where = LooseWhere.AwayFromWalls, Apart = 11, OneIn = 3, OffWays = true },
                new() { Object = "banana", Ground = "jungle-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(9, 2, 0.56) { Turned = true }, Apart = 3, OneIn = 3, OffWays = true },
                new() { Object = "shield-leaf", Ground = "jungle-grass", In = Drift(0.70), OneIn = 3 },
                new() { Object = "fern", Ground = "jungle-grass", In = Drift(0.71), OneIn = 3 },
                new() { Object = "hibiscus", Ground = "jungle-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "gold-hibiscus", Ground = "jungle-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "pineapple", Ground = "jungle-grass", Where = LooseWhere.AwayFromWalls, OneIn = 60 },
            ],
            Hollows = new() { Count = 3, Smallest = 5, Largest = 9 },
            Felt = new() { Counts = [("jungle-grass", 1), ("jungle-wall", 1)], AtLeast = 480, Rank = 2 },
        },
        // The quiet isles: as home is at its best, with the sea all round.
        new()
        {
            Name = "quiet-isle", Title = "Quiet Isle", Zone = "ring", Song = "daylight",
            Wall = "turf-block-wall", Under = "sky-grass", Ground = "sky-grass",
            Grounds = [new() { Ground = "sky-dark-grass", Where = new NoiseRule(8, 2, 0.64) { Turned = true } }],
            Open = new NoiseRule(27, 2, 0.10) { Ridged = true, Ridges = true, Turned = true }, Breaks = new NoiseRule(12, 2, 0.52) { Turned = true },
            Loose =
            [
                // An orchard gone wild, here and there: apples, pears and plums among each other.
                new() { Object = "apple-tree", Ground = "sky-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(11, 2, 0.67) { Turned = true }, Apart = 4, OneIn = 2, OffWays = true },
                new() { Object = "pear-tree", Ground = "sky-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(11, 2, 0.67) { Turned = true }, InWith = "apple-tree", Apart = 4, ApartWith = "apple-tree", OneIn = 2, OffWays = true },
                new() { Object = "plum-tree", Ground = "sky-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(11, 2, 0.67) { Turned = true }, InWith = "apple-tree", Apart = 4, ApartWith = "apple-tree", OneIn = 2, OffWays = true },
                new() { Object = "leaf-tree", Ground = "sky-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(14, 2, 0.57) { Turned = true }, Apart = 4, OneIn = 2, OffWays = true },
                new() { Object = "birch", Ground = "sky-grass", Where = LooseWhere.AwayFromWalls, In = new NoiseRule(14, 2, 0.60) { Turned = true }, Apart = 4, OneIn = 2, OffWays = true },
                new() { Object = "leaf-tree", Ground = "sky-grass", Where = LooseWhere.AwayFromWalls, Apart = 10, OneIn = 4, OffWays = true },
                new() { Object = "flowers-white", Ground = "sky-grass", In = Drift(0.71, 5, 2), OneIn = 3 },
                new() { Object = "flowers", Ground = "sky-grass", In = Drift(0.72, 5, 2), OneIn = 3 },
                new() { Object = "flowers-violet", Ground = "sky-grass", In = Drift(0.74, 5, 2), OneIn = 3 },
                new() { Object = "tall-grass", Ground = "sky-grass", In = Drift(0.74), OneIn = 3 },
                new() { Object = "daisies", Ground = "sky-grass", In = Drift(0.73, 5, 2), OneIn = 3 },
                new() { Object = "blue-spikes", Ground = "sky-grass", In = Drift(0.77, 5, 2), OneIn = 3 },
                new() { Object = "long-leaf", Ground = "sky-grass", In = Drift(0.76), OneIn = 4 },
                new() { Object = "fanleaf", Ground = "sky-grass", In = Drift(0.78), OneIn = 4 },
            ],
            Hollows = new() { Count = 2, Smallest = 5, Largest = 9 },
        },
        // The shallows round the palm isle: corals in them by gardens.
        new()
        {
            Name = "coral-shallows", Title = "The Shallows", Zone = "ring", Flat = true, Ground = "sea-shallows", Song = "daylight",
            Loose =
            [
                new() { Object = "red-coral", Ground = "sea-shallows", Where = LooseWhere.Within, In = Drift(0.66, 3, 2), OneIn = 3 },
                new() { Object = "tube-coral", Ground = "sea-shallows", Where = LooseWhere.Within, In = Drift(0.68, 3, 2), OneIn = 3 },
                new() { Object = "brain-coral", Ground = "sea-shallows", Where = LooseWhere.Within, In = Drift(0.69, 3, 2), OneIn = 3 },
            ],
        },
        // ---- Whitefell's own shore and the sea off it (decision 0278; the owner, 1 January 2027: "Maybe also some rules so snow biome never meets sand biome straight againts each other?"): black sand, some of the land's snow on it, and ice as clear as glass that
        // the sea has thrown up, by handfuls; plates and hills of ice in the water. Past the land's edge the same sand goes on for some way with nothing of the cold on it, before the warm sand begins.
        new()
        {
            Name = "rimestrand", Title = "Rimestrand", Zone = "ring", Flat = true, Ground = "rime-sand", Song = "daylight",
            Grounds =
            [
                new() { Ground = "snow", Where = new NoiseRule(6.5, 2, 0.60) { Turned = true }, Past = 3 },
                new() { Ground = "frozen-earth", Where = new NoiseRule(7.5, 2, 0.66) { Turned = true }, Past = 4 },
            ],
            Loose =
            [
                new() { Object = "great-ice", Ground = "rime-sand", OneIn = 18, ClumpAcross = 6, ClumpOneIn = 6, ClumpsWith = "ice-piece", Past = 1 },
                new() { Object = "ice-piece", Ground = "rime-sand", OneIn = 11, ClumpAcross = 6, ClumpOneIn = 3, Past = 1 },
                new() { Object = "shore-ice", Ground = "rime-sand", OneIn = 9, ClumpAcross = 6, ClumpOneIn = 3, ClumpsWith = "ice-piece", Past = 1 },
                new() { Object = "shore-ice", Ground = "rime-sand", OneIn = 55, Past = 1 },
                new() { Object = "rime-grass", Ground = "frozen-earth", In = Drift(0.46), OneIn = 2 },
            ],
            Felt = new() { Counts = [("rime-sand", 1), ("rime-shallows", 1)], AtLeast = 24, Rank = 4, Over = FeltOver.Near, Reach = 8, Underfoot = ["rime-sand"] },
        },
        new()
        {
            Name = "rime-sea", Title = "The Shallows", Zone = "ring", Flat = true, Ground = "rime-shallows", Song = "daylight",
            Loose =
            [
                new() { Object = "iceberg", Ground = "rime-shallows", OneIn = 26, ClumpAcross = 7, ClumpOneIn = 5, ClumpsWith = "floe", Past = 4 },
                new() { Object = "great-floe", Ground = "rime-shallows", OneIn = 20, ClumpAcross = 7, ClumpOneIn = 3, ClumpsWith = "floe", Past = 1 },
                new() { Object = "floe", Ground = "rime-shallows", Where = LooseWhere.Within, OneIn = 14, ClumpAcross = 7, ClumpOneIn = 2, Past = 1 },
                new() { Object = "sea-rock", Ground = "rime-shallows", Where = LooseWhere.Within, OneIn = 220 },
            ],
            Felt = new() { Counts = [("rime-shallows", 1), ("sea-shelf", 1)], AtLeast = 24, Rank = 5, Over = FeltOver.Near, Reach = 8, Underfoot = ["rime-shallows"] },
        },
        new()
        {
            Name = "rime-shelf", Title = "The Sea", Zone = "ring", Flat = true, Ground = "sea-shelf",
            Loose =
            [
                new() { Object = "iceberg", Ground = "sea-shelf", OneIn = 30, ClumpAcross = 7, ClumpOneIn = 6, ClumpsWith = "floe", Past = 2 },
                new() { Object = "great-floe", Ground = "sea-shelf", OneIn = 22, ClumpAcross = 7, ClumpOneIn = 4, ClumpsWith = "floe", Past = 1 },
                new() { Object = "floe", Ground = "sea-shelf", Where = LooseWhere.Within, OneIn = 18, ClumpAcross = 7, ClumpOneIn = 3, Past = 1 },
            ],
        },
    ];
}
