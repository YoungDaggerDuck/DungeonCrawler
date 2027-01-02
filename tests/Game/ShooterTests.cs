// The five things that shoot which there is only one of (decision 0247; Content's Items.Shooters.cs, Game.Sim's Flight.Nails.cs, Flight.Skips.cs, Player.Draws.cs, Kit.Cranes.cs): what each does that no other does, where each is found, and that all of it is saved.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class ShooterTests
{
    const int TS = World.TS;

    // A field with rock from column 24 on, unless it is to be open.
    static Play Field(bool rock = true)
    {
        Play p = new(new TextMap([.. Enumerable.Repeat(rock ? new string('.', 24) + new string('#', 8) : new string('.', 60), 24)]));
        p.Player.StandAt(12.5 * TS, 10.5 * TS);
        return p;
    }

    static Mob Quiet(Play p, ushort kind, double x, double y)
    {
        Mob mob = p.Spawn(kind, x, y);
        Sets(mob, nameof(Mob.Rest), 30.0);
        return mob;
    }

    // Steps on with some of them kept where they are, whatever they mean to do.
    static bool Pinned(Play p, double seconds, Func<bool>? until, params Mob[] mobs)
    {
        (double X, double Y)[] at = [.. mobs.Select(static m => (m.Body.X, m.Body.Y))];
        for (int k = 0; k < seconds * 60; k++)
        {
            p.Session.Step();
            for (int i = 0; i < mobs.Length; i++) (mobs[i].Body.X, mobs[i].Body.Y, mobs[i].Body.VX, mobs[i].Body.VY) = (at[i].X, at[i].Y, 0, 0);
            if (until != null && until()) return true;
        }
        return until == null;
    }

    // What only the simulation may change of a creature, for a test to begin with.
    static void Sets(Mob mob, string what, object to) => typeof(Mob).GetProperty(what)!.SetValue(mob, to);

    // ---- the captain's crossbow ----

    [Test]
    public static void ABoltCarriesWhoeverItMeetsToTheRockAndNailsThemThere()
    {
        Play p = Field();
        Mob beast = Quiet(p, Creatures.Mossback, 17, 10.5);
        beast.MaxHealth = beast.Health = 400;
        Nailing? nailed = null;
        p.Session.Flight.Nailed += n => nailed = n;
        p.Give(Items.Blackbeak).Hold(Items.Blackbeak).AimAt(20, 10.5).Use().Ticks(2).Use(false);
        Check.That(p.StepUntil(() => beast.Health < 400, 1), "It meets the beast.");
        double afterOne = beast.Health;
        Check.That(p.StepUntil(() => nailed != null, 1), "There is rock behind it, and to that it is nailed.");
        double at = beast.Body.X;
        Check.That(at / TS is > 23.3 and < 24, $"It hangs against the rock, seven tiles on ({at / TS:0.0}).");
        Check.That(beast.Health < afterOne - 8, $"And coming against it hurts as well ({afterOne:0} to {beast.Health:0}).");
        Check.Equal(beast.Id, nailed!.Value.Mob, "It is said who.");
        double hung = beast.Held;
        Check.That(hung is > 1.6 and < 1.9, $"For nearly two seconds ({hung:0.0}).");
        p.Step(1.5);
        Check.That(Math.Abs(beast.Body.X - at) < 0.01, "All that while it goes nowhere.");
        Check.That(p.StepUntil(() => Math.Abs(beast.Body.X - at) > 4, 6), "And then it comes on again.");
    }

    [Test]
    public static void WithNoRockBehindThemItLetsThemGo()
    {
        Play p = Field(rock: false);
        Mob beast = Quiet(p, Creatures.Mossback, 17, 10.5);
        beast.MaxHealth = beast.Health = 400;
        bool nailed = false;
        p.Session.Flight.Nailed += _ => nailed = true;
        p.Give(Items.Blackbeak).Hold(Items.Blackbeak).AimAt(20, 10.5).Use().Ticks(2).Use(false);
        Check.That(p.StepUntil(() => beast.Health < 400, 1), "It meets the beast.");
        Check.That(p.StepUntil(() => p.Session.Flight.All.Count == 0, 2), "And is spent.");
        Check.That(!nailed && beast.Body.X / TS is > 23 and < 25, $"Seven tiles on it lets it go ({beast.Body.X / TS:0.0}).");
        Check.That(beast.Held < 0.4, "It stands there a moment, no longer.");
    }

    [Test]
    public static void SomebodyHeavyIsOnlyShovedAndWhoeverFallsItGoesOnThrough()
    {
        Play p = Field(rock: false);
        Mob heavy = Quiet(p, Creatures.Named("hornback")!.Id, 17, 10.5);
        double from = heavy.Body.X;
        p.Give(Items.Blackbeak).Hold(Items.Blackbeak).AimAt(20, 10.5).Use().Ticks(2).Use(false).Step(0.7);
        Check.That((heavy.Body.X - from) / TS is > 1 and < 2, $"Somebody heavy goes back a step or two ({(heavy.Body.X - from) / TS:0.0} tiles).");

        p = Field(rock: false);
        Mob small = Quiet(p, Creatures.Mossback, 15.5, 10.5), behind = Quiet(p, Creatures.Mossback, 18.5, 10.5);
        small.Health = 5;
        double had = behind.Health;
        p.Give(Items.Blackbeak).Hold(Items.Blackbeak).AimAt(20, 10.5).Use();
        Pinned(p, 0.4, null, small, behind);
        Check.That(!small.Alive && behind.Health < had - 20, $"Through whoever falls of it it goes on, into the next ({had:0} to {behind.Health:0}).");
    }

    // ---- the bow of the moon moth ----

    [Test]
    public static void HeldTheBowIsDrawnAndDrawnFullItGoesThroughThemAll()
    {
        Play p = Field(rock: false);
        Mob[] row = [.. Enumerable.Range(0, 3).Select(k => Quiet(p, Creatures.Mossback, 16 + 2.4 * k, 10.5))];
        foreach (Mob mob in row) mob.MaxHealth = mob.Health = 400;
        p.Give(Items.Moonbow).Hold(Items.Moonbow).AimAt(22, 10.5).Use();
        Pinned(p, 0.5, null, row);
        Check.That(p.Session.Flight.All.Count == 0 && p.Player.DrawnFor > 0.4 && !p.Player.DrawnFull, "While it is held nothing flies, and it is not drawn full yet.");
        Check.Equal(Heading.East, p.Player.Heading, "Whoever draws looks where they aim.");
        p.Walk(-1, 0);
        Pinned(p, 0.6, null, row);
        Check.That(p.Player.DrawnFull && p.Player.Heading == Heading.East, "And goes on looking there, backing off; now it is drawn full.");
        Check.Equal(1, p.Sounds.Count(static n => n == Cues.MoonFull), "One hears that, once.");
        p.Walk(0, 0).Use(false).Ticks(1);
        Check.Equal("moon-moth", p.Session.Flight.All.Single().Kind.Name, "Let go, it is a moth that flies.");
        Pinned(p, 0.8, null, row);
        foreach (Mob mob in row) Check.That(mob.Health < 400 - 60, $"It goes through every one of them ({mob.Health:0} of 400 left).");
        Check.Equal(0.0, p.Player.DrawnFor, "And the bow is not drawn any more.");
    }

    [Test]
    public static void LetGoEarlyItIsAnArrowAndPutAwayItIsNothing()
    {
        Play p = Field(rock: false);
        p.Give(Items.Moonbow).Hold(Items.Moonbow).AimAt(22, 10.5).Use().Step(0.3).Use(false).Ticks(1);
        Check.Equal("moon-arrow", p.Session.Flight.All.Single().Kind.Name, "Let go early it is an arrow like others.");
        p.Step(1).Use().Step(0.5);
        Check.That(p.Player.DrawnFor > 0, "Drawn again,");
        p.HoldNothing().Ticks(2);
        Check.That(p.Player.DrawnFor == 0 && p.Session.Flight.All.Count == 0, "and with something else in the hand nothing comes of it.");
        p.Use(false).Ticks(2);
        Check.Equal(0, p.Session.Flight.All.Count, "Not as the button is let go either.");
    }

    // ---- the plate off the old shell ----

    [Test]
    public static void ThePlateLeapsFromOneToTheNextAndComesHome()
    {
        Play p = Field(rock: false);
        // Not in a row: only from one does it get to the next.
        Mob[] three = [Quiet(p, Creatures.Mossback, 16.5, 9.5), Quiet(p, Creatures.Mossback, 18.8, 11.5), Quiet(p, Creatures.Mossback, 16.5, 13.8)];
        foreach (Mob mob in three) mob.MaxHealth = mob.Health = 400;
        var met = new List<int>();
        bool home = false;
        p.Session.Flight.Met += (_, being) => met.Add(being?.Id ?? 0);
        p.Session.Flight.Home += _ => home = true;
        p.Give(Items.Skimmer).Hold(Items.Skimmer).AimAt(16.5, 9.5).Use();
        Check.That(Pinned(p, 3, () => home, three), "It comes home.");
        Check.That(met.Take(3).SequenceEqual(three.Select(static m => m.Id)), $"It has been from one to the next to the next ({string.Join(", ", met)}).");
        Check.That(p.StepUntil(() => p.Session.Flight.All.Count > 0, 0.5), "With the button held it is thrown again once it is back.");
        Check.Equal(1, p.Session.Flight.All.Count, "There is one of it.");
    }

    [Test]
    public static void OffRockItGoesRoundACornerAndHomeOverEverything()
    {
        // Past a wall, off the one beyond it, and into whoever stands behind it.
        Play p = new(new TextMap(
            "####################",
            "#..................#",
            "#..................#",
            "#..................#",
            "#.@....###.........#",
            "#......###.........#",
            "#......###.........#",
            "#......###.........#",
            "#......###.........#",
            "####################"));
        Mob hides = Quiet(p, Creatures.Mossback, 12.5, 3.6);
        hides.MaxHealth = hides.Health = 400;
        int rock = 0;
        bool home = false;
        p.Session.Flight.Met += (_, being) => rock += being == null ? 1 : 0;
        p.Session.Flight.Home += _ => home = true;
        p.Give(Items.Skimmer).Hold(Items.Skimmer).AimAt(7, 0.6).Use().Ticks(2).Use(false);
        Check.That(p.StepUntil(() => hides.Health < 400, 2), "Off the rock it finds whoever is there.");
        Check.That(rock >= 1, "(It did come off rock.)");
        Check.That(p.StepUntil(() => home, 3), "And it is back in the hand, whatever stood between.");
    }

    // ---- the cranes ----

    [Test]
    public static void CranesCircleAndDiveOneByOne()
    {
        Play p = Field(rock: false);
        p.Give(Items.PaperCranes).Hold(Items.PaperCranes).AimAt(18, 10.5).Use().Ticks(2).Use(false).Step(2);
        Check.Equal(3, p.Session.Kit.Cranes.Count, "Three go up, and with nobody there they go round.");
        foreach (PaperCrane c in p.Session.Kit.Cranes)
        {
            double off = Math.Sqrt(Math.Pow((c.X - p.Player.Body.X) / Kit.RingWide, 2) + Math.Pow((c.Y - 2 - p.Player.Body.Y) / Kit.RingDeep, 2));
            Check.That(off is > 0.8 and < 1.1 && c.Dives < 0, $"Each on the ring ({off:0.00}).");
        }
        p.Use().Ticks(2).Use(false);
        Check.Equal(3, p.Session.Kit.Cranes.Count, "Three is all there are.");
        Mob[] three = [Quiet(p, Creatures.Mossback, 16.5, 9.5), Quiet(p, Creatures.Mossback, 17, 11.5), Quiet(p, Creatures.Mossback, 9, 12.5)];
        foreach (Mob mob in three) mob.MaxHealth = mob.Health = 400;
        var at = new List<double>();
        p.Session.Kit.Told += (what, _, _, _) => { if (what == KitMoment.CraneUnfolds) at.Add(p.Session.Clock); };
        Check.That(p.StepUntil(() => p.Session.Kit.Cranes.Count == 0, 3), "Then they dive, all of them.");
        Check.Equal(3, at.Count, "Three strikes,");
        for (int k = 1; k < 3; k++) Check.That(at[k] - at[k - 1] is > 0.3 and < 0.55, $"one after another ({at[k] - at[k - 1]:0.00} s).");
        foreach (Mob mob in three) Check.That(mob.Health < 400, "each at another.");
    }

    [Test]
    public static void CranesLeaveWhoeverSleepsAloneAndFoldThemselvesAwayInTheEnd()
    {
        Play p = Field(rock: false);
        Mob sleeps = Quiet(p, Creatures.RavenThief, 15.5, 10.5);
        Sets(sleeps, nameof(Mob.Asleep), true);
        p.Give(Items.PaperCranes).Hold(Items.PaperCranes).AimAt(18, 10.5).Use().Ticks(2).Use(false).Step(4);
        Check.Equal(3, p.Session.Kit.Cranes.Count, "Nobody dives at a sleeper.");
        Check.That(p.StepUntil(() => p.Session.Kit.Cranes.Count == 0, Kit.CranesStay + 1), "And after a while they are gone.");
        Check.Equal(sleeps.MaxHealth, sleeps.Health, "The sleeper has nothing of it.");
    }

    // ---- the bow of two legs ----

    [Test]
    public static void WhoeverHasSilkRoundTheirLegsCrawls()
    {
        // The same beast comes the same way, hit by an arrow with silk on it and by none.
        double Comes(bool silk)
        {
            Play p = Field(rock: false);
            Mob beast = p.Spawn(Creatures.Mossback, 18, 10.5);
            beast.MaxHealth = beast.Health = 1000;
            Sets(beast, nameof(Mob.Rest), 30.0);
            p.Give(Items.WeaversBow).Hold(Items.WeaversBow).AimAt(22, 10.5);
            p.StepUntil(() => beast.State == MobState.Chase, 3);
            if (silk)
            {
                p.Use().Ticks(2).Use(false);
                Check.That(p.StepUntil(() => beast.BoundFor > 0, 1), "Where the arrow hits, silk winds round its legs.");
                Check.That(beast.BoundFor < 3, "For some two seconds.");
            }
            p.Step(0.4);
            double from = beast.Body.X;
            p.Step(0.5);
            return Math.Abs(from - beast.Body.X);
        }
        (double open, double crawls) = (Comes(false), Comes(true));
        Check.That(crawls < open * 0.55, $"With it round them it gets less than half as far ({crawls:0} of {open:0} pixels).");
    }

    // ---- where they are found, and that they are kept ----

    [Test]
    public static void EachIsFoundOnceAndTheLastCaptainOfThreeHasHisWithHim()
    {
        for (int seed = 1; seed <= 12; seed++)
        {
            Play p = new(new TextMap([.. Enumerable.Repeat(new string('.', 40), 24)]), seed);
            int beaten = 0;
            for (; beaten < 6 && !p.Session.Drops.All.Any(static d => d.Item == Items.Blackbeak) && p.Player.Bag.CountOf(Items.Blackbeak) == 0; beaten++)
            {
                Mob captain = p.Spawn(Creatures.RavenCaptain, 20.5, 10.5);
                captain.Health = 0.1;
                p.Session.Fighting.Gather();
                p.Session.Fighting.Land(captain, new Hit(50, 0, 0, p.Player));
                p.Step(0.6);
            }
            Check.That(beaten is >= 1 and <= Camps.CaptainsToOne, $"One of the first three captains leaves it (seed {seed}: number {beaten}).");
            Check.That(p.Session.Shore.Had(Items.Blackbeak), "It counts as found from then on.");
        }
        foreach ((string hoard, ushort item) in ((string, ushort)[])[("moon-chest", Items.Moonbow), ("restless-chest", Items.WeaversBow)])
            Check.That(Hoards.Named(hoard)!.First.Contains(Items.Of(item).Name), $"{Items.Of(item).Title} lies in a {hoard}, among what comes first out of it.");
    }

    [Test]
    public static void WhatIsUnderWayIsSavedAndPlaysOn()
    {
        SavedOn.Ends("Cranes, silk and a drawn bow", 7, s =>
        {
            Player p = s.Player;
            p.Bag.Put(0, new ItemStack(Items.WeaversBow, 1));
            p.Bag.Put(1, new ItemStack(Items.PaperCranes, 1));
            p.Bag.Put(2, new ItemStack(Items.Moonbow, 1));
            void Uses(int slot, double x, double y)
            {
                s.Input = s.Input with { Slot = slot, AimX = p.Body.X + x * TS, AimY = p.Body.Y + y * TS, UseHeld = true };
                for (int k = 0; k < 3; k++) s.Step();
                s.Input = s.Input with { UseHeld = false };
                for (int k = 0; k < 54; k++) s.Step();
            }
            Uses(1, 2, 0);
            s.Mobs.Spawn(Creatures.Oreback, p.Body.X + 3 * TS, p.Body.Y);
            Uses(0, 3, 0);
            s.Input = s.Input with { Slot = 2, UseHeld = true };
            for (int k = 0; k < 25; k++) s.Step();
            Check.That(p.DrawnFor > 0.2 && s.Mobs.All.Any(static m => m.BoundFor > 0), $"A bow is half drawn ({p.DrawnFor:0.0}), a beast has silk round its legs, and {s.Kit.Cranes.Count} cranes are about.");
        }, (s, tick) => s.Input = new PlayerInput { UseHeld = tick < 40, MoveX = tick < 30 ? 1 : 0, AimX = s.Player.Body.X + 4 * TS, AimY = s.Player.Body.Y }, 200);
    }
}
