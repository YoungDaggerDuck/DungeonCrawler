// What a plot strews over the stretches of valley that lie in it (decision 0165; Vales.cs walks the valleys, Plot.Vale keeps the result): the same rules of nature a meadow is strewn by (Strewing.cs, decision 0080), over
// each piece of valley in the plot's square.
//
// The plot looks at its own tiles, and a ring of none round them. Those that lie in a valley of a land's kind are that kind's bands, by how deep in it they lie; each piece of them that hangs together is a place of its own
// for the strewing, with a nature of its own from the seed, the plot and where the piece begins: a pool if it is broad enough and the kind has one, its patches, then every line of the kind in order. The guard a ringed
// place has holds here too: nothing that stops feet is laid where it would part the piece. And two things keep the valley a way: nothing is strewn within a tile or so of its middle line, and nothing on the plot's own
// outermost tiles, so that what one plot lays and what the next lays can never close the valley between them.
//
// A valley is as long as it is, so its lines are strewn by chance, one tile in so many, where a meadow's are counts.

using Engine;
using Game.Content;

namespace Game.Gen.Forms;

public static class ValeStrewing
{
    /// <summary>A piece of valley of fewer tiles than this is left bare.</summary>
    public const int Fewest = 12;

    /// <summary>What a plot strews over the valleys in it; nothing if none lies in it.</summary>
    public static ValeStamp? Of(Plan plan, int px, int py)
    {
        if (plan.Vales is not { } vales) return null;
        int x0 = px * Plots.Size, y0 = py * Plots.Size;
        if (!vales.Near(x0, y0, Plots.Size)) return null;

        // The plot's tiles, with a ring of none round them: which kind of valley each lies in, how deep, and how far from its middle line.
        const int wide = Plots.Size + 2;
        var kinds = new ValeRule?[wide * wide];
        var deep = new float[wide * wide];
        var mid = new float[wide * wide];
        var found = new List<ValeRule>();
        for (int gy = 1; gy <= Plots.Size; gy++)
            for (int gx = 1; gx <= Plots.Size; gx++)
            {
                int x = x0 + gx - 1, y = y0 + gy - 1;
                if (vales.At(x, y) == ValeAt.None) continue;
                BiomeAt at = plan.Map.At(x, y);
                if (at.Zone == 0 || at.Closing || plan.Rules.Biomes[at.Biome].Vale is not { } kind || vales.In(kind, x, y) is not var (d, m)) continue;
                (kinds[gy * wide + gx], deep[gy * wide + gx], mid[gy * wide + gx]) = (kind, (float)d, (float)m);
                if (!found.Contains(kind)) found.Add(kind);
            }
        if (found.Count == 0) return null;

        var stamp = new ValeStamp(x0, y0);
        var piece = new int[wide * wide];
        var queue = new List<int>();
        int pieces = 0;
        foreach (ValeRule kind in found)
            for (int from = 0; from < kinds.Length; from++)
            {
                if (kinds[from] != kind || piece[from] != 0) continue;
                // A piece of it that hangs together, four ways.
                pieces++;
                queue.Clear();
                queue.Add(from);
                piece[from] = pieces;
                for (int head = 0; head < queue.Count; head++)
                    foreach (int next in (ReadOnlySpan<int>)[queue[head] + 1, queue[head] - 1, queue[head] + wide, queue[head] - wide])
                        if (kinds[next] == kind && piece[next] == 0)
                        {
                            piece[next] = pieces;
                            queue.Add(next);
                        }
                if (queue.Count >= Fewest) Strew(plan, kind, stamp, x0, y0, px, py, from, queue, deep, mid);
            }
        return stamp.Count == 0 ? null : stamp;
    }

    // Strews one piece of valley, given by its tiles in the plot's square with its ring.
    static void Strew(Plan plan, ValeRule kind, ValeStamp stamp, int x0, int y0, int px, int py, int first, List<int> tiles, float[] deep, float[] mid)
    {
        const int wide = Plots.Size + 2;
        RingBand[] bands = kind.Ringed.Bands;
        var inside = new bool[wide * wide];
        var band = new int[wide * wide];
        var deepInBand = new int[wide * wide];
        var letters = new char[wide * wide];
        var reserved = new bool[wide * wide];
        Array.Fill(band, -1);
        Array.Fill(letters, Letters.Keep);
        int go = -1;
        foreach (int at in tiles)
        {
            int k = kind.BandAt(deep[at]), gx = at % wide, gy = at / wide;
            // How deep in its band: from the band's outer edge, 1 its outermost ring.
            double into = deep[at] + kind.Rim;
            for (int b = 0; b < k; b++) into -= kind.Deep[b];
            (inside[at], band[at], letters[at], deepInBand[at]) = (true, k, bands[k].Letter, Math.Max(1, (int)Math.Floor(into) + 1));
            // The way down its middle is kept clear, and so are the plot's own outermost tiles.
            reserved[at] = mid[at] < Vales.WayClear || gx == 1 || gy == 1 || gx == Plots.Size || gy == Plots.Size;
            if (go < 0 || mid[at] < mid[go]) go = at;
        }

        var meaning = new Dictionary<char, Ringed.Footing>();
        Ringed.Footing Of(char letter)
        {
            if (!meaning.TryGetValue(letter, out Ringed.Footing footing)) meaning[letter] = footing = Ringed.Footed(letter, kind.Kind.Legend);
            return footing;
        }

        // Its nature: from the seed, the plot and where the piece begins. Then as a ringed place: its pool, its patches, and every line.
        int nature = Hash.Mix(unchecked((int)Hash.Bits(px, py, Hash.Mix(plan.Seed, Parts.ValeStrewn))), first);
        if (kind.Ringed.Pool is { } pool) Ringed.Pool(pool, new Mulberry32(Hash.Mix(nature, Parts.Pool)), wide, wide, inside, band, deepInBand, letters, reserved, go, Of);
        for (int p = 0; p < kind.Ringed.Patches.Length; p++)
        {
            RingPool patch = kind.Ringed.Patches[p];
            var many = new Mulberry32(Hash.Mix(Hash.Mix(nature, Parts.Patch), p));
            int count = many.Between(patch.ManyLeast, patch.ManyMost);
            for (int n = 0; n < count; n++)
                Ringed.Pool(patch, new Mulberry32(Hash.Mix(Hash.Mix(Hash.Mix(nature, Parts.Patch), p), n + 1)), wide, wide, inside, band, deepInBand, letters, reserved, go, Of);
        }
        new Strewing(kind.Ringed, wide, wide, inside, band, deepInBand, letters, reserved, go, Of).Run(nature);

        foreach (int at in tiles)
        {
            if (letters[at] == bands[band[at]].Letter) continue;
            (ushort ground, ushort thing) = kind.Lays[letters[at]];
            // (The ground is said only where it is not the band's own: a patch, a pool.)
            stamp.Put(x0 + at % wide - 1, y0 + at / wide - 1, ground == kind.Grounds[band[at]] ? Tiles.None : ground, thing);
        }
    }
}
