// Duckweed (milestone 30; the hub of the ground is TerrainPainter.Ground.cs): small round leaves that lie on the water side by side. Where tiles of it lie together it is one drift, its edge curved and ragged and close to the tiles; it gathers along a bank. Each leaf has its place in the world, so a drift
// has no seam in it, and it reads its own tile and those round it.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Art.Terrain;

public static partial class TerrainPainter
{
    static readonly Rgba[] weedTones = Palette.Row("#55703a #6f8c42 #8aa84e #a7c160 #c6d884");
    const int LeafEvery = 3;

    static void WeedOver(World world, PixelCanvas into, int originTx, int originTy, int tx, int ty)
    {
        Span<double> there = stackalloc double[9];
        for (int k = 0; k < 9; k++)
        {
            int x = tx + k % 3 - 1, y = ty + k / 3 - 1;
            ushort ground = world.GetTile(TileLayer.Ground, x, y);                       // (none where a hole is, or where the world is not made yet)
            there[k] = world.GetTile(TileLayer.Object, x, y) == Tiles.Duckweed ? 1 : ground == Tiles.None || TerrainLooks.Ground(ground).Water == null ? 0.62 : 0;
        }
        int left = tx * TS, top = ty * TS;
        for (int cy = Num.FloorDiv(top, LeafEvery); cy <= Num.FloorDiv(top + TS - 1, LeafEvery); cy++)
            for (int cx = Num.FloorDiv(left, LeafEvery); cx <= Num.FloorDiv(left + TS - 1, LeafEvery); cx++)
            {
                double own = Hash.Hash2(cx, cy, 0x3E81);
                int x = cx * LeafEvery + Hash.Below(cx, cy, 0x3E82, 4) - 1, y = cy * LeafEvery + Hash.Below(cx, cy, 0x3E83, 4) - 1, large = own < 0.66 ? 2 : 1;
                // How much of it is round this place: one in the middle of a tile among others, a half at the edge of the last.
                double u = (x + 0.5 - left) / TS + 0.5, v = (y + 0.5 - top) / TS + 0.5;
                int i = Math.Clamp((int)u, 0, 1), j = Math.Clamp((int)v, 0, 1);
                (u, v) = (Math.Clamp(u - i, 0, 1), Math.Clamp(v - j, 0, 1));
                double much = (there[j * 3 + i] * (1 - u) + there[j * 3 + i + 1] * u) * (1 - v) + (there[j * 3 + 3 + i] * (1 - u) + there[j * 3 + 4 + i] * u) * v;
                much += 0.62 * (Noise.VNoise(x / 10.0, y / 7.5, 0x3E84) - 0.5) + 0.10 * (Hash.Hash2(cx, cy, 0x3E85) - 0.5);
                if (much < 0.60) continue;
                double tone = 2 + 1.5 * (Noise.VNoise(x / 14.0, y / 11.0, 0x3E86) - 0.5) + 1.3 * (Hash.Hash2(cx, cy, 0x3E87) - 0.5);
                for (int k = 0; k < large * large; k++)
                {
                    int px = x + k % large, py = y + k / large;
                    if (px < left || py < top || px >= left + TS || py >= top + TS) continue;
                    int lit = large == 1 ? 0 : k == 0 ? 1 : k == 3 ? -1 : 0;
                    into.SetPixel(px - originTx * TS, py - originTy * TS, weedTones[Math.Clamp((int)Math.Round(tone + lit), 0, 4)]);
                }
            }
    }
}
