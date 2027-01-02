// A feather of the Stranger's (decision 0149): a raven's quill as long as a hand, in thirty-two turns, for one that flies, stands in the floor or drifts down; and a small one, which is all that is left when a raven has been struck. Painted by the place of each pixel along the shaft and across it.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public static class QuillArt
{
    /// <summary>How many turns there are, the first to the east and from there clockwise; how far it is from the middle of a picture to its sharp end; and how large a picture is.</summary>
    public const int Turns = 32, Reach = 6, Side = 15;

    /// <summary>Those out of a raven captain's cloak (decision 0264): near black, with a pale shaft.</summary>
    public static readonly IReadOnlyList<Rgba> Dark = [Rgba.Hex("#272839"), Rgba.Hex("#3b4158"), Rgba.Hex("#5c6b88"), Rgba.Hex("#b9c3cf")];

    static readonly IReadOnlyList<Rgba> tones = [Rgba.Hex("#2f3f66"), Rgba.Hex("#48648c"), Rgba.Hex("#6f95b4"), Rgba.Hex("#dfe9ee")];

    /// <summary>A quill flying the way of a turn, its sharp end foremost; its middle is the middle of the picture.</summary>
    public static PixelCanvas Of(int turn, IReadOnlyList<Rgba>? of = null)
    {
        of ??= tones;
        var picture = new PixelCanvas(Side, Side);
        double a = turn * Math.Tau / Turns, dx = Math.Cos(a), dy = Math.Sin(a);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double px = x - Side / 2, py = y - Side / 2, along = px * dx + py * dy, across = -px * dy + py * dx;
                if (along < -Reach - 0.4 || along > Reach + 0.4) continue;
                // Bare towards the sharp end, broad behind the middle, and rounded off at the other.
                double wide = along > 2.2 ? 0.55 : 1.9 * Math.Sqrt(Math.Max(0, 1 - Math.Pow((along + 1.6) / 5.4, 2))) + 0.3;
                if (Math.Abs(across) > wide) continue;
                bool shaft = Math.Abs(across) < 0.56;
                // The upper of its two sides is the lighter.
                double up = across * (dx >= 0 ? -1 : 1);
                picture.SetPixel(x, y, of[along > 2.2 ? 3 : shaft ? (along > -2 ? 3 : 2) : up > 0 ? 2 : along < -3 ? 0 : 1]);
            }
        return picture;
    }

    /// <summary>A small feather in the air: flat, aslant, on its edge, aslant the other way.</summary>
    public static PixelCanvas Small(int turn)
    {
        string[] rows = (turn & 3) switch { 0 => [".bca", "ddcb"], 1 => ["..cb", ".dca", "d..."], 2 => ["bdcb"], _ => ["bc..", "acd.", "...d"] };
        var picture = new PixelCanvas(4, rows.Length);
        for (int y = 0; y < rows.Length; y++)
            for (int x = 0; x < 4; x++)
                if (rows[y][x] != '.') picture.SetPixel(x, y, tones[rows[y][x] - 'a']);
        return picture;
    }
}
