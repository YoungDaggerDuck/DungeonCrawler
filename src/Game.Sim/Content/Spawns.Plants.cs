// Where the living plants come of themselves (decision 0266; Spawns.cs is the hub). Each where such a thing grows: a cactus in the sand under the sky, a snapper and the stoolies in the moss, a root in the grass, a stump wherever there are trees, and a burnt one in the ash.

namespace Game.Content;

public static partial class Spawns
{
    // (Asked each time: tables kept in two files of one class are made in no set order.)
    static string[] Meadows => ["sky-grass", "sky-dark-grass", "sky-earth"];

    static SpawnRule[] Plants() =>
    [
        new() { Creature = "pitcher", Biome = "mossdeep", On = ["loam"], After = 360, OneIn = 520, Cap = 1, Crowd = 2 },
        new() { Creature = "stoolie", Biome = "mossdeep", On = ["loam", "earth-ground"], With = "stoolie-small", WithLeast = 2, WithMost = 3, Last = "stoolie-glow", After = 180, OneIn = 560, Cap = 1, Crowd = 1 },
        new() { Creature = "stumper", Biome = "mossdeep", On = ["loam"], After = 300, OneIn = 540, Cap = 1, Crowd = 2 },
        new() { Creature = "snapper", Biome = "mossdeep", On = ["loam"], GroupLeast = 1, GroupMost = 2, After = 180, OneIn = 300, Cap = 2, Crowd = 2 },
        new() { Creature = "rootling-beet", Biome = "mossdeep", On = ["loam"], After = 120, OneIn = 420, Cap = 1, Crowd = 2 },
        new() { Creature = "stumper-burnt", Biome = "cinderways", On = ["ash"], After = 300, OneIn = 420, Cap = 1, Crowd = 2 },
        // Under the sky.
        new() { Creature = "stumper-birch", Biome = "meadow", On = Meadows, Light = SpawnLight.Any, After = 420, AtLeast = 400, OneIn = 160, Cap = 1, Crowd = 1, PlaceMost = 1 },
        new() { Creature = "stumper", Biome = "forest", On = ["sky-grass", "sky-dark-grass"], Light = SpawnLight.Any, After = 420, OneIn = 90, Cap = 1, Crowd = 1 },
        new() { Creature = "rootling-carrot", Biome = "meadow", On = Meadows, Light = SpawnLight.Any, After = 120, OneIn = 110, Cap = 1, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "rootling", Biome = "meadow", On = Meadows, Light = SpawnLight.Any, After = 120, OneIn = 90, Cap = 2, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "snapper", Biome = "meadow", On = Meadows, Light = SpawnLight.Any, After = 360, AtLeast = 400, OneIn = 150, Cap = 1, Crowd = 1, PlaceMost = 1 },
        new() { Creature = "cactus-pads", Biome = "skywell", On = ["sky-silt", "sky-sandstone"], Light = SpawnLight.Any, After = 60, OneIn = 60, Cap = 2, Crowd = 3, PlaceMost = 2 },
        new() { Creature = "cactus-barrel", Biome = "skywell", On = ["sky-silt", "sky-sandstone"], Light = SpawnLight.Any, After = 60, OneIn = 50, Cap = 2, Crowd = 3, PlaceMost = 2 },
        new() { Creature = "cactus", Biome = "skywell", On = ["sky-silt", "sky-sandstone"], Light = SpawnLight.Any, After = 60, OneIn = 34, Cap = 2, Crowd = 3, PlaceMost = 2 },
        new() { Creature = "cactus-barrel", Biome = "strand", On = ["shore-sand"], Light = SpawnLight.Any, After = 120, OneIn = 240, Cap = 1, Crowd = 2 },
    ];
}
