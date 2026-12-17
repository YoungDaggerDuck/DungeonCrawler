// Joining places by passages (decision 0019's joining, moved here by decision 0052 and made sure by its first review):
// each place waiting in turn, the one nearest anything already joined first, is joined to a joined place by a passage
// with a bend, across first or down first as chance has it, moved about a little; failing that, by the same bends
// unmoved; each tried from the nearest joined place, then the next nearest, and so on. A passage is taken only if it
// can be walked: every tile of its centre line, and both tiles beside each diagonal step of it, are ones the Ways pass
// will open and nothing laid over them later walls (the caller's `opens`), and its bend is inside the caller's
// bounds. Where no bend goes clear and the caller asks it to seek, a way is found tile by tile inside the bounds,
// through tiles that open, and laid as passages along it. So every place joined has a way in that can be walked, and
// no passage is ever cut by what the Ways pass does not open or what a structure lays. A place no way reaches is
// joined to nothing (decision 0053: a structure may stand behind rock that can be dug): it becomes a joined place of
// its own, if the caller allows, and is given back.
//
// Each caller draws from a generator of its own, and every place draws the same numbers whether or not they are
// used, so what one place does moves nothing drawn for the next.

using Engine;

namespace Game.Gen;

public static class Joining
{
    /// <summary>
    /// Joins every place to the places joined, nearest first, adding the passages to the list and each place to the
    /// joined as it is joined; gives back the places no way reached. With roots, such a place is joined to nothing
    /// and becomes a joined place of its own, for the places after it to join. With seek, a place no bend joins is
    /// joined by a way found tile by tile, if there is one inside the bounds.
    /// </summary>
    public static List<(int X, int Y)> Join(Mulberry32 random, List<(int X, int Y)> joined, IEnumerable<(int X, int Y)> places,
        Func<int, int, bool> opens, (int X0, int Y0, int X1, int Y1) bounds, List<Passage> passages, bool roots = false, bool seek = false)
    {
        var waiting = new List<(int X, int Y)>(places);
        var unjoined = new List<(int X, int Y)>();
        while (waiting.Count > 0)
        {
            if (joined.Count == 0)
            {
                // Nothing to join to yet: the first place is the first joined.
                joined.Add(waiting[0]);
                waiting.RemoveAt(0);
                continue;
            }
            // The place nearest anything joined. Ties go to the earlier.
            (long Far, int Place) best = (long.MaxValue, 0);
            for (int i = 0; i < waiting.Count; i++)
                for (int j = 0; j < joined.Count; j++)
                {
                    long far = Nearest.Far(waiting[i].X, waiting[i].Y, joined[j].X, joined[j].Y);
                    if (far < best.Far) best = (far, i);
                }
            (int X, int Y) next = waiting[best.Place];
            waiting.RemoveAt(best.Place);

            // By way of a bend: across first or down first, as chance has it, and moved about a little.
            bool acrossFirst = random.Below(2) == 0;
            int moveX = random.Between(-3, 3), moveY = random.Between(-3, 3), width = random.Between(2, 3);

            // From the nearest thing joined, by the bend chance chose, then by the other, then by the two unmoved; then
            // from the next nearest, and so on. The first that can be walked is taken.
            List<(int X, int Y)> from = [.. joined.OrderBy(j => Nearest.Far(j.X, j.Y, next.X, next.Y))]; // stable: ties to the earlier joined
            Passage? made = null;
            foreach ((int fx, int fy) in from)
            {
                foreach ((bool across, int mx, int my) in (ReadOnlySpan<(bool, int, int)>)[(acrossFirst, moveX, moveY), (!acrossFirst, moveX, moveY), (acrossFirst, 0, 0), (!acrossFirst, 0, 0)])
                {
                    int bx = (across ? next.X : fx) + mx, by = (across ? fy : next.Y) + my;
                    if (bx < bounds.X0 || bx > bounds.X1 || by < bounds.Y0 || by > bounds.Y1) continue;
                    if (!Walkable(fx, fy, bx, by, opens) || !Walkable(bx, by, next.X, next.Y, opens)) continue;
                    made = new Passage(fx, fy, bx, by, next.X, next.Y, width);
                    break;
                }
                if (made != null) break;
            }
            if (made != null) passages.Add(made);
            else if (seek && WayThrough(next, joined, opens, bounds) is { } way)
            {
                // No bend went clear: along the tiles of a way found through what opens, a straight passage a stretch.
                int start = 0;
                for (int i = 1; i < way.Count; i++)
                {
                    bool turns = i + 1 < way.Count && (way[i + 1].X - way[i].X, way[i + 1].Y - way[i].Y) != (way[i].X - way[i - 1].X, way[i].Y - way[i - 1].Y);
                    if (!turns && i + 1 < way.Count) continue;
                    passages.Add(new Passage(way[start].X, way[start].Y, way[start].X, way[start].Y, way[i].X, way[i].Y, width));
                    start = i;
                }
            }
            else
            {
                unjoined.Add(next);
                if (roots) joined.Add(next);
                continue;
            }
            joined.Add(next);
        }
        return unjoined;
    }

    /// <summary>
    /// True if a straight line between two tiles can be walked: every tile it passes, rounded to the nearest at every
    /// half step, opens, and so do both tiles beside each step it takes across a corner.
    /// </summary>
    public static bool Walkable(int x0, int y0, int x1, int y1, Func<int, int, bool> opens)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) * 2;
        int px = x0, py = y0;
        for (int i = 0; i <= steps; i++)
        {
            (int x, int y) = Along(x0, y0, x1, y1, i, steps);
            if (!opens(x, y)) return false;
            if (x != px && y != py && (!opens(px, y) || !opens(x, py))) return false;
            (px, py) = (x, y);
        }
        return true;
    }

    /// <summary>True if a straight line between two tiles, rounded to the nearest tile at every half step, passes a tile where near says.</summary>
    public static bool Crosses(int x0, int y0, int x1, int y1, Func<int, int, bool> near)
    {
        int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0)) * 2;
        for (int i = 0; i <= steps; i++)
        {
            (int x, int y) = Along(x0, y0, x1, y1, i, steps);
            if (near(x, y)) return true;
        }
        return false;
    }

    // Whole numbers only: the point i / steps of the way along a line, rounded to the nearest tile.
    static (int X, int Y) Along(int x0, int y0, int x1, int y1, int i, int steps) =>
        steps == 0 ? (x0, y0) : (x0 + Num.FloorDiv((x1 - x0) * 2 * i + steps, steps * 2), y0 + Num.FloorDiv((y1 - y0) * 2 * i + steps, steps * 2));

    // The shortest way, a step across or down at a time, from a place to any place joined, through tiles that open,
    // inside the bounds; nothing if there is none. Its tiles from the place to the joined one, both included.
    static List<(int X, int Y)>? WayThrough((int X, int Y) from, List<(int X, int Y)> joined, Func<int, int, bool> opens, (int X0, int Y0, int X1, int Y1) bounds)
    {
        int wide = bounds.X1 - bounds.X0 + 1, high = bounds.Y1 - bounds.Y0 + 1;
        var goal = new HashSet<(int, int)>(joined);
        var came = new int[wide * high];
        Array.Fill(came, -1);
        int Index(int x, int y) => (y - bounds.Y0) * wide + (x - bounds.X0);
        bool Inside(int x, int y) => x >= bounds.X0 && x <= bounds.X1 && y >= bounds.Y0 && y <= bounds.Y1;
        if (!Inside(from.X, from.Y)) return null;
        var edge = new Queue<(int X, int Y)>();
        came[Index(from.X, from.Y)] = Index(from.X, from.Y);
        edge.Enqueue(from);
        while (edge.Count > 0)
        {
            (int x, int y) = edge.Dequeue();
            if (goal.Contains((x, y)))
            {
                var way = new List<(int X, int Y)> { (x, y) };
                for (int at = Index(x, y); came[at] != at; at = came[at]) way.Add((came[at] % wide + bounds.X0, came[at] / wide + bounds.Y0));
                way.Reverse();
                return way;
            }
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                int nx = x + dx, ny = y + dy;
                if (!Inside(nx, ny) || came[Index(nx, ny)] >= 0 || !opens(nx, ny)) continue;
                came[Index(nx, ny)] = Index(x, y);
                edge.Enqueue((nx, ny));
            }
        }
        return null;
    }
}
