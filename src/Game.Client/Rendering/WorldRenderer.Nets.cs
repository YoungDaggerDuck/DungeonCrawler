// The nets of light that play over the ground of the reef (milestone 31; WorldRenderer.cs is the hub), as they do on the bottom of a shallow sea: bright cords that part and meet again. There is no water over it. A net is a sheet that fits itself on all sides, in so many pictures that the last goes over into the first;
// it lies on the ground alone, after the world's light, and what stands hides it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    const int NetAcross = 128, NetCells = 7, NetFrames = 24;
    const double NetRate = 8;

    static readonly Lazy<PixelCanvas[]> nets = new(() =>
    {
        var all = new PixelCanvas[NetFrames];
        Parallel.For(0, NetFrames, f =>
        {
            var sheet = new PixelCanvas(NetAcross, NetAcross);
            double turn = Math.Tau * f / NetFrames;
            (double X, double Y) Knot(int i, int j)
            {
                (int a, int b) = (Num.FloorMod(i, NetCells), Num.FloorMod(j, NetCells));
                double from = Math.Tau * Hash.Hash2(a, b, 0x4E01), far = 0.20 + 0.22 * Hash.Hash2(a, b, 0x4E02), way = Hash.Hash2(a, b, 0x4E03) < 0.5 ? 1 : -1;
                return (i + 0.5 + 0.5 * (Hash.Hash2(a, b, 0x4E04) - 0.5) + far * Math.Cos(from + way * turn), j + 0.5 + 0.5 * (Hash.Hash2(a, b, 0x4E05) - 0.5) + far * Math.Sin(from + way * turn));
            }
            for (int y = 0; y < NetAcross; y++)
                for (int x = 0; x < NetAcross; x++)
                {
                    double u = (x + 0.5) * NetCells / NetAcross, v = (y + 0.5) * NetCells / NetAcross;
                    // (No cord is straight.)
                    (u, v) = (u + 0.17 * Math.Sin(Math.Tau * 3 * v / NetCells + 1) + 0.09 * Math.Sin(Math.Tau * 5 * v / NetCells), v + 0.17 * Math.Sin(Math.Tau * 3 * u / NetCells + 2) + 0.08 * Math.Sin(Math.Tau * 6 * u / NetCells));
                    (double first, double second, double third) = (9, 9, 9);
                    for (int j = (int)v - 2; j <= (int)v + 2; j++)
                        for (int i = (int)u - 2; i <= (int)u + 2; i++)
                        {
                            (double kx, double ky) = Knot(i, j);
                            double d = Math.Sqrt((kx - u) * (kx - u) + (ky - v) * (ky - v) * 1.5);
                            if (d < first) (first, second, third) = (d, first, second);
                            else if (d < second) (second, third) = (d, second);
                            else if (d < third) third = d;
                        }
                    // A cord where two are as near as each other; brighter and broader where three meet.
                    double cord = second - first, meets = third - first, strong = 0.45 + 0.55 * Math.Clamp(1.3 - meets * 2.1, 0, 1);
                    int tone = cord < 0.045 ? (strong > 0.72 ? 3 : 2) : cord < 0.11 && strong > 0.66 || meets < 0.16 ? 1 : 0;
                    if (tone > 0) sheet.SetPixel(x, y, tone == 3 ? new Rgba(132, 190, 176) : tone == 2 ? new Rgba(70, 120, 116) : new Rgba(34, 62, 62));
                }
            all[f] = sheet;
        });
        return all;
    });

    void DrawNets(in View view, double clock, double south, double span, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        PixelCanvas? net = null;
        (renderer.Depth, renderer.Blend) = (DepthMode.Read, BlendMode.Lighter);
        for (int y = ty0; y <= ty1; y++)
            for (int x = tx0; x <= tx1; x++)
            {
                if (world.GetTile(TileLayer.Ground, x, y) is not (Tiles.ReefSand or Tiles.EelGrass) || world.IsWall(x, y)) continue;
                net ??= nets.Value[(int)(clock * NetRate) % NetFrames];
                renderer.Z = (south - (y + 1) * TS) / span;
                // (Strong in one place and hardly there in the next, and that too goes slowly over the ground.)
                double field = Noise.VNoise((x + 0.5 + clock * 0.22) / 5.5, (y + 0.5 + clock * 0.10) / 5.5, 0x4E06), much = Math.Clamp((field - 0.30) / 0.42, 0, 1);
                renderer.Alpha = (0.05 + 0.33 * much * much * (3 - 2 * much)) * (world.GetTile(TileLayer.Ground, x, y) == Tiles.ReefSand ? 1 : 0.85);
                renderer.DrawImage(net, Num.FloorMod(x * TS, NetAcross), Num.FloorMod(y * TS, NetAcross), TS, TS, view.TileX(x), view.TileY(y), TS * s, TS * s);
            }
        (renderer.Alpha, renderer.Depth, renderer.Z, renderer.Blend) = (1, DepthMode.Off, 0, BlendMode.SourceOver);
    }
}
