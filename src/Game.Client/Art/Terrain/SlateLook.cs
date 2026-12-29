// The look of slate (decision 0180; tools/mockups/slatewall.py). The owner: "just a perfected, iterated well done perfect detail level slate wall", and then, "keep slate as is".
//
// Slate is a stack of plates, and is built as one and not painted with lines: beds of rock from three to seven pixels thick, all of them leaning the same way through the whole land, each broken off along an edge of its own, some standing out from the wall as
// a ledge and some set back under the one above. What is seen of a bed follows from that alone. This file says where the beds lie and how far each stands out, and the tones; TerrainPainter.Slate.cs paints a wall from it.

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public sealed class SlateLook
{
    // How thick one bed after another is, over and over, in pixels; and where each begins, from the first.
    static readonly int[] begins = [0, 5, 8, 14, 18, 21, 26, 30, 37, 40, 44, 50, 53, 58, 62, 65, 71];

    // How much they lean, how far the foot of a wall stands out before its head, and how long a piece of a bed's edge is, in pixels.
    const double Dip = 1 / 19.0, Out = 3.2, Long = 25.0;

    static int Beds => begins.Length - 1;

    readonly uint[][] tones;

    /// <summary>The rock in nine tones from dark to light; and the same where it runs to violet, to green, and where iron has come out of it: a breath of each, so that beside each other they are to be told apart, and no more.</summary>
    public SlateLook(params Rgba[][] rows)
    {
        tones = [.. rows.Select((row, k) => row.Select((c, i) => (k == 0 ? c : Palette.Between(rows[0][i], c, 0.42)).Packed).ToArray())];
    }

    public uint Tone(int stone, double tone) => tones[stone][Math.Clamp((int)Math.Round(tone), 0, 8)];

    /// <summary>Which of its four stones a piece is, by a number of its own.</summary>
    public static int StoneOf(double q) => q < 0.64 ? 0 : q < 0.81 ? 1 : q < 0.96 ? 2 : 3;

    // Where the beds of a row of tiles lie: each row's its own, so that no two walls one behind the other have a ledge at one height.
    static double Row(int ty) => 397.0 * Hash.Hash2(ty, 5, 0x51A7);

    /// <summary>The bed at a place of a wall's front: x along the world, v down from the head of the front, of the row of tiles ty.</summary>
    public static int BedAt(int x, int v, int ty)
    {
        double q = v + x * Dip + Row(ty), all = begins[^1];
        int whole = (int)Math.Floor(q / all), k = Array.BinarySearch(begins, (int)Math.Floor(q - whole * all));
        return whole * Beds + (k >= 0 ? Math.Min(k, Beds - 1) : ~k - 1);
    }

    /// <summary>How far down the front a bed begins, to the nearest pixel.</summary>
    public static int Begins(int bed, int x, int ty) => (int)Math.Round(begins[^1] * (double)Num.FloorDiv(bed, Beds) + begins[Num.FloorMod(bed, Beds)] - x * Dip - Row(ty));

    /// <summary>A piece of a bed's edge, for stone breaks straight for a while and then a step: which it is, and how far a place along it lies from its two ends.</summary>
    public static (int Piece, double From, double To) PieceAt(int x, int bed, int salt = 0x5111, double length = Long)
    {
        double At(int i) => (i + 0.10 + 0.80 * Hash.Hash2(i, bed, salt)) * length;
        int i = (int)Math.Floor(x / length);
        double from = At(i);
        if (x < from) from = At(--i);
        return (i, x - from, At(i + 1) - x);
    }

    /// <summary>How far a bed stands out of the wall at a place along it, in whole pixels from 0 to 6: the lower the farther, for a cliff stands on its foot, and by pieces.</summary>
    public static int StandsOut(int bed, int x, int down)
    {
        double uneven = (Edge(bed, x - 1) + Edge(bed, x) + Edge(bed, x + 1)) / 3;
        return (int)Math.Clamp(Math.Round(Out * Math.Clamp(down / 16.0, 0, 1) + uneven), 0, 6);
    }

    /// <summary>How far under its line, in pixels, the head of a front lies at a place along it, from -2 to 2: the plates on top of a wall end one here and one there, and lean as all the beds do.</summary>
    public static int HeadAt(int x, int ty)
    {
        int own = (int)(1000 * Hash.Hash2(ty, 9, 0x51A9));
        (int piece, double from, double to) = PieceAt(x, own, 0x5151, 15);
        return (int)Math.Round(Pick(Hash.Hash2(piece, own, 0x5152), [-2, -1, 0, 0, 1, 2]) - 0.7 * (from / Math.Max(from + to, 1) - 0.5));
    }

    static double Edge(int bed, int x)
    {
        (int piece, double from, double to) = PieceAt(x, bed);
        double far = Pick(Hash.Hash2(piece, bed, 0x5112), [-2.0, -1.0, 0.0, 1.0, 2.2, 3.2]) + Pick(Hash.Hash2(piece, bed, 0x5113), [0, 0, 0.9, -0.9]) * from / Math.Max(from + to, 1);
        (int chip, _, _) = PieceAt(x + 40, bed, 0x5121, 12);
        return far + Pick(Hash.Hash2(chip, bed, 0x5122), [0, 0, 0, -1.0]);
    }

    static double Pick(double q, ReadOnlySpan<double> of) => of[Math.Clamp((int)(q * of.Length), 0, of.Length - 1)];
}
