// The Starwell (milestone 20, decision 0125): a round cavern in the rock with a sheet of water in it, so still that the lights of its roof lie in it. One stamp in two maps laid over each other (StarwellPlan.cs); what happens
// there is Game.Sim's Starwell. Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Starwell() => new()
    {
        Name = "starwell", Title = "Starwell", Form = StructureForm.Stamp, Turns = false,
        // Two in a world, one in each kind of country beyond the rim: it is one of the finds of a world.
        Sites = [new() { Biome = "mossdeep", InWorld = 1 }, new() { Biome = "cinderways", InWorld = 1 }],
        Floor = "stone-ground",
        Rows = StarwellPlan.Rows, Things = StarwellPlan.Things,
        Legend =
        [
            new() { Letter = 'w', Ground = "star-water" },
            // The five that sleep on its bottom, and its middle.
            new() { Letter = '0', Ground = "sleeping-star", State = 0 },
            new() { Letter = '1', Ground = "sleeping-star", State = 1 },
            new() { Letter = '2', Ground = "sleeping-star", State = 2 },
            new() { Letter = '3', Ground = "sleeping-star", State = 3 },
            new() { Letter = '4', Ground = "sleeping-star", State = 4 },
            new() { Letter = '*', Ground = "star-heart" },
            new() { Letter = 'R', Object = "boulder" },
            new() { Letter = 'F', Object = "fern" },
            new() { Letter = 'E', Object = "pebbles" },
        ],
    };
}
