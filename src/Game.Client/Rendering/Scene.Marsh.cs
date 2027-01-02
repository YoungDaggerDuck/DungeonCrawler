// The marsh as it moves (milestone 30; Scene.cs is the hub), and any place under a low sky where nobody is any more (milestone 31): mist that lies low over the water and the grass in broad veils, each so slow that one sees only later that it has gone. By the clock and the place alone.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // One veil to a square so many pixels across; how long one is there; how fast the air takes it along, in pixels a second.
    const int MistEvery = 58;
    const double MistFor = 17, MistFast = 4.5;

    bool marshNear;

    void AddMarsh(World world, double clock)
    {
        if (!marshNear) return;
        for (int cy = Num.FloorToInt((PlayerY - seenY - 40) / MistEvery); cy <= Num.FloorToInt((PlayerY + seenY + 40) / MistEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX - 120) / MistEvery); cx <= Num.FloorToInt((PlayerX + seenX + 60) / MistEvery); cx++)
                for (int k = 0; k < 2; k++)
                {
                    double at = clock / MistFor + Hash.Hash2(cx, cy, 0x5E21 + k), round = Math.Floor(at), u = at - round;
                    int one = (int)round * 7919 + cx * 31 + cy + k * 577;
                    double x = (cx + Hash.Hash2(one, cy, 0x5E22)) * MistEvery + MistFast * u * MistFor, y = (cy + Hash.Hash2(one, cx, 0x5E23)) * MistEvery, large = 15 + 11 * Hash.Hash2(one, cy, 0x5E24);
                    ushort under = world.GetTile(TileLayer.Ground, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS));
                    if (!Tiles.IsReedmere(under) && !Tiles.IsPale(under) || world.GetTile(TileLayer.Wall, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS)) != Tiles.None) continue;
                    // (Thickest over water.)
                    Puff(art.Steams, x, y - 5, large * (0.75 + 0.4 * u), (under == Tiles.BogWater ? 0.20 : Tiles.IsPale(under) ? 0.17 : 0.11) * Math.Pow(Math.Sin(Math.PI * u), 0.7), one);
                }
    }
}
