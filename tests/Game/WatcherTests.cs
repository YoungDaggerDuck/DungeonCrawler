// The watchers (Game.Sim's Watchers, decision 0239): that they are stone until their chest is opened, however long one stays; that they wake two at a time, from the chest on, and the lamps with them; what their blow does and whom it misses; that the lamps burn again as they fall, and it is quiet then for good; that they are
// stone again as soon as nobody is there; and what is kept of them.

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

    // Set down in the hall, at a place of its map.
    static WatchHall Goes(GameSession s, double x, double y)
    {
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "watchers");
        s.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
        for (int k = 0; k < 40; k++) s.Step();
        s.Player.StandAt((laid.X + x) * TS, (laid.Y + y) * TS);
        s.Step();
        return s.Watchers.Halls.First(h => h.X == laid.X && h.Y == laid.Y);
    }

    static void Steps(GameSession s, double seconds, Action? each = null)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            each?.Invoke();
            s.Step();
            s.Input = default;
        }
    }

    // E at the chest, from before it.
    static void Opens(GameSession s, WatchHall hall)
    {
        Check.That(!s.Watchers.Awake(hall), "the chest is shut");
        s.Player.StandAt((hall.X + 8) * TS, (hall.Y + 3.7) * TS);
        s.Input = new PlayerInput { AimX = s.Player.Body.X, AimY = s.Player.Body.Y - 20, InteractPressed = true };
        s.Step();
        s.Input = default;
        Check.That(s.Watchers.Awake(hall), "one press opens it");
    }

    static Mob[] Up(GameSession s) => [.. s.Mobs.All.Where(m => m.Kind.Id == Creatures.Watcher && m.Alive)];

    static int Lit(GameSession s, WatchHall hall) => WatcherPlan.Lamps.Count(l => s.World.GetTile(TileLayer.Object, hall.X + l.X, hall.Y + l.Y) == Tiles.TempleLamp);

    [Test]
    public static void UntilTheChestIsOpenedTheyAreStone()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 7.5);
        (double, double)[] at = [.. hall.Folk.Select(w => (w.X, w.Y))];
        Steps(s, 20);
        Check.That(hall.Folk.All(w => w.Is == WatcherIs.Stone) && Up(s).Length == 0, "none of them does anything");
        Check.Equal(string.Join(" ", at), string.Join(" ", hall.Folk.Select(w => (w.X, w.Y))), "nor goes anywhere");
        Check.Equal(4000.0, s.Player.Health, "and nobody is hurt");
        Check.Equal(WatcherPlan.Lamps.Length, Lit(s, hall), "every lamp burns");
        // It is stone: one walks round it.
        Watcher w = hall.Folk[2];
        s.Player.StandAt(w.X + 30, w.Y);
        Steps(s, 1.5, () => s.Input = new PlayerInput { MoveX = -1, AimX = w.X, AimY = w.Y });
        Check.That(s.Player.Body.X > w.X + Watchers.HalfAcross, "nobody walks through one");
    }

    [Test]
    public static void OpenedTheyWakeTwoAtATimeFromTheChestOn()
    {
        foreach (int seed in (int[])[1, 3])
        {
            (GameSession s, WatchHall hall) = In(seed, 8, 7.5);
            Opens(s, hall);
            Steps(s, Watchers.First + 0.1);
            Check.Equal(WatcherPlan.Lamps.Length - 2, Lit(s, hall), "the two lamps by the chest go out first");
            Check.That(hall.Folk[0].Is == WatcherIs.Stirs && hall.Folk[1].Is == WatcherIs.Stirs && hall.Folk.Skip(2).All(w => w.Is == WatcherIs.Stone), "and the two that stand there stir, and no other");
            Steps(s, Watchers.Flies + Watchers.StirsFor + 0.1);
            Check.Equal(2, Up(s).Length, "a moment later they are up");
            Check.That(hall.Folk[0].Down && hall.Folk[1].Down, "and down from their slabs");
            // With both of them there the next two wait, though not for ever.
            Steps(s, Watchers.Soonest + 1);
            Check.Equal(2, Up(s).Length, "while both are up nobody else comes");
            // One of them falls: the next two are woken.
            Falls(s, Up(s)[0]);
            Steps(s, 0.2 + Watchers.Flies + Watchers.StirsFor + 0.2);
            Check.Equal(3, Up(s).Length, "with one of them gone the next two come");
            Check.That(hall.Folk[2].Down && hall.Folk[3].Down && !hall.Folk[4].Down, "those in the middle, and not yet those by the door");
            Steps(s, Watchers.Latest + 2.5);
            Check.Equal(5, Up(s).Length, "and the last two come in the end, whoever is still up");
        }
    }

    static void Falls(GameSession s, Mob mob)
    {
        for (int k = 0; k < 200 && mob.Alive; k++)
        {
            s.Fighting.Land(mob, new Hit(60, 0, 0, s.Player));
            s.Step();
        }
        Check.That(!mob.Alive, "it has fallen");
    }

    [Test]
    public static void AsTheyFallTheirLampsBurnAgainAndThenItIsQuiet()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 7.5);
        int falls = 0, burns = 0, quiet = 0;
        s.Watchers.Told += (moment, _, _, _) => { if (moment == WatchMoment.Falls) falls++; if (moment == WatchMoment.LampBurns) burns++; if (moment == WatchMoment.Quiet) quiet++; };
        Opens(s, hall);
        for (int k = 0; k < 60 * 60 && quiet == 0; k++)
        {
            foreach (Mob mob in Up(s)) if (mob.StateTime > 0.4) s.Fighting.Land(mob, new Hit(60, 0, 0, s.Player));
            s.Step();
        }
        Check.Equal((WatcherPlan.Posts.Length, WatcherPlan.Posts.Length, 1), (falls, burns, quiet), "each falls once and lights its lamp, and the last of them ends it");
        Check.Equal(WatcherPlan.Lamps.Length, Lit(s, hall), "every lamp burns again");
        Steps(s, 20);
        Check.Equal(0, Up(s).Length, "nobody comes any more");
        // Nor when one has been far away.
        double px = s.Player.Body.X, py = s.Player.Body.Y;
        s.Player.StandAt(px + 200 * TS, py);
        Steps(s, 1);
        s.Player.StandAt(px, py);
        Steps(s, 12);
        Check.Equal(0, Up(s).Length, "not after a long way there and back either");
        Check.That(hall.Folk.All(w => w.Is == WatcherIs.Fallen), "they have fallen, and stay so");
    }

    [Test]
    public static void WhoeverStandsUnderItsHandsIsHurtAndWhoeverStepsAsideIsNot()
    {
        double stands = Struck(false), aside = Struck(true);
        Check.That(stands > 12, $"under both its hands it hurts ({stands:0})");
        Check.That(aside <= 0, $"a step aside, once its arms are up, and it does not ({aside:0})");

        static double Struck(bool aside)
        {
            var p = new Play(new TextMap([.. Enumerable.Repeat(new string('.', 26), 18)]));
            p.Player.StandAt(12.5 * TS, 9.5 * TS);
            Mob mob = p.Spawn(Creatures.Watcher, 14.6, 9.5);
            double had = p.Player.Health;
            for (int k = 0; k < 60 * 12 && !(mob.State == MobState.Attack && mob.StateTime > 1.2); k++)
            {
                bool up = mob.State == MobState.Attack && mob.StateTime > 0.35;
                p.Session.Input = aside && up ? new PlayerInput { MoveY = -1, AimX = mob.Body.X, AimY = mob.Body.Y } : default;
                p.Session.Step();
            }
            Check.That(mob.State == MobState.Attack, "it came, and struck");
            return had - p.Player.Health;
        }
    }

    [Test]
    public static void WhenNobodyIsThereTheyAreStoneAgainWhereTheyStand()
    {
        (GameSession s, WatchHall hall) = In(1, 8, 7.5);
        Opens(s, hall);
        s.Player.StandAt((hall.X + 8) * TS, (hall.Y + 11.5) * TS);
        Steps(s, 6);
        Mob one = Up(s)[0];
        s.Fighting.Land(one, new Hit(40, 0, 0, s.Player));
        double hurt = one.Health;
        Check.That(hurt < one.MaxHealth, "one of them is hurt");
        s.Player.StandAt((hall.X + 8) * TS, (hall.Y + 14.6) * TS);
        s.Player.Health = 4000;
        Steps(s, Watchers.StiffensAfter + 0.2);
        Check.Equal(0, Up(s).Length, "outside the door there is nobody after one any more");
        Check.That(hall.Folk.Count(w => w.Is == WatcherIs.Stone && w.Down) == 2, "two stand where they were, and are stone");
        Check.That(hall.Folk.All(w => WatcherPlan.Within((int)(w.X / TS) - hall.X, (int)(w.Y / TS) - hall.Y)), "every one of them inside");
        Steps(s, 8);
        Check.Equal(4000.0, s.Player.Health, "and out there nobody is harmed");
        Check.Equal(WatcherPlan.Lamps.Length, Lit(s, hall), "their lamps burn");
        s.Player.StandAt((hall.X + 8) * TS, (hall.Y + 11.5) * TS);
        Steps(s, Watchers.Flies + Watchers.StirsFor + 0.3);
        Check.That(Up(s).Length >= 2, "whoever goes back in wakes them again");
        Check.That(Up(s).Any(m => Math.Abs(m.Health - hurt) < 0.01), "and what they were hurt they still are");
    }

    [Test]
    public static void ItGoesOnAfterASaveAsItWouldHave()
    {
        SavedOn.Ends("the watchers, up", 1, s =>
        {
            WatchHall hall = Goes(s, 8, 7.5);
            Opens(s, hall);
            Steps(s, 3.2);
            Check.Equal(2, Up(s).Length, "two are up");
        }, (s, tick) => s.Input = new PlayerInput { MoveX = Math.Cos(tick * 0.02), MoveY = Math.Sin(tick * 0.02) }, 60 * 8);
        SavedOn.Ends("the watchers, stirring", 1, s =>
        {
            WatchHall hall = Goes(s, 8, 7.5);
            Opens(s, hall);
            Steps(s, Watchers.First + Watchers.Flies + 0.3);
            Check.That(hall.Folk[0].Is == WatcherIs.Stirs, "two stir");
        }, (s, tick) => s.Input = default, 60 * 3);
    }

    /// <summary>What it costs somebody to fetch what is in the chest and to bring all of them down, by what they strike with and how late they notice: SANDBOX_MEASURE=1.</summary>
    [Test]
    public static void HowHardItIs()
    {
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        foreach (string sword in (string[])["stone-sword", "copper-sword", "iron-sword"])
            foreach (double notices in (double[])[0.15, 0.3, 0.55])
            {
                double lost = 0, took = 0;
                foreach (int seed in (int[])[1, 3, 4])
                {
                    (GameSession s, WatchHall hall) = In(seed, 8, 7.5);
                    s.Player.Bag.Put(0, new ItemStack(Items.Named(sword)!.Id, 1));
                    Opens(s, hall);
                    var who = new BeastFighter(notices);
                    double t = 0;
                    for (; t < 180 && hall.Folk.Any(w => w.Is != WatcherIs.Fallen); t += 1 / 60.0)
                    {
                        (double mx, double my, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
                        s.Input = new PlayerInput { MoveX = mx, MoveY = my, AimX = ax, AimY = ay, UseHeld = strikes, UsePressed = strikes, Slot = 0 };
                        s.Step();
                    }
                    lost += (4000 - s.Player.Health) / 10;
                    took += t;
                }
                Console.WriteLine($"  {sword,-13} notices after {notices:0.00} s: {lost / 3:0.0} hearts, {took / 3:0} s");
            }
    }
}
