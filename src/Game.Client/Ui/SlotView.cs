// Slots of the bag as they are drawn, for the hotbar (HotbarView.cs) and the open bag (BagView.cs) alike: the
// wells first, then what is in them, then the counts, so that a row of slots is a few batches and not one for
// each slot. A slot's well is the held one's or the one under the pointer's; an item's picture sits in the
// middle of its slot on the interface's grid, and a count at its bottom right, in letters ringed dark.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class SlotView
{
    /// <summary>Draws the slots from `from` up to `to`, as a bag holds them.</summary>
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, int from, int to, int held, Spot hover)
    {
        PixelCanvas well = art.Interface(InterfacePicture.Well), heldWell = art.Interface(InterfacePicture.HeldWell), hoverWell = art.Interface(InterfacePicture.HoverWell);
        for (int i = from; i < to; i++)
        {
            Rect at = layout.Slots[i];
            PixelCanvas picture = i == held ? heldWell : hover == Spot.Slot(i) ? hoverWell : well;
            painter.DrawImage(picture, at.X, at.Y, at.W, at.H);
        }
        for (int i = from; i < to; i++)
            if (!bag[i].IsEmpty) Icon(painter, art, layout, bag[i].Item, layout.Slots[i]);
        for (int i = from; i < to; i++)
            if (!bag[i].IsEmpty) Count(painter, lettering, layout, bag[i], layout.Slots[i]);
    }

    /// <summary>An item's picture in the middle of a slot-sized place, on a whole pixel of the interface's art.</summary>
    public static void Icon(IPainter painter, ArtLibrary art, Layout layout, ushort item, Rect at)
    {
        int s = layout.Scale;
        PixelCanvas icon = art.Item(item);
        double x = at.X + (Layout.SlotSize - icon.Width) / 2 * s, y = at.Y + (Layout.SlotSize - icon.Height) / 2 * s;
        painter.DrawImage(icon, x, y, icon.Width * s, icon.Height * s);
    }

    /// <summary>How many there are, at the bottom right of a slot-sized place; nothing for what does not stack.</summary>
    public static void Count(IPainter painter, Lettering lettering, Layout layout, ItemStack stack, Rect at)
    {
        if (Items.Of(stack.Item).Stack <= 1) return;
        int s = layout.Scale;
        string count = stack.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
        lettering.Write(painter, count, at.Right - 2 * s - lettering.Measure(count, s), at.Bottom - 2 * s, s, InterfaceArt.Letters);
    }
}
