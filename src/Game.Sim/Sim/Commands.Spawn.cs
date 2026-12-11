// /spawn (Commands.cs is the hub): brings creatures onto open ground near where the player aims, within two to
// eight tiles of them and never under them. The tiles are tried nearest the aim first, then by row and column,
// so the same line in the same place spawns the same, and no chance is drawn.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Commands
{
    /// <summary>How near the player a creature may be brought, and how far, in tiles.</summary>
    public const int SpawnNearest = 2, SpawnFarthest = 8;

    void Spawn(string[] rest)
    {
        if (rest.Length == 0)
        {
            Refuse("Spawn what? /spawn mossback 2, for one.");
            return;
        }
        (string name, int count, string? problem) = NameAndCount(rest, MostSpawned, "creatures");
        if (problem != null)
        {
            Refuse(problem);
            return;
        }
        if (Match(name, CreatureNames) is not { } id)
        {
            Refuse(NotFound("creature", name, CreatureNames.Select(k => k.Name)));
            return;
        }
        List<(int X, int Y)> places = SpawnPlaces();
        int placed = Math.Min(count, places.Count);
        for (int i = 0; i < placed; i++)
            s.Mobs.Spawn(id, (places[i].X + 0.5) * World.TS, (places[i].Y + 0.5) * World.TS);
        CreatureKind kind = Creatures.Of(id);
        if (placed == 0) Refuse("There is no open ground near you to spawn on.");
        else if (placed < count) Reply($"Spawned {kind.Counted(placed)}: there was no room for more.");
        else Reply($"Spawned {kind.Counted(placed)}.");
    }

    // The open tiles a creature may be brought onto, in the order they are tried.
    List<(int X, int Y)> SpawnPlaces()
    {
        World world = s.World;
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        int ax = Num.FloorToInt(s.Input.AimX / World.TS), ay = Num.FloorToInt(s.Input.AimY / World.TS);
        var places = new List<(int X, int Y, int Far)>();
        for (int dy = -SpawnFarthest; dy <= SpawnFarthest; dy++)
        {
            for (int dx = -SpawnFarthest; dx <= SpawnFarthest; dx++)
            {
                int d2 = dx * dx + dy * dy;
                if (d2 < SpawnNearest * SpawnNearest || d2 > SpawnFarthest * SpawnFarthest) continue;
                int x = px + dx, y = py + dy;
                if (!world.IsOpen(x, y) || world.GetTile(TileLayer.Object, x, y) != Tiles.None) continue;
                places.Add((x, y, (x - ax) * (x - ax) + (y - ay) * (y - ay)));
            }
        }
        return [.. places.OrderBy(p => p.Far).ThenBy(p => p.Y).ThenBy(p => p.X).Select(p => (p.X, p.Y))];
    }
}
