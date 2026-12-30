// A sword as a solid thing (decision 0238; the owner, 30 December 2026: "make better and more clean semi 3D"): it knows of each third of a pixel what it is made of and which way it faces. What one sees is worked out for each way it points and for how far it is drawn out: every plane has one flat tone, by how it faces the
// light, which comes from the upper left as it does on everything; so a blade turns in the light as it is swung, and the side that was bright goes dark. The shapes are made in Python (tools/mockups/blades.py and relics.py, which light them just the same) and written out into SwordModels.g.cs. What a stroke leaves in the air is
// SwingPainter.cs's.

using Engine.Graphics;

namespace Game.Art;

public sealed class SolidSword
{
    const int Fine = 3, Tones = 6, Most = 10;
    const byte Nothing = 255;

    // Where the light is, seen on the screen: to the left, up it, and toward us. The two sides of a blade never look alike: as it points right at the light the brightness leaps from one to the other. And from how much light on each of the six tones is taken.
    const double LightX = -0.5207, LightY = -0.6609, LightZ = 0.5407, Least = 0.40;
    static readonly double[] Steps = [-0.20, 0.14, 0.42, 0.68, 0.90];
    static readonly (double Across, double Along, double Up)[] Faces = Facing();

    readonly byte[] stuff, face;
    readonly int high, broad;
    readonly Rgba[] tones;
    readonly bool[] shines;
    readonly double half;
    readonly int[] along;
    readonly int stuffs;

    /// <summary>From the end of its handle to its point, to where it is held, and to where its blade begins, in art pixels.</summary>
    public double Long { get; }
    public double Hold { get; }
    public double Guard { get; }

    /// <summary>One read from how it is written out (export_relics.py): its stuffs, six tones each with a * for what gives light, and a line for each third of a pixel along it, of runs: how many, of what, and which way it faces.</summary>
    public SolidSword(double length, double hold, double guard, int wide, string of, string rows)
    {
        (Long, Hold, Guard, broad) = (length, hold, guard, wide * Fine);
        string[] each = of.Split('|');
        stuffs = each.Length;
        tones = new Rgba[stuffs * Tones];
        shines = new bool[stuffs];
        for (int k = 0; k < stuffs; k++)
        {
            shines[k] = each[k].EndsWith('*');
            string[] six = each[k].TrimEnd('*').Split(' ');
            for (int t = 0; t < Tones; t++) tones[k * Tones + t] = Rgba.Hex("#" + six[t]);
        }
        string[] lines = rows.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        high = lines.Length;
        stuff = new byte[high * broad];
        face = new byte[high * broad];
        Array.Fill(stuff, Nothing);
        for (int i = 0; i < high; i++)
        {
            string line = lines[i];
            for (int at = 0, j = 0; at + 1 < line.Length;)
            {
                int run = line[at] - 34;
                if (line[at + 1] == '.') { j += run; at += 2; continue; }
                for (int end = j + run; j < end; j++)
                {
                    (stuff[i * broad + j], face[i * broad + j]) = ((byte)(line[at + 1] - 'a'), (byte)(line[at + 2] - 35));
                    half = Math.Max(half, Math.Abs((j + 0.5) / Fine - broad / (2.0 * Fine)) + 0.5 / Fine);
                }
                at += 3;
            }
        }
        along = Along();
    }

    static (double, double, double)[] Facing()
    {
        var faces = new (double, double, double)[1 + SwordModels.Slopes.Length * SwordModels.Turns];
        faces[0] = (0, 0, 1);
        for (int s = 0; s < SwordModels.Slopes.Length; s++)
            for (int t = 0; t < SwordModels.Turns; t++)
            {
                (double sin, double cos) = Math.SinCos(Math.Tau * t / SwordModels.Turns);
                double lean = SwordModels.Slopes[s], up = 1 / Math.Sqrt(lean * lean + 1);
                faces[1 + t + s * SwordModels.Turns] = (lean * cos * up, lean * sin * up, up);
            }
        return faces;
    }

    // What it is of along its length, a number for each third of a pixel: a row of tones, and past them the same for what shines. Only what shines makes a line of its own along a blade that is drawn out; the rest of it is the one stuff most of it is.
    int[] Along()
    {
        var of = new int[high];
        Span<double> many = stackalloc double[Most];
        int from = (int)((Guard + 3) * Fine), last = -1, first = -1;
        for (int i = 0; i < high; i++)
        {
            many.Clear();
            for (int j = broad / 2 - 18; j < broad / 2 + 18; j++) if (stuff[i * broad + j] is var k && k != Nothing) many[k] += shines[k] ? 3 : 1;
            int most = -1;
            for (int k = 0; k < stuffs; k++) if (many[k] > 0 && (most < 0 || many[k] > many[most])) most = k;
            if (most >= 0) (last, first) = (most, first < 0 ? i : first);
            of[i] = last;
        }
        for (int i = 0; i < first; i++) of[i] = of[first];
        many.Clear();
        for (int i = from; i < high; i++) if (!shines[of[i]]) many[of[i]]++;
        int main = 0;
        for (int k = 1; k < stuffs; k++) if (many[k] > many[main]) main = k;
        for (int i = from; i < high; i++) if (!shines[of[i]]) of[i] = main;
        return of;
    }

    /// <summary>What it is of so far along (0 at the end of its handle), whether that shines, and whether it is of the blade's own stuff, which a stroke may give a colour of its own.</summary>
    public (int Stuff, bool Shines, bool Blade) At(double far)
    {
        int i = Math.Clamp((int)((far + 1) * Fine), 0, high - 1), k = along[i];
        return (k, shines[k], far >= Guard + 3 && !shines[k]);
    }

    /// <summary>One of the six tones of a stuff, from dark to light.</summary>
    public Rgba Tone(int of, int tone) => tones[of * Tones + tone];

    /// <summary>
    /// Paints it as it points a way (`turn`, radians, 0 to the right and on as the clock turns), its held pixel there; mirrored, its other side leads. `length` is how long it is seen from the end of the handle to the point: its blade alone is drawn out or together for that. What of it gives light goes into `glow` as well, if there is one.
    /// </summary>
    public void Paint(PixelCanvas to, PixelCanvas? glow, int x, int y, double turn, bool mirrored, double length)
    {
        (double dy, double dx) = Math.SinCos(turn);
        (double rx, double ry) = mirrored ? (dy, -dx) : (-dy, dx);
        double sideways = LightX * rx + LightY * ry, onward = LightX * dx + LightY * dy, drawn = (Long - Guard) / Math.Max(1, length - Guard);
        if (Math.Abs(sideways) < Least) sideways = sideways < 0 ? -Least : Least;
        Span<double> lit = stackalloc double[Faces.Length];
        for (int k = 0; k < Faces.Length; k++) lit[k] = Faces[k].Across * sideways + Faces[k].Along * onward + Faces[k].Up * LightZ;

        // As far as it can go, whichever way it points.
        double back = Hold + 1, far = length - Hold + 1, aside = half + 1;
        int left = (int)Math.Floor(Math.Min(-dx * back, dx * far) - Math.Abs(rx) * aside), right = (int)Math.Ceiling(Math.Max(-dx * back, dx * far) + Math.Abs(rx) * aside);
        int top = (int)Math.Floor(Math.Min(-dy * back, dy * far) - Math.Abs(ry) * aside), bottom = (int)Math.Ceiling(Math.Max(-dy * back, dy * far) + Math.Abs(ry) * aside);
        (left, right, top, bottom) = (Math.Max(left, -x), Math.Min(right, to.Width - 1 - x), Math.Max(top, -y), Math.Min(bottom, to.Height - 1 - y));
        int w = right - left + 1, h = bottom - top + 1;
        if (w <= 0 || h <= 0) return;

        // Each pixel is what most of nine points in it are: its stuff and tone, and how many of the nine there is anything at.
        Span<byte> tone = w * h <= 40_000 ? stackalloc byte[w * h] : new byte[w * h], full = w * h <= 40_000 ? stackalloc byte[w * h] : new byte[w * h];
        tone.Clear();
        full.Clear();
        Span<int> many = stackalloc int[Most];
        Span<double> light = stackalloc double[Most];
        for (int py = 0; py < h; py++)
            for (int px = 0; px < w; px++)
            {
                double gx = px + left, gy = py + top, t = gx * dx + gy * dy, a = gx * rx + gy * ry;
                if (t < -back || t > far || Math.Abs(a) > aside) continue;
                many.Clear();
                light.Clear();
                int all = 0;
                for (int s = 0; s < Fine * Fine; s++)
                {
                    double ox = gx + (s % Fine - 1) / (double)Fine, oy = gy + (s / Fine - 1) / (double)Fine, along = ox * dx + oy * dy + Hold, across = ox * rx + oy * ry;
                    if (along > Guard) along = Guard + (along - Guard) * drawn;
                    int i = (int)Math.Floor((along + 1) * Fine), j = (int)Math.Floor(across * Fine + broad / 2.0);
                    if ((uint)i >= (uint)high || (uint)j >= (uint)broad || stuff[i * broad + j] is var k && k == Nothing) continue;
                    all++;
                    many[k]++;
                    light[k] += lit[face[i * broad + j]];
                }
                if (all == 0) continue;
                int most = 0;
                for (int k = 1; k < stuffs; k++) if (many[k] > many[most]) most = k;
                double v = light[most] / many[most];
                int step = 0;
                while (step < Steps.Length && v >= Steps[step]) step++;
                if (shines[most]) step = Math.Clamp(step + 1, 2, Tones - 1);
                (full[py * w + px], tone[py * w + px]) = ((byte)all, (byte)(most * Tones + step));
            }

        // No pixel alone, and no hole of one.
        Span<uint> into = to.Edit(), alight = glow == null ? default : glow.Edit();
        for (int py = 0; py < h; py++)
            for (int px = 0; px < w; px++)
            {
                int at = py * w + px, beside = (px > 0 && full[at - 1] > 4 ? 1 : 0) + (px < w - 1 && full[at + 1] > 4 ? 1 : 0) + (py > 0 && full[at - w] > 4 ? 1 : 0) + (py < h - 1 && full[at + w] > 4 ? 1 : 0);
                if (full[at] > 4 ? beside == 0 : full[at] == 0 || beside < 4) continue;
                int place = (y + top + py) * to.Width + x + left + px;
                uint packed = tones[tone[at]].Packed;
                into[place] = packed;
                if (glow != null) alight[place] = shines[tone[at] / Tones] ? packed : 0;
            }
    }
}
