// A wall's top. The walls' hub is TerrainPainter.Walls.cs.
//
// The top of rock is dark. Along every edge it shows, open ground or the top line of a front, lies a worn edge three pixels broad and some, a stone at a time a little broader or less, that turns down toward the side it shows; within it, over three very dark greys (Palette.Gloom), comes black: what is inside
// rock and is not seen (decisions 0023 and 0190). A rock is told from the floor by that. It was measured on the picture the owner sent on 28 December 2026: a floor three times as light as anything on the rock, and no line drawn round it. Until then the edge of a top was half a tile broad and as light as the
// floor beside it, and he saw it at once: "This corner blends too much into ground ruining depth perception". The black in the middle is his word, three times now: "still want to keep the black ridge on top".
//
// The edge turns the way it looks, so it takes the light of the side the torch is on, and the one behind a rock is dark. Over a front it is lit from the floor at the front's foot, as the front is (Relief.FrontBit); along every other side, from the floor beside it.
//
// Rock that is painted as one rock (deeprock, sandstone, marble) and slate have tops of their own, seen half a tile in (TerrainPainter.Rock.cs, TerrainPainter.Slate.cs), over fronts as high as these.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    const int Halo = 9;     // of rock that is one: the black begins with a line of the wall's darkest tone, in eighths of a pixel
    const int FadeStep = 8; // and then a pixel of each step of Palette.Gloom

    // The rows of stones along an edge of rock that is one: two, each half as deep as what is seen of a top, in eighths of a pixel.
    const int Rows = 2;

    // How broad the worn edge is, in pixels; how much broader or less from one stretch of it to the next, and within a stretch; and how long a stretch is.
    const float WornBroad = 3.4f, WornStray = 0.7f, WornUneven = 1.5f, WornLong = 12;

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
                int stretch = StretchAt(along, side, out float middle);
                float broad = WornBroad + Of(stretch, side, 912, -WornStray, WornStray) + WornUneven * Waver(wx / 4.0f, wy / 4.0f, 917);
                if (into > broad)
                {
                    int step = (int)(into - broad);
                    cell[at] = step < Palette.Gloom.Length ? Pack(Palette.Gloom[step]) : dark;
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
                if (into < 2.6f)
                {
                    // Its brim falls off toward the side it shows, and within that it still leans that way.
                    float steep = into < 1.3f ? 1.9f : 0.75f, n = MathF.Sqrt(steep * steep + 1);
                    cell[at] = Pack(Raw(tone));
                    form[at] = Relief.Hewn(ex * steep / n, ey * steep / n, 1 / n, into < 1.3f ? 1.1f : 0.80f, into < 1.3f ? 1 : 0.88f, overFront);
                }
                else
                {
                    cell[at] = Pack(new Rgba((byte)(tone.R * 0.40f), (byte)(tone.G * 0.41f), (byte)(tone.B * 0.44f)));
                    form[at] = overFront ? Relief.FlatFront : Relief.Flat;
                }
            }
        }
    }

    // The stretch of a worn edge that a place along it is in, and its middle: some WornLong pixels each, one more and the next less.
    static int StretchAt(int along, int side, out float middle)
    {
        int c = (int)MathF.Floor(along / WornLong), best = c;
        float least = float.MaxValue;
        middle = 0;
        for (int j = c - 1; j <= c + 1; j++)
        {
            float at = (j + 0.5f + Of(j, side, 911, -0.34f, 0.34f)) * WornLong;
            if (Math.Abs(along - at) < least) (least, best, middle) = (Math.Abs(along - at), j, at);
        }
        return best;
    }

    // The stone at a place along an edge, of row k of the rows along it. The inner row is set three pixels along from the outer, so the joints of the one do not meet the joints of the other.
    static void Stone(int t, int salt, int k, out int fromEnd, out bool joint, out int middle, out uint bits) =>
        StoneOfRow(t + 3 * k, salt + 0x3B1 * k, out fromEnd, out joint, out middle, out bits);

    // A pixel `beyond` eighths past where the black begins, in rock that is one: a line of the wall's darkest tone, then a pixel of each step of Palette.Gloom, then black.
    static uint Darkening(int beyond, WallLook look, uint dark)
    {
        if (beyond < Halo) return Pack(look.Crack);
        int step = (beyond - Halo) / FadeStep;
        return step < Palette.Gloom.Length ? Pack(Palette.Gloom[step]) : dark;
    }
}
