// The watchers as a frame shows them (decision 0239; Scene.cs is the hub; Game.Sim's Watchers says what each of them is): stone on their slabs until their chest is opened. Then the light flies out of a lamp and into a hood; the eyes come alight, and the cracks; dust runs off it, and it steps down. Up they are creatures: a
// walk of four pictures, by where they are on the ground, as the backs' is; both arms up, both arms down. One that falls sinks into its own rubble, and its light flies back to its lamp.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba WatcherEye = new(120, 240, 232), WatcherPale = new(214, 255, 248);
    static readonly Rgba[] WatchDust = [Rgba.Hex("#8a8894"), Rgba.Hex("#a8a6ae"), Rgba.Hex("#6c6a78")], WatchStone = [Rgba.Hex("#9ca1ab"), Rgba.Hex("#787c8d"), Rgba.Hex("#565969"), Rgba.Hex("#c2c5c6")];

    // Light on its way between a lamp and one of them: from where to where, how high at either end, since when, and for how long.
    readonly List<(double X, double Y, double High, double ToX, double ToY, double ToHigh, double Since, double Lasts)> watchLights = [];

    // Where a pair of hands is about to come down: gathered as they are drawn, and laid on the floor after them.
    readonly List<(double X, double Y, double Across, double Down, double Near, int Id)> watchRounds = [];

    void AttachWatchers(GameSession session)
    {
        session.Watchers.Told += (moment, x, y, k) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            WatchHall? hall = session.Watchers.Halls.FirstOrDefault(h => h.Here && Math.Abs((h.X + WatcherPlan.Wide / 2.0) * World.TS - x) < WatcherPlan.Wide * World.TS && Math.Abs((h.Y + WatcherPlan.High / 2.0) * World.TS - y) < WatcherPlan.High * World.TS);
            (double lampX, double lampY) = hall == null ? (x, y) : ((hall.X + WatcherPlan.Lamps[k].X + 0.5) * World.TS, (hall.Y + WatcherPlan.Lamps[k].Y + 1) * World.TS);
            switch (moment)
            {
                case WatchMoment.LightGoes:
                    if (hall == null) break;
                    Watcher to = hall.Folk[k];
                    watchLights.Add((x, y - 1, 17, to.X, to.Y + 7, 27, now, Watchers.Flies));
                    for (int n = 0; n < 8; n++) dust.Draw(x, y - 2, 17, x, y - 2, 30, 0.4, WatcherEye);
                    break;
                case WatchMoment.Stirs:
                    dust.Burst(x, y + 3, 10, 22, 12, 0.7, WatchDust, 1, 5);
                    bursts.Add((x, y - 12, now, 3.6, 0.5, WatcherEye));
                    break;
                case WatchMoment.StepsDown:
                    dust.Settle(x, y + 7, 13, WatchDust, 0.5);
                    break;
                case WatchMoment.Steps: dust.Burst(x, y + 6, 3, 20, 10, 0.35, WatchDust, 1, 4); break;
                case WatchMoment.Slams:
                    dust.Settle(x, y + 5, 18, FloorSmoke, 0.55);
                    dust.Burst(x, y + 5, 16, 92, 74, 0.5, WatchStone, 2, 5);
                    bursts.Add((x, y, now, 3.0, 0.22, WatcherPale));
                    (gulpShakes, gulpShakesBy) = (now, 1.5);
                    break;
                case WatchMoment.Falls:
                    dust.Burst(x, y + 5, 34, 74, 88, 0.9, WatchStone, 2, 6);
                    dust.Settle(x, y + 7, 20, FloorSmoke, 0.8);
                    bursts.Add((x, y - 12, now, 5.0, 0.5, WatcherEye));
                    watchLights.Add((x, y + 7, 22, lampX, lampY - 1, 17, now, Watchers.Returns));
                    break;
                case WatchMoment.Stiffens:
                    dust.Burst(x, y + 3, 8, 24, 16, 0.6, WatchDust, 1, 5);
                    watchLights.Add((x, y + 7, 27, lampX, lampY - 1, 17, now, Watchers.Returns));
                    break;
                case WatchMoment.LampBurns:
                    bursts.Add((x, y - 8, now, 5.0, 0.6, WatcherEye));
                    for (int n = 0; n < 9; n++) Sparkle(x, y - 12, 6, 10, [WatcherEye, WatcherPale], 0.8);
                    break;
                case WatchMoment.Quiet:
                    if (hall == null) break;
                    foreach ((int lx, int ly) in WatcherPlan.Lamps)
                        for (int n = 0; n < 7; n++) Sparkle((hall.X + lx + 0.5) * World.TS, (hall.Y + ly) * World.TS, 9, 18, [WatcherEye, WatcherPale], 1.4);
                    break;
            }
        };
    }

    // Those that are stone or stir, the slabs of the others, and light on its way. (Those that are up are drawn with the creatures.)
    void AddWatchers(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        foreach ((double x, double y, double across, double down, double near, int id) in watchRounds) AddRound(x, y, across, down, near, id);
        watchRounds.Clear();
        for (int at = 0; at < session.Watchers.Halls.Count; at++)
        {
            WatchHall hall = session.Watchers.Halls[at];
            if (!hall.Here) continue;
            for (int k = 0; k < hall.Folk.Count; k++)
            {
                Watcher w = hall.Folk[k];
                if (w.Down)
                {
                    double sx = (hall.X + WatcherPlan.Posts[k].X + 0.5) * World.TS, sy = (hall.Y + WatcherPlan.Posts[k].Y + 0.5) * World.TS + 7;
                    Picture slab = art.Watcher.Slab;
                    // (Whoever stands on it is in front of it.)
                    if (!FarOff(sx, sy)) Movers.Add(new Mover { Picture = slab.Colour, OriginX = slab.OriginX, OriginY = slab.OriginY, X = sx, Y = sy, Depth = sy - 15, Order = 1, Id = 7_710_000 + k });
                }
                if (w.Is is not (WatcherIs.Stone or WatcherIs.Stirs) || FarOff(w.X, w.Y)) continue;
                bool stirs = w.Is == WatcherIs.Stirs && w.For > 0;
                // It comes in fits: it shakes, is still, shakes harder.
                double u = stirs ? Math.Clamp(w.For / Watchers.StirsFor, 0, 1) : 0, fit = stirs ? Math.Max(0, Math.Sin(u * 17)) * (0.4 + u) : 0, shakes = Math.Round(1.3 * fit * Math.Sin(clock * 66 + k));
                Picture of = w.Down ? art.Watcher.Awake(WatcherPictures.Stands, w.Looks) : art.Watcher.Asleep(w.Looks);
                PixelCanvas? eyes = w.Down ? art.Watcher.Shines(WatcherPictures.Stands, w.Looks) : art.Watcher.AsleepEyes(w.Looks);
                double lit = stirs ? Math.Min(1, u * 2.2) * (0.8 + 0.2 * Math.Sin(clock * 40)) : 0;
                Movers.Add(new Mover { Picture = of.Colour, Glow = lit > 0 ? eyes : null, Dims = 1 - lit, OriginX = of.OriginX, OriginY = of.OriginY, X = w.X + shakes, Y = w.Y + 7, Order = 3, Id = 7_700_000 + k });
                if (lit > 0) Lights.Add(new MovingLight { X = w.X, Y = w.Y + (w.Looks == SpotWay.South ? 6 : 0), Reach = 2.4, Colour = WatcherEye, Strength = 0.6 * lit });
                if (stirs && fit > 0.5 && session.TickNo % 3 == 0) Temple.Dust.Add(new Dust.Speck { X = w.X + fishChance.Between(-7.0, 7.0), Y = w.Y + 7, H = fishChance.Between(12.0, 30.0), VX = fishChance.Between(-9.0, 9.0), VH = -8, Lasts = 0.8, Colour = WatchDust[(int)(session.TickNo % 3)], Size = 1, Weight = 120 });
            }
        }
        for (int k = watchLights.Count - 1; k >= 0; k--)
        {
            (double x, double y, double high, double toX, double toY, double toHigh, double since, double lasts) = watchLights[k];
            double u = (clock - since) / lasts;
            if (u is >= 1 or < -1)
            {
                watchLights.RemoveAt(k);
                continue;
            }
            // Slow to leave, and quick to get there; in a bow. What it leaves behind it goes out behind it.
            for (int j = 9; j >= 0; j--)
            {
                double v = u - 0.035 * j;
                if (v < 0) continue;
                double w = v * v * (3 - 2 * v) * 0.4 + v * v * 0.6, px = x + (toX - x) * w, py = y + (toY - y) * w, ph = high + (toHigh - high) * w + 46 * w * (1 - w);
                int size = j == 0 ? 3 : j < 4 ? 2 : 1;
                Temple.Lights.Add(new TempleView.Point(Math.Round(px - size / 2.0), Math.Round(py - ph - size / 2.0), j < 2 ? WatcherPale : WatcherEye, 1 - 0.09 * j, size));
                if (j == 0) Lights.Add(new MovingLight { X = px, Y = py - 6, Reach = 3.4, Colour = WatcherEye, Strength = 0.85 });
            }
        }
    }

    // One that is up.
    void AddWatcher(Mob mob, GameSession session, double between)
    {
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH, clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        SpotWay looks = mob.Heading switch { Heading.East => SpotWay.East, Heading.West => SpotWay.West, Heading.North => SpotWay.North, _ => SpotWay.South };
        int pose = WatcherPictures.Stands, sinks = 0;
        double trembles = 0;
        if (mob.State == MobState.Attack && Blows.Named(mob.Kind.Blow) is { } blow)
        {
            double since = t - blow.Windup;
            pose = since < 0 ? t < 0.20 ? WatcherPictures.Lifts : WatcherPictures.High : since < blow.LandsAt * 0.5 ? WatcherPictures.Lifts : since < blow.Lasts - 0.10 ? WatcherPictures.Down : WatcherPictures.Lifts;
            // Where it will come down, closing as it comes.
            if (since < blow.LandsAt) watchRounds.Add((x + mob.Strikes.X * blow.Ahead * World.TS, feet - 2 + mob.Strikes.Y * blow.Ahead * World.TS, blow.Radius * World.TS + 3, blow.Radius * World.TS * 0.86 + 2, Math.Clamp(t / blow.Windup, 0, 1), mob.Id));
            if (since is > -0.22 and < 0) trembles = Math.Round(Math.Sin(clock * 70));
        }
        else if (mob.State == MobState.Dying)
        {
            double u = Math.Clamp(t / Die.Lasts, 0, 1);
            (pose, sinks, trembles) = (WatcherPictures.Lifts, (int)(30 * u * u), Math.Round(1.4 * Math.Sin(clock * 80)));
        }
        else if (mob.Body.X != mob.PreviousX || mob.Body.Y != mob.PreviousY)
        {
            // A foot comes down as it is heard to (Watchers.StepAt).
            double step = Watchers.StepAt(mob.Heading, x, y) / 2;
            pose = WatcherPictures.Walks + Math.Min(3, (int)((step - Math.Floor(step)) * 4));
        }
        Picture of = art.Watcher.Awake(pose, looks);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(of.Colour, art.Watcher.Shines(pose, looks), StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = of.OriginX, OriginY = of.OriginY, X = x + trembles, Y = feet + sinks, Sunk = sinks, Depth = feet, Order = 3, Id = mob.Id, ShadowWidth = sinks > 8 ? 0 : 17 });
        Lights.Add(new MovingLight { X = x, Y = feet - 6 + (looks == SpotWay.South ? 5 : 0), Reach = pose == WatcherPictures.High ? 3.1 : 2.5, Colour = WatcherEye, Strength = 0.62 + 0.05 * Math.Sin(clock * 3 + mob.Id) });
    }
}
