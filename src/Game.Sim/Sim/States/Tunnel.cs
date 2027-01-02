// Tunnel: one that digs its way to whoever it is after (decision 0265; the dead miner, whose pick is still in his back: "Breaks through earth to get to you"). He hears somebody through so much rock (CreatureKind.Tunnels), and comes straight on. Where there is earth or stone before him he takes it down, a stroke at a time, as anybody
// with a stone pick would, and what it gives lies there; harder rock, and what somebody has built, he goes round if there is a way, and else gives up. One hears his strokes long before one sees him. Once he sees somebody he fights as others do.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Tunnel
{
    const int TS = World.TS;

    /// <summary>A stroke, from the pick going up to the next: how long it takes, when in it the pick comes down, in seconds; and how hard it is.</summary>
    public const double Stroke = 0.62, Falls = 0.38;
    public const int Power = 140;

    /// <summary>How many tiles farther off than he hears somebody at first they must be before he loses them.</summary>
    const double Loses = 4;

    /// <summary>Whether he hears the player now, through whatever is between.</summary>
    internal static bool Hears(Mob mob, GameSession s, double more = 0)
    {
        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y, far = (mob.Kind.Tunnels + more) * TS;
        return mob.Kind.Tunnels > 0 && s.Player.Alive && dx * dx + dy * dy < far * far;
    }

    /// <summary>He is after somebody he does not see: straight on, and what is in his way comes down. Nothing if he has lost them.</summary>
    internal static MobState? Goes(Mob mob, CreatureKind kind, GameSession s)
    {
        if (!Hears(mob, s, Loses)) return null;
        double dx = s.Player.Body.X - mob.Body.X, dy = s.Player.Body.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1e-6) return null;
        mob.Unseen = 0;
        (dx, dy) = (dx / far, dy / far);
        mob.Looks = (dx, dy);
        if (Before(mob, s.World, dx, dy) is { } block)
        {
            if (Tiles.Of(s.World.GetTile(TileLayer.Wall, block.X, block.Y)) is { Threshold: <= Power, Built: false } wall && wall.Health > 0)
            {
                mob.Strike = (dx, dy, false, false);
                return MobState.Digs;
            }
            // Too hard for him: round it, if there is a way.
            int tx = Num.FloorToInt(mob.Body.X / TS), ty = Num.FloorToInt((mob.Body.Y + mob.Body.HalfH) / TS);
            if (!s.Wayfinding.Next(tx, ty, Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt((s.Player.Body.Y + s.Player.Body.HalfH) / TS), out (int X, int Y) to)) return null;
            double wx = (to.X + 0.5) * TS - mob.Body.X, wy = (to.Y + 0.5) * TS - mob.Body.Y - mob.Body.HalfH, much = Math.Max(1e-6, Math.Sqrt(wx * wx + wy * wy));
            (dx, dy) = (wx / much, wy / much);
        }
        (mob.PushX, mob.PushY) = (dx * kind.Speed * Body.Drag, dy * kind.Speed * Body.Drag);
        return MobState.Chase;
    }

    // The first wall on the way his body has to go: straight before him, or at either shoulder.
    static (int X, int Y)? Before(Mob mob, World world, double dx, double dy)
    {
        for (int side = 0; side < 3; side++)
        {
            double aside = side == 0 ? 0 : side == 1 ? mob.Body.HalfW : -mob.Body.HalfW, x = mob.Body.X + dx * 11 - dy * aside, y = mob.Body.Y + dy * 11 + dx * aside;
            int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
            if (world.IsWall(tx, ty)) return (tx, ty);
        }
        return null;
    }

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        mob.Looks = (mob.Strike.X, mob.Strike.Y);
        double t = mob.StateTime % Stroke;
        if (t < Falls && t + dt >= Falls && Before(mob, s.World, mob.Strike.X, mob.Strike.Y) is { } block) s.Digging.Strike(block.X, block.Y, Power);
        if (t + dt < Stroke) return MobState.Digs;
        return MobState.Chase;
    }
}
