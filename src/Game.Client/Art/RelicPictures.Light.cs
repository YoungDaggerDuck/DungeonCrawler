// Light, for what the swords there is only one of call up (decisions 0238 and 0244; RelicPictures.cs is the hub; the owner, 30 December 2026: "the effects of the swords a tiny bit nicer looking"): soft rounds of it, a ring that runs out over the ground, the
// flash of a star, what trails behind a cut of light, and a cart of nothing else. All of it is laid over what is there, or added to it, in a few steps from strong to nothing.

using Engine.Graphics;

namespace Game.Art;

public sealed partial class RelicPictures
{
    /// <summary>How many moments a ring and a flash have.</summary>
    public const int Rings = 8, Flashes = 5;

    // How much there is of a soft thing, from its middle out.
    static readonly byte[] steps = [150, 112, 78, 48, 24];

    readonly Dictionary<(int, uint), PixelCanvas> glows = [], rings = [], flashes = [];
    readonly PixelCanvas?[] rays = new PixelCanvas?[ArcWays * ArcMoments];
    readonly Dictionary<PixelCanvas, PixelCanvas> ghosts = [];

    /// <summary>A soft round of light on the ground, so many art pixels from its middle to its rim: strong in the middle, nothing at the rim.</summary>
    public PixelCanvas Glow(int radius, Rgba tone)
    {
        if (glows.TryGetValue((radius, tone.Packed), out PixelCanvas? made)) return made;
        int high = (int)Math.Round(radius * 0.72);
        var picture = new PixelCanvas(2 * radius + 1, 2 * high + 1);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                double dx = (x - radius) / (radius + 0.5), dy = (y - high) / (high + 0.5), far = Math.Sqrt(dx * dx + dy * dy);
                if (far < 1) picture.SetPixel(x, y, tone.WithAlpha(steps[Math.Min(steps.Length - 1, (int)(far * steps.Length))]));
            }
        return glows[(radius, tone.Packed)] = picture;
    }

    /// <summary>A ring that runs out over the ground from where something came down, at one of its moments: a bright line, soft inside it, thinner and fainter the farther out it is.</summary>
    public PixelCanvas Ring(int moment, Rgba edge, Rgba inside)
    {
        int key = moment;
        if (rings.TryGetValue((key, edge.Packed), out PixelCanvas? made)) return made;
        const int Half = 30, High = 22;
        var picture = new PixelCanvas(2 * Half + 1, 2 * High + 1);
        double t = (moment + 0.5) / Rings, ring = 6 + 17 * Math.Pow(t, 0.6), left = Math.Pow(1 - t, 1.5);
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                double dx = x - Half, dy = (y - High) / 0.72, in_ = ring - Math.Sqrt(dx * dx + dy * dy);
                if (in_ < 0 || in_ > 9) continue;
                double broad = 0.8 + 1.8 * left;
                picture.SetPixel(x, y, in_ < broad ? edge.WithAlpha((byte)(30 + 225 * left)) : inside.WithAlpha((byte)(steps[Math.Min(4, (int)((in_ - broad) / 2.0))] * left)));
            }
        return rings[(key, edge.Packed)] = picture;
    }

    /// <summary>The flash of a star, at one of its moments: four long rays and four short ones, that shoot out and grow thin.</summary>
    public PixelCanvas Flash(int moment, Rgba core, Rgba soft)
    {
        if (flashes.TryGetValue((moment, soft.Packed), out PixelCanvas? made)) return made;
        const int Half = 24;
        var picture = new PixelCanvas(2 * Half + 1, 2 * Half + 1);
        double t = (moment + 0.5) / Flashes, far = 9 + 15 * Math.Pow(t, 0.5), thick = 3.6 * (1 - t) + 0.4;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
            {
                double dx = Math.Abs(x - Half), dy = Math.Abs(y - Half), long_ = Math.Max(dx, dy), aside = Math.Min(dx, dy), slant = Math.Abs(dx - dy) * 0.71, out_ = (dx + dy) * 0.71;
                // Along the screen's own lines, and, half as far, between them.
                double ray = Math.Max(thick * (1 - long_ / far) - aside, 0.8 * thick * (1 - out_ / (0.62 * far)) - slant);
                if (ray <= 0) continue;
                picture.SetPixel(x, y, ray > 0.45 * thick * (1 - t) + 0.3 ? core.WithAlpha((byte)(255 - 90 * t)) : soft.WithAlpha((byte)(210 - 110 * t)));
            }
        return flashes[(moment, soft.Packed)] = picture;
    }

    /// <summary>What a cut of light leaves behind it, one sees through it: as Arc has its ways and its moments, and laid on the same middle.</summary>
    public PixelCanvas Rays(int way, int moment) => rays[way * ArcMoments + moment] ??= PaintRays(way, moment);

    static PixelCanvas PaintRays(int way, int moment)
    {
        const int Side = 47;
        const double Round = 19;
        var picture = new PixelCanvas(Side, Side);
        (double sin, double cos) = Math.SinCos(way * Math.Tau / ArcWays);
        for (int y = 0; y < Side; y++)
            for (int x = 0; x < Side; x++)
            {
                double dx = x - Side / 2, dy = y - Side / 2, u = dx * cos + dy * sin + Round - 6, v = dy * cos - dx * sin, before = Round - Math.Sqrt(u * u + v * v), wide = 1 - v * v / (Round * Round * 0.92);
                if (before < 0 || u < 0 || wide <= 0) continue;
                double deep = before / ((13 - 2.5 * moment) * Math.Sqrt(wide));
                if (deep < 1) picture.SetPixel(x, y, Glare[deep < 0.5 ? 2 : 1].WithAlpha(steps[Math.Min(4, (int)(deep * 5))]));
            }
        return picture;
    }

    // From dark to light: what a thing is of that is not there.
    static readonly Rgba[] Unreal = [Rgba.Hex("#28527e"), Rgba.Hex("#3f7fb0"), Rgba.Hex("#69b4dc"), Rgba.Hex("#a8e4fa"), Rgba.Hex("#ecfcff")];

    /// <summary>A thing as it was, of cold light: what is light in it is bright, and what is dark is deep and blue.</summary>
    public PixelCanvas Ghost(PixelCanvas of)
    {
        if (ghosts.TryGetValue(of, out PixelCanvas? made)) return made;
        var picture = new PixelCanvas(of.Width, of.Height);
        double darkest = 1, lightest = 0;
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPacked(x, y) != 0) (darkest, lightest) = (Math.Min(darkest, Light(of.GetPixel(x, y))), Math.Max(lightest, Light(of.GetPixel(x, y))));
        for (int y = 0; y < of.Height; y++)
            for (int x = 0; x < of.Width; x++)
                if (of.GetPacked(x, y) != 0) picture.SetPixel(x, y, Unreal[Math.Clamp((int)((Light(of.GetPixel(x, y)) - darkest) / Math.Max(0.01, lightest - darkest) * 5.4), 0, 4)]);
        return ghosts[of] = picture;
        static double Light(Rgba c) => (0.30 * c.R + 0.59 * c.G + 0.11 * c.B) / 255;
    }
}
