// The watchers as a frame shows them (decision 0219; Scene.cs is the hub; Game.Sim's Watchers says where they stand): stone, and a small light in each hood that nobody looks into. In their hall one's look is a light: it lies on the floor before whoever is there, as broad as they see, so that one sees at once which of them it holds.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba WatcherEye = new(120, 240, 232), Gaze = new(214, 222, 255);
    static readonly Rgba[] WatchDust = [Rgba.Hex("#8a8894"), Rgba.Hex("#a8a6ae"), Rgba.Hex("#6c6a78")];

    // How bright one's look is there: it comes as one enters, and goes as one leaves. And where they have gone over the floor: the marks of it, and since when.
    double gaze;
    readonly List<(double X, double Y, bool Across, double At)> scrapes = [];

    void AttachWatchers(GameSession session)
    {
        session.Watchers.Told += (moment, x, y, _) =>
        {
            double now = session.Clock;
            switch (moment)
            {
                case WatchMoment.Scrapes:
                    Temple.Dust.Burst(x, y + 6, 5, 26, 14, 0.5, WatchDust, 1, 3);
                    break;
                case WatchMoment.Stops: Temple.Dust.Burst(x, y + 6, 8, 34, 20, 0.45, WatchDust, 1, 3); break;
                case WatchMoment.Turns:
                    for (int k = 0; k < 5; k++) Sparkle(x, y - 10, 7, 6, CoinLights, 0.5);
                    break;
                case WatchMoment.LampDies: Temple.Dust.Burst(x, y - 14, 14, 24, 40, 1.3, FloorSmoke, 1, 5); break;
                case WatchMoment.Strikes:
                    Temple.Dust.Burst(x, y, 16, 70, 60, 0.5, WatchDust, 1, 4);
                    bursts.Add((x, y - 14, now, 4, 0.35, WatcherEye));
                    (gulpShakes, gulpShakesBy) = (now, 1.8);
                    break;
            }
        };
    }

    void AddWatchers(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        bool within = session.Watchers.In() != null;
        gaze = Num.Approach(gaze, within ? 1 : 0, 0.05);
        if (gaze > 0.01) AddGaze(session, clock);
        for (int at = 0; at < session.Watchers.Halls.Count; at++)
        {
            WatchHall hall = session.Watchers.Halls[at];
            if (!hall.Here) continue;
            AddPips(hall, clock);
            bool awake = session.Watchers.Awake(hall), stirs = within || awake && hall.Empty < 6;
            for (int k = 0; k < hall.Folk.Count; k++)
            {
                Watcher w = hall.Folk[k];
                double x = w.AtX, y = w.AtY;
                if (FarOff(x, y)) continue;
                // (A tile is gone in one pull, quick at first: stone that is dragged.)
                double u = w.Gone, eased = u * (2 - u);
                (x, y) = ((w.FromX + (w.X - w.FromX) * eased + 0.5) * World.TS, (w.FromY + (w.Y - w.FromY) * eased + 0.5) * World.TS);
                bool goes = w.Gone < 1 && !w.Seen;
                double rocks = goes ? Math.Round(Math.Sin(clock * 44 + k)) * 0.5 : 0;
                Picture of = art.Watcher.Stone(w.Pose, w.Looks);
                Picture? eyes = art.Watcher.Eyes(w.Pose, w.Looks);
                bool lit = !w.Seen && stirs;
                Movers.Add(new Mover { Picture = of.Colour, Glow = lit ? eyes?.Colour : null, OriginX = of.OriginX, OriginY = of.OriginY, X = x + rocks, Y = y + 7, Order = 3, Id = 7_700_000 + k, ShadowWidth = 0 });
                if (lit) Lights.Add(new MovingLight { X = x, Y = y + (w.Looks == SpotWay.South ? 6 : 0), Reach = awake ? 2.6 : 2.0, Colour = WatcherEye, Strength = (awake ? 0.62 : 0.42) + 0.05 * Math.Sin(clock * 3 + k) });
            }
        }
    }

    // How far the lock is: a small light for each turn of it, over the chest, while one is at it.
    void AddPips(WatchHall hall, double clock)
    {
        if (hall.Turned is 0 or >= Watchers.LockTurns) return;
        double x = (hall.X + WatcherPlan.ChestX + 1) * World.TS, y = (hall.Y + WatcherPlan.ChestY + 1) * World.TS - 28;
        for (int k = 0; k < Watchers.LockTurns; k++)
        {
            bool done = k < hall.Turned, now = k == hall.Turned - 1 && hall.Turning > 0;
            double much = done ? now ? 0.6 + 0.4 * Math.Sin(clock * 24) : 1 : 0.30;
            Temple.Lights.Add(new TempleView.Point(Math.Round(x) - 11 + 5 * k, y, done ? HeartLight : Gaze, much, 2));
        }
        Lights.Add(new MovingLight { X = x, Y = y + 18, Reach = 2.4, Colour = HeartLight, Strength = 0.12 * hall.Turned });
    }

    // One's look, lying on the floor: a few lights one behind the other, each broader than the last.
    void AddGaze(GameSession session, double clock)
    {
        double gx = session.Watchers.GazeX, gy = session.Watchers.GazeY;
        // (In the dark it does not reach half as far.)
        int far = session.Watchers.Sees < Watchers.Far ? 3 : 5;
        for (int k = 0; k < far; k++)
        {
            double off = 20 + 27 * k;
            Lights.Add(new MovingLight { X = PlayerX + gx * off, Y = PlayerY + gy * off, Reach = 1.9 + 0.75 * k, Colour = Gaze, Strength = gaze * (0.50 - 0.055 * k) * (0.97 + 0.03 * Math.Sin(clock * 2.1 + k)) });
        }
    }
}
