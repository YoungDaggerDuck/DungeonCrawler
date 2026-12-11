// The title menu and the moves between it and a world (Game.Client's Running, Game.Ui's TitleMenu; decision
// 0038), played through Running as the window plays it, with frames of input as plain data and a temporary data
// folder: the game opens on the title unless --seed or --continue says otherwise; New world begins a world of
// the name and the seed typed, saved at once; what will not do is said; leaving a world for the title saves
// it and lets go of it, and Continue opens it again as it was left; Quit closes; the keys and the gamepad work
// it; and its layout fits every window.
using Engine;
using Engine.Input;
using Engine.Platform;
using Engine.Testing;
using Game.Client;
using Game.Saves;
using Game.Ui;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class TitleTests
{
    const int W = 1280, H = 720;

    // Running, driven by frames of plain input, a tick's length each.
    sealed class Driver(Running running)
    {
        readonly InputState input = new();
        (int X, int Y) mouse = (W / 2, H / 2);

        public Running Running => running;

        public Driver Frame(HashSet<Keys>? keys = null, bool left = false, Buttons pad = 0, string typed = "")
        {
            input.Feed(new InputFrame { Keys = keys ?? [], MouseX = mouse.X, MouseY = mouse.Y, LeftButton = left, PadConnected = true, PadButtons = pad, Typed = typed }, 1.0 / 60);
            running.Update(input, 1.0 / 60, W, H);
            return this;
        }

        public Driver Click(Rect at)
        {
            mouse = ((int)at.CenterX, (int)at.CenterY);
            return Frame().Frame(left: true).Frame();
        }

        public Driver Tap(Keys key) => Frame().Frame(keys: [key]).Frame();

        public Driver Press(Buttons button) => Frame().Frame(pad: button).Frame();

        public Driver Type(string text) => Frame(typed: text);

        public Driver For(double seconds)
        {
            for (int i = 0; i < (int)Math.Round(seconds * 60); i++) Frame();
            return this;
        }
    }

    static Driver Start(TempFolder temp, int newSeed = 7, bool cont = false, int? seed = null) =>
        new(new Running(new Options { DataFolder = temp.Folder, Continue = cont, Seed = seed }, new global::Game.Art.ArtLibrary(), W, H, () => newSeed));

    [Test]
    public static void TheGameOpensOnTheTitleUnlessASeedOrContinueSaysOtherwise()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp);
        Check.That(d.Running.OnTitle && d.Running.Front != null, "Without --seed or --continue, the game opens on the title, over its cave.");
        Check.That(!d.Running.Title.CanContinue, "With no world kept, there is nothing to continue.");
        Check.Equal(Spot.TitleButton(1), d.Running.Title.Focus, "So the focus is on New world.");
        d.For(0.5);
        Check.That(!Directory.Exists(Path.Combine(temp.Folder, SavedGame.WorldsFolder)), "Showing the title writes no world.");

        using var seeded = new TempFolder("title");
        Driver s = Start(seeded, seed: 5);
        Check.That(!s.Running.OnTitle && s.Running.Playing!.Saving == null && s.Running.Playing.Session.World.Seed == 5, "With --seed, that seed's world is played at once, never saved.");

        using var going = new TempFolder("title");
        Driver c = Start(going, newSeed: 11, cont: true);
        Check.That(!c.Running.OnTitle && c.Running.Playing!.Saving != null, "With --continue, the world played last goes on at once, or one is begun and saved.");
        Check.Equal(11, c.Running.Playing!.Session.World.Seed, "Here, one begun of a seed of its own.");
        c.Running.Close();
    }

    [Test]
    public static void NewWorldBeginsAWorldOfTheNameAndSeedTyped()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp, newSeed: 99);
        Layout l = d.Running.TitleLayout;
        d.Click(l.TitleButtons[1]);
        TitleMenu menu = d.Running.Title;
        Check.That(menu.NewWorldPage, "New world shows its page.");
        Check.Equal("world-1", menu.Name.Text, "It offers a free name.");
        Check.Equal("99", menu.Seed.Text, "And a seed of its own.");
        Check.That(menu.Typing && menu.Focus == Spot.TitleField(0), "The caret is in the name.");

        // A name of the player's own, and a seed: letters typed into the seed are not taken.
        d.Type(new string(LineEditor.Backspace, 7) + "deep-cave");
        d.Click(l.TitleFields[1]).Type("\b\bx4-2y");
        Check.Equal("deep-cave", menu.Name.Text, "The name typed is the name.");
        Check.Equal("4-2", menu.Seed.Text, "Only digits and a sign go into the seed.");
        d.Type("\b\b\b42").Tap(Keys.Enter);
        Check.That(!d.Running.OnTitle, "Enter in a line begins the world.");
        Check.Equal(42, d.Running.Playing!.Session.World.Seed, "Of the seed typed.");
        var storage = new Storage(temp.Folder);
        Check.That(SavedGame.Exists(storage, "deep-cave"), "Saved at once, under the name typed.");
        Check.Equal("deep-cave", Settings.Peek(storage).LastWorld, "And it is the world played last.");
        d.Running.Close();
    }

    [Test]
    public static void ANameOrASeedThatWillNotDoIsSaidSo()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp);
        Layout l = d.Running.TitleLayout;
        d.Click(l.TitleButtons[1]);
        TitleMenu menu = d.Running.Title;
        d.Click(l.TitleFields[1]).Type(new string(LineEditor.Backspace, 3));
        d.Click(l.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && menu.Problem == "The seed is a whole number.", $"With no seed, nothing is begun, and that is said: {menu.Problem}");
        d.Click(l.TitleFields[1]).Type("12").Click(l.TitleFields[0]).Type(new string(LineEditor.Backspace, 7) + "../up");
        d.Click(l.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && menu.Problem == "A name is letters, numbers and dashes.", $"A name that is no folder's name will not do: {menu.Problem}");

        using (OpenedWorld kept = SavedGame.Begin(new Storage(temp.Folder), 3, "kept")) { }
        d.Click(l.TitleFields[0]).Type(new string(LineEditor.Backspace, 5) + "kept");
        d.Click(l.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && menu.Problem == "There is a world of that name.", $"Nor a name a world has already: {menu.Problem}");
        d.Click(l.NewWorldButtons[1]);
        Check.That(!menu.NewWorldPage && menu.Problem.Length == 0, "Back goes back to the main page.");
    }

    [Test]
    public static void LeavingForTheTitleSavesTheWorldAndContinueOpensItAsItWasLeft()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp);
        d.Click(d.Running.TitleLayout.TitleButtons[1]).Tap(Keys.Enter);
        Playing playing = d.Running.Playing!;
        playing.Session.Orders.Add(global::Game.Sim.Order.Command("/give wood 5"));
        d.For(1);
        Check.Equal(5, playing.Session.Player.Bag.CountOf(global::Game.Content.Items.Wood), "Something was done in the world.");

        // Pause, and leave for the title.
        d.Tap(Keys.Escape);
        Check.That(playing.Interface.Paused, "Escape pauses.");
        int leave = Array.FindIndex(PauseMenu.Choices, c => c.Choice == PauseChoice.LeaveToTitle);
        ulong left = playing.Session.Hash();
        d.Click(playing.Interface.Layout.PauseButtons[leave]);
        Check.That(d.Running.OnTitle, "\"Save, go to title\" leaves the world for the title.");
        Check.That(d.Running.Title.CanContinue && d.Running.Title.Focus == Spot.TitleButton(0), "There is a world to continue now, and the focus is on Continue.");
        var storage = new Storage(temp.Folder);
        using (OpenedWorld again = SavedGame.Open(storage, "world-1", 3))
            Check.Equal(left, again.Session.Hash(), "The world was saved as it was left, and let go: it opens elsewhere.");

        d.Frame().Frame(keys: [Keys.Enter]);
        Check.That(!d.Running.OnTitle, "Enter on Continue goes on with it.");
        Check.Equal(left, d.Running.Playing!.Session.Hash(), "The very world that was left, before a tick of it is played.");
        d.Running.Close();
    }

    [Test]
    public static void QuitClosesAndContinueDoesNothingWithNothingToContinue()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp);
        Layout l = d.Running.TitleLayout;
        d.Click(l.TitleButtons[0]);
        Check.That(d.Running.OnTitle && !d.Running.Title.NewWorldPage, "Continue with nothing to continue does nothing.");
        d.Click(l.TitleButtons[2]);
        Check.That(d.Running.QuitAsked, "Quit asks the window to close.");
    }

    [Test]
    public static void TheKeysAndTheGamepadWorkTheTitle()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp, newSeed: 31);
        TitleMenu menu = d.Running.Title;
        d.Tap(Keys.Down);
        Check.Equal(Spot.TitleButton(2), menu.Focus, "Down moves the focus to Quit.");
        Check.That(menu.FocusShown, "And shows it.");
        d.Tap(Keys.Up).Tap(Keys.Enter);
        Check.That(menu.NewWorldPage, "Up and Enter press New world.");
        d.Press(Buttons.B);
        Check.That(!menu.NewWorldPage, "B goes back.");
        d.Press(Buttons.A);
        Check.That(menu.NewWorldPage, "A presses New world, where the focus is.");
        d.Press(Buttons.DPadDown).Press(Buttons.DPadDown);
        Check.Equal(Spot.NewWorldButton(0), menu.Focus, "The d-pad moves down past the lines to Begin.");
        d.Press(Buttons.A);
        Check.That(!d.Running.OnTitle && d.Running.Playing!.Session.World.Seed == 31, "A begins the world offered.");
        d.Running.Close();
    }

    [Test]
    public static void AWorldThatCannotBeReadIsSaidSo()
    {
        using var temp = new TempFolder("title");
        var storage = new Storage(temp.Folder);
        using (OpenedWorld first = SavedGame.Begin(storage, 3, "broken")) { }
        new Settings { LastWorld = "broken" }.Save(storage, new List<string>());
        string folder = SavedGame.FolderOf(storage, "broken");
        foreach (string file in Directory.GetFiles(folder, "world.json*")) File.WriteAllText(file, "{ not json");
        Driver d = Start(temp, newSeed: 8);
        Check.That(d.Running.Title.CanContinue, "A world is kept, so Continue is offered.");
        d.Tap(Keys.Enter);
        Check.That(!d.Running.OnTitle, "Continue plays.");
        Check.That(d.Running.Playing!.Notices.All.Any(n => n.Contains("could not be read")), $"And the player is told the world could not be read: {string.Join(" ", d.Running.Playing.Notices.All)}");
        d.Running.Close();
    }

    [Test]
    public static void TheTitleFitsEveryWindow()
    {
        foreach ((int w, int h) in new[] { (640, 360), (800, 600), (1024, 768), (1280, 720), (1366, 768), (1600, 900), (1920, 1080), (2560, 1440), (3840, 2160), (720, 1280), (1000, 1000) })
        {
            for (int setting = -Layout.MostSize; setting <= Layout.MostSize; setting++)
            {
                Layout layout = Layout.For(w, h, setting);
                foreach (bool newWorld in new[] { false, true })
                {
                    var parts = layout.TitleParts(newWorld).ToList();
                    foreach ((string name, Rect at, string? inside) in parts)
                    {
                        Check.That(at.X >= 0 && at.Y >= 0 && at.Right <= w && at.Bottom <= h, $"At {w} by {h}, size {setting}, the title's {name} is inside the window.");
                        if (inside != null)
                        {
                            Rect outer = parts.Single(p => p.Name == inside).Rect;
                            Check.That(at.X >= outer.X && at.Y >= outer.Y && at.Right <= outer.Right && at.Bottom <= outer.Bottom, $"At {w} by {h}, the title's {name} is inside its {inside}.");
                        }
                    }
                    for (int i = 0; i < parts.Count; i++)
                        for (int j = i + 1; j < parts.Count; j++)
                            if (parts[i].Inside != parts[j].Name && parts[j].Inside != parts[i].Name)
                                Check.That(!parts[i].Rect.Intersects(parts[j].Rect), $"At {w} by {h}, size {setting}, the title's {parts[i].Name} and {parts[j].Name} do not overlap.");
                    foreach (Spot spot in layout.TitleFocusable(newWorld))
                    {
                        Rect r = layout.TitleRectOf(spot);
                        Check.Equal(spot, layout.TitleAt(r.CenterX, r.CenterY, newWorld), $"At {w} by {h}, a click on the middle of {spot} lands on it.");
                    }
                }
            }
        }
    }
}
