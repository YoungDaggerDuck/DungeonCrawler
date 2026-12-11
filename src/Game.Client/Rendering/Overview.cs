// Paints a stretch of world to a picture on the CPU, with no window: for --overview, for looking at what
// generation made, and for tests (engine guide §3).
//
// It bakes chunks as the renderer does and then draws what stands from north to south, which is what a depth
// buffer would give: the same picture by sorting. A test compares the two.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Worlds;

namespace Game.Rendering;

public static class Overview
{
    const int TS = World.TS;

    /// <summary>
    /// A picture of the tiles from (tileX, tileY), `tilesWide` by `tilesHigh`, one art pixel to a pixel.
    /// It is WallH taller than the tiles, so that the tops of the northmost walls fit.
    /// </summary>
    public static PixelCanvas Paint(World world, ArtLibrary art, int tileX, int tileY, int tilesWide, int tilesHigh, double clock = 0, ReadOnlySpan<Mover> movers = default)
    {
        var picture = new PixelCanvas(tilesWide * TS, tilesHigh * TS + Look.WallH);
        picture.Fill(Palette.Ink);
        int originX = tileX * TS, originY = tileY * TS - Look.WallH;

        int tx0 = tileX - 1, tx1 = tileX + tilesWide, ty0 = tileY - WorldRenderer.NorthMargin, ty1 = tileY + tilesHigh + WorldRenderer.SouthMargin;
        int cx0 = Num.FloorDiv(tx0, Chunk.Size), cx1 = Num.FloorDiv(tx1, Chunk.Size);
        int cy0 = Num.FloorDiv(ty0, Chunk.Size), cy1 = Num.FloorDiv(ty1, Chunk.Size);

        var chunks = new List<BakedChunk>();
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (world.GetChunk(cx, cy) == null) continue;
                var baked = new BakedChunk(cx, cy);
                ChunkBaker.Bake(world, art, baked);
                chunks.Add(baked);
                picture.DrawImage(baked.Ground, cx * BakedChunk.Pixels - originX, cy * BakedChunk.Pixels - originY);
            }
        }

        foreach (Mover mover in movers)
        {
            if (mover.ShadowWidth <= 0) continue;
            PixelCanvas shadow = art.Shadow(mover.ShadowWidth);
            picture.DrawImage(shadow, Num.RoundToInt(mover.X) - originX - shadow.Width / 2, Num.RoundToInt(mover.Y) - originY - shadow.Height / 2);
        }

        // What stands, gathered in the renderer's set order of kinds and then sorted by base line. The sort
        // keeps the gathered order within a base line, so a tie goes to the later kind, as it does on the GPU.
        var standing = new List<(double BaseY, int Order, PixelCanvas Picture, int Sy, int Sh, int X, int Y)>();
        foreach (BakedChunk chunk in chunks)
        {
            foreach (StandingTile wall in chunk.Walls)
            {
                if (wall.X < tx0 || wall.X > tx1 || wall.Y < ty0 || wall.Y > ty1) continue;
                int x = wall.X * TS - originX, top = wall.Y * TS - Look.WallH - originY;
                standing.Add(((wall.Y + 1) * TS, standing.Count, wall.Wall!, 0, TS, x, top));
                if (wall.HasFace) standing.Add(((wall.Y + 1) * TS, standing.Count, wall.Wall!, TS, Look.WallH, x, top + TS));
            }
        }
        foreach (BakedChunk chunk in chunks)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                if (obj.X < tx0 || obj.X > tx1 || obj.Y < ty0 || obj.Y > ty1) continue;
                Picture p = art.Object(obj.Kind, WorldRenderer.ObjectFrame(obj.Kind, obj.X, obj.Y, clock));
                standing.Add(((obj.Y + 1) * TS, standing.Count, p.Colour, 0, p.Height, obj.X * TS + TS / 2 - p.OriginX - originX, (obj.Y + 1) * TS - p.OriginY - originY));
            }
        }
        var ordered = new List<Mover>(movers.ToArray());
        ordered.Sort(static (a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Id.CompareTo(b.Id));
        foreach (Mover mover in ordered)
            standing.Add((mover.Y, standing.Count, mover.Picture, 0, mover.Picture.Height,
                Num.RoundToInt(mover.X) - mover.OriginX - originX, Num.RoundToInt(mover.Y - mover.H) - mover.OriginY - originY));

        standing.Sort(static (a, b) => a.BaseY != b.BaseY ? a.BaseY.CompareTo(b.BaseY) : a.Order.CompareTo(b.Order));
        foreach (var item in standing)
            picture.DrawImage(item.Picture, 0, item.Sy, item.Picture.Width, item.Sh, item.X, item.Y, item.Picture.Width, item.Sh);
        return picture;
    }
}
