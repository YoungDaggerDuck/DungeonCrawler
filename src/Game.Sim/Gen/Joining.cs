// Joining places by passages (decision 0019's joining, moved here unchanged by decision 0052): each place waiting in
// turn, the one nearest anything already joined first, is joined to the nearest joined place by a passage with a
// bend, across first or down first as chance has it, moved about a little. A passage must not cross what the caller
// says it may not (the start room, a structure); if the nearer bend does, the other is tried, then the next nearest
// joined place, and so on, and the first that goes clear is taken. So every place joined has a way in that can be
// walked. Each caller draws from a generator of its own: the plan's passages (Parts.Passages) are version 3's draws,
// one after another as they always were.

using Engine;

namespace Game.Gen;

public static class Joining
{
    /// <summary>
    /// Joins every place waiting to the places joined, nearest first, adding a passage for each to the list and
    /// each place to the joined as it is joined. A passage never crosses where crosses(x0, y0, x1, y1) says, unless no
    /// way goes clear, when it goes by a bend from the nearest joined place.
    /// </summary>
    public static void Join(Mulberry32 random, List<(int X, int Y)> joined, IEnumerable<(int X, int Y)> places, Func<int, int, int, int, bool> crosses, List<Passage> passages)
    {
        var waiting = new List<(int X, int Y)>(places);
        while (waiting.Count > 0)
        {
            // The place nearest anything joined. Ties go to the earlier.
            (long Far, int Place) best = (long.MaxValue, 0);
            for (int i = 0; i < waiting.Count; i++)
                for (int j = 0; j < joined.Count; j++)
                {
                    long dx = waiting[i].X - joined[j].X, dy = waiting[i].Y - joined[j].Y, far = dx * dx + dy * dy;
                    if (far < best.Far) best = (far, i);
                }
            (int X, int Y) next = waiting[best.Place];

            // By way of a bend: across first or down first, as chance has it, and moved about a little.
            bool acrossFirst = random.Below(2) == 0;
            int moveX = random.Between(-3, 3), moveY = random.Between(-3, 3), width = random.Between(2, 3);

            // From the nearest thing joined, by the bend chance chose; if that crosses, by the other bend; if that
            // does too, from the next nearest thing; and so on. The first that goes clear is taken.
            List<(int X, int Y)> from = [.. joined.OrderBy(j => Far2(j, next))]; // a stable sort: ties go to the earlier joined
            Passage? made = null;
            foreach ((int fx, int fy) in from)
            {
                foreach (bool across in new[] { acrossFirst, !acrossFirst })
                {
                    int bx = (across ? next.X : fx) + moveX, by = (across ? fy : next.Y) + moveY;
                    if (crosses(fx, fy, bx, by) || crosses(bx, by, next.X, next.Y)) continue;
                    made = new Passage(fx, fy, bx, by, next.X, next.Y, width);
                    break;
                }
                if (made != null) break;
            }
            (int nx, int ny) = from[0];
            passages.Add(made ?? new Passage(nx, ny, next.X + moveX, ny + moveY, next.X, next.Y, width));
            joined.Add(next);
            waiting.RemoveAt(best.Place);
        }
    }

    /// <summary>True if a straight line between two tiles, rounded to the nearest tile at every half step, passes a tile where near says.</summary>
    public static bool Crosses(int x0, int y0, int x1, int y1, Func<int, int, bool> near)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) * 2;
        for (int i = 0; i <= steps; i++)
        {
            // Whole numbers only: the point i / steps of the way along, rounded to the nearest tile.
            int x = steps == 0 ? x0 : x0 + Num.FloorDiv((x1 - x0) * 2 * i + steps, steps * 2);
            int y = steps == 0 ? y0 : y0 + Num.FloorDiv((y1 - y0) * 2 * i + steps, steps * 2);
            if (near(x, y)) return true;
        }
        return false;
    }

    static long Far2((int X, int Y) from, (int X, int Y) to) => (long)(to.X - from.X) * (to.X - from.X) + (long)(to.Y - from.Y) * (to.Y - from.Y);
}
