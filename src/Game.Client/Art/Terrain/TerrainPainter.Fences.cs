// The shadows of fences on the ground (decision 0110): painted into the ground's picture and not cast by each fence for
// itself, since the shadows of a run lie over each other and would show darker where they do. The light is at the upper left,
// so each part of a fence throws its shadow to the right by CastAcross and down by CastDown for each pixel of its height, as
// all that stands does (ObjectArt.Cast.cs). A pixel of ground is in shadow or not; the ground's own picture shows through.
//
// It asks the fences of the tile itself and of the tiles west, north and north-west of it, each of which reads the tiles
// beside it, so it depends on tiles two away and no further (Reads).

using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // A block of space a fence fills on its tile: from x0 to x1 and y0 to y1 of the ground, z0 to z1 up.
    readonly record struct Bulk(int X0, int X1, int Y0, int Y1, int Z0, int Z1);

    static readonly bool[] joins = [.. Tiles.All.Select(k => k.Joins)];

    static void FenceShadows(World world, PixelCanvas into, int originTx, int originTy, int tx0, int ty0, int tx1, int ty1)
    {
        Span<uint> pixels = into.Edit();
        Span<bool> dark = stackalloc bool[TS * TS];
        for (int ty = ty0; ty <= ty1; ty++)
        {
            for (int tx = tx0; tx <= tx1; tx++)
            {
                if (world.IsWall(tx, ty)) continue;
                bool any = false;
                for (int oy = -1; oy <= 0; oy++)
                {
                    for (int ox = -1; ox <= 0; ox++)
                    {
                        ushort kind = world.GetTile(TileLayer.Object, tx + ox, ty + oy);
                        if (!joins[kind] || world.IsWall(tx + ox, ty + oy)) continue;
                        if (!any) dark.Clear();
                        any = true;
                        Throw(kind, FenceShape.Sides(world, kind, tx + ox, ty + oy), ox * TS, oy * TS, dark);
                    }
                }
                if (!any) continue;
                for (int y = 0; y < TS; y++)
                    for (int x = 0; x < TS; x++)
                    {
                        if (!dark[y * TS + x]) continue;
                        int p = ((ty - originTy) * TS + y) * into.Width + (tx - originTx) * TS + x;
                        pixels[p] = Pack(InShade(Rgba.Unpack(pixels[p])));
                    }
            }
        }
    }

    /// <summary>A colour of the ground in a thing's shadow: grass leans to green in it, wood and stone and sand to violet.</summary>
    static Rgba InShade(Rgba c) => c.G * 100 >= c.R * 98 ? c.Scaled(160, 174, 164) : c.Scaled(166, 148, 166);

    // The shadow of a fence whose tile's corner lies at (x, y) of this one, into this one's pixels.
    static void Throw(ushort kind, FenceShape shape, int x, int y, Span<bool> dark)
    {
        if (kind == Tiles.Palisade)
        {
            // Three logs to a tile, side by side, closed to the ground and up to their points.
            Throw(new Bulk(5, 11, 5, 11, 0, 19), x, y, dark);
            if (shape.West) Throw(new Bulk(0, 8, 6, 11, 0, 16), x, y, dark);
            if (shape.East) Throw(new Bulk(8, TS, 6, 11, 0, 16), x, y, dark);
            if (shape.North) Throw(new Bulk(5, 11, 0, 8, 0, 16), x, y, dark);
            if (shape.South) Throw(new Bulk(5, 11, 8, TS, 0, 16), x, y, dark);
            return;
        }
        // A picket and a wattle are closed to the ground; the ranch's boards let the light through between them.
        bool open = kind is Tiles.Fence or Tiles.IronFence;
        int high = open ? 12 : 10;
        if (!shape.Bare) Throw(new Bulk(5, 11, 7, 13, 0, high + 2), x, y, dark);
        void Run(int x0, int x1, int y0, int y1, Span<bool> d)
        {
            if (!open) Throw(new Bulk(x0, x1, y0, y1, 0, high), x, y, d);
            else
            {
                Throw(new Bulk(x0, x1, y0, y1, 0, 3), x, y, d);
                Throw(new Bulk(x0, x1, y0, y1, 9, high), x, y, d);
            }
        }
        if (shape.West) Run(0, 8, 10, 13, dark);
        if (shape.East) Run(8, TS, 10, 13, dark);
        if (shape.North) Run(6, 10, 0, 10, dark);
        if (shape.South) Run(6, 10, 10, TS, dark);
    }

    static void Throw(Bulk b, int x, int y, Span<bool> dark)
    {
        for (int z = b.Z0; z < b.Z1; z++)
        {
            int dx = x + (int)Math.Round((z + 1) * ObjectArt.CastAcross), dy = y + (int)Math.Round((z + 1) * ObjectArt.CastDown);
            for (int v = Math.Max(0, b.Y0 + dy); v < Math.Min(TS, b.Y1 + dy); v++)
                for (int u = Math.Max(0, b.X0 + dx); u < Math.Min(TS, b.X1 + dx); u++) dark[v * TS + u] = true;
        }
    }
}
