// How the meadow's birds move (decision 0101; Flock.cs is the hub), as the film's birds did: a step of a bird by the frame's
// time, watching the player; a perched bird's small doings (a blink, a flick of its tail, a chirp, a wing flicked, a turn);
// a bird on the grass hopping and pecking; a flight, an arc eased at both ends, a bounding bird rising on its beats.

using Game.Art;
using Game.Worlds;

namespace Game.Life;

public sealed partial class Flock
{
    void Step(World world, Bird b, double dt)
    {
        if (b.State == BirdState.Away) return;
        if (b.State == BirdState.Perched || b.State == BirdState.Ground)
        {
            // The player near: it rolls its chance once as they come, by its boldness and how fast they come, and again
            // nearer still.
            double d = Apart(b.X, b.Y, playerX, playerY) / TS;
            double limit = b.State == BirdState.Ground ? b.Kind.OnGround : b.Kind.InTree;
            double pace = Math.Min(1.0, playerSpeed / 70);
            if (d < limit)
            {
                if (!b.Near)
                {
                    b.Near = true;
                    if (b.AlarmAt < 0 && random.Next() < (1 - b.Bold) * (0.55 + 0.5 * pace)) b.AlarmAt = now + Uniform(0.05, 0.2);
                }
                else if (d < limit * 0.55 && !b.Closer)
                {
                    b.Closer = true;
                    if (b.AlarmAt < 0 && random.Next() < Math.Min(1.0, (1 - b.Bold) * 0.9 + 0.45)) b.AlarmAt = now + Uniform(0.05, 0.15);
                }
            }
            else if (d > limit + 0.5) b.Near = b.Closer = false;
            if (b.AlarmAt >= 0 && now >= b.AlarmAt)
            {
                b.AlarmAt = -1;
                Frighten(b);
                return;
            }
        }
        switch (b.State)
        {
            case BirdState.Perched:
                Idle(b, dt);
                b.Timer -= dt;
                // A bold bird may come down near a player who has stood still a while: a try each second.
                if (b.Bold > 0.6 && stillFor > 3 && (int)now != (int)(now - dt) && Apart(b.X, b.Y, playerX, playerY) < 18 * TS && random.Next() < 0.45
                    && Spot(world, b, nearPlayer: true) is { } spot)
                {
                    FlyTo(b, spot.X, spot.Y, 0, BirdState.Ground, false, null, -1);
                    return;
                }
                // One of a pair follows its mate to the mate's tree.
                if (b.Leader is { State: BirdState.Flying, Then: BirdState.Perched, ToTree: { } toTree } && toTree != b.Tree && Free(toTree, b) > 0)
                {
                    if (b.Timer > 0.6) b.Timer = Uniform(0.25, 0.6);
                    if (b.Timer <= 0) { ToTree(b, toTree, FreePerch(toTree, b), fast: false); return; }
                }
                if (b.Timer <= 0) Decide(world, b);
                break;
            case BirdState.Ground:
                Forage(b, dt);
                b.Timer -= dt;
                if (b.Timer <= 0 && !b.Hopping) Decide(world, b);
                break;
            case BirdState.Flying:
                Fly(b, dt);
                break;
        }
    }

    // A perched bird's small doings.
    void Idle(Bird b, double dt)
    {
        if (b.EventLeft > 0) { b.EventLeft -= dt; return; }
        b.NextEvent -= dt;
        if (b.NextEvent > 0) return;
        int pick = random.Below(16);
        if (pick < 5) (b.Event, b.EventLeft) = (BirdArt.Blink, 0.12);
        else if (pick < 8) (b.Event, b.EventLeft) = (BirdArt.Tail, 0.25);
        else if (pick < 10) (b.Event, b.EventLeft) = (BirdArt.Chirp, 0.35);
        else if (pick < 11) (b.Event, b.EventLeft) = (BirdArt.Flick, 0.3);
        else if (pick < 13) b.Face = -b.Face;
        b.NextEvent = Uniform(0.8, 3.0);
    }

    // A bird on the grass: it hops a little way, pecks, turns.
    void Forage(Bird b, double dt)
    {
        if (b.Hopping)
        {
            b.HopT += dt;
            double u = Math.Min(1, b.HopT / b.HopFor);
            b.X = b.HopX0 + (b.HopX1 - b.HopX0) * u;
            b.Y = b.HopY0 + (b.HopY1 - b.HopY0) * u;
            b.H = 3 * Math.Sin(Math.PI * u);
            if (u >= 1) (b.Hopping, b.H) = (false, 0);
            return;
        }
        if (b.EventLeft > 0) { b.EventLeft -= dt; return; }
        b.NextEvent -= dt;
        if (b.NextEvent > 0) return;
        double r = random.Next();
        if (r < 0.45) (b.Event, b.EventLeft) = (BirdArt.Peck, 0.22);
        else if (r < 0.85)
        {
            double dx = Uniform(-10, 10), dy = Uniform(-4, 4);
            if (Math.Abs(dx) > 1) b.Face = dx > 0 ? 1 : -1;
            (b.HopX0, b.HopY0, b.HopX1, b.HopY1, b.HopT, b.HopFor, b.Hopping) = (b.X, b.Y, b.X + dx, b.Y + dy, 0, 0.2, true);
        }
        else b.Face = -b.Face;
        b.NextEvent = Uniform(0.25, 0.9);
    }

    // To a perch of a tree, taking it now so no other bird does.
    void ToTree(Bird b, Roost tree, int perch, bool fast)
    {
        if (perch < 0) { b.Timer = 2; return; }
        FlyTo(b, tree.Perches[perch].X, tree.Foot, tree.Foot - tree.Perches[perch].Y, BirdState.Perched, fast, tree, perch);
    }

    // A flight from where it is to a place over the ground at a height, and what it does there.
    void FlyTo(Bird b, double x, double y, double h, BirdState then, bool fast, Roost? tree, int perch)
    {
        if (b.State == BirdState.Perched && b.Tree != null && b.Tree.Taken[b.Perch] == b) b.Tree.Taken[b.Perch] = null;
        if (b.State == BirdState.Perched && b.Tree != null) tookOff.Add(new TakeOff(b.Tree, b.X, b.H, fast));
        if (tree != null) tree.Taken[perch] = b;
        double d = Apart(b.X, b.Y, x, y) + Math.Abs(h - b.H) * 0.5;
        double speed = b.Kind.Speed * (fast ? 1.45 : 1.0);
        (b.FromX, b.FromY, b.FromH, b.ToX, b.ToY, b.ToH) = (b.X, b.Y, b.H, x, y, h);
        (b.FlownFor, b.FlightFor) = (0, Math.Max(0.45, d / speed + 0.25));
        b.Apex = then != BirdState.Away ? Math.Min(34, 6 + d * 0.12) : 20;
        (b.Then, b.ToTree, b.ToPerch) = (then, tree, perch);
        (b.State, b.Wings, b.Hopping) = (BirdState.Flying, random.Next(), false);
        if (Math.Abs(x - b.X) > 2) b.Face = x > b.X ? 1 : -1;
        b.Near = b.Closer = false;
        b.EventLeft = 0;
    }

    void Fly(Bird b, double dt)
    {
        b.FlownFor += dt;
        b.Wings += dt;
        double u = Math.Min(1.0, b.FlownFor / b.FlightFor), e = u * u * (3 - 2 * u);
        b.X = b.FromX + (b.ToX - b.FromX) * e;
        b.Y = b.FromY + (b.ToY - b.FromY) * e;
        b.H = b.FromH + (b.ToH - b.FromH) * e + b.Apex * Math.Sin(Math.PI * u);
        if (b.Kind.Bounds) b.H += 2.5 * Math.Sin(2 * Math.PI * b.Wings * 1.3) * Math.Sin(Math.PI * u);
        if (u < 1) return;
        switch (b.Then)
        {
            case BirdState.Perched when b.ToTree != null:
                (b.State, b.Tree, b.Perch, b.H) = (BirdState.Perched, b.ToTree, b.ToPerch, b.ToH);
                b.Timer = Uniform(b.Kind.SitLeast, b.Kind.SitMost);
                (b.EventLeft, b.NextEvent) = (0, Uniform(0.4, 2));
                break;
            case BirdState.Ground:
                (b.State, b.H) = (BirdState.Ground, 0);
                b.Timer = Uniform(5, 12);
                (b.EventLeft, b.NextEvent) = (0, 0.3);
                break;
            default:
                // Away, or its tree gone while it flew: out of the flock; another comes later.
                b.State = BirdState.Away;
                break;
        }
    }
}
