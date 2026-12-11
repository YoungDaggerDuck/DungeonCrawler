// The frame's light (engine guide §5.9): one RGB value to an open tile, over the view and a pad of the
// largest reach. It is worked out afresh each frame from stamps (LightStamp.cs):
//
//   Begin      clear the field for a rectangle of tiles
//   Add        add a stamp, in its source's colour
//   Finish     cap each channel at 1, then bounce: flood from lit open tiles into darker open neighbours,
//              x 0.5 a step, for three steps, so that a shadow is dim and not black. Then make the fine grid.
//
// The fine grid has four values to a tile, at its quarter points, and is what everything is lit from:
//   an open tile's four are its own light blended a quarter of the way towards the open tiles on that side,
//   so that between tiles light runs smoothly;
//   a wall's four are each the mean of the open tiles on that side of it, so that the rim of its top takes
//   the light of the room it borders, and light never passes through a wall from one room into the next.
//
// The ground takes the fine grid as a picture (PaintPicture), drawn smoothed over it. What stands takes it
// as a colour for each quad, blended at a point (FloorAt): a wall's face at the floor at its foot, anything
// else at its base point. So a thing is lit as the ground it stands on is. Unlit is black.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class LightField
{
    const int Bounces = 3;
    const float BounceShare = 0.5f;

    float[] floor = [], scratch = [], fine = [];
    bool[] wall = [];

    /// <summary>The rectangle of tiles the field covers.</summary>
    public int X0 { get; private set; }
    public int Y0 { get; private set; }
    public int Width { get; private set; }
    public int Height { get; private set; }

    /// <summary>The size of the fine grid, and of the picture it is painted into: two values to a tile each way.</summary>
    public int FineWidth => Width * 2;
    public int FineHeight => Height * 2;

    /// <summary>Clears the field over a rectangle of tiles and notes where the walls are.</summary>
    public void Begin(World world, int x0, int y0, int width, int height)
    {
        (X0, Y0, Width, Height) = (x0, y0, width, height);
        int n = width * height;
        if (wall.Length < n)
        {
            floor = new float[n * 3];
            scratch = new float[n * 3];
            fine = new float[n * 12];
            wall = new bool[n];
        }
        Array.Clear(floor, 0, n * 3);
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

    /// <summary>Adds one source's stamp, in its colour times a strength. Walls take none: they are lit from the floor beside them.</summary>
    public void Add(LightStamp stamp, Rgba colour, double strength)
    {
        float r = (float)(colour.R / 255.0 * strength), g = (float)(colour.G / 255.0 * strength), b = (float)(colour.B / 255.0 * strength);
        int i0 = Math.Max(0, stamp.X0 - X0), i1 = Math.Min(Width, stamp.X0 + stamp.Size - X0);
        int j0 = Math.Max(0, stamp.Y0 - Y0), j1 = Math.Min(Height, stamp.Y0 + stamp.Size - Y0);
        for (int j = j0; j < j1; j++)
        {
            for (int i = i0; i < i1; i++)
            {
                int at = j * Width + i;
                if (wall[at]) continue;
                float f = stamp.Share[(j + Y0 - stamp.Y0) * stamp.Size + (i + X0 - stamp.X0)];
                if (f <= 0) continue;
                floor[at * 3] += r * f;
                floor[at * 3 + 1] += g * f;
                floor[at * 3 + 2] += b * f;
            }
        }
    }

    /// <summary>Caps the light, lets it bounce into the shadows, and makes the fine grid.</summary>
    public void Finish()
    {
        int n = Width * Height * 3;
        for (int i = 0; i < n; i++)
            if (floor[i] > 1) floor[i] = 1;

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

        for (int j = 0; j < Height; j++)
            for (int i = 0; i < Width; i++)
                for (int q = 0; q < 4; q++)
                    Quarter(i, j, (q & 1) * 2 - 1, (q >> 1) * 2 - 1);
    }

    // One of a tile's four fine values: the one towards (sx, sy), each −1 or 1.
    void Quarter(int i, int j, int sx, int sy)
    {
        int at = j * Width + i;
        int to = ((j * 2 + (sy + 1) / 2) * FineWidth + i * 2 + (sx + 1) / 2) * 3;
        bool beside = Open(i + sx, j), above = Open(i, j + sy), corner = Open(i + sx, j + sy);
        int b = at + sx, a = at + sy * Width, c = a + sx;
        if (!wall[at])
        {
            // A quarter of the way towards each open neighbour on this side. Light does not come round a
            // corner that walls close off on both sides.
            int h = beside ? b : at, v = above ? a : at, d = corner && (beside || above) ? c : at;
            for (int k = 0; k < 3; k++)
                fine[to + k] = (9 * floor[at * 3 + k] + 3 * floor[h * 3 + k] + 3 * floor[v * 3 + k] + floor[d * 3 + k]) / 16;
            return;
        }
        // A wall: the mean of the open tiles on this side of it, or dark if there are none.
        int count = (beside ? 1 : 0) + (above ? 1 : 0) + (corner ? 1 : 0);
        for (int k = 0; k < 3; k++)
        {
            float sum = (beside ? floor[b * 3 + k] : 0) + (above ? floor[a * 3 + k] : 0) + (corner ? floor[c * 3 + k] : 0);
            fine[to + k] = count == 0 ? 0 : sum / count;
        }
    }

    bool Open(int i, int j) => i >= 0 && j >= 0 && i < Width && j < Height && !wall[j * Width + i];

    bool Inside(int x, int y) => x >= X0 && x < X0 + Width && y >= Y0 && y < Y0 + Height;

    /// <summary>The light on the floor of a tile, as numbers from 0 to 1. On a wall and outside the field it is dark.</summary>
    public (float R, float G, float B) FloorOf(int x, int y)
    {
        if (!Inside(x, y)) return (0, 0, 0);
        int at = ((y - Y0) * Width + x - X0) * 3;
        return (floor[at], floor[at + 1], floor[at + 2]);
    }

    /// <summary>The light on the floor of a tile, as a colour.</summary>
    public Rgba FloorColour(int x, int y)
    {
        (float r, float g, float b) = FloorOf(x, y);
        return Colour(r, g, b);
    }

    /// <summary>
    /// The light at a point given in tiles, blended between the four fine values round it: what something
    /// that stands there is tinted with. It is the same blend the ground's picture is drawn with, so a thing
    /// is lit as the ground under it is. Outside the field it is dark.
    /// </summary>
    public Rgba FloorAt(double tileX, double tileY)
    {
        double fx = (tileX - X0) * 2 - 0.5, fy = (tileY - Y0) * 2 - 0.5;
        if (fx < -0.5 || fy < -0.5 || fx > FineWidth - 0.5 || fy > FineHeight - 0.5) return Rgba.Black;
        int x = Num.Clamp(Num.FloorToInt(fx), 0, FineWidth - 1), y = Num.Clamp(Num.FloorToInt(fy), 0, FineHeight - 1);
        int x1 = Math.Min(x + 1, FineWidth - 1), y1 = Math.Min(y + 1, FineHeight - 1);
        double tx = Num.Clamp(fx - x, 0, 1), ty = Num.Clamp(fy - y, 0, 1);
        double w00 = (1 - tx) * (1 - ty), w10 = tx * (1 - ty), w01 = (1 - tx) * ty, w11 = tx * ty;
        int a = (y * FineWidth + x) * 3, b = (y * FineWidth + x1) * 3, c = (y1 * FineWidth + x) * 3, d = (y1 * FineWidth + x1) * 3;
        return Colour((float)(fine[a] * w00 + fine[b] * w10 + fine[c] * w01 + fine[d] * w11),
            (float)(fine[a + 1] * w00 + fine[b + 1] * w10 + fine[c + 1] * w01 + fine[d + 1] * w11),
            (float)(fine[a + 2] * w00 + fine[b + 2] * w10 + fine[c + 2] * w01 + fine[d + 2] * w11));
    }

    /// <summary>Paints the fine grid into a picture, a pixel to a value. The picture must be FineWidth by FineHeight.</summary>
    public void PaintPicture(PixelCanvas picture)
    {
        Span<uint> pixels = picture.Edit();
        int n = FineWidth * FineHeight;
        for (int i = 0; i < n; i++) pixels[i] = Colour(fine[i * 3], fine[i * 3 + 1], fine[i * 3 + 2]).Packed;
    }

    static Rgba Colour(float r, float g, float b) =>
        new((byte)(Math.Min(1f, r) * 255f + 0.5f), (byte)(Math.Min(1f, g) * 255f + 0.5f), (byte)(Math.Min(1f, b) * 255f + 0.5f));
}
