// A sword as it is in the hand (decision 0244): a picture drawn pixel by pixel that can be turned any way. It lies from the lower right, its knob, to the upper left, its point, and is held at one pixel of its own. To be turned it is made eight times as large first, by the old rule for pixels (a corner takes its
// neighbours' colour where they agree), so that its edges stay clean; then each pixel of what is seen is what most of it is. A blade may give a little: its point is then as much further round as is said, and its handle not at all. Nothing of it is kept from one frame to the next: it is laid straight into the
// picture of a stroke (SwingPainter.cs). SwordArt.cs says which sword is which; tools/mockups/export_swordart.py writes them out.

using Engine.Graphics;

namespace Game.Art;

public sealed class SwordPicture
{
    const int Fine = 8, Votes = 9, Most = 5;

    // For each eighth of a pixel which of its colours is there, from 1; 0 for nothing.
    readonly byte[] map;
    readonly int wide, high;
    readonly uint[] tones;
    readonly bool[] shines;
    readonly double holdX, holdY, behind, aside;

    /// <summary>How far it is from the hand to its point, in art pixels.</summary>
    public double Long { get; }

    public SwordPicture(Drawing of)
    {
        string[] each = of.Tones.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (each.Length > 254) throw new ArgumentException("a sword of more than 254 colours");
        (tones, shines) = (new uint[each.Length + 1], new bool[each.Length + 1]);
        var letters = new byte[128];
        for (int k = 0; k < each.Length; k++)
        {
            letters[each[k][0]] = (byte)(k + 1);
            tones[k + 1] = Rgba.Hex("#" + each[k][1..]).Packed;
            shines[k + 1] = of.Glow.Contains(each[k][0]);
        }
        (holdX, holdY) = (of.OriginX + 0.5, of.OriginY + 0.5);
        var plain = new byte[of.Width * of.Height];
        double far = 0, back = 0, out_ = 0;
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
            {
                char letter = of.Rows[y][x];
                if (letter is '.' or ' ') continue;
                plain[y * of.Width + x] = letters[letter];
                // Along it, from the hand to the point, and across it.
                double along = -(x + 0.5 - holdX + (y + 0.5 - holdY)) * Half, across = (y + 0.5 - holdY - (x + 0.5 - holdX)) * Half;
                (far, back, out_) = (Math.Max(far, along), Math.Max(back, -along), Math.Max(out_, Math.Abs(across)));
            }
        (Long, behind, aside) = (far, back + 1.5, out_ + 1.5);
        (map, wide, high) = (plain, of.Width, of.Height);
        for (int k = 1; k < Fine; k *= 2) (map, wide, high) = (Larger(map, wide, high), wide * 2, high * 2);
    }

    static readonly double Half = Math.Sqrt(0.5);

    // Twice as large. A quarter of a pixel takes the colour of the two beside it where those agree, and the two across from them do not.
    static byte[] Larger(byte[] of, int wide, int high)
    {
        var to = new byte[wide * high * 4];
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                byte e = of[y * wide + x], u = y > 0 ? of[(y - 1) * wide + x] : (byte)0, d = y + 1 < high ? of[(y + 1) * wide + x] : (byte)0, l = x > 0 ? of[y * wide + x - 1] : (byte)0, r = x + 1 < wide ? of[y * wide + x + 1] : (byte)0;
                int at = y * 2 * wide * 2 + x * 2;
                to[at] = l == u && l != d && u != r ? u : e;
                to[at + 1] = u == r && u != l && r != d ? r : e;
                to[at + wide * 2] = d == l && d != r && l != u ? l : e;
                to[at + wide * 2 + 1] = r == d && r != u && d != l ? d : e;
            }
        return to;
    }

    /// <summary>
    /// Lays it into a picture, the pixel it is held at there, pointing so many degrees round (0 to the right, then as the clock turns), and what of it shines into another. `bend`: how many degrees further round its point is than its handle. `size`: how long it is seen to be, for one that points partly at us or away. Mirrored, its
    /// other side is before. It gives back the box it lies in: left, top, right and bottom, all of them in it.
    /// </summary>
    public (int Left, int Top, int Right, int Bottom) Paint(PixelCanvas to, PixelCanvas alight, int x, int y, double degrees, double bend = 0, double size = 1, bool mirrored = false)
    {
        double turn = degrees * Math.PI / 180, reach = (Long + 1.5) * size, slack = Math.Abs(bend) * Math.PI / 180 * 1.5 * reach;
        (double sin, double cos) = Math.SinCos(turn);
        // The box round all of it, turned.
        double left = 0, right = 0, top = 0, bottom = 0;
        for (int k = 0; k < 4; k++)
        {
            double al = k < 2 ? reach : -behind, ac = (k & 1) == 0 ? aside + (k < 2 ? slack : 0) : -aside - (k < 2 ? slack : 0), px = al * cos - ac * sin, py = al * sin + ac * cos;
            (left, right, top, bottom) = (Math.Min(left, px), Math.Max(right, px), Math.Min(top, py), Math.Max(bottom, py));
        }
        (int Left, int Top, int Right, int Bottom) box = (Math.Max(0, x + (int)Math.Floor(left)), Math.Max(0, y + (int)Math.Floor(top)), Math.Min(to.Width - 1, x + (int)Math.Ceiling(right)), Math.Min(to.Height - 1, y + (int)Math.Ceiling(bottom)));
        // How far round it is at each distance from the hand.
        Span<(double Sin, double Cos)> bent = stackalloc (double, double)[bend == 0 ? 1 : Bends];
        for (int k = 0; k < bent.Length; k++) bent[k] = Math.SinCos(turn + bend * Math.PI / 180 * Math.Pow(Math.Clamp((k * 0.5 - 6) / Long, 0, 1.3), 1.5));
        Span<uint> out_ = to.Edit(), lit = alight.Edit();
        Span<byte> seen = stackalloc byte[Votes];
        double up = 1 / size;
        for (int py = box.Top; py <= box.Bottom; py++)
            for (int px = box.Left; px <= box.Right; px++)
            {
                double u = px - x, v = py - y, al = u * cos + v * sin, ac = -u * sin + v * cos;
                if (al < -behind || al > reach || Math.Abs(ac) > aside + slack) continue;
                int many = 0;
                for (int k = 0; k < Votes; k++)
                {
                    double a = u + (k % 3 - 1) / 3.0, b = v + (k / 3 - 1) / 3.0;
                    (double s, double c) = bent.Length == 1 ? (sin, cos) : bent[Math.Min(Bends - 1, (int)(Math.Sqrt(a * a + b * b) * 2))];
                    double along = (a * c + b * s) * up, across = -a * s + b * c;
                    if (mirrored) across = -across;
                    // As it is drawn it points up and to the left.
                    int ix = (int)Math.Floor((holdX + (across - along) * Half) * Fine), iy = (int)Math.Floor((holdY - (along + across) * Half) * Fine);
                    byte tone = ix < 0 || iy < 0 || ix >= wide || iy >= high ? (byte)0 : map[iy * wide + ix];
                    seen[k] = tone;
                    if (tone != 0) many++;
                }
                if (many < Most) continue;
                byte best = Commonest(seen);
                int at = py * to.Width + px;
                out_[at] = tones[best];
                if (shines[best]) lit[at] = tones[best];
            }
        return box;
    }

    const int Bends = 220;

    // What most of them are, the middle one first where as many are something else.
    static byte Commonest(ReadOnlySpan<byte> seen)
    {
        byte best = 0;
        int most = 0;
        for (int k = -1; k < Votes; k++)
        {
            byte tone = seen[k < 0 ? Votes / 2 : k];
            if (tone == 0 || tone == best) continue;
            int many = 0;
            foreach (byte other in seen) if (other == tone) many++;
            if (many > most) (best, most) = (tone, many);
        }
        return best;
    }
}
