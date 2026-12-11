// The title menu drawn (TitleMenu.cs, Layout.Title.cs): over the cave it shows (Game.Client's Front), a veil;
// the game's name, large, in pale letters ringed dark like every label; and the main page's buttons, Continue
// veiled when there is no world to go on with; or the new-world page's panel, with its two lines, the caret
// blinking in the one typed into, what is wrong said in the warning's colour, and Begin and Back. The focus's
// warm corners show while the keys or the gamepad move it. Notices are in the band above the name.
using Engine;
using Engine.Graphics;
using Game.Art;

namespace Game.Ui;

public static class TitleView
{
    /// <summary>The new-world page's title.</summary>
    public const string NewWorldTitle = "New world";

    public static void Draw(IPainter painter, Lettering lettering, Layout layout, TitleMenu menu, Notices notices, double now)
    {
        int s = layout.Scale;
        painter.FillRect(0, 0, layout.Width, layout.Height, InterfaceArt.Veil);
        NoticeView.Draw(painter, lettering, layout, notices, layout.TitleNotices.Bottom);
        if (!menu.NewWorldPage)
        {
            Rect name = layout.TitleName;
            int large = s * Layout.NameLarge;
            lettering.Write(painter, TitleMenu.GameName, name.CenterX - lettering.Measure(TitleMenu.GameName, large) / 2, name.Bottom - 4 * s, large, InterfaceArt.Letters);
            for (int i = 0; i < layout.TitleButtons.Length; i++)
            {
                bool off = TitleMenu.MainButtons[i].Choice == TitleChoice.Continue && !menu.CanContinue;
                Button(painter, lettering, layout.TitleButtons[i], s, TitleMenu.MainButtons[i].Words, Lit(menu, Spot.TitleButton(i)) && !off, off);
            }
        }
        else
        {
            BagView.Panel(painter, layout.NewWorldPanel, s);
            Rect title = layout.NewWorldTitle;
            lettering.Write(painter, NewWorldTitle, title.X, title.Bottom - 3 * s, s, InterfaceArt.Letters);
            for (int i = 0; i < 2; i++)
            {
                Rect label = layout.TitleLabels[i], field = layout.TitleFields[i];
                lettering.Write(painter, TitleMenu.FieldLabels[i], label.X, label.Bottom - 3 * s, s, InterfaceArt.Answer);
                BagView.Panel(painter, field, s);
                LineEditor line = i == 0 ? menu.Name : menu.Seed;
                bool typing = menu.Typing && menu.Focus == Spot.TitleField(i);
                Write(painter, lettering, line, field, s, typing && Math.Floor(now * 2) % 2 == 0);
            }
            if (menu.Problem.Length > 0)
            {
                Rect problem = layout.TitleProblem;
                lettering.Write(painter, menu.Problem, problem.X, problem.Bottom - 2 * s, s, InterfaceArt.Warning);
            }
            for (int i = 0; i < layout.NewWorldButtons.Length; i++)
                Button(painter, lettering, layout.NewWorldButtons[i], s, TitleMenu.NewWorldWords[i], Lit(menu, Spot.NewWorldButton(i)), off: false);
        }
        if (menu.FocusShown && menu.Focus.Kind != SpotKind.World) PauseView.Corners(painter, layout.TitleRectOf(menu.Focus), s);
    }

    static bool Lit(TitleMenu menu, Spot spot) => menu.Hover == spot || (menu.FocusShown && menu.Focus == spot);

    static void Button(IPainter painter, Lettering lettering, Rect at, int s, string words, bool lit, bool off)
    {
        PauseView.Button(painter, at, s, lit);
        lettering.Write(painter, words, at.CenterX - lettering.Measure(words, s) / 2, at.Bottom - 3 * s, s, InterfaceArt.Letters);
        if (off) painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.Veil);
    }

    // A line typed into: as much of its end as fits, and the caret where it is.
    static void Write(IPainter painter, Lettering lettering, LineEditor line, Rect field, int s, bool caretShown)
    {
        string text = line.Text;
        int from = 0;
        while (from < line.Caret && lettering.Measure(text[from..line.Caret], s) > field.W - 7 * s) from++;
        string shown = text[from..];
        while (shown.Length > 0 && lettering.Measure(shown, s) > field.W - 6 * s) shown = shown[..^1];
        double x = field.X + 3 * s;
        lettering.Write(painter, shown, x, field.Bottom - 3 * s, s, InterfaceArt.Letters);
        double caret = x + lettering.Measure(text[from..line.Caret], s);
        if (caretShown) painter.FillRect(Math.Round(caret / s) * s, field.Y + 2 * s, s, field.H - 4 * s, InterfaceArt.Letters);
    }
}
