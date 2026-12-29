// The watchers (milestone 29, decision 0219; the owner chose them of picture 122, 29 December 2026, and was told how they are: they only move while one is not looking). Six hooded figures of stone stand along a hall, and at its far end there is a chest. One looks where one points: whatever stands there is stone, whoever is anywhere else comes
// a tile nearer, and another. Beside somebody who does not look round for half a second it strikes. Once the chest has been opened they are a good deal quicker. They never leave their hall; and when nobody is in it they go back to where they belong.
//
// They go by whole tiles, as the hall is laid, and stand on them as stone does: nobody walks through one, and nothing harms one. Nothing here draws a chance.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Watchers(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long one takes to go a tile and stands after it, in seconds; and the same once the chest is open.</summary>
    public const double Goes = 0.40, Stands = 0.44, GoesFast = 0.28, StandsFast = 0.20;

    /// <summary>How wide one looks, as the cosine of half of it (some 42 degrees to either side), and how far, in art pixels.</summary>
    public const double Wide = 0.74, Far = 15 * TS;

    /// <summary>How long one has to stand beside somebody before it strikes, how hard that is, how far it throws them, and how long it stands after it; how long any that was looked at stands before it stirs again; and how many come right up to somebody at once: the others stand off.</summary>
    public const double Waits = 0.8, Harm = 22, Push = 320, After = 2.2, Hesitates = 0.4;
    public const int AtOnce = 2;

    /// <summary>For how long nobody has to be there before they go home.</summary>
    public const double HomeAfter = 1.6;

    /// <summary>Half of how broad and how deep one is on the floor, in art pixels.</summary>
    public const double HalfAcross = 7.5, HalfDown = 6.5;

    readonly GameSession s = session;
    readonly List<WatchHall> halls = [];
    (int Cx, int Cy)? looked;

    /// <summary>Which way somebody looks: where they last pointed that was not at themselves.</summary>
    public double GazeX { get; private set; }
    public double GazeY { get; private set; } = 1;

    public IReadOnlyList<WatchHall> Halls => halls;

    /// <summary>What there is to be seen and heard: what, where in art pixels, and which of them.</summary>
    public event Action<WatchMoment, double, double, int>? Told;

    /// <summary>True once the chest of a hall is open, or gone.</summary>
    public bool Awake(WatchHall hall)
    {
        int x = hall.X + WatcherPlan.ChestX + 1, y = hall.Y + WatcherPlan.ChestY;
        return !Tiles.IsHomeChest(s.World.GetTile(TileLayer.Object, x, y)) || Tiles.SealOf(s.World.GetState(TileLayer.Object, x, y)) < 0;
    }

    /// <summary>The hall somebody is in, if it is one of these.</summary>
    public WatchHall? In()
    {
        (int x, int y) = Feet();
        foreach (WatchHall hall in halls)
            if (hall.Here && WatcherPlan.Within(x - hall.X, y - hall.Y)) return hall;
        return null;
    }

    (int X, int Y) Feet() => (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));

    /// <summary>One tick, after the player has moved.</summary>
    public void Step(double dt)
    {
        double gx = s.Input.AimX - s.Player.Body.X, gy = s.Input.AimY - s.Player.Body.Y, g = Math.Sqrt(gx * gx + gy * gy);
        if (g > 5) (GazeX, GazeY) = (gx / g, gy / g);
        if (s.Generation.Plan is not { } plan) return;
        (int, int) chunk = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        if (looked != chunk)
        {
            looked = chunk;
            int x = Num.FloorToInt(s.Player.Body.X / TS), y = Num.FloorToInt(s.Player.Body.Y / TS);
            foreach (Laid laid in plan.PlacedIn(x - Rings.Ready, y - Rings.Ready, x + Rings.Ready, y + Rings.Ready))
                if (plan.Structures.All[laid.Kind].Kind.Name == "watchers" && !Has(laid.X, laid.Y)) halls.Add(new WatchHall { X = laid.X, Y = laid.Y });
        }
        for (int k = 0; k < halls.Count; k++)
        {
            WatchHall hall = halls[k];
            if (!hall.Here)
            {
                if (Rings.Within(s.Player.Body, hall.X, hall.Y, WatcherPlan.Wide, WatcherPlan.High, Rings.Ready) && s.World.GetTile(TileLayer.Ground, hall.X + 1, hall.Y + 1) != Tiles.None && s.World.GetTile(TileLayer.Ground, hall.X + WatcherPlan.Wide - 2, hall.Y + WatcherPlan.High - 4) != Tiles.None) Arrives(hall);
            }
            else if (!Rings.Within(s.Player.Body, hall.X, hall.Y, WatcherPlan.Wide, WatcherPlan.High, Rings.Leaves)) (hall.Here, hall.Empty) = (false, 0);
            else StepHall(hall, dt);
            if (!hall.Here) hall.Folk.Clear();
        }
    }

    bool Has(int x, int y)
    {
        foreach (WatchHall hall in halls)
            if (hall.X == x && hall.Y == y) return true;
        return false;
    }

    static void Arrives(WatchHall hall)
    {
        (hall.Here, hall.Empty) = (true, HomeAfter);
        hall.Folk.Clear();
        foreach ((int x, int y, SpotWay looks) in WatcherPlan.Posts) hall.Folk.Add(new Watcher { X = hall.X + x, Y = hall.Y + y, FromX = hall.X + x, FromY = hall.Y + y, Looks = looks, Rest = 0.4 });
    }

    void StepHall(WatchHall hall, double dt)
    {
        (int px, int py) = Feet();
        bool inside = WatcherPlan.Within(px - hall.X, py - hall.Y) && s.Player.Alive, awake = Awake(hall);
        hall.Empty = inside ? 0 : hall.Empty + dt;
        for (int k = 0; k < hall.Folk.Count; k++)
        {
            Watcher w = hall.Folk[k];
            bool seen = Looks(w.AtX, w.AtY);
            if (seen && !w.Seen && w.Gone < 1) Tell(WatchMoment.Stops, w.AtX, w.AtY, k);
            w.Seen = seen;
            if (!seen)
            {
                if (w.Gone < 1) w.Gone = Math.Min(1, w.Gone + dt / (awake ? GoesFast : Goes));
                else if (inside) Comes(hall, w, k, px, py, awake, dt);
                else if (hall.Empty > HomeAfter) GoesHome(hall, w, k, dt);
            }
            else (w.Near, w.Rest) = (0, Math.Max(w.Rest, Hesitates));
            StandsInTheWay(w);
        }
    }

    /// <summary>Whether somebody looks at a place: near enough, and no farther to a side of where they point than they see.</summary>
    public bool Looks(double x, double y)
    {
        double dx = x - s.Player.Body.X, dy = y - s.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        return s.Player.Alive && far < Far && dx * GazeX + dy * GazeY >= Wide * far;
    }

    // Nearer by a tile; or, beside them already, a moment, and then it strikes.
    void Comes(WatchHall hall, Watcher w, int k, int px, int py, bool awake, double dt)
    {
        Faces(w, s.Player.Body.X, s.Player.Body.Y);
        int dx = Math.Abs(w.X - px), dy = Math.Abs(w.Y - py);
        w.Rest -= dt;
        if (dx <= 1 && dy <= 1)
        {
            w.Pose = 2;
            if (w.Rest > 0) return;
            w.Near += dt;
            if (w.Near < Waits) return;
            (w.Near, w.Rest) = (0, After);
            double ax = s.Player.Body.X - w.AtX, ay = s.Player.Body.Y - w.AtY, a = Math.Max(1, Math.Sqrt(ax * ax + ay * ay));
            s.Sounds.At(Cues.WatcherStrikes, w.AtX, w.AtY);
            Tell(WatchMoment.Strikes, w.AtX, w.AtY, k);
            s.Fighting.Land(s.Player, new Hit(Harm, ax / a * Push, ay / a * Push, null));
            // The others wait a moment, to see what comes of it.
            foreach (Watcher other in hall.Folk)
                if (other != w) (other.Near, other.Rest) = (0, Math.Max(other.Rest, After * 0.5));
            return;
        }
        w.Near = 0;
        if (w.Rest > 0) return;
        if (Way(hall, w, px, py) is not { } to)
        {
            w.Rest = 0.2;
            return;
        }
        Sets(w, k, to, awake);
        int left = Math.Max(Math.Abs(to.X - px), Math.Abs(to.Y - py));
        w.Pose = left <= 2 ? 2 : left <= 5 ? 1 : 0;
    }

    void GoesHome(WatchHall hall, Watcher w, int k, double dt)
    {
        (int x, int y, SpotWay looks) = WatcherPlan.Posts[k];
        (x, y) = (x + hall.X, y + hall.Y);
        w.Rest -= dt;
        if (w.Rest > 0) return;
        w.Pose = 0;
        if (w.X == x && w.Y == y)
        {
            w.Looks = looks;
            return;
        }
        if (Way(hall, w, x, y) is not { } to)
        {
            w.Rest = 0.3;
            return;
        }
        Faces(w, (to.X + 0.5) * TS, (to.Y + 0.5) * TS);
        Sets(w, k, to, false);
    }

    void Sets(Watcher w, int k, (int X, int Y) to, bool awake)
    {
        (w.FromX, w.FromY, w.X, w.Y, w.Gone, w.Rest) = (w.X, w.Y, to.X, to.Y, 0, (awake ? StandsFast : Stands) + 0.02 * (k % 3));
        s.Sounds.At(Cues.WatcherScrapes, w.AtX, w.AtY);
        Tell(WatchMoment.Scrapes, w.AtX, w.AtY, k);
    }

    // The next tile on its way there, inside the hall and with nobody on it; or, if that is taken, one beside it that is no farther off.
    (int X, int Y)? Way(WatchHall hall, Watcher w, int toX, int toY)
    {
        if (!s.Wayfinding.Next(w.X, w.Y, toX, toY, out (int X, int Y) next)) return null;
        if (Free(hall, w, next.X, next.Y)) return next;
        int here = Math.Abs(w.X - toX) + Math.Abs(w.Y - toY);
        (int X, int Y)? best = null;
        int least = here + 1;
        for (int k = 0; k < 4; k++)
        {
            int x = w.X + (k == 0 ? 1 : k == 1 ? -1 : 0), y = w.Y + (k == 2 ? 1 : k == 3 ? -1 : 0), far = Math.Abs(x - toX) + Math.Abs(y - toY);
            if (far < least && Wayfinding.Open(s.World, x, y) && Free(hall, w, x, y)) (least, best) = (far, (x, y));
        }
        return best;
    }

    bool Free(WatchHall hall, Watcher w, int x, int y)
    {
        (int px, int py) = Feet();
        if (!WatcherPlan.Within(x - hall.X, y - hall.Y) || (px, py) == (x, y)) return false;
        int beside = 0;
        foreach (Watcher other in hall.Folk)
        {
            if (other == w) continue;
            if (other.X == x && other.Y == y || other.Gone < 1 && other.FromX == x && other.FromY == y) return false;
            if (Math.Abs(other.X - px) <= 1 && Math.Abs(other.Y - py) <= 1) beside++;
        }
        return beside < AtOnce || Math.Abs(x - px) > 1 || Math.Abs(y - py) > 1;
    }

    static void Faces(Watcher w, double x, double y)
    {
        double dx = x - w.AtX, dy = y - w.AtY;
        w.Looks = Math.Abs(dx) > Math.Abs(dy) * 1.05 ? dx > 0 ? SpotWay.East : SpotWay.West : dy > 0 ? SpotWay.South : SpotWay.North;
    }

    // It is stone: whoever walks into it, or is walked into, is put beside it; and if there is a wall there, on another side of it.
    void StandsInTheWay(Watcher w)
    {
        for (int turn = 0; turn < 2; turn++)
        {
            Body body = s.Player.Body;
            double dx = body.X - w.AtX, dy = body.Y - w.AtY, inX = HalfAcross + body.HalfW - Math.Abs(dx), inY = HalfDown + body.HalfH - Math.Abs(dy);
            if (inX <= 0.01 || inY <= 0.01) return;
            if (inX < inY == (turn == 0)) s.Player.Body.Move(s.World, dx >= 0 ? inX : -inX, 0);
            else s.Player.Body.Move(s.World, 0, dy >= 0 ? inY : -inY);
        }
    }

    void Tell(WatchMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    internal (WatchHall[] Halls, double GazeX, double GazeY) Keep() => ([.. halls], GazeX, GazeY);

    internal void Resume(WatchHall[] kept, double gazeX, double gazeY)
    {
        halls.Clear();
        halls.AddRange(kept);
        (GazeX, GazeY) = (gazeX, gazeY);
    }

    internal ulong Mixed(ulong h)
    {
        bool any = false;
        foreach (WatchHall hall in halls)
        {
            if (!hall.Here) continue;
            any = true;
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)hall.X << 32 | (uint)hall.Y), hall.Empty);
            foreach (Watcher w in hall.Folk) h = w.Mixed(h);
        }
        return any ? Hashing.Mix(Hashing.Mix(h, GazeX), GazeY) : h;
    }
}
