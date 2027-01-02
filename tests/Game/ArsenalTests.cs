// Arms for every way of fighting, from the first day to steel (decision 0285; Content's Items.Arsenal.cs, Shots.Arsenal.cs, Recipes.Arsenal.cs and Bowshots.cs, Game.Sim's Flight): that each is made of what its stage has, that within a stage they do about as much as each other, and what each of them
// says it does.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class ArsenalTests
{
    const int TS = World.TS;

    static Play Field(char of = '.', int seed = 1)
    {
        Play p = new(new TextMap([.. Enumerable.Repeat(new string(of, 64), 24)]), seed: seed);
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        return p;
    }

    // Somebody heavy to try things on, who does nothing of himself as long as he is kept.
    static Mob Stands(Play p, double x, double y, string who = "mossback", double health = 4000)
    {
        Mob mob = p.Spawn(Creatures.Named(who)!.Id, x, y);
        mob.Health = health;
        return mob;
    }

    static void Kept(Play p, double seconds, params Mob[] mobs)
    {
        (double X, double Y)[] at = [.. mobs.Select(m => (m.Body.X, m.Body.Y))];
        for (int k = 0; k < seconds * 60; k++)
        {
            p.Session.Step();
            for (int i = 0; i < mobs.Length; i++) (mobs[i].Body.X, mobs[i].Body.Y) = at[i];
        }
    }

    // The thing in the hand, with what it loads, aimed there and used once.
    static Play Once(Play p, ushort item, double x, double y, ushort load = 0, int count = 1)
    {
        if (p.Player.Bag.CountOf(item) == 0) p.Give(item, count);
        if (load != 0 && p.Player.Bag.CountOf(load) == 0) p.Give(load, 50);
        p.Hold(item).AimAt(x, y).Use().Ticks(2).Use(false);
        return p;
    }

    [Test]
    public static void EachIsMadeAndOfWhatThereIsByThen()
    {
        string[] names = [.. Items.All.Where(static i => Items.IsArsenal(i.Id)).Select(static i => i.Name)];
        Check.Equal(Items.ArsenalKinds, names.Length, "Thirty of them.");
        foreach (string name in names)
        {
            ItemKind item = Items.Named(name)!;
            Check.That(item.Says.Length is > 10 and < 90, $"It says what it does in a line: {item.Says}");
            RecipeKind[] ways = [.. Recipes.All.Where(r => r.Makes == name)];
            if (name == "thunder-glass")
            {
                Check.Equal(0, ways.Length, "Nobody makes thunder glass but lightning.");
                continue;
            }
            Check.Equal(1, ways.Length, $"There is one way to make a {name}.");
            Check.That(ways[0].Needs.Length is >= 1 and <= 4, $"Of a few things: {name}.");
            foreach ((string of, int count) in ways[0].Needs) Check.That(Items.Named(of) != null && count is > 0 and <= 20, $"{count} {of} for a {name}.");
        }
        // (What one begins with is made by hand, of wood, stone and what glows.)
        foreach (string first in new[] { "firefly-twig", "sharp-stone", "walking-stick" })
            Check.That(Recipes.All.Single(r => r.Makes == first) is { Station: "" } by && by.Needs.All(static n => n.Item is "wood" or "stone" or "glow-berry"), $"A {first} is made with bare hands on the first day.");
    }

    // What one does a second to somebody who stands so many tiles off and is kept there, with all the Glow in the world and enough to load.
    static double ASecond(string name, double off, double seconds = 12, ushort load = 0)
    {
        Play p = Field();
        ItemKind item = Items.Named(name)!;
        p.Give(item.Id, item.Stack > 1 ? 99 : 1).Hold(item.Id);
        if (load != 0) p.Give(load, 99);
        else if (item.Loads.Length > 0) p.Give(item.Loads == Items.Arrows ? Items.Arrow : item.Loads == Items.Shot ? Items.Bullets : Items.Named(item.Loads)!.Id, 99);
        Mob mob = Stands(p, 12.5 + off, 10.5, health: 100_000);
        (double x, double y) = (mob.Body.X, mob.Body.Y);
        p.AimAt(12.5 + off, 10.5).Use();
        double had = mob.Health;
        for (int k = 0; k < seconds * 60; k++)
        {
            if (item.Glow > 0) p.Player.Glow = 40;
            p.Player.Health = 100;
            p.Session.Step();
            (mob.Body.X, mob.Body.Y) = (x, y);
            p.Player.StandAt(12.5 * TS, 10.5 * TS);
        }
        return (had - mob.Health) / seconds;
    }

    // The stages and what a weapon of each way does in one a second (our own measure, never shown in the game), and how far off each is best used.
    static readonly (string Name, double Meant, double Off)[] measure =
    [
        ("firefly-twig", 28, 3), ("sharp-stone", 30, 3), ("walking-stick", 27, 1.1),
        ("spark-stones", 38, 1.2), ("bubble-wand", 38, 3), ("short-bow", 36, 3), ("sling-staff", 42, 4),
        ("bone-bow", 48, 4), ("gong", 30, 2),
        ("iron-star", 72, 3), ("bola", 36, 3), ("glass-knife", 62, 3), ("lodestone-disc", 72, 4), ("iron-crossbow", 62, 4), ("blunderbuss", 62, 2), ("dust-devil", 65, 3),
        ("thunder-stone", 92, 3), ("steel-glaives", 92, 5), ("steel-javelin", 92, 4), ("steel-repeater", 80, 4), ("long-gun", 80, 8), ("opal-staff", 84, 4),
    ];

    [Test]
    public static void WithinAStageTheyDoAboutAsMuchAsEachOther()
    {
        foreach ((string name, double meant, double off) in measure)
        {
            double does = ASecond(name, off);
            Console.WriteLine($"    {name,-16} {does,6:0.0} a second, meant {meant}");
            Check.That(does > 0.72 * meant && does < 1.30 * meant, $"A {name} does about {meant} a second and not {does:0.0}.");
        }
    }

    [Test]
    public static void TheFirstOnesSeekAreThrownAndHelpOneAlong()
    {
        // Three lights at a time, and they turn to somebody who stands well to one side of where one points.
        Play p = Field();
        Mob aside = Stands(p, 16.5, 8.6);
        Once(p, Items.FireflyTwig, 20, 10.5);
        Check.Equal(3, p.Session.Flight.All.Count, "Three lights at a time.");
        Kept(p, 1.3, aside);
        Check.That(aside.Health < 4000, "They look for somebody: who stands two tiles off their way is hit.");

        // A stone is used up by being thrown, and five come of one.
        Play q = Field();
        q.Give(Items.SharpStone, 3).Hold(Items.SharpStone).AimAt(17, 10.5).Use().Step(0.7).Use(false);
        Check.Equal(0, q.Player.Bag.CountOf(Items.SharpStone), "Three thrown, none left.");
        q.Give(Items.Stone, 1).Ask(Order.Craft(Recipes.All.Single(static r => r.Makes == "sharp-stone").Id)).Ticks(2);
        Check.Equal(5, q.Player.Bag.CountOf(Items.SharpStone), "One stone, struck apart, is five.");

        // With a stick in the hand one walks a tenth faster, and not with it in the bag.
        double Far(bool held)
        {
            Play w = Field();
            w.Give(Items.WalkingStick);
            _ = held ? w.Hold(Items.WalkingStick) : w.HoldNothing();
            w.Walk(1, 0).Step(0.5);
            double from = w.Player.Body.X;
            w.Step(2);
            return w.Player.Body.X - from;
        }
        (double with, double without) = (Far(true), Far(false));
        Check.That(with / without is > 1.085 and < 1.115, $"A tenth farther in the same time, and not {with / without:0.000}.");
    }

    [Test]
    public static void SparksReachTwoTilesAndCostNoGlow()
    {
        Play p = Field();
        Mob near = Stands(p, 14.2, 10.5), far = Stands(p, 16.0, 10.5);
        double glow = p.Player.Glow;
        Once(p, Items.SparkStones, 20, 10.5);
        Check.Equal(7, p.Session.Flight.All.Count, "Seven sparks.");
        Kept(p, 0.5, near, far);
        Check.That(near.Health < 4000, "Who stands by is hit.");
        Check.Equal(4000.0, far.Health, "Who stands three tiles off is not.");
        Check.That(p.Player.Glow >= glow, "And no Glow goes into them.");
    }

    [Test]
    public static void ABubbleDriftsAndBurstsOnSeveral()
    {
        Play p = Field();
        Mob one = Stands(p, 16.5, 10.5), two = Stands(p, 16.2, 11.6);
        int burst = 0;
        p.Session.Flight.CameDown += splash => burst += splash.Kind.Name == "bubble" ? 1 : 0;
        Once(p, Items.BubbleWand, 20, 10.5);
        Kept(p, 0.5, one, two);
        Check.That(one.Health == 4000 && p.Session.Flight.All.Count == 1, "It takes its time.");
        Kept(p, 1.5, one, two);
        Check.Equal(1, burst, "It bursts once.");
        (double most, double some) = (4000 - Math.Min(one.Health, two.Health), 4000 - Math.Max(one.Health, two.Health));
        Check.That(some > 0 && most / some is > 1.5 and < 1.8, $"Whom it meets has all of it, and who stands by them some: {most:0.0} and {some:0.0}.");
    }

    [Test]
    public static void BowsDifferInHowFarAndInWhatComesOfTheArrow()
    {
        double Flies(ushort bow, ushort arrow = 0)
        {
            Play p = Field();
            Once(p, bow, 40, 10.5, arrow == 0 ? Items.Arrow : arrow);
            double most = 0;
            for (int k = 0; k < 240 && p.Session.Flight.All.Count > 0; k++)
            {
                most = Math.Max(most, p.Session.Flight.All[0].X / TS - 12.5);
                p.Session.Step();
            }
            return most;
        }
        (double plain, double shorter, double feather) = (Flies(Items.WoodBow), Flies(Items.ShortBow), Flies(Items.WoodBow, Items.FeatherArrow));
        Check.That(shorter / plain is > 0.5 and < 0.62, $"A short bow shoots about half as far: {shorter:0.0} of {plain:0.0} tiles.");
        Check.That(feather / plain is > 1.9 and < 2.2, $"An arrow with a parrot's feathers flies twice as far: {feather:0.0} of {plain:0.0} tiles.");
        Check.That(Items.Of(Items.WoodBow).Swing / Items.Of(Items.ShortBow).Swing > 1.9, "And a short bow is twice as quick.");

        // Out of a bow of bone an arrow goes to pieces in whom it hits, and they fly on.
        Play q = Field();
        Mob first = Stands(q, 15.5, 10.5), behind = Stands(q, 17.2, 10.5);
        Once(q, Items.BoneBow, 20, 10.5, Items.Arrow);
        Kept(q, 1, first, behind);
        Check.That(first.Health < 4000 && behind.Health < 4000, "Who stands behind them has splinters in them.");
        Check.That(4000 - first.Health > 3 * (4000 - behind.Health), "Which are small.");
    }

    [Test]
    public static void ASlingStaffThrowsOverAWall()
    {
        Play p = Field();
        for (int y = 6; y < 16; y++) p.World.SetTile(TileLayer.Wall, 16, y, Tiles.StoneWall);
        Mob behind = Stands(p, 19.0, 10.5);
        Once(p, Items.SlingStaff, 19.0, 10.5, Items.Stone);
        Check.Equal(49, p.Player.Bag.CountOf(Items.Stone), "One stone of fifty.");
        Kept(p, 1.5, behind);
        Check.That(behind.Health < 4000, "Who stands behind a wall is hit all the same.");
        // (The other sling does not.)
        Play q = Field();
        for (int y = 6; y < 16; y++) q.World.SetTile(TileLayer.Wall, 16, y, Tiles.StoneWall);
        Mob safe = Stands(q, 19.0, 10.5);
        Once(q, Items.Slingshot, 19.0, 10.5, Items.Stone);
        Kept(q, 1.5, safe);
        Check.Equal(4000.0, safe.Health, "With a slingshot the wall is in the way.");
    }

    [Test]
    public static void AGongIsHeardAllRound()
    {
        Play p = Field();
        Mob[] round = [Stands(p, 14.6, 10.5), Stands(p, 10.4, 10.5), Stands(p, 12.5, 8.2), Stands(p, 12.5, 12.8)];
        Mob off = Stands(p, 17.6, 10.5);
        (double X, double Y)[] at = [.. round.Select(static m => (m.Body.X, m.Body.Y))];
        Once(p, Items.Gong, 20, 10.5).Step(0.25);
        for (int k = 0; k < round.Length; k++)
        {
            Check.That(round[k].Health < 4000, "Whoever stands about is hit, on every side.");
            double before = Math.Abs(at[k].X - p.Player.Body.X) + Math.Abs(at[k].Y - p.Player.Body.Y), now = Math.Abs(round[k].Body.X - p.Player.Body.X) + Math.Abs(round[k].Body.Y - p.Player.Body.Y);
            Check.That(now > before + 3, $"And thrown back: from {before:0} to {now:0} pixels.");
        }
        Check.Equal(4000.0, off.Health, "Five tiles off nobody minds it.");
    }

    [Test]
    public static void WhatIsThrownAtIronLiesAgainFloorsAndSplinters()
    {
        // A star that hits nobody lies where it stuck.
        Play p = Field();
        p.Give(Items.IronStar, 2).Hold(Items.IronStar).AimAt(20, 10.5).Use().Ticks(2).Use(false).Step(1);
        Check.Equal(1, p.Session.Drops.All.Where(static d => d.Item == Items.IronStar).Sum(static d => d.Count) + p.Player.Bag.CountOf(Items.IronStar) - 1, "One thrown, and one to pick up again.");

        // A bola puts somebody on the ground and holds them; what has no legs it does not.
        Play q = Field();
        Mob goblin = Stands(q, 16.5, 10.5, "goblin");
        int down = 0;
        q.Session.Fighting.Floored += (_, _) => down++;
        Once(q, Items.Bola, 20, 10.5);
        q.Step(0.5);
        Check.Equal(1, down, "Down they go.");
        Check.That(goblin.BoundFor > 1.2, "And they are bound.");

        // Glass goes to pieces in whom it hits.
        Play g = Field();
        Mob first = Stands(g, 15.5, 10.5), behind = Stands(g, 17.0, 10.5);
        Once(g, Items.GlassKnife, 20, 10.5);
        Kept(g, 0.8, first, behind);
        Check.That(first.Health < 4000 && behind.Health < 4000, "Who stands behind them has splinters in them.");
    }

    [Test]
    public static void ADiscOfLodestoneBringsHomeWhatLiesLoose()
    {
        Play p = Field();
        for (int k = 0; k < 5; k++) p.Session.Drops.Burst(Items.Stone, 1, (16.0 + k) * TS, 10.9 * TS);
        p.Step(1.2);
        Check.Equal(0, p.Player.Bag.CountOf(Items.Stone), "They lie too far off to be picked up.");
        int home = 0;
        p.Session.Flight.Home += _ => home++;
        Once(p, Items.LodestoneDisc, 22, 10.5);
        p.Step(2.2);
        Check.Equal(1, home, "It comes back to the hand.");
        Check.That(p.Player.Bag.CountOf(Items.Stone) >= 4, $"And what lay on its way comes with it: {p.Player.Bag.CountOf(Items.Stone)} of five.");
    }

    [Test]
    public static void CrossbowsAndGunsKeepWhatIsPutInThem()
    {
        // One arrow is a bolt, or three one behind another.
        Play p = Field();
        Once(p, Items.IronCrossbow, 40, 10.5, Items.Arrow);
        Check.That(p.Session.Flight.All is [{ Kind.Name: "iron-bolt" }], "One bolt.");
        Check.Equal(49, p.Player.Bag.CountOf(Items.Arrow), "Out of one arrow.");
        Play r = Field();
        Once(r, Items.SteelRepeater, 40, 10.5, Items.Arrow);
        r.Step(0.3);
        double[] far = [.. r.Session.Flight.All.Select(static s => s.X / TS).OrderDescending()];
        Check.That(far.Length == 3 && far[0] - far[1] > 0.5 && far[1] - far[2] > 0.5, $"Three, one behind another: {string.Join(", ", far.Select(static x => x.ToString("0.0")))}.");
        Check.Equal(49, r.Player.Bag.CountOf(Items.Arrow), "Out of one arrow too.");

        // Each gun and each crossbow with each thing that is put in one.
        foreach (ItemKind arm in Items.All.Where(static i => i.Loads == Items.Shot || i.KeepsLoad))
            foreach (ItemKind load in Items.All.Where(l => l.LoadFor == arm.Loads && l.Flies.Length > 0))
            {
                ShotKind own = Shots.Named(arm.Shoots)!, of = Shots.Named(load.Flies)!, flies = Bowshots.Looses(arm, load.Id)!;
                Check.That(flies.Chills >= of.Chills && flies.Burns >= of.Burns && flies.Clouds == of.Clouds && flies.Many >= own.Many, $"A {load.Name} in a {arm.Name} does what a {load.Name} does.");
                Check.That(flies.Harm * flies.Many >= own.Harm * own.Many, $"And no less than a {arm.Name} does without.");
            }

        // Fire burns on where it lands, cold makes slow, a cloud hangs, and coral is seven.
        Play f = Field();
        Mob hot = Stands(f, 16.5, 10.5);
        Once(f, Items.PiratesGun, 40, 10.5, Items.FireBullet);
        Kept(f, 0.4, hot);
        Check.That(f.Session.Fires.All.Count > 0, "There is a small fire where it hit.");
        Play c = Field();
        Mob cold = Stands(c, 16.5, 10.5);
        Once(c, Items.LongGun, 40, 10.5, Items.FrostBullet);
        Kept(c, 0.4, cold);
        Check.That(cold.ChilledFor > 1.2, "Whoever it hits goes slower for a while.");
        Play s = Field();
        Mob coughs = Stands(s, 16.5, 10.5);
        Once(s, Items.Blunderbuss, 15, 10.5, Items.SporeShot);
        Kept(s, 0.5, coughs);
        Check.That(s.Session.Clouds.All.Count > 0, "A cloud hangs where it hit.");
        Play m = Field();
        Once(m, Items.PiratesGun, 40, 10.5, Items.CoralShot);
        Check.Equal(7, m.Session.Flight.All.Count, "Seven small ones out of one.");
        Play x = Field();
        Mob lit = Stands(x, 16.5, 10.5);
        Once(x, Items.IronCrossbow, 40, 10.5, Items.FireArrow);
        Kept(x, 0.4, lit);
        Check.That(x.Session.Fires.All.Count > 0, "A fire arrow in a crossbow burns too.");
        Play b = Field();
        Mob struck = Stands(b, 16.5, 10.5);
        Once(b, Items.WoodBow, 40, 10.5, Items.FireArrow);
        Kept(b, 0.6, struck);
        Check.That(b.Session.Fires.All.Count is > 0 and <= 2, $"And on a bow, a small one: {b.Session.Fires.All.Count}.");
    }

    [Test]
    public static void SandLightningAndOpalDoWhatTheySay()
    {
        // A whirl stays with whoever it meets for a moment and hurts again and again.
        Play p = Field();
        Mob mob = Stands(p, 15.5, 10.5);
        int hits = 0;
        p.Session.Flight.Met += (_, met) => hits += met == mob ? 1 : 0;
        Once(p, Items.DustDevil, 20, 10.5);
        Kept(p, 2, mob);
        Check.That(hits is >= 2 and <= 5, $"It hits again and again as it goes through: {hits} times.");

        // A thunder stone leaps to two more.
        Play q = Field();
        Mob[] three = [Stands(q, 16.5, 10.5), Stands(q, 18.3, 9.2), Stands(q, 18.3, 11.9)];
        Once(q, Items.ThunderStone, 20, 10.5);
        Kept(q, 1, three);
        Check.That(three.All(static m => m.Health < 4000) && three[0].Health < three[1].Health, "One is hit, and it leaps to two.");

        // Each light out of an opal is another, by luck, and all five come.
        Play o = Field(seed: 7);
        var seen = new HashSet<string>();
        o.Give(Items.OpalStaff).Hold(Items.OpalStaff).AimAt(40, 10.5).Use();
        for (int k = 0; k < 60 * 20; k++)
        {
            o.Player.Glow = 40;
            o.Session.Step();
            foreach (Shot shot in o.Session.Flight.All) seen.Add(shot.Kind.Name);
        }
        Check.Equal(5, seen.Count, $"Five colours: {string.Join(", ", seen)}.");
    }

    [Test]
    public static void LightningMakesGlassOfSandAndOfNothingElse()
    {
        int Glass(ushort ground, int seed)
        {
            Play p = Field(seed: seed);
            for (int y = 0; y < 24; y++)
                for (int x = 0; x < 64; x++) p.World.SetTile(TileLayer.Ground, x, y, ground);
            Mob cloud = p.Spawn(Creatures.Named("drizzle")!.Id, 15.5, 10.5);
            int strikes = 0, lies = 0;
            for (int k = 0; k < 60 * 90; k++)
            {
                p.Player.Health = 100;
                cloud.Health = 500;
                p.Session.Step();
                p.Player.StandAt(12.5 * TS, 10.5 * TS);
            }
            _ = strikes;
            lies = p.Session.Drops.All.Where(static d => d.Item == Items.ThunderGlass).Sum(static d => d.Count) + p.Player.Bag.CountOf(Items.ThunderGlass);
            return lies;
        }
        int sand = 0, grass = 0;
        for (int seed = 1; seed <= 4; seed++) (sand, grass) = (sand + Glass(Tiles.ShoreSand, seed), grass + Glass(Tiles.SkyGrass, seed));
        Check.That(sand >= 4, $"Where a small cloud strikes sand there is glass now and then: {sand} in six minutes.");
        Check.Equal(0, grass, "On grass there is none.");
    }

    [Test]
    public static void SteelGoesThroughAndComesBack()
    {
        // Two glaives, one round either side, and both are home again.
        Play p = Field();
        int home = 0;
        p.Session.Flight.Home += _ => home++;
        Once(p, Items.SteelGlaives, 20, 10.5);
        double up = 0, down = 0, far = 0;
        for (int k = 0; k < 120 && p.Session.Flight.All.Count > 0; k++)
        {
            foreach (Shot shot in p.Session.Flight.All) (up, down, far) = (Math.Min(up, shot.Y / TS - 10.5), Math.Max(down, shot.Y / TS - 10.5), Math.Max(far, shot.X / TS - 12.5));
            p.Session.Step();
        }
        Check.Equal(2, home, "Both come back.");
        Check.That(up < -1 && down > 1 && Math.Abs(up + down) < 0.1, $"One round either side: {up:0.0} and {down:0.0} tiles.");
        Check.That(far is > 5.5 and < 9, $"Some seven tiles out: {far:0.0}.");

        // A javelin goes through all in a line, a steel arrow and a long gun's ball through two.
        int Through(ushort item, ushort load = 0)
        {
            Play q = Field();
            Mob[] row = [Stands(q, 15.5, 10.5), Stands(q, 17.5, 10.5), Stands(q, 19.5, 10.5)];
            Once(q, item, 40, 10.5, load);
            Kept(q, 1.2, row);
            return row.Count(static m => m.Health < 4000);
        }
        Check.Equal(3, Through(Items.SteelJavelin), "A javelin goes through three.");
        Check.Equal(2, Through(Items.WoodBow, Items.SteelArrow), "A steel arrow through two.");
        Check.Equal(2, Through(Items.LongGun, Items.Bullets), "A long gun's ball through two.");
        // And the long gun reaches past any window.
        Play g = Field();
        Once(g, Items.LongGun, 60, 10.5, Items.Bullets);
        g.Step(0.6);
        Check.That(g.Session.Flight.All is [var ball] && ball.X / TS - 12.5 > 18, "It flies very far.");
    }

    [Test]
    public static void WhatFliesIsInTheHash()
    {
        ulong Of(double bend)
        {
            Play p = Field();
            Shot shot = p.Session.Flight.Loose(Shots.Named("glaive")!, p.Player, p.Player.Body.X, p.Player.Body.Y, 1, 0);
            shot.Bend = bend;
            return Hashing.Shot(0, shot);
        }
        Check.That(Of(1) != Of(-1), "Which way one turns is part of what happens next.");
    }
}
