// The pages behind the map, as the interface works them (Interface.cs is the hub; decision 0156): what people have asked for, and the fish one has caught. J opens the first of them, M the map; a click on a tab turns to its page, and so do Tab, the numbers and the gamepad's shoulders. On a page the pointer, the arrows or the gamepad's
// cross choose what is looked at. Nothing here is an order: whether an errand is shown at the corner of the screen decides nothing in the world.

using Engine;
using Engine.Input;
using Game.Sim;
using Microsoft.Xna.Framework.Input;

namespace Game.Ui;

public sealed partial class Interface
{
    /// <summary>The page that is open, or was last.</summary>
    public BookPage Page { get; private set; }

    /// <summary>Which of what is on the page is looked at: a line of errands, a fish; −1 for none.</summary>
    public int BookChosen => bookChosen;
    int bookChosen = -1;
    BookView? book;

    /// <summary>Which sheet of what has been netted is open: BookView.ToASheet of them to each.</summary>
    public int Sheet { get; private set; }
    static int Sheets => (Game.Content.Netted.Count + BookView.ToASheet - 1) / BookView.ToASheet;

    // What is under the pointer on a page: a tab, one of what is on it, or the button that shows an errand at the corner.
    (int Tab, int One, bool Button) BookAt(int x, int y)
    {
        for (int k = 0; k < Layout.BookTabs.Length; k++)
            if (Pages(k) && Layout.BookTabs[Slot(k)].Contains(x, y)) return (k, -1, false);
        if (Page == BookPage.Errands && Layout.ErrandShows.Contains(x, y)) return (-1, -1, true);
        Rect[] cells = Page switch { BookPage.Errands => Layout.ErrandRows, BookPage.Flowers => Layout.FlowerCells, _ => Layout.FishCells };
        if (Page != BookPage.Map)
            for (int k = 0; k < cells.Length; k++)
                if (cells[k].Contains(x, y)) return (-1, Page == BookPage.Netted ? k + Sheet * BookView.ToASheet : k, false);
        if (Page == BookPage.Fish)
            for (int k = 0; k < Layout.TackleCells.Length; k++)
                if (Layout.TackleCells[k].Contains(x, y)) return (-1, cells.Length + k, false);
        return (-1, -1, false);
    }

    /// <summary>True for a page there is: the flowers' are there once Agnete has lent the player her book.</summary>
    public bool Pages(int page) => page is (int)BookPage.Map or (int)BookPage.Errands or (int)BookPage.Fish || page == (int)BookPage.Flowers && session is { Herbal.Lent: true } || page == (int)BookPage.Netted && session is { Nets.Kinds: > 0 };

    /// <summary>Which tab from the left is a page's: they stand side by side, with no gap for one there is not.</summary>
    public int Slot(int page)
    {
        int slot = 0;
        for (int k = 0; k < page; k++) if (Pages(k)) slot++;
        return slot;
    }

    void TurnTo(BookPage page)
    {
        if (page == Page) return;
        (Page, bookChosen) = (page, -1);
        Sound(UiSounds.Paper);
    }

    // A frame of the book's input, whichever page is open. It takes everything.
    Taken BookInput(InputState input, double seconds)
    {
        (int tab, int one, bool button) = BookAt(input.MouseX, input.MouseY);
        Hover = Spot.World;
        int turn = (input.Pressed(Keys.Tab) || input.Pressed(Buttons.RightShoulder) ? 1 : 0) - (input.Pressed(Buttons.LeftShoulder) ? 1 : 0);
        if (turn != 0)
        {
            int to = (int)Page;
            do to = (to + turn + Layout.BookTabs.Length) % Layout.BookTabs.Length;
            while (!Pages(to));
            TurnTo((BookPage)to);
        }
        for (int k = 0; k < Layout.BookTabs.Length; k++)
            if (Pages(k) && input.Pressed(NumberKeys[Slot(k)])) TurnTo((BookPage)k);
        if (tab >= 0)
        {
            if (input.Pressed(MouseButton.Left)) TurnTo((BookPage)tab);
        }
        else if (Page == BookPage.Map) return MapInput(input, seconds);

        if (Page != BookPage.Map)
        {
            int many = Page switch { BookPage.Errands => session!.Errands.Lines.Count, BookPage.Flowers => Layout.FlowerCells.Length, BookPage.Netted => Game.Content.Netted.Count, _ => Layout.FishCells.Length + Layout.TackleCells.Length };
            int across = Page switch { BookPage.Errands => 1, BookPage.Flowers => Layout.FlowerColumns, _ => Layout.FishColumns }, was = bookChosen;
            if (one >= 0 && one < many && (input.MouseMoved || input.Pressed(MouseButton.Left))) bookChosen = one;
            int dx = Step(Keys.Right, Keys.D, Buttons.DPadRight) - Step(Keys.Left, Keys.A, Buttons.DPadLeft), dy = Step(Keys.Down, Keys.S, Buttons.DPadDown) - Step(Keys.Up, Keys.W, Buttons.DPadUp);
            if (dx != 0 || dy != 0) bookChosen = bookChosen < 0 ? 0 : Math.Clamp(bookChosen + dx * (across > 1 ? 1 : 0) + dy * across, 0, many - 1);
            if (Page == BookPage.Netted)
            {
                // (The wheel turns the sheet, and so does a click on either arrow; and it goes along with whatever is looked at.)
                bool pressed = input.Pressed(MouseButton.Left);
                int leaf = (input.WheelNotches < 0 || pressed && Layout.SheetOn.Contains(input.MouseX, input.MouseY) ? 1 : 0) - (input.WheelNotches > 0 || pressed && Layout.SheetBack.Contains(input.MouseX, input.MouseY) ? 1 : 0), old = Sheet;
                Sheet = leaf != 0 ? Math.Clamp(Sheet + leaf, 0, Sheets - 1) : bookChosen >= 0 ? bookChosen / BookView.ToASheet : Sheet;
                if (Sheet != old)
                {
                    if (leaf != 0) bookChosen = -1;
                    was = bookChosen;
                    Sound(UiSounds.Paper);
                }
            }
            if (bookChosen < 0 && Page == BookPage.Errands) bookChosen = First();
            if (bookChosen != was && was >= 0) Sound(UiSounds.Click);
            // At the corner of the screen, or not.
            if (Page == BookPage.Errands && bookChosen >= 0 && session!.Errands.Lines[bookChosen] is { Taken: true } line && (button && input.Pressed(MouseButton.Left) || input.Pressed(Keys.E) || input.Pressed(Keys.Space) || input.Pressed(Buttons.A)))
            {
                line.Shown = !line.Shown;
                Sound(UiSounds.Click);
            }
        }
        return Taken.Pointer | Taken.Keyboard | Taken.Numbers | Taken.Wheel | Taken.Pad | Taken.Sticks | Taken.Interact;

        int Step(Keys key, Keys other, Buttons pad) => input.Repeated(key) || input.Repeated(other) || input.Repeated(pad) ? 1 : 0;

        // The first that is under way, else the first there is something to be asked in.
        int First()
        {
            IReadOnlyList<ErrandState> lines = session!.Errands.Lines;
            for (int k = 0; k < lines.Count; k++) if (lines[k].Taken) return k;
            for (int k = 0; k < lines.Count; k++) if (!lines[k].Over && session.Errands.Open(lines[k])) return k;
            return 0;
        }
    }
}
