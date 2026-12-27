// What stands in a sea chunk, to the pixel (decision 0167; SeaChunk.cs is the hub): which of the water it covers with its foot, how far every pixel near it lies from that and which way, and its edge toward the open sea, where the waves
// strike it. A rock that is a thing, and a wall, each say so themselves by the picture they are drawn with (Art/Waterline.cs), so the sea breaks where they are seen to stand in it, and not where their tiles end.
//
// It is made once, when the chunk is, and then only read.

using System.Runtime.InteropServices;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class SeaChunk
{
    /// <summary>For every pixel: how near the nearest thing that stands in it is, in eighths of a pixel (255 for none near).</summary>
    public byte[] Near { get; private set; } = [];

    /// <summary>For every pixel within EdgeTo of rock: which of the chunk's edges is the nearest, by its number from 1 (0 where there is none so near). It holds nothing if the chunk has no wave map (Meets).</summary>
    public ushort[] EdgeAt { get; private set; } = [];
    public const int EdgeTo = 26;

    /// <summary>The edges of everything that stands in the chunk or so near that it matters there, one rock's after another's; and the rocks that stand on the chunk's own tiles.</summary>
    public List<SeaEdge> Edges { get; } = [];
    public List<SeaRock> Rocks { get; } = [];

    // The tiles those stand on, by their numbers from 1.
    readonly List<(int TileX, int TileY)> standing = [];
    readonly List<SeaRock> rocks = [];

    // The pixels that are looked at: the chunk's own and those of two tiles more each way, since what stands there reaches in.
    const int Rim = 2, Broad = (Size + 2 * Rim) * TS;

    // What covers a pixel: nothing, boards laid on the water (the sea laps at them, but goes on below), or the rock whose number that is, from 1.
    const byte Bare = 0, Boards = 255;

    // How far a nearest place is looked for, in pixels; and what is written where there is none.
    const int Looked = 31, None = 127;

    // Lays the foot of everything that stands in the sea in and round the chunk; says whether there is anything.
    bool Footing(World world, Work w)
    {
        Array.Clear(w.Whose);
        standing.Clear();
        rocks.Clear();
        (w.X0, w.Y0, w.X1, w.Y1) = (Broad, Broad, -1, -1);
        for (int ly = -Rim - 2; ly < Size + Rim + 2; ly++)
            for (int lx = -Rim - 2; lx < Size + Rim + 2; lx++)
            {
                int k = T(lx, ly);
                if (w.Stone[k]) Thing(w, k, lx, ly);
                else if (w.Rock[k]) Wall(world, w, k, lx, ly);
                else if (w.Covered[k] && w.Kind[k] >= 0)
                    for (int y = 0; y < TS; y++)
                        for (int x = 0; x < TS; x++) Cover(w, lx * TS + x, ly * TS + y, Boards);
            }
        return w.X1 >= 0;
    }

    void Thing(Work w, int k, int lx, int ly)
    {
        (Waterline line, int across, int tile) = w.Lines.At(w.Things[k], Cx * Size + lx, Cy * Size + ly);
        byte number = Numbered(lx + tile, ly);
        int footX = lx * TS + TS / 2 + across, footY = (ly + 1) * TS;
        for (int y = line.Top; y < line.Top + line.High; y++)
            for (int x = line.Left; x < line.Left + line.Wide; x++)
                if (line.Covers(x, y)) Cover(w, footX + x, footY + y, number);
    }

    // A tile of a wall that has the sea beside it: by its own picture, whose top lies half a tile up the screen from its tile.
    void Wall(World world, Work w, int k, int lx, int ly)
    {
        bool sea = false;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++) sea |= w.Kind[k + oy * Side + ox] >= 0 && !w.Rock[k + oy * Side + ox];
        if (!sea && w.Kind[k] < 0) return;
        byte number = Numbered(lx, ly);
        int tx = Cx * Size + lx, ty = Cy * Size + ly;
        bool faced = !w.Rock[k + Side];
        TerrainPainter.PaintWalls(world, w.Block, tx, ty, tx, ty, tx, ty);
        ReadOnlySpan<uint> pixels = w.Block.Pixels;
        for (int x = 0; x < TS; x++)
        {
            int high = 0, low = w.Block.Height - 1;
            while (high <= low && pixels[high * TS + x] >> 24 < 200) high++;
            while (low >= high && pixels[low * TS + x] >> 24 < 200) low--;
            // (A wall with a face ends in front where the face does; one with a wall south of it runs on into that.)
            if (high > low) continue;
            for (int y = Math.Min(high, TS - 1); y <= (faced ? low - Look.TopRise : TS - 1); y++) Cover(w, lx * TS + x, ly * TS + y, number);
        }
    }

    // The number of the rock that stands on a tile, from 1: the last that there is room for speaks for all after it.
    byte Numbered(int lx, int ly)
    {
        for (int n = standing.Count - 1; n >= 0; n--)
            if (standing[n] == (lx, ly)) return (byte)(n + 1);
        if (standing.Count < Boards - 1) standing.Add((lx, ly));
        return (byte)standing.Count;
    }

    static void Cover(Work w, int x, int y, byte what)
    {
        (x, y) = (x + Rim * TS, y + Rim * TS);
        if (x < 0 || y < 0 || x >= Broad || y >= Broad || (what == Boards && w.Whose[y * Broad + x] != Bare)) return;
        w.Whose[y * Broad + x] = what;
        (w.X0, w.Y0, w.X1, w.Y1) = (Math.Min(w.X0, x), Math.Min(w.Y0, y), Math.Max(w.X1, x), Math.Max(w.Y1, y));
    }

    // How far, and which way, the nearest covered pixel lies from each that is within reach of one: each pixel asks those beside it that were asked before, once going down and once going up.
    static void Nearest(Work w, bool down)
    {
        int x0 = Math.Max(1, w.X0 - Looked - 1), x1 = Math.Min(Broad - 2, w.X1 + Looked + 1), y0 = Math.Max(1, w.Y0 - Looked - 1), y1 = Math.Min(Broad - 2, w.Y1 + Looked + 1);
        sbyte[] toX = w.ToX, toY = w.ToY;
        if (down)
        {
            Array.Fill(toX, (sbyte)None);
            Array.Fill(toY, (sbyte)None);
            for (int i = 0; i < w.Whose.Length; i++)
                if (w.Whose[i] != Bare) (toX[i], toY[i]) = (0, 0);
        }
        int step = down ? 1 : -1;
        for (int y = down ? y0 : y1; down ? y <= y1 : y >= y0; y += step)
        {
            for (int x = down ? x0 : x1; down ? x <= x1 : x >= x0; x += step)
            {
                int i = y * Broad + x;
                if ((toX[i] | toY[i]) == 0) continue;
                int bx = toX[i], by = toY[i], best = bx * bx + by * by;
                Ask(toX, toY, i - step, -step, 0, ref bx, ref by, ref best);
                Ask(toX, toY, i - step * Broad, 0, -step, ref bx, ref by, ref best);
                Ask(toX, toY, i - step * Broad - 1, -1, -step, ref bx, ref by, ref best);
                Ask(toX, toY, i - step * Broad + 1, 1, -step, ref bx, ref by, ref best);
                (toX[i], toY[i]) = ((sbyte)bx, (sbyte)by);
            }
            for (int x = down ? x1 : x0; down ? x >= x0 : x <= x1; x -= step)
            {
                int i = y * Broad + x, bx = toX[i], by = toY[i], best = bx * bx + by * by;
                if (best == 0) continue;
                Ask(toX, toY, i + step, step, 0, ref bx, ref by, ref best);
                (toX[i], toY[i]) = ((sbyte)bx, (sbyte)by);
            }
        }
    }

    static void Ask(sbyte[] toX, sbyte[] toY, int beside, int ox, int oy, ref int bx, ref int by, ref int best)
    {
        if (toX[beside] == None) return;
        int x = toX[beside] + ox, y = toY[beside] + oy, far = x * x + y * y;
        if (far < best && far <= Looked * Looked) (bx, by, best) = (x, y, far);
    }

    // What the painting asks of each of the chunk's own pixels; and the edges of what stands on the chunk's own tiles.
    void Shores(Work w)
    {
        Rocks.Clear();
        Edges.Clear();
        if (Meets) Array.Clear(EdgeAt);
        if (w.X1 < 0)
        {
            Array.Fill(Near, (byte)255);
            return;
        }
        if (Meets)
        {
            Array.Clear(w.EdgeOf);
            for (int n = 0; n < standing.Count; n++) Edge(w, (byte)(n + 1), standing[n].TileX, standing[n].TileY);
        }
        for (int y = 0; y < Px; y++)
        {
            for (int x = 0; x < Px; x++)
            {
                int i = y * Px + x, n = (y + Rim * TS) * Broad + x + Rim * TS;
                Near[i] = 255;
                int tx = w.ToX[n], ty = w.ToY[n];
                if (tx == None) continue;
                float off = MathF.Sqrt(tx * tx + ty * ty);
                // (To the edge of the nearest pixel, not to its middle.)
                Near[i] = off <= 0 ? (byte)0 : (byte)Math.Min(255, (int)MathF.Round((off - 0.5f) * 8));
                if (!Meets || off <= 0 || off >= EdgeTo) continue;
                // The pixel of the edge that lies on this side of the nearest covered one.
                int at = n + ty * Broad + tx, best = int.MaxValue;
                for (int j = -1; j <= 1; j++)
                    for (int k = -1; k <= 1; k++)
                    {
                        ushort edge = w.EdgeOf[at + j * Broad + k];
                        int far = (tx + k) * (tx + k) + (ty + j) * (ty + j);
                        if (edge != 0 && far < best) (best, EdgeAt[i]) = (far, edge);
                    }
            }
        }
    }

    // The edge of one of them: every pixel of open water that touches it.
    void Edge(Work w, byte number, int lx, int ly)
    {
        int from = Edges.Count;
        float left = float.MaxValue, top = float.MaxValue, right = float.MinValue, bottom = float.MinValue;
        for (int y = Math.Max(3, (ly + Rim - 2) * TS); y < Math.Min(Broad - 3, (ly + Rim + 1) * TS + 4); y++)
            for (int x = Math.Max(3, (lx + Rim - 1) * TS); x < Math.Min(Broad - 3, (lx + Rim + 3) * TS); x++)
            {
                int n = y * Broad + x;
                if (w.Whose[n] != Bare || (w.Whose[n - 1] != number && w.Whose[n + 1] != number && w.Whose[n - Broad] != number && w.Whose[n + Broad] != number)) continue;
                int ox = x - Rim * TS, oy = y - Rim * TS;
                if (w.Kind[T(Engine.Num.FloorDiv(ox, TS), Engine.Num.FloorDiv(oy, TS))] < 0) continue;
                // Straight out: away from the middle of what is covered round it.
                int awayX = 0, awayY = 0;
                for (int j = -3; j <= 3; j++)
                    for (int i = -3; i <= 3; i++)
                        if (w.Whose[n + j * Broad + i] is not (Bare or Boards)) (awayX, awayY) = (awayX - i, awayY - j);
                float length = MathF.Sqrt(awayX * awayX + awayY * awayY);
                if (length < 1) continue;
                (float wayX, float wayY) = Way(ox + 0.5f, oy + 0.5f);
                float outX = awayX / length, outY = awayY / length, square = outX * wayX + outY * wayY;
                if (Edges.Count >= ushort.MaxValue || Shore[Math.Clamp(oy, 0, Px - 1) * Px + Math.Clamp(ox, 0, Px - 1)] + (ox - Math.Clamp(ox, 0, Px - 1)) * wayX + (oy - Math.Clamp(oy, 0, Px - 1)) * wayY <= 0) continue;
                float px = Cx * Px + ox + 0.5f, py = Cy * Px + oy + 0.5f;
                // (How far out it lies the wave map says: Weigh.)
                Edges.Add(new SeaEdge { X = px, Y = py, OutX = outX, OutY = outY, Square = square, Phase = OpenSea.PhaseAt(px, py) });
                w.EdgeOf[n] = (ushort)Edges.Count;
                (left, top, right, bottom) = (MathF.Min(left, px), MathF.Min(top, py), MathF.Max(right, px), MathF.Max(bottom, py));
            }
        if (Edges.Count == from) return;
        rocks.Add(new SeaRock { From = from, Count = Edges.Count - from, Base = Cy * Px + (ly + 1) * TS, Left = left, Top = top, Right = right, Bottom = bottom, TileX = lx, TileY = ly, Broad = (int)MathF.Max(right - left, bottom - top) });
    }

    // How far a place lies from the shore, in the chunk's own pixels, once the wave map is made: beside the chunk, by the nearest of its own and how far out from that it is.
    float ShoreAt(float x, float y, float wayX, float wayY)
    {
        int px = Math.Clamp((int)MathF.Floor(x), 0, Px - 1), py = Math.Clamp((int)MathF.Floor(y), 0, Px - 1);
        return Shore[py * Px + px] + Farther[py * Px + px] * 0.5f + (x - px - 0.5f) * wayX + (y - py - 0.5f) * wayY;
    }

    // What the wave map says of the rocks and of their edges, once it is known: how far out each is, how much of a wave comes to it, and how much later.
    void Weigh(Work w)
    {
        Span<SeaEdge> edges = CollectionsMarshal.AsSpan(Edges);
        Rocks.Clear();
        foreach (SeaRock found in rocks)
        {
            SeaRock rock = found with { Fore = found.From };
            float comes = OpenSea.StoodBy((byte)(255 * w.Front[T(rock.TileX, rock.TileY)] + 0.5f)), broad = Math.Clamp(0.50f + rock.Broad / 44f, 0, 1);
            for (int k = rock.From; k < rock.From + rock.Count; k++)
            {
                ref SeaEdge edge = ref edges[k];
                float x = edge.X - Cx * Px, y = edge.Y - Cy * Px;
                int i = Math.Clamp((int)y, 0, Px - 1) * Px + Math.Clamp((int)x, 0, Px - 1);
                (float wayX, float wayY) = Way(x, y);
                float shore = ShoreAt(x, y, wayX, wayY);
                (edge.FootX, edge.FootY) = ((int)MathF.Floor(edge.X - wayX * shore), (int)MathF.Floor(edge.Y - wayY * shore));
                edge.At = shore - Late[i] * 0.25f;
                // On the side a wave comes in on, what of it comes to that very place counts (a rock may stand close before another); round the back, what came to the rock.
                float there = OpenSea.StoodBy(Comers[i]), fore = Math.Clamp((edge.Square + 0.2f) * 2.5f, 0, 1);
                edge.Comes = comes + (there - comes) * fore;
                edge.Takes = there * broad * Math.Clamp(0.14f + 0.86f * edge.Square, 0, 1);
                if (edge.Takes > edges[rock.Fore].Takes) rock.Fore = k;
            }
            if (rock.TileX >= 0 && rock.TileY >= 0 && rock.TileX < Size && rock.TileY < Size) Rocks.Add(rock);
        }
    }
}
