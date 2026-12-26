// Whoever walks with the player, under the player's own hearts (Layout.Hud.cs places it; decision 0148), as it was shown to the owner on 24 December 2026: their face, their name, for how long they are still paid, and hearts of their own. Beaten, their face has its eyes shut and there are no hearts until they are up again.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class FriendView
{
    /// <summary>How many hearts of theirs are shown: a heart is an equal share of their health.</summary>
    public const int Hearts = 8;

    static readonly Rgba panel = Palette.Stone[0].WithAlpha(150), back = Rgba.Hex("#4a3038");

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GameSession session, double clock)
    {
        if (session.Company.With is not { } f) return;
        int s = layout.Scale;
        Rect at = layout.Friend, face = layout.FriendFace;
        painter.FillRect(at.X, at.Y, at.W, at.H, panel);
        // Their head and shoulders as they stand, from the top of their hat down.
        painter.FillRect(face.X, face.Y, face.W, face.H, InterfaceArt.PanelLight);
        painter.FillRect(face.X + s, face.Y + s, face.W - 2 * s, face.H - 2 * s, back);
        FolkPictures own = art.Folk.Of(f.Kind.Who);
        FolkPictures.Look head = own.Of(SpotWay.South, f.Act is FriendAct.Down || clock % 4.3 < 0.13 ? FolkAct.Shut : FolkAct.Stand);
        int rows = Layout.FriendSide - 3, from = Math.Max(0, head.OriginX - (Layout.FriendSide / 2 - 1)), columns = Math.Min(head.Colour.Width - from, Layout.FriendSide - 2 - Math.Max(0, Layout.FriendSide / 2 - 1 - head.OriginX));
        painter.DrawImage(head.Colour, from, 0, columns, rows, face.CenterX - (head.OriginX - from) * s, face.Y + 2 * s, columns * s, rows * s);

        double x = face.Right + 4 * s, line = at.Y + 9 * s;
        string name = Folks.Of(f.Kind.Who).Name;
        lettering.Write(painter, name, x, line, s, InterfaceArt.Letters);
        // How long yet: days while it is more than one, then hours.
        double left = Math.Max(0, f.Until - session.Tavern.Hours);
        bool days = left > 24.5;
        string many = Figures.Of((int)Math.Ceiling(days ? left / 24 : left)), unit = days ? "days" : left > 1 ? "hours" : "hour";
        double wide = lettering.Measure(many, s) + 2 * s + lettering.Measure(unit, s), right = at.Right - 4 * s - wide;
        if (left > 0 && f.Act != FriendAct.Leaves)
        {
            TalkView.Icon(painter, art, TalkIcon.Moon, right - 8 * s, at.Y + 3 * s, s, 0.8);
            lettering.Write(painter, many, right, line, s, left < 2 ? InterfaceArt.Warning : InterfaceArt.Dim);
            lettering.Write(painter, unit, right + lettering.Measure(many, s) + 2 * s, line, s, InterfaceArt.Dim);
        }

        // Their hearts, small, each empty, half or whole.
        double share = f.Health / f.MaxHealth * Hearts;
        for (int i = 0; i < Hearts; i++)
        {
            double full = Math.Clamp(share - i, 0, 1);
            painter.DrawImage(art.Talk(full > 0.6 ? TalkIcon.SmallHeart : full > 0.1 ? TalkIcon.SmallHalf : TalkIcon.SmallEmpty), x + 8 * i * s, at.Y + 14 * s, 7 * s, 6 * s);
        }
    }
}
