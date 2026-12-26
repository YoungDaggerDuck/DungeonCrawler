// Where the world's large places lie, those with a life of their own (the Blushgrove, Amberhollow): each is looked for long before anything of it can be seen (Rings.Ready). It is known from where the plan laid it, and not by a tile
// of its own, for the chunk that holds the tile may be made when the place's near edge has been in sight for a while: such a place was empty until the player stood in it (decision 0151). In a world laid by hand, which has no plan,
// it is found by a tile that only it has.

using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public static class PlaceFinder
{
    /// <summary>
    /// The north-west corner, in tiles, of the place of a structure's name whose rectangle is no more than Rings.Ready tiles from the player; nothing if there is none. `mark`, and `marked` in it, are an object only it has and where
    /// that stands.
    /// </summary>
    public static (int X, int Y)? Near(GameSession s, string structure, int wide, int high, ushort mark, (int X, int Y) marked)
    {
        Body body = s.Player.Body;
        if (s.Generation.Plan is { } plan && plan.Structures.IndexOf(structure) is >= 0 and int kind)
        {
            IReadOnlyList<Laid> all = plan.Landmarks.Everywhere();
            for (int k = 0; k < all.Count; k++)
                if (all[k].Kind == kind && Rings.Within(body, all[k].X, all[k].Y, all[k].Width, all[k].Height, Rings.Ready)) return (all[k].X, all[k].Y);
        }
        if (s.TickNo % 10 != 0) return null;
        (int cx, int cy) = Keeping.ChunkOf(body.X, body.Y);
        for (int j = -Keeping.Active; j <= Keeping.Active; j++)
            for (int i = -Keeping.Active; i <= Keeping.Active; i++)
            {
                if (s.Census.Count(cx + i, cy + j, mark) == 0 || s.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                int at = Array.IndexOf(chunk.Tiles(TileLayer.Object), mark), x = chunk.TileX + at % Chunk.Size - marked.X, y = chunk.TileY + at / Chunk.Size - marked.Y;
                if (Rings.Within(body, x, y, wide, high, Rings.Ready)) return (x, y);
            }
        return null;
    }
}
