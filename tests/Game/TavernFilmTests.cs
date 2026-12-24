// A day at the Sleepy Mole, filmed in the real window (decisions 0140 to 0143; tests/Support/Film.cs): up the road as the lamps are lit, into the hall of an evening, by the fire in the yard, past the beds at night, the stalls by day. In scenes, a folder each:
// build/shots/tavern/film/<scene>/. In the suite it is only a few pictures; SANDBOX_FILM=1 films all of it, with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;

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
}
