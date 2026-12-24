// What the player has promised on the tavern's board, at the upper right corner while no window is open (Layout.Board.cs places it; decision 0147): what it is, how far it has come, and for whom. A place to go to has a compass whose needle points there; and what is done has one that points back to the tavern, while the
// player is not in it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Ui;

public static class PromisesView
{
    static readonly Rgba goes = Rgba.Hex("#9ad84e"), panel = Palette.Stone[0].WithAlpha(190);

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GameSession session, double clock)
    {
        Tavern tavern = session.Tavern;
        if (tavern.State is not { } st) return;
        int s = layout.Scale, shown = 0;
        for (int k = 0; k < st.Notes.Count && shown < layout.PromisesShown; k++)
        {
            TavernNote note = st.Notes[k];
            if (!note.Taken) continue;
            Rect at = layout.Promises[shown++];
            painter.FillRect(at.X, at.Y, at.W, at.H, panel);
            painter.FillRect(at.X, at.Y, at.W, s, InterfaceArt.PanelLight);
            painter.FillRect(at.X, at.Y, s, at.H, InterfaceArt.PanelLight);
            painter.FillRect(at.X, at.Bottom - s, at.W, s, InterfaceArt.PanelShade);
            painter.FillRect(at.Right - s, at.Y, s, at.H, InterfaceArt.PanelShade);

            bool ready = tavern.Ready(note);
            double x = at.X + 25 * s, second = at.Y + 22 * s;
            lettering.Write(painter, BoardView.TitleOf(note), x, at.Y + 11 * s, s, InterfaceArt.Letters);
            string whose = Folks.Of(tavern.TakenBy(note)).Name;
            lettering.Write(painter, whose, at.Right - 4 * s - lettering.Measure(whose, s), second, s, ready ? InterfaceArt.Letters : InterfaceArt.Dim);
            if (ready)
            {
                lettering.Write(painter, note.Wish.Kind == TavernWishKind.Bring ? note.Count > 1 ? "take them to" : "take it to" : "go and tell", x, second, s, InterfaceArt.Gain);
                if (!tavern.Here)
                {
                    Compass(BoardView.Way16(session, (st.X, st.Y, AmberhollowPlan.Wide, AmberhollowPlan.High)));
                    continue;
                }
            }
            else if (note.Wish.Kind == TavernWishKind.Visit)
            {
                string steps = Figures.Of(BoardView.Steps(session, note.At));
                lettering.Write(painter, steps, x, second, s, goes);
                lettering.Write(painter, "steps", x + lettering.Measure(steps, s) + 3 * s, second, s, goes);
                Compass(BoardView.Way16(session, note.At));
                continue;
            }
            else
            {
                double at_ = x;
                foreach (string word in (ReadOnlySpan<string>)[Figures.Of(tavern.Has(note)), "of", Figures.Of(note.Count)])
                {
                    lettering.Write(painter, word, at_, second, s, goes);
                    at_ += lettering.Measure(word, s) + 3 * s;
                }
            }
            switch (note.Wish.Kind)
            {
                case TavernWishKind.Bring: SlotView.Icon(painter, art, layout, Items.Named(note.Wish.What)!.Id, new Rect(at.X + 2 * s, at.Y + 3 * s, 20 * s, 20 * s)); break;
                case TavernWishKind.Slay:
                    // As much of it as there is room for: its face.
                    PixelCanvas beast = art.Creature(Creatures.Named(note.Wish.What)!.Id, Facing.Front).Colour;
                    int wide = Math.Min(20, beast.Width), high = Math.Min(20, beast.Height), left = (beast.Width - wide) / 2, top = Math.Max(0, (beast.Height - high) / 2);
                    painter.DrawImage(beast, left, top, wide, high, at.X + (12 - wide / 2) * s, at.Y + (13 - high / 2) * s, wide * s, high * s);
                    break;
                default: Compass(0); break;
            }

            void Compass(int way) => painter.DrawImage(art.Compass(way), at.X + 4 * s, at.Y + 5 * s, CompassArt.Side * s, CompassArt.Side * s);
        }
    }
}
