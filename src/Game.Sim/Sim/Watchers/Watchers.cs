// The watchers (milestone 29, decision 0219; the owner chose them of picture 122, 29 December 2026, and was told how they are: they only move while one is not looking). Six hooded figures of stone stand along a hall, and at its far end there is a chest. One looks where one points: whatever stands there is stone, whoever is anywhere else comes
// a tile nearer, and another. Beside somebody who does not look round for half a second it strikes. Once the chest has been opened they are a good deal quicker. They never leave their hall; and when nobody is in it they go back to where they belong.
//
// The chest has a slow lock: it is turned a bit at a time, five times, and while one turns it one looks at the lock and at nothing else. As its lid goes up the lamps go out, two by two, from the far end to the way out; and in the dark one sees not half as far.
//
// Nobody is ever walled in by them: whoever looks at one and leans on it for a moment shoves it a tile further, if there is room behind it.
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
    public const double Goes = 0.38, Stands = 0.36, GoesFast = 0.28, StandsFast = 0.20;

    /// <summary>How wide one looks, as the cosine of half of it (some 42 degrees to either side), and how far, in art pixels.</summary>
    public const double Wide = 0.74, Far = 15 * TS;

    /// <summary>How long one has to stand beside somebody before it strikes, how hard that is, how far it throws them, and how long it stands after it; how long any that was looked at stands before it stirs again; and how many come right up to somebody at once: the others stand off.</summary>
    public const double Waits = 0.8, Harm = 22, Push = 320, After = 2.2, Hesitates = 0.4;
    public const int AtOnce = 2;

    /// <summary>How often the lock is turned before it opens, and how long each takes, in seconds; how long after its lid goes up the first lamps go out, and how long between two pairs; and how far one sees in the dark, in art pixels.</summary>
    public const int LockTurns = 5;
    public const double TurnsFor = 0.62, OutAfter = 0.45, OutEvery = 0.6, FarDark = 6.2 * TS;

    /// <summary>For how long somebody has to lean on one before it gives, and how long it then takes over a tile, in seconds.</summary>
    public const double LeansFor = 0.42, Shoved = 0.5;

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
        // (With their hands on the lock they look at that.)
        double gx = s.Input.AimX - s.Player.Body.X, gy = s.Input.AimY - s.Player.Body.Y, g = Math.Sqrt(gx * gx + gy * gy);
        if (g > 5 && !Turning) (GazeX, GazeY) = (gx / g, gy / g);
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
        hall.Turning = Math.Max(0, hall.Turning - dt);
        // Whoever goes away from the lock begins it again.
        if (hall.Turned > 0 && !awake && hall.Empty > 1) hall.Turned = 0;
        if (awake) GoesDark(hall, dt);
        for (int k = 0; k < hall.Folk.Count; k++)
        {
            Watcher w = hall.Folk[k];
            bool seen = Looks(w.AtX, w.AtY);
            if (seen && !w.Seen && w.Gone < 1) Tell(WatchMoment.Stops, w.AtX, w.AtY, k);
            w.Seen = seen;
            if (w.Gone < 1 && w.Pushed)
            {
                // (What moves it is whoever leans on it.)
                w.Gone = Math.Min(1, w.Gone + dt / Shoved);
                if (w.Gone >= 1) w.Pushed = false;
            }
            else if (!seen)
            {
                if (w.Gone < 1) w.Gone = Math.Min(1, w.Gone + dt / (awake ? GoesFast : Goes));
                else if (inside) Comes(hall, w, k, px, py, awake, dt);
                else if (hall.Empty > HomeAfter) GoesHome(hall, w, k, dt);
            }
            else (w.Near, w.Rest) = (0, Math.Max(w.Rest, Hesitates));
            StandsInTheWay(w);
            Leans(hall, w, k, dt);
        }
    }

    /// <summary>True while the player has their hands on the lock of the chest.</summary>
    public bool Turning
    {
        get
        {
            foreach (WatchHall hall in halls)
                if (hall.Here && hall.Turning > 0) return true;
            return false;
        }
    }

    /// <summary>E at the chest: its lock is turned once. It says whether that was the last of them, and it is open.</summary>
    internal bool Turns(int x, int y)
    {
        foreach (WatchHall hall in halls)
        {
            if (!hall.Here || y != hall.Y + WatcherPlan.ChestY || Math.Abs(x - hall.X - WatcherPlan.ChestX) > 1) continue;
            if (hall.Turning > 0.1) return false;
            hall.Turned++;
            hall.Turning = TurnsFor;
            double cx = (hall.X + WatcherPlan.ChestX + 1) * TS, cy = (hall.Y + WatcherPlan.ChestY + 1) * TS, dx = cx - s.Player.Body.X, dy = cy - 8 - s.Player.Body.Y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
            (GazeX, GazeY) = (dx / far, dy / far);
            s.Sounds.At(Cues.LockTurns(Math.Min(hall.Turned, LockTurns) - 1), cx, cy);
            Tell(WatchMoment.Turns, cx, cy, hall.Turned);
            if (hall.Turned < LockTurns) return false;
            hall.Turning = 0;
            return true;
        }
        // (One that has been carried off to somewhere else has nobody to keep it shut.)
        return true;
    }

    // Its lid is up: the lamps go out one pair after another, and it stays dark.
    void GoesDark(WatchHall hall, double dt)
    {
        int before = Out(hall.Dark);
        hall.Dark += dt;
        for (int k = before; k < Out(hall.Dark); k++)
        {
            (int x, int y) = (hall.X + WatcherPlan.Lamps[k].X, hall.Y + WatcherPlan.Lamps[k].Y);
            if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.TempleLamp) continue;
            s.World.SetTile(TileLayer.Object, x, y, Tiles.DeadLamp);
            if (k % 2 == 0) s.Sounds.At(Cues.WatchLampDies, (x + 3) * TS, (y + 0.5) * TS);
            Tell(WatchMoment.LampDies, (x + 0.5) * TS, (y + 1) * TS, k);
        }

        static int Out(double dark) => dark < OutAfter ? 0 : Math.Min(WatcherPlan.Lamps.Length, 2 * (1 + (int)((dark - OutAfter) / OutEvery)));
    }

    /// <summary>How far somebody sees in there now, in art pixels: not half as far once the lamps are out.</summary>
    public double Sees => In() is { } hall && hall.Dark > OutAfter + 2 * OutEvery ? FarDark : Far;

    /// <summary>Whether somebody looks at a place: near enough, and no farther to a side of where they point than they see.</summary>
    public bool Looks(double x, double y)
    {
        double dx = x - s.Player.Body.X, dy = y - s.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
        return s.Player.Alive && far < Sees && dx * GazeX + dy * GazeY >= Wide * far;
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

    // Whoever walks against one that stands still: after a moment it gives, and goes a tile on, if nothing is there.
    void Leans(WatchHall hall, Watcher w, int k, double dt)
    {
        double mx = s.Input.MoveX, my = s.Input.MoveY, dx = w.AtX - s.Player.Body.X, dy = w.AtY - s.Player.Body.Y;
        bool across = Math.Abs(mx) >= Math.Abs(my);
        // Right against it, and going that way.
        bool leans = w.Gone >= 1 && (across ? mx * dx > 0 && Math.Abs(mx) > 0.5 && Math.Abs(dx) < HalfAcross + s.Player.Body.HalfW + 1.2 && Math.Abs(dy) < HalfDown + 1 : my * dy > 0 && Math.Abs(my) > 0.5 && Math.Abs(dy) < HalfDown + s.Player.Body.HalfH + 1.2 && Math.Abs(dx) < HalfAcross + 1);
        w.Leant = leans ? w.Leant + dt : 0;
        if (w.Leant < LeansFor) return;
        w.Leant = 0;
        (int x, int y) = (w.X + (across ? Math.Sign(mx) : 0), w.Y + (across ? 0 : Math.Sign(my)));
        if (!Wayfinding.Open(s.World, x, y) || !WatcherPlan.Within(x - hall.X, y - hall.Y) || hall.Folk.Exists(o => o != w && (o.X, o.Y) == (x, y))) return;
        Sets(w, k, (x, y), false);
        (w.Pushed, w.Rest) = (true, 1.1);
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
            if (hall.Turned > 0 || hall.Dark > 0) h = Hashing.Mix(Hashing.Mix(Hashing.Mix(h, (ulong)(uint)hall.Turned), hall.Turning), hall.Dark);
            foreach (Watcher w in hall.Folk) h = w.Mixed(h);
        }
        return any ? Hashing.Mix(Hashing.Mix(h, GazeX), GazeY) : h;
    }
}
