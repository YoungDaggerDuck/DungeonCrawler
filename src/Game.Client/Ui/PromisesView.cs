// What the player has said they will do, at the upper right corner while no window is open (Layout.Board.cs places it, Interface.Pledges.cs gathers it; decisions 0147 and 0156): what it is, how far it has come, and for whom. What lies somewhere has a compass whose needle points there until one is there; and what is done
// has one that points back to the tavern, while the player is not in it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class PromisesView
{
    static readonly Rgba goes = Rgba.Hex("#9ad84e"), panel = Palette.Stone[0].WithAlpha(190);

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GameSession session, ReadOnlySpan<Pledge> pledges)
    {
        Tavern tavern = session.Tavern;
        int s = layout.Scale;
        for (int k = 0; k < pledges.Length; k++)
        {
            ref readonly Pledge pledge = ref pledges[k];
            Rect at = layout.Promises[k];
            painter.FillRect(at.X, at.Y, at.W, at.H, panel);
            painter.FillRect(at.X, at.Y, at.W, s, InterfaceArt.PanelLight);
            painter.FillRect(at.X, at.Y, s, at.H, InterfaceArt.PanelLight);
            painter.FillRect(at.X, at.Bottom - s, at.W, s, InterfaceArt.PanelShade);
            painter.FillRect(at.Right - s, at.Y, s, at.H, InterfaceArt.PanelShade);

            double x = at.X + 25 * s, second = at.Y + 22 * s;
            lettering.Write(painter, pledge.Title, x, at.Y + 11 * s, s, InterfaceArt.Letters);
            string whose = Folks.Of(pledge.TakenBy).Name;
            lettering.Write(painter, whose, at.Right - 4 * s - lettering.Measure(whose, s), second, s, pledge.Ready ? InterfaceArt.Letters : InterfaceArt.Dim);
            bool away = pledge.At.Wide > 0 && !Within(session, pledge.At);
            if (pledge.Ready)
            {
                lettering.Write(painter, pledge.Kind == ErrandKind.Bring ? pledge.Count > 1 ? "take them to" : "take it to" : "go and tell", x, second, s, InterfaceArt.Gain);
                if (!tavern.Here && tavern.State is { } st)
                {
                    Compass(painter, art, at, BoardView.Way16(session, (st.X, st.Y, AmberhollowPlan.Wide, AmberhollowPlan.High)), s);
                    continue;
                }
            }
            else if (pledge.Kind == ErrandKind.Visit)
            {
                string steps = Figures.Of(BoardView.Steps(session, pledge.At));
                lettering.Write(painter, steps, x, second, s, goes);
                lettering.Write(painter, "steps", x + lettering.Measure(steps, s) + 3 * s, second, s, goes);
                Compass(painter, art, at, BoardView.Way16(session, pledge.At), s);
                continue;
            }
            else if (pledge.Count == 1 && !away) lettering.Write(painter, pledge.At.Wide > 0 ? "it is here" : "not yet", x, second, s, goes);
            else if (pledge.Count > 1)
            {
                double next = x;
                foreach (string word in (ReadOnlySpan<string>)[Figures.Of(pledge.Has), "of", Figures.Of(pledge.Count), pledge.What == Errands.Longest ? "cm" : ""])
                {
                    lettering.Write(painter, word, next, second, s, goes);
                    next += lettering.Measure(word, s) + 3 * s;
                }
            }
            else
            {
                string steps = Figures.Of(BoardView.Steps(session, pledge.At));
                lettering.Write(painter, steps, x, second, s, goes);
                lettering.Write(painter, "steps", x + lettering.Measure(steps, s) + 3 * s, second, s, goes);
            }
            if (away && !pledge.Ready)
            {
                Compass(painter, art, at, BoardView.Way16(session, pledge.At), s);
                continue;
            }
            switch (pledge.Kind)
            {
                case ErrandKind.Bring: SlotView.Icon(painter, art, layout, Items.Named(pledge.What)!.Id, new Rect(at.X + 2 * s, at.Y + 3 * s, 20 * s, 20 * s)); break;
                case ErrandKind.Slay:
                    // As much of it as there is room for: its face.
                    PixelCanvas beast = art.Creature(Creatures.Named(pledge.What)!.Id, Facing.Front).Colour;
                    int wide = Math.Min(20, beast.Width), high = Math.Min(20, beast.Height), left = (beast.Width - wide) / 2, top = Math.Max(0, (beast.Height - high) / 2);
                    painter.DrawImage(beast, left, top, wide, high, at.X + (12 - wide / 2) * s, at.Y + (13 - high / 2) * s, wide * s, high * s);
                    break;
                case ErrandKind.Deed when pledge.Picture.Length > 0: SlotView.Icon(painter, art, layout, Items.Named(pledge.Picture)!.Id, new Rect(at.X + 2 * s, at.Y + 3 * s, 20 * s, 20 * s)); break;
                case ErrandKind.Deed: TalkView.Icon(painter, art, TalkIcon.Note, at.X + 8 * s, at.Y + 9 * s, s); break;
                default: Compass(painter, art, at, 0, s); break;
            }
        }
    }

    // Whether the player is at a place, or as good as.
    static bool Within(GameSession session, (int X, int Y, int Wide, int High) place) => Rings.Within(session.Player.Body, place.X, place.Y, place.Wide, place.High, 2);

    static void Compass(IPainter painter, ArtLibrary art, Rect at, int way, int s) => painter.DrawImage(art.Compass(way), at.X + 4 * s, at.Y + 5 * s, CompassArt.Side * s, CompassArt.Side * s);
}
