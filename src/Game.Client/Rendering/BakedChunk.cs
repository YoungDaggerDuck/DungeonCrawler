// What a chunk of the world is drawn from, made once and used every frame (engine guide §5.7): the picture of
// its ground, the picture of its walls, and the lists of what stands in it. ChunkBaker.cs makes it;
// WorldRenderer.cs keeps and draws it.
//
// When a tile changes, only the tiles near it are painted again: the chunk keeps the rectangle of its tiles
// that is out of date.

using Engine.Graphics;
using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

/// <summary>An object in a chunk's list: its tile and its kind.</summary>
public readonly record struct StandingTile(int X, int Y, ushort Kind, int Shape = 0);

public sealed class BakedChunk
{
    public const int Pixels = Chunk.Size * World.TS;

    /// <summary>Which chunk of the world this is, counted in chunks.</summary>
    public int Cx { get; private set; }
    public int Cy { get; private set; }

    public BakedChunk() => MarkAllDirty();

    public BakedChunk(int cx, int cy) : this() => (Cx, Cy) = (cx, cy);

    /// <summary>Makes this the baked chunk of another place, to be painted afresh: how one that went unseen is reused.</summary>
    public void MoveTo(int cx, int cy)
    {
        (Cx, Cy) = (cx, cy);
        MarkAllDirty();
    }

    /// <summary>The ground pass for this chunk: the floor alone, 256 x 256 art pixels. It runs on under the walls.</summary>
    public PixelCanvas Ground { get; } = new(Pixels, Pixels);

    /// <summary>
    /// The chunk's walls: a cell for each tile, BlockWidth by BlockHeight, empty where no wall is. A row of
    /// cells is a row of tiles, and is drawn as one piece on that row's base line.
    /// </summary>
    public PixelCanvas Walls { get; } = new(Chunk.Size * TerrainPainter.BlockWidth, Chunk.Size * TerrainPainter.BlockHeight);

    /// <summary>The walls' relief, laid out as their picture is: which way each pixel faces, and how much of the light gets to it (Relief.cs, decision 0190). The light asks it (ReliefLight.cs).</summary>
    public ReliefCanvas WallRelief { get; } = new(Chunk.Size * TerrainPainter.BlockWidth, Chunk.Size * TerrainPainter.BlockHeight);

    /// <summary>For each tile of the chunk, in reading order, down to which row its wall's picture has anything in it that is not black: 0 for none, and for what lies deep in rock. The light looks no farther.</summary>
    public byte[] WallShows { get; } = new byte[Chunk.Size * Chunk.Size];

    /// <summary>Works out WallShows for a rectangle of tiles that has been painted, counted within the chunk.</summary>
    public void SeeWhatShows(int x0, int y0, int x1, int y1)
    {
        ReadOnlySpan<uint> pixels = Walls.Pixels;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                int rows = 0;
                for (int v = TerrainPainter.BlockHeight - 1; v >= 0 && rows == 0; v--)
                    foreach (uint pixel in pixels.Slice((y * TerrainPainter.BlockHeight + v) * Walls.Width + x * TerrainPainter.BlockWidth, TerrainPainter.BlockWidth))
                    {
                        if (pixel is 0 or 0xFF000000) continue;
                        rows = v + 1;
                        break;
                    }
                WallShows[y * Chunk.Size + x] = (byte)rows;
            }
    }

    /// <summary>A copy of the walls' picture as it is in plain light: for whoever has none to lay on it (Overview.cs).</summary>
    public PixelCanvas WallsInPlainLight()
    {
        PixelCanvas plain = Walls.Clone();
        Span<uint> pixels = plain.Edit(), forms = WallRelief.Cells;
        for (int k = 0; k < pixels.Length; k++) pixels[k] = Relief.Plain(forms[k], pixels[k]);
        return plain;
    }

    /// <summary>
    /// What of its ground and of its walls shines by itself (basalt that is still hot, decision 0172), each laid out as that picture is; and whether anything
    /// does. Made the first time something of a chunk drawn from this one does, and kept.
    /// </summary>
    public PixelCanvas? GroundGlow { get; private set; }
    public PixelCanvas? WallGlow { get; private set; }
    public bool Glows { get; private set; }

    /// <summary>Says whether anything of the chunk shines by itself: from the first time on its two pictures of that begin empty.</summary>
    public void SetGlows(bool glows)
    {
        if (glows && !Glows)
        {
            GroundGlow ??= new PixelCanvas(Pixels, Pixels);
            WallGlow ??= new PixelCanvas(Chunk.Size * TerrainPainter.BlockWidth, Chunk.Size * TerrainPainter.BlockHeight);
            GroundGlow.Edit().Clear();
            WallGlow.Edit().Clear();
        }
        Glows = glows;
    }

    /// <summary>The tiles of the chunk where something glows between columns of basalt, in its floor or in a wall's front, and how hot it is, from 0 to 1. In reading order.</summary>
    public List<(int X, int Y, bool Wall, float Hot)> Embers { get; } = [];

    /// <summary>The tiles of the chunk where threads in the earth shine, or shelves in a rock's face (milestone 30): of earth so many side by side.</summary>
    public List<(int X, int Y, int Many, bool Wall)> Threads { get; } = [];

    /// <summary>Which of the chunk's rows of tiles hold a wall: bit y is set for row y.</summary>
    public int WallRows { get; set; }

    /// <summary>Every object in the chunk, in reading order. Its picture comes from the clock when it is drawn.</summary>
    public List<StandingTile> Objects { get; } = [];

    /// <summary>Every tile in the chunk that gives light, in reading order.</summary>
    public List<StandingTile> Lights { get; } = [];

    /// <summary>Where warm water gives light in the chunk (WorldRenderer.Waterlight.cs, decision 0176): a tile of it, and 0; or the westmost tile at the foot of a fall, and how many springs run together into that. In reading order.</summary>
    public List<(int X, int Y, int Fall)> WaterLights { get; } = [];

    /// <summary>The falls of the chunk: the westmost of the springs that run together into one, and how many they are (Scene.Springs.cs). In reading order.</summary>
    public List<(int X, int Y, int Many)> Falls { get; } = [];

    /// <summary>Where a star may stand on the ore in the chunk's walls (decision 0187), in art pixels of the world as the walls are drawn, and the row of tiles of the wall it is on. In reading order of the walls.</summary>
    public List<(int X, int Y, int Row)> Stars { get; } = [];

    /// <summary>
    /// The tiles of the chunk where a ray of daylight falls (decision 0072): ground open to the sky on an opening's north
    /// rim (the tile north of it is not), one in three by a hash of its place (ChunkBaker.HasRay). In reading order.
    /// </summary>
    public List<(int X, int Y)> Rays { get; } = [];

    /// <summary>
    /// The chunk's tiles of clear water (decision 0108), each with which of the eight tiles round it are not water
    /// (TerrainPainter.Edges): where Ripples moves light. In reading order.
    /// </summary>
    public List<(int X, int Y, int Edges)> ClearWater { get; } = [];

    /// <summary>The chunk's tiles whose picture may hold moss (MossCover.Shows, decision 0121), and those with something in their floor that can shine (decision 0120). In reading order.</summary>
    public List<(int X, int Y)> Mossy { get; } = [];

    /// <summary>The tiles petals lie on (PetalCover, decision 0137).</summary>
    public List<(int X, int Y)> Petalled { get; } = [];
    public List<(int X, int Y, ushort Ground, byte State)> Shining { get; } = [];

    /// <summary>
    /// True when a tile in or near the chunk has changed since its lists were made, moss that came or went among them: they are made again, at once and cheaply, whether its pictures are painted again or not. So what stands in a chunk
    /// can be known long before the chunk is painted (decision 0151).
    /// </summary>
    public bool ListsStale { get; set; } = true;

    /// <summary>The last frame the chunk was drawn in: the one unseen the longest is let go first.</summary>
    public int LastSeen { get; set; }

    // The rectangle of tiles that is out of date, counted within the chunk. Empty when x1 < x0.
    int dirtyX0, dirtyY0, dirtyX1 = -1, dirtyY1 = -1;

    /// <summary>True when a tile in or near the chunk has changed since it was baked.</summary>
    public bool Dirty => dirtyX1 >= dirtyX0;

    /// <summary>The tiles to paint again, counted within the chunk.</summary>
    public (int X0, int Y0, int X1, int Y1) DirtyTiles => (dirtyX0, dirtyY0, dirtyX1, dirtyY1);

    public void MarkAllDirty() => (dirtyX0, dirtyY0, dirtyX1, dirtyY1, ListsStale) = (0, 0, Chunk.Size - 1, Chunk.Size - 1, true);

    /// <summary>Makes a rectangle of the world's tiles out of date, so far as it falls inside this chunk.</summary>
    public void MarkDirty(int tx0, int ty0, int tx1, int ty1)
    {
        int x0 = Math.Max(0, tx0 - Cx * Chunk.Size), y0 = Math.Max(0, ty0 - Cy * Chunk.Size);
        int x1 = Math.Min(Chunk.Size - 1, tx1 - Cx * Chunk.Size), y1 = Math.Min(Chunk.Size - 1, ty1 - Cy * Chunk.Size);
        if (x1 < x0 || y1 < y0) return;
        ListsStale = true;
        if (!Dirty) (dirtyX0, dirtyY0, dirtyX1, dirtyY1) = (x0, y0, x1, y1);
        else (dirtyX0, dirtyY0, dirtyX1, dirtyY1) = (Math.Min(dirtyX0, x0), Math.Min(dirtyY0, y0), Math.Max(dirtyX1, x1), Math.Max(dirtyY1, y1));
    }

    /// <summary>How many tiles are out of date.</summary>
    public int DirtyCount => Dirty ? (dirtyX1 - dirtyX0 + 1) * (dirtyY1 - dirtyY0 + 1) : 0;

    /// <summary>The rows of what was out of date, down to this one, have been painted: the rest still wait.</summary>
    public void MarkPaintedDownTo(int row) => dirtyY0 = row + 1;

    public void MarkClean() => (dirtyX0, dirtyY0, dirtyX1, dirtyY1) = (0, 0, -1, -1);
}
