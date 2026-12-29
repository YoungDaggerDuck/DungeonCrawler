// A wall of slate (decision 0180, SlateLook.cs): a stack of plates. The walls' hub is TerrainPainter.Walls.cs; the shape of its outline is that of the other rock that is one (TerrainPainter.Rock.cs), but straight, for so slate breaks, and its corners hardly
// worn.
//
//   the front   is drawn a pixel's breadth at a time, from its lowest bed to its highest, for what stands out above hides what is under it: the top of a ledge, which takes the light; its lip, which takes the most; its front; the dark
//               under the next; and the ends of its plates. Which way each of these faces is said beside it (SlateBit), so an end is light when the torch is on its side and dark when it is not (decision 0190)
//   its head    is the edge of the plates on top, and steps where one of them ends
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

    static void SlateWall(in Around a, int tx, int ty, WallLook wall, bool faced, Span<uint> cell, Span<uint> form, int stride)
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
        int standing = Standing(a, tx, ty);
        bool thin = OneBroad(a, tx, ty);
        Span<int> heads = stackalloc int[TS];
        for (int lx = 0; lx < TS; lx++) heads[lx] = faced ? BandHigh + Math.Max(-1, SlateLook.HeadAt(x0 + lx, ty)) : TS;
        for (int lx = 0; lx < TS; lx++)
            for (int v = 0; v < heads[lx]; v++)
            {
                Piece plate = slatePlates.At((x0 + lx) & 511, (y0 + v) & 511);
                double inside = InRock(standing, lx, v);
                if (inside <= 0 || inside <= (thin ? 0.7 : 1.5) * Piece.Number(plate.Own, 13)) continue; // clear: what is behind shows; and each plate ends where it broke
                float seen = SeenOf(edges, lx, v, x0 + lx, y0 + v, thin);
                int at = v * stride + lx;
                if (seen <= 0)
                {
                    cell[at] = dark;
                    continue;
                }
                SlateTop(look, plate, lx, v, edges, faced, standing, faced && v == heads[lx] - 1, false, out cell[at], out form[at]);
                if (seen < 1) cell[at] = Pack(Dimmed(Rgba.Unpack(cell[at]), seen));
            }
        if (!faced) return;
        bool west = a.IsWall(tx - 1, ty) && !a.IsFaced(tx - 1, ty), east = a.IsWall(tx + 1, ty) && !a.IsFaced(tx + 1, ty);
        bool freeWest = !a.IsWall(tx - 1, ty), freeEast = !a.IsWall(tx + 1, ty);
        Span<SlateBit> bits = stackalloc SlateBit[SlateOver + FrontHigh];
        for (int lx = 0; lx < TS; lx++)
        {
            int ends = FrontHigh + PieceFoot(wall, x0 + lx, ty);
            SlateFront(x0 + lx, ty, heads[lx] - BandHigh, bits);
            // In the shade of the top of a wall at the room's side.
            double shade = west && lx < 3 ? 0.55 - 0.15 * lx : east && lx >= TS - 3 ? 0.3 : 0;
            ref double last = ref bits[SlateOver + ends - 1].Tone;
            last = Math.Min(last, 1.2);
            for (int v = heads[lx] - BandHigh; v < ends; v++)
            {
                ref readonly SlateBit bit = ref bits[SlateOver + v];
                if (InRock(standing, lx, BandHigh + v) <= bit.Back) continue;
                int at = (BandHigh + v) * stride + lx;
                cell[at] = look.Tone(bit.Stone, bit.Tone - shade);
                // (At an end that stands free the plates turn to the floor beside it.)
                float turns = freeEast && lx >= TS - 6 ? 0.075f * (lx - TS + 7) : freeWest && lx < 6 ? -0.075f * (6 - lx) : 0;
                form[at] = Relief.Drawn(bit.East + turns, bit.South);
            }
        }
    }

    // How far over its line the head of a front may stand.
    const int SlateOver = 3;

    // A place of a front of slate: how light, of which stone, and how much lighter it is with all light from the east, and from the south.
    struct SlateBit
    {
        public double Tone;
        public float East, South;
        public byte Stone;

        /// <summary>How far in from the corner of a wall its plate ends, in pixels.</summary>
        public float Back;
    }

    // One place of the top: how light its plate is, the edge between it and the next, and which way it faces: each plate lies a little aslant, and turns down at its edge.
    static void SlateTop(SlateLook look, in Piece plate, int lx, int v, ReadOnlySpan<int> edges, bool faced, int standing, bool atHead, bool over, out uint colour, out uint form)
    {
        // How high a plate lies: by how far its middle is from the edge, a step every few pixels.
        static int High(ReadOnlySpan<int> edges, double x, double y, double own) =>
            (int)Math.Floor(Math.Clamp(Far(2 * (int)Math.Round(x) + 1, 2 * (int)Math.Round(y) + 1, edges, out _, out _) / 8.0 + 2.6 * (Piece.Number(own, 3) - 0.5), 0, 99) / 3.6);
        (double ux, double uy) = slatePlates.Place(plate.U, plate.V);
        (double wx, double wy) = slatePlates.Place(plate.NextX - plate.MidX, plate.NextY - plate.MidY);
        int own = High(edges, lx - ux, v - uy, plate.Own), next = High(edges, lx - ux + wx, v - uy + wy, plate.Next);
        double lit = -(0.62 * plate.DirX + 0.78 * plate.DirY), t = 4.3 + 1.1 * (Piece.Number(plate.Own, 4) - 0.5) + 0.25 * Math.Min(own, 3);
        double east = 0.24 * (Piece.Number(plate.Own, 11) - 0.5), south = 0.20 * (Piece.Number(plate.Own, 12) - 0.5);
        if (own > next && plate.Edge < 1.0)
        {
            t += lit > 0.1 ? 1.5 : plate.DirY > 0.5 ? 1.5 : 0.5;
            east += 0.42 * plate.DirX;
            south += 0.30 * plate.DirY;
        }
        else if (own < next && plate.Edge < (lit > 0.1 ? 1.8 : 0.8))
        {
            t -= lit > 0.1 ? 1.7 : 1.3;
            east -= 0.30 * plate.DirX;
        }
        else if (own == next && plate.Edge < 0.7) t -= 0.8;
        // Its own edges: the one over the front, and those that look to the light and away from it.
        bool Rock(int x, int y) => x is >= 0 and < TS && y >= 0 && y < (faced ? BandHigh : TS) ? InRock(standing, x, y) > 0 : StandsAt([], 0, standing, x, y);
        if (atHead) (t, south) = (t + 1.5, south + 0.22);
        if (!Rock(lx, v - 1) || !Rock(lx - 1, v)) t += 1.3;
        if (!Rock(lx - 1, v)) east -= 0.35;
        if (!Rock(lx + 1, v)) (t, east) = (t - 0.3, east + 0.35);
        colour = look.Tone(SlateLook.StoneOf(Piece.Number(plate.Own, 5)), t);
        form = Relief.Drawn(east, south, 1, 1, false);
    }

    // One pixel's breadth of the front, from its head, so far under Look.FrontRise over the tile's own line, to its foot.
    static void SlateFront(int x, int ty, int head, Span<SlateBit> bits)
    {
        bits.Fill(new SlateBit { Tone = 1.0 });
        const int rise = Look.FrontRise, zero = rise + SlateOver;
        int line = head - rise, highest = SlateLook.BedAt(x, line, ty) - 3, lowest = SlateLook.BedAt(x, TS - 1, ty) + 1;
        for (int bed = lowest; bed >= highest; bed--)
        {
            int begins = SlateLook.Begins(bed, x, ty), low = SlateLook.Begins(bed + 1, x, ty), top = Math.Max(line, begins);
            if (low <= line || top >= TS) continue;
            bool first = begins <= line;
            int stands = SlateLook.StandsOut(bed, x, begins), over = first ? 0 : SlateLook.StandsOut(bed - 1, x, SlateLook.Begins(bed - 1, x, ty)), high = low - top;
            if (first) stands = Math.Min(stands, 1);
            int left = SlateLook.StandsOut(bed, x - 1, begins), right = SlateLook.StandsOut(bed, x + 1, begins);
            if (first) (left, right) = (Math.Min(left, 1), Math.Min(right, 1));
            (int piece, double from, double to) = SlateLook.PieceAt(x, bed);
            double Of(int k) => Hash.Hash2(piece, bed, 0x5130 + k);
            double own = Of(1);
            // A plate lies a little aslant, to one side or the other, and up or down.
            float leans = (float)(0.34 * (Of(20) - 0.5)), nods = (float)(0.20 * (Of(21) - 0.35));
            float back = (float)(3.4 * Hash.Hash2(bed, ty, 0x5147) - 0.3 - 0.2 * stands);
            byte stone = (byte)SlateLook.StoneOf(Hash.Hash2(Num.FloorDiv(piece, 2), bed, 0x5133));
            // The ledge, and its lip.
            for (int v = top; v < Math.Min(TS, top + stands); v++)
            {
                bool lip = v == top + stands - 1;
                bits[v + zero] = new SlateBit { Tone = lip ? 6.2 + 0.9 * (own - 0.5) : 4.7 + 0.9 * (own - 0.5) - (v - (top + over) < 1 ? 1.4 : 0), East = leans, South = lip ? 0.24f : -0.10f, Stone = stone, Back = back };
            }
            // Its front: with a corner flaked off it, or split again.
            bool flaked = high >= 5 && Of(10) < 0.45, split = !flaked && high >= 5 && Of(6) < 0.6 && from > 2 + 6 * Of(8) && to > 2 + 6 * Of(9), joint = Of(5) < 0.24 && left == stands;
            double at = 3 + 9 * Of(11);
            for (int v = top + stands; v < Math.Min(TS, low + stands); v++)
            {
                int c = v - top - stands, e = low + stands - 1 - v, under = over - stands;
                double t = 3.50 + 1.4 * (own - 0.5) - 0.05 * v;
                float east = leans, south = nods;
                if (c < 1 && stands == over && !first) t += 0.55;
                if (e < 1) (t, south) = (t - 1.2, south - 0.16f);
                if (under > 0 && c < under) (t, south) = (0.9, -0.3f);
                else if (under > 0 && c < under + 1) (t, south) = (t - 1.1, south - 0.2f);
                if (flaked && c > 0 && e > 0)
                {
                    bool here = Of(12) < 0.5;
                    double side = here ? from - at - 1.4 * c : from - at + 1.2 * (c - high);
                    if (side > 0) (t, east, south) = (t - 0.7, east + (here ? 0.26f : -0.26f), south - 0.12f);
                    else if (side > -1.3) t += 0.7;
                }
                if (split && c == (Of(7) > 0.5 ? 3 : 2)) t -= 1.2;
                // The bed at the head of the front is split in most places, or it were one broad face there.
                if (first && high > 6 && Of(13) < 0.84 && c == (Of(14) < 0.5 ? 3 : 4)) (t, south) = (t + 2.0, 0.2f);
                else if (first && high > 6 && Of(13) < 0.84 && c == (Of(14) < 0.5 ? 2 : 3)) t -= 1.3;
                // The ends of a plate that stands out before the one beside it, and the corner it makes with that.
                if (stands > left) (t, east) = (t + 0.7, east - 0.50f);
                else if (left > stands) (t, east) = (t - 1.2, east + 0.42f);
                if (stands > right) (t, east) = (t - 0.1, east + 0.50f);
                else if (right > stands) (t, east) = (t - 0.7, east - 0.42f);
                if (joint && from < 2.0) (t, east) = from < 1.0 ? (1.3, 0) : (t + 0.6, east - 0.35f);
                bits[v + zero] = new SlateBit { Tone = t, East = east, South = south, Stone = stone, Back = back };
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
