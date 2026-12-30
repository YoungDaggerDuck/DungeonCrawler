// A way over the water of a natural place to the island in it (decision 0230; Content's RingCrossing says of what): from a tile of the island over the water to the shore, by the shortest way where every tile of water costs what chance says, so that it winds; of all the places at the shore it could end at, the one whose way is nearest to a length that is drawn.
//
// It draws from a generator of its own, made from the place's nature, as every line that strews does.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

static class Crossing
{
    static readonly (int X, int Y)[] beside = [(1, 0), (0, 1), (-1, 0), (0, -1)];

    /// <summary>Lays it into the letters of a place; `stands` says on which of them feet do. It says of how many tiles it is: none, where there is no way.</summary>
    public static int Lay(RingCrossing rule, Mulberry32 random, int width, int height, bool[] inside, char[] letters, Func<char, bool> stands)
    {
        int island = Array.IndexOf(letters, rule.Island);
        if (island < 0) return 0;
        // The island: all that is joined to its letter without a tile of water between.
        var isle = new bool[letters.Length];
        var queue = new Queue<int>([island]);
        isle[island] = true;
        while (queue.TryDequeue(out int at))
            foreach (int next in Beside(at))
                if (inside[next] && letters[next] != rule.Over && letters[next] != Letters.Keep && !isle[next])
                {
                    isle[next] = true;
                    queue.Enqueue(next);
                }
        var dear = new int[letters.Length];
        for (int at = 0; at < dear.Length; at++) dear[at] = 1 + random.Below(9);
        int long_ = random.Between(rule.Least, rule.Most);
        var cost = new int[letters.Length];
        var from = new int[letters.Length];
        var steps = new int[letters.Length];
        Array.Fill(cost, int.MaxValue);
        Array.Fill(from, -1);
        var open = new PriorityQueue<int, (int, int)>();
        int order = 0;
        for (int at = 0; at < letters.Length; at++)
        {
            if (!isle[at]) continue;
            foreach (int next in Beside(at))
                if (letters[next] == rule.Over && inside[next] && dear[next] < cost[next])
                {
                    (cost[next], steps[next], from[next]) = (dear[next], 1, -1);
                    open.Enqueue(next, (cost[next], order++));
                }
        }
        int end = -1, off = int.MaxValue;
        while (open.TryDequeue(out int at, out (int Cost, int) key))
        {
            if (key.Cost > cost[at]) continue;
            // (Once it is beside the shore it is there: it does not run along it, nor along the island.)
            bool ashore = Beside(at).Any(k => inside[k] && !isle[k] && letters[k] != rule.Over);
            foreach (int next in Beside(at))
            {
                if (!inside[next] || isle[next]) continue;
                if (letters[next] != rule.Over)
                {
                    // It comes ashore here. (Of a small water the longest way there is may be shorter than it is to be.)
                    if (stands(letters[next]) && steps[at] >= 2 && Math.Abs(steps[at] - long_) < off) (off, end) = (Math.Abs(steps[at] - long_), at);
                    continue;
                }
                if (ashore || cost[at] + dear[next] >= cost[next] || Beside(next).Any(k => isle[k])) continue;
                (cost[next], steps[next], from[next]) = (cost[at] + dear[next], steps[at] + 1, at);
                open.Enqueue(next, (cost[next], order++));
            }
        }
        int laid = 0;
        for (int at = end; at >= 0; at = from[at], laid++) letters[at] = rule.Letter;
        return laid;

        IEnumerable<int> Beside(int at)
        {
            foreach ((int dx, int dy) in beside)
                if (at % width + dx is >= 0 and var x && x < width && at / width + dy is >= 0 and var y && y < height) yield return y * width + x;
        }
    }
}
