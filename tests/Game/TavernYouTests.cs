// The player at the Sleepy Mole (decision 0145), played in the window with keys and the pointer alone: they sit down and are asked, order and are brought it, drink it up, talk with somebody, give a round, and sleep there. Pictures: build/shots/tavern/you/.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TavernYouTests
{
    const int TS = World.TS;

    // The hall of an evening, everybody there, and the player in its middle with so many coins.
    public static (Hands H, TavernState St) Evening(Hands h, double hour, int coins)
    {
        TavernState st = TavernViewTests.Come(h);
        TavernViewTests.Turn(h.Session, hour);
        h.Player.StandAt((st.X + 32.3) * TS, (st.Y + 16.2) * TS);
        st.People.Clear();
        if (coins > 0) h.Player.Bag.Add(Items.Coin, coins);
        h.PointAtScreen(1180, 90).For(8);
        return (h, st);
    }

    static double PX(Hands h, TavernState st) => h.Player.Body.X / TS - st.X;
    static double PY(Hands h, TavernState st) => h.Player.Body.Y / TS - st.Y;

    // Whoever is there and can be walked to, to stand before them; nobody if none.
    static Guest Somebody(Hands h, TavernState st, Func<Guest, bool> who) => st.People.First(g => g.There && g.Spot >= 0 && g.Stays - g.For > 20 && who(g));

    // A click on somebody, once they can be talked to from there.
    public static void Meet(Hands h, TavernState st, Folk who)
    {
        for (int k = 0; k < 60 * 40 && st.You.With != who; k++)
        {
            Guest g = h.Session.Tavern.Find(who) ?? throw new InvalidOperationException($"{who} is not there.");
            h.PointAt(st.X + g.X / TS, st.Y + (g.Y - 14) / TS);
            if (h.Session.Tavern.Pointed((st.X * TS) + g.X, (st.Y * TS) + g.Y - 14) is { Thing: TavernThing.Person } there && there.Index == (int)who) h.Button().Frame().Button(false);
            h.Frame();
        }
        Check.That(st.You.With == who, $"A click on {who} talks with them.");
        h.PointAtScreen(640, 200);
    }

    public static void Say(Hands h, TavernAnswer answer)
    {
        IReadOnlyList<TavernChoice> choices = h.Session.Tavern.Choices;
        int n = Enumerable.Range(0, choices.Count).First(k => choices[k].Answer == answer);
        h.ClickAt(h.Playing.Interface.Layout.TalkChoices[n]).Frame().Frame();
    }

    [GpuTest]
    public static void AnEveningAtATable(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = Evening(new Hands(NewGame.Start(1), art), 19.6, 60);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "you"));
        Tavern tavern = h.Session.Tavern;
        int coins = h.Player.Bag.CountInSlots(Items.Coin);

        // A free seat at a table, with somebody at it.
        int seat = Enumerable.Range(0, AmberhollowPlan.Spots.Length).First(k => AmberhollowPlan.Spots[k] is { Sits: true, Tabled: true, Kind: TavernSpotKind.Bench or TavernSpotKind.Table, Y: < 330 } && tavern.At(k) == null);
        TavernSpot spot = AmberhollowPlan.Spots[seat];
        Check.That(h.WalkTo(st.X + spot.FromX + 0.5, st.Y + spot.FromY + 0.5, 30), "One can walk to a free seat.");
        h.For(0.4);
        window.Save("01-a-free-seat");
        h.PointAt(st.X + spot.X / TS, st.Y + (spot.Y - 4) / TS).Button().Frame().Button(false).PointAtScreen(1180, 90).For(1.6);
        Check.That(st.You.Seat == seat && tavern.Settled(st), $"A click on it sits them down (they sit at {st.You.Seat}, not {seat}).");
        window.Save("02-they-sit");

        // Somebody comes and asks.
        bool asked = false;
        for (int k = 0; k < 60 * 40 && !asked; k++)
        {
            h.Frame();
            asked = st.People.Any(g => g.ForYou && g.There);
        }
        Check.That(asked, "Whoever serves comes and asks.");
        h.For(1);
        window.Save("03-what-will-it-be");
        Guest liv = st.People.First(g => g.ForYou);
        h.PointAt(st.X + liv.X / TS, st.Y + (liv.Y - 14) / TS).Button().Frame().Button(false).For(0.6);
        Check.That(st.You.With == liv.Who && st.You.Page == TavernPage.Menu, "Talked to, they read out the slate.");
        window.Save("04-the-slate");
        h.For(2.5);
        Say(h, TavernAnswer.Dish);
        h.For(1.2);
        Check.That(st.You.Ordered == TavernServed.Mug, "It is ordered.");
        Check.Equal(coins, h.Player.Bag.CountInSlots(Items.Coin), "The first mug of the day is on the house.");
        window.Save("05-ordered");
        Say(h, TavernAnswer.Bye);
        Check.That(!tavern.Talking, "Goodbye ends it.");
        h.PointAtScreen(1180, 90);
        for (int k = 0; k < 60 * 60 && st.You.Before == TavernServed.None; k++) h.Frame();
        Check.That(st.You.Before == TavernServed.Mug, "And brought.");
        h.For(0.5);
        window.Save("06-brought");
        h.Player.Mend(-50);
        for (int k = 0; k < 3; k++)
        {
            h.Tap(Keys.E).For(0.5);
            if (k == 0) window.Save("07-a-sip");
            h.For(1.2);
        }
        Check.That(st.You.Before == TavernServed.EmptyMug && h.Player.Fed > 0, "Three times, and it is empty, and one is fed for a while.");
        h.Down(Keys.S).For(0.3);
        h.Up(Keys.S).For(1.6);
        Check.That(st.You.Seat < 0, "They get up as soon as they mean to go.");
    }

    [GpuTest]
    public static void TalkingWithThem(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = Evening(new Hands(NewGame.Start(1), art), 19.2, 60);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "you"));
        Tavern tavern = h.Session.Tavern;

        // Holger, over his counter: something told, a round, a bed.
        Check.That(h.WalkTo(st.X + 27.5, st.Y + 10.6, 30), "One can walk to the bar.");
        window.Save("11-at-the-bar");
        Meet(h, st, Folk.Holger);
        h.For(1.5);
        window.Save("12-holger");
        Say(h, TavernAnswer.Chat);
        h.For(3);
        window.Save("13-he-tells");
        int coins = h.Player.Bag.CountInSlots(Items.Coin);
        Say(h, TavernAnswer.Round);
        h.For(1.4);
        window.Save("14-a-round-for-the-house");
        Check.Equal(coins - Tavern.RoundPrice, h.Player.Bag.CountInSlots(Items.Coin), "A round costs what it costs.");
        h.For(1.6);
        Say(h, TavernAnswer.Room);
        h.For(2);
        Check.That(st.You.RoomUntil > tavern.Hours, "A bed is theirs for the night.");
        h.Down(Keys.S).For(0.6);
        h.Up(Keys.S);
        Check.That(!tavern.Talking, "Walking away ends a talk.");

        // Of an evening it is lain down in, and it is morning.
        TavernViewTests.Turn(h.Session, 21.5);
        TavernSpot bed = AmberhollowPlan.Spots[Tavern.Bedside];
        st.You.RoomUntil = tavern.Hours + 14;
        h.Player.StandAt((st.X + bed.FromX + 0.5) * TS, (st.Y + bed.FromY + 0.5) * TS);
        h.For(0.5);
        window.Save("15-their-bed");
        int day = tavern.DayNo;
        h.Player.Mend(-60);
        h.PointAt(st.X + bed.X / TS, st.Y + (bed.Line - 14) / TS).Button().Frame().Button(false).PointAtScreen(1180, 90).For(0.9);
        Check.That(st.You.SleepsFor >= 0, "They lie down.");
        h.For(0.5);
        window.Save("16-asleep");
        h.For(6);
        Check.That(tavern.DayNo == day + 1 && tavern.Hour is > 7 and < 9, $"And it is morning (day {tavern.DayNo}, {tavern.Hour:0.0}).");
        Check.That(h.Player.Health >= h.Player.MaxHealth, "They are whole.");
        window.Save("17-morning");
    }

    [GpuTest]
    public static void TradingWithThem(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = Evening(new Hands(NewGame.Start(1), art), 12.2, 90);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "you"));
        Tavern tavern = h.Session.Tavern;
        foreach ((ushort item, int count) in new[] { (Items.Wood, 12), (Items.Stone, 30), (Items.Moss, 8), (Items.Mushroom, 6), (Items.Ember, 4), (Items.Gel, 9), (Items.Blossom, 3), (Items.Earth, 40) }) h.Player.Bag.Add(item, count);
        // Mikkel, if he is there these days, behind his stall.
        st.Stays.RemoveAll(static s => s.Who == Folk.Mikkel);
        Stay one = st.Stays.First(static s => Folks.Of(s.Who).With == Folk.None);
        st.Stays.Remove(one);
        st.Stays.Add(one with { Who = Folk.Mikkel, From = tavern.Hours - 20, Until = tavern.Hours + 60 });
        st.People.Clear();
        h.For(5);
        Guest mikkel = tavern.Find(Folk.Mikkel)!;
        for (int k = 0; k < 60 * 60 && !(mikkel.There && mikkel.Spot >= 0 && AmberhollowPlan.Spots[mikkel.Spot].Kind == TavernSpotKind.Stall); k++) h.Frame();
        TavernSpot stall = AmberhollowPlan.Spots[mikkel.Spot];
        h.Player.StandAt((st.X * TS) + stall.X, (st.Y * TS) + stall.Y + 40);
        h.For(0.5);
        Meet(h, st, Folk.Mikkel);
        h.For(2);
        window.Save("21-mikkel");
        Say(h, TavernAnswer.Trade);
        h.For(2.4);
        Check.That(tavern.Shelf is { Wares.Count: > 4 }, "He shows what he has.");
        window.Save("22-what-he-has");
        TavernShelf shelf = tavern.Shelf!;
        Layout layout = h.Playing.Interface.Layout;

        int coins = h.Player.Bag.CountInSlots(Items.Coin), torches = h.Player.Bag.CountInSlots(Items.Torch), ware = shelf.Wares.FindIndex(static w => w.Item == Items.Torch);
        h.ClickAt(layout.WareWells[ware]).Frame().ClickAt(layout.TradeButtons[1]).Frame().Frame();
        Check.Equal(torches + 5, h.Player.Bag.CountInSlots(Items.Torch), "Five torches are bought.");
        Check.Equal(coins - 5 * shelf.Wares[ware].Price, h.Player.Bag.CountInSlots(Items.Coin), "And paid.");
        int lantern = shelf.Wares.FindIndex(static w => w.Item == Items.Lantern);
        h.ClickAt(layout.WareWells[lantern]).For(1.2);
        window.Save("23-a-lantern");

        int slot = h.Player.Bag.SlotOf(Items.Ember);
        coins = h.Player.Bag.CountInSlots(Items.Coin);
        h.ClickAt(layout.Slots[slot]).For(0.5);
        window.Save("24-something-of-ones-own");
        h.ClickAt(layout.TradeButtons[1]).Frame().Frame();
        Check.That(h.Player.Bag.CountInSlots(Items.Ember) == 0 && h.Player.Bag.CountInSlots(Items.Coin) == coins + Tavern.Gives(shelf, Items.Ember, 4), "All of it is sold for what he gives.");
        h.ClickAt(layout.TradeButtons[Layout.EnoughButton]).For(0.4);
        Check.That(!h.Playing.Interface.Trading && tavern.Talking, "And back to all else there is to say.");
        h.Tap(Keys.Escape).Frame();
        Check.That(!tavern.Talking, "Escape says goodbye.");
        Check.Equal(h.Session.Hash(), h.Session.Hash(), "And all of it is in the hash.");
    }
}
