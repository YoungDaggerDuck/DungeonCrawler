// A wall's top. The walls' hub is TerrainPainter.Walls.cs.
//
// Of every rock's top six pixels are seen, in from the edge it shows, open ground or the top line of a front (Seen); within that, over three very dark greys (Palette.Gloom), comes black: what is inside rock and is not seen (decisions 0023 and 0190). The black is the owner's word, three times now: "still want to keep
// the black ridge on top". How much is seen of a top was half a tile at first, then three pixels in the new stone and earth, and he saw at once that they differed: "Should match across different blocks! Middle between these and the new dirt/rock" (28 December 2026).
//
// The top of rock whose front is carved is of slabs side by side along the edge. Its brim falls off toward the side it shows, and so takes the light of the side the torch is on; the slabs lie flat. Over a front it is lit from the floor at the front's foot, as the front is (Relief.FrontBit); along every
// other side, from the floor beside it.
//
// Rock that is painted as one rock (deeprock, sandstone, marble), slate and basalt in columns have tops of their own (TerrainPainter.Rock.cs, TerrainPainter.Slate.cs, TerrainPainter.Columns.cs), over fronts as high as these.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int Halo = 9;     // of rock that is one: the black begins with a line of the wall's darkest tone, in eighths of a pixel
    const int FadeStep = 8; // and then a pixel of each step of Palette.Gloom

    // How much a slab that lies flat takes of the light's side: a little, by how it lies. (Light that comes along the ground would leave all of a top dark; it is as light as is painted here, as every other rock's is.)
    const float TopTurns = 0.12f;

    // A top is of slabs side by side along the edge it shows, some SlabLong pixels each: how much farther in one is seen than the next, and how uneven that is in itself.
    const float SlabLong = 12, SlabStray = 0.9f, SlabUneven = 0.5f;

    // The rows of a wall's top that show and are not painted yet: the whole square, or what is seen of it over a front.
    static void WornTop(in Around a, int tx, int ty, ushort own, bool faced, Span<uint> cell, Span<uint> form, int stride)
    {
        bool thin = faced && !a.IsWall(tx, ty - 1);
        int rows = faced ? BandHigh : TS;
        uint dark = Pack(Palette.Void);
        NearOpen(a, tx, ty, out int open, out int faces);
        if (open == 0)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock: all dark
            return;
        }
        // Where its outline is rounded. Its near edge is the front's; and beside a front, the ground across the corner below is behind that: the top does not turn round that corner.
        int opens = Opens(a, tx, ty) & ~(faced ? South | SouthWest | SouthEast : (a.IsFaced(tx - 1, ty) ? SouthWest : 0) | (a.IsFaced(tx + 1, ty) ? SouthEast : 0));
        Span<int> edgeSpace = stackalloc int[4 * 25];
        ReadOnlySpan<int> edges = edgeSpace[..Edges(open, faces, edgeSpace)];
        WallLook ownLook = TerrainLooks.Wall(own);
        int thick = Thick(open);
        RockCorner ends = RockCorner.Of(a, tx, ty);

        int x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        for (int v = 0; v < rows; v++)
        {
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int at = v * stride + lx, wx = x0 + lx, wy = y0 + v;
                if (cell[at] != 0) continue; // a block of the front that stands up over its line
                // Clear, past the outline: what is behind shows.
                int inside = faced ? (opens & North) != 0 ? ShoulderDepth(lx, v, opens) : Depth(lx, v, opens, CornerRadius) : Depth(lx, v, opens, CornerRadius);
                int far = Far(2 * lx + 1, 2 * v + 1, edges, out int towardX, out int towardY);
                float into = far / 8f, length = MathF.Sqrt(towardX * towardX + towardY * towardY) + 0.001f, ex = towardX / length, ey = towardY / length;
                bool sideways = Math.Abs(ex) > Math.Abs(ey);
                int along = sideways ? wy : wx, side = sideways ? ex > 0 ? 1 : 2 : ey > 0 ? 3 : 4;
                int stretch = StretchAt(along, side, out float middle, out float toNext);
                // One slab here and there lies a pixel farther back than the next: so an edge is of stones, and no line. And grass ends in blades.
                int back = thin && v < BandHigh - 1 ? (int)(8 * Math.Max(TopBack(ends, ty, wx + 0.5f) - v + inside / 8f, 0)) : side == 3 ? Wobble.Sway(wx, wy) : ownLook.Cover is { Teeth: > 0 } ? (int)(8 * (2.4f - Blade(along, side + 5 * (sideways ? tx : ty)))) : Wobble.Sway(wx, wy) + (Of(stretch, side, 919) < 0.42f ? 8 : 0);
                if (inside != Deep && inside <= back) continue;
                float broad = SeenAt(stretch, side, toNext, wx, wy);
                if (into > broad && DarkBy(thick, lx, v) is > 0 and var deep)
                {
                    cell[at] = Darkening(Math.Min((int)((into - broad) * 8), deep), ownLook, dark);
                    continue;
                }
                // Its brim lies along its outline as that really is.
                if (side != 3 && back > 0) into = Math.Max(0, into - back / 8f);

                (ex, ey) = Eighth(MathF.Atan2(ey, ex));
                TopPixel(ownLook, wx, wy, into, ex, ey, stretch, side, toNext < 0.6f ? 0.62f : into > broad - 1.2f ? 0.86f : 1, out cell[at], out form[at]);
            }
        }
    }

    // A pixel of the top of rock whose front is carved: `into` pixels in from the edge it shows, which lies (ex, ey) from it.
    static void TopPixel(WallLook look, int wx, int wy, float into, float ex, float ey, int stretch, int side, float worn, out uint colour, out uint form)
    {
        StuffLook stuff = look.Stuff!;
        Rgba tone = (stuff.Top.Length > 0 ? stuff.Top : stuff.Own)[Math.Clamp((int)(Of(stretch, side, 916) * 3), 0, 2)];
        const bool overFront = false; // (a top takes the light of tops: LightField.LightTops)
        if (look.Cover is { } cover && Patch(cover, wx, wy, overFront, into, ex, out colour, out form)) return;
        // Its brim falls off toward the side it shows; within that it lies flat, a slab at a time, each a little aslant, with a joint to the next.
        // (On its far side, which nobody sees fall off, it is only a shade darker: or there were a black line along it wherever the light is before the wall.)
        if (into < 1.3f && ey < -0.6f && stuff.Rim.Length == 0)
        {
            (colour, form) = (Pack(Worn(tone, 0.80f)), Relief.Drawn(0.3f * ex, -0.12f, front: false));
            return;
        }
        if (into < 1.3f)
        {
            float n = MathF.Sqrt(1.9f * 1.9f + 1);
            uint hewn = Relief.Hewn(ex * 1.9f / n, ey * 1.9f / n, 1 / n, 1.12f, 1, overFront);
            if (stuff.Rim.Length > 0) Ramped(stuff.Rim, hewn, 0.34f, -1.7f, overFront, out colour, out form);
            else (colour, form) = (Pack(Raw(tone)), hewn);
            return;
        }
        colour = Pack(Worn(tone, worn));
        form = Relief.Drawn(Of(stretch, side, 913, -TopTurns, TopTurns), Of(stretch, side, 914, -TopTurns, TopTurns), 1, 1, overFront);
    }

    // Where a front ends at the side of a wall that comes toward us, that wall's top hangs over it a little, a slab more and the next less, or the blades of its grass (TerrainPainter.Corners.cs). `cell` and `form` begin at the front's first row.
    static void TopBeside(in Around a, int tx, int ty, Span<uint> cell, Span<uint> form, int stride)
    {
        for (int way = -1; way <= 1; way += 2)
        {
            ushort wall = a.Wall(tx + way, ty);
            if (wall is Tiles.None or Unknown || a.IsFaced(tx + way, ty) || TerrainLooks.Wall(wall) is not { Stuff: not null } look) continue;
            bool grass = look.Cover is { Teeth: > 0 };
            for (int v = 0; v < FrontHigh; v++)
            {
                int wy = ty * TS - Look.FrontRise + v, line = 7 * ty + 2 * tx + (way < 0 ? 0 : 1);
                float over = grass ? Blade(wy, 3 * tx + way) : Broken(v, line, 0x71A9, 4.5f, 2.8f) - 0.3f;
                for (int d = 0; d < over; d++)
                {
                    int lx = way < 0 ? d : TS - 1 - d, at = v * stride + lx;
                    int stretch = StretchAt(wy, way < 0 ? 1 : 2, out _, out _);
                    TopPixel(look, tx * TS + lx, wy, over - d - 0.5f, -way, 0, stretch, way < 0 ? 1 : 2, 1, out cell[at], out form[at]);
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

    // How far in a slab is seen, in pixels.
    static float SeenAt(int stretch, int side, float toNext, int wx, int wy) =>
        Seen / 8f + Of(stretch, side, 912, -SlabStray, SlabStray * 0.5f) + SlabUneven * Waver(wx / 4.0f, wy / 4.0f, 917) - (toNext < 1 ? 1 : 0);

    // What rock looks like that lies flat and has lain so for long: a little lighter than where it broke, and less warm.
    static Rgba Worn(Rgba tone, float light) => new((byte)Math.Min(255, tone.R * light * 1.15f), (byte)Math.Min(255, tone.G * light * 1.20f), (byte)Math.Min(255, tone.B * light * 1.26f));

    // The slab of a top that a place along its edge is in, its middle, and how far the place is from the next: some SlabLong pixels each, one more and the next less.
    static int StretchAt(int along, int side, out float middle, out float toNext)
    {
        int c = (int)MathF.Floor(along / SlabLong), best = c;
        float least = float.MaxValue, second = float.MaxValue;
        middle = 0;
        for (int j = c - 1; j <= c + 1; j++)
        {
            float at = (j + 0.5f + Of(j, side, 911, -0.34f, 0.34f)) * SlabLong, far = Math.Abs(along + 0.5f - at);
            if (far < least) (second, least, best, middle) = (least, far, j, at);
            else if (far < second) second = far;
        }
        toNext = (second - least) / 2;
        return best;
    }

    // A pixel `beyond` eighths past where the black begins, in rock that is one: a line of the wall's darkest tone, then a pixel of each step of Palette.Gloom, then black.
    static uint Darkening(int beyond, WallLook look, uint dark)
    {
        if (beyond < Halo) return Pack(look.Crack);
        int step = (beyond - Halo) / FadeStep;
        return step < Palette.Gloom.Length ? Pack(Palette.Gloom[step]) : dark;
    }
}
