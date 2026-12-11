// The table of biomes (decision 0046). A new biome is a line here, naming its zone, rock, grounds and rules by
// string, and a look for any new tile it names; no code round it changes. A test checks that every name is
// answered.
//
// The first biome, the clay hollows of the first area, holds version 3's numbers as they were (decision 0037),
// with the salts version 3 drew with. Past it, rimstone, which no pick yet made breaks (0037).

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
    ];

    static readonly Dictionary<string, BiomeKind> byName = All.ToDictionary(k => k.Name);

    /// <summary>The biome with this name, or nothing if there is none.</summary>
    public static BiomeKind? Named(string name) => byName.GetValueOrDefault(name);
}
