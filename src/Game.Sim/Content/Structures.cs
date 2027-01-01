// The table of structures (decisions 0052 and 0053). A new structure is a line here, naming its form, its letters and
// where it stands by string; no code round it changes. A test checks that every name is answered and that every
// letter means something.
//
// Their names, looks and how often they stand are the owner's to judge by feel. The temple is in Structures.Temple.cs.

namespace Game.Content;

public static partial class Structures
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
            Name = "glade", Title = "Dayglade", Form = StructureForm.Ringed, Girdle = new("turf-earth-wall", 2.0, 4.0) { Under = "sky-earth", Floor = "sky-grass", Fringe = "grass" },
            Sites = [new() { Biome = "hollows", Count = 1 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'y', Ground = "sky-grass", Object = "blossom-tree" },
                new() { Letter = 'u', Ground = "sky-grass", Object = "leaf-tree" },
                new() { Letter = 'Y', Ground = "sky-grass", Object = "young-tree" },
                new() { Letter = 'B', Ground = "sky-grass", Object = "birch" },
                new() { Letter = 'N', Ground = "sky-grass", Object = "spruce" },
                new() { Letter = 'n', Ground = "sky-grass", Object = "young-spruce" },
                new() { Letter = 'A', Ground = "sky-grass", Object = "amber-caps" },
                new() { Letter = 'w', Ground = "pool-water" },
                new() { Letter = 'l', Ground = "pool-water", Object = "lily-pads" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "reeds" },
                new() { Letter = '5', Ground = "sky-grass", Object = "log-short-west" },
                new() { Letter = '4', Ground = "sky-grass", Object = "log-short-east" },
                new() { Letter = 'X', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'E', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'M', Ground = "sky-grass", Object = "mushrooms" },
                new() { Letter = 's', Ground = "sky-grass", Object = "pebbles" },
                new() { Letter = 'K', Ground = "sky-grass", Object = "leaf-clump" },
                new() { Letter = 'H', Ground = "sky-grass", Object = "leaf-clump" },
                new() { Letter = 'I', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'p', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'U', Ground = "sky-grass", Object = "flowers-violet" },
                new() { Letter = 'R', Ground = "sky-grass", Object = "flowers-magenta" },
                new() { Letter = 'J', Ground = "sky-grass", Object = "flowers-peach" },
                new() { Letter = 'V', Ground = "sky-grass", Object = "blue-spikes" },
                new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" },
                new() { Letter = 'c', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" },
                new() { Letter = '6', Ground = "sky-grass", Object = "sedge" },
                new() { Letter = '7', Ground = "sky-grass", Object = "pampas" },
                new() { Letter = '8', Ground = "sky-grass", Object = "foxtails" },
                new() { Letter = '0', Ground = "sky-grass", Object = "seed-grass" },
                new() { Letter = 'Q', Ground = "sky-grass", Object = "long-leaf" },
                new() { Letter = '$', Ground = "sky-grass", Object = "fanleaf" },
                new() { Letter = '!', Ground = "sky-grass", Object = "daisies" },
            ],
            // A meadow in small (decision 0080; the plan's §3.4): a broadleaf or two and a birch or a few, each kind to a
            // side of its own (decision 0090). Trees first, then what grows among them: at most a short log, a boulder with its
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
                    // Its trees (decision 0090): a broadleaf or two on one side, a birch or a few on the other.
                    new() { Letter = 'u', On = 'a', Least = 1, Most = 2, Apart = 4, From = 1, To = 5, Off = "w", Clear = 2, Side = 1 },
                    new() { Letter = 'B', On = 'a', Least = 1, Most = 1, GroupLeast = 1, GroupMost = 3, Spread = 3, Apart = 3, From = 1, To = 5, Off = "uw", Clear = 2, Side = -1 },
                    new() { Letter = '5', Rows = ["54"], On = 'a', Least = 0, Most = 1, From = 2, Off = "uBNnYyw", Clear = 2 },
                    new() { Letter = 'z', On = 'a', Least = 1, Most = 1, Off = "uBNnYy54w", Clear = 2 },
                    new() { Letter = 'F', On = 'a', OneIn = 6, Most = 5, Apart = 2, Near = "uBNnYy54", Within = 2 },
                    new() { Letter = 'E', On = 'm', OneIn = 14, Apart = 2 },
                    new() { Letter = 'M', On = 'a', OneIn = 9, Most = 4, Near = "uBN54", Within = 2 },
                    new() { Letter = 's', On = 'a', OneIn = 3, Most = 3, Near = "z", Within = 1 },
                    new() { Letter = 'i', On = 'a', OneIn = 4, Most = 3, Near = "z54", Within = 1 },
                    // Its tall grasses as the meadow's, in small (decision 0093).
                    new() { Letter = 'i', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4 },
                    new() { Letter = '0', On = 'a', Least = 1, Most = 2, GroupLeast = 2, GroupMost = 3, GroupsApart = 4 },
                    new() { Letter = 'Q', On = 'a', Least = 0, Most = 1, GroupLeast = 1, GroupMost = 2 },
                    new() { Letter = '!', On = 'a', Least = 1, Most = 1, GroupLeast = 2, GroupMost = 3 },
                    new() { Letter = 'K', On = 'a', OneIn = 8, Most = 8, Near = "uBNnYy54", Within = 3 },
                    new() { Letter = 'q', On = 'a', OneIn = 3, Most = 4, Where = RingWhere.AtWater },
                    new() { Letter = '6', On = 'a', OneIn = 2, Most = 5, Where = RingWhere.AtWater },
                    new() { Letter = 'l', On = 'w', OneIn = 1, Most = 1, Where = RingWhere.OffShore },
                    new() { Letter = 'H', On = 'm', Least = 4, Most = 8, GroupLeast = 1, GroupMost = 2 },
                    // Its flowers are the meadow's two, the sunburst and the starbloom (decision 0091).
                    new() { Letter = 'v', On = 'a', Least = 2, Most = 3, GroupLeast = 3, GroupMost = 4, GroupsApart = 4 },
                    new() { Letter = 'x', On = 'a', Least = 2, Most = 3, GroupLeast = 3, GroupMost = 4, GroupsApart = 4, Off = "v", Clear = 2 },
                    new() { Letter = 'A', On = 'm', Least = 1, Most = 1 },
                ],
            },
        },
        // A dark pond lit by its own lilies, never under the sky: a bank of silt, reeds on it, still water.
        new()
        {
            Name = "pond", Title = "Hushpool", Form = StructureForm.Ringed, Girdle = new("turf-cobble-wall", 1.5, 3.0),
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
            Name = "meadow", Title = "Brightlea", Form = StructureForm.Ringed, Girdle = new("turf-earth-wall", 2.0, 4.0) { Under = "sky-earth", Floor = "sky-grass", Fringe = "grass" },
            Sites = [new() { Biome = "mossdeep", OneIn = 4 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = '*', Ground = "sky-dark-grass" },
                new() { Letter = 'Z', Ground = "sky-earth" },
                new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'u', Ground = "sky-grass", Object = "leaf-tree" },
                new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" },
                new() { Letter = 'c', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" },
                new() { Letter = '6', Ground = "sky-grass", Object = "sedge" },
                new() { Letter = '7', Ground = "sky-grass", Object = "pampas" },
                new() { Letter = '8', Ground = "sky-grass", Object = "foxtails" },
                new() { Letter = '0', Ground = "sky-grass", Object = "seed-grass" },
                new() { Letter = 'Q', Ground = "sky-grass", Object = "long-leaf" },
                new() { Letter = '$', Ground = "sky-grass", Object = "fanleaf" },
                new() { Letter = '!', Ground = "sky-grass", Object = "daisies" },
                new() { Letter = 'y', Ground = "sky-grass", Object = "young-tree" },
                new() { Letter = 'B', Ground = "sky-grass", Object = "birch" },
                new() { Letter = 'D', Ground = "sky-grass", Object = "golden-birch" },
                new() { Letter = 'N', Ground = "sky-grass", Object = "spruce" },
                new() { Letter = 'n', Ground = "sky-grass", Object = "young-spruce" },
                new() { Letter = 'A', Ground = "sky-grass", Object = "amber-caps" },
                new() { Letter = 'w', Ground = "pool-water" },
                new() { Letter = 'l', Ground = "pool-water", Object = "lily-pads" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "reeds" },
                new() { Letter = '5', Ground = "sky-grass", Object = "log-short-west" },
                new() { Letter = '4', Ground = "sky-grass", Object = "log-short-east" },
                new() { Letter = 'T', Ground = "sky-grass", Object = "tree-stump" },
                new() { Letter = 'X', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'E', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'M', Ground = "sky-grass", Object = "mushrooms" },
                new() { Letter = 's', Ground = "sky-grass", Object = "pebbles" },
                new() { Letter = 'K', Ground = "sky-grass", Object = "leaf-clump" },
                new() { Letter = 'H', Ground = "sky-grass", Object = "leaf-clump" },
                new() { Letter = 'I', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'p', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'U', Ground = "sky-grass", Object = "flowers-violet" },
                new() { Letter = 'R', Ground = "sky-grass", Object = "flowers-magenta" },
                new() { Letter = 'J', Ground = "sky-grass", Object = "flowers-peach" },
                new() { Letter = 'V', Ground = "sky-grass", Object = "blue-spikes" },
            ],
            // The owner's meadow, by rules of nature (decision 0080; the plan's §3.4). Trees first (decision 0090): the
            // broadleaf and the birch the owner chose, each kind to a side of the place, in stands and alone, spaced; at
            // most one lone tree in the open middle. All but that one stand within seven tiles of the rim of the sky, so the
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
                // Its darker grass and its bare earth (decision 0095, the owner's): a few patches of each, shaped as the pond
                // is, the grass lapping over both as the meadow's edge laps over the cave's ground; more of one meadow, fewer
                // of another, as each draws.
                Patches =
                [
                    new() { Letter = '*', On = 'a', ManyLeast = 2, ManyMost = 5, BlobsLeast = 2, BlobsMost = 4, AcrossLeast = 1, AcrossMost = 3, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 2, Strays = 1, Least = 6, Inset = 1 },
                    new() { Letter = 'Z', On = 'a', ManyLeast = 1, ManyMost = 3, BlobsLeast = 1, BlobsMost = 3, AcrossLeast = 1, AcrossMost = 2, DownLeast = 1, DownMost = 1, StepLeast = 1, StepMost = 1, Strays = 1, Least = 4, Inset = 2 },
                ],
                Strewn =
                [
                    // Trees (decision 0090, the owner's: "variance but coherence"): broadleaves keep to one side of the place and
                    // birches to the other, meeting mixed along the line between, each in small stands and alone, spaced, within
                    // seven tiles of the rim of the sky; the open middle is left open but for one lone broadleaf at most.
                    new() { Letter = 'u', On = 'a', Least = 5, Most = 7, GroupLeast = 1, GroupMost = 3, Spread = 4, Apart = 4, GroupsApart = 7, From = 1, To = 7, Off = "w", Clear = 2, Side = 1 },
                    new() { Letter = 'B', On = 'a', Least = 4, Most = 5, GroupLeast = 2, GroupMost = 3, Spread = 3, Apart = 3, GroupsApart = 7, From = 1, To = 7, Off = "uw", Clear = 2, Side = -1 },
                    new() { Letter = 'u', On = 'a', Least = 0, Most = 1, From = 9, Off = "uBw", Clear = 5 },
                    // Fallen logs lie over two tiles (decision 0091, the owner's: "lying maybe 2").
                    new() { Letter = '5', Rows = ["54"], On = 'a', Least = 1, Most = 3, Apart = 8, From = 2, To = 9, Off = "uyBDNnw", Clear = 2 },
                    new() { Letter = 'T', On = 'a', Least = 0, Most = 2, Apart = 8, From = 2, To = 9, Off = "uyBDNn54w", Clear = 2 },
                    new() { Letter = 'z', On = 'a', Least = 3, Most = 5, Apart = 6, Off = "uyBDNn54Tw", Clear = 2 },
                    // What grows low is back, drawn again (decision 0127, the owner, 23 December: "lively, interesting, and less bare! Not
                    // overcrowded"): in groups of two kinds or three, with open grass between. Bushes by ones and twos towards the rim,
                    // ferns in the shade of trees and logs, tall grass out in the open, reeds at the pond.
                    new() { Letter = 'F', On = 'a', OneIn = 5, Most = 10, Apart = 2, Near = "uB54T", Within = 2, Off = "w", Clear = 1 },
                    new() { Letter = 'i', On = 'a', Least = 2, Most = 4, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 6, Off = "uBw", Clear = 1 },
                    // (Decision 0279: dock, heartleaf and daisies among it, each in groups of its own.)
                    new() { Letter = 'Q', On = 'a', Least = 2, Most = 3, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 6, Off = "uBwi", Clear = 1 },
                    new() { Letter = '$', On = 'a', Least = 1, Most = 2, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 6, Off = "wiQ", Clear = 1 },
                    new() { Letter = '!', On = 'a', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, GroupsApart = 5, Off = "uBwiQ$", Clear = 1 },
                    new() { Letter = 'M', On = 'a', OneIn = 8, Most = 3, Near = "54T", Within = 1 },
                    new() { Letter = 'q', On = 'a', OneIn = 4, Most = 5, Apart = 2, Where = RingWhere.AtWater },
                    new() { Letter = 's', On = 'a', OneIn = 4, Most = 4, Near = "z", Within = 1 },
                    // The pool's own: a few stones at its bank, and pads where water is on every side.
                    new() { Letter = 's', On = 'a', OneIn = 5, Most = 4, Where = RingWhere.AtWater },
                    // (The owner, 20 December: "less things on the water in the pond!": one group, of two or three.)
                    new() { Letter = 'l', On = 'w', OneIn = 3, Most = 1, GroupLeast = 2, GroupMost = 3, Where = RingWhere.OffShore },
                    // Flowers (decision 0091, the owner's: "1, 2 can be meadow flowers! Rest elsewhere in game"): the starbloom
                    // and the sunburst alone, each a single bloom, a line a species (decision 0087) in patches two tiles clear of
                    // the other's, and a stray here and there.
                    new() { Letter = 'x', On = 'a', Least = 4, Most = 5, GroupLeast = 3, GroupMost = 5, GroupsApart = 4 },
                    new() { Letter = 'v', On = 'a', Least = 4, Most = 5, GroupLeast = 3, GroupMost = 5, GroupsApart = 4, Off = "x", Clear = 2 },
                    new() { Letter = 'v', On = 'a', OneIn = 700, Off = "vx", Clear = 2 },
                    new() { Letter = 'x', On = 'a', OneIn = 700, Off = "vx", Clear = 2 },
                    new() { Letter = 'I', On = 'm', OneIn = 60, Apart = 3 },
                ],
            },
        },
        // A grove of blossom trees under the sky: grass round it, then sky grass with flowers, then fallen petals under trees.
        new()
        {
            Name = "grove", Title = "Petalwood", Form = StructureForm.Ringed, Girdle = new("turf-cobble-wall", 2.0, 4.0) { Under = "sky-earth", Floor = "sky-grass", Fringe = "grass" },
            Sites = [new() { Biome = "mossdeep", OneIn = 5 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'p', Ground = "sky-petalfall" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "flowers-pink" },
                new() { Letter = 'y', Ground = "sky-petalfall", Object = "blossom-tree" },
                new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'c', Ground = "sky-grass", Object = "bush" },
            ],
            Ringed = new()
            {
                Lobes = 3, Smallest = 11, Largest = 13, Step = 7, Strays = 1, Lies = RingLies.Across, Doors = 2,
                Bands = [new('m', 3), new('a', 2), new('p', 0)],
                Strewn = [new() { Letter = 'y', On = 'p', Least = 20, Most = 28, Apart = 2 }, 
                    // Its flowers are pink and white, in patches (decision 0087), as its petals are.
                    new() { Letter = 'q', On = 'a', Least = 5, Most = 7, GroupLeast = 2, GroupMost = 4, GroupsApart = 4 },
                    new() { Letter = 'x', On = 'a', Least = 4, Most = 6, GroupLeast = 2, GroupMost = 4, GroupsApart = 4, Off = "q", Clear = 2 },
                    new() { Letter = 'F', On = 'a', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 6 },
                ],
            },
        },
        // The oasis: a shaft of day in the dark, a clear spring under the sky, a wide shore of rippled sand round it
        // (decision 0104; the ground is still called sky-silt), and the owner's palms
        // on the sand (decision 0103; the tile is still called greatfern).
        new()
        {
            // The rock about it is sandstone, under the sand as well (decision 0185): bare in patches along the walls, where the wind sweeps, and wherever one digs.
            Name = "skywell", Title = "Skywell", Form = StructureForm.Ringed, Girdle = new("sandstone-wall", 5.0, 8.0) { Floor = "blown-sand", Bares = true },
            Sites = [new() { Biome = "cinderways", OneIn = 6 }],
            Legend =
            [
                new() { Letter = 'm', Ground = "grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = 'n', Ground = "sky-silt" },
                new() { Letter = 'B', Ground = "sky-sandstone" },
                new() { Letter = 'w', Ground = "spring-water" },
                new() { Letter = 'x', Ground = "sky-silt", Object = "greatfern" },
                new() { Letter = 'q', Ground = "sky-silt", Object = "reeds" },
                new() { Letter = 'u', Ground = "sky-silt", Object = "fanleaf" },
                new() { Letter = 'A', Ground = "sky-silt", Object = "agave" },
                new() { Letter = 'D', Ground = "sky-silt", Object = "dwarf-palm" },
                new() { Letter = 'E', Ground = "sky-silt", Object = "dry-grass" },
                new() { Letter = 'J', Ground = "landing" },
                new() { Letter = 'H', Ground = "landing", Object = "torch" },
                new() { Letter = 'T', Ground = "sky-silt", Object = "tent" },
                new() { Letter = 'Y', Ground = "sky-silt", Object = "tent-side" },
                new() { Letter = 'F', Ground = "sky-silt", Object = "campfire" },
                new() { Letter = 'K', Ground = "sky-silt", Object = "camp-chest", State = Tiles.Sealed },
                new() { Letter = 'p', Ground = "sky-silt", Object = "pot-tall" },
                new() { Letter = 'v', Ground = "sky-silt", Object = "pot-round" },
                new() { Letter = '8', Ground = "sky-silt", Object = "pot-small" },
            ],
            // A spring in the sand under the opening, laid as the meadow's pond is (decision 0104, the owner: "The water should
            // be more tile based here as well please! See and learn from rest of our game!"): a run of blobs, made one that
            // reads as water. Sand all the way to the rock (decision 0108, the owner, 20 December 2026: "oasis spawns in desert
            // biomes - so may more sand around!"): no band of grass, and broader; the grass is in patches near the water, painted
            // into the sand (TerrainLooks.OasisSand). Its letters 'm' and 'a' stay in the legend.
            Ringed = new()
            {
                // Broad or narrow, and lying this way or that, so that no two are alike on the map (decision 0173; it was a disc some forty tiles across, whichever one came to).
                Lobes = 3, Smallest = 11, Largest = 15, Step = 6, Strays = 3,
                Bands = [new('n', 0)],
                // The spring in the middle of the sand (Middle), a little broader than it was.
                Pool = new() { Letter = 'w', On = 'n', BlobsLeast = 2, BlobsMost = 3, AcrossLeast = 4, AcrossMost = 5, DownLeast = 2, DownMost = 3, StepLeast = 2, StepMost = 3, Strays = 1, Inset = 2, Least = 32, Middle = true, Always = true },
                // Where the wind sweeps along the rock, its own floor lies bare: patches close to the walls, never out in the open nor by the water (decision 0185).
                Patches = [new() { Letter = 'B', On = 'n', ManyLeast = 10, ManyMost = 14, BlobsLeast = 2, BlobsMost = 4, AcrossLeast = 1, AcrossMost = 2, DownLeast = 1, DownMost = 1, StepLeast = 1, StepMost = 2, Strays = 1, Least = 6, Inset = 0, NoDeeper = 4 }],
                Strewn =
                [
                    // In two oases of three somebody has camped (decision 0129, the owner: "AS LIVELY, INTERESTING, and less bare!"): a landing of
                    // planks out over the water from its north bank, long or short as the water lets it be, two torches on its cross; and by it, on
                    // the sand, a tent, a fire, a chest and three pots.
                    new() { Letter = 'J', Rows = ["?JJ?", "?JJ?", "HJJH", "?JJ?"], On = 'w', Least = 1, Most = 1, Where = RingWhere.FromBank, In = 2, Of = 3 },
                    new() { Letter = 'J', Rows = ["?JJ?", "HJJH", "?JJ?"], On = 'w', Least = 1, Most = 1, Where = RingWhere.FromBank, In = 2, Of = 3, Off = "J", Clear = 7 },
                    new() { Letter = 'J', Rows = ["?JJ?", "HJJH"], On = 'w', Least = 1, Most = 1, Where = RingWhere.FromBank, In = 2, Of = 3, Off = "J", Clear = 7 },
                    new() { Letter = 'T', Rows = ["nYYYnpn", "nYTYnv8", "KnnnFnn"], On = 'n', Least = 1, Most = 1, In = 2, Of = 3, Off = "wJ", Clear = 1, Near = "wJ", Within = 7 },
                    // Palms on the sand round the spring (decisions 0103, 0104): five to seven, spaced, within three tiles of the
                    // water and never at its very edge.
                    new() { Letter = 'x', On = 'n', Least = 5, Most = 7, Apart = 3, Near = "w", Within = 3, Off = "wYF", Clear = 1 },
                    // (The owner, 20 December: "Remove the shrubs though"; then, 23 December, "less bare", with the plants drawn again,
                    // decision 0127.) Reeds at the water in a clump or two; dwarf palms in the palms' shade; agaves and dry grass out on
                    // the sand, in groups, with open sand between.
                    new() { Letter = 'q', On = 'n', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 3, Spread = 2, Apart = 2, GroupsApart = 6, Near = "w", Within = 1 },
                    new() { Letter = 'D', On = 'n', Least = 3, Most = 5, Apart = 3, Near = "x", Within = 2, Off = "wq", Clear = 1 },
                    new() { Letter = 'A', On = 'n', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 3, Spread = 3, Apart = 2, GroupsApart = 7, Off = "wxD", Clear = 2 },
                    new() { Letter = 'E', On = 'n', Least = 5, Most = 7, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 5, Off = "w", Clear = 2 },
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
        Temple(),
        Starwell(),
        Keepers(),
        Beach(),
        Forest(),
        Blushgrove(),
        Amberhollow(),
        SilverMeadow(),
        Lagoon(),
        .. Hollows(),
        .. WildSites(), .. FarPlaces(),
        .. FolkSites(),
        .. HallSites(),
        OldMine(),
        .. SiteHollows(),
    ];

    /// <summary>The key places (decision 0054): two gates out of the first area, at least 120 degrees apart.</summary>
    public static readonly KeyPlace[] Keys = [new() { Structure = "gate", Zone = "centre", Count = 2, Apart = 120, Beyond = 12 }];

    static readonly Dictionary<string, StructureKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The structure with this name, or nothing if there is none.</summary>
    public static StructureKind? Named(string name) => byName.GetValueOrDefault(name);
}
