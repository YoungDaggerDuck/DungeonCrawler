// The air of the Underglow (milestone 30; Scene.cs is the hub): spores that come up out of the earth and the caps, rise slowly, sway and go out, each a speck of light in the colour of what grows there. By the clock and the place alone.

using Engine;
using Engine.Graphics;
using Game.Art.Terrain;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // One spore to a square so many pixels across.
    const int SporeEvery = 21;
    static readonly Rgba[] sporeTones = [Rgba.Hex("#9fe6ff"), Rgba.Hex("#d0b4ff"), Rgba.Hex("#98ffdc"), Rgba.Hex("#ffb4d8")];

    bool glowNear, fireNear;

    // Over the isle of fire it is sparks: out of the lava, fast at first, gone in three seconds. And smoke out of every cone.
    static readonly Rgba[] sparkTones = [Rgba.Hex("#ffe08a"), Rgba.Hex("#ffb045"), Rgba.Hex("#f57e2c")];
    const int SparkEvery = 26;

    void AddSparks(World world, double clock)
    {
        if (!fireNear) return;
        for (int cy = Num.FloorToInt((PlayerY - seenY) / SparkEvery); cy <= Num.FloorToInt((PlayerY + seenY + 60) / SparkEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX - 20) / SparkEvery); cx <= Num.FloorToInt((PlayerX + seenX + 20) / SparkEvery); cx++)
            {
                double takes = 2.2 + 1.8 * Hash.Hash2(cx, cy, 0x5E41), at = clock / takes + Hash.Hash2(cx, cy, 0x5E42), round = Math.Floor(at), u = at - round;
                int one = (int)round * 7919 + cx * 31 + cy;
                double x0 = (cx + Hash.Hash2(one, cy, 0x5E43)) * SparkEvery, y0 = (cy + Hash.Hash2(one, cx, 0x5E44)) * SparkEvery;
                int tx = Num.FloorToInt(x0 / World.TS), ty = Num.FloorToInt(y0 / World.TS);
                if (world.GetTile(TileLayer.Ground, tx, ty) != Tiles.Lava || world.GetTile(TileLayer.Wall, tx, ty) != Tiles.None) continue;
                double x = x0 + 10 * u + 4 * Math.Sin(u * 9 + one % 7), y = y0 - (30 + 34 * Hash.Hash2(one, cy, 0x5E45)) * Math.Sqrt(u);
                if (OffScreen(x, y, 2)) continue;
                Temple.Lights.Add(new TempleView.Point(x, y, sparkTones[Math.Min(2, (int)(u * 3.4))], Math.Min(1, 8 * u) * Math.Pow(1 - u, 0.6), Hash.Hash2(one, cx + cy, 0x5E46) < 0.2 && u < 0.5 ? 2 : 1));
            }
        AddSpurts(world, clock);
        foreach ((int tx, int ty) in vents)
            for (int k = 0; k < 5; k++)
            {
                double u = Wrapped(clock * 0.22 + k / 5.0 + Hash.Hash2(tx, ty, 0x5E47)), x = (tx + 0.5) * World.TS + 9 * u * u + 2 * Math.Sin(u * 7 + k), y = (ty + 1) * World.TS - 12 - 34 * u;
                if (!OffScreen(x, y, 16)) Puff(art.BlastSmokes, x, y, 2.4 + 6.5 * u, 0.42 * Math.Pow(Math.Sin(Math.PI * Math.Min(1, u + 0.08)), 0.8), k + 7 * tx);
            }
    }

    // Now and then it spits: a handful of drops go up out of one place, in arcs, and fall back into it. One place to a square so many pixels across, once in some seven seconds.
    const int SpurtEvery = 78;

    void AddSpurts(World world, double clock)
    {
        for (int cy = Num.FloorToInt((PlayerY - seenY) / SpurtEvery); cy <= Num.FloorToInt((PlayerY + seenY + 30) / SpurtEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX) / SpurtEvery); cx <= Num.FloorToInt((PlayerX + seenX) / SpurtEvery); cx++)
            {
                double takes = 5.5 + 4 * Hash.Hash2(cx, cy, 0x5E51), at = clock / takes + Hash.Hash2(cx, cy, 0x5E52), round = Math.Floor(at), t = (at - round) * takes;
                if (t > 1.3) continue;
                int one = (int)round * 7919 + cx * 31 + cy;
                double x0 = (cx + Hash.Hash2(one, cy, 0x5E53)) * SpurtEvery, y0 = (cy + Hash.Hash2(one, cx, 0x5E54)) * SpurtEvery;
                if (!Molten(world, x0 - 9, y0) || !Molten(world, x0 + 9, y0) || !Molten(world, x0, y0 - 7) || !Molten(world, x0, y0 + 7)) continue;
                for (int k = 0; k < 9; k++)
                {
                    // Each a little after the one before, and each on a way of its own.
                    double own = Hash.Hash2(one, k, 0x5E55), since = t - 0.035 * k, up = 62 + 42 * own, aside = (Hash.Hash2(one, k, 0x5E56) - 0.5) * 30, falls = 190, lasts = 2 * up / falls;
                    if (since < 0 || since > lasts) continue;
                    double x = x0 + aside * since, y = y0 + (Hash.Hash2(one, k, 0x5E57) - 0.5) * 6, h = up * since - 0.5 * falls * since * since;
                    if (!OffScreen(x, y - h, 2)) Temple.Lights.Add(new TempleView.Point(x, y - h, sparkTones[since < 0.28 * lasts ? 0 : since < 0.7 * lasts ? 1 : 2], 1, k % 3 == 0 ? 2 : 1));
                }
            }
    }

    static bool Molten(World world, double x, double y)
    {
        int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
        return world.GetTile(TileLayer.Ground, tx, ty) == Tiles.Lava && world.GetTile(TileLayer.Wall, tx, ty) == Tiles.None && world.GetTile(TileLayer.Object, tx, ty) == Tiles.None;
    }

    readonly List<(int X, int Y)> vents = [];

    void AddSpores(World world, double clock)
    {
        if (!glowNear) return;
        for (int cy = Num.FloorToInt((PlayerY - seenY) / SporeEvery); cy <= Num.FloorToInt((PlayerY + seenY + 44) / SporeEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX - 12) / SporeEvery); cx <= Num.FloorToInt((PlayerX + seenX + 12) / SporeEvery); cx++)
            {
                double takes = 7 + 6 * Hash.Hash2(cx, cy, 0x5E31), at = clock / takes + Hash.Hash2(cx, cy, 0x5E32), round = Math.Floor(at), u = at - round;
                int one = (int)round * 7919 + cx * 31 + cy;
                double x0 = (cx + Hash.Hash2(one, cy, 0x5E33)) * SporeEvery, y0 = (cy + Hash.Hash2(one, cx, 0x5E34)) * SporeEvery;
                int tx = Num.FloorToInt(x0 / World.TS), ty = Num.FloorToInt(y0 / World.TS);
                if (world.GetTile(TileLayer.Ground, tx, ty) != Tiles.Threadsoil || world.GetTile(TileLayer.Wall, tx, ty) != Tiles.None) continue;
                double x = x0 + 5 * Math.Sin(u * 7 + one % 7) + 6 * u, y = y0 - 2 - (18 + 22 * Hash.Hash2(one, cy, 0x5E35)) * u;
                if (OffScreen(x, y, 2)) continue;
                double strength = 0.85 * Math.Sin(Math.PI * u) * (0.55 + 0.45 * Math.Sin(clock * 3 + one % 11));
                Temple.Lights.Add(new TempleView.Point(x, y, sporeTones[TerrainPainter.UnderglowHue(tx, ty)], strength, Hash.Hash2(one, cx + cy, 0x5E36) < 0.16 ? 2 : 1));
            }
    }
}
