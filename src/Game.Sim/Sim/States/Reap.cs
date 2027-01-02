// Reap: a blow that goes on for as long as it has hold of somebody (decision 0275; the owner, 1 January 2027: "The "death scythe" wraith maybe give it a life drain ability too?", and of the ring on the floor it had at first: "No circle for life drain attack! Just a green thread attaching to the
// player sucking hp"). He holds out a hand, and it shines. A thread goes out from it, and whoever is near enough as it gets there has it in them: it takes some of their life, and some more, and draws them nearer meanwhile, and all of it goes to him. It parts as soon as it is stretched too far, or
// there is rock between; and any blow he takes makes him let go of it: so one runs, or one goes up to him.
//
// It is a part of the state Attack (Attack.cs), as a whirl is (Whirl.cs). What is seen of it is the client's (Scene.Foes.Reaps.cs).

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
        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            s.Sounds.At(Cues.ThreadGoes, mob.Body.X, mob.Body.Y);
        }
        if (mob.Strike.Landed) return at < blow.Reaps + blow.Lasts ? MobState.Attack : Ploys.After(mob, kind, s, dt);
        // On its way it is in nobody yet.
        double since = at - blow.Throws;
        if (since < 0) return MobState.Attack;
        bool had = mob.Met, takes = !had || Math.Floor(since / blow.ReapsEvery) != Math.Floor((since - dt) / blow.ReapsEvery), holds = Holds(mob, blow, s, s.Player);
        if (holds) Takes(mob, blow, s, s.Player, takes, dt);
        if (s.Company.Fights && s.Company.With is { } friend && Holds(mob, blow, s, friend))
        {
            holds = true;
            Takes(mob, blow, s, friend, takes, dt);
        }
        if (holds)
        {
            mob.Met = true;
            if (takes) s.Sounds.At(blow.Sound, mob.Body.X, mob.Body.Y);
            if (at < blow.Reaps) return MobState.Attack;
        }
        else if (had) Parts(mob, s);
        // It got to nobody, or it has parted, or he has had enough.
        mob.Strike.Landed = true;
        mob.StateTime = blow.Windup + blow.Reaps;
        return MobState.Attack;
    }

    /// <summary>True while his thread is out: on its way to somebody, or in them.</summary>
    public static bool Out(Mob mob) => mob.State == MobState.Attack && mob.Strike.Lunged && !mob.Strike.Landed && mob.Blow is { Reaps: > 0 };

    /// <summary>True while he draws on somebody.</summary>
    public static bool Draws(Mob mob) => Out(mob) && mob.Met;

    /// <summary>Whether it gets to somebody, or has hold of them still: near enough, on the ground, and no rock between. Once it is in them it stretches some way.</summary>
    public static bool Holds(Mob mob, BlowKind blow, GameSession s, Being who)
    {
        if (!who.Alive || who.Airborne) return false;
        double dx = who.Body.X - mob.Body.X, dy = who.Body.Y - mob.Body.Y, reach = (mob.Met ? blow.Stretches : blow.Radius) * World.TS;
        return dx * dx + dy * dy < reach * reach && Collision.FirstTile(s.World, mob.Body.X, mob.Body.Y, who.Body.X, who.Body.Y, Layers.Terrain) == null;
    }

    /// <summary>It gives.</summary>
    internal static void Parts(Mob mob, GameSession s) => s.Sounds.At(Cues.ThreadParts, mob.Body.X, mob.Body.Y);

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
