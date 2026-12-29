// A hollow in a mass of harder rock (Masses.cs): what it is, where its middle lies and in which layer of which mass. It is laid out, its letters drawn and its things strewn, when a tile of it is first asked after, by a generator of its own; so a great mass costs
// nothing until somebody comes near one of its hollows.
//
// A hollow ends where its layer does (Masses.Shut): nothing leads past the harder rock, and rock is left between it and the open. So its letters are clipped as they are laid. What would be cut in two by that is left out whole, a pool or a thing over several tiles;
// and of the room only its largest piece is kept, so that nothing of it lies shut off. (There is next to nothing left to clip: the room's outline is made of what the layer leaves it, before anything is laid in it.)

using Engine;

namespace Game.Gen;

public sealed class MassHollow(Mass mass, StructureRule rule, int x, int y, int half, int layer)
{
    Laid? laid;
    int half = half;

    public Mass Mass => mass;
    public StructureRule Rule => rule;

    /// <summary>Its middle, about; how far from it, across or down, anything of it lies at the most; and the layer of its mass it is in.</summary>
    public int X => x;
    public int Y => y;
    public int Half => half;
    public int Layer => layer;

    public bool Near(int tx, int ty) => tx >= x - half && tx <= x + half && ty >= y - half && ty <= y + half;

    /// <summary>Lays it at once, and from now on it is as broad as it is, not as it might have been.</summary>
    public MassHollow Measured(Plan plan)
    {
        Laid it = Laid(plan);
        half = 1;
        for (int j = 0; j < it.Height; j++)
            for (int i = 0; i < it.Width; i++)
                if (it.Rows[j][i] != Letters.Keep) half = Math.Max(half, Math.Max(Math.Abs(it.X + i - x), Math.Abs(it.Y + j - y)) + 1);
        return this;
    }

    /// <summary>The hollow as it is laid.</summary>
    public Laid Laid(Plan plan)
    {
        if (laid != null) return laid;
        var random = new Mulberry32(Hash.Bits(x, y, Hash.Mix(plan.Seed, rule.Generator)));
        string[] letters = Forms.Ringed.Lay(rule, random, (dx, dy) => plan.Masses!.Shut(mass, layer, x + dx, y + dy));
        int left = x - letters[0].Length / 2, top = y - letters.Length / 2, biome = rule.InMass;
        Clip(plan, letters, left, top);
        return laid = new Laid(rule, letters, left, top, biome, plan.Rules.Biomes[biome], plan.Seed);
    }

    void Clip(Plan plan, string[] letters, int left, int top)
    {
        int wide = letters[0].Length, high = letters.Length;
        char floor = rule.Kind.Ringed!.Bands[0].Letter;
        var all = new char[wide * high];
        var cut = new bool[wide * high];
        bool any = false;
        for (int j = 0; j < high; j++)
            for (int i = 0; i < wide; i++)
            {
                int at = j * wide + i;
                all[at] = letters[j][i];
                if (all[at] == Letters.Keep || !plan.Masses!.Shut(mass, layer, left + i, top + j)) continue;
                (cut[at], any) = (true, true);
            }
        if (!any) return;
        // What lies over several tiles, water or a thing: every tile of one that is cut anywhere, or touches a tile that is, is floor.
        var queue = new List<int>();
        bool Whole(char letter) => Forms.Ringed.Footed(letter, rule.Kind.Legend).Water || rule.Kind.Legend.Any(l => l.Letter == letter && l.State != 0);
        for (int at = 0; at < all.Length; at++)
        {
            if (!cut[at]) continue;
            foreach (int beside in Beside(at, wide, high))
                if (!cut[beside] && all[beside] != Letters.Keep && Whole(all[beside])) queue.Add(beside);
            if (Whole(all[at])) queue.Add(at);
        }
        var seen = new HashSet<int>(queue);
        for (int head = 0; head < queue.Count; head++)
        {
            foreach (int beside in Beside(queue[head], wide, high))
                if (all[beside] != Letters.Keep && Whole(all[beside]) && seen.Add(beside)) queue.Add(beside);
        }
        foreach (int at in queue) all[at] = floor;
        for (int at = 0; at < all.Length; at++)
            if (cut[at]) all[at] = Letters.Keep;
        // The largest piece of what is left.
        var piece = new int[all.Length];
        int best = 0, most = 0, pieces = 0;
        for (int at = 0; at < all.Length; at++)
        {
            if (all[at] == Letters.Keep || piece[at] != 0) continue;
            queue.Clear();
            queue.Add(at);
            piece[at] = ++pieces;
            for (int head = 0; head < queue.Count; head++)
                foreach (int beside in Beside(queue[head], wide, high))
                    if (all[beside] != Letters.Keep && piece[beside] == 0)
                    {
                        piece[beside] = pieces;
                        queue.Add(beside);
                    }
            if (queue.Count > most) (best, most) = (pieces, queue.Count);
        }
        for (int j = 0; j < high; j++)
        {
            for (int i = 0; i < wide; i++)
                if (piece[j * wide + i] != best) all[j * wide + i] = Letters.Keep;
            letters[j] = new string(all, j * wide, wide);
        }
    }

    static IEnumerable<int> Beside(int at, int wide, int high)
    {
        int x = at % wide, y = at / wide;
        if (x > 0) yield return at - 1;
        if (x < wide - 1) yield return at + 1;
        if (y > 0) yield return at - wide;
        if (y < high - 1) yield return at + wide;
    }
}
