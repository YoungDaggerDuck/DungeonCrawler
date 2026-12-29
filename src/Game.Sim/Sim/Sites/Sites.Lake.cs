// The chest on the bottom of the blind lake (Sites.cs is the hub; decision 0221). One sees it only as the light in the water goes over it. A line that comes down on it has hold of it (Angling.cs), and whoever pulls long enough has it on the shore beside them, whole, as it went down.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Sites
{
    /// <summary>How near its middle a float has to come down, in art pixels.</summary>
    public const double Snags = 22;

    /// <summary>The chest on the bottom a place lies over, by its tile; nothing where there is none.</summary>
    public (int X, int Y)? SunkenAt(double x, double y)
    {
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        for (int j = ty - 2; j <= ty + 2; j++)
            for (int i = tx - 2; i <= tx + 2; i++)
            {
                if (s.World.GetTile(TileLayer.Object, i, j) != Tiles.SunkenChest) continue;
                double dx = (i + 1) * TS - x, dy = (j + 0.5) * TS - y;
                if (dx * dx + dy * dy < Snags * Snags) return (i, j);
            }
        return null;
    }

    /// <summary>It is on the shore: beside whoever pulled it in, on the nearest two tiles where nothing stands.</summary>
    internal void HaulsUp(double fromX, double fromY, double bankX, double bankY)
    {
        if (SunkenAt(fromX, fromY) is not { } lay) return;
        s.World.SetTile(TileLayer.Object, lay.X, lay.Y, Tiles.None);
        int px = Num.FloorToInt(s.Player.Body.X / TS), py = Num.FloorToInt((s.Player.Body.Y + s.Player.Body.HalfH) / TS), bx = Num.FloorToInt(bankX / TS), by = Num.FloorToInt(bankY / TS);
        (int X, int Y)? best = null;
        int least = int.MaxValue;
        for (int y = py - 5; y <= py + 5; y++)
            for (int x = px - 6; x <= px + 5; x++)
            {
                // (Nobody is walled in by it.)
                if (!Clear(x, y) || !Clear(x + 1, y) || y == py && (x == px || x + 1 == px)) continue;
                int far = Math.Abs(2 * x + 1 - 2 * px) + 2 * Math.Abs(y - py) + Math.Abs(x - bx) + Math.Abs(y - by);
                if (far < least) (least, best) = (far, (x, y));
            }
        (int cx, int cy) = best ?? (px, py - 1);
        Chests.Lay(s.World, cx, cy, FoundChests.Of("lake"));
        s.Sounds.At(Cues.ChestHauled, (cx + 1) * TS, (cy + 1) * TS);
        Tell(SiteMoment.ChestHauled, (cx + 1) * TS, (cy + 1) * TS - 2);
    }

    bool Clear(int x, int y) => Wayfinding.Open(s.World, x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.None || Wayfinding.Open(s.World, x, y) && s.World.GetTile(TileLayer.Object, x, y) == Tiles.LightWeed;
}
