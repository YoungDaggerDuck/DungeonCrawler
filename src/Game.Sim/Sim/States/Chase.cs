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
        // The player, or whoever walks with them: whichever is nearer (decision 0148).
        Body quarry = s.Company.QuarryOf(mob, out bool sees).Body;
        mob.Unseen = sees ? 0 : mob.Unseen + dt;
        if (mob.Unseen >= GivesUpAfter)
        {
            mob.Unseen = 0;
            return MobState.Idle;
        }

        // Blind until what it shot comes home: it stands where it is (decision 0114).
        if (mob.Blind) return MobState.Chase;

        double dx = quarry.X - mob.Body.X, dy = quarry.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1e-9) return MobState.Chase;
        // In the middle of a hop it goes where the hop goes.
        bool standing = kind.Hops == null || mob.Hop.For < kind.Hops.Squats || mob.Hop.For >= kind.Hops.Squats + kind.Hops.Air;
        mob.Face(dx, dy);
        bool shoots = kind.Shoots.Length > 0;
        if (sees && standing && mob.Rest <= 0 && far <= (shoots ? kind.ShootsWithin : kind.StrikesWithin) * World.TS && (shoots || Blows.Named(kind.Blow) != null))
        {
            mob.Strike = (dx / far, dy / far, false, false);
            return MobState.Attack;
        }
        // One that shoots comes no nearer than half its reach.
        if (far > (shoots ? kind.ShootsWithin / 2 : KeepsOff) * World.TS)
            (mob.PushX, mob.PushY) = (dx / far * kind.Speed * Body.Drag, dy / far * kind.Speed * Body.Drag);
        return MobState.Chase;
    }
}
