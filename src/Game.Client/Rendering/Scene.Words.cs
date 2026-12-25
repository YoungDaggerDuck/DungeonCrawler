// Words over somebody's head are there to be read (Scene.cs is the hub): a bubble that would stick out of the window, or lie
// under the hearts in its corner, is moved in as far as it must be. It is done once the frame's view is known (Playing.Compose),
// for only then is it known where the window's edges are. Who says it may be a little way out of sight and still be read; whoever
// is further off takes their words along with them. Two that would lie over each other once they are moved in stand one under the other.

using System.Runtime.InteropServices;
using Engine;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>In art pixels: how far words are moved in at most, how far they keep from the window's edges and from the hearts, and how far from the hearts they begin to give way to them.</summary>
    public const double WordsMoved = 64, WordsKeep = 3, WordsGive = 24;

    /// <summary>How far two bubbles must lie over each other from side to side before the later is wholly under the other: it gives way as they meet, and does not jump.</summary>
    public const double WordsMeet = 14;

    // As many bubbles as are kept off each other in one frame; there are seldom more than three.
    const int WordsMost = 12;

    /// <summary>Moves this frame's words into the window: `corner` is what the interface shows in its top-left corner, in window pixels.</summary>
    public void HoldWords(in View view, Rect corner)
    {
        double right = (corner.X + corner.W + view.CamX) / view.S, foot = (corner.Y + corner.H + view.CamY) / view.S + WordsKeep;
        Span<Mark> marks = CollectionsMarshal.AsSpan(Marks);
        Span<int> order = stackalloc int[WordsMost];
        Span<double> was = stackalloc double[WordsMost];
        int many = 0;
        for (int k = 0; k < marks.Length; k++)
        {
            ref Mark mark = ref marks[k];
            if (!mark.Words) continue;
            double stood = mark.Y, x = Math.Clamp(mark.X, view.Left + WordsKeep, Math.Max(view.Left + WordsKeep, view.Right - WordsKeep - mark.Picture.Width));
            // The nearer the hearts, the lower it is kept, so that nothing jumps when it comes under them.
            double near = Math.Clamp((right + WordsGive - x) / WordsGive, 0, 1), top = Num.Lerp(view.Top + WordsKeep, Math.Max(view.Top + WordsKeep, foot), near);
            double y = Math.Clamp(mark.Y, top, Math.Max(top, view.Bottom - WordsKeep - mark.Picture.Height));
            mark.X += Math.Clamp(x - mark.X, -WordsMoved, WordsMoved);
            mark.Y += Math.Clamp(y - mark.Y, -WordsMoved, WordsMoved);
            if (many == WordsMost) continue;
            // From the highest down; of two moved in to the same height, whoever stands further up is over the other.
            int at = many++;
            for (; at > 0 && (marks[order[at - 1]].Y > mark.Y || marks[order[at - 1]].Y == mark.Y && was[at - 1] > stood); at--) (order[at], was[at]) = (order[at - 1], was[at - 1]);
            (order[at], was[at]) = (k, stood);
        }
        for (int k = 1; k < many; k++)
        {
            ref Mark mark = ref marks[order[k]];
            for (int n = 0; n < k; n++)
            {
                ref readonly Mark other = ref marks[order[n]];
                double over = Math.Min(mark.X + mark.Picture.Width, other.X + other.Picture.Width) - Math.Max(mark.X, other.X), under = other.Y + other.Picture.Height + 1 - mark.Y;
                if (over > 0 && under > 0 && mark.Y + mark.Picture.Height + 1 > other.Y) mark.Y += under * Math.Min(1, over / WordsMeet);
            }
        }
    }
}
