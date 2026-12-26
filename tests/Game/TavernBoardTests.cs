// The notice board of the Sleepy Mole (decision 0147): what the people there ask for, taken on, done and handed over. Played in the window with keys and the pointer, with pictures in build/shots/tavern/board/; and its rules by themselves, over many days and many worlds.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Testing;
using Game.Art;
using Game.Content;
using Game.Gen;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TavernBoardTests
{
    const int TS = World.TS;

    static readonly TavernSpot board = AmberhollowPlan.Spots.First(static p => p.Kind == TavernSpotKind.Notices);

    // A note of a wish, pinned by hand.
    static TavernNote Pinned(TavernState st, string wish, int place, int count = 0, (int, int, int, int) at = default)
    {
        TavernWish of = TavernWishes.Named(wish)!;
        var note = new TavernNote { Wish = of, Place = place, Count = count == 0 ? of.Least : count, Coins = of.Pays, Until = double.MaxValue, At = at };
        st.Notes.Add(note);
        return note;
    }

    [GpuTest]
    public static void ReadingTheBoard(Renderer2D renderer)
    {
        var art = new ArtLibrary();
        (Hands h, TavernState st) = TavernYouTests.Evening(new Hands(NewGame.Start(1), art), 19.4, 12);
        using var window = new WindowShots(renderer, art, h, Repo.PathOf("build", "shots", "tavern", "board"));
        Tavern tavern = h.Session.Tavern;
        Check.That(st.Notes.Count >= 3, $"Somebody wants something ({st.Notes.Count} notes).");
        h.Player.StandAt(st.X * TS + board.X, st.Y * TS + board.Y + 4);
        h.For(0.6);
        Check.That(tavern.Chosen.Thing == TavernThing.Board, $"Before the board, E would read it (it would use {tavern.Chosen.Thing}).");
        window.Save("01-before-it");
        h.Tap(Keys.E).Frame();
        Check.That(tavern.Reading && h.Interface.Reads, "E reads the board.");
        h.For(1.2);
        window.Save("02-as-it-was-pinned");
        h.Tap(Keys.Escape).Frame();
        Check.That(!tavern.Reading, "Escape turns from it.");

        // Six notes of every kind, one of them from somebody who has gone.
        st.Notes.Clear();
        Plan plan = h.Session.Generation.Plan!;
        Laid far = plan.Landmarks.Everywhere().First(l => l.Kind == plan.Structures.IndexOf("blushgrove"));
        Pinned(st, "berit-mushrooms", 0, 8);
        Pinned(st, "signe-bones", 1, 3);
        Pinned(st, "frode-wool", 2);
        Pinned(st, "ebbe-bells", 3, 1, (far.X, far.Y, far.Width, far.Height));
        Pinned(st, "freja-blooms", 4, 7);
        Pinned(st, "tilde-mossback", 5);
        h.Player.Bag.Add(Items.Mushroom, 6);
        h.Tap(Keys.E).For(1.0);
        Layout layout = h.Layout;
        for (int n = 0; n < Tavern.Places; n++)
        {
            h.ClickAt(layout.NotePapers[n]).Frame().For(0.2);
            Check.Equal(n, h.Interface.NoteChosen, "A click on a note holds it up.");
            window.Save($"0{3 + n}-{st.Notes.First(q => q.Place == n).Wish.Name}");
        }

        // Three at a time.
        foreach (int n in new[] { 0, 1, 3 })
        {
            h.ClickAt(layout.NotePapers[n]).Frame().ClickAt(layout.NoteButton).Frame().Frame();
            Check.That(st.Notes.First(q => q.Place == n).Taken, $"The note at {n} is promised (held up is {h.Interface.NoteChosen}).");
        }
        Check.Equal(3, Tavern.Following(st), "Three are promised.");
        h.ClickAt(layout.NotePapers[2]).Frame().ClickAt(layout.NoteButton).Frame().Frame();
        Check.Equal(3, Tavern.Following(st), "A fourth is too many.");
        h.For(0.3);
        window.Save("09-three-are-enough");
        h.ClickAt(layout.NotePapers[1]).Frame().ClickAt(layout.NoteButton).Frame().Frame();
        Check.Equal(2, Tavern.Following(st), "One can be given up again.");
        h.ClickAt(layout.NoteButton).Frame().Frame();
        h.Tap(Keys.Escape).For(1.2);
        window.Save("10-promised");

        // Two mushrooms more, and to Berit with them.
        h.Player.Bag.Add(Items.Mushroom, 3);
        h.For(0.2);
        TavernNote mushrooms = st.Notes.First(static n => n.Wish.Name == "berit-mushrooms");
        Check.That(tavern.Ready(mushrooms) && tavern.TakenBy(mushrooms) == Folk.Berit, "Nine are enough for eight, and Berit takes them.");
        Guest berit = tavern.Find(Folk.Berit)!;
        h.Player.StandAt(st.X * TS + berit.X, st.Y * TS + berit.Y + 46);
        int coins = h.Player.Bag.CountInSlots(Items.Coin), jugs = h.Player.Bag.CountInSlots(Items.PlumJug);
        TavernYouTests.Meet(h, st, Folk.Berit);
        h.For(1.6);
        window.Save("11-berit");
        TavernYouTests.Say(h, TavernAnswer.Deliver);
        h.For(0.4);
        window.Save("12-paid");
        Check.Equal(coins + mushrooms.Coins, h.Player.Bag.CountInSlots(Items.Coin), "She pays what she wrote.");
        Check.Equal(1, h.Player.Bag.CountInSlots(Items.Mushroom), "And takes eight, no more.");
        Check.That(st.Notes.Count == 5 && st.TieOf(Folk.Berit).Helped == 1, "The note is gone, and she remembers.");
        h.For(1.4).Tap(Keys.Escape).For(1.0);
        window.Save("13-and-a-jug");
        h.For(2);
        Check.Equal(jugs + 1, h.Player.Bag.CountInSlots(Items.PlumJug), "What she gave with it is in the bag.");

        // What was struck down is counted; and Holger takes in what somebody asked for who has gone.
        TavernNote bones = st.Notes.First(static n => n.Wish.Name == "signe-bones");
        for (int k = 0; k < 3; k++)
        {
            Mob slime = h.Session.Mobs.Spawn(Creatures.BoneSlime, h.Player.Body.X + 14, h.Player.Body.Y);
            h.Session.Fighting.Land(slime, new Hit(999, 0, 0, h.Player));
        }
        Check.Equal(3, bones.Done, "Each that falls is counted.");
        st.Stays.RemoveAll(static s => s.Who == Folk.Signe);
        st.People.RemoveAll(static g => g.Who == Folk.Signe);
        Check.That(tavern.TakenBy(bones) == Folk.Holger, "Signe has gone: Holger pays for her.");
        TavernNote bells = st.Notes.First(static n => n.Wish.Name == "ebbe-bells");
        Check.That(!tavern.Ready(bells), "Nobody has seen the bells yet.");
        h.For(0.3);
        window.Save("14-to-holger");
        h.Player.StandAt((st.X + 27.5) * TS, (st.Y + 10.6) * TS);
        TavernYouTests.Meet(h, st, Folk.Holger);
        h.For(1.6);
        window.Save("15-for-signe");
        coins = h.Player.Bag.CountInSlots(Items.Coin);
        TavernYouTests.Say(h, TavernAnswer.Deliver);
        h.For(1.4);
        Check.Equal(coins + bones.Coins, h.Player.Bag.CountInSlots(Items.Coin), "He pays what she left with him.");
        Check.That(tavern.Choices[0].Answer == TavernAnswer.Chat, "And there is nothing more to hand over.");
        h.Tap(Keys.Escape).Frame();

        // A place is seen by going there.
        (double x, double y) = (h.Player.Body.X, h.Player.Body.Y);
        h.Say($"/go {far.X + far.Width / 2} {far.Y + far.Height / 2}").For(1);
        Check.That(tavern.Ready(bells), "Whoever stands there has seen it.");
        window.Save("16-seen");
    }

    [Test]
    public static void SomebodyAlwaysWantsSomething()
    {
        var seen = new Dictionary<string, int>();
        double most = 0;
        for (int seed = 1; seed <= 6; seed++)
        {
            var h = new Hands(NewGame.Start(seed));
            TavernViewTests.Come(h);
            TavernViewTests.Turn(h.Session, 7.5);
            Tavern tavern = h.Session.Tavern;
            tavern.State!.Notes.Clear();
            for (int day = 0; day < 40; day++)
            {
                tavern.State!.PinsIn = 1;
                var watch = Stopwatch.StartNew();
                h.Session.Step();
                most = Math.Max(most, watch.Elapsed.TotalMilliseconds);
                TavernState st = tavern.State!;
                Check.That(st.Notes.Count is >= 3 and <= Tavern.Places, $"There are notes on the board, and room for all of them ({st.Notes.Count} on day {day} of seed {seed}).");
                Check.Equal(st.Notes.Count, st.Notes.Select(static n => n.Wish.Who).Distinct().Count(), "Nobody asks for two things at once.");
                Check.Equal(st.Notes.Count, st.Notes.Select(static n => n.Place).Distinct().Count(), "No two hang at one place.");
                foreach (TavernNote note in st.Notes)
                {
                    seen[note.Wish.Name] = seen.GetValueOrDefault(note.Wish.Name) + 1;
                    Check.That(Folks.Of(note.Wish.Who).Sort != FolkSort.Traveller || Tavern.Bed(st, note.Wish.Who) != null, $"{note.Wish.Who} has asked for something, and is there.");
                    Check.That(note.Count >= note.Wish.Least && note.Count <= note.Wish.Most && note.Coins >= note.Wish.Pays, $"{note.Wish.Name} asks for {note.Count} and pays {note.Coins}.");
                    if (note.Wish.Kind == TavernWishKind.Visit) Check.That(note.At.Wide > 0, $"{note.Wish.Name} says where it is.");
                }
                st.Slept += Calendar.Day;
            }
        }
        string never = string.Join(", ", TavernWishes.All.ToArray().Where(w => !seen.ContainsKey(w.Name)).Select(static w => w.Name));
        Console.WriteLine($"    {seen.Count} of {TavernWishes.All.Length} wishes were pinned up in 240 days ({(never.Length > 0 ? "never: " + never : "all")}); the longest tick with new notes took {most:F1} ms");
        Check.That(seen.Count >= TavernWishes.All.Length - 6, $"Nearly everything there is to ask for is asked for (never: {never}).");
    }

    // What a note says of the world is so (decision 0147); to know it, plots are planned round the tavern: a few at a time, and before anybody asks.
    [Test]
    public static void TheNotesHangAWhileAfterSomebodyComesAndNoTickPlansMuchOfTheWorldForThem()
    {
        for (int seed = 1; seed <= 3; seed++)
        {
            GameSession s = NewGame.Start(seed);
            int kind = s.Generation!.Plan!.Structures.IndexOf("amberhollow");
            Laid laid = s.Generation.Plan.Landmarks.Everywhere().First(l => l.Kind == kind);
            (s.Player.Body.X, s.Player.Body.Y) = ((laid.X + 37.5) * TS, (laid.Y + 32.5) * TS);
            s.Generation.EnsureAround(s.Player.Body.X, s.Player.Body.Y);
            Plots plots = s.Generation.Plan.Plots;
            int waited = 0, most = 0, first = plots.Planned;
            while (s.Tavern.Notes.Count == 0 && waited < 2 * Tavern.PinsAfter)
            {
                int before = plots.Planned;
                s.Step();
                most = Math.Max(most, plots.Planned - before);
                waited++;
            }
            Console.WriteLine($"    seed {seed}: notes after {waited} ticks, {plots.Planned - first} plots planned, {most} in a tick at most");
            Check.That(s.Tavern.Notes.Count > 0 && waited is >= Tavern.PinsAfter and <= Tavern.PinsAfter + 10, $"The notes hang {Tavern.PinsAfter} ticks after somebody has come ({waited}).");
            Check.That(most <= Generation.PlotsPerTick, $"No tick plans more than {Generation.PlotsPerTick} plots ({most}).");
        }
    }
}
