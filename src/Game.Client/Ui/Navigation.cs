// The gamepad's focus moving between the things of the interface by where they are on the screen (engine guide
// §9: the gamepad works every window). From the thing focused, a press of the d-pad goes to the nearest thing
// whose middle lies that way: the distance along the way counts once and the distance across it twice, so the
// focus keeps to its row or column, and what is in the same row or column at all comes before what is not; and a thing of the same window (the crafting window, or the bag and its
// page) before any of another, so that the focus leaves a window only where nothing of it lies that way. Ties
// go to the first in the layout's order, and nothing wraps round.

using Engine;

namespace Game.Ui;

public static class Navigation
{
    /// <summary>The thing the focus moves to from `from` by a step of (dx, dy), each −1, 0 or 1; `from` itself if there is nothing that way.</summary>
    public static Spot Next(Spot from, int dx, int dy, Layout layout, IReadOnlyList<Spot> focusable)
    {
        if (focusable.Count == 0) return from;
        if (!focusable.Contains(from)) return focusable[0];
        Rect here = layout.RectOf(from);
        Spot best = from;
        double bestCost = double.MaxValue;
        foreach (Spot spot in focusable)
        {
            if (spot == from) continue;
            Rect there = layout.RectOf(spot);
            double ax = there.CenterX - here.CenterX, ay = there.CenterY - here.CenterY;
            double along = ax * dx + ay * dy, across = Math.Abs(ax * dy - ay * dx);
            if (along <= 0.5 || along <= Overlap(here, there, dy != 0)) continue;
            double cost = along + 2 * across + (Beside(here, there, dy != 0) ? 0 : OffLine * layout.Scale) + (InCrafting(spot) != InCrafting(from) ? OtherWindow : 0);
            if (cost < bestCost - 1e-9)
            {
                (best, bestCost) = (spot, cost);
            }
        }
        return best;
    }

    // A thing in the same row, a little higher or lower than another because it is smaller (the slots for arrows and coins beside the bag's), does not lie up or down from it: their middles are to be farther apart than half of the smaller.
    static double Overlap(Rect a, Rect b, bool down) => (down ? Math.Min(a.H, b.H) : Math.Min(a.W, b.W)) / 2 + 0.5;

    // A thing in the same row or column, however far along it, comes before one of another a little nearer: over from one of the bag's two pockets to the other, and not down into the bag.
    const double OffLine = 100;

    static bool Beside(Rect a, Rect b, bool down) => down ? a.X < b.Right && b.X < a.Right : a.Y < b.Bottom && b.Y < a.Bottom;

    // What going to another window costs more than any way within one.
    const double OtherWindow = 1e6;

    static bool InCrafting(Spot spot) => spot.Kind is SpotKind.Recipe or SpotKind.CraftFold or SpotKind.CraftSort;
}
