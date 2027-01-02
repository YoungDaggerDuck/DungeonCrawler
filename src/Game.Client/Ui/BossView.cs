// Draws the bars of the great foes one fights (BossBars.cs, decision 0253), at the head of the window (Layout.Hud.cs): a face on a round of brass (BossArt.cs), the name over the bar, and the bar, a trough in a frame of brass, filled with the foe's own colour: lit along its head, dark along its foot, a glint where it
// ends; what the last blow took is pale for a moment.

using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class BossView
{
    // In art pixels: how high the bar is, how far under its place's head it lies, and where in it what fills it begins and ends.
    const int High = 9, Under = 10, From = 15, To = 4;

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, BossBars bars)
    {
        int s = layout.Scale;
        for (int i = 0; i < layout.BossesShown && i < bars.Count; i++)
        {
            BossBar bar = bars[i];
            if (bar.Seen <= 0) continue;
            Rect at = layout.BossBar(i);
            double x = at.X, y = at.Y + Under * s, w = at.W;
            lettering.Write(painter, bar.Name, at.CenterX + 6 * s - lettering.Measure(bar.Name, s) / 2, at.Y + 7 * s, s, InterfaceArt.Letters, bar.Seen);
            painter.Alpha = bar.Seen;
            // The frame, its corners cut, and the trough.
            Fill(1, 0, w - 2 * s, s, OakArt.Brass[3]);
            Fill(0, 1, w, (High - 2) * s, OakArt.Brass[2]);
            Fill(1, High - 1, w - 2 * s, s, OakArt.Brass[1]);
            Fill(1, 1, w - 2 * s, (High - 2) * s, Palette.Wood[0]);
            Fill(From, 2, w - (From + To) * s, (High - 4) * s, BossArt.Empty);

            // What is left of each part, and what has just gone.
            Rgba[] tones = BossArt.Fill(bar.Look);
            int across = (int)(w / s) - From - To, begun = From;
            double before = 0;
            for (int k = 0; k < bar.Parts; k++)
            {
                before += bar.Weight[k];
                int ends = From + (int)Math.Round(across * before), run = ends - begun - (k < bar.Parts - 1 ? 1 : 0);
                int lit = (int)Math.Ceiling(run * bar.Left[k] - 1e-9), pale = (int)Math.Ceiling(run * bar.Pale[k] - 1e-9);
                if (pale > lit)
                {
                    Fill(begun + lit, 2, (pale - lit) * s, (High - 5) * s, BossArt.Gone);
                    Fill(begun + lit, High - 3, (pale - lit) * s, s, BossArt.GoneShade);
                }
                if (lit > 0)
                {
                    Fill(begun, 2, lit * s, s, tones[3]);
                    Fill(begun, 3, lit * s, (High - 6) * s, tones[2]);
                    Fill(begun, High - 3, lit * s, s, tones[1]);
                    if (lit < run) Fill(begun + lit - 1, 2, s, (High - 5) * s, tones[4]);
                }
                if (k < bar.Parts - 1) Line(ends - 1);
                begun = ends;
            }
            for (int m = 0; m < bar.Marks; m++) Line(From + (int)Math.Round(across * bar.At[m]));
            painter.DrawImage(art.Boss(bar.Look), x - 4 * s, y - 4 * s, BossArt.Medal * s, BossArt.Medal * s);
            painter.Alpha = 1;

            void Fill(int left, int down, double wide, double high, Rgba c) => painter.FillRect(x + left * s, y + down * s, wide, high, c);
            void Line(int left)
            {
                Fill(left, 1, s, (High - 3) * s, OakArt.Brass[2]);
                Fill(left, High - 2, s, s, OakArt.Brass[1]);
            }
        }
    }
}
