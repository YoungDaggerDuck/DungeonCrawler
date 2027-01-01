// The raven captain (decision 0264): he leaves it to the others for as long as there are enough of them, and throws from behind them; then he does all he can, and each is seen coming; he comes up behind somebody, and whoever turns round in time is not hit; no blow stops him; and he calls two to his help once.
// The goblins' chief is held to the same in ChiefTests; how hard he is is measured elsewhere (SANDBOX_MEASURE=1), and CampFilmTests films him.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class CaptainTests
{
    const int TS = World.TS;

    static MoveKind Its(Mob mob) => mob.Kind.Moves[Math.Max(0, mob.Move)];
    static string Name(MoveKind m) => m.Behind > 0 ? "behind" : m.Blow.Length > 0 ? m.Blow : m.Shoots;

    static (Play Play, Mob Captain) Alone(int seed, double far = 4)
    {
        Play play = MannerTests.Broad(seed);
        play.Session.Spawning.Quiet = true;
        return (play, play.Session.Mobs.Spawn(Creatures.RavenCaptain, play.Player.Body.X + far * TS, play.Player.Body.Y));
    }

    [Test]
    public static void HeDoesAllHeCanAndEachIsSeenComing()
    {
        var done = new Dictionary<string, int>();
        var hurt = new Dictionary<string, int>();
        double least = double.MaxValue;
        for (int seed = 1; seed <= 4; seed++)
        {
            (Play play, Mob captain) = Alone(seed);
            GameSession s = play.Session;
            string at = "";
            s.Fighting.Landed += hit =>
            {
                if (hit.Target is not Player || hit.By != captain || at.Length == 0) return;
                hurt[at] = hurt.GetValueOrDefault(at) + 1;
                // (What he threw may land while he begins something else.)
                if (!captain.OnItsHeels && Charge.Running(captain)) least = Math.Min(least, captain.StateTime);
            };
            for (int k = 0; k < 60 * 60; k++)
            {
                (play.Player.Health, captain.Health) = (play.Player.MaxHealth, captain.MaxHealth * 0.7);
                MobState was = captain.State;
                play.Stand(play.Player.Body.X / TS, play.Player.Body.Y / TS);
                s.Step();
                if (captain.State != was && captain.State is MobState.Attack or MobState.Blinks) done[at = Name(Its(captain))] = done.GetValueOrDefault(at) + 1;
            }
        }
        foreach (MoveKind move in Creatures.Of(Creatures.RavenCaptain).Moves)
        {
            string name = Name(move);
            Check.That(done.GetValueOrDefault(name) >= 4, $"He does it now and again: {name} ({done.GetValueOrDefault(name)} times in four minutes).");
            Check.That(move.Behind > 0 || hurt.GetValueOrDefault(name) > 0, $"And it lands on somebody who only stands there: {name} ({hurt.GetValueOrDefault(name)}).");
        }
        Check.That(least >= 0.40, $"Nothing he begins lands sooner than one can see it coming ({least:0.00} s).");
    }

    [Test]
    public static void HeComesUpBehindSomebodyAndThenCuts()
    {
        int seen = 0, behind = 0, cuts = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            (Play play, Mob captain) = Alone(seed, far: 5);
            GameSession s = play.Session;
            for (int k = 0; k < 60 * 40; k++)
            {
                (play.Player.Health, captain.Health) = (play.Player.MaxHealth, captain.MaxHealth * 0.7);
                MobState was = captain.State;
                // (They look to the east all the while.)
                s.Input.AimX = play.Player.Body.X + 60;
                s.Input.AimY = play.Player.Body.Y;
                s.Step();
                if (was != MobState.Blinks || captain.State == MobState.Blinks) continue;
                seen++;
                double dx = captain.Body.X - play.Player.Body.X, dy = captain.Body.Y - play.Player.Body.Y, far = Math.Sqrt(dx * dx + dy * dy) / TS;
                Check.That(far < 2.6, $"He is right behind them ({far:0.0} tiles).");
                if (dx < 0) behind++;
                for (int n = 0; n < 12 && captain.State != MobState.Attack; n++) { play.Player.Health = play.Player.MaxHealth; s.Step(); }
                if (captain.State == MobState.Attack && captain.Blow?.Name == "rook-cut") cuts++;
            }
        }
        Check.That(seen >= 6, $"He does it often enough to be seen at it ({seen}).");
        Check.That(behind >= seen - 1, $"He is there where they do not look ({behind} of {seen}).");
        Check.That(cuts >= seen - 1, $"And he cuts at once ({cuts} of {seen}).");
    }

    [Test]
    public static void HeLeavesItToTheOthersWhileThereAreEnoughOfThem()
    {
        (GameSession s, Camp camp) = CampTests.Roused(1);
        Mob captain = s.Mobs.All.First(m => m.Camp == camp.Number && m.Kind.Id == Creatures.RavenCaptain);
        int near = 0, blows = 0, thrown = 0, all = 0;
        for (int k = 0; k < 60 * 14; k++)
        {
            s.Player.Health = s.Player.MaxHealth;
            MobState was = captain.State;
            s.Step();
            if (captain.State is not (MobState.Chase or MobState.Attack)) continue;
            all++;
            Check.That(captain.StandsAside, "With all the others on their feet he keeps out of it.");
            double dx = captain.Body.X - s.Player.Body.X, dy = captain.Body.Y - s.Player.Body.Y;
            if (dx * dx + dy * dy < 2.2 * TS * 2.2 * TS) near++;
            if (was != MobState.Attack && captain.State == MobState.Attack) { if (captain.Shoots.Length > 0) thrown++; else blows++; }
        }
        Check.That(blows == 0, $"He strikes nobody while the others do it for him ({blows}).");
        Check.That(all > 300 && near < all / 4, $"He keeps off ({near} of {all} ticks close by).");
        // Once only two are left he comes himself.
        foreach (Mob m in s.Mobs.All.Where(m => m.Camp == camp.Number && m != captain).Skip(2).ToList()) s.Mobs.LetGo(m);
        s.Step();
        Check.That(!captain.StandsAside, "With two of them left he comes himself.");
    }

    [Test]
    public static void NoBlowStopsHimAndHeCallsOnce()
    {
        (Play play, Mob captain) = Alone(3, far: 2);
        GameSession s = play.Session;
        for (int k = 0; k < 60 * 20; k++)
        {
            (play.Player.Health, captain.Health) = (play.Player.MaxHealth, captain.MaxHealth);
            if (k % 12 == 0) { captain.SafeFor = 0; s.Fighting.Land(captain, new Hit(9, -40, 0, play.Player)); }
            s.Step();
            Check.That(captain.State != MobState.Stagger, "He is never thrown out of what he does.");
        }
        Check.Equal(0, captain.Mustered, "Whole, he calls nobody.");
        for (int k = 0; k < 60 * 30; k++) { (play.Player.Health, captain.Health) = (play.Player.MaxHealth, captain.MaxHealth * 0.4); s.Step(); }
        Check.Equal(1, captain.Mustered, "At half of his health he calls, once.");
        Check.Equal(2, s.Mobs.All.Count(m => m != captain && m.Alive), "And two come.");
    }
}
