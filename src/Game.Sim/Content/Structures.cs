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
                new() { Letter = 'A', Ground = "grass", Object = "amber-caps" },
                new() { Letter = 'w', Ground = "pool-water" },
                new() { Letter = 'l', Ground = "pool-water", Object = "lily-pads" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "reeds" },
                new() { Letter = '5', Ground = "sky-grass", Object = "log-short-west" },
                new() { Letter = '4', Ground = "sky-grass", Object = "log-short-east" },
                new() { Letter = 'X', Ground = "grass", Object = "bush" },
                new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'E', Ground = "grass", Object = "fern" },
                new() { Letter = 'M', Ground = "sky-grass", Object = "mushrooms" },
                new() { Letter = 's', Ground = "sky-grass", Object = "pebbles" },
                new() { Letter = 'K', Ground = "sky-grass", Object = "leaf-clump" },
                new() { Letter = 'H', Ground = "grass", Object = "leaf-clump" },
                new() { Letter = 'I', Ground = "grass", Object = "flowers" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'p', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'U', Ground = "sky-grass", Object = "flowers-violet" },
                new() { Letter = 'R', Ground = "sky-grass", Object = "flowers-magenta" },
                new() { Letter = 'J', Ground = "sky-grass", Object = "flowers-peach" },
                new() { Letter = 'V', Ground = "sky-grass", Object = "blue-spikes" },
                new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" },
                new() { Letter = 'c', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" },
            ],
            // A meadow in small (decision 0080; the plan's §3.4): at most one spruce with a young one beside it, at most
            // one pair of birches well clear of it, one broad tree, a young tree or two, and its one blossom tree, a
            // foretaste of the grove. Trees first, then what grows among them: at most a short log, a boulder with its
            // pebbles, bushes at the rim and on the fringe, ferns and mushrooms by the trees, and flowers in patches of
            // one colour, eight to twelve of them.
            Ringed = new()
            {
                Lobes = 2, Smallest = 9, Largest = 10, Step = 6, Strays = 1, Lies = RingLies.Across,
                Bands = [new('m', 3), new('a', 0)],
                // A small pool in some glades, where there is room for it: two or three blobs (decision 0089).
                Pool = new() { Letter = 'w', On = 'a', In = 1, Of = 3, BlobsLeast = 2, BlobsMost = 3, AcrossLeast = 2, AcrossMost = 3, DownLeast = 1, DownMost = 1, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 3 },
                Strewn =
                [
                    new() { Letter = 'N', On = 'a', Least = 0, Most = 1, From = 1, To = 4, Off = "w", Clear = 2 },
                    new() { Letter = 'n', On = 'a', Least = 0, Most = 1, Near = "N", Within = 3, Off = "Nw", Clear = 1 },
                    new() { Letter = 'B', On = 'a', Least = 0, Most = 1, GroupLeast = 2, GroupMost = 2, Spread = 2, Apart = 2, From = 1, To = 4, Off = "Nnw", Clear = 5 },
                    new() { Letter = 'u', On = 'a', Least = 1, Most = 1, From = 2, Off = "NnBw", Clear = 3 },
                    new() { Letter = 'Y', On = 'a', Least = 1, Most = 2, Apart = 3, Off = "uBNnw", Clear = 2 },
                    new() { Letter = 'y', On = 'a', Least = 1, Most = 1, Off = "uBNnYw", Clear = 2 },
                    new() { Letter = '5', Rows = ["54"], On = 'a', Least = 0, Most = 1, From = 2, Off = "uBNnYyw", Clear = 2 },
                    new() { Letter = 'z', On = 'a', Least = 1, Most = 1, Off = "uBNnYy54w", Clear = 2 },
                    new() { Letter = 'c', On = 'a', Least = 3, Most = 4, Apart = 2, From = 1, To = 2, Off = "uBNnYy", Clear = 2 },
                    new() { Letter = 'X', On = 'm', Least = 2, Most = 2, Apart = 3 },
                    new() { Letter = 'F', On = 'a', OneIn = 6, Most = 5, Apart = 2, Near = "uBNnYy54", Within = 2 },
                    new() { Letter = 'E', On = 'm', OneIn = 14, Apart = 2 },
                    new() { Letter = 'M', On = 'a', OneIn = 9, Most = 4, Near = "uBN54", Within = 2 },
                    new() { Letter = 's', On = 'a', OneIn = 3, Most = 3, Near = "z", Within = 1 },
                    new() { Letter = 'i', On = 'a', OneIn = 4, Most = 3, Near = "z54", Within = 1 },
                    new() { Letter = 'K', On = 'a', OneIn = 8, Most = 8, Near = "uBNnYy54", Within = 3 },
                    new() { Letter = 'q', On = 'a', OneIn = 3, Most = 4, Where = RingWhere.AtWater },
                    new() { Letter = 'l', On = 'w', OneIn = 1, Most = 2, Where = RingWhere.OffShore },
                    new() { Letter = 'H', On = 'm', Least = 4, Most = 8, GroupLeast = 1, GroupMost = 2 },
                    new() { Letter = 'v', On = 'a', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, GroupsApart = 4 },
                    new() { Letter = 'x', On = 'a', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, GroupsApart = 4, Off = "v", Clear = 2 },
                    new() { Letter = 'p', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4, Off = "vx", Clear = 2 },
                    new() { Letter = 'U', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4, Off = "vxp", Clear = 2 },
                    new() { Letter = 'R', On = 'a', Least = 0, Most = 1, GroupLeast = 2, GroupMost = 3, Off = "vxpU", Clear = 2 },
                    new() { Letter = 'J', On = 'a', Least = 0, Most = 1, GroupLeast = 2, GroupMost = 3, Off = "vxpUR", Clear = 2 },
                    new() { Letter = 'V', On = 'a', Least = 1, Most = 2, GroupLeast = 1, GroupMost = 2, GroupsApart = 5, Off = "vxpURJ", Clear = 1 },
                    new() { Letter = 'A', On = 'm', Least = 1, Most = 1 },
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
                new() { Letter = 'A', Ground = "grass", Object = "amber-caps" },
                new() { Letter = 'w', Ground = "pool-water" },
                new() { Letter = 'l', Ground = "pool-water", Object = "lily-pads" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "reeds" },
                new() { Letter = '1', Ground = "sky-grass", Object = "log-west" },
                new() { Letter = '2', Ground = "sky-grass", Object = "log-middle" },
                new() { Letter = '3', Ground = "sky-grass", Object = "log-east" },
                new() { Letter = '5', Ground = "sky-grass", Object = "log-short-west" },
                new() { Letter = '4', Ground = "sky-grass", Object = "log-short-east" },
                new() { Letter = 'T', Ground = "sky-grass", Object = "tree-stump" },
                new() { Letter = 'X', Ground = "grass", Object = "bush" },
                new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'E', Ground = "grass", Object = "fern" },
                new() { Letter = 'M', Ground = "sky-grass", Object = "mushrooms" },
                new() { Letter = 's', Ground = "sky-grass", Object = "pebbles" },
                new() { Letter = 'K', Ground = "sky-grass", Object = "leaf-clump" },
                new() { Letter = 'H', Ground = "grass", Object = "leaf-clump" },
                new() { Letter = 'I', Ground = "grass", Object = "flowers" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'p', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'U', Ground = "sky-grass", Object = "flowers-violet" },
                new() { Letter = 'R', Ground = "sky-grass", Object = "flowers-magenta" },
                new() { Letter = 'J', Ground = "sky-grass", Object = "flowers-peach" },
                new() { Letter = 'V', Ground = "sky-grass", Object = "blue-spikes" },
            ],
            // The owner's meadow, by rules of nature (decision 0080; the plan's §3.4). Trees first and far apart, in the
            // order they grow in: spruces in small stands, each with its young beside it; birches alone and in twos and
            // threes; at most one stand turned gold, all of it gold; broad trees spaced; at most one lone tree in the
            // open middle; young trees between. All but that one stand within eight tiles of the rim of the sky, so the
            // middle stays open: a screen there is grass, flowers and sky. Then what lies and grows by them: a log or two, a
            // stump, boulders with pebbles round them and a tuft at their foot, bushes along the rim and on the fringe,
            // ferns and mushrooms in the shade of trees and logs, leaf clumps under trees and at the dim edge. Flowers
            // last, in patches of one colour (decision 0087: a colour is a kind, so a group is a patch), each colour's
            // patches clear of the others', with open grass between and a stray clump here and there.
            Ringed = new()
            {
                Lobes = 3, Smallest = 14, Largest = 15, Step = 9, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('m', 3), new('a', 0)],
                // Its pond (decision 0081), in two meadows of three, well inside the sky: a run of three to five blobs
                // along a path that wanders up and down (decision 0089), so no two ponds are alike.
                Pool = new() { Letter = 'w', On = 'a', In = 2, Of = 3, BlobsLeast = 3, BlobsMost = 5, AcrossLeast = 2, AcrossMost = 3, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 2, Strays = 2, Inset = 5 },
                Strewn =
                [
                    new() { Letter = 'N', On = 'a', Least = 3, Most = 4, GroupLeast = 1, GroupMost = 3, Spread = 3, Apart = 3, GroupsApart = 9, From = 1, To = 7, Off = "w", Clear = 2 },
                    new() { Letter = 'n', On = 'a', Least = 2, Most = 4, Near = "N", Within = 3, Off = "Nw", Clear = 1, Apart = 2, To = 8 },
                    new() { Letter = 'B', On = 'a', Least = 2, Most = 3, GroupLeast = 1, GroupMost = 3, Spread = 2, Apart = 2, GroupsApart = 10, From = 1, To = 6, Off = "Nnw", Clear = 3 },
                    new() { Letter = 'D', On = 'a', Least = 0, Most = 1, GroupLeast = 2, GroupMost = 3, Spread = 2, Apart = 2, From = 1, To = 6, Off = "NnBw", Clear = 5 },
                    new() { Letter = 'u', On = 'a', Least = 5, Most = 6, Apart = 6, From = 2, To = 7, Off = "NnBDw", Clear = 3 },
                    new() { Letter = 'u', On = 'a', Least = 0, Most = 1, From = 9, Off = "uNnBDw", Clear = 5 },
                    new() { Letter = 'y', On = 'a', Least = 5, Most = 7, Apart = 4, From = 1, To = 7, Off = "uBDNnw", Clear = 2 },
                    new() { Letter = '1', Rows = ["123"], On = 'a', Least = 1, Most = 2, Apart = 10, From = 2, To = 9, Off = "uyBDNnw", Clear = 2 },
                    new() { Letter = '5', Rows = ["54"], On = 'a', Least = 0, Most = 1, From = 2, To = 9, Off = "uyBDNn123w", Clear = 2 },
                    new() { Letter = 'T', On = 'a', Least = 0, Most = 2, Apart = 8, From = 2, To = 9, Off = "uyBDNn12354w", Clear = 2 },
                    new() { Letter = 'z', On = 'a', Least = 3, Most = 5, Apart = 6, Off = "uyBDNn12354Tw", Clear = 2 },
                    new() { Letter = 'c', On = 'a', OneIn = 8, Most = 12, Apart = 3, From = 1, To = 3, Off = "uyBDNn", Clear = 2 },
                    new() { Letter = 'X', On = 'm', OneIn = 9, Most = 10, Apart = 2 },
                    new() { Letter = 'F', On = 'a', OneIn = 10, Most = 6, Apart = 3, Near = "uyBDNn12354T", Within = 2 },
                    new() { Letter = 'E', On = 'm', OneIn = 30, Apart = 3 },
                    new() { Letter = 'M', On = 'a', OneIn = 14, Most = 4, Near = "uBDN12354T", Within = 2 },
                    new() { Letter = 's', On = 'a', OneIn = 4, Most = 4, Near = "z", Within = 1 },
                    new() { Letter = 'i', On = 'a', OneIn = 6, Most = 5, Near = "z12354T", Within = 1 },
                    new() { Letter = 'i', On = 'a', OneIn = 70 },
                    new() { Letter = 'K', On = 'a', OneIn = 14, Most = 8, Near = "uyBDNn12354T", Within = 3 },
                    // The pool's own: reeds at its bank, a few stones there, and pads where water is on every side.
                    new() { Letter = 'q', On = 'a', OneIn = 3, Most = 8, Where = RingWhere.AtWater },
                    new() { Letter = 's', On = 'a', OneIn = 5, Most = 4, Where = RingWhere.AtWater },
                    new() { Letter = 'l', On = 'w', OneIn = 3, Most = 2, GroupLeast = 2, GroupMost = 4, Where = RingWhere.OffShore },
                    new() { Letter = 'H', On = 'm', Least = 5, Most = 9, GroupLeast = 1, GroupMost = 2 },
                    // Flowers, a line a colour (decision 0087), half as many again as at first, the rarer colours strewn first
                    // so that each finds its room, every patch two tiles clear of another colour (art round 24): the owner's
                    // second picture, whose colouring they prefer, is strewn with them all over, pink and violet as much as
                    // yellow and white.
                    new() { Letter = 'p', On = 'a', Least = 3, Most = 4, GroupLeast = 2, GroupMost = 4, GroupsApart = 4 },
                    new() { Letter = 'U', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 4, GroupsApart = 4, Off = "p", Clear = 2 },
                    new() { Letter = 'R', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4, Off = "pU", Clear = 2 },
                    new() { Letter = 'J', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4, Off = "pUR", Clear = 2 },
                    new() { Letter = 'x', On = 'a', Least = 3, Most = 4, GroupLeast = 2, GroupMost = 4, GroupsApart = 4, Off = "pURJ", Clear = 2 },
                    new() { Letter = 'v', On = 'a', Least = 3, Most = 4, GroupLeast = 2, GroupMost = 4, GroupsApart = 4, Off = "pURJx", Clear = 2 },
                    new() { Letter = 'V', On = 'a', Least = 3, Most = 4, GroupLeast = 1, GroupMost = 2, GroupsApart = 5, Off = "vxpURJ", Clear = 1 },
                    new() { Letter = 'v', On = 'a', OneIn = 160, Off = "vxpURJV", Clear = 2 },
                    new() { Letter = 'x', On = 'a', OneIn = 160, Off = "vxpURJV", Clear = 2 },
                    new() { Letter = 'I', On = 'm', OneIn = 60, Apart = 3 },
                    // A warm light at the cool edge (decision 0085): a few amber caps on the dim grass round the sky.
                    new() { Letter = 'A', On = 'm', Least = 2, Most = 4, Apart = 8 },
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
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'y', Ground = "sky-petalfall", Object = "blossom-tree" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 11, Largest = 13, Step = 7, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('m', 3), new('a', 2), new('p', 0)],
                Strewn = [new() { Letter = 'y', On = 'p', Least = 20, Most = 28, Apart = 2 }, 
                    // Its flowers are pink and white, in patches (decision 0087), as its petals are.
                    new() { Letter = 'q', On = 'a', Least = 5, Most = 7, GroupLeast = 2, GroupMost = 4, GroupsApart = 4 },
                    new() { Letter = 'x', On = 'a', Least = 4, Most = 6, GroupLeast = 2, GroupMost = 4, GroupsApart = 4, Off = "q", Clear = 2 },
                ],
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
