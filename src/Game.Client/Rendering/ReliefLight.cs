// The light on walls, pixel by pixel (decision 0190). A wall's picture has beside each colour which way that pixel faces (Relief.cs, BakedChunk.WallRelief); the field has for four points to a tile how much light there is and where it comes from (LightField.Points.cs). Here the two meet: a picture the size of the view, a dot to an art pixel, clear where no wall is, which the
// renderer lays over the ground's smooth light and multiplies over the world (WorldRenderer.LayLight).
//
// A wall is lit from the floor. A front takes the light at its foot, column by column, and so does the top over it, as far as it leans that way (Relief.FrontBit); any other part of a top takes that of the floor on its side, which the field carries into the rock. What is black in a wall's picture is not looked at: rock is black within, so little of a wall costs anything.
//
// Eight pixels at a time. Relief.On says the same for one, and a test holds the two to each other.

using System.Runtime.Intrinsics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Worlds;

namespace Game.Rendering;

public sealed class ReliefLight
{
    const int TS = World.TS, Fine = LightField.Fine;

    // The light at the foot of a front and that on one row of a top, over a tile's sixteen pixels: red, green, blue, and the way it comes from, east and south.
    readonly float[] foot = new float[5 * TS], row = new float[5 * TS];

    // A picture for each size of a view there has been, so that none is made while one walks.
    readonly Dictionary<(int Wide, int High), PixelCanvas> pictures = [];

    /// <summary>How many tiles of wall the last picture lit.</summary>
    public int Tiles { get; private set; }

    /// <summary>
    /// The light on the walls of some chunks over a view, whose first art pixel is (left, top) of the world. Without a field it is plain light: as a map shows them.
    /// </summary>
    public PixelCanvas Paint(LightField? light, List<BakedChunk> chunks, int left, int top, int wide, int high)
    {
        if (!pictures.TryGetValue((wide, high), out PixelCanvas? picture))
        {
            if (pictures.Count >= 8) pictures.Clear();
            pictures[(wide, high)] = picture = new PixelCanvas(wide, high);
        }
        Span<uint> into = picture.Edit();
        into.Clear();
        Tiles = 0;
        Span<uint> lit = stackalloc uint[TS];
        foreach (BakedChunk chunk in chunks)
        {
            if (chunk.WallRows == 0) continue;
            ReadOnlySpan<uint> colours = chunk.Walls.Pixels, cells = chunk.WallRelief.Cells;
            int stride = chunk.Walls.Width;
            for (int j = 0; j < Chunk.Size; j++)
            {
                int ty = chunk.Cy * Chunk.Size + j, y0 = ty * TS - Look.TopRise - top;
                if ((chunk.WallRows & 1 << j) == 0 || y0 >= high || y0 + TerrainPainter.BlockHeight <= 0) continue;
                for (int i = 0; i < Chunk.Size; i++)
                {
                    int rows = chunk.WallShows[j * Chunk.Size + i], tx = chunk.Cx * Chunk.Size + i, x0 = tx * TS - left;
                    if (rows == 0 || x0 >= wide || x0 + TS <= 0) continue;
                    Tiles++;
                    bool faced = false, front = light != null && light.Foot(tx, ty, foot, out faced);
                    float cave = light?.CaveAt(tx, ty) ?? 0;
                    int from = Math.Max(0, -x0), to = Math.Min(TS, wide - x0);
                    for (int v = Math.Max(0, -y0); v < rows && y0 + v < high; v++)
                    {
                        int at = (j * TerrainPainter.BlockHeight + v) * stride + i * TerrainPainter.BlockWidth;
                        light?.TopRow(tx, ty * TS + v, row);
                        if (front) Brighter(row, foot, faced ? 1 : LightField.Behind(v));
                        Light(cells.Slice(at, TS), colours.Slice(at, TS), light == null ? [] : front ? foot : row, row, cave, lit);
                        lit[from..to].CopyTo(into[((y0 + v) * wide + x0 + from)..]);
                    }
                }
            }
        }
        return picture;
    }

    // A top over a front is at the least as light as that front (LightField.Behind says how far back).
    static void Brighter(float[] row, float[] foot, float share)
    {
        for (int lx = 0; lx < TS; lx++)
        {
            if ((foot[lx] + foot[TS + lx] + foot[2 * TS + lx]) * share <= row[lx] + row[TS + lx] + row[2 * TS + lx]) continue;
            for (int k = 0; k < 3; k++) row[k * TS + lx] = foot[k * TS + lx] * share;
            (row[3 * TS + lx], row[4 * TS + lx]) = (foot[3 * TS + lx], foot[4 * TS + lx]);
        }
    }

    /// <summary>
    /// What the light makes of a row of sixteen pixels: the share of each channel to multiply its colour by. Those of a front take the light of `foot`, any others that of `top`, five rows of sixteen each; with no `foot` they are in plain light. Clear where the colour is clear or black.
    /// </summary>
    public static void Light(ReadOnlySpan<uint> cells, ReadOnlySpan<uint> colours, ReadOnlySpan<float> foot, ReadOnlySpan<float> top, float cave, Span<uint> to)
    {
        Vector256<uint> low = Vector256.Create(255u);
        Vector256<float> one = Vector256<float>.One, zero = Vector256<float>.Zero, unit = Vector256.Create(1 / 63f);
        for (int k = 0; k < TS; k += 8)
        {
            Vector256<uint> colour = Vector256.Create(colours.Slice(k, 8)), seen = ~(Vector256.Equals(colour, Vector256<uint>.Zero) | Vector256.Equals(colour, Vector256.Create(0xFF000000)));
            if (seen == Vector256<uint>.Zero)
            {
                to.Slice(k, 8).Clear();
                continue;
            }
            Vector256<int> cell = Vector256.Create(cells.Slice(k, 8)).AsInt32();
            Vector256<float> hewn = Vector256.ShiftRightArithmetic(Vector256.ShiftLeft(cell, 1), 31).AsSingle();
            Vector256<float> r, g, b, fromEast, fromSouth;
            if (foot.Length > 0)
            {
                Vector256<float> front = Vector256.ShiftRightArithmetic(cell, 31).AsSingle();
                r = Vector256.ConditionalSelect(front, Vector256.Create(foot.Slice(k, 8)), Vector256.Create(top.Slice(k, 8)));
                g = Vector256.ConditionalSelect(front, Vector256.Create(foot.Slice(TS + k, 8)), Vector256.Create(top.Slice(TS + k, 8)));
                b = Vector256.ConditionalSelect(front, Vector256.Create(foot.Slice(2 * TS + k, 8)), Vector256.Create(top.Slice(2 * TS + k, 8)));
                fromEast = Vector256.ConditionalSelect(front, Vector256.Create(foot.Slice(3 * TS + k, 8)), Vector256.Create(top.Slice(3 * TS + k, 8)));
                fromSouth = Vector256.ConditionalSelect(front, Vector256.Create(foot.Slice(4 * TS + k, 8)), Vector256.Create(top.Slice(4 * TS + k, 8)));
            }
            else
            {
                r = g = b = one;
                fromEast = hewn & Vector256.Create(Relief.PlainEast);
                fromSouth = hewn & Vector256.Create(Relief.PlainSouth);
            }

            // (What the floor before a front gives back.)
            Vector256<float> ofFront = Vector256.ShiftRightArithmetic(cell, 31).AsSingle();
            fromEast = Vector256.ConditionalSelect(ofFront, fromEast * (1 - Relief.FromFloor), fromEast);
            fromSouth = Vector256.ConditionalSelect(ofFront, fromSouth * (1 - Relief.FromFloor) + Vector256.Create(Relief.FromFloor), fromSouth);

            Vector256<float> east = Vector256.ConvertToSingle(Vector256.ShiftRightArithmetic(Vector256.ShiftLeft(cell, 25), 25)) * unit, south = Vector256.ConvertToSingle(Vector256.ShiftRightArithmetic(Vector256.ShiftLeft(cell, 18), 25)) * unit;
            Vector256<float> up = Vector256.ConvertToSingle(Vector256.ShiftRightArithmetic(Vector256.ShiftLeft(cell, 11), 25)) * unit;
            Vector256<float> much = Vector256.ConvertToSingle(Vector256.ShiftRightLogical(cell, 21) & Vector256.Create(31)), shade = Vector256.Create(Relief.Deepest) + Vector256.ConvertToSingle(Vector256.ShiftRightLogical(cell, 26) & Vector256.Create(7)) * Relief.ShadeUnit;

            // One that is hewn.
            Vector256<float> along = Vector256.Sqrt(fromEast * fromEast + fromSouth * fromSouth), toward = east * fromEast + south * fromSouth;
            Vector256<float> own = Vector256.Max(zero, east * -0.42f + south * 0.52f + up * 0.74f), round = Vector256.Max(zero, south * 0.55f) + Vector256.Max(zero, up * 0.45f);
            Vector256<float> lit = Vector256.Max(zero, toward * Relief.Along + up * Relief.Above * along);
            Vector256<float> x = much * Relief.MuchUnit * ((own * 0.95f + Vector256.Create(0.35f)) * Relief.Still + (lit + (one - along) * round) * Relief.Given);
            x *= Vector256.Create(Relief.Curve1) + x * (Vector256.Create(Relief.Curve2) + x * Relief.Curve3);
            x += Vector256.Max(zero, Vector256.Create(Relief.Middle) - x) * Relief.Lift;
            x = Vector256.Floor(x * Relief.Front * shade * (1 / Relief.Step) + Vector256.Create(0.5f)) * Relief.Step;
            Vector256<float> cool = Vector256.Min(one, Vector256.Max(zero, one - x)), warm = Vector256.Min(Vector256.Create(1.5f), Vector256.Max(zero, (x - one) * 1.5f)), bare = x * (1 / Relief.Gain);

            // One that is drawn.
            Vector256<float> by = one + toward, broad = Vector256.Floor(by * (1 / Relief.BroadStep) + Vector256.Create(0.5f)) * Relief.BroadStep;
            by = Vector256.Max(zero, Vector256.ConditionalSelect(Vector256.ShiftRightArithmetic(Vector256.ShiftLeft(cell, 2), 31).AsSingle(), broad, by)) * much * (1 / 31f) * shade;

            r *= Vector256.ConditionalSelect(hewn, bare * (one + cool * (Relief.CoolR - 1) + warm * (Relief.WarmR - 1)), by);
            g *= Vector256.ConditionalSelect(hewn, bare * (one + cool * (Relief.CoolG - 1) + warm * (Relief.WarmG - 1)), by);
            b *= Vector256.ConditionalSelect(hewn, bare * (one + cool * (Relief.CoolB - 1) + warm * (Relief.WarmB - 1)), by);
            float said = foot.Length > 0 ? LightField.Said : 255;
            if (cave > 0)
            {
                Kneed(ref r, colour & low, cave);
                Kneed(ref g, Vector256.ShiftRightLogical(colour, 8) & low, cave);
                Kneed(ref b, Vector256.ShiftRightLogical(colour, 16) & low, cave);
            }
            Vector256<uint> packed = Part(r, said) | Vector256.ShiftLeft(Part(g, said), 8) | Vector256.ShiftLeft(Part(b, said), 16) | Vector256.Create(0xFF000000);
            (packed & seen).CopyTo(to.Slice(k, 8));
        }
    }

    // What is light of itself by a flame is less light than its light would make it (LightField.Knee).
    static void Kneed(ref Vector256<float> share, Vector256<uint> tone, float cave)
    {
        Vector256<float> one = Vector256<float>.One, v = Vector256.ConvertToSingle(tone.AsInt32()) * (1 / 255f) * share, x = Vector256.Max(Vector256<float>.Zero, v - Vector256.Create(LightField.Knee)) * (1 / (1 - LightField.Knee));
        Vector256<float> held = one - Vector256.Create(1 - LightField.Knee) / (one + x * (one + x * (Vector256.Create(0.5f) + x * 0.1667f)));
        share *= Vector256.ConditionalSelect(Vector256.GreaterThan(v, Vector256.Create(LightField.Knee)), one + (held / v - one) * cave, one);
    }

    static Vector256<uint> Part(Vector256<float> share, float said) => Vector256.ConvertToInt32(Vector256.Min(share * said + Vector256.Create(0.5f), Vector256.Create(255f))).AsUInt32();
}
