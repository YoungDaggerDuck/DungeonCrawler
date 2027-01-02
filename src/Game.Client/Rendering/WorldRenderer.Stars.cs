// The river that carries the sky (milestone 31; WorldRenderer.cs is the hub): over its dark water, after the world's light, lie the clouds of the sky, violet and green, which go slowly with the stream, and its stars, each of which grows brighter and dimmer in a time of its own.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class WorldRenderer
{
    const int SkyAcross = 256, StarFrames = 12;

    static readonly Lazy<(PixelCanvas Cloud, PixelCanvas[] Stars)> riverSky = new(() => (PaintSkyCloud(), [.. Enumerable.Range(0, StarFrames).Select(PaintStars)]));

    static PixelCanvas PaintSkyCloud()
    {
        var sheet = new PixelCanvas(SkyAcross, SkyAcross);
        for (int y = 0; y < SkyAcross; y++)
            for (int x = 0; x < SkyAcross; x++)
            {
                (double u, double v) = (x / (double)SkyAcross, y / (double)SkyAcross);
                double bend = 0.05 * (Fitting(u, v, 5, 0x4F30) - 0.5);
                double violet = 0.55 * Fitting(u + bend, v, 5, 0x4F31) + 0.30 * Fitting(u, v + bend, 11, 0x4F32) + 0.15 * Fitting(u, v, 23, 0x4F33), green = 0.60 * Fitting(u, v + bend, 4, 0x4F34) + 0.40 * Fitting(u + bend, v, 9, 0x4F35);
                double a = Math.Clamp((violet - 0.44) / 0.30, 0, 1), b = Math.Clamp((green - 0.52) / 0.28, 0, 1);
                // (In flat steps, as everything is.)
                (a, b) = (Math.Floor(a * 5) / 5, Math.Floor(b * 5) / 5);
                sheet.SetPixel(x, y, new Rgba((byte)(96 * a + 12 * b), (byte)(40 * a + 92 * b), (byte)(150 * a + 96 * b)));
            }
        return sheet;
    }

    static PixelCanvas PaintStars(int frame)
    {
        var sheet = new PixelCanvas(SkyAcross, SkyAcross);
        void Add(int x, int y, Rgba c, double share) => sheet.SetPixel(Num.FloorMod(x, SkyAcross), Num.FloorMod(y, SkyAcross), new Rgba((byte)(c.R * share), (byte)(c.G * share), (byte)(c.B * share)));
        for (int k = 0; k < 430; k++)
        {
            (int x, int y) = (Hash.Below(k, 1, 0x4F36, SkyAcross), Hash.Below(k, 2, 0x4F36, SkyAcross));
            double size = Hash.Hash2(k, 3, 0x4F36), wink = 0.62 + 0.38 * Math.Sin(Math.Tau * (frame / (double)StarFrames * (1 + k % 2) + Hash.Hash2(k, 4, 0x4F36)));
            Rgba tone = Hash.Below(k, 5, 0x4F36, 9) switch { 0 => new Rgba(255, 214, 150), 1 => new Rgba(255, 178, 206), 2 or 3 => new Rgba(150, 232, 255), _ => new Rgba(226, 236, 255) };
            Add(x, y, tone, size > 0.72 ? Math.Min(1, wink + 0.15) : wink * (0.45 + 0.4 * size));
            if (size < 0.84) continue;
            foreach ((int i, int j) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) Add(x + i, y + j, tone, wink * 0.52);
            if (size > 0.955) foreach ((int i, int j) in new[] { (2, 0), (-2, 0), (0, 2), (0, -2) }) Add(x + i, y + j, tone, wink * wink * 0.40);
            if (size > 0.985) foreach ((int i, int j) in new[] { (3, 0), (-3, 0), (0, 3), (0, -3) }) Add(x + i, y + j, tone, wink * wink * 0.24);
        }
        return sheet;
    }

    void DrawStars(in View view, double clock, double south, double span, int tx0, int ty0, int tx1, int ty1)
    {
        int s = view.S;
        bool any = false;
        for (int y = ty0; y <= ty1; y++)
            for (int x = tx0; x <= tx1; x++)
            {
                if (world.GetTile(TileLayer.Ground, x, y) is not (Tiles.StarRiver or Tiles.StarStone)) continue;
                if (!any) (renderer.Depth, renderer.Blend, any) = (DepthMode.Read, BlendMode.Lighter, true);
                (PixelCanvas cloud, PixelCanvas[] stars) = riverSky.Value;
                renderer.Z = (south - (y + 1) * TS) / span;
                // (Not over the shore: where a side of a tile is one, its last pixels are left out.)
                bool Shore(int i, int j) => world.GetTile(TileLayer.Ground, x + i, y + j) is not (Tiles.StarRiver or Tiles.StarStone);
                (int l, int r, int t, int b) = (Shore(-1, 0) ? 3 : 0, Shore(1, 0) ? 3 : 0, Shore(0, -1) ? 4 : 0, Shore(0, 1) ? 3 : 0);
                (int dx, int dy) = (view.TileX(x), view.TileY(y));
                void Lay(PixelCanvas sheet, double goes, double alpha)
                {
                    renderer.Alpha = alpha;
                    int sy = y * TS + t - (int)Math.Round(clock * goes), sx = Num.FloorMod(x * TS + l, SkyAcross), w = TS - l - r, h = TS - t - b;
                    sy = Num.FloorMod(sy, SkyAcross);
                    int first = Math.Min(h, SkyAcross - sy);
                    renderer.DrawImage(sheet, sx, sy, w, first, dx + l * s, dy + t * s, w * s, first * s);
                    if (first < h) renderer.DrawImage(sheet, sx, 0, w, h - first, dx + l * s, dy + (t + first) * s, w * s, (h - first) * s);
                }
                Lay(cloud, 3, 0.62);
                Lay(stars[(int)(clock * 5) % StarFrames], 5, 1);
            }
        if (!any) return;
        // (The stones to step on once more over it, in the light they stand in.)
        (renderer.Alpha, renderer.Blend) = (1, BlendMode.SourceOver);
        for (int y = ty0 - 1; y <= ty1; y++)
            for (int x = tx0; x <= tx1; x++)
            {
                if (world.GetTile(TileLayer.Ground, x, y) != Tiles.StarStone) continue;
                PixelCanvas stone = TerrainPainter.StoneOn(x, y);
                (renderer.Z, renderer.Tint) = ((south - (y + 1) * TS) / span, LightOn(x + 0.5, y + 0.5));
                renderer.DrawImage(stone, 0, 0, stone.Width, stone.Height, view.TileX(x), view.TileY(y), stone.Width * s, stone.Height * s);
            }
        (renderer.Tint, renderer.Depth, renderer.Z) = (Rgba.White, DepthMode.Off, 0);
    }
}
