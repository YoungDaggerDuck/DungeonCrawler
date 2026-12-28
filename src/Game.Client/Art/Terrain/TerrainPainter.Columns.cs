// Basalt in six-sided columns (decision 0172, the owner's choice of tools/mockups/basalt.py: "that is 100% a go!"): a wall of them, and the same columns broken off level with the ground, a floor. TerrainPainter.cs is the hub.
//
// They stand on one lattice laid over the whole world, a column to each eight pixels across and down, every other row of them half a step lower: four to a tile. So a wall's columns stand in the pattern of the floor at their foot, tiles meet with no
// seam, and rock that is dug out leaves the floor it stood on. A column belongs to the tile its middle is in.
//
// The wall is a block as every wall of the game is (decision 0021), its front Look.FrontRise higher than its tile (decision 0190), dug out tile by tile. What is its own is that it is drawn column by column, the farthest first, each to a height of its
// own: the front ones from the ground up, their three sides seen, one toward the light and one turned from it; of the others the heads alone. It is seen farther in than other rock is, a tile from every edge, and then goes dark (ColumnsSeen): that is
// what makes a mass of them stand. Beside other rock it is seen no farther in than that is, so that the two go dark together.
//
// Where the damp has reached them their heads are green, and it hangs a little way down the front; where the fire is near, some still glow low down between them, and the stone beside is warm. How much, the tile's state says (Basalt).
//
// The floor is drawn over the ground that lies under it, which is a tile's own ground like any other to everything that asks (Around), so that ground shows in its gaps and past its edge. Its edge is toothed as the stone is, and a column or two stands
// by itself a tile out.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    /// <summary>A column to so many pixels across and down.</summary>
    const int ColumnStep = 8;

    // It goes dark by whole columns, never along a line through them (the owner, 28 December 2026: "the darkness between should almost follow that 6-edged shape a little bit and not straight line"): how much is seen of a column by how far
    // in its head's middle lies, in eighths of a pixel. The front ones are seen whole. And how far in what lies between them is not quite black yet.
    static readonly (int UpTo, int Share)[] columnsSeen = [(5 * 8, 256), (7 * 8 + 4, 150), (10 * 8, 80), (12 * 8, 34)];
    const int ColumnsDark = 9 * 8;

    // Within so far of an edge what lies between two heads is the ground beside: a mass of them ends in the shape of its columns.
    const int ColumnsOutline = 3 * 8;

    // The head of a column: six-sided, a flat side to the south; which of its pixels are its own, which lie along its edge toward the light, which along its edge away from it. As a list of (across, down, edge) from its middle.
    readonly record struct HeadPixel(sbyte X, sbyte Y, sbyte Edge); // Edge: 1 lit, -1 in shade, 0 neither
    static readonly HeadPixel[] standingHead = Head(4.15, 1.15), pavedHead = Head(3.75, 1.0), jointed = Head(4.6, 0);

    // How far a place lies outside a six-sided column about the middle.
    static double Six(double x, double y, double r)
    {
        (x, y) = (Math.Abs(x), Math.Abs(y));
        return Math.Max(y, x * 0.8660254 + y * 0.5) - r;
    }

    static HeadPixel[] Head(double r, double rim)
    {
        var pixels = new List<HeadPixel>();
        for (int y = -6; y <= 6; y++)
            for (int x = -6; x <= 5; x++)
            {
                double d = Six(x, y, r);
                if (d >= 0) continue;
                bool edge = rim > 0 && d > -rim;
                pixels.Add(new HeadPixel((sbyte)x, (sbyte)y, (sbyte)(edge && x + y < -1.5 ? 1 : edge && x + y > 2.4 ? -1 : 0)));
            }
        return [.. pixels];
    }

    // A number from 0 to 1 of a column's own, or of the few that stand together.
    static float Own(int i, int j, int salt) => (Hash.Bits(i, j, salt) >> 8) / 16777216f;

    static float Ramp(float x) => x < 0 ? 0 : x > 1 ? 1 : x;

    static Rgba ToneOf(Rgba[] ramp, float tone, int most) => ramp[Math.Clamp((int)MathF.Round(tone), 0, most)];

    // How green a tile's state says it is: a share of its heads.
    static float GreenShare(byte state) => Basalt.Green(state) * 0.82f / Basalt.MostGreen;

    static bool IsGreen(int i, int j, float share, int salt) => share > 0 && 0.55f * Own(i, j, salt) + 0.45f * Own(Num.FloorDiv(i, 3), j >> 1, salt + 1) < share;

    // Where the ground under a floor of columns and the floor itself are told apart: whether a tile's own ground is one.
    static bool IsColumns(World world, int tx, int ty) => world.GetTile(TileLayer.Ground, tx, ty) == Tiles.ColumnGround;

    // ---- The wall ----

    /// <summary>
    /// One wall's picture: rows 0 to 15 where a wall stands south of it, all of Look.BlockHigh where it has a face. `glow`, if there is one, takes the pixels that shine, in a cell laid out as `cell` is.
    /// </summary>
    static void ColumnWall(World world, in Around a, int tx, int ty, ushort own, ColumnLook look, bool faced, Span<uint> cell, Span<uint> form, Span<uint> glow, int stride)
    {
        int rows = faced ? Look.BlockHigh : TS;
        uint dark = Pack(Palette.Void);
        Span<int> edgeSpace = stackalloc int[4 * 25];
        ReadOnlySpan<int> edges = edgeSpace[..ColumnEdges(a, tx, ty, edgeSpace)];
        if (edges.Length == 0)
        {
            for (int v = 0; v < rows; v++) cell.Slice(v * stride, BlockWidth).Fill(dark); // deep in the rock
            return;
        }

        // Every column whose picture may reach into the cell: this tile's, and those of the tiles round it that are of the same rock. Farthest first; of one row the half a step lower after the others.
        for (int j = 2 * ty - 2; j <= 2 * ty + 3; j++)
            for (int half = 0; half < 2; half++)
                for (int i = 2 * tx - 1; i <= 2 * tx + 2; i++)
                    if ((i & 1) == half && a.Wall(i >> 1, j >> 1) == own) Column(world, a, i, j, own, look, edges, tx * TS, ty * TS - Look.TopRise, rows, cell, form, glow, stride);

        // What no column that is seen covers is the dark between them, and behind them; at the very edge it is the ground beside.
        for (int v = 0; v < rows; v++)
            for (int lx = 0; lx < BlockWidth; lx++)
            {
                int at = v * stride + lx, far = Far(2 * lx + 1, 2 * (v - Look.TopRise) + 1, edges, out int towardX, out int towardY);
                if (cell[at] == 0) cell[at] = far <= ColumnsOutline ? 0 : far < ColumnsDark ? Pack(Palette.Gloom[^1]) : dark;
                // A head over a front takes the light at that front's foot.
                if (v < BandHigh + 4 && towardY > 0 && towardY >= Math.Abs(towardX)) form[at] |= Relief.FrontBit;
            }
    }

    // The edges a wall of columns is seen from, as Far takes them, in half pixels from the wall's own tile: each open tile within two, and the face that stands north of it.
    static int ColumnEdges(in Around a, int tx, int ty, Span<int> edges)
    {
        int n = 0;
        for (int j = -2; j <= 2; j++)
            for (int i = -2; i <= 2; i++)
            {
                if (a.IsWall(tx + i, ty + j)) continue;
                bool face = j > -2 && a.IsWall(tx + i, ty + j - 1);
                edges[n++] = 32 * i;
                edges[n++] = face ? 32 * (j - 1) - 2 * Look.FrontRise : 32 * j;
                edges[n++] = 32 * i + 32;
                edges[n++] = 32 * j + 32;
            }
        return n;
    }

    // One column of a wall, laid into a cell whose first pixel is (x0, y0) of the world. i and j are its place in the lattice.
    static void Column(World world, in Around a, int i, int j, ushort own, ColumnLook look, ReadOnlySpan<int> edges, int x0, int y0, int rows, Span<uint> cell, Span<uint> form, Span<uint> glow, int stride)
    {
        int x = i * ColumnStep + ColumnStep / 2, y = j * ColumnStep + ((i & 1) != 0 ? ColumnStep / 2 : 0), tx = i >> 1, ty = j >> 1;
        bool front = !a.IsWall(tx, (y + 11) >> 4);
        float high = Own(i, j, 0xC01A), its = Own(i, j, 0xC01B) - 0.5f;
        int up = Look.FrontRise + (front ? 11 + (int)MathF.Round(4 * high * MathF.Sqrt(high)) : 8 + (int)MathF.Round(4 * high));
        // No head stands over the band of a wall's top that is seen: a wall is as high as every wall is. Some are lower there, so that the row of them is not a line.
        if (a.Wall(tx, ty - 1) != own) up = Math.Min(up, y - ty * TS + ColumnStep / 2 - (int)(2 * Own(i, j, 0xC01D)));
        int cx = x - x0, foot0 = y - y0, top0 = foot0 - up;
        if (top0 - 4 >= rows || foot0 + 4 < 0) return;

        // How much of it is seen: the front ones whole, those behind less and less, a whole column at a time.
        int seen = 256;
        if (!front)
        {
            int far = Far(2 * cx + 1, 2 * (top0 - Look.TopRise) + 1, edges, out _, out _);
            seen = 0;
            foreach ((int upTo, int part) in columnsSeen)
                if (far < upTo)
                {
                    seen = part;
                    break;
                }
        }
        uint Shown(uint colour) => seen == 256 ? colour : Dimmed(colour, seen) | 0xFF000000;

        byte state = world.GetState(TileLayer.Wall, tx, ty);
        float share = GreenShare(state), hot = 0;
        bool green = IsGreen(i, j, share, 0xC01C);
        if (front && Basalt.Heat(state) > 0) hot = HotInWall(i, j, state);

        // Its sides, from its head to the ground: the front, and one to either side that turns away. It is jointed across every so often, and each piece between two joints is of a tone of its own.
        StuffLook stuff = look.Stuff;
        float phase = 7 * Own(i, j, 0xC023);
        for (int dx = -5; dx < 5; dx++)
        {
            int px = cx + dx;
            if ((uint)px >= BlockWidth) continue;
            float u = dx + 0.5f, out_ = MathF.Abs(u), slant = out_ < 2.4f ? 4 : 4 - (out_ - 2.4f) * 1.55f;
            int top = (int)MathF.Round(top0 + slant), foot = (int)MathF.Round(foot0 + slant);
            float hang = green ? 1 + 4 * Own(x + dx, j, 0xC020) * (0.4f + share) : 0, burns = hot > GlowsInWall && out_ > 3.2f ? 10 * hot * (0.55f + 0.45f * Own(i, 5, 0xC021)) : 0;
            for (int py = Math.Max(0, top); py < Math.Min(rows, foot); py++)
            {
                int down = py - top, left = foot - py, at = py * stride + px;
                uint shines = 0;
                if (seen == 0) cell[at] = Pack(Palette.Void);
                else if (down < hang)
                {
                    cell[at] = Shown(Pack(ToneOf(look.Moss, 2.8f - 0.45f * down - (u > 2.4f ? 1 : 0), 6)));
                    form[at] = Relief.Drawn(u < -2.4f ? -0.3 : u > 2.4f ? 0.3 : 0, 0, steps: true);
                }
                else if (left < burns) (cell[at], form[at]) = (shines = Pack(ToneOf(look.Glow, 3.4f * hot + 1 - 0.34f * left, 4)), Relief.FlatFront);
                else
                {
                    float piece = (down + phase) / JointEvery;
                    int which = (int)MathF.Floor(piece);
                    float under = (piece - which) * JointEvery, east = u < -2.4f ? -1.15f : u < 2.4f ? 0.12f * its : 1.15f, south = 0.02f, much = down < 1 ? 0.70f : down < 2 ? 0.86f : 1, shade = 1;
                    if (down > 2 && under < 1) (south, shade) = (0.9f, 0.74f);
                    else if (down > 2 && under < 2) south = -0.85f;
                    if (out_ > 4) shade *= 0.74f;
                    if (left < 3) (south, shade) = (0.35f, shade * (left < 2 ? 0.84f : 0.92f));
                    Rgba tone = stuff.Own[Math.Clamp((int)(3 * (0.5f + 0.7f * its + 0.5f * (Own(i * 8 + which, j, 0xC024) - 0.5f))), 0, 2)];
                    if (hot > GlowsInWall && left < 7 * hot) tone = Warmed(tone, hot);
                    float n = MathF.Sqrt(east * east + south * south + 1);
                    cell[at] = Shown(Pack(Raw(tone)));
                    form[at] = Relief.Hewn(east / n, 1 / n, (0.30f - south) / n, much, shade);
                }
                if (!glow.IsEmpty) glow[at] = shines;
            }
        }

        // Its head, which lies flat: lit along the edge that looks up the screen and to the left, darker along the other.
        float body = 3.6f + 1.5f * its;
        foreach (HeadPixel p in standingHead)
        {
            int px = cx + p.X, py = top0 + p.Y, at = py * stride + px;
            if ((uint)px >= BlockWidth || (uint)py >= (uint)rows) continue;
            if (seen == 0) cell[at] = Pack(Palette.Void);
            else
            {
                bool brim = Six(p.X, p.Y + 1, 4.15) >= 0;
                cell[at] = Shown(Pack(green
                    ? ToneOf(look.Moss, 2.6f + 0.9f * its + (p.Edge > 0 ? 1.2f : p.Edge < 0 ? -1.1f : 0) + 3.2f * (Mottle(x + p.X, y - up + p.Y) - 0.5f), 6)
                    : ToneOf(look.Stone, body + (brim ? 1.5f : p.Edge > 0 ? 0.9f : p.Edge < 0 ? -0.7f : 0), 7)));
                form[at] = Relief.Drawn(p.X < -2 ? -0.22 : p.X > 2 ? 0.22 : 0, brim ? 0.18 : p.Y < -2 ? -0.18 : 0, front: front);
            }
            if (!glow.IsEmpty) glow[at] = 0;
        }
    }

    // How many pixels a piece of a column is long, between two joints.
    const float JointEvery = 8.5f;

    // A soft field over some three pixels, for the lumps of moss.
    static float Mottle(int wx, int wy) => (float)Noise.VNoise(wx / 2.8, wy / 2.8, 0xC022);

    // Stone beside what glows.
    static Rgba Warmed(Rgba c, float hot) => new((byte)Math.Min(255, c.R * 1.18f + 18 * hot), (byte)Math.Min(255, c.G * 0.88f + 4 * hot), (byte)(c.B * 0.80f));

    // ---- The floor ----

    /// <summary>
    /// The floors of columns among the tiles from (tx0, ty0) to (tx1, ty1), laid over the ground painted there. `glow`, if there is one, takes the pixels that shine; it is laid out as the ground's picture is.
    /// </summary>
    static void ColumnFloors(World world, in Around a, Span<uint> pixels, Span<uint> glow, int stride, int tx0, int ty0, int tx1, int ty1)
    {
        if (!a.HasColumns) return;
        ColumnLook look = TerrainLooks.Columns;
        // A head reaches less than a tile past the tile it is of; and what is drawn on the row over the range says where the range's first row is in a head's shade.
        int x0 = tx0 * TS, y0 = ty0 * TS, wide = (tx1 - tx0 + 1) * TS, high = (ty1 - ty0 + 1) * TS;
        byte[] laid = System.Buffers.ArrayPool<byte>.Shared.Rent(wide * (high + 1));
        laid.AsSpan(0, wide * (high + 1)).Clear();
        for (int pass = 0; pass < 3; pass++) // the joints, then the heads, then what glows between them
            for (int j = 2 * ty0 - 2; j <= 2 * ty1 + 3; j++)
                for (int i = 2 * tx0 - 2; i <= 2 * tx1 + 3; i++)
                    if (Paved(world, a, i, j, out byte state)) PavedColumn(a, look, i, j, state, pass, x0, y0, wide, high, laid, pixels, glow, stride);
        // The ground just south of a head lies a little in its shade.
        for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
                if (laid[(y + 1) * wide + x] == 0 && laid[y * wide + x] != 0 && !a.IsWall(tx0 + x / TS, ty0 + y / TS)) pixels[y * stride + x] = Dimmed(pixels[y * stride + x], 215) | 0xFF000000;
        System.Buffers.ArrayPool<byte>.Shared.Return(laid);
    }

    // True if a column broken off level lies at a place of the lattice: one of a floor, but for one in twenty that is gone; or one of three a step past its edge, on open ground that is no water.
    static bool Paved(World world, in Around a, int i, int j, out byte state)
    {
        int tx = i >> 1, ty = j >> 1;
        state = 0;
        if (a.IsWall(tx, ty)) return false;
        if (IsColumns(world, tx, ty))
        {
            state = world.GetState(TileLayer.Ground, tx, ty);
            return Own(i, j, 0xC030) > 0.045f;
        }
        if (Own(i, j, 0xC031) >= 0.30f || !TakesColumns(a.Ground(tx, ty))) return false;
        // Which tile beside it is of the floor: the one its middle lies the nearer to.
        int beside = (i & 1) == 0 ? -1 : 1, over = (j & 1) == 0 && (i & 1) == 0 ? -1 : 1;
        return Beside(world, a, tx + beside, ty, ref state) || Beside(world, a, tx, ty + over, ref state) || Beside(world, a, tx - beside, ty, ref state);
    }

    static bool Beside(World world, in Around a, int tx, int ty, ref byte state)
    {
        if (a.IsWall(tx, ty) || !IsColumns(world, tx, ty)) return false;
        state = (byte)(world.GetState(TileLayer.Ground, tx, ty) & ~(Basalt.MostHeat << 3)); // nothing glows about one that stands alone
        return true;
    }

    // How hot a column is, from 0 to 1, by its tile's state: what glows does so a few columns together. In a wall's front, and in a floor, where it is along one side of a head and of every other one alone.
    static float HotInWall(int i, int j, byte state) =>
        Basalt.Heat(state) / (float)Basalt.MostHeat * Ramp(3.2f * (Own(Num.FloorDiv(i + 1, 3), Num.FloorDiv(j, 3), 0xC01E) - 0.42f)) * (0.5f + 0.5f * Own(i, j, 0xC01F));
    static float HotInFloor(int i, int j, byte state) =>
        Own(i, j, 0xC03B) > 0.55f ? 0 : Basalt.Heat(state) / (float)Basalt.MostHeat * Ramp(3 * (Own((i + 2) >> 2, (j + 1) >> 2, 0xC03A) - 0.66f));

    /// <summary>From how hot on a column of a wall, and one of a floor, is seen to glow.</summary>
    const float GlowsInWall = 0.12f, GlowsInFloor = 0.25f;

    /// <summary>
    /// How hot the hottest of a tile's columns is that is seen to glow, from 0 to 1: of the front of a wall, or of a floor; 0 for any other tile. The renderer lights the ground round it by that (WorldRenderer.Embers.cs).
    /// </summary>
    public static float Embers(World world, int tx, int ty)
    {
        bool wall = world.GetTile(TileLayer.Wall, tx, ty) == Tiles.ColumnWall;
        if (wall ? !IsFaced(world, tx, ty) : world.IsWall(tx, ty) || !IsColumns(world, tx, ty)) return 0;
        byte state = world.GetState(wall ? TileLayer.Wall : TileLayer.Ground, tx, ty);
        if (Basalt.Heat(state) == 0) return 0;
        float most = 0;
        for (int j = 2 * ty; j <= 2 * ty + 1; j++)
            for (int i = 2 * tx; i <= 2 * tx + 1; i++)
            {
                // (Of a wall's columns the two rows at its foot are its front.)
                float hot = !wall ? HotInFloor(i, j, state) : j == 2 * ty + 1 ? HotInWall(i, j, state) : 0;
                if (hot > (wall ? GlowsInWall : GlowsInFloor)) most = Math.Max(most, hot);
            }
        return most;
    }

    // A ground a lone column stands in: any that is not water, nor laid by hand.
    static bool TakesColumns(ushort ground) => ground != Tiles.None && TerrainLooks.Ground(ground).Water == null && !IsSlab(ground);

    static void PavedColumn(in Around a, ColumnLook look, int i, int j, byte state, int pass, int x0, int y0, int wide, int high, byte[] laid, Span<uint> pixels, Span<uint> glow, int stride)
    {
        int cx = i * ColumnStep + ColumnStep / 2 - x0, cy = j * ColumnStep + ((i & 1) != 0 ? ColumnStep / 2 : 0) - y0;
        if (cx < -6 || cx > wide + 6 || cy < -6 || cy > high + 6) return;
        if (pass == 0)
        {
            uint joint = Pack(look.Joint[(int)(look.Joint.Length * Own(i >> 1, j >> 1, 0xC032))]);
            foreach (HeadPixel p in jointed)
            {
                int px = cx + p.X, py = cy + p.Y;
                if ((uint)px >= (uint)wide || py < -1 || py >= high) continue;
                laid[(py + 1) * wide + px] = 1;
                if (py >= 0) pixels[py * stride + px] = InShade(a, joint, px + x0, py + y0);
            }
            return;
        }
        if (pass == 1)
        {
            float its = 0.6f * Own(i, j, 0xC033) + 0.4f * Own(i >> 1, (i + j) >> 1, 0xC034) - 0.5f;
            bool green = IsGreen(i, j, 0.9f * GreenShare(state), 0xC035);
            bool ashen = !green && 0.5f * Own(i, j, 0xC037) + 0.5f * Own(Num.FloorDiv(i, 3), j >> 1, 0xC038) < Basalt.Dust(state) * 0.8f / Basalt.MostDust, sunk = Own(i, j, 0xC039) < 0.10f;
            foreach (HeadPixel p in pavedHead)
            {
                int px = cx + p.X, py = cy + p.Y;
                if ((uint)px >= (uint)wide || (uint)py >= (uint)high) continue;
                Rgba colour;
                if (green) colour = ToneOf(look.Moss, 1.5f + 0.8f * its + 0.8f * p.Edge + 2.6f * (Mottle(px + x0, py + y0) - 0.5f), 4);
                else if (ashen) colour = ToneOf(look.Ash, 1.7f + its + (p.Edge > 0 ? 0.7f : p.Edge < 0 ? -0.5f : 0) + 1.4f * (Mottle(px + x0, py + y0) - 0.5f), 4);
                else
                {
                    // One that has sunk: its far side is in shade.
                    float tone = sunk ? 1.2f - (p.Y < -1 ? 1 : 0) - (p.X < -2 ? 0.6f : 0) + (p.Y > 2 ? 0.7f : 0) : 1.9f + 2.2f * its + (p.Edge > 0 ? 0.75f : p.Edge < 0 ? -0.5f : 0);
                    colour = ToneOf(look.Paving, tone, 5);
                }
                pixels[py * stride + px] = InShade(a, Pack(colour), px + x0, py + y0);
            }
            return;
        }
        // Where it still glows: along one side of a head, between it and the next.
        float hot = HotInFloor(i, j, state);
        if (hot <= GlowsInFloor) return;
        uint light = Pack(ToneOf(look.Glow, 0.8f + 2.4f * hot, 4));
        int side = (int)(3 * Own(i, j, 0xC03C));
        foreach (HeadPixel p in jointed)
        {
            if (Six(p.X, p.Y, 3.75) < 0 || !(side == 0 ? p.Y < -2 : side == 1 ? p.X < -1 && p.Y > -3 : p.X > 1 && p.Y > -3)) continue;
            int px = cx + p.X, py = cy + p.Y;
            if ((uint)px >= (uint)wide || (uint)py >= (uint)high || a.IsWall(Num.FloorDiv(px + x0, TS), Num.FloorDiv(py + y0, TS))) continue;
            pixels[py * stride + px] = light;
            if (!glow.IsEmpty) glow[py * stride + px] = light;
        }
    }

    // A pixel of the floor as what is built beside it shades it: the shadow every ground has (Shadow). (Before natural rock: FootShade.)
    static uint InShade(in Around a, uint colour, int wx, int wy)
    {
        int tx = Num.FloorDiv(wx, TS), ty = Num.FloorDiv(wy, TS);
        if (a.IsWall(tx, ty)) return colour;
        int walls = (Shades(a, tx, ty - 1) ? North : 0) | (Shades(a, tx - 1, ty) ? West : 0) | (Shades(a, tx + 1, ty) ? East : 0) | (Shades(a, tx - 1, ty - 1) ? NorthWest : 0) | (Shades(a, tx + 1, ty - 1) ? NorthEast : 0);
        int shade = walls == 0 ? 0 : Shadow(wx - tx * TS, wy - ty * TS, walls, wx, wy);
        return shade == 0 ? colour : Dimmed(colour, shade == 1 ? 215 : 179) | 0xFF000000;
    }
}
