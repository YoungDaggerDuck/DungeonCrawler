// The front of natural rock, carved before it is coloured (decision 0190). The walls' hub is TerrainPainter.Walls.cs.
//
// For every pixel of a front, and some to each side of it, it is worked out how far out the rock stands there and which way it faces: a Carving. Two sorts of rock carve one, rock that is one mass and has broken (TerrainPainter.Mass.cs) and rock of stones that lie among each other (TerrainPainter.Faces.cs).
// From it, here, how shut in each place is and how much of the light gets to it. Only then is the pixel painted: the colour of the stuff alone (StuffLook.cs), and beside it, in the wall's relief, all that light has to know (Relief.cs). So one picture is lit from whichever side the torch is on.
//
// A front is FrontHigh rows, of which Look.FrontRise lie over the wall's own tile; over it BandHigh rows of the wall's top are seen; and what sits half sunk in the ground before it lies up to Look.FootOver rows over the edge of the tile.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>How many rows of a front of natural rock are seen, and of the band of top above it.</summary>
    const int FrontHigh = TS + Look.FrontRise, BandHigh = Look.TopRise - Look.FrontRise;

    // What is carved of a front: as many pixels to each side of its tile, over its top line and under its foot.
    const int CarveSide = 4, CarveOver = 7, CarveWide = TS + 2 * CarveSide, CarveHigh = CarveOver + FrontHigh + Look.FootOver, CarveCells = CarveWide * CarveHigh;

    // What a carved pixel is of: nothing, a block or a stone, its top seen over its edge, a groove, a stone that sticks in the front, a stone sunk in the ground before it (of the rock's own stuff, or of another).
    const byte NoPart = 0, BlockPart = 1, CapPart = 2, GroovePart = 3, StuckPart = 4, SunkPart = 5, SunkOther = 6;

    readonly ref struct Carving(Span<float> numbers, Span<ushort> whose, Span<byte> parts)
    {
        /// <summary>For every pixel: how far it stands out, how steeply it falls east and south, how light its stuff is; the wall whose rock it is of; and what it is of.</summary>
        public readonly Span<float> Out = numbers[..CarveCells], East = numbers.Slice(CarveCells, CarveCells), South = numbers.Slice(2 * CarveCells, CarveCells), Tone = numbers.Slice(3 * CarveCells, CarveCells);
        public readonly Span<ushort> Whose = whose;
        public readonly Span<byte> Part = parts;

        public void Set(int at, ushort of, byte part, float stands, float east, float south, float tone) => (Whose[at], Part[at], Out[at], East[at], South[at], Tone[at]) = (of, part, stands, east, south, tone);
    }

    static float Of(int x, int y, int salt) => (Hash.Bits(x, y, salt) >> 8) / 16777216f;
    static float Of(int x, int y, int salt, float from, float to) => from + (to - from) * Of(x, y, salt);
    static float Of(int x, int y, int salt, (float From, float To) between) => Of(x, y, salt, between.From, between.To);

    // Value noise, from -1 to 1.
    static float Waver(float x, float y, int salt)
    {
        int ix = (int)MathF.Floor(x), iy = (int)MathF.Floor(y);
        float fx = x - ix, fy = y - iy;
        (fx, fy) = (fx * fx * (3 - 2 * fx), fy * fy * (3 - 2 * fy));
        float a = Of(ix, iy, salt), b = Of(ix + 1, iy, salt), c = Of(ix, iy + 1, salt), d = Of(ix + 1, iy + 1, salt);
        return (a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy - 0.5f) * 2;
    }

    // One of eight ways, the nearest to an angle.
    static (float East, float South) Eighth(float angle)
    {
        float way = MathF.Floor(angle / 0.7853982f + 0.5f) * 0.7853982f;
        return (MathF.Cos(way), MathF.Sin(way));
    }

    // The softer of two brushes: how much each pixel to either side counts.
    static readonly float[] soft = MakeSoft();

    static float[] MakeSoft()
    {
        float[] brush = [.. Enumerable.Range(-3, 7).Select(i => MathF.Exp(-i * i / (2 * 1.3f * 1.3f)))];
        float sum = brush.Sum();
        return [.. brush.Select(b => b / sum)];
    }

    // The eight ways a place may be shut in from, and how far a step that way is.
    static readonly (int X, int Y, float Far)[] ways = [(1, 0, 1), (-1, 0, 1), (0, 1, 1), (0, -1, 1), (1, 1, 1.414f), (-1, 1, 1.414f), (1, -1, 1.414f), (-1, -1, 1.414f)];

    // A front of natural rock: carved, coloured, and its foot in the ground. `cell` and `form` begin at the first row of the wall's cell.
    static void Front(in Around a, int tx, int ty, ushort own, WallLook look, Span<uint> cell, Span<uint> form, int stride)
    {
        Span<float> numbers = stackalloc float[4 * CarveCells];
        Span<ushort> whose = stackalloc ushort[CarveCells];
        Span<byte> parts = stackalloc byte[CarveCells];
        var carved = new Carving(numbers, whose, parts);
        parts.Clear();
        if (look.Mass is { } mass) CarveMass(a, tx, ty, own, mass, carved);
        else CarveStones(a, tx, ty, own, carved);
        ColourFront(a, tx, ty, own, carved, cell, form, stride);
        if (Tiles.IsOre(own)) OreInFront(tx, ty, own, look, carved, cell, form, stride);
    }

    static void ColourFront(in Around a, int tx, int ty, ushort own, in Carving c, Span<uint> cell, Span<uint> form, int stride)
    {
        // How far out the rock stands about each place, softly: what stands out more than that is worn, and light; what less, dark. Across first, then down.
        Span<float> across = stackalloc float[CarveCells];
        for (int v = 0; v < CarveHigh; v++)
            for (int u = CarveSide; u < CarveSide + TS; u++)
            {
                float sum = 0;
                for (int k = -3; k <= 3; k++) sum += soft[k + 3] * Height(c, v * CarveWide + u + k);
                across[v * CarveWide + u] = sum;
            }
        bool freeWest = !a.IsWall(tx - 1, ty), freeEast = !a.IsWall(tx + 1, ty);
        WallLook look = TerrainLooks.Wall(own);
        Span<int> over = stackalloc int[TS]; // how many pixels of the front lie under each, down to its foot
        for (int v = CarveHigh - 1; v >= CarveOver - BandHigh; v--)
            for (int lx = 0; lx < TS; lx++)
            {
                int u = lx + CarveSide, at = v * CarveWide + u, row = v - CarveOver, to = (row + BandHigh) * stride + lx, wx = tx * TS + lx, wy = ty * TS - Look.FrontRise + row;
                byte part = c.Part[at];
                // Down a free end it stands back a little here and there, as its top does.
                if (row < FrontHigh - 3 && (freeWest && lx == 0 || freeEast && lx == TS - 1) && Wobble.Sway(wx, wy) >= 4) part = NoPart;
                else if (part == NoPart && row >= 0 && row < FrontHigh - 6) part = GroovePart; // over a lower block, behind which the next stands
                if (part == NoPart)
                {
                    over[lx] = 0;
                    continue;
                }
                bool sunk = part >= SunkPart;
                int down = over[lx]++;
                StuffLook stuff = c.Part[at] == NoPart || c.Whose[at] == own ? look.Stuff! : TerrainLooks.Wall(c.Whose[at]).Stuff!;
                Rgba tone = (part is StuckPart or SunkOther ? stuff.Other : stuff.Own)[Math.Clamp((int)(c.Tone[at] * 3), 0, 2)];
                if (part == GroovePart || c.Out[at] < 0.3f)
                {
                    cell[to] = Pack(look.Filled is { } pale && GrownShut(wx, wy) is var light and >= 0 ? pale[light] : new Rgba((byte)(tone.R * stuff.Groove.R + 0.5f), (byte)(tone.G * stuff.Groove.G + 0.5f), (byte)(tone.B * stuff.Groove.B + 0.5f)));
                    form[to] = Relief.FlatFront;
                    continue;
                }
                float shut = 0, about = 0;
                foreach ((int dx, int dy, float far) in ways)
                {
                    float most = 0;
                    for (int r = 1; r <= 3; r++)
                    {
                        int nv = v + dy * r, beside = nv * CarveWide + u + dx * r;
                        if ((uint)nv >= CarveHigh) break;
                        if (c.Part[beside] != NoPart) most = Math.Max(most, (c.Out[beside] - c.Out[at]) / (r * far));
                    }
                    shut += most / (0.7f + most);
                }
                for (int k = -3; k <= 3; k++) about += soft[k + 3] * across[Math.Clamp(v + k, 0, CarveHigh - 1) * CarveWide + u];
                float worn = Math.Clamp((c.Out[at] - about) * 0.16f, -0.10f, 0.20f) * 0.30f, dark = MathF.Pow(Math.Clamp(shut / 8 * 1.25f - 0.05f, 0, 1), 0.9f) * (sunk ? 0.35f : 0.56f);
                // Toward its foot it lies more and more in its own shade.
                float q = down + 1.6f * Waver(wx / 5.0f, wy / 5.0f, 0x9A11), shade = sunk ? 1 : q < 1 ? 0.82f : q < 3 ? 0.90f : q < 5.5f ? 0.96f : 1, n = MathF.Sqrt(c.East[at] * c.East[at] + c.South[at] * c.South[at] + 1);
                cell[to] = Pack(Raw(tone));
                form[to] = Relief.Hewn(c.East[at] / n, 1 / n, (0.30f - c.South[at]) / n, (1 + worn) * (1 - dark), shade);
            }
    }

    static float Height(in Carving c, int at) => c.Part[at] == NoPart ? 0 : c.Out[at];

    // A tone of stuff alone as it is painted: as light as it could ever be to look at (Relief.Gain).
    static Rgba Raw(Rgba c) => new((byte)Math.Min(255, c.R * Relief.Gain + 0.5f), (byte)Math.Min(255, c.G * Relief.Gain + 0.5f), (byte)Math.Min(255, c.B * Relief.Gain + 0.5f));
}
