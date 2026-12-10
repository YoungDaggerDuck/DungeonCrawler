// Draws the hotbar from its layout (HotbarLayout.cs): each slot, what is in it and how many, and the slot held.
// Its art is pixel art at the interface's own whole-number scale. A count is text with a dark outline, so it
// reads over anything (engine guide §9).

using Engine;
using Engine.Graphics;
using Engine.Text;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public sealed class HotbarView(ArtLibrary art, Font font)
{
    PixelCanvas? slot, held;

    // A slot: a dark panel with a rim, lit along its top and left. The one held has a bright rim.
    static PixelCanvas Slot(bool isHeld)
    {
        const int size = HotbarLayout.SlotSize;
        var picture = new PixelCanvas(size, size);
        Rgba fill = Palette.Ink.WithAlpha(isHeld ? (byte)215 : (byte)170);
        Rgba light = isHeld ? Palette.Bone[3] : Palette.Stone[3], dark = isHeld ? Palette.Bone[2] : Palette.Stone[1];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                bool corner = (x == 0 || x == size - 1) && (y == 0 || y == size - 1);
                if (corner) continue;
                bool rim = x == 0 || y == 0 || x == size - 1 || y == size - 1;
                picture.SetPixel(x, y, !rim ? fill : x == 0 || y == 0 ? light : dark);
            }
        }
        return picture;
    }

    public void Draw(Renderer2D renderer, HotbarLayout layout, Player player)
    {
        slot ??= Slot(false);
        held ??= Slot(true);
        int s = layout.Scale;
        for (int i = 0; i < layout.Slots.Length; i++)
        {
            Rect at = layout.Slots[i];
            renderer.DrawImage(i == player.Slot ? held : slot, at.X, at.Y, at.W, at.H);
            ItemStack stack = player.Hotbar[i];
            if (stack.IsEmpty) continue;

            PixelCanvas icon = art.Item(stack.Item);
            // In the middle of the slot, on a whole pixel of the interface's art.
            double ix = at.X + (HotbarLayout.SlotSize - icon.Width) / 2 * s, iy = at.Y + (HotbarLayout.SlotSize - icon.Height) / 2 * s;
            renderer.DrawImage(icon, ix, iy, icon.Width * s, icon.Height * s);

            if (Items.Of(stack.Item).Stack <= 1) continue;
            string count = stack.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
            double size = 8 * s, tx = at.Right - 2 * s - font.Measure(count, size), ty = at.Bottom - 2 * s;
            renderer.StrokeText(font, count, tx, ty, size, Palette.Ink, s);
            renderer.FillText(font, count, tx, ty, size, Palette.Bone[3]);
        }
    }
}
