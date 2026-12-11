// What lives in a chunk when it is first made (ChunkGen.Life, decision 0045): the plan's creatures whose tiles
// are in it, in the plan's own order. Generation puts them in as it makes the chunk; a chunk brought back is
// never made, so nothing is put in it twice.

using Engine;
using Game.Worlds;

namespace Game.Gen;

public static class Life
{
    /// <summary>The creatures put in a chunk when it is first made, in the order they are put there.</summary>
    public static List<Spawn> In(Plan plan, int cx, int cy)
    {
        var here = new List<Spawn>();
        foreach (Spawn spawn in plan.Spawns)
            if (Num.FloorDiv(spawn.X, Chunk.Size) == cx && Num.FloorDiv(spawn.Y, Chunk.Size) == cy) here.Add(spawn);
        return here;
    }
}
