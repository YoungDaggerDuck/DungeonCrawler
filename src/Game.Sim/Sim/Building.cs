// Placing (engine guide §8.3): putting a tile where the player points. A wall or an object goes on ground that
// has neither and that feet stand on (not over a pit, nor on still water: decision 0071), where nothing stands in the way; what is planted, only on the grounds its line of the growth table
// names (decision 0067). Every change goes through the world's one door.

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
        if (Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y))) return false; // not over a pit, nor on water
        if (world.GetTile(TileLayer.Wall, x, y) != Tiles.None || world.GetTile(TileLayer.Object, x, y) != Tiles.None) return false;
        // Nothing that blocks may be put where a body stands.
        if (kind.Layer == TileLayer.Wall || kind.Blocks)
        {
            if (s.Player.Body.Covers(x, y)) return false;
            foreach (Mob mob in s.Mobs.All)
                if (mob.Body.Covers(x, y)) return false;
        }
        // What is planted goes only on the grounds its line of the growth table names (decision 0067).
        if (s.GrowthRules.For(kind.Id) is { On.Length: > 0 } line && Array.IndexOf(line.On, world.GetTile(TileLayer.Ground, x, y)) < 0) return false;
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
