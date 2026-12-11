// What lives in a chunk when it is first made (decisions 0045 and 0049): first the plan's creatures whose tiles
// are in it, in the plan's own order; then what its biomes' life rules put on its open ground, tile by tile in
// reading order, the first rule of a tile's biome whose roll passes winning. A roll is an integer hash of the
// place with the rule's salt, so the same chunk made twice gets the same creatures. Generation puts them in as
// it makes the chunk; a chunk brought back is never made, so nothing is put in it twice.
//
// The biomes' life rules are interim (decision 0049): milestone 14's spawn director takes over ordinary creatures,
// at random by biome and by what is round a place, and this keeps only what a place is built to hold. They are
// not to be extended before then.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Gen;

public static class Life
{
    /// <summary>The creatures put in a chunk when it is first made, in the order they are put there.</summary>
    public static List<Spawn> In(Plan plan, Chunk chunk)
    {
        var here = new List<Spawn>();
        foreach (Spawn spawn in plan.Spawns)
            if (Num.FloorDiv(spawn.X, Chunk.Size) == chunk.Cx && Num.FloorDiv(spawn.Y, Chunk.Size) == chunk.Cy) here.Add(spawn);
        ushort[] ground = chunk.Tiles(TileLayer.Ground), wall = chunk.Tiles(TileLayer.Wall), obj = chunk.Tiles(TileLayer.Object);
        for (int i = 0; i < Chunk.Area; i++)
        {
            // Open ground with nothing on it: where a creature can stand.
            if (ground[i] == 0 || wall[i] != 0 || obj[i] != 0) continue;
            int x = chunk.TileX + i % Chunk.Size, y = chunk.TileY + i / Chunk.Size;
            foreach (Living rule in plan.Rules.Biomes[plan.Map.At(x, y).Biome].Life)
            {
                if (Hash.Below(x, y, plan.Seed ^ rule.Salt, rule.OneIn) != 0) continue;
                here.Add(new Spawn(rule.Creature, x, y));
                break;
            }
        }
        return here;
    }
}
