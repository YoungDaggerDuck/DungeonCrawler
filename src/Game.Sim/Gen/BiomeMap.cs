// Generation's first pass (ChunkGen.cs, decisions 0045 and 0047): the zone and the biome of a tile, from the seed
// and the tables alone. It belongs to the plan, and reads nothing but the place.
//
// A tile within the first zone's radius is in it exactly: the first area is a disc. Past it, the tile is in the
// first zone whose outer edge is beyond it.

using Game.Content;

namespace Game.Gen;

public sealed class BiomeMap
{
    readonly BiomeRules rules;

    public BiomeMap(BiomeRules rules) => this.rules = rules;

    /// <summary>The zone and the biome of a tile.</summary>
    public BiomeAt At(int x, int y)
    {
        long far2 = (long)x * x + (long)y * y;
        int zone = 0;
        while (zone < rules.Zones.Count - 1 && far2 >= Squared(rules.Zones[zone].Outer)) zone++;
        int biome = rules.Zones[zone].Biomes[0];
        return new BiomeAt(zone, biome, biome, 0);
    }

    static long Squared(int radius) => radius == Zone.Endless ? long.MaxValue : (long)radius * radius;
}
