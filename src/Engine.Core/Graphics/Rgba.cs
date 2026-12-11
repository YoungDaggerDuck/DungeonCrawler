// A colour as four straight (not premultiplied) bytes. Art is written in these; PixelCanvas stores
// them premultiplied and packed (see PixelCanvas.cs). All arithmetic is in whole numbers, so that a colour
// comes out the same on every machine.

using System.Globalization;

namespace Engine.Graphics;

public readonly record struct Rgba(byte R, byte G, byte B, byte A = 255)
{
    public static readonly Rgba Clear = new(0, 0, 0, 0);
    public static readonly Rgba White = new(255, 255, 255);
    public static readonly Rgba Black = new(0, 0, 0);

    /// <summary>Reads "#rgb", "#rrggbb" or "#rrggbbaa". The '#' may be left out.</summary>
    public static Rgba Hex(string hex)
    {
        ReadOnlySpan<char> s = hex.AsSpan().TrimStart('#');
        if (s.Length == 3)
        {
            int r = Nibble(s[0]), g = Nibble(s[1]), b = Nibble(s[2]);
            return new Rgba((byte)(r * 17), (byte)(g * 17), (byte)(b * 17));
        }
        if (s.Length is not (6 or 8)) throw new FormatException($"'{hex}' is not a colour like #rrggbb.");
        uint v = uint.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return s.Length == 6
            ? new Rgba((byte)(v >> 16), (byte)(v >> 8), (byte)v)
            : new Rgba((byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v);

        static int Nibble(char c) => int.Parse(new ReadOnlySpan<char>(in c), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
    }

    /// <summary>The colour premultiplied and packed R | G&lt;&lt;8 | B&lt;&lt;16 | A&lt;&lt;24: what a canvas and a texture hold.</summary>
    public uint Packed
    {
        get
        {
            if (A == 255) return R | ((uint)G << 8) | ((uint)B << 16) | 0xFF000000u;
            if (A == 0) return 0;
            uint r = Mul255(R, A), g = Mul255(G, A), b = Mul255(B, A);
            return r | (g << 8) | (b << 16) | ((uint)A << 24);
        }
    }

    /// <summary>The straight colour of a premultiplied, packed pixel.</summary>
    public static Rgba Unpack(uint p)
    {
        uint a = p >> 24;
        if (a == 255) return new Rgba((byte)p, (byte)(p >> 8), (byte)(p >> 16));
        if (a == 0) return Clear;
        uint r = p & 0xFF, g = (p >> 8) & 0xFF, b = (p >> 16) & 0xFF;
        return new Rgba((byte)Math.Min(255, (r * 255 + a / 2) / a), (byte)Math.Min(255, (g * 255 + a / 2) / a),
            (byte)Math.Min(255, (b * 255 + a / 2) / a), (byte)a);
    }

    public Rgba WithAlpha(byte a) => new(R, G, B, a);

    /// <summary>Each channel times a factor given in 256ths (256 leaves it as it is), plus an offset.</summary>
    public Rgba Scaled(int r256, int g256, int b256, int addR = 0, int addG = 0, int addB = 0) => new(
        (byte)Math.Clamp(((R * r256) >> 8) + addR, 0, 255),
        (byte)Math.Clamp(((G * g256) >> 8) + addG, 0, 255),
        (byte)Math.Clamp(((B * b256) >> 8) + addB, 0, 255), A);

    /// <summary>Blends from a to b: t256 is 0 for a and 256 for b.</summary>
    public static Rgba Lerp(Rgba a, Rgba b, int t256) => new(
        (byte)(a.R + (((b.R - a.R) * t256) >> 8)), (byte)(a.G + (((b.G - a.G) * t256) >> 8)),
        (byte)(a.B + (((b.B - a.B) * t256) >> 8)), (byte)(a.A + (((b.A - a.A) * t256) >> 8)));

    public override string ToString() => A == 255 ? $"#{R:x2}{G:x2}{B:x2}" : $"#{R:x2}{G:x2}{B:x2}{A:x2}";

    /// <summary>a × b / 255, rounded, for two bytes.</summary>
    public static uint Mul255(uint a, uint b)
    {
        uint t = a * b + 128;
        return (t + (t >> 8)) >> 8;
    }
}
