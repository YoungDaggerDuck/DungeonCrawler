// The player as ravens (decision 0149; Scene.Player.cs draws them whole): for the moment in which whoever wears the Stranger's cloak goes one way as a burst of ravens (Game.Sim's Player.Ravens.cs), six of his birds go that way in a ribbon that opens and closes again, and feathers are left where they came apart and where they are whole again.

using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    const int OwnRavens = 6;

    bool wereRavens;

    // True while they are ravens, and then they are drawn as that.
    bool AsRavens(Player player, double between)
    {
        if (player.IsRavens != wereRavens)
        {
            wereRavens = player.IsRavens;
            (double x, double y) = wereRavens ? player.RavensFrom : (player.Body.X, player.Body.Y);
            Plumes(x, y - 10, wereRavens ? 9 : 6, 70, 46);
        }
        if (!wereRavens) return false;
        double t = player.RavensSince + between * GameSession.Tick, u = Math.Clamp(t / Player.RavensFor, 0, 1), dx = player.RavensTo.X - player.RavensFrom.X, dy = player.RavensTo.Y - player.RavensFrom.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        SpotWay way = Math.Abs(dx) > 0.8 * Math.Abs(dy) ? dx > 0 ? SpotWay.East : SpotWay.West : dy > 0 ? SpotWay.South : SpotWay.North;
        for (int k = 0; k < OwnRavens; k++)
        {
            // One after the other, each a little to its own side of the way.
            double e = Math.Clamp((u - 0.05 * k) / (1 - 0.05 * (OwnRavens - 1)), 0, 1), aside = Math.Sin(Math.PI * e) * (k % 2 == 0 ? 1 : -1) * (5 + 4 * (k % 3));
            var look = art.Stranger.Raven(way, (int)(t * 36) + k);
            double x = player.RavensFrom.X + dx * e - dy / far * aside, y = player.RavensFrom.Y + dy * e + dx / far * aside;
            Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y + 4, H = 9 + 5 * Math.Sin(Math.PI * e) + 3 * (k % 2), Depth = y + 10, Order = WorldRenderer.PlayerOrder, Id = 3 + k, ShadowWidth = 7 });
        }
        return true;
    }
}
