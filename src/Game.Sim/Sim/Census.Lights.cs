// The simulation's light, a yes or no (decision 0061; the census is in Census.cs). A tile is lit when something that
// gives light lies within LightKind.LitShare of its reach, from middle to middle, with no wall on the line between
// them. It reads only the census's lists of lights in the 3 × 3 chunks round the tile, which holds while no light's
// lit reach is a chunk or more (SpawnRules refuses one that is). The light the player carries counts for nothing
// here, and the client's light field is never read: how bright a place looks is the client's; whether it is lit is
// this. The spawn director asks it.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Census
{
    /// <summary>True if a light lit by the tiles shines on a tile: within its lit reach, with no wall between.</summary>
    public bool Lit(int x, int y)
    {
        int cx = Num.FloorDiv(x, Chunk.Size), cy = Num.FloorDiv(y, Chunk.Size);
        for (int j = cy - 1; j <= cy + 1; j++)
            for (int i = cx - 1; i <= cx + 1; i++)
            {
                if (!byChunk.TryGetValue(Key(i, j), out Tally? tally)) continue;
                foreach (int index in tally.Lights)
                {
                    int lx = i * Chunk.Size + index % Chunk.Size, ly = j * Chunk.Size + index / Chunk.Size;
                    LightKind light = Tiles.Of(world.GetTile(TileLayer.Object, lx, ly)).Light!;
                    double reach = light.Reach * LightKind.LitShare;
                    long dx = lx - x, dy = ly - y;
                    if (dx * dx + dy * dy > reach * reach) continue;
                    if (Collision.Clear(world, (lx + 0.5) * World.TS, (ly + 0.5) * World.TS, (x + 0.5) * World.TS, (y + 0.5) * World.TS)) return true;
                }
            }
        return false;
    }
}
