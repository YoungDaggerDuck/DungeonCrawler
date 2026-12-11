// The chat (Chat.cs, Layout.Chat.cs). Open, it is a panel with the last lines of its log, the oldest at the
// top, and under it the line being typed with its caret. Shut, the last lines said show for a few seconds where
// the log would be, with no panel, and fade. What the player said is pale; the console's replies and what it
// found a cooler tone; its refusals the warning's colour.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

public static class ChatView
{
    public static void Draw(IPainter painter, Lettering lettering, Layout layout, Chat chat, double now)
    {
        int s = layout.Scale;
        Rect log = layout.ChatLog;
        if (chat.IsOpen)
        {
            BagView.Panel(painter, log.Inflate(s), s);
            BagView.Panel(painter, layout.ChatField, s);
        }
        // The lines that fit, the newest at the bottom, each broken to the log's width.
        var lines = new List<(string Text, Rgba Colour, double Fade)>();
        for (int i = chat.Log.Count - 1; i >= 0 && lines.Count < Layout.ChatLines; i--)
        {
            ChatLine line = chat.Log[i];
            double fade = chat.IsOpen ? 1 : Chat.FadeShut(line, now);
            if (fade <= 0) break;
            List<string> parts = lettering.Wrap(line.Text, log.W - 4 * s, s);
            for (int p = parts.Count - 1; p >= 0 && lines.Count < Layout.ChatLines; p--)
                lines.Add((parts[p], Colour(line.Answer), fade));
        }
        double y = log.Bottom;
        foreach ((string text, Rgba colour, double fade) in lines)
        {
            lettering.Write(painter, text, log.X + 2 * s, y - 3 * s, s, colour, fade);
            y -= Layout.Line * s;
        }
        if (!chat.IsOpen) return;
        Rect field = layout.ChatField;
        LineEditor editor = chat.Line;
        double baseline = field.Bottom - 3 * s, x = field.X + 3 * s;
        // A line longer than the field shows its end, where the caret is.
        string shown = editor.Text;
        int from = 0;
        while (from < editor.Caret && lettering.Measure(shown[from..editor.Caret], s) > field.W - 7 * s) from++;
        shown = shown[from..];
        lettering.Write(painter, shown, x, baseline, s, InterfaceArt.Letters);
        double caret = x + lettering.Measure(editor.Text[from..editor.Caret], s);
        if (Math.Floor(now * 2) % 2 == 0) painter.FillRect(Math.Round(caret / s) * s, field.Y + 2 * s, s, field.H - 4 * s, InterfaceArt.Letters);
    }

    static Rgba Colour(NoteKind? answer) => answer switch
    {
        NoteKind.Refused => InterfaceArt.Warning,
        NoteKind.Reply or NoteKind.Found => InterfaceArt.Answer,
        _ => InterfaceArt.Letters,
    };
}
