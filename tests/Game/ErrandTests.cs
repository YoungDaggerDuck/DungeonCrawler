// Errands, one thing after another with the same person (decision 0156): asked, told, taken on, done, handed over, and the next; that all of what is said fits its window; and that it is kept over a save.

using Engine;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class ErrandTests
{
    const int TS = World.TS;

    /// <summary>Somebody of the tavern is there and at a place, and the player stands before them and talks with them.</summary>
    public static Guest TalkTo(Hands h, Folk who)
    {
        Tavern tavern = h.Session.Tavern;
        TavernState st = tavern.State!;
        Check.That(h.Until(() => tavern.Find(who) is { There: true }, 60), $"{who} is there, and somewhere.");
        Guest g = tavern.Find(who)!;
        // Before them, wherever there is room to stand; and if the place is so full that there is none, once those next to them have gone.
        for (int round = 0; round < 2; round++)
        foreach ((double dx, double dy) in ((double, double)[])[(0, 18), (18, 4), (-18, 4), (0, -14), (24, 14), (-24, 14), (0, 30), (30, 0), (-30, 0)])
        {
            if (round > 0) st.People.RemoveAll(o => o != g && Math.Abs(o.X - g.X) + Math.Abs(o.Y - g.Y) < 52);
            double x = st.X * TS + g.X + dx, y = st.Y * TS + g.Y + dy;
            if (!h.World.IsOpen((int)Math.Floor(x / TS), (int)Math.Floor(y / TS)) || h.World.GetTile(TileLayer.Object, (int)Math.Floor(x / TS), (int)Math.Floor(y / TS)) != Tiles.None) continue;
            h.Player.StandAt(x, y);
            h.For(0.1);
            if (tavern.Pointed(st.X * TS + g.X, st.Y * TS + g.Y - 14) is not { Thing: TavernThing.Person } use || use.Index != (int)who) continue;
            Check.That(tavern.Use(use), $"One can talk with {who}.");
            h.Frame();
            return g;
        }
        throw new InvalidOperationException($"There is nowhere to stand by {who}, at ({g.X / TS:0.0}, {g.Y / TS:0.0}) of the hollow, spot {g.Spot} ({(g.Spot >= 0 ? AmberhollowPlan.Spots[g.Spot].Group + " " + AmberhollowPlan.Spots[g.Spot].Kind : "none")}), giving {h.Session.Giving.Now?.Item}, holds {tavern.Holds}, line {h.Session.Angling.State?.Act}.");
    }

    /// <summary>Says the first thing of a kind that can be said.</summary>
    public static Hands Say(Hands h, TavernAnswer answer)
    {
        IReadOnlyList<TavernChoice> choices = h.Session.Tavern.Choices;
        for (int k = 0; k < choices.Count; k++)
            if (choices[k].Answer == answer)
            {
                h.Session.Orders.Add(Order.Say(k));
                return h.Frame();
            }
        throw new InvalidOperationException($"One cannot say {answer} now: {string.Join(", ", choices.Select(static c => c.Answer))}.");
    }

    [GpuTest]
    public static void BirgerAsksForOneThingAfterAnother(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art), 11.2, 12);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "errands", "birger"));
        Tavern tavern = h.Session.Tavern;
        Errands errands = h.Session.Errands;
        ErrandState line = errands["birger"];
        Check.Equal(ErrandMark.Asks, errands.MarkOf(Folk.Birger), "Birger has something to ask.");
        Check.That(h.Until(() => tavern.Find(Folk.Birger) is { There: true }, 90), "And is there by day for it.");
        h.Session.Tavern.State!.People.RemoveAll(static g => g.Who != Folk.Birger && g.Who != Folk.Holger);
        TalkTo(h, Folk.Birger);
        h.For(0.1);
        Check.Equal(line.Now!.Hail, st.You.Says, "He says that he has.");
        Check.That(tavern.Choices[0].Answer == TavernAnswer.Errand, "To ask him what comes first.");
        h.For(3);
        window.Save("01-he-has-something-to-ask");
        Say(h, TavernAnswer.Errand);
        for (int leaf = 0; leaf < line.Now.Tells.Length; leaf++)
        {
            Check.Equal(line.Now.Tells[leaf], st.You.Says, "He tells it a leaf at a time.");
            Check.Equal(leaf == line.Now.Tells.Length - 1, tavern.Offered != null, "At the last leaf it is said what he gives.");
            h.For(5);
            window.Save($"0{2 + leaf}-he-tells-it");
            if (leaf < line.Now.Tells.Length - 1) Say(h, TavernAnswer.On);
        }
        Say(h, TavernAnswer.Later);
        Check.That(!line.Taken && errands.MarkOf(Folk.Birger) == ErrandMark.Asks, "Not now is no harm: he will ask again.");
        Say(h, TavernAnswer.Errand);
        while (tavern.Choices[0].Answer == TavernAnswer.On) Say(h, TavernAnswer.On);
        Say(h, TavernAnswer.Yes);
        Check.That(line.Taken && st.You.Says == line.Now.Agreed && line.Places is [{ At.Wide: > 0 }] , "Said yes to, it is under way, and leads somewhere.");
        Check.Equal(ErrandMark.None, errands.MarkOf(Folk.Birger), "He has nothing more to ask just now.");
        Check.That(tavern.Choices[0].Answer == TavernAnswer.About, "One can ask what it was again.");
        Say(h, TavernAnswer.About);
        Check.Equal(line.Now.Reminds, st.You.Says, "And is told.");
        h.For(4);
        window.Save("05-what-was-it-again");
        Say(h, TavernAnswer.Bye);
        h.For(1);
        window.Save("06-his-rod");
        h.For(Giving.Lasts + 0.3);
        Check.Equal(1, h.Player.Bag.CountInSlots(Items.OldRod), "His rod is in the player's bag.");
        window.Save("07-under-way");

        errands.Did("fish");
        errands.Did("fish:mudwink");
        Check.Equal(1, errands.Has(line), "One of three is caught.");
        errands.Did("fish", 5);
        Check.That(errands.Has(line) == 3 && errands.MarkOf(Folk.Birger) == ErrandMark.Takes, "With three he waits to hear of it.");
        h.For(0.5);
        window.Save("08-done");
        int coins = h.Player.Bag.CountInSlots(Items.Coin);
        TalkTo(h, Folk.Birger);
        Errand done = line.Now;
        Say(h, TavernAnswer.Hand);
        for (int leaf = 0; leaf < done.Thanks.Length; leaf++)
        {
            Check.Equal(done.Thanks[leaf], st.You.Says, "He thanks them.");
            if (leaf < done.Thanks.Length - 1) Say(h, TavernAnswer.On);
        }
        Check.Equal(coins + done.Coins, h.Player.Bag.CountInSlots(Items.Coin), "And pays.");
        Check.Equal(1, line.Step, "One errand of his is done.");
    }

    [GpuTest]
    public static void ItIsAllInTheBook(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        var h = new Hands(NewGame.Start(1), art);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "errands", "book"));
        Errands errands = h.Session.Errands;
        ErrandState line = errands["birger"];
        h.For(0.3);
        h.Tap(Keys.J).For(0.2);
        Check.That(h.Interface is { MapOpen: true, Still: true, Page: BookPage.Errands }, "J opens the page of what people have asked for, and the world stands still.");
        window.Save("01-nothing-yet");
        h.Tap(Keys.J).For(0.1);
        Check.That(!h.Interface.MapOpen, "J shuts it.");

        errands.Take(line);
        errands.Did("fish", 3);
        errands.HandOver(line);
        errands.Take(line);
        foreach ((string fish, int count, int best) in ((string, int, int)[])[("mudwink", 4, 14), ("reed-perch", 7, 27), ("copperback", 2, 19), ("sunscale", 1, 31), ("pale-blindling", 1, 16), ("cloudlet", 3, 13), ("saltnose", 2, 30)]) h.Session.Angling.Resume(Fishes.Named(fish)!, count, best);
        h.Tap(Keys.J).For(0.2);
        Check.Equal(0, h.Interface.BookChosen, "What is under way is looked at first.");
        window.Save("02-under-way");
        Check.That(line.Shown && h.Layout.PromisesShown == 1, "It is at the corner of the screen.");
        h.ClickAt(h.Layout.ErrandShows).For(0.1);
        Check.That(!line.Shown, "A click takes it from there.");
        h.Tap(Keys.E).For(0.1);
        Check.That(line.Shown, "E puts it back.");

        h.ClickAt(h.Layout.BookTabs[(int)BookPage.Fish]).For(0.2);
        Check.Equal(BookPage.Fish, h.Interface.Page, "A click on a tab turns to its page.");
        window.Save("03-the-fish");
        Rect cell = h.Layout.FishCells[3];
        h.PointAtScreen(cell.CenterX, cell.CenterY).For(0.1);
        Check.Equal(3, h.Interface.BookChosen, "What is pointed at is looked at.");
        window.Save("04-one-that-is-caught");
        h.Tap(Keys.Right).Tap(Keys.Right).Tap(Keys.Right).Tap(Keys.Right).Tap(Keys.Right).For(0.1);
        Check.Equal(8, h.Interface.BookChosen, "The arrows go on from there.");
        window.Save("05-one-that-is-not");
        h.Tap(Keys.M).For(0.1);
        Check.That(h.Interface is { MapOpen: true, Page: BookPage.Map }, "M turns to the map.");
        window.Save("06-the-map");
        h.Tap(Keys.Tab).For(0.1);
        Check.Equal(BookPage.Errands, h.Interface.Page, "Tab turns over.");
        h.Tap(Keys.Escape).For(0.1);
        Check.That(!h.Interface.MapOpen && !h.Interface.Paused, "Escape shuts it.");
    }

    [Test]
    public static void AllThatIsSaidFitsItsWindow()
    {
        var letters = new Lettering(Tests.Engine.TextTests.Tiny);
        foreach ((int wide, int high) in ((int, int)[])[(1280, 720), (1920, 1080), (1366, 768)])
        {
            var h = new Hands(NewGame.Start(1), wide: wide, high: high);
            Layout layout = h.Interface.LayoutFor(wide, high);
            int s = layout.Scale, lines = (int)(layout.TalkWords.H / s) / Layout.Line;
            foreach (ErrandLine line in ErrandLines.All)
                foreach (Errand e in line.Errands)
                {
                    string where = $"{line.Name}/{e.Name} at {wide}×{high}";
                    foreach (string says in (string[])[e.Hail, .. e.Tells, e.Agreed, e.Reminds, .. e.Thanks])
                        Check.That(letters.Wrap(says.TrimStart('*', '~', '!'), layout.TalkWords.W, s).Count <= lines, $"{where}: '{says}' fits {lines} lines.");
                    // Under the last leaf there is a row for what they give.
                    if (e.Coins > 0 || e.Gives.Length > 0) Check.That(letters.Wrap(e.Tells[^1].TrimStart('*', '~', '!'), layout.TalkWords.W, s).Count <= lines - 1, $"{where}: its last leaf leaves room for what is given.");
                    foreach (string choice in (string[])[e.Opens, e.Asks, e.Hands]) Check.That(letters.Measure(choice, s) <= layout.TalkChoices[0].W - 20 * s, $"{where}: '{choice}' fits an answer.");
                    Check.That(letters.Measure(e.Title, s) <= (Layout.PromiseWide - 29) * s, $"{where}: '{e.Title}' fits the corner ({letters.Measure(e.Title, s) / s:0} of {Layout.PromiseWide - 29}).");
                }
        }
    }

    [Test]
    public static void TheyAreKeptOverASave()
    {
        using var temp = new TempFolder("errands");
        var storage = new Storage(temp.Folder);
        OpenedWorld first = SavedGame.Begin(storage, 1, "w");
        Errands errands = first.Session.Errands;
        ErrandState line = errands["birger"];
        Check.That(errands.Take(line), "Birger's first is taken on.");
        errands.Did("fish", 2);
        line.Shown = false;
        first.Session.Step();
        Check.That(first.Saving.SaveNow().Done, "It is saved.");
        ulong hash = first.Session.Hash();
        first.Dispose();
        using OpenedWorld again = SavedGame.Open(storage, "w", newSeed: 2);
        ErrandState kept = again.Session.Errands["birger"];
        Check.That(kept is { Step: 0, Taken: true, Done: 2, Shown: false }, $"It is as it was (step {kept.Step}, taken {kept.Taken}, {kept.Done} done).");
        Check.Equal(hash, again.Session.Hash(), "And decides the same.");
        Check.Equal(0, again.Notices.Count, "With nothing lost.");
    }
}
