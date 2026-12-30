// An old mine laid (decision 0214; Content's MineRule.cs says how; Laid.cs is where forms come together). A grid of crossings, its columns and rows each at a distance of its own from the last; over it a line that never comes back to where it was, drawn many
// times, the longest taken; and dug along it a gallery three tiles broad, with a niche here and there. Where the line begins, at the north or the south edge, is the station, with the way in; where it ends, the last chamber. Then what is in it: buffers and carts, props with their
// jars, and the rest wherever it closes nothing off. It is letters like any other form (Structures.Mine.cs has what they mean).

using Engine;
using Game.Content;

namespace Game.Gen;

internal static class Mined
{
    // From the outermost line to the edge of the map: half a chamber, its rock, and a tile.
    const int Edge = 7;

    // What stands in the way of feet, of all it lays.
    const string Blocks = "xyXYEDVHcsu12lmKN? ";

    /// <summary>The most tiles across or down it may be.</summary>
    public static int Across(MineRule rule) => 2 * Edge + 1 + Math.Max(rule.AcrossMost - 1, rule.DownMost - 1) * rule.StepMost;

    public static string[] Lay(StructureRule rule, Mulberry32 random)
    {
        MineRule mine = rule.Kind.Mine!;
        int[] xs = Lines(random.Between(mine.AcrossLeast, mine.AcrossMost)), ys = Lines(random.Between(mine.DownLeast, mine.DownMost));
        List<(int X, int Y)> cells = [];
        for (int k = 0; k < mine.Draws; k++)
            if (Walked(xs.Length, ys.Length, mine, random) is var walk && walk.Count > cells.Count) cells = walk;
        var map = new char[ys[^1] + Edge + 1, xs[^1] + Edge + 1];
        int high = map.GetLength(0), wide = map.GetLength(1);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++) map[y, x] = '?';

        // The line, tile by tile.
        var line = new List<(int X, int Y)> { (xs[cells[0].X], ys[cells[0].Y]) };
        for (int k = 1; k < cells.Count; k++)
        {
            (int tx, int ty) = (xs[cells[k].X], ys[cells[k].Y]);
            while (line[^1] is var at && at != (tx, ty)) line.Add((at.X + Math.Sign(tx - at.X), at.Y + Math.Sign(ty - at.Y)));
        }
        (int X, int Y) begins = line[0], ends = line[^1];

        // What is dug: the gallery, niches, the station and the last chamber, one at a bend on the way, and the way in.
        foreach ((int x, int y) in line) Dig(x - 1, y - 1, x + 1, y + 1);
        Dig(begins.X - 4, begins.Y - 2, begins.X + 4, begins.Y + 3);
        Dig(begins.X - 3, begins.Y - 3, begins.X + 2, begins.Y - 3);
        Dig(ends.X - 4, ends.Y - 2, ends.X + 3, ends.Y + 2);
        Dig(ends.X - 2, ends.Y - 3, ends.X + 4, ends.Y + 3);
        bool south = begins.Y == ys[^1];
        int out_ = south ? 1 : -1;
        for (int y = begins.Y; y != (south ? high - 1 : 0); y += out_) Dig(begins.X - 1, y, begins.X + 1, y);
        // Where it was given up (decision 0232), before anything is dug that would not leave room for it.
        int? given = GivenUp();
        for (int k = 6; k < line.Count - 6; k += random.Between(4, 9))
        {
            if (!Straight(k) || given is { } gone && k >= gone - 5 && k <= gone + 7) continue;
            int side = random.Below(2) * 2 - 1, broad = random.Between(1, 2);
            bool across = line[k].Y == line[k - 1].Y;
            for (int n = 0; n <= broad; n++)
                if (across) Dig(line[k].X + n, line[k].Y + 2 * side, line[k].X + n, line[k].Y + 2 * side);
                else Dig(line[k].X + 2 * side, line[k].Y + n, line[k].X + 2 * side, line[k].Y + n);
        }
        (int X, int Y)? bend = null;
        int along = 0;
        for (int k = 1; k < cells.Count - 1; k++)
        {
            along += Math.Abs(xs[cells[k].X] - xs[cells[k - 1].X]) + Math.Abs(ys[cells[k].Y] - ys[cells[k - 1].Y]);
            if (given is { } gone && along >= gone - 9 && along <= gone + 11) continue;
            if (cells[k - 1].X != cells[k + 1].X && cells[k - 1].Y != cells[k + 1].Y && (bend == null || random.Below(k + 1) == 0)) bend = (xs[cells[k].X], ys[cells[k].Y]);
        }
        if (bend is { } hall) Dig(hall.X - 3, hall.Y - 2, hall.X + 3, hall.Y + 2);
        map[south ? high - 1 : 0, begins.X] = Letters.Door;

        // Its rock round all that.
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
                if (map[y, x] == '?' && Near(x, y, mine.Thick)) map[y, x] = 'K';

        // The rails, the carts, and what stops them.
        foreach ((int x, int y) in line) map[y, x] = 'R';
        map[line[1].Y, line[1].X] = line[1].Y == line[2].Y ? 'x' : 'y';
        map[line[^2].Y, line[^2].X] = line[^2].Y == line[^3].Y ? 'X' : 'Y';
        Buffer(line[0], line[1]);
        Buffer(line[^1], line[^2]);

        // Where it was given up (decision 0232): boards across a gallery that runs down, and round the next corner the floor has fallen in, three tiles of it, all but a ledge along the back. The last place on the line where there is room for both.
        if (given is { } from_)
        {
            (int bx, int by) = line[from_ - 3];
            (map[by, bx - 1], map[by, bx], map[by, bx + 1]) = ('I', 'J', 'I');
            for (int k = from_ + 2; k <= from_ + 6; k++) map[line[k].Y - 1, line[k].X] = 'v';
            for (int k = from_ + 3; k <= from_ + 5; k++) (map[line[k].Y, line[k].X], map[line[k].Y + 1, line[k].X]) = (' ', ' ');
        }

        // Props all along it, over the rails: their beam across a gallery that runs down, and along one that runs across; where that is a chamber and too deep for it, against the rock behind. One at the way in, awake.
        map[begins.Y + 5 * out_, begins.X] = 'Q';
        for (int k = 5; k < line.Count - 5; k += random.Between(mine.PropsLeast, mine.PropsMost))
        {
            // (None where it was boarded up, or it would stand before the boards.)
            while (k < line.Count - 5 && !(Straight(k) && Straight(k - 1) && Straight(k + 1) && Hangs(k) && !(given is { } gone && k >= gone - 6 && k <= gone + 7))) k++;
            if (k >= line.Count - 5) break;
            (int x, int y) = line[k];
            if (line[k - 1].X == x) map[y, x] = 'p';
            else if (Spans(x, y)) map[y + 1, x] = 'z';
            else map[y - 1, x] = 'q';
        }

        // One in the last chamber, against its back, so that whoever comes there sees what there is.
        for (int k = 0; k < 5; k++)
        {
            int x = ends.X + (k + 1) / 2 * (k % 2 == 0 ? 1 : -1), y = ends.Y - 2;
            while (map[y - 1, x] == '.') y--;
            if (map[y, x] != '.' || map[y, x - 1] != '.' || map[y, x + 1] != '.' || map[y - 1, x - 1] != 'K' || map[y - 1, x + 1] != 'K') continue;
            map[y, x] = 'q';
            break;
        }

        // Somebody's things, wherever they close nothing off: the chest and the pick in the last chamber, crates in the station, ore in the rock there and lumps of it on the floor.
        Put(["12"], ends, 4, 3, 1, from: 2);
        Put(["u"], ends, 4, 3, 1, from: 2);
        Put(["s"], ends, 4, 3, 2, from: 2);
        Put(["m"], ends, 4, 3, 2, from: 2);
        Put(["l"], ends, 4, 3, 3, from: 2);
        Put(["cc"], begins, 4, 3, 1, from: 2);
        Put(["c"], begins, 4, 3, 2, from: 2);
        if (bend is { } room)
        {
            Put(["c"], room, 3, 2, 1, from: 2);
            Put(["m"], room, 3, 2, 1, from: 2);
            Put(["l"], room, 3, 2, 1, from: 2);
            Put(["C"], room, 3, 2, 2, from: 2);
        }
        Put(["t"], begins, 4, 3, 2, from: 3);
        for (int k = 8; k < line.Count - 8; k += random.Between(4, 7))
            if (random.Below(3) > 0) Put([random.Below(8) switch { 0 => "l", 1 => "s", 2 => "c", 3 or 4 => "o", _ => "i" }], line[k], 2, 2, 1, from: 1);
        if (line.Count > 40) Put(["C"], line[line.Count * 2 / 5], 2, 2, 1, from: 1);
        Put(["@"], (begins.X, begins.Y + 2 * out_), 3, 1, 1, from: 1);
        for (int y = 1; y < high - 1; y++)
            for (int x = 1; x < wide - 1; x++)
                if (map[y, x] == 'K' && Dug(x, y, 1) && random.Below(Math.Abs(x - ends.X) <= 6 && Math.Abs(y - ends.Y) <= 5 ? 2 : 9) == 0) map[y, x] = 'N';

        var rows = new string[high];
        for (int y = 0; y < high; y++) rows[y] = string.Concat(Enumerable.Range(0, wide).Select(x => map[y, x]));
        return rows;

        int[] Lines(int many)
        {
            var at = new int[many];
            at[0] = Edge;
            for (int k = 1; k < many; k++) at[k] = at[k - 1] + random.Between(mine.StepLeast, mine.StepMost);
            return at;
        }

        void Dig(int x0, int y0, int x1, int y1)
        {
            for (int y = Math.Max(y0, 1); y <= Math.Min(y1, high - 2); y++)
                for (int x = Math.Max(x0, 3); x <= Math.Min(x1, wide - 4); x++) map[y, x] = '.';
        }

        bool Straight(int k) => k > 0 && k < line.Count - 1 && (line[k - 1].X == line[k + 1].X || line[k - 1].Y == line[k + 1].Y);

        // Whether props can stand at a tile of the line: rock to either side of the gallery where it runs down, behind it where it runs across.
        bool Hangs(int k)
        {
            (int x, int y) = line[k];
            if (map[y, x] != 'R') return false;
            if (line[k - 1].X == x) return map[y, x - 2] == 'K' && map[y, x + 2] == 'K';
            return Spans(x, y) || map[y - 1, x] == '.' && map[y - 1, x - 1] == '.' && map[y - 1, x + 1] == '.' && map[y - 2, x - 1] == 'K' && map[y - 2, x] == 'K' && map[y - 2, x + 1] == 'K';
        }

        // Whether a beam reaches from the rock behind a gallery to the rock before it.
        bool Spans(int x, int y) => map[y - 2, x] == 'K' && map[y - 1, x] == '.' && map[y + 1, x] == '.' && map[y + 2, x] == 'K';

        // The corner of the line after which the floor has fallen in, by its number: from a gallery that runs down into one that runs across, with rock to either side where the boards are, and rail enough before and behind to run up on.
        int? GivenUp()
        {
            for (int k = line.Count - 11; k >= 12; k--)
            {
                if (line[k - 1].X != line[k].X || line[k + 1].Y != line[k].Y) continue;
                bool fits = true;
                for (int i = 1; i <= 5 && fits; i++) fits = line[k - i].X == line[k].X;
                for (int i = 1; i <= 7 && fits; i++) fits = line[k + i].Y == line[k].Y;
                (int bx, int by) = line[k - 3];
                fits &= map[by, bx - 2] == '?' && map[by, bx + 2] == '?' && map[by, bx - 1] == '.' && map[by, bx + 1] == '.';
                for (int i = 2; i <= 6 && fits; i++) fits = map[line[k + i].Y - 1, line[k + i].X] == '.' && map[line[k + i].Y + 1, line[k + i].X] == '.' && map[line[k + i].Y + 2, line[k + i].X] == '?';
                if (fits) return k;
            }
            return null;
        }

        void Buffer((int X, int Y) end, (int X, int Y) before)
        {
            (int dx, int dy) = (end.X - before.X, end.Y - before.Y);
            if (map[end.Y + dy, end.X + dx] == '.') map[end.Y + dy, end.X + dx] = (dx, dy) switch { (1, _) => 'E', (-1, _) => 'V', (_, 1) => 'D', _ => 'H' };
        }

        bool Near(int x, int y, int within)
        {
            for (int j = Math.Max(0, y - within); j <= Math.Min(high - 1, y + within); j++)
                for (int i = Math.Max(0, x - within); i <= Math.Min(wide - 1, x + within); i++)
                    if (map[j, i] is '.' or Letters.Door) return true;
            return false;
        }

        bool Dug(int x, int y, int within)
        {
            for (int j = y - within; j <= y + within; j++)
                for (int i = x - within; i <= x + within; i++)
                    if (!"KN?".Contains(map[j, i])) return true;
            return false;
        }

        // So many of something about a place, each on bare ground at least `from` from the line, so that what is dug stays one piece for feet.
        void Put(string[] stamp, (int X, int Y) about, int acrossMost, int downMost, int many, int from)
        {
            var free = new List<(int X, int Y)>();
            for (int y = about.Y - downMost; y <= about.Y + downMost; y++)
                for (int x = about.X - acrossMost; x <= about.X + acrossMost; x++)
                    if (Fits(x, y)) free.Add((x, y));
            while (many > 0 && free.Count > 0)
            {
                int k = random.Below(free.Count);
                (int x, int y) = free[k];
                free.RemoveAt(k);
                if (!Fits(x, y)) continue;
                for (int i = 0; i < stamp[0].Length; i++) map[y, x + i] = stamp[0][i];
                if (Blocks.Contains(stamp[0][0]) && !Whole())
                {
                    for (int i = 0; i < stamp[0].Length; i++) map[y, x + i] = '.';
                    continue;
                }
                many--;
            }

            bool Fits(int x, int y)
            {
                for (int i = 0; i < stamp[0].Length; i++)
                {
                    if (y < 1 || y >= high - 1 || x + i < 1 || x + i >= wide - 1 || map[y, x + i] != '.') return false;
                    for (int v = -1; v <= 1; v++)
                        for (int u = -1; u <= 1; u++)
                            if (from > 1 && Math.Abs(u) + Math.Abs(v) <= 1 && "RxyXYp".Contains(map[y + v, x + i + u])) return false;
                    // (Nothing in the way in.)
                    if (Math.Abs(x + i - begins.X) <= 1 && (y - begins.Y) * out_ > 1) return false;
                }
                return true;
            }
        }

        // Whether all one can stand on is one piece, from the door.
        bool Whole()
        {
            var seen = new bool[high, wide];
            var queue = new Queue<(int X, int Y)>();
            (int sx, int sy) = (begins.X, south ? high - 1 : 0);
            queue.Enqueue((sx, sy));
            seen[sy, sx] = true;
            int found = 0, all = 0;
            for (int y = 0; y < high; y++)
                for (int x = 0; x < wide; x++)
                    if (!Blocks.Contains(map[y, x])) all++;
            while (queue.TryDequeue(out (int X, int Y) at))
            {
                found++;
                foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
                {
                    (int x, int y) = (at.X + dx, at.Y + dy);
                    if ((uint)x >= (uint)wide || (uint)y >= (uint)high || seen[y, x] || Blocks.Contains(map[y, x])) continue;
                    seen[y, x] = true;
                    queue.Enqueue((x, y));
                }
            }
            return found == all;
        }
    }

    // A line over the crossings that never comes to one twice: from the first or the last row, straight on more often than not, until it can go nowhere or has gone far enough.
    static List<(int X, int Y)> Walked(int wide, int high, MineRule mine, Mulberry32 random)
    {
        (int X, int Y) at = (random.Below(wide), random.Below(2) * (high - 1));
        var walk = new List<(int X, int Y)> { at };
        // (Its first leg is never along the edge it begins at the middle of: the station has its way in there.)
        (int X, int Y) way = (0, at.Y == 0 ? 1 : -1);
        while (walk.Count <= mine.LegsMost)
        {
            var next = new List<(int X, int Y)>();
            foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 0), (-1, 0), (0, 1), (0, -1)])
            {
                (int x, int y) = (at.X + dx, at.Y + dy);
                if (x < 0 || y < 0 || x >= wide || y >= high || walk.Contains((x, y))) continue;
                next.Add((dx, dy));
            }
            if (next.Count == 0) break;
            if (!next.Contains(way) || random.Below(5) < 3) way = next[random.Below(next.Count)];
            at = (at.X + way.X, at.Y + way.Y);
            walk.Add(at);
        }
        return walk;
    }
}
