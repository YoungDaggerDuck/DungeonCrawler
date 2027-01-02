// What is strewn over a ringed place, by rules of nature (decision 0080; Ringed.cs lays the place and calls this;
// Content's RingStrewn is a line's rule). In whole numbers only; distances are the most of across and down.
//
// A place draws one number from its structure's generator once its lobes and doors are drawn: its nature. Every line
// then draws from a generator of its own, Mulberry32(Hash.Mix(nature, Parts.Strewn(line, letter))), so tuning one line
// moves nothing another line draws, and where the place stands (drawn from the structure's generator after its
// letters) does not depend on what is strewn in it.
//
// A line, in table order:
//   1. Nearness. For its Near letters, and for its Off letters, a map of every tile's distance to the nearest tile
//      holding one, capped at 8: two sweeps of the rectangle a map. As the place stands when the line begins.
//   2. The eligible tiles, a list made once: its band's tiles still bare that pass what does not change while the line
//      is laid: From and To (how deep in the band), Near and Off, Where, and not reserved for a way in.
//   3. With OneIn: the list is shuffled by the line's generator, then a roll for every tile of it in that order, used
//      or not. So a line that reaches its Most has taken from all over the place, not from its north.
//      With a count: the count is drawn; each thing's first tile gets Tries draws among the eligible list.
//   4. A thing placed brings its group, if the line has groups: its size is drawn, and each further member gets Tries
//      draws of a step of up to Spread across and down from the first, onto an eligible tile. A group that does not
//      reach its GroupLeast is taken back whole.
//   5. Free checks what changes as the line is laid: what is taken, Apart from every tile the line has laid,
//      GroupsApart between groups' first tiles; for a stamp, of every tile of it.
//   6. The guard. Before a thing that blocks is written, the walk from '@' must still reach every tile feet stand on.
//      If every tile of the ring round it (the eight round a tile; round a stamp, the ring round the whole stamp) is one
//      feet stand on, it is kept with no flood: the ring joins whatever the thing parted. Otherwise the tiles feet stand
//      on are flooded from '@', four ways, with the thing's tiles that stop feet taken out (a stamp may mix those with
//      tiles walked through), and it is given up if any is not reached.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

/// <summary>The strewing of one ringed place, or of a piece of valley (ValeStrewing.cs): made over the place's own arrays, which it writes letters into.</summary>
sealed class Strewing(RingedRule rule, int width, int height, bool[] inside, int[] band, int[] deepInBand, char[] letters, bool[] reserved, int go, Func<char, Ringed.Footing> of)
{
    /// <summary>How far a map of nearness counts: further is as far as this.</summary>
    public const int Far = 8;

    readonly RingBand[] bands = rule.Bands;
    readonly int[] queue = new int[width * height];
    readonly int[] seen = new int[width * height];
    readonly int[] near = new int[width * height], off = new int[width * height];
    readonly bool[] eligible = new bool[width * height];
    readonly List<int> tiles = [], put = [], firsts = [];
    int stamp, standable;

    /// <summary>How many tiles the searches looked at, and how many times the guard flooded.</summary>
    public int Visited, Floods;

    // The line that parts the place into two sides (decision 0090): how far each tile lies from it, in tiles, on which side.
    readonly int[] side = new int[width * height];

    /// <summary>Strews every line of the place's rule, each from its own generator out of the place's nature.</summary>
    public void Run(int nature)
    {
        Part(nature);
        standable = 0;
        for (int at = 0; at < inside.Length; at++)
            if (inside[at] && of(letters[at]).Stands) standable++;
        RingStrewn[] lines = rule.Strewn;
        int share = new Mulberry32(Hash.Mix(nature, Parts.Shared)).Below(1 << 20);
        bool laid = false;
        for (int line = 0; line < lines.Length; line++)
        {
            if (lines[line].Else && laid) continue; // the larger one had room
            if (lines[line].Of > 0 && share % lines[line].Of >= lines[line].In) continue;
            Lay(lines[line], new Mulberry32(Hash.Mix(nature, Parts.Strewn(line, lines[line].Letter))));
            laid = put.Count > 0;
        }
    }

    // The parting line: through the middle of the place's tiles, at one of eight headings drawn from its nature, its course
    // moved a tile either way by a hash of four by four tiles of the place. A tile's side is its distance from the line
    // across that heading, in tiles (a diagonal heading's distances counted in steps of the larger of across and down).
    void Part(int nature)
    {
        var parting = new Mulberry32(Hash.Mix(nature, Parts.Parting));
        int heading = parting.Below(8), salt = (int)parting.NextUInt();
        (int dx, int dy) = heading switch { 0 => (1, 0), 1 => (1, 1), 2 => (0, 1), 3 => (-1, 1), 4 => (-1, 0), 5 => (-1, -1), 6 => (0, -1), _ => (1, -1) };
        long sumX = 0, sumY = 0, count = 0;
        for (int at = 0; at < inside.Length; at++)
            if (inside[at]) (sumX, sumY, count) = (sumX + at % width, sumY + at / width, count + 1);
        int mx = count == 0 ? width / 2 : (int)(sumX / count), my = count == 0 ? height / 2 : (int)(sumY / count);
        for (int at = 0; at < inside.Length; at++)
        {
            int x = at % width - mx, y = at / width - my;
            int across = x * dx + y * dy;
            if (dx != 0 && dy != 0) across = across >= 0 ? (across + 1) / 2 : -((-across + 1) / 2);
            side[at] = across + Hash.Below((at % width) >> 2, (at / width) >> 2, salt, 3) - 1;
        }
    }

    void Lay(RingStrewn strewn, Mulberry32 random)
    {
        // A line is strewn on a band's bare tiles, or on the bare water of the place's pool, or on a patch of another ground, which lie in a band.
        RingPool? pool = rule.Pool is { } p && p.Letter == strewn.On ? p : Array.Find(rule.Patches, q => q.Letter == strewn.On);
        int on = Array.FindIndex(bands, b => b.Letter == (pool?.On ?? strewn.On));
        char ground = pool?.Letter ?? bands[on].Letter;
        string[] rows = strewn.Rows.Length > 0 ? strewn.Rows : [strewn.Letter.ToString()];
        int stampWide = rows[0].Length, stampHigh = rows.Length;
        // How many of the thing's tiles stop feet where feet stood: only those are taken out of the walk and counted
        // (a stamp may mix what blocks with what is walked through: review 2, M1).
        int blocking = 0;
        if (of(ground).Stands)
            foreach (string row in rows)
                foreach (char letter in row)
                    if (letter != Letters.Keep && !of(letter).Stands) blocking++;
        bool blocks = blocking > 0;
        bool Blocks(int i, int j) => rows[j][i] != Letters.Keep && !of(rows[j][i]).Stands;
        // And how many of them feet stand on where none stood, over water.
        int gained = 0;
        if (!of(ground).Stands)
            foreach (string row in rows)
                foreach (char letter in row)
                    if (letter != Letters.Keep && of(letter).Stands) gained++;
        bool Part(int at, int first) => at / width - first / width is var j && at % width - first % width is var i && j >= 0 && i >= 0 && j < stampHigh && i < stampWide && rows[j][i] != Letters.Keep;

        // 1. Nearness, as the place stands now.
        if (strewn.Near.Length > 0) Nearness(strewn.Near, near);
        if (strewn.Off.Length > 0) Nearness(strewn.Off, off);

        // 2. The eligible tiles.
        tiles.Clear();
        put.Clear();
        firsts.Clear();
        for (int at = 0; at < inside.Length; at++)
        {
            eligible[at] = band[at] == on && letters[at] == ground && !reserved[at]
                && (strewn.From <= 0 || deepInBand[at] >= strewn.From) && (strewn.To <= 0 || deepInBand[at] <= strewn.To)
                && (strewn.Near.Length == 0 || near[at] <= strewn.Within) && (strewn.Off.Length == 0 || off[at] > strewn.Clear)
                && (strewn.Side == 0 || side[at] * strewn.Side >= -strewn.Mix)
                && strewn.Where switch { RingWhere.AtWater => Water(at + 1) || Water(at - 1) || Water(at + width) || Water(at - width), RingWhere.OffShore or RingWhere.Island => OffShore(at), _ => true };
            if (eligible[at]) tiles.Add(at);
        }
        Visited += inside.Length;
        // In the heart of its ground: those tiles alone that lie furthest from the edge of it, and from what stands on it.
        if (strewn.Where == RingWhere.Heart && tiles.Count > 0)
        {
            int Deep(int at)
            {
                for (int far = 1; ; far++)
                    for (int j = -far; j <= far; j++)
                        for (int i = -far; i <= far; i++)
                        {
                            if (Math.Max(Math.Abs(i), Math.Abs(j)) != far || i * i + j * j > far * far + far) continue;
                            int x = at % width + i, y = at / width + j;
                            if (x < 0 || y < 0 || x >= width || y >= height || letters[y * width + x] != ground) return far;
                        }
            }
            int wide = Math.Max(stampWide, stampHigh), most = tiles.Max(Deep) - (wide > 3 ? (wide + 1) / 2 : wide > 1 ? 1 : 0); // (a thing of several tiles needs that many of them)
            foreach (int at in tiles) eligible[at] = Deep(at) >= most;
            tiles.RemoveAll(at => !eligible[at]);
        }

        // A tile of a landing: the first row has ground feet stand on to its north; the rows after it have water, or the landing, on every side.
        bool Out(int tile, int first, int row)
        {
            if (row == 0) return tile >= width && inside[tile - width] && !reserved[tile - width] && of(letters[tile - width]) is { Stands: true, Water: false }; // (and not where one only wades)
            foreach (int beside in (ReadOnlySpan<int>)[tile + 1, tile - 1, tile + width])
                if (!Part(beside, first) && !Water(beside)) return false;
            return true;
        }

        // A tile of an outcrop of rock: where water runs from it, there is water to its south, which is none of the outcrop's own.
        bool Runs(int tile, int i, int j) => rows[j][i] != strewn.Letter || (j == stampHigh - 1 && Water(tile + width));

        // 5. What changes as the line is laid: every tile of the thing bare and eligible, and apart from the line's others.
        bool Free(int at, bool first)
        {
            int ax = at % width, ay = at / width;
            if (ax + stampWide > width || ay + stampHigh > height) return false;
            for (int j = 0; j < stampHigh; j++)
                for (int i = 0; i < stampWide; i++)
                {
                    int tile = at + j * width + i;
                    if (rows[j][i] == Letters.Keep) continue;
                    if (strewn.Where == RingWhere.FromBank && !Out(tile, at, j)) return false;
                    if (strewn.Where == RingWhere.Outcrop && !Runs(tile, i, j)) return false;
                    if (!eligible[tile] || letters[tile] != ground) return false;
                    if (strewn.Apart > 1)
                        foreach (int other in put)
                            if (Math.Max(Math.Abs(other % width - (ax + i)), Math.Abs(other / width - (ay + j))) < strewn.Apart) return false;
                }
            if (first && strewn.GroupsApart > 1)
                foreach (int other in firsts)
                    if (Math.Max(Math.Abs(other % width - ax), Math.Abs(other / width - ay)) < strewn.GroupsApart) return false;
            return true;
        }

        // 6. The guard.
        bool Keeps(int at)
        {
            if (!blocks) return true;
            int ax = at % width, ay = at / width;
            bool ringed = true;
            for (int j = -1; j <= stampHigh && ringed; j++)
                for (int i = -1; i <= stampWide && ringed; i++)
                {
                    if (i >= 0 && i < stampWide && j >= 0 && j < stampHigh) continue;
                    int x = ax + i, y = ay + j;
                    ringed = x >= 0 && y >= 0 && x < width && y < height && inside[y * width + x] && of(letters[y * width + x]).Stands;
                }
            if (ringed) return true;
            Floods++;
            if (++stamp == int.MaxValue)
            {
                Array.Clear(seen);
                stamp = 1;
            }
            // The tiles feet stand on, flooded from '@' four ways with the thing's tiles taken out: every one is reached.
            for (int j = 0; j < stampHigh; j++)
                for (int i = 0; i < stampWide; i++)
                    if (Blocks(i, j)) seen[at + j * width + i] = stamp;
            if (seen[go] == stamp) return false;
            int qh = 0, qt = 0, reached = 1;
            seen[go] = stamp;
            queue[qt++] = go;
            while (qh < qt)
            {
                int here = queue[qh++];
                Visited++;
                foreach (int next in (ReadOnlySpan<int>)[here + 1, here - 1, here + width, here - width])
                {
                    if (seen[next] == stamp || !inside[next] || !of(letters[next]).Stands) continue;
                    seen[next] = stamp;
                    queue[qt++] = next;
                    reached++;
                }
            }
            return reached == standable - blocking;
        }

        void Write(int at)
        {
            for (int j = 0; j < stampHigh; j++)
                for (int i = 0; i < stampWide; i++)
                {
                    if (rows[j][i] == Letters.Keep) continue;
                    letters[at + j * width + i] = rows[j][i];
                    put.Add(at + j * width + i);
                }
            standable += gained - blocking;
        }

        // 4. A thing and the group it brings.
        void Place(int first)
        {
            int before = put.Count;
            Write(first);
            firsts.Add(first);
            if (strewn.GroupMost <= 0) return;
            int size = random.Between(strewn.GroupLeast, strewn.GroupMost), members = 1;
            for (int member = 1; member < size; member++)
                for (int t = 0; t < Ringed.Tries; t++)
                {
                    int x = first % width + random.Between(-strewn.Spread, strewn.Spread), y = first / width + random.Between(-strewn.Spread, strewn.Spread);
                    if (x < 0 || y < 0 || x >= width || y >= height) continue;
                    int at = y * width + x;
                    if (!Free(at, false) || !Keeps(at)) continue;
                    Write(at);
                    members++;
                    break;
                }
            // A group that did not reach its least is taken back whole: a stand of two is never one tree alone.
            if (members >= strewn.GroupLeast) return;
            for (int i = put.Count - 1; i >= before; i--) letters[put[i]] = ground;
            standable += (blocking - gained) * ((put.Count - before) / (stampWide * stampHigh));
            put.RemoveRange(before, put.Count - before);
            firsts.RemoveAt(firsts.Count - 1);
        }

        // 3. One tile in so many, over the list shuffled; or a count, each with its tries among the list.
        if (strewn.OneIn > 0)
        {
            for (int i = tiles.Count - 1; i > 0; i--)
            {
                int j = random.Below(i + 1);
                (tiles[i], tiles[j]) = (tiles[j], tiles[i]);
            }
            for (int i = 0; i < tiles.Count; i++)
            {
                bool roll = random.Below(strewn.OneIn) == 0;
                if (!roll || (strewn.Most > 0 && firsts.Count >= strewn.Most) || !Free(tiles[i], true) || !Keeps(tiles[i])) continue;
                Place(tiles[i]);
            }
        }
        else
        {
            int count = random.Between(strewn.Least, strewn.Most);
            if (tiles.Count == 0) return;
            for (int k = 0; k < count; k++)
                for (int t = 0; t < Ringed.Tries; t++)
                {
                    int at = tiles[random.Below(tiles.Count)];
                    if (!Free(at, true) || !Keeps(at)) continue;
                    Place(at);
                    break;
                }
        }
    }

    // True for a tile of the place that is water: ground that is an edge, with nothing on it or something.
    bool Water(int at) => at >= 0 && at < inside.Length && inside[at] && of(letters[at]).Water;

    // True for a tile of water with water on all eight sides.
    bool OffShore(int at)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (!Water(at + dy * width + dx)) return false;
        return true;
    }

    // Every tile's distance, the most of across and down, to the nearest tile holding one of some letters, capped at
    // Far: two sweeps, each tile taking the least of its eight neighbours' and one. (The rectangle has a ring of '?'
    // round the place, so a tile inside it has all eight.)
    void Nearness(string of, int[] map)
    {
        for (int at = 0; at < map.Length; at++) map[at] = of.Contains(letters[at]) ? 0 : Far + 1;
        for (int y = 1; y < height - 1; y++)
            for (int x = 1; x < width - 1; x++)
            {
                int at = y * width + x;
                map[at] = Math.Min(map[at], 1 + Math.Min(Math.Min(map[at - 1], map[at - width]), Math.Min(map[at - width - 1], map[at - width + 1])));
            }
        for (int y = height - 2; y >= 1; y--)
            for (int x = width - 2; x >= 1; x--)
            {
                int at = y * width + x;
                map[at] = Math.Min(map[at], 1 + Math.Min(Math.Min(map[at + 1], map[at + width]), Math.Min(map[at + width + 1], map[at + width - 1])));
            }
        Visited += 2 * map.Length;
    }
}
