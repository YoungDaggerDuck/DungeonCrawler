// What goes on from whom it hits to the next (decision 0247; Flight.cs is the hub; ShotKind.Skips): the plate off the old shell. From each it makes for the nearest nobody has been hit by it yet, if there is one in sight; off rock it comes as anything does, and then the same.
// When there is nobody left, or it has gone on often enough, it goes home, over everything, and hits nobody on the way. It is back in the hand before it can be thrown again.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Flight
{
    /// <summary>Raised as something that is shot or thrown meets somebody, or, with nobody named, rock. For the client to show.</summary>
    public event Action<Shot, Being?>? Met;

    /// <summary>Raised as what comes back to the hand is back.</summary>
    public event Action<Shot>? Home;

    // From whom it has hit, or off rock, on to the next, or home.
    void GoesOn(Shot shot, bool offRock)
    {
        ShotKind kind = shot.Kind;
        Being? next = shot.Skipped < kind.Skips ? Next(shot) : null;
        if (next == null && (!offRock || shot.Skipped >= kind.Skips))
        {
            TurnBack(shot);
            Leg(shot, shot.Owner.Body.X, shot.Owner.Body.Y);
            return;
        }
        shot.Skipped++;
        shot.Life = kind.Life;
        if (next == null)
        {
            // (Off rock with nobody in sight it goes the way it was turned.)
            double far = kind.Speed * kind.Life / 2 * World.TS;
            Leg(shot, shot.X + shot.DirX * far, shot.Y + shot.DirY * far);
            return;
        }
        double dx = next.Body.X - shot.X, dy = next.Body.Y - shot.Y, off = Math.Sqrt(dx * dx + dy * dy);
        if (off > 1e-6) (shot.DirX, shot.DirY) = (dx / off, dy / off);
        Leg(shot, next.Body.X, next.Body.Y);
    }

    // It sets out from here for there: its picture goes in a bow between the two.
    static void Leg(Shot shot, double toX, double toY)
    {
        double dx = toX - shot.X, dy = toY - shot.Y;
        (shot.LegX, shot.LegY, shot.LegLong) = (shot.X, shot.Y, Math.Sqrt(dx * dx + dy * dy));
    }

    // The nearest it has not hit, in sight of it and near enough; none that lies there and is taken for something harmless.
    Being? Next(Shot shot)
    {
        Being? nearest = null;
        double least = shot.Kind.SkipsFar * World.TS;
        foreach (Being being in s.Fighting.Near(shot.X - least, shot.Y - least, shot.X + least, shot.Y + least))
        {
            if (being == shot.Owner || !being.Alive || being.Airborne || !Sides.Hostile(shot.Owner.Side, being.Side) || shot.Struck.Contains(being) || LiesLow(being)) continue;
            double dx = being.Body.X - shot.X, dy = being.Body.Y - shot.Y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far < least && Collision.Clear(s.World, shot.X, shot.Y, being.Body.X, being.Body.Y)) (least, nearest) = (far, being);
        }
        return nearest;
    }

    /// <summary>True for one nobody has woken yet, that lies there asleep or as if it were something harmless: what finds whom it is for by itself leaves it alone.</summary>
    internal static bool LiesLow(Being being) => being is Mob { Asleep: true } or Mob { State: MobState.Idle, Kind.Hides: true };
}
