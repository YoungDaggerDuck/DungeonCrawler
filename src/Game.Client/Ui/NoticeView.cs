// Draws the notices (Notices.cs) in the band the layout gives them (Layout.Hud.cs): each a few lines of text
// ringed dark, so it reads over anything (engine guide §9), centred, the newest first. A notice fades out in
// its last second. Lines are broken between words to fit the band, and only whole lines that fit above any
// open window are drawn.

using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class NoticeView
{
    public static void Draw(IPainter painter, Lettering lettering, Layout layout, Notices notices, double bottom)
    {
        int s = layout.Scale, i = 0;
        double y = layout.Notices.Y;
        foreach (string text in notices.Showing)
        {
            double fade = notices.Fade(i++);
            foreach (string line in lettering.Wrap(text, layout.Notices.W, s))
            {
                if (y + Layout.Line * s > bottom) return;
                double x = layout.Notices.CenterX - lettering.Measure(line, s) / 2;
                lettering.Write(painter, line, x, y + Layout.Line * s - 2 * s, s, InterfaceArt.Letters, fade);
                y += Layout.Line * s;
            }
            y += 4 * s;
        }
    }
}
