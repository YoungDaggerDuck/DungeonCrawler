// Two flowers that somebody wears (Herbal.cs is the hub; decision 0158): the petal of the queen of the slimes, who sits in the middle of a glade and does not give it away; and the thrift that grows on a crab, which has eyes for what is to its left and its right only.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Herbal
{
    /// <summary>The crab: from how far off it sees who comes from the side; how fast it runs, and how fast it goes when nobody is about, in art pixels; how long it is under the sand, in seconds.</summary>
    public const double CrabSees = 5.2 * TS, CrabRuns = 158, CrabWalks = 17, CrabUnder = 1.3;

    // She sits in her glade while there is nobody of hers there; whoever strikes her down has her petal.
    void Reigns(FlowerState f, double dt)
    {
        if (f.Act == FlowerAct.Ripe || s.TickNo % 15 != 0) return;
        foreach (Mob mob in s.Mobs.All)
            if (mob.Kind.Id == Creatures.PetalQueen && mob.Alive)
            {
                (f.Act, f.For) = (FlowerAct.Wakes, 0);
                return;
            }
        // None is about: she comes to her place. (One that was lured far off is put away with the world there; it is long before she is thought gone.)
        if (f.Act == FlowerAct.Wakes && f.For < 6) return;
        if (Away(f) > Rings.Ready * TS) return;
        s.Mobs.Spawn(Creatures.PetalQueen, f.HomeX, f.HomeY);
        (f.Act, f.For) = (FlowerAct.Wakes, 0);
    }

    /// <summary>A creature has fallen: if it was the queen, her petal comes down where she was.</summary>
    internal void Fell(Mob mob)
    {
        if (mob.Kind.Id != Creatures.PetalQueen || Find(Flower.QueensPetal) is not { } f) return;
        (f.Act, f.For, f.X, f.Y, f.Stands) = (FlowerAct.Ripe, 0, mob.Body.X, mob.Body.Y + mob.Body.HalfH, true);
        Tell(FlowerMoment.Falls, f, f.X, f.Y, Cues.PetalFalls);
    }

    // Whether the player stands before the crab, or behind it, where it does not look.
    bool Before(FlowerState f)
    {
        double dx = s.Player.Body.X - f.X, dy = s.Player.Body.Y + s.Player.Body.HalfH - f.Y;
        return Math.Abs(dy) >= Math.Abs(dx);
    }

    void Scuttles(FlowerState f, double dt)
    {
        double px = s.Player.Body.X, dx = px - f.X;
        switch (f.Act)
        {
            case FlowerAct.Rests:
                double away = Away(f);
                if (away < CrabSees && !Before(f))
                {
                    (f.Act, f.For, f.Way) = (FlowerAct.Runs, 0, dx > 0 ? -1 : 1);
                    Tell(FlowerMoment.Sees, f, f.X, f.Y, Cues.CrabRuns);
                    return;
                }
                // Somebody before it is worth a look: it stands, and waves its claws at them.
                double wants = away < CrabSees ? 0 : f.For % 7 < 4.2 ? CrabWalks : 0;
                f.Fast += Math.Clamp(wants - f.Fast, -200 * dt, 60 * dt);
                Goes(f, dt);
                break;
            case FlowerAct.Runs:
                f.Fast = Math.Min(CrabRuns, f.Fast + 900 * dt);
                bool end = !Goes(f, dt);
                if (end && Away(f) < 3.2 * TS)
                {
                    // Nowhere to run: under the sand it goes.
                    (f.Act, f.For, f.Fast) = (FlowerAct.Digs, 0, 0);
                    Tell(FlowerMoment.Digs, f, f.X, f.Y, Cues.CrabDigs);
                }
                else if (end || f.For > 0.5 && (Away(f) > CrabSees * 1.35 || Before(f) && Away(f) > 2 * TS)) (f.Act, f.For, f.Fast) = (FlowerAct.Rests, 0, 0);
                break;
            case FlowerAct.Digs:
                if (f.For < CrabUnder) return;
                // It comes up at the other end of its walk.
                f.X = f.X - f.HomeX < f.HomeY - f.X ? f.HomeY - 6 : f.HomeX + 6;
                f.Way = f.X > (f.HomeX + f.HomeY) / 2 ? -1 : 1;
                (f.Act, f.For) = (FlowerAct.Rests, 0);
                Tell(FlowerMoment.Out, f, f.X, f.Y, Cues.CrabDigs);
                break;
        }
    }

    // It goes along its walk, which is from HomeX to HomeY; at either end it turns if it only walks. It says whether it could.
    static bool Goes(FlowerState f, double dt)
    {
        double to = f.X + f.Way * f.Fast * dt;
        if (to > f.HomeX && to < f.HomeY)
        {
            f.X = to;
            return true;
        }
        f.X = Math.Clamp(to, f.HomeX, f.HomeY);
        if (f.Act == FlowerAct.Rests) f.Way = -f.Way;
        return false;
    }
}
