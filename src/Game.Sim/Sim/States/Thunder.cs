// A blow that comes down from above (decision 0269): the small cloud's. It goes dark, and keeps over whoever it is after; until just before the end it is them it is meant for, and then a place on the ground, and there it comes down. A ring on the ground says where it is meant to (the client's), and it fills: whoever
// goes on walking is not there any more.
//
// It is a part of the state Attack (Attack.cs). Where it is meant to come down is kept where others keep the way they strike.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Thunder
{
    /// <summary>One stroke into sand in so many leaves thunder glass.</summary>
    public const int GlassOneIn = 3;

    public static MobState Step(Mob mob, CreatureKind kind, BlowKind blow, GameSession s, double dt)
    {
        double t = mob.StateTime;
        if (t == 0)
        {
            mob.Met = false;
            s.Sounds.At(blow.Warns, mob.Body.X, mob.Body.Y);
        }
        Body to = s.Company.QuarryOf(mob, out _).Body;
        if (t < blow.Windup - blow.SetFor)
        {
            (mob.Strike.X, mob.Strike.Y) = (to.X, to.Y + to.HalfH);
            double dx = to.X - mob.Body.X, dy = to.Y - mob.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > 2) (mob.PushX, mob.PushY) = (dx / far * kind.Speed * Body.Drag, dy / far * kind.Speed * Body.Drag);
        }
        if (t < blow.Windup) return MobState.Attack;
        if (!mob.Strike.Landed)
        {
            (mob.Strike.Lunged, mob.Strike.Landed) = (true, true);
            double x = mob.Strike.X, y = mob.Strike.Y, reach = blow.Radius * World.TS;
            s.Sounds.At(blow.Sound, x, y);
            foreach (Being being in s.Fighting.Near(x - reach, y - reach - 8, x + reach, y + reach).ToArray())
            {
                double dx = being.Body.X - x, dy = being.Body.Y + being.Body.HalfH - y, far = Math.Sqrt(dx * dx + dy * dy);
                if (!being.Alive || being.Airborne || !Sides.Hostile(mob.Side, being.Side) || far > reach + being.Body.HalfW) continue;
                (dx, dy) = far < 1e-6 ? (0, 1) : (dx / far, dy / far);
                mob.Met |= s.Fighting.Land(being, new Hit(blow.Harm, dx * blow.Push, dy * blow.Push, mob));
            }
            // Where it comes down on sand, now and then the sand is glass (decision 0285). Chance is asked only there.
            ushort ground = s.World.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS));
            if ((Tiles.IsWarmSand(ground) || ground is Tiles.RimeSand or Tiles.CinderSand) && s.Random.Below(GlassOneIn) == 0) s.Drops.Burst(Items.ThunderGlass, 1, x, y);
            Ploys.Decides(mob, kind, s);
        }
        return t < blow.Windup + blow.Lasts ? MobState.Attack : Ploys.After(mob, kind, s, dt);
    }
}
