// A folder of its own for a test that writes files (saves, settings): under build/tmp, empty when it is made,
// and taken away when the test is done with it. Tests never write into the player's own data folder.

namespace Tests;

public sealed class TempFolder : IDisposable
{
    /// <summary>The folder, a full path.</summary>
    public string Folder { get; }

    public TempFolder(string name)
    {
        Folder = Repo.PathOf("build", "tmp", $"{name}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Folder);
    }

    /// <summary>A path inside the folder.</summary>
    public string PathOf(params string[] parts) => Path.Combine([Folder, .. parts]);

    public void Dispose()
    {
        try
        {
            Directory.Delete(Folder, recursive: true);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // Left for the next clean build: a test's own files, under build/.
        }
    }
}
