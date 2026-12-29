// How the sides of a thing that stands take the light in a cave (decision 0190). A thing's picture was only ever drawn, with its light in it; what shape it has is guessed from that: round toward its outline, and where it is light a little
// higher than where it is dark. That is enough to say which of its pixels face east and which west, in flat steps, as a hand would shade it.
//
// So for each picture there are two more, made when first asked for: the same colours, as strong at each pixel as that faces east, and west; none at all where it faces the other way, half where it faces us. The renderer draws a thing a
// little darker than it is painted and lays one of them over it as light, the stronger the more of the light comes from that side (WorldRenderer.Sides.cs).

using Engine.Graphics;

namespace Game.Art;

public static class LitSides
{
    // How far in from its outline a thing is taken to be round, in pixels, and how much its own lights stand out.
    const float Round = 4.5f, Drawn = 0.035f;

    /// <summary>The colours of a picture as strong as each pixel faces east, or west: from none to all of it.</summary>
    public static PixelCanvas Of(PixelCanvas picture, bool east)
    {
        int w = picture.Width, h = picture.Height;
        float[] height = Heights(picture);
        var side = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Rgba own = picture.GetPixel(x, y);
                if (own.A < 128) continue;
                float at = Faces(height, w, h, x, y);
                float share = 0.5f + 0.5f * (east ? at : -at);
                side.SetPixel(x, y, new Rgba((byte)(own.R * share + 0.5f), (byte)(own.G * share + 0.5f), (byte)(own.B * share + 0.5f)));
            }
        return side;
    }

    // How far a pixel faces east, from -1 to 1, in steps: one of eight ways, and one of four slopes.
    static float Faces(float[] height, int w, int h, int x, int y)
    {
        float At(int px, int py) => height[Math.Clamp(py, 0, h - 1) * w + Math.Clamp(px, 0, w - 1)];
        float east = (At(x - 1, y) - At(x + 1, y)) / 2, south = (At(x, y - 1) - At(x, y + 1)) / 2, slope = MathF.Sqrt(east * east + south * south);
        float steep = slope < 0.16f ? 0 : slope < 0.45f ? 0.39f : slope < 0.9f ? 0.74f : 1;
        if (steep == 0) return 0;
        float way = MathF.Floor(MathF.Atan2(south, east) / (MathF.PI / 4) + 0.5f) * (MathF.PI / 4);
        return MathF.Cos(way) is var c && MathF.Abs(c) < 0.1f ? 0 : c * steep;
    }

    static float[] Heights(PixelCanvas picture)
    {
        int w = picture.Width, h = picture.Height;
        var height = new float[w * h];
        const int near = (int)Round + 1;
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Rgba own = picture.GetPixel(x, y);
                if (own.A < 128) continue;
                // How far it is to the nearest pixel that is not of the thing.
                float least = Round * Round;
                for (int dy = -near; dy <= near; dy++)
                    for (int dx = -near; dx <= near; dx++)
                    {
                        int px = x + dx, py = y + dy;
                        if (dx * dx + dy * dy < least && ((uint)px >= (uint)w || (uint)py >= (uint)h || picture.GetPixel(px, py).A < 128)) least = dx * dx + dy * dy;
                    }
                float q = MathF.Sqrt(least) / Round;
                height[y * w + x] = Round * MathF.Sqrt(1 - (1 - q) * (1 - q)) + Drawn * (0.30f * own.R + 0.59f * own.G + 0.11f * own.B);
            }
        // A little softer, across and down.
        ReadOnlySpan<float> brush = [0.24f, 0.52f, 0.24f];
        var across = new float[w * h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                for (int k = -1; k <= 1; k++) across[y * w + x] += brush[k + 1] * height[y * w + Math.Clamp(x + k, 0, w - 1)];
        Array.Clear(height);
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                for (int k = -1; k <= 1; k++) height[y * w + x] += brush[k + 1] * across[Math.Clamp(y + k, 0, h - 1) * w + x];
        return height;
    }
}
