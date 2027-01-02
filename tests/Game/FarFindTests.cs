// What lies in the chests of the far lands and nowhere else (decision 0283; Content's Items.FarFinds.cs and Hoards.cs, Game.Sim's Trinkets.Far.cs and Player.Far.cs): each in its own land's chests, among the first of them, and in no other; and each does what it says.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class FarFindTests
{
    const int TS = World.TS;

    static readonly (string Chest, string[] Holds)[] lands =
    [
        ("whitefell-chest", ["snow-sling", "ice-skates", "frost-mirror", "warm-mittens"]), ("reedmere-chest", ["bog-club", "lily-sandals"]), ("underglow-chest", ["bulb-pendant", "spore-satchel", "light-lash"]),
        ("fire-chest", ["hand-cannon", "pumice-soles", "smiths-apron"]), ("ruins-chest", ["discus", "messengers-sandals", "sun-stone"]), ("palms-chest", ["twin-boomerangs", "feather-anklet"]), ("quiet-chest", ["grannys-needles", "horseshoe", "hourglass"]),
    ];

    static Play Field(char of = '.', int seed = 1)
    {
        Play p = new(new TextMap([.. Enumerable.Repeat(new string(of, 48), 24)]), seed: seed);
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        return p;
    }

    static Play Wears(Play p, params ushort[] items)
    {
        for (int k = 0; k < items.Length; k++) p.Player.Bag.Put(Bag.FirstGear + 3 + k, new ItemStack(items[k], 1));
        return p;
    }

    // Steps on with somebody kept where they are, whatever they mean to do.
    static void Kept(Play p, double seconds, params Mob[] mobs)
    {
        (double X, double Y)[] at = [.. mobs.Select(m => (m.Body.X, m.Body.Y))];
        for (int k = 0; k < seconds * 60; k++)
        {
            p.Session.Step();
            for (int i = 0; i < mobs.Length; i++) (mobs[i].Body.X, mobs[i].Body.Y) = at[i];
        }
    }

    // How far they get in so many seconds, walking east.
    static double Gone(Play p, double seconds, double first = 0)
    {
        p.Walk(1, 0);
        if (first > 0) p.Step(first);
        double from = p.Player.Body.X;
        p.Step(seconds);
        double far = p.Player.Body.X - from;
        p.Walk(0, 0).Ticks(2);
        return far;
    }

    [Test]
    public static void EachLiesInItsOwnLandsChestsAmongTheFirstAndInNoOther()
    {
        Check.Equal(Items.FarFindKinds, lands.Sum(l => l.Holds.Length), "Twenty things.");
        Check.Equal(Items.FarFindKinds, Items.All.Count(i => Items.IsFarFind(i.Id)), "And each has its line.");
        foreach ((string chest, string[] holds) in lands)
        {
            foreach (string name in holds)
            {
                Check.That(Items.Named(name) is { } kind && Items.IsFarFind(kind.Id), $"There is a {name}.");
                string[] also = [.. Hoards.All.Where(h => h.Name != chest && (h.Treasures.Contains(name) || h.First.Contains(name) || h.Else.Contains(name) || h.Sure.Any(l => l.Item == name) || h.Some.Any(w => w.Of.Any(l => l.Item == name)))).Select(h => h.Name)];
                Check.That(also.Length == 0, $"{name} lies in {chest} alone, and in {string.Join(", ", also)}.");
            }
            // Of ten worlds: after so many chests of that land one has all of it, and none of it twice until then.
            for (int seed = 1; seed <= 10; seed++)
            {
                Play p = Field(seed: seed);
                var had = new List<string>();
                int opened = 0;
                while (holds.Except(had).Any() && opened < 30)
                {
                    opened++;
                    foreach ((ushort item, int _) in p.Session.Shore.Draws(Hoards.Named(chest)!))
                        if (holds.Contains(Items.Of(item).Name)) had.Add(Items.Of(item).Name);
                }
                Check.That(opened <= holds.Length * 4, $"seed {seed}: all that {chest} alone has is had after {opened} of them.");
                Check.Equal(holds.Length, had.Count, $"seed {seed}: none of it came twice before all of it had: {string.Join(", ", had)}.");
            }
        }
    }

    [Test]
    public static void OnIceSkatesGoNearlyTwiceAsFast()
    {
        double Over(ushort ground, bool skates)
        {
            Play p = Field();
            for (int y = 0; y < 24; y++)
                for (int x = 0; x < 48; x++) p.World.SetTile(TileLayer.Ground, x, y, ground);
            if (skates) Wears(p, Items.IceSkates);
            return Gone(p, 2, 0.5);
        }
        double ice = Over(Tiles.PondIce, false), skated = Over(Tiles.PondIce, true), snow = Over(Tiles.Snow, true), plain = Over(Tiles.Snow, false);
        Check.That(skated > ice * 1.7 && skated < ice * 1.95, $"On ice they go {skated / TS:0.0} tiles in two seconds, and {ice / TS:0.0} without.");
        Check.That(Math.Abs(snow - plain) < 0.5, $"On snow they are no faster: {snow / TS:0.0} and {plain / TS:0.0}.");
    }

    [Test]
    public static void AFrostMirrorGivesOneShotInFourBackToWhoeverShotIt()
    {
        int back = 0, met = 0;
        double had = 0, hurt = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            Play p = Wears(Field(seed: seed), Items.FrostMirror);
            Mob him = p.Spawn(Creatures.Mossback, 18.5, 10.5);
            p.Session.Flight.Mirrored += _ => back++;
            for (int k = 0; k < 60; k++)
            {
                p.Player.Health = p.Player.MaxHealth;
                him.Health = him.Kind.Health;
                p.Session.Flight.Loose(Shots.Named("bone-arrow")!, him, him.Body.X - 14, him.Body.Y, -1, 0);
                met++;
                had += him.Health;
                Kept(p, 1.2, him);
                hurt += him.Kind.Health - him.Health > 0 ? 1 : 0;
                p.Player.StandAt(12.5 * TS, 10.5 * TS);
            }
        }
        Console.WriteLine($"    of {met} arrows {back} went back, and {hurt} of them met whoever had shot them");
        Check.That(back > met * 0.17 && back < met * 0.34, $"One in four goes back: {back} of {met}.");
        Check.That(hurt >= back * 0.9, $"And it meets whoever shot it: {hurt} of {back}.");
        Play q = Field();
        Mob other = q.Spawn(Creatures.Mossback, 18.5, 10.5);
        int none = 0;
        q.Session.Flight.Mirrored += _ => none++;
        for (int k = 0; k < 40; k++)
        {
            q.Player.Health = q.Player.MaxHealth;
            q.Session.Flight.Loose(Shots.Named("bone-arrow")!, other, other.Body.X - 14, other.Body.Y, -1, 0);
            Kept(q, 0.8, other);
            q.Player.StandAt(12.5 * TS, 10.5 * TS);
        }
        Check.Equal(0, none, "Without it none does.");
    }

    [Test]
    public static void ABogClubMakesThemForgetWhatTheyWereAboutToDo()
    {
        Play p = Field();
        Mob him = p.Spawn(Creatures.Mossback, 14.0, 10.5);
        p.Give(Items.BogClub).Hold(Items.BogClub).AimAt(14.0, 10.5);
        double had = him.Health;
        p.Use().Step(0.30).Use(false);
        Check.That(!him.Alive || him.Health < had - 60, $"It is heavy: {had:0} to {him.Health:0}.");
        Check.That(Blows.Named("bog-club")!.Breaks, "And whoever it hits forgets.");
    }

    [Test]
    public static void LilyPadsBearWhoeverHasTheSandalsOn()
    {
        Play Pond(bool sandals)
        {
            Play p = Field('"');
            for (int y = 8; y <= 13; y++)
                for (int x = 14; x <= 20; x++)
                {
                    p.World.SetTile(TileLayer.Ground, x, y, Tiles.PoolWater);
                    if (y is 10 or 11) p.World.SetTile(TileLayer.Object, x, y, Tiles.LilyPads);
                }
            p.Player.StandAt(12.5 * TS, 11 * TS);
            return sandals ? Wears(p, Items.LilySandals) : p;
        }
        Play on = Pond(true), off = Pond(false);
        Gone(on, 3);
        Gone(off, 3);
        Check.That(on.Player.Body.X > 20.5 * TS, $"They go over it on the pads: {on.Player.Body.X / TS:0.0}.");
        Check.That(off.Player.Body.X < 14 * TS, $"Nobody else does: {off.Player.Body.X / TS:0.0}.");
        // Where no pad is there is water.
        Play beside = Pond(true);
        beside.Player.StandAt(12.5 * TS, 8.5 * TS);
        Gone(beside, 2);
        Check.That(beside.Player.Body.X < 14 * TS, "They bear nobody where there is none.");
        // Taken off out there they are back on dry ground, and a little the worse for it.
        Play taken = Pond(true);
        taken.Walk(1, 0).StepUntil(() => taken.Player.Body.X > 16.5 * TS, 300);
        taken.Walk(0, 0).Ticks(3);
        Check.That(taken.Player.OnPad && !taken.Player.Under, "Out on a pad, and not under the water.");
        taken.Player.Bag.Put(Bag.FirstGear + 3, default);
        taken.Step(1.5);
        Check.That(taken.Player.Body.X < 14 * TS && taken.Player.Alive, $"They are out of it again: {taken.Player.Body.X / TS:0.0}.");
    }

    [Test]
    public static void SporesHangBehindWhoeverHasTheSatchelOn()
    {
        Play p = Wears(Field(), Items.SporeSatchel);
        p.Walk(1, 0).Step(2.2);
        Check.That(p.Session.Clouds.All.Count >= 3 && p.Session.Clouds.All.All(c => c.Kind.Name == "own-spores" && c.X < p.Player.Body.X + 1), $"{p.Session.Clouds.All.Count} of them, and all behind.");
        Mob him = p.Spawn(Creatures.Mossback, p.Session.Clouds.All[^2].X / TS, p.Session.Clouds.All[^2].Y / TS);
        double had = him.Health, own = p.Player.Health;
        p.Walk(0, 0);
        Kept(p, 1.0, him);
        Check.That(him.Health < had && him.BoundFor > 0, $"Whoever is in them is hurt and slow: {had:0} to {him.Health:0}.");
        Check.Equal(own, p.Player.Health, "They do nothing to whoever let them go.");
        p.Step(3);
        int left = p.Session.Clouds.All.Count;
        Check.Equal(0, left, "Whoever stands still lets none go, and they thin out.");
    }

    [Test]
    public static void ALashGoesThroughAllThatStandInARow()
    {
        Play p = Field();
        Mob[] row = [p.Spawn(Creatures.Mossback, 13.9, 10.5), p.Spawn(Creatures.Mossback, 15.1, 10.5), p.Spawn(Creatures.Mossback, 16.2, 10.5)];
        Mob beside = p.Spawn(Creatures.Mossback, 15.1, 12.2), far = p.Spawn(Creatures.Mossback, 18.4, 10.5);
        double[] had = [.. row.Select(m => m.Health)];
        (double b, double f) = (beside.Health, far.Health);
        p.Give(Items.LightLash).Hold(Items.LightLash).AimAt(17, 10.5).Use();
        Kept(p, 0.2, [.. row, beside, far]);
        p.Use(false);
        for (int k = 0; k < 3; k++) Check.That(row[k].Health < had[k], $"Number {k + 1} of them has it.");
        Check.That(beside.Health == b && far.Health == f, "Nobody to the side of it, and nobody past its end.");
        // It stops at a wall.
        Play q = Field();
        q.World.SetTile(TileLayer.Wall, 14, 10, Tiles.StoneWall);
        Mob behind = q.Spawn(Creatures.Mossback, 15.6, 10.5);
        double whole = behind.Health;
        q.Give(Items.LightLash).Hold(Items.LightLash).AimAt(17, 10.5).Use();
        Kept(q, 0.3, behind);
        Check.Equal(whole, behind.Health, "Not through rock.");
    }

    [Test]
    public static void ACannonThrowsWhoeverItHitsALongWayBack()
    {
        double Thrown(string shot)
        {
            Play p = Field();
            Mob him = p.Spawn(Creatures.Mossback, 15.5, 10.5);
            him.Health = 500;
            p.Session.Flight.Loose(Shots.Named(shot)!, p.Player, p.Player.Body.X, p.Player.Body.Y, 1, 0);
            double from = him.Body.X, most = 0;
            for (int k = 0; k < 40; k++)
            {
                p.Session.Step();
                most = Math.Max(most, him.Body.X - from);
            }
            return most / TS;
        }
        double ball = Thrown("cannon-shot"), arrow = Thrown("arrow");
        Check.That(ball > 2.2 && ball > arrow * 3, $"A ball throws them {ball:0.0} tiles, an arrow {arrow:0.0}.");
        Play q = Field();
        q.Give(Items.HandCannon).Give(Items.Bullets, 3).Hold(Items.HandCannon).AimAt(20, 10.5).Use().Step(0.2).Use(false).Step(2);
        Check.Equal(2, q.Player.Bag.CountOf(Items.Bullets), "It takes a bullet.");
    }

    [Test]
    public static void FireOnTheGroundDoesNotBurnPumiceSoles()
    {
        double After(bool soles)
        {
            Play p = Field();
            if (soles) Wears(p, Items.PumiceSoles);
            p.Session.Fires.Light(p.Player.Body.X, p.Player.Body.Y + 4, 4);
            p.Step(2);
            return p.Player.Health;
        }
        Check.Equal(100.0, After(true), "Nothing happens to them in it.");
        Check.That(After(false) < 100, "It burns anybody else.");
    }

    [Test]
    public static void WhatASmithMakesOfBarsTakesOneInFourLess()
    {
        RecipeKind pick = Recipes.Named("steel-pick")!, bar = Recipes.Named("steel-bar")!;
        var bare = new Bag();
        var smith = new Bag();
        smith.Put(Bag.FirstGear + 3, new ItemStack(Items.SmithsApron, 1));
        Check.Equal(pick.Needs[0].Count, Crafting.Takes(bare, pick, 0), "As many as it says,");
        Check.Equal(pick.Needs[0].Count - pick.Needs[0].Count / 4, Crafting.Takes(smith, pick, 0), "and one in four less for a smith.");
        Check.Equal(pick.Needs[1].Count, Crafting.Takes(smith, pick, 1), "Wood is as much as ever.");
        Check.Equal(bar.Needs[0].Count, Crafting.Takes(smith, bar, 0), "And one bar is one bar.");
        Play p = Wears(Field(), Items.SmithsApron);
        p.World.SetTile(TileLayer.Object, 13, 9, Tiles.Named("anvil")!.Id);
        int needs = Crafting.Takes(p.Player.Bag, pick, 0);
        p.Give(Items.Named("steel-bar")!.Id, needs).Give(Items.Wood, pick.Needs[1].Count);
        p.Ask(Order.Craft(pick.Id));
        p.Ticks(2);
        Check.Equal(1, p.Player.Bag.CountOf(Items.SteelPick), $"{needs} bars are enough for a pick.");
        Check.Equal(0, p.Player.Bag.CountOf(Items.Named("steel-bar")!.Id), "And they are gone.");
    }

    [Test]
    public static void ADiscusGoesFromOneToTheNextAndComesBack()
    {
        Play p = Field();
        Mob[] them = [p.Spawn(Creatures.Mossback, 16.5, 10.5), p.Spawn(Creatures.Mossback, 18.2, 12.4), p.Spawn(Creatures.Mossback, 20.2, 10.4)];
        double[] had = [.. them.Select(m => m.Health)];
        bool home = false;
        p.Session.Flight.Home += _ => home = true;
        p.Give(Items.Discus).Hold(Items.Discus).AimAt(16.5, 10.5).Use().Ticks(2).Use(false);
        Kept(p, 2.5, them);
        Check.Equal(3, them.Where((m, k) => m.Health < had[k]).Count(), "All three have had it.");
        Check.That(home && p.Session.Flight.All.Count == 0, "And it is back in the hand.");
    }

    [Test]
    public static void AMessengerGoesFasterAfterThreeSecondsWithoutAStop()
    {
        double plain = Gone(Field(), 1, 3.2), early = Gone(Wears(Field(), Items.MessengersSandals), 1, 0.5);
        Play p = Wears(Field(), Items.MessengersSandals);
        p.Player.StandAt(6.5 * TS, 10.5 * TS);
        double late = Gone(p, 1, 3.2);
        Check.That(Math.Abs(early - plain) < 1, $"At first they go as anybody does: {early:0.0} and {plain:0.0}.");
        Check.That(late > plain * 1.28 && late < plain * 1.40, $"And then a third faster: {late:0.0} after {plain:0.0}.");
        p.Step(0.3);
        Check.Equal(0.0, p.Player.RunFor, "A stop, and it begins again.");
        // It is kept in a save.
        p.Player.StandAt(6.5 * TS, 10.5 * TS);
        p.Walk(1, 0).Step(1.5);
        Check.That(p.Player.RunFor > 1.3 && p.Player.Keep().RunFor == p.Player.RunFor, "A save knows for how long they have gone.");
    }

    [Test]
    public static void UnderTheOpenSkyASunStoneIsOfUse()
    {
        Play sun = Wears(Field('^'), Items.SunStone), cave = Wears(Field('.'), Items.SunStone), bare = Field('^');
        foreach (Play p in (Play[])[sun, cave, bare]) p.Player.StandAt(12.5 * TS, 10.5 * TS);
        Check.That(Math.Abs(sun.Player.Strikes / bare.Player.Strikes - (1 + Player.Suns)) < 1e-9, $"They hit {sun.Player.Strikes / bare.Player.Strikes:0.00} times as hard.");
        Check.Equal(bare.Player.Strikes, cave.Player.Strikes, "Under rock it is only a stone.");
        sun.Player.Health = cave.Player.Health = 50;
        sun.Step(Player.SunsEvery + 1);
        cave.Step(Player.SunsEvery + 1);
        Check.That(sun.Player.Health >= 60 && cave.Player.Health == 50, $"And a heart comes back: {sun.Player.Health:0} and {cave.Player.Health:0}.");
    }

    [Test]
    public static void OfTwinBoomerangsOneFliesAheadAndOneBehind()
    {
        Play p = Field();
        Mob ahead = p.Spawn(Creatures.Mossback, 16.5, 10.5), behind = p.Spawn(Creatures.Mossback, 8.5, 10.5);
        (double a, double b) = (ahead.Health, behind.Health);
        p.Give(Items.TwinBoomerangs).Hold(Items.TwinBoomerangs).AimAt(16.5, 10.5).Use().Ticks(2).Use(false);
        Check.Equal(2, p.Session.Flight.All.Count, "Two of them.");
        Kept(p, 2.2, ahead, behind);
        Check.That(ahead.Health < a && behind.Health < b, $"Both have met somebody: {a:0} to {ahead.Health:0}, {b:0} to {behind.Health:0}.");
        Check.Equal(0, p.Session.Flight.All.Count, "And both are back.");
        Check.Equal(1, p.Player.Bag.CountOf(Items.TwinBoomerangs), "They are still one's own.");
    }

    [Test]
    public static void NothingSlowsWhoeverHasTheAnkletOn()
    {
        double Goes(bool anklet, bool slowed)
        {
            Play p = Field();
            if (anklet) Wears(p, Items.FeatherAnklet);
            if (slowed) p.Player.Suffer(Ailment.Slowed, 5);
            return Gone(p, 1.5);
        }
        double free = Goes(false, false);
        Check.That(Goes(false, true) < free * 0.8, "Whoever is slowed is slow.");
        Check.That(Math.Abs(Goes(true, true) - free) < 0.5, "And with it they are not.");
    }

    [Test]
    public static void NeedlesTieUpWhoeverTheyHit()
    {
        Play p = Field();
        Mob him = p.Spawn(Creatures.Mossback, 13.7, 10.5);
        him.Health = 900;
        p.Give(Items.GrannysNeedles).Hold(Items.GrannysNeedles).AimAt(13.7, 10.5).Use();
        int hits = 0;
        double had = him.Health;
        for (int k = 0; k < 60; k++)
        {
            p.Session.Step();
            (him.Body.X, him.Body.Y) = (13.7 * TS, 10.5 * TS);
            if (him.Health < had) hits++;
            had = him.Health;
        }
        Check.That(hits >= 5, $"Very quick: {hits} in a second.");
        Check.That(him.BoundFor > 0.5, "And their legs are tied.");
    }

    [Test]
    public static void DraughtsAndMealsLastLongerByTheHourglass()
    {
        Play p = Wears(Field(), Items.Hourglass), q = Field();
        foreach (Play one in (Play[])[p, q]) one.Player.Drinks(Draught.Miner);
        Check.That(Math.Abs(p.Player.DraughtFor(Draught.Miner) / q.Player.DraughtFor(Draught.Miner) - 4.0 / 3) < 1e-6, "A draught, a third longer.");
        foreach (Play one in (Play[])[p, q]) one.Give(Items.FishSoup).Hold(Items.FishSoup).AimAt(14, 10.5).Use().Ticks(2).Use(false);
        Check.That(Math.Abs(p.Player.MealFor / q.Player.MealFor - 4.0 / 3) < 0.01, $"And a meal: {p.Player.MealFor:0} and {q.Player.MealFor:0} seconds.");
    }
}
