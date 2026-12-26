// The table of biomes (decision 0046). A new biome is a line here, naming its zone, rock, grounds and rules by
// string, and a look for any new tile it names; no code round it changes. A test checks that every name is
// answered.
//
// The first biome, the clay hollows of the first area, holds version 3's numbers as they were (decision 0037),
// with the salts version 3 drew with. Past it, a band of rimstone, which no pick yet made breaks (0037); then
// the ring's two biomes, and the great wall. The names, numbers and looks are the owner's to judge by feel; the
// rules a biome gives no salt draw with the hash of their role names.

namespace Game.Content;

public static class Biomes
{
    public static readonly BiomeKind[] All =
    [
        new()
        {
            Name = "hollows", Title = "Clay Hollows", Zone = "centre",
            Wall = "earth-wall", SeamWall = "stone-wall", Seam = new NoiseRule(17, 2, 0.61) { Salt = 0x570E },
            Ground = "earth-ground", PatchGround = "stone-ground", Patch = new NoiseRule(13, 2, 0.64) { Salt = 0x51A7 },
            Open = new NoiseRule(11, 3, 0.36) { Salt = 0xCA7E },
            Pits = new NoiseRule(6, 2, 0.74) { Salt = 0x9175 },
            Loose =
            [
                // Roots grow out of earth walls onto the earth floor beside them; stones lie at the foot of stone
                // walls, and here and there on open floor away from any wall.
                new() { Object = "roots", Ground = "earth-ground", Where = LooseWhere.Beside, Beside = "earth-wall", OneIn = 9, Salt = 0x2007 },
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "stone-wall", OneIn = 4, Salt = 0x570B },
                new() { Object = "loose-stones", Where = LooseWhere.AwayFromWalls, OneIn = 30, Salt = 0x51A8 },
            ],
        },
        new() { Name = "rimstone", Title = "Rimstone", Zone = "rimstone", Wall = "rimstone-wall", Ground = "rimstone-ground" },
        // The ring, in four sectors, two of each. Mossdeep: wide caverns of mossrock over loam, with seams of
        // stone and patches of earth.
        new()
        {
            Name = "mossdeep", Title = "Mossdeep", Zone = "ring",
            Wall = "mossrock-wall", SeamWall = "stone-wall", Seam = new NoiseRule(19, 2, 0.64),
            Ground = "loam", PatchGround = "earth-ground", Patch = new NoiseRule(14, 2, 0.66),
            Open = new NoiseRule(16, 2, 0.47),
            Pits = new NoiseRule(7, 2, 0.8),
            Loose =
            [
                // Its light: glowcaps at the foot of mossrock, and now and then out on the loam. Then roots, and
                // stones at the foot of its seams.
                new() { Object = "glowcap", Ground = "loam", Where = LooseWhere.Beside, Beside = "mossrock-wall", OneIn = 8 },
                new() { Object = "glowcap", Ground = "loam", Where = LooseWhere.AwayFromWalls, OneIn = 90 },
                new() { Object = "roots", Ground = "loam", Where = LooseWhere.Beside, Beside = "mossrock-wall", OneIn = 25 },
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "stone-wall", OneIn = 4 },
            ],
            Life = [new() { Creature = "mossback", OneIn = 500 }],
            Hollows = new() { Count = 3, Smallest = 4, Largest = 7 },
        },
        // Cinderways: narrow winding ways through basalt over ash, with seams of stone, patches of slate, and
        // more pits.
        new()
        {
            Name = "cinderways", Title = "Cinderways", Zone = "ring",
            Wall = "basalt-wall", SeamWall = "stone-wall", Seam = new NoiseRule(15, 2, 0.66),
            Ground = "ash", PatchGround = "stone-ground", Patch = new NoiseRule(12, 2, 0.66),
            Open = new NoiseRule(20, 2, 0.12) { Ridged = true },
            Pits = new NoiseRule(5, 2, 0.72),
            // The dark biome: nothing it lays glows. Stones at the foot of its walls and seams.
            Loose =
            [
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "basalt-wall", OneIn = 6 },
                new() { Object = "loose-stones", Where = LooseWhere.Beside, Beside = "stone-wall", OneIn = 4 },
            ],
            Life = [new() { Creature = "cinderback", OneIn = 350 }],
            Hollows = new() { Count = 2, Smallest = 3, Largest = 5, PatchOneIn = 3 },
        },
        // The great wall: deeprock without end, which nothing digs. The world's content ends at it, for now.
        new() { Name = "great-wall", Title = "The Great Wall", Zone = "great-wall", Wall = "deeprock-wall", Ground = "rimstone-ground" },
    ];

    static readonly Dictionary<string, BiomeKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The biome with this name, or nothing if there is none.</summary>
    public static BiomeKind? Named(string name) => byName.GetValueOrDefault(name);
}
