// The hidden beach (milestone 20, decision 0130; the owner, 23 December 2026: "a hidden beach with fossil"): a bay of warm sand under an opening in the roof, a sea that runs up it, and an old whale on its back in the sand, whose ribs one can walk
// between. One stamp in two maps (BeachPlan.cs). Its waves, its crab and its small turtles are the client's. Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Beach() => new()
    {
        Name = "beach", Title = "Hidden beach", Form = StructureForm.Stamp, Turns = false,
        Sites = [new() { Biome = "mossdeep", InWorld = 1 }, new() { Biome = "cinderways", InWorld = 1 }],
        Rows = BeachPlan.Rows, Things = BeachPlan.Things, Marks = BeachPlan.Pieces, Floor = "sky-grass",
        Legend =
        [
            new() { Letter = 's', Ground = "beach-sand" },
            new() { Letter = 'w', Ground = "sea-water" },

            // ---- the whale ----
            new() { Letter = 'I', Object = "whale-skull" },
            new() { Letter = 'z', Object = "whale-side" },
            new() { Letter = 'R', Object = "whale-rib" },
            new() { Letter = 'n', Object = "whale-bone" },
            new() { Letter = 'H', Object = "sand-sword" }, // (a sword somebody made of its back; decision 0238)

            // ---- what grows and lies there ----
            new() { Letter = 'K', Object = "shore-rock" },
            new() { Letter = 'p', Object = "greatfern" },
            new() { Letter = 'c', Object = "fern" }, // (it was a bush; no bush stands anywhere for now, decision 0194)
            new() { Letter = 'F', Object = "fern" },
            new() { Letter = 'D', Object = "dwarf-palm" },
            new() { Letter = 'i', Object = "tall-grass" },
            new() { Letter = 'A', Object = "agave" },
            new() { Letter = 'E', Object = "dry-grass" },
            new() { Letter = 'v', Object = "flowers" },
            new() { Letter = 'x', Object = "flowers-white" },
        ],
    };
}
