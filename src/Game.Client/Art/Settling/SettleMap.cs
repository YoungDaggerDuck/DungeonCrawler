// Where things settle on somebody (decision 0178; the owner, 27 December 2026: "do we really need a sheet with ash on all? Or can we do this by 'physics' and calculate it so we don't have to do gazillion drawing as armor sets increase"). It is worked out once for everybody from each side, from how they look standing there, with all they
// wear; nobody draws it, and what is new to wear has one from the day it is made.
//
// Every pixel of a figure knows how near us it lies (FigureParts.cs), and that and where it is on the screen is its place in the world: how high it is, and how far back. From its neighbours' places follows which way it faces. Something lies where it is flat, and where nothing is above it: not on what is under a brim, not on a chin.
// Where nobody knows how near anything lies (a beast, a rabbit), it is told from the outline: the further down from its top in its own column, the steeper.
//
// Of all those places a rank says which is covered first: the flattest, in patches as broad as the kind gathers in. The ranks are spread evenly, so half as much covers half as many, and each step that takes some of it off takes as much as the last.

using Engine;

namespace Game.Art;

public sealed class SettleMap
{
    const int Wide = SettleField.Wide, High = SettleField.High, Field = Wide * High;

    // How deep a place on the ground lies on the screen for how far back it is, as the sculptures are seen (tools/mockups/sculpt.py, DEEP); and what the numbers of how near a pixel is are: twice it, from so far behind (export_figure.py, LEVEL).
    const double Deep = 0.64, Level = 20;

    /// <summary>How flat each place is, from 0 for one where nothing lies to 255 for a floor under the open sky; and how high over the ground it is, in pixels.</summary>
    public readonly byte[] Flat = new byte[Field], Up = new byte[Field];

    /// <summary>Which part of them each place is of, and the place that goes with them (SettleField).</summary>
    public readonly byte[] Part = new byte[Field];
    public readonly int AnchorX, AnchorY;

    readonly byte[]?[] ranks = new byte[]?[16];

    public SettleMap(SettleField standing)
    {
        standing.Part.CopyTo(Part, 0);
        (AnchorX, AnchorY) = (standing.AnchorX, standing.AnchorY);
        if (standing.Deep) FromDepth(standing);
        else FromOutline(standing);
    }

    void FromDepth(SettleField of)
    {
        // How near each pixel lies, smoothed with those round it that belong with it: it is told in halves of a pixel, and a slope of those is steps.
        Span<float> near = stackalloc float[Field];
        for (int y = 0; y < High; y++)
            for (int x = 0; x < Wide; x++)
            {
                int at = y * Wide + x;
                if (of.Part[at] == 0) continue;
                float sum = 0, many = 0;
                for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                        if (Joined(of, at, x + dx, y + dy, out int q)) (sum, many) = (sum + of.Near[q], many + 1);
                near[at] = (float)(sum / many / 2 - Level);
            }

        // Where each is in the world, and what is highest over every place of the ground.
        Span<float> top = stackalloc float[Wide * 64], z = stackalloc float[Field], back = stackalloc float[Field];
        for (int at = 0; at < Field; at++)
        {
            if (of.Part[at] == 0) continue;
            double row = at / Wide - SettleField.FeetY + 0.5, far = near[at];
            (z[at], back[at]) = ((float)((Deep * far - row) / (1 + Deep * Deep)), (float)((far + Deep * row) / (1 + Deep * Deep)));
            int over = at % Wide + Wide * Math.Clamp((int)Math.Round(back[at]) + 32, 0, 63);
            top[over] = Math.Max(top[over], z[at]);
        }
        for (int y = 1; y < High - 1; y++)
            for (int x = 1; x < Wide - 1; x++)
            {
                int at = y * Wide + x;
                if (of.Light[at] == 0) continue;
                double down = Slope(of, near, at, x, y - 1, x, y + 1), across = Slope(of, near, at, x - 1, y, x + 1, y);
                double a = across / (1 + Deep * Deep), b = (down + Deep) / (1 + Deep * Deep), c = (Deep * down - 1) / (1 + Deep * Deep), flat = b / Math.Sqrt(a * a + b * b + c * c);
                // Something over it, within a pixel of its place on the ground: under a brim there is no sky.
                int cell = x + Wide * Math.Clamp((int)Math.Round(back[at]) + 32, 0, 63);
                if (top[cell] > z[at] + 2.6f) flat = 0;
                Flat[at] = (byte)Math.Clamp(flat * 255, 0, 255);
                Up[at] = (byte)Math.Clamp(z[at], 0, 255);
            }
    }

    // How fast what is seen comes nearer from one neighbour of a pixel to the one across from it: from the pixel itself where one of them is not there, or belongs to something else.
    static double Slope(SettleField of, ReadOnlySpan<float> near, int at, int x0, int y0, int x1, int y1)
    {
        bool before = Joined(of, at, x0, y0, out int p), after = Joined(of, at, x1, y1, out int q);
        return before && after ? (near[q] - near[p]) / 2 : after ? near[q] - near[at] : before ? near[at] - near[p] : 0;
    }

    static bool Joined(SettleField of, int at, int x, int y, out int q)
    {
        q = y * Wide + x;
        return x >= 0 && y >= 0 && x < Wide && y < High && of.Part[q] == of.Part[at] && Math.Abs(of.Near[q] - of.Near[at]) <= 7;
    }

    void FromOutline(SettleField of)
    {
        int first = High, last = 0;
        for (int at = 0; at < Field; at++)
            if (of.Part[at] != 0) (first, last) = (Math.Min(first, at / Wide), Math.Max(last, at / Wide));
        double round = Math.Max(4, 0.42 * (last - first + 1));
        for (int x = 0; x < Wide; x++)
        {
            int top = -1;
            for (int y = 0; y < High; y++)
            {
                int at = y * Wide + x;
                if (of.Part[at] == 0)
                {
                    // What begins again further down is under what is over it.
                    if (top >= 0) break;
                    continue;
                }
                if (top < 0) top = y;
                double down = (y - top) / round;
                if (of.Light[at] == 0 || down >= 1) continue;
                Flat[at] = (byte)(255 * Math.Sqrt(1 - down * down) * (0.80 + 0.20 * (of.Light[at] - 1) / 6.0));
                Up[at] = (byte)Math.Clamp(SettleField.FeetY - y, 0, 255);
            }
        }
    }

    /// <summary>
    /// How far the upper half of somebody has moved from one picture of them to another: of all the ways to lay the one over the other, up to three pixels off, the one in which most of them is the same. So what lies on a beast goes up and down with its back as it walks.
    /// </summary>
    public static (int X, int Y) Moved(in Seen from, in Seen to)
    {
        (int X, int Y) best = (0, 0);
        int most = -1;
        for (int dy = -3; dy <= 3; dy++)
            for (int dx = -3; dx <= 3; dx++)
            {
                int same = 0;
                for (int y = 0; y < (from.Height + 1) / 2 + 2; y++)
                    for (int x = 0; x < from.Width; x++)
                    {
                        uint was = from.Colour.GetPacked(x, y);
                        int tx = x - from.OriginX + to.OriginX + dx, ty = y - from.OriginY + to.OriginY + dy;
                        if (was != 0 && tx >= 0 && ty >= 0 && tx < to.Width && ty < to.Height && to.Colour.GetPacked(tx, ty) == was) same++;
                    }
                // Of two alike the nearer.
                same = same * 16 - dx * dx - dy * dy;
                if (same > most) (best, most) = ((dx, dy), same);
            }
        return best;
    }

    /// <summary>For each place, when it is covered by a kind as more and more of it settles: from 1 for the first to 255 for the last, 0 for never.</summary>
    public byte[] Rank(SettleKind kind)
    {
        if (ranks[kind.Number] is { } known) return known;
        var rank = new byte[Field];
        var places = new List<(double Late, int At)>();
        for (int at = 0; at < Field; at++)
        {
            double flat = Flat[at] / 255.0;
            if (flat < kind.Flat || Flat[at] == 0) continue;
            int u = at % Wide - AnchorX + 64, v = at / Wide - AnchorY + 64;
            double patch = Noise.VNoise(u / kind.Across, v / kind.Across, 0x5E77 + kind.Number), grain = Hash.Hash2(u, v, 0x5E70 + kind.Number);
            places.Add(((1 - kind.Chance) * (1 - (flat - kind.Flat) / (1 - kind.Flat)) + kind.Chance * (kind.Across > 1.4 ? 0.72 * (1 - patch) + 0.28 * grain : grain), at));
        }
        places.Sort();
        for (int k = 0; k < places.Count; k++) rank[places[k].At] = (byte)(1 + 254 * k / Math.Max(1, places.Count));
        return ranks[kind.Number] = rank;
    }
}
