// The slime that ate a chest, once it has lost a good part of itself (Gulps.cs is the hub; decision 0223; the owner, 30 December 2026: "For the slime, make that a bit more interesting"). It tears itself off the floor, less than it was and lighter for it, and comes after whoever did it: two leaps, and then up under the roof,
// where only its shadow is to be seen, which follows them; bits of it rain down as it strikes the roof, and then it does. Each time it lies there flat for a moment, and that is when to strike it.
//
// Whoever is under it as it comes down is inside it: they go nowhere, it squeezes them, but every blow from in there tells twice, and whatever still hangs in it is at hand (E): what is left of its supper, a thing at a time, and when that is gone the chest, which it holds on to and which hurts it. After a while it spits them out.
//
// Left alone it goes back to where it lay, and is tiles again. What of all this is under way is saved and hashed.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Gulps
{
    /// <summary>The share of it that is left when it tears loose; how large it is then, against how it lay there; and how long that takes, in seconds.</summary>
    public const double LooseFrom = 0.64, Less = 0.86, SpringsFor = 1.0;

    /// <summary>How long it crouches before a leap, and before it goes up under the roof; how long and how high a leap is, and how far at the most, in art pixels.</summary>
    public const double CrouchesFor = 0.46, CrouchesLong = 0.7, LeapsFor = 0.66, LeapHigh = 46, LeapFar = 4.8 * TS;

    /// <summary>How long it takes to go up, how long it is up there in all, how long before it falls its shadow has stopped, how fast that goes, in art pixels a second, how high it is, and how long it falls.</summary>
    public const double RisesFor = 0.42, SoarsFor = 1.75, SettledFor = 0.55, ShadowRuns = 62, SoarHigh = 250, FallsFor = 0.2;

    /// <summary>How near its edge one is taken into it as it comes down; how far from that a leap is felt as it lands, and it coming down from the roof; and how hard each is.</summary>
    public const double Takes = 7, LeapReach = 13, FallReach = 20, LeapHarm = 14, FallHarm = 20;

    /// <summary>How long it lies there after a leap, after it fell, and after it has let somebody out.</summary>
    public const double SquatsFor = 0.75, SquatsLong = 1.35, CoughsFor = 1.6;

    /// <summary>How long it keeps somebody at the most; how often it squeezes them, and how hard; how many pulls and blows open it; how long one pull takes, and what of it goes with the chest when that is pulled at.</summary>
    public const double KeepsFor = 3.6, SqueezesEvery = 0.8, SqueezeHarm = 7, TugEvery = 0.34, TugHurts = 0.075;
    public const int OpensAfter = 6;

    /// <summary>The number by which the player knows that it is this one that has them inside (Player.SwallowedBy).</summary>
    public const int Within = 1_000_000_007;

    /// <summary>True while the player is inside it.</summary>
    public bool HasSomebody => State is { Act: GulpAct.Swallows } && s.Player.SwallowedBy == Within;

    // It comes off its tiles: from here on it is where it says it is.
    void TearsLoose(GulpState st)
    {
        (double x, double y) = Middle(st.X, st.Y);
        st.Gone = Spent(st);
        st.Shape = Lifts(st);
        (st.Loose, st.AtX, st.AtY, st.Near, st.Hops) = (true, x, y, 0, 0);
        st.Does(GulpAct.Springs);
        s.Sounds.At(Cues.GulpSwells, x, y);
        Tell(GulpMoment.Tears, x, y);
        // Whoever stands right by it is thrown back: there is room to see what comes.
        double edge = Edge(st, s.Player.Body.X, s.Player.Body.Y), dx = s.Player.Body.X - x, dy = s.Player.Body.Y - y, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        if (edge < Close) (s.Player.Body.VX, s.Player.Body.VY) = (dx / far * SlamPush * 0.8, dy / far * SlamPush * 0.8);
    }

    // Its tiles taken up; it says which they were.
    int Lifts(GulpState st)
    {
        int shape = 0;
        for (int k = 0; k < 15; k++)
        {
            (int tx, int ty) = (st.X + k % 5 - 2, st.Y + k / 5 - 1);
            if (s.World.GetTile(TileLayer.Object, tx, ty) is not (Tiles.Gulp or Tiles.GulpSide)) continue;
            shape |= 1 << k;
            s.World.SetTile(TileLayer.Object, tx, ty, Tiles.None);
        }
        return shape;
    }

    // Back to where it lay, or as near to that as there is room, and tiles again. It says whether there was.
    bool GoesHome(GulpState st)
    {
        LetsOut(st, 0, 1);
        for (int ring = 0; ring <= 9; ring++)
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i++)
                {
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) != ring || !RoomFor(st, st.X + i, st.Y + j)) continue;
                    for (int k = 0; k < 15; k++)
                        if ((st.Shape >> k & 1) != 0) s.World.SetTile(TileLayer.Object, st.X + i + k % 5 - 2, st.Y + j + k / 5 - 1, k == 7 ? Tiles.Gulp : Tiles.GulpSide, k == 7 ? (byte)st.Gone : (byte)0);
                    GulpState again = Begun(st.X + i, st.Y + j);
                    again.Alone = st.Alone;
                    State = again;
                    return true;
                }
        return false;
    }

    bool RoomFor(GulpState st, int x, int y)
    {
        for (int k = 0; k < 15; k++)
        {
            if ((st.Shape >> k & 1) == 0) continue;
            (int tx, int ty) = (x + k % 5 - 2, y + k / 5 - 1);
            if (!Wayfinding.Open(s.World, tx, ty) || s.World.GetTile(TileLayer.Object, tx, ty) != Tiles.None) return false;
            if (s.Player.Body.Covers(tx, ty)) return false;
        }
        return true;
    }

    // Two tiles beside each other for the chest, nearest to a place.
    (int X, int Y)? ForAChest(double x, double y)
    {
        (int tx, int ty) = (Num.FloorToInt(x / TS), Num.FloorToInt(y / TS));
        for (int ring = 0; ring <= 8; ring++)
            for (int j = -ring; j <= ring; j++)
                for (int i = -ring; i <= ring; i++)
                    if (Math.Max(Math.Abs(i), Math.Abs(j)) == ring && Free(tx + i, ty + j) && Free(tx + i + 1, ty + j)) return (tx + i, ty + j);
        return null;

        bool Free(int a, int b) => Wayfinding.Open(s.World, a, b) && s.World.GetTile(TileLayer.Object, a, b) == Tiles.None && !s.Player.Body.Covers(a, b);
    }

    void StepLoose(GulpState st, double dt, double edge)
    {
        switch (st.Act)
        {
            case GulpAct.Springs:
                if (st.For >= SpringsFor) Crouches(st);
                return;
            case GulpAct.Crouches:
                if (st.For < (st.Hops % 3 == 2 ? CrouchesLong : CrouchesFor)) return;
                if (st.Alone > 0)
                {
                    // Nobody to leap at.
                    st.Does(GulpAct.Squats);
                    st.Rest = SquatsLong;
                    return;
                }
                s.Sounds.At(Cues.GulpLeaps, st.AtX, st.AtY);
                Tell(GulpMoment.Leaps, st.AtX, st.AtY, st.Hops % 3 == 2 ? 1 : 0);
                if (st.Hops % 3 == 2)
                {
                    st.Does(GulpAct.Soars);
                    return;
                }
                Body body = s.Player.Body;
                (st.FromX, st.FromY) = (st.AtX, st.AtY);
                (st.ToX, st.ToY) = Lands(st.AtX, st.AtY, body.X + body.VX * 0.3, body.Y + body.VY * 0.3, LeapFar);
                st.Does(GulpAct.Leaps);
                return;
            case GulpAct.Leaps:
                double u = Math.Min(1, st.For / LeapsFor);
                (st.AtX, st.AtY) = (st.FromX + (st.ToX - st.FromX) * u, st.FromY + (st.ToY - st.FromY) * u);
                if (u >= 1) ComesDown(st, LeapReach, LeapHarm, 0);
                return;
            case GulpAct.Soars:
                Soars(st, dt);
                return;
            case GulpAct.Falls:
                if (st.For >= FallsFor) ComesDown(st, FallReach, FallHarm, 1);
                return;
            case GulpAct.Squats:
                if (st.For < st.Rest) return;
                st.Hops++;
                Crouches(st);
                return;
            case GulpAct.Swallows:
                Keeps(st, dt);
                return;
        }
    }

    void Crouches(GulpState st)
    {
        st.Does(GulpAct.Crouches);
        s.Sounds.At(Cues.GulpBulges, st.AtX, st.AtY);
    }

    // Up there: it strikes the roof, bits of it rain down round whoever is below, and its shadow goes after them until a moment before it falls.
    void Soars(GulpState st, double dt)
    {
        if (st.For >= RisesFor && st.For - dt < RisesFor)
        {
            s.Sounds.At(Cues.GulpSplats, st.AtX, st.AtY);
            Tell(GulpMoment.Roof, st.AtX, st.AtY);
            for (int k = 0; k < 4; k++)
            {
                double a = 0.8 + k * Math.Tau / 4 + st.Hops, away = k == 0 ? 0 : 38 + 9 * (k % 2);
                (double x, double y) = (s.Player.Body.X + StableMath.Cos(a) * away, s.Player.Body.Y + s.Player.Body.HalfH + StableMath.Sin(a) * away * 0.7);
                if (Wayfinding.Open(s.World, Num.FloorToInt(x / TS), Num.FloorToInt(y / TS))) st.InAir.Add(new Spat { What = Supper.Length, FromX = x, FromY = y, ToX = x, ToY = y, For = -0.12 * k });
            }
        }
        if (st.For > RisesFor * 0.7 && st.For < SoarsFor - SettledFor)
        {
            double dx = s.Player.Body.X - st.AtX, dy = s.Player.Body.Y - st.AtY, far = Math.Sqrt(dx * dx + dy * dy), step = Math.Min(far, ShadowRuns * dt);
            if (far > 0.5 && Free(st.AtX + dx / far * step, st.AtY + dy / far * step)) (st.AtX, st.AtY) = (st.AtX + dx / far * step, st.AtY + dy / far * step);
            else if (far > 0.5 && Free(st.AtX + Math.Sign(dx) * Math.Min(Math.Abs(dx), step), st.AtY)) st.AtX += Math.Sign(dx) * Math.Min(Math.Abs(dx), step);
            else if (far > 0.5 && Free(st.AtX, st.AtY + Math.Sign(dy) * Math.Min(Math.Abs(dy), step))) st.AtY += Math.Sign(dy) * Math.Min(Math.Abs(dy), step);
        }
        if (st.For >= SoarsFor) st.Does(GulpAct.Falls);
    }

    // Down: over whoever is there, or felt round about.
    void ComesDown(GulpState st, double reach, double harm, int hard)
    {
        s.Sounds.At(Cues.GulpSlams, st.AtX, st.AtY, hard == 1 ? 1 : 0.7);
        Tell(GulpMoment.Comes, st.AtX, st.AtY, hard);
        Player player = s.Player;
        double edge = Edge(st, player.Body.X, player.Body.Y), dx = player.Body.X - st.AtX, dy = player.Body.Y - st.AtY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
        if (player.Alive && !player.Airborne && edge < Takes && player.SwallowedBy == 0 && player.SafeFor <= 0)
        {
            player.GoesInto(Within);
            (st.Tugs, st.Had, st.Tugged) = (0, st.Self.Health, 0);
            st.Does(GulpAct.Swallows);
            s.Sounds.At(Cues.GulpSwallows, st.AtX, st.AtY);
            Tell(GulpMoment.Swallows, st.AtX, st.AtY);
            return;
        }
        if (player.Alive && !player.Airborne && edge < reach) s.Fighting.Land(player, new Hit(harm, dx / far * SlamPush * 0.8, dy / far * SlamPush * 0.8, st.Self));
        st.Does(GulpAct.Squats);
        st.Rest = hard == 1 ? SquatsLong : SquatsFor;
    }

    // Somebody inside: it squeezes them; a blow from in there tells twice; and what hangs in it is at hand.
    void Keeps(GulpState st, double dt)
    {
        Player player = s.Player;
        st.Tugged += dt;
        (player.Body.X, player.Body.Y) = (st.AtX, st.AtY);
        if (!player.Alive || player.SwallowedBy != Within)
        {
            LetsOut(st, 0, 1);
            st.Does(GulpAct.Squats);
            st.Rest = SquatsFor;
            return;
        }
        if (st.Self.Health < st.Had - 0.01)
        {
            st.Self.Health = Math.Max(0, st.Self.Health - (st.Had - st.Self.Health));
            st.Tugs++;
        }
        st.Had = st.Self.Health;
        int before = (int)((st.For - dt) / SqueezesEvery), now = (int)(st.For / SqueezesEvery);
        if (now > before) s.Fighting.Land(player, new Hit(SqueezeHarm, 0, 0, st.Self, Slight: true));
        if (st.For < KeepsFor && st.Tugs < OpensAfter || !st.Self.Alive) return;
        double wx = s.Input.AimX - player.Body.X, wy = s.Input.AimY - player.Body.Y;
        LetsOut(st, wx, wy == 0 && wx == 0 ? 1 : wy);
        st.Does(GulpAct.Squats);
        st.Rest = CoughsFor;
    }

    /// <summary>What can be used from inside it (Wild.cs): whatever hangs nearest in it, or the chest.</summary>
    internal void Offers(ref Wild.Search look)
    {
        if (State is { } st) look.Offer(WildThing.Gulp, 0, st.AtX - 4, st.AtY + 8, 40, 36, 60);
    }

    /// <summary>What somebody inside it does with E: takes what hangs nearest, or pulls at the chest.</summary>
    internal bool Tugs()
    {
        if (State is not { Act: GulpAct.Swallows } st || st.Tugged < TugEvery) return false;
        st.Tugged = 0;
        st.Tugs++;
        int what = Math.Min(st.Gone, Supper.Length);
        s.Sounds.At(Cues.GulpTugs, st.AtX, st.AtY);
        Tell(GulpMoment.Tugs, st.AtX, st.AtY, what);
        if (what < Supper.Length)
        {
            st.Gone++;
            // (The bones of its supper are of no use to anybody.)
            if (Supper[what] is { Count: > 0 } thing) s.Drops.Burst(Items.Named(thing.Item)!.Id, thing.Count, st.AtX, st.AtY + 4);
            return true;
        }
        st.Self.Health = Math.Max(0, st.Self.Health - Holds * TugHurts);
        st.Self.FlashFor = Fighting.FlashFor;
        st.Had = st.Self.Health;
        return true;
    }

    // Out they come, that way, if they are in it.
    void LetsOut(GulpState st, double wayX, double wayY)
    {
        if (s.Player.SwallowedBy != Within) return;
        s.Player.GoesInto(0);
        s.Sounds.At(Cues.GulpSpits, st.AtX, st.AtY);
        Tell(GulpMoment.LetsOut, st.AtX, st.AtY);
        if (!s.Player.Alive) return;
        s.Player.Toss(wayX, wayY);
        s.Player.SafeFor = Math.Max(s.Player.SafeFor, 0.9);
    }

    // The furthest it can come toward a place, over open floor and through no wall.
    (double X, double Y) Lands(double fromX, double fromY, double toX, double toY, double most)
    {
        double dx = toX - fromX, dy = toY - fromY, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 1) return (fromX, fromY);
        double reach = Math.Min(far, most);
        if (Collision.FirstTile(s.World, fromX, fromY, fromX + dx / far * reach, fromY + dy / far * reach, Layers.Terrain) is { } wall) reach = Math.Max(0, wall.T * reach - 12);
        for (; reach > 0; reach -= 4)
            if (Free(fromX + dx / far * reach, fromY + dy / far * reach)) return (fromX + dx / far * reach, fromY + dy / far * reach);
        return (fromX, fromY);
    }

    // True where it has room on the floor.
    bool Free(double x, double y)
    {
        const double across = 25, down = 10;
        for (int ty = Num.FloorToInt((y - down) / TS); ty <= Num.FloorToInt((y + down) / TS); ty++)
            for (int tx = Num.FloorToInt((x - across) / TS); tx <= Num.FloorToInt((x + across) / TS); tx++)
                if ((Collision.At(s.World, tx, ty) & Layers.Feet) != 0) return false;
        return true;
    }
}
