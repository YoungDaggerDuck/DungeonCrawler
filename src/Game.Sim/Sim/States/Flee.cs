// Flee: one that strikes nobody, and runs from whoever is near (decision 0265): the good vase, who lives in the pots, and a root that has been woken. It goes by stretches, away from the player and to where there is room, this way and that, and stands for a breath after each, longer each time: that is when one catches it. Cornered, it goes past them.
//
// Its way and how long it holds it are its wander, as a chest's that runs are (Bolt.cs); the breath it takes is its rest; how many stretches it has run is how often it has struck.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Flee
{
    const int TS = World.TS;

    /// <summary>How long it stands to get its breath back, in seconds, the first time, and how much longer each time, up to so many times; how far it has to have got away, in tiles, and for how long, before it is at peace again.</summary>
    public const double Breath = 0.26, BreathMore = 0.11, Away = 11, AwayFor = 3;
    public const int TiresUntil = 8;

    /// <summary>How far aside it swings as it runs, as a share of how fast it goes, and how often a second.</summary>
    const double Swings = 0.55, SwingsAt = 2.6;

    public static MobState Step(Mob mob, CreatureKind kind, GameSession s, double dt)
    {
        Player player = s.Player;
        double ax = mob.Body.X - player.Body.X, ay = mob.Body.Y - player.Body.Y, far = Math.Sqrt(ax * ax + ay * ay);
        mob.Lived += dt;
        bool away = far > Away * TS || !player.Alive;
        mob.Unseen = away ? mob.Unseen + dt : 0;
        if (kind.FleesFor > 0 ? mob.Lived > kind.FleesFor && far > 4 * TS : mob.Unseen > AwayFor)
        {
            (mob.Unseen, mob.Wander, mob.PushX, mob.PushY, mob.Struck) = (0, (0, 0, 0), 0, 0, 0);
            // (Who has no pot any more slips into a crack, and is gone.)
            if (kind.FleesFor > 0) mob.Slips();
            return MobState.Idle;
        }
        if (mob.Held > 0) return MobState.Flees;

        mob.Wander.For -= dt;
        if (mob.Wander.For <= 0 && (mob.Wander.X != 0 || mob.Wander.Y != 0)) (mob.Wander, mob.Rest, mob.Struck) = ((0, 0, 0), Breath + BreathMore * Math.Min(mob.Struck, TiresUntil) + s.Random.Between(0.0, 0.15), Math.Min(9, mob.Struck + 1));
        if (mob.Wander is { X: 0, Y: 0 })
        {
            // It stands, its face to them, as long as it has the breath to get back. Nearly caught, it does not wait for that.
            mob.Looks = (-ax, -ay);
            if (mob.Rest > 0 && !(far < 1.1 * TS && mob.Rest < 0.15)) return MobState.Flees;
            mob.Wander = Bolt.Way(mob, s, ax / Math.Max(1e-6, far), ay / Math.Max(1e-6, far), kind.FleeFor);
            s.Sounds.At(kind.Runs, mob.Body.X, mob.Body.Y, 0.8);
        }
        // Run into something, it has had enough of that way.
        else if (mob.Wander.For > 0 && mob.Wander.For < kind.FleeFor - 0.15 && Math.Abs(mob.Body.VX) + Math.Abs(mob.Body.VY) < 24) mob.Wander.For = Math.Min(mob.Wander.For, 0.02);
        double swing = Swings * StableMath.Sin(mob.Wander.For * SwingsAt * 2 * Math.PI + mob.Id), wx = mob.Wander.X - mob.Wander.Y * swing, wy = mob.Wander.Y + mob.Wander.X * swing;
        mob.Looks = (wx, wy);
        (mob.PushX, mob.PushY) = (wx * kind.FleeSpeed * Body.Drag, wy * kind.FleeSpeed * Body.Drag);
        return MobState.Flees;
    }
}
