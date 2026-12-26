// What a chunk is built to hold, put in it when it is first made (decisions 0045, 0052 and 0062): first the plan's
// creatures whose tiles are in it, in the plan's own order (the chambers'); then what the structures in it are built to
// hold, the native creature of each one's biome at each of its places for a creature ('C'), structure by structure as
// the plan lists them. These are guardians: they never roam, and stay with their chunk. Generation puts them in as it
// makes the chunk; a chunk brought back is never made, so nothing is put in it twice.
//
// Ordinary creatures are no longer generation's: they come of themselves as the game is played, by the spawn table
// (Game.Sim's Spawning, decision 0062), which closes decision 0049's interim life rules.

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

        // What the structures in it are built to hold: at each of their places for a creature, on open ground with
        // nothing on it, the native creature of the biome the structure was laid in (BiomeRule.Native, one place).
        var held = new HashSet<int>();
        foreach (Laid laid in plan.PlacedIn(chunk.TileX, chunk.TileY, chunk.TileX + Chunk.Size - 1, chunk.TileY + Chunk.Size - 1))
        {
            ushort native = plan.Rules.Biomes[laid.Biome].Native;
            foreach ((int x, int y) in laid.Creatures)
            {
                if (native == 0 || Num.FloorDiv(x, Chunk.Size) != chunk.Cx || Num.FloorDiv(y, Chunk.Size) != chunk.Cy) continue;
                int i = Chunk.Index(x - chunk.TileX, y - chunk.TileY);
                if (ground[i] == 0 || wall[i] != 0 || obj[i] != 0 || !held.Add(i)) continue;
                here.Add(new Spawn(native, x, y));
            }
        }
        return here;
    }
}
