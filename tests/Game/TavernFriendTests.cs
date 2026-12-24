// Somebody hired at the Sleepy Mole and out into the world with them (decision 0148), played in the window with keys and the pointer: pictures in build/shots/tavern/friend/.

using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TavernFriendTests
{
    const int TS = World.TS;

    /// <summary>Somebody has a bed there for some days, and is in the hall now.</summary>
    public static Guest There(Hands h, TavernState st, Folk who)
    {
        Tavern tavern = h.Session.Tavern;
        if (tavern.Find(who) is { } already) return already;
        if (Folks.Of(who).Sort == FolkSort.Traveller && Tavern.Bed(st, who) == null)
        {
            Stay one = st.Stays.First(static s => Folks.Of(s.Who).With == Folk.None && Friends.Of(s.Who) == null);
            st.Stays.Remove(one);
            st.People.RemoveAll(g => g.Who == one.Who);
            st.Stays.Add(one with { Who = who, From = tavern.Hours - 20, Until = tavern.Hours + 60 });
        }
        if (tavern.Find(who) == null)
        {
            // Somebody who lives near comes when they come: they are simply there.
            TavernSpot at = AmberhollowPlan.Spots.First(static p => p.Kind == TavernSpotKind.Hearth);
            st.People.Add(new Guest { Who = who, X = at.X, Y = at.Y, Way = SpotWay.South, GoalX = at.FromX, GoalY = at.FromY, BackX = at.X, BackY = at.Y });
        }
        return tavern.Find(who)!;
    }

    [GpuTest]
    public static void WithSigneIntoTheWorld(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art), 18.2, 60);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "friend"));
        Tavern tavern = h.Session.Tavern;
        There(h, st, Folk.Signe);
        h.For(3);
        Guest signe = tavern.Find(Folk.Signe)!;
        h.Player.StandAt(st.X * TS + signe.X + 20, st.Y * TS + signe.Y + 14);
        TavernYouTests.Meet(h, st, Folk.Signe);
        h.For(1.4);
        window.Save("01-signe");
        TavernYouTests.Say(h, TavernAnswer.Hire);
        h.For(3);
        window.Save("02-what-it-costs");
        int coins = h.Player.Bag.CountInSlots(Items.Coin);
        TavernChoice two = tavern.Choices.First(static c => c.Answer == TavernAnswer.Days && c.Index == 2);
        h.ClickAt(h.Layout.TalkChoices[tavern.Choices.ToList().IndexOf(two)]).Frame().Frame();
        Friend f = h.Session.Company.With!;
        Check.That(f is { Kind.Who: Folk.Signe }, "She comes along.");
        Check.Equal(coins - 16, h.Player.Bag.CountInSlots(Items.Coin), "For two days, eight coins a day.");
        Check.That(tavern.Find(Folk.Signe) == null && Math.Abs(f.Until - tavern.Hours - 48) < 0.2, "And is no guest any more, for two days.");
        h.For(2.6);
        window.Save("03-hired");
        h.Tap(Keys.Escape).Frame();
        Check.That(!tavern.Talking, "On we go.");

        // Out by the door and down the road.
        (int x0, int y0, int x1, int y1) = AmberhollowPlan.Hall;
        h.Player.StandAt((st.X + (x0 + x1) / 2.0 + 0.5) * TS, (st.Y + y1 + 4) * TS);
        h.For(3);
        window.Save("04-outside");
        Check.That(Math.Abs(f.Body.X - h.Player.Body.X) + Math.Abs(f.Body.Y - h.Player.Body.Y) < 5 * TS, "She is right behind.");
        h.Say("/go meadow");
        h.For(3.2);
        Check.That(Math.Abs(f.Body.X - h.Player.Body.X) + Math.Abs(f.Body.Y - h.Player.Body.Y) < 5 * TS, "Wherever one goes.");
        h.Session.Spawning.Quiet = true;
        window.Save("05-somewhere-else");
        for (int k = 0; k < 3; k++) h.Session.Mobs.Spawn(Creatures.MossSlime, h.Player.Body.X + 60 - 20 * k, h.Player.Body.Y + 40 * (k - 1));
        for (int k = 0; k < 24; k++)
        {
            h.For(0.15);
            window.Save($"06-fight-{k:D2}");
        }
        h.For(8);
        Check.That(h.Session.Mobs.All.All(static m => m.Kind.Id != Creatures.MossSlime || !m.Alive), "Three slimes are no trouble.");

        // A word on the way, with E while the pointer is on her.
        for (int k = 0; k < 200 && f.After != 0; k++) h.Frame();
        h.PointAt(f.Body.X / TS, (f.Body.Y - 12) / TS).For(0.3);
        Check.That(tavern.Chosen.Thing == TavernThing.Person, "The pointer is on her: E would talk with her.");
        window.Save("07-e-to-talk");
        h.Tap(Keys.E).For(2.2);
        Check.That(st.You.With == Folk.Signe, "E talks with her, far from the tavern.");
        window.Save("08-on-the-way");
        TavernYouTests.Say(h, TavernAnswer.Wait);
        h.For(0.4);
        (double wx, double wy) = (f.Body.X, f.Body.Y);
        Check.That(f.Act == FriendAct.Waits && !tavern.Talking, "She waits.");
        h.Session.Company.Wait(false);
        f.Until = tavern.Hours + 0.2;
        for (int k = 0; k < 60 * 30 && h.Session.Company.With is { Act: not FriendAct.Leaves }; k++) h.Frame();
        h.For(0.7);
        window.Save("09-goodbye");
        for (int k = 0; k < 60 * 20 && h.Session.Company.With != null; k++) h.Frame();
        Check.That(h.Session.Company.With == null, "And she goes home when her time is up.");
    }
}
