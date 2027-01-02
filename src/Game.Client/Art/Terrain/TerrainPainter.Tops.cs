// A wall's top. The walls' hub is TerrainPainter.Walls.cs.
//
// Of every rock's top some six pixels are seen, in from the edge it shows, open ground or the top line of a front; from there it goes down in steps, a pixel each, to black: what is inside rock and is not seen (Shown; decisions 0023 and 0190; the
// owner, 28 December 2026: "still want to keep the black ridge on top", "Should match across different blocks!", "And the black inner is gone?"). The same rule holds for the smallest rock: a single block is seen whole, a wall one block broad has a dark
// seam, four that stand together a little black.
//
// It is painted in the language of its front (he, of a day of flat slabs in a row: "Tops still need a fat overhaul"): slabs of rock, each of a tone of its own and lying a little aslant, so that light from one side makes one lighter than the next, a crack
// between some of them; an edge that goes in and out, round at its corners, worn; and over a front a line of the rock's lightest tone, where the edge catches the light.
//
// A top is lit by the brightest floor beside it (LightField.LightTops), and its two edge lines turn a little to the side they are on. What grows on a rock or lies on it lies over the stones (TerrainPainter.Cover.cs); grass ends in blades.
//
// Rock that is painted as one rock (deeprock, sandstone, marble), slate and basalt in columns have tops of their own (TerrainPainter.Rock.cs, TerrainPainter.Slate.cs, TerrainPainter.Columns.cs), over fronts as high as these.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How far a front's own line may lie under the wall's line: its blocks are not all as high.
    const int LineUnder = 4;

    // The rows of a wall's top that show and are not painted yet: the whole square, or what is seen of it over a front.
    static void WornTop(in Around a, int tx, int ty, ushort own, bool faced, Span<uint> cell, Span<uint> form, int stride)
    {
        int rows = faced ? BandHigh + LineUnder : TS;
        uint dark = Pack(Palette.Void);
        NearOpen(a, tx, ty, out int open, out int faces);
        if (open == 0)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock: all dark
            return;
        }
        int opens = Opens(a, tx, ty);
        if (faced) opens &= ~(South | SouthWest | SouthEast); // its near edge is the front's
        else
        {
            // Beside the front of a wall, the ground across the corner below is behind that front: the top does not turn round that corner.
            if (a.IsFaced(tx - 1, ty)) opens = (opens | HalfWest) & ~SouthWest;
            if (a.IsFaced(tx + 1, ty)) opens = (opens | HalfEast) & ~SouthEast;
        }
        Span<int> edgeSpace = stackalloc int[4 * 25], line = stackalloc int[TS];
        ReadOnlySpan<int> edges = edgeSpace[..Edges(open, faces, edgeSpace)];
        // The row in which the front begins under each column: this wall's, or that of the one south of it.
        bool faceBelow = !faced && a.IsFaced(tx, ty + 1);
        for (int lx = 0; lx < TS; lx++)
        {
            line[lx] = faced ? BandHigh : faceBelow ? TS + BandHigh : FarAway;
            for (int v = 0; faced && v < rows; v++)
                if (cell[v * stride + lx] != 0)
                {
                    line[lx] = v;
                    break;
                }
        }
        WallLook look = TerrainLooks.Wall(own);
        bool grass = look.Cover is { Teeth: > 0 }, soft = look.Cover is { Soft: true }, thin = OneBroad(a, tx, ty);
        int beside = opens & ~(HalfWest | HalfEast), x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        for (int v = 0; v < rows; v++)
        {
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int at = v * stride + lx, wx = x0 + lx, wy = y0 + v;
                if (faced && v >= line[lx]) continue;
                int far = Far(2 * lx + 1, 2 * v + 1, edges, out int towardX, out int towardY);
                float length = MathF.Sqrt(towardX * towardX + towardY * towardY) + 0.001f, ex = towardX / length, ey = towardY / length, seen = Shown(far / 8f + 0.7f * Waver(wx / 6.0f, wy / 6.0f, 0x71D1), thin);
                if (soft && (thin || !TwoBroad(a, tx, ty))) seen = 1; // (snow on a wall one block broad lies over all of it, round its corners too)
                Slab(wx, wy, out int slab, out float joint);

                // Clear, past the outline: what is behind shows. It goes in and out, and in where two slabs meet; and grass ends in blades.
                int clear = !faced ? Depth(lx, v, beside, CornerRadius) : (opens & North) != 0 ? ShoulderDepth(lx, v, opens) : Deep;
                bool sideways = Math.Abs(ex) > Math.Abs(ey);
                if (clear != Deep)
                {
                    clear -= grass ? (int)(8 * (2.4f - Blade(sideways ? wy : wx, (sideways ? tx : ty) * 5 + (towardX > 0 || towardY > 0 ? 1 : 2)))) : Wobble.Sway(wx, wy) + (joint < 0.8f && !soft ? 7 : 0);
                    if (clear <= 0) continue;
                }
                if (seen <= 0)
                {
                    cell[at] = dark;
                    continue;
                }
                // Its own edge: over a front, or where it falls off toward open ground.
                bool over = line[lx] != FarAway && v == line[lx] - 1, brim = !over && Math.Min(clear, Depth(lx, v, opens, CornerRadius)) is var into && into < 12;
                TopPixel(look, wx, wy, over ? 0.5f : soft ? far / 8f + 0.9f * Waver(wx / 5.0f, wy / 5.0f, 0x71D2) : brim ? 1 : 9, over ? 0 : ex, over ? 1 : ey, over, brim, slab, joint, out cell[at], out form[at]);
                if (seen < 1) cell[at] = Pack(soft ? Chilled(Rgba.Unpack(cell[at]), seen) : Dimmed(Rgba.Unpack(cell[at]), seen));
            }
        }
    }

    // How much of a top's own light is left so many pixels in from its edge: all of it for some five; then it goes down by steps, a pixel each, to the black. So broad rock is black within, and in a thin wall there is no more than a dark seam.
    // (`thin`: the wall is one block broad here, with open ground on two sides that face each other. It never gets darker than a seam.)
    static float Shown(float far, bool thin) => thin && far > 6.2f ? 0.60f : far < 5.2f ? 1 : far < 6.2f ? 0.76f : far < 7.2f ? 0.55f : far < 8.2f ? 0.38f : far < 9.2f ? 0.24f : far < 10.2f ? 0.13f : 0;

    // Whether a wall is of rock two blocks broad each way.
    static bool TwoBroad(in Around a, int tx, int ty)
    {
        for (int dy = -1; dy <= 0; dy++) for (int dx = -1; dx <= 0; dx++) if (a.IsWall(tx + dx, ty + dy) && a.IsWall(tx + dx + 1, ty + dy) && a.IsWall(tx + dx, ty + dy + 1) && a.IsWall(tx + dx + 1, ty + dy + 1)) return true;
        return false;
    }

    static bool OneBroad(in Around a, int tx, int ty) => !a.IsWall(tx - 1, ty) && !a.IsWall(tx + 1, ty) || !a.IsWall(tx, ty - 1) && !a.IsWall(tx, ty + 1);

    // The slab of a top a place lies in, and how far the place is from the next one, in pixels. Slabs are some nine pixels by seven, no two alike.
    static void Slab(int wx, int wy, out int which, out float joint)
    {
        const float wide = 9.5f, high = 7.0f;
        float x = wx + 0.5f, y = wy + 0.5f, best = float.MaxValue, second = float.MaxValue;
        int i0 = (int)MathF.Floor(x / wide), j0 = (int)MathF.Floor(y / high);
        which = 0;
        for (int j = j0 - 1; j <= j0 + 1; j++)
            for (int i = i0 - 1; i <= i0 + 1; i++)
            {
                float dx = (x - (i + 0.5f + 0.5f * (j & 1) + Of(i, j, 0x71D3, -0.30f, 0.30f)) * wide) / wide, dy = (y - (j + 0.5f + Of(i, j, 0x71D4, -0.28f, 0.28f)) * high) / high, d = MathF.Sqrt(dx * dx + dy * dy);
                if (d < best) (second, best, which) = (best, d, (int)(Hash.Bits(i, j, 0x71D5) >> 4));
                else if (d < second) second = d;
            }
        joint = (second - best) * 0.5f * (wide + high) * 0.5f;
    }

    // A pixel of the top of rock whose front is carved, in the language of its front: slabs, each of a tone of its own and lying a little aslant, a crack between some of them; and an edge that is worn round. `over`: right over the front, where the edge
    // catches the light. `brim`: along open ground, where it falls off.
    static void TopPixel(WallLook look, int wx, int wy, float into, float ex, float ey, bool over, bool brim, int slab, float joint, out uint colour, out uint form)
    {
        if (look.Cover is { Soft: true } lies)
        {
            OnTop(lies, wx, wy, into, ex, ey, over, brim, out colour, out form);
            return;
        }
        if (look.Cover is { } cover && Patch(cover, wx, wy, false, into, ex, out colour, out form)) return;
        StuffLook stuff = look.Stuff!;
        Rgba[] of = stuff.Top.Length > 0 ? stuff.Top : stuff.Own;
        float tiltEast = ((slab & 7) - 3.5f) * 0.045f, tiltSouth = ((slab >> 3 & 7) - 3.5f) * 0.035f, light = 0.97f + 0.02f * (slab >> 6 & 3);
        Rgba tone = of[(slab >> 8 & 0xFFFF) % 3];
        if (over)
        {
            (colour, form) = (Pack(stuff.Rim.Length > 0 ? stuff.Rim[^2] : Worn(of[2], 1.16f)), Relief.Drawn(tiltEast, 0.12f, front: false));
            return;
        }
        // (Between some slabs there is a crack, between others only the step from one tone to the next.)
        if (joint < 0.62f && (slab >> 12 & 3) != 0) light *= 0.78f;
        if (brim) (light, tiltEast, tiltSouth) = (light * (ex < -0.5f ? 1.06f : ey > 0.5f ? 1.08f : 0.90f), 0.42f * ex, 0.30f * ey);
        (colour, form) = (Pack(Worn(tone, light)), Relief.Drawn(tiltEast, tiltSouth, front: false));
    }

    // Snow on the top of a wall: one round back, white where it looks to the light and bluer step by step toward the side that falls away from it, its edges worn; a hollow or a low ridge here and there.
    static void OnTop(CoverLook k, int wx, int wy, float into, float ex, float ey, bool over, bool brim, out uint colour, out uint form)
    {
        float broad = 0.5f + 0.5f * Waver(wx / 9.0f, wy / 6.5f, 0x71E1);
        bool away = ex > 0.35f && into < 5.2f + 2.2f * Waver(wx / 7.0f, wy / 4.5f, 0x71E2), toward = ex < -0.35f || ey < -0.35f;
        int tone = over ? 4 : away ? into < 1.6f ? 1 : into < 3.6f ? 2 : 3 : toward ? into < 1.2f ? 3 : 4 : 4;
        if (!over && into > 2.5f && broad < 0.30f) tone--;
        else if (!over && away && into > 2.2f && broad > 0.74f) tone++;
        (colour, form) = (Pack(k.Tones[tone]), Relief.Drawn(into < 2.5f ? 0.30f * ex : 0, into < 2.5f ? 0.20f * ey : 0, front: false));
    }

    // A white thing that goes down into the dark of a rock's inside is blue on its way.
    static Rgba Chilled(Rgba c, float light) => new((byte)(c.R * light * (0.72f + 0.28f * light) + 0.5f), (byte)(c.G * light * (0.84f + 0.16f * light) + 0.5f), (byte)Math.Min(255, c.B * light * (1.12f - 0.12f * light) + 0.5f));

    // Where a front ends at the side of a wall that comes toward us, that wall's top hangs over it a little, a stone more and the next less, or the blades of its grass (TerrainPainter.Corners.cs). `cell` and `form` begin at the front's first row.
    static void TopBeside(in Around a, int tx, int ty, Span<uint> cell, Span<uint> form, int stride)
    {
        for (int way = -1; way <= 1; way += 2)
        {
            ushort wall = a.Wall(tx + way, ty);
            if (wall is Tiles.None or Unknown || a.IsFaced(tx + way, ty) || TerrainLooks.Wall(wall) is not { Stuff: not null, Columns: null } look) continue;
            bool grass = look.Cover is { Teeth: > 0 };
            for (int v = 0; v < FrontHigh; v++)
            {
                int wy = ty * TS - Look.FrontRise + v;
                float over = grass ? Blade(wy, 3 * tx + way) : Broken(v, 7 * ty + 2 * tx + (way < 0 ? 0 : 1), 0x71A9, 4.5f, 2.8f) - 0.3f;
                for (int d = 0; d < over; d++)
                {
                    int lx = way < 0 ? d : TS - 1 - d, at = v * stride + lx;
                    Slab(tx * TS + lx, wy, out int slab, out float to);
                    TopPixel(look, tx * TS + lx, wy, over - d - 0.5f, -way, 0, false, d + 1 >= over, slab, to, out cell[at], out form[at]);
                }
                // What it hangs over lies in its shade.
                int beside = (int)MathF.Ceiling(over);
                for (int d = beside; d < beside + 2; d++)
                {
                    int at = v * stride + (way < 0 ? d : TS - 1 - d);
                    if (cell[at] != 0) cell[at] = Pack(Dimmed(Rgba.Unpack(cell[at]), d == beside ? 0.72f : 0.88f));
                }
            }
        }
    }

    static Rgba Dimmed(Rgba c, float light) => new((byte)(c.R * light + 0.5f), (byte)(c.G * light + 0.5f), (byte)(c.B * light + 0.5f));

    // How far a blade of grass at the side of a top reaches over its edge at a row, in pixels: blades two or three rows high, each longest at its first.
    static float Blade(int wy, int line)
    {
        int k = Num.FloorDiv(wy, 3), row = wy - 3 * k;
        float longest = Of(k, line, 0x71B1, 0.6f, 3.4f);
        return Math.Max(0, row == 0 ? longest : row == 1 ? longest - 0.6f : longest - 1.9f);
    }

    // What rock looks like that lies flat and has lain so for long: a little lighter than where it broke, and less warm.
    static Rgba Worn(Rgba tone, float light) => new((byte)Math.Min(255, tone.R * light * 1.15f), (byte)Math.Min(255, tone.G * light * 1.20f), (byte)Math.Min(255, tone.B * light * 1.26f));
}
