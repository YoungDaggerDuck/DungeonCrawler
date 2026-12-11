// The hotbar while the bag is shut (Layout.Hud.cs): its ten slots along the foot of the window, the one held
// with a pale rim, and above them for a moment the name of what is held (Interface.HeldName).

using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

public static class HotbarView
{
    public static void Draw(IPainter painter, Lettering lettering, ArtLibrary art, Layout layout, Bag bag, int held, Spot hover, string heldName, double heldFade)
    {
        SlotView.Draw(painter, lettering, art, layout, bag, 0, Bag.Hotbar, held, hover);
        if (heldName.Length == 0 || heldFade <= 0) return;
        int s = layout.Scale;
        double x = layout.HeldLine.CenterX - lettering.Measure(heldName, s) / 2;
        lettering.Write(painter, heldName, x, layout.HeldLine.Bottom - 2 * s, s, InterfaceArt.Letters, heldFade);
    }
}
