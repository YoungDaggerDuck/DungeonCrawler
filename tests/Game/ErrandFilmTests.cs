// The lines of errands, filmed in the real window as they are played (decision 0156; tests/Support/Film.cs). Pictures go to build/shots/errands/<line>-film/<scene>/. In the suite it is only a few; SANDBOX_FILM=1 films all of it, with its sound.

using Engine;
using Engine.Graphics;
using Engine.Testing;
using Game.Content;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ErrandFilmTests
{
    const int TS = World.TS;

    /// <summary>It is an hour at the tavern, and the player stands at a place of the hollow, everybody having been about their day for a while.</summary>
    internal static TavernState At(Hands h, double hour, double x, double y, double wait = 8)
    {
        TavernState st = h.Session.Tavern.State ?? TavernViewTests.Come(h);
        TavernViewTests.Turn(h.Session, hour);
        h.Player.StandAt((st.X + x) * TS, (st.Y + y) * TS);
        st.People.Clear();
        h.PointAtScreen(1180, 90).For(Film.Watched ? wait : Math.Min(3, wait));
        return st;
    }

    /// <summary>Somebody sits or stands at a place of the hollow and stays there.</summary>
    internal static void Put(Hands h, Folk who, int spot, double stays = 400)
    {
        Guest g = h.Session.Tavern.Find(who)!;
        TavernSpot at = AmberhollowPlan.Spots[spot];
        TavernState st = h.Session.Tavern.State!;
        // Whoever would stand in the way of it has just gone.
        st.People.RemoveAll(other => other != g && other.Who != Folk.Holger && Math.Abs(other.X - at.X) + Math.Abs(other.Y - at.Y) < 44);
        (g.Spot, g.X, g.Y, g.ToX, g.ToY, g.Way, g.ToWay, g.Step, g.For, g.Stays, g.BackX, g.BackY) = (spot, at.X, at.Y, at.X, at.Y, at.Way, at.Way, GuestStep.There, 1, stays, (at.FromX + 0.5) * TS, (at.FromY + 0.5) * TS);
    }

    /// <summary>Says something by its number, once it has been read.</summary>
    internal static void Answer(Hands h, TavernAnswer answer, double reads)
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
    internal static int Stool(int n) => Enumerable.Range(0, AmberhollowPlan.Spots.Length).Where(static k => AmberhollowPlan.Spots[k].Kind == TavernSpotKind.Bar).ElementAt(n);

    /// <summary>All before one errand of a line is done, and it is the next: under way, if so asked.</summary>
    internal static ErrandState On(Hands h, string of, string errand, bool taken)
    {
        ErrandState line = h.Session.Errands[of];
        (line.Step, line.Taken) = (Array.FindIndex(line.Line.Errands, e => e.Name == errand), false);
        if (taken) h.Session.Errands.Take(line);
        return line;
    }

    // Somebody sits at the bar, and the player goes up to them and begins to talk.
    internal static void WalkUp(Hands h, Folk who, int spot)
    {
        TavernState st = h.Session.Tavern.State!;
        TavernSpot at = AmberhollowPlan.Spots[spot];
        h.WalkTo(st.X + at.X / (double)TS + 1.0, st.Y + at.Y / (double)TS + 0.9, 8);
        h.For(0.4);
        // A click on them, whoever else is near.
        h.PointAt(st.X + at.X / (double)TS, st.Y + (at.Y - 14) / (double)TS).For(0.35).Button().Frame().Button(false).Frame();
        Check.That(h.Session.Tavern.Talking && h.Session.Tavern.State!.You.With == who, "One talks with them.");
        h.PointAtScreen(1180, 90);
    }

    internal static void Worn(Hands h, params ushort[] what)
    {
        foreach (ushort item in what)
            for (int g = 0; g < Bag.GearSlots; g++)
                if (h.Player.Bag[Bag.FirstGear + g].IsEmpty && Bag.WearOf(Bag.FirstGear + g) == Items.Of(item).Wear)
                {
                    h.Player.Bag.Put(Bag.FirstGear + g, new ItemStack(item, 1));
                    break;
                }
    }

    // The highlights of Birger's twenty (tests/Game/BirgerTests.cs plays them all): a hat that is not his best one, who took it, who else fishes, what whistles, the page of forty, a friend by the bed, and one more night.
    [GpuTest]
    public static void BirgersLine(Renderer2D renderer)
    {
        using var film = new Film(renderer, NewGame.Start(AnglingFilmTests.WithAPool()), ["errands", "birger-film"]) { Step = Film.Watched ? 2 : 60 };
        film.Cut();
        Hands h = film.Hands;
        TavernState st = At(h, 12, 26.5, 17.5);
        h.Session.Angling.Gain(Tackle.CorkFloat | Tackle.SharpHook | Tackle.LeadSinker | Tackle.SilverHook | Tackle.WhiskerLine);
        foreach (string fish in (string[])["mudwink", "cloudlet", "reed-perch", "copperback", "lampfish", "sunscale", "blush-trout", "moss-tench", "dusk-eel", "bumblefish", "puddle-jumper", "flatlet", "gloomgill", "brook-needle", "little-sailor", "saltnose", "clover-carp"])
            h.Session.Angling.Resume(Fishes.Named(fish)!, 1 + fish.Length % 5, (int)Fishes.Named(fish)!.Most - 3);
        h.Player.Bag.Add(Items.GoodRod, 1);

        // This is his OTHER hat.
        ErrandState line = On(h, "birger", "hat-thief", false);
        Put(h, Folk.Birger, Stool(2));
        h.Player.StandAt((st.X + 31.4) * TS, (st.Y + 12.2) * TS);
        h.For(0.5);
        film.Scene("01-his-other-hat");
        h.For(1.2);
        WalkUp(h, Folk.Birger, Stool(2));
        Answer(h, TavernAnswer.Errand, 3.4);
        Answer(h, TavernAnswer.On, 5.4);
        Answer(h, TavernAnswer.Yes, 5);
        Answer(h, TavernAnswer.Bye, 3);
        h.For(1.4);
        Check.That(line is { Taken: true, Now.Name: "hat-thief" }, "The hat is to be found.");
        film.Cut();

        // And who took it.
        h.Say("/go meadow").For(8);
        (double X, double Y) pool = AnglingFilmTests.AtTheBank(h, FishWater.Pool);
        h.Hold(Items.GoodRod).For(3);
        film.Scene("02-who-took-it");
        h.For(0.5);
        AnglingFilmTests.Known(h, pool, "reed-pike", 74, leans: true);
        h.For(1.6);
        film.Cut();
        Check.That(h.Session.Errands.Ready(line), "That was the thief.");
        Worn(h, Items.FishersHat, Items.Waders);

        // Somebody at the bottom of the sea throws up.
        On(h, "birger", "other-angler", true);
        h.Say("/go beach").For(8);
        TavernViewTests.Turn(h.Session, 22.5);
        (double X, double Y) sea = AnglingFilmTests.AtTheBank(h, FishWater.Sea, 0, 1);
        h.Hold(Items.GoodRod).For(3);
        film.Scene("03-who-fishes-back");
        h.For(0.5);
        AnglingFilmTests.Known(h, sea, "other-angler", 52, leans: true);
        h.For(1.6);
        film.Cut();
        Check.That(h.Session.Errands.Ready(line), "That is who fishes back.");

        // What whistles in the well with the stars.
        On(h, "birger", "whistler", true);
        h.Say("/go starwell").For(8);
        TavernViewTests.Turn(h.Session, 23);
        (double X, double Y) well = AnglingFilmTests.AtTheBank(h, FishWater.Star, 0, 1);
        h.Hold(Items.GoodRod).For(3);
        film.Scene("04-what-whistles");
        h.For(0.5);
        AnglingFilmTests.Known(h, well, "whistler", 33, leans: true);
        h.For(1.6);
        film.Cut();
        Check.That(h.Session.Errands.Ready(line), "That is who whistles.");

        // The page of forty.
        h.Tap(Keys.M).For(0.2);
        h.ClickAt(h.Layout.BookTabs[(int)BookPage.Fish]).For(0.3);
        film.Scene("05-forty");
        foreach (int cell in (int[])[0, 4, 13, 17, 26, 31, 39])
        {
            Rect at = h.Layout.FishCells[cell];
            h.PointAtScreen(at.X + at.W / 2.0, at.Y + at.H / 2.0).For(Film.Watched ? 1.3 : 0.1);
        }
        h.For(0.6);
        film.Cut();
        h.Tap(Keys.Escape).For(0.2);

        // A friend by the bed.
        h.Say("/go start").For(8);
        // Where there is room for two bowls beside each other, and for whoever looks at them.
        (int hx, int hy) = ((int)Math.Floor(h.Player.Body.X / TS), (int)Math.Floor(h.Player.Body.Y / TS));
        bool Room(int x, int y) => Enumerable.Range(0, 20).All(k => h.World.IsOpen(x + k % 5, y - k / 5) && h.World.GetTile(TileLayer.Object, x + k % 5, y - k / 5) == Tiles.None);
        (hx, hy) = Enumerable.Range(0, 121).Select(k => (hx + k % 11 - 5, hy + k / 11 - 5)).OrderBy(p => Math.Abs(p.Item1 - hx) + Math.Abs(p.Item2 - hy)).First(p => Room(p.Item1, p.Item2));
        h.Player.StandAt((hx + 1) * TS + 2, (hy - 0.2) * TS);
        for (int k = 4; k < Bag.Slots; k++) h.Player.Bag.Put(k, default);
        h.Player.Bag.Add(Items.FishBowl, 1);
        h.Player.Bag.Add(Items.Named("cloudlet")!.Id, 1);
        h.Player.Bag.Add(Items.GoodRod, 1);
        h.World.SetTile(TileLayer.Object, hx + 3, hy - 2, Tiles.FishBowl, (byte)(Fishes.IndexOf("pond-dragon") + 1));
        h.Hold(Items.FishBowl).For(3);
        film.Scene("06-a-friend-by-the-bed");
        h.For(0.6);
        h.PointAt(hx + 2.5, hy - 1.4).For(0.5).Button().For(0.2).Button(false).For(0.8);
        h.Hold(Items.Named("cloudlet")!.Id).For(0.6);
        h.Tap(Keys.E).For(3.4);
        film.Cut();
        Check.Equal(Tiles.FishBowl, h.World.GetTile(TileLayer.Object, hx + 2, hy - 2), "The bowl stands.");

        // One more night.
        On(h, "birger", "got-away", false);
        ErrandState last = BirgerTests.AtThePond(h);
        h.Until(() => h.Session.Errands.Waiting != null, 3);
        (_, double x, double y, SpotWay way) = h.Session.Errands.Waiting!.Value;
        (int wx, int wy) = way switch { SpotWay.East => (1, 0), SpotWay.West => (-1, 0), SpotWay.North => (0, -1), _ => (0, 1) };
        int side = BirgerTests.Free(h, x, y, wx, wy);
        h.Player.StandAt(x + 26 * side * Math.Abs(wy), y - 4 + 26 * side * Math.Abs(wx));
        h.Hold(Items.GoodRod).PointAtScreen(1180, 90).For(9);
        film.Scene("07-one-more-night");
        h.For(1);
        h.Tap(Keys.E).For(5);
        AnglingFilmTests.Fish(h, (h.Player.Body.X + 74 * wx, h.Player.Body.Y + 74 * wy), leans: true, each: hands =>
        {
            if (hands.Session.Angling.State is { Act: AngleAct.Waits, Next: > 2.4 } waits) waits.Next = 2.4;
        });
        h.For(6);
        film.Cut();
        Check.That(last.Over && h.Player.Bag.CountInSlots(Items.BirgersRod) == 1, "She was exactly as he remembered; and there is his rod.");
    }
}
