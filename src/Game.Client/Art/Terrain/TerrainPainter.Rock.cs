// Rock that is painted as one rock (decision 0180, RockSheet.cs): deeprock, sandstone, marble. The walls' hub is TerrainPainter.Walls.cs.
//
// The tiles say where there is wall; the rock says where exactly it ends. What the rock is like is told by the place on the screen and by nothing else, so what runs over a top runs on over its edge and down its front. Then:
//
//   the outline   stands back from the tiles' open sides by up to four pixels, a piece of the rock at a time, each a little more or a little less than the next; its corners are worn round
//   the edge      between top and front (Look.FrontRise over the tile's own line, decision 0190) lies some pixels higher or lower for each piece, aslant, lower where a crack comes down over it and where the wall ends; and beside the top of the wall at a room's side it turns down in a curve
//   the light     is all that tells top from front: a top is a tone or so lighter; a line of light lies along its front edge and along the sides that look to the light, shade along the others and at the foot
//   the dark      begins half a tile in from every edge a top shows, as for any rock (decision 0023)
//
// Slate has the same shape and is a stack of plates (TerrainPainter.Slate.cs). Where rock of two kinds meets, the line between them winds by some pixels to either side of the tiles' (Joined).

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How far back from a tile's open side the rock stands, in pixels: a piece of it between these two, and at its foot less than half as far, for it stands on the ground; and what lies further in than the third is always rock.
    const double StandsMost = 3.3, StandsLeast = -0.5, AtTheFoot = 0.45, AlwaysRock = 3.6;

    // How soft the brush is that says how far inside the walls a pixel lies: a corner is worn round by about as much.
    const double RockBrush = 2.5;

    // How much of that brush, laid on each pixel across a wall's cell, falls on the tile before it, on it and on the one after; and down it, on each of the half tiles from the one over it to the one under it.
    static readonly float[] rockAcross = [.. from x in Enumerable.Range(0, TS) from c in Enumerable.Range(-1, 3) select (float)(Under((TS * (c + 1) - x - 0.5) / RockBrush) - Under((TS * c - x - 0.5) / RockBrush))];
    static readonly float[] rockDown = [.. from v in Enumerable.Range(0, Look.BlockHigh) from k in Enumerable.Range(-1, 5) select (float)(Under((TS / 2 * (k + 1) - v - 0.5) / RockBrush) - Under((TS / 2 * k - v - 0.5) / RockBrush))];

    const byte Clear = 0, IsTop = 1, IsFront = 2, IsLap = 3; // (a lap: a top that hangs over the front beside it)

    // The rock round a wall as it stands on the screen, by half tiles: bit 3·(k + 1) + c + 1 for the half tile k down from where the wall's cell begins and c tiles east. A wall's top is drawn half a tile up, so a half tile is rock if either of two tiles is.
    static int Standing(in Around a, int tx, int ty)
    {
        int bits = 0;
        for (int c = -1; c <= 1; c++)
        {
            bool over = a.IsWall(tx + c, ty - 1), here = a.IsWall(tx + c, ty), under = a.IsWall(tx + c, ty + 1);
            if (over) bits |= 1 << (c + 1);
            if (over || here) bits |= 1 << (3 + c + 1);
            if (here) bits |= 1 << (6 + c + 1);
            if (here || under) bits |= 1 << (9 + c + 1);
            if (under) bits |= 1 << (12 + c + 1);
        }
        return bits;
    }

    // How far inside the rock a pixel of a wall's cell lies, in pixels, from an outline that follows the tiles with its corners worn round; under 0 outside it.
    static double InRock(int standing, int lx, int v)
    {
        double share = 0;
        for (int k = 0; k < 5; k++)
        {
            int row = standing >> (3 * k) & 7;
            if (row == 0) continue;
            float across = ((row & 1) != 0 ? rockAcross[3 * lx] : 0) + ((row & 2) != 0 ? rockAcross[3 * lx + 1] : 0) + ((row & 4) != 0 ? rockAcross[3 * lx + 2] : 0);
            share += across * rockDown[5 * v + k];
        }
        return Inside(share) * (RockBrush / Brush);
    }

    // True if there is rock at a pixel of a wall's cell or some pixels off it: by what was found of the cell itself, and round it by the tiles.
    static bool StandsAt(ReadOnlySpan<byte> parts, int rows, int standing, int lx, int v)
    {
        if (lx is >= 0 and < TS && v >= 0 && v < rows) return parts[v * TS + lx] != Clear;
        int k = Num.FloorDiv(v, TS / 2) + 1, c = lx < 0 ? 0 : lx >= TS ? 2 : 1;
        return k is >= 0 and < 5 && (standing >> (3 * k + c) & 1) != 0;
    }

    // A wall of rock that is one: its top, and its front if it has one. Or its front alone, which reads the tiles beside it and no farther (TerrainPainter.Polish.cs).
    static void RockWall(in Around a, int tx, int ty, WallLook wall, bool faced, Span<uint> cell, Span<uint> form, int stride, bool frontAlone = false)
    {
        RockSheet look = wall.Rock!;
        int rows = faced ? Look.BlockHigh : TS, x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        uint dark = Pack(Palette.Void);
        int open = 0, faces = 0;
        if (!frontAlone) NearOpen(a, tx, ty, out open, out faces);
        if (open == 0 && !frontAlone)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock: all dark
            return;
        }
        Span<int> edgeSpace = stackalloc int[4 * 25];
        ReadOnlySpan<int> edges = edgeSpace[..Edges(open, faces, edgeSpace)];
        int thick = Thick(open);
        Span<byte> parts = stackalloc byte[TS * Look.BlockHigh];
        int standing = Standing(a, tx, ty);
        // Beside the front, the tops of the walls at a room's sides.
        bool west = faced && a.IsWall(tx - 1, ty) && !a.IsFaced(tx - 1, ty), east = faced && a.IsWall(tx + 1, ty) && !a.IsFaced(tx + 1, ty);
        RockParts(a, tx, ty, look, faced, west, east, standing, parts);

        double top = look.Top, front = look.Front;
        bool marble = look.Hand is RockHand.Shards;
        var corner = RockCorner.Of(a, tx, ty);
        for (int v = 0; v < rows; v++)
        {
            Span<uint> row = cell.Slice(v * stride, BlockWidth);
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                byte part = parts[v * TS + lx];
                if (part == Clear) continue; // clear: what is behind shows
                ref readonly RockSheet.Told told = ref look.At(x0 + lx, y0 + v);
                bool isTop = part != IsFront, over = false;
                if (isTop && part != IsLap)
                {
                    if (frontAlone) continue;
                    int lit = SeenOf(edges, thick, lx, v, x0 + lx, y0 + v, out over);
                    if (lit <= 0)
                    {
                        row[lx] = Darkening(-lit, wall, dark);
                                                continue;
                    }
                }
                // The flat at the corner of a wall that stands free (TerrainPainter.Corners.cs).
                float down = v - BandHigh + 0.5f, flat = 0;
                bool edge = false, last = false;
                if (!isTop && corner.Any)
                {
                    float from = corner.From(x0 + lx + 0.5f, out int side), broad = corner.Flat(down, side);
                    if (from < broad) flat = side;
                    edge = MathF.Abs(from - broad) < 0.5f && corner.Catches(down, side);
                    last = from - corner.Chipped(down, side, marble) < 1;
                }
                // (On a front the faces of marble differ by the way they lie and hardly by their tone, and the lines between them are not as light as its edge is, or one takes them for the top. And a flat at a corner is one face.)
                double own = !marble || isTop ? told.Tone : flat != 0 ? 0 : told.Tone >= 1 ? 0.6 * told.Tone : 0.55 * told.Tone, t = own + (isTop ? top : front - (marble ? 0 : 0.024) * Math.Max(0, v - BandHigh)) + (flat > 0 ? -0.35 : flat < 0 ? 0.3 : 0);
                if (edge) t = Math.Max(t, front + 0.4) + 0.8;
                if (last) t -= 0.9; // (its very end is a line darker, or pale rock ran together with a pale floor)
                bool Stands(ReadOnlySpan<byte> parts, int dx, int dy) => StandsAt(parts, rows, standing, lx + dx, v + dy);
                bool openWest = !Stands(parts, -1, 0), openEast = !Stands(parts, 1, 0);
                (double rimEast, double rimSouth) = (0, 0);
                if (isTop)
                {
                    bool openNorth = !Stands(parts, 0, -1);
                    if (v + 1 < rows && parts[(v + 1) * TS + lx] == IsFront) t = Math.Max(t, top) + 1.0; // the edge over the front, which is the lightest there is of it
                    else if (openWest || openEast || openNorth)
                    {
                        // Its outermost pixel falls off toward the floor, a tone and a half darker than the top is; within it a line of light, on the sides that look to it. So a pale top never runs together with a pale floor.
                        t = top - 1.5;
                        (rimEast, rimSouth) = (openEast ? 0.45 : openWest ? -0.45 : 0, openNorth ? -0.3 : 0);
                    }
                    else if (!Stands(parts, -2, 0) || !Stands(parts, 0, -2)) t = Math.Max(t, top) + 0.7;
                }
                else
                {
                    if (v > 0 && parts[(v - 1) * TS + lx] is IsTop or IsLap) t += 0.60;
                    else if (v > 1 && parts[(v - 2) * TS + lx] is IsTop or IsLap) t += 0.20;
                    if (openWest && flat == 0) t += 0.55;
                }
                if (!isTop && flat == 0) t -= openEast ? 0.35 : !Stands(parts, 2, 0) ? 0.15 : 0;
                if (!isTop)
                {
                    if (!Stands(parts, 0, 1)) t -= 1.2;
                    // In the shade of a top beside it.
                    for (int d = 1; d <= 3; d++)
                    {
                        double k = d == 1 ? 0.55 : d == 2 ? 0.35 : 0.15;
                        if (lx - d < 0 ? west : parts[v * TS + lx - d] == IsLap) t -= k;
                        else if (lx + d >= TS ? east : parts[v * TS + lx + d] == IsLap) t -= 0.6 * k;
                    }
                }
                row[lx] = look.Tone(marble && flat != 0 ? look.At(flat > 0 ? x0 + TS - 3 : x0 + 2, y0 + BandHigh + 10).Stone : told.Stone, t);
                double turns = CornerTurns * flat;
                // It keeps the light it is painted with, and takes a little of the side the light is on (decision 0190); a top less, which lies flat.
                if (!form.IsEmpty) form[v * stride + lx] = Relief.Drawn((flat != 0 ? 0 : told.East * (isTop ? 0.004 : 0.01)) + turns + rimEast, told.South * (isTop ? 0.004 : 0.006) + rimSouth, 1, 1, !isTop);
            }
        }
    }

    // How much of a top is seen yet at a place of it, in eighths of a pixel, from the edge it shows to where the dark begins: that breaks off by the length of a stone, as it does with rock of stones (TerrainPainter.Tops.cs). Under 0 past it.
    // `over`: whether that edge is the top line of a front, so that the place takes the light at that front's foot.
    static int SeenOf(ReadOnlySpan<int> edges, int thick, int lx, int v, int wx, int wy, out bool over)
    {
        int far = Far(2 * lx + 1, 2 * v + 1, edges, out int towardX, out int towardY);
        over = towardY > 0 && towardY >= Math.Abs(towardX);
        int dark = DarkBy(thick, lx, v);
        if (dark <= 0) return 1;
        if (far >= Seen + 8 + Halo + Palette.Gloom.Length * FadeStep) return -Math.Min(far - Seen, dark);
        bool sideways = Math.Abs(towardX) > Math.Abs(towardY);
        int side = sideways ? towardX > 0 ? 1 : 2 : towardY > 0 ? 3 : 4, stretch = StretchAt(sideways ? wy : wx, side, out _, out _);
        return Math.Max((int)(8 * SeenAt(stretch, side, 9, wx, wy)) - far, -dark); // (no joint between one stretch and the next: this rock has none there)
    }

    // Which pixels of a wall's cell are its top, which its front, and which neither, for the outline stands back.
    static void RockParts(in Around a, int tx, int ty, RockSheet look, bool faced, bool west, bool east, int standing, Span<byte> parts)
    {
        int rows = faced ? Look.BlockHigh : TS, x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        var corner = RockCorner.Of(a, tx, ty);
        parts.Clear();
        bool thin = faced && !a.IsWall(tx, ty - 1);
        // (A wall a tile broad stands back half as far on either side, or little were left of it.)
        double broad = !a.IsWall(tx - 1, ty) && !a.IsWall(tx + 1, ty) || !a.IsWall(tx, ty - 1) && !faced && !a.IsWall(tx, ty + 1) ? 0.5 : 1;
        // How far down the front begins, for each pixel along it: told by the piece that lies at the tile's line.
        Span<int> begins = stackalloc int[TS];
        if (faced)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                ref readonly RockSheet.Told at = ref look.At(x0 + lx, ty * TS - Look.FrontRise);
                double k = at.Between(91.7, -2.4, 3.2) + at.Between(47.3, -0.275, 0.275) * Math.Clamp(at.Along, -9, 9);
                if (at.Crack || look.At(x0 + lx, ty * TS - Look.FrontRise - 1).Crack) k += 1.3;
                // (At an end that stands free the top does not hang down over the front: its line rises along the flat there.)
                float from = corner.From(x0 + lx + 0.5f, out int side);
                k = (k + 0.9 * Uneven(look, x0 + lx, ty * TS - Look.FrontRise)) * Math.Clamp((from - 2) / 6, 0, 1) - corner.Up(from, side);
                begins[lx] = Math.Clamp((int)Math.Round(k), 1 - BandHigh, 6);
            }
        }
        Span<int> ends = stackalloc int[TS];
        if (faced) FootAt(a, tx, ty, ends);
        for (int v = 0; v < rows; v++)
            for (int lx = 0; lx < TS; lx++)
            {
                if (faced && v >= rows + ends[lx]) continue; // past its foot
                double inside = InRock(standing, lx, v);
                ref readonly RockSheet.Told told = ref look.At(x0 + lx, y0 + v);
                if (faced && v - BandHigh >= begins[lx])
                {
                    float from = corner.From(x0 + lx + 0.5f, out int end);
                    if (from < corner.Chipped(v - BandHigh + 0.5f, end, look.Hand is RockHand.Shards)) continue;
                }
                else if (thin)
                {
                    // (So little of its top is seen that it stands back by a pixel or two, and its corners are off.)
                    if (v + 0.5f < TopBack(corner, ty, x0 + lx + 0.5f) || corner.From(x0 + lx + 0.5f, out int end) < corner.Chipped(v - BandHigh + 0.5f, end, true)) continue;
                }
                else if (inside < AlwaysRock)
                {
                    double back = told.Between(23.9, StandsLeast, StandsMost) - Lean(told, x0 + lx, y0 + v) - Uneven(look, x0 + lx, y0 + v);
                    if (back > 0) back *= broad;
                    if (faced && v >= rows - 4 && StandsAt([], 0, standing, lx - 4, v) && StandsAt([], 0, standing, lx + 4, v)) back *= AtTheFoot;
                    if (inside <= back) continue;
                }
                int down = v - BandHigh;
                if (!faced || down < begins[lx])
                {
                    parts[v * TS + lx] = IsTop;
                    continue;
                }
                // Beside the top of a wall at the room's side, that hangs over the front a little and turns down in a curve.
                double side = Math.Min(west ? lx + 1 : 99, east ? TS - lx : 99), round = told.Between(17.3, 3.5, 6.0), below = down - begins[lx] + 0.5;
                bool lap = side <= Broken(v, 7 * ty + 2 * tx + (west && lx < TS / 2 ? 0 : 1), 0x71A9, 4.5f, 3.6f) || side < round && below < round && (round - side) * (round - side) + (round - below) * (round - below) > round * round;
                parts[v * TS + lx] = lap ? IsLap : IsFront;
            }
    }

    // An edge leans a little, each piece's its own way.
    static double Lean(in RockSheet.Told told, int wx, int wy)
    {
        double a = told.Own * 77;
        return 0.60 * Math.Sin((wx * Math.Cos(a) + wy * Math.Sin(a)) * 0.5 + told.Own * 50);
    }

    // How uneven an edge is in itself, for rock whose pieces are large.
    static double Uneven(RockSheet look, int wx, int wy) => look.Rough <= 0 ? 0
        : look.Rough * (3.0 * (Noise.VNoise(wx / 9.0, wy / 9.0, 0x9C51) - 0.5) + 1.6 * (Noise.VNoise(wx / 4.0, wy / 4.0, 0x9C52) - 0.5));
}
