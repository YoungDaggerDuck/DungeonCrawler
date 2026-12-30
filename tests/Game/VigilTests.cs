// The place of five fires (Game.Sim's Vigils, decision 0226): a bowl lit sends its fire to the chest and something out of the flames; the chest holds while any of it is left, and then gives by how many burn; whoever goes away lets them go out; and it is saved whole.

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

    [Test]
    public static void AFireRunsToTheChestAndSomethingStepsOutOfIt()
    {
        (Hands h, GameSession s, Laid at) = By(1);
        for (int fire = 0; fire < 5; fire++)
        {
            int k = fire;
            Light(h, at, k);
            h.For(Vigils.RunsFor + 0.1);
            Check.Equal(k + 1, (int)Chest(s, at), "a seal is alight for each");
            int came = 0, all = VigilPlan.Waves[k].Sum(w => w.Count);
            s.Vigils.Told += (m, _, _, n) => { if (m == VigilMoment.Steps && n == k) came++; };
            h.For(Vigils.FirstComes - Vigils.RunsFor + Vigils.ComesEvery * all);
            Check.Equal(all, came, $"what steps out of fire {k + 1}");
            Check.That(s.Vigils.Left() > 0, "is there to be fought");
            int drops = s.Drops.All.Count;
            Slays(s);
            h.For(0.6);
            Check.Equal(0, s.Vigils.Left(), "they can be killed as any other");
            Check.Equal(drops, s.Drops.All.Count, "and leave nothing");
        }
        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY).Tap(Microsoft.Xna.Framework.Input.Keys.E);
        h.For(5 * Vigils.DrawsEvery + Vigils.LidAfter + 0.4);
        Check.Equal(Vigils.OpenState, Chest(s, at), "with all five of them it opens");
        h.For(1.5);
        Check.That(s.Player.Bag.CountInSlots(Items.WarmStone) + s.Drops.All.Count(d => d.Item == Items.WarmStone) == 1, "and gives the best it has");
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
        Check.Equal(1, (int)Chest(s, at), "nor while they are");
        Slays(s);
        h.For(0.5);
        Beside(h, at, VigilPlan.MiddleX, VigilPlan.MiddleY).Tap(Microsoft.Xna.Framework.Input.Keys.E).For(1.6);
        Check.Equal(Vigils.OpenState, Chest(s, at), "then it does, with one fire too");
        // The other bowls can still be lit: it begins again.
        Light(h, at, 0);
        h.For(Vigils.RunsFor + 0.1);
        Check.Equal(1, (int)Chest(s, at), "a seal is alight again");
    }

    [Test]
    public static void WhoeverGoesAwayLetsThemGoOut()
    {
        (Hands h, GameSession s, Laid at) = By(1);
        Light(h, at, 1);
        Light(h, at, 3);
        h.For(4);
        Check.That(s.Vigils.Left() >= 4, "two waves are about");
        s.Player.StandAt((at.X + 12.5) * TS, (at.Y + 30) * TS);
        h.For(Vigils.AwayFor + 0.4);
        Check.Equal(0, s.Vigils.Left(), "all that came out of them is gone");
        Check.Equal(0, (int)Chest(s, at), "no seal is alight");
        Check.Equal(Tiles.BrazierSpent, s.World.GetTile(TileLayer.Object, at.X + VigilPlan.Fires[1].X, at.Y + VigilPlan.Fires[1].Y), "and what burnt is burnt out");
        Check.Equal(Tiles.Brazier, s.World.GetTile(TileLayer.Object, at.X + VigilPlan.Fires[0].X, at.Y + VigilPlan.Fires[0].Y), "the others have their coals yet");
    }

    [Test]
    public static void ItGoesOnAfterASaveAsItWouldHave()
        => SavedOn.Ends("two fires lit, and what comes out of them", 3, s =>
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
            }
            for (int k = 0; k < 95; k++) s.Step();
            Check.That(s.Vigils.All.Any(v => v.Lit == 2 && v.Coming.Count > 0) && s.Vigils.Left() > 0, "some are out, some are still to come");
        }, (_, _) => { }, 300);
}
