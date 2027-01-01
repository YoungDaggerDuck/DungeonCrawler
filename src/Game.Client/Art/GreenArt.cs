// What the living plants let go of (decision 0266): the spores a stoolie puffs out, a round of them at several sizes; a pool of sour sap, flat on the ground, with bubbles that come up in it; the ball a pitcher spits; a thorn, turned any way; and the vine a snapper's head is on, a bead of it at a time. All of it by hand or by rule, in a few flat tones, hard-edged; the light comes from the upper left.

using Engine;
using Engine.Graphics;

namespace Game.Art;

public sealed class GreenArt
{
    /// <summary>The largest puff, the largest pool, in art pixels from the middle; how many looks a puff has, and how many pictures a pool and a ball.</summary>
    public const int LargestPuff = 6, LargestPool = 25, PuffLooks = 3, PoolFrames = 4, OrbFrames = 4;

    static readonly Rgba[] spores = [Rgba.Hex("#a8763c"), Rgba.Hex("#cc9c58"), Rgba.Hex("#e8c684"), Rgba.Hex("#fbe8b8")];
    // (Violet, as the owner asked, 1 January 2027: "Purple acid blobs from acid shooter plant".)
    static readonly Rgba[] sap = [Rgba.Hex("#4c1f86"), Rgba.Hex("#7430b8"), Rgba.Hex("#a24ee2"), Rgba.Hex("#cd8cfa"), Rgba.Hex("#f8e4ff")];
    static readonly Rgba[] vine = [Rgba.Hex("#1f4638"), Rgba.Hex("#40803e"), Rgba.Hex("#68a84a"), Rgba.Hex("#9ccc5c")];
    static readonly Rgba[] thorn = [Rgba.Hex("#a8804c"), Rgba.Hex("#e4d49c"), Rgba.Hex("#fffbe0")];

    readonly PixelCanvas[,] puffs = new PixelCanvas[PuffLooks, LargestPuff + 1];
    readonly PixelCanvas?[,] pools = new PixelCanvas?[LargestPool + 1, PoolFrames];
    readonly Picture[] orbs = new Picture[OrbFrames];
    readonly PixelCanvas[] thorns = new PixelCanvas[ToolArt.Ways];

    public GreenArt()
    {
        for (int look = 0; look < PuffLooks; look++)
            for (int size = 0; size <= LargestPuff; size++) puffs[look, size] = PaintPuff(size, look);
        for (int k = 0; k < OrbFrames; k++) orbs[k] = PaintOrb(k);
        PixelCanvas plain = Sprites.Sprite(["...c...", "...c...", "..bcb..", "..bcb..", "..bcb..", "..aba..", "..aba..", "...a..."], new Pal { { 'a', "#a8804c" }, { 'b', "#e4d49c" }, { 'c', "#fffbe0" } });
        for (int way = 0; way < ToolArt.Ways; way++) thorns[way] = ToolArt.Round(plain, 3.5, 4.5, ToolArt.UpPoints, way, 15);
        Vine = PaintBead();
        VineLeaf = [PaintLeaf(false), PaintLeaf(true)];
    }

    /// <summary>A round of spores, by its size and which of its looks.</summary>
    public PixelCanvas Puff(int size, int look) => puffs[look % PuffLooks, Math.Clamp(size, 0, LargestPuff)];

    /// <summary>A pool, so far from its middle to its edge, at a moment of its bubbling.</summary>
    public PixelCanvas Pool(double radius, int frame) => pools[Math.Clamp((int)Math.Round(radius), 2, LargestPool), frame % PoolFrames] ??= PaintPool(Math.Clamp((int)Math.Round(radius), 2, LargestPool), frame % PoolFrames);

    /// <summary>A ball of sap in the air.</summary>
    public Picture Orb(int frame) => orbs[frame % OrbFrames];

    /// <summary>A thorn that flies a way, one of ToolArt.Ways.</summary>
    public PixelCanvas Thorn(int way) => thorns[way];

    /// <summary>A bead of a vine, and a leaf on it, to the left or to the right.</summary>
    public PixelCanvas Vine { get; }
    public PixelCanvas[] VineLeaf { get; }

    /// <summary>Every size of a pool, so that none is made in the frame that first wants it.</summary>
    public void MakeReady()
    {
        for (int r = 2; r <= LargestPool; r++)
            for (int k = 0; k < PoolFrames; k++) Pool(r, k);
    }

    static PixelCanvas PaintPuff(int size, int look)
    {
        var picture = new PixelCanvas(2 * LargestPuff + 3, 2 * LargestPuff + 3);
        int middle = LargestPuff + 1;
        for (int y = -size - 1; y <= size + 1; y++)
            for (int x = -size - 1; x <= size + 1; x++)
            {
                // A round whose edge goes in and out a little, never the same way in two of them.
                double turn = Math.Atan2(y, x), edge = size + 0.35 + 0.55 * Math.Sin(turn * 3 + look * 2.1 + size) * (size > 2 ? 1 : 0.4), far = Math.Sqrt(x * x + y * y);
                if (far > edge) continue;
                double lit = (-x * 0.6 - y * 0.8) / Math.Max(1, size);
                picture.SetPixel(middle + x, middle + y, spores[lit > 0.45 ? 3 : lit > -0.05 ? 2 : lit > -0.55 ? 1 : 0]);
            }
        return picture;
    }

    // Where a pool has run to: a few rounds that flow together, and two drops beside them, in shares of its breadth.
    static readonly (double X, double Y, double R)[] lobes = [(-0.06, 0.02, 0.66), (-0.48, 0.14, 0.42), (0.46, -0.10, 0.44), (0.16, 0.34, 0.44), (-0.20, -0.34, 0.40), (-0.92, -0.30, 0.10), (0.90, 0.40, 0.12), (0.62, 0.44, 0.07)];
    static readonly Rgba[] pool = [Rgba.Hex("#33184f"), Rgba.Hex("#56287f"), Rgba.Hex("#7a3cab"), Rgba.Hex("#a064d0"), Rgba.Hex("#ecc8ff")];

    // A pool, flat: its near edge a tone darker and its far edge lit, lighter and darker streaks where it runs together, a gleam, and rings where a bubble has just come up.
    static PixelCanvas PaintPool(int radius, int frame)
    {
        int high = (int)Math.Ceiling(radius * 0.84);
        var picture = new PixelCanvas(2 * radius + 3, 2 * high + 3);
        bool In(double x, double y)
        {
            foreach ((double cx, double cy, double r) in lobes)
            {
                double dx = x / radius - cx, dy = y / (0.8 * radius) - cy;
                if (dx * dx + dy * dy <= r * r) return true;
            }
            return false;
        }
        for (int y = -high - 1; y <= high + 1; y++)
            for (int x = -radius - 1; x <= radius + 1; x++)
            {
                if (!In(x, y)) continue;
                double streak = Math.Sin(x * 0.55 + 2.6 * Math.Sin(y * 0.42 + 0.7)) + 0.6 * Math.Sin(y * 0.8 - x * 0.21 + 2);
                int tone = !In(x, y + 1) ? 0 : !In(x + 1, y + 1) || !In(x, y + 2) ? 1 : !In(x, y - 1) || !In(x - 1, y - 1) ? 3 : streak > 0.95 ? 3 : streak < -0.85 ? 1 : 2;
                if (radius > 6 && Inside(x + radius * 0.34, y + high * 0.30, radius * 0.17, high * 0.09)) tone = 4;
                picture.SetPixel(radius + 1 + x, high + 1 + y, pool[tone]);
            }
        if (radius < 8) return picture;
        // Three bubbles, each at a moment of its own: a dot, a ring, a wider one, nothing.
        ReadOnlySpan<(double X, double Y)> at = [(0.38, -0.20), (-0.10, 0.42), (0.52, 0.26)];
        for (int k = 0; k < at.Length; k++)
        {
            int bx = radius + 1 + (int)Math.Round(at[k].X * radius), by = high + 1 + (int)Math.Round(at[k].Y * high), moment = (frame + k * 3) % PoolFrames;
            if (moment == 0) picture.SetPixel(bx, by, pool[4]);
            else if (moment is 1 or 2)
                foreach ((int dx, int dy) in moment == 1 ? new[] { (0, -1), (-1, 0), (1, 0), (0, 1) } : [(-1, -1), (0, -2), (1, -1), (-2, 0), (2, 0), (-1, 1), (1, 1)])
                    if (picture.GetPixel(bx + dx, by + dy).A != 0) picture.SetPixel(bx + dx, by + dy, pool[dy < 0 ? 4 : 1]);
        }
        return picture;
    }

    static bool Inside(double x, double y, double across, double down) => x * x / (across * across) + y * y / (down * down) <= 1;

    // A ball of it, never quite round, with a gleam.
    static Picture PaintOrb(int frame)
    {
        (double across, double down) = frame switch { 0 => (4.4, 4.4), 1 => (4.9, 3.9), 2 => (4.4, 4.5), _ => (3.9, 4.9) };
        PixelCanvas colour = new(13, 13), glow = new(13, 13);
        for (int y = -5; y <= 5; y++)
            for (int x = -5; x <= 5; x++)
            {
                if (!Inside(x, y, across + 0.2, down + 0.2)) continue;
                double lit = -0.55 * x / across - 0.75 * y / down;
                Rgba tone = sap[lit > 0.62 ? 4 : lit > 0.12 ? 3 : lit > -0.45 ? 2 : 1];
                colour.SetPixel(6 + x, 6 + y, tone);
                if (lit > 0.12) glow.SetPixel(6 + x, 6 + y, tone);
            }
        return new Picture(colour, 6, 6, glow);
    }

    static PixelCanvas PaintBead()
    {
        var bead = new PixelCanvas(4, 4);
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 4; x++)
                if (!((x is 0 or 3) && (y is 0 or 3))) bead.SetPixel(x, y, vine[x + y <= 2 ? 3 : x + y == 3 ? 2 : x + y == 4 ? 1 : 0]);
        return bead;
    }

    static PixelCanvas PaintLeaf(bool right)
    {
        PixelCanvas leaf = Sprites.Sprite([".cc...", "dccb..", ".cbbba", "..aa.."], new Pal { { 'a', "#28583c" }, { 'b', "#68a84a" }, { 'c', "#9ccc5c" }, { 'd', "#ccec84" } });
        return right ? Sprites.Mirrored(leaf) : leaf;
    }
}
