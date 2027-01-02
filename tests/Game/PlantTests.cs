// The living plants (decision 0266): each does what the owner said of it, and what they leave does what is said of that. How they look is PlantFilmTests'.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class LivingPlantTests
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
    public static void ACactusStandsStillAndShootsThreeThorns()
    {
        foreach (ushort kind in new[] { Creatures.Cactus, Creatures.CactusBarrel, Creatures.CactusPads })
        {
            (Play play, GameSession s) = Broad();
            Mob cactus = Near(play, kind, 8);
            (double x, double y) = (cactus.Body.X, cactus.Body.Y);
            Runs(play, 2);
            Check.That(cactus.State == MobState.Idle && s.Flight.All.Count == 0, "From afar it is a cactus.");
            play.Player.StandAt(cactus.Body.X - 4 * TS, cactus.Body.Y);
            int fans = 0, most = 0, was = 0;
            Runs(play, 9, () =>
            {
                int now = s.Flight.All.Count(f => f.Kind.Name == "cactus-thorns");
                if (now > was) fans++;
                (was, most) = (now, Math.Max(most, now));
            });
            Check.That(fans >= 4 && most >= 3, $"It shoots, three at a time ({fans} times in nine seconds, {most} at once).");
            s.Fighting.Land(cactus, new Hit(5, 400, 0, play.Player));
            Runs(play, 0.5);
            Check.That(cactus.Body.X == x && cactus.Body.Y == y, "And whatever pushes it, it stands where it grows.");
        }
    }

    [Test]
    public static void ASnappersHeadGoesAsFarAsItsVineAndHome()
    {
        (Play play, GameSession s) = Broad();
        Mob snapper = Near(play, Creatures.Snapper, 2.5);
        (double rx, double ry) = snapper.Root;
        double most = 0;
        int bites = 0, hits = 0, homes = 0;
        bool was = true, ran = false;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        Runs(play, 20, () =>
        {
            most = Math.Max(most, Math.Sqrt(Math.Pow(snapper.Body.X - rx, 2) + Math.Pow(snapper.Body.Y - ry, 2)) / TS);
            if (Charge.Running(snapper) && !ran) bites++;
            ran = Charge.Running(snapper);
            if (snapper.IsHome && !was) homes++;
            was = snapper.IsHome;
            // (Whoever is thrown back by it comes again.)
            if (snapper.IsHome && Far(play, snapper) is > 2.6 or < 2.0) play.Player.StandAt(rx - 2.5 * TS, ry);
        });
        Check.That(bites >= 5 && hits >= 3, $"It bites at whoever is within reach ({bites} times, {hits} met).");
        Check.That(most > 1.5 && most <= snapper.Kind.Tether + 0.3, $"Its head goes no farther than its vine is long ({most:0.00} tiles).");
        Check.That(homes >= bites - 1 && snapper.Root == (rx, ry), "And it goes home each time, to where it grows.");
        // Out of its reach nobody is bitten; and its head can be struck where it is.
        play.Player.StandAt(rx - 4.4 * TS, ry);
        hits = 0;
        Runs(play, 8);
        Check.Equal(0, hits, "Whoever keeps off is not bitten.");
        play.Player.StandAt(rx - 2.4 * TS, ry);
        for (int k = 0; k < 600 && !(snapper.State == MobState.Attack && snapper.Body.X < rx - 1.4 * TS); k++) { play.Player.Health = play.Player.MaxHealth; s.Step(); }
        double had = snapper.Health;
        snapper.SafeFor = 0;
        Check.That(s.Fighting.Blow(play.Player, Blows.Named("sword") ?? Blows.All.First(b => b.Harm > 0), snapper.Body.X - play.Player.Body.X, snapper.Body.Y - play.Player.Body.Y) > 0 && snapper.Health < had, "Its head is struck where it is, out on its vine.");
    }

    [Test]
    public static void StooliesWalkInALineAndLetGoOfWhatTheyHave()
    {
        (Play play, GameSession s) = Broad(3);
        play.Player.StandAt(play.Player.Body.X - 9 * TS, play.Player.Body.Y);
        Mob[] line = [Near(play, Creatures.Stoolie, 9), Near(play, Creatures.StoolieSmall, 10), Near(play, Creatures.StoolieSmall, 11), Near(play, Creatures.StoolieGlow, 12)];
        double gone = 0, apart = 0;
        int ticks = 0;
        (double X, double Y) at = (line[0].Body.X, line[0].Body.Y);
        Runs(play, 20, () =>
        {
            gone += Math.Sqrt(Math.Pow(line[0].Body.X - at.X, 2) + Math.Pow(line[0].Body.Y - at.Y, 2)) / TS;
            at = (line[0].Body.X, line[0].Body.Y);
            for (int k = 1; k < 4; k++) apart = Math.Max(apart, ticks < 120 ? 0 : Math.Sqrt(Math.Pow(line[k].Body.X - line[k - 1].Body.X, 2) + Math.Pow(line[k].Body.Y - line[k - 1].Body.Y, 2)) / TS);
            ticks++;
        });
        Check.That(gone > 6, $"The first of them goes about ({gone:0.0} tiles in twenty seconds).");
        Check.That(apart < 2.2, $"And the others behind it, one after another ({apart:0.0} tiles apart at the most).");
        Check.Equal(0, s.Clouds.All.Count, "With nobody near they keep what they have.");
        // Somebody beside them: spores, which slow and harm; and they are after nobody.
        int puffs = 0, hits = 0, was = 0;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        bool slowed = false;
        for (int k = 0; k < 60 * 12; k++)
        {
            play.Player.Health = play.Player.MaxHealth;
            if (k % 120 == 0) play.Player.StandAt(line[0].Body.X + 1.2 * TS, line[0].Body.Y);
            s.Step();
            if (s.Clouds.All.Count > was) puffs++;
            was = s.Clouds.All.Count;
            slowed |= play.Player.Ails(Ailment.Slowed);
            Check.That(line.Count(m => m.State == MobState.Attack) <= 1, "They let go one after another.");
        }
        Check.That(puffs >= 2 && hits >= 3 && slowed, $"Too near, and they let go of spores ({puffs} times, {hits} hits), and one goes slowly.");
        play.Player.StandAt(line[0].Body.X + 8 * TS, line[0].Body.Y);
        Runs(play, 6);
        Check.That(line.All(m => m.State == MobState.Idle), "And once one is gone they walk on.");
    }

    [Test]
    public static void ARootlingBawlsAndRunsAndDigsItselfInAgain()
    {
        (Play play, GameSession s) = Broad();
        Mob root = Near(play, Creatures.Rootling, 6);
        Runs(play, 2);
        Check.That(root.State == MobState.Idle, "It grows there.");
        int hits = 0;
        bool bawls = false;
        double most = 0;
        s.Fighting.Landed += h => { if (h.Target is Player) hits++; };
        play.Player.StandAt(root.Body.X - 1.5 * TS, root.Body.Y);
        Runs(play, 14, () => { bawls |= root.State == MobState.Flees && root.Held > 0; most = Math.Max(most, Far(play, root)); });
        Check.That(bawls && most > 8 && hits == 0, $"It bawls, runs as far as it can ({most:0.0} tiles), and hurts nobody.");
        Runs(play, 20);
        Check.That(root.State == MobState.Idle, "Left alone it is a plant again, where it has got to.");
    }

    [Test]
    public static void AStumpersRootsComeOutAlongALine()
    {
        int inLine = 0, aside = 0;
        foreach (bool steps in new[] { false, true })
            for (int seed = 1; seed <= 5; seed++)
            {
                (Play play, GameSession s) = Broad(seed);
                Mob stump = Near(play, Creatures.Stumper, 3.2);
                s.Fighting.Landed += h => { if (h.Target is Player) { if (steps) aside++; else inLine++; } };
                for (int k = 0; k < 60 * 12; k++)
                {
                    play.Player.Health = play.Player.MaxHealth;
                    // Whoever steps aside once its branches are on their way down is not where the roots come up.
                    bool goes = steps && stump.State == MobState.Attack && stump.StateTime > 0.36;
                    s.Input = new PlayerInput { MoveX = goes ? -stump.Strikes.Y : 0, MoveY = goes ? stump.Strikes.X : 0, AimX = stump.Body.X, AimY = stump.Body.Y };
                    s.Step();
                }
            }
        Check.That(inLine >= 20 && aside < inLine / 2, $"Who stands there is hit ({inLine} times), and who steps aside hardly ({aside}).");
    }

    [Test]
    public static void APitchersSapPoisonsWhoeverStandsInIt()
    {
        (Play play, GameSession s) = Broad();
        Mob pitcher = Near(play, Creatures.Pitcher, 5);
        int orbs = 0, was = 0;
        double since = 0, first = 0;
        bool poisoned = false, pool = false;
        Runs(play, 12, () =>
        {
            since += 1 / 60.0;
            int now = s.Flight.All.Count(f => f.Kind.Name == "pitcher-orb");
            if (now > was) { orbs++; if (first == 0) first = since; }
            was = now;
            poisoned |= play.Player.Ails(Ailment.Poisoned);
            pool |= s.Clouds.All.Any(c => c.Kind.Name == "sap");
        });
        Check.That(first > 0.9 && orbs >= 3, $"It fills for a second and spits ({orbs} times).");
        Check.That(poisoned && pool, "It poisons, and lies there.");
    }

    // ---- what they leave ----

    [Test]
    public static void JawsThatAreLaidOutBiteAndHoldAndOpenAgain()
    {
        (Play play, GameSession s) = Broad();
        int px = Num.FloorToInt(play.Player.Body.X / TS), py = Num.FloorToInt(play.Player.Body.Y / TS);
        for (int y = -3; y <= 3; y++) s.World.SetTile(TileLayer.Object, px + 2, py + y, Tiles.SnapTrap);
        Mob goblin = Near(play, Creatures.Goblin, 5);
        double had = goblin.Health, held = 0;
        for (int k = 0; k < 600 && goblin.Held < 1; k++) { play.Player.Health = play.Player.MaxHealth; s.Step(); }
        held = goblin.Held;
        Check.That(goblin.Health < had - 20 && held > 1 || !goblin.Alive, $"It is bitten ({had - goblin.Health:0}) and held ({held:0.0} s).");
        Check.Equal(1, Enumerable.Range(-3, 7).Count(y => s.World.GetTile(TileLayer.Object, px + 2, py + y) == Tiles.SnapTrapShut), "One of them is shut.");
        s.Mobs.LetGo(goblin);
        // The one who laid them walks over them.
        double whole = play.Player.Health;
        play.Player.StandAt((px + 2.5) * TS, py * TS);
        Runs(play, 1);
        Check.That(Enumerable.Range(-3, 7).Count(y => s.World.GetTile(TileLayer.Object, px + 2, py + y) == Tiles.SnapTrapShut) == 1, "They do not bite the one who laid them.");
        play.Player.StandAt((px - 2.5) * TS, py * TS);
        Runs(play, 20);
        Check.Equal(0, Enumerable.Range(-3, 7).Count(y => s.World.GetTile(TileLayer.Object, px + 2, py + y) == Tiles.SnapTrapShut), "And they open again by themselves.");
    }

    [Test]
    public static void WhoeverStandsStillIsHarderToHurtOrIsNotSeen()
    {
        (Play play, GameSession s) = Broad();
        play.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.CactusFlower, 1));
        Runs(play, 1);
        Check.That(play.Player.Braced && play.Player.Armour == play.Player.Bag.Armour + Player.BracedBy, "Who stands still is a cactus.");
        play.Walk(1, 0).Ticks(3);
        Check.That(!play.Player.Braced && play.Player.Armour == play.Player.Bag.Armour, "Who walks is not.");

        (play, s) = Broad(2);
        play.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.LeafCap, 1));
        Runs(play, 1.5);
        Check.That(play.Player.Leafy, "Who stands still is leaves.");
        Mob goblin = Near(play, Creatures.Goblin, 4);
        Runs(play, 5, () => { if (Far(play, goblin) < 2.5) goblin.Body.X = play.Player.Body.X + 4 * TS; });
        Check.That(goblin.State == MobState.Idle, "Nobody sees leaves.");
        play.Walk(-1, 0).Ticks(4);
        play.Walk(0, 0);
        for (int k = 0; k < 120 && goblin.State == MobState.Idle; k++) { play.Walk(k % 2 == 0 ? -1 : 1, 0); play.Ticks(1); }
        Check.That(goblin.State != MobState.Idle, "Until they move.");
    }

    [Test]
    public static void ThreeNeedlesFlyAtOnceAndABulbMakesAPool()
    {
        (Play play, GameSession s) = Broad();
        play.Player.Bag.Put(Bag.FirstLoad, new ItemStack(Items.Needles, 5));
        // (A stump that has not been woken: it stands there and is large.)
        Mob stump = Near(play, Creatures.Stumper, 4.4);
        double had = stump.Health;
        play.Give(Items.WoodBow).Hold(Items.WoodBow).AimAt(stump.Body.X / TS, stump.Body.Y / TS).Use();
        for (int k = 0; k < 120 && s.Flight.All.Count == 0; k++) play.Ticks(1);
        Check.Equal(3, s.Flight.All.Count(f => f.Kind.Name == "needles"), "Three of them are in the air.");
        Check.Equal(4, play.Player.Bag[Bag.FirstLoad].Count, "And they were one.");
        play.Use(false).Ticks(60);
        Check.That(stump.Health < had, "They hurt.");

        (play, s) = Broad(2);
        stump = Near(play, Creatures.Stumper, 4.4);
        had = stump.Health;
        play.Give(Items.SourSap, 3).Hold(Items.SourSap).AimAt(stump.Body.X / TS, stump.Body.Y / TS).Use();
        bool lay = false;
        for (int k = 0; k < 200; k++)
        {
            play.Ticks(1);
            if (k == 5) play.Use(false);
            lay |= s.Clouds.All.Any(c => c.Kind.Name == "own-sap");
        }
        Check.That(lay, "It lies there.");
        Check.That(stump.Health < had - 25, $"And burns whoever stands in it ({had - stump.Health:0}).");
    }

    [Test]
    public static void WhatTheyAreAtIsSaved()
    {
        using var temp = new TempFolder("plants");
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
        Mob Bring(ushort kind, double x, double y) => s.Mobs.Spawn(kind, s.Player.Body.X + x * TS, s.Player.Body.Y + y * TS);
        Mob snapper = Bring(Creatures.Snapper, 2.4, -0.5);
        Bring(Creatures.Stumper, -3, 1.5);
        Bring(Creatures.Stoolie, 1, 3);
        Bring(Creatures.StoolieSmall, 2, 3);
        Bring(Creatures.Rootling, -1.5, -2);
        bool Busy() => s.Flight.All.Count > 0 || s.Digging.Count > 0 || s.Clouds.All.Count > 0 || s.Fires.All.Count > 0 || s.Feats.All.Count > 0;
        // While its head is out on its vine, and nothing else is in the air that is not saved.
        for (int k = 0; k < 60 * 40 && !(k > 90 && !snapper.IsHome && snapper.State == MobState.Chase && !Busy()); k++) { s.Player.Health = s.Player.MaxHealth; s.Step(); }
        Check.That(!snapper.IsHome && !Busy(), "Its head is out as the world is saved.");
        first.Saving.SaveNow();
        ulong there = s.Hash();
        for (int k = 0; k < 400; k++) s.Step();
        ulong on = s.Hash();
        first.Dispose();
        OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        Check.Equal(there, again.Session.Hash(), "Opened again it is as it was saved.");
        again.Session.Spawning.Quiet = true;
        for (int k = 0; k < 400; k++) again.Session.Step();
        Check.Equal(on, again.Session.Hash(), "And plays on as it would have.");
        again.Dispose();
    }
}
