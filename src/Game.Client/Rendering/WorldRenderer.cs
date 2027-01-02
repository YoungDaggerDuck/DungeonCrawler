// Draws the world: a frame is a fixed list of passes (engine guide §5.6). One WorldRenderer belongs to one
// world: it listens to the world's events and lets go of them in Dispose.
//
//     pass            depth   what
//  1  ground          Off     baked chunks: the floor, which runs on under the walls
//  2  on the ground   Off     light moving on clear water (Ripples, decision 0108), a Starwell's water (WorldRenderer.Starwell.cs, decision 0125), moss (MossCover, decision 0121), then the shadow of what stands
//  3  walls           Cut     baked chunks: each row of walls as one piece, tops and faces, on the row's base line
//  4  light           Off     the light picture, multiplied over passes 1 to 3; then what shines in the temple's floor (WorldRenderer.Temple.cs)
//  5  standing        Cut     objects and movers, each lit by its vertex colour, hidden where a wall is nearer
//  6  glow            Read    each thing's glow picture, at its owner's depth, unlit
//  7  halos           Off     a soft disc round each light, and a ray of daylight at an opening's north rim (decision
//                             0072), added with Lighter
//  8  marks           Off     what is drawn over the world, unlit: the aimed tile, what somebody says (the cracks in what is dug are part of that, WorldRenderer.Cracks.cs)
//  9  beyond shown    Off     past Spawning.Shown tiles from the player, the dark of what is not seen (decision 0062)
//
// (The see-through pass and the interface arrive with their milestones.)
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
// Walls are blocks (docs/decisions/0021-walls-are-blocks.md): a wall's top is drawn Look.TopRise up the screen
// from where it stands, over whatever is north of it, and its face stands on its own tile. They are drawn
// before the light, so the one light picture falls on floor, face and top alike: LightField.cs makes the
// picture as the screen shows the world, with the light of a top where a top shows.
//
// Shown is colour x light + glow. Unlit is black: nothing is shown of a place no light reaches, except what glows.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer : IDisposable
{
    const int TS = World.TS;

    /// <summary>
    /// How far past the view all that stands is looked at each frame, every way, in tiles, and drawn if any of it touches the view (decision 0151; the owner, 25 December 2026: "always load things at least up to 15 tiles out of view in
    /// every direction"). No picture reaches so far from its foot (InSightTests), so nothing can come into sight all at once. The chunks themselves are painted as far as this at the least, and mostly further (PaintAhead).
    /// </summary>
    public const int Buffer = Rings.Buffer;

    /// <summary>The light is worked out this many tiles past the view: for what stands there and reaches into it, tall things south of it and broad ones either side.</summary>
    public const int NorthMargin = 2, SouthMargin = 6, SideMargin = 3;

    /// <summary>How fast a torch's flame goes through its frames, in frames a second.</summary>
    public const double FlameRate = 9;

    // One quad of the standing pass: a picture, its size, where it goes on screen, and its base line.
    struct Standing
    {
        public PixelCanvas Picture;
        public PixelCanvas? Glow;
        public int Sw, Sh;
        public int Dx, Dy;
        public double BaseY;
        public Rgba Light;

        // How strongly its glow shows, where it is less than whole (a lamp whose light is being drunk).
        public double Dims;

        // A part of something broad has the light at each of its corners (Mover.Broad); Light is its north-west's.
        public bool Broad;
        public Rgba NorthEast, SouthWest, SouthEast;

        // How clearly it is seen through what stands before it (Mover.Seen).
        public double Seen;

        // How far it is turned as it is drawn, about which of its pixels (Mover.Turn).
        public double Turn;
        public int PivotX, PivotY;

        // What of it is in the rock (Mover.InRock).
        public RockCut InRock;

        // How clearly what is behind it is seen through it, from 0 for not at all (WorldRenderer.SeeThrough.cs).
        public float Clear;

        // How much of the light on it comes from a side (WorldRenderer.Sides.cs): over 0 from the east, under 0 from the west.
        public float Side;

        // How it bends, if it does, and how far its top is bent just now, in art pixels (WorldRenderer.Bending.cs).
        public Pliant? Ply;
        public float Bend;

        // How much brighter it shines for a moment (TempleView.Answer).
        public float Shines;
    }

    // Something that stands and can be seen this frame: its tile, which of its pictures it shows, and where the picture's corner goes on the screen.
    struct Stander
    {
        public StandingTile Tile;
        public int Number, Dx, Dy;
        public Picture Picture;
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

    /// <summary>
    /// How many tiles past those that can show the light field begins: one for the blend between tiles and three for the
    /// bounce, which carries the light on any floor three steps (a torch's round a corner, from tiles that may lie past
    /// the view), so that the light of every tile that shows is the same whichever view shows it. The day round an
    /// opening needs none of it: the sky is read Daylight.Deep tiles past the field, and that day is laid after the bounce
    /// (decision 0072, review 2). LightTests.ATilesLightIsTheSameWhicheverViewShowsIt fails at any margin under 4. The other two
    /// are for a wall's top, which takes the light of the floor up to two tiles off (LightField.LightTops, LightBuilt; decisions 0111 and 0190).
    /// </summary>
    public const int LightMargin = 6;

    readonly World world;
    readonly Renderer2D renderer;
    readonly ArtLibrary art;
    readonly Dictionary<long, BakedChunk> baked = [];
    readonly Stack<BakedChunk> spare = new();
    readonly List<Standing> standing = [];

    // The chunks the view touches, painted; those within Buffer of it, listed; and what stands in these and touches the view.
    readonly List<BakedChunk> seen = [], near = [];
    readonly List<Stander> standers = [];
    readonly List<Mover> ordered = [];
    readonly List<Halo> halos = [];
    readonly List<Mote> motes = new(MostMotes);

    // A mote of light: where its art pixel is drawn on the screen, and how strongly.
    struct Mote
    {
        public int X, Y;
        public double Strength;
    }
    readonly LightField light = new();
    readonly Dictionary<(int X, int Y, bool Ember), LightStamp> stamps = [];
    readonly List<LightStamp> movingStamps = [];
    // The light picture of each size the field has had: a view spans one tile more or less as it moves, so the field's
    // size changes by a row or a column as it walks, and each size's picture is kept (milestone 17, step 17: walking made
    // 48 KB a tile crossed). A window resized many times starts the list again.
    readonly Dictionary<(int Wide, int High), PixelCanvas> lightPictures = [];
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

    /// <summary>Quads drawn in the standing pass of the last frame: objects and movers.</summary>
    public int StandingDrawn { get; private set; }

    /// <summary>Rays of daylight drawn in the last frame (decision 0072): a quad each.</summary>
    public int RaysDrawn { get; private set; }

    /// <summary>Motes of light drawn in the last frame (decision 0085): two a ray at the most.</summary>
    public int MotesDrawn => motes.Count;

    /// <summary>Whether motes drift in the rays; from Look.Motes, and a test may turn them off.</summary>
    public bool Motes { get; init; } = Look.Motes;

    /// <summary>Rows of walls drawn in the last frame: one piece for each row of a chunk's tiles that holds a wall.</summary>
    public int WallRowsDrawn { get; private set; }

    /// <summary>Tiles of wall that were lit pixel by pixel in the last frame (ReliefLight.cs).</summary>
    public int WallTilesLit => relief.Tiles;

    /// <summary>How many baked chunks are kept.</summary>
    public int ChunksKept => baked.Count;

    /// <summary>For tests: draws the standing pass in an order shuffled by this, to show that the order is free.</summary>
    public Mulberry32? Shuffle { get; set; }

    /// <summary>
    /// The place, in art pixels, the world is shown round: no farther than Spawning.Shown tiles from it across or down,
    /// and beyond, the dark of what is not seen (decision 0062). The player's drawn place while a world is played; none
    /// for a picture that shows all it is given (the title, a film).
    /// </summary>
    public (double X, double Y)? ShownAround { get; set; }

    /// <summary>How many art pixels of the dark's edge step down through Palette.Gloom before it is Void, as a top's black does.</summary>
    public const int DarkSteps = 3;

    /// <summary>
    /// Where on the screen the world is shown round a place: the square of Spawning.Shown tiles each way, its edges on
    /// whole art pixels, in window pixels, clipped to the window. Past it, the dark.
    /// </summary>
    public static Rect ShownOn(in View view, double x, double y)
    {
        const double reach = Spawning.Shown * TS;
        double left = Math.Max(0, view.SpeckX(x - reach)), top = Math.Max(0, view.SpeckY(y - reach));
        double right = Math.Min(view.Width, view.SpeckX(x + reach)), bottom = Math.Min(view.Height, view.SpeckY(y + reach));
        return new Rect(left, top, Math.Max(0, right - left), Math.Max(0, bottom - top));
    }

    public WorldRenderer(World world, Renderer2D renderer, ArtLibrary art)
    {
        this.world = world;
        this.renderer = renderer;
        this.art = art;
        moss = new MossCover(world);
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
        if (change.Layer == TileLayer.Floor && change.Before is Tiles.None or Tiles.MossCarpet && change.After is Tiles.None or Tiles.MossCarpet)
        {
            MossChanged(change.X, change.Y, change.Before != change.After);
            return;
        }
        moss.Touch(change.X, change.Y);
        // Water that comes out of a row of springs is one fall, told at the first of them, which may be some tiles west of this one (ChunkBaker.SpringRun).
        if (change.Layer == TileLayer.Wall)
            foreach (int beside in (ReadOnlySpan<int>)[change.X - 1, change.X + 1])
                for (int k = 0; world.GetTile(TileLayer.Wall, beside, change.Y) == Tiles.SpringWall && k < 64; k += 4)
                    if (baked.TryGetValue(Key(Num.FloorDiv(change.X - k, Chunk.Size), Num.FloorDiv(change.Y, Chunk.Size)), out BakedChunk? first)) first.ListsStale = true;
        int tx0 = change.X - ChunkBaker.Reach, tx1 = change.X + ChunkBaker.Reach;
        int ty0 = change.Y - ChunkBaker.Reach, ty1 = change.Y + ChunkBaker.Reach;
        for (int cy = Num.FloorDiv(ty0, Chunk.Size); cy <= Num.FloorDiv(ty1, Chunk.Size); cy++)
            for (int cx = Num.FloorDiv(tx0, Chunk.Size); cx <= Num.FloorDiv(tx1, Chunk.Size); cx++)
                if (baked.TryGetValue(Key(cx, cy), out BakedChunk? chunk)) chunk.MarkDirty(tx0, ty0, tx1, ty1);

        // A still source's stamp is dropped when a tile changes inside its square.
        DropWaterStamps(stamp => stamp.Covers(change.X, change.Y));
        if (stamps.Count > 0)
        {
            List<(int, int, bool)>? stale = null;
            foreach (var (place, stamp) in stamps)
                if (stamp.Covers(change.X, change.Y)) (stale ??= []).Add(place);
            if (stale != null)
                foreach (var place in stale) stamps.Remove(place);
        }
    }

    // A chunk that comes or goes changes what its neighbours' edge tiles have beside them: those within reach of it are painted again, and no more.
    void OnChunkCameOrWent(Chunk chunk)
    {
        const int reach = ChunkBaker.Reach;
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
                if (baked.TryGetValue(Key(chunk.Cx + dx, chunk.Cy + dy), out BakedChunk? beside))
                    beside.MarkDirty(chunk.TileX - reach, chunk.TileY - reach, chunk.TileX + Chunk.Size - 1 + reach, chunk.TileY + Chunk.Size - 1 + reach);
        DropWaterStamps(stamp => stamp.Touches(chunk.TileX, chunk.TileY, Chunk.Size));
        // Walls came or went there: the stamps that reach into the chunk are worked out again when next
        // wanted. The rest stand, so that a world growing far from the view costs the view nothing.
        List<(int, int, bool)>? stale = null;
        foreach (var (place, stamp) in stamps)
            if (stamp.Touches(chunk.TileX, chunk.TileY, Chunk.Size)) (stale ??= []).Add(place);
        if (stale != null)
            foreach (var place in stale) stamps.Remove(place);
    }

    // The baked chunk at a place with its lists up to date, and its pictures as they are: nothing is painted. Nothing where the world has no chunk.
    BakedChunk? Listed(int cx, int cy)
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
        ChunkBaker.List(world, chunk);
        chunk.LastSeen = frame;
        return chunk;
    }

    // The same, painted now if it is new or out of date.
    BakedChunk? Baked(int cx, int cy)
    {
        if (Listed(cx, cy) is not { } chunk) return null;
        if (!chunk.Dirty) return chunk;
        TilesPainted += chunk.DirtyCount;
        ChunkBaker.Bake(world, chunk);
        ChunksPainted++;
        return chunk;
    }

    // What stands within Buffer of the view and touches it, whichever way it reaches there: tall from the south, broad from a side, or by its shadow alone.
    void GatherStanding(in View view, double clock)
    {
        int s = view.S;
        standers.Clear();
        foreach (BakedChunk chunk in near)
        {
            foreach (StandingTile obj in chunk.Objects)
            {
                int number = ObjectFrame(obj, clock);
                Picture picture = art.Object(obj.Kind, number);
                (int left, int up, int right, int down) = picture.Reaches();
                // A tree's petals fall a little past its crown and its foot.
                if (ObjectArt.Sheds(obj.Kind) > 0) (left, right, down) = (left + 8, right + 8, down + 16);
                // And in a cave its shade may lie any way from it.
                if ((picture.Cast != null || picture.ShadowWidth > 0) && HasSides(obj.Kind)) (left, up, right, down) = (Math.Max(left, ThrownShade.Farthest), Math.Max(up, ThrownShade.Farthest), Math.Max(right, ThrownShade.Farthest), Math.Max(down, ThrownShade.Farthest));
                int x = view.TileX(obj.X) + TS / 2 * s, y = view.TileY(obj.Y + 1);
                if (x + right * s <= 0 || y + down * s <= 0 || x - left * s >= view.Width || y - up * s >= view.Height) continue;
                standers.Add(new Stander { Tile = obj, Number = number, Picture = picture, Dx = x - picture.OriginX * s, Dy = y - picture.OriginY * s });
            }
        }
    }

    // Whether any of what moves touches the view: it, its glow, or its shadow.
    static bool Touches(in View view, in Mover mover)
    {
        int s = view.S, x = view.MoverX(mover.X), y = view.MoverY(mover.Y - mover.H);
        int left = x - mover.OriginX * s, top = y - mover.OriginY * s;
        int wide = Math.Max(mover.Picture.Width, mover.Glow?.Width ?? 0), high = Math.Max(mover.Picture.Height, mover.Glow?.Height ?? 0);
        int shade = mover.ShadowWidth > 0 ? ThrownShade.Farthest * s : 0; // (in a cave its shade may lie any way from it: ThrownShade.cs)
        return Math.Min(left, x - shade) < view.Width && Math.Min(top, y - shade) < view.Height && Math.Max(left + wide * s, x + shade) > 0 && Math.Max(top + high * s, y + shade) > 0;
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

        // The tiles that can show, and those whose light falls on what reaches in from past them.
        int tx0 = Num.FloorToInt(view.Left / TS) - SideMargin, tx1 = Num.FloorToInt(view.Right / TS) + SideMargin;
        int ty0 = Num.FloorToInt(view.Top / TS) - NorthMargin, ty1 = Num.FloorToInt(view.Bottom / TS) + SouthMargin;

        // The chunks the view touches, a tile more all round (a wall's top is drawn up the screen from its tile): painted, if they are not yet.
        int cx0 = Num.FloorDiv(Num.FloorToInt(view.Left / TS) - 1, Chunk.Size), cx1 = Num.FloorDiv(Num.FloorToInt(view.Right / TS) + 1, Chunk.Size);
        int cy0 = Num.FloorDiv(Num.FloorToInt(view.Top / TS) - 1, Chunk.Size), cy1 = Num.FloorDiv(Num.FloorToInt(view.Bottom / TS) + 1, Chunk.Size);
        seen.Clear();
        for (int cy = cy0; cy <= cy1; cy++)
            for (int cx = cx0; cx <= cx1; cx++)
                if (Baked(cx, cy) is { } chunk) seen.Add(chunk);
        // And those within Buffer of it, listed: what stands in them may reach into it.
        (int nx0, int ny0, int nx1, int ny1) = ChunksNear(view);
        near.Clear();
        for (int cy = ny0; cy <= ny1; cy++)
            for (int cx = nx0; cx <= nx1; cx++)
                if (Listed(cx, cy) is { } chunk) near.Add(chunk);
        GatherStanding(view, clock);

        // What stands is drawn by the depth of its base line, which may lie as far past the view as anything does that reaches into it.
        double north = view.Top - Buffer * TS, south = view.Bottom + Buffer * TS;

        halos.Clear();
        motes.Clear();
        RaysDrawn = 0;
        ShadesThrown = 0;
        if (Lit)
        {
            WorkOutLight(view, clock, lights, tx0, ty0, tx1, ty1);
            GatherRays(view, clock);
        }

        // Pass 1, the ground: behind everything, all at one height, drawn in order with no depth.
        renderer.Depth = DepthMode.Off;
        renderer.Blend = BlendMode.SourceOver;
        renderer.Tint = Rgba.White;
        DrawRift(view, clock, tx0, ty0, tx1, ty1); // (under it: where a rift is, the ground's picture is open)
        foreach (BakedChunk chunk in seen)
            renderer.DrawImage(chunk.Ground, view.TileX(chunk.Cx * Chunk.Size), view.TileY(chunk.Cy * Chunk.Size), BakedChunk.Pixels * s, BakedChunk.Pixels * s);

        // Light moving on clear water (decision 0108): ripples and glints, on the ground, lit as it is.
        Span<WaterPixel> lit = stackalloc WaterPixel[Ripples.Most];
        foreach (BakedChunk chunk in seen)
        {
            foreach ((int x, int y, int edges) in chunk.ClearWater)
            {
                if (x < tx0 || x > tx1 || y < ty0 || y > ty1 || Ripples.ClearAt(world, x, y) is not { } clear || Moves(x, y)) continue;
                int n = Ripples.At(clear, x, y, edges, clock, lit);
                for (int k = 0; k < n; k++)
                    renderer.FillRect(view.TileX(x) + lit[k].X * s, view.TileY(y) + lit[k].Y * s, s, s, lit[k].Colour);
            }
        }

        DrawPool(view, clock);
        DrawWaters(view, clock, movers);
        DrawBrinks(view, clock, tx0, ty0, tx1, ty1);
        DrawMoss(view, clock, tx0, ty0, tx1, ty1);
        DrawPetals(view, tx0, ty0, tx1, ty1);
        DrawCracksOnGround(view);

        // Pass 2, on the ground: what lies under what stands (decision 0091: earth broken open round its foot), then the
        // shadow of what stands, at its place on the ground however high it is: the one the light casts from its picture
        // if it has one (ObjectArt.Cast), else an oval.
        foreach (Stander stander in standers)
        {
            if (stander.Picture.Ground is not { } ground) continue;
            renderer.DrawImage(ground, stander.Dx, stander.Dy, ground.Width * s, ground.Height * s);
            // What lies in the stone is all ground, and it is the stone round it that gives way.
            if (ObjectArt.InStone(stander.Tile.Kind) && CrackedAt(stander.Tile.X, stander.Tile.Y) is > 0 and var stage) DrawCracksInStone(view, stander.Tile, stage);
        }
        foreach (Stander stander in standers)
        {
            (StandingTile obj, Picture picture) = (stander.Tile, stander.Picture);
            // In a cave a thing throws its shade away from the light (WorldRenderer.Sides.cs); in the day's light it has the one it is painted with, and between the two some of each.
            float cave = picture.Cast != null || picture.ShadowWidth > 0 ? CaveOn(obj.X + 0.5, obj.Y + 0.8) : 0;
            if (cave > 0 && HasSides(obj.Kind))
            {
                (int half, int high) = art.BodyOf(picture.Colour);
                bool lamp = Tiles.Of(obj.Kind).Light != null;
                ThrowShade(view, obj.X * TS + TS / 2, (obj.Y + 1) * TS, half, high, lamp ? 0.6f * cave : cave, contact: true);
                if (cave >= 1) continue;
                renderer.Alpha = 1 - cave;
            }
            if (picture.Cast is { } cast)
            {
                ushort under = world.GetTile(TileLayer.Ground, obj.X, obj.Y);
                if (ObjectArt.IsSand(under)) cast = art.OnSand(cast);
                else if (Tiles.IsWhitefell(under)) cast = art.OnSnow(cast);
                renderer.DrawImage(cast, stander.Dx, stander.Dy, cast.Width * s, cast.Height * s);
                renderer.Alpha = 1;
                continue;
            }
            if (picture.ShadowWidth <= 0) continue;
            if (ObjectArt.CrownShade(obj.Kind).Across > 0) // a tree's is in the ground's picture (TerrainPainter.Trees.cs)
            {
                renderer.Alpha = 1;
                continue;
            }
            PixelCanvas shadow = art.Shadow(picture);
            // Under its foot: the middle of the tile across, and where its picture ends down the screen.
            renderer.DrawImage(shadow, view.TileX(obj.X) + (TS / 2 - shadow.Width / 2) * s,
                view.TileY(obj.Y + 1) - (picture.OriginY - picture.Height + shadow.Height / 2) * s, shadow.Width * s, shadow.Height * s);
            renderer.Alpha = 1;
        }
        foreach (Mover mover in movers)
        {
            if (mover.Cast is { } cast)
                renderer.DrawImage(cast, view.MoverX(mover.X) + mover.CastX * s, view.MoverY(mover.Y) + mover.CastY * s, cast.Width * s, cast.Height * s);
            if (mover.ShadowWidth <= 0) continue;
            if (CaveOn(mover.X / TS, mover.Y / TS) is > 0 and var cave) ThrowShade(view, mover.X, mover.Y + 2, Math.Clamp(mover.ShadowWidth * 3 / 8, 1, ThrownShade.MostHalf), HighOf(mover), WalkersShade * cave, contact: false);
            // (On snow all shade is blue.)
            PixelCanvas shadow = Tiles.IsWhitefell(world.GetTile(TileLayer.Ground, Num.FloorToInt(mover.X / TS), Num.FloorToInt(mover.Y / TS))) ? art.Shadow(mover.ShadowWidth, 0, ObjectArt.SnowShade) : art.Shadow(mover.ShadowWidth);
            // Centred by a whole number of art pixels, so that the shadow sits on the art-pixel grid at every scale.
            renderer.DrawImage(shadow, view.MoverX(mover.X) - shadow.Width / 2 * s, view.MoverY(mover.Y) - shadow.Height / 2 * s, shadow.Width * s, shadow.Height * s);
        }

        DrawShades(view);
        DrawPolish(view, clock, movers, tx0, ty0, tx1, ty1); // what is seen in a polished floor (WorldRenderer.Polish.cs)

        // Pass 3, walls: each row of a chunk's walls is one piece on the row's base line, its tops drawn
        // TopRise up the screen. They write depth, so that whatever stands north of a wall is hidden behind it.
        double span = south - north;
        renderer.Depth = DepthMode.Cut;
        WallRowsDrawn = 0;
        foreach (BakedChunk chunk in seen)
        {
            if (chunk.WallRows == 0) continue;
            int x = view.TileX(chunk.Cx * Chunk.Size);
            for (int row = 0; row < Chunk.Size; row++)
            {
                int ty = chunk.Cy * Chunk.Size + row;
                if ((chunk.WallRows & (1 << row)) == 0 || view.TileY(ty) - Look.TopRise * s >= view.Height || view.TileY(ty) + TerrainPainter.BlockHeight * s <= 0) continue;
                renderer.Z = (south - (ty + 1) * TS) / span;
                renderer.DrawImage(chunk.Walls, 0, row * TerrainPainter.BlockHeight, BakedChunk.Pixels, TerrainPainter.BlockHeight,
                    x, view.TileY(ty) - Look.TopRise * s, BakedChunk.Pixels * s, TerrainPainter.BlockHeight * s);
                WallRowsDrawn++;
            }
        }
        renderer.Depth = DepthMode.Off;
        renderer.Z = 0;
        DrawCracksOnWalls(view, south, span);
        DrawOreStars(view, clock); // (WorldRenderer.Ores.cs)

        // Pass 4, the light: one picture, made as the screen shows the world, multiplied over all of the above.
        LayLight(view);
        if (Lit)
        {
            DrawPoolLight(view);
            DrawWatersLight(view);
            DrawFloorLight(view, clock, south, span, tx0, ty0, tx1, ty1);
            DrawEmbers(view, clock, south, span, tx0, ty0, tx1, ty1);
            DrawThreads(view, clock, south, span, tx0, ty0, tx1, ty1);
            DrawNets(view, clock, south, span, tx0, ty0, tx1, ty1);
            DrawStars(view, clock, south, span, tx0, ty0, tx1, ty1);
        }

        // Pass 5, standing: gathered kind by kind (objects, then what moves), drawn in any order.
        standing.Clear();
        PetalsDrawn = 0;
        Bent = 0;
        SeenThrough = 0;
        // The player's feet, for what is seen through while they stand behind it (WorldRenderer.SeeThrough.cs); in a bed, or on a bench, they are before what they lie or sit on.
        bool figure = false;
        double figureX = 0, figureY = 0;
        if (SeesThrough)
            foreach (Mover mover in movers)
                if (mover.Order == PlayerOrder && mover.Id == 0) (figure, figureX, figureY) = (true, mover.X, mover.Depth != 0 ? Math.Max(mover.Y, mover.Depth) : mover.Y);
        foreach (Stander stander in standers)
        {
            (StandingTile obj, int number) = (stander.Tile, stander.Number);
            Picture picture = Temple is { Cold: > 0 } && Temple.Turned(obj.X, obj.Y, obj.Kind) > 0.5 ? art.Cold(obj.Kind, number) : stander.Picture;
            PixelCanvas colour = picture.Colour;
            if (CrackedAt(obj.X, obj.Y) is > 0 and var hurt) colour = art.Cracked(colour, picture.OriginX, picture.OriginY, hurt, Tiles.Of(obj.Kind));
            var stands = new Standing
            {
                Picture = colour, Glow = picture.Through && !ShinesThrough(obj.X, obj.Y, picture.LitAcross) ? null : picture.Glow, Sw = picture.Width, Sh = picture.Height,
                Dx = stander.Dx, Dy = stander.Dy, BaseY = (obj.Y + 1) * TS - picture.Back,
                Light = LightOn(obj.X + picture.LitAcross, obj.Y + picture.LitAt),
                Dims = obj.Kind == Tiles.LightWeed ? 1 - (Temple?.WeedGlow?.Invoke(obj.X, obj.Y) ?? 0.12) : picture.Glow != null && Tiles.Of(obj.Kind).Light != null ? 1 - SourceOf(obj) : 0,
                Ply = picture.Ply, Bend = picture.Ply is { } ply ? BendOf(obj, ply, clock) : 0,
            };
            if (picture.Glow != null && Temple is { Rings.Count: > 0 } && Scene.Answers(obj.Kind)) stands.Shines = (float)Temple.Answer((obj.X + 0.5) * TS, (obj.Y + 0.8) * TS);
            if (figure && (obj.Y + 1) * TS > figureY && HidesThem(obj.Kind, picture) && (stands.Clear = ClearFor(obj, picture, figureX, figureY)) > 0) SeenThrough++;
            if (Lit && Tiles.Of(obj.Kind).Light == null && HasSides(obj.Kind))
            {
                stands.Side = SideOn(obj.X + 0.5, obj.Y + 0.8, CaveOn(obj.X + 0.5, obj.Y + 0.8), out float behind);
                if (stands.Side != 0 || behind < 1) stands.Light = Share(stands.Light, behind);
            }
            if (Tiles.IsBroad[obj.Kind] && Lit)
            {
                // A part of a thing over several tiles is lit from its own west side to its east, as the parts beside it are, so that no line of light runs between them.
                Rgba westLight = LightOn(obj.X, obj.Y + picture.LitAt), eastLight = LightOn(obj.X + 1, obj.Y + picture.LitAt);
                (stands.Broad, stands.Light, stands.NorthEast, stands.SouthWest, stands.SouthEast) = (true, westLight, eastLight, westLight, eastLight);
            }
            standing.Add(stands);
            // Petals in the air (decision 0076): each stands on the base line of the grass it will land on, so it is
            // in front of what is north of that and behind what is south, and is lit as the ground there is. A tree
            // that stands in no wind (Wind) sheds none.
            for (int p = 0; Wind > 0 && p < ObjectArt.Sheds(obj.Kind); p++)
            {
                (double across, double lands, double height, bool shown) = ObjectArt.PetalAt(obj.X, obj.Y, p, clock);
                if (!shown) continue;
                PixelCanvas petal = art.Petal(ObjectArt.ShedLook(obj.Kind, p));
                double gx = (obj.X + 0.5) * TS + across, gy = (obj.Y + 1) * TS + lands;
                standing.Add(new Standing
                {
                    Picture = petal, Sw = petal.Width, Sh = petal.Height,
                    Dx = view.MoverX(gx), Dy = view.MoverY(gy - height) - petal.Height * s, BaseY = gy,
                    Light = LightOn(gx / TS, gy / TS),
                });
                PetalsDrawn++;
            }
        }
        ordered.Clear();
        foreach (Mover mover in movers)
            if (Touches(view, mover)) ordered.Add(mover);
        ordered.Sort(static (a, b) => a.Order != b.Order ? a.Order.CompareTo(b.Order) : a.Id.CompareTo(b.Id));
        foreach (Mover mover in ordered)
        {
            var part = new Standing
            {
                // (What of it is under water is not drawn with it: the sea shows that, OpenSea.Sink.)
                Picture = mover.Picture, Glow = mover.Glow, Sw = mover.Picture.Width, Sh = mover.Sunk > 0 ? Math.Clamp(mover.OriginY + 1 - mover.Sunk, 1, mover.Picture.Height) : mover.Picture.Height,
                Dx = view.MoverX(mover.X) - mover.OriginX * s, Dy = view.MoverY(mover.Y - mover.H) - mover.OriginY * s,
                BaseY = mover.Depth != 0 ? Math.Min(mover.Depth, south) : mover.Y,
                Light = mover.Order == PlayerOrder ? AtLeast(LightOn(mover.X / TS, mover.Y / TS), LeastOfPlayer) : LightOn(mover.X / TS, mover.Y / TS), Dims = mover.Dims, Seen = mover.Seen, InRock = mover.InRock,
                Turn = mover.Turn, PivotX = mover.OriginX, PivotY = mover.OriginY,
            };
            if (SeesThrough && (part.Clear = mover.Clear) > 0) SeenThrough++;
            if (mover.Broad && Lit)
            {
                double x0 = (mover.X - mover.OriginX) / TS, y0 = (mover.Y - mover.OriginY) / TS, x1 = x0 + mover.Picture.Width / (double)TS, y1 = y0 + mover.Picture.Height / (double)TS;
                (part.Broad, part.Light, part.NorthEast, part.SouthWest, part.SouthEast) = (true, LightOn(x0, y0), LightOn(x1, y0), LightOn(x0, y1), LightOn(x1, y1));
            }
            standing.Add(part);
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
        foreach (Standing item in standing)
        {
            if (item.Clear > 0) continue;
            renderer.Z = (south - item.BaseY) / span;
            DrawLit(item, s);
        }
        StandingDrawn = standing.Count;
        if (Lit) DrawSides(south, span, s);
        DrawLumpStars(view, clock, south, span);
        DrawSeenThrough(south, span, s);

        // What is seen through what stands before it: once more over all of it, thinly. Where nothing hides it that changes nothing.
        renderer.Depth = DepthMode.Off;
        foreach (Standing item in standing)
        {
            if (item.Seen <= 0) continue;
            (renderer.Tint, renderer.Alpha) = (item.Light, item.Seen);
            DrawStanding(item.Picture, item, s);
        }
        (renderer.Tint, renderer.Alpha) = (Rgba.White, 1);

        if (Lit)
        {
            // Pass 6, glow: each thing's lit pixels again, at its owner's depth, so that glow shows where its
            // owner shows and is hidden where something nearer covers it. The dark never dims it.
            renderer.Depth = DepthMode.Read;
            foreach (Standing item in standing)
            {
                if (item.Glow == null || item.Dims > 0.98) continue;
                renderer.Z = (south - item.BaseY) / span;
                renderer.Alpha = (1 - item.Dims) * (1 - item.Clear);
                if (item.Sh < item.Picture.Height || item.Bend != 0 || item.InRock.Cuts || item.Turn != 0) DrawStanding(item.Glow, item, s);
                else renderer.DrawImage(item.Glow, item.Dx, item.Dy, item.Glow.Width * s, item.Glow.Height * s);
            }
            renderer.Alpha = 1;
            DrawAnswers(south, span, s);
            DrawFurnaceSparks(view, clock, south, span);

            // Pass 7, halos: the glow in the air round each light.
            renderer.Depth = DepthMode.Off;
            renderer.Blend = BlendMode.Lighter;
            foreach (Halo halo in halos)
            {
                renderer.Alpha = halo.Strength;
                renderer.DrawImage(halo.Picture, halo.X - halo.Picture.Width * s / 2, halo.Y - halo.Picture.Height * s / 2, halo.Picture.Width * s, halo.Picture.Height * s);
            }
            // Motes in the rays (decision 0085): an art pixel each, on the art's own grid.
            if (motes.Count > 0)
            {
                PixelCanvas mote = art.Mote();
                foreach (Mote m in motes)
                {
                    renderer.Alpha = m.Strength;
                    renderer.DrawImage(mote, m.X, m.Y, s, s);
                }
            }
            renderer.Alpha = 1;
            renderer.Blend = BlendMode.SourceOver;
        }
        renderer.Depth = DepthMode.Off;
        renderer.Z = 0;
        DrawDust(view);

        // Pass 8, marks: over everything, unlit, each on a whole art pixel.
        foreach (Mark mark in marks)
        {
            renderer.Alpha = mark.Strength;
            renderer.DrawImage(mark.Picture, view.SpeckX(mark.X), view.SpeckY(mark.Y), mark.Picture.Width * s, mark.Picture.Height * s);
        }
        renderer.Alpha = 1;

        // Pass 9, beyond what is shown: past Spawning.Shown tiles from the player, the world is not seen.
        if (ShownAround is { } around) Darken(view, around.X, around.Y);

        (int rx0, int ry0, int rx1, int ry1) = ChunksReadyFor(view);
        LetGo((rx1 - rx0 + 1) * (ry1 - ry0 + 1));
    }

    // A picture of something that stands: all of it, or as many of its rows from its top as are to be seen (what stands in water); or bent; or without what of it is in the rock.
    void DrawStanding(PixelCanvas picture, in Standing item, int s)
    {
        if (item.Bend != 0) DrawBent(picture, item, s);
        else if (item.Turn != 0)
        {
            double pivotX = (item.PivotX + 0.5) * s, pivotY = (item.PivotY + 0.5) * s;
            renderer.Save();
            renderer.Translate(item.Dx + pivotX, item.Dy + pivotY);
            renderer.Rotate(item.Turn);
            renderer.DrawImage(picture, -pivotX, -pivotY, picture.Width * s, picture.Height * s);
            renderer.Restore();
        }
        else if (item.InRock.Cuts)
        {
            int from = Math.Clamp(item.InRock.From, 0, picture.Width), to = Math.Clamp(item.InRock.To, from, picture.Width);
            Piece(0, from, Math.Clamp(item.InRock.FromRow, 0, picture.Height), item);
            Piece(from, to, picture.Height, item);
            Piece(to, picture.Width, Math.Clamp(item.InRock.ToRow, 0, picture.Height), item);
            void Piece(int x0, int x1, int rows, in Standing item)
            {
                if (x1 > x0 && rows > 0) renderer.DrawImage(picture, x0, 0, x1 - x0, rows, item.Dx + x0 * s, item.Dy, (x1 - x0) * s, rows * s);
            }
        }
        else if (item.Sh >= item.Picture.Height) renderer.DrawImage(picture, item.Dx, item.Dy, item.Sw * s, item.Sh * s);
        else renderer.DrawImage(picture, 0, 0, Math.Min(item.Sw, picture.Width), Math.Min(item.Sh, picture.Height), item.Dx, item.Dy, Math.Min(item.Sw, picture.Width) * s, Math.Min(item.Sh, picture.Height) * s);
    }

    // Its picture in the light it stands in, but for that of a side, which is laid on it afterwards (WorldRenderer.Sides.cs).
    void DrawLit(in Standing item, int s)
    {
        renderer.Tint = item.Side == 0 ? item.Light : Share(item.Light, 1 - Math.Abs(item.Side));
        renderer.Corners = item.Broad ? (item.Light, item.NorthEast, item.SouthWest, item.SouthEast) : null;
        DrawStanding(item.Picture, item, s);
        (renderer.Tint, renderer.Corners) = (Rgba.White, null);
    }

    /// <summary>How little light the player is seen in at the least: in the dark one knows where one is, and the ground they stand on stays dark (decision 0248).</summary>
    public static readonly Rgba LeastOfPlayer = new(66, 62, 84);

    static Rgba AtLeast(Rgba light, Rgba least) => new(Math.Max(light.R, least.R), Math.Max(light.G, least.G), Math.Max(light.B, least.B));

    // The light on what stands at a place, in tiles. One whose foot lies past all the light worked out, and which reaches into the view all the same, has that of the nearest place there is.
    Rgba LightOn(double x, double y) => !Lit ? Rgba.White
        : light.FloorAt(Num.Clamp(x, light.X0 + 1, light.X0 + light.Width - 1), Num.Clamp(y, light.Y0 + 1, light.Y0 + light.Height - 1));

    // The chunks within so many tiles of a view, first and last across and down: those whose things may reach into it; and those that are to be ready, which is as far from the view's middle whatever the window.
    static (int X0, int Y0, int X1, int Y1) ChunksPast(in View view, int across, int down) => (
        Num.FloorDiv(Num.FloorToInt(view.Left / TS) - across, Chunk.Size), Num.FloorDiv(Num.FloorToInt(view.Top / TS) - down, Chunk.Size),
        Num.FloorDiv(Num.FloorToInt(view.Right / TS) + across, Chunk.Size), Num.FloorDiv(Num.FloorToInt(view.Bottom / TS) + down, Chunk.Size));
    static (int X0, int Y0, int X1, int Y1) ChunksNear(in View view) => ChunksPast(view, Buffer, Buffer);
    static (int X0, int Y0, int X1, int Y1) ChunksReadyFor(in View view) =>
        ChunksPast(view, Math.Max(Buffer, Rings.Ready - (int)((view.Right - view.Left) / 2 / TS)), Math.Max(Buffer, Rings.Ready - (int)((view.Bottom - view.Top) / 2 / TS)));

    // The dark past the square of the world shown: an art pixel of each of Palette.Gloom's steps, then Void, over
    // everything of the world, so that no window shows it as far as the band creatures come in. With nothing open the
    // camera's floor keeps the window inside the square, and this paints nothing.
    void Darken(in View view, double x, double y)
    {
        Rect shown = ShownOn(view, x, y);
        if (shown.X <= 0 && shown.Y <= 0 && shown.Right >= view.Width && shown.Bottom >= view.Height) return;
        int s = view.S;
        renderer.Depth = DepthMode.Off;
        renderer.Blend = BlendMode.SourceOver;
        for (int step = 0; step <= DarkSteps; step++)
        {
            Rgba colour = step < DarkSteps ? Palette.Gloom[step] : Palette.Void;
            double grow = step * s, far = step < DarkSteps ? s : Math.Max(view.Width, view.Height);
            double l = shown.X - grow, t = shown.Y - grow, r = shown.Right + grow, b = shown.Bottom + grow;
            // A frame a pixel wide round the square, or, last, everything beyond.
            if (l > 0) renderer.FillRect(l - far, t - far, far, b - t + 2 * far, colour);
            if (r < view.Width) renderer.FillRect(r, t - far, far, b - t + 2 * far, colour);
            if (t > 0) renderer.FillRect(l, t - far, r - l, far, colour);
            if (b < view.Height) renderer.FillRect(l, b, r - l, far, colour);
        }
    }

    // Works out the frame's light over the tiles that can show, from every source that can reach them.
    void WorkOutLight(in View view, double clock, ReadOnlySpan<MovingLight> lights, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        // A margin all round: a tile for blending between the middles of tiles at the rim, and three for the bounces.
        light.Begin(world, tx0 - LightMargin, ty0 - LightMargin, tx1 - tx0 + 1 + 2 * LightMargin, ty1 - ty0 + 1 + 2 * LightMargin);

        // Still sources come from the chunks' lists, out to the furthest reach past the tiles that can show.
        int cx0 = Num.FloorDiv(tx0 - FurthestReach, Chunk.Size), cx1 = Num.FloorDiv(tx1 + FurthestReach, Chunk.Size);
        int cy0 = Num.FloorDiv(ty0 - FurthestReach, Chunk.Size), cy1 = Num.FloorDiv(ty1 + FurthestReach, Chunk.Size);
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (Listed(cx, cy) is not { } chunk) continue;
                LightEmbers(chunk, clock, tx0, ty0, tx1, ty1);
                LightWaters(chunk, tx0, ty0, tx1, ty1);
                foreach (StandingTile source in chunk.Lights)
                {
                    // With amber caps turned off they are plain mushrooms: no light of theirs is laid (review 4, N2).
                    if (!Look.AmberCaps && source.Kind == Tiles.AmberCaps) continue;
                    LightKind kind = Tiles.Of(source.Kind).Light!;
                    double reach = Math.Min(kind.Reach, FurthestReach);
                    if (source.X + reach < tx0 - LightMargin || source.X - reach > tx1 + LightMargin + 1 || source.Y + reach < ty0 - LightMargin || source.Y - reach > ty1 + LightMargin + 1) continue;
                    if (!stamps.TryGetValue((source.X, source.Y, false), out LightStamp? stamp))
                    {
                        stamp = new LightStamp();
                        // (Crystals that stand out of a wall light the floor before it.)
                        stamp.Make(world, source.X + 0.5, source.Y + (ObjectArt.OnWall(source.Kind) ? 1.25 : 0.5), reach);
                        stamps[(source.X, source.Y, false)] = stamp;
                        StampsMade++;
                    }
                    // A flame's strength wanders a little with the clock, each torch out of step with the next.
                    double strength = (1 + kind.Flicker * (Noise.VNoise(clock * 6.5, Hash.Below(source.X, source.Y, 0x7F1A, 1000), 0x11) * 2 - 1)) * SourceOf(source);
                    if (strength <= 0.01) continue;
                    double turned = Temple?.Turned(source.X, source.Y, source.Kind) ?? 0;
                    light.Add(stamp, turned > 0 ? Rgba.Lerp(kind.Colour, ColdArt.Light, (int)(256 * turned)) : kind.Colour, strength);

                    Picture picture = art.Object(source.Kind, ObjectFrame(source, clock));
                    if (picture.GlowCentre is { } centre)
                    {
                        // Where the glow is: on a picture that stands on its foot, or one laid flat in its tile (FlatSpot).
                        (int hx, int hy) = Tiles.Of(source.Kind).Flat && !ObjectArt.IsPlant(source.Kind)
                            ? (view.TileX(source.X) + (ObjectArt.FlatSpot(picture).X + centre.X) * s, view.TileY(source.Y) + (ObjectArt.FlatSpot(picture).Y + centre.Y) * s)
                            : (view.TileX(source.X) + (TS / 2 - picture.OriginX + centre.X) * s, view.TileY(source.Y + 1) + (centre.Y - picture.OriginY) * s);
                        (int radius, Rgba colour) = ObjectArt.Halo(source.Kind);
                        if (turned > 0.5) colour = ColdArt.Light;
                        if (radius > 0) halos.Add(new Halo { Picture = art.Halo(radius, colour), X = hx, Y = hy, Strength = 0.85 * strength });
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
            // One too far off for any of its light to fall on what is worked out: nothing is made of it.
            double sx = source.X / TS, sy = source.Y / TS;
            if (sx + reach < tx0 - LightMargin || sx - reach > tx1 + LightMargin + 1 || sy + reach < ty0 - LightMargin || sy - reach > ty1 + LightMargin + 1) continue;
            if (used == movingStamps.Count) movingStamps.Add(new LightStamp());
            LightStamp stamp = movingStamps[used++];
            stamp.Make(world, sx, sy, reach);
            StampsMade++;
            light.Add(stamp, source.Colour, source.Strength);
            if (source.HaloRadius > 0)
                halos.Add(new Halo
                {
                    Picture = art.Halo(source.HaloRadius, source.Colour),
                    X = view.MoverX(source.X), Y = view.MoverY(source.Y - source.HaloHeight), Strength = 0.85 * source.Strength,
                });
        }

        // The day, where the ground lies open to the sky (decision 0072): no stamp, nothing kept.
        light.AddDaylight(clock, Temple?.Day ?? 1, Temple?.Dusk ?? 0, Temple?.AmberDusk ?? 0, Temple?.Gloom ?? 0);
        light.Finish();
    }

    // The rays of daylight at the north rims of openings among the tiles that can show (decisions 0072 and 0085): each a
    // soft, broad shaft from the upper left whose foot is the rim tile's middle, so it crosses the ground north of the
    // opening, where light through a hole in the roof shows. Its length and width are its place's, and its strength
    // breathes slowly by the clock. Where it lands, a tile into the opening, lies a warm pool of light on the ground;
    // and in it drift a few motes, each an art pixel, placed by the clock and a hash of the ray's place alone.
    void GatherRays(in View view, double clock)
    {
        int s = view.S;
        // The longest reaches five tiles up and to the left of its foot, and its pool two to the right and down.
        int tx0 = Num.FloorToInt(view.Left / TS) - 4, tx1 = Num.FloorToInt(view.Right / TS) + 7, ty0 = Num.FloorToInt(view.Top / TS) - 4, ty1 = Num.FloorToInt(view.Bottom / TS) + 7;
        double day = Temple?.Day ?? 1;
        if (day < 0.05) return;
        foreach (BakedChunk chunk in near)
        {
            foreach ((int x, int y) in chunk.Rays)
            {
                if (x < tx0 || x > tx1 || y < ty0 || y > ty1) continue;
                int length = RayShortest + 2 * Hash.Below(x, y, 0x5A7B, (RayLongest - RayShortest) / 2 + 1), width = RayNarrowest + 2 * Hash.Below(x, y, 0x5A7C, 4);
                PixelCanvas picture = art.Ray(length, width, RayColour);
                int footX = view.TileX(x) + TS / 2 * s, footY = view.TileY(y) + TS / 2 * s;
                double breath = (0.75 + 0.25 * (Noise.VNoise(clock * 0.3, Hash.Below(x, y, 0x5A7D, 1000), 0x5A7E) * 2 - 1)) * day;
                double dusk = Temple == null ? 0 : world.GetTile(TileLayer.Ground, x, y) is var under && Tiles.IsGroveGround(under) ? Temple.Dusk : Tiles.IsTavernGround(under) ? Temple.AmberDusk : 0;
                if (dusk > 0) breath *= Math.Max(0, 1 - 1.4 * dusk); // no sun of an evening
                if (breath <= 0.02) continue;
                halos.Add(new Halo
                {
                    Picture = picture,
                    X = footX - (picture.Width / 2 - width / 2) * s, Y = footY - picture.Height / 2 * s,
                    Strength = breath * Daylight.Strength,
                });
                RaysDrawn++;
                // The pool it lands in: two to three tiles across, a tile into the opening and a little to the east.
                int poolWide = (PoolNarrowest + 4 * Hash.Below(x, y, 0x5A7F, 5)) & ~1;
                halos.Add(new Halo { Picture = art.Pool(poolWide, poolWide * 5 / 8 & ~1, PoolColour), X = footX + 6 * s, Y = footY + (TS + 2) * s, Strength = breath * Daylight.Strength });
                if (!Motes) continue;
                // (Every ray has its own, whatever else the view shows: a cap on the screen gave a ray at a window's rim
                // motes or none by how many rays stood before it, InSightTests.)
                for (int i = 0; i < MotesARay; i++)
                {
                    // A mote lives a loop of some seconds: it rises and drifts east through it, fades in and out, and is
                    // hidden for the loop's last third. Where its loop begins is its own, in the ray's lower half.
                    uint h = Hash.Bits(x * 4 + i, y, 0x5A80);
                    double loop = 5 + (h & 3), phase = (clock / loop + (h >> 2 & 1023) / 1024.0) % 1;
                    if (phase > 0.66) continue;
                    double shown = phase / 0.66, strength = Math.Min(1, Math.Min(shown / 0.2, (1 - shown) / 0.3)) * 0.9;
                    int mx = (int)(h >> 12 & 31) - 14 + (int)(shown * 7), my = -(int)(h >> 17 & 31) - (int)(shown * 9) + 12;
                    motes.Add(new Mote { X = footX + mx * s, Y = footY + my * s, Strength = strength * breath });
                }
            }
        }
    }

    /// <summary>How long a ray of daylight is, in art pixels, at the least and at the most, and how wide at the least (six more at most).</summary>
    public const int RayShortest = 48, RayLongest = 80, RayNarrowest = 14;

    /// <summary>How wide the pool of light a ray lands in is at the least, in art pixels (sixteen more at most), and its colour: the sun's, warmer.</summary>
    public const int PoolNarrowest = 32;
    public static readonly Rgba PoolColour = new(255, 198, 96);

    /// <summary>
    /// A ray's colour: a warm gold, not the sun's white, which read as a grey column (review 4, S2). Added over the deep
    /// green under the rim, a pale gold reads khaki, so its blue is low: the sum stays warm (art round 24).
    /// </summary>
    public static readonly Rgba RayColour = new(255, 180, 70);

    /// <summary>
    /// How many motes drift in a ray at the most (decision 0085), and so on a screen that shows as many rays as a window
    /// does (26 at the most, PlaceCostTests).
    /// </summary>
    public const int MotesARay = 2, MostMotes = 52;

    /// <summary>The radius of the glow in the air round a flame, in art pixels, and its colour (ObjectArt.Halo's for a flame).</summary>
    public const int HaloRadius = ObjectArt.FlameHaloRadius;
    public static readonly Rgba HaloColour = ObjectArt.FlameHaloColour;

    readonly ReliefLight relief = new();

    // The light on the ground and on the walls, multiplied over them. It keeps the grain: the picture of the field's points, four to a tile each way, is drawn smoothed into a canvas of one dot to an art pixel, the size of the view; over it, dot for dot, the light on the walls (ReliefLight.cs). That canvas is then drawn over the world at x S with
    // point sampling and Overlight (by a flame there is more light than a floor is painted for, LightField.Most: the pictures say half of it), so light and shade step in whole art pixels, like everything they fall on. Where there is no light at all (Lit is off) the ground is as it is painted, and the walls are in plain light: what they are painted with is not what they look like (Relief.Gain).
    void LayLight(in View view)
    {
        int s = view.S;
        int artLeft = Num.FloorDiv(view.CamX, s), artTop = Num.FloorDiv(view.CamY, s);
        int artWide = (view.Width + s - 1) / s + 1, artHigh = (view.Height + s - 1) / s + 1;
        if (lightCanvas == null || lightCanvas.Width != artWide || lightCanvas.Height != artHigh)
        {
            lightCanvas?.Dispose();
            lightCanvas = new GpuCanvas(renderer, artWide, artHigh);
        }
        PixelCanvas walls = relief.Paint(Lit ? light : null, seen, artLeft, artTop, artWide, artHigh);

        renderer.PushTarget(lightCanvas);
        lightCanvas.ResetState();
        renderer.Blend = BlendMode.Copy;
        if (Lit)
        {
            if (!lightPictures.TryGetValue((light.FineWidth, light.FineHeight), out PixelCanvas? lightPicture))
            {
                if (lightPictures.Count >= 8) lightPictures.Clear();
                lightPictures[(light.FineWidth, light.FineHeight)] = lightPicture = new PixelCanvas(light.FineWidth, light.FineHeight);
            }
            light.PaintPicture(lightPicture);
            // A dot of the picture is four pixels of the world, so its middle falls on the point, and the blend runs from one point to the next.
            renderer.Smooth = true;
            renderer.DrawImage(lightPicture, light.X0 * TS - artLeft, light.Y0 * TS - artTop, light.Width * TS, light.Height * TS);
            renderer.Smooth = false;
        }
        else renderer.FillRect(0, 0, artWide, artHigh, Rgba.White);
        renderer.Blend = BlendMode.SourceOver;
        renderer.DrawImage(walls, 0, 0, artWide, artHigh);
        renderer.PopTarget();

        renderer.Blend = Lit ? BlendMode.Overlight : BlendMode.Multiply;
        renderer.DrawImage(lightCanvas, artLeft * s - view.CamX, artTop * s - view.CamY, artWide * s, artHigh * s);
        renderer.Blend = BlendMode.SourceOver;
    }

    // Whether what is behind a door shines through it: the tile to the north lit, and more than the foot of it is; for a half of
    // a double door, the brighter of both tiles, so that the two halves agree.
    bool ShinesThrough(int x, int y, double across)
    {
        if (!Lit) return false;
        int other = x + (across > 0.5 ? 1 : across < 0.5 ? -1 : 0);
        float behind = Math.Max(Sum(x, y - 1), Sum(other, y - 1)), before = Math.Max(Sum(x, y + 1), Sum(other, y + 1));
        return behind > 0.9f && behind > before * 1.15f;
    }

    float Sum(int x, int y)
    {
        (float r, float g, float b) = light.FloorOf(x, y);
        return r + g + b;
    }

    /// <summary>Which picture a standing tile shows: a fence's or a door's its shape, or one its state chose, found as its chunk was baked; any other's as below.</summary>
    public static int ObjectFrame(in StandingTile tile, double clock) =>
        ObjectArt.Joins(tile.Kind) || ObjectArt.IsDoor(tile.Kind) || ObjectArt.ByState(tile.Kind) ? tile.Shape * ObjectArt.Frames(tile.Kind) + FrameAt(tile.Kind, WestOf(tile), tile.Y, clock) : ObjectFrame(tile.Kind, tile.X, tile.Y, clock);

    // The west end of what lies over several tiles: all of its pieces burn, and swing, as one.
    static int WestOf(in StandingTile tile) => tile.X - (Tiles.IsBroad[tile.Kind] ? tile.Shape % Tiles.Of(tile.Kind).Wide : 0);

    /// <summary>
    /// Which picture an object shows: its design and mirroring by its place (ObjectArt.PictureAt), and its frame from the
    /// clock and its place, so nothing is stored (engine guide §5.10).
    /// </summary>
    public static int ObjectFrame(ushort kind, int x, int y, double clock) => ObjectArt.PictureAt(kind, x, y, FrameAt(kind, x, y, clock));

    // Which of its frames an object shows just now.
    static int FrameAt(ushort kind, int x, int y, double clock)
    {
        int frames = ObjectArt.Frames(kind);
        if (frames <= 1) return 0;
        if (Tiles.IsClam(kind)) return ObjectArt.FindFrame(kind, x, y, clock); // how far it is open; how the water bends it
        if (Tiles.IsBed(kind)) return ObjectArt.BreathAt(clock);
        if (kind == Tiles.GreatSword) return ObjectArt.ClimbAt(clock);
        return (int)((Math.Floor(clock * (Tiles.AtRestOf[kind] != Tiles.None ? ObjectArt.SmithyRate : kind == Tiles.GoblinRack ? ObjectArt.SwingRate : FlameRate)) + Hash.Below(x, y, 0xF1A3, frames)) % frames);
    }

    /// <summary>Halos drawn in the last frame: the glow in the air round each light.</summary>
    public int HalosDrawn => halos.Count;

    /// <summary>Petals in the air drawn in the last frame: three a blossom tree in view at the most.</summary>
    public int PetalsDrawn { get; private set; }

    /// <summary>The order of the player's figure among what moves (Mover.Order).</summary>
    public const int PlayerOrder = 4;

    /// <summary>
    /// With time to spare, paints a strip of one chunk of all that is to be ready (Rings.Ready tiles round the middle of the view, and Buffer past its edges at the least): the one that will be wanted first, by how far it lies from the
    /// view and which way the camera moves. A chunk takes a few calls, one that is begun is finished before another is, and it is finished at once if the view reaches it before then. Never more than one strip a call. Gives back
    /// whether anything was painted.
    /// </summary>
    public bool PaintAhead(in View view, double movingX, double movingY)
    {
        (int cx0, int cy0, int cx1, int cy1) = ChunksReadyFor(view);
        double left = view.Left / TS, top = view.Top / TS, right = view.Right / TS, bottom = view.Bottom / TS, fast = Math.Sqrt(movingX * movingX + movingY * movingY);
        BakedChunk? best = null;
        double least = double.PositiveInfinity;
        for (int cy = cy0; cy <= cy1; cy++)
        {
            for (int cx = cx0; cx <= cx1; cx++)
            {
                if (Listed(cx, cy) is not { Dirty: true } chunk) continue;
                double acrossBy = Math.Max(0, Math.Max(cx * Chunk.Size - right, left - (cx + 1) * Chunk.Size)), downBy = Math.Max(0, Math.Max(cy * Chunk.Size - bottom, top - (cy + 1) * Chunk.Size));
                // What lies the way the camera goes counts as some tiles nearer, what lies behind it as farther.
                double wayX = (cx + 0.5) * Chunk.Size - (left + right) / 2, wayY = (cy + 0.5) * Chunk.Size - (top + bottom) / 2, way = Math.Sqrt(wayX * wayX + wayY * wayY);
                double wait = Math.Max(acrossBy, downBy) - (fast > 1 && way > 0 ? AheadLeans * (wayX * movingX + wayY * movingY) / (way * fast) : 0) - (chunk.DirtyCount < Chunk.Area ? 1000 : 0);
                if (wait < least) (best, least) = (chunk, wait);
            }
        }
        if (best == null) return false;
        int before = best.DirtyCount;
        ChunkBaker.Bake(world, best, AheadRows);
        TilesPainted += before - best.DirtyCount;
        return true;
    }

    // By how many tiles what lies the way the camera goes is painted before what lies as far off to a side.
    const double AheadLeans = 10;

    /// <summary>How many of the chunks kept are painted whole.</summary>
    public int ChunksReady
    {
        get
        {
            int ready = 0;
            foreach (BakedChunk chunk in baked.Values)
                if (!chunk.Dirty) ready++;
            return ready;
        }
    }

    /// <summary>How many chunks are kept beyond those that are to be ready: for whoever walks to and fro.</summary>
    public const int Spares = 12;

    // Keeps as many chunks as are to be ready, and Spares more. Past that, the one unseen the longest is reused.
    void LetGo(int ready)
    {
        int keep = ready + Spares;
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
