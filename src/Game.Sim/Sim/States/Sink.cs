// Sink: a cloak with nobody in it falls to the floor, goes along it, under whoever it is after, and is filled again behind them (decision 0274, CreatureKind.Sinks; the owner, 1 January 2027, of the first of them: "I want this to be a fucking iconic enemy of the game!"). It is what its move Behind is (MoveKind), as a raven captain's is to be gone in feathers
// (Blink.cs). Until the last of it is down it can be struck. On the floor there is nothing of it to strike: one sees two lights come, and a hem. Whoever it goes under has cold in their legs for a moment; whoever steps aside in time has not, and finds it where they were not, with its back to nobody.
//
// Where it means to fill again is its Root: that goes along with them until it is near, and then no more.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Sink
{
    const int TS = World.TS;

    /// <summary>How long it takes to fall; for how long it goes along the floor at the most, in seconds, and how fast, in art pixels a second.</summary>
    public const double Falls = 0.46, Longest = 1.7, Fast = 118;

    /// <summary>For how long whoever it goes under has cold in their legs, in seconds.</summary>
    public const double Chills = 1.1;

    // How often what burns leaves some of itself behind, in seconds.
    const double TrailsEvery = 0.12;

    // How near somebody it must be to go under them, in art pixels; and how near for where it is going to be settled, in tiles.
    const double Beneath = 9, Settles = 1.9;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        double t = mob.StateTime;
        Body to = s.Company.QuarryOf(mob, out _).Body;
        if (t == 0)
        {
            mob.Strike = (0, 0, false, false);
            s.Sounds.At(Cues.CloakFalls, mob.Body.X, mob.Body.Y);
        }
        // (From the moment the last of it is down nothing reaches it.)
        mob.Soars(t + dt >= Falls);
        if (t < Falls) return MobState.Sinks;
        if (t - dt < Falls) s.Sounds.At(Cues.CloakSlides, mob.Body.X, mob.Body.Y);
        if (!mob.Strike.Lunged)
        {
            mob.Root = Past(mob, to, s.World);
            mob.Strike.Lunged = Far2(mob.Body, to.X, to.Y) < Settles * TS * Settles * TS;
        }
        // What burns leaves some of itself along the floor (decision 0275).
        if (kind.Trails.Length > 0 && Math.Floor((t - Falls) / TrailsEvery) != Math.Floor((t - Falls - dt) / TrailsEvery)) s.Clouds.Begins(CloudKinds.Named(kind.Trails)!, mob.Body.X, mob.Body.Y + mob.Body.HalfH, mob);
        // Cold, for whoever it goes under; and what is a great many small things goes through them.
        if (!mob.Strike.Landed && s.Player is { Alive: true, Airborne: false } player && Far2(mob.Body, player.Body.X, player.Body.Y) < Beneath * Beneath)
        {
            mob.Strike.Landed = true;
            player.Suffer(Ailment.Slowed, Chills);
            if (kind.Stings > 0) s.Fighting.Land(player, new Hit(kind.Stings, 0, 0, mob, Slight: true));
        }
        double dx = mob.Root.X - mob.Body.X, dy = mob.Root.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > 4 && t < Falls + Longest)
        {
            double fast = Math.Min(Fast, far * 9) * Body.Drag;
            (mob.PushX, mob.PushY) = (dx / far * fast, dy / far * fast);
            return MobState.Sinks;
        }
        // Up again. It does the first thing on its list, and nothing keeps it waiting but that it has to fill.
        Repertoire.Over(mob);
        (mob.Body.VX, mob.Body.VY) = (0, 0);
        (mob.Move, mob.Held, mob.Rest, mob.Mind) = (0, kind.Rises, kind.Rises + 0.01, (Ploy.Comes, 1, mob.Mind.Way, 0));
        mob.Face(to.X - mob.Body.X, to.Y - mob.Body.Y);
        s.Sounds.At(Cues.CloakFills, mob.Body.X, mob.Body.Y);
        return MobState.Chase;
    }

    /// <summary>True while it lies on the floor.</summary>
    public static bool Flat(Mob mob) => mob.State == MobState.Sinks && mob.StateTime >= Falls;

    /// <summary>True once it has made up its mind where it fills again, and does not ask any more where anybody is.</summary>
    public static bool Settled(Mob mob) => mob.State == MobState.Sinks && mob.Strike.Lunged;

    static double Far2(Body a, double x, double y) => (a.X - x) * (a.X - x) + (a.Y - y) * (a.Y - y);

    // Past them, the way it comes, or as near to that as there is room; nowhere if there is none, which is where it is.
    static (double X, double Y) Past(Mob mob, Body to, World world)
    {
        double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), off = mob.Behind * TS;
        if (far < 1e-6) (dx, dy, far) = (0, 1, 1);
        (dx, dy) = (dx / far, dy / far);
        foreach ((double c, double n) in turns)
        {
            double wx = dx * c - dy * n, wy = dy * c + dx * n, x = to.X + wx * off, y = to.Y + wy * off;
            if (Wayfinding.Open(world, Num.FloorToInt(x / TS), Num.FloorToInt((y + mob.Body.HalfH) / TS)) && !mob.Body.Overlaps(world, x, y) && Collision.Clear(world, to.X, to.Y, x, y)) return (x, y);
        }
        return (mob.Body.X, mob.Body.Y);
    }

    // Straight on; and turned from that to one side and the other, farther and farther, as a cosine and a sine.
    static readonly (double, double)[] turns = [(1, 0), (0.85, 0.53), (0.85, -0.53), (0.45, 0.89), (0.45, -0.89), (-0.09, 1), (-0.09, -1), (-0.6, 0.8), (-0.6, -0.8)];
}
