// A note: something the session tells the player as it happens, such as what they took up or that a wall is
// too hard for their pick. The session raises it (GameSession.Noted) and the interface shows it (Game.Client's
// Ui/Notes.cs). A note is an event, not state: nothing is saved of it, and nothing in the simulation reads it
// back, so the world plays out the same whether anyone shows it or not.

namespace Game.Sim;

/// <param name="Kind">What it tells of.</param>
/// <param name="Text">A sentence, for those that are one (TooHard, CannotMake, and the console's answers); empty for the rest.</param>
/// <param name="Item">The item it is about, for Took, NoRoom and Made.</param>
/// <param name="Count">How many: taken up, lying with no room, or made.</param>
/// <param name="X">The tile it is about, for TooHard and Found.</param>
public readonly record struct Note(NoteKind Kind, string Text = "", ushort Item = 0, int Count = 0, int X = 0, int Y = 0);
