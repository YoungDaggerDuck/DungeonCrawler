// What goblins do in a camp that the raven thieves do not (Camps.cs is the hub; decision 0258; what the owner was told of it with the pictures of 31 December 2026, of which he said "Much better!": "Whoever is up there sees you first, wakes the rest and shoots down").
//
// They sleep in their huts, where nobody sees them and nobody can touch them, and their chief is in his by day too. As soon as somebody gives the alarm they come out at the door, one after another; the chief only once few of the others are left (decision 0263). With a hut broken over them they are out at once, and see stars.
// One of them is up in the tower. No blade gets there, but an arrow does. It sees farther than the others, all of them know when it does, and it shoots down. With the tower broken under it, or an arrow in it, it comes down.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Camps
{
    /// <summary>How much longer one up there takes over each shot than one on the ground: nothing is near it, and it is in no hurry.</summary>
    public const double TowerRests = 1.7;

    /// <summary>How far whoever is up in the tower sees, and how far they shoot, in tiles; and how high up they stand, in art pixels (tools/mockups/foes/towers.py has its floor there).</summary>
    public const double TowerSees = 14, TowerShoots = 9;

    /// <summary>And how far they see at night, while nobody has woken them all: less far than an arrow flies.</summary>
    public const double TowerSeesAtNight = 8;
    public const int TowerHigh = 29;

    /// <summary>What it does to one to come down with it, and for how long they lie there, in seconds; and how long whoever has had their hut broken over them stands and sees stars.</summary>
    public const double FallHarm = 12, FallsFor = 1.0, StarsFor = 1.0;

    // The tower of a camp, if it stands: its middle, and the line it stands on, in art pixels.
    (double X, double Foot)? TowerOf(Camp c) => c.Setting.Tower is { } t && s.World.GetTile(TileLayer.Object, c.X + t.X, c.Y + t.Y) == Tiles.GoblinTower ? ((c.X + t.X + 1) * TS, (c.Y + t.Y + 1) * TS) : null;

    /// <summary>The line on which the tower stands that one of them is up in, in art pixels: what it is drawn before.</summary>
    public double? StandsOver(Mob mob) => mob.Perched && Of(mob.Camp) is { } c ? TowerOf(c)?.Foot : null;

    // Which of a camp's homes has its west end there.
    static int HutAt(Camp c, int x) => Math.Max(0, Array.FindIndex(c.Setting.Homes, h => h.X == x));

    // Before a hut's door: where one goes in and comes out, in art pixels.
    (double X, double Y) DoorOf(Camp c, int home) => ((c.X + c.Setting.Homes[home].X + 1) * TS, (c.Y + c.Setting.Homes[home].Y + 1) * TS + 15);

    /// <summary>Where the door of the hut is in which one of them sleeps, in art pixels; nothing for one that is not in any.</summary>
    public (double X, double Y)? InHut(Mob mob) => mob.Inside && Of(mob.Camp) is { } c && c.Setting.Posts[mob.Post].Hut is > 0 and var hut ? DoorOf(c, hut - 1) : null;

    // Up it goes, before anybody sees it.
    void Climbs(Camp c, Mob mob)
    {
        if (TowerOf(c) is not { } t) return;
        (mob.Perched, mob.Asleep) = (true, false);
        (mob.Body.X, mob.Body.Y) = (t.X + 1, t.Foot - TowerHigh - mob.Body.HalfH);
        mob.BeginTick(0);
    }

    void GoesIn(Camp c, Mob mob, CampPost post)
    {
        CampThing hut = c.Setting.Homes[post.Hut - 1];
        (mob.Inside, mob.Asleep, mob.Wander) = (true, true, (0, 0, 0));
        (mob.Body.X, mob.Body.Y) = ((c.X + hut.X + 1) * TS, (c.Y + hut.Y) * TS);
        mob.Body.VX = mob.Body.VY = 0;
        mob.BeginTick(0);
        mob.LooksTo(SpotWay.South);
    }

    // Whether one that is in a hut stays there this tick: until it gets loud, or day.
    bool StaysIn(Camp c, Mob mob)
    {
        CampPost post = c.Setting.Posts[mob.Post];
        double wait = 0.25 + 0.55 * Math.Abs(mob.Own(3)) + post.Late;
        bool loud = c.Rings > 0 && c.Rings < RingsFor - wait || c.Alarm > wait;
        if (!loud && (Night || post.Act == CampAct.Within)) return true;
        // (A chief lets the others see to it, and comes when they have not managed it.)
        if (post.Last is { } few && Left(c, mob) > few) return true;
        ComesOut(c, mob, loud ? 0.3 : 0);
        return true;
    }

    /// <summary>How many others of somebody's camp are still on their feet.</summary>
    internal int OthersAfoot(Mob mob) => Of(mob.Camp) is { } c ? Left(c, mob) : 0;

    // How many of the others are left, but for whoever is up in the tower.
    int Left(Camp c, Mob but)
    {
        int left = 0;
        IReadOnlyList<Mob> mobs = s.Mobs.All;
        for (int k = 0; k < mobs.Count; k++)
            if (mobs[k] is { Alive: true, Perched: false } mob && mob != but && mob.Camp == c.Number) left++;
        return left;
    }

    // Out at the door.
    void ComesOut(Camp c, Mob mob, double stands)
    {
        int home = c.Setting.Posts[mob.Post].Hut - 1;
        (double x, double y) = DoorOf(c, home);
        // (Somebody has built before it, and it gets out where the hut stood: where that was is open once it is broken.)
        if (!Wayfinding.Open(s.World, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS)) || !HomeUp(c, home)) y = (c.Y + c.Setting.Homes[home].Y + 1) * TS - 2;
        (mob.Inside, mob.Asleep) = (false, false);
        (mob.Body.X, mob.Body.Y) = (x + 3 * mob.Own(6), y - mob.Body.HalfH);
        mob.BeginTick(0);
        mob.LooksTo(SpotWay.South);
        (mob.Held, mob.Rest) = (Math.Max(mob.Held, stands), Math.Max(mob.Rest, 0.7));
        if (stands <= 0) return;
        Tell(CampMoment.ComesOut, x, y, mob.Id);
        if (mob.Kind.Id == Creatures.GoblinChief)
        {
            s.Sounds.At(Cues.GoblinRoars, x, y);
            Tell(CampMoment.Roars, x, y, mob.Id);
            mob.Held = Math.Max(mob.Held, 0.8);
        }
    }

    // Before they move: whoever has no hut over them any more, and whoever has no tower under them.
    void StepHuts(Camp c)
    {
        IReadOnlyList<Mob> mobs = s.Mobs.All;
        for (int k = mobs.Count - 1; k >= 0; k--)
        {
            if (mobs[k] is not { Alive: true } mob || mob.Camp != c.Number) continue;
            if (mob.Inside && !HomeUp(c, c.Setting.Posts[mob.Post].Hut - 1))
            {
                ComesOut(c, mob, 0.1);
                Dazes(mob, StarsFor);
                Cries(c);
            }
            else if (mob.Perched && TowerOf(c) == null)
            {
                Topples(mob);
                Dazes(mob, FallsFor);
                Cries(c);
                s.Fighting.Land(mob, new Hit(FallHarm, 0, 0, s.Player, Within: true));
            }
        }
    }

    static void Dazes(Mob mob, double lasts)
    {
        mob.Enter(MobState.Chase);
        (mob.Mind, mob.Held, mob.Rest) = ((Ploy.Dazed, lasts, mob.Mind.Way, 0), Math.Max(mob.Held, lasts), Math.Max(mob.Rest, lasts + 0.3));
    }

    /// <summary>Down it comes, to the foot of the tower: because that is no more, or because it has been shot.</summary>
    internal void Topples(Mob mob)
    {
        mob.Perched = false;
        if (Of(mob.Camp) is not { } c || c.Setting.Tower is not { } at) return;
        double x = (c.X + at.X + 1) * TS + 2, y = (c.Y + at.Y + 1) * TS + 10;
        if (!Wayfinding.Open(s.World, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS))) y -= 12;
        (mob.Body.X, mob.Body.Y) = (x, y - mob.Body.HalfH);
        mob.Body.VX = mob.Body.VY = 0;
        mob.BeginTick(0);
        s.Sounds.At(Cues.GoblinTumbles, x, y);
        Tell(CampMoment.Tumbles, x, y, mob.Id);
    }

    // It is loud: whoever sleeps in the camp hears it.
    void Cries(Camp c) => c.Rings = Math.Max(c.Rings, RingsFor);

    /// <summary>A horn has been blown in a camp, or near one: whoever is in the huts has heard it.</summary>
    internal void HearsHorn(int number)
    {
        if (Of(number) is { } c) Cries(c);
    }

    /// <summary>One tick of the one up in the tower, with nobody seen or somebody: it looks about; it calls the others; it shoots as far as it can.</summary>
    internal MobState Watches(Mob mob, double dt)
    {
        if (Of(mob.Camp) is not { } c || TowerOf(c) is not { } t) return mob.State;
        Player player = s.Player;
        double dx = player.Body.X - t.X, dy = player.Body.Y - (t.Foot - TS), far = Math.Sqrt(dx * dx + dy * dy) / TS;
        bool sees = player.Alive && far < (Night && mob.State == MobState.Idle && c.Alarm <= 0 ? TowerSeesAtNight : TowerSees) && Collision.Clear(s.World, t.X, t.Foot - TS, player.Body.X, player.Body.Y);
        if (!sees)
        {
            mob.Unseen += dt;
            if (mob.State == MobState.Chase && mob.Unseen < Chase.GivesUpAfter) return MobState.Chase;
            mob.LooksTo(((s.TickNo / 150 + mob.Id) & 3) switch { 1 => SpotWay.East, 3 => SpotWay.West, _ => SpotWay.South });
            return MobState.Idle;
        }
        mob.Unseen = 0;
        if (mob.State == MobState.Idle)
        {
            Notices(mob);
            Cries(c);
            s.Sounds.At(Cues.GoblinYells, mob.Body.X, mob.Body.Y);
            mob.Rest = Math.Max(mob.Rest, 0.6);
            return MobState.Chase;
        }
        (double ax, double ay) = (player.Body.X - mob.Body.X, player.Body.Y - mob.Body.Y);
        if (mob.Rest > 0 || far > TowerShoots) return MobState.Chase;
        double n = Math.Max(1e-6, Math.Sqrt(ax * ax + ay * ay));
        mob.Strike = (ax / n, ay / n, false, false);
        return MobState.Attack;
    }

    // The fire in a hut, by its door: it burns while somebody lives there.
    void Kindles(Camp c, CampThing hut, bool lit)
    {
        int x = c.X + hut.X, y = c.Y + hut.Y;
        if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.GoblinHut) return;
        int own = Tiles.OwnOf(s.World.GetState(TileLayer.Object, x, y)), want = lit ? own & ~Tiles.HutCold : own | Tiles.HutCold;
        if (own == want) return;
        for (int north = 0; north < 2; north++)
            for (int east = 0; east < 2; east++) s.World.SetTile(TileLayer.Object, x + east, y - north, Tiles.GoblinHut, Tiles.PartState(Tiles.GoblinHut, east, north, want));
    }

    // What a folk that lived in a clearing before left standing there is gone when another moves in.
    void ThrowsOut(Camp c)
    {
        CampSetting other = c.Layout.Of(c.Folk == CampFolk.Goblins ? CampFolk.Ravens : CampFolk.Goblins);
        foreach (CampThing thing in other.Things)
        {
            TileKind kind = Tiles.Named(thing.Tile)!;
            if (kind.Id == Tiles.CampFire || !Tiles.IsOfACamp(kind.Id)) continue;
            for (int north = 0; north < kind.Deep; north++)
                for (int east = 0; east < kind.Wide; east++)
                    if (s.World.GetTile(TileLayer.Object, c.X + thing.X + east, c.Y + thing.Y - north) is var there && (there == kind.Id || kind.Id == Tiles.CampGate && there == Tiles.CampGateOut)) s.World.SetTile(TileLayer.Object, c.X + thing.X + east, c.Y + thing.Y - north, Tiles.None);
        }
    }
}
