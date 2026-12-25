// Words over somebody's head are there to be read (Scene.cs is the hub): a bubble that would stick out of the window, or lie
// under the hearts in its corner, is moved in as far as it must be. It is done once the frame's view is known (Playing.Compose),
// for only then is it known where the window's edges are. Who says it may be a little way out of sight and still be read; whoever
// is further off takes their words along with them.

using System.Runtime.InteropServices;
using Engine;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>In art pixels: how far words are moved in at most, how far they keep from the window's edges and from the hearts, and how far from the hearts they begin to give way to them.</summary>
    public const double WordsMoved = 64, WordsKeep = 3, WordsGive = 24;

    /// <summary>Moves this frame's words into the window: `corner` is what the interface shows in its top-left corner, in window pixels.</summary>
    public void HoldWords(in View view, Rect corner)
    {
        double right = (corner.X + corner.W + view.CamX) / view.S, foot = (corner.Y + corner.H + view.CamY) / view.S + WordsKeep;
        foreach (ref Mark mark in CollectionsMarshal.AsSpan(Marks))
        {
            if (!mark.Words) continue;
            double x = Math.Clamp(mark.X, view.Left + WordsKeep, Math.Max(view.Left + WordsKeep, view.Right - WordsKeep - mark.Picture.Width));
            // The nearer the hearts, the lower it is kept, so that nothing jumps when it comes under them.
            double near = Math.Clamp((right + WordsGive - x) / WordsGive, 0, 1), top = Num.Lerp(view.Top + WordsKeep, Math.Max(view.Top + WordsKeep, foot), near);
            double y = Math.Clamp(mark.Y, top, Math.Max(top, view.Bottom - WordsKeep - mark.Picture.Height));
            mark.X += Math.Clamp(x - mark.X, -WordsMoved, WordsMoved);
            mark.Y += Math.Clamp(y - mark.Y, -WordsMoved, WordsMoved);
        }
    }
}
