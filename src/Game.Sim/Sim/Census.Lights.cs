// The simulation's light, a yes or no (decision 0061; the census is in Census.cs). A tile whose ground is open to the
// sky is lit by the day, at once (decision 0072). Else a tile is lit when something that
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
    /// <summary>
    /// The light a moth would go to (Flit.cs, decision 0270): within so many tiles of a place, given in art pixels, the nearest for how far it reaches, so that a torch is worth going farther for than a mushroom; and only one that can be seen from there, or it would be at the rock all night.
    /// </summary>
    public (double X, double Y)? LightNear(double x, double y, double tiles)
    {
        int cx0 = Num.FloorDiv(Num.FloorToInt(x / World.TS - tiles), Chunk.Size), cx1 = Num.FloorDiv(Num.FloorToInt(x / World.TS + tiles), Chunk.Size);
        int cy0 = Num.FloorDiv(Num.FloorToInt(y / World.TS - tiles), Chunk.Size), cy1 = Num.FloorDiv(Num.FloorToInt(y / World.TS + tiles), Chunk.Size);
        double least = double.MaxValue, far2 = tiles * World.TS * tiles * World.TS;
        (double X, double Y)? best = null;
        for (int j = cy0; j <= cy1; j++)
            for (int i = cx0; i <= cx1; i++)
            {
                if (!byChunk.TryGetValue(Key(i, j), out Tally? tally)) continue;
                foreach (int index in tally.Lights)
                {
                    int lx = i * Chunk.Size + index % Chunk.Size, ly = j * Chunk.Size + index / Chunk.Size;
                    double mx = (lx + 0.5) * World.TS, my = (ly + 0.5) * World.TS, off = (mx - x) * (mx - x) + (my - y) * (my - y);
                    if (off > far2) continue;
                    double reach = Tiles.Of(world.GetTile(TileLayer.Object, lx, ly)).Light!.Reach, much = off / (reach * reach * reach * reach);
                    if (much >= least || !Collision.Clear(world, x, y, mx, my)) continue;
                    (least, best) = (much, (mx, my));
                }
            }
        return best;
    }

    /// <summary>True if the day or a light lit by the tiles shines on a tile: ground open to the sky, or within a light's lit reach with no wall between.</summary>
    public bool Lit(int x, int y)
    {
        if (Tiles.IsSky[world.GetTile(TileLayer.Ground, x, y)]) return true;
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
