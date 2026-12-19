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
//   The near bank  ends in a deep green line, with a little shade in the water under it.
//   The water      is shallow blue at its edges and deep blue in the middle, its floor of our own earth and pebbles seen
//                  faintly through it; level ripples, a glint here and there, a broad slanting shaft of light, and now and
//                  then a rock sunk on the floor.
// The bank round it darkens toward the water over a few pixels, in dithered steps, with a pale lip over the far bank's face
// (ShoreBank, from TerrainPainter.Ground.cs). Everything is by its place in the world: no two ponds look alike.
//
// A pixel depends on tiles two away and no further (TerrainPainter.Reads): the shore's wander is worked out for the tile
// and the eight round it; the ring of tiles two away is taken by its tiles alone, which only the water's depth and the
// furthest fading of the far bank's cobbles read.

using Engine;
using Engine.Graphics;
using Game.Content;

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

    // Whether the pixel (lx, ly) of the tile (i, j) of the five by five is water: the tile is, and for a tile of the middle
    // three by three, no tile of bank round it reaches over the pixel.
    static bool WetPixel(ReadOnlySpan<bool> wet, int tx, int ty, int i, int j, int lx, int ly)
    {
        if (!wet[j * 5 + i]) return false;
        if (i == 0 || j == 0 || i == 4 || j == 4) return true;
        int reach = ShoreReach((tx + i - 2) * TS + lx, (ty + j - 2) * TS + ly);
        for (int oy = -1; oy <= 1; oy++)
            for (int ox = -1; ox <= 1; ox++)
                if ((ox != 0 || oy != 0) && !wet[(j + oy) * 5 + i + ox] && Distance(lx, ly, ox, oy) < reach) return false;
        return true;
    }

    // The water pixels of the five by five tiles round (tx, ty).
    static void WetPixels(ReadOnlySpan<bool> wet, int tx, int ty, Span<bool> water)
    {
        for (int j = 0; j < 5; j++)
            for (int i = 0; i < 5; i++)
                for (int ly = 0; ly < TS; ly++)
                    for (int lx = 0; lx < TS; lx++)
                        water[(j * TS + ly) * Span + i * TS + lx] = WetPixel(wet, tx, ty, i, j, lx, ly);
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
        WetPixels(wet, tx, ty, water);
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
                    pixels[at] = ShoreShade(sunk, BankAt(a, tx + ox, ty + oy, wx, wy), 1, water, x, y, wx, wy);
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
                    colour = Floored(colour, FloorAt(floorLook, floorTexture, sunk, wx, wy, a.Seed), floorMiddle, depth256);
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
                    // The near bank's deep green line, and a little shade under it.
                    if (down <= 1) { colour = sunk.Brink; body = false; }
                    else if (down <= 3) colour = colour.Scaled(205, 205, 205);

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
    static Rgba FloorAt(GroundLook earth, ushort texture, SunkenLook sunk, int wx, int wy, int seed)
    {
        Rgba ground = Rgba.Unpack(GroundColour(earth, texture, wx, wy, seed));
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

    // A pixel of bank near the water: darker toward it over six pixels in dithered steps, then the darkest a pixel from
    // the brink; and over the far bank's face (water straight below), a pale lip. `x` and `y` are its place in the five by
    // five, whose water pixels are known; `least` is the nearest it can be to water, in pixels.
    static uint ShoreShade(SunkenLook sunk, uint ground, int least, ReadOnlySpan<bool> water, int x, int y, int wx, int wy)
    {
        if (y + 1 < Span && water[(y + 1) * Span + x]) return Rgba.Lerp(Rgba.Unpack(ground), sunk.BankLight, 128).Packed;
        int near = 99;
        for (int dy = -6; dy <= 6; dy++)
            for (int dx = -6; dx <= 6; dx++)
            {
                int nx = x + dx, ny = y + dy;
                if (nx < 0 || ny < 0 || nx >= Span || ny >= Span || !water[ny * Span + nx]) continue;
                near = Math.Min(near, Root[Math.Min(Root.Length - 1, 4 * (dx * dx + dy * dy))] / 8);
            }
        int d = Math.Max(least, near) + 1;
        if (d >= 7) return ground;
        // Three dithered steps over six pixels, as pixel art darkens: the step is t · 3, its fraction dithered into the next.
        int t = (6 - (d - 1)) * 256 / 6, step = t * 3;
        int k = step >> 8, fraction = step & 0xFF;
        if (Bayer(wx, wy) * 16 + 8 < fraction) k++;
        return k switch
        {
            0 => ground,
            1 => Rgba.Lerp(Rgba.Unpack(ground), sunk.Bank[0], 154).Packed,
            2 => sunk.Bank[1].Packed,
            _ => sunk.Bank[2].Packed,
        };
    }

    static readonly int[] BayerFour = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    static int Bayer(int wx, int wy) => BayerFour[(wy & 3) * 4 + (wx & 3)];

    /// <summary>
    /// A tile of bank beside sunken water (from TerrainPainter.Ground.cs, after it is painted): its pixels near the water
    /// darkened toward it, and a pale lip over the far bank's face. Nothing if no tile round it is sunken water.
    /// </summary>
    static void ShoreBank(in Around a, int tx, int ty, Span<uint> pixels, int stride)
    {
        if (a.Wall(tx, ty) != Tiles.None || IsSunken(a, tx, ty)) return;
        SunkenLook? sunk = null;
        for (int oy = -1; oy <= 1 && sunk == null; oy++)
            for (int ox = -1; ox <= 1 && sunk == null; ox++)
                if (IsSunken(a, tx + ox, ty + oy)) sunk = TerrainLooks.Ground(a.Ground(tx + ox, ty + oy)).Water!.Sunken;
        if (sunk == null) return;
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
                pixels[at] = ShoreShade(sunk, pixels[at], 0, water, 2 * TS + lx, 2 * TS + ly, tx * TS + lx, ty * TS + ly);
            }
    }

    // The bank's own ground at a pixel, as it is anywhere: its tile, or its body.
    static uint BankAt(in Around a, int tx, int ty, int wx, int wy)
    {
        ushort ground = a.Ground(tx, ty);
        if (ground == Tiles.None || a.Wall(tx, ty) != Tiles.None) return Pack(Palette.Void);
        GroundLook look = TerrainLooks.Ground(ground);
        return GroundColour(look, TerrainLooks.Texture(ground), wx, wy, a.Seed);
    }
}
