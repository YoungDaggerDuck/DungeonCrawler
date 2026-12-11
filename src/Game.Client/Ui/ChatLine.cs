// A line of the chat's log (Chat.cs): what the player said, or what the console answered.

using Game.Sim;

namespace Game.Ui;

/// <param name="Text">The line.</param>
/// <param name="Answer">For an answer of the console, what kind (a reply, a refusal, a place found); null for what the player said.</param>
/// <param name="At">When it was said, in the interface's real seconds: lines fade a while after.</param>
public sealed record ChatLine(string Text, NoteKind? Answer, double At);
