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

    bool glowNear;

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
