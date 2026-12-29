// The GPU's copies of pictures (engine guide §5.4). A PixelCanvas is uploaded the first time it is drawn, and
// again whenever its Version has moved on. Pictures up to 256 x 256 are packed onto atlas pages, shelf by
// shelf, each with a border of one pixel copied from its own edge; larger ones get a texture of their own.
// When the pages are full they start over, and each picture is packed again as it is next drawn.
//
// So the game never builds an atlas by hand: it draws small pictures, and a screenful changes texture seldom.
// Renderer2D owns two of these: one for pictures (4 pages of 2,048) and one for glyphs (1 page of 1,024).

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Engine.Graphics;

public sealed class GpuImages : IDisposable
{
    /// <summary>The largest side a picture may have and still be packed onto a page.</summary>
    public const int LargestPacked = 256;

    internal sealed class Slot
    {
        public required GpuImages Owner;
        public required Texture2D Texture;
        public int X, Y;          // the picture's top-left on the texture
        public int Generation;    // which filling of the pages it belongs to; 0 for a texture of its own
        public int Version = -1;  // the picture's Version when last uploaded
        public int BatchSerial = -1;
    }

    sealed class Page(Texture2D texture)
    {
        public readonly Texture2D Texture = texture;
        public readonly List<(int Y, int Height, int X)> Shelves = [];
        public int NextY;
    }

    readonly Renderer2D renderer;
    readonly int pageSize, maxPages;
    readonly List<Page> pages = [];
    readonly uint[] scratch = new uint[(LargestPacked + 2) * (LargestPacked + 2)];
    int generation = 1;

    /// <summary>How many uploads there have been since the renderer's Begin.</summary>
    public int Uploads { get; internal set; }

    /// <summary>How many times the pages have filled and started over.</summary>
    public int Restarts { get; private set; }

    public int PageCount => pages.Count;

    internal GpuImages(Renderer2D renderer, int pageSize, int maxPages)
    {
        this.renderer = renderer;
        this.pageSize = pageSize;
        this.maxPages = maxPages;
    }

    /// <summary>Where a picture is on the GPU, uploading it first if it is new or has changed.</summary>
    internal Slot Locate(PixelCanvas image)
    {
        if (image.GpuSlot is Slot slot && slot.Owner == this && (slot.Generation == 0 || slot.Generation == generation))
        {
            if (slot.Version != image.Version) Upload(image, slot);
            return slot;
        }
        slot = Place(image);
        image.GpuSlot = slot;
        Upload(image, slot);
        return slot;
    }

    Slot Place(PixelCanvas image)
    {
        if (image.Width > LargestPacked || image.Height > LargestPacked)
        {
            var own = new Texture2D(renderer.Device, image.Width, image.Height, false, SurfaceFormat.Color);
            return new Slot { Owner = this, Texture = own };
        }

        int w = image.Width + 2, h = image.Height + 2;
        for (int attempt = 0; attempt < 2; attempt++)
        {
            for (int p = 0; p < pages.Count; p++)
                if (TryShelf(pages[p], w, h, out int x, out int y))
                    return new Slot { Owner = this, Texture = pages[p].Texture, X = x + 1, Y = y + 1, Generation = generation };

            if (pages.Count < maxPages)
            {
                pages.Add(new Page(new Texture2D(renderer.Device, pageSize, pageSize, false, SurfaceFormat.Color)));
                continue;
            }

            StartOver();
        }
        throw new InvalidOperationException("A picture did not fit on an empty atlas page.");
    }

    /// <summary>Empties the pages, as happens of itself when they are full: each picture is packed again as it is next drawn. (A test that counts how often the texture changes begins so: what others drew before it lies in the way no more.)</summary>
    public void StartOver()
    {
        // Whatever is waiting to be drawn still points at the old places, so it is drawn first.
        renderer.Flush();
        generation++;
        Restarts++;
        foreach (Page page in pages)
        {
            page.Shelves.Clear();
            page.NextY = 0;
        }
    }

    bool TryShelf(Page page, int w, int h, out int x, out int y)
    {
        // The lowest shelf that is tall enough and has room; otherwise a new shelf.
        int best = -1;
        for (int i = 0; i < page.Shelves.Count; i++)
        {
            var shelf = page.Shelves[i];
            if (shelf.Height >= h && shelf.X + w <= pageSize && (best < 0 || shelf.Height < page.Shelves[best].Height)) best = i;
        }
        if (best >= 0)
        {
            var shelf = page.Shelves[best];
            (x, y) = (shelf.X, shelf.Y);
            page.Shelves[best] = (shelf.Y, shelf.Height, shelf.X + w);
            return true;
        }
        if (page.NextY + h <= pageSize && w <= pageSize)
        {
            (x, y) = (0, page.NextY);
            page.Shelves.Add((page.NextY, h, w));
            page.NextY += h;
            return true;
        }
        (x, y) = (0, 0);
        return false;
    }

    unsafe void Upload(PixelCanvas image, Slot slot)
    {
        // If this picture is already waiting in the current batch, that batch must see the old pixels.
        if (slot.BatchSerial == renderer.BatchSerial) renderer.Flush();

        ReadOnlySpan<uint> pixels = image.Pixels;
        int w = image.Width, h = image.Height;
        if (slot.Generation == 0)
        {
            fixed (uint* p = pixels) slot.Texture.SetDataPointerEXT(0, null, (IntPtr)p, w * h * 4);
        }
        else
        {
            // The picture with a border of one pixel copied from its own edge, so that smoothing and
            // rounding at its rim never pick up a neighbour.
            int bw = w + 2;
            for (int y = -1; y <= h; y++)
            {
                int sy = Math.Clamp(y, 0, h - 1);
                int row = (y + 1) * bw;
                scratch[row] = pixels[sy * w];
                pixels.Slice(sy * w, w).CopyTo(scratch.AsSpan(row + 1, w));
                scratch[row + w + 1] = pixels[sy * w + w - 1];
            }
            slot.Texture.SetData(0, new Rectangle(slot.X - 1, slot.Y - 1, bw, h + 2), scratch, 0, bw * (h + 2));
        }
        slot.Version = image.Version;
        Uploads++;
    }

    public void Dispose()
    {
        foreach (Page page in pages) page.Texture.Dispose();
        pages.Clear();
    }
}
