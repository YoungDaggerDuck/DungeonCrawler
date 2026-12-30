// The house of yesterday (Game.Sim's Yesterdays, decision 0227): a lantern whose light is another evening, rubble that is not there in it, a chest that is; and a light that goes out.

using Engine.Testing;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Worlds;
using Tests.Support;

namespace Tests.Game;

public static class YesterdayTests
{
    const int TS = World.TS;

    // A world of seed 1, and the house of yesterday near its home, the world made round it, with somebody at the stone.
    static (GameSession S, Laid Place) AtTheStone(int seed = 1)
    {
        GameSession s = NewGame.Start(seed);
        Laid place = SiteLookTests.In(s.Generation.Plan!, "yesterday");
        Stands(s, place.X + YesterdayPlan.PlinthX + 0.5, place.Y + YesterdayPlan.PlinthY + 1.6);
        s.Generation.EnsureAround(s.Player.Body.X, s.Player.Body.Y);
        s.Spawning.Quiet = true;
        For(s, 0.2);
        return (s, place);
    }

    static void Stands(GameSession s, double x, double y) => s.Player.StandAt(x * TS, y * TS);

    static void For(GameSession s, double seconds)
    {
        for (int tick = 0; tick < seconds * 60; tick++) s.Step();
    }

    // Presses E, and says whether anything came of it.
    static void Presses(GameSession s)
    {
        s.Input = s.Input with { InteractPressed = true };
        s.Step();
        s.Input = s.Input with { InteractPressed = false };
    }

    static void Walks(GameSession s, double x, double y) => s.Input = s.Input with { MoveX = x, MoveY = y };

    static ushort At(GameSession s, Laid p, int x, int y) => s.World.GetTile(TileLayer.Object, p.X + x, p.Y + y);

    static YesterHouse Of(GameSession s, Laid p) => s.Yesterdays.All.Single(h => h.X == p.X && h.Y == p.Y);

    [Test]
    public static void InItsLightWhatIsRubbleIsNotThere()
    {
        (GameSession s, Laid p) = AtTheStone();
        YesterHouse house = Of(s, p);
        foreach ((int x, int y) in YesterdayPlan.Rubble) Check.Equal(Tiles.YesterRubble, At(s, p, x, y), $"the room beside the hall is full of rubble at {x}, {y}");
        Check.That(!house.Carried && house.Open == 0, "the lantern stands on its stone");
        Presses(s);
        For(s, 2);
        Check.That(house.Carried && house.Open == 1 && s.Yesterdays.Light(house).Reach == Yesterdays.Far, "its light has gone out as far as it goes");
        Stands(s, p.X + 22.5, p.Y + 8.4);
        For(s, 0.2);
        Check.Equal(Tiles.None, At(s, p, 24, 7), "with the light beside it the way into the room is free");
        // One walks in, with one's own feet.
        Walks(s, 1, 0);
        For(s, 3);
        Walks(s, 0, 0);
        Check.That(s.Player.Body.X > (p.X + 26) * TS, $"and one walks into it, to {s.Player.Body.X / TS - p.X:0.0}");
        Check.Equal(Tiles.YesterChest, At(s, p, YesterdayPlan.ChestX, YesterdayPlan.ChestY), "there is a chest in it");
        Stands(s, p.X + 8.5, p.Y + 10.4);
        For(s, 0.3);
        foreach ((int x, int y) in YesterdayPlan.Rubble) Check.Equal(Tiles.YesterRubble, At(s, p, x, y), $"and with the light gone on it is rubble again at {x}, {y}");
    }

    [Test]
    public static void NobodyCarriesItOutOfTheHouse()
    {
        (GameSession s, Laid p) = AtTheStone();
        YesterHouse house = Of(s, p);
        Presses(s);
        For(s, 1.5);
        Stands(s, p.X + 12.5, p.Y + 15.4);
        For(s, 0.1);
        Check.That(!house.Carried, "past the door it is on its stone again");
        For(s, 1);
        Check.Equal(0.0, house.Open, "and its light has come back to it");
        Stands(s, p.X + YesterdayPlan.PlinthX + 0.5, p.Y + YesterdayPlan.PlinthY + 1.6);
        For(s, 0.1);
        Presses(s);
        For(s, 1.5);
        Check.That(house.Carried, "one takes it again");
        Presses(s);
        Check.That(!house.Carried, "and E at the stone puts it back");
    }

    [Test]
    public static void OnceTheChestIsOpenTheyWaveAndTheLightGoesOut()
    {
        (GameSession s, Laid p) = AtTheStone();
        YesterHouse house = Of(s, p);
        Presses(s);
        For(s, 1.5);
        Stands(s, p.X + 8.5, p.Y + 9.6);
        For(s, 0.1);
        s.Player.Health = 40;
        Presses(s);
        Check.That(house.Ate && s.Player.Ate(MealKind.Feast) && s.Player.Health > 40, "one eats with them");
        s.Player.Health = 1;
        Presses(s);
        For(s, 0.1);
        Check.That(s.Player.Health < 30, "once an evening");
        Stands(s, p.X + 26.5, p.Y + 7.9);
        For(s, 0.2);
        Presses(s);
        Check.That(house.Emptied, "E opens the chest");
        Check.That(s.Chests.Shown && s.Chests.Open is { } at && s.Chests.In(at.X, at.Y)!.Holds(Items.Named("heart-locket")!.Id), "its window is open, and the locket is the first thing in it");
        Check.Equal(0, s.Drops.All.Count, "nothing of it lies on the floor");
        s.Player.Bag.TakeAll();
        Check.That(house.Waves >= 0, "they wave");
        For(s, Yesterdays.WavesFor + 3);
        Check.That(house.Waves > Yesterdays.WavesFor && house.Carried, "nobody is left in the dark in a room that is not there: the light waits");
        if (s.Chests.Open != null) Presses(s);
        Presses(s);
        Check.That(s.Chests.Open is { } again && s.Chests.In(again.X, again.Y)!.IsEmpty, "one can look into it again, and it is empty");
        Presses(s);
        Stands(s, p.X + 20.5, p.Y + 8.4);
        For(s, 0.2);
        Check.That(!house.Carried && house.Dark > 0, "once one is back in the hall it goes out");
        For(s, 1.2);
        Check.Equal(0.0, s.Yesterdays.Light(house).Reach, "all of it");
        Check.Equal(Tiles.YesterRubble, At(s, p, 24, 7), "and there is rubble where the way was");
        Stands(s, p.X + YesterdayPlan.PlinthX + 0.5, p.Y + YesterdayPlan.PlinthY + 1.6);
        Presses(s);
        Check.That(!house.Carried, "a lantern that is out is not taken");
        house.Dark = 0.1;
        For(s, 0.3);
        Presses(s);
        Check.That(house.Carried, "the next evening it burns again");
        For(s, 1.4);
        Stands(s, p.X + 8.5, p.Y + 9.6);
        For(s, 0.5);
        Presses(s);
        Check.That(house.Ate, "and they are there, and there is food");
    }

    [Test]
    public static void WhoeverStandsAmongTheRubbleCanWalkOut()
    {
        (GameSession s, Laid p) = AtTheStone();
        YesterHouse house = Of(s, p);
        Presses(s);
        For(s, 1.5);
        Stands(s, p.X + 27.5, p.Y + 9.2);
        For(s, 0.2);
        // The light goes out over them, whatever did it.
        (house.Carried, house.Dark) = (false, 900);
        For(s, 1.5);
        Check.Equal(Tiles.YesterRubble, At(s, p, 25, 6), "the room is full of rubble again");
        for (int tick = 0; tick < 420 && s.Player.Body.X > (p.X + 23) * TS; tick++)
        {
            if (s.Player.Body.Y > (p.Y + 8.3) * TS) Walks(s, 0, -1);
            else Walks(s, -1, 0);
            s.Step();
        }
        Check.That(s.Player.Body.X <= (p.X + 23) * TS, $"and one walks out of it all the same; one is at {s.Player.Body.X / TS - p.X:0.0}, {s.Player.Body.Y / TS - p.Y:0.0}");
    }

    [Test]
    public static void AnEveningIsKeptAsItIs() => SavedOn.Ends("a lantern carried through the house of yesterday", 1, s =>
    {
        Laid p = SiteLookTests.In(s.Generation.Plan!, "yesterday");
        s.Generation.EnsureAround((p.X + 12) * TS, (p.Y + 12) * TS);
        Stands(s, p.X + YesterdayPlan.PlinthX + 0.5, p.Y + YesterdayPlan.PlinthY + 1.6);
        s.Spawning.Quiet = true;
        For(s, 0.3);
        Presses(s);
        For(s, 0.6);
    }, (s, tick) =>
    {
        Laid p = SiteLookTests.In(s.Generation.Plan!, "yesterday");
        s.Spawning.Quiet = true;
        if (tick == 60) Stands(s, p.X + 26.5, p.Y + 7.9);
        if (tick == 80) Presses(s);
        if (tick == 200) Stands(s, p.X + 20.5, p.Y + 8.4);
    }, 600);
}
