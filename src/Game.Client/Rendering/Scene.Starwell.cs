// A Starwell as a frame shows it (decision 0125; Scene.cs is the hub): its water (Starwell/StarPool.cs), kept while one is near; the rings that run out from steps and from the drops that fall from its roof; the whale, up from far
// down and after whoever walks, and her calf; the five as they come up, draw together and are one; the two of them leaping; and the light that comes down at the end. Where she is comes from the session (Game.Sim's Starwell); how
// she and her calf swim while they meet is here, by the clock of it. Nothing here decides anything.
//
// The meeting was planned in the mock-up (tools/mockups/wonder_starwell.py), and its places are from there, from the middle of the water.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba WhaleLight = new(96, 160, 235), StarLight = new(150, 220, 255);
    static readonly Rgba[] StarSpecks = [Rgba.Hex("#86d4ea"), Rgba.Hex("#bfefff"), Rgba.Hex("#f0ffff")];

    /// <summary>The Starwell near the player, if there is one: read by the renderer.</summary>
    public StarPool? Pool { get; private set; }

    /// <summary>What lies in it this frame.</summary>
    public PoolView InPool { get; } = new();

    readonly Swimmer she = new(172), calf = new(80);

    // How far each has come (0 far down and unseen, 1 there); when each of the five woke; the ways of the meeting; and what has been noted by the clock.
    double sheCame, calfCame, sweptTo, nextDrop, poolLook, meetingFrom = double.NaN, strode;
    readonly double[] woke = new double[5];
    SwimWay? herWay, calfWay;
    double wadedX, wadedY;
    bool sheSwims, calfSwims, leftFoot;
    readonly PoolView.Foam[] foams = new PoolView.Foam[4];
    int nextFoam;
    readonly Mulberry32 poolChance = new(0x57AB);

    void AttachPool(GameSession session) => session.Starwell.Told += (moment, x, y) => AtPool(session, moment, x, y);

    static double Ease(double u) => u <= 0 ? 0 : u >= 1 ? 1 : u * u * (3 - 2 * u);

    // What is told of as it happens.
    void AtPool(GameSession session, WellMoment moment, double x, double y)
    {
        double now = session.Clock;
        switch (moment)
        {
            case WellMoment.StarWakes:
                int which = session.World.GetState(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS));
                if (which < woke.Length) woke[which] = now;
                Pool?.Drop(now, x, y, 1.1, 6);
                for (int k = 0; k < 16; k++) Rise(x, y, 14, 1.5);
                break;
            case WellMoment.Knits:
                (double kx, double ky) = Knot(session.Starwell.State);
                Pool?.Drop(now, kx, ky, 1.6, 8);
                for (int k = 0; k < 26; k++) Rise(kx, ky, 26, 1.8);
                break;
            case WellMoment.GiftLands:
                Pool?.Drop(now, x, y, 1.4, 6);
                for (int k = 0; k < 30; k++) Rise(x, y, 26, 1.6);
                break;
        }
    }

    // A speck of light that goes up, slowly, from about a place.
    void Rise(double x, double y, double wide, double lasts) => Temple.Dust.Add(new Dust.Speck
    {
        X = x + poolChance.Between(-wide, wide), Y = y + poolChance.Between(-wide, wide) * 0.6, H = poolChance.Between(0, 8), VX = poolChance.Between(-6, 6), VY = poolChance.Between(-3, 3), VH = poolChance.Between(12, 34),
        Lasts = lasts * poolChance.Between(0.6, 1), Colour = StarSpecks[poolChance.Below(3)], Size = 1, Weight = 0, Shines = true,
    });

    // The place over the water where the five become one.
    static (double X, double Y) Knot(WellState? st) => st == null ? default : ((st.HomeX + 0.5) * World.TS + 82, (st.HomeY + 0.5) * World.TS - 34);

    void AddStarwell(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        if (session.Clock >= poolLook || session.Clock < poolLook - 1)
        {
            poolLook = session.Clock + 0.25;
            FindPool(session);
        }
        if (Pool is not { } pool) return;
        if (!pool.Ready)
        {
            pool.Make();
            return;
        }
        WellState? st = session.Starwell.State;
        if (st != null && (st.HomeX != pool.HomeX || st.HomeY != pool.HomeY)) st = null;
        double hx = (pool.HomeX + 0.5) * World.TS, hy = (pool.HomeY + 0.5) * World.TS;
        Follow(session, pool, st, clock, hx, hy);
        Wading(session, pool, clock);
        Stars(session, pool, st, clock);

        bool mother = sheCame > 0.01, small = calfCame > 0.01;
        double t = st is { Act: WellAct.Meets } ? st.For + (between - 1) * GameSession.Tick : 0;
        if (pool.Step(clock))
        {
            // They are painted as often as the water is.
            if (mother) she.Paint(clock, Leaping(t, Sim.Starwell.Leaps, Sim.Starwell.Falls), 1);
            if (small) calf.Paint(clock + 2, Leaping(t, CalfLeaps, CalfFalls), 0);
        }
        if (mother) InPool.Whales.Add(new PoolView.Whale(she.Whale, (float)sheCame));
        if (small) InPool.Whales.Add(new PoolView.Whale(calf.Whale, (float)calfCame));
        foreach (Swimmer one in (ReadOnlySpan<Swimmer>)[she, calf])
        {
            if (one == she ? !mother : !small) continue;
            double ground = one.Nose.Y - one.Going.Y * one.Whale.Length * 0.4;
            Lights.Add(new MovingLight { X = one.Nose.X - one.Going.X * 40, Y = ground, Reach = one == she ? 6 : 4, Colour = WhaleLight, Strength = 0.5 * (one == she ? sheCame : calfCame) * (one.Nose.Z > 0 ? 1 : Math.Exp(one.Nose.Z / 60)) });
            if (!one.InAir) continue;
            Movers.Add(new Mover { Picture = one.Air, Glow = one.Air, OriginX = 0, OriginY = (int)ground - one.Whale.Top, X = one.Whale.Left, Y = ground, Depth = ground + 14, Order = 5, Id = one == she ? 900001 : 900002 });
        }
        if (mother) (InPool.BlueX, InPool.BlueY, InPool.Blue) = (she.Nose.X, she.Nose.Y, sheCame);
        if (session.Player.Alive && pool.Wet(PlayerX, PlayerY + session.Player.Body.HalfH)) (InPool.WarmX, InPool.WarmY, InPool.Warm) = (PlayerX, PlayerY, 1);
        for (int i = 0; i < foams.Length; i++)
            if (foams[i].Reach > 0 && clock - foams[i].Since < StarPool.FoamLasts && clock > foams[i].Since) InPool.Foams.Add(foams[i] with { Since = clock - foams[i].Since });
        if (st is { Act: WellAct.Meets }) Gift(t, hx, hy);
    }

    // The nearest well whose middle lies in a chunk about the player: as soon as that is made, so that its water is whole well before any of it is seen (Rings.Ready).
    void FindPool(GameSession session)
    {
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS), cx = Num.FloorDiv(px, Chunk.Size), cy = Num.FloorDiv(py, Chunk.Size), least = int.MaxValue;
        (int X, int Y) home = default;
        for (int j = -Keeping.Active; j <= Keeping.Active; j++)
            for (int i = -Keeping.Active; i <= Keeping.Active; i++)
                foreach (ushort heart in (ReadOnlySpan<ushort>)[Tiles.StarHeart, Tiles.StarHeartGiven])
                {
                    if (session.Census.Count(cx + i, cy + j, heart) == 0 || session.World.GetChunk(cx + i, cy + j) is not { } chunk) continue;
                    int at = Array.IndexOf(chunk.Tiles(TileLayer.Ground), heart), x = chunk.TileX + at % Chunk.Size, y = chunk.TileY + at / Chunk.Size, away = Math.Max(Math.Abs(px - x), Math.Abs(py - y));
                    if (away < least) (home, least) = ((x, y), away);
                }
        if (least == int.MaxValue)
        {
            Pool = null;
            return;
        }
        // Not until all of it is in the world: it is painted from its tiles, once.
        if (Pool is { } had && (had.HomeX, had.HomeY) == home || !InTheWorld(session.World, home.X - Sim.Starwell.Reach - 3, home.Y - Sim.Starwell.Reach - 3, home.X + Sim.Starwell.Reach + 3, home.Y + Sim.Starwell.Reach + 3)) return;
        Pool = StarPool.Of(session.World, home.X, home.Y);
        (sheCame, calfCame, sheSwims, calfSwims, meetingFrom) = (0, 0, false, false, double.NaN);
        Array.Fill(woke, double.NegativeInfinity);
    }

    static bool InTheWorld(World world, int x0, int y0, int x1, int y1)
    {
        for (int cy = Num.FloorDiv(y0, Chunk.Size); cy <= Num.FloorDiv(y1, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(x0, Chunk.Size); cx <= Num.FloorDiv(x1, Chunk.Size); cx++)
                if (world.GetChunk(cx, cy) == null) return false;
        return true;
    }

    const double CalfLeaps = 11.6, CalfFalls = 13.8;

    // How far one is in a leap's own hold of herself: from as she comes out to after she has fallen in.
    static double Leaping(double t, double leaps, double falls) => t <= 0 ? 0 : Ease((t - leaps) / 0.6) * (1 - Ease((t - falls + 0.2) / 0.5));

    static readonly (double, double)[] HerDepth = [(0, -27), (7.6, -27), (9.4, -36), (10.45, -58), (11, 0)], HerDepthAfter = [(13.6, 0), (14.1, -60), (15.6, -66), (18.2, -30)],
        CalfDepth = [(0, -14), (10.4, -14), (11.2, -26), (11.6, 0)], CalfDepthAfter = [(13.8, 0), (14.2, -30), (15.8, -36), (18.2, -14)],
        HerTurn = [(10.7, 0), (11.7, -1.25), (12.7, -1.6), (14.0, -0.9), (14.8, 0)], CalfTurn = [(11.6, 0), (12.4, 1.0), (13.6, 4.6), (14.2, 6.2832)];

    // Their ways while they meet: she from where she was, both round the middle, a leap each over it, and round again.
    void PlanMeeting(double hx, double hy)
    {
        Vector3 nose = she.Nose;
        (double gx, double gy) = she.Going;
        (double, double, double) Round(double at, double turn) => (at, hx + 132 * Math.Cos(turn), hy + 10 + 68 * Math.Sin(turn));
        var hers = new List<(double, double, double)> { (0, nose.X, nose.Y), (0.9, nose.X + gx * 34, nose.Y + gy * 28), (2.4, hx - 30, hy + 84) };
        for (double at = 3.8; at < 10.1; at += 0.62) hers.Add(Round(at, 1.25 - 5 * (at - 3.8) / 6.2));
        hers.AddRange([(11, hx - 112, hy + 54), (13.6, hx + 154, hy), (14.5, hx + 192, hy + 16), (15.7, hx + 176, hy + 58), (16.9, hx + 120, hy + 82), (18.3, hx + Sim.Starwell.EndX, hy + Sim.Starwell.EndY)]);
        herWay = new SwimWay([.. hers]);
        var small = new List<(double, double, double)> { (0, hx + 146, hy - 32), (2.6, hx + 98, hy - 34), (3.6, hx + 60, hy - 52) };
        for (double at = 4.3; at < 11; at += 0.55) small.Add(Round(at, 1.25 - Math.PI - (at < 8.6 ? 3.7 * (at - 4.3) / 4.3 : 3.7 + 3.2 * (at - 8.6) / 2.3)));
        small.AddRange([(CalfLeaps, hx - 82, hy + 90), (CalfFalls, hx + 100, hy + 60), (14.8, hx + 146, hy + 68), (16, hx + 160, hy + 80), (17.2, hx + 112, hy + 92), (18.3, hx + 96, hy + 96)]);
        calfWay = new SwimWay([.. small]);
    }

    // Moves both on, a sixtieth of a second at a time.
    void Follow(GameSession session, StarPool pool, WellState? st, double clock, double hx, double hy)
    {
        if (clock - sweptTo is > 0.5 or < 0) sweptTo = clock - GameSession.Tick;
        const double dt = GameSession.Tick;
        bool there = st is { Act: not WellAct.Sleeps };
        while (clock - sweptTo >= dt)
        {
            sweptTo += dt;
            (double X, double Y) herPlace = (she.Nose.X, she.Nose.Y), calfPlace = (calf.Nose.X, calf.Nose.Y);
            sheCame = Math.Clamp(sheCame + (there ? 0.34 : -0.5) * dt, 0, 1);
            if (st == null || !there)
            {
                // She goes on as she went, and down.
                if (sheCame <= 0) (sheSwims, calfSwims, calfCame) = (false, false, 0);
                else if (sheSwims) she.Add(she.Nose.X + she.Going.X * 20 * dt, she.Nose.Y + she.Going.Y * 17 * dt, she.Nose.Z - 14 * dt, 0);
                calfCame = Math.Min(calfCame, sheCame);
                if (calfCame > 0 && calfSwims) calf.Add(calf.Nose.X + calf.Going.X * 20 * dt, calf.Nose.Y + calf.Going.Y * 17 * dt, calf.Nose.Z - 14 * dt, 0);
                continue;
            }
            double behind = clock - sweptTo;
            if (st.Act == WellAct.Meets)
            {
                double t = st.For - behind;
                if (herWay == null || double.IsNaN(meetingFrom))
                {
                    if (!sheSwims) she.Come(st.X, st.Y, -27, st.DirX, st.DirY);
                    (sheSwims, meetingFrom) = (true, session.Clock);
                    PlanMeeting(hx, hy);
                }
                (double x, double y) = herWay!.At(t);
                double u = (t - Sim.Starwell.Leaps) / (Sim.Starwell.Falls - Sim.Starwell.Leaps);
                she.Add(x, y, u is > 0 and < 1 ? 118 * 4 * u * (1 - u) : SwimWay.Along(u <= 0 ? HerDepth : HerDepthAfter, t), SwimWay.Along(HerTurn, t));
                Meet(pool, she, herPlace, t, dt, Sim.Starwell.Leaps, Sim.Starwell.Falls, 1);
                (x, y) = calfWay!.At(t);
                if (!calfSwims) calf.Come(x, y, -14, -1, -0.2);
                calfSwims = true;
                u = (t - CalfLeaps) / (CalfFalls - CalfLeaps);
                calf.Add(x, y, u is > 0 and < 1 ? 62 * 4 * u * (1 - u) : SwimWay.Along(u <= 0 ? CalfDepth : CalfDepthAfter, t), t < 15 ? SwimWay.Along(CalfTurn, t) : 0);
                calfCame = t < Sim.Starwell.Knits - 0.5 ? 0 : Math.Min(1, calfCame + dt / 0.9);
                Meet(pool, calf, calfPlace, t, dt, CalfLeaps, CalfFalls, 0.5);
                continue;
            }
            (herWay, calfWay, meetingFrom) = (null, null, double.NaN);
            if (!sheSwims) she.Come(st.X, st.Y, -130, st.DirX, st.DirY);
            sheSwims = true;
            // Up from far down, and then as deep as she likes to be: nearer the top as she comes on faster.
            double deep = st.Act == WellAct.Rises ? -130 + 100 * Ease(st.For / Sim.Starwell.RisesFor) : -30 + 5 * Math.Sin(sweptTo * 0.5), z = she.Nose.Z + (deep - she.Nose.Z) * 0.03;
            double f = Math.Clamp(behind / GameSession.Tick, 0, 1);
            she.Add(Num.Lerp(st.X, st.PreviousX, f), Num.Lerp(st.Y, st.PreviousY, f), z, 0);
            if (sheCame > 0.4) Wake(pool, she, herPlace);
            if (!st.Given)
            {
                (calfSwims, calfCame) = (false, 0);
                continue;
            }
            // Her calf keeps beside her, and a little behind.
            double cx = she.Nose.X - she.Going.X * 78 - she.Going.Y * 52, cy = she.Nose.Y - she.Going.Y * 60 + she.Going.X * 40;
            if (!calfSwims) calf.Come(cx - she.Going.X * 30, cy - she.Going.Y * 30, -40, she.Going.X, she.Going.Y);
            calfSwims = true;
            calfCame = Math.Min(1, calfCame + 0.5 * dt);
            double wx = cx - calf.Nose.X, wy = cy - calf.Nose.Y, far = Math.Sqrt(wx * wx + wy * wy) + 1e-6, fast = Math.Min(70, 16 + far * 1.1);
            double dx = calf.Going.X + wx / far * 2.6 * dt, dy = calf.Going.Y + wy / far * 2.6 * dt, l = Math.Sqrt(dx * dx + dy * dy) + 1e-6;
            calf.Add(calf.Nose.X + dx / l * fast * dt, calf.Nose.Y + dy / l * fast * dt * 0.85, calf.Nose.Z + (-17 + 4 * Math.Sin(sweptTo * 0.8) - calf.Nose.Z) * 0.03, 0);
            if (calfCame > 0.4) Wake(pool, calf, calfPlace);
        }
    }

    // One who swims near the top pushes water before her and lets it fall in behind: more the nearer she is to it.
    static void Wake(StarPool pool, Swimmer one, (double X, double Y) was)
    {
        double k = one.Whale.Length / 172, back = 26 * k, near = Math.Clamp((one.Nose.Z + 56) / 30, 0, 1);
        if (near <= 0) return;
        pool.Plough(was.X - one.Going.X * back, was.Y - one.Going.Y * back * 0.85, one.Nose.X - one.Going.X * back, one.Nose.Y - one.Going.Y * back * 0.85, 0.040 * near * (0.7 + 0.3 * k), 6 + 8 * k);
    }

    // What one does to the water while they meet: her wake, and where she comes out of it and falls in.
    void Meet(StarPool pool, Swimmer one, (double X, double Y) was, double t, double dt, double leaps, double falls, double much)
    {
        bool Now(double when) => t - dt < when && t >= when;
        if (t < leaps - 0.3 && (one == she || t > Sim.Starwell.Knits)) Wake(pool, one, was);
        (double x, double y) = (one.Nose.X, one.Nose.Y);
        if (Now(leaps))
        {
            pool.Drop(sweptTo, x, y, 1.0 + 1.5 * much, 7 + 9 * much);
            Throw(x, y, (int)(34 * much) + 10, 20 + 18 * much, 60 + 66 * much, 6 + 10 * much, one.Going, 1.3);
            foams[nextFoam++ & 3] = new PoolView.Foam(sweptTo, x, y, 32 * (0.3 + 0.7 * much));
        }
        // Water runs off her as she goes over.
        if (t > leaps && t < falls && poolChance.Below(3) == 0)
            Temple.Dust.Add(new Dust.Speck { X = x - one.Going.X * poolChance.Between(10, 110 * (0.5 + much / 2)), Y = y - one.Going.Y * 40 + poolChance.Between(-6, 8), H = Math.Max(4, one.Nose.Z * poolChance.Between(0.4, 0.9)), VX = one.Going.X * 24, VH = -4, Lasts = 1.5, Colour = WaterSpecks[poolChance.Below(3)], Size = 1, Weight = 150, Shines = true });
        if (Now(falls))
        {
            pool.Drop(sweptTo, x, y, 1.4 + 2.8 * much, 8 + 13 * much);
            pool.Drop(sweptTo + 0.55, x, y, -1 - 2 * much, 6 + 8 * much); // it closes over her, and is thrown up
            Throw(x, y, (int)(80 * much) + 14, 46 + 40 * much, 80 + 90 * much, 8 + 14 * much, one.Going, 1.8);
            foams[nextFoam++ & 3] = new PoolView.Foam(sweptTo, x, y, 54 * (0.25 + 0.75 * much));
            // Drops of it come down round about for a while, and each rings.
            for (int k = 0; k < 16 * much + 5; k++)
                pool.Drop(sweptTo + poolChance.Between(0.7, 2.2), x + poolChance.Between(-96, 96) * (0.4 + 0.6 * much), y + poolChance.Between(-54, 54) * (0.4 + 0.6 * much), poolChance.Between(0.25, 0.7), 3);
        }
    }

    // Water thrown up from the edge of a round place, falling by its weight.
    void Throw(double x, double y, int many, double fast, double up, double round, (double X, double Y) going, double lasts)
    {
        for (int i = 0; i < many; i++)
        {
            double a = poolChance.Between(0, 2 * Math.PI), s = fast * poolChance.Between(0.3, 1), k = poolChance.Between(0.35, 1);
            Temple.Dust.Add(new Dust.Speck
            {
                X = x + Math.Cos(a) * round, Y = y + Math.Sin(a) * round * 0.6, H = 1, VX = Math.Cos(a) * s + going.X * 12, VY = Math.Sin(a) * s * 0.62 + going.Y * 8, VH = up * k,
                Lasts = Math.Min(lasts, 2 * up * k / 150 + 0.05), Colour = WaterSpecks[poolChance.Below(3)], Size = poolChance.Below(3) == 0 ? 2 : 1, Weight = 150, Shines = true,
            });
        }
    }

    // The rings of a frame: one from each step of whoever walks on it, and one now and then from a drop off the roof.
    void Wading(GameSession session, StarPool pool, double clock)
    {
        Player player = session.Player;
        double feet = PlayerY + player.Body.HalfH;
        if (player.Alive && pool.Wet(PlayerX, feet))
        {
            // Legs through water: a wake as they go, and each foot as it comes down.
            if (Math.Abs(PlayerX - wadedX) + Math.Abs(feet - wadedY) < 12) pool.Plough(wadedX, wadedY, PlayerX, feet, 0.085, 5);
            if (player.Striding && player.Stride < strode)
            {
                leftFoot = !leftFoot;
                pool.Drop(clock, PlayerX + (leftFoot ? -3 : 3), feet, 0.34, 3.4);
            }
        }
        (wadedX, wadedY) = (PlayerX, feet);
        strode = player.Stride;
        if (clock > nextDrop || clock < nextDrop - 10)
        {
            nextDrop = clock + poolChance.Between(1.8, 4.2);
            double x = pool.Left + poolChance.Between(0.12, 0.88) * pool.Wide, y = pool.Top + poolChance.Between(0.15, 0.85) * pool.High;
            if (pool.Wet(x, y)) pool.Drop(clock, x, y, 0.9, 3.4);
        }
    }

    // The five: asleep on the bottom, or up; and on their way to each other once they are all awake.
    void Stars(GameSession session, StarPool pool, WellState? st, double clock)
    {
        if (session.World.GetTile(TileLayer.Ground, pool.HomeX, pool.HomeY) != Tiles.StarHeart) return;
        double t = st is { Act: WellAct.Meets } ? st.For : -1;
        if (t > Sim.Starwell.Knits + 0.4) return;
        (double kx, double ky) = ((pool.HomeX + 0.5) * World.TS + 82, (pool.HomeY + 0.5) * World.TS - 34);
        for (int ty = pool.Top / World.TS; ty < (pool.Top + pool.High) / World.TS; ty++)
            for (int tx = Num.FloorDiv(pool.Left, World.TS); tx < Num.FloorDiv(pool.Left + pool.Wide, World.TS); tx++)
            {
                ushort ground = session.World.GetTile(TileLayer.Ground, tx, ty);
                if (ground is not (Tiles.SleepingStar or Tiles.WokenStar)) continue;
                int i = session.World.GetState(TileLayer.Ground, tx, ty) % 5;
                double x = (tx + 0.5) * World.TS, y = (ty + 0.5) * World.TS;
                if (ground == Tiles.SleepingStar)
                {
                    double near = Math.Sqrt((PlayerX - x) * (PlayerX - x) + (PlayerY - y) * (PlayerY - y));
                    InPool.Sleepers.Add(new PoolView.Sleeper(i, x, y, false, 0, Math.Clamp(1.6 - near / 60, 0, 1)));
                    continue;
                }
                double since = clock - woke[i], k = Ease((t - Sim.Starwell.Gathers - i * 0.12) / 1.5), high = 15 * Ease(since / 1.6) + 1.6 * Math.Sin(clock * 1.4 + i) + 16 * Math.Sin(k * Math.PI);
                double a = i / 5.0 * 2 * Math.PI + (t - 1) * 2, r = 24 * (1 - Ease((t - 2.2) / 1.4)), toX = kx + Math.Cos(a) * r, toY = ky + Math.Sin(a) * r * 0.6;
                (x, y) = (x + (toX - x) * k, y + (toY - y) * k);
                double bright = Ease(since / 0.6) * (1 - Ease((t - Sim.Starwell.Knits + 0.5) / 0.8));
                InPool.Sleepers.Add(new PoolView.Sleeper(i, x, y, true, high, bright));
                if (bright > 0.03) Shine(x, y, high, bright, i);
            }
    }

    // A star over the water: a point with four long arms, and its light.
    void Shine(double x, double y, double high, double bright, int id)
    {
        Movers.Add(new Mover { Picture = art.Twinkle, Glow = art.Twinkle, OriginX = art.Twinkle.Width / 2, OriginY = art.Twinkle.Height / 2, X = x, Y = y, H = high, Order = 5, Id = 900010 + id });
        Lights.Add(new MovingLight { X = x, Y = y, Reach = 3.2, Colour = StarLight, Strength = 0.6 * bright });
    }

    // What comes down from the roof at the end.
    void Gift(double t, double hx, double hy)
    {
        double u = (t - Sim.Starwell.GiftComes) / (Sim.Starwell.GiftLands - Sim.Starwell.GiftComes);
        if (u is <= 0 or >= 1) return;
        double high = 150 * (1 - u) * (1 - 0.35 * u) + 8;
        Shine(hx + 8 * Math.Sin(u * 7) * (1 - u), hy, high, 1, 9);
        if (poolChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = hx + poolChance.Between(-3, 3), Y = hy, H = high + poolChance.Between(0, 8), VX = poolChance.Between(-5, 5), VH = 5, Lasts = 1.1, Colour = StarSpecks[poolChance.Below(3)], Size = 1, Shines = true });
    }
}
