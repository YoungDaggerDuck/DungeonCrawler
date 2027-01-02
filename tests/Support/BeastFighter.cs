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

    /// <summary>True for one who goes up to what lies in wait, when nobody is up: for what nobody is meant to see beforehand (a spider in a flower, one under the roof).</summary>
    public bool Wakes { get; init; }

    /// <summary>True while they are stepping aside from something: whoever tells them where else to go waits for that.</summary>
    public bool StepsAside => asideFor > 0;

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
                BlowKind? blow = mob.Shoots.Length > 0 ? null : mob.Blow;
                double left = (blow?.Windup ?? Attack.Aims) - mob.StateTime;
                // From one that runs they step aside once it has made up its mind where to, and no sooner: it turns after whoever steps too soon.
                // (The second time running they know what is coming.)
                if (warned[mob.Id] >= (mob.OnItsHeels ? notices / 2 : notices) && asideFor <= 0 && left < (blow is { Runs: > 0 } ? blow.SetFor - 0.01 : 0.30))
                {
                    // Aside from the way it will come, to whichever side they are on already; well off from one that goes off or comes down.
                    double ux = -dx / Math.Max(1, far), uy = -dy / Math.Max(1, far);
                    double side = (mob.Id & 1) == 0 ? 1 : -1;
                    // (To the side on which there is room.)
                    if (Room(s, -uy * side, ux * side) < Room(s, uy * side, -ux * side)) side = -side;
                    bool round = blow is { Round: true };
                    (asideX, asideY, asideFor) = round ? (ux, uy, 0.55) : (-uy * side, ux * side, 0.50);
                }
            }
            else warned.Remove(mob.Id);
            // One that comes down out of the air is seen to, and where: off from there. And from one that goes round and round they run, aslant, for as long as it does.
            if (mob.State == MobState.Attack && !mob.Strikes.Equals((0.0, 0.0)) && asideFor <= 0 && mob.Blow is { } great && mob.StateTime > great.Windup + notices)
            {
                if (great.Leaps > 0 && mob.StateTime < great.Windup + great.Leaps)
                {
                    double part = 1 - (mob.StateTime - great.Windup) / great.Leaps, lx = mob.Body.X + mob.Strikes.X * TS * part - you.Body.X, ly = mob.Body.Y + mob.Strikes.Y * TS * part - you.Body.Y, lands = Math.Max(1, Math.Sqrt(lx * lx + ly * ly));
                    if (lands < (great.Radius + 0.8) * TS) (asideX, asideY, asideFor) = (-lx / lands, -ly / lands, 0.12);
                }
                else if (mob.Whirls && far < 3.4 * TS)
                {
                    double ux = -dx / Math.Max(1, far), uy = -dy / Math.Max(1, far), side = mob.Strikes.X * uy - mob.Strikes.Y * ux >= 0 ? 1 : -1;
                    (asideX, asideY, asideFor) = (0.5 * ux - 0.87 * uy * side, 0.5 * uy + 0.87 * ux * side, 0.12);
                }
            }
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
        if (near == null)
        {
            // Nobody is up. Whoever goes about picking flowers goes up to the next.
            if (!Wakes) return (0, 0, you.Body.X, you.Body.Y + 9, false);
            foreach (Mob mob in s.Mobs.All)
            {
                if (!mob.Alive || mob.Side != Side.Wild || mob.State != MobState.Idle) continue;
                double dx = mob.Body.X - you.Body.X, dy = mob.Body.Y - you.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                if (far < least) (near, least) = (mob, far);
            }
            if (near == null || least < 8) return (0, 0, you.Body.X, you.Body.Y + 9, false);
            return ((near.Body.X - you.Body.X) / least, (near.Body.Y - you.Body.Y) / least, near.Body.X, near.Body.Y, false);
        }
        double tx = near.Body.X - you.Body.X, ty = near.Body.Y - you.Body.Y, off = Math.Max(1, least);
        if (Wary)
        {
            // Slowly off from whoever comes too near, and otherwise they stand.
            (double bx, double by) = least < 1.9 * TS ? Clear(s, -0.7 * tx / off, -0.7 * ty / off) : (0, 0);
            return (bx, by, near.Body.X, near.Body.Y, false);
        }
        // Something is between them: round it, and no blow until then.
        if (!Collision.Clear(s.World, you.Body.X, you.Body.Y + you.Body.HalfH - 2, near.Body.X, near.Body.Y + near.Body.HalfH - 2)
            && s.Wayfinding.Next((int)Math.Floor(you.Body.X / TS), (int)Math.Floor((you.Body.Y + you.Body.HalfH) / TS), (int)Math.Floor(near.Body.X / TS), (int)Math.Floor((near.Body.Y + near.Body.HalfH) / TS), out (int X, int Y) to))
        {
            double wx = (to.X + 0.5) * TS - you.Body.X, wy = (to.Y + 0.5) * TS - you.Body.Y, way = Math.Max(1, Math.Sqrt(wx * wx + wy * wy));
            return (wx / way, wy / way, near.Body.X, near.Body.Y, false);
        }
        // They swing a little early at one that is throwing itself at them.
        bool reach = least < (near.State == MobState.Attack ? Math.Max(2.6, Reach) : Reach) * TS;
        (double gx, double gy) = least > Nears * TS ? Clear(s, tx / off, ty / off) : Nears > 1.3 && least < (Nears - 0.35) * TS ? Clear(s, -tx / off, -ty / off) : (0, 0);
        return (gx, gy, near.Body.X, near.Body.Y, reach);
    }

    // How far one gets that way before something is in the way, in quarters of a tile, up to two tiles; and nobody of the wild may stand there.
    static int Room(GameSession s, double x, double y)
    {
        int far = 0;
        for (; far < 8; far++)
        {
            double px = s.Player.Body.X + x * (far + 1) * TS / 4, py = s.Player.Body.Y + y * (far + 1) * TS / 4;
            if (s.Player.Body.Overlaps(s.World, px, py) || s.Fires.All.Any(f => (f.X - px) * (f.X - px) + (f.Y - py - 6) * (f.Y - py - 6) < 9 * 9)) break;
            if (s.Mobs.All.Any(m => m.Alive && Math.Abs(m.Body.X - px) < 10 && Math.Abs(m.Body.Y - py) < 10)) break;
        }
        return far;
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
