// The kinds of valley (decision 0165; ValeKind.cs says what one is, ValeShape.cs where valleys run; Game.Gen's Vales walks them): what a way nobody built is made of in each land. A new one is a line here, and a land names it (BiomeKind.Vale).
//
// A green valley is the owner's meadow drawn out long: its grass under the sky inside a rim of grass under the rock, its broadleaves and birches each to a side in stands and alone, bushes along its rim, ferns in their shade,
// tall grass and flowers in patches, a log, a boulder with pebbles round it; darker grass in patches; in a dell broad enough, now and then, a pond; and along its middle the grass worn to bare earth here and there, where
// nothing is strewn, so that the way down it is always clear. Every thing in it is one the meadow has, by the meadow's own rules (decision 0080), only by chances where the meadow has counts, since a valley is as long as it is.
//
// A dry valley is the skywell's sand to its rock: palms by ones and twos, agaves, dry grass, a rock, and in a dell now and then a spring.

namespace Game.Content;

public static class ValeKinds
{
    public static readonly ValeKind[] All =
    [
        new()
        {
            Name = "vale",
            Legend =
            [
                new() { Letter = 'm', Ground = "sky-grass" },
                new() { Letter = 'a', Ground = "sky-grass" },
                new() { Letter = '*', Ground = "sky-dark-grass" },
                new() { Letter = 'Z', Ground = "sky-earth" },
                new() { Letter = 'w', Ground = "pool-water" },
                new() { Letter = 'l', Ground = "pool-water", Object = "lily-pads" },
                new() { Letter = 'u', Ground = "sky-grass", Object = "leaf-tree" },
                new() { Letter = 'B', Ground = "sky-grass", Object = "birch" },
                new() { Letter = 'y', Ground = "sky-grass", Object = "young-tree" },
                new() { Letter = '5', Ground = "sky-grass", Object = "log-short-west" },
                new() { Letter = '4', Ground = "sky-grass", Object = "log-short-east" },
                new() { Letter = 'T', Ground = "sky-grass", Object = "tree-stump" },
                new() { Letter = 'z', Ground = "sky-grass", Object = "boulder" },
                new() { Letter = 's', Ground = "sky-grass", Object = "pebbles" },
                new() { Letter = 'c', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'F', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'i', Ground = "sky-grass", Object = "tall-grass" },
                new() { Letter = '0', Ground = "sky-grass", Object = "seed-grass" },
                new() { Letter = 'Q', Ground = "sky-grass", Object = "long-leaf" },
                new() { Letter = '$', Ground = "sky-grass", Object = "fanleaf" },
                new() { Letter = '!', Ground = "sky-grass", Object = "daisies" },
                new() { Letter = 'M', Ground = "sky-grass", Object = "mushrooms" },
                new() { Letter = 'q', Ground = "sky-grass", Object = "reeds" },
                new() { Letter = 'x', Ground = "sky-grass", Object = "flowers-white" },
                new() { Letter = 'v', Ground = "sky-grass", Object = "flowers" },
                new() { Letter = 'X', Ground = "sky-grass", Object = "bush" },
                new() { Letter = 'E', Ground = "sky-grass", Object = "fern" },
                new() { Letter = 'H', Ground = "sky-grass", Object = "leaf-clump" },
            ],
            Bands = [new('m', 2), new('a', 0)],
            Way = 'Z', WayShare = 0.46,
            Girdle = new("turf-block-wall", 1.6, 3.0) { Under = "sky-earth", Floor = "sky-grass", Fringe = "grass" },
            // A pond in one stretch in three that is broad enough for it: four tiles of grass round it at the least.
            Pool = new() { Letter = 'w', On = 'a', In = 1, Of = 3, BlobsLeast = 2, BlobsMost = 4, AcrossLeast = 2, AcrossMost = 3, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 4 },
            Patches = [new() { Letter = '*', On = 'a', ManyLeast = 1, ManyMost = 4, BlobsLeast = 2, BlobsMost = 4, AcrossLeast = 1, AcrossMost = 3, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 2, Strays = 1, Least = 6, Inset = 1 }],
            Strewn =
            [
                // Trees: broadleaves to one side of a stretch and birches to the other, in small stands and alone, within six tiles of the rim of the sky, so that a dell's middle stays open.
                new() { Letter = 'u', On = 'a', OneIn = 26, Most = 9, GroupLeast = 1, GroupMost = 3, Spread = 3, Apart = 3, GroupsApart = 6, From = 1, To = 6, Off = "w", Clear = 2, Side = 1 },
                new() { Letter = 'B', On = 'a', OneIn = 34, Most = 7, GroupLeast = 2, GroupMost = 3, Spread = 3, Apart = 3, GroupsApart = 6, From = 1, To = 6, Off = "uw", Clear = 2, Side = -1 },
                new() { Letter = 'y', On = 'a', OneIn = 110, Most = 3, Apart = 4, Off = "uBw", Clear = 2 },
                // What lies: a log over two tiles, a stump, a boulder with pebbles round it.
                new() { Letter = '5', Rows = ["54"], On = 'a', OneIn = 260, Most = 2, Apart = 8, From = 2, Off = "uyBw", Clear = 2 },
                new() { Letter = 'T', On = 'a', OneIn = 380, Most = 1, From = 2, Off = "uyB54w", Clear = 2 },
                new() { Letter = 'z', On = 'a', OneIn = 130, Most = 4, Apart = 5, Off = "uyB54Tw", Clear = 2 },
                new() { Letter = 's', On = 'a', OneIn = 4, Most = 4, Near = "z", Within = 1 },
                // What grows low: bushes along the rim, ferns in the shade of trees and logs, tall grass in the open, mushrooms at a log, reeds at a pond.
                new() { Letter = 'F', On = 'a', OneIn = 5, Most = 10, Apart = 2, Near = "uB54T", Within = 2, Off = "w", Clear = 1 },
                new() { Letter = 'i', On = 'a', OneIn = 60, Most = 8, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 5, Off = "uBw", Clear = 1 },
                new() { Letter = '0', On = 'a', OneIn = 150, Most = 3, GroupLeast = 2, GroupMost = 3, Spread = 2, GroupsApart = 6, Off = "uBwi", Clear = 1 },
                new() { Letter = 'Q', On = 'a', OneIn = 120, Most = 4, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 6, Off = "uBwi0", Clear = 1 },
                new() { Letter = '$', On = 'a', OneIn = 170, Most = 3, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 6, Off = "wi0Q", Clear = 1 },
                new() { Letter = '!', On = 'a', OneIn = 130, Most = 4, GroupLeast = 2, GroupMost = 4, GroupsApart = 5, Off = "uBwi0Q$", Clear = 1 },
                new() { Letter = 'M', On = 'a', OneIn = 8, Most = 3, Near = "54T", Within = 1 },
                new() { Letter = 'q', On = 'a', OneIn = 4, Most = 5, Apart = 2, Where = RingWhere.AtWater },
                new() { Letter = 's', On = 'a', OneIn = 6, Most = 3, Where = RingWhere.AtWater },
                new() { Letter = 'l', On = 'w', OneIn = 3, Most = 1, GroupLeast = 2, GroupMost = 3, Where = RingWhere.OffShore },
                // Flowers, the meadow's two, each in patches of its own.
                new() { Letter = 'x', On = 'a', OneIn = 75, Most = 6, GroupLeast = 3, GroupMost = 5, GroupsApart = 4 },
                new() { Letter = 'v', On = 'a', OneIn = 75, Most = 6, GroupLeast = 3, GroupMost = 5, GroupsApart = 4, Off = "x", Clear = 2 },
                // And under the rock at its rim, in the dim: a bush, a fern, fallen leaves.
                new() { Letter = 'E', On = 'm', OneIn = 24, Apart = 2 },
                new() { Letter = 'H', On = 'm', OneIn = 40, Apart = 2 },
            ],
        },
        new()
        {
            Name = "wadi",
            Legend =
            [
                new() { Letter = 'a', Ground = "sky-silt" },
                new() { Letter = 'w', Ground = "spring-water" },
                new() { Letter = 'p', Ground = "sky-silt", Object = "greatfern" },
                new() { Letter = 'D', Ground = "sky-silt", Object = "dwarf-palm" },
                new() { Letter = 'A', Ground = "sky-silt", Object = "agave" },
                new() { Letter = 'E', Ground = "sky-silt", Object = "dry-grass" },
                new() { Letter = 'K', Ground = "sky-silt", Object = "strand-boulder" },
                new() { Letter = 'n', Ground = "sky-silt", Object = "shore-pebbles" },
            ],
            Bands = [new('a', 0)],
            // A spring in one stretch in three that is broad enough.
            Pool = new() { Letter = 'w', On = 'a', In = 1, Of = 3, BlobsLeast = 2, BlobsMost = 3, AcrossLeast = 2, AcrossMost = 3, DownLeast = 1, DownMost = 2, StepLeast = 1, StepMost = 2, Strays = 1, Inset = 4 },
            Strewn =
            [
                new() { Letter = 'p', On = 'a', OneIn = 60, Most = 7, GroupLeast = 1, GroupMost = 2, Spread = 3, Apart = 3, GroupsApart = 7, From = 1, To = 6, Off = "w", Clear = 1 },
                new() { Letter = 'p', On = 'a', OneIn = 5, Most = 4, Apart = 3, Near = "w", Within = 2, Off = "w", Clear = 1 },
                new() { Letter = 'D', On = 'a', OneIn = 90, Most = 4, Apart = 3, Off = "pw", Clear = 1 },
                new() { Letter = 'A', On = 'a', OneIn = 70, Most = 5, GroupLeast = 1, GroupMost = 2, Spread = 2, GroupsApart = 5, Off = "pDw", Clear = 1 },
                new() { Letter = 'K', On = 'a', OneIn = 150, Most = 3, GroupLeast = 1, GroupMost = 2, Spread = 2, Apart = 2, GroupsApart = 8, Off = "pDw", Clear = 2 },
                new() { Letter = 'n', On = 'a', OneIn = 3, Most = 5, Near = "K", Within = 1 },
                new() { Letter = 'E', On = 'a', OneIn = 30, Most = 14, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 4, Off = "w", Clear = 1 },
            ],
        },
    ];
}
