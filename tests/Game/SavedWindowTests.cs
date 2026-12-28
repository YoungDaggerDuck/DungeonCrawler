// The window's side of saving (engine guide §3 flags, §8.9): without --seed the game goes on with the world
// played last in the data folder, or begins one there; it saves every 45 s of play and once more on closing;
// --seed plays a fresh world and writes nothing; the settings are a file of their own; a world that cannot be
// opened now is left as it is, with the settings, and a new one played unsaved; the game started again with
// OpenGL finds its world free, a window that never ran lets go of its world, and a game that cannot start for
// another reason says so without blaming the driver. Played through the code the window plays through
// (App.Open, Playing, Hands), in a data folder of the test's own, and through the game itself.

using System.Diagnostics;
using Engine.Graphics;
using Engine.Platform;
using Engine.Testing;
using Game.Client;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Input.Touch;

namespace Tests.Game;

public static class SavedWindowTests
{
    // A world opened in a test is opened exactly, unless the test says --seed or --stir (TestLuck).
    static Options With(TempFolder temp, params string[] more) => TestLuck.Exactly(temp.Folder, more);

    [Test]
    public static void TheGameGoesOnWithTheWorldPlayedLast()
    {
        using var temp = new TempFolder("window");
        var told = new List<string>();
        (GameSession session, Saving? saving, bool calm) = App.Open(With(temp), TestLuck.Never, told, () => 1);
        Check.That(saving != null && told.Count == 0 && !calm, $"With no world yet, one is begun and saved, with nothing to tell: {string.Join(" | ", told)}");
        var storage = new Storage(temp.Folder);
        Settings settings = Settings.Load(storage, told);
        Check.Equal("world-1", settings.LastWorld, "The settings remember it as the world played last.");

        // Play a little with the keys: walk, dig, set a torch.
        var hands = new Hands(session, saving: saving);
        hands.Down(Keys.D).For(1).Up(Keys.D);
        hands.Tap(Keys.D2).PointAtTile(Num(session.Player.Body.X) + 1, Num(session.Player.Body.Y)).Button().For(0.3).Button(false).For(0.5);
        hands.For(1);
        SaveResult? closed = hands.Playing.Close();
        Check.That(closed is { Done: true }, $"Closing the window saves the world: {closed?.Problem}");
        ulong whenClosed = session.Hash();

        var toldAgain = new List<string>();
        (GameSession again, Saving? savingAgain, _) = App.Open(With(temp), TestLuck.Never, toldAgain, () => 1);
        Check.That(savingAgain != null && toldAgain.Count == 0, $"Started again, the game opens it with nothing to tell: {string.Join(" | ", toldAgain)}");
        Check.Equal(whenClosed, again.Hash(), "And it is the world as it was when the window closed.");
        savingAgain!.Dispose();
        Check.Equal(1, Directory.GetDirectories(storage.PathOf(SavedGame.WorldsFolder)).Length, "No second world was begun.");
    }

    static int Num(double artPixels) => (int)Math.Floor(artPixels / 16);

    [Test]
    public static void TheWorldIsSavedEveryFortyFiveSecondsOfPlay()
    {
        using var temp = new TempFolder("window");
        (GameSession session, Saving? saving, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        var hands = new Hands(session, saving: saving);
        Check.Equal(1, saving!.Done, "A new world is saved as it is begun.");
        hands.For(Saving.Every - 1);
        Check.Equal(1, saving.Done, "Before 45 seconds of play, it is not saved again.");
        // The worker is held while this is asked, never counted on to be slow: let go between the last frame and the question, a quick one
        // had written its save and nobody had yet found it written (it failed so once in a full run, on a busy machine). And what it waits
        // for is put away only at the end: a worker that had just taken hold of it, and was slow, found it gone and wrote nothing (so again).
        using var hold = new ManualResetEventSlim(false);
        saving.HoldWrites = hold;
        try
        {
            hands.For(1.1);
            Check.That(saving.Busy && saving.Done == 1, "Once 45 seconds have been played, a save is begun, on a worker.");
        }
        finally
        {
            saving.HoldWrites = null;
            hold.Set();
        }
        // The test plays far faster than real time: the worker is given the moment real frames would give it.
        while (saving.Busy) Thread.Sleep(1);
        hands.Frame();
        Check.Equal(2, saving.Done, "And the next frame finds it written.");
        Check.That(saving.SinceSave < 3, $"And the count of seconds begins again ({saving.SinceSave:0.0} s).");
        string file = Path.Combine(saving.Folder, SavedGame.WorldFile);
        Check.That(File.ReadAllText(file).Contains($"\"tick\": {session.TickNo - (int)Math.Round(saving.SinceSave / GameSession.Tick)}", StringComparison.Ordinal),
            "What it wrote is the world as it was when that save began.");
        Check.That(hands.Playing.Notices.All.Count == 0, "Saving as it goes says nothing to the player.");
        hands.Playing.Close();
    }

    [Test]
    public static void AFreshSeedIsNeverSaved()
    {
        using var temp = new TempFolder("window");
        var told = new List<string>();
        (GameSession session, Saving? saving, _) = App.Open(With(temp, "--seed", "5"), TestLuck.Never, told, () => 1);
        Check.That(saving == null && session.World.Seed == 5, "--seed plays that seed's world, with nothing to save it.");
        var hands = new Hands(session);
        hands.For(Saving.Every + 2);
        Check.That(hands.Playing.Close() == null, "Closing saves nothing.");
        Check.Equal(0, Directory.GetFileSystemEntries(temp.Folder).Length, "Nothing at all was written in the data folder: no world, no settings.");
    }

    [Test]
    public static void TheSettingsAreAFileOfTheirOwn()
    {
        using var temp = new TempFolder("window");
        var storage = new Storage(temp.Folder);
        var told = new List<string>();
        Settings fresh = Settings.Load(storage, told);
        Check.That(fresh == new Settings() && told.Count == 0, "With no settings file, the settings are as they first were, and nothing is said.");

        new Settings { LastWorld = "world-3", Calm = true }.Save(storage, told);
        Settings read = Settings.Load(storage, told);
        Check.Equal(new Settings { LastWorld = "world-3", Calm = true }, read, "Settings kept are read back.");
        Check.That(File.Exists(storage.PathOf(Settings.FileName)) && told.Count == 0, "They are settings.json in the data folder.");

        File.WriteAllText(storage.PathOf(Settings.FileName), """{ "lastWorld": 4, "calm": true, "aNewerSetting": "x" }""");
        Settings partly = Settings.Load(storage, told);
        Check.Equal(new Settings { LastWorld = "", Calm = true }, partly, "A setting of the wrong kind is as it first was; the rest are read.");

        File.WriteAllText(storage.PathOf(Settings.FileName), "not json");
        File.WriteAllText(storage.PathOf(Settings.FileName) + Storage.Backup, "torn");
        Settings torn = Settings.Load(storage, told);
        Check.That(torn == new Settings() && told.Count == 1 && told[0].Contains("could not be read", StringComparison.Ordinal), $"Settings that cannot be read are as they first were, and the player is told: {string.Join(" | ", told)}");
        var details = new List<string>();
        File.WriteAllText(storage.PathOf(Settings.FileName), "torn again");
        Settings.Load(storage, new List<string>(), details);
        Check.That(details.Count == 1 && details[0].Contains("settings.json could not be read", StringComparison.Ordinal), $"Why is kept for the console: {string.Join(" | ", details)}");
        Check.Equal(3, Directory.GetFiles(temp.Folder, "settings.json*.unreadable-*").Length, "What could not be read was set aside, each time.");

        new Settings { Calm = true }.Save(storage, told);
        (_, Saving? kept, bool calm) = App.Open(With(temp), TestLuck.Never, told, () => 1);
        Check.That(calm, "A calm screen kept in the settings is calm without --calm.");
        kept!.Dispose();
        (_, Saving? asking, bool asked) = App.Open(With(temp, "--calm"), TestLuck.Never, told, () => 1);
        Check.That(asked, "And --calm asks for it whatever the settings say.");
        asking!.Dispose();
        string[] before = Directory.GetFileSystemEntries(temp.Folder, "*", SearchOption.AllDirectories).Order().ToArray();
        (_, Saving? none, bool seeded) = App.Open(With(temp, "--seed", "3"), TestLuck.Never, told, () => 1);
        Check.That(none == null && seeded, "With --seed, the calm kept in the settings is calm too.");
        Check.That(before.SequenceEqual(Directory.GetFileSystemEntries(temp.Folder, "*", SearchOption.AllDirectories).Order()), "And looking at the settings wrote nothing.");
    }

    [Test]
    public static void AWorldThatCouldNotBeReadIsSaidOnScreen()
    {
        using var temp = new TempFolder("window");
        (GameSession first, Saving? saving, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        string file = Path.Combine(saving!.Folder, SavedGame.WorldFile);
        saving.SaveNow();
        saving.Dispose();
        File.WriteAllText(file, "torn");
        File.WriteAllText(file + Storage.Backup, "torn too");

        var told = new List<string>();
        (GameSession session, Saving? again, _) = App.Open(With(temp), TestLuck.Never, told, () => 1);
        Check.That(again != null && again.Folder != saving.Folder, "A new world was begun in a folder of its own.");
        Check.That(told.Count == 1 && told[0].Contains("'world-1' could not be read", StringComparison.Ordinal), $"And the player is told why: {string.Join(" | ", told)}");
        Settings settings = Settings.Load(new Storage(temp.Folder), told);
        Check.Equal("world-2", settings.LastWorld, "The new world is the one gone on with next time.");
        Check.That(first.World.Seed != 0 && session.Player.Bag.CountOf(Items.WoodPick) == 1, "The new world is a new player's.");
        again!.Dispose();
    }

    [Test]
    public static void WithoutItsSettingsTheGameGoesOnWithTheWorldSavedLast()
    {
        using var temp = new TempFolder("window");
        (GameSession first, Saving? saving, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        new Hands(first, saving: saving).Down(Keys.D).For(0.5).Up(Keys.D).Playing.Close();
        ulong closed = first.Hash();
        var storage = new Storage(temp.Folder);

        File.Delete(storage.PathOf(Settings.FileName));
        File.Delete(storage.PathOf(Settings.FileName) + Storage.Backup);
        var told = new List<string>();
        (GameSession again, Saving? reopened, _) = App.Open(With(temp), TestLuck.Never, told, () => 2);
        Check.That(told.Count == 0 && again.Hash() == closed, $"With the settings gone, the game goes on with the world saved last, not a new one: {string.Join(" | ", told)}");
        Check.Equal(1, Directory.GetDirectories(storage.PathOf(SavedGame.WorldsFolder)).Length, "No second world was begun.");
        Check.Equal("world-1", Settings.Load(storage, told).LastWorld, "And the settings remember it again.");
        reopened!.Dispose();

        File.WriteAllText(storage.PathOf(Settings.FileName), "torn");
        File.Delete(storage.PathOf(Settings.FileName) + Storage.Backup);
        var toldTorn = new List<string>();
        (GameSession third, Saving? opened, _) = App.Open(With(temp), TestLuck.Never, toldTorn, () => 3);
        Check.That(third.World.Seed == 1 && toldTorn.Count == 1, $"With the settings unreadable, the same: the world saved last, and the player told of the settings: {string.Join(" | ", toldTorn)}");
        opened!.Dispose();
    }

    [Test]
    public static void AWorldWhoseFolderCannotBeWrittenIsLeftAsItIsAndSaidSo()
    {
        // worlds/ is a file: no world can be begun in the data folder. Nothing is opened, and the title says why.
        using (var blocked = new TempFolder("window"))
        {
            File.WriteAllText(Path.Combine(blocked.Folder, SavedGame.WorldsFolder), "in the way");
            var told = new List<string>();
            var details = new List<string>();
            WorldUnavailableException? refused = Refused(() => App.Open(With(blocked), TestLuck.Never, told, () => 4, details));
            Check.That(refused != null && refused.Message.Contains("cannot be written", StringComparison.Ordinal) && refused.Reason != null,
                $"With nowhere to keep a world, none is opened: a sentence says why, and the file system's words are kept for the console: {refused?.Message}");
            Check.That(!File.Exists(Path.Combine(blocked.Folder, Settings.FileName)), "The settings are left as they were: not there.");
        }

        // A world whose lock cannot be opened (a folder where it should be): the world and the settings are left as
        // they are, and that is said.
        using var temp = new TempFolder("window");
        var storage = new Storage(temp.Folder);
        (_, Saving? saving1, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        saving1!.Dispose();
        string world = Path.Combine(saving1.Folder, SavedGame.WorldFile), lockPath = Path.Combine(saving1.Folder, SavedGame.LockFile);
        string saved = File.ReadAllText(world);
        File.Delete(lockPath);
        Directory.CreateDirectory(lockPath);
        var toldLocked = new List<string>();
        WorldUnavailableException? unheld = Refused(() => App.Open(With(temp), TestLuck.Never, toldLocked, () => 5));
        Check.That(unheld != null && unheld.Message.Contains("'world-1' could not be opened", StringComparison.Ordinal),
            $"A world that cannot be held is not opened, and that is said: {unheld?.Message}");
        Check.That(File.ReadAllText(world) == saved && Directory.GetDirectories(storage.PathOf(SavedGame.WorldsFolder)).Length == 1, "The world is as it was, and no other was begun.");
        Check.Equal("world-1", Settings.Load(storage, new List<string>()).LastWorld, "The settings still go on with it next time.");

        // A lock another user left, which this one may only read, is held all the same: holding needs no more.
        Directory.Delete(lockPath);
        File.WriteAllText(lockPath, "");
        File.SetAttributes(lockPath, FileAttributes.ReadOnly);
        var toldAgain = new List<string>();
        (GameSession again, Saving? opened, _) = App.Open(With(temp), TestLuck.Never, toldAgain, () => 6);
        Check.That(opened != null && again.World.Seed == 1 && toldAgain.Count == 0, $"A lock that may only be read is held, and the world opens: {string.Join(" | ", toldAgain)}");
        opened!.Dispose();
        File.SetAttributes(lockPath, FileAttributes.Normal);
    }

    [Test]
    public static void AWorldFileThatCannotBeReadJustNowBeginsNoOtherWorld()
    {
        using var temp = new TempFolder("window");
        var storage = new Storage(temp.Folder);
        (GameSession first, Saving? saving, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        saving!.Dispose();
        string world = Path.Combine(saving.Folder, SavedGame.WorldFile);
        string saved = File.ReadAllText(world);

        // Another program holds world.json as the game starts (a scanner, a backup), longer than the game tries.
        var told = new List<string>();
        var details = new List<string>();
        WorldUnavailableException? refused;
        using (new FileStream(world, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            refused = Refused(() => App.Open(With(temp), TestLuck.Never, told, () => 7, details));
        Check.That(refused != null && refused.Message.Contains("could not be read just now", StringComparison.Ordinal) && refused.Reason != null,
            $"The world is not opened, and none is begun in its place: a sentence says why, and the console has the file system's words: {refused?.Message}");
        Check.That(File.ReadAllText(world) == saved && Directory.GetFiles(saving.Folder, "*" + Storage.SetAsideMark + "*").Length == 0,
            "Its files are as they were: nothing was set aside, nothing written.");
        Check.That(Directory.GetDirectories(storage.PathOf(SavedGame.WorldsFolder)).Length == 1 && Settings.Load(storage, new List<string>()).LastWorld == "world-1",
            "No other world was begun, and the settings still go on with this one.");

        var toldAgain = new List<string>();
        (GameSession again, Saving? reopened, _) = App.Open(With(temp), TestLuck.Never, toldAgain, () => 8);
        Check.That(reopened != null && again.Hash() == first.Hash() && toldAgain.Count == 0, $"Once it can be read, the world is gone on with as it was: {string.Join(" | ", toldAgain)}");
        reopened!.Dispose();
    }

    // What App.Open threw when it could not open a world now; nothing if it opened one (which is let go at once).
    static WorldUnavailableException? Refused(Func<(GameSession, Saving?, bool)> open)
    {
        try
        {
            (_, Saving? saving, _) = open();
            saving?.Dispose();
            return null;
        }
        catch (WorldUnavailableException e)
        {
            return e;
        }
    }

    // The game itself, run as a player runs it from the folder it was built in (or a copy of it), with a data
    // folder and a driver asked for, with no sound device but SDL's dummy (or the sound driver asked for); what
    // it wrote to the console, and how it ended. Two minutes at most. SoundDeviceTests runs it too.
    internal static (bool Ended, int ExitCode, string Said) RunGame(string folder, string data, string driver, params string[] more) =>
        RunGameWithSound(folder, data, driver, "dummy", more);

    internal static (bool Ended, int ExitCode, string Said) RunGameWithSound(string folder, string data, string driver, string audioDriver, params string[] more)
    {
        string game = Path.Combine(folder, OperatingSystem.IsWindows() ? "sandbox.exe" : "sandbox");
        Check.That(File.Exists(game), $"The game is built: {game}");
        var start = new ProcessStartInfo(game) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true };
        // Exactly, unless the test says --seed or --stir: the game run by a test plays the same every run.
        foreach (string arg in (string[])["--data", data, .. TestLuck.Exactly(more)]) start.ArgumentList.Add(arg);
        start.Environment["FNA3D_FORCE_DRIVER"] = driver;
        start.Environment["SDL_AUDIO_DRIVER"] = audioDriver;
        using Process run = Process.Start(start)!;
        Task<string> output = run.StandardOutput.ReadToEndAsync(), errors = run.StandardError.ReadToEndAsync();
        bool ended = run.WaitForExit(120_000);
        if (!ended) run.Kill(entireProcessTree: true);
        run.WaitForExit();
        return (ended, run.ExitCode, output.Result + errors.Result);
    }

    internal static readonly string Built = Repo.PathOf("build", "bin", "Game.Client", "release");

    [GpuTest]
    public static void AGameStartedAgainWithOpenGlOpensItsWorldAndSavesIt(Renderer2D renderer)
    {
        // The game itself, started as a player starts it, on a machine where no graphics driver starts: here a
        // driver of a name no build has is asked for. It starts again with OpenGL (engine guide §3), and that run
        // must find the world free: it opens it, draws it and saves it as it closes.
        _ = renderer;
        using var temp = new TempFolder("window");
        (_, Saving? saving, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        saving!.Dispose();
        string world = Path.Combine(saving.Folder, SavedGame.WorldFile);
        int savedAs = WorldJson.Read(File.ReadAllBytes(world)).Save;

        (bool ended, int exit, string said) = RunGame(Built, temp.Folder, "NoSuchDriver", "--continue", "--shot", temp.PathOf("shot.png"), "--frames", "3", "--calm");
        Check.That(ended && exit == 0, $"It ended well (exit code {exit}): {said}");
        Check.That(said.Contains("Trying once more with OpenGL", StringComparison.Ordinal), $"It started again with OpenGL: {said}");
        // Every notice reaches the console, so this would be seen if the run started again found the world held.
        Check.That(!said.Contains("open in another window", StringComparison.Ordinal), $"The run started again did not find the world held by the first: {said}");
        Check.Equal(savedAs + 1, WorldJson.Read(File.ReadAllBytes(world)).Save, "It opened the world, not a new one, and saved it as it closed.");
        Check.That(File.Exists(temp.PathOf("shot.png")) && Directory.GetDirectories(Path.Combine(temp.Folder, SavedGame.WorldsFolder)).Length == 1,
            "It drew the world, and began no other.");

        // And a window that finds its world held says so on the console as well as on the screen.
        using (var held = new FileStream(Path.Combine(saving.Folder, SavedGame.LockFile), FileMode.Open, FileAccess.Read, FileShare.None))
        {
            (bool heldEnded, int heldExit, string heldSaid) = RunGame(Built, temp.Folder, "OpenGL", "--continue", "--shot", temp.PathOf("held.png"), "--frames", "1", "--calm");
            Check.That(heldEnded && heldExit == 0 && heldSaid.Contains("open in another window", StringComparison.Ordinal),
                $"With the world held, the game plays one unsaved and says so on the console: {heldSaid}");
        }
    }

    [GpuTest]
    public static void AGameThatCannotStartForAnotherReasonSaysSoAndBlamesNoDriver(Renderer2D renderer)
    {
        // A copy of the game without its font: its first frame fails after the world is opened. That is not the
        // graphics driver's doing, so the game says what failed, does not start again with OpenGL, and leaves the
        // world as it was saved.
        _ = renderer;
        using var temp = new TempFolder("window");
        string copy = temp.PathOf("game"), data = temp.PathOf("data");
        foreach (string file in Directory.GetFiles(Built, "*", SearchOption.AllDirectories))
        {
            string to = Path.Combine(copy, Path.GetRelativePath(Built, file));
            Directory.CreateDirectory(Path.GetDirectoryName(to)!);
            File.Copy(file, to);
        }
        File.Delete(Path.Combine(copy, "fonts", "Tiny5.ttf"));
        (_, Saving? saving, _) = App.Open(TestLuck.Exactly(data), TestLuck.Never, new List<string>(), () => 1);
        saving!.Dispose();
        string world = Path.Combine(saving.Folder, SavedGame.WorldFile), saved = File.ReadAllText(world);

        (bool ended, int exit, string said) = RunGame(copy, data, "OpenGL", "--shot", temp.PathOf("shot.png"), "--frames", "3");
        Check.That(ended && exit == 1, $"It ends at once, and says it failed (exit code {exit}): {said}");
        Check.That(said.Contains("The game could not start", StringComparison.Ordinal) && said.Contains("Tiny5.ttf", StringComparison.Ordinal),
            $"It says what failed: the font it could not find. {said}");
        Check.That(!said.Contains("graphics driver", StringComparison.Ordinal) && !said.Contains("Trying once more", StringComparison.Ordinal),
            $"And does not blame the graphics driver, nor start again: {said}");
        Check.That(File.ReadAllText(world) == saved && !File.Exists(temp.PathOf("shot.png")), "The world is as it was saved: a game that never drew a frame saves nothing.");

        // Asked for the overview, it says it is the font it cannot read, not the picture it cannot save.
        (ended, exit, said) = RunGame(copy, data, "OpenGL", "--overview", temp.PathOf("map.png"));
        Check.That(ended && exit == 1 && !File.Exists(temp.PathOf("map.png")), $"Without its font the overview fails (exit code {exit}): {said}");
        Check.That(said.Contains("needs the game's font", StringComparison.Ordinal) && said.Contains("Tiny5.ttf", StringComparison.Ordinal) && !said.Contains("could not be saved", StringComparison.Ordinal),
            $"And says which file it could not read: {said}");
    }

    [GpuTest]
    public static void AWindowClosedWithoutHavingRunLetsGoOfItsWorld(Renderer2D renderer)
    {
        // A window whose first frame never comes (its driver fails once the world is opened) is disposed without
        // having run: it lets go of its world, unsaved, so that the game started again can open it.
        _ = renderer;
        using var temp = new TempFolder("window");
        (_, Saving? saving, _) = App.Open(With(temp), TestLuck.Never, new List<string>(), () => 1);
        saving!.Dispose();
        string world = Path.Combine(saving.Folder, SavedGame.WorldFile), saved = File.ReadAllText(world);

        // A second window, made beside the tests' own and never run. FNA points its input at the newest window;
        // the tests' is put back afterwards.
        IntPtr mouse = Mouse.WindowHandle, touch = TouchPanel.WindowHandle, text = TextInputEXT.WindowHandle;
        try
        {
            var app = new App(With(temp));
            app.Dispose();
        }
        finally
        {
            (Mouse.WindowHandle, TouchPanel.WindowHandle, TextInputEXT.WindowHandle) = (mouse, touch, text);
        }
        using OpenedWorld again = SavedGame.Open(new Storage(temp.Folder), "world-1", 2);
        Check.Equal("world-1", again.Name, "The world the window had opened can be opened again at once: it was let go of.");
        Check.Equal(saved, File.ReadAllText(world), "And it was not saved: a window that never ran has nothing to save.");
    }

    [Test]
    public static void NoticesKeepTheLastHundred()
    {
        var notices = new Notices();
        for (int i = 0; i < 150; i++) notices.Add($"notice {i}");
        Check.Equal(Notices.Kept, notices.All.Count, "Only the last hundred notices are kept.");
        Check.Equal("notice 149", notices.All[^1], "The newest among them.");
        Check.Equal(Notices.AtOnce, notices.Count, "And a few show at once.");
    }
}
