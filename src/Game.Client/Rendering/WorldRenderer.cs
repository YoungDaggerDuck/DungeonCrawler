// Draws the world: a frame is a fixed list of passes (engine guide §5.6). One WorldRenderer belongs to one
// world: it listens to the world's events and lets go of them in Dispose.
//
//     pass            depth   what
//     ground          Off     baked chunks: ground, its edges
//     on the ground   Off     the shadow of what stands
//     standing        Cut     walls, objects, movers
//
// (Light, the see-through pass, glow, halos, marks and the interface arrive with their milestones.)
//
// Nothing that stands is sorted. Each thing is one picture with a base line, the y where it meets the ground,
// and it is drawn with one depth from that line: further south is nearer, and the depth buffer keeps the
// nearer pixel. So the order of drawing is free; a tie between two things on one base line goes to the later
// drawn, and kinds are drawn in a set order so that a tie comes out the same every frame.
//
// The still world is drawn from baked chunks (BakedChunk.cs, ChunkBaker.cs), each painted once and again only
// when a tile in or near it changes. Kept up to date, it draws the same pixels as one made fresh.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class WorldRenderer : IDisposable
{
    const int TS = World.TS;

    /// <summary>What stands is drawn this many tiles past the view: tall things south of it reach up into it.</summary>
    public const int NorthMargin = 2, SouthMargin = 6;

    /// <summary>How fast a torch's flame goes through its frames, in frames a second.</summary>
    public const double FlameRate = 9;

    // One quad of the standing pass: a part of a picture, where it goes on screen, and its base line.
    struct Standing
    {
        public PixelCanvas Picture;
        public int Sx, Sy, Sw, Sh;
        public int Dx, Dy;
        public double BaseY;
    }

    readonly World world;
    readonly Renderer2D renderer;
    readonly ArtLibrary art;
    readonly Dictionary<long, BakedChunk> baked = [];
    readonly Stack<BakedChunk> spare = new();
    readonly List<Standing> standing = [];
    readonly List<BakedChunk> seen = [];
    readonly List<Mover> ordered = [];
    int frame;

    /// <summary>Chunks painted in the last frame. A still view paints none.</summary>
    public int ChunksPainted { get; private set; }

    /// <summary>Quads drawn in the standing pass of the last frame.</summary>
    public int StandingDrawn { get; private set; }

    /// <summary>How many baked chunks are kept.</summary>
    public int ChunksKept => baked.Count;

    /// <summary>For tests: draws the standing pass in an order shuffled by this, to show that the order is free.</summary>
    public Mulberry32? Shuffle { get; set; }

    public WorldRenderer(World world, Renderer2D renderer, ArtLibrary art)
    {
        this.world = world;
        this.renderer = renderer;
        this.art = art;
        world.TileChanged += OnTileChanged;
        world.ChunkAdded += OnChunkCameOrWent;
        world.ChunkRemoved += OnChunkCameOrWent;
    }

    public void Dispose()
    {
        world.TileChanged -= OnTileChanged;
        world.ChunkAdded -= OnChunkCameOrWent;
        world.ChunkRemoved -= OnChunkCameOrWent;
    }

    static long Key(int cx, int cy) => ((long)cx << 32) | (uint)cy;

    // A change makes every baked chunk within reach of it out of date.
    void OnTileChanged(TileChange change)
    {
        int cx0 = Num.FloorDiv(change.X - ChunkBaker.Reach, Chunk.Size), cx1 = Num.FloorDiv(change.X + ChunkBaker.Reach, Chunk.Size);
        int cy0 = Num.FloorDiv(change.Y - ChunkBaker.Reach, Chunk.Size), cy1 = Num.FloorDiv(change.Y + ChunkBaker.Reach, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
                if (baked.TryGetValue(Key(cx, cy), out BakedChunk? chunk)) chunk.Dirty = true;
    }

    // A chunk that comes or goes changes what its neighbours' edge tiles have beside them.
    void OnChunkCameOrWent(Chunk chunk)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (baked.TryGetValue(Key(chunk.Cx + dx, chunk.Cy + dy), out BakedChunk? near)) near.Dirty = true;
    }

    // The baked chunk at a place, painted now if it is new or out of date. Nothing where the world has no chunk.
    BakedChunk? Baked(int cx, int cy)
    {
        long key = Key(cx, cy);
        if (world.GetChunk(cx, cy) == null)
        {
            if (baked.Remove(key, out BakedChunk? gone)) spare.Push(gone);
            return null;
        }
        if (!baked.TryGetValue(key, out BakedChunk? chunk))
        {
            chunk = spare.Count > 0 ? spare.Pop() : new BakedChunk();
            chunk.MoveTo(cx, cy);
            baked[key] = chunk;
        }
        if (chunk.Dirty)
        {
            ChunkBaker.Bake(world, art, chunk);
            ChunksPainted++;
        }
        chunk.LastSeen = frame;
        return chunk;
    }

    /// <summary>
    /// Draws one frame of the world into the renderer's current canvas, which must have a depth buffer.
    /// `clock` is the time that flames and the like are drawn from; `movers` are the things that move.
    /// </summary>
    public void Draw(in View view, double clock, ReadOnlySpan<Mover> movers)
    {
        frame++;
        ChunksPainted = 0;
        int s = view.S;

        // The tiles that can show: the view, a tile either side, and the margins north and south for what stands.
        double north = view.Top - NorthMargin * TS, south = view.Bottom + SouthMargin * TS;
        int tx0 = Num.FloorToInt(view.Left / TS) - 1, tx1 = Num.FloorToInt(view.Right / TS) + 1;
        int ty0 = Num.FloorToInt(north / TS), ty1 = Num.FloorToInt(south / TS);
        int cx0 = Num.FloorDiv(tx0, Chunk.Size), cx1 = Num.FloorDiv(tx1, Chunk.Size);
        int cy0 = Num.FloorDiv(ty0, Chunk.Size), cy1 = Num.FloorDiv(ty1, Chunk.Size);

        seen.Clear();
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
                if (Baked(cx, cy) is { } chunk) seen.Add(chunk);

        // Pass 1, the ground: behind everything, all at one height, drawn in order with no depth.
        renderer.Depth = DepthMode.Off;
        renderer.Blend = BlendMode.SourceOver;
        foreach (BakedChunk chunk in seen)
            renderer.DrawImage(chunk.Ground, view.TileX(chunk.Cx * Chunk.Size), view.TileY(chunk.Cy * Chunk.Size), BakedChunk.Pixels * s, BakedChunk.Pixels * s);

        // Pass 2, on the ground: the shadow of what stands, at its place on the ground however high it is.
        foreach (Mover mover in movers)
        {
            if (mover.ShadowWidth <= 0) continue;
            PixelCanvas shadow = art.Shadow(mover.ShadowWidth);
            renderer.DrawImage(shadow, view.MoverX(mover.X) - shadow.Width * s / 2, view.MoverY(mover.Y) - shadow.Height * s / 2, shadow.Width * s, shadow.Height * s);
        }

        // Pass 4, standing: gathered kind by kind (walls, objects, then what moves), drawn in any order.
        standing.Clear();
        foreach (BakedChunk chunk in seen)
        {
            foreach (StandingTile wall in chunk.Walls)
            {
                if (wall.X < tx0 || wall.X > tx1 || wall.Y < ty0 || wall.Y > ty1) continue;
                double baseY = (wall.Y + 1) * TS;
                int dx = view.TileX(wall.X), top = view.TileY(wall.Y) - Look.WallH * s;
                standing.Add(new Standing { Picture = wall.Wall!, Sx = 0, Sy = 0, Sw = TS, Sh = TS, Dx = dx, Dy = top, BaseY = baseY });
                if (wall.HasFace)
                    standing.Add(new Standing { Picture = wall.Wall!, Sx = 0, Sy = TS, Sw = TS, Sh = Look.WallH, Dx = dx, Dy = top + TS * s, BaseY = baseY });
            }
        }
        foreach (BakedChunk chunk in seen)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                if (obj.X < tx0 || obj.X > tx1 || obj.Y < ty0 || obj.Y > ty1) continue;
                Picture picture = art.Object(obj.Kind, ObjectFrame(obj.Kind, obj.X, obj.Y, clock));
                double baseY = (obj.Y + 1) * TS;
                standing.Add(new Standing
                {
                    Picture = picture.Colour, Sw = picture.Width, Sh = picture.Height,
                    Dx = view.TileX(obj.X) + (TS / 2 - picture.OriginX) * s, Dy = view.TileY(obj.Y + 1) - picture.OriginY * s, BaseY = baseY,
                });
            }
        }
        ordered.Clear();
        foreach (Mover mover in movers) ordered.Add(mover);
        ordered.Sort(static (a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Id.CompareTo(b.Id));
        foreach (Mover mover in ordered)
        {
            standing.Add(new Standing
            {
                Picture = mover.Picture, Sw = mover.Picture.Width, Sh = mover.Picture.Height,
                Dx = view.MoverX(mover.X) - mover.OriginX * s, Dy = view.MoverY(mover.Y - mover.H) - mover.OriginY * s, BaseY = mover.Y,
            });
        }

        if (Shuffle is { } shuffle)
        {
            for (int i = standing.Count - 1; i > 0; i--)
            {
                int j = shuffle.Below(i + 1);
                (standing[i], standing[j]) = (standing[j], standing[i]);
            }
        }

        renderer.Depth = DepthMode.Cut;
        double span = south - north;
        foreach (Standing item in standing)
        {
            renderer.Z = (south - item.BaseY) / span;
            renderer.DrawImage(item.Picture, item.Sx, item.Sy, item.Sw, item.Sh, item.Dx, item.Dy, item.Sw * s, item.Sh * s);
        }
        renderer.Depth = DepthMode.Off;
        renderer.Z = 0;
        StandingDrawn = standing.Count;

        LetGo((cx1 - cx0 + 1) * (cy1 - cy0 + 1), 2 * (cx1 - cx0 + 1 + cy1 - cy0 + 1) + 4);
    }

    /// <summary>Which frame of its picture an object is in: from the clock and its place, so nothing is stored (engine guide §5.10).</summary>
    public static int ObjectFrame(ushort kind, int x, int y, double clock)
    {
        int frames = ObjectArt.Frames(kind);
        if (frames <= 1) return 0;
        return (int)((Math.Floor(clock * FlameRate) + Hash.Below(x, y, 0xF1A3, frames)) % frames);
    }

    /// <summary>
    /// With time to spare, paints one chunk that is about to come into view: just outside it, on the side
    /// the camera is moving towards first. Never more than one a call. Gives back whether one was painted.
    /// </summary>
    public bool PaintAhead(in View view, double movingX, double movingY)
    {
        int cx0 = Num.FloorDiv(Num.FloorToInt(view.Left / TS) - 1, Chunk.Size) - 1, cx1 = Num.FloorDiv(Num.FloorToInt(view.Right / TS) + 1, Chunk.Size) + 1;
        int cy0 = Num.FloorDiv(Num.FloorToInt(view.Top / TS) - NorthMargin, Chunk.Size) - 1, cy1 = Num.FloorDiv(Num.FloorToInt(view.Bottom / TS) + SouthMargin, Chunk.Size) + 1;
        double midX = (cx0 + cx1) / 2.0, midY = (cy0 + cy1) / 2.0;
        (int X, int Y)? best = null;
        double bestScore = double.NegativeInfinity;
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                bool ring = cx == cx0 || cx == cx1 || cy == cy0 || cy == cy1;
                if (!ring || world.GetChunk(cx, cy) == null) continue;
                if (baked.TryGetValue(Key(cx, cy), out BakedChunk? have) && !have.Dirty) continue;
                double score = (cx - midX) * movingX + (cy - midY) * movingY;
                if (score > bestScore) (best, bestScore) = ((cx, cy), score);
            }
        }
        if (best is not { } next) return false;
        int painted = ChunksPainted;
        Baked(next.X, next.Y);
        ChunksPainted = painted;
        return true;
    }

    // Keeps enough chunks for the view, a ring round it and 24 more. Past that, the one unseen the longest is reused.
    void LetGo(int inView, int ring)
    {
        int keep = inView + ring + 24;
        while (baked.Count > keep)
        {
            long oldestKey = 0;
            BakedChunk? oldest = null;
            foreach (var (key, chunk) in baked)
                if (oldest == null || chunk.LastSeen < oldest.LastSeen) (oldestKey, oldest) = (key, chunk);
            if (oldest == null || oldest.LastSeen == frame) break;
            baked.Remove(oldestKey);
            spare.Push(oldest);
        }
    }
}
