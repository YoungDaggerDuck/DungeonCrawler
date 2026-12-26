// What the session told the player, as the heads-up display shows it (engine guide §9): the notes column in
// the top-right corner. The session raises notes as they happen (Game.Sim's Note.cs); this keeps the lines on
// real time, so they fade while paused too. What was taken up (or made) of one item a moment apart is one line
// that counts up ("+5 earth"); a note said again while it shows is not shown twice. A level gained is a note
// here too, in a tone of its own (NotesView). The console's answers go to the chat instead (Chat.cs).

using Game.Sim;

namespace Game.Ui;

public sealed class Notes
{
    /// <summary>Seconds a line is shown, the last of which it fades through; and how close together takings are added up.</summary>
    public const double Shown = 4, Fades = 1, AddsWithin = 2;

    readonly List<NoteLine> lines = [];

    /// <summary>The lines shown, the newest first, at most as many as the column holds.</summary>
    public IReadOnlyList<NoteLine> Lines => lines;

    /// <summary>Takes in a note the session raised. Notes for the chat are not taken here.</summary>
    public void Take(in Note note)
    {
        if (note.Kind is not (NoteKind.Took or NoteKind.NoRoom or NoteKind.TooHard or NoteKind.Made or NoteKind.CannotMake or NoteKind.LevelUp or NoteKind.Spared or NoteKind.Told)) return;
        bool adds = note.Kind is NoteKind.Took or NoteKind.Made;
        NoteLine? same = null;
        foreach (NoteLine l in lines)
            if (l.Kind == note.Kind && l.Item == note.Item && l.Text == note.Text && (!adds || l.Age <= AddsWithin))
            {
                same = l;
                break;
            }
        if (same != null)
        {
            if (adds) same.Count += note.Count;
            else same.Count = note.Count;
            same.Age = 0;
            lines.Remove(same);
            lines.Insert(0, same);
            return;
        }
        lines.Insert(0, new NoteLine(note.Kind, note.Item, note.Count, note.Text));
        if (lines.Count > Layout.NotesShown) lines.RemoveRange(Layout.NotesShown, lines.Count - Layout.NotesShown);
    }

    /// <summary>A frame's real seconds go by.</summary>
    public void Tick(double seconds)
    {
        foreach (NoteLine line in lines) line.Age += seconds;
        lines.RemoveAll(l => l.Age >= Shown);
    }

    /// <summary>How much of a line is still shown, from 1 down to 0 over its last second.</summary>
    public static double Fade(NoteLine line) => Math.Clamp((Shown - line.Age) / Fades, 0, 1);
}
