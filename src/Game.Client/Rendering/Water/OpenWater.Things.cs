// What stands in a water and lies in it, and what comes up from below (decision 0176; OpenWater.cs is the hub; the look is tools/mockups/borderland2.py's, Lagoon.paint): the warm lagoon's.
//
//   stones    along each the water breaks, white, for a pixel or two, and rings go out from it. Where a stone meets the water its own picture says (Art/Waterline.cs), so there is nothing to keep in step with it
//   bathers   whoever lies in it (Life/Bathers.cs) says where; it is dark under them, and rings go out from them, slower the farther
//   wells     here and there where it is deep, warm water comes up, in small bubbles that break
//
// All of it is by the clock and the place alone.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class OpenWater
{
    /// <summary>Whoever lies in it just now: where, in the world's art pixels, and half as broad as they are. Whoever keeps them says so each frame.</summary>
    public List<(double X, double Y, double Half)> Bathers { get; } = [];

    /// <summary>Where warm water comes up in it, in the world's art pixels.</summary>
    public IReadOnlyList<(int X, int Y)> Wells => wells;
    readonly List<(int X, int Y)> wells = [];

    // How far each pixel lies from what stands in it, in pixels, 0 under that; and what lies in the shade of it. Nothing for a water that does not break.
    float[]? stone;
    bool[]? stoneShade;
    const float NoStone = 60;

    void StandIn()
    {
        wells.Clear();
        if (look.Wells)
            for (int ty = TileY + 1; ty < TileY + TilesHigh - 1; ty += WellSquare)
                for (int tx = TileX + 1; tx < TileX + TilesWide - 1; tx += WellSquare)
                {
                    int x = tx * TS + Hash.Below(tx, ty, 0x3E11, WellSquare * TS), y = ty * TS + Hash.Below(tx, ty, 0x3E12, WellSquare * TS);
                    if (Out(x, y) > 14) wells.Add((x, y));
                }
        if (look.Breaks == null) return;
        (stone, stoneShade) = (new float[Wide * High], new bool[Wide * High]);
        Array.Fill(stone, NoStone);
        for (int ty = TileY; ty < TileY + TilesHigh; ty++)
            for (int tx = TileX; tx < TileX + TilesWide; tx++)
            {
                ushort obj = world.GetTile(TileLayer.Object, tx, ty);
                if (obj == Tiles.None || !Tiles.Of(obj).Blocks || world.GetTile(TileLayer.Ground, tx, ty) != Kind) continue;
                Picture picture = art.Object(obj, ObjectArt.ByState(obj) ? ObjectArt.ShapeAt(world, obj, tx, ty) * ObjectArt.Frames(obj) : ObjectArt.PictureAt(obj, tx, ty, 0));
                Waterline line = Waterline.Of(picture.Colour, picture.OriginX, picture.OriginY, picture.Wades);
                int fx = tx * TS + TS / 2 - Left, fy = (ty + 1) * TS - Top;
                for (int y = line.Top; y < line.Top + line.High; y++)
                    for (int x = line.Left; x < line.Left + line.Wide; x++)
                        if (line.Covers(x, y) && (uint)(fx + x) < (uint)Wide && (uint)(fy + y) < (uint)High) stone[(fy + y) * Wide + fx + x] = 0;
            }
        for (int y = 5; y < High; y++)
            for (int x = 1; x < Wide - 1; x++)
                stoneShade[y * Wide + x] = stone[(y - 3) * Wide + x] == 0 || stone[(y - 5) * Wide + x - 1] == 0 || stone[(y - 4) * Wide + x + 1] == 0;
        Chamfer(stone);
    }

    // One place water comes up to so many tiles across and down, where it is deep enough.
    const int WellSquare = 5;

    // The water's own colour at a pixel of it, with what stands in it, lies in it or comes up through it.
    void Stirred(ref System.Numerics.Vector4 c, int i, int x, int y, float t)
    {
        if (look.Thick && stone is { } hot)
        {
            if (hot[i] < 4) Heated(ref c, hot[i], x, y, t);
            return;
        }
        if (stone is { } from && from[i] is > 0 and < 14 and var f)
        {
            int wx = Left + x, wy = Top + y;
            if (stoneShade![i]) c *= 0.80f;
            var white = Wide4(look.Breaks!.Value);
            if (f < 1.7f + 0.5f * MathF.Sin(t * 1.7f + wx * 0.35f) && Hash.Hash2(wx >> 1, wy + (int)(t * 3), 0x3E20) > 0.16) c = c * 0.25f + white * 0.75f;
            for (int k = 0; k < 2; k++)
            {
                float u = (t * 0.28f + 0.5f * k) % 1;
                if (MathF.Abs(f - 2.5f - 8 * u) < 0.7f && Hash.Hash2(wx / 3, wy, 0x3E21 + k) > 0.35 + 0.5 * u) c = c * (0.5f + 0.5f * u) + white * (0.5f - 0.5f * u);
            }
        }
    }

    // Whoever lies in it, and what comes up through it: over the picture as it is painted, near each of them alone.
    void Stir(Span<uint> low, Span<uint> over, float t)
    {
        for (int n = 0; n < Bathers.Count; n++)
        {
            (double bx, double by, double r) = Bathers[n];
            // (When its rings go out is told by where it lies, and not by which in the list it is: that changes as others come into sight.)
            double own = Hash.Hash2((int)bx, (int)by, 0x3E32);
            (bx, by) = (bx - Left, by - Top);
            for (int y = Math.Max(ay + 1, (int)(by - 8)); y < Math.Min(this.by - 1, (int)(by + 10)); y++)
                for (int x = Math.Max(ax + 1, (int)(bx - r - 9)); x < Math.Min(this.bx - 1, (int)(bx + r + 10)); x++)
                {
                    int i = y * Wide + x;
                    if (!water[i]) continue;
                    double dx = x - bx, dy = y - by;
                    double under = dx * dx / ((r + 1) * (r + 1)) + (dy - 1) * (dy - 1) / (0.16 * r * r);
                    if (under < 1) Tint(low, over, i, 0.74, 0);
                    for (int k = 0; k < 2; k++)
                    {
                        double u = (t * 0.30 + 0.5 * k + own) % 1, wide = r + 7 * u, d = Math.Sqrt(dx * dx / (wide * wide) + dy * dy / (0.1764 * wide * wide));
                        if (Math.Abs(d - 1) < 0.9 / wide && Hash.Hash2((Left + x) / 3, Top + y, 0x3E30 + k) > 0.25 + 0.5 * u) Tint(low, over, i, 0.4 + 0.4 * u, 0.6 - 0.4 * u);
                    }
                }
        }
        for (int n = 0; n < wells.Count; n++)
            for (int k = 0; k < 7; k++)
            {
                double u = (t * 0.7 + Hash.Hash2(k, wells[n].X, 0x3E40)) % 1;
                double wx = wells[n].X - Left + 20 * (Hash.Hash2(k, wells[n].X, 0x3E41) - 0.5), wy = wells[n].Y - Top + 12 * (Hash.Hash2(k, wells[n].Y, 0x3E42) - 0.5) - 2 * u, wide = 0.5 + (Hash.Hash2(k, wells[n].X, 0x3E43) > 0.4 ? 0.8 * u : 0);
                for (int y = Math.Max(ay + 1, (int)(wy - 2)); y <= Math.Min(this.by - 2, (int)(wy + 2)); y++)
                    for (int x = Math.Max(ax + 1, (int)(wx - 2)); x <= Math.Min(this.bx - 2, (int)(wx + 2)); x++)
                    {
                        int i = y * Wide + x;
                        double dx = x + 0.5 - wx, dy = (y + 0.5 - wy) * 1.2;
                        if (water[i] && dx * dx + dy * dy < wide * wide) Tint(low, over, i, 0.2 + 0.6 * u * u * u, 0.8 - 0.6 * u * u * u);
                    }
            }
    }

    // A painted pixel so much less of what it is, and so much white; in the light and by itself alike.
    static void Tint(Span<uint> low, Span<uint> over, int i, double keeps, double white)
    {
        static uint Of(uint p, double keeps, double white, double share)
        {
            double r = (p & 255) * keeps + 222 * white * share, g = ((p >> 8) & 255) * keeps + 247 * white * share, b = ((p >> 16) & 255) * keeps + 241 * white * share;
            return (uint)Math.Min(255, r) | (uint)Math.Min(255, g) << 8 | (uint)Math.Min(255, b) << 16 | p & 0xFF000000u;
        }
        low[i] = Of(low[i], keeps, white, 1);
        if (over[i] != 0) over[i] = Of(over[i], keeps, white, (over[i] >> 24) / 255.0);
    }
}
