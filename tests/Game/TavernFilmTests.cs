// A day at the Sleepy Mole, filmed in the real window (decisions 0140 to 0143; tests/Support/Film.cs): up the road as the lamps are lit, into the hall of an evening, by the fire in the yard, past the beds at night, the stalls by day. In scenes, a folder each:
// build/shots/tavern/film/<scene>/. In the suite it is only a few pictures; SANDBOX_FILM=1 films all of it, with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TavernFilmTests
{
    const int TS = World.TS;

    [GpuTest]
    public static void ADayAtTheSleepyMole(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: false, ["tavern", "film"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = TavernViewTests.Come(h);
        h.PointAtScreen(1180, 90).For(14);
        double left = st.X, top = st.Y;

        // It is an hour, everybody is where they would be by then, and has been about it for a while.
        void Hour(double hour, double x, double y)
        {
            film.Cut();
            TavernViewTests.Turn(h.Session, hour);
            h.Player.StandAt((left + x) * TS, (top + y) * TS);
            st.People.Clear();
            h.For(Film.Watched ? 26 : 6);
        }
        void Go(double x, double y, string where) => Check.That(h.WalkTo(left + x, top + y, 30), $"One can walk to {where} (they are at {h.Player.Body.X / TS - left:0.0}, {h.Player.Body.Y / TS - top:0.0}).");

        Hour(17.1, 34.5, 49);
        film.Scene("01-up-the-road");
        h.For(1);
        Go(34.2, 38, "up the road");
        h.For(2.5);
        Go(33.6, 31.4, "the court");
        h.For(2.5);

        Hour(19.7, 32.5, 23.5);
        film.Scene("02-the-hall");
        Go(32.4, 17.4, "through the door");
        h.For(6);
        Go(30.6, 15.4, "between the tables");
        h.For(9);
        Go(29.8, 11.2, "the bar");
        h.For(5);
        Go(32.2, 16.6, "the middle of the hall");
        h.For(8);

        Hour(21.2, 24.5, 39.5);
        film.Scene("03-the-yard");
        h.For(4.5);
        Go(19.2, 37.6, "the long tables");
        h.For(5);

        Hour(2.4, 54, 8);
        film.Scene("04-at-night");
        Go(54, 29.8, "down the passage");
        h.For(1);
        Go(58.6, 30.6, "the long room");
        h.For(3);

        Hour(12.6, 33.5, 39);
        film.Scene("05-by-day");
        h.For(3);
        Go(30.5, 37.2, "the stalls");
        h.For(6);
        film.Cut();
    }

    [GpuTest]
    public static void WhatBurnsAndBubbles(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: false, ["tavern", "film-looks"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = TavernViewTests.Come(h);
        h.PointAtScreen(1180, 90).For(14);
        double left = st.X, top = st.Y;
        void Go(double x, double y, string where) => Check.That(h.WalkTo(left + x, top + y, 30), $"One can walk to {where} (they are at {h.Player.Body.X / TS - left:0.0}, {h.Player.Body.Y / TS - top:0.0}).");
        void At(double hour, double x, double y, string scene)
        {
            film.Cut();
            TavernViewTests.Turn(h.Session, hour);
            h.Player.StandAt((left + x) * TS, (top + y) * TS);
            st.People.Clear();
            h.For(Film.Watched ? 26 : 6);
            film.Scene(scene);
        }

        At(20.1, 33.9, 9.8, "01-the-hearth");
        h.For(9);
        At(20.6, 47.3, 16.4, "02-the-tubs");
        h.For(7);
        At(20.8, 15.2, 25.0, "03-the-brewhouse");
        h.For(8);
        At(18.6, 32.6, 21.6, "04-the-court");
        h.For(1.5);
        Go(29.6, 26, "the court");
        Go(28.6, 32.4, "the tree");
        Go(33.4, 37.4, "the stalls");
        h.For(3);
        At(19.4, 23.8, 42.2, "05-the-fire");
        h.For(8);
        At(12.4, 33.4, 37.6, "06-by-day");
        h.For(3);
        Go(31.4, 32.6, "the court by day");
        h.For(3);
        At(12.8, 46.8, 44.2, "07-the-donkey");
        h.For(2);
        Go(51.4, 42.4, "the way into the stall");
        Go(51.4, 40.9, "the donkey");
        h.For(Film.Watched ? 14 : 2);
        At(23.4, 51.0, 43.2, "08-the-donkey-at-night");
        h.For(5);
        film.Cut();
    }

    [GpuTest]
    public static void AMorningAtTheStalls(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), pointer: false, ["tavern", "film-stalls"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = TavernViewTests.Come(h);
        Tavern tavern = h.Session.Tavern;
        h.PointAtScreen(1180, 90).For(14);
        double left = st.X, top = st.Y;
        void Go(double x, double y, string where) => Check.That(h.WalkTo(left + x, top + y, 30), $"One can walk to {where} (they are at {h.Player.Body.X / TS - left:0.0}, {h.Player.Body.Y / TS - top:0.0}).");

        // Two who trade have had their breakfast; the player comes up the road with Ulf.
        TavernViewTests.Turn(h.Session, 9.62);
        double hours = tavern.Hours;
        st.Stays.RemoveAll(static stay => Tavern.Sells(stay.Who) || stay.Who == Folk.Ulf);
        int[] beds = [.. st.Stays.Select(static stay => stay.Bed)];
        int[] free = [.. Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Bed && !beds.Contains(k))];
        st.Stays.Add(new Stay(Folk.Pernille, hours - 20, hours + 26, free[0]));
        st.Stays.Add(new Stay(Folk.Kaj, hours - 20, hours + 26, free[1]));
        st.People.Clear();
        h.Player.StandAt((left + 32) * TS, (top + 45.6) * TS);
        h.Session.Company.Join(Friends.Of(Folk.Ulf)!, (left + 33) * TS, (top + 47) * TS, hours + 60, 5);
        bool Comes(Folk who) => tavern.Find(who) is { } g && g.Step == GuestStep.Walks && g.Spot >= 0 && AmberhollowPlan.Spots[g.Spot].Kind == TavernSpotKind.Stall && g.Y > 25 * TS;
        for (int k = 0; k < 60 * 60 && !Comes(Folk.Pernille) && !Comes(Folk.Kaj); k++) h.Frame();
        film.Scene("01-laid-out");
        Go(33.4, 37.6, "the court");
        for (int k = 0; k < 60 * 24 && (tavern.Keeps(0) == Folk.None || tavern.Keeps(1) == Folk.None); k++) h.Frame();
        Check.That(tavern.Keeps(0) != Folk.None && tavern.Keeps(1) != Folk.None, "Both stalls are laid out.");
        h.For(2.4);
        Go(28.9, 37.2, "the first stall");
        h.For(3.4);
        Go(37.4, 37.2, "the second stall");
        h.For(3);

        // And down by the fire, with Ulf.
        Go(27.4, 37.6, "the fire");
        for (int k = 0; k < 120 && tavern.Chosen.Thing != TavernThing.Seat; k++)
        {
            if (k == 30) Go(26.5, 37.6, "the log");
            h.Frame();
        }
        if (tavern.Chosen.Thing == TavernThing.Seat) h.Tap(Keys.E);
        h.For(11);
        Check.That(tavern.Find(Folk.Ulf) is { There: true } && st.You.Seat >= 0, "They sit by the fire, the two of them.");
        film.Cut();
    }
}
