// Thrown when a world's files were written by another version of the game than this one (decision 0050): an
// earlier version (an older format of world.json, or a world begun with another version of generation) or a
// later one (a later format of world.json or of a region file, or a later generation). Such a world is never
// read, written, set aside or begun over: SavedGame turns this into WorldUnavailableException, the title
// stays and says why, and the files are left exactly as they are. It is a NotSupportedException, which
// Storage passes through rather than take for an unreadable file, so the copy kept before is never read in
// its place.

namespace Game.Saves;

public sealed class AnotherVersionException(bool later, string detail) : NotSupportedException(detail)
{
    /// <summary>True if a later version of the game wrote it; false if an earlier one did.</summary>
    public bool Later { get; } = later;
}
