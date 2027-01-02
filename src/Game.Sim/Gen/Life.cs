// What a chunk is built to hold, put in it when it is first made (decisions 0045, 0052 and 0062): first the plan's
// creatures whose tiles are in it, in the plan's own order (the chambers'); then what the structures in it are built to
// hold, the native creature of each one's biome at each of its places for a creature ('C'), structure by structure as
// the plan lists them. These are guardians: they never roam, and stay with their chunk. Generation puts them in as it
// makes the chunk; a chunk brought back is never made, so nothing is put in it twice.
//
// Ordinary creatures are no longer generation's: they come of themselves as the game is played, by the spawn table
// (Game.Sim's Spawning, decision 0062), which closes decision 0049's interim life rules. What lives in the hollows of
// the masses of harder rock, and in some of the far lands' places, is named by their own letters (StructureLetter.Life, decision 0181): it is there from the first, as the guardians are.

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
            // And whoever its own letters name (StructureLetter.Life): a fold has sheep in it.
            foreach ((int x, int y, ushort kind) in laid.Lives)
            {
                if (Num.FloorDiv(x, Chunk.Size) != chunk.Cx || Num.FloorDiv(y, Chunk.Size) != chunk.Cy) continue;
                int i = Chunk.Index(x - chunk.TileX, y - chunk.TileY);
                if (ground[i] != 0 && wall[i] == 0 && obj[i] == 0 && held.Add(i)) here.Add(new Spawn(kind, x, y));
            }
        }
        // And in the hollows of its masses of harder rock (decision 0181), where a tile is as that hollow laid it.
        if (plan.Masses is { } masses)
            foreach (MassHollow hollow in masses.HollowsIn(chunk.TileX, chunk.TileY, chunk.TileX + Chunk.Size - 1, chunk.TileY + Chunk.Size - 1))
                foreach ((int x, int y, ushort kind) in hollow.Laid(plan).Lives)
                {
                    if (Num.FloorDiv(x, Chunk.Size) != chunk.Cx || Num.FloorDiv(y, Chunk.Size) != chunk.Cy) continue;
                    int i = Chunk.Index(x - chunk.TileX, y - chunk.TileY);
                    if (ground[i] != 0 && wall[i] == 0 && obj[i] == 0 && held.Add(i)) here.Add(new Spawn(Masses.Living(plan, kind, x, y), x, y));
                }
        // And a chest with legs, where one stands (decision 0212): it is there before anybody looks.
        if (plan.Caches is { } caches)
            for (int sy = Num.FloorDiv(chunk.TileY, Caches.Across); sy <= Num.FloorDiv(chunk.TileY + Chunk.Size - 1, Caches.Across); sy++)
                for (int sx = Num.FloorDiv(chunk.TileX, Caches.Across); sx <= Num.FloorDiv(chunk.TileX + Chunk.Size - 1, Caches.Across); sx++)
                    if (caches.In(sx, sy) is { Runs: true } runs && Num.FloorDiv(runs.X, Chunk.Size) == chunk.Cx && Num.FloorDiv(runs.Y, Chunk.Size) == chunk.Cy) here.Add(new Spawn(Creatures.LeggedChest, runs.X, runs.Y));
        return here;
    }
}
