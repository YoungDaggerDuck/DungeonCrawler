// The warm lagoon (milestone 24, decision 0176; Tiles.Lagoon.cs says what it is of): at the border of Mossdeep and the Cinderways, warm water on black sand, milky and blue-green, steam over it, a small island in it with a great stone, and an outcrop of mossy rock at its north bank with springs in it whose water falls into it.
// Grown in rings, its water a run of blobs as the meadow's pond is, so that no two are alike. What grows at it is of the land it lies nearer to, side by side. The beasts of either land bathe in it (the client's: Life/Bathers.cs). Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Lagoon() => new()
    {
        Name = "warmwater", Title = "Warmwater", Form = StructureForm.Ringed,
        Sites = [new() { Biome = "mossdeep", OnBorder = true, InWorld = 1, OneIn = 16 }, new() { Biome = "cinderways", OnBorder = true, InWorld = 1, OneIn = 16 }],
        Legend =
        [
            new() { Letter = 's', Ground = "black-sand" },
            new() { Letter = 'w', Ground = "lagoon-water" },
            // The rock the water comes out of stands on the lagoon's own sand, under the same sky.
            new() { Letter = 'K', Ground = "black-sand", Wall = "mossrock-wall" },
            new() { Letter = 'Y', Ground = "black-sand", Wall = "spring-wall" },
            // ---- the island ----
            new() { Letter = 'i', Ground = "black-isle" },
            new() { Letter = 'X', Ground = "black-isle", Object = "isle-stone" },
            new() { Letter = 'x', Ground = "black-isle", Object = "isle-stone", State = 1 },
            new() { Letter = 'n', Ground = "black-isle", Object = "fern", DryObject = "gold-fern" },
            new() { Letter = 'v', Ground = "black-isle", Object = "black-boulder" },
            // ---- on the sand and in the water ----
            new() { Letter = 'z', Ground = "black-sand", Object = "black-boulder" },
            new() { Letter = 'B', Ground = "lagoon-water", Object = "black-boulder" },
            new() { Letter = 'l', Ground = "lagoon-water", Object = "lagoon-pads" },
            new() { Letter = 'q', Ground = "black-sand", Object = "reeds" },
            new() { Letter = 'F', Ground = "black-sand", Object = "fern", DryObject = "gold-fern" },
            new() { Letter = 'c', Ground = "black-sand", Object = "bush" },
            new() { Letter = 'A', Ground = "black-sand", Object = "glowcap", DryObject = "amber-caps" },
        ],
        Ringed = new()
        {
            Lobes = 2, Smallest = 10, Largest = 11, Step = 7, Strays = 1, Lies = RingLies.Across, Doors = 2,
            Bands = [new('s', 0)],
            Pool = new() { Letter = 'w', On = 's', BlobsLeast = 4, BlobsMost = 5, AcrossLeast = 3, AcrossMost = 5, DownLeast = 3, DownMost = 4, StepLeast = 2, StepMost = 3, Strays = 2, Inset = 2, Least = 90, Middle = true, Always = true },
            Strewn =
            [
                // The rock the water comes out of: a broad one, or a smaller where there is not the room. What gives water has the lagoon at its foot.
                new() { Letter = 'Y', Rows = ["?KKKKKK?", "KKKKKKKK", "KKKKKKKK", "KYYYKYYK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop },
                new() { Letter = 'Y', Rows = ["?KKKKK?", "KKKKKKK", "KYYYKYK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                new() { Letter = 'Y', Rows = ["?KKKK?", "KKKKKK", "KYYYKK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                new() { Letter = 'Y', Rows = ["KKKK", "KYYK"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.Outcrop, Else = true },
                // And a small one by itself at the place's edge, with one spring in it, whose water makes a puddle on the sand: so one sees that a single block of it gives water.
                new() { Letter = 'Y', Rows = ["KKK", "KYK", "sss"], On = 's', OneIn = 1, Most = 1, Where = RingWhere.DryOutcrop, To = 3, Off = "wK", Clear = 2 },
                // The island, off the fall.
                new() { Letter = 'i', Rows = ["?iii?", "iXxni", "?iiv?"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Island, Off = "Y", Clear = 2 },
                new() { Letter = 'i', Rows = ["?iii", "nXxi", "?ii?"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Island, Off = "Y", Clear = 1, Else = true },
                new() { Letter = 'i', Rows = ["iXxi", "?iv?"], On = 'w', OneIn = 1, Most = 1, Where = RingWhere.Island, Else = true },
                // Stones, in the water at its edge and up on the sand, by ones and twos and threes.
                new() { Letter = 'B', On = 'w', Least = 3, Most = 5, GroupLeast = 1, GroupMost = 2, Spread = 1, GroupsApart = 4, Near = "sK", Within = 1, Off = "i", Clear = 1 },
                new() { Letter = 'z', On = 's', Least = 5, Most = 7, GroupLeast = 1, GroupMost = 3, Spread = 2, GroupsApart = 4, Near = "wK", Within = 3 },
                new() { Letter = 'q', On = 's', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 6, Where = RingWhere.AtWater, Off = "z", Clear = 1 },
                new() { Letter = 'l', On = 'w', Least = 2, Most = 3, GroupLeast = 2, GroupMost = 3, GroupsApart = 4, Where = RingWhere.OffShore, Off = "Yi", Clear = 2 },
                new() { Letter = 'F', On = 's', Least = 6, Most = 8, GroupLeast = 2, GroupMost = 4, Spread = 2, GroupsApart = 5, Off = "wz", Clear = 1 },
                new() { Letter = 'c', On = 's', Least = 2, Most = 3, Apart = 6, Off = "wz", Clear = 1 },
                new() { Letter = 'A', On = 's', Least = 3, Most = 4, Apart = 6, Off = "wFc", Clear = 1 },
            ],
        },
    };
}
