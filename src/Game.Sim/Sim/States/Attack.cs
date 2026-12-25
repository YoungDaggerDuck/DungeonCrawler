// Attack: a creature's blow (engine guide §8.5). It winds up, standing still, which is the warning the player
// reads. Then it lunges, the blow lands a moment in, and when the blow is over it must rest before the next.
// The way it strikes is fixed as it begins: it cannot turn until it is done.
//
// Three blows are more than that (decision 0114). One that leaps goes through the air to where the player stood as it left
// the ground, and lands there; one that swallows takes them in if it comes down on them (Hold); and one that ends is the last
// thing its striker does. A creature that shoots winds up and looses its shot, and has nothing to do then but wait for it.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Attack
{
    /// <summary>Seconds a creature that shoots winds up, and gathers itself after.</summary>
    public const double Aims = 0.5, Spent = 0.25;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (Shots.Named(kind.Shoots) is { } shot) return Shoot(mob, kind, shot, s);
        if (Blows.Named(kind.Blow) is not { } blow) return MobState.Chase;
        double t = mob.StateTime;
        if (t == 0) s.Sounds.At(blow.Warns, mob.Body.X, mob.Body.Y);
        if (t < blow.Windup) return MobState.Attack;

        double down = blow.Windup + blow.Leaps;
        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            if (blow.Leaps > 0) Aim(mob, kind, blow, s);
            mob.Body.VX += mob.Strike.X * blow.Lunge;
            mob.Body.VY += mob.Strike.Y * blow.Lunge;
            s.Sounds.At(blow.Sound, mob.Body.X, mob.Body.Y);
        }
        if (t < down)
        {
            // Through the air: what is left of the way is in Strike, in tiles for the whole leap.
            (mob.Body.VX, mob.Body.VY) = (mob.Strike.X * World.TS / blow.Leaps, mob.Strike.Y * World.TS / blow.Leaps);
            (mob.PushX, mob.PushY) = (mob.Body.VX * Body.Drag, mob.Body.VY * Body.Drag);
            return MobState.Attack;
        }
        if (blow.Leaps > 0 && !mob.Strike.Landed) (mob.Body.VX, mob.Body.VY) = (0, 0);
        if (!mob.Strike.Landed && t >= down + blow.LandsAt)
        {
            mob.Strike.Landed = true;
            s.Sounds.At(blow.Lands, mob.Body.X, mob.Body.Y);
            if (blow.Swallows)
            {
                if (s.Player.Swallow(mob, blow)) return MobState.Hold;
                // Whoever walks with the player is too much of a mouthful: they are only knocked.
                if (s.Company.Fights) s.Fighting.Blow(mob, blow, mob.Strike.X, mob.Strike.Y);
            }
            else s.Fighting.Blow(mob, blow, mob.Strike.X, mob.Strike.Y);
            if (blow.Ends)
            {
                Burst(mob, s);
                return MobState.Dying;
            }
        }
        if (t < down + blow.Lasts) return MobState.Attack;

        mob.Rest = s.Random.Between(kind.RestsFrom, kind.RestsTo);
        return MobState.Chase;
    }

    // The leap, as it leaves the ground: to where the player is now, or a share of the way on to where they are going, and never
    // farther than it strikes and half a tile.
    static void Aim(Mob mob, CreatureKind kind, BlowKind blow, GameSession s)
    {
        Body to = s.Company.QuarryOf(mob, out _).Body;
        double ahead = blow.Leads * blow.Leaps;
        double dx = (to.X + to.VX * ahead - mob.Body.X) / World.TS, dy = (to.Y + to.VY * ahead - mob.Body.Y) / World.TS;
        double far = Math.Sqrt(dx * dx + dy * dy), most = kind.StrikesWithin + 0.5;
        if (far > most) (dx, dy) = (dx / far * most, dy / far * most);
        (mob.Strike.X, mob.Strike.Y) = (dx, dy);
        mob.Face(dx, dy);
    }

    // It is gone in its own blast, and leaves nothing but fire: five patches round where it stood. Its dying has begun a tick
    // already as Die first sees it, so nothing falls from it.
    static void Burst(Mob mob, GameSession s)
    {
        mob.Health = 0;
        mob.Enter(MobState.Dying);
        double x = mob.Body.X, y = mob.Body.Y + mob.Body.HalfH;
        s.Fires.Light(x, y);
        foreach ((double dx, double dy) in new[] { (-1.1, -0.3), (1.1, -0.3), (-0.6, 0.8), (0.7, 0.7) }) s.Fires.Light(x + dx * World.TS, y + dy * World.TS);
    }

    static MobState Shoot(Mob mob, CreatureKind kind, ShotKind shot, GameSession s)
    {
        if (mob.StateTime < Aims) return MobState.Attack;
        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            Body to = s.Company.QuarryOf(mob, out _).Body;
            double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y;
            mob.Face(dx, dy);
            s.Flight.Loose(shot, mob, mob.Body.X, mob.Body.Y, dx, dy);
        }
        if (mob.StateTime < Aims + Spent) return MobState.Attack;
        mob.Rest = s.Random.Between(kind.RestsFrom, kind.RestsTo);
        return MobState.Chase;
    }
}
