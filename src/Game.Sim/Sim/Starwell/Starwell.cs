// The Starwell (decision 0125): the one who sleeps far down in it, and what wakes her. Her water is a hand deep to feet and has no bottom to her.
//
//   Somebody comes onto the water. She hears it, answers, and comes up: sooner to one who stands still.
//   She follows steps: whoever walks draws her after them, and one who stands still she swims round.
//   Five stars lie asleep on the bottom. Each that she is led over wakes and comes up out of the water: its tile says so from then on, and what has been done is never undone.
//   When the last of them is up they draw together, and it is her calf that they are. The two go round each other and leap, and a light comes down from the roof onto the middle of the water: a wand.
//   After that the two of them swim there, and follow whoever comes.
//
// It hurts nobody and nothing hurts it. While nobody is near there is no state; what is done for good is in the tiles. How the two swim while they meet is the client's alone (Scene.Starwell.cs), by the clock of the act; here it only
// ends where they are again.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Starwell(GameSession session)
{
    /// <summary>How far from the middle a well's water and its stars lie at most, in tiles; and how far one goes for her to sleep again: until nobody can see any of the water.</summary>
    public const int Reach = 17;
    public const double Leaves = Reach + Rings.Seen + 3;

    /// <summary>How long on the water wakes her, how much more a moment standing still counts for, and how long she takes to come up.</summary>
    public const double WakesAfter = 4, StillCounts = 2.5, RisesFor = 3.6;

    /// <summary>How fast she swims of herself and after somebody, how fast she turns (of her way, in a second), and how near she comes.</summary>
    public const double Calm = 25, Drawn = 54, Turns = 2.1, Near = 44;

    /// <summary>For how long a step draws her, and how near her nose comes to a star for it to wake.</summary>
    public const double HeardFor = 2.4, WakesStar = 21;

    /// <summary>When, in the meeting: the five draw together, they are one, the two leap and come down again (she, then her calf), the gift comes down from the roof and lies on the water, and all is as it was.</summary>
    public const double Gathers = 0.9, Knits = 3.6, Leaps = 11.0, Falls = 13.6, GiftComes = 15.4, GiftLands = 17.6, MeetsFor = 18.2;

    readonly GameSession s = session;

    /// <summary>The well somebody is at; nothing while nobody is.</summary>
    public WellState? State { get; private set; }

    /// <summary>Raised for what is seen and heard as it happens: where, in art pixels.</summary>
    public event Action<WellMoment, double, double>? Told;

    void Tell(WellMoment moment, double x, double y)
    {
        s.Sounds.At(moment switch
        {
            WellMoment.Sings => Cues.WhaleSings, WellMoment.StarWakes => Cues.StarWakes, WellMoment.Gathers => Cues.StarsGather, WellMoment.Knits => Cues.StarsKnit,
            WellMoment.Leaps => Cues.WhaleLeaps, WellMoment.Falls => Cues.WhaleFalls, WellMoment.GiftComes => Cues.GiftComes, _ => Cues.GiftLands,
        }, x, y);
        Told?.Invoke(moment, x, y);
    }

    ushort Under(double x, double y) => s.World.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS));

    /// <summary>One tick, after everybody has moved.</summary>
    public void Step(double dt)
    {
        Body body = s.Player.Body;
        bool wet = s.Player.Alive && Tiles.IsStarWater(Under(body.X, body.Y));
        if (State is not { } st)
        {
            if (wet && s.TickNo % 6 == 0) Look();
            return;
        }
        (st.PreviousX, st.PreviousY) = (st.X, st.Y);
        (double hx, double hy) = ((st.HomeX + 0.5) * World.TS, (st.HomeY + 0.5) * World.TS);
        double far = Math.Sqrt((body.X - hx) * (body.X - hx) + (body.Y - hy) * (body.Y - hy));
        if (!s.Player.Alive || far > Leaves * World.TS)
        {
            // What was on its way comes all the same: nobody loses a gift by walking off.
            if (st.Act == WellAct.Meets && !st.Given) Give(st, hx, hy);
            State = null;
            return;
        }
        double before = st.For;
        st.Hears = wet && s.Player.Walking ? HeardFor : Math.Max(0, st.Hears - dt);
        switch (st.Act)
        {
            case WellAct.Sleeps:
                st.For = wet ? st.For + dt * (s.Player.Walking ? 1 : StillCounts) : Math.Max(0, st.For - dt);
                if (st.For < WakesAfter) return;
                (st.Act, st.For) = (WellAct.Rises, 0);
                // She comes up from the west, a little south of the middle.
                (st.X, st.Y, st.DirX, st.DirY, st.Speed) = (hx - 150, hy + 48, 1, 0, Calm);
                (st.PreviousX, st.PreviousY) = (st.X, st.Y);
                Tell(WellMoment.Sings, hx, hy);
                return;
            case WellAct.Rises:
                st.For += dt;
                Swim(st, dt, hx, hy, wet);
                if (st.For >= RisesFor) (st.Act, st.For) = (WellAct.Follows, 0);
                return;
            case WellAct.Follows:
                st.For += dt;
                Swim(st, dt, hx, hy, wet);
                if (!st.Given) WakeStars(st);
                return;
            case WellAct.Meets:
                st.For += dt;
                bool Now(double when) => before < when && st.For >= when;
                if (Now(Gathers)) Tell(WellMoment.Gathers, hx, hy);
                if (Now(Knits)) Tell(WellMoment.Knits, hx, hy);
                if (Now(Leaps)) Tell(WellMoment.Leaps, hx - 100, hy + 40);
                if (Now(Falls)) Tell(WellMoment.Falls, hx + 130, hy);
                if (Now(GiftComes)) Tell(WellMoment.GiftComes, hx, hy);
                if (Now(GiftLands))
                {
                    Tell(WellMoment.GiftLands, hx, hy);
                    Give(st, hx, hy);
                }
                if (st.For < MeetsFor) return;
                (st.Act, st.For, st.Speed) = (WellAct.Follows, 0, Calm);
                // They are where the client's way of them ends.
                (st.X, st.Y, st.DirX, st.DirY) = (hx + EndX, hy + EndY, -1, 0);
                (st.PreviousX, st.PreviousY) = (st.X, st.Y);
                return;
        }
    }

    /// <summary>Where her nose is as the meeting ends, from the middle, going west.</summary>
    public const double EndX = 60, EndY = 72;

    // Whether somebody has come onto the water of a well: its middle is within its reach.
    void Look()
    {
        int px = Num.FloorToInt(s.Player.Body.X / World.TS), py = Num.FloorToInt(s.Player.Body.Y / World.TS);
        for (int y = py - Reach; y <= py + Reach; y++)
            for (int x = px - Reach; x <= px + Reach; x++)
                if (s.World.GetTile(TileLayer.Ground, x, y) is Tiles.StarHeart or Tiles.StarHeartGiven)
                {
                    bool given = s.World.GetTile(TileLayer.Ground, x, y) == Tiles.StarHeartGiven;
                    State = new WellState { HomeX = x, HomeY = y, Given = given, X = (x + 0.5) * World.TS, Y = (y + 0.5) * World.TS };
                    (State.PreviousX, State.PreviousY) = (State.X, State.Y);
                    return;
                }
    }

    // She swims: toward steps that she hears, round one who stands still, and else in a wide ring round the middle. She turns slowly, and keeps to the water.
    void Swim(WellState st, double dt, double hx, double hy, bool wet)
    {
        double tx, ty, fast = Calm;
        double px = s.Player.Body.X - st.X, py = s.Player.Body.Y - st.Y, d = Math.Sqrt(px * px + py * py) + 1e-6;
        if (wet && st.Hears > 0 && d > Near) (tx, ty, fast) = (px / d, py / d, Drawn);
        else if (wet && d < 130) (tx, ty) = Round(px, py, d, Near + 14);
        else
        {
            double cx = hx - st.X, cy = (hy - st.Y) * 1.6, c = Math.Sqrt(cx * cx + cy * cy) + 1e-6;
            (tx, ty) = Round(cx, cy, c, 104);
        }
        // Where the water ends ahead of her she turns in toward the middle.
        if (!Tiles.IsStarWater(Under(st.X + st.DirX * 26, st.Y + st.DirY * 26)))
        {
            double cx = hx - st.X, cy = hy - st.Y, c = Math.Sqrt(cx * cx + cy * cy) + 1e-6;
            (tx, ty) = (tx * 0.2 + cx / c * 1.4, ty * 0.2 + cy / c * 1.4);
        }
        // A way that is behind her is begun to one side, or she would never turn.
        if (tx * st.DirX + ty * st.DirY < -0.92) (tx, ty) = (tx - st.DirY * 0.8, ty + st.DirX * 0.8);
        double x = st.DirX + tx * Turns * dt, y = st.DirY + ty * Turns * dt, l = Math.Sqrt(x * x + y * y) + 1e-9;
        (st.DirX, st.DirY) = (x / l, y / l);
        st.Speed += (fast - st.Speed) * Math.Min(1, 1.4 * dt);
        (st.X, st.Y) = (st.X + st.DirX * st.Speed * dt, st.Y + st.DirY * st.Speed * dt * 0.85);
    }

    // The way round something at a distance: across it, and in or out as she is too far or too near.
    static (double X, double Y) Round(double x, double y, double far, double wide)
    {
        double k = Math.Clamp((far - wide) / wide, -1, 1);
        return (y / far + x / far * k, -x / far + y / far * k);
    }

    // The stars her nose is over wake; the last of them begins the meeting.
    void WakeStars(WellState st)
    {
        int left = 0;
        bool woke = false;
        for (int y = st.HomeY - Reach; y <= st.HomeY + Reach; y++)
            for (int x = st.HomeX - Reach; x <= st.HomeX + Reach; x++)
            {
                if (s.World.GetTile(TileLayer.Ground, x, y) != Tiles.SleepingStar) continue;
                double sx = (x + 0.5) * World.TS, sy = (y + 0.5) * World.TS, dx = st.X - sx, dy = (st.Y - sy) * 1.2;
                if (dx * dx + dy * dy > WakesStar * WakesStar)
                {
                    left++;
                    continue;
                }
                s.World.SetTile(TileLayer.Ground, x, y, Tiles.WokenStar, s.World.GetState(TileLayer.Ground, x, y));
                Tell(WellMoment.StarWakes, sx, sy);
                woke = true;
            }
        if (left == 0 && !st.Given && (woke || st.For > 1)) (st.Act, st.For) = (WellAct.Meets, 0);
    }

    // The gift lies on the water in the middle, and that is done for good.
    void Give(WellState st, double hx, double hy)
    {
        st.Given = true;
        s.World.SetTile(TileLayer.Ground, st.HomeX, st.HomeY, Tiles.StarHeartGiven);
        s.Drops.Burst(Items.BreachWand, 1, hx, hy);
    }

    /// <summary>Puts back a well somebody was at as the world was saved.</summary>
    public void Resume(WellState? state) => State = state;

    /// <summary>All of it that decides what comes next, mixed into a hash; nothing while nobody is at one.</summary>
    internal ulong Mixed(ulong h)
    {
        if (State is not { } st) return h;
        h = Hashing.Mix(h, ((ulong)(uint)st.HomeX << 32) | (uint)st.HomeY);
        h = Hashing.Mix(h, ((ulong)st.Act << 1) | (st.Given ? 1UL : 0));
        foreach (double v in (ReadOnlySpan<double>)[st.For, st.X, st.Y, st.DirX, st.DirY, st.Speed, st.Hears]) h = Hashing.Mix(h, v);
        return h;
    }
}
