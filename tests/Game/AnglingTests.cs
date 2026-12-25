// Fishing (decision 0157): where a line goes, what comes to it and when, how it is won and lost, and what is done with a fish.

using Engine;
using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;

namespace Tests.Game;

public static class AnglingTests
{
    const int TS = World.TS;

    // A pond with a bank, a wall behind which there is more water, and a fire.
    static Play Pond(char water = '~', int seed = 1)
    {
        string w = new(water, 9);
        var play = new Play(new TextMap(
            "####################",
            "#..................#",
            $"#..{w}...#...#",
            $"#..{w}...#{water}{water}{water}#",
            $"#..{w}...#{water}{water}{water}#",
            $"#..{w}...#{water}{water}{water}#",
            "#......@.......#...#",
            "#..................#",
            "####################"), seed);
        play.Give(Items.OldRod).Hold(Items.OldRod).Step(0.1);
        return play;
    }

    static (double X, double Y) Mid(int tx, int ty) => ((tx + 0.5) * TS, (ty + 0.5) * TS);

    [Test]
    public static void ALineGoesIntoWaterWithinReachAndInSight()
    {
        Play p = Pond();
        ItemKind rod = Items.Of(Items.OldRod);
        Angling a = p.Session.Angling;
        Check.Equal(Mid(7, 4), a.Reaches(rod, Mid(7, 4).X, Mid(7, 4).Y), "Pointed at open water it goes just there.");
        Check.That(a.Reaches(rod, Mid(7, 6).X, 6 * TS + 1) is null or (_, < 6 * TS), "At one's own feet there is no water, or the nearest of it.");
        Check.That(a.Reaches(rod, Mid(7, 5).X, 6 * TS - 2) is var (_, y) && y < 6 * TS - 5, "Pointed at the very shore it goes a little further out.");
        Check.That(a.Reaches(rod, Mid(7, 7).X, Mid(7, 7).Y) == null, "On dry land it goes nowhere.");
        Check.That(a.Reaches(rod, Mid(17, 4).X, Mid(17, 4).Y) == null, "Nor over a wall.");
        p.Stand(15.5 - 3, 7.5);
        Check.That(a.Reaches(rod, Mid(3, 3).X, Mid(3, 3).Y) is not var (x, _) || x > 6 * TS, "And no further than the rod throws.");

        p.Stand(7.5, 6.5).AimAt(7.5, 7.5).Use().Step(0.05);
        Check.That(a.State == null, "A press on dry land throws nothing.");
        p.Use(false).Step(0.05).AimAt(7.5, 4.5).Use().Step(0.05);
        Check.That(a.State is { Act: AngleAct.Swings } && p.Sounds.Contains(Cues.LineThrown), "On water it does.");
        p.Use(false).Step(1);
        Check.That(a.State is { Act: AngleAct.Waits, Water: FishWater.Still } && p.Sounds.Contains(Cues.FloatFalls), "The float lies there.");
        Check.That(a.State!.BankY is > 5 * TS and < 6 * TS, "The bank is where the water ends on the way back.");
    }

    [Test]
    public static void ToWalkIsToPullItIn()
    {
        Play p = Pond();
        Angling a = p.Session.Angling;
        // Thrown on the run: they stand still, and the key they still hold does not pull it in.
        p.Walk(0, 1).AimAt(7.5, 4.5).Use().Step(0.05).Use(false).Step(1.2);
        p.Step(0.5);
        double y = p.Player.Body.Y;
        Check.That(a.State is { Act: AngleAct.Waits }, "The line is out although they hold a key to walk.");
        p.Step(0.5);
        Check.That(Math.Abs(y - p.Player.Body.Y) < 0.01, "And they stand still.");
        p.Walk(0, 0).Step(0.1).Walk(0, 1).Step(0.1);
        Check.That(a.State is null or { Act: AngleAct.ComesIn }, "Once they have stood, to walk is to pull it in.");
        p.Step(0.8);
        Check.That(a.State == null && p.Player.Body.Y > y + 10, "And they walk.");
        // A press while nothing bites pulls it in too; and something else in the hand lets it go.
        p.Walk(0, 0).Stand(7.5, 6.5).Step(0.1).Use().Step(0.05).Use(false).Step(1).Use().Step(0.02).Use(false).Step(0.5);
        Check.That(a.State == null, "A press pulls in a line nothing is at.");
        p.Use().Step(0.05).Use(false).Step(1).HoldNothing().Step(0.05);
        Check.That(a.State == null, "Something else taken in hand lets it go.");
    }

    [Test]
    public static void ItIsStruckInTimeOrIsGone()
    {
        // The same world, once with a hand that strikes, once with none, once too soon.
        Play p = Pond();
        Angling a = p.Session.Angling;
        p.AimAt(7.5, 4.5).Use().Step(0.05).Use(false);
        Check.That(p.StepUntil(() => a.State!.Act == AngleAct.Bites, 40), "Something takes the float under in the end.");
        Check.That(p.Sounds.Contains(Cues.FishBites), "It is heard.");
        p.Step(Angling.Window + 0.1);
        Check.That(a.State is { Act: AngleAct.Waits } && p.Sounds.Contains(Cues.FishGone), "Not struck, it is gone, and the line lies there for the next.");
        Check.That(p.StepUntil(() => a.State!.Act == AngleAct.Bites, 60), "Which comes.");
        p.Use().Step(0.05);
        Check.That(a.State is { Act: AngleAct.Fights }, "Struck, it is on the line.");

        for (int seed = 1; seed < 40; seed++)
        {
            Play q = Pond(seed: seed);
            Angling b = q.Session.Angling;
            q.AimAt(7.5, 4.5).Use().Step(0.05).Use(false);
            if (!q.StepUntil(() => b.State!.Act == AngleAct.Nibbles, 9)) continue;
            q.Use().Step(0.02).Use(false);
            Check.That(b.State is { Act: AngleAct.Waits, Next: > 2 }, "Struck while it only nibbles, it is scared off.");
            return;
        }
        Check.That(false, "Some fish nibbles.");
    }

    [Test]
    public static void HeldAllTheTimeItBreaksAndNeverHeldItIsGone()
    {
        Play p = Pond();
        AnglingState On(string fish)
        {
            FishKind kind = Fishes.Named(fish)!;
            var st = new AnglingState { Act = AngleAct.Bites, ToX = 7.5 * TS, ToY = 3.5 * TS, X = 7.5 * TS, Y = 3.5 * TS, BankX = 7.5 * TS, BankY = 5.8 * TS, Water = FishWater.Still, Rod = Items.OldRod, Fish = kind, Long = kind.Most };
            p.Session.Angling.Resume(st);
            p.Use(false).Step(0.05).Use().Step(0.02);
            return st;
        }
        On("reed-perch");
        Check.That(p.StepUntil(() => p.Session.Angling.State is not { Act: AngleAct.Fights }, 30) && p.Sounds.Contains(Cues.LineBreaks), "Held all the time, a line with a perch on it breaks.");
        Check.Equal(0, p.Player.Bag.CountInSlots(Items.Named("reed-perch")!.Id), "And there is no perch.");
        p.Step(1);
        On("mudwink");
        p.Use(false);
        Check.That(p.StepUntil(() => p.Session.Angling.State is not { Act: AngleAct.Fights }, 30), "Never held, it gets away.");
        Check.That(p.Notes.Any(static n => n.Text.Contains("got away", StringComparison.Ordinal)), "Which one is told.");
    }

    [Test]
    public static void EveryFishCanBeCaughtByAnOrdinaryHand()
    {
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") == "1")
        foreach (FishKind kind in (ReadOnlySpan<FishKind>)[.. Fishes.All, Fishes.Grandfather])
            foreach ((double notices, bool leans) in ((double, bool)[])[(0.18, true), (0.24, false), (0.24, true), (0.36, false), (0.5, false)])
            {
                int won = 0;
                double all = 0;
                for (int seed = 1; seed <= 30; seed++)
                {
                    if (!Lands(kind, seed, notices, leans, out double took)) continue;
                    won++;
                    all += took;
                }
                Console.WriteLine($"  {kind.Name,-15} notices {notices:0.00} {(leans ? "leans" : "     ")}  {won,2} of 30, in {all / Math.Max(1, won):0.0} s");
            }
        foreach (FishKind kind in Fishes.All)
        {
            int won = 0;
            for (int seed = 1; seed <= 12; seed++) won += Lands(kind, seed, 0.24, false, out _) ? 1 : 0;
            // With the oldest of the rods and nothing on the line. The rarest are the hardest: one that gets away is what stories are made of, but nobody who has met one has met it for nothing.
            int least = kind.Grade switch { FishGrade.Legend => 4, FishGrade.VeryRare => 6, _ => 8 };
            Check.That(won >= least, $"Of twelve {kind.Title}s an ordinary hand lands {least} at least: {won}.");
        }
        int great = 0;
        for (int seed = 1; seed <= 12; seed++) great += Lands(Fishes.Grandfather, seed, 0.24, true, out _) ? 1 : 0;
        Check.That(great is >= 4, $"Grandfather can be landed by somebody who leans against him: {great} of twelve.");
    }

    // One of a kind on the line, played by a hand that notices so late: whether it is landed, and in what time.
    static bool Lands(FishKind kind, int seed, double notices, bool leans, out double took)
    {
        Play p = Pond(seed: seed);
        GameSession s = p.Session;
        s.Angling.Resume(new AnglingState { Act = AngleAct.Bites, ToX = 7.5 * TS, ToY = 2.9 * TS, X = 7.5 * TS, Y = 2.9 * TS, BankX = 7.5 * TS, BankY = 5.8 * TS, Water = FishWater.Still, Rod = Items.OldRod, Fish = kind, Long = kind.Most });
        var hand = new Angler(s, notices, leans);
        took = 0;
        bool out_ = false;
        s.Angling.Told += (moment, _, _) => out_ |= moment == AngleMoment.Out;
        while (s.Angling.State != null && took < 120)
        {
            Angler.Wish wish = hand.Next();
            s.Input = s.Input with { UsePressed = wish.Press, UseHeld = wish.Hold, MoveX = wish.X, MoveY = wish.Y };
            s.Step();
            took += GameSession.Tick;
        }
        return out_;
    }

    [Test]
    public static void WhatBitesGoesByTheWaterAndTheHour()
    {
        foreach (FishWater water in (FishWater[])[FishWater.Still, FishWater.Pool, FishWater.Spring, FishWater.Sea, FishWater.Brook])
            for (double hour = 0; hour < 24; hour += 0.5)
            {
                int kinds = Fishes.All.ToArray().Count(k => (k.Waters & water) != 0 && k.BitesAt(hour));
                Check.That(kinds >= 1, $"Something bites in {water} at {hour}.");
            }
        foreach (FishKind kind in Fishes.All)
        {
            ItemKind raw = Items.Named(kind.Name)!, done = Items.Named(raw.Grills)!;
            Check.That(raw.Worth > 0 && done.Worth > raw.Worth && done.Meal != MealKind.None && done.MealFor > 60 && done.Drinks > 0, $"A {kind.Title} is worth something, and more grilled.");
        }
        Check.That(!Fishes.Named("lampfish")!.BitesAt(12) && Fishes.Named("lampfish")!.BitesAt(23) && Fishes.Named("lampfish")!.BitesAt(1), "A lampfish bites after dark only.");
        Check.Equal(FishWater.None, Fishes.WaterOf(Tiles.GroveWater), "Nobody fishes for the koi.");
        Check.Equal(FishWater.None, Fishes.WaterOf(Tiles.GroveSpring), "Nor in the hot spring.");
    }

    [Test]
    public static void ACatchIsCountedAndTheFirstIsHeldUp()
    {
        Play p = Pond();
        GameSession s = p.Session;
        var landed = new List<(string Name, int Long, bool First, bool Best)>();
        s.Angling.Landed += (kind, long_, first, best) => landed.Add((kind.Name, long_, first, best));
        FishKind perch = Fishes.Named("reed-perch")!;
        ushort item = Items.Named("reed-perch")!.Id;
        void Land(double long_)
        {
            s.Angling.Resume(new AnglingState { Act = AngleAct.Lands, ToX = 7.5 * TS, ToY = 3.5 * TS, BankX = 7.5 * TS, BankY = 5.8 * TS, X = 7.5 * TS, Y = 5.8 * TS, Water = FishWater.Pool, Rod = Items.OldRod, Fish = perch, Long = long_ });
            p.Step(Angling.Lands + 0.1);
        }
        Land(20);
        Check.That(s.Giving.Now is { } now && now.Item == item, "The first of a kind is held up.");
        p.Step(Giving.Lasts + 0.2);
        Check.Equal(1, p.Player.Bag.CountInSlots(item), "And then it is in the bag.");
        Land(18);
        Check.That(s.Giving.Now == null && p.Player.Bag.CountInSlots(item) == 2, "The next goes straight there.");
        Land(26);
        Check.Equal((3, 26), s.Angling.Caught(perch), "Three were caught, the longest 26 cm.");
        Check.That(landed.SequenceEqual([("reed-perch", 20, true, false), ("reed-perch", 18, false, false), ("reed-perch", 26, false, true)]), "Each is told as it was.");
        Check.That(p.Notes.Any(static n => n.Text.Contains("26 cm: your longest", StringComparison.Ordinal)), "A longest is told in words.");
        Check.Equal(1, s.Angling.Kinds, "One kind is known.");
        Check.That(p.Player.ExperienceIn(Skill.Fishing) > 0, "And there is something learnt.");
    }

    [Test]
    public static void HowRareEachIsIsAsItIsSaid()
    {
        // Of a hundred that bite where and when it bites oftenest: with an old rod, and with all the luck there is to be had.
        static double Of(FishKind kind, double luck)
        {
            double most = 0;
            foreach (FishWater water in Enum.GetValues<FishWater>())
                for (double hour = 0.5; hour < 24; hour++)
                {
                    double all = 0;
                    foreach (FishKind other in Fishes.All) all += Angling.Often(other, water, hour, luck, deep: true, lit: false);
                    if (all > 0) most = Math.Max(most, 100 * Angling.Often(kind, water, hour, luck, deep: true, lit: false) / all);
                }
            return most;
        }
        Play p = Pond();
        double plain = p.Session.Angling.Luck(Items.Of(Items.OldRod), false);
        Check.Equal(1.0, plain, "Nobody is lucky to begin with.");
        foreach (Tackle tackle in Enum.GetValues<Tackle>()) p.Session.Angling.Gain(tackle);
        foreach (ushort worn in (ushort[])[Items.FishersHat, Items.LuckyCoin]) p.Player.Bag.Put(Bag.FirstGear + Array.IndexOf(Bag.GearWear, Items.Of(worn).Wear), new ItemStack(worn, 1));
        double lucky = p.Session.Angling.Luck(Items.Of(Items.BirgersRod), true);
        Console.WriteLine($"  all the luck that can be worn or held: {lucky:0.00}");
        foreach (FishKind kind in Fishes.All.ToArray().OrderBy(static k => k.Grade))
        {
            double share = Of(kind, 1), best = Of(kind, lucky);
            Console.WriteLine($"  {kind.Name,-15} {kind.Grade,-9} {share,6:0.00} of a hundred; with luck {best,6:0.00}");
            (double least, double most) = kind.Grade switch { FishGrade.Common => (18.0, 100.0), FishGrade.Uncommon => (9.0, 50.0), FishGrade.Rare => (2.5, 20.0), FishGrade.VeryRare => (0.8, 4.5), _ => (0.05, 1.2) };
            Check.That(share >= least && share <= most, $"{kind.Title} is as rare as is said: {share:0.00} of a hundred, from {least} to {most}.");
            if (kind.Grade >= FishGrade.Rare) Check.That(best > share, $"And whoever is lucky meets {kind.Title} oftener.");
        }
    }

    [Test]
    public static void ThrownWhereBubblesRiseTheyComeSooner()
    {
        Play p = Pond('^' == '~' ? '~' : '~');
        Angling a = p.Session.Angling;
        int seen = 0, places = 0;
        for (double t = 0; t < 300; t += 5)
            for (int j = 0; j < 2; j++)
                for (int i = 0; i < 4; i++)
                    if (a.BubblesIn(i, j, t) is var (x, y, much))
                    {
                        places++;
                        Check.That(a.Wet(x, y) && much is >= 0 and <= 1, "Bubbles rise in water.");
                        seen += much > 0.99 ? 1 : 0;
                    }
        Check.That(places > 60 && seen > places / 2, $"They rise there most of the time: {places}, {seen} of them wholly.");
    }

    [Test]
    public static void AFishIsHeldOverAFireAndEaten()
    {
        Play p = Pond();
        GameSession s = p.Session;
        p.World.SetTile(TileLayer.Object, 9, 6, Tiles.Campfire);
        ushort raw = Items.Named("reed-perch")!.Id, done = Items.Named("grilled-reed-perch")!.Id;
        p.Give(raw, 3).Hold(raw).Step(0.05).PointAt(3, 7).Use().Step(0.3);
        Check.Equal(3, p.Player.Bag.CountInSlots(raw), "Away from a fire nothing is done with it.");
        p.Use(false).PointAt(9, 6).Step(0.05).Use().Step(0.05);
        Check.Equal(1, p.Player.Bag.CountInSlots(done), "Held over the fire, one is done.");
        Check.That(p.Sounds.Contains(Cues.Sizzles), "It is heard.");
        p.Step(Player.GrillTime + 0.1);
        Check.Equal(2, p.Player.Bag.CountInSlots(done), "Held on, the next.");
        p.Use(false).Step(1.2);

        double plain = p.Player.Times(Skill.Melee);
        p.Hold(done).Step(0.05).Use().Step(0.05).Use(false);
        Check.That(p.Player.Ate(MealKind.Blows) && p.Player.MealFor > 290 && p.Player.Times(Skill.Melee) > plain * 1.2, "Eaten, one strikes harder.");
        Check.Equal(1, p.Player.Bag.CountInSlots(done), "It is gone.");
        p.Step(0.7).Use().Step(0.05).Use(false);
        Check.Equal(1, p.Player.Bag.CountInSlots(done), "The same again is not eaten for nothing, while one is whole and it still lasts.");
        Check.That(Player.GrillTime > 0.5 && s.Player.MealFor < 300, "The time goes by.");
    }

    [Test]
    public static void TheSameThrowPlaysOutTheSame()
    {
        ulong Fished(bool saved)
        {
            Play p = Pond(seed: 7);
            new Angler(p.Session).Throw(7.5 * TS, 3.5 * TS);
            new Angler(p.Session).Throw(5.5 * TS, 3.5 * TS);
            return p.Session.Hash();
        }
        Check.Equal(Fished(false), Fished(true), "Played twice, it is the same.");
    }

    [Test]
    public static void WithAGamepadToo()
    {
        var h = new Hands(NewGame.Start(1));
        h.Session.Spawning.Quiet = true;
        h.For(0.3);
        int px = (int)Math.Floor(h.Player.Body.X / TS), py = (int)Math.Floor(h.Player.Body.Y / TS);
        for (int y = py - 7; y <= py - 2; y++)
            for (int x = px - 4; x <= px + 4; x++)
            {
                h.World.SetTile(TileLayer.Wall, x, y, Tiles.None);
                h.World.SetTile(TileLayer.Object, x, y, Tiles.None);
                h.World.SetTile(TileLayer.Ground, x, y, Tiles.Named("pool-water")!.Id);
            }
        h.Say("/give old-rod").Hold(Items.OldRod).For(0.3);
        Angling a = h.Session.Angling;
        // The right stick all the way: as far as the rod throws, further than a hand reaches.
        h.RightStick(0, -1).For(0.1).Trigger(1).Frame().Trigger(0).For(0.2);
        Check.That(a.State is { } st && h.Player.Body.Y - st.ToY > Player.Reach, "The stick throws as far as the rod does.");
        var hand = new Angler(h.Session, leans: true);
        int before = a.Kinds;
        for (int k = 0; k < 60 * 100 && (a.State != null || a.Kinds == before && k < 60 * 80); k++)
        {
            if (a.State == null) h.Trigger(1).Frame().Trigger(0).Frame();
            Angler.Wish wish = hand.Next();
            h.Trigger(wish.Hold ? 1 : 0).LeftStick(wish.X, wish.Y).Frame();
        }
        Check.That(a.Kinds > before, "And a fish is caught with nothing but the sticks and the trigger.");
    }
}
