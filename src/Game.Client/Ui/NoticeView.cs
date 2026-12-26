// Draws the notices (Notices.cs) in the band the layout gives them (Layout.Hud.cs): each a few lines of text
// ringed dark, so it reads over anything (engine guide §9), centred, the newest first. A notice fades out in
// its last second. Lines are broken between words to fit the band, as evenly as they fit (Lettering.Wrap), and
// only whole lines that fit above any open window are drawn. They begin at the band's top, or under the name of a
// place while one shows (PlaceNameView.cs).

using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class NoticeView
{
    public static void Draw(IPainter painter, Lettering lettering, Layout layout, Notices notices, double bottom, double top)
    {
        int s = layout.Scale;
        double y = top;
        for (int i = 0; i < notices.Count; i++)
        {
            double fade = notices.Fade(i);
            IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(notices.TextOf(i), layout.Notices.W, s);
            for (int l = 0; l < lines.Count; l++)
            {
                if (y + Layout.Line * s > bottom) return;
                lettering.Write(painter, lines[l].Text, layout.Notices.CenterX - lines[l].Width / 2, y + Layout.Line * s - 2 * s, s, InterfaceArt.Letters, fade);
                y += Layout.Line * s;
            }
            y += 4 * s;
        }
    }
}
