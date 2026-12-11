// The frame's light (engine guide §5.9): one RGB value to a tile, over the view and a pad of the largest
// reach. It is two grids: Floor for open tiles and Top for the tops of walls. Both are worked out afresh each
// frame from stamps (LightStamp.cs):
//
//   Begin      clear the grids for a rectangle of tiles
//   Add        add a stamp, in its source's colour
//   Finish     cap each channel at 1, then bounce: flood from lit open tiles into darker open neighbours,
//              x 0.5 a step, for three steps, so that a shadow is dim and not black
//
// The ground takes the light as a picture, a pixel to a tile (PaintPicture). What stands takes it as a colour
// for each quad: a wall's top from its own Top, its face from the Floor south of it, anything else from the
// Floor blended at its base point. Unlit is black.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class LightField
{
    const int Bounces = 3;
    const float BounceShare = 0.5f;

    float[] floor = [], top = [], scratch = [];
    bool[] wall = [];

    /// <summary>The rectangle of tiles the field covers.</summary>
    public int X0 { get; private set; }
    public int Y0 { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    /// <summary>Clears the field over a rectangle of tiles and notes where the walls are.</summary>
    public void Begin(World world, int x0, int y0, int width, int height)
    {
        (X0, Y0, Width, Height) = (x0, y0, width, height);
        int n = width * height;
        if (wall.Length < n)
        {
            floor = new float[n * 3];
            top = new float[n * 3];
            scratch = new float[n * 3];
            wall = new bool[n];
        }
        Array.Clear(floor, 0, n * 3);
        Array.Clear(top, 0, n * 3);
        for (int j = 0; j < height; j++)
        {
            Chunk? chunk = null;
            for (int i = 0; i < width; i++)
            {
                int x = x0 + i, y = y0 + j;
                if (chunk == null || (x & (Chunk.Size - 1)) == 0) chunk = world.ChunkAt(x, y);
                wall[j * width + i] = chunk != null && chunk.Tiles(TileLayer.Wall)[Chunk.Index(x & (Chunk.Size - 1), y & (Chunk.Size - 1))] != Tiles.None;
            }
        }
    }

    /// <summary>Adds one source's stamp, in its colour times a strength.</summary>
    public void Add(LightStamp stamp, Rgba colour, double strength)
    {
        float r = (float)(colour.R / 255.0 * strength), g = (float)(colour.G / 255.0 * strength), b = (float)(colour.B / 255.0 * strength);
        int i0 = Math.Max(0, stamp.X0 - X0), i1 = Math.Min(Width, stamp.X0 + stamp.Size - X0);
        int j0 = Math.Max(0, stamp.Y0 - Y0), j1 = Math.Min(Height, stamp.Y0 + stamp.Size - Y0);
        for (int j = j0; j < j1; j++)
        {
            for (int i = i0; i < i1; i++)
            {
                float f = stamp.Share[(j + Y0 - stamp.Y0) * stamp.Size + (i + X0 - stamp.X0)];
                if (f <= 0) continue;
                int at = j * Width + i;
                float[] grid = wall[at] ? top : floor;
                grid[at * 3] += r * f;
                grid[at * 3 + 1] += g * f;
                grid[at * 3 + 2] += b * f;
            }
        }
    }

    /// <summary>Caps the light and lets it bounce into the shadows.</summary>
    public void Finish()
    {
        int n = Width * Height * 3;
        for (int i = 0; i < n; i++)
        {
            if (floor[i] > 1) floor[i] = 1;
            if (top[i] > 1) top[i] = 1;
        }

        for (int bounce = 0; bounce < Bounces; bounce++)
        {
            Array.Copy(floor, scratch, n);
            for (int j = 0; j < Height; j++)
            {
                for (int i = 0; i < Width; i++)
                {
                    int at = j * Width + i;
                    if (wall[at]) continue;
                    for (int c = 0; c < 3; c++)
                    {
                        float best = 0;
                        if (i > 0 && !wall[at - 1]) best = Math.Max(best, scratch[(at - 1) * 3 + c]);
                        if (i < Width - 1 && !wall[at + 1]) best = Math.Max(best, scratch[(at + 1) * 3 + c]);
                        if (j > 0 && !wall[at - Width]) best = Math.Max(best, scratch[(at - Width) * 3 + c]);
                        if (j < Height - 1 && !wall[at + Width]) best = Math.Max(best, scratch[(at + Width) * 3 + c]);
                        best *= BounceShare;
                        if (best > floor[at * 3 + c]) floor[at * 3 + c] = best;
                    }
                }
            }
        }
    }

    bool Inside(int x, int y) => x >= X0 && x < X0 + Width && y >= Y0 && y < Y0 + Height;

    /// <summary>The light on the floor of a tile, as numbers from 0 to 1. Outside the field it is dark.</summary>
    public (float R, float G, float B) FloorOf(int x, int y)
    {
        if (!Inside(x, y)) return (0, 0, 0);
        int at = ((y - Y0) * Width + x - X0) * 3;
        return (floor[at], floor[at + 1], floor[at + 2]);
    }

    /// <summary>The light on the top of a wall, as a colour to tint it with.</summary>
    public Rgba TopOf(int x, int y)
    {
        if (!Inside(x, y)) return Rgba.Black;
        int at = ((y - Y0) * Width + x - X0) * 3;
        return Colour(top[at], top[at + 1], top[at + 2]);
    }

    /// <summary>The light on the floor of a tile, as a colour to tint with: a wall's face takes the floor south of it.</summary>
    public Rgba FloorColour(int x, int y)
    {
        (float r, float g, float b) = FloorOf(x, y);
        return Colour(r, g, b);
    }

    /// <summary>
    /// The light on the floor at a point given in tiles, blended between the middles of the four tiles
    /// round it: what something that stands there is tinted with. Walls count as their open neighbours' mean,
    /// as they do in the ground's picture, so the two agree.
    /// </summary>
    public Rgba FloorAt(double tileX, double tileY)
    {
        double fx = tileX - 0.5, fy = tileY - 0.5;
        int x = Num.FloorToInt(fx), y = Num.FloorToInt(fy);
        double tx = fx - x, ty = fy - y;
        (float r00, float g00, float b00) = Ground(x, y);
        (float r10, float g10, float b10) = Ground(x + 1, y);
        (float r01, float g01, float b01) = Ground(x, y + 1);
        (float r11, float g11, float b11) = Ground(x + 1, y + 1);
        double w00 = (1 - tx) * (1 - ty), w10 = tx * (1 - ty), w01 = (1 - tx) * ty, w11 = tx * ty;
        return Colour((float)(r00 * w00 + r10 * w10 + r01 * w01 + r11 * w11),
            (float)(g00 * w00 + g10 * w10 + g01 * w01 + g11 * w11),
            (float)(b00 * w00 + b10 * w10 + b01 * w01 + b11 * w11));
    }

    // What the ground's light picture holds for a tile: its floor light, or for a wall the mean of the open
    // tiles beside it, so that a lit wall top does not shine onto shadowed floor.
    (float R, float G, float B) Ground(int x, int y)
    {
        if (!Inside(x, y)) return (0, 0, 0);
        int i = x - X0, j = y - Y0, at = j * Width + i;
        if (!wall[at]) return (floor[at * 3], floor[at * 3 + 1], floor[at * 3 + 2]);
        float r = 0, g = 0, b = 0;
        int open = 0;
        Take(i - 1, j);
        Take(i + 1, j);
        Take(i, j - 1);
        Take(i, j + 1);
        return open == 0 ? (0, 0, 0) : (r / open, g / open, b / open);

        void Take(int ni, int nj)
        {
            if (ni < 0 || nj < 0 || ni >= Width || nj >= Height) return;
            int n = nj * Width + ni;
            if (wall[n]) return;
            r += floor[n * 3];
            g += floor[n * 3 + 1];
            b += floor[n * 3 + 2];
            open++;
        }
    }

    /// <summary>Paints the ground's light into a picture, a pixel to a tile. The picture must be Width by Height.</summary>
    public void PaintPicture(PixelCanvas picture)
    {
        Span<uint> pixels = picture.Edit();
        for (int j = 0; j < Height; j++)
        {
            for (int i = 0; i < Width; i++)
            {
                (float r, float g, float b) = Ground(X0 + i, Y0 + j);
                pixels[j * picture.Width + i] = Colour(r, g, b).Packed;
            }
        }
    }

    static Rgba Colour(float r, float g, float b) =>
        new((byte)(Math.Min(1f, r) * 255f + 0.5f), (byte)(Math.Min(1f, g) * 255f + 0.5f), (byte)(Math.Min(1f, b) * 255f + 0.5f));
}
