// Where the rest of the dead, the eyes and the living pots come of themselves (decision 0265; Spawns.cs is the hub). The numbers are starting numbers, by feel. Rarer ones stand first, since the first line that passes wins.
//
// An eye is in every cave past the first; a pot wherever it is dark and somebody once lived, which is to say anywhere; the drowned and the crab in the shallows and on the sand; a mummy where there is sandstone and in the temple; the keeper of the lantern with the dead about it, rarely; and the old miner hardly ever.

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Graves() =>
    [
        .. new[] { ("mossdeep", new[] { "loam", "earth-ground" }, "peeper-moss"), ("cinderways", ["ash", "stone-ground"], "peeper-cinder") }.SelectMany(static land => new SpawnRule[]
        {
            new() { Creature = "dead-miner", Biome = land.Item1, On = land.Item2, After = 900, OneIn = 2600, Cap = 1, Crowd = 1 },
            new() { Creature = "vase", Biome = land.Item1, On = land.Item2, After = 300, OneIn = 1100, Cap = 1, Crowd = 3 },
            new() { Creature = "lantern-keeper", Biome = land.Item1, On = land.Item2, With = "rattler", WithLeast = 2, WithMost = 3, After = 720, OneIn = 900, Cap = 1, Crowd = 1 },
            new() { Creature = "pile", Biome = land.Item1, On = land.Item2, After = 240, OneIn = 700, Cap = 1, Crowd = 2 },
            new() { Creature = "flowerpot", Biome = land.Item1, On = land.Item2, After = 180, OneIn = 620, Cap = 1, Crowd = 3 },
            new() { Creature = "crockling", Biome = land.Item1, On = land.Item2, GroupLeast = 1, GroupMost = 2, After = 120, OneIn = 380, Cap = 2, Crowd = 3 },
            new() { Creature = land.Item3, Biome = land.Item1, On = land.Item2, GroupLeast = 1, GroupMost = 2, After = 150, OneIn = 240, Cap = 3, Crowd = 2 },
        }),
        // Round home.
        new() { Creature = "crockling", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 30, After = 240, OneIn = 420, Cap = 1, Crowd = 2 },
        new() { Creature = "peeper", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 44, After = 360, OneIn = 320, Cap = 1, Crowd = 1 },
        // In the harder rock.
        new() { Creature = "dead-miner", Biome = "slate-hollows", On = ["slate-ground"], After = 600, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "peeper", Biome = "slate-hollows", On = ["slate-ground"], After = 120, OneIn = 60, Cap = 2, Crowd = 2 },
        new() { Creature = "peeper", Biome = "deeprock-hollows", On = ["deeprock-ground"], After = 120, OneIn = 60, Cap = 2, Crowd = 2 },
        new() { Creature = "crockling", Biome = "slate-hollows", On = ["slate-ground"], After = 120, OneIn = 90, Cap = 2, Crowd = 3 },
        // Down an old mine; where there is sandstone; and in the temple.
        .. new[] { "mossdeep", "cinderways" }.Select(static land => new SpawnRule { Creature = "dead-miner", Biome = land, Structure = "old-mine", On = ["earth-ground"], Light = SpawnLight.Any, After = 300, OneIn = 60, Cap = 1, Crowd = 1 }),
        new() { Creature = "shroud", Biome = "skywell", On = ["sky-silt", "sky-sandstone"], Light = SpawnLight.Any, After = 240, OneIn = 90, Cap = 2, Crowd = 2, PlaceMost = 2 },
        new() { Creature = "shroud", Biome = "temple", On = ["old-paving"], Light = SpawnLight.Any, After = 180, GroupLeast = 1, GroupMost = 2, OneIn = 26, Cap = 2, Crowd = 2, PlaceMost = 2 },
        // By the sea.
        new() { Creature = "drowned", Biome = "shallows", On = ["sea-shallows"], Light = SpawnLight.Any, After = 240, GroupLeast = 1, GroupMost = 2, OneIn = 150, Cap = 3, Crowd = 2 },
        new() { Creature = "crab-jar", Biome = "strand", On = ["shore-sand"], Light = SpawnLight.Any, After = 120, OneIn = 200, Cap = 2, Crowd = 2 },
    ];
}
