// The silver meadow (milestone 24, decision 0175; Tiles.Silver.cs says what grows in it): where ash fell on moss long ago, at the border of Mossdeep and the Cinderways. Grown in rings as the green meadow is, so that no two are alike: silver grass out to its edge, trees and bushes about it with ash on their leaves,
// and in the middle one old tree that kept its fire; round its foot the flowers that have an ember in them, and out on the grass, in drifts, those with a cold light. Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind SilverMeadow() => new()
    {
        Name = "silverlea", Title = "Silverlea", Form = StructureForm.Ringed,
        Sites = [new() { Biome = "mossdeep", OnBorder = true, InWorld = 1, OneIn = 16 }, new() { Biome = "cinderways", OnBorder = true, InWorld = 1, OneIn = 16 }],
        Legend =
        [
            new() { Letter = 'a', Ground = "silver-grass" },
            new() { Letter = 'T', Ground = "silver-grass", Object = "ember-tree" },
            new() { Letter = 'Q', Ground = "silver-grass", Object = "ember-tree-side" },
            new() { Letter = 'E', Ground = "silver-grass", Object = "emberheart" },
            new() { Letter = 'M', Ground = "silver-grass", Object = "moonheart" },
            new() { Letter = 'u', Ground = "silver-grass", Object = "silver-tree" },
            new() { Letter = 'B', Ground = "silver-grass", Object = "silver-birch" },
            new() { Letter = 'F', Ground = "silver-grass", Object = "silver-fern" },
            new() { Letter = 'c', Ground = "silver-grass", Object = "silver-bush" },
            new() { Letter = 'z', Ground = "silver-grass", Object = "black-boulder" },
        ],
        Ringed = new()
        {
            Lobes = 2, Smallest = 8, Largest = 10, Step = 6, Strays = 2, Doors = 2,
            Bands = [new('a', 0)],
            Strewn =
            [
                // The tree, well in; and whatever else is large keeps off it, so that what one sees across the grass is the one fire.
                new() { Letter = 'T', Rows = ["QTQ"], On = 'a', OneIn = 1, Most = 1, From = 8 },
                new() { Letter = 'T', Rows = ["QTQ"], On = 'a', OneIn = 1, Most = 1, From = 6, Else = true },
                new() { Letter = 'u', On = 'a', Least = 3, Most = 4, GroupLeast = 1, GroupMost = 2, Spread = 3, Apart = 3, GroupsApart = 6, From = 1, To = 4, Off = "TQ", Clear = 4, Side = 1 },
                new() { Letter = 'B', On = 'a', Least = 3, Most = 4, GroupLeast = 1, GroupMost = 2, Spread = 3, Apart = 3, GroupsApart = 6, From = 1, To = 4, Off = "TQu", Clear = 4, Side = -1 },
                new() { Letter = 'z', On = 'a', Least = 1, Most = 2, Apart = 7, From = 2, Off = "TQuB", Clear = 2 },
                // Its lamps: warm ones by the tree, round its foot; cold ones in close drifts, some of them just outside the tree's own light, where the one meets the other, and the rest everywhere else, with dark grass between.
                new() { Letter = 'E', On = 'a', Least = 5, Most = 6, GroupLeast = 2, GroupMost = 3, Spread = 2, GroupsApart = 2, Near = "TQ", Within = 3, Off = "TQ", Clear = 1 },
                new() { Letter = 'M', On = 'a', Least = 3, Most = 3, GroupLeast = 5, GroupMost = 7, Spread = 2, GroupsApart = 7, Near = "TQ", Within = 8, Off = "TQE", Clear = 2 },
                new() { Letter = 'M', On = 'a', Least = 4, Most = 5, GroupLeast = 4, GroupMost = 6, Spread = 2, GroupsApart = 6, Off = "TQE", Clear = 2 },
                new() { Letter = 'F', On = 'a', Least = 4, Most = 6, GroupLeast = 2, GroupMost = 3, Spread = 1, GroupsApart = 5, Off = "TQE", Clear = 1 },
                new() { Letter = 'c', On = 'a', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 2, Spread = 2, Apart = 2, GroupsApart = 5, From = 1, To = 4, Off = "TQE", Clear = 2 },
            ],
        },
    };
}
