// A ringed place (decision 0070; its rule is Content's RingedRule): a natural place, a pond or a meadow, laid as letters
// like any other form (Laid.cs resolves them), from the structure's own generator, in whole numbers only.
//
//   1. Lobes. The row's way is drawn (always, even where the rule says which). Lobe i of n stands at
//      i · Step − ((n − 1) · Step) / 2 along the row, moved by up to Strays along it and across it, with a radius
//      from Smallest to Largest. Every number is drawn before anything is decided. A tile is in a lobe of radius r
//      if (2dx)² + (2dy)² < (2r + 1)²; the place is the tiles in any lobe.
//   2. Depth. A tile with a tile outside the place among its eight neighbours is 1 deep (its outline); any other is its
//      distance from the outline, counted in thirds of a tile, 3 a step across or down and 4 a step corner to corner (a
//      chamfer, in whole numbers), the outline itself 3, made whole tiles to the nearest. So a band in from a round
//      outline is round, not a square or a plus (review 1, S1), and a band a tile deep is never skipped between two tiles
//      side by side, whose distances differ by a step of 3 at most. Band k takes the tiles whose depth lies in its span, the last the rest. Where two tiles
//      of a band meet only at their corners, the deeper of the two tiles beside both joins that band (an inner band
//      giving up a tile, never an outer one), band by band from the outside in, until none does: so every band joins
//      along its sides and is one piece, by construction. Then a spur, a tile of an inner band with no more than one of
//      its four sides on that band or deeper, gives itself up to the band outside it, from the deepest band out, until
//      none is left: no one-tile spike of water or of sky (review 2, N1). A tile given up so has three sides outside its
//      band, so no two tiles of a band come to meet only at a corner, and the band stays one piece.
//   3. The rectangle is the place's box and a ring of '?' round it, where the cave stays.
//   4. Doors. For each, a side of the box is drawn (a second door takes another side). Of the place's tiles in the
//      outermost row or column on that side, the one nearest the side's middle is taken (the first in reading order of
//      two as near), and the '?' beyond it becomes '+'. From the door inwards, the tiles of a band that is a wall
//      become 'G' (the way in is cut through); the first tile feet stand on becomes '@' for the first door, 'G' for a
//      second. The place's floor, which G, @ and + lie on, is the outermost band feet stand on (StructureRules).
//   5. Strewn, in table order, over its band's tiles in reading order: with OneIn, a roll for every tile of the band,
//      used or not; with a count, each thing given up to Tries tiles drawn among the band's. Never on '@', on a way in
//      or on the tile inside a door; no two of a line nearer than its Apart, across or down. And what blocks never
//      cuts the walk: before a thing that blocks is written, the tiles feet stand on are flooded from '@', four ways,
//      with that tile taken out, and if any is not reached the tile is given up. So every bank and every glade between
//      trees is walked to from the door, by construction.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

public static class Ringed
{
    /// <summary>How many tiles a thing strewn by count is given, the first that will do taken.</summary>
    public const int Tries = 8;

    /// <summary>A ringed place's letters, from its own generator.</summary>
    public static string[] Lay(StructureRule rule, Mulberry32 random) => Lay(rule.Kind, random, out _, out _);

    /// <summary>
    /// A ringed place's letters from its kind, how many tiles its searches looked at (the depth's and the guard's) and
    /// how many times the guard flooded: figures for the test that laying one is bounded.
    /// </summary>
    public static string[] Lay(StructureKind kind, Mulberry32 random, out int visited, out int floods)
    {
        RingedRule rule = kind.Ringed!;
        visited = 0;
        floods = 0;

        // 1. The lobes, every number drawn first.
        int way = random.Below(2);
        bool across = rule.Lies switch { RingLies.Across => true, RingLies.Down => false, _ => way == 0 };
        int n = rule.Lobes;
        var lobes = new (int Along, int Aside, int Radius)[n];
        for (int i = 0; i < n; i++)
        {
            int along = i * rule.Step - (n - 1) * rule.Step / 2 + random.Between(-rule.Strays, rule.Strays);
            int aside = random.Between(-rule.Strays, rule.Strays);
            lobes[i] = (along, aside, random.Between(rule.Smallest, rule.Largest));
        }
        int x0 = int.MaxValue, y0 = int.MaxValue, x1 = int.MinValue, y1 = int.MinValue;
        foreach ((int along, int aside, int r) in lobes)
        {
            (int mx, int my) = across ? (along, aside) : (aside, along);
            (x0, y0, x1, y1) = (Math.Min(x0, mx - r), Math.Min(y0, my - r), Math.Max(x1, mx + r), Math.Max(y1, my + r));
        }
        // The rectangle: the lobes' box and a ring of '?' round it.
        int width = x1 - x0 + 3, height = y1 - y0 + 3;
        var inside = new bool[width * height];
        foreach ((int along, int aside, int r) in lobes)
        {
            (int mx, int my) = across ? (along, aside) : (aside, along);
            int reach = (2 * r + 1) * (2 * r + 1);
            for (int y = my - r; y <= my + r; y++)
                for (int x = mx - r; x <= mx + r; x++)
                    if (4 * (x - mx) * (x - mx) + 4 * (y - my) * (y - my) < reach) inside[(y - y0 + 1) * width + (x - x0 + 1)] = true;
        }

        // 2. Depth: the outline 1 deep, and within it the distance from the outline in thirds of a tile, by two sweeps of a
        // chamfer.
        const int Straight = 3, Corner = 4;
        var distance = new int[width * height];
        var depth = new int[width * height];
        for (int at = 0; at < inside.Length; at++)
            distance[at] = inside[at] && Outline(inside, width, at) ? Straight : int.MaxValue / 2;
        for (int y = 1; y < height - 1; y++)
            for (int x = 1; x < width - 1; x++)
            {
                int at = y * width + x;
                if (!inside[at]) continue;
                visited++;
                distance[at] = Math.Min(Math.Min(distance[at], distance[at - 1] + Straight), Math.Min(distance[at - width] + Straight,
                    Math.Min(distance[at - width - 1] + Corner, distance[at - width + 1] + Corner)));
            }
        for (int y = height - 2; y >= 1; y--)
            for (int x = width - 2; x >= 1; x--)
            {
                int at = y * width + x;
                if (!inside[at]) continue;
                visited++;
                distance[at] = Math.Min(Math.Min(distance[at], distance[at + 1] + Straight), Math.Min(distance[at + width] + Straight,
                    Math.Min(distance[at + width + 1] + Corner, distance[at + width - 1] + Corner)));
                depth[at] = (distance[at] + 1) / Straight;
            }
        var queue = new int[width * height];

        // Each tile's band, joined where two of a band meet only at their corners; and its letter.
        RingBand[] bands = rule.Bands;
        var band = new int[width * height];
        var letters = new char[width * height];
        for (int at = 0; at < inside.Length; at++)
        {
            band[at] = -1;
            if (inside[at]) band[at] = BandOf(bands, depth[at]);
        }
        for (int k = 0; k < bands.Length - 1; k++)
            for (bool joined = true; joined;)
            {
                joined = false;
                for (int at = 0; at < inside.Length; at++)
                {
                    if (band[at] != k) continue;
                    foreach ((int dx, int dy) in (ReadOnlySpan<(int, int)>)[(1, 1), (-1, 1), (1, -1), (-1, -1)])
                    {
                        int corner = at + dy * width + dx, beside = at + dx, below = at + dy * width;
                        if (band[corner] != k || band[beside] == k || band[below] == k) continue;
                        int join = depth[beside] >= depth[below] ? beside : below, other = join == beside ? below : beside;
                        if (band[join] <= k) join = other;
                        if (band[join] <= k) continue;
                        band[join] = k;
                        joined = true;
                    }
                }
            }
        // A spur, a tile of an inner band with no more than one of its four sides on that band or deeper, gives itself up
        // to the band outside it, the deepest band first, each until none is left (review 2, N1).
        for (int k = bands.Length - 1; k >= 1; k--)
            for (bool trimmed = true; trimmed;)
            {
                trimmed = false;
                for (int at = 0; at < inside.Length; at++)
                {
                    if (band[at] != k) continue;
                    int sides = (band[at - 1] >= k ? 1 : 0) + (band[at + 1] >= k ? 1 : 0) + (band[at - width] >= k ? 1 : 0) + (band[at + width] >= k ? 1 : 0);
                    if (sides > 1) continue;
                    band[at] = k - 1;
                    trimmed = true;
                }
            }
        for (int at = 0; at < inside.Length; at++) letters[at] = band[at] < 0 ? Letters.Keep : bands[band[at]].Letter;

        // What each letter is to feet: kept for the doors and the guard.
        var meaning = new Dictionary<char, Footing>();
        Footing Of(char letter)
        {
            if (!meaning.TryGetValue(letter, out Footing footing)) meaning[letter] = footing = Footed(letter, kind.Legend);
            return footing;
        }

        // 4. The doors, each on a side of its own, and the way in from each to the first tile feet stand on.
        var reserved = new bool[width * height];
        int go = -1, firstSide = -1;
        for (int d = 0; d < rule.Doors; d++)
        {
            int side = d == 0 ? random.Below(4) : random.Below(3);
            if (d > 0 && side >= firstSide) side++;
            if (d == 0) firstSide = side;
            (int ix, int iy, int sx, int sy) = DoorOn(inside, width, height, side);
            letters[(iy - sy) * width + (ix - sx)] = Letters.Door;
            for (int x = ix, y = iy; ; x += sx, y += sy)
            {
                int at = y * width + x;
                if (x <= 0 || y <= 0 || x >= width - 1 || y >= height - 1 || !inside[at])
                    throw new InvalidOperationException($"The ringed place '{kind.Name}' has no ground feet stand on inward of its door.");
                reserved[at] = true;
                if (Of(letters[at]).Wall)
                {
                    letters[at] = Letters.Ground;
                    continue;
                }
                if (d == 0)
                {
                    letters[at] = Letters.Go;
                    go = at;
                }
                else if (letters[at] != Letters.Go) letters[at] = Letters.Ground;
                break;
            }
        }

        // 5. What is strewn, line by line, with the guard on what blocks.
        int standable = 0;
        for (int at = 0; at < inside.Length; at++)
            if (inside[at] && Of(letters[at]).Stands) standable++;
        var seen = new int[width * height];
        int stamp = 0;
        var put = new List<int>();
        foreach (RingStrewn strewn in rule.Strewn)
        {
            int on = Array.FindIndex(bands, b => b.Letter == strewn.On);
            var tiles = new List<int>();
            for (int at = 0; at < inside.Length; at++)
                if (band[at] == on) tiles.Add(at);
            bool blocks = !Of(strewn.Letter).Stands && Of(bands[on].Letter).Stands;
            put.Clear();

            bool Free(int at)
            {
                if (reserved[at] || letters[at] != bands[on].Letter) return false;
                int ax = at % width, ay = at / width;
                foreach (int other in put)
                    if (Math.Max(Math.Abs(other % width - ax), Math.Abs(other / width - ay)) < strewn.Apart) return false;
                return true;
            }
            bool Keeps(int at, ref int visits, ref int flooded)
            {
                if (!blocks) return true;
                flooded++;
                if (++stamp == int.MaxValue)
                {
                    Array.Clear(seen);
                    stamp = 1;
                }
                // The tiles feet stand on, flooded from '@' four ways with this one taken out: every one is reached.
                int qh = 0, qt = 0, reached = 1;
                seen[go] = stamp;
                seen[at] = stamp;
                queue[qt++] = go;
                while (qh < qt)
                {
                    int here = queue[qh++];
                    visits++;
                    foreach (int next in (ReadOnlySpan<int>)[here + 1, here - 1, here + width, here - width])
                    {
                        if (seen[next] == stamp || !inside[next] || !Of(letters[next]).Stands) continue;
                        seen[next] = stamp;
                        queue[qt++] = next;
                        reached++;
                    }
                }
                return reached == standable - 1;
            }
            void Strew(int at)
            {
                letters[at] = strewn.Letter;
                put.Add(at);
                if (blocks) standable--;
            }

            if (strewn.OneIn > 0)
            {
                foreach (int at in tiles)
                {
                    bool roll = random.Below(strewn.OneIn) == 0;
                    if (!roll || (strewn.Most > 0 && put.Count >= strewn.Most) || !Free(at) || !Keeps(at, ref visited, ref floods)) continue;
                    Strew(at);
                }
            }
            else
            {
                int count = random.Between(strewn.Least, strewn.Most);
                for (int k = 0; k < count; k++)
                    for (int t = 0; t < Tries; t++)
                    {
                        int at = tiles[random.Below(tiles.Count)];
                        if (!Free(at) || !Keeps(at, ref visited, ref floods)) continue;
                        Strew(at);
                        break;
                    }
            }
        }

        var rows = new string[height];
        var row = new char[width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++) row[x] = letters[y * width + x];
            rows[y] = new string(row);
        }
        return rows;
    }

    // What a letter of a ringed place is to feet: a wall, ground no feet stand on, or something that blocks on it.
    readonly record struct Footing(bool Wall, bool Stands);

    static Footing Footed(char letter, StructureLetter[] legend)
    {
        if (letter is Letters.Ground or Letters.Go or Letters.Door) return new Footing(false, true);
        (ushort ground, ushort wall, ushort obj) = Letters.Lay(letter, null, legend)!.Value;
        bool blocks = obj != Tiles.None && Tiles.Of(obj).Blocks;
        return new Footing(wall != Tiles.None, wall == Tiles.None && !Tiles.NoFooting(ground) && !blocks);
    }

    /// <summary>The band a depth falls in: band k spans the depths after the bands before it, the last everything deeper.</summary>
    public static int BandOf(RingBand[] bands, int depth)
    {
        int over = 0;
        for (int k = 0; k < bands.Length - 1; k++)
        {
            over += bands[k].Deep;
            if (depth <= over) return k;
        }
        return bands.Length - 1;
    }

    // True for a tile of the place with a tile outside it among its eight neighbours.
    static bool Outline(bool[] inside, int width, int at)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (!inside[at + dy * width + dx]) return true;
        return false;
    }

    // The door on a side (0 north, 1 east, 2 south, 3 west): the tile of the place in the outermost row or column on that
    // side nearest the side's middle, the first in reading order of two as near; and the step inwards from it.
    static (int X, int Y, int Sx, int Sy) DoorOn(bool[] inside, int width, int height, int side)
    {
        bool down = side is 1 or 3;
        int length = down ? height : width;
        int line = side switch
        {
            0 => OutermostRow(inside, width, height, 0, 1),
            1 => OutermostColumn(inside, width, height, width - 1, -1),
            2 => OutermostRow(inside, width, height, height - 1, -1),
            _ => OutermostColumn(inside, width, height, 0, 1),
        };
        int best = -1, bestGap = int.MaxValue;
        for (int i = 0; i < length; i++)
        {
            int at = down ? i * width + line : line * width + i;
            if (!inside[at]) continue;
            int gap = Math.Abs(2 * i - (length - 1));
            if (gap < bestGap) (best, bestGap) = (i, gap);
        }
        return side switch
        {
            0 => (best, line, 0, 1),
            1 => (line, best, -1, 0),
            2 => (best, line, 0, -1),
            _ => (line, best, 1, 0),
        };
    }

    // The first row, from one edge inwards, that holds a tile of the place.
    static int OutermostRow(bool[] inside, int width, int height, int from, int step)
    {
        for (int y = from; y >= 0 && y < height; y += step)
            for (int x = 0; x < width; x++)
                if (inside[y * width + x]) return y;
        throw new InvalidOperationException("A ringed place has no tiles.");
    }

    // The first column, from one edge inwards, that holds a tile of the place.
    static int OutermostColumn(bool[] inside, int width, int height, int from, int step)
    {
        for (int x = from; x >= 0 && x < width; x += step)
            for (int y = 0; y < height; y++)
                if (inside[y * width + x]) return x;
        throw new InvalidOperationException("A ringed place has no tiles.");
    }
}
