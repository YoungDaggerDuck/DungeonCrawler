// Where insects and small animals come of themselves (decision 0270; Spawns.cs is the hub): their own round and purse (Spawning.Small.cs). The rarer ones of a place stand before the common ones, since the first line that passes wins. Golden ones have no line: now and then one comes in the place of its plain kin.

namespace Game.Content;

public static partial class Spawns
{
    static SpawnRule[] Small()
    {
        string[] grass = ["sky-grass", "sky-dark-grass", "sky-earth"], woods = ["sky-grass", "sky-dark-grass"], petals = ["sky-grass", "sky-petalfall"], grove = ["grove-grass", "grove-dark-grass"];
        // Under the sky, in a place that has so many of them at the most; and under the roof, where it is dark.
        SpawnRule At(string creature, string place, string[] on, int oneIn, int most, int least = 1, int together = 1) => new() { Creature = creature, Biome = place, On = on, Light = SpawnLight.Any, After = 120, GroupLeast = least, GroupMost = together, OneIn = oneIn, Cap = most + 2, Crowd = 9, PlaceMost = most };
        SpawnRule In(string creature, string land, string[] on, int oneIn, int cap, int least = 1, int together = 1, SpawnLight light = SpawnLight.Dark) => new() { Creature = creature, Biome = land, On = on, Light = light, After = 120, GroupLeast = least, GroupMost = together, OneIn = oneIn, Cap = cap, Crowd = 12 };
        SpawnRule Ducks(string place, string water) => At("duck", place, [water], 4, 1) with { With = "duckling", WithLeast = 2, WithMost = 4, Last = "drake", Cap = 2 };
        return
        [
            // A meadow, and the forest path: ducks on the pool, and what lives in the grass and on the flowers.
            Ducks("meadow", "pool-water"), At("hedgehog", "meadow", grass, 30, 1), At("dragonfly", "meadow", ["pool-water"], 5, 3), At("pond-skater", "meadow", ["pool-water"], 5, 4, 1, 2), At("butterfly-blue", "meadow", grass, 12, 2), At("ladybird", "meadow", grass, 12, 3), At("grasshopper", "meadow", grass, 7, 4, 1, 2),
            At("hedgehog", "forest", woods, 20, 1), At("dragonfly-blue", "forest", ["brook-water"], 5, 3), At("pond-skater", "forest", ["brook-water"], 6, 2), At("butterfly-blue", "forest", woods, 8, 3), At("ladybird", "forest", woods, 10, 3), At("grasshopper", "forest", woods, 10, 2), At("glowworm", "forest", woods, 14, 2),
            // Under the pink trees.
            At("butterfly-rose", "grove", petals, 5, 4, 1, 2), At("ladybird", "grove", petals, 12, 2), At("butterfly-rose", "blushgrove", grove, 6, 4, 1, 2), At("dragonfly-red", "blushgrove", ["grove-water"], 8, 2),
            // The silver grass.
            At("butterfly-moon", "silverlea", ["silver-grass"], 5, 5, 1, 2),
            // A pond in the moss, and the spring of an oasis.
            Ducks("pond", "still-water"), At("dragonfly", "pond", ["still-water"], 4, 3), At("pond-skater", "pond", ["still-water"], 4, 4, 1, 2), At("newt", "pond", ["silt"], 4, 3, 1, 2), At("dragonfly-red", "skywell", ["spring-water"], 4, 3), At("scorpling", "skywell", ["sky-silt"], 6, 3, 1, 2),
            // The beach: whoever has found a house.
            In("hermit-crab-helmet", "strand", ["shore-sand"], 44, 2, light: SpawnLight.Any), In("hermit-crab-skull", "strand", ["shore-sand"], 38, 2, light: SpawnLight.Any), In("hermit-crab-cup", "strand", ["shore-sand"], 30, 2, light: SpawnLight.Any), In("hermit-crab", "strand", ["shore-sand"], 14, 4, 1, 2, SpawnLight.Any),
            // "See one, and something is near."
            new() { Creature = "mouse", Biome = "", Light = SpawnLight.Any, After = 120, OneIn = 2, Cap = 3, Crowd = 12, ByAChest = true },
            // Under the roof. A moth anywhere, since it will find the light; and the one of the graves in a barrow alone.
            In("skull-moth", "mossdeep", ["stone-ground"], 3, 4, 1, 2, SpawnLight.Any) with { Structure = "barrow" },
            In("lamp-moth", "hollows", ["earth-ground", "stone-ground"], 16, 4, 1, 2), In("lamp-moth", "mossdeep", ["loam", "earth-ground", "stone-ground"], 30, 4, 1, 2), In("lamp-moth", "slate-hollows", ["slate-ground"], 14, 3), In("lamp-moth", "cinderways", ["ash", "stone-ground"], 44, 2),
            // Fireflies, a dozen of them together; and the same with a coal for a tail.
            In("firefly", "mossdeep", ["loam", "silt"], 30, 12, 5, 8), In("firefly", "hollows", ["earth-ground", "grass"], 56, 8, 4, 7), In("emberfly", "cinderways", ["ash", "column-ground"], 26, 9, 3, 6),
            In("butterfly-ash", "cinderways", ["ash"], 24, 3, 1, 2, SpawnLight.Any),
            In("glowworm", "mossdeep", ["loam"], 12, 5, 1, 2) with { Beside = "mossrock-wall" }, In("glowworm", "hollows", ["earth-ground"], 26, 2),
            In("cave-cricket", "hollows", ["earth-ground", "stone-ground"], 18, 3), In("cave-cricket", "mossdeep", ["loam", "earth-ground", "stone-ground"], 26, 4), In("cave-cricket", "slate-hollows", ["slate-ground"], 14, 3), In("cave-cricket", "cinderways", ["ash", "stone-ground"], 30, 3),
            In("roller", "slate-hollows", ["slate-ground"], 8, 4, 1, 2), In("roller", "deeprock-hollows", ["deeprock-ground"], 12, 3), In("roller", "hollows", ["stone-ground"], 24, 2), In("roller", "cinderways", ["stone-ground", "column-ground"], 30, 2),
        ];
    }
}
