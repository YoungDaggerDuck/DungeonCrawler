// Somebody who fights beasts by what can be seen (decision 0171): goes up to the nearest that is awake, strikes when it is within reach, steps aside when one of them warns that it is about to strike, once they have noticed. How late they notice is what makes them a careful player or a careless one. It is for measuring how hard a fight is, and for films; it reads nothing a player does not see.

using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests;

public sealed class BeastFighter(double notices)
{
    const int TS = World.TS;

    // Whom they have seen warn, and since when; which way they step aside, and for how long yet.
    readonly Dictionary<int, double> warned = [];
    double asideX, asideY, asideFor;

    /// <summary>True for one who does not strike yet: they keep their eyes on them, step aside, and give ground.</summary>
    public bool Wary { get; set; }

    /// <summary>From how far off they strike, how near they go for it, in tiles, and whether they strike at one that makes ready instead of stepping aside: what they hold says so (a spear, a hammer; decision 0196).</summary>
    public double Reach { get; init; } = 1.7;
    public double Nears { get; init; } = 1.1;
    public bool Bold { get; init; }

    /// <summary>What they do this tick: which way they walk, where they point, and whether they strike.</summary>
    public (double X, double Y, double AimX, double AimY, bool Strikes) Tick(GameSession s, double dt)
    {
        Player you = s.Player;
        Mob? near = null;
        double least = double.MaxValue;
        foreach (Mob mob in s.Mobs.All)
        {
            // (Nor can a blade get at whoever is up in a tower: that is left to a bow, or to a pick at its posts.)
            if (!mob.Alive || mob.Side != Side.Wild || mob.Perched) continue;
            double dx = mob.Body.X - you.Body.X, dy = mob.Body.Y - you.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            // What lies there as a stone or a puddle, and what has shut itself up, is left alone.
            if (far < least && mob.State != MobState.Idle && !mob.ShutUp) (near, least) = (mob, far);
            if (mob.WindingUp && far < 7 * TS && !(Bold && far < Reach * TS))
            {
                warned[mob.Id] = warned.GetValueOrDefault(mob.Id) + dt;
                BlowKind? blow = Blows.Named(mob.Kind.Blow);
                double left = (blow?.Windup ?? Attack.Aims) - mob.StateTime;
                // From one that runs they step aside once it has made up its mind where to, and no sooner: it turns after whoever steps too soon.
                if (warned[mob.Id] >= notices && asideFor <= 0 && left < (blow is { Runs: > 0 } ? blow.SetFor - 0.01 : 0.30))
                {
                    // Aside from the way it will come, to whichever side they are on already; well off from one that goes off or comes down.
                    double ux = -dx / Math.Max(1, far), uy = -dy / Math.Max(1, far);
                    double side = (mob.Id & 1) == 0 ? 1 : -1;
                    bool round = Blows.Named(mob.Kind.Blow) is { Round: true };
                    (asideX, asideY, asideFor) = round ? (ux, uy, 0.55) : (-uy * side, ux * side, 0.50);
                }
            }
            else warned.Remove(mob.Id);
            // Off from a shell that is about to burst.
            if (mob.ShutUp && far < 2.3 * TS && asideFor <= 0) (asideX, asideY, asideFor) = (-dx / Math.Max(1, far), -dy / Math.Max(1, far), 0.1);
        }
        if (asideFor > 0)
        {
            asideFor -= dt;
            (double sx, double sy) = Clear(s, asideX, asideY);
            // (And strike as they go, if somebody is near enough for it.)
            return (sx, sy, near?.Body.X ?? you.Body.X, near?.Body.Y ?? you.Body.Y + 9, near != null && !Wary && least < Reach * TS);
        }
        if (near == null) return (0, 0, you.Body.X, you.Body.Y + 9, false);
        double tx = near.Body.X - you.Body.X, ty = near.Body.Y - you.Body.Y, off = Math.Max(1, least);
        if (Wary)
        {
            // Slowly off from whoever comes too near, and otherwise they stand.
            (double bx, double by) = least < 1.9 * TS ? Clear(s, -0.7 * tx / off, -0.7 * ty / off) : (0, 0);
            return (bx, by, near.Body.X, near.Body.Y, false);
        }
        // They swing a little early at one that is throwing itself at them.
        bool reach = least < (near.State == MobState.Attack ? Math.Max(2.6, Reach) : Reach) * TS;
        (double gx, double gy) = least > Nears * TS ? Clear(s, tx / off, ty / off) : Nears > 1.3 && least < (Nears - 0.35) * TS ? Clear(s, -tx / off, -ty / off) : (0, 0);
        return (gx, gy, near.Body.X, near.Body.Y, reach);
    }

    // That way, or as near to it as leads into no fire; or nowhere.
    static (double X, double Y) Clear(GameSession s, double x, double y)
    {
        const double d = 0.7071;
        foreach ((double wx, double wy) in new[] { (x, y), (x * d - y * d, x * d + y * d), (x * d + y * d, y * d - x * d), (-y, x), (y, -x) })
        {
            double px = s.Player.Body.X + wx * 11, py = s.Player.Body.Y + s.Player.Body.HalfH + wy * 11;
            if (!s.Fires.All.Any(f => (f.X - px) * (f.X - px) + (f.Y - py) * (f.Y - py) < 12 * 12)) return (wx, wy);
        }
        return (0, 0);
    }
}
