// The forest path (milestone 20, decision 0131; the owner, 23 December 2026: "Love it - but looks more like a forest path! Keep that for now though", "AS LIVELY, INTERESTING, and less bare!"): a trodden way through a small wood under an opening in the
// roof, in at one side and out at the other, and over a brook on stepping stones between two waystones of the keepers, which light as somebody comes by (Rendering/Scene.Forest.cs). One stamp in two maps (ForestPlan.cs). Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Forest() => new()
    {
        Name = "forest", Title = "Forest path", Form = StructureForm.Stamp, Turns = false, Girdle = new("turf-earth-wall", 1.6, 3.0) { Under = "sky-earth", Floor = "sky-grass", Fringe = "grass" },
        Sites = [new() { Biome = "mossdeep", InWorld = 2 }],
        Rows = ForestPlan.Rows, Things = ForestPlan.Things, Floor = "forest-path",
        Legend =
        [
            new() { Letter = 's', Ground = "forest-path" },
            new() { Letter = '*', Ground = "sky-dark-grass" },
            new() { Letter = 'w', Ground = "brook-water" },
            new() { Letter = 'y', Ground = "stepping-stone" },
            // The brook comes out of the rock (decision 0206): springs in the earth under the grass.
            new() { Letter = 'Y', Ground = "sky-earth", Wall = "spring-wall", State = 1 },

            new() { Letter = 'a', Object = "deep-tree" },
            new() { Letter = 'B', Object = "birch" },
            new() { Letter = 'D', Object = "gold-tree" },
            new() { Letter = '1', Object = "waystone", State = 0 },
            new() { Letter = '2', Object = "waystone", State = 1 },
            new() { Letter = '5', Object = "log-short-west" },
            new() { Letter = '4', Object = "log-short-east" },
            new() { Letter = 'K', Object = "boulder" },
            new() { Letter = 'H', Object = "black-boulder" },

            new() { Letter = 'c', Object = "fern" }, // (it was a bush; no bush stands anywhere for now, decision 0194)
            new() { Letter = 'F', Object = "fern" },
            new() { Letter = 'i', Object = "tall-grass" },
            new() { Letter = 'q', Object = "reeds" },
            new() { Letter = 'U', Object = "flowers-violet" },
            new() { Letter = 'R', Object = "flowers-pink" },
            new() { Letter = 'v', Object = "flowers" },
            new() { Letter = 'x', Object = "flowers-white" },
            new() { Letter = 'M', Object = "mushrooms" },
            new() { Letter = 'A', Object = "amber-caps" },
        ],
    };
}
