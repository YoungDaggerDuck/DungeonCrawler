// The notes column (Notes.cs, Layout.Hud.cs): a line for each note in the top-right corner, the newest at the
// top, right-aligned, each fading out in its last second. What was taken up is "+5 Earth"; no room for a drop
// and a tile too hard are said in a warning's colour.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

public static class NotesView
{
    public static void Draw(IPainter painter, Lettering lettering, Layout layout, Notes notes)
    {
        int s = layout.Scale;
        Rect column = layout.Notes;
        double y = column.Y;
        for (int n = 0; n < notes.Lines.Count; n++)
        {
            NoteLine line = notes.Lines[n];
            (string text, Rgba colour) = Said(line);
            double fade = Notes.Fade(line);
            IReadOnlyList<(string Text, double Width)> parts = lettering.Wrap(text, column.W, s);
            for (int p = 0; p < parts.Count; p++)
            {
                if (y + Layout.NoteLine * s > column.Bottom) return;
                lettering.Write(painter, parts[p].Text, column.Right - parts[p].Width, y + Layout.NoteLine * s - 3 * s, s, colour, fade);
                y += Layout.NoteLine * s;
            }
        }
    }

    /// <summary>What a line says, and in what colour.</summary>
    public static (string Text, Rgba Colour) Said(NoteLine line) => (line.Said(), line.Kind switch
    {
        NoteKind.Took => InterfaceArt.Letters,
        NoteKind.LevelUp => InterfaceArt.Gain,
        _ => InterfaceArt.Warning,
    });
}
