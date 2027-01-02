// The camera (engine guide §5.1). It belongs to the client: the simulation never asks about the window, the
// camera or the zoom. It keeps to its target, and each frame it is placed on whole window pixels.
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
    /// Keeps the camera on a place, this frame and every other: whoever is followed stays where they are on the screen, to the pixel, and the world goes by. Until decision 0248 it eased after them and lagged by some pixels, so that a pointer held still slid toward the feet of whoever walked; the owner,
    /// 31 December 2026: "I knew the camera was the issue! Just fix that so camera is snappy!" Only where a scene has them look at something (the old cherry, from a cushion) it goes there slowly, and comes back.
    /// </summary>
    public void Follow(double targetX, double targetY, double lookX, double lookY, double seconds)
    {
        double ease = 1 - Math.Exp(-9 * seconds);
        (looksX, looksY) = (looksX + (lookX - looksX) * ease, looksY + (lookY - looksY) * ease);
        if (lookX == 0 && lookY == 0 && Math.Abs(looksX) + Math.Abs(looksY) < 0.2) (looksX, looksY) = (0, 0);
        SnapTo(targetX + looksX, targetY + looksY);
    }

    // How far off its place it looks just now.
    double looksX, looksY;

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
            Num.RoundToInt(X * s) - width / 2 - Num.RoundToInt(LeadX) + ShakeX * s,
            Num.RoundToInt(Y * s) - height / 2 - Num.RoundToInt(LeadY) + ShakeY * s);
    }
}
