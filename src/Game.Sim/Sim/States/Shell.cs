// A creature shut up in its shell (decision 0171): the stoneback's, and the slagback's. It is a stone again, stays where it is, and hardly anything gets through. Then it bursts open: that is a blow of its own, felt all round, and for one with fire in it the ground burns about it. What it is at is kept with its other ploys (Mob.Mind).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Shell
{
    /// <summary>How long before it bursts open it stirs, in seconds: the warning.</summary>
    public const double Stirs = 0.42;

    // Where fire falls round one that bursts open in flames, in tiles from its middle.
    static readonly (double X, double Y)[] around = [(1.2, 0), (0.6, 1.0), (-0.6, 1.0), (-1.2, 0), (-0.6, -0.9), (0.6, -0.9)];

    internal static MobState Shuts(Mob mob, CreatureKind kind, GameSession s)
    {
        (mob.Taken, mob.Struck) = (0, 0);
        double lasts = kind.Manner.ShutsFor * (1 + 0.15 * mob.Own(7));
        mob.Mind = (Ploy.Shut, lasts, mob.Mind.Way, 0);
        mob.Held = Math.Max(mob.Held, lasts);
        s.Sounds.At(kind.Manner.Shuts, mob.Body.X, mob.Body.Y);
        return MobState.Chase;
    }

    internal static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        mob.Mind.For -= dt;
        if (mob.Mind.For > 0) return MobState.Chase;
        mob.Mind = (Ploy.Comes, 0, mob.Mind.Way, 0);
        mob.Rest = Math.Max(mob.Rest, 0.45);
        if (Blows.Named(kind.Manner.Opens) is not { } blow) return MobState.Chase;
        s.Sounds.At(blow.Sound, mob.Body.X, mob.Body.Y);
        s.Fighting.Blow(mob, blow, 0, 1);
        if (blow.Burns)
            foreach ((double x, double y) in around) s.Fires.Light(mob.Body.X + x * World.TS, mob.Body.Y + mob.Body.HalfH + y * World.TS, blow.BurnsFor);
        return MobState.Chase;
    }
}
