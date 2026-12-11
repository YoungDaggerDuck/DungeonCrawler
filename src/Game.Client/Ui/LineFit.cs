// What of a line typed into shows in its field (ChatView and TitleView draw it; Chat keeps one, and TitleMenu
// one for each of its lines): the part about the
// caret, from the first character that lets the caret show to the last that fits after it, and where the caret
// is in it. It is kept while the line, its caret, the room and the scale are the same, and worked out from the
// line's running width (Lettering.Pens) in one walk when one of them changes, not each frame. An instance, not
// a static: nothing static changes after start-up (guide §2).

namespace Game.Ui;

public sealed class LineFit
{
    Lettering? keptFor;
    string keptText = "";
    int keptCaret = -1, keptScale;
    double keptRoom;
    (string Part, double Caret) kept = ("", 0);
    readonly List<double> pens = [];

    /// <summary>
    /// The part of the line typed that fits a room as wide as given, in window pixels, with the caret in it, and
    /// where the caret is from the part's start.
    /// </summary>
    public (string Part, double Caret) Fit(Lettering lettering, LineEditor editor, double room, int s)
    {
        string text = editor.Text;
        int caret = editor.Caret;
        if (ReferenceEquals(keptFor, lettering) && keptText == text && keptCaret == caret && keptRoom == room && keptScale == s) return kept;
        (keptFor, keptText, keptCaret, keptRoom, keptScale) = (lettering, text, caret, room, s);
        lettering.Pens(text, s, pens);
        int from = 0;
        while (from < caret && pens[caret] - pens[from] > room) from++;
        while (from < caret && char.IsLowSurrogate(text[from])) from++;
        int to = caret;
        while (to < text.Length && pens[to + 1] - pens[from] <= room) to++;
        if (to < text.Length && to > from && char.IsLowSurrogate(text[to])) to--;
        return kept = (text[from..to], pens[caret] - pens[from]);
    }
}
