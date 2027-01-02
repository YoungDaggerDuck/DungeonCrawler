// A chunk's worth of an open sea as it lies still (decision 0162; OpenSea.cs is the hub, which keeps these near the player and paints from them): for each of its pixels how far it lies from the shore, what the water looks like there
// with no wave on it, how open the sea is there, and how near something stands in it. All of it is read from the tiles, once, and kept until a tile in reach changes.
//
//   SeaChunk.cs         what it holds, the tiles it reads, and its making in steps
//   SeaChunk.Shore.cs   the shore: the terrain painter's own line, pixel by pixel, and how far every pixel lies from it
//   SeaChunk.Bed.cs     the bed and the water over it: how deep, what tone, what lies on the bed
//   SeaChunk.Rocks.cs   what stands in it, to the pixel, and where the waves strike that (decision 0167)
//   SeaChunk.Waves.cs   the wave map: how much of a wave comes to each place past the rock that stands in its way, and how much later (decision 0167)
//
// The shore is the painter's (TerrainPainter.RoundSea), so what is water to the eye is water to the feet. The kinds of sea meet along the tiles too, their corners round (the owner: "more tile-focused than mock-up").
//
// It is the client's alone: nothing here is saved, hashed or decides anything.

using Engine;
using Engine.Graphics;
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

    // How far past its own tiles it reads the tiles: a chunk each way. How far off the shore is told by the tile: as far as the water's look goes by it (the shallows go on deepening so far), and as far as the waves do, which rise before
    // rock a good way out. And how far past its own tiles the shore is known pixel by pixel (the sea runs up the land, and its foam lies by its distance from the shore).
    const int Margin = Size, Offing = 9, Outer = Margin - 1, Side = Size + 2 * Margin, Band = 3, Wide = (Size + 2 * Band) * TS;

    /// <summary>How far up the land from the shore the sea is ever seen, in pixels; and how many tiles past its own a chunk reads.</summary>
    public const int Highest = 26, Reads = Margin;

    /// <summary>How far from the shore a pixel is told, at the most: out in the sea, and up the land.</summary>
    public const float Farthest = Offing * TS + TS / 2, Inland = 46;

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

    /// <summary>What has changed in its reach since it was made: nothing; something farther out that keeps the waves from it; something that stands in it or right beside it (its shore is as it was); or its ground.</summary>
    public int Stale { get; set; }
    public const int Fresh = 0, StaleWaves = 1, StaleThings = 2, StaleGround = 3;

    /// <summary>Goes up each time it is made again, so that who has copied from it knows.</summary>
    public int Version { get; private set; }

    /// <summary>For every pixel: how far it lies from the shore, above 0 in the sea and below 0 on the land.</summary>
    public float[] Shore { get; private set; } = [];

    /// <summary>For every pixel the sea may cover: its colour with no wave on it.</summary>
    public uint[] Body { get; private set; } = [];

    /// <summary>For every pixel: how open the sea is (0 in the shallows, 100 on the shelf, 200 in the deep, and between where they meet); and what Aux says.</summary>
    public byte[] Open { get; private set; } = [];
    public byte[] Aux { get; private set; } = [];

    /// <summary>For every pixel of sea: the depth its tone is picked by, in sixteenths of a tone (ToneStep to a tone), so that a wave's leaning may pick the next.</summary>
    public byte[] Tone { get; private set; } = [];
    public const int ToneStep = 16;

    /// <summary>For every pixel the sea may cover: how far its water is of a coast of its own (SeaLook.Coasts), 255 wholly; only if any of it is. And which of them it is.</summary>
    public int Coast { get; private set; } = -1;
    public byte[] Chill { get; private set; } = [];
    public bool Chills { get; private set; }

    /// <summary>For every corner of its tiles (one more than its tiles each way): which way the open sea lies from there, a length of 127.</summary>
    public sbyte[] WayX { get; } = new sbyte[(Size + 1) * (Size + 1)];
    public sbyte[] WayY { get; } = new sbyte[(Size + 1) * (Size + 1)];

    int step;

    /// <summary>About how long the last step of its making took, by what there was in it to be done: 1 is a millisecond on a slow machine. A frame takes on so much and no more, so the many steps that have little to do go by quickly.</summary>
    public float Cost { get; private set; }

    // What of it is made anew: all of it (StaleGround), or only what a change of that kind touches.
    int anew;

    /// <summary>What a chunk is made in: the tiles round it and its shore in the making. One serves every chunk of a sea, since they are made one after another.</summary>
    public sealed class Work
    {
        // By tile, its own and Margin more each way: which kind of the sea it is (-1 for land), whether a wall stands on it, whether a wall or a floor covers it, and whether the sea may run up it.
        public readonly sbyte[] Kind = new sbyte[Side * Side];
        public readonly bool[] Rock = new bool[Side * Side], Covered = new bool[Side * Side], Runs = new bool[Side * Side];

        // And whether a thing stands in the sea there that is no wall and stops feet: a rock. The sea breaks at its foot, which is smaller than its tile. And how much of a wave comes to what stands there.
        public readonly bool[] Stone = new bool[Side * Side];
        public readonly ushort[] Things = new ushort[Side * Side];

        // And whether its shallows are of the colder shore.
        public readonly bool[] Cold = new bool[Side * Side];
        public int Coast = -1;
        public bool AnyCold => Coast >= 0;

        // And by tile, its own and one more each way: how much of the shallows round it are, from 0 to 1.
        public readonly float[] Colder = new float[(Size + 2) * (Size + 2)];
        public readonly float[] Front = new float[Side * Side];

        // By tile, its own and one more each way: how far its middle lies from the shore, as far as Outer tiles and as far as Offing; from the shelf's edge and from the deep's; in pixels. And by tile of all it reads: how many tiles east or
        // west of it the nearest of the land lies, and the nearest of the sea.
        public readonly float[] Real = new float[(Size + 2) * (Size + 2)], Far = new float[(Size + 2) * (Size + 2)], Shelf = new float[(Size + 2) * (Size + 2)], Deep = new float[(Size + 2) * (Size + 2)];

        // By pixel, its own and Band tiles more each way: what is sea, and how far each lies from where sea and land meet, inside and outside.
        public readonly bool[] Mask = new bool[Wide * Wide];
        public readonly float[] In = new float[Wide * Wide], Out = new float[Wide * Wide];

        public readonly int[] ToLand = new int[Side * Side], ToSea = new int[Side * Side];

        public readonly bool[] Tile = new bool[TS * TS];

        // By pixel, its own and Rim tiles more each way: which rock covers it, which edge it is, and how far across and down the nearest covered one lies. The box they lie in. And a tile of wall, painted to be read; and where what is a thing meets the water.
        public readonly byte[] Whose = new byte[Broad * Broad];
        public readonly ushort[] EdgeOf = new ushort[Broad * Broad];
        public readonly sbyte[] ToX = new sbyte[Broad * Broad], ToY = new sbyte[Broad * Broad];
        public int X0, Y0, X1, Y1;
        public readonly PixelCanvas Block = new(TerrainPainter.BlockWidth, TerrainPainter.BlockHeight);
        public readonly Waterlines Lines = new();

        // By cell of four pixels, its own and Margin tiles more each way: how far it lies from what stands in the sea. And by point of the wave map: how much of a wave comes there, how much later, how near before rock it is, and how much farther out than its shore says.
        public readonly float[] Clear = new float[Cells * Cells], ComersAt = new float[Points * Points], LateAt = new float[Points * Points], AheadAt = new float[Points * Points], FartherAt = new float[Points * Points];
    }

    /// <summary>Begins it for a chunk of the world: nothing of it is ready until Make says so.</summary>
    public void Begin(int cx, int cy)
    {
        (Cx, Cy, Ready, Dry, Stale, step, anew, Meets) = (cx, cy, false, false, Fresh, 0, StaleGround, false);
    }

    /// <summary>Begins it again where it is, after a change: with only what stands in it changed its shore is kept, and with only something farther out its bed too. It is whole as it was until Make says it is whole anew.</summary>
    public void BeginAgain()
    {
        (anew, step, Stale) = (Ready && !Dry ? Stale : StaleGround, 0, Fresh);
        remaking = true;
    }

    /// <summary>True while it is being made again in place: it may still be painted from as it was.</summary>
    bool remaking;
    public bool Making => step > 0 || remaking;

    /// <summary>True if it may be painted from as it is: nothing has changed in its reach, or only something farther out that keeps the waves from it, which it is made to know in its turn.</summary>
    public bool Serves => Stale <= StaleWaves && (!Making || anew == StaleWaves);

    // The steps of its making: the tiles; the shore's rows of tiles, one each; how far every pixel is from it, in two; what stands in it, in three; its own rows of tiles, one each; and where anything keeps the waves from it, their map.
    // No step takes long, so that a frame that makes one is no longer than another.
    const int MaskSteps = Size + 2 * Band, RocksFrom = MaskSteps + 3, BodyFrom = RocksFrom + 3, WavesFrom = BodyFrom + Size;

    /// <summary>
    /// Does the next step of its making. False if the world round it is not all there yet, so that nothing was done; else true, and Ready says whether that was the last step.
    /// </summary>
    public bool Make(World world, SeaLook look, Work work)
    {
        Cost = 0.1f;
        if (step == 0)
        {
            if (!Read(world, look, work)) return false;
            if (Dry)
            {
                Done();
                return true;
            }
            Cost = 1.2f;
            if (Shore.Length == 0) (Shore, Body, Open, Aux, Near, Tone) = (new float[Px * Px], new uint[Px * Px], new byte[Px * Px], new byte[Px * Px], new byte[Px * Px], new byte[Px * Px]);
            Fields(work);
            Meets = AnyMet(work);
            if (Meets && Comers.Length == 0) (Comers, Late, Ahead, Farther, EdgeAt) = (new byte[Px * Px], new byte[Px * Px], new byte[Px * Px], new byte[Px * Px], new ushort[Px * Px]);
            (Chills, Coast) = (work.AnyCold, work.Coast);
            if (Chills && Chill.Length == 0) Chill = new byte[Px * Px];
            step = anew == StaleWaves ? WavesFrom : anew == StaleThings ? RocksFrom : 1;
            if (!Meets && step == WavesFrom) Done();
            return true;
        }
        if (step <= MaskSteps) Cost += 0.16f * Mask(world, work, step - 1 - Band);
        else if (step == MaskSteps + 1)
        {
            Sound(work);
            Cost = 1.9f;
        }
        else if (step == MaskSteps + 2)
        {
            Fathom(work);
            Cost = 2.3f;
        }
        else if (step == RocksFrom)
        {
            if (Footing(world, work))
            {
                Nearest(work, down: true);
                Cost = 1.2f;
            }
        }
        else if (step == RocksFrom + 1)
        {
            if (work.X1 >= 0)
            {
                Nearest(work, down: false);
                Cost = 1;
            }
        }
        else if (step == RocksFrom + 2)
        {
            Shores(work);
            if (work.X1 >= 0) Cost = 1;
        }
        else if (step < WavesFrom) Cost += 0.045f * Lay(look, work, step - BodyFrom);
        else
        {
            Waves(work, step - WavesFrom);
            Cost = 1;
        }
        if (step == (Meets ? WavesFrom + WaveSteps : WavesFrom) - 1)
        {
            Done();
            return true;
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
        (Unsure, w.Coast) = (false, -1);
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
                    (w.Kind[k], w.Rock[k], w.Covered[k], w.Stone[k], w.Cold[k]) = ((sbyte)edge, false, false, false, false);
                    continue;
                }
                ushort ground = chunk.Tiles(TileLayer.Ground)[at];
                int kind = look.KindOf(ground);
                int coast = kind == 0 ? look.CoastOf(ground) : -1;
                if (coast >= 0 && w.Coast < 0) w.Coast = coast;
                w.Cold[k] = coast >= 0;
                bool rock = chunk.Tiles(TileLayer.Wall)[at] != Tiles.None;
                (w.Kind[k], w.Rock[k], w.Covered[k]) = ((sbyte)kind, rock, rock || chunk.Tiles(TileLayer.Floor)[at] != Tiles.None);
                ushort thing = chunk.Tiles(TileLayer.Object)[at];
                (w.Stone[k], w.Things[k]) = (kind >= 0 && !w.Covered[k] && Tiles.Of(thing) is { Blocks: true, Sunk: false }, thing);
                any |= kind >= 0 && lx >= -2 && ly >= -2 && lx < Size + 2 && ly < Size + 2;
            }
        }
        Dry = !any;
        return true;
    }

    // What is told by the tile: how far each tile's middle lies from the shore and from where two kinds of sea meet; which way the open sea lies at each corner; and where the sea may run up the land.
    void Fields(Work w)
    {
        Outward(w);
        for (int ly = -1; ly <= Size; ly++)
            for (int lx = -1; lx <= Size; lx++)
            {
                w.Far[C(lx, ly)] = Math.Clamp(w.Real[C(lx, ly)], -Farthest, Farthest);
                w.Shelf[C(lx, ly)] = Away(w, lx, ly, 1, 4);
                w.Deep[C(lx, ly)] = Away(w, lx, ly, 2, 4);
            }
        if (w.AnyCold)
            for (int ly = -1; ly <= Size; ly++)
                for (int lx = -1; lx <= Size; lx++) w.Colder[C(lx, ly)] = ColderAt(w, lx, ly);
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

    // How far the middle of each tile lies from the nearest of the land, in pixels, as far as Outer tiles (for a tile of the land, below 0, from the nearest of the sea): first along each row, then across the rows.
    static void Outward(Work w)
    {
        const int none = 99;
        for (int ly = -Margin; ly < Size + Margin; ly++)
        {
            int land = none, sea = none;
            for (int lx = -Margin; lx < Size + Margin; lx++)
            {
                int k = T(lx, ly);
                (land, sea) = w.Kind[k] < 0 ? (0, sea + 1) : (land + 1, 0);
                (w.ToLand[k], w.ToSea[k]) = (land, sea);
            }
            (land, sea) = (none, none);
            for (int lx = Size + Margin - 1; lx >= -Margin; lx--)
            {
                int k = T(lx, ly);
                (land, sea) = w.Kind[k] < 0 ? (0, sea + 1) : (land + 1, 0);
                (w.ToLand[k], w.ToSea[k]) = (Math.Min(w.ToLand[k], land), Math.Min(w.ToSea[k], sea));
            }
        }
        for (int ly = -1; ly <= Size; ly++)
            for (int lx = -1; lx <= Size; lx++)
            {
                bool own = w.Kind[T(lx, ly)] >= 0;
                int[] along = own ? w.ToLand : w.ToSea;
                float best = Outer * TS + TS / 2;
                best *= best;
                for (int oy = -Outer; oy <= Outer; oy++)
                {
                    float ax = Math.Max(along[T(lx, ly + oy)] * TS - TS / 2, 0), ay = Math.Max(Math.Abs(oy) * TS - TS / 2, 0);
                    best = Math.Min(best, ax * ax + ay * ay);
                }
                w.Real[C(lx, ly)] = own ? MathF.Sqrt(best) : -MathF.Sqrt(best);
            }
    }

    // How far the middle of a tile lies from the nearest tile on the other side of a line, in pixels, as far as `reach` tiles: above 0 for a tile at or past the line. The line is where the sea's kind of that number begins.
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
