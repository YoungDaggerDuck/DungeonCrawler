// A chunk's worth of an open sea as it lies still (decision 0162; OpenSea.cs is the hub, which keeps these near the player and paints from them): for each of its pixels how far it lies from the shore, what the water looks like there
// with no wave on it, how open the sea is there, and how near something stands in it. All of it is read from the tiles, once, and kept until a tile in reach changes.
//
//   SeaChunk.cs         what it holds, the tiles it reads, and its making in steps
//   SeaChunk.Shore.cs   the shore: the terrain painter's own line, pixel by pixel, and how far every pixel lies from it
//   SeaChunk.Bed.cs     the bed and the water over it: how deep, what tone, what lies on the bed
//
// The shore is the painter's (TerrainPainter.RoundSea), so what is water to the eye is water to the feet. The kinds of sea meet along the tiles too, their corners round (the owner: "more tile-focused than mock-up").
//
// It is the client's alone: nothing here is saved, hashed or decides anything.

using Engine;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class SeaChunk
{
    const int TS = World.TS;

    /// <summary>How many tiles it is across, and how many pixels.</summary>
    public const int Size = Chunk.Size, Px = Size * TS;

    // How far past its own tiles it reads the tiles (the shallows go on deepening so far from the shore); and how far past them the shore is known pixel by pixel (the sea runs up the land, and its foam lies by its distance from the shore).
    const int Margin = 10, Side = Size + 2 * Margin, Band = 3, Wide = (Size + 2 * Band) * TS;

    /// <summary>How far up the land from the shore the sea is ever seen, in pixels; and how many tiles past its own a chunk reads.</summary>
    public const int Highest = 26, Reads = Margin;

    /// <summary>How far from the shore a pixel is told, at the most: out in the sea, and up the land.</summary>
    public const float Farthest = (Margin - 1) * TS + TS / 2, Inland = 46;

    /// <summary>What a pixel's Aux says: how many kinds of dark lie between it and the shore (its two low bits), that something covers it (a wall, a floor), that the sea may run up it, and how strongly the net of light lies on its bed (its four high bits).</summary>
    public const int Dark = 3, Covered = 4, Runs = 8, NetShift = 4;

    /// <summary>Which chunk of the world it is.</summary>
    public int Cx { get; private set; }
    public int Cy { get; private set; }

    /// <summary>True once it is whole. True with it if no sea lies in it nor near it: then it holds nothing.</summary>
    public bool Ready { get; private set; }
    public bool Dry { get; private set; }

    /// <summary>True if a chunk of the world beside it was not there when it was made: what it would have read there it took from its own edge, and it is made again when that chunk comes.</summary>
    public bool Unsure { get; private set; }

    /// <summary>By tile: 1 where the sea comes and goes, up the land and back.</summary>
    public byte[] Comes { get; } = new byte[Size * Size];

    /// <summary>What has changed in its reach since it was made: nothing, something that stands in it (its shore is as it was), or its ground.</summary>
    public int Stale { get; set; }
    public const int Fresh = 0, StaleThings = 1, StaleGround = 2;

    /// <summary>Goes up each time it is made again, so that who has copied from it knows.</summary>
    public int Version { get; private set; }

    /// <summary>For every pixel: how far it lies from the shore, above 0 in the sea and below 0 on the land.</summary>
    public float[] Shore { get; private set; } = [];

    /// <summary>For every pixel the sea may cover: its colour with no wave on it.</summary>
    public uint[] Body { get; private set; } = [];

    /// <summary>For every pixel: how open the sea is (0 in the shallows, 100 on the shelf, 200 in the deep, and between where they meet); what Aux says; and how near the nearest thing that stands in it is, in eighths of a pixel (255 for none near).</summary>
    public byte[] Open { get; private set; } = [];
    public byte[] Aux { get; private set; } = [];
    public byte[] Near { get; private set; } = [];

    /// <summary>For every pixel of sea: the depth its tone is picked by, in sixteenths of a tone (ToneStep to a tone), so that a wave's leaning may pick the next.</summary>
    public byte[] Tone { get; private set; } = [];
    public const int ToneStep = 16;

    /// <summary>For every corner of its tiles (one more than its tiles each way): which way the open sea lies from there, a length of 127.</summary>
    public sbyte[] WayX { get; } = new sbyte[(Size + 1) * (Size + 1)];
    public sbyte[] WayY { get; } = new sbyte[(Size + 1) * (Size + 1)];

    int step;
    bool onlyThings;

    /// <summary>What a chunk is made in: the tiles round it and its shore in the making. One serves every chunk of a sea, since they are made one after another.</summary>
    public sealed class Work
    {
        // By tile, its own and Margin more each way: which kind of the sea it is (-1 for land), whether a wall stands on it, whether a wall or a floor covers it, and whether the sea may run up it.
        public readonly sbyte[] Kind = new sbyte[Side * Side];
        public readonly bool[] Rock = new bool[Side * Side], Covered = new bool[Side * Side], Runs = new bool[Side * Side];

        // And whether a thing stands in the sea there that is no wall and stops feet: a rock. The sea breaks at its foot, which is smaller than its tile.
        public readonly bool[] Stone = new bool[Side * Side];
        public readonly float[] StoneX = new float[Side * Side], StoneY = new float[Side * Side], StoneAcross = new float[Side * Side], StoneDown = new float[Side * Side];

        // By tile, its own and one more each way: how far its middle lies from the shore, from the shelf's edge and from the deep's, in pixels.
        public readonly float[] Far = new float[(Size + 2) * (Size + 2)], Shelf = new float[(Size + 2) * (Size + 2)], Deep = new float[(Size + 2) * (Size + 2)];

        // By pixel, its own and Band tiles more each way: what is sea, and how far each lies from where sea and land meet, inside and outside.
        public readonly bool[] Mask = new bool[Wide * Wide];
        public readonly float[] In = new float[Wide * Wide], Out = new float[Wide * Wide];

        public readonly bool[] Tile = new bool[TS * TS];
    }

    /// <summary>Begins it for a chunk of the world: nothing of it is ready until Make says so.</summary>
    public void Begin(int cx, int cy)
    {
        (Cx, Cy, Ready, Dry, Stale, step, onlyThings) = (cx, cy, false, false, Fresh, 0, false);
    }

    /// <summary>Begins it again where it is, after a change: with only what stands in it changed its shore is kept. It is whole as it was until Make says it is whole anew.</summary>
    public void BeginAgain()
    {
        (onlyThings, step, Stale) = (Stale == StaleThings && Ready && !Dry, 0, Fresh);
        remaking = true;
    }

    /// <summary>True while it is being made again in place: it may still be painted from as it was.</summary>
    bool remaking;
    public bool Making => step > 0 || remaking;

    // The steps of its making: the tiles; the shore's rows of tiles, so many a step; how far every pixel is from it; and its own rows of tiles, so many a step.
    const int MaskRows = 6, MaskSteps = (Size + 2 * Band + MaskRows - 1) / MaskRows, BodyRows = 2, BodySteps = Size / BodyRows;

    /// <summary>
    /// Does the next step of its making. False if the world round it is not all there yet, so that nothing was done; else true, and Ready says whether that was the last step.
    /// </summary>
    public bool Make(World world, SeaLook look, Work work)
    {
        if (step == 0)
        {
            if (!Read(world, look, work)) return false;
            if (Dry)
            {
                Done();
                return true;
            }
            if (Shore.Length == 0) (Shore, Body, Open, Aux, Near, Tone) = (new float[Px * Px], new uint[Px * Px], new byte[Px * Px], new byte[Px * Px], new byte[Px * Px], new byte[Px * Px]);
            Fields(work);
            step = onlyThings ? 1 + MaskSteps + 1 : 1;
            return true;
        }
        if (step <= MaskSteps)
        {
            int from = (step - 1) * MaskRows - Band;
            Mask(world, work, from, Math.Min(from + MaskRows, Size + Band));
        }
        else if (step == MaskSteps + 1) Fathom(work);
        else
        {
            int from = (step - MaskSteps - 2) * BodyRows;
            Lay(look, work, from, from + BodyRows);
            if (step == MaskSteps + 1 + BodySteps)
            {
                Done();
                return true;
            }
        }
        step++;
        return true;
    }

    void Done()
    {
        (Ready, step, remaking) = (true, 0, false);
        Version++;
    }

    static int T(int lx, int ly) => (ly + Margin) * Side + lx + Margin;

    static int C(int lx, int ly) => (ly + 1) * (Size + 2) + lx + 1;

    // The tiles round it. False if its own chunk is not in the world. A tile of a chunk beside it that is not there is taken to be as the nearest of its own. It is dry if no tile of the sea lies in it or within two tiles of it.
    bool Read(World world, SeaLook look, Work w)
    {
        if (world.GetChunk(Cx, Cy) is not { } own) return false;
        Unsure = false;
        bool any = false;
        for (int ly = -Margin; ly < Size + Margin; ly++)
        {
            Chunk? chunk = null;
            for (int lx = -Margin; lx < Size + Margin; lx++)
            {
                int tx = Cx * Size + lx, ty = Cy * Size + ly, at = Chunk.Index(tx & (Size - 1), ty & (Size - 1)), k = T(lx, ly);
                if (lx == -Margin || (tx & (Size - 1)) == 0) chunk = world.ChunkAt(tx, ty);
                if (chunk == null)
                {
                    (Unsure, at) = (true, Chunk.Index(Math.Clamp(lx, 0, Size - 1), Math.Clamp(ly, 0, Size - 1)));
                    int edge = look.KindOf(own.Tiles(TileLayer.Ground)[at]);
                    (w.Kind[k], w.Rock[k], w.Covered[k], w.Stone[k]) = ((sbyte)edge, false, false, false);
                    continue;
                }
                int kind = look.KindOf(chunk.Tiles(TileLayer.Ground)[at]);
                bool rock = chunk.Tiles(TileLayer.Wall)[at] != Tiles.None;
                (w.Kind[k], w.Rock[k], w.Covered[k]) = ((sbyte)kind, rock, rock || chunk.Tiles(TileLayer.Floor)[at] != Tiles.None);
                ushort thing = chunk.Tiles(TileLayer.Object)[at];
                w.Stone[k] = kind >= 0 && !w.Covered[k] && Tiles.Of(thing).Blocks;
                // (Where it meets the water is its picture's own: a rock's round, a crag's over its two tiles.)
                if (w.Stone[k]) (w.StoneX[k], w.StoneY[k], w.StoneAcross[k], w.StoneDown[k]) = ObjectArt.SeaFootAt(thing, tx, ty);
                any |= kind >= 0 && lx >= -2 && ly >= -2 && lx < Size + 2 && ly < Size + 2;
            }
        }
        Dry = !any;
        return true;
    }

    // What is told by the tile: how far each tile's middle lies from the shore and from where two kinds of sea meet; which way the open sea lies at each corner; and where the sea may run up the land.
    void Fields(Work w)
    {
        for (int ly = -1; ly <= Size; ly++)
            for (int lx = -1; lx <= Size; lx++)
            {
                w.Far[C(lx, ly)] = Away(w, lx, ly, 0, Margin - 1);
                w.Shelf[C(lx, ly)] = Away(w, lx, ly, 1, 4);
                w.Deep[C(lx, ly)] = Away(w, lx, ly, 2, 4);
            }
        for (int j = 0; j <= Size; j++)
            for (int i = 0; i <= Size; i++)
            {
                // Away from the shore where it is near; and where it is far, away from the middle of the world, which the sea lies round.
                float a = w.Far[C(i - 1, j - 1)], b = w.Far[C(i, j - 1)], c = w.Far[C(i - 1, j)], d = w.Far[C(i, j)];
                double gx = (b + d - a - c) / 2, gy = (c + d - a - b) / 2, steep = Math.Sqrt(gx * gx + gy * gy), sure = Math.Clamp(steep / 8, 0, 1);
                double ox = (Cx * Size + i) * TS, oy = (Cy * Size + j) * TS, off = Math.Sqrt(ox * ox + oy * oy);
                (ox, oy) = off < 1 ? (0, 1) : (ox / off, oy / off);
                if (steep > 0.01) (ox, oy) = (ox + (gx / steep - ox) * sure, oy + (gy / steep - oy) * sure);
                off = Math.Sqrt(ox * ox + oy * oy);
                (ox, oy) = off < 0.05 ? (gx / Math.Max(steep, 0.01), gy / Math.Max(steep, 0.01)) : (ox / off, oy / off);
                (WayX[j * (Size + 1) + i], WayY[j * (Size + 1) + i]) = ((sbyte)Math.Round(ox * 127), (sbyte)Math.Round(oy * 127));
            }
        // Up the land for two tiles from the sea, tile to tile, and never onto or past what stands in the way.
        Array.Clear(w.Runs);
        for (int ring = 0; ring < 2; ring++)
            for (int ly = -Margin + 1; ly < Size + Margin - 1; ly++)
                for (int lx = -Margin + 1; lx < Size + Margin - 1; lx++)
                {
                    int k = T(lx, ly);
                    if (w.Kind[k] >= 0 || w.Covered[k] || w.Runs[k]) continue;
                    foreach (int n in (ReadOnlySpan<int>)[k - 1, k + 1, k - Side, k + Side])
                        if (!w.Covered[n] && (w.Kind[n] >= 0 || (ring == 1 && w.Runs[n] && Rung(w, n)))) w.Runs[k] = true;
                }
    }

    // True for a tile of land the sea runs up straight from its own water: one of the first ring.
    static bool Rung(Work w, int k) => w.Kind[k - 1] >= 0 && !w.Covered[k - 1] || w.Kind[k + 1] >= 0 && !w.Covered[k + 1] || w.Kind[k - Side] >= 0 && !w.Covered[k - Side] || w.Kind[k + Side] >= 0 && !w.Covered[k + Side];

    // How far the middle of a tile lies from the nearest tile on the other side of a line, in pixels, as far as `reach` tiles: above 0 for a tile at or past the line. The line is between the land and the sea (0), or where the sea's
    // kind of that number begins.
    static float Away(Work w, int lx, int ly, int line, int reach)
    {
        bool own = w.Kind[T(lx, ly)] >= line;
        float best = reach * TS + TS / 2;
        for (int oy = -reach; oy <= reach; oy++)
            for (int ox = -reach; ox <= reach; ox++)
            {
                if (w.Kind[T(lx + ox, ly + oy)] >= line == own) continue;
                float ax = Math.Max(Math.Abs(ox) * TS - TS / 2, 0), ay = Math.Max(Math.Abs(oy) * TS - TS / 2, 0);
                best = Math.Min(best, MathF.Sqrt(ax * ax + ay * ay));
            }
        return own ? best : -best;
    }
}
