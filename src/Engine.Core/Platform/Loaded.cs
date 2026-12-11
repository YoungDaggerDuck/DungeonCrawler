// What reading a kept file gives back (Storage.Read): the value read, whether a file was there at all, whether
// it was the copy kept before that was read, why the file itself could not be read, and where anything that
// could not be read was set aside.

namespace Engine.Platform;

/// <param name="Value">What was read, or the default if nothing could be.</param>
/// <param name="Found">True if the file or its .bak was there.</param>
/// <param name="FromBackup">True if the file could not be read and the copy kept before it was.</param>
/// <param name="Problem">Why the file could not be read, as a sentence's middle; nothing if it was read.</param>
/// <param name="SetAside">The paths that what could not be read was moved to.</param>
public readonly record struct Loaded<T>(T? Value, bool Found, bool FromBackup, string? Problem, IReadOnlyList<string> SetAside)
{
    /// <summary>True if something was read, from the file or its .bak.</summary>
    public bool Read => (Found && Problem == null) || FromBackup;
}
