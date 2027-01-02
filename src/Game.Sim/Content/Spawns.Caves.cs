// Where the small bats and the dead come of themselves (decision 0256; Spawns.cs is the hub, whose lines follow these; the owner, 31 December 2026: "we need more "regular" enemies, in my play test 90% of what I met was slimes and beetles"). The numbers are starting numbers, the owner's to judge by feel.
//
// Everywhere there are more of them the farther from home: the first caves have bats soon, a rattler after a few minutes, and the others only toward their edge. The one that calls up the fallen is rare, and never alone.

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Caves() =>
    [
        // Mossdeep and the Cinderways.
        .. new[] { ("mossdeep", new[] { "loam", "earth-ground" }), ("cinderways", ["ash", "stone-ground"]) }.SelectMany(static land => new SpawnRule[]
        {
            new() { Creature = "hexbones", Biome = land.Item1, On = land.Item2, With = "rattler", WithLeast = 1, WithMost = 2, After = 600, OneIn = 560, Cap = 1, Crowd = 1 },
            new() { Creature = "old-guard", Biome = land.Item1, On = land.Item2, After = 240, OneIn = 340, Cap = 1, Crowd = 2 },
            new() { Creature = "candlebones", Biome = land.Item1, On = land.Item2, After = 240, OneIn = 340, Cap = 1, Crowd = 2 },
            new() { Creature = "bone-archer", Biome = land.Item1, On = land.Item2, With = "rattler", After = 240, OneIn = 300, Cap = 1, Crowd = 2 },
            new() { Creature = "rattler", Biome = land.Item1, On = land.Item2, GroupLeast = 1, GroupMost = 2, After = 120, OneIn = 150, Cap = 4, Crowd = 3 },
        }),
        new() { Creature = "bat-leaf", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 1, GroupMost = 2, OneIn = 150, Cap = 4, Crowd = 3 },
        new() { Creature = "bat-cave", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 2, GroupMost = 3, OneIn = 130, Cap = 5, Crowd = 3 },
        new() { Creature = "bat-cinder", Biome = "cinderways", On = ["ash", "stone-ground"], GroupLeast = 2, GroupMost = 3, OneIn = 100, Cap = 5, Crowd = 3 },
        // Round home.
        new() { Creature = "candlebones", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 62, After = 480, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "bone-archer", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 66, After = 480, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "rattler", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 40, After = 240, OneIn = 150, Cap = 2, Crowd = 2 },
        new() { Creature = "bat-cave", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 28, After = 150, GroupLeast = 1, GroupMost = 3, OneIn = 120, Cap = 4, Crowd = 2 },
        // In the harder rock: what hangs under its roof.
        new() { Creature = "bat-slate", Biome = "slate-hollows", On = ["slate-ground"], After = 120, OneIn = 26, Cap = 2, Crowd = 2 },
        new() { Creature = "bat-slate", Biome = "deeprock-hollows", On = ["deeprock-ground"], After = 120, OneIn = 34, Cap = 2, Crowd = 2 },
        // Where there have always been some: in a barrow, and down an old mine.
        new() { Creature = "old-guard", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, OneIn = 16, Cap = 1, Crowd = 3 },
        new() { Creature = "rattler", Biome = "mossdeep", Structure = "barrow", On = ["stone-ground"], Light = SpawnLight.Any, OneIn = 9, Cap = 3, Crowd = 3 },
        .. new[] { "mossdeep", "cinderways" }.Select(static land => new SpawnRule { Creature = "candlebones", Biome = land, Structure = "old-mine", On = ["earth-ground"], Light = SpawnLight.Any, OneIn = 14, Cap = 2, Crowd = 2 }),
    ];
}
