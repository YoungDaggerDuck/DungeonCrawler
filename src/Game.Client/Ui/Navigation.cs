// The gamepad's focus moving between the things of the interface by where they are on the screen (engine guide
// §9: the gamepad works every window). From the thing focused, a press of the d-pad goes to the nearest thing
// whose middle lies that way: the distance along the way counts once and the distance across it twice, so the
// focus keeps to its row or column. Ties go to the first in the layout's order, and nothing wraps round.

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
            if (along <= 0.5) continue;
            double cost = along + 2 * across;
            if (cost < bestCost - 1e-9)
            {
                (best, bestCost) = (spot, cost);
            }
        }
        return best;
    }
}
