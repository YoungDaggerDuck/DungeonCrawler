// Where goblins come of themselves (decision 0257; Spawns.cs is the hub): in small bands, everywhere there is a roof over them and on the shore, dressed for where it is. The numbers are starting numbers, the owner's to judge by feel. Their chiefs come nowhere of themselves: they sit in their camps.

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Goblins() =>
    [
        // Mossdeep: a runt that has others not far off; a witch behind two of them; a brute; an archer with one before it; and two or three together.
        new() { Creature = "goblin-witch", Biome = "mossdeep", On = ["loam", "earth-ground"], With = "goblin", WithLeast = 1, WithMost = 2, After = 420, OneIn = 520, Cap = 1, Crowd = 1 },
        new() { Creature = "goblin-brute", Biome = "mossdeep", On = ["loam", "earth-ground"], With = "goblin", WithLeast = 1, WithMost = 1, After = 300, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "goblin-runt", Biome = "mossdeep", On = ["loam", "earth-ground"], With = "goblin", WithLeast = 1, WithMost = 2, After = 240, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "goblin-archer", Biome = "mossdeep", On = ["loam", "earth-ground"], With = "goblin", WithLeast = 1, WithMost = 1, After = 180, OneIn = 260, Cap = 2, Crowd = 1 },
        new() { Creature = "goblin", Biome = "mossdeep", On = ["loam", "earth-ground"], GroupLeast = 1, GroupMost = 3, After = 90, OneIn = 170, Cap = 5, Crowd = 3 },
        // The Cinderways: those of the ash, with a brute now and then.
        new() { Creature = "goblin-brute", Biome = "cinderways", On = ["ash", "stone-ground"], With = "soot-goblin", WithLeast = 1, WithMost = 1, After = 300, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "soot-goblin", Biome = "cinderways", On = ["ash", "stone-ground"], GroupLeast = 1, GroupMost = 2, After = 90, OneIn = 130, Cap = 4, Crowd = 3 },
        // Round home one, and one more; later on.
        new() { Creature = "goblin-archer", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 58, After = 480, OneIn = 420, Cap = 1, Crowd = 1 },
        new() { Creature = "goblin", Biome = "hollows", On = ["earth-ground", "stone-ground"], Beyond = 34, After = 210, GroupLeast = 1, GroupMost = 2, OneIn = 170, Cap = 2, Crowd = 2 },
        // In the harder rock, after what is in it.
        new() { Creature = "mine-goblin", Biome = "slate-hollows", On = ["slate-ground"], After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 40, Cap = 3, Crowd = 2 },
        new() { Creature = "mine-goblin", Biome = "deeprock-hollows", On = ["deeprock-ground"], After = 120, GroupLeast = 1, GroupMost = 2, OneIn = 40, Cap = 3, Crowd = 2 },
        // On the shore, now and then.
        new() { Creature = "shore-goblin", Biome = "strand", On = ["shore-sand"], Light = SpawnLight.Any, After = 240, GroupLeast = 1, GroupMost = 2, OneIn = 260, Cap = 2, Crowd = 2 },
    ];
}
