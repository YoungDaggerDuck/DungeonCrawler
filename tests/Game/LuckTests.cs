// Fresh luck on opening (decision 0064): a world opened, or begun, from the window has a stir from the operating
// system mixed into the session's chance, and only that: never its layout. The stir is added to luck.txt before the
// first tick, kept in world.json's stirs from the next save, and said on the console, so that a session can be played
// again with --stir n. --exact, and every opening a test makes through SavedGame or NewGame unless it gives a stir,
// opens a world exactly as it was saved.

using Engine;
using Engine.Platform;
using Engine.Testing;
using Game.Client;
using Game.Gen;
using Game.Saves;
using Game.Sim;
using Game.Ui;
using Game.Worlds;
using Microsoft.Xna.Framework.Input;

namespace Tests.Game;

public static class LuckTests
{
    // A world begun, played a little by the saving tests' script, and saved: its random state as saved.
    static uint Saved(Storage storage, string name = "w")
    {
        OpenedWorld first = SavedGame.Begin(storage, 1, name);
        for (int tick = 0; tick < 300; tick++)
        {
            SavingTests.Script(first.Session, tick);
            first.Session.Step();
        }
        // A quiet moment: nothing in flight, no tile struck.
        while (first.Session.Flight.All.Count > 0 || first.Session.Digging.Count > 0)
        {
            first.Session.Input = default;
            first.Session.Step();
        }
        uint state = first.Session.Random.State;
        Check.That(first.Saving.SaveNow().Done, "The world is saved.");
        first.Dispose();
        return state;
    }

    static string[] LuckLines(Storage storage, string name = "w")
    {
        string path = Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.LuckFile);
        return File.Exists(path) ? File.ReadAllLines(path) : [];
    }

    static SavedWorld Read(Storage storage, string name = "w") =>
        WorldJson.Read(File.ReadAllBytes(Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.WorldFile)));

    [Test]
    public static void OpeningASaveStirsFreshLuckAndNotTheWorld()
    {
        using var temp = new TempFolder("luck");
        var storage = new Storage(temp.Folder);
        uint saved = Saved(storage);
        var states = new List<uint>();
        var worlds = new List<ulong>();
        foreach (uint stir in new uint[] { 1, 2 })
        {
            using OpenedWorld opened = SavedGame.Open(storage, "w", 2, stir: stir);
            GameSession s = opened.Session;
            states.Add(s.Random.State);
            Check.Equal(Luck.Stirred(saved, stir), s.Random.State, $"Opened with a stir of {stir}, the chance is the saved state stirred with it.");
            var atOpening = s.World.Chunks.Select(c => (c.Cx, c.Cy)).ToHashSet();
            worlds.Add(s.World.Hash());
            // Far to the west: every chunk made afterwards is what the plan makes, whatever the luck. (To the east is a temple, whose moss moves as soon as anybody is near: decision 0121.)
            s.Player.StandAt(-12 * Chunk.Size * World.TS, 8);
            s.Step();
            while (s.Generation.Waiting > 0) s.Step();
            var fresh = new Plan(1);
            int made = 0;
            foreach (Chunk chunk in s.World.Chunks)
            {
                if (atOpening.Contains((chunk.Cx, chunk.Cy))) continue;
                // (A clearing with a camp in it has what whoever sits there has put up as they came: decisions 0216 and 0258.)
                if (s.Camps.All.Any(c => c.X < (chunk.Cx + 1) * Chunk.Size && c.X + c.Layout.Wide > chunk.Cx * Chunk.Size && c.Y < (chunk.Cy + 1) * Chunk.Size && c.Y + c.Layout.High > chunk.Cy * Chunk.Size)) continue;
                made++;
                Chunk expected = ChunkGen.Make(fresh, chunk.Cx, chunk.Cy);
                Check.Equal(expected.Hash(), chunk.Hash(), $"Opened with a stir of {stir}, chunk ({chunk.Cx}, {chunk.Cy}) is what the seed makes.");
            }
            Check.That(made > 20, $"Chunks were made after the opening ({made}).");
            Check.Equal(1, s.Generation.Plan!.Seed, "The plan is the seed's.");
        }
        Check.That(states[0] != states[1] && states[0] != saved && states[1] != saved, "Two stirs give two states, each other than the saved one.");
        Check.Equal(worlds[0], worlds[1], "And the same world: the stir moves chance alone.");
    }

    [Test]
    public static void TheStirIsKeptInTheSaveAndTheLog()
    {
        using var temp = new TempFolder("luck");
        var storage = new Storage(temp.Folder);
        Saved(storage);
        SavedWorld before = Read(storage);
        using (OpenedWorld opened = SavedGame.Open(storage, "w", 2, stir: 5))
        {
            string[] lines = LuckLines(storage);
            Check.That(lines.Length == 1 && lines[0].StartsWith($"save {before.Save}, tick {before.Tick}, stir 5, ", StringComparison.Ordinal),
                $"Before the first tick, luck.txt holds the opening's save, tick and stir: {string.Join(" | ", lines)}");
            string said = $"Luck was stirred with 5 at tick {before.Tick} (opening save {before.Save}); --stir 5 opens it so again.";
            Check.That(opened.Details.Contains(said), $"The console is told: {said}");
            opened.Session.Step();
            Check.That(opened.Saving.SaveNow().Done, "It is saved.");
            Check.Equal(new Stir(before.Save, before.Tick, 5), Read(storage).Stirs[^1], "The next save keeps the stir in world.json.");
        }
        using (OpenedWorld again = SavedGame.Open(storage, "w", 2, stir: 6))
        {
            again.Saving.SaveNow();
            SavedWorld read = Read(storage);
            Check.Equal(2, read.Stirs.Count, "Each opening's stir is kept, the newest last.");
            Check.Equal(6u, read.Stirs[^1].Value, "The newest is the last opening's.");
            Check.Equal(2, LuckLines(storage).Length, "And luck.txt has a line for each.");
        }

        // A world of another version is not opened, and nothing is written to it: no line in luck.txt.
        string world = Path.Combine(SavedGame.FolderOf(storage, "w"), SavedGame.WorldFile);
        File.WriteAllText(world, File.ReadAllText(world).Replace($"\"begunWith\": {Plan.GenVersion}", "\"begunWith\": 39", StringComparison.Ordinal));
        Check.Throws<WorldUnavailableException>(() => SavedGame.Open(storage, "w", 2, stir: 9), "A world of an earlier version is refused.");
        Check.Equal(2, LuckLines(storage).Length, "And its luck.txt is as it was.");

        // A new world begun with a stir is stirred from its first tick, kept as save 0's opening.
        using (OpenedWorld begun = SavedGame.Begin(storage, 4, "v", stir: 8))
        {
            Check.Equal(Luck.Stirred(unchecked((uint)Hash.Mix(4, Parts.Session)), 8), begun.Session.Random.State, "A world begun with a stir is stirred.");
            Check.Equal(new Stir(0, 0, 8), Read(storage, "v").Stirs.Single(), "Its first save keeps it, as save 0's opening at tick 0.");
            Check.That(LuckLines(storage, "v").Single().StartsWith("save 0, tick 0, stir 8, ", StringComparison.Ordinal), "And luck.txt has it.");
        }
    }

    [Test]
    public static void AGivenStirPlaysTheSameTwice()
    {
        using var temp = new TempFolder("luck");
        var storage = new Storage(temp.Folder);
        Saved(storage);
        var ends = new List<ulong>();
        for (int run = 0; run < 2; run++)
        {
            // Let go of without saving: the folder is as it was saved before the opening.
            using OpenedWorld opened = SavedGame.Open(storage, "w", 2, stir: 7);
            for (int tick = 300; tick < 900; tick++)
            {
                SavingTests.Script(opened.Session, tick);
                opened.Session.Step();
            }
            ends.Add(opened.Session.Hash());
        }
        Check.Equal(ends[0], ends[1], "Two openings with a stir of 7 and one script end as one.");
        using OpenedWorld other = SavedGame.Open(storage, "w", 2, stir: 8);
        for (int tick = 300; tick < 900; tick++)
        {
            SavingTests.Script(other.Session, tick);
            other.Session.Step();
        }
        Check.That(other.Session.Hash() != ends[0], "Another stir plays out otherwise.");
    }

    [Test]
    public static void AnExactOpeningStirsNothing()
    {
        using var temp = new TempFolder("luck");
        var storage = new Storage(temp.Folder);
        uint saved = Saved(storage);
        using OpenedWorld opened = SavedGame.Open(storage, "w", 2);
        Check.Equal(saved, opened.Session.Random.State, "Opened with no stir, the chance is as it was saved.");
        Check.Equal(0, LuckLines(storage).Length, "Nothing is added to luck.txt.");
        Check.That(!opened.Details.Any(d => d.StartsWith("Luck was stirred", StringComparison.Ordinal)), "Nothing is said of luck.");
        Check.Equal(unchecked((uint)Hash.Mix(1, Parts.Session)), NewGame.Start(1).Random.State, "A new game of a seed with no stir starts from the seed's own chance.");
    }

    [Test]
    public static void TheWindowStirsEachOpeningAndSaysSo()
    {
        using var temp = new TempFolder("luck-window");
        var storage = new Storage(temp.Folder);
        Options options = Options.Parse(["--data", temp.Folder]);
        // A world played and closed, exactly.
        (GameSession first, Saving? saving, _) = App.Open(options with { Exact = true }, TestLuck.Never, new List<string>(), () => 1);
        Check.Equal(0, LuckLines(storage, "world-1").Length, "With --exact, a world begun is not stirred.");
        Check.Equal(unchecked((uint)Hash.Mix(1, Parts.Session)), first.Random.State, "Its chance is the seed's own.");
        first.Step();
        saving!.SaveNow();
        uint saved = first.Random.State;
        saving.Dispose();

        // Opened twice through the window's own path, with fresh luck from an entropy that gives 11, then 12.
        var stirs = new Queue<uint>([11, 12]);
        Func<uint> entropy = () => stirs.Dequeue();
        var states = new List<uint>();
        foreach (uint stir in new uint[] { 11, 12 })
        {
            var details = new List<string>();
            (GameSession s, Saving? again, _) = App.Open(options, entropy, new List<string>(), () => 1, details);
            states.Add(s.Random.State);
            Check.That(details.Any(d => d.StartsWith($"Luck was stirred with {stir} ", StringComparison.Ordinal)), $"The console is told of the stir {stir}.");
            Check.That(LuckLines(storage, "world-1")[^1].Contains($"stir {stir},", StringComparison.Ordinal), $"luck.txt has the stir {stir}.");
            again!.SaveNow();
            Check.Equal(stir, Read(storage, "world-1").Stirs[^1].Value, $"The next save keeps the stir {stir}.");
            again.Dispose();
        }
        Check.That(states[0] != saved && states[1] != saved && states[0] != states[1], "Each opening is stirred, each otherwise.");
        Check.Equal(Luck.Stirred(saved, 11), states[0], "The first with 11.");

        // A new world begun from the title is stirred too.
        using (var other = new TempFolder("luck-title"))
        {
            var d = new TitleDriver(new Running(new Options { DataFolder = other.Folder }, new global::Game.Art.ArtLibrary(), TitleDriver.W, TitleDriver.H, () => 13, () => 7));
            d.Click(d.Running.TitleLayout.TitleButtons[1]).Tap(Keys.Enter);
            Check.That(!d.Running.OnTitle, "New world, then Begin, begins it.");
            // Its first save, made as it is begun, before a tick: the chance it began with.
            SavedWorld begun = Read(new Storage(other.Folder), "world-1");
            Check.Equal(Luck.Stirred(unchecked((uint)Hash.Mix(7, Parts.Session)), 13), begun.Random, "A new world from the title is stirred, with 13.");
            Check.Equal(new Stir(0, 0, 13), begun.Stirs.Single(), "And keeps it as save 0's opening.");
            d.Running.Close();
        }

        // --stir 7 stirs the first opening of a run only; the next goes back to fresh luck.
        using (var run = new TempFolder("luck-run"))
        {
            var runStorage = new Storage(run.Folder);
            var d = new TitleDriver(new Running(new Options { DataFolder = run.Folder, Continue = true, Stir = 7 }, new global::Game.Art.ArtLibrary(), TitleDriver.W, TitleDriver.H,
                () => 99, () => 3));
            Playing playing = d.Running.Playing!;
            Check.Equal(Luck.Stirred(unchecked((uint)Hash.Mix(3, Parts.Session)), 7), playing.Session.Random.State, "The first world of the run is stirred with --stir's 7.");
            d.Tap(Keys.Escape);
            int leave = Array.FindIndex(PauseMenu.Choices, c => c.Choice == PauseChoice.LeaveToTitle);
            d.Click(playing.Interface.Layout.PauseButtons[leave]);
            Check.That(d.Running.OnTitle, "Left for the title.");
            d.Frame().Frame(keys: [Keys.Enter]);
            Check.That(!d.Running.OnTitle, "Continue goes on with it.");
            string[] lines = LuckLines(runStorage, "world-1");
            Check.That(lines.Length == 2 && lines[0].Contains("stir 7,", StringComparison.Ordinal) && lines[1].Contains("stir 99,", StringComparison.Ordinal),
                $"The second opening of the run is stirred with fresh luck, not 7 again: {string.Join(" | ", lines)}");
            d.Running.Close();
        }
    }

    [Test]
    public static void NoTestDrawsTheOperatingSystemsLuck()
    {
        // The window's path takes its entropy with no default, and only the window itself names the operating system's.
        var naming = new List<string>();
        string fresh = "Entropy" + ".Fresh"; // in two, so that this line is not found
        foreach (string root in new[] { "src", "tests", "tools" })
            foreach (string file in Directory.GetFiles(Repo.PathOf(root), "*.cs", SearchOption.AllDirectories))
                foreach (string line in File.ReadLines(file))
                {
                    string code = line.TrimStart();
                    if (!code.StartsWith("//", StringComparison.Ordinal) && code.Contains(fresh, StringComparison.Ordinal))
                        naming.Add($"{Path.GetRelativePath(Repo.Root, file)}: {code}");
                }
        Check.Equal(1, naming.Count, $"Only the window names the operating system's luck: {string.Join(" | ", naming)}");
        Check.That(naming[0].StartsWith(Path.Combine("src", "Game.Client", "Program", "App.cs"), StringComparison.Ordinal), $"And that is App: {naming[0]}");

        // A test that forgets --exact is told so, and never plays on with fresh luck.
        using var temp = new TempFolder("luck-forgot");
        InvalidOperationException? forgot = null;
        try
        {
            App.Open(Options.Parse(["--data", temp.Folder]), TestLuck.Never, new List<string>(), () => 1);
        }
        catch (InvalidOperationException e)
        {
            forgot = e;
        }
        Check.That(forgot != null && forgot.Message.Contains("--exact", StringComparison.Ordinal), $"An opening with no --exact, given a test's entropy, fails and says why: {forgot?.Message}");
        Check.That(TestLuck.Exactly(temp.Folder).Exact && TestLuck.Exactly(temp.Folder, "--stir", "4").Stir == 4 && TestLuck.Exactly(temp.Folder, "--seed", "2").Seed == 2,
            "A test's command line is exact unless it says --stir or --seed.");
    }
}
