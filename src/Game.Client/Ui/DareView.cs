// What is left of the Stranger while he is up (decision 0149), where the stones of the waking stone are shown in the other great fight (Layout.Hud.cs): three birds' skulls (SkullArt.cs), a third of him each. The one that is being fought out of him goes dark from the crown down, and its eyes go out.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;

namespace Game.Ui;

public static class DareView
{
    /// <summary>How far one skull is from the next, in art pixels.</summary>
    const int Apart = 25;

    public static void Draw(IPainter painter, ArtLibrary art, Layout layout, DareState st)
    {
        const int wide = SkullArt.Wide, high = SkullArt.High;
        int s = layout.Scale;
        Rect at = layout.Bindings;
        double left = Dare.Beaten(st) ? 0 : st.Him.Health;
        for (int k = 0; k < Dare.Parts; k++)
        {
            double share = Math.Clamp((left - (Dare.Parts - 1 - k) * Dare.PartHolds) / Dare.PartHolds, 0, 1);
            int dark = (int)Math.Round((1 - share) * high);
            if (share < 1 && dark == 0) dark = 1;
            double x = at.X + (at.W / s - (Apart * (Dare.Parts - 1) + wide)) / 2 * s + k * Apart * s, y = at.Y;
            if (dark > 0) painter.DrawImage(art.Skull(false), 0, 0, wide, dark, x, y, wide * s, dark * s);
            if (dark < high) painter.DrawImage(art.Skull(true), 0, dark, wide, high - dark, x, y + dark * s, wide * s, (high - dark) * s);
        }
    }
}
