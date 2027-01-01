// The caves' plain grounds (decision 0174, PlainLook.cs): what lies in patches in them, and where two of them meet. The hub is TerrainPainter.cs; what else there is to open ground is in TerrainPainter.Ground.cs.
//
// A patch is told by the tile and from its place alone: a run of two or three discs a tile or two across in most squares of eight tiles, nothing of it under two tiles broad. So it is the same whatever stands near, and it runs on under a wall. There are
// three lines of them: what else lies in the ground (clay in earth, moss in loam, water in the cups of rimstone), the same ground a shade darker, and a shade paler; none lies against another.
//
// The edge of a patch, and of one ground against another, is "random and curved and still close to the tiles" (the owner, 27 December 2026: "something I like with some randomness and curves but needs closer to tiles"): how much of what lies round a pixel is
// of it, weighed by a soft brush four or five pixels across, says how far inside it the pixel lies, so a corner is round and a side runs on; and a slow field and a quick one move that by two or three pixels. Where two grounds meet, the one of the higher
// rank lies over the other: its rim is a little lighter toward the light, and it shades the other by a pixel away from it. Clay lies in whole pieces.

using System.Buffers;
using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // ---- Where the patches lie ----

    // The lines of patches, as bits of a tile's.
    const byte PatchOther = 1, PatchDarker = 2, PatchPaler = 4, PatchLines = 7;

    // Of each line: its salt, in how many squares of eight tiles one lies, and how large its discs are, in tiles.
    static readonly (byte Line, int Salt, double Share, double Small, double Large)[] patchLines =
        [(PatchOther, 0xA100, 0.72, 1.3, 2.1), (PatchDarker, 0xA200, 0.70, 1.3, 2.2), (PatchPaler, 0xA300, 0.45, 1.2, 1.8)];

    const int PatchSquare = 8;

    // Which lines' patches each tile of a rectangle is in, row by row.
    static void PatchesOver(Span<byte> into, int x0, int y0, int wide, int high)
    {
        // Worked out for some tiles more on every side: one line keeps a tile off another, and of each only what is in a square of four is kept, and either asks the tiles beside.
        const int more = 5;
        int w = wide + 2 * more, h = high + 2 * more, rx = x0 - more, ry = y0 - more;
        byte[] rented = ArrayPool<byte>.Shared.Rent(2 * w * h);
        Span<byte> raw = rented.AsSpan(0, w * h), done = rented.AsSpan(w * h, w * h);
        raw.Clear();
        done.Clear();
        foreach ((byte line, int salt, double share, double small, double large) in patchLines)
        {
            for (int j = Num.FloorDiv(ry, PatchSquare) - 1; j <= Num.FloorDiv(ry + h, PatchSquare) + 1; j++)
                for (int i = Num.FloorDiv(rx, PatchSquare) - 1; i <= Num.FloorDiv(rx + w, PatchSquare) + 1; i++) Discs(raw, rx, ry, w, h, i, j, line, salt, share, small, large);
            // What lies within a tile of a line before it gives way; and of the rest, what is in no square of four.
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                {
                    ref byte here = ref raw[y * w + x];
                    if ((here & line) != 0 && line != PatchOther && (Beside(done, w, x, y) & (line - 1)) != 0) here &= (byte)~line;
                }
            for (int y = 1; y < h - 1; y++)
                for (int x = 1; x < w - 1; x++)
                    if ((raw[y * w + x] & line) != 0 && InFour(raw, w, x, y, line)) done[y * w + x] |= line;
        }
        for (int y = 0; y < high; y++) done.Slice((y + more) * w + more, wide).CopyTo(into.Slice(y * wide, wide));
        ArrayPool<byte>.Shared.Return(rented);
    }

    // The run of discs that begins in one square of eight tiles, if one does.
    static void Discs(Span<byte> raw, int rx, int ry, int w, int h, int i, int j, byte line, int salt, double share, double small, double large)
    {
        double Of(int n) => Hash.Hash2(i, j, salt + n);
        if (Of(0) >= share) return;
        double x = (i + 0.15 + 0.7 * Of(1)) * PatchSquare, y = (j + 0.15 + 0.7 * Of(2)) * PatchSquare, way = 2 * Math.PI * Of(3), r = small + (large - small) * Of(4);
        for (int n = 0; n < 2 + (int)(2 * Of(5)); n++)
        {
            for (int ty = Math.Max(ry, (int)Math.Floor(y - r - 1)); ty <= Math.Min(ry + h - 1, (int)Math.Ceiling(y + r)); ty++)
                for (int tx = Math.Max(rx, (int)Math.Floor(x - 1.15 * r - 1)); tx <= Math.Min(rx + w - 1, (int)Math.Ceiling(x + 1.15 * r)); tx++)
                {
                    double dx = (tx + 0.5 - x) / (1.15 * r), dy = (ty + 0.5 - y) / r;
                    if (dx * dx + dy * dy < 1) raw[(ty - ry) * w + tx - rx] |= line;
                }
            way += 1.6 * (Of(6 + n) - 0.5);
            (x, y, r) = (x + 1.1 * r * Math.Cos(way), y + 0.9 * r * Math.Sin(way), r * (0.75 + 0.35 * Of(10 + n)));
        }
    }

    static byte Beside(Span<byte> of, int w, int x, int y)
    {
        byte all = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++) all |= of[(y + oy) * w + x + ox];
        return all;
    }

    // True if one of the four squares of four tiles that a tile is a corner of is all of a line.
    static bool InFour(Span<byte> of, int w, int x, int y, byte line)
    {
        for (int sy = -1; sy <= 1; sy += 2)
            for (int sx = -1; sx <= 1; sx += 2)
                if ((of[y * w + x + sx] & of[(y + sy) * w + x] & of[(y + sy) * w + x + sx] & line) != 0) return true;
        return false;
    }

    // ---- How far inside a set of tiles a pixel lies ----

    // How broad the soft brush is that tiles are weighed with, in pixels: a corner is rounded by about as much.
    const double Brush = 4.6;

    // How much of the brush, laid on each pixel across a tile, falls on the tile before it, on it and on the one after; the first is so many pixels before the tile's first (Before).
    static readonly float[] brush = [.. Enumerable.Range(0, 3 * (TS + Before)).Select(i => (float)(Under(((i % 3) * TS - (i / 3 - (Before - 0.5))) / Brush) - Under(((i % 3 - 1) * TS - (i / 3 - (Before - 0.5))) / Brush)))];

    // How far inside an edge that is straight a pixel lies, in pixels, by how much of the brush falls inside it: from none, −12, to all, 12.
    static readonly float[] inside = [.. Enumerable.Range(0, 257).Select(i => (float)Math.Clamp(Brush * Over(i / 256.0), -12, 12))];

    // How much of a bell curve lies under a place (within a few parts in a hundred thousand), and the place under which so much of it lies.
    static double Under(double z)
    {
        double t = 1 / (1 + 0.2316419 * Math.Abs(z)), tail = Math.Exp(-z * z / 2) / Math.Sqrt(2 * Math.PI) * t * (0.319381530 + t * (-0.356563782 + t * (1.781477937 + t * (-1.821255978 + t * 1.330274429))));
        return z < 0 ? tail : 1 - tail;
    }

    static double Over(double share)
    {
        double low = -4, high = 4;
        for (int i = 0; i < 40; i++)
        {
            double z = (low + high) / 2;
            if (Under(z) < share) low = z;
            else high = z;
        }
        return (low + high) / 2;
    }

    static double Inside(double share) => inside[Math.Clamp((int)(share * 256 + 0.5), 0, 256)];

    // What moves every edge of a kind: a slow field by two pixels and a half either way, and a quick one by one and a half.
    static double Restless(int wx, int wy, int salt) => 5.0 * (Noise.VNoise(wx / 17.0, wy / 17.0, salt) - 0.5) + 3.0 * (Noise.VNoise(wx / 6.0, wy / 6.0, salt + 1) - 0.5);

    // How far inside the patches of a line a pixel of the world lies.
    static double InPatch(in Around a, byte line, int wx, int wy, double strays = 1)
    {
        int tx = wx >> 4, ty = wy >> 4, u = 3 * ((wx & (TS - 1)) + Before), v = 3 * ((wy & (TS - 1)) + Before);
        double share = 0;
        for (int oy = 0; oy < 3; oy++)
        {
            float row = 0;
            for (int ox = 0; ox < 3; ox++)
                if ((a.Patch(tx + ox - 1, ty + oy - 1) & line) != 0) row += brush[u + ox];
            share += row * brush[v + oy];
        }
        return Inside(share) + strays * Restless(wx, wy, 0xA400 + line);
    }

    // The same with its edge toothed by a pixel or two, so that the grains of either lie in the other.
    static bool InToothed(in Around a, byte line, int wx, int wy, double strays = 1) =>
        InPatch(a, line, wx, wy, strays) + 3.4 * (Hash.Hash2(wx >> 1, wy, 0xA500 + line) - 0.5) + 1.6 * (Hash.Hash2(wx, wy >> 1, 0xA600 + line) - 0.5) > 0;

    // ---- The colour of a pixel ----

    // The lines whose patches all of a tile and of those round it are in, and the lines of which any is: most tiles have none, or are wholly inside one.
    static (byte All, byte Any) PatchesRound(in Around a, int tx, int ty)
    {
        byte all = PatchLines, any = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                byte here = a.Patch(tx + ox, ty + oy);
                all &= here;
                any |= here;
            }
        return (all, any);
    }

    // A pixel of plain ground with what lies in it, given PatchesRound of its tile; so many half steps lighter or darker than it is.
    static uint PlainColour(in Around a, PlainLook look, int wx, int wy, (byte All, byte Any) patches, int lighter = 0)
    {
        // (Of ice, which of two blues a lake has goes by the neighbourhood.)
        if (look.Hand == PlainHand.Ice) return look.At(wx, wy, PlainLook.IceAt(wx, wy), lighter);
        int green = look.Green != null && !a.Greened.IsEmpty ? GreenAt(a, wx, wy) : 0;
        if (patches.Any == 0) return look.At(wx, wy, PlainShade.Own, lighter, green);
        bool In(in Around a, byte line)
        {
            if ((patches.All & line) != 0) return true;
            if ((patches.Any & line) == 0) return false;
            if (look.Even) return InPatch(a, line, wx, wy, look.Strays) > 0;
            if (!look.Whole) return InToothed(a, line, wx, wy, look.Strays);
            (int mx, int my, _) = look.PieceAt(wx, wy); // a plate is of it whole or not at all
            return InPatch(a, line, mx, my) > -1.0;
        }
        if (look.Clay is { } clay && (patches.Any & PatchOther) != 0)
        {
            if (InClay(a, clay, wx, wy)) return clay.At(wx, wy, PlainShade.Own, lighter);
            if (InClay(a, clay, wx, wy - 1)) lighter--; // the shade of a piece that lies over it
        }
        // Where a patch of whole plates ends at a joint that has worn away, the joint is still to be told.
        if (look.Whole && look.NextAt(wx, wy) is { } next)
            foreach (byte line in (ReadOnlySpan<byte>)[PatchOther, PatchDarker, PatchPaler])
                if ((patches.Any & line) != 0 && (patches.All & line) == 0 && In(a, line) != InPatch(a, line, next.X, next.Y) > -1.0)
                {
                    lighter -= 2;
                    break;
                }
        if (look.Has == PlainPatch.Pools && In(a, PatchOther)) return look.At(wx, wy, PlainShade.Darker, wet: true);
        if (look.Has == PlainPatch.Tinted && In(a, PatchOther)) return look.At(wx, wy, PlainShade.Tinted, lighter);
        return look.At(wx, wy, In(a, PatchDarker) ? PlainShade.Darker : In(a, PatchPaler) ? PlainShade.Paler : PlainShade.Own, lighter, green);
    }

    // How green a pixel is of a ground whose tiles say so (TileKind.Greens, decision 0175): between the middles of the four tiles nearest it, as many of them as are of such a ground; uneven, and in whole steps whose edges are toothed.
    static int GreenAt(in Around a, int wx, int wy)
    {
        int tx = (wx - TS / 2) >> 4, ty = (wy - TS / 2) >> 4;
        double u = (wx - TS / 2 + 0.5 - tx * TS) / TS, v = (wy - TS / 2 + 0.5 - ty * TS) / TS, sum = 0, all = 0;
        for (int k = 0; k < 4; k++)
        {
            byte green = a.Green(tx + (k & 1), ty + (k >> 1));
            if (green == 0) continue;
            double weighs = ((k & 1) == 0 ? 1 - u : u) * ((k >> 1) == 0 ? 1 - v : v);
            (sum, all) = (sum + weighs * (green - 1), all + weighs);
        }
        if (all <= 0 || sum <= 0) return 0;
        double level = sum / all;
        level += 1.6 * (Noise.VNoise(wx / 21.0, wy / 21.0, 0xA7C0) - 0.5) + 0.9 * (Hash.Hash2(wx, wy >> 1, 0xA7C1) - 0.5);
        return Math.Clamp((int)Math.Floor(level + 0.5), 0, Tiles.MostGreens);
    }

    // The same for a pixel asked by itself.
    static uint PlainColour(in Around a, PlainLook look, int wx, int wy) => PlainColour(a, look, wx, wy, PatchesRound(a, wx >> 4, wy >> 4));

    // Clay: a pixel of a piece is clay if the middle of the piece lies in the patch or a pixel and a half off it; one of a joint is if there is clay to either side of it.
    static bool InClay(in Around a, PlainLook clay, int wx, int wy)
    {
        (int mx, int my, bool piece) = clay.PieceAt(wx, wy);
        if (piece) return InPatch(a, PatchOther, mx, my) > -1.5;
        static bool Piece(in Around a, PlainLook clay, int x, int y)
        {
            (int mx, int my, bool piece) = clay.PieceAt(x, y);
            return piece && InPatch(a, PatchOther, mx, my) > -1.5;
        }
        return Piece(a, clay, wx - 1, wy) && Piece(a, clay, wx + 1, wy) || Piece(a, clay, wx, wy - 1) && Piece(a, clay, wx, wy + 1);
    }

    // ---- Where two of them meet ----

    // A tile's pixels, some rows over it and as many columns before it: a ground as thick as snow shows its side, for so many of them, and throws a shade past that; over ice, which lies lower, it shows more of it.
    const int Before = 8, Meets = TS + Before, Thick = 3;

    // The coast's sand is a tile repeated, yet where the ground of a far land comes down to it the two meet as that land's own grounds do, by the soft brush and with no line between them (the owner, 1 January 2027: "Blend marsh grass and sand better").
    static bool IsCoastSand(ushort ground) => ground is Tiles.ShoreSand or Tiles.DriftSand;

    // What so meets it: any ground of a far land, and grass of every kind.
    static bool MeetsSand(ushort ground) => (Tiles.IsFarGround(ground) || Tiles.Of(ground).Family == "grass") && TerrainLooks.Ground(ground) is { Water: null } look && (look.Plain != null || look.Tile != null);

    static bool GrassOnSand(in Around a, int tx, int ty)
    {
        bool land = false, sand = false;
        for (int k = 0; k < 9; k++)
        {
            int x = tx + k % 3 - 1, y = ty + k / 3 - 1;
            ushort ground = a.IsWall(x, y) ? Tiles.None : a.Ground(x, y);
            if (ground == Tiles.None) continue;
            sand |= IsCoastSand(ground);
            land |= MeetsSand(ground);
        }
        return land && sand;
    }

    /// <summary>
    /// Which plain ground each pixel of a tile of plain ground is of, some rows over it and columns before it too (Before), if another lies on an open tile beside it; else false, and nothing is written. A wall's tile, and one of any other ground, weighs nothing: the edge
    /// runs on to it as it would have.
    /// </summary>
    static bool PlainRound(in Around a, int tx, int ty, Span<ushort> kinds, bool sands = false)
    {
        ushort own = a.Ground(tx, ty);
        Span<ushort> round = stackalloc ushort[9], found = stackalloc ushort[9];
        int many = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                ushort kind = a.IsWall(tx + ox, ty + oy) ? Tiles.None : a.Ground(tx + ox, ty + oy);
                if (kind != Tiles.None && TerrainLooks.Ground(kind).Plain == null && !(sands && (IsCoastSand(kind) || MeetsSand(kind)))) kind = Tiles.None;
                kind = TerrainLooks.Material(kind); // (one ground in two kinds does not meet itself: a hall's marble, the rimstone a pool lies in)
                round[(oy + 1) * 3 + ox + 1] = kind;
                if (kind != Tiles.None && !found[..many].Contains(kind)) found[many++] = kind;
            }
        if (many < 2) return false;
        // The higher first: it lies over the rest. (Of two of one rank always the same one, whichever tile asks.)
        for (int i = 1; i < many; i++)
            for (int j = i; j > 0 && (Tiles.Of(found[j]).Rank, found[j]).CompareTo((Tiles.Of(found[j - 1]).Rank, found[j - 1])) > 0; j--) (found[j], found[j - 1]) = (found[j - 1], found[j]);
        bool smooth = false; // (snow has no grains: its edge is a line)
        double strays = 1;
        foreach (ushort kind in found[..many])
        {
            if (TerrainLooks.Ground(kind).Plain is not { } look) continue;
            (smooth, strays) = (smooth || look.Even, Math.Max(strays, Math.Min(look.Strays, 1.7)));
        }
        Span<float> share = stackalloc float[9];
        for (int ly = 0; ly < Meets; ly++)
            for (int lx = 0; lx < Meets; lx++)
            {
                share.Clear();
                float all = 0;
                for (int k = 0; k < 9; k++)
                {
                    if (round[k] == Tiles.None) continue;
                    float weighs = brush[3 * lx + k % 3] * brush[3 * ly + k / 3];
                    share[found[..many].IndexOf(round[k])] += weighs;
                    all += weighs;
                }
                int wx = tx * TS + lx - Before, wy = ty * TS + ly - Before, which = many - 1;
                double moved = Math.Clamp(strays * Restless(wx, wy, 0xA700) + (smooth ? 0 : 2.2 * (Hash.Hash2(wx >> 1, wy, 0xA702) - 0.5)), -4.2, 4.2); // (the middle of a tile that lies alone is 4.6 pixels inside it: so it is always its own)
                float over = 0;
                for (int i = 0; i < many - 1; i++)
                {
                    over += share[i];
                    if (Inside(over / all) + moved <= 0) continue;
                    // (Of those that lie over the rest here, the one with the most of it: not one that has a corner somewhere near, let in by another's share.)
                    which = i;
                    for (int j = 0; j < i; j++)
                        if (share[j] > share[which]) which = j;
                    break;
                }
                kinds[ly * Meets + lx] = found[which];
            }
        return true;
    }

    // How a pixel's own ground lies to the one over it and the one before it: 1 if it lies over either, its rim toward the light; under 0 if it lies under either, as many half steps in its shade as that one casts (PlainLook.Casts); else 0.
    static int Laid(ReadOnlySpan<ushort> kinds, int lx, int ly)
    {
        int at = (ly + Before) * Meets + lx + Before, rank = Tiles.Of(kinds[at]).Rank, over = Tiles.Of(kinds[at - Meets]).Rank, before = Tiles.Of(kinds[at - 1]).Rank;
        if (over > rank) return -(TerrainLooks.Ground(kinds[at - Meets]).Plain?.Casts ?? 1);
        if (before > rank) return -Math.Max(1, (TerrainLooks.Ground(kinds[at - 1]).Plain?.Casts ?? 1) - 1);
        return over < rank || before < rank ? 1 : 0;
    }

    // The side of a ground as thick as snow, where one looks at it over a lower one: the tone of the row a pixel is in of it, or none, and then how many half steps it is in its shade.
    static uint Side(ReadOnlySpan<ushort> kinds, int lx, int ly, out int shaded)
    {
        int at = (ly + Before) * Meets + lx + Before, rank = Tiles.Of(kinds[at]).Rank;
        shaded = 0;
        bool ice = TerrainLooks.Ground(kinds[at]).Plain is { Rimes: true };
        for (int k = 1; k <= (ice ? Before : Thick); k++)
        {
            ushort over = kinds[at - k * Meets];
            if (Tiles.Of(over).Rank <= rank) continue;
            if (TerrainLooks.Ground(over).Plain is not { Banks.Length: > 0 } thick) return 0;
            if (ice)
            {
                if (k <= OverIce.Length) return OverIce[k - 1].Packed;
                shaded = k < 7 ? -2 : -1;
                return 0;
            }
            if (k <= thick.Banks.Length) return thick.Banks[k - 1].Packed;
            shaded = -thick.Casts;
            return 0;
        }
        return 0;
    }

    // The side of the snow over ice, a row each.
    static readonly Rgba[] OverIce = [Rgba.Hex("#c6d6ef"), Rgba.Hex("#a9bde2"), Rgba.Hex("#8ea6d6"), Rgba.Hex("#7c95c9")];

    // How much paler ice is toward its bank, in half steps: a thin line of rime along it.
    static int Rime(in Around a, int wx, int wy)
    {
        return IntoIt(a, wx, wy) < 1.5 ? 3 : 0;
    }

    // How far in from the line where its ground ends a place of it lies, in pixels; rock does not count as an end.
    static double IntoIt(in Around a, int wx, int wy)
    {
        int tx = wx >> 4, ty = wy >> 4, u = 3 * ((wx & (TS - 1)) + Before), v = 3 * ((wy & (TS - 1)) + Before);
        ushort own = TerrainLooks.Material(a.Ground(tx, ty));
        float share = 0, all = 0;
        for (int k = 0; k < 9; k++)
        {
            if (a.IsWall(tx + k % 3 - 1, ty + k / 3 - 1)) continue;
            float weighs = brush[u + k % 3] * brush[v + k / 3];
            all += weighs;
            if (TerrainLooks.Material(a.Ground(tx + k % 3 - 1, ty + k / 3 - 1)) == own) share += weighs;
        }
        return Inside(share / all);
    }

    // ---- Moss that lies in patches in a ground ----

    // Cushions of moss over the tiles of a rectangle whose ground has them (loam), thinning out round a patch; only over that ground, in the light or in a wall's shade.
    static void MossOver(in Around a, int tx0, int ty0, int tx1, int ty1, Span<uint> pixels, int stride, ReadOnlySpan<ushort> what, int whatStride)
    {
        Span<float> amounts = stackalloc float[MossArt.Window * MossArt.Window];
        Span<uint> moss = stackalloc uint[TS * TS];
        Span<ushort> grounds = stackalloc ushort[9];
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (a.IsWall(tx, ty) || PlainMossRound(a, tx, ty, grounds) is var kinds && kinds == 0) continue;
                bool any = false;
                for (int k = 0; k < amounts.Length; k++)
                {
                    bool there = (a.Patch(tx + k % MossArt.Window - MossArt.Reads, ty + k / MossArt.Window - MossArt.Reads) & PatchOther) != 0;
                    amounts[k] = there ? 1 : 0;
                    any |= there;
                }
                if (!any || !MossArt.PaintOnGround(moss, tx, ty, amounts)) continue;
                // Where two such grounds meet, the rim of the one over the other is no shade, and nothing of it shows through the moss.
                bool shades = kinds == 1 || a.IsWall(tx, ty - 1) || a.IsWall(tx - 1, ty) || a.IsWall(tx - 1, ty - 1);
                int at = (ty - ty0) * TS * stride + (tx - tx0) * TS, whatAt = (ty - ty0) * TS * whatStride + (tx - tx0) * TS;
                for (int ly = 0; ly < TS; ly++)
                    for (int lx = 0; lx < TS; lx++)
                    {
                        uint over = moss[ly * TS + lx];
                        ushort kind = what[whatAt + ly * whatStride + lx];
                        if (over == 0 || kind == NotGround || !grounds[..kinds].Contains((ushort)(kind & ~Shaded))) continue;
                        ref uint pixel = ref pixels[at + ly * stride + lx];
                        Rgba c = Rgba.Unpack(over), under = Rgba.Unpack(pixel);
                        // In a wall's shade moss lies as dark as the ground there does.
                        if (c.A == 255) pixel = shades && (kind & Shaded) != 0 ? Pack(Palette.Between(c, under, 0.55)) : over;
                        else pixel = Pack(Palette.Between(under, new Rgba(0, 0, 0), c.A / 255.0));
                    }
            }
    }

    // The grounds with moss in them that a tile and those beside it are of: how many, each once. Two may meet, as loam and the lagoon's black sand do, and the moss goes on over both.
    static int PlainMossRound(in Around a, int tx, int ty, Span<ushort> grounds)
    {
        int kinds = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                if (a.IsWall(tx + ox, ty + oy)) continue;
                ushort ground = a.Ground(tx + ox, ty + oy);
                if (ground == Tiles.None || TerrainLooks.Ground(ground).Plain is not { Has: PlainPatch.Moss }) continue;
                ground = TerrainLooks.Material(ground);
                if (!grounds[..kinds].Contains(ground)) grounds[kinds++] = ground;
            }
        return kinds;
    }
}
