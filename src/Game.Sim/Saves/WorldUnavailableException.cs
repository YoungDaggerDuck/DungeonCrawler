// Thrown by SavedGame when a world cannot be opened or begun now, though nothing says it is lost: another copy
// of the game holds it (WorldInUseException), its folder cannot be written, or a file of it cannot be read just
// now; or a new world's name is taken. Nothing of it was changed. The window stays on its title and tells the
// player why (the message is the sentence for them), and leaves the settings alone, so that the world is gone
// on with next time.

namespace Game.Saves;

public class WorldUnavailableException(string name, string sentence, string? reason = null) : Exception(sentence)
{
    /// <summary>The world's name, its folder under worlds/; empty when it is the folder of worlds that cannot be looked at.</summary>
    public string Name { get; } = name;

    /// <summary>The file system's own words, for the console; nothing if it said none.</summary>
    public string? Reason { get; } = reason;
}
