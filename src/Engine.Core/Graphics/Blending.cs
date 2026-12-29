// The sums behind the blend modes, for premultiplied pixels packed R | G<<8 | B<<16 | A<<24.
// They are in whole numbers, rounded to nearest, so that a picture painted on the CPU is the same on every
// machine. The table of what each mode means is in BlendMode.cs and in the engine guide §5.3.

namespace Engine.Graphics;

public static class Blending
{
    /// <summary>Each of the four channels times f / 255, rounded to nearest. f is 0 to 255.</summary>
    public static uint Scale(uint p, uint f)
    {
        uint rb = (p & 0x00FF00FFu) * f + 0x00800080u;
        rb = ((rb + ((rb >> 8) & 0x00FF00FFu)) >> 8) & 0x00FF00FFu;
        uint ag = ((p >> 8) & 0x00FF00FFu) * f + 0x00800080u;
        ag = (ag + ((ag >> 8) & 0x00FF00FFu)) & 0xFF00FF00u;
        return rb | ag;
    }

    /// <summary>Channel by channel a + b, stopping at 255.</summary>
    public static uint Add(uint a, uint b)
    {
        uint r = Math.Min(255u, (a & 0xFF) + (b & 0xFF));
        uint g = Math.Min(255u, ((a >> 8) & 0xFF) + ((b >> 8) & 0xFF));
        uint bl = Math.Min(255u, ((a >> 16) & 0xFF) + ((b >> 16) & 0xFF));
        uint al = Math.Min(255u, (a >> 24) + (b >> 24));
        return r | (g << 8) | (bl << 16) | (al << 24);
    }

    /// <summary>What a pixel becomes when s is drawn onto d in a blend mode.</summary>
    public static uint Blend(BlendMode mode, uint s, uint d)
    {
        uint sa = s >> 24, da = d >> 24;
        switch (mode)
        {
            case BlendMode.SourceOver:
                if (sa == 255) return s;
                if (s == 0) return d;
                return Add(s, Scale(d, 255 - sa));
            case BlendMode.Lighter:
                return Add(s, d);
            case BlendMode.DestinationOver:
                if (da == 255) return d;
                return Add(Scale(s, 255 - da), d);
            case BlendMode.SourceAtop:
                return (Add(Scale(s, da), Scale(d, 255 - sa)) & 0x00FFFFFFu) | (da << 24);
            case BlendMode.SourceIn:
                return Scale(s, da);
            case BlendMode.Copy:
                return s;
            case BlendMode.DestinationOut:
                return Scale(d, 255 - sa);
            case BlendMode.Multiply:
                uint r = Rgba.Mul255(s & 0xFF, d & 0xFF);
                uint g = Rgba.Mul255((s >> 8) & 0xFF, (d >> 8) & 0xFF);
                uint b = Rgba.Mul255((s >> 16) & 0xFF, (d >> 16) & 0xFF);
                return r | (g << 8) | (b << 16) | (da << 24);
            case BlendMode.Overlight:
                static uint Twice(uint s, uint d) => Math.Min(255, (2 * s * d + 127) / 255);
                return Twice(s & 0xFF, d & 0xFF) | (Twice((s >> 8) & 0xFF, (d >> 8) & 0xFF) << 8) | (Twice((s >> 16) & 0xFF, (d >> 16) & 0xFF) << 16) | (da << 24);
            default:
                return s;
        }
    }

    /// <summary>Four pixels blended by how far the sample lies between them. fx and fy are 0 to 256.</summary>
    public static uint Bilinear(uint p00, uint p10, uint p01, uint p11, uint fx, uint fy)
    {
        uint w00 = (256 - fx) * (256 - fy), w10 = fx * (256 - fy), w01 = (256 - fx) * fy, w11 = fx * fy;
        uint result = 0;
        for (int shift = 0; shift < 32; shift += 8)
        {
            uint c = ((p00 >> shift) & 0xFF) * w00 + ((p10 >> shift) & 0xFF) * w10 +
                     ((p01 >> shift) & 0xFF) * w01 + ((p11 >> shift) & 0xFF) * w11;
            result |= ((c + 32768) >> 16) << shift;
        }
        return result;
    }
}
