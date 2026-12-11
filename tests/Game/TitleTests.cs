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

        /// <summary>What a paste finds on the clipboard.</summary>
        public string Clipboard { get; set; } = "";

        public Driver Frame(HashSet<Keys>? keys = null, bool left = false, Buttons pad = 0, string typed = "")
        {
            input.Feed(new InputFrame { Keys = keys ?? [], MouseX = mouse.X, MouseY = mouse.Y, LeftButton = left, PadConnected = true, PadButtons = pad, Typed = typed }, 1.0 / 60);
            running.Update(input, 1.0 / 60, W, H, () => Clipboard);
            return this;
        }

        /// <summary>The left button pressed over a place and held there for some frames, then let go.</summary>
        public Driver HoldOn(Rect at, int frames)
        {
            mouse = ((int)at.CenterX, (int)at.CenterY);
            Frame();
            for (int i = 0; i < frames; i++) Frame(left: true);
            return Frame();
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
        Check.Equal("up", menu.Name.Text, "Only letters, digits and dashes go into a name: nothing that makes a path.");
        d.Type(new string(LineEditor.Backspace, 2));
        d.Click(l.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && menu.Problem == "A world needs a name.", $"With no name, nothing is begun, and that is said: {menu.Problem}");
        d.Click(l.TitleFields[0]).Type("con");
        d.Click(l.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && menu.Problem == "Windows keeps that name for a device.", $"Nor a name Windows keeps: {menu.Problem}");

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
    public static void AButtonHeldFromTheTitleNeverReachesTheWorld()
    {
        using var temp = new TempFolder("title");
        var storage = new Storage(temp.Folder);
        // A world kept with earth in the hand: the press that continues it must not set any down.
        using (OpenedWorld kept = SavedGame.Begin(storage, 1, "kept"))
        {
            kept.Session.Player.Bag.Put(kept.Session.Player.Slot, new global::Game.Sim.ItemStack(global::Game.Content.Items.Earth, 10));
            Check.That(kept.Saving!.SaveNow().Done, "The world is saved with earth in the hand.");
        }
        new Settings { LastWorld = "kept" }.Save(storage, new List<string>());
        Driver d = Start(temp);
        d.HoldOn(d.Running.TitleLayout.TitleButtons[0], 6);
        Playing playing = d.Running.Playing!;
        Check.That(!d.Running.OnTitle, "The press on Continue goes on with the world.");
        d.For(0.5);
        Check.Equal(10, playing.Session.Player.Bag.CountOf(global::Game.Content.Items.Earth), "The button held from Continue sets no earth down in the world, though earth is in the hand.");
        d.Running.Close();
    }

    [Test]
    public static void ASeedLeftForTheTitleIsNotPlayedAgain()
    {
        using var temp = new TempFolder("title");
        var storage = new Storage(temp.Folder);
        using (OpenedWorld kept = SavedGame.Begin(storage, 3, "kept")) { }
        new Settings { LastWorld = "kept" }.Save(storage, new List<string>());
        Driver d = Start(temp, seed: 5);
        Check.That(!d.Running.OnTitle && d.Running.Playing!.Saving == null && d.Running.Playing.Session.World.Seed == 5, "--seed 5 plays that seed at once, never saved.");
        d.Tap(Keys.Escape);
        int leave = Array.FindIndex(PauseMenu.Choices, c => c.Choice == PauseChoice.LeaveToTitle);
        d.Click(d.Running.Playing!.Interface.Layout.PauseButtons[leave]);
        Check.That(d.Running.OnTitle && d.Running.Options.Seed == null, "Left for the title, the seed on the command line is done with.");
        d.Click(d.Running.TitleLayout.TitleButtons[0]);
        Check.That(!d.Running.OnTitle && d.Running.Playing!.Saving != null && d.Running.Playing.Session.World.Seed == 3,
            "Continue then goes on with the world played last, saved, and not the seed's again.");
        d.Running.Close();
    }

    [Test]
    public static void AWorldOpenElsewhereKeepsTheTitleAndIsSaidSo()
    {
        using var temp = new TempFolder("title");
        var storage = new Storage(temp.Folder);
        using (OpenedWorld kept = SavedGame.Begin(storage, 3, "kept")) { }
        new Settings { LastWorld = "kept" }.Save(storage, new List<string>());
        string[] before;
        using (OpenedWorld elsewhere = SavedGame.Open(storage, "kept", 9))
        {
            before = Directory.GetFiles(temp.Folder, "*", SearchOption.AllDirectories).Order().ToArray();
            Driver d = Start(temp, newSeed: 6);
            d.Click(d.Running.TitleLayout.TitleButtons[0]);
            Check.That(d.Running.OnTitle, "Continue on a world another window has open stays on the title.");
            Check.That(d.Running.Notices.All.Any(n => n.Contains("open in another window", StringComparison.Ordinal)), $"And says why: {string.Join(" | ", d.Running.Notices.All)}");
            Check.That(d.Running.Details.Any(n => n.Contains("open in another window", StringComparison.Ordinal)), "The console is told too.");

            // Started with --continue, the title is shown instead, and says the same.
            Driver started = Start(temp, newSeed: 6, cont: true);
            Check.That(started.Running.OnTitle && started.Running.Front != null, "--continue on a world open elsewhere shows the title.");
            Check.That(started.Running.Notices.All.Any(n => n.Contains("open in another window", StringComparison.Ordinal)), "And says why there.");
        }
        Check.That(before.SequenceEqual(Directory.GetFiles(temp.Folder, "*", SearchOption.AllDirectories).Order()), "Nothing was written: no world begun, the settings as they were.");
    }

    [Test]
    public static void ANewWorldsNameIsLettersDigitsAndDashesInAFolderOfItsOwn()
    {
        foreach (string name in new[] { "deep-cave", "W-2", "a", new string('x', 64) })
            Check.That(SavedGame.IsNewName(name), $"'{name}' will do for a new world.");
        foreach (string name in new[] { "", "my world", "w\u00f6rld", "x*y", "CON", "nul", "LPT1", "com9", "a.", ".hidden", "a/b", new string('x', 65) })
            Check.That(!SavedGame.IsNewName(name), $"'{name}' will not do for a new world.");

        using var temp = new TempFolder("title");
        var storage = new Storage(temp.Folder);
        // A folder whose world.json was set aside is still taken: no new world is begun into it.
        string orphan = SavedGame.FolderOf(storage, "orphan");
        Directory.CreateDirectory(Path.Combine(orphan, "regions"));
        File.WriteAllText(Path.Combine(orphan, "regions", "r.0.0.bin"), "kept");
        Driver d = Start(temp);
        d.Click(d.Running.TitleLayout.TitleButtons[1]);
        Check.That(d.Running.Title.NewWorldPage, "New world opens its page.");
        d.Click(d.Running.TitleLayout.TitleFields[0]).Type(new string(LineEditor.Backspace, 20) + "orphan");
        Check.Equal("orphan", d.Running.Title.Name.Text, "The name typed is the name.");
        d.Click(d.Running.TitleLayout.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && d.Running.Title.Problem == "There is a world of that name.", $"A folder that is there is taken, whatever it holds: {d.Running.Title.Problem}");
        Check.Equal("kept", File.ReadAllText(Path.Combine(orphan, "regions", "r.0.0.bin")), "And nothing in it was touched.");
        bool refused = false;
        try
        {
            SavedGame.Begin(storage, 1, "orphan").Dispose();
        }
        catch (WorldUnavailableException)
        {
            refused = true;
        }
        Check.That(refused, "SavedGame itself never begins a world in a folder that is there.");
    }

    [Test]
    public static void ADataFolderThatCannotBeWrittenIsSaidOnTheTitle()
    {
        using var temp = new TempFolder("title");
        File.WriteAllText(Path.Combine(temp.Folder, SavedGame.WorldsFolder), "in the way");
        Driver d = Start(temp);
        d.Click(d.Running.TitleLayout.TitleButtons[1]).Click(d.Running.TitleLayout.NewWorldButtons[0]);
        Check.That(d.Running.OnTitle && d.Running.Title.Problem == "The world could not be made.", $"Begin with nowhere to keep a world says so, and the game goes on: {d.Running.Title.Problem}");
        Check.That(d.Running.Details.Any(n => n.Contains("could not be begun", StringComparison.Ordinal)), "The console is told why in full.");
        d.Click(d.Running.TitleLayout.NewWorldButtons[1]);
        Check.That(d.Running.OnTitle && !d.Running.Title.NewWorldPage, "Back goes back to the title, and the game is still there.");
    }

    [Test]
    public static void WorldsThatCannotBeLookedAtLeaveTheTitleShown()
    {
        // The worlds cannot be listed: the title shows all the same, offers Continue, and the console says why.
        using var temp = new TempFolder("title");
        var d = new Driver(new Running(new Options { DataFolder = temp.Folder }, new global::Game.Art.ArtLibrary(), W, H, () => 7,
            _ => throw new WorldUnavailableException("", "The worlds in the data folder could not be looked at just now.", "refused")));
        Check.That(d.Running.OnTitle && d.Running.Front != null, "The title shows though the worlds cannot be looked at.");
        Check.That(d.Running.Title.CanContinue, "Continue is offered all the same: it says why if it fails.");
        Check.That(d.Running.Details.Any(n => n.Contains("could not be looked at", StringComparison.Ordinal)), "The console is told why.");

        // And where the system refuses to list the folder of worlds for real (not for an administrator, who is never
        // refused, nor on Windows, whose permissions are not set this way), the same.
        if (OperatingSystem.IsWindows() || Environment.IsPrivilegedProcess) return;
        using var refusing = new TempFolder("title");
        string worlds = Path.Combine(refusing.Folder, SavedGame.WorldsFolder);
        Directory.CreateDirectory(Path.Combine(worlds, "w"));
        File.SetUnixFileMode(worlds, UnixFileMode.None);
        try
        {
            Driver refused = Start(refusing);
            Check.That(refused.Running.OnTitle && refused.Running.Title.CanContinue, "With the folder of worlds unlistable, the title shows and offers Continue.");
        }
        finally
        {
            File.SetUnixFileMode(worlds, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }
    }

    [Test]
    public static void ASavedWorldIsPlayedAtTheSizeTheSettingsKeep()
    {
        using var temp = new TempFolder("title");
        var storage = new Storage(temp.Folder);
        var told = new List<string>();
        (Settings.Load(storage, told) with { InterfaceSize = -1 }).Save(storage, told);
        Driver d = Start(temp, seed: 5);
        Check.Equal(0, d.Running.Playing!.Interface.SizeSetting, "A world of --seed is played at the plain size, its own settings kept nowhere.");
        d.Tap(Keys.Escape);
        int leave = Array.FindIndex(PauseMenu.Choices, c => c.Choice == PauseChoice.LeaveToTitle);
        d.Click(d.Running.Playing!.Interface.Layout.PauseButtons[leave]);
        Check.That(d.Running.OnTitle && d.Running.SizeSetting == -1, $"Left for the title, the title is drawn at the size the settings keep ({d.Running.SizeSetting}).");
        d.Click(d.Running.TitleLayout.TitleButtons[1]).Click(d.Running.TitleLayout.NewWorldButtons[0]);
        Check.That(d.Running.Playing != null && d.Running.Playing.Interface.SizeSetting == -1,
            $"A new world, saved, is played at the size the settings keep ({d.Running.Playing?.Interface.SizeSetting}).");
        d.Running.Close();
    }

    [Test]
    public static void APasteIntoTheSeedKeepsOnlyWhatASeedHolds()
    {
        using var temp = new TempFolder("title");
        Driver d = Start(temp);
        d.Click(d.Running.TitleLayout.TitleButtons[1]);
        d.Click(d.Running.TitleLayout.TitleFields[1]).Type(new string(LineEditor.Backspace, 20));
        d.Clipboard = "12ab-3 4";
        d.Type(LineEditor.Paste.ToString());
        Check.Equal("12-34", d.Running.Title.Seed.Text, "A paste into the seed keeps its digits and its sign only.");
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
