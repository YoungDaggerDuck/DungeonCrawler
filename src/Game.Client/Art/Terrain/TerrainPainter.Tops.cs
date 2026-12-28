// A wall's top. The walls' hub is TerrainPainter.Walls.cs.
//
// Of every rock's top six pixels are seen, in from the edge it shows, open ground or the top line of a front (Seen); within that, over three very dark greys (Palette.Gloom), comes black: what is inside rock and is not seen (decisions 0023 and 0190). The black is the owner's word, three times now: "still want to keep
// the black ridge on top". How much is seen of a top was half a tile at first, then three pixels in the new stone and earth, and he saw at once that they differed: "Should match across different blocks! Middle between these and the new dirt/rock" (28 December 2026).
//
// The top of stone, of earth and of the old lumps is of slabs side by side along the edge. Its brim falls off toward the side it shows, and so takes the light of the side the torch is on; the slabs lie flat. Over a front it is lit from the floor at the front's foot, as the front is (Relief.FrontBit); along every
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

        int x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        for (int v = 0; v < rows; v++)
        {
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int at = v * stride + lx, wx = x0 + lx, wy = y0 + v;
                if (cell[at] != 0) continue; // a block of the front that stands up over its line
                // Clear, past the outline: what is behind shows.
                int inside = faced ? (opens & North) != 0 ? ShoulderDepth(lx, v, opens) : Depth(lx, v, opens, CornerRadius) : Depth(lx, v, opens, CornerRadius);
                if (inside != Deep && inside <= Wobble.Sway(wx, wy)) continue;

                int far = Far(2 * lx + 1, 2 * v + 1, edges, out int towardX, out int towardY);
                float into = far / 8f, length = MathF.Sqrt(towardX * towardX + towardY * towardY) + 0.001f, ex = towardX / length, ey = towardY / length;
                bool sideways = Math.Abs(ex) > Math.Abs(ey);
                int along = sideways ? wy : wx, side = sideways ? ex > 0 ? 1 : 2 : ey > 0 ? 3 : 4;
                int stretch = StretchAt(along, side, out float middle, out float toNext);
                float broad = SeenAt(stretch, side, toNext, wx, wy);
                if (into > broad)
                {
                    cell[at] = Darkening((int)((into - broad) * 8), ownLook, dark);
                    continue;
                }

                // A stretch is of the rock its middle is in, where rock of stones meets another such rock.
                ushort whose = own;
                if (ownLook.OfStones)
                {
                    int nx = sideways ? tx : Math.Clamp(Num.FloorDiv((int)middle, TS), tx - 1, tx + 1), ny = sideways ? Math.Clamp(Num.FloorDiv((int)middle + Look.TopRise, TS), ty - 1, ty + 1) : ty;
                    if (a.Wall(nx, ny) is var beside && beside is not (Tiles.None or Unknown) && TerrainLooks.Wall(beside).OfStones) whose = beside;
                }
                WallLook look = TerrainLooks.Wall(whose);
                Rgba tone = (look.TopStuff ?? look.Stuff!).Own[Math.Clamp((int)(Of(stretch, side, 916) * 3), 0, 2)];
                (ex, ey) = Eighth(MathF.Atan2(ey, ex));
                bool overFront = faced && ey > 0.6f;
                // Its brim falls off toward the side it shows; within that it lies flat, a slab at a time, each a little aslant, with a joint to the next.
                if (into < 1.3f)
                {
                    float n = MathF.Sqrt(1.9f * 1.9f + 1);
                    cell[at] = Pack(Raw(tone));
                    form[at] = Relief.Hewn(ex * 1.9f / n, ey * 1.9f / n, 1 / n, 1.12f, 1, overFront);
                }
                else
                {
                    cell[at] = Pack(Worn(tone, toNext < 0.6f ? 0.62f : into > broad - 1.2f ? 0.86f : 1));
                    form[at] = Relief.Drawn(Of(stretch, side, 913, -TopTurns, TopTurns), Of(stretch, side, 914, -TopTurns, TopTurns), 1, 1, overFront);
                }
            }
        }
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
