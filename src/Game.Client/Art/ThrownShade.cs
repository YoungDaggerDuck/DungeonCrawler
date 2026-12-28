// The shade a thing throws in a cave: away from the light, whichever side that is on, and longer the lower the light comes in (decision 0190; the renderer lays it, WorldRenderer.Sides.cs). Under the sky the light stands still, and what
// stands there keeps the shadow it has (ObjectArt.Cast.cs, the trees' dappled shade).
//
// It is a body's: as broad as the thing is and as long as it is high, laid down on the ground, an oval at each pixel of its height, a little narrower toward its end. So a few numbers say all of it, and things of a size share a picture.
// The ways are Ways to a circle, and it is painted in whole pixels like all else; its edge is a line lighter, for the owner wants shade in a cave soft.

using Engine.Graphics;

namespace Game.Art;

public static class ThrownShade
{
    /// <summary>How many ways it can lie, from east round by south; and how long: 0 for the shade right under a thing, which is there whatever the light does, then two lengths.</summary>
    public const int Ways = 24, Lengths = 3;

    /// <summary>The broadest and the highest body it is made for: half its breadth, and its height, which goes by steps of High.</summary>
    public const int MostHalf = 8, MostHigh = 40, HighStep = 4;

    static readonly float[] far = [0, 0.42f, 0.72f];

    /// <summary>The farthest one reaches from its thing's place on the ground, whichever way it lies, in art pixels.</summary>
    public const int Farthest = MostHigh * 3 / 4 + MostHalf + 2;

    static readonly Rgba tone = Rgba.Hex("#1c1226");
    const byte Within = 118, Edge = 62, Under = 92;

    /// <summary>The way, of Ways, that shade lies in when light comes so far from the east and the south.</summary>
    public static int WayFrom(float east, float south)
    {
        float turns = MathF.Atan2(-south, -east) / MathF.Tau;
        return ((int)MathF.Floor(turns * Ways + 0.5f) + Ways) % Ways;
    }

    /// <summary>Its picture, and which of its pixels lies on the thing's place on the ground.</summary>
    public static (PixelCanvas Picture, int OriginX, int OriginY) Make(int half, int high, int way, int length)
    {
        float angle = way * MathF.Tau / Ways, ux = MathF.Cos(angle), uy = MathF.Sin(angle), reach = far[length] * high;
        int wide = (int)MathF.Ceiling(half + reach) + 2, deep = (int)MathF.Ceiling(0.8f * half + reach) + 2, w = 2 * wide + 1, h = 2 * deep + 1;
        var on = new bool[w * h];
        int steps = length == 0 ? 0 : high;
        for (int k = 0; k <= steps; k++)
        {
            float t = steps == 0 ? 0 : k / (float)steps, taper = 1 - 0.35f * t * t, rx = Math.Max(0.7f, half * (0.62f + 0.38f * MathF.Abs(uy)) * taper), ry = Math.Max(0.6f, half * (0.40f + 0.38f * MathF.Abs(ux)) * taper);
            if (steps == 0) (rx, ry) = (half + 0.6f, 0.52f * half + 0.5f);
            float cx = wide + ux * reach * t, cy = deep + uy * reach * t;
            for (int y = Math.Max(0, (int)(cy - ry)); y <= Math.Min(h - 1, (int)(cy + ry + 1)); y++)
                for (int x = Math.Max(0, (int)(cx - rx)); x <= Math.Min(w - 1, (int)(cx + rx + 1)); x++)
                    if ((x - cx) * (x - cx) / (rx * rx) + (y - cy) * (y - cy) / (ry * ry) <= 1) on[y * w + x] = true;
        }
        var picture = new PixelCanvas(w, h);
        bool On(int x, int y) => (uint)x < (uint)w && (uint)y < (uint)h && on[y * w + x];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                if (On(x, y)) picture.SetPixel(x, y, tone.WithAlpha(length == 0 ? Under : On(x - 1, y) && On(x + 1, y) && On(x, y - 1) && On(x, y + 1) ? Within : Edge));
        return (picture, wide, deep);
    }

    /// <summary>How broad and how high a thing's body is, as its picture shows it: half the mean breadth of its rows, and how far up from its foot they go.</summary>
    public static (int Half, int High) BodyOf(PixelCanvas picture)
    {
        int first = -1, last = -1, sum = 0, rows = 0;
        for (int y = 0; y < picture.Height; y++)
        {
            int left = -1, right = -1;
            for (int x = 0; x < picture.Width; x++)
                if (picture.GetPixel(x, y).A > 127) (left, right) = (left < 0 ? x : left, x);
            if (left < 0) continue;
            (first, last, sum, rows) = (first < 0 ? y : first, y, sum + right - left + 1, rows + 1);
        }
        if (rows == 0) return (0, 0);
        return (Math.Clamp((sum / rows + 1) / 2, 1, MostHalf), Math.Clamp((last - first + 1 + HighStep / 2) / HighStep * HighStep, HighStep, MostHigh));
    }
}
