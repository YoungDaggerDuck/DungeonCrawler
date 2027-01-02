// Where there is ore (milestones 26 and 27, decisions 0187 and 0203): a line for each ore a rock has. Copper is in every land's own rock, and is the first metal anybody works; tin is in rimstone, the band round home and the outermost layer of every mass, and with copper it
// is bronze; beside it, in black seams, is coal, which every fire past bronze wants. One layer farther in, in slate, are iron and, much rarer, lodestone; and in the deeprock at the heart of a mass the gems, one of the seven to a neighbourhood, and two or three to a heart.
//
// How often: so that whoever walks through a cave sees some in its walls or on its floor every minute or two, and one vein is a pick's worth (Recipes.Metal.cs). In the layers, which are dug into, it is oftener: every ten steps or so. The numbers are measured by OreTests, which prints
// them. Two ores of one rock are asked after in the order they stand here.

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
        new() { Rock = "rimstone-wall", Vein = "rimstone-coal-wall", VeinOneIn = 5, Least = 4, Most = 9 },
        new() { Rock = "slate-wall", Vein = "slate-iron-wall", VeinOneIn = 4, Least = 4, Most = 8 },
        new() { Rock = "slate-wall", Vein = "slate-lodestone-wall", VeinOneIn = 12, Least = 2, Most = 4 },
        new() { Rock = "deeprock-wall", Vein = "deeprock-" + Gems.Names[0] + "-wall", OrElse = [.. Gems.Names[1..].Select(gem => $"deeprock-{gem}-wall")], VeinOneIn = 2, Least = 3, Most = 6 },
    ];

    static readonly bool[] ores = [.. Items.All.Select(static i => i.Name.EndsWith("-ore", StringComparison.Ordinal))];

    /// <summary>True for a lump of ore in the bag, of any metal.</summary>
    public static bool IsOre(ItemKind item) => ores[item.Id];
}
