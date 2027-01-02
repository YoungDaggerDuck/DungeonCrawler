// What a test wants of the first cave of a world (Game.Gen's StartRoom, decision 0248), which is another one for each seed: what stands in it, and somebody to live in it, since nobody does.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Support;

public static class Beginning
{
    /// <summary>The first cave of a session's world.</summary>
    public static StartRoom Room(GameSession s) => s.Generation.Plan!.Room;

    /// <summary>True for a body that is in it.</summary>
    public static bool Holds(GameSession s, in Body body) => Room(s).Covers(Num.FloorToInt(body.X / World.TS), Num.FloorToInt(body.Y / World.TS));

    /// <summary>Puts a mossback on its floor, so many tiles and more from where the player begins: in the pen there was until decision 0248 one always was.</summary>
    public static Mob Creature(GameSession s, int from = 4)
    {
        foreach ((int x, int y) in Room(s).Open)
            if (Math.Max(Math.Abs(x), Math.Abs(y)) >= from && s.World.IsOpen(x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None)
                return s.Mobs.Spawn(Creatures.Mossback, (x + 0.5) * World.TS, (y + 0.5) * World.TS);
        throw new InvalidOperationException("There is room in the first cave for a creature.");
    }

    /// <summary>A tile of the lump of earth that stands in it.</summary>
    public static (int X, int Y) Earth(GameSession s)
    {
        foreach ((int x, int y) in Room(s).Earth)
            if (s.World.GetTile(TileLayer.Wall, x, y) == Tiles.EarthWall) return (x, y);
        throw new InvalidOperationException("There is earth in the first cave.");
    }
}
