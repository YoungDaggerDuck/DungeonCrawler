// Draws the world: a frame is a fixed list of passes (engine guide §5.6). One WorldRenderer belongs to one
// world: it listens to the world's events and lets go of them in Dispose.
//
//     pass            depth   what
//  1  ground          Off     baked chunks: ground, its edges, and the tops of walls, which are flat
//  2  on the ground   Off     the shadow of what stands
//  3  ground light    Off     the light picture, multiplied over passes 1 and 2
//  4  standing        Cut     walls' faces, objects, movers; each lit by its vertex colour
//  6  glow            Read    each thing's glow picture, at its owner's depth, unlit
//  7  halos           Off     a soft disc round each light, added with Lighter
//  8  marks           Off     what is drawn over the world, unlit: the aimed tile, cracks over what is dug
//
// (The see-through pass, marks and the interface arrive with their milestones.)
//
// Nothing that stands is sorted. Each thing is one picture with a base line, the y where it meets the ground,
// and it is drawn with one depth from that line: further south is nearer, and the depth buffer keeps the
// nearer pixel. So the order of drawing is free; a tie between two things on one base line goes to the later
// drawn, and kinds are drawn in a set order so that a tie comes out the same every frame.
//
// The still world is drawn from baked chunks (BakedChunk.cs, ChunkBaker.cs), each painted once; when a tile
// changes, the tiles near it are painted again and no more. Light is worked out on the CPU each frame, a value
// to a tile (LightField.cs), from stamps (LightStamp.cs): a still source's stamp is kept until a tile changes
// inside its square. Kept up to date, all of it draws the same pixels as one made fresh.
//
// A wall's face is lit by the floor at its foot. It is drawn as four upright strips, each with the light at
// its own place, so that light runs along a row of walls as smoothly as it does along the floor in front.
//
// Shown is colour x light + glow. Unlit is black: nothing is shown of a place no light reaches, except what glows.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed class WorldRenderer : IDisposable
{
    const int TS = World.TS;

    /// <summary>What stands is drawn this many tiles past the view: tall things south of it reach up into it.</summary>
    public const int NorthMargin = 2, SouthMargin = 6;

    /// <summary>How many upright strips a wall's face is lit in, and how wide each is in art pixels.</summary>
    public const int FaceStrips = 4, StripWidth = TerrainPainter.FaceWidth / FaceStrips;

    /// <summary>How fast a torch's flame goes through its frames, in frames a second.</summary>
    public const double FlameRate = 9;

    // One quad of the standing pass: a part of a picture, where it goes on screen, and its base line.
    struct Standing
    {
        public PixelCanvas Picture;
        public PixelCanvas? Glow;
        public int Sx, Sy, Sw, Sh;
        public int Dx, Dy;
        public double BaseY;
        public Rgba Light;
    }

    // A halo to draw this frame: its picture, where its middle goes on screen, and how strong it is.
    struct Halo
    {
        public PixelCanvas Picture;
        public int X, Y;
        public double Strength;
    }

    /// <summary>No light reaches further than this many tiles: the pad round the view that sources are gathered from.</summary>
    public const int FurthestReach = 10;

    readonly World world;
    readonly Renderer2D renderer;
    readonly ArtLibrary art;
    readonly Dictionary<long, BakedChunk> baked = [];
    readonly Stack<BakedChunk> spare = new();
    readonly List<Standing> standing = [];
    readonly List<BakedChunk> seen = [];
    readonly List<Mover> ordered = [];
    readonly List<Halo> halos = [];
    readonly LightField light = new();
    readonly Dictionary<(int X, int Y), LightStamp> stamps = [];
    readonly List<LightStamp> movingStamps = [];
    PixelCanvas? lightPicture;
    GpuCanvas? lightCanvas;
    int frame;

    /// <summary>
    /// Whether the world is lit. With this off everything is shown at full brightness, with no glow and no
    /// halos: for the overview, and for tests that look at shapes and not at light.
    /// </summary>
    public bool Lit { get; set; } = true;

    /// <summary>Light stamps worked out in the last frame. A still view with still lights makes none.</summary>
    public int StampsMade { get; private set; }

    /// <summary>The frame's light, for tests to read.</summary>
    public LightField Light => light;

    /// <summary>Chunks painted in the last frame. A still view paints none.</summary>
    public int ChunksPainted { get; private set; }

    /// <summary>
    /// Tiles painted since the last frame began, in it and ahead of it: what a frame's painting cost. A
    /// whole chunk is 256. Walking, it stays near one strip of a chunk painted ahead (AheadRows).
    /// </summary>
    public int TilesPainted { get; private set; }

    /// <summary>How many rows of a chunk's tiles are painted ahead in one call: a quarter of a chunk.</summary>
    public const int AheadRows = 4;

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
        lightCanvas?.Dispose();
        world.TileChanged -= OnTileChanged;
        world.ChunkAdded -= OnChunkCameOrWent;
        world.ChunkRemoved -= OnChunkCameOrWent;
    }

    static long Key(int cx, int cy) => ((long)cx << 32) | (uint)cy;

    // A change makes the tiles within reach of it out of date, in whichever baked chunks they lie.
    void OnTileChanged(TileChange change)
    {
        int tx0 = change.X - ChunkBaker.Reach, tx1 = change.X + ChunkBaker.Reach;
        int ty0 = change.Y - ChunkBaker.Reach, ty1 = change.Y + ChunkBaker.Reach;
        for (int cy = Num.FloorDiv(ty0, Chunk.Size); cy <= Num.FloorDiv(ty1, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(tx0, Chunk.Size); cx <= Num.FloorDiv(tx1, Chunk.Size); cx++)
                if (baked.TryGetValue(Key(cx, cy), out BakedChunk? chunk)) chunk.MarkDirty(tx0, ty0, tx1, ty1);

        // A still source's stamp is dropped when a tile changes inside its square.
        if (stamps.Count > 0)
        {
            List<(int, int)>? stale = null;
            foreach (var (place, stamp) in stamps)
                if (stamp.Covers(change.X, change.Y)) (stale ??= []).Add(place);
            if (stale != null)
                foreach (var place in stale) stamps.Remove(place);
        }
    }

    // A chunk that comes or goes changes what its neighbours' edge tiles have beside them.
    void OnChunkCameOrWent(Chunk chunk)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (baked.TryGetValue(Key(chunk.Cx + dx, chunk.Cy + dy), out BakedChunk? near)) near.MarkAllDirty();
        // Walls came or went there: the stamps that reach into the chunk are worked out again when next
        // wanted. The rest stand, so that a world growing far from the view costs the view nothing.
        List<(int, int)>? stale = null;
        foreach (var (place, stamp) in stamps)
            if (stamp.Touches(chunk.TileX, chunk.TileY, Chunk.Size)) (stale ??= []).Add(place);
        if (stale != null)
            foreach (var place in stale) stamps.Remove(place);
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
            TilesPainted += chunk.DirtyCount;
            ChunkBaker.Bake(world, chunk);
            ChunksPainted++;
        }
        chunk.LastSeen = frame;
        return chunk;
    }

    /// <summary>
    /// Draws one frame of the world into the renderer's current canvas, which must have a depth buffer.
    /// `clock` is the time that flames and the like are drawn from; `movers` are the things that move and
    /// `lights` the lights that move.
    /// </summary>
    public void Draw(in View view, double clock, ReadOnlySpan<Mover> movers, ReadOnlySpan<MovingLight> lights = default, ReadOnlySpan<Mark> marks = default)
    {
        frame++;
        ChunksPainted = 0;
        TilesPainted = 0;
        StampsMade = 0;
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

        halos.Clear();
        if (Lit) WorkOutLight(view, clock, lights, tx0, ty0, tx1, ty1);

        // Pass 1, the ground: behind everything, all at one height, drawn in order with no depth.
        renderer.Depth = DepthMode.Off;
        renderer.Blend = BlendMode.SourceOver;
        renderer.Tint = Rgba.White;
        foreach (BakedChunk chunk in seen)
            renderer.DrawImage(chunk.Ground, view.TileX(chunk.Cx * Chunk.Size), view.TileY(chunk.Cy * Chunk.Size), BakedChunk.Pixels * s, BakedChunk.Pixels * s);

        // Pass 2, on the ground: the shadow of what stands, at its place on the ground however high it is.
        foreach (BakedChunk chunk in seen)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                if (obj.X < tx0 || obj.X > tx1 || obj.Y < ty0 || obj.Y > ty1) continue;
                Picture picture = art.Object(obj.Kind, ObjectFrame(obj.Kind, obj.X, obj.Y, clock));
                if (picture.ShadowWidth <= 0) continue;
                PixelCanvas shadow = art.Shadow(picture.ShadowWidth);
                // Under its foot: the middle of the tile across, and where its picture ends down the screen.
                renderer.DrawImage(shadow, view.TileX(obj.X) + (TS / 2 - shadow.Width / 2) * s,
                    view.TileY(obj.Y + 1) - (picture.OriginY - picture.Height + shadow.Height / 2) * s, shadow.Width * s, shadow.Height * s);
            }
        }
        foreach (Mover mover in movers)
        {
            if (mover.ShadowWidth <= 0) continue;
            PixelCanvas shadow = art.Shadow(mover.ShadowWidth);
            // Centred by a whole number of art pixels, so that the shadow sits on the art-pixel grid at every scale.
            renderer.DrawImage(shadow, view.MoverX(mover.X) - shadow.Width / 2 * s, view.MoverY(mover.Y) - shadow.Height / 2 * s, shadow.Width * s, shadow.Height * s);
        }

        // Pass 3, the ground's light: one picture fits it exactly, because all of the ground lies at one height.
        if (Lit) LayLightOnGround(view);

        // Pass 4, standing: gathered kind by kind (walls' faces, objects, then what moves), drawn in any order.
        standing.Clear();
        foreach (BakedChunk chunk in seen)
        {
            foreach (StandingTile wall in chunk.Faced)
            {
                if (wall.X < tx0 || wall.X > tx1 || wall.Y < ty0 || wall.Y > ty1) continue;
                double baseY = (wall.Y + 1) * TS;
                int sx = (wall.X - chunk.Cx * Chunk.Size) * TerrainPainter.FaceWidth, sy = (wall.Y - chunk.Cy * Chunk.Size) * TerrainPainter.FaceHeight;
                int dx = view.TileX(wall.X), dy = view.TileY(wall.Y) - Look.CapH * s;
                if (!Lit)
                {
                    standing.Add(new Standing
                    {
                        Picture = chunk.Faces, Sx = sx, Sy = sy, Sw = TerrainPainter.FaceWidth, Sh = TerrainPainter.FaceHeight,
                        Dx = dx, Dy = dy, BaseY = baseY, Light = Rgba.White,
                    });
                    continue;
                }
                // A face takes the light on the floor at its foot, strip by strip along it.
                for (int strip = 0; strip < FaceStrips; strip++)
                    standing.Add(new Standing
                    {
                        Picture = chunk.Faces, Sx = sx + strip * StripWidth, Sy = sy, Sw = StripWidth, Sh = TerrainPainter.FaceHeight,
                        Dx = dx + strip * StripWidth * s, Dy = dy, BaseY = baseY,
                        Light = light.FloorAt(wall.X + (strip + 0.5) / FaceStrips, wall.Y + 1.25),
                    });
            }
        }
        foreach (BakedChunk chunk in seen)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                if (obj.X < tx0 || obj.X > tx1 || obj.Y < ty0 || obj.Y > ty1) continue;
                Picture picture = art.Object(obj.Kind, ObjectFrame(obj.Kind, obj.X, obj.Y, clock));
                standing.Add(new Standing
                {
                    Picture = picture.Colour, Glow = picture.Glow, Sw = picture.Width, Sh = picture.Height,
                    Dx = view.TileX(obj.X) + (TS / 2 - picture.OriginX) * s, Dy = view.TileY(obj.Y + 1) - picture.OriginY * s, BaseY = (obj.Y + 1) * TS,
                    Light = Lit ? light.FloorAt(obj.X + 0.5, obj.Y + 0.5) : Rgba.White,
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
                Picture = mover.Picture, Glow = mover.Glow, Sw = mover.Picture.Width, Sh = mover.Picture.Height,
                Dx = view.MoverX(mover.X) - mover.OriginX * s, Dy = view.MoverY(mover.Y - mover.H) - mover.OriginY * s, BaseY = mover.Y,
                Light = Lit ? light.FloorAt(mover.X / TS, mover.Y / TS) : Rgba.White,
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
            renderer.Tint = item.Light;
            renderer.DrawImage(item.Picture, item.Sx, item.Sy, item.Sw, item.Sh, item.Dx, item.Dy, item.Sw * s, item.Sh * s);
        }
        renderer.Tint = Rgba.White;
        StandingDrawn = standing.Count;

        if (Lit)
        {
            // Pass 6, glow: each thing's lit pixels again, at its owner's depth, so that glow shows where its
            // owner shows and is hidden where something nearer covers it. The dark never dims it.
            renderer.Depth = DepthMode.Read;
            foreach (Standing item in standing)
            {
                if (item.Glow == null) continue;
                renderer.Z = (south - item.BaseY) / span;
                renderer.DrawImage(item.Glow, item.Sx, item.Sy, item.Sw, item.Sh, item.Dx, item.Dy, item.Sw * s, item.Sh * s);
            }

            // Pass 7, halos: the glow in the air round each light.
            renderer.Depth = DepthMode.Off;
            renderer.Blend = BlendMode.Lighter;
            foreach (Halo halo in halos)
            {
                renderer.Alpha = halo.Strength;
                renderer.DrawImage(halo.Picture, halo.X - halo.Picture.Width * s / 2, halo.Y - halo.Picture.Height * s / 2, halo.Picture.Width * s, halo.Picture.Height * s);
            }
            renderer.Alpha = 1;
            renderer.Blend = BlendMode.SourceOver;
        }
        renderer.Depth = DepthMode.Off;
        renderer.Z = 0;

        // Pass 8, marks: over everything, unlit, each on a whole art pixel.
        foreach (Mark mark in marks)
        {
            renderer.Alpha = mark.Strength;
            renderer.DrawImage(mark.Picture, view.SpeckX(mark.X), view.SpeckY(mark.Y), mark.Picture.Width * s, mark.Picture.Height * s);
        }
        renderer.Alpha = 1;

        LetGo((cx1 - cx0 + 1) * (cy1 - cy0 + 1), 2 * (cx1 - cx0 + 1 + cy1 - cy0 + 1) + 4);
    }

    // Works out the frame's light over the tiles that can show, from every source that can reach them.
    void WorkOutLight(in View view, double clock, ReadOnlySpan<MovingLight> lights, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        // One tile more all round, for blending between the middles of tiles at the rim.
        light.Begin(world, tx0 - 1, ty0 - 1, tx1 - tx0 + 3, ty1 - ty0 + 3);

        // Still sources come from the chunks' lists, out to the furthest reach past the tiles that can show.
        int cx0 = Num.FloorDiv(tx0 - FurthestReach, Chunk.Size), cx1 = Num.FloorDiv(tx1 + FurthestReach, Chunk.Size);
        int cy0 = Num.FloorDiv(ty0 - FurthestReach, Chunk.Size), cy1 = Num.FloorDiv(ty1 + FurthestReach, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (Baked(cx, cy) is not { } chunk) continue;
                foreach (StandingTile source in chunk.Lights)
                {
                    LightKind kind = Tiles.Of(source.Kind).Light!;
                    double reach = Math.Min(kind.Reach, FurthestReach);
                    if (source.X + reach < tx0 - 1 || source.X - reach > tx1 + 2 || source.Y + reach < ty0 - 1 || source.Y - reach > ty1 + 2) continue;
                    if (!stamps.TryGetValue((source.X, source.Y), out LightStamp? stamp))
                    {
                        stamp = new LightStamp();
                        stamp.Make(world, source.X + 0.5, source.Y + 0.5, reach);
                        stamps[(source.X, source.Y)] = stamp;
                        StampsMade++;
                    }
                    // A flame's strength wanders a little with the clock, each torch out of step with the next.
                    double strength = 1 + kind.Flicker * (Noise.VNoise(clock * 6.5, Hash.Below(source.X, source.Y, 0x7F1A, 1000), 0x11) * 2 - 1);
                    light.Add(stamp, kind.Colour, strength);

                    Picture picture = art.Object(source.Kind, ObjectFrame(source.Kind, source.X, source.Y, clock));
                    if (picture.GlowCentre is { } centre)
                    {
                        halos.Add(new Halo
                        {
                            Picture = art.Halo(HaloRadius, HaloColour),
                            X = view.TileX(source.X) + (TS / 2 - picture.OriginX + centre.X) * s,
                            Y = view.TileY(source.Y + 1) + (centre.Y - picture.OriginY) * s,
                            Strength = 0.85 * strength,
                        });
                    }
                }
            }
        }

        // Moving sources: a stamp each, made afresh from the exact place.
        int used = 0;
        foreach (MovingLight source in lights)
        {
            double reach = Math.Min(source.Reach, FurthestReach);
            if (reach <= 0) continue;
            if (used == movingStamps.Count) movingStamps.Add(new LightStamp());
            LightStamp stamp = movingStamps[used++];
            stamp.Make(world, source.X / TS, source.Y / TS, reach);
            StampsMade++;
            light.Add(stamp, source.Colour, source.Strength);
            if (source.HaloRadius > 0)
                halos.Add(new Halo
                {
                    Picture = art.Halo(source.HaloRadius, source.Colour),
                    X = view.MoverX(source.X), Y = view.MoverY(source.Y - source.HaloHeight), Strength = 0.85 * source.Strength,
                });
        }

        light.Finish();
    }

    /// <summary>The radius of the glow in the air round a flame, in art pixels, and its colour.</summary>
    public const int HaloRadius = 15;
    public static readonly Rgba HaloColour = new(255, 150, 60);

    // Keeps the grain: the light picture, four pixels to a tile, is drawn smoothed into a canvas of one dot to
    // an art pixel, the size of the view. That canvas is then drawn over the ground at x S with point sampling
    // and Multiply, so light and shade step in whole art pixels, like everything they fall on.
    void LayLightOnGround(in View view)
    {
        int s = view.S;
        if (lightPicture == null || lightPicture.Width != light.FineWidth || lightPicture.Height != light.FineHeight)
            lightPicture = new PixelCanvas(light.FineWidth, light.FineHeight);
        light.PaintPicture(lightPicture);

        int artLeft = Num.FloorDiv(view.CamX, s), artTop = Num.FloorDiv(view.CamY, s);
        int artWide = (view.Width + s - 1) / s + 1, artHigh = (view.Height + s - 1) / s + 1;
        if (lightCanvas == null || lightCanvas.Width != artWide || lightCanvas.Height != artHigh)
        {
            lightCanvas?.Dispose();
            lightCanvas = new GpuCanvas(renderer, artWide, artHigh);
        }

        renderer.PushTarget(lightCanvas);
        lightCanvas.ResetState();
        renderer.Blend = BlendMode.Copy;
        renderer.Smooth = true;
        // A pixel of the picture is a quarter of a tile, so its middle falls on the tile's quarter point, and
        // the blend runs from one quarter point to the next.
        renderer.DrawImage(lightPicture, light.X0 * TS - artLeft, light.Y0 * TS - artTop, light.Width * TS, light.Height * TS);
        renderer.PopTarget();

        renderer.Blend = BlendMode.Multiply;
        renderer.DrawImage(lightCanvas, artLeft * s - view.CamX, artTop * s - view.CamY, artWide * s, artHigh * s);
        renderer.Blend = BlendMode.SourceOver;
    }

    /// <summary>Which frame of its picture an object is in: from the clock and its place, so nothing is stored (engine guide §5.10).</summary>
    public static int ObjectFrame(ushort kind, int x, int y, double clock)
    {
        int frames = ObjectArt.Frames(kind);
        if (frames <= 1) return 0;
        return (int)((Math.Floor(clock * FlameRate) + Hash.Below(x, y, 0xF1A3, frames)) % frames);
    }

    /// <summary>
    /// With time to spare, paints a strip of one chunk that is about to come into view: just outside it, on
    /// the side the camera is moving towards first. A chunk takes a few calls, and is finished at once if
    /// the view reaches it before then. Never more than one strip a call. Gives back whether anything was painted.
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
                bool begun = baked.TryGetValue(Key(cx, cy), out BakedChunk? have);
                if (begun && !have!.Dirty) continue;
                // One that is begun is finished before another is started.
                double score = (cx - midX) * movingX + (cy - midY) * movingY + (begun && have!.DirtyCount < Chunk.Area ? 1e6 : 0);
                if (score > bestScore) (best, bestScore) = ((cx, cy), score);
            }
        }
        if (best is not { } next) return false;
        long key = Key(next.X, next.Y);
        if (!baked.TryGetValue(key, out BakedChunk? chunk))
        {
            chunk = spare.Count > 0 ? spare.Pop() : new BakedChunk();
            chunk.MoveTo(next.X, next.Y);
            baked[key] = chunk;
        }
        int before = chunk.DirtyCount;
        ChunkBaker.Bake(world, chunk, AheadRows);
        TilesPainted += before - chunk.DirtyCount;
        chunk.LastSeen = frame;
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
