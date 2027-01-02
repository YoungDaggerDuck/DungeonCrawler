// Snow as it lives (milestone 30; Scene.cs is the hub): it falls, slowly and never straight, out of a sky that is open over all of Whitefell; and whoever walks in it leaves prints that are there for a while. FlakeEvery come from the clock and their place alone; a print is kept for as long as it is seen
// (the steps themselves are found in Scene.Silver.cs). Nothing of it is saved, and it decides nothing.

using Engine;
using Engine.Graphics;
using Game.Content;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // For how long a print is seen, and how many are kept; one flake to a square so many pixels across.
    const double PrintFor = 34;
    const int PrintsKept = 96, FlakeEvery = 21;

    record struct Print(double At, double X, double Y, bool Large, bool Across);

    readonly Print[] inSnow = new Print[PrintsKept];
    int inSnowMade;
    bool snowNear;

    // (White on white is not seen: over snow a flake has its own shade under it, and the small ones are as blue as that.)
    static readonly Rgba FlakeShade = Rgba.Hex("#9db4dc"), FlakeFar = Rgba.Hex("#a9bfe3");

    static readonly Rgba PrintDeep = Rgba.Hex("#93aad6"), PrintFloor = Rgba.Hex("#b6c8e8"), PrintRim = Rgba.Hex("#ffffff");

    void Imprint(World world, double clock, double x, double y, double dx, double dy, double large, bool left)
    {
        if (world.GetTile(TileLayer.Floor, Num.FloorToInt(x / World.TS), Num.FloorToInt(y / World.TS)) != Tiles.None) return;
        double way = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy)), side = (left ? 2.4 : -2.4) * large;
        inSnow[inSnowMade++ % PrintsKept] = new Print(clock, Math.Round(x - dy / way * side), Math.Round(y + dx / way * side * 0.7), large > 0.6, Math.Abs(dx) > Math.Abs(dy));
    }

    void AddSnow(World world, double clock)
    {
        if (!snowNear) return;
        List<TempleView.Point> floor = Temple.OnFloor;
        foreach (ref readonly Print p in inSnow.AsSpan())
        {
            double ago = clock - p.At;
            if (p.At == 0 || ago < 0 || ago > PrintFor || OffScreen(p.X, p.Y, 4)) continue;
            double there = Math.Min(1, 2 - 2 * ago / PrintFor);
            // A small pit: its far side dark, its floor less so, its near rim in the light.
            int wide = p.Large ? 3 : 2;
            for (int k = 0; k < wide; k++)
            {
                floor.Add(new TempleView.Point(p.X + k - 1, p.Y - 1, PrintDeep, there));
                if (!p.Large) continue;
                floor.Add(new TempleView.Point(p.X + k - 1, p.Y, PrintFloor, there));
                if (k > 0) floor.Add(new TempleView.Point(p.X + k - 1, p.Y + 1, PrintRim, there * 0.8));
            }
        }
        for (int cy = Num.FloorToInt((PlayerY - seenY) / FlakeEvery); cy <= Num.FloorToInt((PlayerY + seenY + 90) / FlakeEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX - 20) / FlakeEvery); cx <= Num.FloorToInt((PlayerX + seenX + 20) / FlakeEvery); cx++)
            {
                double takes = 5.5 + 3.5 * Hash.Hash2(cx, cy, 0x5E01), at = clock / takes + Hash.Hash2(cx, cy, 0x5E02), round = Math.Floor(at), u = at - round;
                int one = (int)round * 7919 + cx * 31 + cy;
                double landsX = (cx + Hash.Hash2(one, cy, 0x5E03)) * FlakeEvery, landsY = (cy + Hash.Hash2(one, cx, 0x5E04)) * FlakeEvery, high = (64 + 44 * Hash.Hash2(one, cy, 0x5E05)) * (1 - u);
                double blown = 34 * Breeze.Gust(Num.FloorToInt(landsX / World.TS), Num.FloorToInt(landsY / World.TS), clock), x = landsX - (14 + 16 * Hash.Hash2(one, cx, 0x5E06) + blown) * (1 - u) + 3.2 * Math.Sin(u * 10 + one % 7), y = landsY - high;
                if (OffScreen(x, y, 2) || !Tiles.IsWhitefell(world.GetTile(TileLayer.Ground, Num.FloorToInt(landsX / World.TS), Num.FloorToInt(landsY / World.TS)))) continue;
                // (None before rock that is not seen: a white speck there would say there is a sky over it.)
                int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt((y + 8) / World.TS);
                if (world.GetTile(TileLayer.Wall, tx, ty) != Tiles.None && world.GetTile(TileLayer.Wall, tx, ty + 1) != Tiles.None) continue;
                double seen = Math.Min(1, 7 * u) * Math.Min(1, 12 * (1 - u));
                bool large = Hash.Hash2(one, cx + cy, 0x5E07) < 0.30, onSnow = world.GetTile(TileLayer.Ground, tx, Num.FloorToInt(y / World.TS)) == Tiles.Snow;
                if (onSnow && large) Temple.Lights.Add(new TempleView.Point(x, y + 1, FlakeShade, 0.62 * seen, 2, Lit: true));
                Temple.Lights.Add(new TempleView.Point(x, y, onSnow && !large ? FlakeFar : Rgba.White, 0.95 * seen, large ? 2 : 1, Lit: true));
                if (high < 26) floor.Add(new TempleView.Point(landsX, landsY, PrintDeep, 0.35 * (1 - high / 26) * seen));
            }
    }
}
