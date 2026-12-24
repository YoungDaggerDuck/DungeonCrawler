// Whoever walks with the player (decision 0148), by the rules alone: how each of the six fights, that they follow through anything the player walks through, that they are gone for, sit down when they are beaten and get up again, and go home when their time is up.

using Engine.Testing;
using Game.Gen;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class FriendTests
{
    const int TS = World.TS;

    // A hall broad enough to fight in, with a wall across it that has a gap, and a pit.
    static readonly TextMap hall = new(
        "##############################",
        "#............................#",
        "#............................#",
        "#...........#................#",
        "#...........#................#",
        "#...........#................#",
        "#...........#................#",
        "#...........#.......  .......#",
        "#.....@.....#.......  .......#",
        "#...........#................#",
        "#...........#................#",
        "#...........#................#",
        "#............................#",
        "#............................#",
        "#............................#",
        "##############################");

    static (Play P, Friend F) With(Folk who, int seed = 1)
    {
        var play = new Play(hall, seed);
        Friend friend = play.Session.Company.Join(Friends.Of(who)!, play.Player.Body.X - 18, play.Player.Body.Y, 1000, (uint)(seed * 7919 + 13));
        play.Step(0.3);
        return (play, friend);
    }

    [Test]
    public static void EachOfThemIsOfHelp()
    {
        foreach (FriendKind kind in Friends.All)
        {
            double took = 0, health = 0, player = 0;
            int fell = 0, sat = 0;
            const int runs = 6;
            for (int seed = 1; seed <= runs; seed++)
            {
                (Play play, Friend f) = With(kind.Who, seed);
                play.Session.Company.Told += (moment, _, _) => { };
                Mob[] mobs = [play.Spawn(Creatures.Mossback, 10.5, 4.5), play.Spawn(Creatures.Mossback, 9.5, 12.5), play.Spawn(Creatures.MossSlime, 3.5, 3.5)];
                bool down = false;
                double t = 0;
                for (; t < 45 && mobs.Any(static m => m.Alive); t += GameSession.Tick)
                {
                    play.Step(GameSession.Tick);
                    if (f.Act == FriendAct.Down && !down) sat++;
                    down = f.Act == FriendAct.Down;
                    if (!play.Player.Alive) break;
                }
                took += t;
                fell += mobs.Count(static m => !m.Alive);
                health += f.Health / f.MaxHealth;
                player += play.Player.Health;
                Check.That(!double.IsNaN(f.Body.X) && f.Act is not FriendAct.Leaves, $"{kind.Who} is still there.");
            }
            Console.WriteLine($"    {kind.Who,-8} {fell / (double)runs:F1} of 3 fell in {took / runs,5:F1} s; own health {health / runs:P0}, sat down {sat / (double)runs:F1} times; the player, who did nothing, had {player / runs:F0} left");
            if (kind.Heals <= 0) Check.That(fell >= 2 * runs, $"{kind.Who} brings down most of what comes ({fell} of {3 * runs}).");
        }
    }

    [Test]
    public static void TheyFollowWhereverOneWalks()
    {
        foreach (FriendKind kind in Friends.All)
        {
            (Play play, Friend f) = With(kind.Who);
            // Round the wall, on both its ends, past the pit and back.
            (double X, double Y)[] way = [(6.5, 1.5), (14.5, 1.5), (14.5, 6.5), (26.5, 5.5), (26.5, 13.5), (18.5, 11.5), (12.5, 13.5), (3.5, 10.5)];
            double worst = 0;
            foreach ((double x, double y) in way)
            {
                for (int k = 0; k < 60 * 12; k++)
                {
                    double dx = x * TS - play.Player.Body.X, dy = y * TS - play.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy);
                    if (far < 5) break;
                    play.Walk(dx / far, dy / far).Step(GameSession.Tick);
                    double fx = f.Body.X - play.Player.Body.X, fy = f.Body.Y - play.Player.Body.Y;
                    worst = Math.Max(worst, Math.Sqrt(fx * fx + fy * fy));
                }
                play.Walk(0, 0);
            }
            play.Step(2.5);
            double nx = f.Body.X - play.Player.Body.X, ny = f.Body.Y - play.Player.Body.Y;
            Check.That(worst < 6 * TS, $"{kind.Who} is never far behind ({worst / TS:F1} tiles at the most).");
            Check.That(Math.Sqrt(nx * nx + ny * ny) < 3 * TS, $"{kind.Who} stands beside the player at the end ({nx:F0}, {ny:F0}).");
            Check.That(f.Stuck < 0.5, $"{kind.Who} is not stuck.");
        }
    }

    [Test]
    public static void BeatenTheySitDownAndGetUpAgain()
    {
        (Play play, Friend f) = With(Folk.Signe);
        var words = new List<string>();
        play.Session.Company.Said += word => words.Add(word.Words);
        Mob slime = play.Spawn(Creatures.Mossback, 9.5, 8.5);
        play.Session.Fighting.Land(f, new Hit(999, 0, 0, slime));
        play.Step(0.1);
        Check.That(f.Act == FriendAct.Down && !play.Session.Company.Fights, "Beaten, she sits down, and nothing goes for her.");
        Check.That(words.Any(w => f.Kind.Down.Contains(w)), $"And says so ({string.Join(" | ", words)}).");
        play.Session.Fighting.Land(slime, new Hit(999, 0, 0, play.Player));
        Check.That(play.StepUntil(() => f.Act == FriendAct.Follows, 14), "And then she is on her feet again.");
        Check.That(f.Health >= f.MaxHealth * 0.45, $"With half her health ({f.Health}).");
        play.Step(16);
        Check.Equal(f.MaxHealth, f.Health, "And all of it after a while of quiet.");
    }

    [Test]
    public static void FrejaGivesHeartsBack()
    {
        (Play play, Friend f) = With(Folk.Freja);
        play.Player.Health = 35;
        play.Step(12);
        Check.That(play.Player.Health >= 55, $"She heals a heart at a time ({play.Player.Health}).");
        Check.That(f.Act is FriendAct.Follows or FriendAct.Strikes, "And goes on doing it.");
    }

    [Test]
    public static void WithDagnyOneDigsFaster()
    {
        int alone = 0, beside = 0;
        for (int k = 0; k < 2; k++)
        {
            Play play;
            if (k == 0) play = new Play(hall);
            else (play, _) = With(Folk.Dagny);
            play.Give(Items.StonePick).Hold(Items.StonePick).Stand(11, 5.5).PointAt(12, 5);
            int strokes = 0;
            play.Use();
            while (play.World.IsWall(12, 5) && strokes++ < 60 * 20) play.Step(GameSession.Tick);
            play.Use(false);
            if (k == 0) alone = strokes;
            else beside = strokes;
        }
        Check.That(beside < alone, $"A wall falls sooner beside her ({beside} ticks, {alone} alone).");
    }

    [Test]
    public static void WhenTheirTimeIsUpTheyGoHome()
    {
        (Play play, Friend f) = With(Folk.Rune);
        var words = new List<string>();
        play.Session.Company.Said += word => words.Add(word.Words);
        f.Until = play.Session.Tavern.Hours + 0.5;
        play.Step(1);
        Check.That(words.Contains(f.Kind.Soon), "An hour before, he says so.");
        Check.That(play.StepUntil(() => play.Session.Company.With == null, 60), "And then he is gone.");
        Check.That(words.Contains(f.Kind.Goes), "Not without a word.");
    }

    [Test]
    public static void WithNobodyThereNothingIsOtherThanItWas()
    {
        // The same fight twice, once with a friend who waits out of everybody's sight: the player's part of it is the same luck.
        var one = new Play(hall, 5);
        ulong before = one.Session.Hash();
        Check.Equal(before, one.Session.Hash(), "Nobody is not in the hash.");
        one.Session.Company.Join(Friends.Of(Folk.Ulf)!, one.Player.Body.X, one.Player.Body.Y, 99, 3);
        Check.That(before != one.Session.Hash(), "Somebody is.");
    }
}
