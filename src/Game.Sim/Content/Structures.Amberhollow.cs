// Amberhollow, with the tavern of the Sleepy Mole in it (milestone 21, decision 0140): a hollow in the rock where it is always autumn, a great house of oak and field stone, open from above, thirteen rooms round a court with an old maple, a stable, a
// fire to sit at, strings of lights. One to a world, as near as there is room to where a gate's way out ends, so that whoever leaves the first area comes to it (StructureSite.ByTheGate). One stamp, laid over two plots as the Blushgrove is; the letters say its
// ground, and what lies on it and stands there is laid tile by tile (AmberhollowPlan.Sets). Who is there, and what they do, is Game.Sim's Tavern. Structures.cs is the hub.

namespace Game.Content;

public static partial class Structures
{
    /// <summary>What is laid there tile by tile. (Its bushes are left out: no bush stands anywhere for now, decision 0194.)</summary>
    public static (string Tile, (int X, int Y, int State)[] At)[] AmberhollowSets => [.. AmberhollowPlan.Sets.Where(set => set.Tile != "tavern-bush")];

    static StructureKind Amberhollow() => new()
    {
        Name = "amberhollow", Title = "Amberhollow", Form = StructureForm.Stamp, Turns = false, PlotsAcross = 2,
        Sites = [new() { Biome = "mossdeep", InWorld = 1, ByTheGate = true }],
        Rows = AmberhollowPlan.Rows, GroundStates = AmberhollowPlan.Leaves, Sets = AmberhollowSets, Floor = "tavern-grass",
        Legend =
        [
            new() { Letter = 'a', Ground = "tavern-grass" },
            new() { Letter = 'A', Ground = "tavern-earth" },
            new() { Letter = 'x', Ground = "tavern-room" },
            new() { Letter = 'H', Ground = "tavern-room", Wall = "tavern-wall-1" },
        ],
    };
}
