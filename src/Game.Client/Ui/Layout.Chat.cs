// The chat (Layout.cs is the hub): a log of the lines said and answered, and under it the line being typed,
// at the left edge, above the line that names what is held. It is never so wide that it reaches the middle of
// the window, where the player is: in a narrow window it is narrower (decision 0027).

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>
    /// The chat's widest, how many lines its log shows, the height of the line typed into, and how far from the
    /// middle of the window it stops at the least, in art pixels: the player stands in the middle.
    /// </summary>
    public const int ChatWide = 220, ChatLines = 8, FieldHigh = 12, ChatClear = 16;

    /// <summary>The chat's width in this window, in art pixels.</summary>
    public int ChatWidth => Math.Clamp(gridW / 2 - ChatClear - Edge, 1, ChatWide);

    /// <summary>The log of what was said and answered.</summary>
    public Rect ChatLog { get; private set; }

    /// <summary>The line typed into.</summary>
    public Rect ChatField { get; private set; }

    void PlaceChat()
    {
        int fieldTop = rowTop - Gap - Line - 3 - FieldHigh;
        ChatField = At(Edge, fieldTop, ChatWidth, FieldHigh);
        ChatLog = At(Edge, fieldTop - Gap - ChatLines * Line, ChatWidth, ChatLines * Line);
    }
}
