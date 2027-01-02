// What one odd brew of the kettle does (Hermit.cs is the hub; decision 0215): mushrooms come up behind whoever has drunk it, on every other tile they leave that has earth, loam or grass on it and nothing else. They stay, and can be picked.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Hermit
{
    /// <summary>Raised where a mushroom comes up, in art pixels.</summary>
    public event Action<double, double>? Sprouts;

    void StepSprouts()
    {
        Player player = s.Player;
        if (player.Meal != MealKind.Sprouts || player.MealFor <= 0 || !player.Alive) return;
        int x = Num.FloorToInt(player.PreviousX / TS), y = Num.FloorToInt(player.PreviousY / TS);
        if (x == Num.FloorToInt(player.Body.X / TS) && y == Num.FloorToInt(player.Body.Y / TS) || (Hash.Bits(x, y, (int)(s.TickNo >> 2)) & 1) == 0) return;
        World world = s.World;
        if (world.IsWall(x, y) || world.GetTile(TileLayer.Object, x, y) != Tiles.None || world.GetTile(TileLayer.Floor, x, y) != Tiles.None || !Grows(world.GetTile(TileLayer.Ground, x, y))) return;
        world.SetTile(TileLayer.Object, x, y, Tiles.Mushrooms);
        s.Sounds.At(Cues.Sprouts, (x + 0.5) * TS, (y + 1) * TS, 0.7);
        Sprouts?.Invoke((x + 0.5) * TS, (y + 1) * TS);
    }

    static bool Grows(ushort ground) => ground is Tiles.EarthGround or Tiles.Loam or Tiles.Grass || ground == Tiles.SkyGrass || ground == Tiles.SkyDarkGrass || ground == Tiles.SkyEarth;
}
