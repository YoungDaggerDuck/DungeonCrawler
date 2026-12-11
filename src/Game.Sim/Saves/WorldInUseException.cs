// Thrown by SavedGame when a world is open in another copy of the game: its lock (worlds/<name>/.lock) is held.
// Two copies writing one world would undo each other's saves, so the second does not open it at all.

namespace Game.Saves;

public sealed class WorldInUseException(string name)
    : Exception($"The world '{name}' is open in another copy of the game.")
{
    /// <summary>The world's name: its folder under worlds/.</summary>
    public string Name { get; } = name;
}
