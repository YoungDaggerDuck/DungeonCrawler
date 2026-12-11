// The window's side of saving (engine guide §3 flags, §8.9): without --seed the game goes on with the world
// played last in the data folder, or begins one there; it saves every 45 s of play and once more on closing;
// --seed plays a fresh world and writes nothing; the settings are a file of their own. Played through the
// code the window plays through (App.Open, Playing, Hands), in a data folder of the test's own.

using Engine.Platform;
using Engine.Testing;
using Game.Client;
using Game.Content;
using Game.Saves;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class SavedWindowTests
{
    static Options With(TempFolder temp, params string[] more) => Options.Parse(["--data", temp.Folder, .. more]);

    [Test]
    public static void TheGameGoesOnWithTheWorldPlayedLast()
    {
        using var temp = new TempFolder("window");
        var told = new List<string>();
        (GameSession session, Saving? saving, bool calm) = App.Open(With(temp), told, () => 1);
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
        (GameSession again, Saving? savingAgain, _) = App.Open(With(temp), toldAgain, () => 1);
        Check.That(savingAgain != null && toldAgain.Count == 0, $"Started again, the game opens it with nothing to tell: {string.Join(" | ", toldAgain)}");
        Check.Equal(whenClosed, again.Hash(), "And it is the world as it was when the window closed.");
        Check.Equal(1, Directory.GetDirectories(storage.PathOf(SavedGame.WorldsFolder)).Length, "No second world was begun.");
    }

    static int Num(double artPixels) => (int)Math.Floor(artPixels / 16);

    [Test]
    public static void TheWorldIsSavedEveryFortyFiveSecondsOfPlay()
    {
        using var temp = new TempFolder("window");
        (GameSession session, Saving? saving, _) = App.Open(With(temp), new List<string>(), () => 1);
        var hands = new Hands(session, saving: saving);
        Check.Equal(1, saving!.Done, "A new world is saved as it is begun.");
        hands.For(Saving.Every - 1);
        Check.Equal(1, saving.Done, "Before 45 seconds of play, it is not saved again.");
        hands.For(1.1);
        Check.That(saving.Busy || saving.Done == 2, "Once 45 seconds have been played, a save is begun, on a worker.");
        // The test plays far faster than real time: the worker is given the moment real frames would give it.
        while (saving.Busy) Thread.Sleep(1);
        hands.Frame();
        Check.Equal(2, saving.Done, "And the next frame finds it written.");
        Check.That(saving.SinceSave < 3, $"And the count of seconds begins again ({saving.SinceSave:0.0} s).");
        string file = Path.Combine(saving.Folder, SavedGame.WorldFile);
        Check.That(File.ReadAllText(file).Contains($"\"tick\": {session.TickNo - (int)Math.Round(saving.SinceSave / GameSession.Tick)}", StringComparison.Ordinal),
            "What it wrote is the world as it was when that save began.");
        Check.That(hands.Playing.Notices.All.Count == 0, "Saving as it goes says nothing to the player.");
    }

    [Test]
    public static void AFreshSeedIsNeverSaved()
    {
        using var temp = new TempFolder("window");
        var told = new List<string>();
        (GameSession session, Saving? saving, _) = App.Open(With(temp, "--seed", "5"), told, () => 1);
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
        (_, _, bool calm) = App.Open(With(temp), told, () => 1);
        Check.That(calm, "A calm screen kept in the settings is calm without --calm.");
        (_, _, bool asked) = App.Open(With(temp, "--calm"), told, () => 1);
        Check.That(asked, "And --calm asks for it whatever the settings say.");
    }

    [Test]
    public static void AWorldThatCouldNotBeReadIsSaidOnScreen()
    {
        using var temp = new TempFolder("window");
        (GameSession first, Saving? saving, _) = App.Open(With(temp), new List<string>(), () => 1);
        string file = Path.Combine(saving!.Folder, SavedGame.WorldFile);
        saving.SaveNow();
        File.WriteAllText(file, "torn");
        File.WriteAllText(file + Storage.Backup, "torn too");

        var told = new List<string>();
        (GameSession session, Saving? again, _) = App.Open(With(temp), told, () => 1);
        Check.That(again != null && again.Folder != saving.Folder, "A new world was begun in a folder of its own.");
        Check.That(told.Count == 1 && told[0].Contains("'world-1' could not be read", StringComparison.Ordinal), $"And the player is told why: {string.Join(" | ", told)}");
        Settings settings = Settings.Load(new Storage(temp.Folder), told);
        Check.Equal("world-2", settings.LastWorld, "The new world is the one gone on with next time.");
        Check.That(first.World.Seed != 0 && session.Player.Hotbar.CountOf(Items.WoodPick) == 1, "The new world is a new player's.");
    }
}
