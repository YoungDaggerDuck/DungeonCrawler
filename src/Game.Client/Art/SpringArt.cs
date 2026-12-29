// The water that comes out of springs in a rock (decision 0176; the mock-up is tools/mockups/springrock.py, which the owner approved on 27 December 2026 after a fall that ran over the rock was sent back: "waterfall wont work imagine player wants to mine that block etc..."). It does not run over the
// rock: from a cleft under the edge of a block's top it falls down that block's own front, a tile high, and breaks at its foot. Springs side by side make one broad fall. Take one away, and the fall is so much narrower.
//
// It is painted here, number by number as the mock-up has it, for as many springs side by side as there are: a loop of sixteen frames, twelve a second, of the sheet of water and of what it throws up at its foot; and, where it falls on dry ground, the puddle it makes there. Places are pixels from the west end of
// the fall and from the line its blocks' tops end at. Each picture's origin is the middle of the foot of them all. A picture is painted the first time it is asked for, two in a frame at the most (Ready), and kept.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class SpringArt
{
    /// <summary>
    /// How many frames the loop has, and how many of them pass in a second; and how many falls there are that look unlike each other: Looks of them for a cave's light, and as many again for the open day (from ByDay on; decision 0206), which are bluer, with less white in
    /// them: the day would make one white sheet of the others.
    /// </summary>
    public const int Frames = 16, Rate = 12, Looks = 3, ByDay = Looks;

    // How many pixels the water falls in a loop, how high the front of a block is, and how much room there is round it for what is thrown up.
    const int Run = 48, Tall = Look.TS, Pad = 14;

    static readonly Rgba[] tones = [.. new[] { "#123e50", "#1c5c71", "#30889e", "#50aebd", "#81dde2", "#b2f7f4", "#d3ffff", "#ecffff" }.Select(Rgba.Hex)];

    readonly Dictionary<(int Many, int Look), (PixelCanvas[] Falls, PixelCanvas[] Foams, int Made)> made = [];
    readonly Dictionary<(int, int), PixelCanvas> puddles = [];

    /// <summary>Where the foot of a fall is in its pictures, down; across it is their middle.</summary>
    public const int Foot = Pad + Tall;

    /// <summary>True once all the pictures of so many springs side by side are there.</summary>
    public bool IsPainted(int many, int look) => made.TryGetValue((many, look), out var kept) && kept.Made == Frames;

    /// <summary>The pictures of so many springs side by side, of one of the looks: the water, and what it throws up. Nothing until all of them are painted, some of them at each asking.</summary>
    public (PixelCanvas[] Falls, PixelCanvas[] Foams)? Of(int many, int look)
    {
        if (!made.TryGetValue((many, look), out var kept)) kept = (new PixelCanvas[Frames], new PixelCanvas[Frames], 0);
        for (int k = 0; k < 3 && kept.Made < Frames; k++, kept.Made++) (kept.Falls[kept.Made], kept.Foams[kept.Made]) = (Fall(many, kept.Made, 2 * (look % Looks), look >= ByDay), Foam(many, kept.Made, 2 * (look % Looks), look >= ByDay));
        made[(many, look)] = kept;
        return kept.Made == Frames ? (kept.Falls, kept.Foams) : null;
    }

    static double Own(int i, int j, int salt) => Hash.Hash2(i, j, 0x5B10 + salt);

    // The sheet of water: hard at its edges. What is under 0 is nothing.
    static PixelCanvas Fall(int many, int frame, int seed, bool day)
    {
        double wide = many * Look.TS, gone = Run * (double)frame / Frames, turn = frame * Math.PI / 4;
        return Painted(many, (u, v) =>
        {
            double t = -9;
            // The cleft it comes out of: dark, its upper edge a row of low arches as stones make them, a gleam where the water gathers in it.
            double arch = 2.1 - 1.2 * Math.Pow(Math.Abs(Math.Sin(u * 0.36 + seed + 0.6)), 0.8) + 1.5 * Math.Clamp(3.4 - Math.Min(u - 0.6, wide - 0.6 - u), 0, 3.4) / 3.4;
            if (v > arch && v < 5.4 && u > 1 && u < wide - 1) t = v > arch + 1 && Math.Sin(u * 1.3 + turn / 2) > 0.86 ? 1.6 : 0;
            // The fall: it narrows a little under the cleft and spreads toward its foot. Threads two pixels broad that lean together a little, each of its own tone; down two of three runs a light, longer than it is broad; where it leaps out it is lightest, under that one sees the rock through it a
            // little, and toward the foot it goes white.
            double left = 2.7 + 0.9 * Math.Sin(v * 0.42 + seed) - 1.5 * Math.Pow(Math.Clamp(v / Tall, 0, 1), 1.4) + 0.9 * Math.Exp(-(v - 5) * (v - 5) / 6.76), right = wide - left * 0.9 - 0.35 * Math.Sin(v * 0.6 + seed * 2.1);
            double edge = 3.4 + 0.5 * Math.Sin(u * 0.55 + seed * 1.7), down = v - edge;
            if (down <= 0 || v >= Tall + 2.5 || u <= left || u >= right) return t; // (a little farther down than its rock, under what breaks there)
            int thread = (int)Math.Floor(u / 2 + 0.45 * Math.Sin(v * 0.34 + seed) + 40);
            double own = Own(thread, 7, seed), two = Own(thread, 8, seed), runs = (down - gone) / 16 + 7 * two;
            runs -= Math.Floor(runs);
            t = 3 + 2.1 * (own - 0.5) + 1.5 * Math.Clamp((v - 7.5) / 7.5, 0, 1);
            if (two > 0.30 && runs < 0.40) t += 1.7 - 1.6 * runs;
            if (own < 0.16 && down > 2.5 && v < 12) t -= 0.9;
            if (Math.Min(u - left, right - u) < 1) t -= 1;
            if (down < 1.1) t = 5.6 + 0.9 * Math.Sin(u * 0.9 + turn);
            else if (down < 2.2) t += 1;
            return Math.Clamp(day ? 3.0 + 1.3 * (t - 4.3) : t, 1.2, 6.6);
        });
    }

    // Where it breaks: white heads that swell and sink in a low arc along its foot, drops thrown up, and flecks of foam that run off and go out.
    static PixelCanvas Foam(int many, int frame, int seed, bool day)
    {
        double wide = many * Look.TS, p = (double)frame / Frames;
        int heads = 4 + 5 * many;
        var rounds = new List<(double X, double Y, double R, double Flat, Func<double, double, double, double> Tone)>();
        for (int j = 0; j < 8 * many; j++)
        {
            double e = (p + Own(j, 1, 41 + seed)) % 1, way = Math.PI * (0.06 + 0.88 * Own(j, 2, 41 + seed)), far = 3 + 9 * e;
            rounds.Add((3 + (wide - 6) * Own(j, 4, 41 + seed) + far * Math.Cos(way), Tall + 1.5 + 0.8 * far * Math.Sin(way), 1.25 * (1 - e) + 0.35, 1.2, e < 0.5 ? (_, _, _) => 5.4 : (_, _, _) => 4.4));
        }
        foreach ((double line, double broad, int off) in ((double, double, int)[])[(Tall + 0.2, 2.3, 0), (Tall + 2.6, 1.9, 3)])
        {
            int n = heads - off / 2;
            for (int j = 0; j < n; j++)
            {
                double f = Own(j, off, 31 + seed), x = 2.2 + (wide - 4.4) * (j + 0.5 + 0.5 * (Own(j, off + 1, 31 + seed) - 0.5)) / n, from = (x - wide / 2) / (wide / 2), beat = Math.Sin(2 * Math.PI * (p + f));
                double y = line + 1.6 * (1 - from * from) + 1.3 * (f - 0.5) - 0.9 * beat, r = broad * (0.66 + 0.60 * Own(j, off + 2, 31 + seed)) * (0.88 + 0.20 * beat);
                rounds.Add((x, y, r, 1.15, (dx, dy, d) => Math.Clamp(5 - 2.3 * (dx * 0.5 + dy * 0.85) / r - (d > 0.84 ? 0.8 : 0), 2.6, 6.6)));
            }
        }
        var drops = new List<(double X, double Y)>();
        for (int j = 0; j < 2 + 2 * many; j++)
        {
            double e = (2 * p + Own(j, 1, 51 + seed)) % 1;
            drops.Add((2 + (wide - 4) * Own(j, 2, 51 + seed) + 4 * (Own(j, 3, 51 + seed) - 0.5) * e, Tall - 1 - (6 + 5 * Own(j, 4, 51 + seed)) * 4 * e * (1 - e)));
        }
        return Painted(many, (u, v) =>
        {
            double t = -9;
            foreach (var (x, y, r, flat, tone) in rounds)
            {
                double dx = u - x, dy = v - y, d = Math.Sqrt(dx * dx + dy * dy * flat * flat) / r;
                if (d < 1) t = tone(dx, dy, d) - (day ? 0.7 : 0);
            }
            foreach ((double x, double y) in drops)
                if (Math.Abs(u - x) < 0.6 && Math.Abs(v - y) < 0.6) t = 6.4;
            return t;
        });
    }

    static PixelCanvas Painted(int many, Func<double, double, double> toned)
    {
        var picture = new PixelCanvas(many * Look.TS + 2 * Pad, Tall + 2 * Pad);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (toned(x - Pad + 0.5, y - Pad + 0.5) is > -8 and var t) picture.SetPixel(x, y, tones[Math.Clamp((int)Math.Round(t), 0, tones.Length - 1)]);
        return picture;
    }

    /// <summary>The puddle a fall makes on ground that is no water of its own: shallow, its edge loose and light; its middle is the middle of the fall's foot, some pixels out.</summary>
    public PixelCanvas Puddle(int many, int look)
    {
        if (puddles.TryGetValue((many, look), out PixelCanvas? kept)) return kept;
        int wide = many * Look.TS + 10, high = 17;
        var puddle = new PixelCanvas(wide, high);
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                double dx = (x + 0.5 - wide / 2.0) / (wide / 2.0 - 1), dy = (y + 0.5 - high / 2.0) / (high / 2.0 - 1), d = Math.Pow(Math.Pow(Math.Abs(dx), 2.6) + Math.Pow(Math.Abs(dy), 2.2), 0.42) + 0.30 * (Noise.VNoise(x / 6.0 + 31 * look, y / 5.0 + 7 * many, 0x5B7D) - 0.5);
                if (d >= 1) continue;
                puddle.SetPixel(x, y, d > 0.86 ? tones[5].WithAlpha(210) : d > 0.70 ? tones[4].WithAlpha(190) : tones[3].WithAlpha(180));
            }
        return puddles[(many, look)] = puddle;
    }
}
