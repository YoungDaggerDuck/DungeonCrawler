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

public static partial class Spawns
{
    public static readonly SpawnRule[] All =
    [
        // The small bats and the dead (decision 0256; Spawns.Caves.cs), the rarest of them first.
        .. Caves(),
        // The goblins (decision 0257; Spawns.Goblins.cs).
        .. Goblins(),
        // And the rest of the dead, the eyes, and the living pots (Spawns.Odd.cs, decision 0265).
        .. Webs(), .. Plants(), .. Graves(),
        // Wraiths, ghosts and dragons of stone (Spawns.Haunts.cs, decision 0274).
        .. Haunts(),
        // The far lands and the isles (Spawns.Far.cs).
        .. Far(),
        // Insects and small animals, in a round of their own (Spawns.Small.cs, decision 0270).
        .. Small(), .. FarSmall(),
        new() { Creature = "mossback", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 24, After = 120, OneIn = 200, Cap = 2, Crowd = 2 },
        // The backs (decision 0170), the rarest first, since the first line that passes wins: one hornback about at a time; stonebacks that lie among the rocks; platebacks by twos and threes; and the mossback, commonest still.
        new() { Creature = "hornback", Biome = "mossdeep", On = ["loam", "earth-ground"], OneIn = 300, Cap = 1, Crowd = 1 },
        new() { Creature = "stoneback", Biome = "mossdeep", On = ["loam", "earth-ground"], OneIn = 130, Cap = 3, Crowd = 1 },
        new() { Creature = "plateback", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 2, GroupMost = 3, OneIn = 190, Cap = 4, Crowd = 3 },
        new() { Creature = "mossback", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 1, GroupMost = 2, OneIn = 115, Cap = 4, Crowd = 3 },
        new() { Creature = "scorchback", Biome = "cinderways", On = ["ash", "stone-ground"], OneIn = 260, Cap = 1, Crowd = 1 },
        new() { Creature = "slagback", Biome = "cinderways", On = ["ash", "stone-ground"], OneIn = 110, Cap = 3, Crowd = 1 },
        new() { Creature = "emberback", Biome = "cinderways", On = ["ash", "stone-ground"], GroupLeast = 2, GroupMost = 3, OneIn = 160, Cap = 4, Crowd = 3 },
        new() { Creature = "cinderback", Biome = "cinderways", On = ["ash", "stone-ground"], OneIn = 90, Cap = 3, Crowd = 2 },
        // The slimes (decision 0114), each where its look belongs: the moss slime first and commonest, in the first area and
        // the moss; the puddle rarer, lying in wait in both; embers in the ash; bones in a barrow. The petal slime is of the
        // meadow (below), and comes by day as its animals do. Starting numbers, the owner's to judge by feel.
        new() { Creature = "moss-slime", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 24, After = 120, OneIn = 180, Cap = 2, Crowd = 2 },
        new() { Creature = "moss-slime", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 1, GroupMost = 2, OneIn = 125, Cap = 4, Crowd = 3 },
        new() { Creature = "puddle-slime", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 32, After = 240, OneIn = 280, Cap = 1, Crowd = 1 },
        new() { Creature = "puddle-slime", Biome = "mossdeep", On = ["loam", "earth-ground"], OneIn = 170, Cap = 2, Crowd = 2 },
        new() { Creature = "bone-slime", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, OneIn = 6, Cap = 3, Crowd = 3 },
        new() { Creature = "bone-slime", Biome = "hollows", On = ["stone-ground"], Beyond = 60, After = 300, OneIn = 240, Cap = 1, Crowd = 1 },
        new() { Creature = "ember-slime", Biome = "cinderways", On = ["ash", "stone-ground"], OneIn = 100, Cap = 3, Crowd = 2 },
        // The meadow's animals (decision 0083), the rarest first, since the first line that passes wins. They come
        // wherever a meadow is felt; the fox, the turkey, the fawn, the white rabbit and the little creature of leaves only where
        // the grass under the sky is broad (AtLeast: 500 tiles within the place's breadth), so the first area's glade,
        // some 240 tiles, has rabbits, bluebirds and butterflies alone.
        // Butterflies take the place the motewing had in meadows; motewings keep the groves.
        new() { Creature = "fox", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, AtLeast = 500, OneIn = 60, Cap = 16, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "leaf-creature", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, AtLeast = 500, OneIn = 30, Cap = 16, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "turkey", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, AtLeast = 500, GroupLeast = 1, GroupMost = 2, OneIn = 30, Cap = 16, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "fawn", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, AtLeast = 500, OneIn = 40, Cap = 16, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "white-rabbit", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, AtLeast = 500, OneIn = 40, Cap = 16, Crowd = 3, PlaceMost = 1 },
        new() { Creature = "petal-slime", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 240, AtLeast = 500, OneIn = 70, Cap = 2, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "rabbit", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 14, Cap = 16, Crowd = 3, PlaceMost = 2 },
        new() { Creature = "bluebird", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 9, Cap = 16, Crowd = 4, PlaceMost = 3 },
        new() { Creature = "butterfly", Biome = "meadow", On = ["sky-grass", "sky-dark-grass", "sky-earth"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 6, Cap = 16, Crowd = 5, PlaceMost = 3 },
        // The forest path's (decision 0131): a fawn that drinks, rabbits, birds and butterflies.
        new() { Creature = "fawn", Biome = "forest", On = ["sky-grass", "sky-dark-grass"], Light = SpawnLight.Any, After = 120, OneIn = 14, Cap = 16, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "rabbit", Biome = "forest", On = ["sky-grass", "sky-dark-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 12, Cap = 16, Crowd = 3, PlaceMost = 3 },
        new() { Creature = "bluebird", Biome = "forest", On = ["sky-grass", "sky-dark-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 10, Cap = 16, Crowd = 4, PlaceMost = 3 },
        new() { Creature = "butterfly", Biome = "forest", On = ["sky-grass", "sky-dark-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 6, Cap = 16, Crowd = 5, PlaceMost = 3 },
        // The Blushgrove's (decision 0137): those that live there and are not afraid. No enemy comes of itself.
        new() { Creature = "white-rabbit", Biome = "blushgrove", On = ["grove-grass", "grove-dark-grass"], Light = SpawnLight.Any, After = 120, OneIn = 40, Cap = 16, Crowd = 3, PlaceMost = 1 },
        new() { Creature = "fawn", Biome = "blushgrove", On = ["grove-grass", "grove-dark-grass"], Light = SpawnLight.Any, After = 120, OneIn = 24, Cap = 16, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "rabbit", Biome = "blushgrove", On = ["grove-grass", "grove-dark-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 10, Cap = 16, Crowd = 3, PlaceMost = 4 },
        new() { Creature = "bluebird", Biome = "blushgrove", On = ["grove-grass", "grove-dark-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 10, Cap = 16, Crowd = 4, PlaceMost = 3 },
        new() { Creature = "butterfly", Biome = "blushgrove", On = ["grove-grass", "grove-dark-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 8, Cap = 16, Crowd = 5, PlaceMost = 4 },
        // The silver meadow's and the warm lagoon's (decisions 0175 and 0176): white rabbits in the ash, a fox now and then, pale moths over the flowers; mudhops on the black sand. No enemy comes of itself in either; what lies in the lagoon does not fight.
        new() { Creature = "fox", Biome = "silverlea", On = ["silver-grass"], Light = SpawnLight.Any, After = 120, OneIn = 40, Cap = 16, Crowd = 2, PlaceMost = 1 },
        new() { Creature = "white-rabbit", Biome = "silverlea", On = ["silver-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 8, Cap = 16, Crowd = 3, PlaceMost = 4 },
        new() { Creature = "motewing", Biome = "silverlea", On = ["silver-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 10, Cap = 16, Crowd = 5, PlaceMost = 3 },
        new() { Creature = "motewing", Biome = "warmwater", On = ["black-sand"], Light = SpawnLight.Any, After = 120, OneIn = 14, Cap = 16, Crowd = 4, PlaceMost = 2 },
        new() { Creature = "mudhop", Biome = "warmwater", On = ["black-sand"], Light = SpawnLight.Any, After = 120, OneIn = 4, Cap = 16, Crowd = 2, PlaceMost = 3 },
        new() { Creature = "motewing", Biome = "grove", On = ["sky-petalfall", "sky-grass"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 6, Cap = 16, Crowd = 5, PlaceMost = 5 },
        new() { Creature = "mudhop", Biome = "pond", On = ["silt"], Light = SpawnLight.Any, After = 120, OneIn = 4, Cap = 16, Crowd = 2, PlaceMost = 3 },
        new() { Creature = "mudhop", Biome = "skywell", On = ["sky-silt", "sky-grass"], Light = SpawnLight.Any, After = 120, OneIn = 4, Cap = 16, Crowd = 2, PlaceMost = 3 },
    ];
}
