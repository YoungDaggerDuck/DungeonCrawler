// The sheets of the far lands' grounds (milestone 30; the hub is PlainLook.cs, the other hands are in PlainLook.Hands.cs): snow, and the ice of a pond.

using Engine;

namespace Game.Art.Terrain;

public sealed partial class PlainLook
{
    // Snow the wind has been over (tools/mockups, the lands' own round): flat and calm, a shade darker over broad places; and here and there ridges one under another. The crest of one is a band of light, under it, in its lee, lies a crisp line of blue that fades out below;
    // they grow thin and end where the wind has not been. Thirty-four ridges down the sheet and ten across it, so that it fits itself: fifteen pixels from one to the next. A glint here and there.
    byte[] PaintSnow()
    {
        const double apart = Across / 34.0;
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                double broad = 0.72 * Field(x, y, 84, 66, 61) + 0.28 * Field(x, y, 21, 17, 62), way = y * 34.0 / Across + x * 10.0 / Across + (40 * (Field(x, y, 60, 63) - 0.5) + 13 * (Field(x, y, 21, 64) - 0.5)) / apart;
                double below = (way - Math.Floor(way)) * apart, above = apart - below;
                double much = Smooth(0.53, 0.68, 0.66 * Field(x, y, 40, 30, 65) + 0.34 * Field(x, y, 18, 14, 66)) * (0.55 + 0.45 * Smooth(0.35, 0.65, Field(x, y, 50, 40, 67)));
                double t = Body + (broad < 0.40 ? -1 : broad > 0.66 ? 1 : 0);
                if (above < 3.4 * much) t += 1.6;
                else if (below < 1.9 * much && much > 0.28) t -= 2;
                else if (below < 5.4 * much && much > 0.44) t -= 1;
                double glint = Hash.Hash2(x, y, Salt + 68);
                sheet[y * Across + x] = glint > 0.9982 ? (byte)(Steps - 1) : glint < 0.0016 ? Tone(t - 1) : Tone(t);
            }
        return sheet;
    }

    // Snow that has lain down in drifts on clods (the same as PaintClods lays, by the same numbers): whole where it is deep, and at its edge first in the joints between them, so that a clod or two stands out of it there. Its upper edge is lit, its lower one blue, and the earth under that in its shade. Three bits: the blue, its body, its light.
    byte[] WithSnow(byte[] sheet, double size, double sway)
    {
        bool Lies(int x, int y)
        {
            x = Wrap(x, Across);
            y = Wrap(y, Across);
            double deep = (0.68 * Field(x, y, 40, 32, 86) + 0.32 * Field(x, y, 14, 87) - 0.585) / 0.05;
            if (deep <= 0 || deep >= 1) return deep >= 1;
            return Shapes(x + sway * 2 * (Field(x, y, 6, 3) - 0.5), y + sway * 2 * (Field(x, y, 6, 4) - 0.5), size, 0.86, 1, 10).Edge < 5.5 * deep;
        }
        var lies = new bool[Across * Across];
        for (int y = 0; y < Across; y++) for (int x = 0; x < Across; x++) lies[y * Across + x] = Lies(x, y);
        bool At(int x, int y) => lies[Wrap(y, Across) * Across + Wrap(x, Across)];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                if (lies[at]) sheet[at] = (byte)(!At(x, y + 1) ? Steps : !At(x, y - 1) || !At(x - 1, y) && At(x, y + 2) ? Steps + 2 : Steps + 1);
                else if (At(x, y - 1) && sheet[at] > 0) sheet[at]--;
            }
        return sheet;
    }

    // Slabs in rows a tile high, each as long as it happened to be, one row's joints over the middles of the next one's: each its own tone, light along its upper left and shade along its lower right, a corner off here and a crack there; and now and then one that is gone, where grass has come up. Bits: two tones of grass, and its light.
    byte[] PaintPavers()
    {
        const int high = 16;
        var sheet = new byte[Across * Across];
        for (int row = 0; row < Across / high; row++)
        {
            // How the row is divided: lengths of 13 to 26 pixels that add up to all of it.
            var ends = new List<int> { 0 };
            for (int n = 0; ends[^1] < Across; n++) ends.Add(ends[^1] + 13 + Hash.Below(n, row, Salt + 120, 14));
            double fits = (double)Across / ends[^1];
            int turn = Hash.Below(row, 3, Salt + 121, Across);
            for (int n = 0; n + 1 < ends.Count; n++)
            {
                int from = (int)Math.Round(ends[n] * fits), to = (int)Math.Round(ends[n + 1] * fits), wide = to - from;
                double own = Hash.Hash2(n, row, Salt + 122), gone = Hash.Hash2(n, row, Salt + 123), cracked = Hash.Hash2(n, row, Salt + 124), leans = 0.5 + Hash.Hash2(n, row, Salt + 125), corner = Hash.Hash2(n, row, Salt + 126);
                for (int v = 0; v < high; v++)
                    for (int u = 0; u < wide; u++)
                    {
                        int x = Wrap(from + u + turn, Across), y = row * high + v;
                        double rough = Field(x, y, 5, 127) - 0.5;
                        // How far in from its edge, worn round at its corners.
                        double l = u + 0.5, r = wide - u - 0.5, t = v + 0.5, b = high - v - 0.5, side = Math.Min(l, r), end = Math.Min(t, b), edge = Math.Min(side, end) + 1.1 * rough;
                        if (side < 3.2 && end < 3.2) edge = Math.Min(edge, 3.2 - Math.Sqrt((3.2 - side) * (3.2 - side) + (3.2 - end) * (3.2 - end)) + rough);
                        if (corner < 0.16) edge = Math.Min(edge, (l + t) * 0.7 - 4.2 + rough);
                        else if (corner > 0.86) edge = Math.Min(edge, (r + b) * 0.7 - 4.2 + rough);
                        double green = 0.7 * Field(x, y, 33, 27, 128) + 0.3 * Field(x, y, 9, 129);
                        int tone;
                        if (gone < 0.06 && edge > 1.6 + 3.4 * (Field(x, y, 6, 134) - 0.35) || edge < 0.9 && (green > 0.56 || gone < 0.06)) tone = Steps + (Hash.Hash2(x, y, Salt + 130) < 0.30 ? 1 : Hash.Hash2(x, y, Salt + 131) < 0.16 ? 2 : 0);
                        else if (edge < 0.9) tone = 0;
                        else
                        {
                            double s = Body + 1.8 * (own - 0.5) + 0.9 * (Field(x, y, 21, 132) - 0.5);
                            if (edge < 1.9) s += Math.Min(l, t) < Math.Min(r, b) ? 1.3 : -1.1;
                            if (cracked < 0.20 && Math.Abs(u - wide / 2.0 - (v - high / 2.0) * (leans - 1) * 1.6 - 5 * (Field(x, y, 7, 133) - 0.5)) < 0.55) s -= 2.4;
                            tone = Tone(s);
                        }
                        sheet[y * Across + x] = (byte)tone;
                    }
            }
        }
        return sheet;
    }

    // Small stones, two pixels each, each of its own tone by a little: a flower with eight petals in a ring, a smaller one where four of those meet, and a wave between; where they have come out there is earth. Bits: pairs of cream, blue, deep blue, teal, gold, red, and two of the earth under it.
    byte[] PaintMosaic()
    {
        var sheet = new byte[Across * Across];
        for (int j = 0; j < Across / 2; j++)
            for (int i = 0; i < Across / 2; i++)
            {
                double u = i % 32 - 15.5, v = j % 32 - 15.5, r = Math.Sqrt(u * u + v * v), a = Math.Atan2(v, u);
                double cu = (i + 16) % 32 - 15.5, cv = (j + 16) % 32 - 15.5, cr = Math.Sqrt(cu * cu + cv * cv), ca = Math.Atan2(cv, cu);
                double petal = 4.6 + 5.9 * Math.Pow(Math.Abs(Math.Cos(4 * a)), 0.55), small = 2.4 + 2.9 * Math.Pow(Math.Abs(Math.Cos(2 * ca)), 0.6);
                int of = r < 2.3 ? 4 : r < 3.6 ? 2 : r < petal ? (r < petal - 1.5 ? ((int)Math.Floor((a + Math.PI) / (Math.PI / 4) + 0.5) & 1) == 0 ? 3 : 1 : 2) : r < 11.0 ? 0 : r < 12.3 ? 2 : r < 13.4 ? 4 : r < 14.4 ? 2
                    : cr < 1.5 ? 4 : cr < small ? 5 : cr < 6.3 ? 0 : cr < 7.3 ? 1 : 0;
                int x = 2 * i, y = 2 * j;
                double worn = 0.62 * Field(x, y, 41, 35, 141) + 0.26 * Field(x, y, 11, 142) + 0.12 * Hash.Hash2(i, j, Salt + 143);
                bool gone = worn > 0.585;
                int tone = Steps + (gone ? 12 + (Field(x, y, 6, 144) > 0.5 ? 1 : 0) : 2 * of + (Hash.Hash2(i, j, Salt + 145) < 0.42 ? 1 : 0));
                for (int k = 0; k < 4; k++) sheet[(y + k / 2) * Across + x + k % 2] = (byte)tone;
                // (Here and there the joint beside one is to be told.)
                if (!gone && Hash.Hash2(i, j, Salt + 146) < 0.22) sheet[(y + 1) * Across + x + 1] = (byte)(Steps + 2 * of + 1);
            }
        return sheet;
    }

    // Threads in the earth: one broad net of them whose lines wind, and a finer one within it where it is strong; a knot of light where several meet.
    byte[] WithThreads(byte[] sheet)
    {
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                double sway = 15 * (Field(x, y, 15, 91) - 0.5) + 5 * (Field(x, y, 6, 92) - 0.5), swing = 15 * (Field(x, y, 15, 93) - 0.5) + 5 * (Field(x, y, 6, 94) - 0.5);
                double much = 0.68 * Field(x, y, 46, 38, 95) + 0.32 * Field(x, y, 17, 14, 96);
                Weave.Near great = Shapes(x + sway, y + swing, 34, 0.95, 1.1, 97, 2), fine = Shapes(x + 0.8 * swing, y + 0.8 * sway, 13, 0.95, 1.1, 98, 2);
                double own = Field(x, y, 9, 99);
                if (much > 0.44 && great.Edge < 0.30 + 0.9 * (much - 0.44)) sheet[y * Across + x] = (byte)(great.Edge < 0.22 && own > 0.62 ? Steps + 2 : Steps + 1);
                else if (much > 0.53 && fine.Edge < 0.34 && own > 0.40) sheet[y * Across + x] = Steps;
            }
        return sheet;
    }

    // The ice of a pond (the owner, 1 January 2027: "I like color and reflefction of 4, but not gradient edges", "a more clean less cracked version", "Just some snow spots"): smooth and deep, in great calm patches half a tone apart, no paler toward its
    // bank; a faint sheen on it in slanting bands that come and go, now and then a string of bubbles that were caught in it, and some snow.
    byte[] PaintIce()
    {
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                double lies = 0.65 * Field(x, y, 70, 54, 77) + 0.35 * Field(x, y, 27, 22, 78), t = lies > 0.585 ? 5 : lies < 0.435 ? 3 : 4;
                double band = (x + 1.7 * y + 30 * (Field(x, y, 64, 79) - 0.5)) / 128.0;
                band -= Math.Floor(band);
                if ((band < 0.05 || band is > 0.075 and < 0.095) && Field(x, y, 44, 33, 76) > 0.52) t += 1;
                sheet[y * Across + x] = Tone(t);
            }
        SnowOn(sheet);
        int k = 0;
        foreach ((int x, int y) in Spread(26, 80))
        {
            double own = Hash.Hash2(k++, 1, Salt + 81);
            if (own > 0.16 || sheet[y * Across + x] >= Steps) continue;
            for (int n = 0; n < 3; n++) sheet[Wrap(y - 3 * n, Across) * Across + Wrap(x + (n & 1), Across)] = Steps;
        }
        return sheet;
    }

    // The first tone of snow among its bits: along its upper edge, all over it, along its lower side, and its lower edge.
    const int SnowBit = Steps + 1;

    // Snow the wind has left on it, in spots: flat pieces with an uneven edge, some together and then none for a while, a line of blue along the lower edge of each and a thin shade of it on the ice; and a dust of it about them.
    void SnowOn(byte[] sheet)
    {
        const double share = 0.085;
        const int least = 30;
        var high = new float[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                // (Bent, or its edges would run along the field's own lines.)
                double u = x + 15 * (Field(x, y, 41, 94) - 0.5) + 6 * (Field(x, y, 13, 95) - 0.5), v = y + 13 * (Field(x, y, 41, 96) - 0.5) + 6 * (Field(x, y, 13, 97) - 0.5);
                high[y * Across + x] = (float)(0.54 * Field(u, v, 47, 21, 98) + 0.31 * Field(u, v, 20, 10, 99) + 0.15 * Field(u, v, 8, 6, 100) + 0.24 * (Field(x, y, 96, 74, 101) - 0.5));
            }
        float[] some = [.. Enumerable.Range(0, 8192).Select(k => high[k * 31 % high.Length])];
        Array.Sort(some);
        float from = some[(int)(some.Length * (1 - share))];
        var lies = new bool[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int many = 0;
                for (int q = -1; q <= 1; q++)
                    for (int p = -1; p <= 1; p++) if (high[Wrap(y + q, Across) * Across + Wrap(x + p, Across)] > from) many++;
                lies[y * Across + x] = many > 4;
            }
        // What is too small to be a spot is none.
        var seen = new bool[Across * Across];
        var piece = new List<int>();
        for (int first = 0; first < lies.Length; first++)
        {
            if (!lies[first] || seen[first]) continue;
            piece.Clear();
            piece.Add(first);
            seen[first] = true;
            for (int k = 0; k < piece.Count; k++)
            {
                int x = piece[k] % Across, y = piece[k] / Across;
                foreach ((int i, int j) in (ReadOnlySpan<(int, int)>)[(x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)])
                {
                    int at = Wrap(j, Across) * Across + Wrap(i, Across);
                    if (!lies[at] || seen[at]) continue;
                    seen[at] = true;
                    piece.Add(at);
                }
            }
            if (piece.Count < least) foreach (int at in piece) lies[at] = false;
        }
        bool On(int x, int y) => lies[Wrap(y, Across) * Across + Wrap(x, Across)];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                if (lies[at]) sheet[at] = (byte)(!On(x, y + 1) ? SnowBit + 3 : !On(x, y + 2) || !On(x, y + 3) ? SnowBit + 2 : !On(x, y - 1) ? SnowBit : SnowBit + 1);
                else if (On(x, y - 1)) sheet[at] = (byte)Math.Max(0, sheet[at] - 2);
                else if (high[at] > from - 0.035f && Hash.Below(x, y, Salt + 102, 100) < 11) sheet[at] = SnowBit + 2;
            }
    }

    /// <summary>True where snow lies on the ice: nothing is seen in it there.</summary>
    public bool SnowAt(int wx, int wy) => Hand == PlainHand.Ice && made.Value.Sheet[(wy & (Across - 1)) * Across + (wx & (Across - 1))] >= SnowBit;

    /// <summary>Which of its three ramps the ice has at a place: the deep blue, the lighter, or between the two where the one goes over into the other. A lake has one of them as a rule; where the two meet in one it is as where a lake grows shallow.</summary>
    public static PlainShade IceAt(int wx, int wy)
    {
        double f = Noise.VNoise(wx / 1500.0, wy / 1500.0, 0x1CE0) + 0.05 * (Noise.VNoise(wx / 40.0, wy / 34.0, 0x1CE1) - 0.5);
        return f < 0.485 ? PlainShade.Own : f > 0.515 ? PlainShade.Paler : PlainShade.Darker;
    }
}
