// The water a wave throws up where it strikes (decision 0167): not a picture of a splash, but the water itself, worked out for the very edge it strikes. From the moment a wave's line is at a pixel of a rock's edge, the water heaps up there,
// and tongues of it are thrown up and a little out, the higher the harder and the more squarely the wave comes in; each flies as a stone would, thick at the water and thin at its tip, lets go of the water from below, and comes down as
// drops. So what goes up runs along whatever edge there is, begins where the wave is first, and goes round with it.
//
// Each frame all of a rock's water is laid into one field of how much there is at a pixel, and what is drawn is the skin of that: one smooth thing with a light side and a dark one, however many parts made it. OpenSea.Strikes.cs says when
// a wave strikes and how hard, and Scene.Spray.cs draws what is made here before the rock and behind it.

using Engine;
using Engine.Graphics;

namespace Game.Rendering;

public sealed class WaterSheet
{
    /// <summary>The size of a picture of it, in pixels, and how far from the box of the edge it is thrown up from that reaches: aside, up and down.</summary>
    public const int Wide = 96, High = 80, Aside = 20, Up = 34, Down = 10;

    /// <summary>How long after a wave has struck anything of its water can still be in the air, in seconds.</summary>
    public const float Lasts = 0.95f;

    // How fast everything that is thrown up is pulled down again, in pixels a second each second; and how high the weakest and the hardest wave throw it, straight on.
    const float Pull = 230, Least = 3, Most = 21;

    // How fast it is thrown out from the edge, and how fast it is carried along it where the wave runs by.
    const float Outward = 13, Along = 22;

    // How many rounds a tongue is made of, from the water to its tip.
    const int Links = 5;

    // How much water there must be at a pixel for it to be seen.
    const float Skin = 0.36f;

    static readonly uint White = Rgba.Hex("#fffffa").Packed, Pale = Rgba.Hex("#dcf4ec").Packed, Shade = Rgba.Hex("#a9dcd6").Packed, Deep = Rgba.Hex("#7cc4c8").Packed;

    // How much water there is at each pixel, and how much of that is turned to the light.
    readonly float[] much = new float[Wide * High], bright = new float[Wide * High];
    int left, top, x0, y0, x1, y1;

    /// <summary>Begins a new one, whose picture's corner lies at a pixel of the world.</summary>
    public void Begin(int cornerX, int cornerY)
    {
        Array.Clear(much);
        Array.Clear(bright);
        (left, top, x0, y0, x1, y1) = (cornerX, cornerY, Wide, High, -1, -1);
    }

    /// <summary>
    /// The water thrown up from one pixel of an edge: `ago` seconds since the wave was there, `hard` how hard it struck there, from 0 to 1; `wayX`, `wayY` the way the waves come in from; `wave` its number, since no two are alike.
    /// </summary>
    public void Throw(in SeaEdge edge, float ago, float hard, float wayX, float wayY, int wave)
    {
        if (ago <= 0 || ago >= Lasts || hard <= 0.05f) return;
        int px = (int)MathF.Floor(edge.X), py = (int)MathF.Floor(edge.Y);
        // How high it goes up there: no two places alike, but each much as those beside it.
        float lively = Field(edge.X * 0.15f + wave * 7.3f, edge.Y * 0.15f - wave * 3.1f), rises = Least + (Most - Least) * hard;
        // It heaps up along the whole edge, at once, and sinks back.
        float heaps = ago < 0.10f ? ago / 0.10f : MathF.Max(0, 1 - (ago - 0.10f) / 0.36f);
        if (heaps > 0.05f) Round(edge.X + edge.OutX * 0.5f, edge.Y + edge.OutY * 0.4f - rises * 0.28f * (0.4f + 0.8f * lively) * heaps, (0.8f + 1.3f * hard) * (0.35f + 0.65f * heaps), lively > 0.42f ? 1 : 0.55f);
        // And from two in five of its pixels a tongue is thrown up.
        if (((px + 2 * py) % 5 + 5) % 5 is not (0 or 2)) return;
        uint bits = Hash.Bits(px + wave * 131, py - wave * 57, 0x5EF1);
        float a = (bits & 255) / 255f, b = (bits >> 8 & 255) / 255f, c = (bits >> 16 & 255) / 255f, d = (bits >> 24) / 255f;
        // Along the edge it goes with the wave: the way the wave travels, less what of that is straight in.
        float straight = wayX * edge.OutX + wayY * edge.OutY, byX = (straight * edge.OutX - wayX) * Along, byY = (straight * edge.OutY - wayY) * Along, outX = edge.OutX * Outward + byX + (b - 0.5f) * 9, outY = (edge.OutY * Outward + byY) * 0.8f;
        float up = MathF.Sqrt(2 * Pull * rises * (0.34f + 0.50f * lively + 0.22f * a)), age = ago - 0.045f * c, air = 2 * up / Pull;
        if (age > 0 && age < air)
        {
            // (Two in five of them stand in the shade of the others.)
            float light = c > 0.80f ? 0.15f : c > 0.60f ? 0.50f : 1, part = age / air, loose = Math.Clamp((part - 0.34f) / 0.40f, 0, 1), thin = part < 0.30f ? 1 : 1 - 0.80f * (part - 0.30f) / 0.70f, thick = (1.15f + 0.75f * d) * (0.75f + 0.45f * hard);
            for (int n = 1; n <= Links; n++)
            {
                float along = n / (float)Links;
                if (along <= loose) continue;
                // (Each round of it is the water that left the edge so much later than its tip did, so a tongue bends over as it goes.)
                float since = age * along;
                Round(edge.X + outX * since, edge.Y + outY * since - (up * since - Pull * since * since / 2), thick * (1.15f - 0.60f * along) * thin, light);
            }
        }
        // A drop now and then goes higher than any.
        if (d > 0.55f) return;
        float fast = up * (0.92f + 0.34f * a), drop = ago - 0.03f, over = fast * drop - Pull * drop * drop / 2;
        if (drop > 0 && over > 0) Round(edge.X + (outX * (0.8f + b) + (c - 0.5f) * 18) * drop, edge.Y + outY * 1.3f * drop - over, 0.62f + 0.35f * b * (1 - drop), 1);
    }

    // A round of water: soft weights about its middle, so that those near each other are one. `light` is how much of it is turned to the light, from 0 to 1.
    void Round(float x, float y, float r, float light)
    {
        x -= left;
        y -= top;
        float reach = r * 1.55f + 0.62f, by = 1 / (reach * reach);
        int fromX = Math.Max(1, (int)MathF.Ceiling(x - reach - 0.5f)), toX = Math.Min(Wide - 2, (int)MathF.Floor(x + reach - 0.5f)), fromY = Math.Max(1, (int)MathF.Ceiling(y - reach - 0.5f)), toY = Math.Min(High - 2, (int)MathF.Floor(y + reach - 0.5f));
        if (fromX > toX || fromY > toY) return;
        for (int j = fromY; j <= toY; j++)
        {
            float dy = j + 0.5f - y, row = 1 - dy * dy * by;
            for (int i = fromX; i <= toX; i++)
            {
                float dx = i + 0.5f - x, q = row - dx * dx * by;
                if (q <= 0) continue;
                much[j * Wide + i] += q * q;
                bright[j * Wide + i] += q * q * light;
            }
        }
        (x0, y0, x1, y1) = (Math.Min(x0, fromX), Math.Min(y0, fromY), Math.Max(x1, toX), Math.Max(y1, toY));
    }

    /// <summary>Draws its skin into a picture of its size. False, with the picture as it was, if there is nothing of it to be seen.</summary>
    public bool Draw(PixelCanvas into)
    {
        if (x1 < 0) return false;
        bool any = false;
        Span<uint> pixels = into.Edit();
        pixels.Clear();
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                int i = y * Wide + x;
                float here = much[i];
                if (here < Skin) continue;
                any = true;
                // Lit from the upper left: where there is more water down and to the right of a pixel than up and to the left, its skin is turned to the light.
                float lit = ((much[i + 1] - much[i - 1]) * 0.62f + (much[i + Wide] - much[i - Wide]) * 0.78f) / (0.5f + here) + 0.95f * (bright[i] / here - 0.88f);
                pixels[i] = lit > -0.22f ? White : lit > -0.48f ? Pale : lit > -0.78f ? Shade : Deep;
            }
        return any;
    }

    // Soft chance over the plane, from 0 to 1, a cell of 1.
    static float Field(float x, float y)
    {
        int ix = (int)MathF.Floor(x), iy = (int)MathF.Floor(y);
        float u = x - ix, v = y - iy;
        (u, v) = (u * u * (3 - 2 * u), v * v * (3 - 2 * v));
        float a = Chance(ix, iy), b = Chance(ix + 1, iy), c = Chance(ix, iy + 1), d = Chance(ix + 1, iy + 1);
        return (a + (b - a) * u) * (1 - v) + (c + (d - c) * u) * v;
    }

    static float Chance(int x, int y) => (Hash.Bits(x, y, 0x5EF0) >> 8) * (1f / 16777216);
}
