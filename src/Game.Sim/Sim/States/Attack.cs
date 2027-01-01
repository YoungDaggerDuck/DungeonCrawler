// Attack: a creature's blow (engine guide §8.5). It winds up, standing still, which is the warning the player
// reads. Then it lunges, the blow lands a moment in, and when the blow is over it must rest before the next.
// It is turned after them until just before it lands, and then it cannot be turned any more. Where it looks meanwhile is Gaze's.
//
// Three blows are more than that (decision 0114). One that leaps goes through the air to where the player stood as it left
// the ground, and lands there; one that swallows takes them in if it comes down on them (Hold); and one that ends is the last
// thing its striker does. A creature that shoots winds up and looses its shot, and has nothing to do then but wait for it. A fourth
// is a run, which has a file of its own (Charge.cs, decision 0170).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Attack
{
    /// <summary>Seconds a creature that shoots winds up, and gathers itself after.</summary>
    public const double Aims = 0.5, Spent = 0.25;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        if (Shots.Named(mob.Shoots) is { } shot) return Shoot(mob, kind, shot, s, dt);
        if (mob.Blow is not { } blow) return MobState.Chase;
        if (blow.Runs > 0) return Charge.Step(mob, kind, blow, s, dt);
        if (blow.Spins > 0) return Whirl.Step(mob, kind, blow, s, dt);
        if (blow.Reaps > 0) return Reap.Step(mob, kind, blow, s, dt);
        if (blow.Above) return Thunder.Step(mob, kind, blow, s, dt);
        double t = mob.StateTime;
        if (t == 0)
        {
            mob.Met = false;
            s.Sounds.At(blow.Warns, mob.Body.X, mob.Body.Y);
        }
        if (blow.Hovers > 0) mob.Soars(t > 0.22 && t < blow.Windup + blow.Leaps - 0.02);
        if (t < blow.Windup)
        {
            if (blow.Hovers > 0 && t < blow.Windup - blow.SetFor) Hover(mob, blow, s);
            else if (blow.Leaps <= 0) Follows(mob, kind, blow, s, t, dt);
            return MobState.Attack;
        }

        double down = blow.Windup + blow.Leaps;
        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            if (blow.Hovers > 0) (mob.Strike.X, mob.Strike.Y, mob.Body.VX, mob.Body.VY) = (0, 0, 0, 0);
            else if (blow.Leaps > 0) Aim(mob, kind, blow, s);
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
            else if (blow.Harm > 0) mob.Met = s.Fighting.Blow(mob, blow, mob.Strike.X, mob.Strike.Y) > 0;
            if (CloudKinds.Named(blow.Clouds) is { } cloud) s.Clouds.Begins(cloud, mob.Body.X, mob.Body.Y + mob.Body.HalfH, mob);
            if (blow.Drives != Feat.None) s.Feats.Drives(mob, blow.Drives, mob.Strike.X, mob.Strike.Y);
            if (blow.Ends)
            {
                Burst(mob, s);
                return MobState.Dying;
            }
            Ploys.Decides(mob, kind, s);
        }
        if (t < down + blow.Lasts) return MobState.Attack;
        return Ploys.After(mob, kind, s, dt);
    }

    /// <summary>Whether its blow, or what it shoots, is on its way: from when it can no longer be turned until a moment after it has landed. It looks where that goes (Gaze).</summary>
    internal static bool IsSet(Mob mob)
    {
        double t = mob.StateTime;
        if (mob.Shoots.Length > 0) return mob.Strike.Lunged && t < mob.AimsFor + Gaze.LooksUpAfter;
        // (One that leaps makes up its mind as it leaves the ground, and not before.)
        // (And whoever draws on somebody keeps his eyes on them, and his hand.)
        if (mob.Blow is not { Above: false, Reaps: <= 0 } blow || t < blow.Windup - blow.SetFor || blow is { Leaps: > 0, Hovers: <= 0 } && !mob.Strike.Lunged) return false;
        return !mob.Strike.Landed || t < blow.Windup + (blow.Runs > 0 ? blow.Runs : blow.Leaps + blow.LandsAt) + Gaze.LooksUpAfter;
    }

    // On its feet, with its arm up, it turns after them, and presses on; and once it has made up its mind it strikes to where they will be if they go on as they do. From then on whoever steps out of its reach is missed.
    internal static void Follows(Mob mob, CreatureKind kind, BlowKind blow, GameSession s, double t, double dt)
    {
        double set = blow.Windup - blow.SetFor;
        if (t - dt >= set) return;
        Body to = s.Company.QuarryOf(mob, out bool sees).Body;
        if (!sees) return;
        double ahead = t < set ? 0 : blow.Leads * (blow.SetFor + blow.LandsAt), dx = to.X + to.VX * ahead - mob.Body.X, dy = to.Y + to.VY * ahead - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1e-6) return;
        (mob.Strike.X, mob.Strike.Y) = (dx / far, dy / far);
        if (blow.Presses <= 0 || far < kind.KeepsOff * World.TS) return;
        double fast = kind.Speed * blow.Presses * Body.Drag;
        (mob.PushX, mob.PushY) = (dx / far * fast, dy / far * fast);
    }

    // It gets itself over whoever it is after, high up, and goes along with them until it lets go.
    static void Hover(Mob mob, BlowKind blow, GameSession s)
    {
        Body to = s.Company.QuarryOf(mob, out _).Body;
        double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1) return;
        double fast = Math.Min(blow.Hovers, far * 9) * Body.Drag;
        (mob.PushX, mob.PushY) = (dx / far * fast, dy / far * fast);
    }

    // The leap, as it leaves the ground: to where the player is now, or a share of the way on to where they are going, and never
    // farther than it strikes and half a tile.
    static void Aim(Mob mob, CreatureKind kind, BlowKind blow, GameSession s)
    {
        Body to = s.Company.QuarryOf(mob, out _).Body;
        double ahead = (blow.LeadsTo > blow.Leads ? s.Random.Between(blow.Leads, blow.LeadsTo) : blow.Leads) * blow.Leaps;
        double dx = (to.X + to.VX * ahead - mob.Body.X) / World.TS, dy = (to.Y + to.VY * ahead - mob.Body.Y) / World.TS;
        double far = Math.Sqrt(dx * dx + dy * dy), most = mob.StrikesWithin + 0.5;
        if (far > most) (dx, dy) = (dx / far * most, dy / far * most);
        (mob.Strike.X, mob.Strike.Y) = (dx, dy);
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

    static MobState Shoot(Mob mob, CreatureKind kind, ShotKind shot, GameSession s, double dt)
    {
        if (mob.StateTime == 0)
        {
            mob.Met = false;
            s.Sounds.At(shot.Readies, mob.Body.X, mob.Body.Y);
        }
        if (mob.StateTime < mob.AimsFor) return MobState.Attack;
        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            Body to = s.Company.QuarryOf(mob, out _).Body;
            double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y;
            if (shot.Leads > 0)
            {
                // To where they will be once it is there, if they go on as they do.
                double flies = shot.Leads * Math.Sqrt(dx * dx + dy * dy) / (shot.Speed * World.TS);
                (dx, dy) = (dx + to.VX * flies, dy + to.VY * flies);
            }
            (mob.Strike.X, mob.Strike.Y) = (dx, dy);
            // (More than one at once go in a fan, the middle one to where it aims.)
            for (int k = 0; k < shot.Many; k++)
            {
                double aside = (k - (shot.Many - 1) / 2.0) * shot.Fan;
                s.Flight.Loose(shot, mob, mob.Body.X, mob.Body.Y, dx - dy * aside, dy + dx * aside, heard: k == 0);
            }
        }
        if (mob.StateTime < mob.AimsFor + Spent) return MobState.Attack;
        return Ploys.After(mob, kind, s, dt);
    }
}
