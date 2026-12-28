// Paints a stretch of world to a picture on the CPU, with no window: for --overview, for looking at what
// generation made, and for tests (engine guide §3).
//
// It bakes chunks as the renderer does and then draws what stands from north to south, which is what a depth
// buffer would give: the same picture by sorting. A test compares the two.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

public static class Overview
{
    const int TS = World.TS;

    /// <summary>
    /// A picture of the tiles from (tileX, tileY), `tilesWide` by `tilesHigh`, one art pixel to a pixel.
    /// It is TopRise taller than the tiles, so that the tops of the northmost walls fit.
    /// </summary>
    public static PixelCanvas Paint(World world, ArtLibrary art, int tileX, int tileY, int tilesWide, int tilesHigh, double clock = 0, ReadOnlySpan<Mover> movers = default)
    {
        var picture = new PixelCanvas(tilesWide * TS, tilesHigh * TS + Look.TopRise);
        picture.Fill(Palette.Ink);
        int originX = tileX * TS, originY = tileY * TS - Look.TopRise;

        int tx0 = tileX - WorldRenderer.SideMargin, tx1 = tileX + tilesWide - 1 + WorldRenderer.SideMargin, ty0 = tileY - WorldRenderer.NorthMargin, ty1 = tileY + tilesHigh + WorldRenderer.SouthMargin;
        int cx0 = Num.FloorDiv(tx0, Chunk.Size), cx1 = Num.FloorDiv(tx1, Chunk.Size);
        int cy0 = Num.FloorDiv(ty0, Chunk.Size), cy1 = Num.FloorDiv(ty1, Chunk.Size);

        var chunks = new List<BakedChunk>();
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (world.GetChunk(cx, cy) == null) continue;
                var baked = new BakedChunk(cx, cy);
                ChunkBaker.Bake(world, baked);
                chunks.Add(baked);
                picture.DrawImage(baked.Ground, cx * BakedChunk.Pixels - originX, cy * BakedChunk.Pixels - originY);
            }
        }

        // The open sea (decision 0162), as it is at that moment of the clock: on the ground, under all else.
        var sea = new OpenSea(world, TerrainLooks.HomeWater);
        sea.Paint(clock, originX, originY, originX + picture.Width, originY + picture.Height, movers);
        if (sea.Any) picture.DrawImage(sea.Under, sea.Left - originX, sea.Top - originY);
        sea.Leave();

        // Moss over the floor (decision 0121), as it is just now.
        var moss = new MossCover(world);
        foreach (BakedChunk chunk in chunks)
        {
            moss.Begin(0);
            foreach ((int x, int y) in chunk.Mossy) moss.Move(x, y);
            foreach ((int x, int y) in chunk.Mossy)
            {
                if (moss.Painted == MossCover.MostAFrame) moss.Begin(0);
                if (moss.Of(x, y) is { Any: true } patch) picture.DrawImage(patch.Picture, x * TS - originX, y * TS - originY);
            }
        }

        // The petals of a Blushgrove (decision 0137) and the leaves of Amberhollow (decision 0140), as they were laid.
        PetalCover petals = new(world, Strewn.Petals), leaves = new(world, Strewn.Leaves);
        foreach (BakedChunk chunk in chunks)
            foreach ((int x, int y) in chunk.Petalled)
                if ((petals.Of(x, y) ?? leaves.Of(x, y)) is { } patch) picture.DrawImage(patch.Picture, x * TS - originX, y * TS - originY);

        foreach (BakedChunk chunk in chunks)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                if (obj.X < tx0 || obj.X > tx1 || obj.Y < ty0 || obj.Y > ty1) continue;
                Picture p = art.Object(obj.Kind, WorldRenderer.ObjectFrame(obj, clock));
                // What lies under it and the shadow the light casts from it (decision 0091), where it has them.
                int left = obj.X * TS + TS / 2 - p.OriginX - originX, top = (obj.Y + 1) * TS - p.OriginY - originY;
                if (p.Ground is { } ground) picture.DrawImage(ground, left, top);
                if (p.Cast is { } cast)
                {
                    picture.DrawImage(cast, left, top);
                    continue;
                }
                if (p.ShadowWidth <= 0) continue;
                if (p.Dappled)
                {
                    // A tree's dappled shade, where the renderer lays it (decision 0085).
                    PixelCanvas shade = art.Shade(p.ShadowWidth, p.ShadowHigh, Hash.Below(obj.X, obj.Y, 0x5AF, 3));
                    picture.DrawImage(shade, obj.X * TS + TS / 2 - shade.Width / 2 + shade.Width / 8 - originX, (obj.Y + 1) * TS - (p.OriginY - p.Height + shade.Height / 2 - 2) - originY);
                    continue;
                }
                PixelCanvas shadow = art.Shadow(p);
                picture.DrawImage(shadow, obj.X * TS + TS / 2 - shadow.Width / 2 - originX, (obj.Y + 1) * TS - (p.OriginY - p.Height + shadow.Height / 2) - originY);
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
        var standing = new List<(double BaseY, int Order, PixelCanvas Picture, int Sx, int Sy, int Sw, int Sh, int X, int Y)>();
        foreach (BakedChunk chunk in chunks)
        {
            // Each row of a chunk's walls is one piece on the row's base line, drawn TopRise up from its tiles.
            PixelCanvas walls = chunk.WallsInPlainLight();
            for (int row = 0; row < Chunk.Size; row++)
            {
                int ty = chunk.Cy * Chunk.Size + row;
                if ((chunk.WallRows & (1 << row)) == 0 || ty < ty0 || ty > ty1) continue;
                standing.Add(((ty + 1) * TS, standing.Count, walls, 0, row * TerrainPainter.BlockHeight, BakedChunk.Pixels, TerrainPainter.BlockHeight,
                    chunk.Cx * BakedChunk.Pixels - originX, ty * TS - Look.TopRise - originY));
            }
        }
        foreach (BakedChunk chunk in chunks)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                if (obj.X < tx0 || obj.X > tx1 || obj.Y < ty0 || obj.Y > ty1) continue;
                Picture p = art.Object(obj.Kind, WorldRenderer.ObjectFrame(obj, clock));
                standing.Add(((obj.Y + 1) * TS, standing.Count, p.Colour, 0, 0, p.Width, p.Height, obj.X * TS + TS / 2 - p.OriginX - originX, (obj.Y + 1) * TS - p.OriginY - originY));
            }
        }
        var ordered = new List<Mover>(movers.ToArray());
        ordered.Sort(static (a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Id.CompareTo(b.Id));
        foreach (Mover mover in ordered)
            standing.Add((mover.Y, standing.Count, mover.Picture, 0, 0, mover.Picture.Width, mover.Picture.Height,
                Num.RoundToInt(mover.X) - mover.OriginX - originX, Num.RoundToInt(mover.Y - mover.H) - mover.OriginY - originY));

        standing.Sort(static (a, b) => a.BaseY != b.BaseY ? a.BaseY.CompareTo(b.BaseY) : a.Order.CompareTo(b.Order));
        foreach (var item in standing)
            picture.DrawImage(item.Picture, item.Sx, item.Sy, item.Sw, item.Sh, item.X, item.Y, item.Sw, item.Sh);
        return picture;
    }
}
