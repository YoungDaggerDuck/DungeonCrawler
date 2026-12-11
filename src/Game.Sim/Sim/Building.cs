// Placing (engine guide §8.3): putting a tile where the player points. A wall or an object goes on ground that
// has neither, where nothing stands in the way. Every change goes through the world's one door.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Building(GameSession s)
{
    /// <summary>True if a tile of this kind may be put at a place now.</summary>
    public bool CanPlace(TileKind kind, int x, int y)
    {
        World world = s.World;
        if (world.ChunkAt(x, y) == null) return false;
        if (world.GetTile(TileLayer.Ground, x, y) == Tiles.None) return false; // not over a pit
        if (world.GetTile(TileLayer.Wall, x, y) != Tiles.None || world.GetTile(TileLayer.Object, x, y) != Tiles.None) return false;
        // Nothing that blocks may be put where a body stands.
        if (kind.Layer == TileLayer.Wall || kind.Blocks)
        {
            if (s.Player.Body.Covers(x, y)) return false;
            foreach (Mob mob in s.Mobs.All)
                if (mob.Body.Covers(x, y)) return false;
        }
        return kind.Layer is TileLayer.Wall or TileLayer.Object;
    }

    /// <summary>Puts a tile at a place if it may be put there. It gives back whether it was.</summary>
    public bool Place(TileKind kind, int x, int y)
    {
        if (!CanPlace(kind, x, y)) return false;
        s.World.SetTile(kind.Layer, x, y, kind.Id);
        s.Sounds.At(TileSounds.Of(kind).Place, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        return true;
    }
}
