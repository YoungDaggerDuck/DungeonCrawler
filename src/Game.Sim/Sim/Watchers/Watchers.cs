// The watchers (milestone 29, decision 0239; the owner chose them of picture 122, 29 December 2026, and said on the 30th: "Hall of watchers - instead they come alive after opening the chest"). Six hooded figures of stone stand along a hall, a lamp to each, and at its far end there is a chest. They are
// statues, whatever one does in there, until its lid goes up. Then the light goes out of the two lamps beside the chest and into the two figures there: they stir, shake off their dust, step down from their slabs and come. As those thin out, or after a while, the next two, and then the two by the door.
//
// Up they are creatures (Creatures.Watcher), slow and heavy; what they do in a fight is their line's. This file wakes them and knows which is which. When one falls its light goes back into its lamp, so the hall is the brighter the fewer there are, and with the last of them it is quiet, for good.
//
// They never leave their hall: a moment after nobody is in it any more they are stone again, each where it stood, and their lamps burn; and they stand there until somebody comes back in. Nothing here draws a chance.

using Engine;
using Game.Content;
using Game.Gen;
using Game.Worlds;

namespace Game.Sim;

public sealed class Watchers(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How long after the lid goes up the first two are woken; how long the light takes to one of them, and how long that one then stirs before it steps down. In seconds.</summary>
    public const double First = 0.7, Flies = 0.55, StirsFor = 0.95;

    /// <summary>The next two come once no more than so many are up, and never sooner than this after the last two; and after that long in any case. In seconds.</summary>
    public const int Few = 1;
    public const double Soonest = 3.0, Latest = 10;

    /// <summary>For how long nobody has to be there before they stiffen, in seconds; and how long the light then takes back to its lamp.</summary>
    public const double StiffensAfter = 0.5, Returns = 0.75;

    /// <summary>How far one goes with a foot, in art pixels.</summary>
    public const double Stride = 11;

    /// <summary>Half of how broad and how deep one is on the floor, in art pixels.</summary>
    public const double HalfAcross = 7.5, HalfDown = 6.5;

    readonly GameSession s = session;
    readonly List<WatchHall> halls = [];
    (int Cx, int Cy)? looked;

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
        (int x, int y) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        foreach (WatchHall hall in halls)
            if (hall.Here && WatcherPlan.Within(x - hall.X, y - hall.Y)) return hall;
        return null;
    }

    /// <summary>Which of its two feet one puts down next, and how much of the way to that is done: by where it is on the ground, so what is seen and what is heard are the same.</summary>
    public static double StepAt(Heading way, double x, double y) => (way switch { Heading.East => x, Heading.West => -x, Heading.South => y, _ => -y }) / Stride;

    /// <summary>One tick, after the creatures have moved.</summary>
    public void Step(double dt)
    {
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
                if (Rings.Within(s.Player.Body, hall.X, hall.Y, WatcherPlan.Wide, WatcherPlan.High, Rings.Ready) && s.World.GetTile(TileLayer.Ground, hall.X + 1, hall.Y + 1) != Tiles.None
                    && s.World.GetTile(TileLayer.Ground, hall.X + WatcherPlan.Wide - 2, hall.Y + WatcherPlan.High - 4) != Tiles.None) Arrives(hall);
            }
            else StepHall(hall, dt);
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
        (hall.Here, hall.Empty) = (true, 10);
        if (hall.Folk.Count > 0) return;
        foreach ((int x, int y, SpotWay looks) in WatcherPlan.Posts) hall.Folk.Add(new Watcher { X = (hall.X + x + 0.5) * TS, Y = (hall.Y + y + 0.5) * TS, Looks = looks, For = 10 });
    }

    void StepHall(WatchHall hall, double dt)
    {
        bool inside = s.Player.Alive && WatcherPlan.Within(Num.FloorToInt(s.Player.Body.X / TS) - hall.X, Num.FloorToInt(s.Player.Body.Y / TS) - hall.Y);
        hall.Empty = inside ? 0 : hall.Empty + dt;
        if (inside && Awake(hall))
        {
            hall.Since += dt;
            Calls(hall);
        }
        for (int k = 0; k < hall.Folk.Count; k++)
        {
            Watcher w = hall.Folk[k];
            w.For += dt;
            switch (w.Is)
            {
                case WatcherIs.Stone:
                    // One that was up already is woken again by whoever comes back in.
                    if (inside && k < 2 * hall.Pairs) Wakes(hall, w, k);
                    StandsInTheWay(w);
                    break;
                case WatcherIs.Stirs:
                    if (w.For >= 0 && w.For - dt < 0)
                    {
                        s.Sounds.At(Cues.WatcherStirs, w.X, w.Y);
                        Tell(WatchMoment.Stirs, w.X, w.Y, k);
                    }
                    StandsInTheWay(w);
                    if (hall.Empty > StiffensAfter) Stiffens(w, k, null);
                    else if (w.For >= StirsFor) StepsDown(w, k);
                    break;
                case WatcherIs.Up:
                    Goes(hall, w, k);
                    break;
            }
            // A lamp burns for each that is stone, or has fallen.
            if (w.Is is WatcherIs.Stone or WatcherIs.Fallen && w.For >= Returns && w.For - dt < Returns) LightsLamp(hall, k);
        }
        // Whoever is off far enough has left them to themselves.
        if (!Rings.Within(s.Player.Body, hall.X, hall.Y, WatcherPlan.Wide, WatcherPlan.High, Rings.Leaves)) hall.Here = false;
    }

    // The next two, if it is time for them.
    void Calls(WatchHall hall)
    {
        if (2 * hall.Pairs >= hall.Folk.Count) return;
        int up = 0;
        for (int k = 0; k < 2 * hall.Pairs; k++)
            if (hall.Folk[k].Is is WatcherIs.Up or WatcherIs.Stirs) up++;
        if (hall.Pairs == 0 ? hall.Since < First : hall.Since < Soonest || up > Few && hall.Since < Latest) return;
        (hall.Since, hall.Pairs) = (0, hall.Pairs + 1);
        if (hall.Pairs == 1) s.Sounds.At(Cues.WatchersWake, (hall.X + WatcherPlan.Wide / 2.0) * TS, (hall.Y + WatcherPlan.ChestY + 3) * TS);
        for (int k = 2 * hall.Pairs - 2; k < 2 * hall.Pairs; k++) Wakes(hall, hall.Folk[k], k);
    }

    // The light goes out of its lamp, and to it.
    void Wakes(WatchHall hall, Watcher w, int k)
    {
        if (w.Is != WatcherIs.Stone) return;
        (w.Is, w.For) = (WatcherIs.Stirs, -Flies);
        (int x, int y) = (hall.X + WatcherPlan.Lamps[k].X, hall.Y + WatcherPlan.Lamps[k].Y);
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.TempleLamp) s.World.SetTile(TileLayer.Object, x, y, Tiles.DeadLamp);
        s.Sounds.At(Cues.WatchLampDies, (x + 0.5) * TS, (y + 0.5) * TS);
        Tell(WatchMoment.LightGoes, (x + 0.5) * TS, (y + 1) * TS, k);
    }

    void StepsDown(Watcher w, int k)
    {
        Mob mob = s.Mobs.Spawn(Creatures.Watcher, w.X, w.Y);
        if (w.Health > 0) mob.Health = Math.Min(mob.MaxHealth, w.Health);
        mob.Face(w.Looks switch { SpotWay.East => 1, SpotWay.West => -1, _ => 0 }, w.Looks switch { SpotWay.South => 1, SpotWay.North => -1, _ => 0 });
        mob.Rest = 0.5 + 0.4 * (k % 2);
        mob.Enter(MobState.Chase);
        (w.Is, w.For, w.Mob, w.Health, w.Down) = (WatcherIs.Up, 0, mob.Id, 0, true);
        s.Sounds.At(Cues.WatcherSteps, w.X, w.Y);
        Tell(WatchMoment.StepsDown, w.X, w.Y, k);
    }

    // One that is up: it goes its way, and this only keeps up with it.
    void Goes(WatchHall hall, Watcher w, int k)
    {
        Mob? mob = null;
        IReadOnlyList<Mob> all = s.Mobs.All;
        for (int i = 0; i < all.Count && mob == null; i++)
            if (all[i].Id == w.Mob) mob = all[i];
        if (mob is not { Alive: true })
        {
            (w.Is, w.For, w.Mob) = (WatcherIs.Fallen, 0, 0);
            Tell(WatchMoment.Falls, w.X, w.Y, k);
            return;
        }
        // (It never goes out at the door.)
        if (!WatcherPlan.Within(Num.FloorToInt(mob.Body.X / TS) - hall.X, Num.FloorToInt(mob.Body.Y / TS) - hall.Y)) mob.Body.Move(s.World, w.X - mob.Body.X, w.Y - mob.Body.Y);
        int before = Num.FloorToInt(StepAt(mob.Heading, w.X, w.Y)), now = Num.FloorToInt(StepAt(mob.Heading, mob.Body.X, mob.Body.Y));
        bool walks = Math.Abs(mob.Body.X - w.X) + Math.Abs(mob.Body.Y - w.Y) < 6;
        (w.X, w.Y, w.Looks) = (mob.Body.X, mob.Body.Y, mob.Heading switch { Heading.East => SpotWay.East, Heading.West => SpotWay.West, Heading.North => SpotWay.North, _ => SpotWay.South });
        if (before != now && walks && mob.State == MobState.Chase)
        {
            s.Sounds.At(Cues.WatcherSteps, w.X, w.Y, 0.6);
            Tell(WatchMoment.Steps, w.X, w.Y, k);
        }
        bool struck = mob.State == MobState.Attack && mob.Strike.Landed;
        if (struck && !w.Struck) Tell(WatchMoment.Slams, w.X + mob.Strike.X * TS, w.Y + mob.Strike.Y * TS, k);
        w.Struck = struck;
        if (hall.Empty > StiffensAfter) Stiffens(w, k, mob);
    }

    void Stiffens(Watcher w, int k, Mob? mob)
    {
        if (mob != null)
        {
            w.Health = mob.Health < mob.MaxHealth ? mob.Health : 0;
            s.Mobs.LetGo(mob);
        }
        (w.Is, w.For, w.Mob, w.Struck) = (WatcherIs.Stone, 0, 0, false);
        s.Sounds.At(Cues.WatcherStirs, w.X, w.Y, 0.6);
        Tell(WatchMoment.Stiffens, w.X, w.Y, k);
    }

    void LightsLamp(WatchHall hall, int k)
    {
        (int x, int y) = (hall.X + WatcherPlan.Lamps[k].X, hall.Y + WatcherPlan.Lamps[k].Y);
        if (s.World.GetTile(TileLayer.Object, x, y) == Tiles.DeadLamp) s.World.SetTile(TileLayer.Object, x, y, Tiles.TempleLamp);
        // (Those whose light is back already: each burns a note higher than the last.)
        int back = 0;
        foreach (Watcher w in hall.Folk)
            if (w.Is == WatcherIs.Fallen && w.For >= Returns) back++;
        s.Sounds.At(Cues.WatchLamp(hall.Folk[k].Is == WatcherIs.Fallen ? Math.Clamp(back - 1, 0, hall.Folk.Count - 1) : 0), (x + 0.5) * TS, (y + 0.5) * TS);
        Tell(WatchMoment.LampBurns, (x + 0.5) * TS, (y + 1) * TS, k);
        if (back == hall.Folk.Count) Tell(WatchMoment.Quiet, (hall.X + WatcherPlan.Wide / 2.0) * TS, (hall.Y + WatcherPlan.High / 2.0) * TS, k);
    }

    // It is stone: whoever walks into it, or is walked into, is put beside it; and if there is a wall there, on another side of it.
    void StandsInTheWay(Watcher w)
    {
        for (int turn = 0; turn < 2; turn++)
        {
            Body body = s.Player.Body;
            double dx = body.X - w.X, dy = body.Y - w.Y, inX = HalfAcross + body.HalfW - Math.Abs(dx), inY = HalfDown + body.HalfH - Math.Abs(dy);
            if (inX <= 0.01 || inY <= 0.01) return;
            if (inX < inY == (turn == 0)) s.Player.Body.Move(s.World, dx >= 0 ? inX : -inX, 0);
            else s.Player.Body.Move(s.World, 0, dy >= 0 ? inY : -inY);
        }
    }

    void Tell(WatchMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    internal WatchHall[] Keep() => [.. halls];

    internal void Resume(WatchHall[] kept)
    {
        halls.Clear();
        halls.AddRange(kept);
    }

    internal ulong Mixed(ulong h)
    {
        foreach (WatchHall hall in halls)
        {
            if (!hall.Here && hall.Pairs == 0) continue;
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)hall.X << 32 | (uint)hall.Y), hall.Empty);
            h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)hall.Pairs | (hall.Here ? 1UL << 8 : 0)), hall.Since);
            foreach (Watcher w in hall.Folk) h = w.Mixed(h);
        }
        return h;
    }
}
