// Draws the card of what was just given (GiftCards.cs): over the hotbar, in the middle, the thing in a well, its name in gold (a fish's in the colour of how rare it is, and that and its length in words), and under that in a line or two what it is good for. It rises as it comes and sinks as it goes. Layout.Hud.cs says where; it never reaches up to the player.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;

namespace Game.Ui;

public static class GiftCardView
{
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, GiftCards cards)
    {
        double shown = cards.Shown;
        if (shown <= 0) return;
        int s = layout.Scale;
        GiftCard card = cards.Now;
        (ushort item, string title, string says) = card;
        const int edge = 5;
        double most = layout.GiftCard.W - (Layout.SlotSize + 3 * edge) * s;
        IReadOnlyList<(string Text, double Width)> lines = lettering.Wrap(says, most, s);
        double wide = lettering.Measure(title, s);
        foreach ((_, double width) in lines) wide = Math.Max(wide, width);
        int told = card.Told.Length > 0 ? 1 : 0;
        if (told > 0) wide = Math.Max(wide, lettering.Measure(card.Told, s));
        double w = Math.Ceiling(wide / s) * s + (Layout.SlotSize + 3 * edge) * s, h = Math.Max(Layout.SlotSize + 2 * edge, (lines.Count + 1 + told) * Layout.Line + 2 * edge) * s;
        double x = Math.Round((layout.GiftCard.CenterX - w / 2) / s) * s, y = layout.GiftCard.Bottom - h + Math.Round((1 - shown) * 10) * s;
        painter.Alpha = shown;
        BagView.Panel(painter, new Rect(x, y, w, h), s);
        PixelCanvas well = art.Interface(InterfacePicture.HeldWell);
        var slot = new Rect(x + edge * s, y + Math.Floor((h / s - Layout.SlotSize) / 2) * s, Layout.SlotSize * s, Layout.SlotSize * s);
        painter.DrawImage(well, slot.X, slot.Y, slot.W, slot.H);
        SlotView.Icon(painter, art, layout, item, slot);
        painter.Alpha = 1;
        double left = slot.Right + edge * s, baseline = y + (edge + Layout.Line - 3) * s;
        Rgba name = card.Grade is { } grade ? GradeInks.OnDark(grade) : Palette.Flame[4];
        lettering.Write(painter, title, left, baseline, s, name, shown);
        if (told > 0) lettering.Write(painter, card.Told, left, baseline + Layout.Line * s, s, name, shown);
        for (int k = 0; k < lines.Count; k++) lettering.Write(painter, lines[k].Text, left, baseline + (k + 1 + told) * Layout.Line * s, s, InterfaceArt.Letters, shown);
    }
}
