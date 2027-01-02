// Placing (engine guide §8.3): putting a tile where the player points. A floor goes on ground feet stand on that has none,
// under nothing but what the player puts there (decision 0109). A wall or an object goes on ground that
// has neither and that feet stand on (not over a pit, nor on still water: decision 0071), where nothing stands in the way; what is planted, only on the grounds its line of the growth table
// names (decision 0067). On water that is waded, the sea's shallows, only a floor is laid, and what is built there
// stands on that floor (decision 0161): boards out over the water. A thing that lies over several tiles (TileKind.Wide, Deep;
// a great fossil, decision 0182) is put down whole, the tile pointed at its front row's west end, or not at all. Every
// change goes through the world's one door.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Building(GameSession s)
{
    /// <summary>True if a tile of this kind may be put at a place now: every tile of it, if it lies over several.</summary>
    public bool CanPlace(TileKind kind, int x, int y)
    {
        for (int north = 0; north < kind.Deep; north++)
            for (int east = 0; east < kind.Wide; east++)
                if (!MayStand(kind, x + east, y - north)) return false;
        return true;
    }

    bool MayStand(TileKind kind, int x, int y)
    {
        World world = s.World;
        if (world.ChunkAt(x, y) == null) return false;
        if (Tiles.NoFooting(world.GetTile(TileLayer.Ground, x, y))) return false; // not over a pit, nor on water
        if (Tiles.IsStarWater(world.GetTile(TileLayer.Ground, x, y))) return false;
        ushort wall = world.GetTile(TileLayer.Wall, x, y), stands = world.GetTile(TileLayer.Object, x, y);
        if (kind.Layer == TileLayer.Floor)
            return wall == Tiles.None && world.GetTile(TileLayer.Floor, x, y) == Tiles.None && (stands == Tiles.None || PutThere(stands));
        if (wall != Tiles.None || stands != Tiles.None) return false;
        // In water that is waded nothing stands but on a floor laid there (decision 0161).
        if (Tiles.IsWade[world.GetTile(TileLayer.Ground, x, y)] && world.GetTile(TileLayer.Floor, x, y) == Tiles.None) return false;
        // A cart stands on rails and nowhere else (decision 0214).
        if (kind.Upon.Length > 0 && Tiles.Of(world.GetTile(TileLayer.Floor, x, y)).Name != kind.Upon) return false;
        // Nothing that blocks may be put where a body stands.
        if (kind.Layer == TileLayer.Wall || kind.Blocks)
        {
            if (s.Player.Body.Covers(x, y)) return false;
            foreach (Mob mob in s.Mobs.All)
                if (mob.Body.Covers(x, y)) return false;
        }
        // What is planted goes only on the grounds its line of the growth table names (decision 0067).
        if (s.GrowthRules.For(kind.Id) is { On.Length: > 0 } line && (Array.IndexOf(line.On, world.GetTile(TileLayer.Ground, x, y)) < 0 || world.GetTile(TileLayer.Floor, x, y) != Tiles.None)) return false;
        return kind.Layer is TileLayer.Wall or TileLayer.Object;
    }

    // True for an object the player puts down and that does not grow there: a torch, a fence, a workbench. A floor may be laid
    // under one; never under what grows out of the ground.
    bool PutThere(ushort stands) => (placed[stands] || Tiles.IsDoor(stands)) && s.GrowthRules.For(stands) == null;

    static readonly bool[] placed = [.. Tiles.All.Select(t => t.Id != Tiles.None && Items.All.Any(i => i.Places == t.Name))];

    /// <summary>Puts a tile at a place if it may be put there. It gives back whether it was.</summary>
    public bool Place(TileKind kind, int x, int y)
    {
        if (!CanPlace(kind, x, y)) return false;
        for (int north = 0; north < kind.Deep; north++)
            for (int east = 0; east < kind.Wide; east++) s.World.SetTile(kind.Layer, x + east, y - north, kind.Id, Tiles.IsBroad[kind.Id] ? Tiles.PartState(kind.Id, east, north) : kind.Id == Tiles.MineCart ? Rails.YawAt(s.World, x, y) : kind.Id == Tiles.SpringWall ? Tiles.SpringIn(RockBeside(x, y)) : (byte)0);
        s.Sounds.At(TileSounds.Of(kind).Place, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        return true;
    }

    // The rock a spring is set in (decision 0206): what is beside it, or else behind it or before it; Tiles.None where it stands by itself.
    ushort RockBeside(int x, int y)
    {
        foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(-1, 0), (1, 0), (0, -1), (0, 1)])
            if (s.World.GetTile(TileLayer.Wall, x + dx, y + dy) is var wall and not Tiles.None) return Tiles.RockOf(wall, s.World.GetState(TileLayer.Wall, x + dx, y + dy));
        return Tiles.None;
    }
}
