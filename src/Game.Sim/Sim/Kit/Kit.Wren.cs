// The wren (Kit.cs is the hub; decision 0236): it goes round over the head of whoever called it, and when something hostile is awake and near it goes at that, pecks, and is up and round again. Nothing can hit it. It stays two minutes, or two more from when it is called again.

using Engine;
using Game.Content;

namespace Game.Sim;

public sealed partial class Kit
{
    /// <summary>For how long it stays; how far from whoever it is with something may be that it goes for, in tiles; what a peck does; how fast it goes, in tiles a second; how quickly it turns, a second; and for how long it is up again after a peck.</summary>
    public const double WrenStays = 120, WrenSees = 8, PeckHarm = 9, PeckPush = 50, WrenGoes = 9.5, WrenTurns = 7, WrenUp = 0.55;

    /// <summary>The wren, while it is about.</summary>
    public Wren? Wren { get; private set; }

    bool Calls()
    {
        Player p = s.Player;
        if (Wren is { Left: > WrenStays * 0.8 }) return false;
        Wren = Wren is { } was ? was with { Left = WrenStays } : new Wren { X = p.Body.X, Y = p.Body.Y - 30, PreviousX = p.Body.X, PreviousY = p.Body.Y - 30, Left = WrenStays };
        Tell(KitMoment.WrenComes, p.Body.X, p.Body.Y - 24);
        return true;
    }

    void StepWren(double dt)
    {
        if (Wren is not { } w) return;
        Player p = s.Player;
        double left = w.Left - dt, dx = p.Body.X - w.X, dy = p.Body.Y - 20 - w.Y, off = Math.Sqrt(dx * dx + dy * dy);
        if (left <= 0 || !p.Alive)
        {
            Wren = null;
            Tell(KitMoment.WrenGoes, w.X, w.Y);
            return;
        }
        // Left far behind (whoever it is with was put somewhere at once), it is there too.
        if (off > 26 * TS)
        {
            Wren = w with { X = p.Body.X, Y = p.Body.Y - 30, PreviousX = p.Body.X, PreviousY = p.Body.Y - 30, VX = 0, VY = 0, Left = left, After = 0, Up = 0 };
            return;
        }
        double up = Math.Max(0, w.Up - dt), since = w.Since + dt, toX, toY;
        Mob? prey = up > 0 ? null : Prey(w, p);
        if (prey != null) (toX, toY) = (prey.Body.X, prey.Body.Y - 4);
        else
        {
            // Round over their head, out of step with everything else; or up, and to the side it was going.
            double turn = since * 2.6;
            (toX, toY) = up > 0 ? (w.X + w.VX * 0.4, w.Y - 40) : (p.Body.X + StableMath.Cos(turn) * 17, p.Body.Y - 24 + StableMath.Sin(turn) * 8);
        }
        double ax = toX - w.X, ay = toY - w.Y, away = Math.Sqrt(ax * ax + ay * ay), pace = WrenGoes * TS * (prey != null ? 1 : up > 0 ? 0.7 : Math.Clamp(away / 40, 0.25, 1)), keep = StableMath.Exp(-WrenTurns * (prey != null ? 1.6 : 1) * dt);
        (double wantX, double wantY) = away > 0.5 ? (ax / away * pace, ay / away * pace) : (0, 0);
        double vx = wantX + (w.VX - wantX) * keep, vy = wantY + (w.VY - wantY) * keep;
        double x = w.X + vx * dt, y = w.Y + vy * dt;
        if (prey != null)
        {
            double px = prey.Body.X - x, py = prey.Body.Y - 4 - y, near = prey.HurtRadius + 3;
            if (px * px + py * py <= near * near)
            {
                double v = Math.Max(1, Math.Sqrt(vx * vx + vy * vy));
                double harm = PeckHarm * (1 + p.Bag.FromRings(RingGift.Magic) + p.Bag.Of(static k => k.Magic));
                if (s.Fighting.Land(prey, new Hit(harm, vx / v * PeckPush, vy / v * PeckPush, p, Slight: true))) Tell(KitMoment.WrenPecks, x, y);
                up = WrenUp;
            }
        }
        Wren = new Wren { X = x, Y = y, PreviousX = w.X, PreviousY = w.Y, VX = vx, VY = vy, Left = left, Up = up, After = prey?.Id ?? 0, Since = since };
    }

    // What it goes for: what it is after already, while that will do; else the nearest that is awake and hostile, that whoever it is with could see.
    Mob? Prey(in Wren w, Player p)
    {
        Mob? best = null;
        double least = double.MaxValue;
        for (int k = 0; k < s.Mobs.All.Count; k++)
        {
            Mob mob = s.Mobs.All[k];
            if (!mob.Alive || mob.Side != Side.Wild || mob.Airborne || mob.State == MobState.Dying || mob.State == MobState.Idle) continue;
            double dx = mob.Body.X - p.Body.X, dy = mob.Body.Y - p.Body.Y;
            if (dx * dx + dy * dy > WrenSees * WrenSees * TS * TS || !Collision.Clear(s.World, p.Body.X, p.Body.Y, mob.Body.X, mob.Body.Y)) continue;
            if (mob.Id == w.After) return mob;
            double ox = mob.Body.X - w.X, oy = mob.Body.Y - w.Y, far = ox * ox + oy * oy;
            if (far < least) (least, best) = (far, mob);
        }
        return best;
    }
}
