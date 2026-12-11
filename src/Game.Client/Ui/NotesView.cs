// The notes column (Notes.cs, Layout.Hud.cs): a line for each note in the top-right corner, the newest at the
// top, right-aligned, each fading out in its last second. What was taken up is "+5 earth", what was made
// "Made 2 torches"; no room for a drop, a tile too hard and what could not be made are said in a warning's
// colour. Every line is written as a sentence is: a capital to begin it, and an item's name in small letters
// after a count or a word (CraftingView names a recipe the same way).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class NotesView
{
    public static void Draw(IPainter painter, Lettering lettering, Layout layout, Notes notes)
    {
        int s = layout.Scale;
        Rect column = layout.Notes;
        double y = column.Y;
        foreach (NoteLine line in notes.Lines)
        {
            (string text, Rgba colour) = Said(line);
            double fade = Notes.Fade(line);
            foreach (string part in lettering.Wrap(text, column.W, s))
            {
                if (y + Layout.NoteLine * s > column.Bottom) return;
                lettering.Write(painter, part, column.Right - lettering.Measure(part, s), y + Layout.NoteLine * s - 3 * s, s, colour, fade);
                y += Layout.NoteLine * s;
            }
        }
    }

    /// <summary>What a line says, and in what colour.</summary>
    public static (string Text, Rgba Colour) Said(NoteLine line) => line.Kind switch
    {
        NoteKind.Took => ($"+{line.Count} {Items.Of(line.Item).TitleFor(line.Count).ToLowerInvariant()}", InterfaceArt.Letters),
        NoteKind.NoRoom => ($"No room for {Items.Of(line.Item).TitleFor(line.Count).ToLowerInvariant()}", InterfaceArt.Warning),
        NoteKind.Made => ($"Made {Items.Of(line.Item).Counted(line.Count)}", InterfaceArt.Letters),
        _ => (line.Text, InterfaceArt.Warning),
    };
}
