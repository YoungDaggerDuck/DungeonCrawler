// The spawn table (decision 0062): what comes of itself, and where, a line each (SpawnRule.cs). The spawn director
// takes the lines in this order at a place, and the first whose conditions hold and whose roll passes brings its
// creatures. A new creature in a biome is a line here.
//
// The numbers are starting numbers, the owner's to judge by feel: two minutes of calm in the first area, and nothing
// within 24 tiles of the centre, for a new player; mossdeep and cinderways busier.

namespace Game.Content;

public static class Spawns
{
    public static readonly SpawnRule[] All =
    [
        new() { Creature = "mossback", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 24, After = 120, OneIn = 120, Cap = 3, Crowd = 2 },
        new() { Creature = "mossback", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 1, GroupMost = 2, OneIn = 60, Cap = 6, Crowd = 3 },
        new() { Creature = "cinderback", Biome = "cinderways", On = ["ash", "stone-ground"], OneIn = 40, Cap = 5, Crowd = 2 },
    ];
}
