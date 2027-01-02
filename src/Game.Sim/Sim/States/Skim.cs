// Skimming: one that runs over water keeps to it (decision 0268; the card the owner chose it by: "Runs over water and carries its air on its back."). While it is up to nothing but going round, it goes round on the water, and turns back where that ends; and off it, it makes for the nearest there is. Where there is no
// water near it goes as anybody does.
//
// It only ever changes the way its state has asked for this tick; what it asks of the ground is asked anew each time.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Skim
{
    // How far off it looks for water, in tiles; and how far before it, in art pixels, it looks whether there is more.
    const int Looks = 6;
    const double Ahead = 11;

    static bool Wet(GameSession s, double x, double y)
    {
        ushort ground = s.World.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS));
        return Tiles.IsWade[ground] || Tiles.IsEdge[ground] && ground != Tiles.None;
    }

    internal static void Steers(Mob mob, GameSession s)
    {
        if (mob.State != MobState.Chase || mob.Mind.Is == Ploy.Comes || mob.Rest <= 0.15) return;
        double fast = Math.Sqrt(mob.PushX * mob.PushX + mob.PushY * mob.PushY);
        if (Wet(s, mob.Body.X, mob.Body.Y))
        {
            if (fast < 1e-6 || Wet(s, mob.Body.X + mob.PushX / fast * Ahead, mob.Body.Y + mob.PushY / fast * Ahead)) return;
            // No more of it that way: the other way about, or it stays where it is.
            mob.Mind.Way = -mob.Mind.Way;
            (mob.PushX, mob.PushY) = Wet(s, mob.Body.X - mob.PushX / fast * Ahead, mob.Body.Y - mob.PushY / fast * Ahead) ? (-mob.PushX, -mob.PushY) : (0, 0);
            return;
        }
        if (Nearest(mob, s) is not { } there) return;
        double dx = there.X - mob.Body.X, dy = there.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), goes = Math.Max(fast, mob.Kind.Speed * 1.15 * Body.Drag);
        if (far > 1e-6) (mob.PushX, mob.PushY) = (dx / far * goes, dy / far * goes);
    }

    // The middle of the nearest tile of water, in rings about it, in a set order.
    static (double X, double Y)? Nearest(Mob mob, GameSession s)
    {
        int cx = Num.FloorToInt(mob.Body.X / World.TS), cy = Num.FloorToInt(mob.Body.Y / World.TS);
        for (int r = 1; r <= Looks; r++)
        {
            (double X, double Y)? best = null;
            double least = double.MaxValue;
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x += Math.Abs(y) == r ? 1 : 2 * r)
                {
                    double wx = (cx + x + 0.5) * World.TS, wy = (cy + y + 0.5) * World.TS;
                    if (!Wet(s, wx, wy)) continue;
                    double far = (wx - mob.Body.X) * (wx - mob.Body.X) + (wy - mob.Body.Y) * (wy - mob.Body.Y);
                    if (far < least) (least, best) = (far, (wx, wy));
                }
            if (best != null) return best;
        }
        return null;
    }
}
