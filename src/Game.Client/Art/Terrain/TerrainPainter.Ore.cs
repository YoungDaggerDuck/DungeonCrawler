// Ore in the rock's own blocks (milestone 26, decision 0187). The walls' hub is TerrainPainter.Walls.cs; the drawing it follows, stroke for stroke, is tools/mockups/oreblocks.py, number 2, which the owner chose on 28 December 2026.
//
// A block with ore in it is painted as its rock is, and then the ore is laid in it. It is seen from every side a block shows:
//
//   on its front   nuggets sit wedged in the joints between the rock's stones, the largest where joints meet, each long the way its joint runs. One sees them from before: they stand out a little, light lies along their upper edge and it is dark under them. The rock's
//                  lip is dark over them and lit below, green lies in the hollows, and from the largest a tear of it runs down now and then
//   on its top     one looks down on them: flat, broad, all in the light, a dark line behind each where the hollow's far rim is and a lit one before it. Nothing lies on the edge between, nor over it
//
// Where they lie is told by the block's own place and by its rock, as if it stood in a wall without end: so that a nugget stays where it is when the block beside it is dug away.
//
// The largest have a small white star now and then, as marble has (WorldRenderer.Ores.cs): where, OreStars says.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // The nuggets of a front: how large each is, the first the largest; how far apart they keep; and in which rows and columns of the face their middles lie.
    static readonly double[] nuggets = [2.55, 2.15, 1.8, 1.45, 1.15];
    const double NuggetGap = 1.4;
    const int NuggetTop = 4, NuggetFoot = 11, NuggetSide = 2;

    // A nugget in a front: its middle, how large it is, and which way it lies.
    readonly record struct Nugget(int X, int Y, double Size, double AlongX, double AlongY);

    // What lies on a top, as it is seen from above: tones by number. The larger ones first.
    static readonly string[][] flakes =
    [
        [".4443.", "345443", ".3332."], ["..443.", "345433", ".332.."], [".443.", "34543", ".333."], ["443.", "3543"], [".443", "3532"], ["443", "33."], [".43", "342"], ["43"], ["4"],
    ];

    // Where on a top they lie, from its corner, and how large: a block with a front, which shows half its top, and one without, which shows all of it.
    static readonly (double X, double Y, double MoreX, double MoreY, int Kind)[] onBand = [(4.4, 3.6, 2.6, 0, 0), (11.6, 4.6, 1.6, -1.6, 3), (8.6, 2.2, 2.0, 0, 5), (1.9, 5.1, 1.2, 0, 7)];
    static readonly (double X, double Y, double MoreX, double MoreY, int Kind)[] onWhole = [(4.0, 3.8, 2.0, 1.0, 0), (11.2, 5.6, 1.6, 1.4, 2), (6.4, 9.8, 2.4, 1.0, 1), (12.4, 12.6, 0, 0, 5), (2.6, 12.8, 0, 0, 5), (8.6, 2.0, 0, 0, 7)];

    static double OreChance(int tx, int ty, int k) => Hash.Hash2(tx, ty, 0x04E0 + k);

    // The ore of a block, laid on its rock as that is painted. `cell` starts at the first row of the wall's top.
    static void OreIn(int tx, int ty, ushort wall, bool faced, Span<uint> cell, int stride)
    {
        OreLook ore = TerrainLooks.Ore(wall);
        WallLook look = TerrainLooks.Wall(wall);
        Flakes(tx, ty, ore, look, faced, cell, stride);
        if (faced) Nuggets(tx, ty, ore, look, cell[(Look.TopRise * stride)..], stride);
    }

    // ---- on the front

    static void Nuggets(int tx, int ty, OreLook ore, WallLook look, Span<uint> face, int stride)
    {
        Span<Nugget> lie = stackalloc Nugget[nuggets.Length];
        int many = NuggetsOf(tx, ty, lie);
        Span<sbyte> tones = stackalloc sbyte[TS * TS]; // -1 where there is no ore
        tones.Fill(-1);
        for (int k = 0; k < many; k++) Shape(tx, ty, ore, lie[k], tones);
        bool Metal(ReadOnlySpan<sbyte> t, int x, int y) => x is >= 0 and < TS && y is >= 0 and < TS && t[y * TS + x] >= 0;
        // The rock's lips first, each a step of its own tones; then the green; then the ore.
        for (int y = 2; y < TS - 1; y++)
            for (int x = 0; x < TS; x++)
            {
                ref uint pixel = ref face[y * stride + x];
                if (pixel == 0 || tones[y * TS + x] >= 0) continue;
                bool over = Metal(tones, x, y + 1) || Metal(tones, x + 1, y), under = !over && y < TS - 2 && (Metal(tones, x, y - 1) || Metal(tones, x - 1, y)), joint = pixel == Pack(look.Crack);
                if (ore.Green.Length > 0 && (over || joint) && (over || under || Metal(tones, x - 1, y - 1) || Metal(tones, x + 1, y - 1) || Metal(tones, x - 1, y + 1) || Metal(tones, x + 1, y + 1))
                    && Noise.VNoise((tx * TS + x) / 2.6, (ty * TS + y) / 2.6, 0x04F1) > 0.60)
                    pixel = Pack(ore.Green[0]);
                else if (over) pixel = Pack(pixel == Pack(look.Glint) ? look.Shade : look.Crack);
                else if (under && !joint) pixel = Pack(pixel == Pack(look.Shade) ? look.Mid : pixel == Pack(look.Mid) ? look.Light : look.Glint);
            }
        for (int y = 0; y < TS; y++)
            for (int x = 0; x < TS; x++)
                if (tones[y * TS + x] is >= 0 and var tone && face[y * stride + x] != 0) face[y * stride + x] = Pack(ore.Front[tone]);
        if (ore.Green.Length == 0) return;
        for (int k = 0; k < many; k++)
        {
            if (lie[k].Size <= 1.5 || OreChance(tx * 7 + k, ty, 71) >= 0.55) continue;
            // From the middle of its lowest row.
            int from = -1, first = 0, last = 0;
            for (int y = 0; y < TS; y++)
                for (int x = 0; x < TS; x++)
                {
                    if (tones[y * TS + x] < 0 || Math.Abs(x - lie[k].X) > 4 || Math.Abs(y - lie[k].Y) > 4) continue;
                    if (y != from) (from, first) = (y, x);
                    last = x;
                }
            int at = (first + last) / 2, length = 2 + (int)(3 * OreChance(tx * 7 + k, ty, 72));
            for (int j = 0; j < length && from + 1 + j < TS - 2; j++)
                if (face[(from + 1 + j) * stride + at] != 0 && tones[(from + 1 + j) * TS + at] < 0) face[(from + 1 + j) * stride + at] = Pack(ore.Green[j < 2 ? 1 : 2]);
        }
    }

    // One nugget's pixels, by number of tone: three over most of it, two on the side away from the light, one along its foot and in its upper left corner where the rock's lip is over it, and a light place with a glint in it.
    static void Shape(int tx, int ty, OreLook ore, Nugget n, Span<sbyte> tones)
    {
        const int r = 4, side = 2 * r + 1;
        Span<bool> on = stackalloc bool[side * side];
        for (int j = -r; j <= r; j++)
            for (int i = -r; i <= r; i++)
            {
                int x = n.X + i, y = n.Y + j;
                if (x is < 0 or >= TS || y is < 3 or >= TS - 2 || tones[y * TS + x] >= 0) continue;
                double along = i * n.AlongX + j * n.AlongY, across = -i * n.AlongY + j * n.AlongX, ragged = 0.42 * (Noise.VNoise((tx * TS + x) / 1.8, (ty * TS + y) / 1.8, 0x04F2) - 0.5);
                double far = ore.Cubes ? Math.Max(Math.Abs(along) / 1.05, Math.Abs(across) / 0.86) + 0.3 * ragged : Math.Sqrt(along * along / (1.22 * 1.22) + across * across / (0.88 * 0.88)) + ragged;
                on[(j + r) * side + i + r] = far < n.Size;
            }
        bool On(ReadOnlySpan<bool> o, int i, int j) => i is >= -r and <= r && j is >= -r and <= r && o[(j + r) * side + i + r];
        for (int j = -r; j <= r; j++)
            for (int i = -r; i <= r; i++)
            {
                if (!On(on, i, j)) continue;
                bool top = !On(on, i, j - 1), west = !On(on, i - 1, j), foot = !On(on, i, j + 1);
                double down = (i * 0.55 + j * 0.84) / n.Size;
                int tone = down < 0.22 ? 3 : 2;
                if (foot && down > 0.5) tone = 1;
                if (top) tone = west ? 1 : 2;
                else if (Math.Abs(j + 0.18 * n.Size) < 0.62)
                {
                    if (Math.Abs(i + 0.34 * n.Size) < 0.62) tone = n.Size > 1.5 ? 5 : 4;
                    else if (i < 0.1 * n.Size) tone = 4;
                }
                tones[(n.Y + j) * TS + n.X + i] = (sbyte)tone;
            }
    }

    // Where the nuggets of a block's front lie: the largest where the most joints meet, the next where there is room; and if the joints have not room for three, the rest in the stones.
    static int NuggetsOf(int tx, int ty, Span<Nugget> lie)
    {
        const int margin = 3, wide = TS + 2 * margin;
        int salt = Hash.Mix(ty, 0xFACE), phase = Hash.Below(ty, 0, 0xFA5E, LumpHeight);
        Span<bool> joints = stackalloc bool[wide * wide];
        Span<(float X, float Y)> ways = stackalloc (float, float)[wide * wide];
        for (int y = -margin; y < TS + margin; y++)
            for (int x = -margin; x < TS + margin; x++)
                joints[(y + margin) * wide + x + margin] = JointAt(tx * TS + x, y + phase, salt, out ways[(y + margin) * wide + x + margin]);
        // How good a place each is, best first: by how much joint there is about it, and a little chance.
        Span<(double Score, int X, int Y)> places = stackalloc (double, int, int)[(NuggetFoot - NuggetTop + 1) * (TS - 2 * NuggetSide)];
        int count = 0;
        for (int y = NuggetTop; y <= NuggetFoot; y++)
            for (int x = NuggetSide; x < TS - NuggetSide; x++)
            {
                bool joint = joints[(y + margin) * wide + x + margin];
                double score = 0.45 * Hash.Hash2(tx * TS + x, ty * TS + y, 0x04F3) - (joint ? 0 : 10);
                for (int j = -margin; j <= margin && joint; j++)
                    for (int i = -margin; i <= margin; i++)
                        if (joints[(y + j + margin) * wide + x + i + margin]) score += about[(j + margin) * (2 * margin + 1) + i + margin];
                places[count++] = (score, x, y);
            }
        places.Sort(static (a, b) => a.Score != b.Score ? b.Score.CompareTo(a.Score) : a.Y != b.Y ? a.Y.CompareTo(b.Y) : a.X.CompareTo(b.X));
        int have = 0;
        foreach ((double score, int x, int y) in places)
        {
            bool few = score < -5; // no joint is left
            if (have >= (few ? 3 : nuggets.Length)) break;
            double size = few ? Math.Max(1.45, nuggets[have]) : nuggets[have];
            bool free = true;
            for (int k = 0; k < have && free; k++)
            {
                double dx = lie[k].X - x, dy = lie[k].Y - y, off = size + lie[k].Size + NuggetGap;
                free = dx * dx + dy * dy >= off * off;
            }
            if (!free) continue;
            (float ax, float ay) = few ? (1, 0) : ways[(y + margin) * wide + x + margin];
            lie[have++] = new Nugget(x, y, size, ax, ay);
        }
        return have;
    }

    // A soft round brush, seven pixels across, that weighs how much joint there is about a place.
    static readonly double[] about = [.. from j in Enumerable.Range(-3, 7) from i in Enumerable.Range(-3, 7) select Math.Exp(-(i * i + j * j) / (2 * 1.5 * 1.5)) / (2 * Math.PI * 1.5 * 1.5)];

    // Whether a place on a face is in the gap between two lumps of it, and which way that gap runs: Rock's own points (TerrainPainter.Faces.cs), all of them, wherever they fall, so that the answer is the place's own whatever stands beside it.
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

    // ---- on the top

    static void Flakes(int tx, int ty, OreLook ore, WallLook look, bool faced, Span<uint> cell, int stride)
    {
        int rows = faced ? Look.TopRise : TS;
        for (int k = 0; k < (faced ? onBand : onWhole).Length; k++)
        {
            (string[] art, int left, int top) = Flake(tx, ty, faced, k);
            for (int j = -1; j <= art.Length; j++)
                for (int i = 0; i < art[0].Length; i++)
                {
                    int x = left + i, y = top + j;
                    if (y < 0 || y >= (faced ? rows - 1 : rows)) continue;
                    ref uint pixel = ref cell[y * stride + x];
                    double seen = SeenThrough(pixel, look);
                    if (seen <= 0) continue;
                    char mark = j >= 0 && j < art.Length ? art[j][i] : '.', below = j + 1 >= 0 && j + 1 < art.Length ? art[j + 1][i] : '.', above = j - 1 >= 0 && j - 1 < art.Length ? art[j - 1][i] : '.';
                    if (mark != '.') pixel = Pack(Dimmed(ore.Top[mark - '0'], seen));
                    else if (below != '.') pixel = Pack(Dimmed(look.Shade, seen)); // behind it
                    else if (above != '.' && seen >= 1) pixel = Pack(look.Lip ?? look.RimLight); // and before it
                }
        }
    }

    // One of the flakes of a block's top: its picture, and where its corner is in the wall's cell.
    static (string[] Art, int Left, int Top) Flake(int tx, int ty, bool faced, int k)
    {
        (double X, double Y, double MoreX, double MoreY, int Kind) at = (faced ? onBand : onWhole)[k];
        double x = at.X + at.MoreX * OreChance(tx, ty, 2 * k + 1), y = at.Y + at.MoreY * OreChance(tx, ty, 2 * k + 2);
        if (OreChance(tx, ty, 40) < 0.5) x = TS - x;
        string[] art = flakes[Math.Min(flakes.Length - 1, at.Kind + (int)(2.99 * OreChance(tx, ty, 20 + k)))];
        int wide = art[0].Length;
        return (art, Math.Clamp((int)Math.Round(x - wide / 2.0), 1, TS - 1 - wide), (int)Math.Round(y - art.Length / 2.0));
    }

    // How much of ore is seen through what a pixel of a top is: all of it on stone, less where the dark begins, and nothing in the black. Metal is seen a little farther into the dark than the rock it is in.
    static double SeenThrough(uint pixel, WallLook look)
    {
        if (pixel == 0 || pixel == Pack(Palette.Void)) return 0;
        if (pixel == Pack(look.Crack)) return 0.72;
        for (int k = 0; k < Palette.Gloom.Length; k++)
            if (pixel == Pack(Palette.Gloom[k])) return k == 0 ? 0.38 : k == 1 ? 0.16 : 0;
        return 1;
    }

    // Copper goes a little redder in the dark, as it loses what light there is.
    static Rgba Dimmed(Rgba c, double seen) => seen >= 1 ? c : new((byte)(c.R * seen), (byte)(c.G * seen * (0.92 + 0.08 * seen)), (byte)(c.B * seen * (0.88 + 0.12 * seen)));

    /// <summary>
    /// Where on a block of ore a star may stand, in art pixels of the world, as the walls are drawn on the screen: on the light place of its larger nuggets, and on the larger flakes of its top. It adds them to a list. Whether one is out of the dark the wall's picture says
    /// (IsOre).
    /// </summary>
    public static void OreStars(World world, int tx, int ty, List<(int X, int Y, int Row)> into)
    {
        if (!Tiles.IsOre(world.GetTile(TileLayer.Wall, tx, ty))) return;
        bool faced = IsFaced(world, tx, ty);
        int x0 = tx * TS, y0 = ty * TS - Look.TopRise;
        if (faced)
        {
            Span<Nugget> lie = stackalloc Nugget[nuggets.Length];
            int many = NuggetsOf(tx, ty, lie);
            for (int k = 0; k < many; k++)
                if (lie[k].Size > 1.5) into.Add((x0 + lie[k].X - (int)Math.Round(0.34 * lie[k].Size), y0 + Look.TopRise + lie[k].Y - (int)Math.Round(0.18 * lie[k].Size), ty));
        }
        for (int k = 0; k < (faced ? onBand : onWhole).Length; k++)
        {
            (string[] art, int left, int top) = Flake(tx, ty, faced, k);
            if (art[0].Length > 3 && top >= 0 && top < (faced ? Look.TopRise - 1 : TS)) into.Add((x0 + left + 1, y0 + top, ty));
        }
    }

    /// <summary>True if a pixel of a wall's picture is ore out of the dark.</summary>
    public static bool IsOre(uint pixel, ushort wall)
    {
        OreLook ore = TerrainLooks.Ore(wall);
        for (int k = 1; k < ore.Front.Length; k++)
            if (pixel == Pack(ore.Front[k]) || pixel == Pack(ore.Top[k])) return true;
        return false;
    }
}
