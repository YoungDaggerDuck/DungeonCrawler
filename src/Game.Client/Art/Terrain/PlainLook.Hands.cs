// The sheets of the plain grounds, each drawn in its own hand (the hub is PlainLook.cs), number by number as tools/mockups/grounds.py has them, which is what the owner chose. A tone is a half step of the ground's ramp, from 0 to 8, and the body is 4; what
// is over 8 is a bit of something else that lies in it.

using Engine;

namespace Game.Art.Terrain;

public sealed partial class PlainLook
{
    const int Body = 4;

    /// <summary>Where the middle of the piece of clay is that a place of the world is of, and whether the place is of a piece: at the edge of a patch pieces lie whole.</summary>
    public (int X, int Y, bool Piece) PieceAt(int wx, int wy)
    {
        Pieces p = made.Value.Pieces;
        int mask = Across - 1, at = (wy & mask) * Across + (wx & mask);
        return (wx - p.MiddleX[at], wy - p.MiddleY[at], p.In[at]);
    }

    /// <summary>For ground in plates: the middle of the plate across a joint that has worn away, at a place of that joint; nothing anywhere else.</summary>
    public (int X, int Y)? NextAt(int wx, int wy)
    {
        Pieces p = made.Value.Pieces;
        int mask = Across - 1, at = (wy & mask) * Across + (wx & mask);
        return p.NextX == null || p.NextX[at] == 0 && p.NextY![at] == 0 ? null : (wx - p.NextX[at], wy - p.NextY![at]);
    }

    byte[] Paint(out Pieces pieces)
    {
        pieces = default;
        return Hand switch
        {
            PlainHand.Clods => PaintClods(size: 9.0, vary: 0.9, dark: 2.0, light: 1.5, there: 0.40, sway: 2.6),
            PlainHand.Mould => WithLeaves(PaintClods(size: 11.0, vary: 0.8, dark: 1.7, light: 1.2, there: 0.46, sway: 3.2)),
            PlainHand.Slabs => PaintSlabs(),
            PlainHand.Drifts => PaintDrifts(),
            PlainHand.Cups => PaintCups(),
            PlainHand.Blades => PaintBlades(),
            PlainHand.Sands => PaintSands(),
            PlainHand.Leaves => PaintLeaves(),
            PlainHand.Agate => PaintAgate(),
            PlainHand.Plates => PaintPlates(out pieces),
            PlainHand.Marble => PaintMarble(),
            PlainHand.Snow => PaintSnow(),
            PlainHand.Pavers => PaintPavers(),
            PlainHand.Mosaic => PaintMosaic(),
            PlainHand.Threads => WithThreads(PaintClods(size: 12.0, vary: 0.9, dark: 1.3, light: 1.0, there: 0.46, sway: 3.0)),
            PlainHand.Frozen => WithSnow(PaintClods(size: 9.0, vary: 0.9, dark: 1.6, light: 1.3, there: 0.42, sway: 2.6), 9.0, 2.6),
            PlainHand.Ice => PaintIce(),
            PlainHand.Ploughed => PaintPloughed(),
            PlainHand.Litter => PaintLitter(),
            _ => PaintClay(out pieces),
        };
    }

    static byte Tone(double t) => (byte)Math.Clamp((int)Math.Round(t), 0, Steps - 1);

    // Clods that have run together, all of one tone and nearly one size. Where they part there is a thin line a little darker, and light on the next one's shoulder; here and there that is trodden out, and it is smooth.
    byte[] PaintClods(double size, double vary, double dark, double light, double there, double sway)
    {
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                Weave.Near at = Shapes(x + sway * 2 * (Field(x, y, 6, 3) - 0.5), y + sway * 2 * (Field(x, y, 6, 4) - 0.5), size, 0.86, 1, 10);
                double much = Smooth(there - 0.07, there + 0.07, Field(x, y, 13, 6)), t = Body + vary * (at.Own - 0.5) * much;
                if (at.Edge < 0.55) t -= dark * much;
                else
                {
                    if (at.Edge < 1.6 && at.U + at.V < -1.0) t += light * much;
                    if (at.Edge < 1.5 && at.U + at.V > 1.4) t -= 0.7 * much;
                }
                sheet[y * Across + x] = Tone(t);
            }
        return sheet;
    }

    // What fell on it and is still in it: a crumb of light, a crumb of dark, a bit of leaf or twig, two or three pixels each, none near another of its kind.
    byte[] WithLeaves(byte[] sheet)
    {
        foreach ((int salt, double size, double share, int tone, int first) in new[] { (73, 15.0, 0.36, Steps - 1, Steps - 1), (77, 17.0, 0.34, 0, 0), (85, 29.0, 0.40, Steps, Steps + 1) })
        {
            int n = (int)Math.Round(Across / size);
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                {
                    if (Hash.Hash2(i, j, Salt + salt) >= share) continue;
                    int x = (int)((i + 0.2 + 0.6 * Hash.Hash2(i, j, Salt + salt + 1)) * Across / n), y = (int)((j + 0.2 + 0.6 * Hash.Hash2(i, j, Salt + salt + 2)) * Across / n);
                    double k = Hash.Hash2(i, j, Salt + salt + 3);
                    int way = (int)(k * 4), many = way == 3 ? 3 : k * 7 % 1 > 0.6 ? 3 : 2;
                    for (int p = 0; p < many; p++)
                    {
                        (int dx, int dy) = way switch { 0 => (p, 0), 1 => (p, p), 2 => (p, -p), _ => (p % 2, p / 2) };
                        sheet[Wrap(y + dy, Across) * Across + Wrap(x + dx, Across)] = (byte)(p == 0 ? first : tone);
                    }
                }
        }
        return sheet;
    }

    // Broad slabs worn smooth by feet, all of one tone or nearly, hardly parted: one in three has a hairline crack part of the way through it, a corner is chipped here and there, a little grit lies in the joints, and there are a few small pits, each by half a step.
    byte[] PaintSlabs()
    {
        int all = Across * Across;
        var slabs = new Weave.Near[all];
        var worn = new double[all];
        var chip = new bool[all];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                slabs[at] = Shapes(x + 3.2 * (Field(x, y, 9, 48) - 0.5), y + 3.2 * (Field(x, y, 9, 49) - 0.5), 21, 0.74, 1.12, 41);
                worn[at] = Smooth(0.30, 0.42, Field(x, y, 14, 50));
                chip[at] = slabs[at].Edge < 2.6 && worn[at] > 0.3 && Field(x, y, 4.2, 44) > 0.74;
            }
        sbyte[] grit = Grain(6.8, 6);
        var sheet = new byte[all];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                Weave.Near s = slabs[at];
                double Of(int k) => s.Own * 97 * k % 1;
                double t = Body + (s.Own > 0.84 ? 0.9 : s.Own < 0.16 ? -0.9 : 0);
                if (s.Edge is >= 0.7 and < 1.7) t += (s.U + s.V < 0 ? 1.0 : -0.55) * (0.35 + 0.65 * worn[at]);
                if (s.Edge < 0.7) t -= 1.7 * worn[at];
                (double sin, double cos) = Math.SinCos(Of(1) * Math.PI);
                double along = s.U * cos + s.V * sin, across = -s.U * sin + s.V * cos + 5.2 * (Field(x, y, 5, 43) - 0.5);
                bool crack = Of(2) < 0.34 && s.Edge > 0.7 && along > -3.0 - 6 * Of(3);
                if (crack && Math.Abs(across) < 0.6) t -= 1.7;
                if (crack && across is >= 0.6 and < 1.6) t += 0.9;
                if (chip[at]) t = Math.Min(t, Body) - 1.4;
                else if (s.Edge > 0.7 && (chip[y * Across + Wrap(x - 1, Across)] || chip[Wrap(y - 1, Across) * Across + x])) t += 0.7;
                if (s.Edge > 2.0 && !crack) t += 1.05 * grit[at];
                if (s.Edge < 0.7 && Hash.Hash2(x, y, Salt + 45) < 0.09) t = 5.4;
                sheet[at] = Tone(t);
            }
        return sheet;
    }

    // The wind's long curves: they run together and apart, strong here and gone there, over broad light and dark; and few grains, fewest where the curves are strong. Seventy-three curves down the sheet and twenty-six across it, so that it fits itself, and so that a tile along none lies where one lay.
    byte[] PaintDrifts()
    {
        sbyte[] grain = Grain(5.0, 7);
        double down = 73.0 / Across, along = 26.0 / Across;
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                double broad = 0.62 * Field(x, y, 66, 53, 44) + 0.38 * Field(x, y, 25, 21, 45) - 0.5;
                double way = y * down + x * along + (26 * Field(x, y, 58, 46) + 7 * Field(x, y, 19, 47)) / 7, wave = Math.Sin(way * 2 * Math.PI);
                double there = Smooth(0.28, 0.50, Field(x, y, 40, 31, 48));
                sheet[y * Across + x] = Tone(Body + 1.3 * broad + 1.35 * there * (wave > 0.66 ? 1 : wave < -0.72 ? -1 : 0) + 0.9 * grain[y * Across + x] * (1 - 0.8 * there));
            }
        return sheet;
    }

    // Grass, tile by tile as the meadows' is, its marks drawn a little closer to its body: under ash there is less between a blade in the light and one in the shade.
    byte[] PaintBlades()
    {
        const int tiles = Across / TS;
        var sheet = new byte[Across * Across];
        for (int ty = 0; ty < tiles; ty++)
            for (int tx = 0; tx < tiles; tx++)
            {
                byte[] design = Grass!.Indices[Grass.DesignAt(tx, ty)];
                for (int i = 0; i < TS * TS; i++) sheet[(ty * TS + i / TS) * Across + tx * TS + i % TS] = (byte)(2 * design[i]);
            }
        return sheet;
    }

    // Sand as the beach has it, in the mock-up's own numbers (tools/mockups/borderland2.py, Lagoon.sand): broad light and dark; long curves, a crest a step lighter and a trough as much darker, strong in one place and gone in the next; one pixel in some hundred and sixty a grain of light, and
    // fewer of dark. Seventy-three curves down the sheet and thirty-one across it, so that it fits itself.
    byte[] PaintSands()
    {
        double down = 73.0 / Across, along = 31.0 / Across;
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                double broad = 0.62 * Field(x, y, 66, 53, 3) + 0.38 * Field(x, y, 25, 21, 4) - 0.5;
                double way = y * down + x * along + (26 * Field(x, y, 58, 5) + 7 * Field(x, y, 19, 6)) / 7, wave = Math.Sin(way * 2 * Math.PI);
                double there = Smooth(0.36, 0.56, Field(x, y, 40, 31, 7)), grain = Hash.Hash2(x, y, Salt + 21);
                double t = Body + 2 * (1.5 * broad + there * (wave > 0.72 ? 0.95 : wave < -0.80 ? -0.85 : 0));
                sheet[y * Across + x] = grain > 0.994 ? (byte)Steps : grain < 0.004 ? (byte)0 : Tone(t);
            }
        return sheet;
    }

    // Where drops have fallen from the roof for as long as there has been one: small round cups in the stone, evenly all over and in no rows, most of them small. s is a cup's shade, d its floor, l the light on its rim.
    static readonly string[][] Cups = [["ss", "dl"], [".s.", "sdl", ".l."], [".sss.", "sdddl", ".lll."], [".sss..", "sdddd.", "sddddl", ".dddl.", "..ll.."], ["..sss..", ".sdddd.", "sdddddl", ".ddddl.", "..lll.."]];

    // Which part of a cup each pixel is of, and a number for each cup.
    (char[] Part, double[] Which) StrewCups()
    {
        var part = new char[Across * Across];
        var which = new double[Across * Across];
        int k = 0;
        foreach ((int x, int y) in Spread(9.0, 8))
        {
            double q = Hash.Hash2(k, 1, Salt + 8), own = Hash.Hash2(k++, 2, Salt + 8);
            string[] cup = Cups[q < 0.34 ? 0 : q < 0.62 ? 1 : q < 0.84 ? 2 : q < 0.93 ? 3 : 4];
            for (int b = 0; b < cup.Length; b++)
                for (int a = 0; a < cup[b].Length; a++)
                {
                    if (cup[b][a] == '.') continue;
                    int at = Wrap(y + b, Across) * Across + Wrap(x + a, Across);
                    (part[at], which[at]) = (cup[b][a], cup.Length > 2 ? own : 1);
                }
        }
        return (part, which);
    }

    byte[] PaintCups()
    {
        (char[] part, _) = StrewCups();
        sbyte[] rime = Grain(7.5, 9);
        var sheet = new byte[Across * Across];
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                sheet[at] = Tone(Body + 0.9 * (Field(x, y, 60, 65) - 0.5) + part[at] switch { 's' => -1.7, 'd' => -1.0, 'l' => 1.9, _ => 0.9 * rime[at] });
            }
        return sheet;
    }

    // The same cups, water standing in three of five of the larger ones, a light on it where it lies under the rim.
    byte[] PaintPools(byte[] dry)
    {
        (char[] part, double[] which) = StrewCups();
        var sheet = (byte[])dry.Clone();
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                if (part[at] != 'd' || which[at] >= 0.60) continue;
                bool light = part[Wrap(y - 1, Across) * Across + x] == 's' && part[y * Across + Wrap(x - 1, Across)] != 's';
                sheet[at] = (byte)(light ? Steps + 1 : Steps);
            }
        return sheet;
    }

    // Clay baked hard: broad pieces, a joint a step and a half darker between them.
    byte[] PaintClay(out Pieces pieces)
    {
        int all = Across * Across;
        var sheet = new byte[all];
        pieces = new Pieces(new sbyte[all], new sbyte[all], new bool[all]);
        for (int y = 0; y < Across; y++)
            for (int x = 0; x < Across; x++)
            {
                int at = y * Across + x;
                Weave.Near s = Shapes(x + 3.6 * (Field(x, y, 9, 28) - 0.5), y + 3.6 * (Field(x, y, 9, 29) - 0.5), 11.5, 0.74, 1, 21);
                double worn = Smooth(0.30, 0.42, Field(x, y, 14, 30)), t = Body + 0.8 * (s.Own > 0.86 ? 0.9 : s.Own < 0.14 ? -0.9 : 0);
                if (s.Edge < 0.60) t -= 2.6 * worn;
                else if (s.Edge < 1.60 && s.U + s.V < -1.5) t += 1.5 * worn;
                sheet[at] = Tone(t);
                (pieces.MiddleX[at], pieces.MiddleY[at], pieces.In[at]) = ((sbyte)Math.Round(s.U), (sbyte)Math.Round(s.V), s.Edge > 0.45);
            }
        return sheet;
    }
}
