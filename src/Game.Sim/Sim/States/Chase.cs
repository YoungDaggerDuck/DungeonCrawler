// Chase: a creature going for the player. It keeps a little way off, and when it is near enough and rested,
// it attacks. If it loses sight of them for five seconds, it gives up.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Chase
{
    /// <summary>Seconds out of sight after which it gives up.</summary>
    public const double GivesUpAfter = 5;

    /// <summary>How near it comes before it stops pushing in: in tiles.</summary>
    public const double KeepsOff = 0.6;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Player player = s.Player;
        if (!player.Alive) return MobState.Idle;
        bool sees = Mobs.Sees(mob, s);
        mob.Unseen = sees ? 0 : mob.Unseen + dt;
        if (mob.Unseen >= GivesUpAfter)
        {
            mob.Unseen = 0;
            return MobState.Idle;
        }

        double dx = player.Body.X - mob.Body.X, dy = player.Body.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1e-9) return MobState.Chase;
        mob.Face(dx, dy);
        if (sees && mob.Rest <= 0 && far <= kind.StrikesWithin * World.TS && Blows.Named(kind.Blow) != null)
        {
            mob.Strike = (dx / far, dy / far, false, false);
            return MobState.Attack;
        }
        if (far > KeepsOff * World.TS)
            (mob.PushX, mob.PushY) = (dx / far * kind.Speed * Body.Drag, dy / far * kind.Speed * Body.Drag);
        return MobState.Chase;
    }
}
