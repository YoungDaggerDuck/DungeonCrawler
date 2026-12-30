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
//   4b. A pool (decision 0081), if the rule has one: a wide shallow water inside a band, from a generator of its own
//      made from the place's nature, laid before anything is strewn so that what is strewn keeps off it or by it.
//   5. Strewn, by rules of nature (decision 0080; Strewing.cs): the place draws one number more, its nature, and each
//      line of its rule strews from a generator of its own made from it. Never on '@', on a way in or on the tile inside
//      a door; and what blocks never cuts the walk from '@' (the guard), so every bank and every glade between trees is
//      walked to from the door, by construction.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

public static class Ringed
{
    /// <summary>How many tiles a thing strewn by count is given, the first that will do taken.</summary>
    public const int Tries = 8;

    /// <summary>A ringed place's letters, from its own generator.</summary>
    public static string[] Lay(StructureRule rule, Mulberry32 random, Func<int, int, bool>? shut = null) => Lay(rule.Kind, random, out _, out _, shut);

    /// <summary>
    /// A ringed place's letters from its kind, how many tiles its searches looked at (the depth's and the guard's) and
    /// how many times the guard flooded: figures for the test that laying one is bounded. (`shut`: where the rock round a hollow lets none of it be, Room.cs.)
    /// </summary>
    public static string[] Lay(StructureKind kind, Mulberry32 random, out int visited, out int floods, Func<int, int, bool>? shut = null)
    {
        RingedRule rule = kind.Ringed!;
        visited = 0;
        floods = 0;

        // 1. The room of a hollow in the rock (Room.cs), or the lobes, every number drawn first.
        List<int> rocks = [];
        int width, height;
        bool[] inside;
        if (rule.Room is { } room)
        {
            inside = Room.Lay(room, random, shut, out width, out height, out rocks);
            foreach (int at in rocks) inside[at] = false; // (as near one as at the edge, the place is as shallow)
        }
        else inside = Lobes(rule, random, out width, out height);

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
        foreach (int at in rocks) letters[at] = rule.Room!.Rock;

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

        // A room in the rock has none: one stands in it where it is deepest, as near its middle as may be.
        if (go < 0)
        {
            int wide = width, midX = width / 2, midY = height / 2;
            int Off(int at) => Math.Max(Math.Abs(at % wide - midX), Math.Abs(at / wide - midY));
            for (int at = 0; at < inside.Length; at++)
                if (inside[at] && (go < 0 || (rule.Pool is { Middle: true } ? Shore(at) > Shore(go) : depth[at] > depth[go] || (depth[at] == depth[go] && Off(at) < Off(go))))) go = at;
            // (Where its middle is water, one stands before that: a tile off its wall, as far down the screen as may be.)
            int Shore(int at) => (depth[at] == 2 ? 1000 : 0) + at / wide * 4 - Math.Abs(at % wide - midX);
            letters[go] = Letters.Go;
            reserved[go] = true;
        }

        // 5. What is strewn (Strewing.cs): the place draws one number, its nature, and every line draws from a generator
        // of its own made from it. So the structure's generator has given exactly one number more, whatever is strewn.
        int nature = unchecked((int)random.NextUInt());
        var deepInBand = new int[width * height];
        for (int at = 0; at < inside.Length; at++)
        {
            if (band[at] < 0) continue;
            int over = 0;
            for (int k = 0; k < band[at]; k++) over += bands[k].Deep;
            deepInBand[at] = Math.Max(1, depth[at] - over);
        }
        if (rule.Pool is { } pool) visited += Pool(pool, new Mulberry32(Hash.Mix(nature, Parts.Pool)), width, height, inside, band, deepInBand, letters, reserved, go, Of);
        // 4c. Its patches (decision 0095): each line from a generator of its own, so many shapes as it draws, each laid as
        // a pool is where it fits.
        for (int p = 0; p < rule.Patches.Length; p++)
        {
            RingPool patch = rule.Patches[p];
            var many = new Mulberry32(Hash.Mix(Hash.Mix(nature, Parts.Patch), p));
            int count = many.Between(patch.ManyLeast, patch.ManyMost);
            for (int k = 0; k < count; k++)
                visited += Pool(patch, new Mulberry32(Hash.Mix(Hash.Mix(Hash.Mix(nature, Parts.Patch), p), k + 1)), width, height, inside, band, deepInBand, letters, reserved, go, Of);
        }
        var strewing = new Strewing(rule, width, height, inside, band, deepInBand, letters, reserved, go, Of);
        strewing.Run(nature);
        visited += strewing.Visited;
        floods += strewing.Floods;
        // 6. A way over its water to the island in it (Crossing.cs, decision 0230).
        if (rule.Crossing is { } crossing) Crossing.Lay(crossing, new Mulberry32(Hash.Mix(nature, Parts.Crossing)), width, height, inside, letters, letter => Of(letter).Stands);

        var rows = new string[height];
        var row = new char[width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++) row[x] = letters[y * width + x];
            rows[y] = new string(row);
        }
        return rows;
    }

    // The tiles of a row of round lobes, in a box with a ring of '?' round it.
    static bool[] Lobes(RingedRule rule, Mulberry32 random, out int width, out int height)
    {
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
        (width, height) = (x1 - x0 + 3, y1 - y0 + 3);
        var inside = new bool[width * height];
        foreach ((int along, int aside, int r) in lobes)
        {
            (int mx, int my) = across ? (along, aside) : (aside, along);
            int reach = (2 * r + 1) * (2 * r + 1);
            for (int y = my - r; y <= my + r; y++)
                for (int x = mx - r; x <= mx + r; x++)
                    if (4 * (x - mx) * (x - mx) + 4 * (y - my) * (y - my) < reach) inside[(y - y0 + 1) * width + (x - x0 + 1)] = true;
        }
        return inside;
    }

    /// <summary>How many places for its middle a pool is given, the first that will do taken.</summary>
    public const int PoolTries = 8;

    /// <summary>And how many pools are drawn for a place that is to have one whatever comes (RingPool.Always).</summary>
    public const int PoolsDrawn = 60;

    /// <summary>The pool of a place, or a patch: one is drawn, or as many as it takes if the place is nothing without it. It gives back how many tiles it looked at.</summary>
    internal static int Pool(RingPool pool, Mulberry32 random, int width, int height, bool[] inside, int[] band, int[] deepInBand, char[] letters, bool[] reserved, int go, Func<char, Footing> of)
    {
        int visited = 0;
        for (int drawn = 1; ; drawn++)
        {
            visited += OnePool(pool, random, width, height, inside, band, deepInBand, letters, reserved, go, of, out bool laid);
            if (laid || !pool.Always || drawn == PoolsDrawn) return visited;
        }
    }

    // 4b. The pool (decision 0081), from its own generator, every number drawn before anything is decided: whether there
    // is one, its blobs (how many, and for each its half breadth, its half depth, its step along and its turn), and
    // PoolTries picks of its middle among the tiles of its band deep enough for it. Its shape is the blobs laid along a
    // path (decision 0089): from where it begins the path goes east by each step, its heading up or down turning by the
    // blob's turn (never steeper than a tile a step), never straying further than Strays from where it began. Then the
    // shape is made one that reads as water (Smoothed). A place for it will do if every tile is bare ground of its band,
    // not reserved for a way in, and deeper in the band than Inset; and it is kept only if the walk from '@' still
    // reaches every tile feet stand on. It gives back how many tiles it looked at.
    static int OnePool(RingPool pool, Mulberry32 random, int width, int height, bool[] inside, int[] band, int[] deepInBand, char[] letters, bool[] reserved, int go, Func<char, Footing> of, out bool laid)
    {
        laid = false;
        bool wanted = random.Below(pool.Of) < pool.In;
        int n = random.Between(pool.BlobsLeast, pool.BlobsMost);
        var blobs = new (int Across, int Down, int Step, int Turn)[pool.BlobsMost];
        for (int i = 0; i < blobs.Length; i++)
            blobs[i] = (random.Between(pool.AcrossLeast, pool.AcrossMost), random.Between(pool.DownLeast, pool.DownMost),
                random.Between(pool.StepLeast, pool.StepMost), random.Between(-1, 1));
        var picks = new uint[PoolTries];
        for (int i = 0; i < PoolTries; i++) picks[i] = random.NextUInt();
        if (!wanted) return 0;

        bool[] shape = PoolShape(pool, blobs.AsSpan(0, n), out int shapeWide, out int shapeHigh, out int left, out int most);
        if (shape.Length == 0) return 0;

        // Where its middle may be: the tiles of its band deep enough that a pool could lie there at all.
        int on = -1, visited = inside.Length;
        var middles = new List<int>();
        // A pool in the middle (RingPool.Middle) is tried only with its shape's middle on the deepest tiles of its band,
        // within two of the deepest.
        int deepest = 0;
        for (int at = 0; at < inside.Length; at++)
            if (band[at] >= 0 && letters[at] == pool.On) deepest = Math.Max(deepest, deepInBand[at]);
        for (int at = 0; at < inside.Length; at++)
        {
            if (band[at] < 0 || letters[at] != pool.On) continue;
            on = band[at];
            if (deepInBand[at] > pool.Inset + (pool.NoDeeper > 0 ? 0 : 1) && (pool.NoDeeper == 0 || deepInBand[at] <= pool.NoDeeper) && (!pool.Middle || deepInBand[at] >= deepest - 2)) middles.Add(at);
        }
        if (middles.Count == 0) return visited;
        foreach (uint pick in picks)
        {
            int middle = middles[(int)(pick % (uint)middles.Count)];
            int mx = middle % width - (pool.Middle ? shapeWide / 2 : left), my = middle / width - (pool.Middle ? shapeHigh / 2 : most);
            bool fits = true;
            for (int y = 0; y < shapeHigh && fits; y++)
                for (int x = 0; x < shapeWide && fits; x++)
                {
                    if (!shape[y * shapeWide + x]) continue;
                    int tx = mx + x, ty = my + y, at = ty * width + tx;
                    fits = tx > 0 && ty > 0 && tx < width - 1 && ty < height - 1 && band[at] == on && letters[at] == pool.On && !reserved[at] && deepInBand[at] > pool.Inset && (pool.NoDeeper == 0 || deepInBand[at] <= pool.NoDeeper);
                }
            visited += shape.Length;
            if (!fits) continue;
            for (int y = 0; y < shapeHigh; y++)
                for (int x = 0; x < shapeWide; x++)
                    if (shape[y * shapeWide + x]) letters[(my + y) * width + mx + x] = pool.Letter;
            // The proof that it cuts no walk: every tile feet stand on is still reached from '@'. A pool well inside its
            // band is no island and parts nothing, so this holds; were it ever not to, the pool is given up whole.
            int standable = 0, reached = 1, head = 0;
            var seen = new bool[inside.Length];
            var queue = new List<int> { go };
            seen[go] = true;
            for (int at = 0; at < inside.Length; at++)
                if (inside[at] && of(letters[at]).Stands) standable++;
            while (head < queue.Count)
            {
                int here = queue[head++];
                foreach (int next in (ReadOnlySpan<int>)[here + 1, here - 1, here + width, here - width])
                {
                    if (seen[next] || !inside[next] || !of(letters[next]).Stands) continue;
                    seen[next] = true;
                    queue.Add(next);
                    reached++;
                }
            }
            visited += 2 * inside.Length;
            laid = reached == standable;
            if (laid) return visited;
            for (int y = 0; y < shapeHigh; y++)
                for (int x = 0; x < shapeWide; x++)
                    if (shape[y * shapeWide + x]) letters[(my + y) * width + mx + x] = pool.On;
            return visited;
        }
        return visited;
    }

    /// <summary>
    /// A pool's shape from its blobs (decision 0089): its tiles in a box, the box's breadth and depth, and where in it the
    /// path began (its first blob's middle), across and down. Nothing if, made one that reads as water, it has fewer tiles
    /// than the rule's Least.
    /// </summary>
    public static bool[] PoolShape(RingPool pool, ReadOnlySpan<(int Across, int Down, int Step, int Turn)> blobs, out int wide, out int high, out int left, out int top)
    {
        int reach = 0, down = 0, length = 0;
        foreach (var blob in blobs) (reach, down) = (Math.Max(reach, blob.Across), Math.Max(down, blob.Down));
        for (int i = 0; i < blobs.Length - 1; i++) length += blobs[i].Step;
        // A tile of margin all round, so that the smoothing may look at every tile's four sides.
        left = reach + 1;
        top = pool.Strays + down + 1;
        wide = length + 2 * reach + 3;
        high = 2 * (pool.Strays + down) + 3;
        var shape = new bool[wide * high];
        int x = 0, y = 0, heading = 0;
        foreach ((int across, int deep, int step, int turn) in blobs)
        {
            // A squashed disc: (2dx)² b² + (2dy)² a² < a² b², with a and b its breadth and depth in tiles.
            long a = 2 * across + 1, b = 2 * deep + 1;
            for (int dy = -deep; dy <= deep; dy++)
                for (int dx = -across; dx <= across; dx++)
                    if (4L * dx * dx * b * b + 4L * dy * dy * a * a < a * a * b * b)
                        shape[(top + y + dy) * wide + left + x + dx] = true;
            x += step;
            heading = Math.Clamp(heading + turn, -1, 1);
            y = Math.Clamp(y + heading, -pool.Strays, pool.Strays);
        }
        int tiles = Smoothed(shape, wide, high);
        return tiles < pool.Least ? [] : shape;
    }

    /// <summary>
    /// Makes a shape one that reads as water, and gives back how many tiles it has: a bay of land with water on three of its
    /// four sides is filled and a tile of water that makes no square of four with three others is given back to the land,
    /// in turn, four times; then any land the water closes round is filled; then only the largest piece is kept (the first
    /// found, of two as large). So every tile of it makes a square of four with three others: no spike, no neck a tile
    /// wide, no hole. The edge of the box is never water.
    /// </summary>
    public static int Smoothed(bool[] shape, int wide, int high)
    {
        bool At(int x, int y) => x >= 0 && y >= 0 && x < wide && y < high && shape[y * wide + x];
        var next = new bool[shape.Length];
        for (int round = 0; round < 4; round++)
        {
            for (int y = 1; y < high - 1; y++)
                for (int x = 1; x < wide - 1; x++)
                {
                    int sides = (At(x - 1, y) ? 1 : 0) + (At(x + 1, y) ? 1 : 0) + (At(x, y - 1) ? 1 : 0) + (At(x, y + 1) ? 1 : 0);
                    next[y * wide + x] = shape[y * wide + x] || sides >= 3;
                }
            Array.Copy(next, shape, shape.Length);
            for (int y = 1; y < high - 1; y++)
                for (int x = 1; x < wide - 1; x++)
                {
                    bool square = false;
                    for (int oy = -1; oy <= 0 && !square; oy++)
                        for (int ox = -1; ox <= 0 && !square; ox++)
                            square = At(x + ox, y + oy) && At(x + ox + 1, y + oy) && At(x + ox, y + oy + 1) && At(x + ox + 1, y + oy + 1);
                    next[y * wide + x] = shape[y * wide + x] && square;
                }
            Array.Copy(next, shape, shape.Length);
        }

        // Land the water closes round: what a walk over land from the edge of the box does not reach.
        var outside = new bool[shape.Length];
        var queue = new List<int>();
        for (int at = 0; at < shape.Length; at++)
        {
            int x = at % wide, y = at / wide;
            if ((x == 0 || y == 0 || x == wide - 1 || y == high - 1) && !shape[at]) { outside[at] = true; queue.Add(at); }
        }
        for (int head = 0; head < queue.Count; head++)
        {
            int here = queue[head], x = here % wide, y = here / wide;
            foreach ((int nx, int ny) in (ReadOnlySpan<(int, int)>)[(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)])
            {
                if (nx < 0 || ny < 0 || nx >= wide || ny >= high) continue;
                int at = ny * wide + nx;
                if (outside[at] || shape[at]) continue;
                outside[at] = true;
                queue.Add(at);
            }
        }
        for (int at = 0; at < shape.Length; at++) shape[at] = !outside[at];

        // The largest piece alone.
        var piece = new int[shape.Length];
        int best = 0, bestSize = 0, pieces = 0;
        for (int at = 0; at < shape.Length; at++)
        {
            if (!shape[at] || piece[at] != 0) continue;
            int size = 0;
            queue.Clear();
            queue.Add(at);
            piece[at] = ++pieces;
            for (int head = 0; head < queue.Count; head++)
            {
                int here = queue[head], x = here % wide, y = here / wide;
                size++;
                foreach ((int nx, int ny) in (ReadOnlySpan<(int, int)>)[(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)])
                {
                    if (!At(nx, ny) || piece[ny * wide + nx] != 0) continue;
                    piece[ny * wide + nx] = pieces;
                    queue.Add(ny * wide + nx);
                }
            }
            if (size > bestSize) (best, bestSize) = (pieces, size);
        }
        for (int at = 0; at < shape.Length; at++) shape[at] = shape[at] && piece[at] == best;
        return bestSize;
    }

    /// <summary>What a letter of a ringed place is to feet: a wall, ground feet stand on with nothing in the way, or water (ground that is an edge).</summary>
    internal readonly record struct Footing(bool Wall, bool Stands, bool Water);

    internal static Footing Footed(char letter, StructureLetter[] legend)
    {
        if (letter is Letters.Ground or Letters.Go or Letters.Door) return new Footing(false, true, false);
        if (letter == Letters.Keep) return new Footing(false, false, false);
        (ushort ground, ushort wall, ushort obj) = Letters.Lay(letter, null, legend)!.Value;
        bool blocks = obj != Tiles.None && Tiles.Of(obj).Blocks || legend.Any(l => l.Letter == letter && l.CutOff); // (what is cut off is no part of any walk)
        return new Footing(wall != Tiles.None, wall == Tiles.None && !Tiles.NoFooting(ground) && !blocks, wall == Tiles.None && ground != Tiles.None && Tiles.IsEdge[ground]);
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
