// Ore in the rock's own blocks (milestone 26, decision 0187). The walls' hub is TerrainPainter.Walls.cs. The drawing it follows is tools/mockups/relief (relief.c, `grooved`), as the owner had it on 28 December 2026: "Now lodge the ores a bit more IN the stone. It sits too much as a plaster on top"; and of that,
// "Love the new ores. Ensure it fits to the natural grooves of eg. the stone."
//
// So it sits in hollows, deeper than the stone round it, and it follows the rock: long pieces run down a groove between two blocks, bent as that is bent; flat ones lie along a break across a block, and now and then in a block's face; small ones sit in what is left of the grooves; and one may lie over the
// brim, seen from above and from before at once. Nothing of it stands out of the rock.
//
// The pieces are drawn by hand, a letter to a pixel, and a letter says which way its pixel faces, so that light from any side shows a hollow:
//
//   k the dark under the stone's upper edge   < and > the hollow's sides, which are stone and look into it   _ the stone's lower edge, in the light   s a splinter of stone across it
//   1 metal in the shade of the edge   2 metal   3 a grain that is lighter   4 metal that looks up into the light   5 its glint   g green, in a corner of the hollow
//
// Where they lie is told by the block's own place and by its rock's grooves as they would run in a wall without end: so a piece stays where it is when the block beside it is dug away.
//
// On a glint stands a small white star now and then, as on marble (WorldRenderer.Ores.cs): where, OreStars says.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // Long ones, for a groove that runs down: three large, three middling, three small.
    static readonly string[][] tallPieces =
    [
        [".kkk.", "k12k.", "<12k.", "<23s>", "k2s3>", "<333>", ".<34>", ".<45>", "..g_."], ["..kk.", ".k12k", ".<23>", "<233>", "<3s3>", "<34k.", "<45>.", "._g.."], [".kk..", "k12k.", "<232>", "<s33>", ".<34>", ".<43>", ".<5g.", "..__."],
        [".kk.", "k12k", "<23>", "<s3>", "<45>", ".__."], [".kk.", "k12>", "<33>", "<34>", "k5g.", ".__."], [".kk.", "<12k", "<23>", ".<4>", ".<5>", "..g."],
        ["kk.", "<2>", "<4>", ".__"], [".kk", "<1>", "<3>", "<5>", "._."], [".k.", "<2>", "<3>", "_g."],
    ];

    // Flat ones, for one that runs across, and for a face: four large, three middling, two small.
    static readonly string[][] flatPieces =
    [
        ["..kkkk...", ".k1221kk.", "k1233s21k", "<2334s22>", "<2345s33>", ".g244_34>", "..___.__."], ["......kkk", "...kkk12>", ".kk12233>", "k1223s33>", "<2s3345>.", "<344.4g..", ".___.__.."],
        ["kkk......", "<12kkk...", "<2332s1k.", ".<3s3322k", "..<33s45>", "...g4344>", "....____."], ["...kkkk.", ".kk1221k", "k122s33>", "<2s3345>", "<334s4>.", ".g4.__..", "..__...."],
        ["..kkk..", "kk122kk", "<23s32>", ".<345g.", "..___.."], [".kkk...", "k122kkk", "<33s22>", ".g<453>", "...___."], ["...kkk.", "kkk221k", "<22s33>", "<354>g.", ".___..."],
        [".kkk", "k123", "<345", ".___"], ["kkk.", "<23k", ".45>", ".__."],
    ];

    // And those that lie over the brim: their first row is on the top, their second the edge itself.
    static readonly string[][] brimPieces = [[".2332.", "<4554>", "k1222k", ".k12k."], [".32...", "<454>.", "k122k.", ".k2k.."], [".223.", "<454>", "k12k.", ".k3k.", "..__."]];

    // What is tried for each block of ore, in turn: how likely, how large (0 to 2), and whether it is to lie along a break or in a face rather than down a groove.
    static readonly (double Chance, int Size, bool Flat)[] tries = [(1, 0, false), (0.85, 1, false), (0.75, 1, true), (0.35, 1, false), (0.42, 2, false), (0.42, 2, false), (0.42, 2, false), (0.42, 2, false), (0.42, 2, false)];

    const int OreTries = 60, OrePieces = 10;

    // One piece as it lies: which drawing, whether it is turned about, where its corner is from the block's (across, and down from the front's first row), and whether it is one of the tall ones, or lies over the brim.
    readonly record struct OrePiece(string[] Art, bool Turned, int X, int Y, bool Tall, bool Brim)
    {
        public int Wide => Art[0].Length;
        public int High => Art.Length;

        /// <summary>The letter at a place of it, turned about if it is: what looked east looks west.</summary>
        public char At(int u, int v)
        {
            char c = Art[v][Turned ? Wide - 1 - u : u];
            return !Turned ? c : c == '<' ? '>' : c == '>' ? '<' : c;
        }
    }

    static double OreChance(int tx, int ty, int k) => Hash.Hash2(tx, ty, 0x04E0 + k);

    // The grooves of a front as they would run in a wall without end: for each pixel of the block and LineSide to either side of it, which way a groove runs there, 0 for none.
    const int LineSide = 3, LineWide = TS + 2 * LineSide;
    const byte RunsDown = 1, RunsAcross = 2;

    static void LinesOf(int tx, int ty, WallLook look, Span<byte> lines)
    {
        lines.Clear();
        int first = tx * TS - LineSide;
        if (look.Mass is not { } m)
        {
            int salt = Hash.Mix(ty, 0xFACE), phase = Hash.Below(ty, 0, 0xFA5E, LumpHeight);
            for (int v = 0; v < FrontHigh; v++)
                for (int u = 0; u < LineWide; u++)
                    if (JointAt(first + u, v - Look.FrontRise + phase, salt, out (float X, float Y) way)) lines[v * LineWide + u] = Math.Abs(way.Y) >= Math.Abs(way.X) ? RunsDown : RunsAcross;
            return;
        }
        int block0 = (int)MathF.Floor(first / m.Pitch) - 2, blocks = (int)MathF.Ceiling(LineWide / m.Pitch) + 5;
        for (int i = block0; i < block0 + blocks; i++)
        {
            // Its lowest break, from the groove west of it to the one east.
            for (int u = 0; u < LineWide; u++)
                if (BreakAt(m, i, ty, first + u + 0.5f) is var y and >= 0 and < FrontHigh && first + u + 0.5f > GrooveAt(m, i, ty, y) && first + u + 0.5f < GrooveAt(m, i + 1, ty, y)) lines[(int)y * LineWide + u] = RunsAcross;
            for (int v = 0; v < FrontHigh; v++)
                if ((int)MathF.Floor(GrooveAt(m, i, ty, v + 0.5f)) - first is >= 0 and < LineWide and var at) lines[v * LineWide + at] = RunsDown;
        }
    }

    // How far down the lowest break across a block of a mass runs, at a place along it; under 0 for one that is whole. As Carve has it.
    static float BreakAt(MassLook m, int i, int row, float px)
    {
        if (Of(i, row, 898) >= m.Cracks) return -1;
        int last = Of(i, row, 899) < m.Cracks * 0.55f ? 1 : 0;
        float middle = (BeginsAt(m, i, row) + BeginsAt(m, i + 1, row)) / 2, y = last == 0 ? Of(i, row, 900, FrontHigh * 0.28f, FrontHigh * 0.74f) : Of(i, row, 901, FrontHigh * 0.55f, FrontHigh * 0.80f);
        return y + Of(i, row, 902 + last, -0.32f, 0.32f) * (px - middle) + 0.7f * Waver(px / 2.6f, i * 3.0f + last, 904);
    }

    // Where the pixels of a piece come to lie: a tall one is laid row by row and a flat one column by column, each moved as the groove goes that it lies in. `moved` takes how far, for each row or column.
    static void Bend(in OrePiece p, ReadOnlySpan<byte> lines, Span<int> moved)
    {
        moved.Clear();
        if (p.Brim) return;
        int long_ = p.Tall ? p.High : p.Wide, middle = long_ / 2, across = p.Tall ? p.X + p.Wide / 2 : p.Y + (p.High - 1) / 2;
        byte kind = p.Tall ? RunsDown : RunsAcross;
        // From its middle to either end, each step to the nearest pixel of the groove, by one at the most.
        static bool Runs(ReadOnlySpan<byte> lines, bool tall, byte kind, int along, int across)
        {
            (int x, int y) = tall ? (across, along) : (along, across);
            return x >= -LineSide && x < TS + LineSide && y >= 0 && y < FrontHigh && lines[y * LineWide + x + LineSide] == kind;
        }
        int from = p.Tall ? p.Y : p.X;
        if (!Runs(lines, p.Tall, kind, from + middle, across) && !Runs(lines, p.Tall, kind, from + middle, across - 1) && !Runs(lines, p.Tall, kind, from + middle, across + 1)) return; // it lies in a face
        foreach (int way in (ReadOnlySpan<int>)[-1, 1])
        {
            int at = across;
            for (int k = middle; k >= 0 && k < long_; k += way)
            {
                if (Runs(lines, p.Tall, kind, from + k, at)) { }
                else if (Runs(lines, p.Tall, kind, from + k, at - 1)) at--;
                else if (Runs(lines, p.Tall, kind, from + k, at + 1)) at++;
                moved[k] = Math.Clamp(at - across, -2, 2);
            }
        }
    }

    // Which pieces of ore lie in a block's front.
    static int PiecesOf(int tx, int ty, WallLook look, ReadOnlySpan<byte> lines, Span<OrePiece> into)
    {
        Span<bool> taken = stackalloc bool[LineWide * FrontHigh];
        Span<int> moved = stackalloc int[16];
        taken.Clear();
        int have = 0;
        for (int t = 0; t < tries.Length && have < into.Length - 1; t++)
        {
            (double chance, int size, bool flat) = tries[t];
            double Of(int k) => Hash.Hash2(tx * 16 + t, ty, 0x0500 + k);
            if (Of(0) > chance) continue;
            string[] art = !flat ? tallPieces[size * 3 + (int)(3 * Of(1))] : Of(5) < 0.5 ? flatPieces[(int)(4 * Of(1))] : flatPieces[4 + (int)(3 * Of(1))];
            bool turned = Of(2) < 0.5;
            OrePiece best = default;
            double most = double.NegativeInfinity;
            for (int e = 0; e < OreTries; e++)
            {
                double Try(int k) => Hash.Hash2(tx * 16 + t, ty * 64 + e, 0x0510 + k);
                int y = 2 + (int)((FrontHigh - 4 - art.Length) * Try(0)), x = (int)((TS - art[0].Length + 1) * Try(1));
                var p = new OrePiece(art, turned, x, y, !flat, false);
                // On a groove that runs its way, by how much of that lies under its middle; the large one near the block's own middle.
                double score = -0.4 * Math.Abs(x + art[0].Length / 2.0 - TS / 2.0) * (size == 0 ? 1.6 : 0.6);
                int hit = 0;
                if (flat)
                {
                    for (int u = 1; u < p.Wide - 1; u++)
                        for (int k = -1; k <= 1; k++)
                            if (lines[(y + (p.High - 1) / 2 + k) * LineWide + x + u + LineSide] == RunsAcross) hit += k == 0 ? 2 : 1;
                    // (Never across a groove that runs down.)
                    for (int v = 0; v < p.High; v++)
                        for (int u = 0; u < p.Wide; u++)
                            if (art[v][u] != '.' && lines[(y + v) * LineWide + x + u + LineSide] == RunsDown) score -= 0.9;
                }
                else
                    for (int v = 0; v < p.High; v++)
                        for (int k = -1; k <= 1; k++)
                            if (lines[(y + v) * LineWide + Math.Clamp(x + p.Wide / 2 + k + LineSide, 0, LineWide - 1)] == RunsDown) hit += k == 0 ? 3 : 1;
                score += (flat ? 0.7 : 1.0) * hit;
                if (!flat && hit < p.High) score -= 14;
                if (score <= most || Overlaps(p, lines, taken, moved)) continue;
                (best, most) = (p, score);
            }
            if (most < (size == 0 ? -20 : flat ? -7 : -2)) continue;
            Take(best, lines, taken, moved);
            into[have++] = best;
        }
        // And over the brim, where a groove comes up to it.
        if (OreChance(tx, ty, 90) < 0.55)
        {
            string[] art = brimPieces[(int)(3 * OreChance(tx, ty, 91))];
            int at = -1;
            for (int k = 0, from = (int)(TS * OreChance(tx, ty, 92)); k < TS && at < 0; k++)
                if (lines[2 * LineWide + (from + k) % TS + LineSide] == RunsDown) at = (from + k) % TS;
            if (at < 0) at = 4 + (int)(8 * OreChance(tx, ty, 93));
            var p = new OrePiece(art, OreChance(tx, ty, 94) < 0.5, Math.Clamp(at - art[0].Length / 2, 0, TS - art[0].Length), 0, false, true);
            if (!Overlaps(p, lines, taken, moved)) into[have++] = p;
        }
        return have;
    }

    static bool Overlaps(in OrePiece p, ReadOnlySpan<byte> lines, ReadOnlySpan<bool> taken, Span<int> moved)
    {
        Bend(p, lines, moved);
        for (int v = 0; v < p.High; v++)
            for (int u = 0; u < p.Wide; u++)
            {
                if (p.At(u, v) == '.') continue;
                int x = p.X + u + (p.Tall ? moved[v] : 0), y = p.Y + v + (p.Tall ? 0 : moved[u]);
                if (x < -1 || x > TS || y < 0 || y >= FrontHigh - 2) return true;
                if (taken[y * LineWide + x + LineSide]) return true;
            }
        return false;
    }

    // Marks where a piece lies, and a pixel to each side of it.
    static void Take(in OrePiece p, ReadOnlySpan<byte> lines, Span<bool> taken, Span<int> moved)
    {
        Bend(p, lines, moved);
        for (int v = 0; v < p.High; v++)
            for (int u = 0; u < p.Wide; u++)
            {
                if (p.At(u, v) == '.') continue;
                int x = p.X + u + (p.Tall ? moved[v] : 0) + LineSide, y = p.Y + v + (p.Tall ? 0 : moved[u]);
                if ((uint)y >= FrontHigh) continue;
                for (int k = -1; k <= 1; k++)
                    if ((uint)(x + k) < LineWide) taken[y * LineWide + x + k] = true;
            }
    }

    // The ore of a block's front, laid in its rock as that is carved and coloured. `cell` and `form` begin at the first row of the wall's cell.
    static void OreInFront(int tx, int ty, ushort wall, WallLook look, in Carving carved, Span<uint> cell, Span<uint> form, int stride)
    {
        OreLook ore = TerrainLooks.Ore(wall);
        Span<byte> lines = stackalloc byte[LineWide * FrontHigh];
        LinesOf(tx, ty, look, lines);
        Span<OrePiece> pieces = new OrePiece[OrePieces];
        int many = PiecesOf(tx, ty, look, lines, pieces);
        Span<int> moved = stackalloc int[16];
        for (int k = 0; k < many; k++)
        {
            OrePiece p = pieces[k];
            Bend(p, lines, moved);
            // One over the brim hangs from where the front begins under it.
            int down = p.Y;
            if (p.Brim)
            {
                int first = 0, column = p.X + p.Wide / 2;
                while (first < BandHigh + 5 && cell[first * stride + column] == 0) first++;
                down = first - BandHigh - 1;
            }
            for (int v = 0; v < p.High; v++)
                for (int u = 0; u < p.Wide; u++)
                {
                    char c = p.At(u, v);
                    int x = p.X + u + (p.Tall ? moved[v] : 0), y = down + v + (p.Tall || p.Brim ? 0 : moved[u]), row = y + BandHigh;
                    if (c == '.' || (uint)x >= TS || row < 0 || row >= BandHigh + FrontHigh) continue;
                    bool onTop = p.Brim && v == 0;
                    int at = row * stride + x;
                    if (onTop ? c is < '1' or > '5' : cell[at] == 0) continue;
                    if (!onTop && carved.Part[(y + CarveOver) * CarveWide + x + CarveSide] >= SunkPart) continue; // behind a stone that lies before the wall
                    Lay(c, ore, look, onTop, x - p.X - p.Wide / 2, ref cell[at], ref form[at]);
                }
        }
    }

    // One pixel of a piece, over the stone that is there.
    static void Lay(char c, OreLook ore, WallLook look, bool onTop, int fromMiddle, ref uint pixel, ref uint form)
    {
        StuffLook stuff = look.Stuff!;
        if (c is 'k' or '<' or '>' or '_' or 's')
        {
            if (c == 'k')
            {
                Rgba tone = stuff.Own[0];
                (pixel, form) = (Pack(new Rgba((byte)(tone.R * stuff.Groove.R), (byte)(tone.G * stuff.Groove.G), (byte)(tone.B * stuff.Groove.B))), Relief.FlatFront);
                return;
            }
            // Stone, turned the way the letter says.
            if ((form & Relief.HewnBit) == 0) pixel = Pack(Raw(stuff.Own[1]));
            form = c switch { '<' => Relief.Hewn(0.70, 0.70, 0.14), '>' => Relief.Hewn(-0.70, 0.70, 0.14), '_' => Relief.Hewn(0, 0.64, 0.96), _ => Relief.Hewn(0, 0.96, 0.57) };
            return;
        }
        // Metal is drawn: its tones are its own, and light moves them by a step. What lies in the shade of the stone over it looks down.
        Rgba own = c == 'g' ? ore.Green ?? ore.Tones[2] : ore.Tones[c switch { '1' => 1, '2' => 2, '3' or '4' => 3, _ => 5 }];
        double lean = Math.Clamp(-0.08 * fromMiddle, -0.24, 0.24);
        (pixel, form) = (Pack(own), Relief.Drawn(lean, c == '1' ? 0.05 : c == '4' ? 0.30 : 0.15, front: !onTop, steps: true));
    }

    // In the worn edge of a block's top: flat pieces, level with the stone, a dark line behind each where the hollow's far rim is.
    static void OreInTop(int tx, int ty, ushort wall, bool faced, Span<uint> cell, Span<uint> form, int stride)
    {
        OreLook ore = TerrainLooks.Ore(wall);
        int rows = faced ? BandHigh : TS;
        for (int k = 0; k < (faced ? 3 : 7); k++)
        {
            double Of(int j) => OreChance(tx, ty, 100 + 8 * k + j);
            double wide = 1.2 + 1.1 * Of(0), high = wide * (0.55 + 0.25 * Of(1)), x = 2 + 12 * Of(2), y = 1 + (rows - 2) * Of(3);
            if (Of(4) > 0.75) continue;
            for (int v = Math.Max(0, (int)(y - high - 1)); v <= Math.Min(rows - 1, (int)(y + high + 1)); v++)
                for (int lx = Math.Max(0, (int)(x - wide - 1)); lx <= Math.Min(TS - 1, (int)(x + wide + 1)); lx++)
                {
                    double dx = (lx + 0.5 - x) / wide, dy = (v + 0.5 - y) / high;
                    int at = v * stride + lx;
                    // (Only in the stone that is seen: not where the outline is, nor in the dark.)
                    if (dx * dx + dy * dy > 1 || (form[at] & Relief.HewnBit) == 0 && !InWorn(cell, stride, rows, lx, v) || cell[at] == 0) continue;
                    (cell[at], form[at]) = (Pack(ore.Tones[dy < -0.35 ? 1 : 2 + (int)(1.99 * Of(5))]), Relief.Drawn(0, 0, front: (form[at] & Relief.FrontBit) != 0, steps: true));
                }
        }
    }

    // Whether a pixel of a top is stone yet, and none of the steps down into the dark.
    static bool InWorn(ReadOnlySpan<uint> cell, int stride, int rows, int lx, int v)
    {
        uint pixel = cell[v * stride + lx];
        if (pixel == 0 || pixel == Pack(Palette.Void)) return false;
        foreach (Rgba step in Palette.Gloom)
            if (pixel == Pack(step)) return false;
        return true;
    }

    // Whether a place on a face is in the gap between two lumps of it, and which way that gap runs: the lumps' own points (TerrainPainter.Faces.cs), all of them, wherever they fall, so that the answer is the place's own whatever stands beside it.
    static bool JointAt(int x, int y, int salt, out (float X, float Y) way)
    {
        const int lw = LumpWidth, lh = LumpHeight, jitterX = lw / 2 - 2, jitterY = lh / 2 - 2;
        int row = Num.FloorDiv(y, lh), d1 = int.MaxValue, d2 = int.MaxValue, x1 = 0, y1 = 0, x2 = 0, y2 = 0;
        for (int j = row - 1; j <= row + 1; j++)
        {
            int along = (j & 1) != 0 ? lw / 2 : 0, column = Num.FloorDiv(x - along, lw);
            for (int i = column - 1; i <= column + 1; i++)
            {
                uint h = Hash.Bits(i, j, salt);
                int px = i * lw + along + lw / 2 + (int)((h & 0xFF) * (uint)(2 * jitterX + 1) >> 8) - jitterX, py = j * lh + lh / 2 + (int)(((h >> 8) & 0xFF) * (uint)(2 * jitterY + 1) >> 8) - jitterY;
                int dx = x - px, dy = y - py, d = dx * dx + dy * dy;
                if (d < d1) (d2, x2, y2, d1, x1, y1) = (d1, x1, y1, d, px, py);
                else if (d < d2) (d2, x2, y2) = (d, px, py);
            }
        }
        long between = d2 - d1, ex = x2 - x1, ey = y2 - y1, apart = ex * ex + ey * ey;
        double length = Math.Sqrt(Math.Max(1, apart));
        way = ((float)(-ey / length), (float)(ex / length)); // across the line from the one's middle to the other's
        return between * between < 4 * apart;
    }

    /// <summary>
    /// Where on a block of ore a star may stand, in art pixels of the world, as the walls are drawn on the screen: on the glints of the pieces in its front. It adds them to a list. Whether one is out of the dark the wall's picture says (IsGlint).
    /// </summary>
    public static void OreStars(World world, int tx, int ty, List<(int X, int Y, int Row)> into)
    {
        ushort wall = world.GetTile(TileLayer.Wall, tx, ty);
        if (!Tiles.IsOre(wall) || !IsFaced(world, tx, ty)) return;
        WallLook look = TerrainLooks.Wall(wall);
        Span<byte> lines = stackalloc byte[LineWide * FrontHigh];
        LinesOf(tx, ty, look, lines);
        Span<OrePiece> pieces = new OrePiece[OrePieces];
        int many = PiecesOf(tx, ty, look, lines, pieces);
        Span<int> moved = stackalloc int[16];
        for (int k = 0; k < many; k++)
        {
            OrePiece p = pieces[k];
            if (p.Brim) continue;
            Bend(p, lines, moved);
            for (int v = 0; v < p.High; v++)
                for (int u = 0; u < p.Wide; u++)
                    if (p.At(u, v) == '5') into.Add((tx * TS + p.X + u + (p.Tall ? moved[v] : 0), ty * TS - Look.FrontRise + p.Y + v + (p.Tall ? 0 : moved[u]), ty));
        }
    }

    /// <summary>True if a pixel of a wall's picture is a glint on ore.</summary>
    public static bool IsGlint(uint pixel, ushort wall) => pixel == Pack(TerrainLooks.Ore(wall).Tones[5]);
}
