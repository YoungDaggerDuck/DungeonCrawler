// The slime that ate a chest (milestone 29, decision 0218; the owner chose it of picture 120, 29 December 2026: "It sleeps, and you can see what is in it. Burst it, and all of it comes out, in a great many small slimes."). It is as broad as five people, and so full that it cannot move. Struck, it wakes, and spits its supper at whoever
// did it, a thing at a time: each lies there then for whoever wants it. Whoever stands right by it for too long it lands on, and small ones come off it as it grows less. In the end it bursts: small slimes every way, and the chest.
//
// Once it has lost a good part of itself it tears loose from the floor and comes after whoever did it (Gulps.Loose.cs).
//
// It is tiles that stop feet (Tiles.Gulp, GulpSide), whose state says how much of its supper it has spat already; State is there only while somebody is near enough to see it, and gone from a slime nobody has touched. Left alone it falls asleep again and is whole again; what it has spat stays spat.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Gulps(GameSession session)
{
    const int TS = World.TS;

    /// <summary>How much it holds; how it is laid on the floor, half across and half down, and how far its foot is from its middle, in art pixels; the round it can be struck in.</summary>
    public const double Holds = 400, HalfAcross = 41, HalfDown = 21, Foot = 22, HurtRadius = 31;

    /// <summary>How long it takes to wake, to swell before it spits, to settle after, to rear up before it comes down, to lie there after that, and to burst, in seconds.</summary>
    public const double WakesFor = 1.0, BulgesFor = 0.75, SettlesFor = 0.35, RearsFor = 0.9, LandsFor = 0.55, BurstsFor = 1.5;

    /// <summary>How long what it spits is in the air, how near its middle that hits, and how hard; how far from its edge it is felt when it comes down, how hard, and how it throws one back; and how long one can stand by it, and how near that is.</summary>
    public const double Flies = 0.95, SpatReach = 14, SpatHarm = 16, SlamReach = 34, SlamHarm = 18, SlamPush = 330, Patience = 1.0, Close = 30;

    /// <summary>How long it waits between two of these at the least and at the most; and how long after the last of anybody it falls asleep, and from how far off nobody is about.</summary>
    public const double RestLeast = 0.85, RestMost = 1.9, NodsAfter = 7, Off = 13 * TS;

    /// <summary>What hangs in it, in the order it spits it: a handful of coins, the bones of a fish, a boot, a skull, a sword. The chest it keeps.</summary>
    public static readonly (string Item, int Count)[] Supper = [("coin", 9), ("", 0), ("old-boot", 1), ("", 0), ("bronze-sword", 1)];

    /// <summary>What of it is gone each time a small one comes off it; and how many come out of it in the end.</summary>
    static readonly double[] buds = [0.22, 0.44, 0.62, 0.80];
    public const int Litter = 6;

    readonly GameSession s = session;

    public GulpState? State { get; private set; }

    /// <summary>What there is to be seen and heard of it: what, where in art pixels, and a number that goes with it.</summary>
    public event Action<GulpMoment, double, double, int>? Told;

    /// <summary>The middle of one on the floor, by the tile in the middle of it.</summary>
    public static (double X, double Y) Middle(int x, int y) => ((x + 0.5) * TS, (y + 0.6) * TS);

    /// <summary>For whoever gathers what can be struck (Fighting).</summary>
    internal void Stand(Action<Being> put)
    {
        // (In the air nothing reaches it.)
        if (State is { } st && st.Act != GulpAct.Bursts && st.High < 12) put(st.Self);
    }

    /// <summary>One tick, after the player and the creatures have moved.</summary>
    public void Step(double dt)
    {
        if (State == null)
        {
            if (s.TickNo % 20 != 0 || Look() is not { } at) return;
            State = Begun(at.X, at.Y);
        }
        GulpState st = State;
        (double x, double y) = st.At;
        double dx = s.Player.Body.X - x, dy = s.Player.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > (Rings.Leaves + 6) * TS || !st.Loose && s.World.GetTile(TileLayer.Object, st.X, st.Y) != Tiles.Gulp)
        {
            if (st.Loose) GoesHome(st);
            State = null;
            return;
        }
        st.For += dt;
        st.Self.Steps(x, y, dt);
        StepAir(st, dt);
        if (st.Act == GulpAct.Bursts)
        {
            if (st.For >= BurstsFor) Bursts(st, x, y);
            return;
        }
        if (!st.Self.Alive)
        {
            LetsOut(st, 0, 1);
            st.Does(GulpAct.Bursts);
            s.Sounds.At(Cues.GulpSwells, x, y);
            Tell(GulpMoment.Swells, x, y);
            return;
        }
        if (st.Act == GulpAct.Sleeps)
        {
            if (st.Self.Health < Holds)
            {
                st.Does(GulpAct.Wakes);
                s.Sounds.At(Cues.GulpWakes, x, y);
                Tell(GulpMoment.Wakes, x, y);
            }
            return;
        }
        // Nobody about: it nods off, and is whole again.
        st.Alone = far > Off || !s.Player.Alive ? st.Alone + dt : 0;
        if (st.Alone > NodsAfter && st.Act is GulpAct.Waits or GulpAct.Squats && st.Alone > NodsAfter && (!st.Loose || GoesHome(st)))
        {
            (st.Self.Health, st.Budded, st.Spits, st.Near) = (Holds, 0, 0, 0);
            st.Does(GulpAct.Sleeps);
            Tell(GulpMoment.Nods, x, y);
            return;
        }
        while (st.Budded < buds.Length && 1 - st.Self.Health / Holds >= buds[st.Budded])
        {
            Bud(x, y, st.Budded * 2.4 + 0.6, 1);
            st.Budded++;
        }
        double edge = Edge(st, s.Player.Body.X, s.Player.Body.Y);
        if (st.Loose)
        {
            StepLoose(st, dt, edge);
            return;
        }
        st.Near = edge < Close && s.Player.Alive ? st.Near + dt : Math.Max(0, st.Near - 2 * dt);
        switch (st.Act)
        {
            case GulpAct.Wakes:
                if (st.For >= WakesFor) Waits(st, 0.3);
                return;
            case GulpAct.Waits:
                if (st.For < st.Rest || st.Alone > 0) return;
                if (st.Self.Health <= Holds * LooseFrom)
                {
                    TearsLoose(st);
                    return;
                }
                st.Does(st.Near > Patience ? GulpAct.Rears : GulpAct.Bulges);
                s.Sounds.At(st.Act == GulpAct.Rears ? Cues.GulpSwells : Cues.GulpBulges, x, y);
                return;
            case GulpAct.Bulges:
                if (st.For < BulgesFor) return;
                Spits(st, x, y);
                st.Does(GulpAct.Settles);
                return;
            case GulpAct.Settles:
                if (st.For < SettlesFor) return;
                // The less there is of it the angrier it is: from half on it spits twice running, now and then.
                if (st.Self.Health < Holds * 0.5 && st.Spits % 3 == 1) Waits(st, 0.05);
                else Waits(st, RestLeast + (RestMost - RestLeast) * st.Self.Health / Holds);
                return;
            case GulpAct.Rears:
                if (st.For < RearsFor) return;
                Slams(st, x, y, dx, dy, edge);
                st.Does(GulpAct.Lands);
                return;
            case GulpAct.Lands:
                if (st.For >= LandsFor) Waits(st, RestLeast);
                return;
        }
    }

    static void Waits(GulpState st, double rest)
    {
        st.Does(GulpAct.Waits);
        st.Rest = rest;
    }

    static GulpState Begun(int x, int y)
    {
        var self = new Gulper { Id = -40, Side = Side.Wild, MaxHealth = Holds, Health = Holds, HurtRadius = HurtRadius };
        (double mx, double my) = Middle(x, y);
        self.Puts(mx, my);
        return new GulpState { X = x, Y = y, Self = self };
    }

    // The nearest there is within sight, asked of what the chunks hold.
    (int X, int Y)? Look()
    {
        (int cx, int cy) = Keeping.ChunkOf(s.Player.Body.X, s.Player.Body.Y);
        const int round = Rings.Ready / Chunk.Size;
        (int X, int Y)? best = null;
        double least = double.MaxValue;
        for (int y = cy - round; y <= cy + round; y++)
            for (int x = cx - round; x <= cx + round; x++)
            {
                if (s.Census.Count(x, y, Tiles.Gulp) == 0) continue;
                for (int i = 0; i < Chunk.Area; i++)
                {
                    int tx = x * Chunk.Size + i % Chunk.Size, ty = y * Chunk.Size + i / Chunk.Size;
                    if (s.World.GetTile(TileLayer.Object, tx, ty) != Tiles.Gulp) continue;
                    double far = Math.Abs(s.Player.Body.X / TS - tx) + Math.Abs(s.Player.Body.Y / TS - ty);
                    if (far < least) (least, best) = (far, (tx, ty));
                }
            }
        return best;
    }

    /// <summary>How much of its supper one has spat: the state of its tile.</summary>
    public int Spent(GulpState st) => Math.Min(Supper.Length, st.Loose ? st.Gone : s.World.GetState(TileLayer.Object, st.X, st.Y));

    /// <summary>How far outside its edge a place is, near enough, in art pixels: less than none within it.</summary>
    public static double Edge(GulpState st, double x, double y)
    {
        (double mx, double my) = st.At;
        double dx = x - mx, dy = y - my + 6, across = HalfAcross * st.Size, down = HalfDown * st.Size;
        return (Math.Sqrt(dx * dx / (across * across) + dy * dy / (down * down)) - 1) * down;
    }

    // At where the player is, and a little ahead of where they are going.
    void Spits(GulpState st, double x, double y)
    {
        int spent = Spent(st), what = Math.Min(spent, Supper.Length);
        if (spent < Supper.Length) s.World.SetTile(TileLayer.Object, st.X, st.Y, Tiles.Gulp, (byte)(spent + 1));
        Body body = s.Player.Body;
        double lead = 0.32 * Math.Min(1, st.Spits * 0.34);
        st.InAir.Add(new Spat { What = what, FromX = x, FromY = y + 6, ToX = body.X + body.VX * lead, ToY = body.Y + body.HalfH + body.VY * lead });
        st.Spits++;
        s.Sounds.At(Cues.GulpSpits, x, y);
        Tell(GulpMoment.Spits, x, y, what);
    }

    void StepAir(GulpState st, double dt)
    {
        for (int k = st.InAir.Count - 1; k >= 0; k--)
        {
            Spat spat = st.InAir[k];
            spat.For += dt;
            if (spat.For < Flies) continue;
            st.InAir.RemoveAt(k);
            Body body = s.Player.Body;
            double dx = body.X - spat.ToX, dy = body.Y + body.HalfH - spat.ToY, off = Math.Sqrt(dx * dx + dy * dy);
            if (off < SpatReach) s.Fighting.Land(s.Player, new Hit(SpatHarm, off > 1 ? dx / off * 150 : 0, off > 1 ? dy / off * 150 : 150, st.Self));
            s.Sounds.At(Cues.GulpSplats, spat.ToX, spat.ToY);
            Tell(GulpMoment.Splats, spat.ToX, spat.ToY, spat.What);
            if (spat.What < Supper.Length && Supper[spat.What] is { Count: > 0 } thing) Lies(thing.Item, thing.Count, spat.ToX, spat.ToY);
            else if (spat.What >= Supper.Length && st.Spits % 2 == 0) Lies("gel", 1, spat.ToX, spat.ToY);
        }
    }

    // Down where it fell, or, if that is in the rock, at the player's feet.
    void Lies(string item, int count, double x, double y)
    {
        if (!Wayfinding.Open(s.World, Num.FloorToInt(x / TS), Num.FloorToInt((y - 1) / TS))) (x, y) = (s.Player.Body.X, s.Player.Body.Y);
        s.Drops.Burst(Items.Named(item)!.Id, count, x, y - 2);
    }

    void Slams(GulpState st, double x, double y, double dx, double dy, double edge)
    {
        st.Near = 0;
        s.Sounds.At(Cues.GulpSlams, x, y);
        Tell(GulpMoment.Slams, x, y);
        if (edge > SlamReach || !s.Player.Alive) return;
        double far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        s.Fighting.Land(s.Player, new Hit(SlamHarm, dx / far * SlamPush, dy / far * SlamPush, st.Self));
    }

    // Small ones hop off it, the first toward `way`, the others round it.
    void Bud(double x, double y, double way, int many)
    {
        for (int k = 0; k < many; k++)
        {
            for (int n = 0; n < 8; n++)
            {
                double a = way + (k + n * 0.37) * Math.Tau / Math.Max(1, many), px = x + StableMath.Cos(a) * (HalfAcross + 11), py = y + 4 + StableMath.Sin(a) * (HalfDown + 10);
                if (!Wayfinding.Open(s.World, Num.FloorToInt(px / TS), Num.FloorToInt(py / TS))) continue;
                Mob small = s.Mobs.Spawn(Creatures.Slimelet, px, py);
                (small.Body.VX, small.Body.VY) = (StableMath.Cos(a) * 150, StableMath.Sin(a) * 150);
                (small.SafeFor, small.Rest) = (0.35, 0.6);
                small.Enter(MobState.Chase);
                small.Mind = (Ploy.Comes, 0, k % 2 == 0 ? 1 : -1, 0);
                Tell(GulpMoment.Buds, px, py);
                break;
            }
        }
    }

    // It is gone: what was left in it lies about, and there stands the chest.
    void Bursts(GulpState st, double x, double y)
    {
        int spent = Spent(st);
        if (!st.Loose) Lifts(st);
        // (Loose, where it is, or the nearest to that where a chest has room.)
        (int cx, int cy) = st.Loose ? ForAChest(x, y) ?? (st.X, st.Y) : (st.X, st.Y);
        Chests.Lay(s.World, cx, cy, FoundChests.Of("gulp"));
        s.Sounds.At(Cues.GulpBursts, x, y);
        Tell(GulpMoment.Bursts, x, y);
        for (int k = spent; k < Supper.Length; k++)
            if (Supper[k] is { Count: > 0 } thing) Lies(thing.Item, thing.Count, x + (k - 2) * 15, y + 34);
        s.Drops.Burst(Items.Named("gel")!.Id, 9, x + 10, y + 32);
        State = null;
        Bud(x, y, 0.35, Litter);
    }

    void Tell(GulpMoment moment, double x, double y, int number = 0) => Told?.Invoke(moment, x, y, number);

    internal void Resume(GulpState? state) => State = state;

    /// <summary>For a save: how one stands that has been put back.</summary>
    internal static GulpState Again(int x, int y, double health)
    {
        GulpState st = Begun(x, y);
        st.Self.Health = Math.Clamp(health, 0, Holds);
        return st;
    }

    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)st.X << 32 | (uint)st.Y), (uint)st.Act | (ulong)(uint)st.Budded << 8 | (ulong)(uint)st.Spits << 16);
        foreach (double v in (ReadOnlySpan<double>)[st.Self.Health, st.Self.SafeFor, st.Self.FlashFor, st.For, st.Rest, st.Near, st.Alone]) h = Hashing.Mix(h, v);
        if (st.Loose)
        {
            h = Hashing.Mix(h, (uint)st.Gone | (ulong)(uint)st.Hops << 8 | (ulong)(uint)st.Tugs << 24 | (ulong)(uint)st.Shape << 32);
            foreach (double v in (ReadOnlySpan<double>)[st.AtX, st.AtY, st.FromX, st.FromY, st.ToX, st.ToY, st.Had, st.Tugged]) h = Hashing.Mix(h, v);
        }
        foreach (Spat spat in st.InAir) h = spat.Mixed(h);
        return h;
    }
}
