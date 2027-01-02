// Where something that stands in water meets it, told by its own picture (decision 0167): the round it covers of the water, pixel by pixel. Everything is seen from high up, its height straight up the screen (docs/art/view.md), so the lowest
// pixel of each column of a picture is where the thing goes into the water in front, true to the pixel; and where it does so behind is hidden by the thing itself, lower down than its upper edge. How far back that lies is told from how
// broad the thing is, as a round body that stands on its foot is about three quarters as deep as it is broad; and never farther than it hides, or that would be seen.
//
// So whatever is ever drawn standing in water has its waterline of itself, with nothing said about it anywhere: a rock, a wall, a post, a hull. (Set beside the solids the coast's rocks were made from, what is told covers nine tenths of what
// is true in most of them, and its front is true in all.) The sea breaks along it: Rendering/Sea/SeaChunk.Rocks.cs.

using Engine.Graphics;

namespace Game.Art;

public sealed class Waterline
{
    // How deep a thing stands, by how broad it is.
    const double Deep = 0.78;

    readonly bool[] under;

    /// <summary>The box it lies in: its corner from the picture's foot (its origin), and its size, in pixels.</summary>
    public int Left { get; }
    public int Top { get; }
    public int Wide { get; }
    public int High { get; }

    Waterline(int left, int top, int wide, int high, bool[] under) => (Left, Top, Wide, High, this.under) = (left, top, wide, high, under);

    /// <summary>True for a pixel of the water that the thing covers with its foot: so many across and down from its picture's foot.</summary>
    public bool Covers(int x, int y) => x >= Left && y >= Top && x < Left + Wide && y < Top + High && under[(y - Top) * Wide + x - Left];

    /// <summary>The waterline of something round, by half its breadth and half its depth, its middle at its foot: somebody who wades.</summary>
    public static Waterline Round(int across, int down)
    {
        int wide = 2 * across + 1, high = 2 * down + 1;
        var under = new bool[wide * high];
        for (int y = -down; y <= down; y++)
            for (int x = -across; x <= across; x++) under[(y + down) * wide + x + across] = x * x * down * down + y * y * across * across <= across * across * down * down + across * down;
        return new Waterline(-across, -down, wide, high, under);
    }

    /// <summary>The waterline of a picture whose foot (the middle of its tile's south edge) is at a pixel of it. For what leans, or is broad only higher up, how many rows of it up from its lowest may meet the water (Picture.Wades).</summary>
    public static Waterline Of(PixelCanvas picture, int footX, int footY, int within = int.MaxValue)
    {
        int w = picture.Width, h = picture.Height, first = w, last = -1;
        ReadOnlySpan<uint> pixels = picture.Pixels;
        var low = new int[w];
        var high = new int[w];
        for (int x = 0; x < w; x++)
        {
            (low[x], high[x]) = (-1, h);
            for (int y = 0; y < h; y++)
                if (pixels[y * w + x] >> 24 >= 200) (low[x], high[x]) = (y, Math.Min(high[x], y));
        }
        int lowest = 0;
        foreach (int y in low) lowest = Math.Max(lowest, y);
        for (int x = 0; x < w; x++)
        {
            if (low[x] >= 0 && lowest - low[x] >= within) low[x] = -1;
            if (low[x] >= 0) (first, last) = (Math.Min(first, x), x);
        }
        if (last < 0) return new Waterline(0, 0, 0, 0, []);
        var back = new int[w];
        int top = h, bottom = 0;
        double half = (last - first + 1) / 2.0, middle = (first + last) / 2.0;
        for (int x = first; x <= last; x++)
        {
            if (low[x] < 0) continue;
            double u = (x - middle) / half;
            int deep = (int)Math.Round(Math.Min(2 * Deep * half * Math.Sqrt(Math.Max(0, 1 - 0.98 * u * u)), low[x] - high[x] + 1));
            back[x] = low[x] - Math.Max(deep, 1) + 1;
            (top, bottom) = (Math.Min(top, back[x]), Math.Max(bottom, low[x]));
        }
        int wide = last - first + 1, tall = bottom - top + 1;
        var under = new bool[wide * tall];
        for (int x = first; x <= last; x++)
            for (int y = back[x]; low[x] >= 0 && y <= low[x]; y++) under[(y - top) * wide + x - first] = true;
        // (The pixel at the foot's own row lies just below the foot: the south edge of its tile is between two rows.)
        return new Waterline(first - footX, top - footY, wide, tall, under);
    }
}
