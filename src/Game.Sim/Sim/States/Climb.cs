// Climbs: a spider of the caves that has been hurt goes up its thread, is up there under the roof for a moment, and comes down again right before whoever it is after (decision 0268). One can strike it as it starts up; once it is up nobody can. Where it will come down its thread comes first, and that is
// the time to step back and have one's sword ready.
//
// Where it is going it is as soon as it is out of sight: only its height is between.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Climb
{
    /// <summary>How long it takes to go up, in seconds; how long it is up there; for how much of that, at its end, its thread is already down where it will come; and how long it takes to come down.</summary>
    public const double Up = 0.50, Away = 1.45, Signs = 0.85, Down = 0.26, Whole = Up + Away + Down;

    // From when it is too high to be reached; how far from them it comes down, in tiles, the first of these with room; and of how many ways one is tried.
    const double Off = 0.20;
    static readonly double[] offs = [1.9, 2.4, 1.5];
    const int Ways = 16;

    /// <summary>Whether it has had enough of it down here.</summary>
    internal static bool Wants(Mob mob, CreatureKind kind, bool sees) =>
        kind.Climbs > 0 && sees && mob.Health <= kind.Climbs * mob.MaxHealth && mob.BlinkRest <= 0 && mob.Held <= 0 && mob.BoundFor <= 0 && !mob.Dazed;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        double t = mob.StateTime;
        if (t == 0) s.Sounds.At(Cues.SpiderClimbs, mob.Body.X, mob.Body.Y);
        if (t < Up)
        {
            mob.Soars(t > Off);
            return MobState.Climbs;
        }
        if (t - dt < Up)
        {
            if (Spot(mob, s.Company.QuarryOf(mob, out _).Body, s) is { } spot) (mob.Body.X, mob.Body.Y) = spot;
            (mob.Body.VX, mob.Body.VY) = (0, 0);
            mob.BlinkRest = s.Random.Between(kind.BlinksFrom, kind.BlinksTo);
        }
        mob.Soars(t < Whole - 0.06);
        if (t >= Up + Away && t - dt < Up + Away) s.Sounds.At(kind.Wakes, mob.Body.X, mob.Body.Y);
        if (t < Whole) return MobState.Climbs;
        // Down before them: it has them where it wants them.
        (mob.Rest, mob.Unseen, mob.Mind) = (Math.Min(mob.Rest, 0.2), 0, (Ploy.Comes, 0, mob.Mind.Way, 0));
        return MobState.Chase;
    }

    // Before them, the way they are going, or as near to that as there is room with nothing between; else where it was.
    static (double X, double Y)? Spot(Mob mob, Body to, GameSession s)
    {
        double wayX = to.VX, wayY = to.VY, fast = Math.Sqrt(wayX * wayX + wayY * wayY);
        if (fast < 12)
        {
            double turn = s.Random.Next() * Math.PI * 2;
            (wayX, wayY, fast) = (Engine.StableMath.Cos(turn), Engine.StableMath.Sin(turn), 1);
        }
        (wayX, wayY) = (wayX / fast, wayY / fast);
        for (int k = 0; k < Ways; k++)
        {
            double turned = (k + 1) / 2 * (k % 2 == 0 ? 1 : -1) * 2 * Math.PI / Ways, c = Engine.StableMath.Cos(turned), n = Engine.StableMath.Sin(turned), dx = wayX * c - wayY * n, dy = wayX * n + wayY * c;
            foreach (double off in offs)
            {
                double x = to.X + dx * off * World.TS, y = to.Y + dy * off * World.TS;
                if (!mob.Body.Overlaps(s.World, x, y) && Collision.FirstTile(s.World, to.X, to.Y, x, y, Layers.Terrain) == null && !Crowd.Taken(mob, x, y, s)) return (x, y);
            }
        }
        return null;
    }
}
