// Reap: a blow that goes on for as long as somebody is near (decision 0275; the owner, 1 January 2027: "The "death scythe" wraith maybe give it a life drain ability too?"). He stands there with a hand held out; a ring on the floor
// says how far it reaches. Whoever is within it loses some of their life, and some more, and is drawn nearer meanwhile, and all of it goes to him. It is over as soon as nobody is within it, or rock is between; and any blow he
// takes puts it off: so one runs, or one goes up to him.
//
// It is a part of the state Attack (Attack.cs), as a whirl is (Whirl.cs).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Reap
{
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
        bool first = !mob.Strike.Lunged;
        mob.Strike.Lunged = true;
        if (!mob.Strike.Landed)
        {
            bool takes = first || Math.Floor(at / blow.ReapsEvery) != Math.Floor((at - dt) / blow.ReapsEvery);
            bool holds = Holds(mob, blow, s, s.Player);
            if (holds) Takes(mob, blow, s, s.Player, takes, dt);
            if (s.Company.Fights && s.Company.With is { } friend && Holds(mob, blow, s, friend))
            {
                holds = true;
                Takes(mob, blow, s, friend, takes, dt);
            }
            if (holds && takes) s.Sounds.At(blow.Sound, mob.Body.X, mob.Body.Y);
            mob.Met |= holds;
            if (holds && at < blow.Reaps) return MobState.Attack;
            // Nobody is there any more, or he has had enough.
            mob.Strike.Landed = true;
            mob.StateTime = blow.Windup + blow.Reaps;
            return MobState.Attack;
        }
        if (at < blow.Reaps + blow.Lasts) return MobState.Attack;
        return Ploys.After(mob, kind, s, dt);
    }

    /// <summary>True while he draws on somebody.</summary>
    public static bool Draws(Mob mob) => mob.State == MobState.Attack && mob.Strike.Lunged && !mob.Strike.Landed && mob.Blow is { Reaps: > 0 };

    /// <summary>Whether somebody is within it: near enough, on the ground, and no rock between.</summary>
    public static bool Holds(Mob mob, BlowKind blow, GameSession s, Being who)
    {
        if (!who.Alive || who.Airborne) return false;
        double dx = who.Body.X - mob.Body.X, dy = who.Body.Y - mob.Body.Y, reach = blow.Radius * World.TS;
        return dx * dx + dy * dy < reach * reach && Collision.FirstTile(s.World, mob.Body.X, mob.Body.Y, who.Body.X, who.Body.Y, Layers.Terrain) == null;
    }

    static void Takes(Mob mob, BlowKind blow, GameSession s, Being who, bool takes, double dt)
    {
        double dx = mob.Body.X - who.Body.X, dy = mob.Body.Y - who.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > 14 && who is not Player { Bag.Firm: true })
        {
            who.Body.VX += dx / far * blow.Draws * Body.Drag * dt;
            who.Body.VY += dy / far * blow.Draws * Body.Drag * dt;
        }
        if (!takes) return;
        double had = who.Health;
        // (It is in them already: neither armour nor a moment of safety keeps it off.)
        if (s.Fighting.Land(who, new Hit(blow.Harm, 0, 0, mob, Slight: true, Within: true))) s.Fighting.Gives(mob, who, (had - who.Health) * blow.Drains);
    }
}
