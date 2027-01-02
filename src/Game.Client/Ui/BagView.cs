// The open bag (Layout.Bag.cs; decision 0251), in frames of oak: the inventory, a frame with no title round the hotbar's row and the three rows above it, with a pocket on its head for arrows and bullets and one for coins; and to its right the mirror, with its two tabs: whoever plays, twice as large
// as they are in the world and dressed as they are, in a glass, with what they wear round it and what all of that adds up to under it; or the skills. An empty slot that takes only some things shows the faint shape of what goes in it. All slots are drawn as the hotbar's are (SlotView.cs). (Crafting, to
// its left, is CraftingView.cs.)

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Rendering;
using Game.Sim;

namespace Game.Ui;

public static class BagView
{
    /// <summary>The tabs' words, in the order of the layout's tabs.</summary>
    public static readonly string[] TabWords = ["Gear", "Skills"];

    /// <summary>What the button over the bag says, and what it does (decision 0208).</summary>
    public const string PutAwayWords = "Put away", PutAwaySays = "Q: into chests near that hold the same";

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, Player player, GearSums sums, int held, Spot hover, bool skills, double clock)
    {
        int s = layout.Scale;
        Inventory(painter, lettering, art, layout, bag, held, hover);
        if (layout.ChestsNear)
        {
            // A little chest on a button of its own, beside the coins.
            bool lit = hover.Kind == SpotKind.PutAway;
            Rect at = layout.PutAway;
            Plate(painter, at, s, lit);
            painter.DrawImage(art.Interface(InterfacePicture.FromChest), at.X + (at.W / s - InterfaceArt.FromChestWide) / 2 * s, at.Y + (at.H / s - InterfaceArt.FromChestHigh) / 2 * s, InterfaceArt.FromChestWide * s, InterfaceArt.FromChestHigh * s);
        }

        Frame(painter, art, layout.PagePanel, s);
        for (int t = 0; t < layout.Tabs.Length; t++)
        {
            Rect tab = layout.Tabs[t];
            bool shown = (t == 1) == skills;
            Plate(painter, tab, s, lit: shown || hover == new Spot(SpotKind.Tab, t));
            lettering.Write(painter, TabWords[t], tab.CenterX - lettering.Measure(TabWords[t], s) / 2, tab.Bottom - 3 * s, s, shown ? InterfaceArt.Letters : InterfaceArt.Dim);
        }
        if (skills)
        {
            SkillsView.Draw(painter, lettering, layout, player);
            return;
        }
        InGlass(painter, art, layout, player, clock);
        SlotView.Draw(painter, lettering, art, layout, bag, Bag.FirstGear, Bag.PastGear, -1, hover);
        for (int g = Bag.FirstGear; g < Bag.PastGear; g++)
            if (bag[g].IsEmpty) Shape(painter, art, layout, g, ShapeOf(Bag.WearOf(g)));
        // How much armour all of it is, in a shield, in the one place no slot takes.
        PixelCanvas shield = art.Interface(InterfacePicture.Shield);
        Rect sum = layout.ArmourSum;
        double left = sum.X + (Layout.SlotSize - shield.Width) / 2 * s, top = sum.Y + (Layout.SlotSize - shield.Height) / 2 * s;
        painter.DrawImage(shield, left, top, shield.Width * s, shield.Height * s);
        string armour = Figures.Of(bag.Armour);
        lettering.Write(painter, armour, Math.Round((left + shield.Width * s / 2.0 - lettering.Measure(armour, s) / 2) / s) * s, top + 12 * s, s, InterfaceArt.Letters);

        // And what all of it adds up to: as many lines as there is room for, and if there are more, that there are.
        Rect told = layout.Sums;
        int rows = Math.Min((int)(told.H / s) / SumLine, sums.Count);
        for (int i = 0; i < rows; i++)
        {
            double y = told.Y + (7 + i * SumLine) * s;
            bool more = i == rows - 1 && sums.Count > rows;
            (string word, string says) = more ? (AndMore, "") : sums[i];
            lettering.Write(painter, word, told.X + s, y, s, InterfaceArt.Answer);
            lettering.Write(painter, says, told.Right - s - lettering.Measure(says, s), y, s, InterfaceArt.Letters);
        }
    }

    // How far one line of what it adds up to is from the next, in art pixels; and what the last says where there are more.
    const int SumLine = 9;
    const string AndMore = "and more ...";

    /// <summary>All that is worn adds up to, on a card beside the mirror: for whoever points at the few lines of it there is room for.</summary>
    public static void SumsCard(IPainter painter, Lettering lettering, Layout layout, GearSums sums)
    {
        int s = layout.Scale;
        double word = 0, says = 0;
        for (int i = 0; i < sums.Count; i++) (word, says) = (Math.Max(word, lettering.Measure(sums[i].Word, s)), Math.Max(says, lettering.Measure(sums[i].Says, s)));
        double wide = word + says + 20 * s, high = (sums.Count * Layout.Line + 6) * s;
        var card = new Rect(layout.PagePanel.X - wide - 2 * s, Math.Max(2 * s, Math.Min(layout.Sums.Y, layout.Height - high - 2 * s)), wide, high);
        Card(painter, card, s);
        for (int i = 0; i < sums.Count; i++)
        {
            double y = card.Y + (9 + i * Layout.Line) * s;
            lettering.Write(painter, sums[i].Word, card.X + 5 * s, y, s, InterfaceArt.Answer);
            lettering.Write(painter, sums[i].Says, card.Right - 5 * s - lettering.Measure(sums[i].Says, s), y, s, InterfaceArt.Letters);
        }
    }

    // Whoever plays, in the glass: as they stand in the world, turned to us, twice as large, on the floor of it. They blink.
    static void InGlass(IPainter painter, ArtLibrary art, Layout layout, Player player, double clock)
    {
        int s = layout.Scale;
        Rect at = layout.Glass;
        painter.DrawImage(art.Interface(InterfacePicture.Glass), at.X, at.Y, at.W, at.H);
        FigureLook look = Scene.LookOf(player);
        // (With its eyes shut first, and over that, but while it blinks, with them open: both are drawn each frame, so that a blink makes nothing new.)
        Picture figure = art.Figure(look, Heading.South, FigurePose.Stand), shut = art.Figure(look, Heading.South, FigurePose.Shut);
        double x = at.X + (OakArt.GlassWide / 2 - 2 * figure.OriginX) * s, y = at.Bottom - (7 + 2 * figure.OriginY) * s;
        painter.Save();
        painter.ClipRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s);
        painter.FillRect(at.X + 8 * s, at.Bottom - 9 * s, 25 * s, 4 * s, Palette.Ink.WithAlpha(80));
        painter.FillRect(at.X + 11 * s, at.Bottom - 10 * s, 19 * s, 6 * s, Palette.Ink.WithAlpha(80));
        painter.DrawImage(shut.Colour, x, y, shut.Colour.Width * 2 * s, shut.Colour.Height * 2 * s);
        if (clock % 4.3 >= 0.13) painter.DrawImage(figure.Colour, x, y, figure.Colour.Width * 2 * s, figure.Colour.Height * 2 * s);
        if (figure.Glow is { } glow) painter.DrawImage(glow, x, y, glow.Width * 2 * s, glow.Height * 2 * s);
        painter.Restore();
    }

    /// <summary>The inventory alone, without the mirror: the hotbar's row and the three over it, and its two pockets.</summary>
    public static void Inventory(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, int held, Spot hover)
    {
        int s = layout.Scale;
        // (The pockets first: the bag's own frame stands over their feet.)
        Frame(painter, art, layout.LoadsPocket with { H = layout.LoadsPocket.H + 4 * s }, s, thin: true);
        Frame(painter, art, layout.CoinsPocket with { H = layout.CoinsPocket.H + 4 * s }, s, thin: true);
        Name(painter, lettering, LoadsWord, layout.LoadsName, s);
        Name(painter, lettering, CoinsWord, layout.CoinsName, s);
        Frame(painter, art, layout.BagPanel, s);
        Rect divider = layout.BagDivider;
        painter.FillRect(divider.X, divider.Y, divider.W, s, Palette.Wood[1]);
        painter.FillRect(divider.X, divider.Y + s, divider.W, divider.H - s, Palette.Wood[0]);
        SlotView.Draw(painter, lettering, art, layout, bag, 0, Bag.Slots, held, hover);
        SlotView.Draw(painter, lettering, art, layout, bag, Bag.FirstLoad, Bag.AllSlots, -1, hover);
        for (int i = Bag.FirstLoad; i < Bag.AllSlots; i++)
            if (bag[i].IsEmpty) Shape(painter, art, layout, i, Bag.IsCoin(i) ? InterfacePicture.ShapeCoin : InterfacePicture.ShapeLoad);
    }

    static void Shape(IPainter painter, ArtLibrary art, Layout layout, int slot, InterfacePicture which)
    {
        int s = layout.Scale;
        PixelCanvas shape = art.Interface(which);
        Rect at = layout.Slots[slot];
        int side = (int)Math.Round(at.W / s);
        painter.DrawImage(shape, at.X + (side - shape.Width) / 2 * s, at.Y + (side - shape.Height) / 2 * s, shape.Width * s, shape.Height * s);
    }

    /// <summary>What is written over the smaller slots.</summary>
    public const string LoadsWord = "Ammo", CoinsWord = "Coins";

    // A name over a few slots, in small letters, from the first of them on.
    static void Name(IPainter painter, Lettering lettering, string word, Rect at, int s) => lettering.Write(painter, word, at.X, at.Bottom - 2 * s, SlotView.Small(s), InterfaceArt.Answer);

    /// <summary>What an empty slot of those that take only some things is for, in words; nothing for one that takes anything.</summary>
    public static string NameOf(int slot) => Bag.IsCoin(slot) ? "Coins" : Bag.IsLoad(slot) ? "Arrows and bullets" : Bag.WearOf(slot) switch
    {
        Wear.Head => "Head", Wear.Body => "Body", Wear.Legs => "Legs", Wear.Trinket => "Accessory", Wear.Ring => "Ring", Wear.Artifact => "Artifact", _ => "",
    };

    /// <summary>The faint shape an empty gear slot shows, of what it takes.</summary>
    public static InterfacePicture ShapeOf(Wear wear) => wear switch
    {
        Wear.Head => InterfacePicture.ShapeHead,
        Wear.Body => InterfacePicture.ShapeBody,
        Wear.Legs => InterfacePicture.ShapeLegs,
        Wear.Trinket => InterfacePicture.ShapeTrinket,
        Wear.Ring => InterfacePicture.ShapeRing,
        _ => InterfacePicture.ShapeArtifact,
    };

    /// <summary>The same for a card that lies over other panels for a moment: nothing of them is seen through it.</summary>
    public static void Card(IPainter painter, Rect at, int s)
    {
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, Palette.Stone[0]);
        Panel(painter, at, s);
    }

    /// <summary>A frame of oak of any size, brass where its beams meet, round a dark board (OakArt.cs); a thinner one for a pocket.</summary>
    public static void Frame(IPainter painter, ArtLibrary art, Rect at, int s, bool thin = false)
    {
        int thick = thin ? OakArt.Thin : OakArt.Thick, t = thick * s;
        painter.FillRect(at.X + t, at.Y + t, at.W - 2 * t, at.H - 2 * t, OakArt.Board);
        painter.FillRect(at.X + t, at.Y + t, at.W - 2 * t, s, OakArt.BoardShade);
        painter.FillRect(at.X + t, at.Y + t, s, at.H - 2 * t, OakArt.BoardShade);
        PixelCanvas across = art.Interface(thin ? InterfacePicture.ThinAcross : InterfacePicture.OakAcross), down = art.Interface(thin ? InterfacePicture.ThinDown : InterfacePicture.OakDown), corner = art.Interface(thin ? InterfacePicture.ThinCorner : InterfacePicture.OakCorner);
        foreach (double y in (ReadOnlySpan<double>)[at.Y, at.Bottom - t])
            for (double x = at.X; x < at.Right; x += OakArt.Long * s)
            {
                double long_ = Math.Min(OakArt.Long, (at.Right - x) / s);
                painter.DrawImage(across, 0, 0, long_, thick, x, y, long_ * s, t);
            }
        foreach (double x in (ReadOnlySpan<double>)[at.X, at.Right - t])
            for (double y = at.Y; y < at.Bottom; y += OakArt.Long * s)
            {
                double long_ = Math.Min(OakArt.Long, (at.Bottom - y) / s);
                painter.DrawImage(down, 0, 0, thick, long_, x, y, t, long_ * s);
            }
        foreach (double x in (ReadOnlySpan<double>)[at.X, at.Right - t])
            foreach (double y in (ReadOnlySpan<double>)[at.Y, at.Bottom - t]) painter.DrawImage(corner, x, y, t, t);
    }

    /// <summary>A tab or a small button on a frame of oak: a plate, its head and left side lit, and lighter where it is the one shown or pointed at.</summary>
    public static void Plate(IPainter painter, Rect at, int s, bool lit)
    {
        painter.FillRect(at.X, at.Y, at.W, at.H, lit ? OakArt.RowLit : OakArt.Row);
        painter.FillRect(at.X, at.Y, at.W, s, lit ? Palette.Wood[4] : Palette.Wood[2]);
        painter.FillRect(at.X, at.Y, s, at.H, lit ? Palette.Wood[4] : Palette.Wood[2]);
        painter.FillRect(at.X, at.Bottom - s, at.W, s, lit ? Palette.Wood[1] : Palette.Wood[0]);
        painter.FillRect(at.Right - s, at.Y, s, at.H, lit ? Palette.Wood[1] : Palette.Wood[0]);
    }

    /// <summary>A panel of any size: indigo, its rim lit along the top and left and in shade along the bottom and right, its corners cut.</summary>
    public static void Panel(IPainter painter, Rect at, int s)
    {
        painter.FillRect(at.X + s, at.Y + s, at.W - 2 * s, at.H - 2 * s, InterfaceArt.PanelFill);
        painter.FillRect(at.X + s, at.Y, at.W - 2 * s, s, InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Y + s, s, at.H - 2 * s, InterfaceArt.PanelLight);
        painter.FillRect(at.X + s, at.Bottom - s, at.W - 2 * s, s, InterfaceArt.PanelShade);
        painter.FillRect(at.Right - s, at.Y + s, s, at.H - 2 * s, InterfaceArt.PanelShade);
    }
}
