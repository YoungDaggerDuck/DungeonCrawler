// A line of the notes column as it is shown (Notes.cs): what it says and how long it has been shown.

using Game.Sim;

namespace Game.Ui;

public sealed class NoteLine(NoteKind kind, ushort item, int count, string text)
{
    public NoteKind Kind { get; } = kind;

    /// <summary>The item it is about (for Took and NoRoom), or none.</summary>
    public ushort Item { get; } = item;

    /// <summary>How many were taken up: notes of the same item a moment apart are added together.</summary>
    public int Count { get; set; } = count;

    /// <summary>The sentence, for those that are one; for the rest the view says it from the item and the count.</summary>
    public string Text { get; } = text;

    /// <summary>Seconds it has been shown, on real time.</summary>
    public double Age { get; set; }
}
