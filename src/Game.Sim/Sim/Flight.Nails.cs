// A bolt that carries whoever it meets along with it (decision 0247; Flight.cs is the hub; ShotKind.Nails): on over the ground, until there is rock behind them, and to that it nails them. While they hang there they go nowhere, though they may still strike what is beside them. With no rock
// within its reach it lets them go, and they stand there for a moment. Whoever falls as it meets them it goes on through. One too heavy for it (CreatureKind.Steady) it only shoves a little.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

/// <summary>Somebody has been nailed to the rock: whom, by number, where they are, which way the bolt went in, and for how many seconds they hang there. For the client to show; nothing in the simulation reads it back.</summary>
public readonly record struct Nailing(int Mob, double X, double Y, double DirX, double DirY, double For);

public sealed partial class Flight
{
    /// <summary>How much of its speed a bolt has left with somebody on it; how much of that, and how far, in tiles, with somebody heavy; how much of the time such a one hangs there; and for how long whoever it lets go stands dazed, in seconds.</summary>
    const double Laden = 0.8, HeavyPace = 0.5, HeavyFar = 1.6, HeavyHangs = 0.5, LetGoFor = 0.3;

    /// <summary>Raised as somebody is nailed to the rock.</summary>
    public event Action<Nailing>? Nailed;

    // Whether it takes along whom it has met: a creature that is still alive, and has nobody inside it.
    static bool TakesAlong(Shot shot, Being met)
    {
        if (met is not Mob { Alive: true, State: not MobState.Hold } mob || mob.Kind.Rooted || mob.Kind.Tether > 0) return false;
        (shot.Caught, shot.Carried) = (mob, 0);
        mob.Held = Math.Max(mob.Held, 0.1);
        return true;
    }

    // On it goes with them, a tick. It gives back whether that was the end of it.
    bool Carry(Shot shot, double dt)
    {
        Mob mob = shot.Caught!;
        if (!mob.Alive) return true;
        bool heavy = mob.Kind.Steady;
        double most = (heavy ? Math.Min(HeavyFar, shot.Kind.Carries) : shot.Kind.Carries) * World.TS, step = Math.Min(shot.Kind.Speed * World.TS * dt * Laden * (heavy ? HeavyPace : 1), most - shot.Carried);
        double x = mob.Body.X, y = mob.Body.Y;
        mob.Body.Move(s.World, shot.DirX * step, shot.DirY * step);
        (mob.Body.VX, mob.Body.VY) = (0, 0);
        mob.Held = Math.Max(mob.Held, 0.1);
        (shot.X, shot.Y) = (mob.Body.X, mob.Body.Y);
        shot.Carried += step;
        double gone = (mob.Body.X - x) * shot.DirX + (mob.Body.Y - y) * shot.DirY;
        bool stopped = gone < step * 0.98 - 1e-6;
        if (stopped && AgainstRock(mob.Body, shot.DirX, shot.DirY))
        {
            Nail(shot, mob);
            return true;
        }
        if (!stopped && shot.Carried < most - 0.01) return false;
        mob.Held = Math.Max(mob.Held, LetGoFor);
        return true;
    }

    // Whether what stops a body that goes some way is rock, or something as high: not a fence, nor water.
    bool AgainstRock(in Body body, double dirX, double dirY)
    {
        for (int k = -1; k <= 1; k++)
        {
            if (Math.Abs(dirX) > 0.25 && Solid(body.X + Math.Sign(dirX) * (body.HalfW + 1), body.Y + k * (body.HalfH - 1))) return true;
            if (Math.Abs(dirY) > 0.25 && Solid(body.X + k * (body.HalfW - 1), body.Y + Math.Sign(dirY) * (body.HalfH + 1))) return true;
        }
        return false;

        bool Solid(double x, double y) => (Collision.At(s.World, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS)) & Layers.Terrain) != 0;
    }

    void Nail(Shot shot, Mob mob)
    {
        ShotKind kind = shot.Kind;
        double hangs = kind.Nails * (mob.Kind.Steady ? HeavyHangs : 1);
        mob.Held = Math.Max(mob.Held, hangs);
        s.Sounds.At(Cues.BoltNails, mob.Body.X, mob.Body.Y);
        Nailed?.Invoke(new Nailing(mob.Id, mob.Body.X, mob.Body.Y, shot.DirX, shot.DirY, hangs));
        s.Fighting.Land(mob, new Hit(kind.Against * Times(shot.Owner as Player, kind), 0, 0, shot.Owner, Slight: true, Flies: true));
    }
}
