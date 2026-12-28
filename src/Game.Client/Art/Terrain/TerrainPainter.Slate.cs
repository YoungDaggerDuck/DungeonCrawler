// A wall of slate (decision 0180, SlateLook.cs): a stack of plates. The walls' hub is TerrainPainter.Walls.cs; the shape of its outline is that of the other rock that is one (TerrainPainter.Rock.cs), but straight, for so slate breaks, and its corners hardly
// worn.
//
//   the front   is drawn a pixel's breadth at a time, from its lowest bed to its highest, for what stands out above hides what is under it: the top of a ledge, which takes the light; its lip, which takes the most; its front; the dark where it goes in
//               under the next; and the shade a plate that stands out throws on what is right of it and under it
//   the top     is the same stack seen from above, plates broken off by angles. A plate lies as high as its middle is far from the edge: so they go up from it like steps that nobody cut
//   the foot    one or two plates that came off the wall lie before it, and before some walls none (SlatePlates, which the ground's picture has)

using Engine;
using Engine.Graphics;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    static readonly Weave slateWeave = new(512, 0x51A0);

    // The plates of its top: forty to a sheet's breadth and fifty-four down, eleven of their own measure broad.
    static readonly PieceField slatePlates = new(slateWeave, 41, 11, 0.86, 40, 0, 0, 54);

    static void SlateWall(in Around a, int tx, int ty, WallLook wall, bool faced, Span<uint> cell, int stride)
    {
        SlateLook look = wall.Slate!;
        int rows = faced ? Look.BlockHigh : TS, x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        uint dark = Pack(Palette.Void);
        NearOpen(a, tx, ty, out int open, out int faces);
        if (open == 0)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock: all dark
            return;
        }
        Span<int> edgeSpace = stackalloc int[4 * 25];
        ReadOnlySpan<int> edges = edgeSpace[..Edges(open, faces, edgeSpace)];
        int standing = Standing(a, tx, ty), tops = faced ? BandHigh : TS;
        for (int v = 0; v < tops; v++)
            for (int lx = 0; lx < TS; lx++)
            {
                if (InRock(standing, lx, v) <= 0) continue; // clear: what is behind shows
                int lit = SeenOf(edges, lx, v, x0 + lx, y0 + v);
                cell[v * stride + lx] = lit <= 0 ? Darkening(-lit, wall, dark) : SlateTop(look, slatePlates.At((x0 + lx) & 511, (y0 + v) & 511), lx, v, edges, faced, standing);
            }
        if (!faced) return;
        bool west = a.IsWall(tx - 1, ty) && !a.IsFaced(tx - 1, ty), east = a.IsWall(tx + 1, ty) && !a.IsFaced(tx + 1, ty);
        Span<double> tones = stackalloc double[FrontHigh];
        Span<byte> whose = stackalloc byte[FrontHigh];
        for (int lx = 0; lx < TS; lx++)
        {
            SlateFront(x0 + lx, ty, tones, whose);
            // In the shade of the top of a wall at the room's side.
            double shade = west && lx < 3 ? 0.9 : east && lx >= TS - 3 ? 0.5 : 0;
            int ends = FrontHigh + PieceFoot(wall, x0 + lx, ty);
            tones[ends - 1] = Math.Min(tones[ends - 1], 1.0);
            for (int v = 0; v < ends; v++)
                if (InRock(standing, lx, BandHigh + v) > 0) cell[(BandHigh + v) * stride + lx] = look.Tone(whose[v], tones[v] - shade);
        }
    }

    // One place of the top: how light its plate is, and the edge between it and the next.
    static uint SlateTop(SlateLook look, in Piece plate, int lx, int v, ReadOnlySpan<int> edges, bool faced, int standing)
    {
        // How high a plate lies: by how far its middle is from the edge, a step every few pixels.
        static int High(ReadOnlySpan<int> edges, double x, double y, double own) =>
            (int)Math.Floor(Math.Clamp(Far(2 * (int)Math.Round(x) + 1, 2 * (int)Math.Round(y) + 1, edges, out _, out _) / 8.0 + 2.6 * (Piece.Number(own, 3) - 0.5), 0, 99) / 3.6);
        (double ux, double uy) = slatePlates.Place(plate.U, plate.V);
        (double wx, double wy) = slatePlates.Place(plate.NextX - plate.MidX, plate.NextY - plate.MidY);
        int own = High(edges, lx - ux, v - uy, plate.Own), next = High(edges, lx - ux + wx, v - uy + wy, plate.Next);
        double lit = -(0.62 * plate.DirX + 0.78 * plate.DirY), t = 4.2 + (Piece.Number(plate.Own, 4) - 0.5) + 0.25 * Math.Min(own, 3);
        if (own > next && plate.Edge < 1.0) t += lit > 0.1 ? 1.9 : plate.DirY > 0.5 ? 1.5 : 0.3;
        else if (own < next && plate.Edge < (lit > 0.1 ? 1.8 : 0.8)) t -= lit > 0.1 ? 1.9 : 1.2;
        else if (own == next && plate.Edge < 0.7) t -= 0.8;
        // Its own edges: the one over the front, and those that look to the light and away from it.
        bool Rock(int x, int y) => x is >= 0 and < TS && y >= 0 && y < (faced ? BandHigh : TS) ? InRock(standing, x, y) > 0 : StandsAt([], 0, standing, x, y);
        if (faced && v == BandHigh - 1) t += 1.6;
        if (!Rock(lx, v - 1) || !Rock(lx - 1, v)) t += 1.5;
        if (!Rock(lx + 1, v)) t -= 0.6;
        return look.Tone(SlateLook.StoneOf(Piece.Number(plate.Own, 5)), t);
    }

    // One pixel's breadth of the front, from its head, Look.FrontRise over the tile's own line, to its foot: FrontHigh tones.
    static void SlateFront(int x, int ty, Span<double> tones, Span<byte> whose)
    {
        tones.Fill(1.0);
        whose.Clear();
        const int rise = Look.FrontRise;
        int highest = SlateLook.BedAt(x, -rise, ty) - 3, lowest = SlateLook.BedAt(x, TS - 1, ty) + 1;
        for (int bed = lowest; bed >= highest; bed--)
        {
            int begins = SlateLook.Begins(bed, x, ty), low = SlateLook.Begins(bed + 1, x, ty), top = Math.Max(-rise, begins);
            if (low <= -rise || top >= TS) continue;
            bool first = begins <= -rise;
            int stands = SlateLook.StandsOut(bed, x, begins), over = first ? 0 : SlateLook.StandsOut(bed - 1, x, SlateLook.Begins(bed - 1, x, ty)), high = low - top;
            int left = SlateLook.StandsOut(bed, x - 1, begins), farther = SlateLook.StandsOut(bed, x - 2, begins);
            (int piece, double from, double to) = SlateLook.PieceAt(x, bed);
            double Of(int k) => Hash.Hash2(piece, bed, 0x5130 + k);
            double own = Of(1);
            byte stone = (byte)SlateLook.StoneOf(Hash.Hash2(Num.FloorDiv(piece, 2), bed, 0x5133));
            // The ledge.
            for (int v = top; v < Math.Min(TS, top + stands); v++)
                (tones[v + rise], whose[v + rise]) = (v == top + stands - 1 ? 6.6 + 0.9 * (own - 0.5) : 5.1 + 0.9 * (own - 0.5) - (v - (top + over) < 1 ? 1.4 : 0), stone);
            // Its front: with a corner flaked off it, or split again.
            bool flaked = high >= 5 && Of(10) < 0.55, split = !flaked && high >= 5 && Of(6) < 0.6 && from > 2 + 6 * Of(8) && to > 2 + 6 * Of(9), joint = Of(5) < 0.36 && left == stands;
            double at = 3 + 9 * Of(11);
            for (int v = top + stands; v < Math.Min(TS, low + stands); v++)
            {
                int c = v - top - stands, e = low + stands - 1 - v, under = over - stands;
                double t = 4.15 + 1.5 * (own - 0.5) - 0.08 * v;
                if (c < 1 && stands == over) t += 0.55;
                if (e < 1) t -= 1.3;
                if (under > 0 && c < under) t = 0.8;
                else if (under > 0 && c < under + 1) t -= 1.1;
                if (flaked && c > 0 && e > 0)
                {
                    double side = Of(12) < 0.5 ? from - at - 1.4 * c : from - at + 1.2 * (c - high);
                    t += side > 0 ? -0.75 : side > -1.3 ? 0.8 : 0;
                }
                if (split && c == (Of(7) > 0.5 ? 3 : 2)) t -= 1.2;
                // The bed at the head of the front is split in most places, or it were one broad face there.
                if (first && high > 6 && Of(13) < 0.84 && c == (Of(14) < 0.5 ? 3 : 4)) t += 2.1;
                else if (first && high > 6 && Of(13) < 0.84 && c == (Of(14) < 0.5 ? 2 : 3)) t -= 1.3;
                t += stands > left ? 1.1 : left > stands ? -1.7 : farther > stands + 1 ? -1.0 : 0;
                if (joint) t = from < 1.0 ? 1.1 : from < 2.0 ? t + 0.7 : t;
                (tones[v + rise], whose[v + rise]) = (t, stone);
            }
        }
    }

    // What came off the wall and lies at its foot, on the ground before it: broken aslant, a light upper edge, a dark side under it, and a little shade on the floor. `x`, `y`: the first pixel of the tile before the wall, in the picture.
    static void SlatePlates(SlateLook look, int tx, int ty, int x, int y, Span<uint> pixels, int stride, Span<ushort> what, int whatStride, int wide, int high)
    {
        for (int i = 0; i < 2; i++)
        {
            double Of(int k) => Hash.Hash2(2 * tx + i, ty, 0x5160 + k);
            if (Of(1) > 0.56) continue;
            bool large = Of(3) > 0.60, leans = Of(8) < 0.5;
            int w = (large ? 6 : 3) + (int)(4 * Of(2)), deep = large ? 3 : 1, px = x + (int)(14 * Of(4)), py = y + (int)(2.6 * Of(5)), stone = SlateLook.StoneOf(Of(6));
            double tone = 4.3 + 1.1 * Of(7);
            for (int j = 0; j < deep + 2; j++)
                for (int u = -1; u < w + 2; u++)
                {
                    int ax = px + u, ay = py + j, cut = deep - 1 - Math.Min(j, deep - 1);
                    if ((uint)ax >= (uint)wide || (uint)ay >= (uint)high || what[ay * whatStride + ax] == NotGround) continue;
                    int first = leans ? cut : 0, last = w - 1 - (leans ? 0 : cut);
                    bool on = u >= first && u <= last;
                    ref uint pixel = ref pixels[ay * stride + ax];
                    if (j < deep && on) pixel = look.Tone(stone, tone + (j == 0 || u == first ? 1.5 : 0) - (u == last ? 0.6 : 0));
                    else if (j == deep && on) pixel = look.Tone(stone, tone - 2.4);
                    else if (j >= 1 && (on || u == last + 1)) pixel = Pack(Palette.Between(Rgba.Unpack(pixel), Palette.Void, 0.28));
                    else continue;
                    what[ay * whatStride + ax] |= Shaded;
                }
        }
    }
}
