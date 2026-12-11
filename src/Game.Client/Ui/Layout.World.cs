// The part of the window left to the world (Layout.cs is the hub): where the player is drawn while a window of
// the interface is open, so that no window but the pause menu ever covers them (decision 0027). With the bag
// open it is the strip left of the inventory, under the hearts and the droplets (the strip on its right is
// Beside, where the crafting window stands); otherwise the whole window, since the chat stops short of the middle. The camera
// eases the player there and back (Camera.Lead, Playing.Compose).

using Engine;

namespace Game.Ui;

public sealed partial class Layout
{
    /// <summary>The part of the window where the world shows with these open: the player is drawn in its middle.</summary>
    public Rect Free(Open open)
    {
        if ((open & (Open.Bag | Open.Crafting)) == 0) return new Rect(0, 0, Width, Height);
        double top = Droplets.Bottom + Gap * Scale, right = BagPanel.X - Gap * Scale;
        return new Rect(Edge * Scale, top, Math.Max(0, right - Edge * Scale), Math.Max(0, Height - Edge * Scale - top));
    }
}
