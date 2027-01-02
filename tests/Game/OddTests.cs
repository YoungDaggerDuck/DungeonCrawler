// The rest of the dead, the eye that flies, and the living pots (decision 0265): each does what it is told of it. How they look is OddFilmTests'; that they can be told apart by how they bear themselves, and come where they should, is held with all the others in MannerTests and FoeTests.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class OddTests
{
    const int TS = World.TS;

    static (Play Play, GameSession S) Broad(int seed = 1)
    {
        Play play = MannerTests.Broad(seed);
        play.Session.Spawning.Quiet = true;
        return (play, play.Session);
    }

    static Mob Near(Play play, ushort kind, double x, double y = 0) => play.Session.Mobs.Spawn(kind, play.Player.Body.X + x * TS, play.Player.Body.Y + y * TS);

    static double Far(Play play, Mob mob) => Math.Sqrt(Math.Pow(mob.Body.X - play.Player.Body.X, 2) + Math.Pow(mob.Body.Y - play.Player.Body.Y, 2)) / TS;

    static void Runs(Play play, double seconds, Action? each = null)
    {
        for (int k = 0; k < seconds * 60; k++)
        {
            play.Player.Health = play.Player.MaxHealth;
            each?.Invoke();
            play.Session.Step();
        }
    }

    [Test]
    public static void APotIsAPotUntilSomebodyIsNear()
    {
        foreach (ushort kind in new[] { Creatures.Crockling, Creatures.Vase, Creatures.Flowerpot, Creatures.PotPile, Creatures.CrabJar })
        {
            (Play play, GameSession s) = Broad();
            Mob pot = Near(play, kind, 6);
            (double x, double y) = (pot.Body.X, pot.Body.Y);
            Runs(play, 4);
            Check.That(pot.State == MobState.Idle && pot.Body.X == x && pot.Body.Y == y, $"A {pot.Kind.Title} six tiles off stands there and is a pot.");
            play.Player.StandAt(pot.Body.X - 1.6 * TS, pot.Body.Y);
            Runs(play, 1);
            Check.That(pot.State != MobState.Idle, $"With somebody beside it the {pot.Kind.Title} is awake.");
        }
    }

    [Test]
    public static void ABladeSlidesOffAPotAndAPickCracksIt()
    {
        (Play play, GameSession s) = Broad();
        Mob pot = Near(play, Creatures.Crockling, 2);
        double full = pot.Health;
        s.Fighting.Land(pot, new Hit(18, 0, 0, play.Player));
        Check.That(full - pot.Health < 0.4 * 18, $"A sword's eighteen takes {full - pot.Health:0.0} off it.");
        int blows = 0;
        while (pot.Alive && blows < 10) { pot.SafeFor = 0; s.Fighting.Land(pot, new Hit(Blows.Named("pick")!.Harm, 0, 0, play.Player, Cracks: true)); blows++; }
        Check.That(blows <= 2, $"A stroke or two of a pick, and it is in pieces ({blows}).");
        Runs(play, 0.3);
        Check.Equal(1, s.Mobs.All.Count(m => m.Alive && Creatures.IsPotling(m.Kind.Id)), "Who lived in it is out.");
        // And it runs, and strikes nobody, and is gone in the end.
        int hits = 0;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        Runs(play, 30);
        Check.Equal(0, hits, "It strikes nobody.");
        Check.Equal(0, s.Mobs.All.Count(m => Creatures.IsPotling(m.Kind.Id)), "And after a while it has slipped away.");
    }

    [Test]
    public static void APileComesDownPotByPot()
    {
        // (The owner, 1 January 2027: "Stacked pots shouldn't turn into many large when killed.")
        (Play play, GameSession s) = Broad();
        Mob pile = Near(play, Creatures.PotPile, 2);
        Check.Equal(3, pile.Pieces, "Three pots stand one on another.");
        var seen = new List<int>();
        while (pile.Alive)
        {
            pile.SafeFor = 0;
            s.Fighting.Land(pile, new Hit(12, 0, 0, play.Player));
            if (pile.Alive && (seen.Count == 0 || seen[^1] != pile.Pieces)) seen.Add(pile.Pieces);
        }
        Check.That(seen.SequenceEqual([3, 2, 1]), $"It comes down pot by pot ({string.Join(", ", seen)}).");
        Runs(play, 0.4);
        Check.Equal(1, s.Mobs.All.Count(m => m.Alive), "And one of those who lived in them is out, and nobody else.");
        Check.That(s.Mobs.All.Any(m => m.Alive && Creatures.IsPotling(m.Kind.Id)), "It is a potling.");
    }

    [Test]
    public static void WhoeverRunsShowsTheirBack()
    {
        // (The owner, 1 January 2027: "Beets looking at the player when fleeing - fix.") Whoever flees looks where they run, or, standing to get their breath, away from whoever they fled from: never at them.
        foreach (ushort kind in new[] { Creatures.Rootling, Creatures.RootlingCarrot, Creatures.RootlingBeet, Creatures.Vase, Creatures.Potling, Creatures.TerraPotling, Creatures.LidPotling })
        {
            (Play play, GameSession s) = Broad();
            Mob mob = Near(play, kind, 1.6);
            int fled = 0, faced = 0;
            Runs(play, 5, () =>
            {
                if (mob.State != MobState.Flees || mob.Held > 0 || mob.StateTime < 0.25) return;
                fled++;
                (double lx, double ly) = mob.LooksAlong;
                double dx = play.Player.Body.X - mob.Body.X, dy = play.Player.Body.Y - mob.Body.Y, far = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy));
                if ((lx * dx + ly * dy) / far > 0.75) faced++;
            });
            Check.That(fled > 60, $"The {Creatures.Of(kind).Name} runs ({fled} ticks).");
            Check.That(faced * 12 < fled, $"And while it does the {Creatures.Of(kind).Name} does not look at whoever it runs from ({faced} of {fled} ticks).");
        }
    }

    [Test]
    public static void TheGoodVaseRunsAndCanBeCaught()
    {
        (Play play, GameSession s) = Broad();
        Mob vase = Near(play, Creatures.Vase, 3);
        int hits = 0;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        double most = 0;
        Runs(play, 6, () => most = Math.Max(most, Far(play, vase)));
        Check.That(most > 7, $"It gets well away from somebody who only stands there ({most:0.0} tiles).");
        Check.Equal(0, hits, "It strikes nobody.");
        // Whoever goes after it gets to it while it stands to catch its breath.
        bool caught = false;
        for (int k = 0; k < 60 * 30 && !caught; k++)
        {
            double dx = vase.Body.X - play.Player.Body.X, dy = vase.Body.Y - play.Player.Body.Y, far = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy));
            s.Input = new PlayerInput { MoveX = dx / far, MoveY = dy / far, AimX = vase.Body.X, AimY = vase.Body.Y };
            s.Step();
            caught = far < 1.5 * TS;
        }
        Check.That(caught, "Whoever goes after it gets to it.");
    }

    [Test]
    public static void TheFallenGetUpInTheLanternsLightAndLieDownAsItGoesOut()
    {
        (Play play, GameSession s) = Broad();
        Mob keeper = Near(play, Creatures.LanternKeeper, 7), bones = Near(play, Creatures.Rattler, 6, 2), farOff = Near(play, Creatures.Rattler, -6.5);
        foreach (Mob m in new[] { bones, farOff }) { m.SafeFor = 0; s.Fighting.Land(m, new Hit(999, 0, 0, play.Player)); }
        Check.That(bones.State == MobState.Fallen, "It has fallen.");
        bool up = false, fell = false;
        Runs(play, 3, () => up |= bones.Alive && bones.State == MobState.Chase);
        Check.That(up && bones.CalledBy == keeper.Id, "In the light of the lantern it gets up again.");
        Check.That(farOff.State == MobState.Fallen && !farOff.Lit, "Where its light does not fall it lies still.");
        keeper.SafeFor = 0;
        s.Fighting.Land(keeper, new Hit(10, 0, 0, play.Player));
        Check.That(keeper.Out > 0, "Struck, its lantern is out.");
        Runs(play, 0.2, () => fell |= bones.State == MobState.Fallen);
        Check.That(fell, "And what it had got up has fallen.");
        bool rose = false;
        Runs(play, Rousing.OutFor - 0.6, () => rose |= bones.Up >= 0);
        Check.That(!rose, "While the lantern is out it stays down.");
        up = false;
        Runs(play, 4, () => up |= bones.Up >= 0 || bones.Alive);
        Check.That(up, "And once it burns again it gets up.");
    }

    [Test]
    public static void TheOldMinerComesStraightThroughEarthAndStone()
    {
        (Play play, GameSession s) = Broad();
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        // Two tiles of rock all the way across, between him and the player.
        for (int y = -12; y <= 12; y++) { s.World.SetTile(TileLayer.Wall, px + 4, py + y, Tiles.EarthWall); s.World.SetTile(TileLayer.Wall, px + 5, py + y, Tiles.StoneWall); }
        Mob miner = Near(play, Creatures.DeadMiner, 8);
        int strokes = 0;
        bool dug = false;
        Runs(play, 16, () =>
        {
            if (miner.State == MobState.Digs && miner.StateTime == 0) strokes++;
            dug |= !s.World.IsWall(px + 4, py) || !s.World.IsWall(px + 4, py - 1) || !s.World.IsWall(px + 4, py + 1);
        });
        Check.That(strokes >= 2 && dug, $"He takes the rock down, a stroke at a time ({strokes}).");
        Check.That(Far(play, miner) < 3.5, $"And is there ({Far(play, miner):0.0} tiles).");
        // What somebody has built stays as it is.
        (play, s) = Broad(2);
        (px, py) = (Num.FloorToInt(play.Player.Body.X / TS), Num.FloorToInt(play.Player.Body.Y / TS));
        for (int y = -4; y <= 4; y++)
            for (int x = -4; x <= 4; x++)
                if (Math.Abs(x) == 4 || Math.Abs(y) == 4) s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.CastleWall);
        miner = Near(play, Creatures.DeadMiner, 7);
        Runs(play, 12);
        Check.That(Enumerable.Range(-4, 9).All(k => s.World.IsWall(px + 4, py + k)), "He does not take down what somebody has built.");
    }

    [Test]
    public static void OneOfTheDrownedThrowsFromAfarAndStabsCloseBy()
    {
        int thrown = 0, stabbed = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            (Play play, GameSession s) = Broad(seed);
            Mob one = Near(play, Creatures.Drowned, 4.5);
            Runs(play, 20, () =>
            {
                play.Stand(play.Player.Body.X / TS, play.Player.Body.Y / TS);
                if (one.State != MobState.Attack || one.StateTime > 1e-9) return;
                if (one.Shoots.Length > 0) { thrown++; Check.That(Far(play, one) > 2.0, $"It throws only from afar ({Far(play, one):0.0} tiles)."); }
                else stabbed++;
            });
        }
        Check.That(thrown >= 2 && stabbed >= 4, $"It does both ({thrown} thrown, {stabbed} stabbed).");
    }

    [Test]
    public static void AnEyeThatRunsIntoRockLiesThere()
    {
        int dazed = 0, hits = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            (Play play, GameSession s) = Broad(seed);
            int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
            // Walls two tiles off all round, so that whatever goes past somebody meets rock.
            for (int y = -7; y <= 7; y++)
                for (int x = -7; x <= 7; x++)
                    if (Math.Max(Math.Abs(x), Math.Abs(y)) == 7) s.World.SetTile(TileLayer.Wall, px + x, py + y, Tiles.StoneWall);
            Mob eye = Near(play, Creatures.Peeper, 4);
            s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
            bool was = false;
            for (int k = 0; k < 60 * 40; k++)
            {
                play.Player.Health = play.Player.MaxHealth;
                // Somebody who steps aside as it shuts its eye.
                bool comes = eye.State == MobState.Attack && eye.StateTime > 0.3;
                s.Input = new PlayerInput { MoveX = comes ? -eye.Strikes.Y : 0, MoveY = comes ? eye.Strikes.X : 0, AimX = eye.Body.X, AimY = eye.Body.Y };
                s.Step();
                if (eye.Dazed && !was) dazed++;
                was = eye.Dazed;
            }
        }
        Check.That(dazed >= 6, $"Past somebody who steps aside it runs into the rock, and lies there ({dazed} times).");
    }

    [Test]
    public static void WhatTheyAreAtIsSaved()
    {
        using var temp = new TempFolder("odd");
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
                s.World.SetTile(TileLayer.Wall, px + x, py + y, x == 4 ? Tiles.EarthWall : Tiles.None);
            }
        Mob Bring(ushort kind, double x, double y) => s.Mobs.Spawn(kind, s.Player.Body.X + x * TS, s.Player.Body.Y + y * TS);
        Mob keeper = Bring(Creatures.LanternKeeper, 2.5, -2), miner = Bring(Creatures.DeadMiner, 5.4, 0.5);
        Bring(Creatures.Vase, -2.5, 1);
        Bring(Creatures.Peeper, -3, -2);
        for (int k = 0; k < 60 * 2; k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
        s.Fighting.Land(keeper, new Hit(5, 0, 0, s.Player));
        for (int k = 0; k < 200 && miner.State != MobState.Digs; k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
        for (int k = 0; k < 200 && (s.Flight.All.Count > 0 || s.Digging.Count > 0); k++) s.Step();
        Check.That(keeper.Out > 0, "The lantern is out as the world is saved.");
        first.Saving.SaveNow();
        ulong there = s.Hash();
        for (int k = 0; k < 240; k++) s.Step();
        ulong on = s.Hash();
        first.Dispose();
        OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.Equal(there, again.Session.Hash(), "Opened again it is as it was saved.");
        again.Session.Spawning.Quiet = true;
        for (int k = 0; k < 240; k++) again.Session.Step();
        Check.Equal(on, again.Session.Hash(), "And plays on as it would have.");
        again.Dispose();
    }
}
