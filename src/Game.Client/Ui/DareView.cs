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
        // Three of them; and when it is not over after all, two with a crown on.
        bool crowned = Dare.IsCrowned(st);
        int wide = crowned ? SkullArt.CrownedWide : SkullArt.Wide, high = crowned ? SkullArt.CrownedHigh : SkullArt.High, from = crowned ? Dare.Crowned : 0, many = crowned ? Dare.Parts - Dare.Crowned : Dare.Crowned, apart = Apart + (crowned ? 4 : 0);
        int s = layout.Scale;
        Rect at = layout.Bindings;
        double left = Dare.Beaten(st) ? 0 : st.Him.Health;
        for (int k = 0; k < many; k++)
        {
            double share = Math.Clamp((left - Dare.LeftAfter(from + k)) / Dare.HoldsIn(from + k), 0, 1);
            int dark = (int)Math.Round((1 - share) * high);
            if (share < 1 && dark == 0) dark = 1;
            double x = at.X + (at.W / s - (apart * (many - 1) + wide)) / 2 * s + k * apart * s, y = at.Y - (high - SkullArt.High) * s;
            if (dark > 0) painter.DrawImage(art.Skull(false, crowned), 0, 0, wide, dark, x, y, wide * s, dark * s);
            if (dark < high) painter.DrawImage(art.Skull(true, crowned), 0, dark, wide, high - dark, x, y + dark * s, wide * s, (high - dark) * s);
        }
    }
}
