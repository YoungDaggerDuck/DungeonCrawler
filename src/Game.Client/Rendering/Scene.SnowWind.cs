// The wind in Whitefell, as one sees it there (the owner, 1 January 2027: "mushroom cave and snow place look a bit like walking on a picture", "I suggest snowy is just wind!"; Scene.Snow.cs has what falls, Breeze.cs the wind itself): where a gust goes over the land it takes loose
// snow along, low over the ground, in thin streaks that one sees best on ice; and it shakes snow off the trees it passes. All of it is by the clock and the place alone, and decides nothing.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // A streak to a square so many pixels across, at the most.
    const int StreakEvery = 30;
    static readonly Rgba StreakOnSnow = Rgba.Hex("#a9bfe4"), StreakOnIce = Rgba.Hex("#eef6fd");

    // The trees near that have snow on them, found twice a second: how high up it lies and how broad, in pixels.
    readonly List<(int X, int Y, int High, int Half)> laden = [];
    double ladenLook = double.NegativeInfinity;
    World? ladenOf;

    void AddSnowWind(World world, double clock)
    {
        if (!snowNear) return;
        for (int cy = Num.FloorToInt((PlayerY - seenY) / StreakEvery); cy <= Num.FloorToInt((PlayerY + seenY) / StreakEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX - 90) / StreakEvery); cx <= Num.FloorToInt((PlayerX + seenX + 20) / StreakEvery); cx++)
            {
                double takes = 1.5 + 0.9 * Hash.Hash2(cx, cy, 0x5E81), at = clock / takes + Hash.Hash2(cx, cy, 0x5E82), round = Math.Floor(at), u = at - round;
                int one = (int)round * 7919 + cx * 31 + cy;
                double x = (cx + Hash.Hash2(one, cy, 0x5E83)) * StreakEvery + 96 * u, y = (cy + Hash.Hash2(one, cx, 0x5E84)) * StreakEvery - 9 * u + 1.5 * Math.Sin(u * 9 + one % 7);
                int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
                double gust = Breeze.Gust(tx, ty, clock), much = Math.Clamp((gust - 0.12) / 0.5, 0, 1) * Math.Sin(Math.PI * u);
                if (much < 0.08 || OffScreen(x, y, 12)) continue;
                ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
                if (!Tiles.IsWhitefell(ground) && ground != Tiles.RimeSand || world.GetTile(TileLayer.Wall, tx, ty) != Tiles.None) continue;
                int length = 5 + (int)(9 * Hash.Hash2(one, cx + cy, 0x5E85));
                Rgba tone = ground == Tiles.Snow ? StreakOnSnow : StreakOnIce;
                double strong = (ground == Tiles.Snow ? 0.62 : 0.85) * much;
                for (int k = 0; k < length; k++)
                {
                    // (Broken here and there, and drawn out behind.)
                    if (Hash.Below(one, k, 0x5E86, 5) == 0) continue;
                    Temple.OnFloor.Add(new TempleView.Point(Math.Floor(x) - k, Math.Floor(y + 0.11 * k), tone, strong * (1 - 0.75 * k / length)));
                }
            }
        FindLaden(world, clock);
        foreach ((int tx, int ty, int high, int half) in laden)
        {
            // Each has its own turn, and lets go of some only if a gust is there just then.
            double takes = 7 + 7 * Hash.Hash2(tx, ty, 0x5E87), at = clock / takes + Hash.Hash2(tx, ty, 0x5E88), round = Math.Floor(at), since = (at - round) * takes;
            if (since > 1.9 || Breeze.Gust(tx, ty, clock - since) < 0.34) continue;
            int one = (int)round * 613 + tx * 17 + ty;
            double x0 = (tx + 0.5) * World.TS, foot = (ty + 1) * World.TS - 4;
            for (int k = 0; k < 11; k++)
            {
                double waits = 0.28 * Hash.Hash2(one, k, 0x5E89), t = since - waits, from = high * (0.35 + 0.6 * Hash.Hash2(one, k, 0x5E8A)), fell = 22 * t + 44 * t * t;
                if (t < 0) continue;
                double x = x0 + half * 1.7 * (Hash.Hash2(one, k, 0x5E8B) - 0.5) + 15 * t, h = from - fell;
                if (h < -3) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(foot - h), Rgba.White, 0.95 * Math.Min(1, 6 * t) * Math.Clamp((h + 3) / 5, 0, 1), k % 3 == 0 ? 2 : 1, Lit: true));
            }
        }
    }

    void FindLaden(World world, double clock)
    {
        if (ladenOf == world && clock < ladenLook && clock >= ladenLook - 1) return;
        (ladenOf, ladenLook) = (world, clock + 0.5);
        laden.Clear();
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS), wide = (int)(seenX / World.TS) + 2, deep = (int)(seenY / World.TS) + 4;
        for (int y = py - deep; y <= py + deep; y++)
            for (int x = px - wide; x <= px + wide; x++)
                if (world.GetTile(TileLayer.Object, x, y) switch { Tiles.SnowFir => (34, 11), Tiles.YoungSnowFir => (20, 7), Tiles.SnowyTree => (36, 16), Tiles.SnowTree => (32, 14), _ => (0, 0) } is (> 0 and var high, var half)) laden.Add((x, y, high, half));
    }
}
