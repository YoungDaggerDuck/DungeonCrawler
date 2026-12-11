// Attack: a creature's blow (engine guide §8.5). It winds up, standing still, which is the warning the player
// reads. Then it lunges, the blow lands a moment in, and when the blow is over it must rest before the next.
// The way it strikes is fixed as it begins: it cannot turn until it is done.

using Game.Content;

namespace Game.Sim;

public static class Attack
{
    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (Blows.Named(kind.Blow) is not { } blow) return MobState.Chase;
        double t = mob.StateTime;
        if (t < blow.Windup) return MobState.Attack;

        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            mob.Body.VX += mob.Strike.X * blow.Lunge;
            mob.Body.VY += mob.Strike.Y * blow.Lunge;
            s.Sound("strike-" + kind.Name, mob.Body.X, mob.Body.Y);
        }
        if (!mob.Strike.Landed && t >= blow.Windup + blow.LandsAt)
        {
            mob.Strike.Landed = true;
            s.Fighting.Blow(mob, blow, mob.Strike.X, mob.Strike.Y);
        }
        if (t < blow.Windup + blow.Lasts) return MobState.Attack;

        mob.Rest = s.Random.Between(kind.RestsFrom, kind.RestsTo);
        return MobState.Chase;
    }
}
