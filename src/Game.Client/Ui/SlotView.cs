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
        bool small = Bag.IsSmall(from);
        PixelCanvas well = art.Interface(small ? InterfacePicture.SmallWell : InterfacePicture.Well), heldWell = art.Interface(InterfacePicture.HeldWell), hoverWell = art.Interface(small ? InterfacePicture.SmallHoverWell : InterfacePicture.HoverWell);
        for (int i = from; i < to; i++)
        {
            Rect at = layout.Slots[i];
            PixelCanvas picture = i == held ? heldWell : hover == Spot.Slot(i) ? hoverWell : well;
            painter.DrawImage(picture, at.X, at.Y, at.W, at.H);
        }
        for (int i = from; i < to; i++)
            if (!bag[i].IsEmpty) Icon(painter, art, layout, bag[i].Item, layout.Slots[i]);
        for (int i = from; i < to; i++)
            if (!bag[i].IsEmpty) Count(painter, lettering, layout, bag[i], layout.Slots[i], bag.Gulped);
    }

    /// <summary>An item's picture in the middle of a slot-sized place, on a whole pixel of the interface's art; in a smaller one, the middle of what there is of it.</summary>
    public static void Icon(IPainter painter, ArtLibrary art, Layout layout, ushort item, Rect at)
    {
        int s = layout.Scale;
        int side = (int)Math.Round(at.W / s);
        PixelCanvas icon = side < Layout.SlotSize ? art.TrimmedItem(item) : art.Item(item);
        // (In a smaller one a pixel higher, so that the figures cover less of it.)
        double x = at.X + (side - icon.Width) / 2 * s, y = at.Y + ((side - icon.Height) / 2 - (side < Layout.SlotSize ? 1 : 0)) * s;
        painter.DrawImage(icon, x, y, icon.Width * s, icon.Height * s);
    }

    /// <summary>The scale of small letters: a step under the interface's own, where that can still be read.</summary>
    public static int Small(int scale) => scale > 2 ? scale - 1 : scale;

    /// <summary>How many there are, at the bottom right of a slot-sized place; nothing for what does not stack. In a smaller slot, in small figures.</summary>
    public static void Count(IPainter painter, Lettering lettering, Layout layout, ItemStack stack, Rect at, int gulped = 0)
    {
        // (Of a flask it is the gulps that are left in it: decision 0286.)
        int gulps = Items.Of(stack.Item).Gulps;
        if (Items.Of(stack.Item).Stack <= 1 && gulps == 0) return;
        int s = layout.Scale;
        string count = Figures.Of(gulps > 0 ? Math.Max(0, gulps - gulped) : stack.Count);
        int letters = at.W < Layout.SlotSize * s ? Small(s) : s, edge = letters == s ? 2 * s : s + letters / 2;
        lettering.Write(painter, count, at.Right - edge - lettering.Measure(count, letters), at.Bottom - edge, letters, InterfaceArt.Letters);
    }
}
