// Whirl: a blow that goes on for a while (decision 0263): somebody goes round and round with what they hold, and comes after whoever it is after. It is felt all round, a few times a second; it cannot change its way fast, so whoever steps aside in time is passed, and whoever keeps running straight before it is not safe
// for long. Afterwards it stands there and its head goes round (MoveKind.Dazes): that is the time to get at it.
//
// It is a part of the state Attack (Attack.cs), as a run is (Charge.cs).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Whirl
{
    /// <summary>How long it takes to come up to its pace, in seconds.</summary>
    const double Gathers = 0.25;

    public static MobState Step(Mob mob, CreatureKind kind, BlowKind blow, GameSession s, double dt)
    {
        double t = mob.StateTime, at = t - blow.Windup;
        if (t == 0)
        {
            mob.Met = false;
            s.Sounds.At(blow.Warns, mob.Body.X, mob.Body.Y);
        }
        if (at < 0)
        {
            Attack.Follows(mob, kind, blow, s, t, dt);
            return MobState.Attack;
        }
        mob.Strike.Lunged = true;
        if (at < blow.Spins)
        {
            // It leans after them, and no faster than it can.
            Body to = s.Company.QuarryOf(mob, out _).Body;
            double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > 2)
            {
                double x = mob.Strike.X + dx / far * blow.Steers * dt, y = mob.Strike.Y + dy / far * blow.Steers * dt, n = Math.Max(1e-6, Math.Sqrt(x * x + y * y));
                (mob.Strike.X, mob.Strike.Y) = (x / n, y / n);
            }
            double fast = blow.SpinsAt * Math.Min(1, 0.3 + at / Gathers) * Body.Drag;
            (mob.PushX, mob.PushY) = (mob.Strike.X * fast, mob.Strike.Y * fast);
            // Once at its beginning, and then each time it has come round.
            if (at - dt < 0 || Math.Floor(at / blow.SpinsEvery) != Math.Floor((at - dt) / blow.SpinsEvery))
            {
                s.Sounds.At(blow.Sound, mob.Body.X, mob.Body.Y, 0.8);
                if (s.Fighting.Blow(mob, blow, mob.Strike.X, mob.Strike.Y) > 0) mob.Met = true;
            }
            return MobState.Attack;
        }
        mob.Strike.Landed = true;
        if (at < blow.Spins + blow.Lasts) return MobState.Attack;
        return Ploys.After(mob, kind, s, dt);
    }
}
