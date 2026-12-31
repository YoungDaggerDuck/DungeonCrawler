// A sword as it is in the hand (decision 0244; the owner, 30 December 2026: "Some of the swords can look a bit more natural when swinging (more in line with character art)"): made of what the explorer is made of, light on what faces it and shade on what turns
// away, and no rim. It is a map of its stuffs and of which way they face (SwordRelief.cs), three places to a pixel, that can be turned any way; the light comes from above and from the left whichever way it points, so that it plays along a blade as that goes round.
// Each pixel of what is seen is what most of nine looks at it saw. A blade may give a little: its point is then as much further round as is said, and its hilt not at all. SwordArt.cs says which sword is which.

using System.Globalization;
using Engine.Graphics;

namespace Game.Art;

public sealed class SwordPicture
{
    const int Fine = 3, Votes = 9, Most = 5, Bends = 220;

    // Where the light comes from: to the right, down, and up to us; and how much of it is always from one side or the other, so that a blade never has two sides alike.
    const double LightX = -0.44, LightY = -0.70, LightUp = 0.56, LeastAside = 0.46;

    readonly record struct Face(byte Stuff, float Along, float Across, float Lighter, float Glints, sbyte Own, bool Shines);

    // For each place which of its faces is there, from 1; 0 for nothing. A row for each place across it, and in it those along it.
    readonly byte[] map;
    readonly int along, across, back, side;
    readonly Face[] faces;
    readonly uint[][] stuffs;

    /// <summary>How far it is from the hand to its point, in art pixels.</summary>
    public double Long { get; }

    public SwordPicture(SwordRelief of)
    {
        (Long, back, side, along, across) = (of.Long, of.Back, of.Side, of.Rows[0].Length, of.Rows.Length);
        stuffs = [.. of.Ramps.Select(static r => r.Split(' ').Select(static t => Rgba.Hex("#" + t).Packed).ToArray())];
        string[] each = of.Faces.Split(';');
        faces = new Face[each.Length + 1];
        var letters = new byte[128];
        for (int k = 0; k < each.Length; k++)
        {
            string[] says = each[k][2..].Split(' ');
            letters[each[k][0]] = (byte)(k + 1);
            faces[k + 1] = new Face(byte.Parse(says[0], CultureInfo.InvariantCulture), Part(1), Part(2), Part(3), Part(4), sbyte.Parse(says[5], CultureInfo.InvariantCulture), says[6] == "1");
            float Part(int n) => int.Parse(says[n], CultureInfo.InvariantCulture) / 100f;
        }
        map = new byte[along * across];
        for (int y = 0; y < across; y++)
            for (int x = 0; x < along; x++) map[y * along + x] = of.Rows[y][x] is var letter && letter == '.' ? (byte)0 : letters[letter];
    }

    /// <summary>
    /// Lays it into a picture, the pixel it is held at there, pointing so many degrees round (0 to the right, then as the clock turns), and what of it shines into another. `bend`: how many degrees further round its point is than its hilt. `size`: how long it is
    /// seen, 1 as it is, less as it points away from us or toward us. `mirrored`: its other side is before. `broad`: how much of its breadth is seen (of what is smaller than it was made, the same as `size`; for a sword all of it). It gives back the box it lies in: left, top, right and bottom, all of them in it.
    /// </summary>
    public (int Left, int Top, int Right, int Bottom) Paint(PixelCanvas to, PixelCanvas alight, int x, int y, double degrees, double bend = 0, double size = 1, bool mirrored = false, double broad = 1)
    {
        double turn = degrees * Math.PI / 180, reach = (back + along) * size / Fine + 1, behind = 1 - back / (double)Fine, aside = Math.Max(-side, side + across) * broad / Fine + 1, slack = Math.Abs(bend) * Math.PI / 180 * 1.5 * reach;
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
        Span<uint> tones = stackalloc uint[faces.Length], seen = stackalloc uint[Votes];
        Lit(tones, sin, cos, mirrored);
        Span<uint> out_ = to.Edit(), lit = alight.Edit();
        double up = 1 / size, less = 1 / broad;
        for (int py = box.Top; py <= box.Bottom; py++)
            for (int px = box.Left; px <= box.Right; px++)
            {
                double u = px - x, v = py - y, al = u * cos + v * sin, ac = -u * sin + v * cos;
                if (al < -behind || al > reach || Math.Abs(ac) > aside + slack) continue;
                int many = 0, shines = 0;
                for (int k = 0; k < Votes; k++)
                {
                    double a = u + (k % 3 - 1) / 3.0, b = v + (k / 3 - 1) / 3.0;
                    (double s, double c) = bent.Length == 1 ? (sin, cos) : bent[Math.Min(Bends - 1, (int)(Math.Sqrt(a * a + b * b) * 2))];
                    double far = (a * c + b * s) * up, off = -a * s + b * c;
                    int ix = (int)Math.Floor(far * Fine) - back, iy = (int)Math.Floor((mirrored ? -off : off) * Fine * less) - side;
                    byte face = ix < 0 || iy < 0 || ix >= along || iy >= across ? (byte)0 : map[iy * along + ix];
                    seen[k] = tones[face];
                    if (face == 0) continue;
                    many++;
                    if (faces[face].Shines) shines++;
                }
                if (many < Most) continue;
                int at = py * to.Width + px;
                out_[at] = Commonest(seen);
                if (shines >= Most) lit[at] = out_[at];
            }
        return box;
    }

    // The tone of each of its faces, as it points that way.
    void Lit(Span<uint> tones, double sin, double cos, bool mirrored)
    {
        double lengthwise = LightX * cos + LightY * sin, aside = -LightX * sin + LightY * cos;
        aside = Math.CopySign(Math.Max(Math.Abs(aside), LeastAside), aside) * (mirrored ? -1 : 1);
        tones[0] = 0;
        for (int k = 1; k < tones.Length; k++)
        {
            Face face = faces[k];
            uint[] of = stuffs[face.Stuff];
            if (face.Own >= 0)
            {
                tones[k] = of[Math.Min(face.Own, of.Length - 1)];
                continue;
            }
            double light = face.Along * lengthwise + face.Across * aside + Math.Sqrt(Math.Max(0, 1 - face.Along * face.Along - face.Across * face.Across)) * LightUp;
            // Most of it in the middle of its tones: the lightest is for what is keen and turned to the light, and the darkest for what turns away.
            double tone = of.Length * 0.46 + (light - 0.49) * 0.6 * of.Length + face.Glints * (Math.Clamp((light - 0.62) / 0.2, 0, 1) - 0.7 * Math.Clamp((0.30 - light) / 0.3, 0, 1)) + face.Lighter;
            tones[k] = of[Math.Clamp((int)Math.Floor(tone), 0, of.Length - 1)];
        }
    }

    // What most of them are, the middle one first where as many are something else.
    static uint Commonest(ReadOnlySpan<uint> seen)
    {
        uint best = 0;
        int most = 0;
        for (int k = -1; k < Votes; k++)
        {
            uint tone = seen[k < 0 ? Votes / 2 : k];
            if (tone == 0 || tone == best) continue;
            int many = 0;
            foreach (uint other in seen) if (other == tone) many++;
            if (many > most) (best, most) = (tone, many);
        }
        return best;
    }
}
