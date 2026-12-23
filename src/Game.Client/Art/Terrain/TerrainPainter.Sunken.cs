// Water sunk into the ground as a hole (decisions 0088 and 0089; the look is WaterLook.Sunken, the hub TerrainPainter.cs),
// as the owner chose it from the mock-ups on 19 December 2026 (tools/mockups/look_pond.py floor, its first): the pond is
// a wall turned down, high water in it, clear enough to see its floor.
//
//   The shore      follows the tiles, but no edge of it is a tile's straight edge: the bank reaches in over the water by
//                  a pixel to three and a half, by a field that turns slowly (Reach), so the outline wanders in long
//                  curves with small bumps, rounder at a corner, as rock's does, and is never the same twice.
//   The far bank   shows a short face of cobbles, lit along their tops, above a pale broken line where it meets the
//                  water; the cobbles go on down under the water, fading into its deep.
//   The sides      show their cobbles going down under the water too, fading toward the middle, a pale line at the brink.
//   The near bank  ends in the grass itself, a little lighter toward the water, in small points (decision 0098).
//   The water      is shallow blue at its edges and deep blue in the middle, its floor of our own earth and pebbles seen
//                  faintly through it; level ripples, a glint here and there, a broad slanting shaft of light, and now and
//                  then a rock sunk on the floor.
// Round it the grass ends in the owner's lip (decision 0098, after their picture, tools/mockups/look_pond2.py): tufts along
// the shore, each lightening toward the water over the grass's last pixels and hanging over the edge by a pixel or two at
// its point, a dark gap and a speck between two; under a tuft its dark green underside, and on the far bank's face the shade
// it casts; the far bank's face is hung over from the grass above it alone. At the near bank a middle way: the grass's own
// texture to the edge, a little lighter, its points a pixel. No darkening of the bank, no line at the near bank. The lip in
// the bank is Lip (from ShoreBank, after TerrainPainter.Ground.cs paints a bank tile, and for the bank reaching in over a
// water tile); over the water, WaterLip. Everything is by its place in the world: no two ponds look alike.
//
// A pixel depends on tiles two away and no further (TerrainPainter.Reads): the shore's wander is worked out for the tile
// and the eight round it; the ring of tiles two away is taken by its tiles alone, which only the water's depth and the
// furthest fading of the far bank's cobbles read.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How many pixels of the far bank's face show above the water, and how far its cobbles are seen below it.
    const int FaceRows = 5, UnderRows = 16;

    // How far from the bank the water is at its deepest colour, in pixels; how wide a side's cobbles show.
    const int DeepAt = 24, SideRows = 8;

    // The five by five tiles round a water tile, in pixels.
    const int Span = 5 * TS;

    // How strongly the floor shows through, in 256ths, at the bank; half that at the deepest.
    const int FloorSeen = 82;

    // What the painting of a water tile or its bank works in, kept: the water pixels of the five by five, and distances.
    static readonly ThreadLocal<bool[]> WetBuffer = new(() => new bool[Span * Span]);
    static readonly ThreadLocal<int[]> DistanceBuffer = new(() => new int[Span * Span]);

    // True for a tile of water sunk into the ground.
    static bool IsSunken(in Around a, int tx, int ty)
    {
        if (a.Wall(tx, ty) != Tiles.None) return false;
        ushort ground = a.Ground(tx, ty);
        return ground != Tiles.None && TerrainLooks.Ground(ground).Water?.Sunken != null;
    }

    /// <summary>
    /// How far the bank reaches in over the water at a place, in eighths of a pixel: from six to twenty-eight, by two fields
    /// that turn slowly, over eight pixels and over four, so the shore wanders in long curves with small bumps on them.
    /// </summary>
    static int ShoreReach(int wx, int wy) => 6 + Noise.Lattice(wx, wy, 3, 0x5C1) * 14 / 255 + Noise.Lattice(wx, wy, 2, 0x5C2) * 8 / 255;

    // Which of the five by five tiles round (tx, ty) are sunken water, row by row.
    static void WetTiles(in Around a, int tx, int ty, Span<bool> wet)
    {
        for (int j = 0; j < 5; j++)
            for (int i = 0; i < 5; i++) wet[j * 5 + i] = IsSunken(a, tx + i - 2, ty + j - 2);
    }

    // The water of a Starwell (decision 0125) has a shore that runs on in one line, whatever steps its tiles make: a pixel is water where the tiles round it, weighed over a tile each way, are more than three parts in four water. A corner of
    // bank comes to just that, so the line goes from corner to corner, and the bank, never the water, reaches over a tile's edge. The wander of the shore moves it a little.
    static int Weighed(ReadOnlySpan<bool> wet, int i, int j, int lx, int ly)
    {
        int sum = 0;
        for (int oy = -1; oy <= 1; oy++)
        {
            int high = oy < 0 ? TS - ly : oy > 0 ? ly : TS;
            for (int ox = -1; ox <= 1; ox++)
                if (wet[(j + oy) * 5 + i + ox]) sum += high * (ox < 0 ? TS - lx : ox > 0 ? lx : TS);
        }
        return sum * 256 / (4 * TS * TS);
    }

    // Whether the pixel (lx, ly) of the tile (i, j) of the five by five is water: the tile is, and for a tile of the middle
    // three by three, no tile of bank round it reaches over the pixel.
    static bool WetPixel(ReadOnlySpan<bool> wet, int tx, int ty, int i, int j, int lx, int ly, bool flows = false)
    {
        if (!wet[j * 5 + i]) return false;
        if (i == 0 || j == 0 || i == 4 || j == 4) return true;
        int reach = ShoreReach((tx + i - 2) * TS + lx, (ty + j - 2) * TS + ly);
        if (flows) return Weighed(wet, i, j, lx, ly) > 192 + reach;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
                if ((ox != 0 || oy != 0) && !wet[(j + oy) * 5 + i + ox] && Distance(lx, ly, ox, oy) < reach) return false;
        return true;
    }

    /// <summary>
    /// Which pixels of a tile are sunken water and lie under it, row by row: not the bank reaching in over it, nor the far bank's face above it (decision 0125: a Starwell's water moves, and is drawn over the ground's own).
    /// </summary>
    public static void SunkenWater(World world, int tx, int ty, Span<bool> under)
    {
        const int cells = (1 + Reads * 2) * (1 + Reads * 2);
        Span<ushort> ground = stackalloc ushort[cells], wall = stackalloc ushort[cells];
        var around = new Around(world, tx, ty, tx, ty, ground, wall);
        Span<bool> wet = stackalloc bool[25];
        WetTiles(around, tx, ty, wet);
        bool[] water = WetBuffer.Value!;
        WetPixels(wet, tx, ty, water, Tiles.IsStarWater(around.Ground(tx, ty)));
        for (int ly = 0; ly < TS; ly++)
            for (int lx = 0; lx < TS; lx++)
                under[ly * TS + lx] = water[(2 * TS + ly) * Span + 2 * TS + lx] && Run(water, 2 * TS + lx, 2 * TS + ly, 0, -1) > FaceRows;
    }

    // The water pixels of the five by five tiles round (tx, ty).
    static void WetPixels(ReadOnlySpan<bool> wet, int tx, int ty, Span<bool> water, bool flows = false)
    {
        for (int j = 0; j < 5; j++)
            for (int i = 0; i < 5; i++)
                for (int ly = 0; ly < TS; ly++)
                    for (int lx = 0; lx < TS; lx++)
                        water[(j * TS + ly) * Span + i * TS + lx] = WetPixel(wet, tx, ty, i, j, lx, ly, flows);
    }

    // From every pixel of the five by five to the nearest pixel that is (or is not) water, in thirds of a pixel: a chamfer,
    // 3 across and 4 corner to corner, two passes.
    static void Chamfer(ReadOnlySpan<bool> water, bool toWater, Span<int> distance)
    {
        const int Far = 1 << 20;
        for (int at = 0; at < distance.Length; at++) distance[at] = water[at] == toWater ? 0 : Far;
        for (int y = 0; y < Span; y++)
            for (int x = 0; x < Span; x++)
            {
                int at = y * Span + x, d = distance[at];
                if (x > 0) d = Math.Min(d, distance[at - 1] + 3);
                if (y > 0)
                {
                    d = Math.Min(d, distance[at - Span] + 3);
                    if (x > 0) d = Math.Min(d, distance[at - Span - 1] + 4);
                    if (x < Span - 1) d = Math.Min(d, distance[at - Span + 1] + 4);
                }
                distance[at] = d;
            }
        for (int y = Span - 1; y >= 0; y--)
            for (int x = Span - 1; x >= 0; x--)
            {
                int at = y * Span + x, d = distance[at];
                if (x < Span - 1) d = Math.Min(d, distance[at + 1] + 3);
                if (y < Span - 1)
                {
                    d = Math.Min(d, distance[at + Span] + 3);
                    if (x < Span - 1) d = Math.Min(d, distance[at + Span + 1] + 4);
                    if (x > 0) d = Math.Min(d, distance[at + Span - 1] + 4);
                }
                distance[at] = d;
            }
    }

    // How many pixels of water from (x, y) of the five by five, stepping by (dx, dy), to the first that is not: 99 if none.
    static int Run(ReadOnlySpan<bool> water, int x, int y, int dx, int dy)
    {
        for (int k = 1; ; k++)
        {
            int nx = x + dx * k, ny = y + dy * k;
            if (nx < 0 || ny < 0 || nx >= Span || ny >= Span) return 99;
            if (!water[ny * Span + nx]) return k;
        }
    }

    // A water tile sunk into the ground, every pixel of it.
    static void SunkenTile(in Around a, int tx, int ty, GroundLook look, SunkenLook sunk, ushort material,
        Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        Span<bool> wet = stackalloc bool[25];
        WetTiles(a, tx, ty, wet);
        bool[] water = WetBuffer.Value!;
        int[] toBank = DistanceBuffer.Value!;
        WetPixels(wet, tx, ty, water, Tiles.IsStarWater(a.Ground(tx, ty)));
        Chamfer(water, false, toBank);

        GroundLook floorLook = TerrainLooks.Ground(sunk.Floor);
        ushort floorTexture = TerrainLooks.Texture(sunk.Floor);
        int floorMiddle = Brightness(floorLook.Tones[1]);
        bool rock = SunkRock(wet, tx, ty, out int rockX, out int rockY);

        for (int ly = 0; ly < TS; ly++)
        {
            for (int lx = 0; lx < TS; lx++)
            {
                int wx = tx * TS + lx, wy = ty * TS + ly, at = ly * stride + lx;
                int x = 2 * TS + lx, y = 2 * TS + ly, here = y * Span + x;
                if (!water[here])
                {
                    // The bank reaching in over the water: the bank's own ground, darkened at the brink as ShoreBank darkens it.
                    (int ox, int oy) = NearestBank(wet, lx, ly);
                    ushort bank = a.Wall(tx + ox, ty + oy) == Tiles.None ? a.Ground(tx + ox, ty + oy) : Tiles.None;
                    pixels[at] = Lip(sunk, BankAt(a, tx + ox, ty + oy, wx, wy), Grassy(bank), water, x, y, wx, wy);
                    what[ly * whatStride + lx] = bank == Tiles.None ? NotGround : TerrainLooks.Material(bank);
                    continue;
                }

                int up = Run(water, x, y, 0, -1), down = Run(water, x, y, 0, 1);
                int west = Run(water, x, y, -1, 0), east = Run(water, x, y, 1, 0);
                bool body = true;
                Rgba colour;
                if (up <= FaceRows)
                {
                    // The far bank's face above the water: cobbles laid from its brink down.
                    colour = Cobble(sunk.Cobble, wx, up - 1);
                    body = false;
                }
                else if (up == FaceRows + 1)
                {
                    // Where it meets the water: a pale line, broken.
                    colour = Hash.Below(wx >> 1, wy, 0x5C4, 10) < 7 ? sunk.Line[0] : sunk.Line[1];
                    body = false;
                }
                else
                {
                    // The water's body, shallow at its edges and deep in the middle, its floor seen through it.
                    int depth256 = Math.Min(256, toBank[here] * 256 / (3 * DeepAt));
                    colour = Rgba.Lerp(sunk.Shallow, sunk.Deep, Eased(depth256));
                    colour = Floored(colour, FloorAt(floorLook, floorTexture, sunk, wx, wy), floorMiddle, depth256);
                    if (rock) colour = Rocked(colour, sunk, lx - rockX, ly - rockY);

                    // The far bank's cobbles going on down under the water, fading into its deep.
                    int under = up - FaceRows - 1;
                    if (under < UnderRows)
                    {
                        Rgba stone = Rgba.Lerp(Cobble(sunk.Cobble, wx, wy), sunk.Shallow, 77);
                        colour = Rgba.Lerp(stone, colour, 26 + 230 * Faded(under, UnderRows) / 256);
                        body = false;
                    }
                    // The sides' cobbles likewise, and a pale line at their brink.
                    foreach (int side in (ReadOnlySpan<int>)[west, east])
                    {
                        if (side > SideRows) continue;
                        Rgba stone = Rgba.Lerp(Cobble(sunk.Cobble, wy, wx), sunk.Shallow, 77);
                        if (side == 1 && down > 4 && Hash.Below(wx, wy >> 1, 0x5C5, 10) < 7) stone = sunk.SideLight;
                        colour = Rgba.Lerp(stone, colour, 38 + 218 * Faded(side, SideRows) / 256);
                        body = false;
                    }

                    // Level ripples a few pixels long, wavering; a glint; a broad slanting shaft of light.
                    if (toBank[here] > 12 && wy % 3 == 0)
                    {
                        int rx = wx + (int)Math.Round(Math.Sin(wy * 0.7 + wx * 0.05) * 2);
                        if (Hash.Below(rx >> 3, wy / 3, 0x5C6, 100) < 6) colour = Rgba.Lerp(colour, sunk.Ripple, 154);
                    }
                    if (Hash.Below(wx, wy, 0x5C7, 10000) < 12) colour = sunk.Glint;
                    int band = ((2 * wx - wy) % 180 + 180) % 180;
                    if (band < 52)
                    {
                        int lift = 256 + (int)(30 * Math.Sin(Math.PI * band / 52));
                        colour = colour.Scaled(lift, lift, lift);
                    }
                }
                if (WaterLip(a, sunk, tx, wx, wy, up, down, west, east, ref colour)) body = false;
                pixels[at] = colour.Packed;
                what[ly * whatStride + lx] = body ? material : (ushort)(material | Shaded);
            }
        }
    }

    // The tile of bank nearest the pixel (lx, ly) of the middle tile, among the eight round it, and which way it lies.
    static (int Ox, int Oy) NearestBank(ReadOnlySpan<bool> wet, int lx, int ly)
    {
        int nearest = int.MaxValue, bx = 0, by = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                if ((ox == 0 && oy == 0) || wet[(2 + oy) * 5 + 2 + ox]) continue;
                int d = Distance(lx, ly, ox, oy);
                if (d < nearest) (nearest, bx, by) = (d, ox, oy);
            }
        return (bx, by);
    }

    // A share in 256ths eased as the mock-up's power of 0.8 eases it, near enough: a little quicker at first.
    static int Eased(int t256) => Math.Min(256, t256 + (t256 * (256 - t256) >> 9));

    // How much of what is under the water still shows at so many pixels of so many, in 256ths of the water over it: a
    // power of 0.7, near enough, so it fades quickly at first and slowly at the end.
    static int Faded(int k, int of)
    {
        int t = Math.Min(256, k * 256 / of);
        return Math.Min(256, t + (t * (256 - t) >> 8) * 3 / 4);
    }

    static int Brightness(Rgba c) => (c.R + c.G + c.B) / 3;

    // The water's colour with its floor seen through it: the floor's light and dark carried into the water's own blue, and
    // a little of its warmth, less where the water is deeper.
    static Rgba Floored(Rgba water, Rgba floor, int floorMiddle, int depth256)
    {
        int seen = FloorSeen * (256 - depth256 / 2) / 256;
        int lift = 256 + seen * 16 / 10 * (Brightness(floor) - floorMiddle) / Math.Max(1, floorMiddle);
        Rgba lit = water.Scaled(lift, lift, lift);
        return Rgba.Lerp(lit, floor.Scaled(154, 205, 256), seen / 4);
    }

    // The floor under the water at a place: our own earth, and pebbles on it, each a little oval lit on its upper left with
    // a dark seam under it.
    static Rgba FloorAt(GroundLook earth, ushort texture, SunkenLook sunk, int wx, int wy)
    {
        Rgba ground = Rgba.Unpack(GroundColour(earth, texture, wx, wy));
        int cx0 = FloorDiv(wx, 7), cy0 = FloorDiv(wy, 7);
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                int cx = cx0 + ox, cy = cy0 + oy;
                if (Hash.Below(cx, cy, 0x5C8, 100) >= 22) continue;
                double px = cx * 7 + 1 + Hash.Hash2(cx, cy, 0x5C9) * 5, py = cy * 7 + 1 + Hash.Hash2(cx, cy, 0x5CA) * 5;
                double rx = 1.2 + Hash.Hash2(cx, cy, 0x5CB) * 1.4, ry = 0.9 + Hash.Hash2(cx, cy, 0x5CC) * 0.9;
                double qx = (wx - px) / rx, qy = (wy - py) / ry, q = qx * qx + qy * qy;
                if (q <= 1)
                {
                    bool lit = (wx - px) + (wy - py) < -0.5, low = wy - py > ry * 0.4;
                    return lit ? sunk.Pebble[3] : low ? sunk.Pebble[1] : sunk.Pebble[2];
                }
                if (q <= 2.2 && wy > py) ground = earth.Tones[0];
            }
        return ground;
    }

    static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);

    // A rock sunk on the floor of one deep tile in five: where in the tile it lies.
    static bool SunkRock(ReadOnlySpan<bool> wet, int tx, int ty, out int x, out int y)
    {
        (x, y) = (4 + Hash.Below(tx, ty, 0x5CD, 8), 4 + Hash.Below(tx, ty, 0x5CE, 8));
        for (int j = 1; j <= 3; j++)
            for (int i = 1; i <= 3; i++)
                if (!wet[j * 5 + i]) return false;
        return Hash.Below(tx, ty, 0x5CF, 5) == 0;
    }

    // A pixel of a sunk rock, dx and dy from its middle: an oval three across and two down, its top lit, seen through the water.
    static Rgba Rocked(Rgba water, SunkenLook sunk, int dx, int dy)
    {
        if (dx * dx * 6 + dy * dy * 9 > 54) return water;
        return Rgba.Lerp(water, dy < 0 ? sunk.Cobble[3] : sunk.Cobble[2], 115);
    }

    /// <summary>
    /// A pixel of the cobbles of a far bank's face, a side's, or the stones under the water: rounded stones on a grid of
    /// six by five, each moved a little, a dark joint between two, lit along its top and on its upper left, shaded below.
    /// `along` runs with the bank, `down` from it.
    /// </summary>
    static Rgba Cobble(Rgba[] c, int along, int down)
    {
        int gx = FloorDiv(along, 6), gy = FloorDiv(down, 5);
        double best = 99, second = 99, sx = 0, sy = 0;
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
            {
                int cx = gx + ox, cy = gy + oy;
                double px = cx * 6 + 1 + Hash.Hash2(cx, cy, 0x5D1) * 4, py = cy * 5 + 1 + Hash.Hash2(cx, cy, 0x5D2) * 3;
                double ddx = (along - px) * 0.9, ddy = (down - py) * 1.1, d = Math.Sqrt(ddx * ddx + ddy * ddy);
                if (d < best) (second, best, sx, sy) = (best, d, px, py);
                else if (d < second) second = d;
            }
        if (second - best < 0.85) return c[1];
        if (down - sy < -1.0) return along - sx < 0.5 ? c[5] : c[4];
        if (down - sy > 1.2) return c[2];
        return c[3];
    }

    // The grounds the lip is grass on: a pond's bank of anything else (earth, a wall) ends plainly.
    static bool Grassy(ushort ground) => ground == Tiles.Grass || ground == Tiles.SkyGrass || ground == Tiles.SkyDarkGrass;

    /// <summary>
    /// A tuft of the lip at a place along the shore (`along` runs with it; `salt` is the shore's side): tufts three to six
    /// pixels wide in cells of six, the rest of a cell a gap. Its strength there in 256ths (256 at a tuft's middle, 0 in a
    /// gap), how many pixels of the grass lighten into it, and how many of the water it hangs over; at the near bank smaller.
    /// </summary>
    static int TuftAt(int along, int salt, bool near, out int light, out int hang)
    {
        int cell = FloorDiv(along, 6), at = along - cell * 6;
        int w = 3 + Hash.Below(cell, salt, 0x5E0, 4), start = Hash.Below(cell, salt, 0x5E1, 7 - w);
        int p = 0;
        if (at >= start && at < start + w)
        {
            int twice = 2 * (at - start) - (w - 1);
            p = 256 - 256 * Math.Abs(twice) / Math.Max(1, w - 1);
        }
        light = near ? 1 + (p + 128) / 256 : 1 + (2 * p + 128) / 256;
        hang = near ? (14 * p / 10 + 128) / 256 : (22 * p / 10 + 128) / 256;
        return p;
    }

    // The sides of a shore, by which way the water lies from the grass, each its own salt: far (water below the grass),
    // near (water above), west (the grass west of the water) and east.
    const int LipFar = 3, LipNear = 5, LipWest = 7, LipEast = 9;

    // How many pixels from (x, y) of the five by five, stepping by (dx, dy), to the first that is water, at most `most`: 99 if none.
    static int ToWater(ReadOnlySpan<bool> water, int x, int y, int dx, int dy, int most)
    {
        for (int k = 1; k <= most; k++)
        {
            int nx = x + dx * k, ny = y + dy * k;
            if (nx < 0 || ny < 0 || nx >= Span || ny >= Span) return 99;
            if (water[ny * Span + nx]) return k;
        }
        return 99;
    }

    /// <summary>
    /// A pixel of bank near the water (`x` and `y` its place in the five by five, whose water pixels are known): where it is
    /// grass within four pixels of the water, the lip's root, its tuft lightening toward the water, or between two tufts a
    /// dark gap at the edge and a speck behind it; at the near bank a quarter of the way to the lip's tones, the gaps a touch
    /// darker. Else the ground as it is.
    /// </summary>
    static uint Lip(SunkenLook sunk, uint ground, bool grassy, ReadOnlySpan<bool> water, int x, int y, int wx, int wy)
    {
        if (!grassy) return ground;
        int k = 99, side = 0;
        foreach ((int dx, int dy, int s) in (ReadOnlySpan<(int, int, int)>)[(0, 1, LipFar), (1, 0, LipWest), (-1, 0, LipEast), (0, -1, LipNear)])
        {
            int d = ToWater(water, x, y, dx, dy, 4);
            if (d < k) (k, side) = (d, s);
        }
        if (k > 4) return ground;
        bool near = side == LipNear;
        int p = TuftAt(side == LipFar || near ? wx : wy, side, near, out int light, out _);
        Rgba g = Rgba.Unpack(ground);
        if (p < 64)
        {
            if (k == 1) return near ? g.Scaled(230, 230, 230).Packed : sunk.Under[0].Packed;
            if (k == 3 && !near && Hash.Below(wx, wy, 0x5E2, 10) < 6) return sunk.Speck.Packed;
            return ground;
        }
        if (k > light) return ground;
        Rgba tone = sunk.Lip[Math.Min(3, light - k + 1)];
        if (p > 154 && Hash.Below(wx, wy, 0x5E3, 4) == 0) tone = sunk.Lip[3];
        return (near ? Rgba.Lerp(g, tone, 64) : tone).Packed;
    }

    /// <summary>
    /// The lip over a pixel of water (`up`, `down`, `west`, `east` the pixels to the first bank each way, as Run counts):
    /// from the nearest grass within six pixels, its tufts' points, their underside, and the shade they cast down the far
    /// bank's face or on the water. The far bank's face is hung over from above alone. True if it changed the colour.
    /// </summary>
    static bool WaterLip(in Around a, SunkenLook sunk, int tx, int wx, int wy, int up, int down, int west, int east, ref Rgba colour)
    {
        int k = 99, side = 0;
        if (up <= FaceRows) (k, side) = (up, LipFar);
        else
            foreach ((int d, int s) in (ReadOnlySpan<(int, int)>)[(up, LipFar), (west, LipWest), (east, LipEast), (down, LipNear)])
                if (d < k) (k, side) = (d, s);
        if (k > 6) return false;
        // The bank the lip hangs from must be grass: the first pixel of bank that way, and its tile, or (where the bank
        // reaches in over a water tile) the tile of bank past it.
        int sx = side == LipWest ? -1 : side == LipEast ? 1 : 0, sy = side == LipFar ? -1 : side == LipNear ? 1 : 0;
        int bx = wx + sx * k, by = wy + sy * k;
        int btx = FloorDiv(bx, TS), bty = FloorDiv(by, TS);
        if (IsSunken(a, btx, bty)) (btx, bty) = (btx + sx, bty + sy);
        ushort bank = a.Wall(btx, bty) == Tiles.None ? a.Ground(btx, bty) : Tiles.None;
        if (!Grassy(bank)) return false;
        bool near = side == LipNear;
        int p = TuftAt(side == LipFar || near ? wx : wy, side, near, out _, out int hang), at = k - 1;
        if (at < hang)
        {
            Rgba tip = sunk.Lip[at == hang - 1 ? 3 : 2];
            colour = near ? Rgba.Lerp(Rgba.Unpack(BankAt(a, btx, bty, bx, by)), tip, 64) : tip;
            return true;
        }
        if (at == hang)
        {
            colour = side == LipFar ? sunk.Under[1] : near ? colour.Scaled(225, 225, 225) : p > 0 || hang == 0 ? sunk.Under[0] : colour;
            return true;
        }
        if (side == LipFar && at <= hang + 2) { colour = colour.Scaled(at == hang + 1 ? 115 : 184, at == hang + 1 ? 115 : 184, at == hang + 1 ? 115 : 184); return true; }
        if ((side == LipWest || side == LipEast) && at == hang + 1) { colour = colour.Scaled(192, 192, 192); return true; }
        return false;
    }

    /// <summary>
    /// A tile of bank beside sunken water (from TerrainPainter.Ground.cs, after it is painted): its grass's lip (Lip).
    /// Nothing if no tile round it is sunken water, or it is no grass.
    /// </summary>
    static void ShoreBank(in Around a, int tx, int ty, Span<uint> pixels, int stride)
    {
        if (a.Wall(tx, ty) != Tiles.None || IsSunken(a, tx, ty)) return;
        SunkenLook? sunk = null;
        for (int oy = -1; oy <= 1 && sunk == null; oy++)
            for (int ox = -1; ox <= 1 && sunk == null; ox++)
                if (IsSunken(a, tx + ox, ty + oy)) sunk = TerrainLooks.Ground(a.Ground(tx + ox, ty + oy)).Water!.Sunken;
        if (sunk == null) return;
        bool grassy = Grassy(a.Ground(tx, ty));
        if (!grassy) return;
        Span<bool> wet = stackalloc bool[25];
        WetTiles(a, tx, ty, wet);
        bool[] water = WetBuffer.Value!;
        Array.Clear(water);
        // Only the middle three by three matter here, and of those only the water tiles: the ring is never read.
        for (int j = 1; j <= 3; j++)
            for (int i = 1; i <= 3; i++)
                for (int ly = 0; ly < TS; ly++)
                    for (int lx = 0; lx < TS; lx++)
                        water[(j * TS + ly) * Span + i * TS + lx] = WetPixel(wet, tx, ty, i, j, lx, ly);
        for (int ly = 0; ly < TS; ly++)
            for (int lx = 0; lx < TS; lx++)
            {
                int at = ly * stride + lx;
                pixels[at] = Lip(sunk, pixels[at], grassy, water, 2 * TS + lx, 2 * TS + ly, tx * TS + lx, ty * TS + ly);
            }
    }

    // The bank's own ground at a pixel, as it is anywhere: its tile, or its body.
    static uint BankAt(in Around a, int tx, int ty, int wx, int wy)
    {
        ushort ground = a.Ground(tx, ty);
        if (ground == Tiles.None || a.Wall(tx, ty) != Tiles.None) return Pack(Palette.Void);
        GroundLook look = TerrainLooks.Ground(ground);
        return GroundColour(look, TerrainLooks.Texture(ground), wx, wy);
    }
}
