// The Blushgrove (milestone 20, decision 0137; the owner, 23 December 2026: "Be creative for blushgrove! Make it so fucking insanely cozy!"): a great clearing under cherries, with the oldest of them in its middle and a table under it, the tea house
// of an old man, open from above, his garden and his rows of tea, a fox's shrine behind red gates, a brook that falls out of the rock and runs down to a pond of koi with a bridge, a hot spring that is taken already, and bellflowers that ring.
// One to a world. One stamp, seventy-four tiles by fifty-two, broader than a plot holds and so laid over two (PlotsAcross); the letters say its ground, and what lies on it and stands there is laid tile by tile (BlushgrovePlan.Sets), for nearly
// every tile of it is a picture of its own. What happens there is Game.Sim's Grove. Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    static StructureKind Blushgrove() => new()
    {
        Name = "blushgrove", Title = "Blushgrove", Form = StructureForm.Stamp, Turns = false, PlotsAcross = 2,
        Sites = [new() { Biome = "mossdeep", InWorld = 1 }],
        Rows = BlushgrovePlan.Rows, GroundStates = BlushgrovePlan.Petals, Sets = BlushgrovePlan.Sets, Floor = "grove-grass",
        Legend =
        [
            new() { Letter = 'a', Ground = "grove-grass" },
            new() { Letter = 'A', Ground = "grove-dark-grass" },
            new() { Letter = 'w', Ground = "grove-water" },
            new() { Letter = 's', Ground = "grove-spring" },
            new() { Letter = 'y', Ground = "grove-bridge" },
            new() { Letter = 'u', Ground = "grove-step" },
            new() { Letter = 'x', Ground = "grove-room" },
            new() { Letter = 'H', Ground = "grove-room", Wall = "grove-wall" },
        ],
    };
}
