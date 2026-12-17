// Worlds of another version (decision 0050, at the owner's word of 11 December 2026: "I'm fine with older worlds
// no longer working! I will create new world!"). A world opens only in the version of the game that began it.
// One made by an earlier version (world.json of format 1, or begun with an earlier generation) or a later one (a
// later format of world.json or of a region file, or a later generation) is refused on the title with a
// sentence, played through Running as the window plays it: its files are left exactly as they were, nothing is
// set aside, no copy is read in its place, no new world is begun, and the settings are untouched. A world
// saved now says its format and its generation, and opens again.

using System.Text.Json;
using Engine.Platform;
using Engine.Testing;
using Game.Client;
using Game.Gen;
using Game.Saves;

namespace Tests.Game;

public static class VersionTests
{
    // Every file under a folder, with its bytes, by its path from the folder: the world, its lock, the settings.
    static SortedDictionary<string, byte[]> Files(string folder)
    {
        var files = new SortedDictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (string file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
            files[Path.GetRelativePath(folder, file)] = File.ReadAllBytes(file);
        return files;
    }

    static bool Same(SortedDictionary<string, byte[]> a, SortedDictionary<string, byte[]> b) =>
        a.Keys.SequenceEqual(b.Keys) && a.All(f => f.Value.AsSpan().SequenceEqual(b[f.Key]));

    // A world kept and saved twice (so that world.json has the copy before it, as a world played a while has),
    // played last, whose world.json and its copy are then changed as another version would have written them.
    static Storage Kept(TempFolder temp, string name, Func<string, string> asWritten)
    {
        var storage = new Storage(temp.Folder);
        using (OpenedWorld kept = SavedGame.Begin(storage, 3, name))
        {
            kept.Session.Step();
            Check.That(kept.Saving!.SaveNow().Done, "The world is saved a second time.");
        }
        new Settings { LastWorld = name }.Save(storage, new List<string>());
        string file = Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.WorldFile);
        foreach (string path in new[] { file, file + Storage.Backup })
        {
            Check.That(File.Exists(path), $"{Path.GetFileName(path)} is there.");
            File.WriteAllText(path, asWritten(File.ReadAllText(path)));
        }
        return storage;
    }

    // world.json's text with a number field changed, as another version of the game would have written it.
    static string With(string json, string field, int value)
    {
        string at = $"\"{field}\": ";
        int start = json.IndexOf(at, StringComparison.Ordinal) + at.Length, end = start;
        Check.That(start >= at.Length, $"world.json has its {field}.");
        while (end < json.Length && (char.IsAsciiDigit(json[end]) || json[end] == '-')) end++;
        return json[..start] + value + json[end..];
    }

    // Continue on the title, and the game started with --continue: each stays on the title and says the sentence,
    // and every file in the data folder is as it was, byte for byte.
    static void RefusedOnTheTitle(TempFolder temp, string name, bool later, string what)
    {
        string sentence = SavedGame.AnotherVersion(name, later);
        Check.That(sentence.Contains(later ? "later version" : "earlier version", StringComparison.Ordinal), $"The sentence says which: {sentence}");
        SortedDictionary<string, byte[]> before = Files(temp.Folder);

        TitleDriver d = TitleDriver.Start(temp, newSeed: 6);
        Check.That(d.Running.Title.CanContinue, $"{what}: a world is kept, so Continue is offered.");
        d.Click(d.Running.TitleLayout.TitleButtons[0]);
        Check.That(d.Running.OnTitle && d.Running.Playing == null, $"{what}: Continue stays on the title.");
        Check.That(d.Running.Notices.All.Contains(sentence), $"{what}: and says why, in a sentence: {string.Join(" | ", d.Running.Notices.All)}");
        Check.That(d.Running.Details.Any(n => n.Contains(sentence, StringComparison.Ordinal)), $"{what}: the console is told too.");
        d.For(0.2);

        TitleDriver started = TitleDriver.Start(temp, newSeed: 6, cont: true);
        Check.That(started.Running.OnTitle && started.Running.Front != null, $"{what}: --continue shows the title instead.");
        Check.That(started.Running.Notices.All.Contains(sentence), $"{what}: and says the same there.");

        SortedDictionary<string, byte[]> after = Files(temp.Folder);
        Check.That(Same(before, after), $"{what}: every file is as it was, byte for byte: nothing written, nothing set aside, no new world, the settings untouched. " +
            $"Before: {string.Join(", ", before.Keys)}. After: {string.Join(", ", after.Keys)}.");

        // And the world was let go of: this window could open it, were it of this version.
        string lockFile = Path.Combine(SavedGame.FolderOf(new Storage(temp.Folder), name), SavedGame.LockFile);
        using FileStream? held = Storage.Hold(lockFile);
        Check.That(held != null, $"{what}: the world's lock was let go of.");
    }

    [Test]
    public static void AWorldOfAnEarlierVersionIsRefusedOnTheTitle()
    {
        using (var temp = new TempFolder("version"))
        {
            Kept(temp, "old", json => With(json, "format", 1));
            RefusedOnTheTitle(temp, "old", later: false, "A world.json of format 1");
        }
        using (var temp = new TempFolder("version"))
        {
            Kept(temp, "begun-before", json => With(json, "begunWith", Plan.GenVersion - 1));
            RefusedOnTheTitle(temp, "begun-before", later: false, "A world begun with an earlier generation");
        }
        using (var temp = new TempFolder("version"))
        {
            // world.json torn, and its copy an earlier version's: the copy is not read in its place, and the torn
            // file is not set aside.
            Storage storage = Kept(temp, "torn", json => With(json, "format", 1));
            File.WriteAllText(Path.Combine(SavedGame.FolderOf(storage, "torn"), SavedGame.WorldFile), "{ \"format\": 2, \"se");
            RefusedOnTheTitle(temp, "torn", later: false, "A torn world.json with an earlier version's copy before it");
        }
    }

    [Test]
    public static void AWorldOfALaterVersionIsRefusedTheSameWay()
    {
        using (var temp = new TempFolder("version"))
        {
            Kept(temp, "new", json => With(json, "format", WorldJson.Format + 1));
            RefusedOnTheTitle(temp, "new", later: true, "A world.json of a later format");
        }
        using (var temp = new TempFolder("version"))
        {
            Kept(temp, "begun-after", json => With(json, "begunWith", Plan.GenVersion + 1));
            RefusedOnTheTitle(temp, "begun-after", later: true, "A world begun with a later generation");
        }
        using (var temp = new TempFolder("version"))
        {
            Storage storage = Kept(temp, "region", json => json);
            string region = Path.Combine(SavedGame.FolderOf(storage, "region"), SavedGame.RegionsFolder, RegionFile.NameOf(0, 0));
            byte[] bytes = File.ReadAllBytes(region);
            bytes[4] = RegionFile.Format + 1; // the format, just after the four letters
            File.WriteAllBytes(region, bytes);
            RefusedOnTheTitle(temp, "region", later: true, "A region file of a later format");
        }
    }

    // Every region file of a world, and the copy kept before each, made of another format, as another version of the
    // game would have written it: the format just after the four letters, and the checksum over it made whole again.
    static void RegionsOfFormat(Storage storage, string name, int format, bool all = true)
    {
        string folder = Path.Combine(SavedGame.FolderOf(storage, name), SavedGame.RegionsFolder);
        string[] files = [.. Directory.GetFiles(folder, "r.*").Order(StringComparer.Ordinal)];
        Check.That(files.Length >= 2, $"The world has region files: {string.Join(", ", files.Select(Path.GetFileName))}.");
        foreach (string file in all ? files : files[..1])
        {
            byte[] bytes = File.ReadAllBytes(file);
            BitConverter.GetBytes((ushort)format).CopyTo(bytes, 4);
            BitConverter.GetBytes(RegionFile.Checksum(bytes.AsSpan(0, bytes.Length - 8))).CopyTo(bytes, bytes.Length - 8);
            File.WriteAllBytes(file, bytes);
        }
    }

    [Test]
    public static void AWorldOfMilestone14IsRefusedAndLeftAsItIs()
    {
        // Milestone 14's world: world.json of format 2, its region files of format 1, whose records have no timers
        // (decision 0065). Read as format 2 they would be misread, or lost when their region was written again.
        using (var temp = new TempFolder("version"))
        {
            Storage storage = Kept(temp, "m14", json => With(json, "format", 2));
            RegionsOfFormat(storage, "m14", 1);
            RefusedOnTheTitle(temp, "m14", later: false, "A world of milestone 14");
        }
        // A world.json of today's format with one region file of format 1 among today's: refused the same way, before
        // anything of it is read.
        using (var temp = new TempFolder("version"))
        {
            Storage storage = Kept(temp, "mixed", json => json);
            RegionsOfFormat(storage, "mixed", 1, all: false);
            RefusedOnTheTitle(temp, "mixed", later: false, "A world with a region file of format 1");
        }
        // And a region file of format 1 is another version's to read, not a damaged one, wherever it is met.
        bool? later = null;
        byte[] one = RegionFile.Write(0, 0, 1, new Dictionary<int, byte[]>());
        BitConverter.GetBytes((ushort)1).CopyTo(one, 4);
        BitConverter.GetBytes(RegionFile.Checksum(one.AsSpan(0, one.Length - 8))).CopyTo(one, one.Length - 8);
        try
        {
            RegionFile.Read(one, 1);
        }
        catch (AnotherVersionException e)
        {
            later = e.Later;
        }
        Check.Equal<bool?>(false, later, "Read, a region file of format 1 is an earlier version's.");
    }

    [Test]
    public static void AWorldSavedNowSaysItsVersion()
    {
        using var temp = new TempFolder("version");
        var storage = new Storage(temp.Folder);
        ulong hash;
        using (OpenedWorld begun = SavedGame.Begin(storage, 5, "now"))
        {
            begun.Session.Step();
            Check.That(begun.Saving!.SaveNow().Done, "The world is saved.");
            hash = begun.Session.Hash();
        }
        using (JsonDocument json = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(SavedGame.FolderOf(storage, "now"), SavedGame.WorldFile))))
        {
            Check.Equal(WorldJson.Format, json.RootElement.GetProperty("format").GetInt32(), "world.json says its format.");
            Check.Equal(3, WorldJson.Format, "Which is 3 from milestone 15 on: chunks keep their timers (decision 0065).");
            Check.Equal(Plan.GenVersion, json.RootElement.GetProperty("begunWith").GetInt32(), "And the generation the world was begun with: this game's.");
        }
        using OpenedWorld opened = SavedGame.Open(storage, "now", 9);
        Check.That(opened.Name == "now" && opened.Notices.Count == 0, $"It opens again, with nothing to tell: {string.Join(" | ", opened.Notices)}");
        Check.Equal(hash, opened.Session.Hash(), "As it was saved.");
    }
}
