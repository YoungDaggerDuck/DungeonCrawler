// The lines of errands, filmed in the real window as they are played (decision 0156; tests/Support/Film.cs). Pictures go to build/shots/errands/<line>-film/<scene>/. In the suite it is only a few; SANDBOX_FILM=1 films all of it, with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ErrandFilmTests
{
    const int TS = World.TS;

    /// <summary>It is an hour at the tavern, and the player stands at a place of the hollow, everybody having been about their day for a while.</summary>
    static TavernState At(Hands h, double hour, double x, double y, double wait = 8)
    {
        TavernState st = h.Session.Tavern.State ?? TavernViewTests.Come(h);
        TavernViewTests.Turn(h.Session, hour);
        h.Player.StandAt((st.X + x) * TS, (st.Y + y) * TS);
        st.People.Clear();
        h.PointAtScreen(1180, 90).For(Film.Watched ? wait : Math.Min(3, wait));
        return st;
    }

    /// <summary>Somebody sits or stands at a place of the hollow and stays there.</summary>
    static void Put(Hands h, Folk who, int spot, double stays = 400)
    {
        Guest g = h.Session.Tavern.Find(who)!;
        TavernSpot at = AmberhollowPlan.Spots[spot];
        TavernState st = h.Session.Tavern.State!;
        // Whoever would stand in the way of it has just gone.
        st.People.RemoveAll(other => other != g && other.Who != Folk.Holger && Math.Abs(other.X - at.X) + Math.Abs(other.Y - at.Y) < 44);
        (g.Spot, g.X, g.Y, g.ToX, g.ToY, g.Way, g.ToWay, g.Step, g.For, g.Stays, g.BackX, g.BackY) = (spot, at.X, at.Y, at.X, at.Y, at.Way, at.Way, GuestStep.There, 1, stays, (at.FromX + 0.5) * TS, (at.FromY + 0.5) * TS);
    }

    /// <summary>Says something by its number, once it has been read.</summary>
    static void Answer(Hands h, TavernAnswer answer, double reads)
    {
        h.For(Film.Watched ? reads : 0.3);
        IReadOnlyList<TavernChoice> choices = h.Session.Tavern.Choices;
        for (int k = 0; k < choices.Count; k++)
            if (choices[k].Answer == answer)
            {
                h.Tap(Hands.SlotKeys[k]).Frame();
                return;
            }
        throw new InvalidOperationException($"One cannot say {answer} to {h.Session.Tavern.State!.You.With} now: {string.Join(", ", choices.Select(static c => c.Answer))}; {string.Join("; ", h.Session.Errands.Lines.Select(static l => $"{l.Line.Name} {l.Step} {l.Taken} {l.Taker}"))}; {h.Player.Bag.CountInSlots(Items.ShipsBell)}");
    }

    // The place of the hall Birger likes: a stool at the bar.
    static int Stool(int n) => Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(static k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Bar).ElementAt(n);

    [GpuTest]
    public static void BirgersLine(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(1), ["errands", "birger-film"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = At(h, 12, 26.5, 17.5);
        ErrandState line = h.Session.Errands["birger"];
        TavernSpot stool = AmberhollowPlan.Spots[Stool(2)];
        void Meet(Folk who, int spot, double from = 5)
        {
            Put(h, who, spot);
            TavernSpot at = AmberhollowPlan.Spots[spot];
            // By the slate at the end of the bar, so that the shelf behind it is in the picture.
            h.Player.StandAt((st.X + 31.4) * TS, (st.Y + 10.2 + from * 0.4) * TS);
            h.For(0.5);
        }
        void WalkUp(int spot)
        {
            TavernSpot at = AmberhollowPlan.Spots[spot];
            h.WalkTo(st.X + at.X / (double)TS + 1.0, st.Y + at.Y / (double)TS + 0.9, 8);
            h.For(0.4);
            // A click on them, whoever else is near.
            h.PointAt(st.X + at.X / (double)TS, st.Y + (at.Y - 14) / (double)TS).For(0.35).Button().Frame().Button(false).Frame();
            Check.That(h.Session.Tavern.Talking, "One talks with them.");
            h.PointAtScreen(1180, 90);
        }

        Meet(Folk.Birger, Stool(2));
        film.Scene("01-asked");
        h.For(1.6);
        WalkUp(Stool(2));
        Answer(h, TavernAnswer.Errand, 3);
        Answer(h, TavernAnswer.On, 4.4);
        Answer(h, TavernAnswer.On, 4.6);
        Answer(h, TavernAnswer.Yes, 5);
        Answer(h, TavernAnswer.Bye, 2);
        h.For(3.4);
        Check.That(line is { Step: 0, Taken: true }, "The first is taken on.");

        // Three fish from the pool in the meadow: the first of them is seen.
        film.Cut();
        h.Say("/go meadow").For(6);
        (double X, double Y) pool = AnglingFilmTests.AtTheBank(h, FishWater.Pool);
        h.Hold(Items.OldRod).For(3);
        film.Scene("02-the-first");
        h.For(0.8);
        AnglingFilmTests.Known(h, pool, "reed-perch", 23);
        h.For(0.6);
        film.Cut();
        AnglingFilmTests.Known(h, pool, "mudwink", 12);
        AnglingFilmTests.Known(h, pool, "copperback", 16);
        Check.That(h.Session.Errands.Ready(line), "Three are caught.");
        h.Session.Errands.HandOver(line);
        h.Session.Errands.Take(line);

        // A dark pond, at night.
        h.Say("/go pond").For(6);
        TavernViewTests.Turn(h.Session, 21.5);
        (double X, double Y) dark = AnglingFilmTests.AtTheBank(h, FishWater.Still, -1, 0);
        h.Hold(Items.OldRod).For(3);
        film.Scene("03-the-one-with-a-lamp");
        h.For(0.8);
        AnglingFilmTests.Known(h, dark, "lampfish", 21);
        h.For(0.6);
        film.Cut();
        Check.That(h.Session.Errands.Ready(line), "It is what he asked for.");
        h.Session.Errands.HandOver(line);
        h.Session.Errands.Take(line);

        // Gold, by day, at a skywell.
        h.Say("/go skywell").For(6);
        TavernViewTests.Turn(h.Session, 12);
        (double X, double Y) sky = AnglingFilmTests.AtTheBank(h, FishWater.Spring, 1, 0);
        h.Hold(Items.OldRod).For(3);
        film.Scene("04-gold");
        h.For(0.6);
        AnglingFilmTests.Known(h, sky, "sunscale", 30);
        h.For(0.6);
        film.Cut();
        h.Player.Bag.Add(Items.Named("sunscale")!.Id, 1);
        h.Session.Errands.HandOver(line);
        h.Session.Errands.Take(line);

        // What lies in the sea.
        h.Say("/go beach").For(6);
        (double X, double Y) sea = AnglingFilmTests.AtTheBank(h, FishWater.Sea, 0, 1);
        h.Hold(Items.OldRod).For(3);
        film.Scene("05-something-heavy");
        h.For(0.6);
        AnglingFilmTests.Fish(h, sea);
        h.For(1.4);
        film.Cut();
        Check.Equal(1, h.Player.Bag.CountInSlots(Items.ShipsBell), "It was the bell.");

        // Given to Magnus, of an evening; and rung.
        At(h, 18.72, 26.5, 17.5);
        Meet(Folk.Magnus, Stool(1), 3);
        film.Scene("06-her-bell");
        h.For(0.6);
        WalkUp(Stool(1));
        Answer(h, TavernAnswer.Hand, 2.4);
        Answer(h, TavernAnswer.On, 3.2);
        Answer(h, TavernAnswer.On, 3.4);
        Answer(h, TavernAnswer.Bye, 4.4);
        Check.Equal(4, line.Step, "It hangs over the bar.");
        h.Until(() => h.Session.Tavern.BellFor >= 0, 40);
        h.For(4.5);
        film.Cut();
        h.Session.Errands.Take(line);

        // Grandfather.
        h.Say("/go pond").For(6);
        TavernViewTests.Turn(h.Session, 22);
        dark = AnglingFilmTests.AtTheBank(h, FishWater.Still, -1, 0);
        h.Player.Bag.Add(Items.Cheese, 1);
        h.Hold(Items.OldRod).For(3);
        film.Scene("07-grandfather");
        h.For(0.8);
        AnglingFilmTests.Fish(h, dark, leans: true, each: hands =>
        {
            if (hands.Session.Angling.State is { Act: AngleAct.Waits, Next: > 3 } waits) waits.Next = 3;
        });
        h.For(1.4);
        film.Cut();
        Check.Equal(1, h.Player.Bag.CountInSlots(Items.Whisker), "He left a whisker.");

        At(h, 12.5, 26.5, 17.5);
        Meet(Folk.Birger, Stool(2), 3);
        film.Scene("08-thirty-years");
        h.For(0.6);
        WalkUp(Stool(2));
        Answer(h, TavernAnswer.Hand, 2.4);
        Answer(h, TavernAnswer.On, 4.4);
        Answer(h, TavernAnswer.On, 4.2);
        Answer(h, TavernAnswer.Bye, 5);
        h.For(4);
        film.Cut();
        Check.That(line.Over && h.Player.Bag.CountInSlots(Items.GoodRod) == 1, "And there is the good rod.");
    }
}
