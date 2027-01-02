// Chase: a creature that is after somebody. When it is rested, near enough and has its turn, it attacks; until then it is up to something (Ploys.cs, decision 0171): it goes round them, stands and looks, backs off, comes in. If it loses sight of them for five seconds, it gives up.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Chase
{
    /// <summary>Seconds out of sight after which it gives up; and one that lies in wait, which would rather lie down again.</summary>
    public const double GivesUpAfter = 5, LiesDownAfter = 2.5;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Player player = s.Player;
        if (!player.Alive) return MobState.Idle;
        if (kind.Flees) return MobState.Flees;
        // The player, or whoever walks with them: whichever is nearer (decision 0148).
        Body quarry = s.Company.QuarryOf(mob, out bool sees).Body;
        mob.Unseen = sees ? 0 : mob.Unseen + dt;
        if (mob.Mind.Is == Ploy.Shut) return Shell.Step(mob, kind, s, dt);
        if (kind.Files) return Line.Minds(mob, kind, s, quarry, sees, dt);
        // (One with its lantern out does nothing but see to that; and one that digs comes straight through what is between.)
        if (mob.Out > 0) return MobState.Chase;
        if (kind.Tunnels > 0 && !sees && mob.Held <= 0 && Tunnel.Goes(mob, kind, s) is { } digs) return digs;
        if (mob.Unseen >= (kind.Forgets > 0 ? kind.Forgets : kind.Hides ? LiesDownAfter : GivesUpAfter))
        {
            mob.Unseen = 0;
            return MobState.Idle;
        }

        // Blind until what it shot comes home: it stands where it is (decision 0114), or makes off.
        if (mob.Blind && !mob.Manner.FleesBlind) return MobState.Chase;

        double dx = quarry.X - mob.Body.X, dy = quarry.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1e-9) return MobState.Chase;
        if (sees && Calling.Wants(mob, s) is { } fallen)
        {
            mob.Calling = fallen.Id;
            return MobState.Calls;
        }
        // (And a goblin that does something for the others, decision 0257.)
        if (sees && Helping.Wants(mob, s) is { } helped)
        {
            mob.Calling = helped;
            return MobState.Calls;
        }
        if (Mustering.Wants(mob)) return MobState.Calls;
        if (Blink.Wants(mob, kind, far, sees)) return MobState.Blinks;
        if (Climb.Wants(mob, kind, sees)) return MobState.Climbs;
        // In rock it does not stay, unless it is just getting away: it comes out of it where they are (decision 0274).
        if (kind.Haunts && mob.Airborne && sees && mob.Mind.Is is not (Ploy.Backs or Ploy.Flees or Ploy.Springs))
        {
            (mob.PushX, mob.PushY) = (dx / far * kind.Speed * 1.2 * Body.Drag, dy / far * kind.Speed * 1.2 * Body.Drag);
            return MobState.Chase;
        }
        // What it does when its turn comes, if it can do more than one thing.
        if (kind.Moves.Length > 0 && sees && mob.Rest <= 0) Repertoire.Chooses(mob, far / World.TS, s);
        // In the middle of a hop it goes where the hop goes.
        // (And one whose head is out on its vine has it home first.)
        bool standing = kind.Tether > 0 ? mob.IsHome : kind.Hops == null || mob.Hop.For < kind.Hops.Squats || mob.Hop.For >= kind.Hops.Squats + kind.Hops.Air;
        bool shoots = mob.Shoots.Length > 0;
        if (mob.Manner.Dodges > 0 && player.SinceUse == 0 && standing && Swings(s, player, mob)) Ploys.Swung(mob, mob.Manner, s);
        // Somebody who comes too near makes it ready the sooner.
        if (sees && mob.Rest > 0 && mob.Manner.Thinks && far < Math.Min(mob.Manner.From, kind.KeepsOff + 0.9) * World.TS) mob.Rest -= mob.Manner.Bristles * dt;
        // Rested, and its turn: it means to strike, and does so once it is near enough, unless it is just getting away from its last blow and is not off yet, or only pretends.
        bool means = sees && mob.Rest <= 0 && !mob.Blind && (shoots || mob.Blow != null) && Crowd.HasTurn(mob, quarry, s);
        bool free = mob.Mind.Is switch { Ploy.Springs or Ploy.Dazed => false, Ploy.Backs or Ploy.Flees => !shoots && far > mob.Manner.From * World.TS, Ploy.Comes => mob.Mind.Off <= 0, _ => true };
        if (mob.Behind > 0 && sees && mob.Rest <= 0 && free && mob.Held <= 0 && mob.BoundFor <= 0 && Crowd.HasTurn(mob, quarry, s)) return kind.Sinks ? MobState.Sinks : MobState.Blinks;
        // (Out of the rock first, whoever goes through it.)
        if (means && standing && free && !(kind.Haunts && mob.Airborne) && far <= Within(mob, kind, shoots) * World.TS)
        {
            mob.Strike = (dx / far, dy / far, false, false);
            // Whatever it was at is over: it makes up its mind anew afterwards, or if it is put off.
            mob.Mind = (Ploy.Rounds, 0, mob.Mind.Way, 0);
            if (mob.Manner.ShutsAfter == 0) mob.Taken = 0;
            return MobState.Attack;
        }
        return Ploys.Step(mob, kind, s, dx / far, dy / far, far / World.TS, sees, means, dt);
    }

    // How near is near enough, in tiles: farther off, the longer it has been ready and nothing has come of it. It may fall short then, but it tries.
    static double Within(Mob mob, CreatureKind kind, bool shoots) => shoots ? mob.ShootsWithin : mob.StrikesWithin * (1 + (mob.Manner.Thinks ? 0.28 : 0) * mob.Itches);

    // The player has begun to use something this tick, near it and its way.
    static bool Swings(GameSession s, Player player, Mob mob)
    {
        double dx = mob.Body.X - player.Body.X, dy = mob.Body.Y - player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), ax = s.Input.AimX - player.Body.X, ay = s.Input.AimY - player.Body.Y, aims = Math.Sqrt(ax * ax + ay * ay);
        return far < 2.7 * World.TS && far > 1e-6 && aims > 1e-6 && (dx * ax + dy * ay) / (far * aims) > 0.75;
    }
}
