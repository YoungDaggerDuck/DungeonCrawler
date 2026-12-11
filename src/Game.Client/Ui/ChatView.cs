// The chat (Chat.cs, Layout.Chat.cs). Open, it is a panel with the last lines of its log, the oldest at the
// top, and under it the line being typed with its caret; a line longer than its field shows the part about the
// caret, clipped to the field (LineFit, which the chat keeps). Shut, the last lines said show for a few seconds where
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
        double y = log.Bottom;
        int shown = 0;
        for (int i = chat.Log.Count - 1; i >= 0 && shown < Layout.ChatLines; i--)
        {
            ChatLine line = chat.Log[i];
            double fade = chat.IsOpen ? 1 : Chat.FadeShut(line, now);
            if (fade <= 0) break;
            IReadOnlyList<(string Text, double Width)> parts = lettering.Wrap(line.Text, log.W - 4 * s, s);
            for (int p = parts.Count - 1; p >= 0 && shown < Layout.ChatLines; p--, shown++)
            {
                lettering.Write(painter, parts[p].Text, log.X + 2 * s, y - 3 * s, s, Colour(line.Answer), fade);
                y -= Layout.Line * s;
            }
        }
        if (!chat.IsOpen) return;
        Rect field = layout.ChatField;
        double baseline = field.Bottom - 3 * s, x = field.X + 3 * s;
        // A line longer than the field shows the part of it about the caret, and nothing past the field's edge.
        (string part, double caret) = chat.Fitting.Fit(lettering, chat.Line, field.W - 7 * s, s);
        lettering.Write(painter, part, x, baseline, s, InterfaceArt.Letters);
        if (Math.Floor(now * 2) % 2 == 0) painter.FillRect(Math.Round((x + caret) / s) * s, field.Y + 2 * s, s, field.H - 4 * s, InterfaceArt.Letters);
    }

    static Rgba Colour(NoteKind? answer) => answer switch
    {
        NoteKind.Refused => InterfaceArt.Warning,
        NoteKind.Reply or NoteKind.Found => InterfaceArt.Answer,
        _ => InterfaceArt.Letters,
    };
}
