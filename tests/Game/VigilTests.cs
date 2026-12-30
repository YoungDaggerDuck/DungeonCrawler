// The place of five fires (Game.Sim's Vigils, decision 0240): a bowl lit has a wave to stand; stood, its fire runs to the chest and there is more in that; and then one stops, or lights the next, which is worse. What is lost by whoever falls or goes, and what a save keeps.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class VigilTests
{
    const int TS = World.TS;

    static (Hands H, GameSession S, Laid At) By(int seed)
    {
        var h = new Hands(NewGame.Start(seed));
        GameSession s = h.Session;
        s.Spawning.Quiet = true;
        Laid laid = SiteLookTests.In(s.Generation.Plan!, "five-fires");
        h.Say($"/go {laid.Go.X} {laid.Go.Y}").For(1.0);
        s.Player.MaxHealth = s.Player.Health = 4000;
        return (h, s, laid);
    }

    static Hands Beside(Hands h, Laid at, int x, int y, double dy = 1.35)
    {
        h.Session.Player.StandAt((at.X + x + 0.5) * TS, (at.Y + y + dy) * TS);
        return h.LeftStick(0, 0).For(0.05);
    }

    static void Light(Hands h, Laid at, int which)
    {
        (int x, int y) = VigilPlan.Fires[which];
        Beside(h, at, x, y).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(0.05);
        Check.Equal(Tiles.BrazierLit, h.Session.World.GetTile(TileLayer.Object, at.X + x, at.Y + y), $"bowl {which} burns");
    }

    static void Slays(GameSession s)
    {
        foreach (Mob mob in s.Mobs.All.Where(m => m.OfEmber && m.Alive).ToArray()) { mob.SafeFor = 0; s.Fighting.Land(mob, new Hit(9999, 0, 0, s.Player)); }
    }

    static byte Chest(GameSession s, Laid at) => s.World.GetState(TileLayer.Object, at.X + VigilPlan.MiddleX, at.Y + VigilPlan.MiddleY);

    static int InChest(GameSession s, Laid at, ushort item) => s.Chests.In(at.X + VigilPlan.MiddleX, at.Y + VigilPlan.MiddleY)?.Slots.Where(i => i.Item == item).Sum(i => i.Count) ?? 0;

    static Vigil Of(GameSession s) => s.Vigils.All.Single(v => v.Here);

    // Stands a wave, by whatever means, until its fire is at the chest.
    static void Stands(Hands h, GameSession s)
    {
        for (int k = 0; k < 60 * 20 && Of(s).Fighting; k++)
        {
            Slays(s);
            h.Frame();
        }
        Check.That(!Of(s).Fighting, "the wave is stood");
    }

    [Test]
    public static void OneWaveAfterAnotherAndThenOnesOwnToSay()
    {
        (Hands h, GameSession s, Laid at) = By(1);
        int had = 0;
        for (int fire = 0; fire < 4; fire++)
        {
            Light(h, at, fire);
            Check.Equal(fire, (int)Chest(s, at), "lighting it is not enough: no seal yet");
            // While a wave is on, no other bowl can be lit.
            if (fire + 1 < 5)
            {
                (int nx, int ny) = VigilPlan.Fires[fire + 1];
                Beside(h, at, nx, ny).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(0.05);
                Check.Equal(Tiles.Brazier, s.World.GetTile(TileLayer.Object, at.X + nx, at.Y + ny), "one at a time");
            }
            var from = new HashSet<int>();
            int came = 0, all = VigilPlan.Waves[fire].Sum(w => w.Count);
            void Sees(VigilMoment m, double x, double y, int n) { if (m == VigilMoment.Steps) { came++; from.Add(n); } }
            s.Vigils.Told += Sees;
            h.For(Vigils.FirstComes + Vigils.ComesEvery * all);
            s.Vigils.Told -= Sees;
            Check.Equal(all, came, $"what steps out for wave {fire + 1}");
            Check.Equal(Math.Min(all, fire + 1), from.Count, "out of every fire that burns");
            int drops = s.Drops.All.Count;
            Stands(h, s);
            Check.Equal(fire + 1, (int)Chest(s, at), "stood, its seal is alight");
            Check.That(Of(s).Held.Sum(i => i.Count) > had, "and there is more in the chest than there was");
            had = Of(s).Held.Sum(i => i.Count);
            Check.Equal(drops, s.Drops.All.Count, "they leave nothing themselves");
        }
        Check.That(Of(s).Asks, "and now one may stop");
        List<(ushort Item, int Count)> held = [.. Of(s).Held];
        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY).Tap(Microsoft.Xna.Framework.Input.Keys.E);
        h.For(4 * Vigils.DrawsEvery + Vigils.LidAfter + 2.6);
        Check.Equal(Vigils.OpenState, Chest(s, at), "it opens");
        foreach ((ushort item, int count) in held)
            Check.Equal(count, InChest(s, at, item), $"all of the {Items.Of(item).Name} that was to be seen is in it");
        Check.Equal(0, s.Drops.All.Count, "and nothing of it lies on the floor");
        Check.That(s.Chests.Open == (at.X + VigilPlan.MiddleX, at.Y + VigilPlan.MiddleY) && s.Chests.Shown, "its window is open: one takes what one wants");
        h.Tap(Microsoft.Xna.Framework.Input.Keys.R).For(0.2);
        foreach ((ushort item, int count) in held) Check.That(InChest(s, at, item) == 0 && s.Player.Bag.CountInSlots(item) >= count, "or all of it");
        h.Tap(Microsoft.Xna.Framework.Input.Keys.E).For(0.2);
        for (int k = 0; k < 4; k++) Check.Equal(Tiles.BrazierSpent, s.World.GetTile(TileLayer.Object, at.X + VigilPlan.Fires[k].X, at.Y + VigilPlan.Fires[k].Y), "what burnt is burnt out");
        // The bowl that is left begins it again, from the first wave.
        Light(h, at, 4);
        Check.Equal(0, (int)Chest(s, at), "the lid falls shut");
        Stands(h, s);
        Check.Equal(1, (int)Chest(s, at), "a first seal is alight again");
    }

    [Test]
    public static void TheFifthOpensItByItself()
    {
        (Hands h, GameSession s, Laid at) = By(1);
        for (int fire = 0; fire < 5; fire++)
        {
            Light(h, at, fire);
            Stands(h, s);
        }
        h.For(Vigils.LastOpens + 5 * Vigils.DrawsEvery + Vigils.LidAfter + 2.4);
        Check.Equal(Vigils.OpenState, Chest(s, at), "after all five nobody has to ask it");
        Check.That(InChest(s, at, Items.FifthEmber) == 1, "and it has the best there is: the first time, the sword there is one of");
        foreach ((int x, int y) in VigilPlan.Fires) Check.Equal(Tiles.BrazierSpent, s.World.GetTile(TileLayer.Object, at.X + x, at.Y + y), "every bowl is burnt out");
    }

    [Test]
    public static void ItHoldsWhileAnyOfThemIsLeft()
    {
        (Hands h, GameSession s, Laid at) = By(3);
        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(3);
        Check.Equal(0, (int)Chest(s, at), "with no fire it does not open");
        Light(h, at, 2);
        h.For(3);
        Check.That(s.Vigils.Left() > 0, "they are there");
        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(1.5);
        Check.Equal(0, (int)Chest(s, at), "nor while they are");
        Check.That(Of(s).Opening < 0, "it does not stir");
        Stands(h, s);
        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(1.6);
        Check.Equal(Vigils.OpenState, Chest(s, at), "then it does, after one wave too");
    }

    [Test]
    public static void WhoeverGoesAwayHasLostWhatWasInIt()
    {
        (Hands h, GameSession s, Laid at) = By(1);
        Light(h, at, 1);
        Stands(h, s);
        Light(h, at, 3);
        h.For(3);
        Check.That(s.Vigils.Left() >= 4 && Of(s).Held.Count > 0, "the second wave is about, and there is something in the chest");
        s.Player.StandAt((at.X + 12.5) * TS, (at.Y + 30) * TS);
        h.For(Vigils.AwayFor + 0.4);
        Check.Equal(0, s.Vigils.Left(), "all that came out of them is gone");
        Check.Equal((0, 0), ((int)Chest(s, at), s.Vigils.All.Sum(v => v.Held.Count)), "no seal is alight, and nothing is in the chest");
        Check.Equal(Tiles.BrazierSpent, s.World.GetTile(TileLayer.Object, at.X + VigilPlan.Fires[1].X, at.Y + VigilPlan.Fires[1].Y), "what burnt is burnt out");
        Check.Equal(Tiles.Brazier, s.World.GetTile(TileLayer.Object, at.X + VigilPlan.Fires[0].X, at.Y + VigilPlan.Fires[0].Y), "the others have their coals yet");
    }

    [Test]
    public static void ItGoesOnAfterASaveAsItWouldHave()
        => SavedOn.Ends("one wave stood, and the next on its way", 3, s =>
        {
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "five-fires");
            s.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            for (int k = 0; k < 40; k++) s.Step();
            foreach (int which in (int[])[2, 3])
            {
                (int x, int y) = VigilPlan.Fires[which];
                s.Player.StandAt((laid.X + x + 0.5) * TS, (laid.Y + y + 1.35) * TS);
                s.Step();
                s.Input = s.Input with { InteractPressed = true };
                s.Step();
                s.Input = s.Input with { InteractPressed = false };
                if (which == 3) break;
                for (int k = 0; k < 60 * 20 && Of(s).Fighting; k++)
                {
                    Slays(s);
                    s.Step();
                }
            }
            for (int k = 0; k < 95; k++) s.Step();
            Check.That(Of(s) is { Won: 1, Lit: 2, Coming.Count: > 0, Held.Count: > 0 } && s.Vigils.Left() > 0, "some are out, some are still to come, and there is something in the chest");
        }, (_, _) => { }, 300);

    [Test]
    public static void WhatIsLeftInItStaysInItOverASaveToo()
    {
        int left = 0;
        SavedOn.Ends("a chest of five seals with something left in it", 2, s =>
        {
            Laid laid = SiteLookTests.In(s.Generation.Plan!, "five-fires");
            s.Player.StandAt((laid.Go.X + 0.5) * TS, (laid.Go.Y + 0.5) * TS);
            for (int k = 0; k < 40; k++) s.Step();
            (int x, int y) = VigilPlan.Fires[2];
            s.Player.StandAt((laid.X + x + 0.5) * TS, (laid.Y + y + 1.35) * TS);
            Uses(s);
            for (int k = 0; k < 60 * 20 && Of(s).Fighting; k++) { Slays(s); s.Step(); }
            s.Player.StandAt((laid.X + VigilPlan.MiddleX + 0.5) * TS, (laid.Y + VigilPlan.MiddleY + 1.35) * TS);
            Uses(s);
            for (int k = 0; k < 120 && !s.Chests.Shown; k++) s.Step();
            Check.That(s.Chests.Shown, "it is looked into");
            Chest chest = s.Chests.In(laid.X + VigilPlan.MiddleX, laid.Y + VigilPlan.MiddleY)!;
            left = chest.Slots.Count(i => !i.IsEmpty) - 1;
            Check.That(left > 0, "there is more than one thing in it");
            // One thing taken, the rest left.
            ItemStack first = chest.Slots.First(i => !i.IsEmpty);
            int had = s.Player.Bag.CountInSlots(first.Item);
            s.Orders.Add(Order.QuickMove(Bag.FirstChest + Array.FindIndex(chest.Slots, i => !i.IsEmpty)));
            s.Step();
            Check.Equal(had + first.Count, s.Player.Bag.CountInSlots(first.Item), "a click with shift takes it");
            Uses(s);
            Check.That(!s.Chests.Shown, "and E leaves it");
        }, (s, k) =>
        {
            s.Input = s.Input with { InteractPressed = k == 5 };
            if (k != 30) return;
            Check.That(s.Chests.Shown && s.Chests.Open is { } at && s.Chests.In(at.X, at.Y)!.Slots.Count(i => !i.IsEmpty) == left, "what was left is in it");
        }, 60);

        static void Uses(GameSession s)
        {
            s.Step();
            s.Input = s.Input with { InteractPressed = true };
            s.Step();
            s.Input = s.Input with { InteractPressed = false };
            s.Step();
        }
    }

    /// <summary>What each wave costs somebody, by their gear and how late they notice: SANDBOX_MEASURE=1.</summary>
    [Test]
    public static void HowHardItIs()
    {
        if (Environment.GetEnvironmentVariable("SANDBOX_MEASURE") != "1") return;
        foreach (string metal in (string[])["copper", "bronze", "iron"])
            foreach (double notices in (double[])[0.18, 0.4])
            {
                var costs = new List<string>();
                for (int wave = 0; wave < 5; wave++)
                {
                    double lost = 0, took = 0;
                    foreach (int seed in (int[])[1, 3, 4])
                    {
                        (Hands h, GameSession s, Laid at) = By(seed);
                        SiteFolkFilmTests.Dressed(h, metal);
                        s.Player.MaxHealth = s.Player.Health = 4000;
                        Light(h, at, 0);
                        Of(s).Coming.Clear();
                        int n = 0;
                        foreach ((string name, int count) in VigilPlan.Waves[wave])
                            for (int c = 0; c < count; c++, n++) Of(s).Coming.Add((Creatures.Named(name)!.Id, 0.5 + n * Vigils.ComesEvery, 0));
                        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY, 2.6);
                        s.Player.Health = 4000;
                        var who = new BeastFighter(notices);
                        double t = 0;
                        for (; t < 60 && Of(s).Fighting; t += 1 / 60.0)
                        {
                            (double mx, double my, double ax, double ay, bool strikes) = who.Tick(s, 1 / 60.0);
                            h.LeftStick(mx, my).PointAt(ax / TS, ay / TS).Button(strikes).Frame();
                        }
                        lost += (4000 - s.Player.Health) / 10;
                        took += t;
                    }
                    costs.Add($"{lost / 3:0.0} hearts in {took / 3:0} s");
                }
                Console.WriteLine($"  {metal,-7} notices after {notices:0.00} s: {string.Join("; ", costs)}");
            }
    }
}
