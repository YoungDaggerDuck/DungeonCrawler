// Creatures among each other (decision 0171; the owner: "they will all end up in a big clump on top of each other!"): they keep out of each other's way, and spread round whoever they are after while they wait; and they take turns, so that there are never more than two at a blow at once, however many there are. Nothing of it is kept: it is worked out each tick from where they are and what they
// are at.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public static class Crowd
{
    /// <summary>How many may be at a blow at once, of all kinds together, and how near to each other, in tiles, they count as one crowd.</summary>
    public const int Together = 2;
    public const double Near = 10;

    /// <summary>How fast they get out of each other's way at the most, in art pixels a second.</summary>
    const double Pace = 62;

    // How much farther than their circles touch they are still in each other's way: they are drawn broader than they are struck.
    const double Broad = 1.25;

    static readonly (double X, double Y)[] eight = [(1, 0), (0.7071, 0.7071), (0, 1), (-0.7071, 0.7071), (-1, 0), (-0.7071, -0.7071), (0, -1), (0.7071, -0.7071)];

    /// <summary>
    /// Whose turn it is (the owner: "Feel like should be easier for them to trigger"): whoever has been ready longest, but for how much farther than the others it would have to come, in seconds for each tile; one that is on its way already goes on; and one of a pack goes sooner
    /// for somebody who has their back to it. So nobody waits for one that is running after them and does not get near.
    /// </summary>
    const double Tile = 0.7, OnItsWay = 0.5, Back = 0.8, Longest = 3;

    /// <summary>True if it may strike now at somebody: not too many others are at a blow about it, or more due for one than it is. One that does not think does not wait either.</summary>
    public static bool HasTurn(Mob mob, Body at, GameSession s)
    {
        MannerKind m = mob.Manner;
        if (!m.Thinks) return true;
        IReadOnlyList<Mob> all = s.Mobs.All;
        double due = Due(mob, at, s);
        int any = 0, own = 0, folk = 1;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (o == mob || !o.Alive || o.Perched || Far2(o, mob) > Near * World.TS * Near * World.TS) continue;
            if (o.Kind.Family == mob.Kind.Family && o.State is MobState.Chase or MobState.Attack or MobState.Stagger or MobState.Calls) folk++;
            if (!o.AtIt)
            {
                if (o.State != MobState.Chase || !o.Manner.Thinks || o.Rest > 0 || o.Unseen > 0 || o.Blind || o.Held > 0 || o.Mind.Is is not (Ploy.Comes or Ploy.Rounds or Ploy.Looks)) continue;
                double its = Due(o, at, s);
                if (its < due || its == due && o.Id > mob.Id) continue;
            }
            any++;
            if (o.Kind == mob.Kind) own++;
        }
        // (In numbers they take heart, decision 0263.)
        int more = m.Throng > 0 && folk >= m.Throng ? 1 : 0;
        return any < Together + more && own < m.AtOnce + more;
    }

    static double Due(Mob mob, Body at, GameSession s)
    {
        CreatureKind kind = mob.Kind;
        double dx = mob.Body.X - at.X, dy = mob.Body.Y - at.Y, far = Math.Sqrt(dx * dx + dy * dy) / World.TS;
        double due = Math.Min(Longest, -mob.Rest) - Tile * Math.Max(0, far - (mob.Shoots.Length > 0 ? mob.ShootsWithin : mob.StrikesWithin));
        if (mob.Mind.Is == Ploy.Comes) due += OnItsWay;
        if (mob.Manner.FromBehind)
        {
            double ax = s.Input.AimX - s.Player.Body.X, ay = s.Input.AimY - s.Player.Body.Y;
            if (dx * ax + dy * ay < 0) due += Back;
        }
        return due;
    }

    /// <summary>
    /// Makes room between one creature and those it is too near to: adds to the push its state asks for. In earnest where they would lie over each other; lightly, and from farther off, while both of them go round and wait.
    /// </summary>
    internal static void MakeRoom(Mob mob, GameSession s)
    {
        CreatureKind kind = mob.Kind;
        if (kind.Critter || kind.Rooted || kind.Tether > 0 || !mob.Alive || mob.Held > 0 || mob.State is not (MobState.Idle or MobState.Chase or MobState.Stagger) || kind.Hides && mob.State == MobState.Idle) return;
        IReadOnlyList<Mob> all = s.Mobs.All;
        bool waits = mob.Does is Ploy.Rounds or Ploy.Looks;
        double ax = 0, ay = 0;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (o == mob || !o.Alive || o.Kind.Critter || o.Inside || o.Perched) continue;
            double touch = (mob.HurtRadius + o.HurtRadius) * Broad, reach = waits && o.Does is Ploy.Rounds or Ploy.Looks ? Math.Max(touch, 0.5 * (mob.Manner.Apart + o.Manner.Apart) * World.TS) : touch;
            double dx = mob.Body.X - o.Body.X, dy = mob.Body.Y - o.Body.Y;
            if (Math.Abs(dx) >= reach || Math.Abs(dy) >= reach) continue;
            double far = Math.Sqrt(dx * dx + dy * dy);
            if (far >= reach) continue;
            // One right on top of the other: apart by their numbers, so that both know which way.
            if (far < 0.5) ((dx, dy), far) = (eight[(Math.Min(mob.Id, o.Id) * 3 + (mob.Id < o.Id ? 0 : 4)) & 7], 1);
            double much = far < touch ? 0.35 + 0.65 * (1 - far / touch) : 0.35 * (1 - far / reach);
            (ax, ay) = (ax + dx / far * much, ay + dy / far * much);
        }
        if (ax == 0 && ay == 0) return;
        double all_ = Math.Sqrt(ax * ax + ay * ay);
        if (all_ > 1) (ax, ay) = (ax / all_, ay / all_);
        double fast = Math.Min(Pace, kind.Hops != null ? kind.Speed * 1.3 : Pace) * Body.Drag;
        (mob.PushX, mob.PushY) = (mob.PushX + ax * fast, mob.PushY + ay * fast);
    }

    /// <summary>
    /// How much room one that goes round somebody has before it comes to another that is after them too: going the one way about (its mind's way 1), and going the other. A quarter of the way round is 1, and all of it, with nobody else there, 4.
    /// </summary>
    internal static (double Plus, double Minus) Room(Mob mob, Body about, GameSession s)
    {
        double vx = mob.Body.X - about.X, vy = mob.Body.Y - about.Y, plus = 4, minus = 4;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (o == mob || !o.Alive || o.State is not (MobState.Chase or MobState.Attack or MobState.Stagger) || Far2(o, mob) > Near * World.TS * Near * World.TS) continue;
            double ox = o.Body.X - about.X, oy = o.Body.Y - about.Y, round = Quarters(vx * ox + vy * oy, vx * oy - vy * ox);
            // One right in front of the other: to one side each, by their numbers.
            if (round is < 0.01 or > 3.99) round = mob.Id < o.Id ? 0.01 : 3.99;
            (plus, minus) = (Math.Min(plus, 4 - round), Math.Min(minus, round));
        }
        return (plus, minus);
    }

    // The way to a place as quarters of the whole way round, from 0 to 4: near enough an angle, and the same on every machine.
    static double Quarters(double x, double y)
    {
        double all = Math.Abs(x) + Math.Abs(y);
        if (all < 1e-9) return 0;
        double part = y / all;
        return x < 0 ? 2 - part : y < 0 ? 4 + part : part;
    }

    /// <summary>True if somebody of the wild is within so many art pixels of a place, but for one of them: or is just coming down there.</summary>
    internal static bool Taken(Mob but, double x, double y, GameSession s)
    {
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            Mob o = all[i];
            if (o == but || !o.Alive || o.Kind.Critter) continue;
            double touch = (but.HurtRadius + o.HurtRadius) * Broad, dx = o.Body.X - x, dy = o.Body.Y - y;
            if (o.Kind.Hops is { } hops && o.Hop.For > hops.Squats && o.Hop.For < hops.Squats + hops.Air)
            {
                double left = (hops.Squats + hops.Air - o.Hop.For) * hops.Whole / hops.Air;
                (dx, dy) = (dx + o.Hop.X * left, dy + o.Hop.Y * left);
            }
            if (dx * dx + dy * dy < touch * touch) return true;
        }
        return false;
    }

    internal static double Far2(Being a, Being b) => (a.Body.X - b.Body.X) * (a.Body.X - b.Body.X) + (a.Body.Y - b.Body.Y) * (a.Body.Y - b.Body.Y);
}
