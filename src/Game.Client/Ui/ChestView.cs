// Draws the window of a chest that is open (Layout.Chest.cs places it, Interface.Chest.cs works it; decision 0169): the bag as it always is, and over it the chest, as one looks down into it (ChestPanelArt.cs), its name on its lid with the buttons beside it, and what lies in it. The first time a chest is opened what is in it comes into view a thing at a time, each dropping
// into its place, so that one sees what one has found; they can be taken from the first moment. Over a thing nothing else gives, a gleam passes now and then.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class ChestView
{
    /// <summary>How long after one another the things of a chest that is new drop into place, and how long each takes and how far it falls, in seconds and in art pixels.</summary>
    public const double Apart = 0.055, Falls = 0.13, From = 7;

    /// <summary>How often a gleam passes over a treasure, and how long it takes, in seconds.</summary>
    const double GleamEvery = 2.8, GleamTakes = 0.5;

    static readonly Rgba gleam = new(255, 255, 255, 150), gold = Rgba.Hex("#f1c152").WithAlpha(190);

    /// <summary>What a button does, for whoever holds the pointer over it: its name, and what comes of it.</summary>
    public static (string Name, string Says) Of(ChestButton button) => button switch
    {
        ChestButton.TakeAll => ("Take all", "Everything into your bag"),
        ChestButton.PutAll => ("Put all", "Your bag into the chest, all but the lowest row"),
        ChestButton.Alike => ("Quick stack", "Only what the chest has some of already"),
        _ => ("Sort", "Each kind together, in order"),
    };

    // Two of them say what they do by a picture: things alike going up into the chest, and a list put in order.
    static readonly string[] alike = ["##.##...#..", "##.##..###.", "......#####", "##.##...#..", "##.##...#.."], sort = ["#########", ".........", "######...", ".........", "###......"];

    /// <summary>`shownFor` is how long the window has been open, in seconds; `fresh`, whether this is the first time anybody looks into this chest.</summary>
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, ushort chest, int held, Spot hover, Spot focus, double shownFor, bool fresh, double clock)
    {
        int s = layout.Scale;
        bool captain = chest == Tiles.CaptainsChest;
        BagView.Inventory(painter, lettering, art, layout, bag, held, hover);
        Rect panel = layout.ChestPanel;
        painter.DrawImage(art.ChestPanel(captain, Layout.RowWide + 2 * Layout.Pad, Layout.ChestHigh, Layout.ChestLid), panel.X, panel.Y, panel.W, panel.H);
        lettering.Write(painter, Tiles.Of(chest).Title, layout.ChestName.X, layout.ChestName.Bottom - 2 * s, s, InterfaceArt.Letters);
        for (int i = 0; i < layout.ChestButtons.Length; i++)
        {
            Rect at = layout.ChestButtons[i];
            bool lit = hover == Spot.ChestButton(i) || focus == Spot.ChestButton(i);
            PauseView.Button(painter, at, s, lit);
            Rgba ink = lit ? InterfaceArt.Letters : InterfaceArt.Answer;
            if ((ChestButton)i is ChestButton.TakeAll or ChestButton.PutAll)
            {
                string word = Of((ChestButton)i).Name;
                lettering.Write(painter, word, Math.Round((at.CenterX - lettering.Measure(word, s) / 2) / s) * s, at.Bottom - 3 * s, s, ink);
            }
            else Sign(painter, (ChestButton)i == ChestButton.Alike ? alike : sort, at, s, ink);
        }

        for (int i = Bag.FirstChest; i < Bag.PastChest; i++)
        {
            Rect at = layout.Slots[i];
            painter.DrawImage(art.ChestWell(captain, hover == Spot.Slot(i)), at.X, at.Y, at.W, at.H);
        }
        for (int i = Bag.FirstChest; i < Bag.PastChest; i++)
        {
            if (bag[i].IsEmpty) continue;
            double t = fresh ? (shownFor - Apart * (i - Bag.FirstChest)) / Falls : 1;
            if (t <= 0) continue;
            Rect at = layout.Slots[i];
            if (t < 1)
            {
                painter.Alpha = 0.35 + 0.65 * t;
                SlotView.Icon(painter, art, layout, bag[i].Item, at.Offset(0, -Math.Round(From * (1 - t) * (1 - t)) * s));
                painter.Alpha = 1;
                continue;
            }
            SlotView.Icon(painter, art, layout, bag[i].Item, at);
            if (Hoards.IsTreasure(bag[i].Item)) Gleams(painter, art, bag[i].Item, at, clock + 0.21 * i, s);
        }
        for (int i = Bag.FirstChest; i < Bag.PastChest; i++)
            if (!bag[i].IsEmpty && (!fresh || shownFor >= Apart * (i - Bag.FirstChest) + Falls)) SlotView.Count(painter, lettering, layout, bag[i], layout.Slots[i]);
    }

    static void Sign(IPainter painter, string[] rows, Rect at, int s, Rgba ink)
    {
        double x = at.X + Math.Floor((at.W / s - rows[0].Length) / 2) * s, y = at.Y + Math.Floor((at.H / s - rows.Length) / 2) * s;
        for (int r = 0; r < rows.Length; r++)
            for (int c = 0, run; c < rows[r].Length; c += run)
            {
                bool on = rows[r][c] == '#';
                run = 1;
                while (c + run < rows[r].Length && rows[r][c + run] == '#' == on) run++;
                if (on) painter.FillRect(x + c * s, y + r * s, run * s, s, ink);
            }
    }

    // A thing nothing else gives: its slot is rimmed with gold, and light runs over it from its upper left.
    static void Gleams(IPainter painter, ArtLibrary art, ushort item, Rect at, double clock, int s)
    {
        painter.FillRect(at.X + s, at.Y, at.W - 2 * s, s, gold);
        painter.FillRect(at.X + s, at.Bottom - s, at.W - 2 * s, s, gold);
        painter.FillRect(at.X, at.Y + s, s, at.H - 2 * s, gold);
        painter.FillRect(at.Right - s, at.Y + s, s, at.H - 2 * s, gold);
        double t = (clock - Math.Floor(clock / GleamEvery) * GleamEvery) / GleamTakes;
        if (t >= 1) return;
        PixelCanvas icon = art.Item(item);
        double x0 = at.X + (Layout.SlotSize - icon.Width) / 2 * s, y0 = at.Y + (Layout.SlotSize - icon.Height) / 2 * s;
        int band = (int)(t * (icon.Width + icon.Height + 3));
        for (int y = 0; y < icon.Height; y++)
            for (int x = Math.Max(0, band - y - 2); x <= band - y && x < icon.Width; x++)
                if (icon.GetPixel(x, y).A > 0) painter.FillRect(x0 + x * s, y0 + y * s, s, s, gleam);
    }
}
