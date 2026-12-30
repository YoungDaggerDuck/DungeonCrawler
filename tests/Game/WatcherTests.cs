// The watchers (Game.Sim's Watchers, decision 0219): that none ever moves while somebody looks at it, that they come when nobody does, where they stop, what they do then, and what is kept of them.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class WatcherTests
{
    const int TS = World.TS;

    static (GameSession S, WatchHall Hall) In(int seed, double x, double y)
    {
        GameSession s = NewGame.Start(seed);
        s.Spawning.Quiet = true;
        WatchHall hall = Goes(s, x, y);
        s.Player.MaxHealth = s.Player.Health = 4000;
        return (s, hall);
    }

    // Set down in the hall, at a place of its map, looking at the end where the chest is.
    static WatchHall Goes(GameSession s, double x, double y)
    {
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "watchers");
        s.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
        for (int k = 0; k < 40; k++) s.Step();
        s.Player.StandAt((laid.X + x) * TS, (laid.Y + y) * TS);
        return s.Watchers.Halls.First(h => h.X == laid.X && h.Y == laid.Y);
    }

    static void Looks(GameSession s, double x, double y) => s.Input = new PlayerInput { AimX = x, AimY = y, Slot = s.Input.Slot };

    static void Steps(GameSession s, double seconds, Action? each = null)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            each?.Invoke();
            s.Step();
        }
    }

    static double Far(GameSession s, Watcher w) => Math.Max(Math.Abs(w.AtX - s.Player.Body.X), Math.Abs(w.AtY - s.Player.Body.Y));

    [Test]
    public static void WhoeverIsLookedAtIsStone()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 7.5);
        Watcher west = hall.Folk[2], east = hall.Folk[3];
        double wx = west.AtX, wy = west.AtY, had = Far(s, east);
        Steps(s, 5, () => Looks(s, west.AtX, west.AtY));
        Check.Equal((wx, wy), (west.AtX, west.AtY), "the one that is looked at stays where it is");
        Check.That(west.Seen && !east.Seen, "one looks at that one, and not at the one behind");
        Check.That(Far(s, east) < had - 3 * TS, $"and the one behind has come nearer ({had / TS:0.0} tiles off, now {Far(s, east) / TS:0.0})");
    }

    [Test]
    public static void NoneEverMovesInSomebodysSight()
    {
        foreach (int seed in (int[])[1, 3])
        {
            (GameSession s, WatchHall hall) = In(seed, 8, 11.5);
            double angle = 0;
            int moved = 0, looks = 0;
            for (int tick = 0; tick < 60 * 40; tick++)
            {
                // Round and round, now quick and now slow, and up and down the hall.
                angle += 0.012 + 0.03 * Math.Abs(Math.Sin(tick * 0.004));
                Looks(s, s.Player.Body.X + Math.Cos(angle) * 60, s.Player.Body.Y + Math.Sin(angle) * 60);
                if (tick % 400 == 0) s.Player.StandAt((hall.X + 8) * TS, (hall.Y + 4 + tick / 400 % 3 * 3.5) * TS);
                (double X, double Y)[] before = [.. hall.Folk.Select(w => (w.AtX, w.AtY))];
                s.Step();
                for (int k = 0; k < before.Length; k++)
                {
                    Watcher w = hall.Folk[k];
                    bool went = (w.AtX, w.AtY) != before[k];
                    if (went) moved++;
                    if (w.Seen) looks++;
                    Check.That(!(went && w.Seen), $"seed {seed}: none moves in a tick in which it is looked at");
                    Check.That(WatcherPlan.Within(w.X - hall.X, w.Y - hall.Y), "none leaves the hall");
                    for (int o = 0; o < k; o++) Check.That((hall.Folk[o].X, hall.Folk[o].Y) != (w.X, w.Y), "no two stand on one tile");
                }
            }
            Check.That(moved > 200 && looks > 500, $"and they did move, and were looked at ({moved}, {looks})");
        }
    }

    [Test]
    public static void BesideSomebodyWhoDoesNotLookRoundItStrikes()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 9.5);
        int strikes = 0;
        s.Watchers.Told += (moment, _, _, _) => { if (moment == WatchMoment.Strikes) strikes++; };
        Watcher front = hall.Folk[1];
        double t = 0;
        for (; t < 20 && strikes == 0; t += 1 / 60.0)
        {
            Looks(s, front.AtX, front.AtY);
            s.Step();
        }
        Check.That(strikes > 0 && t > 1.2, $"one comes up from behind and strikes ({t:0.0} s)");
        Steps(s, 0.1);
        Check.That(s.Player.Health <= 4000 - Watchers.Harm * 0.9, "which hurts");
        // Look round in time, and it does not.
        (s, hall) = In(1, 8, 9.5);
        strikes = 0;
        s.Watchers.Told += (moment, _, _, _) => { if (moment == WatchMoment.Strikes) strikes++; };
        var who = new WatcherWalker(0.22);
        Steps(s, 25, () => { (double x, double y) = who.Looks(s, hall, 1 / 60.0); Looks(s, x, y); });
        Check.Equal(0, strikes, "whoever goes on looking round is not struck");
    }

    [Test]
    public static void NobodyWalksThroughOne()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 7.5);
        Watcher w = hall.Folk[2];
        for (int k = 0; k < 60 * 6; k++)
        {
            // (The others keep out of it.)
            foreach (Watcher other in hall.Folk) other.Rest = 5;
            s.Input = new PlayerInput { MoveX = -1, AimX = w.AtX, AimY = w.AtY };
            s.Step();
        }
        Check.That(s.Player.Body.X > w.AtX + Watchers.HalfAcross, $"one stops at it ({(s.Player.Body.X - w.AtX):0.0} px from its middle)");
        Check.That(Math.Abs(s.Player.Body.Y - w.AtY) < 14, "in front of it");
    }

    [Test]
    public static void WhoeverLeansOnOneShovesItATile()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 7.5);
        Watcher w = hall.Folk[2];
        // One that stands in the open, right to the west of them.
        (w.X, w.Y, w.FromX, w.FromY) = (hall.X + 7, hall.Y + 8, hall.X + 7, hall.Y + 8);
        s.Player.StandAt((hall.X + 9.2) * TS, (hall.Y + 8.5) * TS);
        for (int k = 0; k < 60 * 2.2; k++)
        {
            foreach (Watcher other in hall.Folk) if (other != w) other.Rest = 5;
            s.Input = new PlayerInput { MoveX = -1, AimX = w.AtX, AimY = w.AtY };
            s.Step();
        }
        Check.That(w.X < hall.X + 7 && w.Y == hall.Y + 8, $"it has gone the way they pushed ({w.X - hall.X}, {w.Y - hall.Y})");
        Check.That(s.Player.Body.X > w.AtX + Watchers.HalfAcross, "and they are not in it");
    }

    [Test]
    public static void OnceTheChestIsOpenTheyAreQuicker()
    {
        double slow = Comes(false), fast = Comes(true);
        Check.That(fast < slow * 0.75, $"with the chest open one is there in {fast:0.0} s, and with it shut in {slow:0.0} s");

        static double Comes(bool open)
        {
            (GameSession s, WatchHall hall) = In(1, 8, 11.5);
            if (open)
            {
                int x = hall.X + WatcherPlan.ChestX, y = hall.Y + WatcherPlan.ChestY;
                Check.That(!s.Watchers.Awake(hall), "the chest is shut");
                s.World.SetTile(TileLayer.Object, x, y, Tiles.None);
                s.World.SetTile(TileLayer.Object, x + 1, y, Tiles.None);
                Check.That(s.Watchers.Awake(hall), "and then it is not");
            }
            double t = 0;
            for (; t < 20 && hall.Folk.Min(w => Far(s, w)) > 1.6 * TS; t += 1 / 60.0)
            {
                Looks(s, s.Player.Body.X, s.Player.Body.Y + 60);
                s.Step();
            }
            return t;
        }
    }

    [Test]
    public static void ItsLockIsSlowAndWhoeverTurnsItLooksAtNothingElse()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 3.7);
        int turned = 0, died = 0;
        s.Watchers.Told += (moment, _, _, n) => { if (moment == WatchMoment.Turns) turned = n; if (moment == WatchMoment.LampDies) died++; };
        for (int k = 1; k <= Watchers.LockTurns; k++)
        {
            Check.That(!s.Watchers.Awake(hall), "it is shut");
            s.Input = new PlayerInput { AimX = s.Player.Body.X, AimY = s.Player.Body.Y + 60, InteractPressed = true };
            s.Step();
            Check.Equal(k, turned, "each press turns it once");
            if (k == Watchers.LockTurns) break;
            Check.That(s.Watchers.GazeY < -0.5, "with their hands on it they look at the lock, wherever they point");
            // Pressing on does nothing before it has turned.
            Steps(s, 0.2, () => s.Input = new PlayerInput { AimX = s.Player.Body.X, AimY = s.Player.Body.Y + 60, InteractPressed = true });
            Check.Equal(k, turned, "and it takes its time");
            Steps(s, Watchers.TurnsFor, () => Looks(s, s.Player.Body.X, s.Player.Body.Y + 60));
            Check.That(s.Watchers.GazeY > 0.5, "after that they can look round");
        }
        Steps(s, 0.1);
        Check.That(s.Watchers.Awake(hall), "the last of them opens it");
        Check.That(s.Watchers.Sees == Watchers.Far, "the lamps still burn");
        Steps(s, 3);
        Check.Equal(WatcherPlan.Lamps.Length, died, "and then they go out");
        foreach ((int x, int y) in WatcherPlan.Lamps) Check.Equal(Tiles.DeadLamp, s.World.GetTile(TileLayer.Object, hall.X + x, hall.Y + y), "every one of them");
        Check.That(s.Watchers.Sees < Watchers.Far / 2, "in the dark one does not see half as far");
    }

    [Test]
    public static void WhenNobodyIsThereTheyGoHome()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 9.5);
        Steps(s, 4, () => Looks(s, s.Player.Body.X, s.Player.Body.Y + 60));
        Check.That(hall.Folk.Any(w => Far(s, w) < 4 * TS), "they have come out");
        s.Player.StandAt((hall.X + 8) * TS, (hall.Y + 14.6) * TS);
        s.Player.Health = 4000;
        Steps(s, 14, () => Looks(s, s.Player.Body.X, s.Player.Body.Y + 60));
        for (int k = 0; k < hall.Folk.Count; k++)
            Check.Equal((hall.X + WatcherPlan.Posts[k].X, hall.Y + WatcherPlan.Posts[k].Y), (hall.Folk[k].X, hall.Folk[k].Y), "each stands where it belongs again");
        Check.Equal(4000.0, s.Player.Health, "and outside the hall nobody is harmed");
    }

    [Test]
    public static void ItGoesOnAfterASaveAsItWouldHave()
        => SavedOn.Ends("the watchers, coming", 1, s =>
        {
            WatchHall hall = Goes(s, 8, 10.5);
            Steps(s, 1.4, () => Looks(s, s.Player.Body.X + 60, s.Player.Body.Y));
            Check.That(hall.Folk.Any(w => w.Gone < 1), "one is on its way");
        }, (s, tick) => Looks(s, s.Player.Body.X + Math.Cos(tick * 0.02) * 60, s.Player.Body.Y + Math.Sin(tick * 0.02) * 60), 60 * 5);

    /// <summary>How much of somebody is left who fetches what is in the chest and goes out again, by how often they look round: SANDBOX_MEASURE=1.</summary>
    [Test]
    public static void HowHardItIs()
    {
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        foreach (double every in (double[])[0.25, 0.5, 1.0, 99])
        {
            double lost = 0, took = 0;
            foreach (int seed in (int[])[1, 3, 4])
            {
                (GameSession s, WatchHall hall) = In(seed, 8, 13.4);
                var who = new WatcherWalker(every);
                int stage = 0;
                double t = 0, waits = 0;
                bool presses = false;
                for (; t < 60 && stage < 3; t += 1 / 60.0)
                {
                    (double X, double Y) to = stage == 0 ? ((hall.X + 8) * TS, (hall.Y + 3.6) * TS) : ((hall.X + 8) * TS, (hall.Y + 14.6) * TS);
                    (double lx, double ly) = every < 90 ? who.Looks(s, hall, 1 / 60.0) : (to.X, to.Y);
                    (double mx, double my) = WatcherWalker.Goes(s, to.X, to.Y);
                    if (stage == 0 && mx == 0 && my == 0)
                    {
                        // At the chest: its lock is turned, with a look round between, and then a moment to take what there is.
                        waits += 1 / 60.0;
                        presses = !s.Watchers.Awake(hall) && !s.Watchers.Turning && waits > (every < 90 ? 0.3 : 0.05);
                        if (presses) waits = 0;
                        if (s.Watchers.Awake(hall) && waits > 1.0) stage = 1;
                    }
                    else presses = false;
                    if (stage == 1 && s.Player.Body.Y > (hall.Y + 13.6) * TS) stage = 3;
                    s.Input = new PlayerInput { MoveX = mx, MoveY = my, AimX = lx, AimY = ly, InteractPressed = presses };
                    s.Step();
                }
                lost += (4000 - s.Player.Health) / 10;
                took += t;
            }
            Console.WriteLine($"  looks round {(every < 90 ? $"every {every:0.00} s" : "never      ")}: {lost / 3:0.0} hearts, {took / 3:0.0} s");
        }
    }
}
