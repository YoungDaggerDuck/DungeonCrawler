// Where wraiths, ghosts and dragons of stone come of themselves (decision 0274; Spawns.cs is the hub). The numbers are starting numbers, by feel. Rarer ones stand first, since the first line that passes wins.
//
// A wraith is in the dark of either land, seldom, and never two; ghosts are where somebody is buried, which so far is a barrow, and go astray from there; a dragon of stone sits where somebody once built, and in the harder rock, which is its own. (The cemetery, the village nobody lives in and the snow are to have more of them.)

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Haunts() =>
    [
        .. new[] { ("mossdeep", new[] { "loam", "earth-ground" }, "wraith-moth"), ("cinderways", ["ash", "stone-ground"], "wraith-flame") }.SelectMany(static land => new SpawnRule[]
        {
            new() { Creature = "gleaner", Biome = land.Item1, On = land.Item2, After = 900, OneIn = 2400, Cap = 1, Crowd = 1 },
            new() { Creature = "sleepwalker", Biome = land.Item1, On = land.Item2, After = 300, OneIn = 1500, Cap = 1, Crowd = 1 },
            new() { Creature = "wraith", Biome = land.Item1, On = land.Item2, After = 480, OneIn = 1300, Cap = 1, Crowd = 1 },
            new() { Creature = land.Item3, Biome = land.Item1, On = land.Item2, After = 360, OneIn = 1000, Cap = 1, Crowd = 1 },
            new() { Creature = "ghost", Biome = land.Item1, On = land.Item2, After = 300, OneIn = 1100, Cap = 1, Crowd = 1 },
            new() { Creature = "gargoyle", Biome = land.Item1, On = land.Item2, After = 360, OneIn = 1200, Cap = 1, Crowd = 1 },
        }),
        // In a barrow: those who belong there.
        new() { Creature = "gravedigger", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, After = 120, OneIn = 40, Cap = 1, Crowd = 2 },
        new() { Creature = "grey-lady", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, After = 120, OneIn = 34, Cap = 1, Crowd = 2 },
        new() { Creature = "little-ghost", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, After = 120, OneIn = 30, Cap = 1, Crowd = 2 },
        new() { Creature = "ghost", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 20, Cap = 2, Crowd = 2 },
        // In the temple, and in the harder rock: statues.
        new() { Creature = "gargoyle-roof", Biome = "temple", On = ["old-paving"], Light = SpawnLight.Any, After = 240, OneIn = 60, Cap = 1, Crowd = 1, PlaceMost = 1 },
        new() { Creature = "gargoyle", Biome = "temple", On = ["old-paving"], Light = SpawnLight.Any, After = 240, OneIn = 44, Cap = 2, Crowd = 1, PlaceMost = 2 },
        new() { Creature = "gargoyle-roof", Biome = "slate-hollows", On = ["slate-ground"], After = 240, OneIn = 150, Cap = 1, Crowd = 1 },
        new() { Creature = "gargoyle", Biome = "deeprock-hollows", On = ["deeprock-ground"], After = 240, OneIn = 120, Cap = 1, Crowd = 1 },
        // (His land is the snow; but there are halls as white as he is, and as cold.)
        new() { Creature = "wraith-snow", Biome = "white-marble", On = ["white-marble-ground", "sky-white-marble"], Light = SpawnLight.Any, After = 240, OneIn = 190, Cap = 1, Crowd = 1 },
        new() { Creature = "gargoyle", Biome = "navy-marble", On = ["navy-marble-ground", "sky-navy-marble"], Light = SpawnLight.Any, After = 240, OneIn = 110, Cap = 1, Crowd = 1 },
        new() { Creature = "wraith", Biome = "slate-hollows", On = ["slate-ground"], After = 240, OneIn = 160, Cap = 1, Crowd = 1 },
    ];
}
