// The camera (engine guide §5.1). It belongs to the client: the simulation never asks about the window, the
// camera or the zoom. It eases after its target, unless the target has jumped far, and each frame it is placed
// on whole window pixels.
//
//   S = clamp(round(min(h / 250, w / 330)), 2, 12), then moved by zoom steps within 1 to 14,
//       and never under ceil(w / (2 · 16 · Shown)) nor ceil(h / (2 · 16 · Shown))
//
// which shows roughly 250 art pixels of height at any window size, and never the world farther than
// Spawning.Shown (28) tiles from the middle across or down: a window wider or taller than that allows is drawn a step
// larger rather than showing more, so that no window shows the band creatures come in (decision 0062).

using Engine;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed class Camera
{
    /// <summary>The middle of the view on the ground, in art pixels.</summary>
    public double X { get; private set; }
    public double Y { get; private set; }

    /// <summary>Steps of zoom the player has asked for, on top of the scale that fits the window.</summary>
    public int ZoomSteps { get; set; }

    /// <summary>A shake, in whole art pixels, added to where the view is placed this frame.</summary>
    public int ShakeX { get; set; }
    public int ShakeY { get; set; }

    /// <summary>Window pixels to one art pixel for a window of this size.</summary>
    public static int ScaleFor(int width, int height, int zoomSteps = 0)
    {
        int fit = Num.Clamp(Num.RoundToInt(Math.Min(height / 250.0, width / 330.0)), 2, 12);
        return Math.Max(Floor(width, height), Num.Clamp(fit + zoomSteps, 1, 14));
    }

    /// <summary>
    /// The least scale at which a window shows the world no farther than Spawning.Shown tiles from its middle, across
    /// or down; zoom steps never take it below this.
    /// </summary>
    public static int Floor(int width, int height)
    {
        const int across = 2 * World.TS * Spawning.Shown;
        return Math.Max(1, Math.Max((width + across - 1) / across, (height + across - 1) / across));
    }

    /// <summary>Puts the camera on a place at once.</summary>
    public void SnapTo(double x, double y) => (X, Y) = (x, y);

    /// <summary>
    /// Further than this from its target, in art pixels, the camera is put on it at once: the target has jumped
    /// (/go, waking at the start), and easing there would sweep the view over all the world between, painting
    /// it a screen a frame (decision 0048). Walking, the camera lags its target by a few pixels.
    /// </summary>
    public const double JumpsPast = 16 * World.TS;

    /// <summary>Eases towards a target over `seconds` of real time: x += (target − x) · (1 − exp(−9·dt)); from past JumpsPast, at once.</summary>
    public void Follow(double targetX, double targetY, double seconds)
    {
        if (Math.Abs(targetX - X) > JumpsPast || Math.Abs(targetY - Y) > JumpsPast)
        {
            SnapTo(targetX, targetY);
            return;
        }
        double ease = 1 - Math.Exp(-9 * seconds);
        X += (targetX - X) * ease;
        Y += (targetY - Y) * ease;
    }

    /// <summary>
    /// Where the target is drawn, from the middle of the screen, in window pixels: 0 but while a window of the
    /// interface covers the middle, when the target is drawn in the part of the screen left free (decision 0027).
    /// It eases there as the camera does.
    /// </summary>
    public double LeadX { get; private set; }
    public double LeadY { get; private set; }

    /// <summary>Puts where the target is drawn at a place at once: a window has just opened over where it was.</summary>
    public void SnapLead(double x, double y) => (LeadX, LeadY) = (x, y);

    /// <summary>Eases where the target is drawn towards a place, from the middle of the screen, in window pixels.</summary>
    public void Lead(double x, double y, double seconds)
    {
        double ease = 1 - Math.Exp(-9 * seconds);
        LeadX += (x - LeadX) * ease;
        LeadY += (y - LeadY) * ease;
    }

    /// <summary>This frame's view for a screen of this size.</summary>
    public View Frame(int width, int height)
    {
        int s = ScaleFor(width, height, ZoomSteps);
        return new View(width, height, s,
            Num.RoundToInt(X * s - width / 2.0 - LeadX) + ShakeX * s,
            Num.RoundToInt(Y * s - height / 2.0 - LeadY) + ShakeY * s);
    }
}
