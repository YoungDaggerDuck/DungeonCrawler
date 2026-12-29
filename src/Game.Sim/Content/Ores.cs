// Where there is ore (milestone 26, decision 0187): a line for each rock that has some. Copper is in every land's own rock, and is the first metal anybody works; tin is in rimstone, the band round home and the outermost layer of every mass, and with copper it makes bronze. What lies in slate
// and deeper is the next step's (Tiles.Layers.cs still gives iron by luck).
//
// How often: so that whoever walks through a cave sees some in its walls or on its floor every minute or two, and one vein is a pick's worth (Recipes.Metal.cs). The numbers are measured by OreTests, which prints them.

namespace Game.Content;

public static class Ores
{
    public static readonly OreKind[] All =
    [
        // Home's rock is earth with seams of stone in it: there is less of it to have a vein, so more of it has.
        new() { Rock = "stone-wall", Vein = "stone-copper-wall", VeinOneIn = 2, Floor = "stone-ground", Lump = "copper-lump-stone", LumpsOneIn = 1 },
        new() { Floor = "earth-ground", Lump = "copper-lump-earth", LumpsOneIn = 2 },
        new() { Rock = "mossrock-wall", Vein = "mossrock-copper-wall", VeinOneIn = 4, Floor = "loam", Lump = "copper-lump-moss", LumpsOneIn = 2 },
        new() { Rock = "basalt-wall", Vein = "basalt-copper-wall", VeinOneIn = 4, Floor = "ash", Lump = "copper-lump-basalt", LumpsOneIn = 2 },
        new() { Rock = "rimstone-wall", Vein = "rimstone-tin-wall", VeinOneIn = 5, Least = 3, Most = 7 },
    ];
}
