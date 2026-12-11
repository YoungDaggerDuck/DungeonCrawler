// The one line typed into the chat (Chat.cs): typing inserts at the caret; Backspace and Delete take out a
// character; Home and End, and the arrows, move the caret; Up and Down bring back lines sent before; Tab
// completes the last word, again and again through what it could be (Game.Sim's Commands.Complete); a paste
// puts in the clipboard's first line. Characters the interface's font cannot show are left out: printable
// ASCII for now. The keys that edit text come as characters, as FNA sends them (Engine.Fna's InputFrame).

namespace Game.Ui;

public sealed class LineEditor
{
    /// <summary>The longest a line may be, and how many sent lines are remembered.</summary>
    public const int Longest = 120, Remembered = 20;

    /// <summary>FNA's characters for the keys that edit text.</summary>
    public const char Home = (char)2, End = (char)3, Backspace = '\b', Tab = '\t', Enter = '\r', Delete = (char)127, Paste = (char)22;

    readonly List<string> sent = [];
    int recalling = -1;
    string draft = "";
    IReadOnlyList<string>? completions;
    int completion = -1;

    public string Text { get; private set; } = "";

    /// <summary>Where the caret is: the number of characters before it.</summary>
    public int Caret { get; private set; }

    /// <summary>Sets the line, the caret at its end.</summary>
    public void Set(string text)
    {
        Text = Printable(text);
        Caret = Text.Length;
        completions = null;
    }

    /// <summary>
    /// Takes what was typed in a frame. `paste` reads the clipboard when a paste is typed; `complete` gives
    /// what a line could be completed to when Tab is.
    /// </summary>
    public void Type(string typed, Func<string> paste, Func<string, IReadOnlyList<string>> complete)
    {
        foreach (char c in typed)
        {
            if (c != Tab) completions = null;
            switch (c)
            {
                case Backspace:
                    if (Caret > 0) (Text, Caret) = (Text.Remove(Caret - 1, 1), Caret - 1);
                    break;
                case Delete:
                    if (Caret < Text.Length) Text = Text.Remove(Caret, 1);
                    break;
                case Home: Caret = 0; break;
                case End: Caret = Text.Length; break;
                case Tab: Complete(complete); break;
                case Paste:
                    Insert(Printable(paste().Split('\n', '\r')[0]));
                    break;
                case Enter: break; // sending is the chat's, by the key
                default:
                    if (c >= ' ' && c <= '~') Insert(c.ToString());
                    break;
            }
        }
    }

    /// <summary>Moves the caret a character left or right.</summary>
    public void Move(int by) => Caret = Math.Clamp(Caret + by, 0, Text.Length);

    /// <summary>Brings back a line sent before: −1 the one before the one shown, 1 the one after, down to the line being typed.</summary>
    public void Recall(int way)
    {
        if (sent.Count == 0) return;
        if (recalling == -1)
        {
            if (way > 0) return;
            draft = Text;
            recalling = sent.Count;
        }
        recalling = Math.Clamp(recalling + way, 0, sent.Count);
        string line = recalling == sent.Count ? draft : sent[recalling];
        if (recalling == sent.Count) recalling = -1;
        Set(line);
    }

    /// <summary>Takes the line to send: it is remembered, and the line is empty after.</summary>
    public string Send()
    {
        string line = Text;
        if (line.Trim().Length > 0 && (sent.Count == 0 || sent[^1] != line))
        {
            sent.Add(line);
            if (sent.Count > Remembered) sent.RemoveAt(0);
        }
        (recalling, draft) = (-1, "");
        Set("");
        return line;
    }

    void Insert(string text)
    {
        int room = Longest - Text.Length;
        if (room <= 0 || text.Length == 0) return;
        text = text[..Math.Min(room, text.Length)];
        Text = Text.Insert(Caret, text);
        Caret += text.Length;
    }

    // Tab: the first completion of the line as typed, then the next each time Tab is pressed again.
    void Complete(Func<string, IReadOnlyList<string>> complete)
    {
        if (completions == null)
        {
            completions = complete(Text[..Caret]);
            completion = -1;
            draft = Text;
        }
        if (completions.Count == 0) return;
        completion = (completion + 1) % completions.Count;
        string line = completions[completion];
        Text = line;
        Caret = line.Length;
    }

    static string Printable(string text) => new([.. text.Where(c => c >= ' ' && c <= '~').Take(Longest)]);
}
