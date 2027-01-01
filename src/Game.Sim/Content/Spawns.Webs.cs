// Where the spiders, the hare with antlers and the small cloud come of themselves (decisions 0268 and 0269; Spawns.cs is the hub). The plain spider in every cave; the one on the water by ponds and in the sea's shallows; the one that is a flower among those of its colour; the white one where the rock is white, and the
// grass. The hare keeps to broad meadows, and the cloud to what lies under the sky.

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Webs() =>
    [
        new() { Creature = "white-weaver", Biome = "white-marble", On = ["sky-white-marble"], Light = SpawnLight.Any, After = 120, OneIn = 60, Cap = 1, Crowd = 1 },
        new() { Creature = "white-weaver", Biome = "rose-marble", On = ["sky-rose-marble"], Light = SpawnLight.Any, After = 120, OneIn = 60, Cap = 1, Crowd = 1 },
        new() { Creature = "white-weaver", Biome = "navy-marble", On = ["sky-navy-marble"], Light = SpawnLight.Any, After = 120, OneIn = 60, Cap = 1, Crowd = 1 },
        new() { Creature = "white-weaver", Biome = "silverlea", On = ["silver-grass"], Light = SpawnLight.Any, After = 240, OneIn = 150, Cap = 1, Crowd = 1, PlaceMost = 1 },
        new() { Creature = "white-weaver", Biome = "mossdeep", On = ["loam"], Beyond = 200, After = 900, OneIn = 2400, Cap = 1, Crowd = 1 },
        new() { Creature = "cave-spider", Biome = "hollows", On = ["earth-ground", "stone-ground"], After = 120, OneIn = 110, Cap = 2, Crowd = 2 },
        new() { Creature = "cave-spider", Biome = "mossdeep", On = ["loam", "earth-ground", "stone-ground"], GroupLeast = 1, GroupMost = 2, After = 120, OneIn = 170, Cap = 3, Crowd = 3 },
        new() { Creature = "cave-spider", Biome = "cinderways", On = ["ash"], GroupLeast = 1, GroupMost = 2, After = 120, OneIn = 190, Cap = 2, Crowd = 2 },
        new() { Creature = "cave-spider", Biome = "slate-hollows", On = ["slate-ground"], After = 120, OneIn = 40, Cap = 2, Crowd = 2 },
        new() { Creature = "cave-spider", Biome = "deeprock-hollows", On = ["deeprock-ground"], After = 120, OneIn = 40, Cap = 2, Crowd = 2 },
        new() { Creature = "skater", Biome = "pond", On = ["silt"], Light = SpawnLight.Any, After = 120, OneIn = 50, Cap = 2, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "skater", Biome = "strand", On = ["sea-shallows"], Light = SpawnLight.Any, After = 180, OneIn = 260, Cap = 1, Crowd = 2 },
        // Under the sky.
        new() { Creature = "wolpertinger", Biome = "meadow", On = Meadows, Light = SpawnLight.Any, After = 600, AtLeast = 400, OneIn = 300, Cap = 1, Crowd = 1, PlaceMost = 1 },
        new() { Creature = "drizzle", Biome = "meadow", On = Meadows, Light = SpawnLight.Any, After = 480, AtLeast = 400, OneIn = 240, Cap = 1, Crowd = 1, PlaceMost = 1 },
        new() { Creature = "drizzle", Biome = "strand", On = ["shore-sand"], Light = SpawnLight.Any, After = 420, OneIn = 620, Cap = 1, Crowd = 1 },
        new() { Creature = "petal-spider-gold", Biome = "meadow", On = ["sky-grass"], Light = SpawnLight.Any, After = 120, OneIn = 150, Cap = 1, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "petal-spider-white", Biome = "meadow", On = ["sky-grass"], Light = SpawnLight.Any, After = 120, OneIn = 150, Cap = 1, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "petal-spider-violet", Biome = "forest", On = ["sky-grass", "sky-dark-grass"], Light = SpawnLight.Any, After = 120, OneIn = 60, Cap = 2, Crowd = 2 },
        new() { Creature = "petal-spider", Biome = "grove", On = ["sky-grass", "sky-petalfall"], Light = SpawnLight.Any, After = 120, OneIn = 60, Cap = 2, Crowd = 2, PlaceMost = 2 },
    ];
}
