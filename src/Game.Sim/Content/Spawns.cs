// The spawn table (decision 0062): what comes of itself, and where, a line each (SpawnRule.cs). The spawn director
// takes the lines in this order at a place, and the first whose conditions hold and whose roll passes brings its
// creatures. A new creature in a biome is a line here.
//
// The numbers are starting numbers, the owner's to judge by feel: two minutes of calm in the first area, and nothing
// within 24 tiles of the centre, for a new player; mossdeep and cinderways busier.
//
// The critters of natural places (decision 0074) come last. Each is a line of a place, so it names the grounds it is
// aimed at; it may come on a lit tile, since a place under the sky is all lit; it keeps the two minutes of calm; and its
// cap is the critters' whole purse (Spawning.MostCritters), so that one place's critters never shut another's line,
// while its crowd keeps any one spot from filling and PlaceMost keeps one place from taking the whole purse: six wings
// at a meadow, five in a grove, three mudhops at a pond or a skywell, counted over the place's whole breadth (reviews 1
// and 2). Their rolls are measured (CritterSpawnTests.AWalkInFindsAPlaceAlive):
// walking in from 60 tiles, a window of 1920 by 1080 shows motewings on the way to a meadow's middle about 9 walks in
// 10, four at once at the most on the mean, and mudhops on arriving at a pond about 9 in 10, two at once. A roll of 2
// filled the meadow with ten; one of 8 found it empty one walk in five.

namespace Game.Content;

public static class Spawns
{
    public static readonly SpawnRule[] All =
    [
        new() { Creature = "mossback", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 24, After = 120, OneIn = 120, Cap = 3, Crowd = 2 },
        new() { Creature = "mossback", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 1, GroupMost = 2, OneIn = 60, Cap = 6, Crowd = 3 },
        new() { Creature = "cinderback", Biome = "cinderways", On = ["ash", "stone-ground"], OneIn = 40, Cap = 5, Crowd = 2 },
        new() { Creature = "motewing", Biome = "meadow", On = ["sky-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 2, GroupMost = 3, OneIn = 6, Cap = 12, Crowd = 5, PlaceMost = 6 },
        new() { Creature = "motewing", Biome = "grove", On = ["sky-petalfall", "sky-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 6, Cap = 12, Crowd = 5, PlaceMost = 5 },
        new() { Creature = "mudhop", Biome = "pond", On = ["silt"], Light = SpawnLight.Any, After = 120, OneIn = 4, Cap = 12, Crowd = 2, PlaceMost = 3 },
        new() { Creature = "mudhop", Biome = "skywell", On = ["sky-silt", "sky-grass"], Light = SpawnLight.Any, After = 120, OneIn = 4, Cap = 12, Crowd = 2, PlaceMost = 3 },
    ];
}
