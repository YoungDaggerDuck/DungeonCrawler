// Charge: a blow that is a run (decision 0170): the hornback's, and, short and sudden, every beast's bite and nip (decision 0171). It lowers its horn, or rears up, turning after whoever it is after, until just before it goes: from then on the way is fixed, and whoever steps aside is missed. It runs straight on, much faster than anybody walks, and hits the first it
// meets, once; that ends it, and so does a wall, or its breath. Then it stands where it is and can do nothing for a while, which is the time to strike it. One that burns leaves fire on every tile it leaves.
//
// It is a part of the state Attack (Attack.cs), and all it needs is kept there: how long it has been at it, the way, and whether it has begun and ended.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Charge
{
    public static MobState Step(Mob mob, CreatureKind kind, BlowKind blow, GameSession s, double dt)
    {
        double t = mob.StateTime, over = blow.Windup + blow.Runs;
        if (t == 0)
        {
            mob.Met = false;
            s.Sounds.At(blow.Warns, mob.Body.X, mob.Body.Y);
        }
        if (t < blow.Windup)
        {
            // It turns after them until it has made up its mind; and as it does it reckons with the way they are going, now more and now less of it, so that whoever only walks on may be met, and whoever turns aside is not.
            double set = blow.Windup - blow.SetFor;
            if (t < set) Aims(mob, blow, s, 0);
            else if (t - dt < set) Aims(mob, blow, s, s.Random.Between(blow.Leads, blow.LeadsTo));
            return MobState.Attack;
        }
        if (!mob.Strike.Lunged)
        {
            mob.Strike.Lunged = true;
            s.Sounds.At(blow.Sound, mob.Body.X, mob.Body.Y);
        }
        if (!mob.Strike.Landed)
        {
            // Met by somebody, by a wall or a pit, or out of breath: it stops dead.
            // (One that goes through somebody has met them once, and goes on: decision 0274.)
            bool hits = !(blow.Through && mob.Met) && s.Fighting.Blow(mob, blow, mob.Strike.X, mob.Strike.Y) > 0, met = hits && !blow.Through, wall = !met && Barred(mob, s);
            if (hits) mob.Met = true;
            if (wall && Crashes(mob, s.World)) s.Sounds.At(blow.Lands, mob.Body.X + mob.Strike.X * 8, mob.Body.Y + mob.Strike.Y * 8);
            if (!met && !wall && t < over && (blow.Past <= 0 || mob.Mind.Off > 0))
            {
                mob.Mind.Off = Math.Max(0, mob.Mind.Off - blow.RunsAt * dt / World.TS);
                (mob.Body.VX, mob.Body.VY) = (mob.Strike.X * blow.RunsAt, mob.Strike.Y * blow.RunsAt);
                (mob.PushX, mob.PushY) = (mob.Body.VX * Body.Drag, mob.Body.VY * Body.Drag);
                if (blow.Burns) Burn(mob, blow, s);
                return MobState.Attack;
            }
            (mob.Strike.Landed, mob.Met) = (true, met || mob.Met);
            if (met && kind.Snatches > 0) s.Camps.Snatches(mob);
            Ploys.Decides(mob, kind, s);
            // (Run into rock, its head goes round for a while: see After.)
            mob.Stunned = wall && blow.Stuns > 0 && Crashes(mob, s.World);
            (mob.Body.VX, mob.Body.VY) = (0, 0);
            // Whatever is left of the run is over with it.
            mob.StateTime = Math.Max(t, over);
            return MobState.Attack;
        }
        // It gets its breath back; one that means to go again does not wait for all of it.
        double winded = blow.Lasts * (mob.Heels ? 0.4 : 1);
        if (t < over + winded) return MobState.Attack;
        return Ploys.After(mob, kind, s, dt);
    }

    /// <summary>True while it runs.</summary>
    public static bool Running(Mob mob) => mob.State == MobState.Attack && mob.Strike.Lunged && !mob.Strike.Landed && mob.Blow is { Runs: > 0 };

    /// <summary>True for one with its head against rock, or anything else that is not open ground's edge: what it has run into, when it has.</summary>
    public static bool Crashes(Mob mob, World world)
    {
        double x = mob.Body.X + mob.Strike.X * (mob.Body.HalfW + 4), y = mob.Body.Y + mob.Strike.Y * (mob.Body.HalfH + 4);
        return (Collision.At(world, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS)) & (Layers.Terrain | Layers.Low)) != 0;
    }

    // It cannot get on that way. (Along a wall it slides, as every body does: only what stands across its way stops it.)
    static bool Barred(Mob mob, GameSession s)
    {
        double x = mob.Body.X + mob.Strike.X * 3, y = mob.Body.Y + mob.Strike.Y * 3;
        return Math.Abs(mob.Strike.X) >= Math.Abs(mob.Strike.Y) ? mob.Body.Overlaps(s.World, x, mob.Body.Y) : mob.Body.Overlaps(s.World, mob.Body.X, y);
    }

    // At whoever it is after now, or so much of the way on to where they will be once it is there: 0 is where they are, 1 where they will be if they go on as they do.
    static void Aims(Mob mob, BlowKind blow, GameSession s, double leads)
    {
        Body to = s.Company.QuarryOf(mob, out _).Body;
        double ax = to.X - mob.Body.X, ay = to.Y - mob.Body.Y, dx = ax, dy = ay, far = Math.Sqrt(dx * dx + dy * dy);
        // (Twice over: where they will be is farther off than where they are, and it takes longer to get there.)
        for (int i = 0; i < 2 && leads > 0; i++)
        {
            double ahead = leads * (blow.SetFor + Math.Min(far / blow.RunsAt, blow.Runs));
            (dx, dy) = (ax + to.VX * ahead, ay + to.VY * ahead);
            far = Math.Sqrt(dx * dx + dy * dy);
        }
        if (far < 1e-6) return;
        (mob.Strike.X, mob.Strike.Y) = (dx / far, dy / far);
        // (How far it runs is kept where it otherwise keeps how far off it means to be.)
        mob.Mind.Off = far / World.TS + blow.Past;
        if (mob.Kind.Tether > 0) mob.Mind.Off = Math.Min(mob.Mind.Off, mob.Kind.Tether);
    }

    // Fire on the tile it has just left, if it has left one since the last tick.
    static void Burn(Mob mob, BlowKind blow, GameSession s)
    {
        double feet = mob.Body.Y + mob.Body.HalfH, fromX = mob.PreviousX - mob.Strike.X * 4, fromY = feet - mob.Strike.Y * 4;
        int tx = Num.FloorToInt(mob.Body.X / World.TS), ty = Num.FloorToInt(feet / World.TS), wx = Num.FloorToInt(fromX / World.TS), wy = Num.FloorToInt(fromY / World.TS);
        if ((tx, ty) != (wx, wy)) s.Fires.Light(fromX - mob.Strike.X * 4, fromY - mob.Strike.Y * 4, blow.BurnsFor);
    }
}
