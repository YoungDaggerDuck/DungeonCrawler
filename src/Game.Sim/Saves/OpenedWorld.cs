// A world opened for play (SavedGame.cs): the session, the saving that keeps it, the name of its folder, and
// what the player should be told about how it was opened (a save read from the copy kept before it, a world
// that could not be read and was set aside). It holds the world's lock until it is let go of.

using Game.Sim;

namespace Game.Saves;

/// <param name="Session">The session, as it was saved, or new.</param>
/// <param name="Saving">What saves it as it is played.</param>
/// <param name="Name">The name of its folder under worlds/.</param>
/// <param name="Notices">Short sentences for the player, about how it was opened. Empty if all went as it should.</param>
/// <param name="Details">The same in full, with the reasons the files gave: for the console, not the screen.</param>
public sealed record OpenedWorld(GameSession Session, Saving Saving, string Name, IReadOnlyList<string> Notices, IReadOnlyList<string> Details)
    : IDisposable
{
    /// <summary>Lets go of the world without saving it again (Saving.Dispose): it can then be opened again.</summary>
    public void Dispose() => Saving.Dispose();
}
