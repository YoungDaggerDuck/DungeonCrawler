// Draws the window for trading with somebody of the tavern (Layout.Trade.cs places it, Interface.Trade.cs works it; decision 0146): who sells and what they say, their wares with a price under each, dim where the coins do not reach; the player's own bag; and the card of what is looked at, large, with
// what it is good for and the buttons that buy or sell it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class TradeView
{
    static readonly Rgba[] blue = [Rgba.Hex("#2c2a48"), new(120, 140, 220, 20)];

    /// <summary>`looked` is what the card speaks of: a ware or a slot of the bag. `lit` is which of the buttons is under the pointer or the focus, −1 for none.</summary>
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, TalkView talk, Tavern tavern, Bag bag, int held, double letters, double clock, Spot looked, Spot hover, int lit)
    {
        if (tavern.State is not { } st || tavern.Shelf is not { } shelf) return;
        int s = layout.Scale, coins = bag.CountInSlots(Items.Coin);

        // Whoever sells.
        BagView.Panel(painter, layout.ShelfPanel, s);
        TalkView.Stage(painter, layout.ShelfFace, s);
        TalkView.Portrait(painter, art, layout.ShelfFace, shelf.Who, talk.Mood(st.You.Says, letters, clock, shelf.Who), s);
        talk.Name(painter, lettering, art, layout.ShelfName, tavern, st, shelf.Who, s);
        talk.Words(painter, lettering, layout.ShelfWords, st.You.Says, letters, s);
        PixelCanvas well = art.Interface(InterfacePicture.Well), chosen = art.Interface(InterfacePicture.HeldWell), over = art.Interface(InterfacePicture.HoverWell);
        for (int i = 0; i < shelf.Wares.Count && i < layout.WareWells.Length; i++)
        {
            Rect at = layout.WareWells[i];
            (ushort item, int price, int left) = shelf.Wares[i];
            painter.DrawImage(looked == Spot.Ware(i) ? chosen : hover == Spot.Ware(i) ? over : well, at.X, at.Y, at.W, at.H);
            painter.Alpha = left > 0 ? 1 : 0.25;
            SlotView.Icon(painter, art, layout, item, at);
            painter.Alpha = 1;
            if (left > 1) lettering.Write(painter, Figures.Of(left), at.Right - 2 * s - lettering.Measure(Figures.Of(left), s), at.Bottom - 2 * s, s, InterfaceArt.Letters);
            // Its price under it, in the middle.
            string figures = Figures.Of(price);
            double wide = lettering.Measure(figures, s) + 7 * s, x = Math.Round((at.CenterX - wide / 2) / s) * s;
            bool can = left > 0 && coins >= price;
            painter.Alpha = can ? 1 : 0.45;
            painter.DrawImage(art.Talk(TalkIcon.SmallCoin), x, at.Bottom + 3 * s, 5 * s, 5 * s);
            painter.Alpha = 1;
            lettering.Write(painter, figures, x + 7 * s, at.Bottom + 9 * s, s, can ? InterfaceArt.Gain : InterfaceArt.Dim);
        }

        // The bag, as it always is; what they give nothing for is veiled.
        BagView.Panel(painter, layout.BagPanel, s);
        painter.FillRect(layout.BagDivider.X, layout.BagDivider.Y, layout.BagDivider.W, layout.BagDivider.H, InterfaceArt.PanelShade);
        SlotView.Draw(painter, lettering, art, layout, bag, 0, Bag.Slots, looked.Kind == SpotKind.Slot ? looked.Index : -1, hover);
        for (int i = 0; i < Bag.Slots; i++)
            if (!bag[i].IsEmpty && bag[i].Item != Items.Coin && Tavern.Gives(shelf, bag[i].Item, bag[i].Count) == 0) painter.FillRect(layout.Slots[i].X + s, layout.Slots[i].Y + s, layout.Slots[i].W - 2 * s, layout.Slots[i].H - 2 * s, InterfaceArt.Veil);

        Card(painter, lettering, art, layout, shelf, bag, coins, looked, lit);
        TalkView.Purse(painter, lettering, art, layout.ShelfPanel.Right - 5 * s, layout.ShelfPanel.Y - 4 * s, coins, s);
    }

    static void Card(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, TavernShelf shelf, Bag bag, int coins, Spot looked, int lit)
    {
        int s = layout.Scale;
        Rect card = layout.CardPanel;
        BagView.Panel(painter, card, s);
        TalkView.Stage(painter, layout.CardStage, s, blue[0], blue[1]);
        ushort item = ItemOf(shelf, bag, looked);
        if (item != Items.None)
        {
            PixelCanvas big = art.Large(item, out int times);
            Rect stage = layout.CardStage;
            double w = big.Width * times * s, h = big.Height * times * s;
            painter.DrawImage(big, Math.Round((stage.CenterX - w / 2) / s) * s, Math.Round((stage.CenterY - h / 2) / s) * s, w, h);
            ItemKind kind = Items.Of(item);
            lettering.Write(painter, kind.Title, layout.CardName.X, layout.CardName.Bottom - 2 * s, s, InterfaceArt.Gain);
            IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(kind.Says, layout.CardWords.W, s);
            for (int k = 0; k < lines.Count && k < 4; k++) lettering.Write(painter, lines[k].Text, layout.CardWords.X, layout.CardWords.Y + ((k + 1) * Layout.Line - 1) * s, s, InterfaceArt.Letters);
            for (int i = 0; i < 2; i++)
                if (Offer(shelf, bag, coins, looked, i, out int count, out int price, out bool can)) Button(painter, lettering, art, layout.TradeButtons[i], looked.Kind == SpotKind.Ware, count, price, can, lit == i, s);
        }

        // What they are after.
        Rect wants = layout.CardWants;
        painter.FillRect(wants.X, wants.Y - 4 * s, wants.W, s, InterfaceArt.PanelShade);
        if (shelf.Wants != Items.None)
        {
            lettering.Write(painter, "Pays double for", wants.X, wants.Y + 7 * s, s, InterfaceArt.Warning);
            SlotView.Icon(painter, art, layout, shelf.Wants, new Rect(wants.X - 2 * s, wants.Y + 9 * s, Layout.SlotSize * s, Layout.SlotSize * s));
            lettering.Write(painter, Items.Of(shelf.Wants).TitleFor(2), wants.X + 20 * s, wants.Y + 22 * s, s, InterfaceArt.Letters);
        }
        Plain(painter, layout.TradeButtons[Layout.EnoughButton], s, lit == Layout.EnoughButton);
        Rect enough = layout.TradeButtons[Layout.EnoughButton];
        TalkView.Icon(painter, art, TalkIcon.Back, enough.X + 4 * s, enough.Y + 2 * s, s);
        lettering.Write(painter, "That is all", enough.X + 17 * s, enough.Bottom - 4 * s, s, lit == Layout.EnoughButton ? InterfaceArt.Letters : Palette.Stone[5]);
    }

    /// <summary>The item the card speaks of; Items.None for nothing.</summary>
    public static ushort ItemOf(TavernShelf shelf, Bag bag, Spot looked) => looked.Kind switch
    {
        SpotKind.Ware when looked.Index < shelf.Wares.Count => shelf.Wares[looked.Index].Item,
        SpotKind.Slot when looked.Index < Bag.Slots && !bag[looked.Index].IsEmpty => bag[looked.Index].Item,
        _ => Items.None,
    };

    /// <summary>What one of the card's first two buttons offers: to buy one, or five; to sell as few as they give a coin for, or all. False for no such offer.</summary>
    public static bool Offer(TavernShelf shelf, Bag bag, int coins, Spot looked, int button, out int count, out int price, out bool can)
    {
        (count, price, can) = (0, 0, false);
        if (looked.Kind == SpotKind.Ware && looked.Index < shelf.Wares.Count)
        {
            (_, int one, int left) = shelf.Wares[looked.Index];
            count = button == 0 ? 1 : Math.Min(5, left);
            if (button == 1 && count < 2) return false;
            price = one * count;
            can = left >= count && coins >= price;
            return true;
        }
        if (looked.Kind != SpotKind.Slot || looked.Index >= Bag.Slots || bag[looked.Index].IsEmpty || bag[looked.Index].Item == Items.Coin) return false;
        ushort item = bag[looked.Index].Item;
        int least = Tavern.LeastOf(shelf, item), many = bag[looked.Index].Count;
        if (least == 0) return false;
        count = button == 0 ? Math.Min(least, many) : many;
        if (button == 1 && many <= least) return false;
        price = Tavern.Gives(shelf, item, count, bag.Shore.Sells);
        can = price > 0;
        return true;
    }

    static void Button(IPainter painter, Lettering lettering, ArtLibrary art, Rect at, bool buys, int count, int price, bool can, bool lit, int s)
    {
        Plain(painter, at, s, lit && can);
        Rgba colour = !can ? Palette.Stone[3] : lit ? InterfaceArt.Letters : Palette.Stone[5];
        double x = at.X + 5 * s, y = at.Bottom - 4 * s;
        string verb = buys ? "Buy" : "Sell", many = Figures.Of(count), fetches = Figures.Of(price);
        lettering.Write(painter, verb, x, y, s, colour);
        lettering.Write(painter, many, x + lettering.Measure(verb, s) + 4 * s, y, s, colour);
        double wide = lettering.Measure(fetches, s);
        lettering.Write(painter, fetches, at.Right - 5 * s - wide, y, s, can ? InterfaceArt.Gain : InterfaceArt.Warning);
        TalkView.Icon(painter, art, TalkIcon.Coin, at.Right - 16 * s - wide, at.Y + 2 * s, s, can ? 1 : 0.4);
    }

    /// <summary>A button with nothing on it.</summary>
    public static void Plain(IPainter painter, Rect at, int s, bool lit)
    {
        painter.FillRect(at.X, at.Y, at.W, at.H, lit ? InterfaceArt.ButtonHover : InterfaceArt.ButtonFace);
        painter.FillRect(at.X, at.Y, at.W, s, lit ? Palette.Stone[4] : InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Y, s, at.H, lit ? Palette.Stone[4] : InterfaceArt.PanelLight);
        painter.FillRect(at.X, at.Bottom - s, at.W, s, Palette.Stone[0]);
        painter.FillRect(at.Right - s, at.Y, s, at.H, Palette.Stone[0]);
    }
}
