// What only one kind of creature leaves, and seldom (decision 0284; Content's Rares.cs and Items.Rares.cs, Game.Sim's Spoils, Trinkets.Rares.cs and Player.Rares.cs): that each is somebody's and comes for certain in the end, what is as strong as the far lands only far from home; and what each
// of the thirty-three does.

using Engine.Platform;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class RareFindTests
{
    const int TS = World.TS;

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

    // Somebody heavy to try things on, who does nothing of himself as long as he is kept.
    static Mob Stands(Play p, double x, double y, string who = "mossback", double health = 2000)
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

    // The same field, as far from the middle of the world as that.
    static Play Away(int off, int seed)
    {
        Play p = Field(seed: seed);
        if (off == 0) return p;
        for (int cy = -1; cy <= 2; cy++)
            for (int cx = off / Chunk.Size - 1; cx <= (off + 40) / Chunk.Size; cx++) p.World.AddChunk(new Chunk(cx, cy));
        for (int y = 0; y < 24; y++)
            for (int x = off; x < off + 40; x++) p.World.SetTile(TileLayer.Ground, x, y, Tiles.StoneGround);
        p.Player.StandAt((off + 12.5) * TS, 10.5 * TS);
        return p;
    }

    // One of a kind is brought and killed at a stroke; it says whether the thing was left.
    static bool Falls(Play p, string who, ushort item)
    {
        int Lie() => p.Session.Drops.All.Where(d => d.Item == item).Sum(static d => d.Count) + p.Player.Bag.CountOf(item);
        int before = Lie();
        Mob mob = p.Session.Mobs.Spawn(Creatures.Named(who)!.Id, p.Player.Body.X + 7 * TS, p.Player.Body.Y);
        for (int k = 0; k < 40 && mob.State != MobState.Dying; k++)
        {
            p.Session.Fighting.Land(mob, new Hit(99_999, 0, 0, p.Player, Cracks: true));
            p.Session.Step();
        }
        for (int k = 0; k < 90 && p.Session.Mobs.All.Contains(mob); k++) p.Session.Step();
        return Lie() > before;
    }

    [Test]
    public static void EachOfThemIsSomebodysAndNotTooRare()
    {
        string[] names = [.. Items.All.Where(static i => Items.IsRare(i.Id)).Select(static i => i.Name)];
        Check.Equal(Items.RareKinds, names.Length, "Thirty-three of them.");
        Check.That(names.SequenceEqual(Rares.All.Select(static r => r.Item)), "In one order, in the table of things and in that of whose they are.");
        foreach (Rare rare in Rares.All)
        {
            Check.That(rare.From.Length > 0 && rare.From.All(static c => Creatures.Named(c) != null), $"There are such creatures as leave a {rare.Item}: {string.Join(", ", rare.From)}.");
            Check.That(rare.OneIn is >= 4 and <= 60, $"One in four at the most, and in sixty at the least ({rare.Item}: {rare.OneIn}).");
            Check.That(Items.Named(rare.Item)!.Says.Length is > 10 and < 90, $"It says what it does in a line: {Items.Named(rare.Item)!.Says}");
        }
        foreach (string name in TheDead.Names) Check.That(Creatures.Named(name) != null, $"There is a {name} among the dead.");
        foreach (ushort item in Items.All.Where(static i => Items.IsRare(i.Id)).Select(static i => i.Id)) Check.That(!Hoards.IsTreasure(item), $"No chest has a {Items.Of(item).Name}.");
    }

    [Test]
    public static void ItComesSeldomForCertainInTheEndAndTheStrongOnlyFarFromHome()
    {
        double all = 0;
        foreach (Rare rare in Rares.All)
        {
            ushort item = Items.Named(rare.Item)!.Id;
            int off = rare.Beyond > 0 ? 448 : 0;
            var waits = new List<int>();
            for (int world = 1; world <= 6; world++)
            {
                // (Worlds of its own for each of them, or all would have the same luck.)
                int seed = 100 * item + world;
                Play p = Away(off, seed);
                int at = 0;
                for (int n = 1; n <= 2 * rare.OneIn && at == 0; n++)
                    if (Falls(p, rare.From[n % rare.From.Length], item)) at = n;
                Check.That(at > 0, $"After {2 * rare.OneIn} of them at the latest there is a {rare.Item} (seed {seed}).");
                waits.Add(at);
            }
            Check.That(waits.Distinct().Count() > 2, $"And it is chance: a {rare.Item} after {string.Join(", ", waits)}.");
            all += waits.Average() / rare.OneIn;
            if (rare.Beyond <= 0) continue;
            Play home = Field();
            for (int n = 0; n < 2 * rare.OneIn + 5; n++) Check.That(!Falls(home, rare.From[n % rare.From.Length], item), $"At home nobody has a {rare.Item}.");
            Check.That(!home.Session.Spoils.Seldomly.ContainsKey(rare.Item), "And none of them is counted.");
        }
        // (With chance alone and an end after twice as many it is 0.86.)
        Console.WriteLine($"    on the whole a rare thing comes after {all / Rares.All.Length:0.00} of as many as its line says");
        Check.That(all / Rares.All.Length is > 0.72 and < 1.0, $"On the whole as seldom as its line says: {all / Rares.All.Length:0.00}.");
    }

    [Test]
    public static void ShallowWaterIsSlowerAndNotForSlimeSoles()
    {
        double Over(ushort ground, bool soles)
        {
            Play p = Field();
            for (int y = 0; y < 24; y++)
                for (int x = 0; x < 48; x++) p.World.SetTile(TileLayer.Ground, x, y, ground);
            if (soles) Wears(p, Items.SlimeSoles);
            return Gone(p, 2, 0.5);
        }
        double dry = Over(Tiles.DriftSand, false), wet = Over(Tiles.SeaShallows, false), soled = Over(Tiles.SeaShallows, true);
        Check.That(Math.Abs(wet / dry - Player.WadePace) < 0.03, $"Whoever wades goes at {wet / dry:0.00} of their pace.");
        Check.That(Math.Abs(soled - dry) < 1, $"In slime soles as fast as on sand: {soled:0} and {dry:0}.");
    }

    [Test]
    public static void WhatComesFromBehindHurtsAMossBackHalf()
    {
        double Hurt(bool back, double push)
        {
            double all = 0;
            for (int seed = 1; seed <= 12; seed++)
            {
                Play p = Field(seed: seed);
                if (back) Wears(p, Items.MossBack);
                p.Walk(1, 0).Ticks(3).Walk(0, 0);
                p.Session.Fighting.Land(p.Player, new Hit(40, push, 0, null));
                all += 100 - p.Player.Health;
            }
            return all / 12;
        }
        double behind = Hurt(true, 200), front = Hurt(true, -200), bare = Hurt(false, 200);
        Check.That(Math.Abs(behind / bare - 0.5) < 0.06, $"From behind {behind:0.0} of {bare:0.0}.");
        Check.That(Math.Abs(front / bare - 1) < 0.1, $"From before all of it: {front:0.0}.");
    }

    [Test]
    public static void OneLumpOfOreInFourIsTwoForAnOrebacksTooth()
    {
        int Ore(bool tooth)
        {
            Play p = Field();
            if (tooth) Wears(p, Items.OrebacksTooth);
            ushort vein = Tiles.Named("stone-copper-wall")!.Id;
            for (int k = 0; k < 300; k++)
            {
                p.World.SetTile(TileLayer.Wall, 20, 10, vein);
                p.Session.Digging.Strike(20, 10, 900, 9, (p.Player.Body.X, p.Player.Body.Y));
            }
            return p.Session.Drops.All.Where(static d => Items.Of(d.Item).Name == "copper-ore").Sum(static d => d.Count);
        }
        int bare = Ore(false), more = Ore(true);
        Check.That(more - bare > 45 && more - bare < 110, $"Of 300 lumps some 75 more: {bare} and {more}.");
    }

    [Test]
    public static void ARattleClubHitsAndItsBitsHitAgain()
    {
        Play p = Field();
        Mob him = Stands(p, 13.6, 10.5), near = Stands(p, 13.9, 11.9);
        var hits = new List<(int Id, long At)>();
        p.Session.Fighting.Landed += h => hits.Add((h.Target.Id, p.Session.TickNo));
        p.Give(Items.RattleClub).Hold(Items.RattleClub).AimAt(13.6, 10.5).Use().Ticks(2).Use(false);
        Kept(p, 1, him, near);
        long[] his = [.. hits.Where(h => h.Id == him.Id).Select(h => h.At)];
        Check.Equal(2, his.Length, "He is hit twice by one stroke.");
        Check.That(his[1] - his[0] is > 8 and < 24, $"A moment apart: {his[1] - his[0]} ticks.");
    }

    [Test]
    public static void InOldWrapsABandageMendsHalfAsMuchAgain()
    {
        double Mended(bool wraps, ushort item)
        {
            Play p = Field();
            if (wraps) Wears(p, Items.OldWraps);
            p.Player.Health = 20;
            p.Give(item).Hold(item).Use().Ticks(2).Use(false);
            return p.Player.Health - 20;
        }
        ushort bandage = Items.Named("bandage")!.Id, apple = Items.Named("apple")!.Id;
        Check.Equal(25.0, Mended(false, bandage), "A bandage mends two hearts and a half.");
        Check.Equal(37.5, Mended(true, bandage), "In old wraps half as much again.");
        Check.Equal(Mended(false, apple), Mended(true, apple), "An apple is an apple.");
    }

    [Test]
    public static void NobodySeesWhoeverStandsStillUnderAGreyVeilOrSitsInAJar()
    {
        bool After(Play p, double seconds)
        {
            Mob him = p.Spawn(Creatures.Goblin, 16.5, 10.5);
            bool after = false;
            for (int k = 0; k < seconds * 60; k++)
            {
                p.Session.Step();
                after |= him.State is MobState.Chase or MobState.Attack;
            }
            return after;
        }
        Check.That(After(Field(), 3), "A goblin four tiles off comes at whoever stands there.");
        Play veiled = Wears(Field(), Items.GreyVeil);
        veiled.Step(1);
        Check.That(veiled.Player.Veiled && !After(veiled, 3), "Under a grey veil nobody is there.");
        veiled.Walk(-1, 0).Ticks(3).Walk(0, 0);
        Check.That(!veiled.Player.Veiled, "Whoever moves is.");
        Play jar = Field();
        jar.Give(Items.BigJar).Hold(Items.BigJar).Use().Ticks(2).Use(false).Ticks(2);
        Check.That(jar.Session.Trinkets.InJar, "They are in the jar.");
        Check.That(!After(jar, 3), "And it is a jar, and nobody minds it.");
        double slow = Gone(jar, 1), fast = Gone(Field(), 1);
        Check.That(Math.Abs(slow / fast - Player.JarPace) < 0.05, $"It goes along at {slow / fast:0.00} of their pace.");
        jar.Session.Fighting.Land(jar.Player, new Hit(5, 0, 0, null));
        Check.That(!jar.Session.Trinkets.InJar, "Something hits it, and they are out of it.");
        jar.Use().Ticks(2).Use(false).Step(0.6);
        Check.That(jar.Session.Trinkets.InJar, "In again,");
        jar.Use().Ticks(2).Use(false).Ticks(2);
        Check.That(!jar.Session.Trinkets.InJar, "and out again.");
        jar.Step(0.6);
        jar.Use().Ticks(2).Use(false).Ticks(2).HoldNothing().Ticks(2);
        Check.That(!jar.Session.Trinkets.InJar, "Whoever takes something else in hand is out of it.");
    }

    [Test]
    public static void ACrookedBowLetsGoOfTwoForOne()
    {
        Play p = Field();
        p.Give(Items.CrookedBow).Hold(Items.CrookedBow);
        int had = p.Player.Bag.CountOf(Items.Arrow);
        p.AimAt(20, 10.5).Use().Ticks(2).Use(false);
        Check.Equal(2, p.Session.Flight.All.Count, "Two are in the air.");
        Shot[] both = [.. p.Session.Flight.All];
        Check.That(both.Count(s => Math.Abs(s.DirY) < 1e-6) == 1 && both.Any(s => Math.Abs(s.DirY) > 1e-3), $"One straight, and one where it likes: {both[0].DirY:0.00}, {both[1].DirY:0.00}.");
        Check.Equal(had - 1, p.Player.Bag.CountOf(Items.Arrow), "For one arrow.");
    }

    [Test]
    public static void ABrutesMaulKnocksThemOverAndAnOarThrowsThemFar()
    {
        Play p = Field();
        Mob him = Stands(p, 13.7, 10.5, "goblin"), great = Stands(p, 13.7, 11.2, "goblin-chief");
        p.Give(Items.BrutesMaul).Hold(Items.BrutesMaul).AimAt(13.7, 10.5).Use().Step(0.5).Use(false);
        Check.That(him.Dazed && him.Held > 0.5, "He lies there, and his head goes round.");
        Check.That(!great.Dazed, "Their chief stands.");
        double From(ushort with)
        {
            Play q = Field();
            Mob one = Stands(q, 13.6, 10.5);
            q.Give(with).Hold(with).AimAt(13.6, 10.5).Use().Step(0.7).Use(false);
            return (one.Body.X - 13.6 * TS) / TS;
        }
        double oar = From(Items.GoblinOar), sword = From(Items.StoneSword);
        Check.That(oar > 1.8 && oar > 2 * sword, $"An oar throws him {oar:0.0} tiles, a sword {sword:0.0}.");
    }

    [Test]
    public static void AWitchsBrewIsSomethingElseEachTimeAndNeverEmpty()
    {
        Play p = Field();
        var seen = new Dictionary<string, int>();
        var known = new HashSet<int>();
        p.Give(Items.WitchsBrew).Hold(Items.WitchsBrew).AimAt(18, 10.5).Use();
        for (int k = 0; k < 60 * 60; k++)
        {
            p.Session.Step();
            p.Player.Health = p.Player.MaxHealth;
            foreach (Shot shot in p.Session.Flight.All)
                if (known.Add(shot.Id)) seen[shot.Kind.Name] = seen.GetValueOrDefault(shot.Kind.Name) + 1;
        }
        Check.Equal(6, seen.Count, $"All six of them in a minute: {string.Join(", ", seen.Select(static s => $"{s.Key} {s.Value}"))}.");
        Check.That(seen.Values.Min() >= 4, "None of them much seldomer than the others.");
        Check.Equal(1, p.Player.Bag.CountOf(Items.WitchsBrew), "And it is still there.");
        // Each of them does what it says.
        Mob Under(string brew)
        {
            Play q = Field();
            Mob him = Stands(q, 17.5, 10.5);
            q.Session.Flight.Loose(Shots.Named(brew)!, q.Player, q.Player.Body.X, q.Player.Body.Y, 5 * TS, 0);
            Kept(q, 1.6, him);
            return him;
        }
        Check.That(Under("brew-frost").ChilledFor > 1, "Cold makes slow.");
        Check.That(Under("brew-glue").Held > 0.2 || Under("brew-glue").Health < 2000, "Glue holds.");
        Check.That(Under("brew-sour").Health < Under("brew-bang").Health + 40, "Sap goes on burning.");
        Check.That(Under("brew-spores").BoundFor > 0, "Spores make slow.");
        Check.That(Under("brew-fire").Health < 1975, "Fire burns on.");
    }

    [Test]
    public static void ThereIsACoinInARuntsSackNowAndThenForWhoeverWalks()
    {
        Play p = Wears(Field(), Items.RuntsSack);
        int coins = 0;
        p.Session.Trinkets.Told += (what, _, _) => coins += what == TrinketMoment.SackHolds ? 1 : 0;
        p.Step(Trinkets.SackEvery * 2);
        Check.Equal(0, coins, "For whoever stands about there is none.");
        for (int k = 0; k < 40; k++) p.Walk(k % 2 == 0 ? 1 : -1, 0).Step(Trinkets.SackEvery * 3.2 / 40);
        Check.Equal(3, coins, "For whoever walks there is.");
        Check.That(p.Player.Bag.Coins >= 6, $"They have {p.Player.Bag.Coins} coppers of it.");
    }

    [Test]
    public static void EveryTenthStrokeOfAPowderPickTakesEightMoreAlong()
    {
        Play p = Field();
        for (int y = 4; y < 20; y++)
            for (int x = 14; x < 30; x++) p.World.SetTile(TileLayer.Wall, x, y, Tiles.StoneWall);
        int bursts = 0, took = 0;
        p.Session.Kit.Told += (what, _, _, more) =>
        {
            if (what != KitMoment.PickBursts) return;
            bursts++;
            took += more;
        };
        p.Player.StandAt(13.4 * TS, 10.5 * TS);
        p.Give(Items.PowderPick).Hold(Items.PowderPick).AimAt(14.5, 10.5).Use();
        int strokes = 0;
        for (int k = 0; k < 60 * 20 && bursts == 0; k++)
        {
            // (As one block goes there is another.)
            p.World.SetTile(TileLayer.Wall, 14, 10, Tiles.StoneWall);
            p.Session.Step();
            strokes++;
        }
        Check.That(bursts == 1 && took == 5, $"It goes off and takes all the rock round it along: {took} blocks.");
        Check.Equal(100.0, p.Player.Health, "Whoever holds it is not hurt.");
        Check.That(strokes > 9 * 21 - 30, $"Not before its tenth stroke: after {strokes / 60.0:0.0} s.");
    }

    [Test]
    public static void ThreeDartsGoOutAndComeBackByThemselves()
    {
        Play p = Field();
        Mob him = Stands(p, 15.5, 10.5);
        int home = 0;
        p.Session.Flight.Home += _ => home++;
        p.Give(Items.RavenDarts).Hold(Items.RavenDarts).AimAt(15.5, 10.5).Use().Ticks(2).Use(false);
        Check.Equal(3, p.Session.Flight.All.Count, "Three at a throw.");
        Kept(p, 2, him);
        Check.Equal(3, home, "All three are back.");
        Check.That(him.Health < 2000 - 17 * 2, $"And have hit him on both ways: {2000 - him.Health:0}.");
        Check.Equal(1, p.Player.Bag.CountOf(Items.RavenDarts), "There they are.");
    }

    [Test]
    public static void ACaptainsFoilGoesThroughThemAndOneStandsBehind()
    {
        Play p = Field();
        Mob him = Stands(p, 14.2, 10.5);
        p.Give(Items.CaptainsFoil).Hold(Items.CaptainsFoil).AimAt(14.2, 10.5).Use().Ticks(2).Use(false);
        Kept(p, 0.6, him);
        Check.That(p.Player.Body.X > him.Body.X + 6, $"One is past him: {p.Player.Body.X / TS:0.0} and {him.Body.X / TS:0.0}.");
        Check.That(him.Health < 2000 - 50, $"And he has had it: {2000 - him.Health:0}.");
        // Rock ends it.
        Play q = Field();
        q.World.SetTile(TileLayer.Wall, 14, 10, Tiles.StoneWall);
        q.Give(Items.CaptainsFoil).Hold(Items.CaptainsFoil).AimAt(16, 10.5).Use().Step(0.6).Use(false);
        Check.That(q.Player.Body.X < 14 * TS, "Not through rock.");
    }

    [Test]
    public static void AFangDaggerPoisonsButNotTheDead()
    {
        double Later(string who)
        {
            Play p = Field();
            Mob him = Stands(p, 13.4, 10.5, who);
            p.Give(Items.FangDagger).Hold(Items.FangDagger).AimAt(13.4, 10.5).Use().Ticks(4).Use(false);
            Kept(p, 0.2, him);
            double had = him.Health;
            Kept(p, 3.2, him);
            return had - him.Health;
        }
        double goblin = Later("goblin"), rattler = Later("rattler");
        Check.That(goblin is > 28 and < 40, $"It goes on hurting for three seconds: {goblin:0}.");
        Check.Equal(0.0, rattler, "To bones it does nothing.");
        // It puts nobody off.
        Play q = Field();
        Mob one = Stands(q, 13.4, 10.5);
        q.Give(Items.FangDagger).Hold(Items.FangDagger).AimAt(13.4, 10.5).Use().Ticks(4).Use(false).Step(0.7);
        Check.That(one.VenomedFor > 1.5, "It is in him.");
        for (int k = 0; k < 80; k++)
        {
            q.Session.Step();
            Check.That(one.State != MobState.Stagger, "Nobody reels from it.");
        }
    }

    [Test]
    public static void AGluedVaseTakesOneBlowAndIsWholeAgainInAMinute()
    {
        Play p = Wears(Field(), Items.GluedVase);
        bool Hit() => p.Session.Fighting.Land(p.Player, new Hit(20, 0, 0, null));
        Check.That(!Hit() && p.Player.Health == 100, "The first does nothing.");
        p.Step(1);
        Check.That(Hit() && p.Player.Health < 100, "The next does.");
        p.Step(Trinkets.VaseMends + 1);
        double had = p.Player.Health;
        Check.That(!Hit() && p.Player.Health == had, "A minute later it is whole again.");
        p.Step(Trinkets.VaseMends + 1);
        p.Session.Fighting.Land(p.Player, new Hit(3, 0, 0, null, Slight: true));
        Check.That(p.Player.Health < had && p.Session.Trinkets.VaseIn <= 0, "A mere smart does not break it.");
    }

    [Test]
    public static void IciclesFlyInAFanAndAHatchetBurstsWithTheNext()
    {
        Play p = Field();
        Mob him = Stands(p, 15.0, 10.5);
        p.Give(Items.Icicles).Hold(Items.Icicles).AimAt(15, 10.5).Use().Ticks(2).Use(false);
        Check.Equal(5, p.Session.Flight.All.Count, "Five at once.");
        Kept(p, 0.4, him);
        Check.That(him.ChilledFor > 0 && him.Health < 2000, "They hurt, and make slow.");
        Play q = Field();
        Mob one = Stands(q, 15.5, 10.5), beside = Stands(q, 15.9, 11.6);
        q.Give(Items.IceHatchet).Hold(Items.IceHatchet).AimAt(15.5, 10.5).Use().Ticks(2).Use(false);
        Kept(q, 0.5, one, beside);
        Check.That(one.Iced && one.Leafy > 0 && beside.Health == 2000, "It sticks in him.");
        double had = one.Health;
        q.Use().Ticks(2).Use(false);
        Kept(q, 0.5, one, beside);
        Check.That(!one.Iced && had - one.Health > 60 && beside.Health < 2000 && beside.ChilledFor > 0, $"The next makes it burst, on all about him: {had - one.Health:0} and {2000 - beside.Health:0}.");
    }

    [Test]
    public static void ColdGoesOutOfAShroudOfRimeAsSomethingHits()
    {
        Play p = Wears(Field(), Items.ShroudOfRime);
        Mob near = Stands(p, 14.5, 10.5), far = Stands(p, 18.5, 10.5);
        p.Ticks(2);
        p.Session.Fighting.Land(p.Player, new Hit(10, 0, 0, near));
        Check.That(near.ChilledFor > 2 && near.Health < 2000, "Whoever is near is cold.");
        Check.That(far.ChilledFor <= 0 && far.Health == 2000, "Whoever is not is not.");
        p.Ticks(60);
        p.Session.Fighting.Land(p.Player, new Hit(10, 0, 0, far));
        Check.That(near.ChilledFor < 1.8, $"Not twice in three seconds: {near.ChilledFor:0.0}.");
    }

    [Test]
    public static void LightningLeapsFromAnEelSpearToTwoMore()
    {
        Play p = Field();
        Mob[] them = [Stands(p, 15.5, 10.5), Stands(p, 17.5, 12.5), Stands(p, 19.5, 11.0), Stands(p, 21.5, 13.0)];
        int leaps = 0;
        bool home = false;
        p.Session.Flight.Arced += (_, _, _, _) => leaps++;
        p.Session.Flight.Home += _ => home = true;
        p.Give(Items.EelSpear).Hold(Items.EelSpear).AimAt(15.5, 10.5).Use().Ticks(2).Use(false);
        Kept(p, 0.22, them);
        Check.Equal(2, leaps, "To two more.");
        Check.That(them[0].Health < them[1].Health && them[1].Health < 2000 && them[2].Health < 2000 && them[3].Health == 2000, "The first has most of it, and the fourth none.");
        Kept(p, 1.5, them);
        Check.That(home, "And it comes back.");
    }

    [Test]
    public static void AfterAHitAMistCloakIsMist()
    {
        Play p = Wears(Field(), Items.MistCloak), q = Field();
        foreach (Play one in (Play[])[p, q]) one.Session.Fighting.Land(one.Player, new Hit(10, 0, 0, null));
        Check.That(p.Player.Misty && p.Player.SafeFor > 1.2 && q.Player.SafeFor < 0.7, $"Nothing hits them for {p.Player.SafeFor:0.0} s, and anybody else for {q.Player.SafeFor:0.0}.");
        double quick = Gone(p, 0.8), plain = Gone(q, 0.8);
        Check.That(quick > plain * 1.2, $"And they are quick: {quick:0} and {plain:0}.");
        p.Step(1);
        Check.That(!p.Player.Misty, "Then they are themselves again.");
    }

    [Test]
    public static void ANeedleTiesTwoTogetherAndABoltOfBoneGoesThroughFour()
    {
        Play p = Field();
        Mob[] row = [Stands(p, 14.5, 10.5), Stands(p, 15.7, 10.5), Stands(p, 16.9, 10.5)];
        p.Give(Items.WeaversNeedle).Hold(Items.WeaversNeedle).AimAt(20, 10.5).Use().Ticks(2).Use(false);
        Kept(p, 0.4, row);
        Check.That(row[0].BoundFor > 0 && row[1].BoundFor > 0 && row[2].BoundFor <= 0 && row[2].Health == 2000, "Two, and not the third.");
        Play q = Field();
        Mob[] five = [.. Enumerable.Range(0, 5).Select(k => Stands(q, 14.4 + 1.15 * k, 10.5))];
        q.Give(Items.BoneCrossbow).Hold(Items.BoneCrossbow).AimAt(22, 10.5).Use().Ticks(2).Use(false);
        Kept(q, 0.6, five);
        Check.That(five[..4].All(static m => m.Health < 2000) && five[4].Health == 2000, "Four, and not the fifth.");
    }

    [Test]
    public static void EmbersGoRoundAndBurnWhoeverComesClose()
    {
        Play p = Wears(Field(), Items.MantleOfEmbers);
        Mob near = Stands(p, 13.9, 10.5), far = Stands(p, 16.5, 10.5);
        Kept(p, 3, near, far);
        Check.That(near.Health < 1950 && far.Health == 2000, $"Whoever is close is burnt: {2000 - near.Health:0}; nobody else.");
        Check.That(2000 - near.Health < 3 * 60, "And not more than a weapon does.");
        for (int k = 0; k < 3; k++)
        {
            (double x, double y) = p.Session.Trinkets.EmberAt(k, 0);
            double off = Math.Sqrt(Math.Pow(x - p.Player.Body.X, 2) + Math.Pow(y - p.Player.Body.Y, 2)) / TS;
            Check.That(off is > 1.0 and < 1.4, $"Each goes round at {off:0.0} tiles.");
        }
    }

    [Test]
    public static void TheDeadTakeWhoeverWearsABurialMaskForOneOfThem()
    {
        bool Minds(Play p, string who, double seconds)
        {
            Mob him = p.Spawn(Creatures.Named(who)!.Id, 16.5, 10.5);
            bool after = false;
            for (int k = 0; k < seconds * 60; k++)
            {
                p.Session.Step();
                after |= him.State is MobState.Chase or MobState.Attack;
            }
            p.Session.Mobs.LetGo(him);
            return after;
        }
        Check.That(Minds(Field(), "rattler", 3), "A rattler comes at whoever stands there.");
        Play p = Wears(Field(), Items.BurialMask);
        Check.That(!Minds(p, "rattler", 3), "Not at somebody in a burial mask.");
        Check.That(Minds(p, "goblin", 3), "A goblin knows better.");
        Mob one = Stands(p, 14.0, 10.5, "rattler");
        p.Session.Fighting.Land(one, new Hit(5, 0, 0, p.Player));
        p.Session.Mobs.LetGo(one);
        Check.That(Minds(p, "rattler", 3), "Nor once they have struck one of them.");
        p.Step(Trinkets.KnownFor);
        Check.That(!Minds(p, "rattler", 3), "After a while that is forgotten.");
    }

    [Test]
    public static void WhoeverStandsStillInAStoneSkinIsAStatue()
    {
        Play p = Wears(Field(), Items.StoneSkin);
        bool Hit() => p.Session.Fighting.Land(p.Player, new Hit(30, 0, 0, null));
        Check.That(Hit() && p.Player.Health < 100, "At first they are flesh.");
        p.Step(Player.StoneAfter + 0.7);
        double had = p.Player.Health;
        Check.That(p.Player.IsStatue && !Hit() && p.Player.Health == had, "Then they are stone, and nothing hurts them.");
        p.Walk(1, 0).Ticks(4);
        Check.That(!p.Player.IsStatue, "Whoever goes on is not.");
        p.Walk(0, 0).Step(0.5);
        Check.That(Hit() && p.Player.Health < had, "And is hurt as anybody is.");
    }

    [Test]
    public static void ArmourShieldsAndShellsAreNothingToABoardingAxe()
    {
        double Takes(ushort with, string who)
        {
            Play p = Field();
            Mob him = Stands(p, 13.6, 10.5, who);
            Kept(p, 0.8, him);
            him.Health = 2000;
            p.Give(with).Hold(with).AimAt(13.6, 10.5).Use().Ticks(2).Use(false);
            Kept(p, 0.3, him);
            return 2000 - him.Health;
        }
        double guard = Takes(Items.BoardingAxe, "old-guard"), goblin = Takes(Items.BoardingAxe, "goblin");
        Check.That(guard > 70 && Math.Abs(guard - goblin) < 20, $"As much to one with a shield as to one without: {guard:0} and {goblin:0}.");
        Check.That(new Hit(50, 0, 0, null, Cleaves: true).Cleaves, "It is its blow that says so.");
    }

    [Test]
    public static void PetalKnivesComeFromTheSideAndAnAnchorPullsThemBack()
    {
        Play p = Field();
        Mob him = Stands(p, 16.5, 12.0);
        p.Give(Items.PetalKnives).Hold(Items.PetalKnives).AimAt(17, 10.5).Use().Ticks(2).Use(false);
        Kept(p, 1.2, him);
        Check.That(2000 - him.Health > 20, $"Thrown past him they find him: {2000 - him.Health:0}.");
        Play q = Field();
        Mob[] them = [Stands(q, 16.0, 10.4), Stands(q, 17.2, 10.7)];
        q.Give(Items.AnchorAndChain).Hold(Items.AnchorAndChain).AimAt(20, 10.5).Use().Ticks(2).Use(false);
        double[] most = [.. them.Select(static m => m.Body.X)];
        for (int k = 0; k < 90; k++)
        {
            q.Session.Step();
            for (int i = 0; i < 2; i++) most[i] = Math.Max(most[i], them[i].Body.X);
        }
        for (int i = 0; i < 2; i++) Check.That(most[i] - them[i].Body.X > 1.4 * TS && them[i].Health < 2000 - 100, $"Number {i + 1} is {(most[i] - them[i].Body.X) / TS:0.0} tiles nearer, and worse for it.");
    }

    [Test]
    public static void AHaresScarfHopsOutOfAShotsWay()
    {
        Play p = Wears(Field(), Items.HaresScarf);
        Mob him = Stands(p, 18.5, 10.5);
        void Shoots()
        {
            p.Session.Flight.Loose(Shots.Named("bone-arrow")!, him, him.Body.X - 14, him.Body.Y, -1, 0);
            Kept(p, 0.9, him);
        }
        double was = p.Player.Body.Y;
        Shoots();
        Check.Equal(100.0, p.Player.Health, "It goes past them.");
        Check.That(Math.Abs(p.Player.Body.Y - was) > 0.7 * TS, $"They have hopped aside: {(p.Player.Body.Y - was) / TS:0.0} tiles.");
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        Shoots();
        Check.That(p.Player.Health < 100, "Not twice in six seconds.");
        p.Player.Health = 100;
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        Kept(p, 5, him);
        p.Player.Health = 100;
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        Shoots();
        Check.Equal(100.0, p.Player.Health, "And then again.");
    }

    [Test]
    public static void AGravediggersSpadeTakesEarthThreeAtOnceAndNothingHarder()
    {
        int Left(ushort wall)
        {
            Play p = Field();
            for (int y = 6; y < 16; y++) p.World.SetTile(TileLayer.Wall, 14, y, wall);
            p.Player.StandAt(13.3 * TS, 10.5 * TS);
            p.Give(Items.GravediggersSpade).Hold(Items.GravediggersSpade).AimAt(14.5, 10.5).Use().Ticks(4).Use(false).Ticks(20);
            return Enumerable.Range(6, 10).Count(y => p.World.IsWall(14, y));
        }
        Check.Equal(7, Left(Tiles.EarthWall), "Of earth three at a stroke.");
        Check.Equal(7, Left(Tiles.Named("peat-wall")!.Id), "And of peat.");
        Check.Equal(10, Left(Tiles.StoneWall), "Of stone none.");
    }

    [Test]
    public static void WhoeverSleepsInANightcapDreamsOfAPlace()
    {
        int Told(bool cap)
        {
            GameSession s = NewGame.Start(1);
            s.Spawning.Quiet = true;
            for (int k = 0; k < 30; k++) s.Step();
            (int x, int y) = ((int)Math.Floor(s.Player.Body.X / TS), (int)Math.Floor(s.Player.Body.Y / TS));
            for (int dy = -2; dy <= 1; dy++)
                for (int dx = 0; dx <= 3; dx++)
                {
                    s.World.SetTile(TileLayer.Wall, x + dx, y + dy, Tiles.None);
                    s.World.SetTile(TileLayer.Object, x + dx, y + dy, Tiles.None);
                    s.World.SetTile(TileLayer.Ground, x + dx, y + dy, Tiles.StoneGround);
                }
            ushort bed = Tiles.MossBed;
            for (int north = 0; north < Tiles.Of(bed).Deep; north++)
                for (int east = 0; east < Tiles.Of(bed).Wide; east++) s.World.SetTile(TileLayer.Object, x + 1 + east, y - north, bed, Tiles.PartState(bed, east, north));
            s.Player.StandAt((x + 0.4) * TS, (y + 0.6) * TS);
            if (cap) s.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.Nightcap, 1));
            s.Step();
            int told = s.Chart.Told.Count;
            s.Input = s.Input with { InteractPressed = true };
            s.Step();
            s.Input = s.Input with { InteractPressed = false };
            for (int k = 0; k < 60 * 6; k++) s.Step();
            Check.That(s.Rest.Slept > 0, "They have slept.");
            return s.Chart.Told.Count - told;
        }
        Check.Equal(1, Told(true), "They know of one place more.");
        Check.Equal(0, Told(false), "Nobody else does.");
    }

    [Test]
    public static void WhatIsUnderWayIsSaved()
    {
        using var temp = new TempFolder("rares");
        var storage = new Storage(temp.Folder);
        ulong before;
        using (OpenedWorld world = SavedGame.Begin(storage, 4, "w"))
        {
            GameSession s = world.Session;
            s.Player.Bag.Put(Bag.FirstGear + 3, new ItemStack(Items.GluedVase, 1));
            s.Player.Bag.Put(Bag.FirstGear + 4, new ItemStack(Items.ShroudOfRime, 1));
            s.Fighting.Land(s.Player, new Hit(10, 0, 0, null));
            for (int k = 0; k < 60; k++) s.Step();
            s.Fighting.Land(s.Player, new Hit(10, 0, 0, null));
            Mob rattler = s.Mobs.Spawn(Creatures.Named("rattler")!.Id, s.Player.Body.X + 40, s.Player.Body.Y), goblin = s.Mobs.Spawn(Creatures.Goblin, s.Player.Body.X - 30, s.Player.Body.Y);
            for (int k = 0; k < 200 && s.Spoils.Seldomly.Count == 0; k++)
            {
                s.Fighting.Land(rattler, new Hit(99_999, 0, 0, s.Player, Cracks: true));
                s.Player.Health = 90;
                s.Step();
            }
            s.Flight.Loose(Shots.Named("ice-hatchet")!, s.Player, goblin.Body.X + 9, goblin.Body.Y, -1, 0);
            for (int k = 0; k < 120 && s.Flight.All.Count > 0; k++) s.Step();
            Check.That(goblin.Iced && goblin.Leafy > 0, "A hatchet sticks in a goblin.");
            Check.That(s.Trinkets.VaseIn > 50 && s.Spoils.Seldomly.Count > 0, "A vase is in pieces, and a rattler has fallen in vain.");
            before = s.Hash();
            Check.That(world.Saving.SaveNow().Done, "It is saved.");
        }
        using OpenedWorld again = SavedGame.Open(storage, "w", 4);
        Check.Equal(before, again.Session.Hash(), "And is as it was.");
        Check.That(again.Session.Trinkets.VaseIn > 50 && again.Session.Spoils.Seldomly.ContainsKey("rattle-club"), "The vase mends on, and the rattler counts.");
    }
}
