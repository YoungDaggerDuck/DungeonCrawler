// The chat (Layout.cs is the hub): a log of the lines said and answered, and under it the line being typed,
// at the left edge, above the line that names what is held.

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The chat's width, how many lines its log shows, and the height of the line typed into, in art pixels.</summary>
    public const int ChatWide = 220, ChatLines = 8, FieldHigh = 12;

    /// <summary>The log of what was said and answered.</summary>
    public Rect ChatLog { get; private set; }

    /// <summary>The line typed into.</summary>
    public Rect ChatField { get; private set; }

    void PlaceChat()
    {
        int fieldTop = rowTop - Gap - Line - 3 - FieldHigh;
        ChatField = At(Edge, fieldTop, ChatWide, FieldHigh);
        ChatLog = At(Edge, fieldTop - Gap - ChatLines * Line, ChatWide, ChatLines * Line);
    }
}
