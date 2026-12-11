// Kept files (engine guide §8.9): a file is written beside its old self and moved into place, with the old one
// kept as .bak; reading falls back to the .bak; what cannot be read is set aside and never written over; the
// data folder is the player's own unless another is given. These are plain tests, so CI runs them on Windows
// as well as Linux, where File.Replace and sharing work differently.

using System.Text;
using Engine.Platform;
using Engine.Testing;

namespace Tests.Engine;

public static class StorageTests
{
    // A reader that takes "ok:" and anything after it, and finds anything else unreadable.
    static string ReadOk(byte[] bytes)
    {
        string text = Encoding.UTF8.GetString(bytes);
        return text.StartsWith("ok:", StringComparison.Ordinal) ? text[3..] : throw new InvalidDataException("it does not begin with ok:");
    }

    static void Put(string path, string text) => File.WriteAllText(path, text);

    [Test]
    public static void AFileIsWrittenWholeAndItsOldSelfIsKeptBeforeIt()
    {
        using var temp = new TempFolder("storage");
        string path = temp.PathOf("deep", "below", "world.json");
        Storage.Write(path, "ok:first"u8);
        Check.That(File.Exists(path), "Writing makes the folders a file needs, and the file.");
        Check.That(!File.Exists(path + Storage.Backup), "A file written the first time has no copy kept before it.");
        Check.That(!File.Exists(path + Storage.Writing), "Nothing is left beside it once it is in place.");

        Storage.Write(path, "ok:second"u8);
        Check.Equal("ok:second", File.ReadAllText(path), "The file is the new one.");
        Check.Equal("ok:first", File.ReadAllText(path + Storage.Backup), "The old one is kept as .bak.");

        Storage.Write(path, "ok:third"u8);
        Check.Equal("ok:second", File.ReadAllText(path + Storage.Backup), "The .bak is always the one before.");

        Loaded<string> read = Storage.Read(path, ReadOk);
        Check.That(read.Read && !read.FromBackup && read.Problem == null, "A whole file is read as it is.");
        Check.Equal("third", read.Value, "And gives what was written.");
    }

    [Test]
    public static void AFileWrittenOverKeepsTheCopyBeforeItAsItWas()
    {
        // A region file written by a save that did not finish is written over so: its .bak is the copy that
        // belongs with the last save that did.
        using var temp = new TempFolder("storage");
        string path = temp.PathOf("regions", "r.0.0.bin");
        Storage.WriteOver(path, "ok:alone"u8);
        Check.That(File.Exists(path) && !File.Exists(path + Storage.Backup), "Written over where nothing was, a file is simply written.");
        Storage.Write(path, "ok:kept"u8);
        Storage.Write(path, "ok:unfinished"u8);
        Storage.WriteOver(path, "ok:again"u8);
        Check.Equal("ok:again", File.ReadAllText(path), "The file is the new one.");
        Check.Equal("ok:kept", File.ReadAllText(path + Storage.Backup), "The copy kept before is as it was: the one written over is not kept.");
        Check.That(!File.Exists(path + Storage.Writing), "Nothing is left beside it.");
    }

    [Test]
    public static void AFileIsWrittenWhileAnotherHasItOpenForReading()
    {
        // A save on a worker replaces a region file that the main thread may be reading at that moment.
        using var temp = new TempFolder("storage");
        string path = temp.PathOf("region.bin");
        Storage.Write(path, "ok:one"u8);
        using (var reading = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete))
        {
            Storage.Write(path, "ok:two"u8);
            Check.Equal((byte)'o', (byte)reading.ReadByte(), "What was opened before is still read whole.");
        }
        Check.Equal("ok:two", File.ReadAllText(path), "The file was replaced while it was open for reading.");
        Check.Equal("two", Storage.Read(path, ReadOk).Value, "And reads as the new one.");
    }

    [Test]
    public static void ATornOrEmptyFileIsReadFromTheCopyKeptBeforeIt()
    {
        foreach (string damage in new[] { "", "ok", "not a save at all" })
        {
            using var temp = new TempFolder("storage");
            string path = temp.PathOf("world.json");
            Storage.Write(path, "ok:good"u8);
            Storage.Write(path, "ok:newer"u8);
            Put(path, damage);

            Loaded<string> read = Storage.Read(path, ReadOk);
            Check.That(read.Read && read.FromBackup, $"A file that holds '{damage}' is read from the copy kept before it.");
            Check.Equal("good", read.Value, "And that copy is what comes back.");
            Check.That(read.Problem != null && read.Problem.Contains("world.json could not be read", StringComparison.Ordinal), $"Why is said: {read.Problem}");
            Check.Equal(1, read.SetAside.Count, "The file that could not be read was set aside.");
            Check.Equal(damage, File.ReadAllText(read.SetAside[0]), "Set aside as it was, under a name of its own.");
            Check.Equal("ok:good", File.ReadAllText(path), "And the copy that was read is put back in its place.");
            Check.Equal("ok:good", File.ReadAllText(path + Storage.Backup), "While the copy kept before stays as it was.");

            Loaded<string> again = Storage.Read(path, ReadOk);
            Check.That(again.Read && !again.FromBackup && again.Problem == null && again.Value == "good", "Read again, the file is whole: nothing is said a second time.");

            Storage.Write(path, "ok:after"u8);
            Check.Equal("ok:good", File.ReadAllText(path + Storage.Backup), "The next save keeps the good copy as the one before it.");
            Check.Equal(damage, File.ReadAllText(read.SetAside[0]), "And has not written over what was set aside.");
        }

        using var lone = new TempFolder("storage");
        string missing = lone.PathOf("world.json");
        Storage.Write(missing, "ok:only"u8);
        Storage.Write(missing, "ok:later"u8);
        File.Delete(missing);
        Loaded<string> fromBak = Storage.Read(missing, ReadOk);
        Check.That(fromBak.Read && fromBak.FromBackup && fromBak.Value == "only", "A file that is missing is read from the copy kept before it.");
        Check.Equal(0, fromBak.SetAside.Count, "Nothing was there to set aside.");
        Check.Equal("ok:only", File.ReadAllText(missing), "And the copy is put back in its place.");
        Check.That(Storage.Read(missing, ReadOk).Problem == null, "So the next read finds the file, and says nothing.");
    }

    [Test]
    public static void AFileIsHeldByOneCopyOfTheGameAtATime()
    {
        using var temp = new TempFolder("storage");
        string path = temp.PathOf("world", ".lock");
        using (FileStream? first = Storage.Hold(path))
        {
            Check.That(first != null && File.Exists(path), "A file not held by anything can be held; it and its folder are made.");
            Check.That(Storage.Hold(path) == null, "While it is held, it cannot be held again.");
        }
        using FileStream? again = Storage.Hold(path);
        Check.That(again != null, "Once let go of, it can be held again.");

        // Holding needs only reading: a file this user may only read (left by another user) is held all the same.
        string readOnly = temp.PathOf("other", ".lock");
        Directory.CreateDirectory(Path.GetDirectoryName(readOnly)!);
        File.WriteAllText(readOnly, "");
        File.SetAttributes(readOnly, FileAttributes.ReadOnly);
        using (FileStream? held = Storage.Hold(readOnly))
            Check.That(held != null, "A file that may only be read is held.");
        File.SetAttributes(readOnly, FileAttributes.Normal);

        // One the file system will not open at all is not taken for one another holds: that is said by throwing.
        string folder = temp.PathOf("in-the-way", ".lock");
        Directory.CreateDirectory(folder);
        bool threw = false;
        try
        {
            Storage.Hold(folder)?.Dispose();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            threw = true;
        }
        Check.That(threw, "A lock that cannot be opened (a folder where it should be) throws, and is not taken for one held elsewhere.");
    }

    [Test]
    public static void AFolderIsFlushedToTheDiskAfterAMoveWhereTheSystemCan()
    {
        using var temp = new TempFolder("storage");
        Check.Equal(!OperatingSystem.IsWindows(), FolderSync.Works, "Linux and macOS flush a folder through their C library; Windows keeps its folders in its journal and needs none.");
        Check.Equal(FolderSync.Works, FolderSync.Flush(temp.Folder), "Where it works, flushing a folder succeeds.");
        Check.That(!FolderSync.Flush(temp.PathOf("not-there")), "A folder that is not there is not flushed, and nothing breaks.");
        Storage.Write(temp.PathOf("a.json"), "ok:a"u8);
        Check.Equal("ok:a", File.ReadAllText(temp.PathOf("a.json")), "Writing with the folder flushed writes the file.");
    }

    [Test]
    public static void WhenNeitherCanBeReadBothAreSetAsideAndWhyIsSaid()
    {
        using var temp = new TempFolder("storage");
        string path = temp.PathOf("world.json");
        Storage.Write(path, "ok:one"u8);
        Storage.Write(path, "ok:two"u8);
        Put(path, "torn");
        Put(path + Storage.Backup, "torn too");

        Loaded<string> read = Storage.Read(path, ReadOk);
        Check.That(read.Found && !read.Read && read.Value == null, "Neither could be read, and nothing comes back.");
        Check.That(read.Problem != null && read.Problem.Contains("could not be read either", StringComparison.Ordinal), $"Both reasons are said: {read.Problem}");
        Check.Equal(2, read.SetAside.Count, "Both were set aside.");
        Check.That(!File.Exists(path) && !File.Exists(path + Storage.Backup), "Their names are free for a fresh start.");
        Check.Equal("torn", File.ReadAllText(read.SetAside[0]), "The file is kept as it was.");
        Check.Equal("torn too", File.ReadAllText(read.SetAside[1]), "And so is its copy.");

        Loaded<string> none = Storage.Read(temp.PathOf("nothing.json"), ReadOk);
        Check.That(!none.Found && !none.Read && none.Problem == null, "Where there is no file, there is nothing to say.");

        using var lone = new TempFolder("storage");
        string onlyTorn = lone.PathOf("settings.json");
        Put(onlyTorn, "torn");
        Loaded<string> alone = Storage.Read(onlyTorn, ReadOk);
        Check.That(alone.Found && !alone.Read && alone.Problem!.Contains("no copy kept before it", StringComparison.Ordinal), $"One that cannot be read and has no copy says so: {alone.Problem}");
        Check.Equal(1, alone.SetAside.Count, "And is set aside.");
    }

    [Test]
    public static void NothingSetAsideIsWrittenOver()
    {
        using var temp = new TempFolder("storage");
        string path = temp.PathOf("world.json");
        var aside = new List<string>();
        for (int i = 0; i < 3; i++)
        {
            Put(path, $"torn {i}");
            aside.Add(Storage.SetAside(path));
        }
        Check.Equal(3, aside.Distinct().Count(), "Three files set aside in the same second have three names.");
        for (int i = 0; i < 3; i++) Check.Equal($"torn {i}", File.ReadAllText(aside[i]), $"The {i + 1}st one set aside is as it was.");
        Check.That(aside.All(a => Path.GetFileName(a).StartsWith("world.json" + Storage.SetAsideMark, StringComparison.Ordinal)), "Each is named for what it was, and marked as set aside.");

        Storage.Write(path, "ok:fresh"u8);
        Storage.Write(path, "ok:fresher"u8);
        for (int i = 0; i < 3; i++) Check.Equal($"torn {i}", File.ReadAllText(aside[i]), "Saving again leaves what was set aside alone.");
    }

    [Test]
    public static void ErrorsOfTheFileSystemAreNotTakenForUnreadableFiles()
    {
        using var temp = new TempFolder("storage");
        string folder = temp.PathOf("a-folder");
        Directory.CreateDirectory(folder);
        // A folder where the file should be: the file system refuses, and nothing is set aside.
        bool threw = false;
        try
        {
            Storage.Write(folder, "ok:x"u8);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            threw = true;
        }
        Check.That(threw, "Writing where a folder stands is refused by the file system, and said.");
        Check.That(Directory.Exists(folder), "And the folder is as it was.");
        Check.That(!Storage.IsUnreadable(new IOException("disk")), "A failing disk is not an unreadable file.");
        Check.That(Storage.IsUnreadable(new InvalidDataException("torn")) && Storage.IsUnreadable(new System.Text.Json.JsonException("torn")),
            "Bytes a reader refuses are an unreadable file.");
    }

    [Test]
    public static void TheDataFolderIsThePlayersOwnUnlessOneIsGiven()
    {
        string folder = Storage.DataFolderFor("sandbox");
        Check.Equal("sandbox", Path.GetFileName(folder), "The data folder is named for the game.");
        Check.That(Path.IsPathRooted(folder), "And is a whole path.");
        if (OperatingSystem.IsWindows())
            Check.That(folder.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), StringComparison.OrdinalIgnoreCase), $"On Windows it is under %APPDATA%: {folder}");
        else if (OperatingSystem.IsLinux())
        {
            string? xdg = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string expected = !string.IsNullOrEmpty(xdg) ? Path.Combine(xdg, "sandbox") : Path.Combine(home, ".local", "share", "sandbox");
            Check.Equal(expected, folder, "On Linux it is ~/.local/share/sandbox, or under $XDG_DATA_HOME.");
        }
        else if (OperatingSystem.IsMacOS())
            Check.That(folder.Contains(Path.Combine("Library", "Application Support"), StringComparison.Ordinal), $"On macOS it is under Application Support: {folder}");

        using var temp = new TempFolder("storage");
        var given = new Storage(temp.Folder);
        Check.Equal(Path.GetFullPath(temp.Folder), given.Folder, "A folder given is the one used.");
        Check.Equal(Path.Combine(given.Folder, "worlds", "a"), given.PathOf("worlds", "a"), "Paths are made inside it.");
    }
}
