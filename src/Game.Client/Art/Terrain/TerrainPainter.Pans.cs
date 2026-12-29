// Still water in rimstone (decision 0182; PanLook.cs has its tones; the mock-up is tools/mockups/shells.py's `pools`). The hub is TerrainPainter.cs.
//
// A pool lies level with the floor, close to its tiles, its corners rounded and its edge a little restless: how far inside it a pixel lies is told by its tiles and the same soft brush that tells where one ground ends and another begins (TerrainPainter.Plain.cs), so
// it reads the tiles beside a pixel's own and no more. One looks down into it: at its far side the cut edge of the floor shows, a hand deep. A pale skin of stone has grown on the floor along its edge, here and not there, with a stain of it round about. In a larger
// one the water has laid down thin rims, just under its surface, that part it into pans; those lie on one lattice over the whole world, round pieces one over another, so that a pool that is changed keeps the pans it had.
//
// The floor under it is the rimstone's own (TerrainLooks.Material), painted before this; this is laid over it.

using Engine;
using Engine.Graphics;
using Game.Content;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    // How far round a tile's own pixels it is worked out where the water lies: up, and to every other side.
    const int PanUp = 5, PanSide = 2, PanWide = TS + 2 * PanSide, PanHigh = TS + PanUp + PanSide;

    // How large the pans are, in pixels, and how far out from the water the stain reaches.
    const double PanSize = 22, StainReach = 13;

    // A pan: its middle, its radius, how high over the others it lies, and a number of its own.
    readonly record struct Pan(float X, float Y, float Radius, float Over, float Own);

    static bool IsPan(in Around a, int tx, int ty) => a.Wall(tx, ty) == Tiles.None && a.Ground(tx, ty) is not Tiles.None and var ground && TerrainLooks.Ground(ground).Pans != null;

    // How far inside the water a pixel of the world lies, in pixels; under 0 outside it.
    static double InPan(in Around a, int wx, int wy)
    {
        int tx = wx >> 4, ty = wy >> 4, u = 3 * ((wx & (TS - 1)) + 1), v = 3 * ((wy & (TS - 1)) + 1);
        double share = 0;
        for (int oy = 0; oy < 3; oy++)
        {
            float row = 0;
            for (int ox = 0; ox < 3; ox++)
                if (IsPan(a, tx + ox - 1, ty + oy - 1)) row += brush[u + ox];
            share += row * brush[v + oy];
        }
        return Inside(share) + 0.94 * Restless(wx, wy, 0xA910);
    }

    static void PanTile(in Around a, int tx, int ty, Span<uint> pixels, int stride, Span<ushort> what, int whatStride)
    {
        PanLook? look = null;
        for (int oy = -1; oy <= 1 && look == null; oy++)
            for (int ox = -1; ox <= 1 && look == null; ox++)
                if (IsPan(a, tx + ox, ty + oy)) look = TerrainLooks.Ground(a.Ground(tx + ox, ty + oy)).Pans;
        if (look == null) return;
        int x0 = tx * TS, y0 = ty * TS;
        Span<float> deep = stackalloc float[PanWide * PanHigh];
        for (int j = 0; j < PanHigh; j++)
            for (int i = 0; i < PanWide; i++) deep[j * PanWide + i] = (float)InPan(a, x0 + i - PanSide, y0 + j - PanUp);
        Span<Pan> pans = stackalloc Pan[49];
        int many = PansRound(x0, y0, pans);
        for (int ly = 0; ly < TS; ly++)
            for (int lx = 0; lx < TS; lx++)
            {
                int at = (ly + PanUp) * PanWide + lx + PanSide, wx = x0 + lx, wy = y0 + ly;
                float d = deep[at];
                ref uint pixel = ref pixels[ly * stride + lx];
                if (d <= 0)
                {
                    if (d < -StainReach || (what[ly * whatStride + lx] & ~Shaded) == (NotGround & ~Shaded)) continue;
                    // On the floor: the skin of stone at its edge, here and not there; a pixel of light where the floor turns down to it; and the stain.
                    if (d > -0.9 - 3.4 * Smoothly(0.42, 0.66, Noise.VNoise(wx / 9.0, wy / 9.0, 0xA921)) && Noise.VNoise(wx / 11.0, wy / 11.0, 0xA922) > 0.36)
                    {
                        pixel = Pack(Between(look.Stone, 2.7 + (d > -1.2 ? 1.3 : 0) + 0.9 * (Noise.VNoise(wx / 3.0, wy / 3.0, 0xA923) - 0.5)));
                        what[ly * whatStride + lx] = NotGround;
                    }
                    else if (deep[at - PanWide] > 0 || deep[at - 1] > 0) pixel = Pack(Lighter(Rgba.Unpack(pixel), 1.22));
                    else if (d <= -1)
                    {
                        double much = 1 + d / StainReach;
                        if (Hash.Hash2(wx, wy, 0xA924) < 0.34 * much * Math.Sqrt(Math.Max(0, much))) pixel = Pack(Palette.Between(Rgba.Unpack(pixel), look.Stain, 0.30));
                    }
                    continue;
                }
                what[ly * whatStride + lx] = NotGround;
                // Its far side: the floor's cut edge, lit along its top; and the shade of that on the water under it.
                int down = 1;
                while (down <= 4 && deep[at - down * PanWide] > 0) down++;
                if (down <= 3)
                {
                    pixel = Pack(look.Cut[down == 1 ? 3 : down == 2 ? 1 : 0]);
                    continue;
                }
                if (deep[at - 1] <= 0 && deep[at + PanWide] > 0)
                {
                    pixel = Pack(look.Cut[1]);
                    continue;
                }
                if (down == 4)
                {
                    pixel = Pack(Lighter(look.Water[1], 0.9));
                    continue;
                }
                (double rim, double own) = InPans(pans[..many], wx + 0.5, wy + 0.5);
                double depth = d - 0.5;
                if (rim < 0.75 && depth > 1.6)
                {
                    pixel = Pack(look.Rim);
                    continue;
                }
                double near = Math.Clamp(Math.Min(depth, rim - 0.2) / 4.8, 0, 1);
                pixel = Pack(look.Water[(int)Math.Clamp(Math.Round(4.2 - (3.0 + 1.3 * (own - 0.5)) * Math.Pow(near, 0.8)), 0, look.Water.Length - 1)]);
            }
    }

    // The pans that may lie over any pixel of a tile: one to a cell of a lattice over the world.
    static int PansRound(int x0, int y0, Span<Pan> into)
    {
        int many = 0, ci0 = Num.FloorToInt((x0 - PanSize) / PanSize) - 1, ci1 = Num.FloorToInt((x0 + TS + PanSize) / PanSize) + 1, cj0 = Num.FloorToInt((y0 * 1.12 - PanSize) / PanSize) - 1, cj1 = Num.FloorToInt(((y0 + TS) * 1.12 + PanSize) / PanSize) + 1;
        for (int cj = cj0; cj <= cj1; cj++)
            for (int ci = ci0; ci <= ci1 && many < into.Length; ci++)
            {
                double x = (ci + 0.5 + 0.62 * (Hash.Hash2(ci, cj, 0xA931) - 0.5)) * PanSize, y = (cj + 0.5 + 0.62 * (Hash.Hash2(ci, cj, 0xA932) - 0.5)) * PanSize, r = PanSize * (0.70 + 0.20 * Hash.Hash2(ci, cj, 0xA934));
                if (x + r < x0 - 6 || x - r > x0 + TS + 6 || y + r < y0 * 1.12 - 6 || y - r > (y0 + TS) * 1.12 + 6) continue;
                double own = Hash.Hash2(ci, cj, 0xA933);
                into[many++] = new Pan((float)x, (float)y, (float)r, (float)own, (float)own);
            }
        return many;
    }

    // Which pan is uppermost at a place, by its number; and how far from there its edge is, or that of one lying over it.
    static (double Rim, double Own) InPans(ReadOnlySpan<Pan> pans, double x, double y)
    {
        y *= 1.12;
        double wx = x + 2.4 * 2 * (Noise.VNoise(x / 14, y / 14, 0xA935) - 0.5), wy = y + 2.4 * 2 * (Noise.VNoise(x / 14, y / 14, 0xA936) - 0.5), over = double.MinValue, rim = 0, own = 0, least = double.MaxValue;
        Span<float> inner = stackalloc float[pans.Length];
        for (int k = 0; k < pans.Length; k++)
        {
            double dx = wx - pans[k].X, dy = wy - pans[k].Y, c = pans[k].Radius - Math.Sqrt(dx * dx + dy * dy);
            inner[k] = (float)c;
            if (c > 0 && pans[k].Over > over) (over, rim, own) = (pans[k].Over, c, pans[k].Own);
            if (over == double.MinValue && -c < least) (least, own) = (-c, pans[k].Own);
        }
        if (over == double.MinValue) return (0, own);
        for (int k = 0; k < pans.Length; k++)
            if (pans[k].Over > over && inner[k] <= 0) rim = Math.Min(rim, -inner[k]);
        return (rim, own);
    }

    static double Smoothly(double from, double to, double x)
    {
        double t = Math.Clamp((x - from) / (to - from), 0, 1);
        return t * t * (3 - 2 * t);
    }

    // A tone of a row at a place between two of its steps.
    static Rgba Between(Rgba[] row, double at)
    {
        at = Math.Clamp(at, 0, row.Length - 1);
        int k = Math.Min((int)at, row.Length - 2);
        return Palette.Between(row[k], row[k + 1], at - k);
    }

    static Rgba Lighter(Rgba c, double by) => new((byte)Math.Min(255, c.R * by), (byte)Math.Min(255, c.G * by), (byte)Math.Min(255, c.B * by), c.A);
}
