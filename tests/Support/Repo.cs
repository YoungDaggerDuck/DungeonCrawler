// Where things are on disk, for tests: the repository's root, and the folder that screenshots are saved to
// (build/shots, which CI uploads). Screenshots are there to be looked at: a test that passes can still look
// wrong.

using Engine.Graphics;

namespace Tests;

public static class Repo
{
    static readonly Lazy<string> root = new(() =>
    {
        for (DirectoryInfo? at = new(AppContext.BaseDirectory); at != null; at = at.Parent)
            if (File.Exists(Path.Combine(at.FullName, "sandbox.slnx"))) return at.FullName;
        throw new InvalidOperationException("The tests must run from inside the repository, below sandbox.slnx.");
    });

    public static string Root => root.Value;

    public static string PathOf(params string[] parts) => Path.Combine([Root, .. parts]);

    /// <summary>Saves a picture to build/shots/name and returns where it went.</summary>
    public static string SaveShot(string name, PixelCanvas picture)
    {
        string path = PathOf("build", "shots", name);
        Png.Write(path, picture);
        return path;
    }
}
