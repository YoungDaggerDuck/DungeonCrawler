// Files kept for the player (engine guide §4 Platform, §8.9): the data folder, and files written so that a
// crash at any moment leaves the old file or the new one, never a torn one.
//
// A file is written beside its old self (name.tmp), flushed to the disk, and then moved into place, and the
// old one is kept as name.bak; on Linux and macOS the folder is flushed too, so that the move itself is on
// the disk before anything written after it (FolderSync.cs). Reading tries the file and then the .bak. A
// file that cannot be read is set aside under a name of its own (name.unreadable-…) that nothing writes to,
// so that the next save cannot write over it: when the .bak is read instead, the file it stood in for is set
// aside first, and the copy that was read is put back in its place, so the next read finds it there and the
// .bak stays the copy kept before. Loaded.cs is what a read gives back. WriteOver writes a file whole in place
// of one not worth keeping as that copy, and leaves the .bak as it is.
//
// Hold keeps a file open so that no other copy of the game can hold it: a world being played. It tells a file
// another holds (null) from one the file system will not let be made or opened (it throws).
//
// The engine knows nothing of what is in the files: a caller hands in the bytes to write, and a function that
// reads bytes and throws InvalidDataException for what it cannot read.

using System.Globalization;
using System.Text;
using System.Text.Json;

namespace Engine.Platform;

public sealed class Storage
{
    /// <summary>What is added to a file's name for the copy kept before, the file being written, and one set aside.</summary>
    public const string Backup = ".bak", Writing = ".tmp", SetAsideMark = ".unreadable-";

    /// <summary>The folder everything is kept in.</summary>
    public string Folder { get; }

    public Storage(string folder) => Folder = Path.GetFullPath(folder);

    /// <summary>
    /// The player's data folder for a game of this name: %APPDATA%\name on Windows, ~/.local/share/name on
    /// Linux (or under $XDG_DATA_HOME), ~/Library/Application Support/name on macOS.
    /// </summary>
    public static string DataFolderFor(string name)
    {
        // On Windows the roaming application data; elsewhere .NET's local application data is the XDG data
        // folder on Linux and Application Support on macOS.
        string root = Environment.GetFolderPath(OperatingSystem.IsWindows()
            ? Environment.SpecialFolder.ApplicationData
            : Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify);
        if (string.IsNullOrEmpty(root))
            root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "share");
        return Path.Combine(root, name);
    }

    /// <summary>A path inside the folder.</summary>
    public string PathOf(params string[] parts) => Path.Combine([Folder, .. parts]);

    /// <summary>True if the file, or the copy kept before it, is there.</summary>
    public static bool Exists(string path) => File.Exists(path) || File.Exists(path + Backup);

    /// <summary>
    /// Writes a file so that a crash leaves either the old one or the new one: the bytes go to name.tmp, are
    /// flushed to the disk, and the file is then replaced, its old self kept as name.bak. Folders are made as
    /// needed. A file system that refuses throws, and the old file and its .bak are as they were.
    /// </summary>
    public static void Write(string path, ReadOnlySpan<byte> bytes)
    {
        string? folder = Ready(path, bytes);
        string writing = path + Writing;
        if (File.Exists(path))
        {
            // File.Replace moves the old file to the backup's name and the new one into place in one step on
            // Windows, and on Linux and macOS links the backup to the old file before renaming the new one
            // over it. Either way the file's name always holds a whole file. An old .bak is let go first,
            // since Windows may refuse to replace one; the file itself is whole meanwhile.
            string backup = path + Backup;
            if (File.Exists(backup)) File.Delete(backup);
            File.Replace(writing, path, backup, ignoreMetadataErrors: true);
        }
        else File.Move(writing, path);
        if (folder != null) FolderSync.Flush(folder);
    }

    /// <summary>
    /// Writes a file whole, as Write does, but in place of the one there, and keeps the copy kept before as it
    /// is: for a file whose present self is not to be kept as that copy. A crash leaves the old file or the new
    /// one, and the .bak as it was.
    /// </summary>
    public static void WriteOver(string path, ReadOnlySpan<byte> bytes)
    {
        string? folder = Ready(path, bytes);
        File.Move(path + Writing, path, overwrite: true);
        if (folder != null) FolderSync.Flush(folder);
    }

    /// <summary>
    /// Adds a line to the end of a file, making it (and its folder) if need be, and flushes it to the disk: for a log
    /// that is only ever added to, never a file that is read back as a whole. A file system that refuses throws.
    /// </summary>
    public static void Append(string path, string line)
    {
        string? folder = Path.GetDirectoryName(Path.GetFullPath(path));
        if (folder != null) Directory.CreateDirectory(folder);
        using var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.Read);
        stream.Write(System.Text.Encoding.UTF8.GetBytes(line + "\n"));
        stream.Flush(flushToDisk: true);
    }

    // Makes the file's folder if need be, and writes the bytes to name.tmp, flushed to the disk. Gives back the
    // folder.
    static string? Ready(string path, ReadOnlySpan<byte> bytes)
    {
        string? folder = Path.GetDirectoryName(Path.GetFullPath(path));
        if (folder != null) Directory.CreateDirectory(folder);
        using var stream = new FileStream(path + Writing, FileMode.Create, FileAccess.Write, FileShare.None);
        stream.Write(bytes);
        stream.Flush(flushToDisk: true);
        return folder;
    }

    /// <summary>
    /// Reads a file with a function that throws InvalidDataException for bytes it cannot read. If the file
    /// cannot be read, or is missing, the copy kept before it is read instead, and the file is set aside. If
    /// neither can be read, both are set aside and nothing is given back but why. Errors of the file system
    /// itself (no permission, a failing disk) are not taken for unreadable files: they are thrown.
    /// </summary>
    public static Loaded<T> Read<T>(string path, Func<byte[], T> read)
    {
        string name = Path.GetFileName(path), backup = path + Backup;
        string? why = null;
        bool mainUnreadable = false;
        if (File.Exists(path))
        {
            try
            {
                return new Loaded<T>(read(ReadAll(path)), true, false, null, []);
            }
            catch (Exception e) when (IsUnreadable(e))
            {
                why = $"{name} could not be read ({e.Message})";
                mainUnreadable = true;
            }
        }
        if (File.Exists(backup))
        {
            try
            {
                byte[] bytes = ReadAll(backup);
                T value = read(bytes);
                List<string> setAside = mainUnreadable ? [SetAside(path)] : [];
                // The copy that was read goes back in the file's place: the next read finds it there, and the
                // next save keeps it as the copy before. If that cannot be done now, it is read again next time.
                bool back = false;
                try
                {
                    Write(path, bytes);
                    back = true;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                }
                return new Loaded<T>(value, true, true,
                    (why ?? $"{name} was missing") + ", so the copy kept before it was read" + (back ? " and put back in its place" : ""), setAside);
            }
            catch (Exception e) when (IsUnreadable(e))
            {
                string both = $"{(why ?? $"{name} was missing")}, and the copy kept before it could not be read either ({e.Message})";
                List<string> aside = mainUnreadable ? [SetAside(path), SetAside(backup)] : [SetAside(backup)];
                return new Loaded<T>(default, true, false, both, aside);
            }
        }
        if (mainUnreadable) return new Loaded<T>(default, true, false, $"{why}, and there was no copy kept before it", [SetAside(path)]);
        return new Loaded<T>(default, false, false, null, []);
    }

    /// <summary>
    /// Reads a whole file without keeping others from writing, renaming or replacing it meanwhile, so that a
    /// save on another thread is never refused because a file is being read.
    /// </summary>
    public static byte[] ReadAll(string path)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    /// <summary>
    /// Holds a file open so that no other copy of the game can hold it while this one does: the world being
    /// played. Nothing if another holds it already. Letting go of what comes back lets go of the file; so does
    /// the process ending, however it ends. The file is made if it is not there, and its folder too. It is
    /// opened for reading only, which is all holding needs, so a file left by another user can still be held.
    /// A file system that will not let it be made or opened throws (IOException, UnauthorizedAccessException).
    /// </summary>
    public static FileStream? Hold(string path)
    {
        string? folder = Path.GetDirectoryName(Path.GetFullPath(path));
        if (folder != null) Directory.CreateDirectory(folder);
        try
        {
            return new FileStream(path, FileMode.OpenOrCreate, FileAccess.Read, FileShare.None);
        }
        catch (IOException e) when (IsHeldElsewhere(e))
        {
            return null;
        }
    }

    /// <summary>
    /// True if an IOException says that another holds the file: a sharing or lock violation on Windows (32,
    /// 33), and on Linux and macOS the lock that opening with no sharing takes, refused (EWOULDBLOCK: 11, 35).
    /// </summary>
    public static bool IsHeldElsewhere(IOException e) =>
        e.GetType() == typeof(IOException) && (OperatingSystem.IsWindows()
            ? (e.HResult & 0xFFFF) is 32 or 33
            : e.HResult == (OperatingSystem.IsMacOS() ? 35 : 11));

    /// <summary>True for what a reading function throws for bytes it cannot read, as against a failing file system.</summary>
    public static bool IsUnreadable(Exception e) =>
        e is InvalidDataException or JsonException or FormatException or EndOfStreamException or DecoderFallbackException;

    /// <summary>
    /// Moves a file out of the way under a name nothing writes to: name.unreadable-yyyyMMdd-HHmmss, with a
    /// number after it if that is taken. It gives back the new path. Nothing is ever written over.
    /// </summary>
    public static string SetAside(string path)
    {
        string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        string aside = path + SetAsideMark + stamp;
        for (int n = 2; File.Exists(aside) || Directory.Exists(aside); n++)
            aside = path + SetAsideMark + stamp + "-" + n.ToString(CultureInfo.InvariantCulture);
        File.Move(path, aside);
        if (Path.GetDirectoryName(Path.GetFullPath(path)) is { } folder) FolderSync.Flush(folder);
        return aside;
    }
}
