// Riding a mine cart (milestone 29, decision 0214; the owner chose it on 29 December 2026: "Get in the cart and it takes you through the dark, over whatever stands on the rails"). E at a cart that stands on rails, and the player is in it: it starts off by itself the longer way, runs by
// itself, is pushed along and held back with the keys that walk, and takes corners as the rails do; where they part, whichever way is pressed. Whoever stands on the rails is run over. E again and one jumps out, and the cart rolls on until it stops. It cannot leave its rails: it ends where they do, or
// where something stands on them, with a bump.
//
// A cart that stands is a tile (mine-cart), and so is everything else about it; only one that moves is kept here, saved and hashed.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Riding(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How fast it runs by itself and how fast when it is pushed, in art pixels a second; how fast it gains, and loses with nobody in it, and held back.</summary>
    public const double Runs = 118, Fastest = 176, Gains = 62, Slows = 70, Brakes = 190;

    /// <summary>What being run over does: so much, and so much more to an art pixel a second; and from how slow on it does nothing.</summary>
    public const double Harm = 6, HarmBySpeed = 0.24, Harmless = 36;

    /// <summary>How near its middle a jar must hang to be shaken awake, in tiles.</summary>
    public const int Wakes = 3;

    /// <summary>How fast it must be to go through boards at once, to go through ones that have cracked, and to fly over where its rails are gone; and over how many tiles of nothing it does (decision 0232).</summary>
    public const double BreaksFrom = 138, BreaksCrackedFrom = 84, LeapsFrom = 104;
    public const int LeapsOver = 4;

    readonly GameSession s = session;
    Ride? ride;

    // Who has been run over since it last stood still, so that nobody is twice in one go.
    readonly List<int> over = [];

    /// <summary>The cart that moves; nothing while none does.</summary>
    public Ride? Now => ride;

    /// <summary>True while the player is in it.</summary>
    public bool Holds => ride is { Ridden: true };

    /// <summary>What there is to be seen and heard of it: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<RideMoment, double, double, double>? Told;

    // ---- getting in ----

    /// <summary>Gets into the cart on a tile. It says whether anything came of it.</summary>
    internal bool Boards(int x, int y)
    {
        if (ride != null || s.World.GetTile(TileLayer.Object, x, y) != Tiles.MineCart || !Rails.At(s.World, x, y)) return false;
        // The longer way first: where most rail lies before it.
        int joins = Rails.Joins(s.World, x, y), best = -1, most = -1;
        for (int way = 0; way < 4; way++)
            if ((joins >> way & 1) != 0 && Reach(x, y, way) is var far && far > most) (best, most) = (way, far);
        if (best < 0) best = 0;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        // It comes onto its tile from behind, or round the corner if that is where the rail comes from.
        int from = Behind(x, y, best);
        ride = new Ride { X = x, Y = y, In = from, Out = best, Ridden = true, Along = (from == best ? TS : Math.PI / 4 * TS) / 2 };
        over.Clear();
        Seat();
        s.Sounds.At(Cues.CartBoards, s.Player.Body.X, s.Player.Body.Y);
        Tell(RideMoment.GetsIn, 0);
        return true;
    }

    /// <summary>Tips the ore out of a full one. It says whether anything came of it.</summary>
    internal bool Tips(int x, int y)
    {
        if (s.World.GetTile(TileLayer.Object, x, y) != Tiles.MineCartFull) return false;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.MineCart, Rails.YawAt(s.World, x, y));
        double fx = (x + 0.5) * TS, fy = (y + 0.9) * TS;
        s.Shore.Spills("mine-cart", fx, fy);
        s.Sounds.At(Cues.CartTips, fx, fy);
        Told?.Invoke(RideMoment.Tips, fx, fy, 0);
        return true;
    }

    // How much rail lies one way from a tile, as a cart would follow it.
    int Reach(int x, int y, int way)
    {
        int far = 0;
        (int X, int Y) at = (x, y);
        int? on = way;
        while (on is { } go && far < 240)
        {
            at = (at.X + Rails.Ways[go].X, at.Y + Rails.Ways[go].Y);
            if (!Rails.At(s.World, at.X, at.Y) || at == (x, y)) break;
            far++;
            on = Rails.Out(s.World, at.X, at.Y, go);
        }
        return far;
    }

    // The way something goes as it comes onto a tile it is to leave by a side: from straight behind if there is rail, or round a corner from the only other side that has some.
    int Behind(int x, int y, int leaves)
    {
        int joins = Rails.Joins(s.World, x, y);
        if ((joins >> ((leaves + 2) & 3) & 1) != 0) return leaves;
        for (int k = 1; k <= 3; k += 2)
            if ((joins >> ((leaves + k) & 3) & 1) != 0) return (leaves + k + 2) & 3;
        return leaves;
    }

    // ---- on the way ----

    /// <summary>One tick, before anybody else moves.</summary>
    public void Step(in PlayerInput input, double dt)
    {
        if (ride is not { } r) return;
        r = r with { For = r.For + dt };
        if (r.Ridden && !s.Player.Alive) r = r with { Ridden = false };
        // In the air nothing can be done about it.
        if (r.Flies > 0)
        {
            ride = Moved(r, r.Speed * dt, input);
            if (ride is { Ridden: true }) Seat();
            return;
        }
        if (r.Ridden && input.InteractPressed && r.For > 0.35)
        {
            ride = r;
            GetsOut();
            r = ride;
        }
        double push = 0;
        if (r.Ridden)
        {
            (_, _, double dx, double dy) = r.Place;
            push = input.MoveX * dx + input.MoveY * dy;
            if (r.Stands && Math.Abs(push) > 0.3) r = r with { Stands = false };
        }
        // Whoever is in it holds it back until it stands, and then it goes the other way.
        double wants = !r.Ridden || r.Stands ? 0 : push > 0.3 ? Fastest : push < -0.3 ? 0 : Runs;
        double speed = r.Speed < wants ? Math.Min(wants, r.Speed + Gains * (push > 0.3 ? 1.5 : 1) * dt) : Math.Max(wants, r.Speed - (push < -0.3 ? Brakes : r.Ridden && !r.Stands ? 26 : Slows) * dt);
        r = r with { Speed = speed };
        if (r.Ridden && push < -0.3 && speed <= 0) r = Turned(r) with { Speed = 6 };
        ride = Moved(r, speed * dt, input);
        if (ride is not { } now) return;
        RunsOver(now);
        if (now.Ridden) Seat();
        else if (now.Speed <= 1) Comes(now);
    }

    // So far on, from tile to tile.
    Ride Moved(Ride r, double by, in PlayerInput input)
    {
        double along = r.Along + by;
        while (true)
        {
            // It goes no further than the middle of a tile with nothing for it after that.
            (int nx, int ny) = (r.X + Rails.Ways[r.Out].X, r.Y + Rails.Ways[r.Out].Y);
            // (How much of nothing there is before it that it flies over: at a good speed off the end of its rails, and what is left of it once it is in the air.)
            int gap = r.Flies > 0 ? r.Flies - r.Over : r.Speed >= LeapsFrom ? Gap(nx, ny, r.Out) : 0;
            bool there = along >= r.Long / 2, boards = s.World.GetTile(TileLayer.Object, nx, ny) == Tiles.MineBoards;
            bool goes = r.Flies > 0 || gap > 0 || Rails.At(s.World, nx, ny) && (!Stopped(nx, ny) || boards && Through(nx, ny, r.Speed, there));
            if (goes && boards && there) r = r with { Speed = r.Speed * 0.93 };
            if (!goes && along >= r.Long / 2)
            {
                double fast = r.Speed;
                r = r with { Along = r.Long / 2 };
                if (fast < 14) return r with { Speed = 0, Stands = r.Ridden };
                (double x, double y, _, _) = r.Place;
                s.Sounds.At(Cues.CartBumps, x, y, Math.Clamp(fast / 120, 0.3, 1));
                Told?.Invoke(RideMoment.Bumps, x, y, fast);
                over.Clear();
                return Turned(r) with { Speed = fast * 0.22, Stands = r.Ridden };
            }
            if (along < r.Long) return r with { Along = along };
            along -= r.Long;
            if (gap > 0)
            {
                // Off the end of the rails, and on over nothing.
                if (r.Flies == 0)
                {
                    r = r with { Flies = gap, Over = 0 };
                    (double lx, double ly, _, _) = r.Place;
                    s.Sounds.At(Cues.CartLeaps, lx, ly);
                    Told?.Invoke(RideMoment.Leaps, lx, ly, r.Speed);
                }
                r = r with { X = nx, Y = ny, In = r.Out, Over = r.Over + 1 };
                continue;
            }
            if (r.Flies > 0)
            {
                r = r with { Flies = 0, Over = 0 };
                s.Sounds.At(Cues.CartLands, (nx + 0.5) * TS, (ny + 0.5) * TS);
                Told?.Invoke(RideMoment.Lands, (nx + 0.5) * TS, (ny + 0.5) * TS, r.Speed);
            }
            int came = r.Out, leans = -1;
            // Where the rails part, the way that is pressed.
            if (r.Ridden)
                for (int way = 0; way < 4; way++)
                    if (way != came && way != ((came + 2) & 3) && input.MoveX * Rails.Ways[way].X + input.MoveY * Rails.Ways[way].Y > 0.5) leans = way;
            r = r with { X = nx, Y = ny, In = came, Out = Rails.Out(s.World, nx, ny, came, leans) ?? came };
            (double px, double py, _, _) = r.Place;
            s.Sounds.At(Cues.CartRolls, px, py, Math.Clamp(r.Speed / 150, 0.15, 1));
            if (r.In != r.Out && r.Speed > 100) s.Sounds.At(Cues.CartSqueals, px, py, 0.4);
            Told?.Invoke(RideMoment.Rolls, px, py, r.Speed);
            Shakes(r.X, r.Y);
        }
    }

    // Over how many tiles of nothing a cart would fly from here on, going some way, to come down on rails again: none if there is rail, or floor, or nothing beyond.
    int Gap(int x, int y, int way)
    {
        for (int n = 0; n <= LeapsOver; n++)
        {
            (int tx, int ty) = (x + n * Rails.Ways[way].X, y + n * Rails.Ways[way].Y);
            if (Rails.At(s.World, tx, ty)) return Stopped(tx, ty) ? 0 : n;
            if (s.World.IsWall(tx, ty) || s.World.GetTile(TileLayer.Ground, tx, ty) != Tiles.None || s.World.GetTile(TileLayer.Floor, tx, ty) != Tiles.None) return 0;
        }
        return 0;
    }

    // Boards on the rails (decision 0232): fast enough, and it goes through them. Not fast enough, and it runs into them; but they have cracked, and do not hold it a second time.
    bool Through(int x, int y, double fast, bool there)
    {
        bool cracked = s.World.GetState(TileLayer.Object, x, y) > 0;
        if (fast >= (cracked ? BreaksCrackedFrom : BreaksFrom))
        {
            if (there) BoardsBreak(x, y, fast);
            return true;
        }
        if (!there || fast < 40 || cracked) return false;
        s.World.SetTile(TileLayer.Object, x, y, Tiles.MineBoards, 1);
        Told?.Invoke(RideMoment.Cracks, (x + 0.5) * TS, (y + 1) * TS, fast);
        s.Note(new Note(NoteKind.Told, "The boards have cracked. Again, and faster!"));
        return false;
    }

    /// <summary>Boards across a gallery go to pieces: a cart through them, or a pick.</summary>
    internal void BoardsBreak(int x, int y, double fast)
    {
        s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
        for (int e = -1; e <= 1; e += 2)
            if (s.World.GetTile(TileLayer.Object, x + e, y) == Tiles.MineBoardsSide) s.World.SetTile(TileLayer.Object, x + e, y, Tiles.MineBoardsLeft, (byte)(e < 0 ? 0 : 1));
        s.Sounds.At(Cues.CartCrashes, (x + 0.5) * TS, (y + 1) * TS);
        if (fast > 0) s.Drops.Burst(Items.Wood, 3 + s.Random.Below(4), (x + 0.5) * TS, (y + 1.4) * TS);
        Told?.Invoke(RideMoment.Crashes, (x + 0.5) * TS, (y + 1) * TS, fast);
    }

    // The same cart on the same spot, going the other way.
    static Ride Turned(Ride r) => r with { In = (r.Out + 2) & 3, Out = (r.In + 2) & 3, Along = r.Long - r.Along };

    // Whether something stands on a tile that a cart does not go through: anything that stops feet.
    bool Stopped(int x, int y)
    {
        ushort stands = s.World.GetTile(TileLayer.Object, x, y);
        return stands != Tiles.None && Tiles.Of(stands).Blocks;
    }

    // Jars that hang near where it goes by are shaken awake.
    void Shakes(int x, int y)
    {
        for (int j = -Wakes; j <= Wakes; j++)
            for (int i = -Wakes; i <= Wakes; i++)
                if (Tiles.Awake(s.World.GetTile(TileLayer.Object, x + i, y + j)) != Tiles.None) WakesJar(x + i, y + j);
    }

    /// <summary>A jar of dust over the rails, shaken: it is awake for a while (the growth table turns it back).</summary>
    internal void WakesJar(int x, int y)
    {
        s.World.SetTile(TileLayer.Object, x, y, Tiles.Awake(s.World.GetTile(TileLayer.Object, x, y)));
        s.Sounds.At(Cues.JarWakes, (x + 0.5) * TS, (y + 1) * TS, 0.7);
        Told?.Invoke(RideMoment.JarWakes, (x + 0.5) * TS, (y + 1) * TS, 0);
    }

    void RunsOver(Ride r)
    {
        if (r.Speed < Harmless) return;
        (double x, double y, double dx, double dy) = r.Place;
        for (int k = s.Mobs.All.Count - 1; k >= 0; k--)
        {
            Mob mob = s.Mobs.All[k];
            if (!mob.Alive || mob.Kind.Critter || over.Contains(mob.Id)) continue;
            double ex = mob.Body.X - x, ey = mob.Body.Y - y, ahead = ex * dx + ey * dy, off = ex * -dy + ey * dx;
            if (ahead is < -8 or > 16 || Math.Abs(off) > 9 + mob.Body.HalfW) continue;
            over.Add(mob.Id);
            if (over.Count > 24) over.RemoveAt(0);
            double side = off >= 0 ? 1 : -1, hard = 90 + r.Speed * 0.7;
            s.Fighting.Land(mob, new Hit(Harm + r.Speed * HarmBySpeed, (dx * 0.55 - dy * side * 0.8) * hard, (dy * 0.55 + dx * side * 0.8) * hard, s.Player));
            s.Sounds.At(Cues.CartHits, mob.Body.X, mob.Body.Y);
            Told?.Invoke(RideMoment.RunsOver, mob.Body.X, mob.Body.Y, r.Speed);
        }
    }

    // The player goes where it does.
    void Seat()
    {
        (double x, double y, double dx, double dy) = ride!.Place;
        s.Player.Rides(x, y - s.Player.Body.HalfH + 2, dx, dy);
    }

    // ---- getting out ----

    void GetsOut()
    {
        Ride r = ride!;
        (double x, double y, double dx, double dy) = r.Place;
        // To a side, the one they lean to first; else behind it, else before it.
        (int, int)[] sides = dx * dx >= dy * dy ? [(0, 1), (0, -1), (-Math.Sign(dx), 0), (Math.Sign(dx), 0)] : [(1, 0), (-1, 0), (0, -Math.Sign(dy)), (0, Math.Sign(dy))];
        foreach ((int i, int j) in sides)
        {
            (int tx, int ty) = (Num.FloorToInt(x / TS) + i, Num.FloorToInt(y / TS) + j);
            if (Body.Blocked(s.World, tx, ty)) continue;
            s.Player.StandAt((tx + 0.5) * TS, (ty + 0.5) * TS);
            s.Player.LookTo(i, j);
            break;
        }
        ride = r with { Ridden = false, Stands = false };
        s.Sounds.At(Cues.CartLeft, x, y);
        Told?.Invoke(RideMoment.GetsOut, x, y, r.Speed);
    }

    // It stands still with nobody in it, and is a tile again: where it is, or on the nearest bare rail.
    void Comes(Ride r)
    {
        for (int far = 0; far <= 4; far++)
            for (int j = -far; j <= far; j++)
                for (int i = -far; i <= far; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != far) continue;
                    (int x, int y) = (r.X + i, r.Y + j);
                    if (!Rails.At(s.World, x, y) || s.World.GetTile(TileLayer.Object, x, y) != Tiles.None || s.Player.Alive && s.Player.Body.Covers(x, y)) continue;
                    s.World.SetTile(TileLayer.Object, x, y, Tiles.MineCart, Rails.YawAt(s.World, x, y));
                    ride = null;
                    over.Clear();
                    return;
                }
        ride = r with { Speed = 0 };
    }

    void Tell(RideMoment moment, double number)
    {
        (double x, double y, _, _) = ride!.Place;
        Told?.Invoke(moment, x, y, number);
    }

    // ---- for a save ----

    /// <summary>What is under way, for a save.</summary>
    public RidingKept Keep() => new(ride, [.. over]);

    internal void Resume(RidingKept kept)
    {
        ride = kept.Ride;
        over.Clear();
        over.AddRange(kept.Over);
    }

    internal ulong Mixed(ulong h)
    {
        if (ride is not { } r) return h;
        h = Hashing.Mix(Hashing.Mix(h, ((ulong)(uint)r.X << 32) | (uint)r.Y), (ulong)(r.In | r.Out << 2 | (r.Ridden ? 16 : 0) | (r.Stands ? 32 : 0) | r.Flies << 8 | r.Over << 12));
        foreach (int id in over) h = Hashing.Mix(h, (ulong)id);
        return Hashing.Mix(Hashing.Mix(Hashing.Mix(h, r.Along), r.Speed), r.For);
    }
}
