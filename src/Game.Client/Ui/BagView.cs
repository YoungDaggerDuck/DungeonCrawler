// The open bag (Layout.Bag.cs): a panel round the hotbar's row and the three rows above it, its title, and the
// name of the slot pointed at or focused in the title row, right-aligned. Its slots are drawn as the hotbar's
// are (SlotView.cs).

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Ui;

public static class BagView
{
    public const string Title = "Bag";

    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, int held, Spot hover, Spot named)
    {
        int s = layout.Scale;
        Panel(painter, layout.BagPanel, s);
        Rect divider = layout.BagDivider;
        painter.FillRect(divider.X, divider.Y, divider.W, divider.H, InterfaceArt.PanelShade);
        SlotView.Draw(painter, lettering, art, layout, bag, 0, Bag.Slots, held, hover);
        Rect title = layout.BagTitle;
        double baseline = title.Bottom - 3 * s;
        lettering.Write(painter, Title, title.X, baseline, s, InterfaceArt.Letters);
        if (named.Kind == SpotKind.Slot && !bag[named.Index].IsEmpty)
        {
            string name = Items.Of(bag[named.Index].Item).Title;
            lettering.Write(painter, name, title.Right - lettering.Measure(name, s), baseline, s, InterfaceArt.Answer);
        }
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
