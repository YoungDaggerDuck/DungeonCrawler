// The goblin chief (decision 0263): he can do several things and does them all, each is seen coming and lands on whoever stands still; no blow stops him; he calls others twice, and after he has gone round and round he does not know where he is. What he means to do next, what he did last and how often he has called are saved and hashed.
// How hard he is is measured elsewhere, with SANDBOX_MEASURE=1 (MannerTests); GoblinCampFilmTests films him.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class ChiefTests
{
    const int TS = World.TS;

    static string Name(Mob mob) => mob.Move < 0 ? "" : mob.Kind.Moves[mob.Move] is { Blow.Length: > 0 } m ? m.Blow : mob.Kind.Moves[mob.Move].Shoots;

    static (Play Play, Mob Chief) Alone(int seed, double far = 4)
    {
        Play play = MannerTests.Broad(seed);
        play.Session.Spawning.Quiet = true;
        return (play, play.Session.Mobs.Spawn(Creatures.GoblinChief, play.Player.Body.X + far * TS, play.Player.Body.Y));
    }

    [Test]
    public static void HeDoesAllHeCanAndEachIsSeenComing()
    {
        var done = new Dictionary<string, int>();
        var hurt = new Dictionary<string, int>();
        double least = double.MaxValue;
        for (int seed = 1; seed <= 4; seed++)
        {
            (Play play, Mob chief) = Alone(seed);
            GameSession s = play.Session;
            string at = "";
            double since = 0;
            s.Fighting.Landed += hit =>
            {
                if (hit.Target is not Player || hit.By != chief || at.Length == 0) return;
                hurt[at] = hurt.GetValueOrDefault(at) + 1;
                // (A second and a third stroke on the heels of the first come sooner: they are one thing seen coming.)
                if (!chief.OnItsHeels) least = Math.Min(least, since);
            };
            chief.Health = chief.MaxHealth * 0.75;
            for (int k = 0; k < 60 * 60; k++)
            {
                play.Player.Health = play.Player.MaxHealth;
                chief.Health = chief.MaxHealth * 0.75;
                play.Stand(play.Player.Body.X / TS, play.Player.Body.Y / TS);
                bool was = chief.State == MobState.Attack;
                s.Step();
                if (chief.State == MobState.Attack)
                {
                    if (!was) done[at = Name(chief)] = done.GetValueOrDefault(Name(chief)) + 1;
                    since = chief.StateTime;
                }
            }
        }
        foreach (MoveKind move in Creatures.Of(Creatures.GoblinChief).Moves)
        {
            string name = move.Blow.Length > 0 ? move.Blow : move.Shoots;
            Check.That(done.GetValueOrDefault(name) >= 4, $"He does it now and again: {name} ({done.GetValueOrDefault(name)} times in four minutes).");
            Check.That(move.Blow.Length == 0 || hurt.GetValueOrDefault(name) > 0, $"And it lands on somebody who only stands there: {name} ({hurt.GetValueOrDefault(name)}).");
        }
        Check.That(least >= 0.45, $"Nothing he begins lands sooner than one can see it coming ({least:0.00} s).");
    }

    [Test]
    public static void NoBlowStopsHim()
    {
        (Play play, Mob chief) = Alone(3, far: 2);
        GameSession s = play.Session;
        int begun = 0, landed = 0;
        for (int k = 0; k < 60 * 30; k++)
        {
            play.Player.Health = play.Player.MaxHealth;
            chief.Health = chief.MaxHealth;
            bool was = chief.State == MobState.Attack && chief.StateTime < 0.1;
            if (k % 12 == 0) { chief.SafeFor = 0; s.Fighting.Land(chief, new Hit(9, -40, 0, play.Player)); }
            MobState before = chief.State;
            s.Step();
            Check.That(chief.State != MobState.Stagger, "He is never thrown out of what he does.");
            if (chief.State == MobState.Attack && before != MobState.Attack) begun++;
            if (before == MobState.Attack && chief.State != MobState.Attack) landed++;
        }
        Check.That(begun >= 8 && landed >= begun - 1, $"Struck five times a second he goes through with all he begins ({landed} of {begun}).");
    }

    [Test]
    public static void HeCallsOthersTwiceAndNobodyStandsNearHimWhileHeDoes()
    {
        (Play play, Mob chief) = Alone(5, far: 2);
        GameSession s = play.Session;
        int Helpers() => s.Mobs.All.Count(m => m != chief && m.Alive);
        foreach ((double share, int times) in new[] { (0.60, 1), (0.30, 2) })
        {
            int had = Helpers();
            chief.Health = chief.MaxHealth * share;
            for (int k = 0; k < 60 * 12 && chief.Mustered < times; k++) { play.Player.Health = play.Player.MaxHealth; chief.Health = chief.MaxHealth * share; s.Step(); }
            Check.Equal(times, chief.Mustered, $"At {share:0%} of his health he has called {times} times.");
            Check.Equal(2, Helpers() - had, "Two come to his help.");
            double far = Math.Sqrt(Math.Pow(play.Player.Body.X - chief.Body.X, 2) + Math.Pow(play.Player.Body.Y - chief.Body.Y, 2)) / TS;
            Check.That(far > 2.0, $"Whoever stood by him was thrown back ({far:0.0} tiles).");
        }
        for (int k = 0; k < 60 * 20; k++) { play.Player.Health = play.Player.MaxHealth; chief.Health = chief.MaxHealth * 0.1; s.Step(); }
        Check.Equal(2, chief.Mustered, "And never a third time.");
    }

    [Test]
    public static void AfterHeHasGoneRoundAndRoundHeStandsDizzy()
    {
        int seen = 0;
        for (int seed = 1; seed <= 6 && seen < 3; seed++)
        {
            (Play play, Mob chief) = Alone(seed, far: 2);
            GameSession s = play.Session;
            for (int k = 0; k < 60 * 60 && seen < 3; k++)
            {
                play.Player.Health = play.Player.MaxHealth;
                chief.Health = chief.MaxHealth * 0.75;
                bool was = chief.Whirls;
                s.Step();
                if (!was || chief.Whirls) continue;
                seen++;
                while (chief.State == MobState.Attack) s.Step();
                int still = 0;
                for (; still < 60 * 4 && chief.State != MobState.Attack; still++) { play.Player.Health = play.Player.MaxHealth; chief.Health = chief.MaxHealth * 0.75; s.Step(); }
                Check.That(still >= 60 * 1.3, $"He strikes nobody for a while after it ({still / 60.0:0.0} s).");
            }
        }
        Check.That(seen >= 3, $"He goes round and round often enough to be seen at it ({seen}).");
    }

    [Test]
    public static void WhatHeIsAtIsSaved()
    {
        using var temp = new TempFolder("chief");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        GameSession s = first.Session;
        s.Spawning.Quiet = true;
        (int px, int py) = (Num.FloorToInt(s.Player.Body.X / TS), Num.FloorToInt(s.Player.Body.Y / TS));
        for (int x = -7; x <= 7; x++)
            for (int y = -5; y <= 5; y++)
            {
                s.World.SetTile(TileLayer.Ground, px + x, py + y, Tiles.EarthGround);
                s.World.SetTile(TileLayer.Object, px + x, py + y, Tiles.None);
                s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.None);
            }
        Mob chief = s.Mobs.Spawn(Creatures.GoblinChief, s.Player.Body.X + 2 * TS, s.Player.Body.Y);
        chief.Health = chief.MaxHealth * 0.6;
        for (int k = 0; k < 60 * 20 && !(chief.Mustered == 1 && chief.Before >= 0 && chief.Move >= 0 && chief.State == MobState.Attack); k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
        while (s.Flight.All.Count > 0) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
        Check.That(chief.Mustered == 1, "He has called once.");
        ulong now = s.Hash();
        Check.That(first.Saving.SaveNow().Done, "The world is saved.");
        for (int i = 0; i < 900; i++) s.Step();
        ulong end = s.Hash();
        first.Dispose();

        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.That(again.Notices.Count == 0, $"It opens with nothing to tell: {string.Join(" ", again.Notices)}");
        Check.Equal(now, again.Session.Hash(), "Opened again he is at what he was at.");
        again.Session.Spawning.Quiet = true;
        for (int i = 0; i < 900; i++) again.Session.Step();
        Check.Equal(end, again.Session.Hash(), "And fought on, it goes as it would have.");
    }
}
