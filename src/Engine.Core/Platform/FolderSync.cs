// Flushing a folder to the disk on Linux and macOS (Storage.cs). After a file is moved into place, the
// folder's own record of the move is flushed, so that a file written later can never be on the disk while
// an earlier move is not: a save writes its region files first and its small state last, and counts on that
// order across a power cut. Windows keeps its folders' records in its journal and needs nothing.
//
// .NET has no call for it, so this asks the C library itself: open the folder (close-on-exec, so that a game
// started meanwhile does not inherit it), flush it, close it. On macOS fsync leaves the drive's own cache, so
// F_FULLFSYNC is asked for first, as .NET does for files there. If the library or the calls are not there,
// nothing is done: each file is still whole, only the order of moves across a power cut is less sure.

using System.Runtime.InteropServices;
using System.Text;

namespace Engine.Platform;

public static unsafe class FolderSync
{
    // O_RDONLY is 0 everywhere; O_CLOEXEC is 0x80000 on Linux and 0x1000000 on macOS. F_FULLFSYNC is macOS's 51.
    const int LinuxCloseOnExec = 0x80000, MacCloseOnExec = 0x1000000, FullFsync = 51;

    static readonly delegate* unmanaged<byte*, int, int> open;
    static readonly delegate* unmanaged<int, int> fsync;
    static readonly delegate* unmanaged<int, int> close;
    static readonly delegate* unmanaged<int, int, int> fcntl;
    static readonly int flags;

    static FolderSync()
    {
        if (OperatingSystem.IsWindows()) return;
        bool mac = OperatingSystem.IsMacOS();
        string[] names = mac ? ["/usr/lib/libSystem.B.dylib", "libSystem.dylib"] : ["libc.so.6", "libc"];
        foreach (string name in names)
        {
            if (!NativeLibrary.TryLoad(name, out nint library)) continue;
            if (NativeLibrary.TryGetExport(library, "open", out nint o) && NativeLibrary.TryGetExport(library, "fsync", out nint f) &&
                NativeLibrary.TryGetExport(library, "close", out nint c))
            {
                open = (delegate* unmanaged<byte*, int, int>)o;
                fsync = (delegate* unmanaged<int, int>)f;
                close = (delegate* unmanaged<int, int>)c;
                // fcntl takes more after its first two only for other commands, which are not asked for.
                if (mac && NativeLibrary.TryGetExport(library, "fcntl", out nint fc)) fcntl = (delegate* unmanaged<int, int, int>)fc;
                flags = mac ? MacCloseOnExec : LinuxCloseOnExec;
                return;
            }
        }
    }

    /// <summary>True on a system whose folders this flushes: Linux and macOS, when the C library answers.</summary>
    public static bool Works => open != null;

    /// <summary>Flushes a folder's record of what is in it to the disk. True if it was; false where nothing is done.</summary>
    public static bool Flush(string folder)
    {
        if (open == null) return false;
        byte[] path = Encoding.UTF8.GetBytes(folder + "\0");
        fixed (byte* p = path)
        {
            int fd = open(p, flags);
            if (fd < 0) return false;
            bool done = (fcntl != null && fcntl(fd, FullFsync) == 0) || fsync(fd) == 0;
            close(fd);
            return done;
        }
    }
}
