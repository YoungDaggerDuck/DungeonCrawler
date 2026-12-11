// Thrown by SavedGame when a world is open in another copy of the game: its lock (worlds/<name>/.lock) is held.
// Two copies writing one world would undo each other's saves, so the second does not open it at all
// (WorldUnavailableException says what the window does instead).

namespace Game.Saves;

public sealed class WorldInUseException(string name) : WorldUnavailableException(name,
    $"The world '{name}' is open in another window of the game, so this window plays a new world that will not be saved.");
