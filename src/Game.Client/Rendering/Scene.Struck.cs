// How whoever is struck shows it (decision 0237; Scene.cs is the hub; the owner, 30 December 2026: "enemies blink white/red when hit"): white for a moment, then red, and a little of the red as it goes. It is the same for everybody and for whatever struck them; for how long, Fighting.FlashFor says.

using Engine.Graphics;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba StruckRed = Rgba.Hex("#ff4038");

    // What share of it is white, and until when it is all red.
    const double WhiteFor = 0.30, RedFor = 0.72;

    /// <summary>What is seen of a picture of somebody, and what of it shines, so long before they are themselves again.</summary>
    (PixelCanvas Colour, PixelCanvas? Glow) Struck(PixelCanvas of, PixelCanvas? glow, double left)
    {
        if (left <= 0) return (of, glow);
        double u = 1 - left / Fighting.FlashFor;
        // (A hint of it, and no more: it is seen on everybody, all the time.)
        if (u < WhiteFor && art.Tinted(of, Rgba.White, 0.46) is var pale) return (pale, art.Faint(pale, 0.5));
        return (art.Tinted(of, StruckRed, u < RedFor ? 0.29 : 0.12), glow);
    }

    // The same of one that is dying, which is over sooner than its dying is.
    static double StruckLeft(Mob mob) => mob.State == MobState.Dying ? Math.Max(Fighting.FlashFor * 0.30, Fighting.FlashFor - mob.StateTime) : mob.FlashFor;
}
