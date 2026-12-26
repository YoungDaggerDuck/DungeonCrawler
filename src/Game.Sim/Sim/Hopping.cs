// Going by hops (decision 0114). What a creature's state asks for is a push towards somewhere; one that hops turns that
// push into a hop: it squats, still aiming, then goes that way through the air at the speed that makes the whole hop as fast as
// its kind is, then gathers itself. Where in its hop it is, is kept with it (Mob.Hop), saved and hashed.
//
// Only a creature that wanders or chases hops. A blow, a stagger or a hold ends the hop where it is.

using Game.Content;

namespace Game.Sim;

public static class Hopping
{
    public static void Step(Mob mob, HopKind hops, GameSession s, double dt)
    {
        (double wantX, double wantY) = (mob.PushX, mob.PushY);
        if (mob.State is not (MobState.Idle or MobState.Chase))
        {
            mob.Hop = (-1, 0, 0);
            return;
        }
        (mob.PushX, mob.PushY) = (0, 0);
        bool wants = wantX != 0 || wantY != 0;
        if (mob.Hop.For < 0)
        {
            if (!wants) return;
            mob.Hop = (0, 0, 0);
        }
        double t = mob.Hop.For, up = hops.Squats, down = hops.Squats + hops.Air;
        if (t < up)
        {
            if (wants) (mob.Hop.X, mob.Hop.Y) = (wantX / Body.Drag, wantY / Body.Drag);
        }
        else if (t < down)
        {
            double faster = hops.Whole / hops.Air;
            (mob.Body.VX, mob.Body.VY) = (mob.Hop.X * faster, mob.Hop.Y * faster);
            (mob.PushX, mob.PushY) = (mob.Body.VX * Body.Drag, mob.Body.VY * Body.Drag);
        }
        double next = t + dt;
        if (t < down && next >= down)
        {
            // Down: still at once, heard, and for one that burns, the ground alight under it.
            (mob.Body.VX, mob.Body.VY) = (0, 0);
            (mob.PushX, mob.PushY) = (0, 0);
            s.Sounds.At(hops.Lands, mob.Body.X, mob.Body.Y, 0.4);
            if (mob.Kind.Burns) s.Fires.Light(mob.Body.X, mob.Body.Y + mob.Body.HalfH);
        }
        mob.Hop.For = next >= hops.Whole ? -1 : next;
    }
}
