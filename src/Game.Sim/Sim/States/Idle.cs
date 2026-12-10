// Idle: a creature with nothing to chase. It stands a while, wanders a while, and goes after the player as
// soon as it sees them.

using Game.Content;

namespace Game.Sim;

public static class Idle
{
    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (Mobs.Sees(mob, s)) return MobState.Chase;

        mob.Wander.For -= dt;
        if (mob.Wander.For <= 0)
        {
            // Half the time it stands; else it ambles some way in a direction of its own.
            if (s.Random.Chance(0.5)) mob.Wander = (0, 0, s.Random.Between(1.0, 2.5));
            else
            {
                double turn = s.Random.Next() * Math.PI * 2;
                mob.Wander = (Engine.StableMath.Cos(turn), Engine.StableMath.Sin(turn), s.Random.Between(0.6, 1.6));
            }
        }
        mob.Face(mob.Wander.X, mob.Wander.Y);
        (mob.PushX, mob.PushY) = (mob.Wander.X * kind.Speed * 0.4 * Body.Drag, mob.Wander.Y * kind.Speed * 0.4 * Body.Drag);
        return MobState.Idle;
    }
}
