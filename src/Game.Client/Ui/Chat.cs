// The chat (engine guide §9): a log of what was said and answered, and a line to type into (LineEditor.cs).
// Lines that begin with a / are commands of the developer's console, sent to the session as orders; other
// lines are only shown. The console's answers come back as notes and are logged here. While the chat is shut,
// the last lines show for a few seconds and then fade.

using Game.Sim;

namespace Game.Ui;

public sealed class Chat
{
    /// <summary>How many lines the log keeps, and for how long a line shows once the chat is shut (its last second fading).</summary>
    public const int Kept = 50;
    public const double ShownShut = 10, Fades = 1;

    readonly List<ChatLine> log = [];

    public bool IsOpen { get; private set; }
    public LineEditor Line { get; } = new();

    /// <summary>What of the line shows in its field, kept between frames (ChatView).</summary>
    public LineFit Fitting { get; } = new();

    /// <summary>Every line kept, the oldest first.</summary>
    public IReadOnlyList<ChatLine> Log => log;

    /// <summary>Opens the chat, with the line begun as given ("/" when it was opened by the / key).</summary>
    public void Open(string begun = "")
    {
        IsOpen = true;
        Line.Set(begun);
    }

    public void Shut() => IsOpen = false;

    /// <summary>Adds a line to the log, said at a moment of the interface's clock.</summary>
    public void Add(string text, NoteKind? answer, double at)
    {
        log.Add(new ChatLine(text, answer, at));
        if (log.Count > Kept) log.RemoveRange(0, log.Count - Kept);
    }

    /// <summary>How much of a line shows while the chat is shut: all of it for a while after it was said, then fading.</summary>
    public static double FadeShut(ChatLine line, double now) => Math.Clamp((line.At + ShownShut - now) / Fades, 0, 1);
}
