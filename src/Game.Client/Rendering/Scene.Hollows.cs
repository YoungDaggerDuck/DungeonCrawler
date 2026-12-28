// What moves in the hollows of the harder rock (decision 0182; Scene.cs is the hub; the look is tools/mockups/shells.py's, which the owner approved on 28 December 2026): water that falls from the roof into the pools of the rimstone, a drop at a time, with a ring where
// it meets the water; dust that floats in slate and in deeprock, of each its own colour; and the light that a lamp snail and a gem beetle carry.
//
// Nothing of it is kept: where a drop falls and when is told by the place and the clock, as is every speck of the dust.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba SnailLight = new(250, 174, 88), Dripping = new(196, 244, 236), Ringed = new(214, 250, 244), SlateDust = new(118, 126, 158), WineDust = new(160, 118, 154), OpalDust = new(134, 186, 206);

    // Of so many tiles of a pool one is dripped on; how long it is from one drop to the next, in seconds, and how long one falls; how high it comes from; and how far apart the specks of dust are, in pixels.
    const int DripsOn = 6, DustEvery = 58;
    const double DripEvery = 4.2, DripFalls = 0.72, DripRings = 1.15, DripHigh = 116;

    /// <summary>Which step a creature that crawls is in: by where it is on the ground, so that its feet keep to it.</summary>
    static int CrawlStep(Mob mob) => (int)Math.Floor((mob.Body.X + mob.Body.Y) / 3.0) & 1;

    void AddHollows(GameSession session, double between)
    {
        World world = session.World;
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (!CreatureArt.OfHollows(mob.Kind.Id) || Math.Abs(mob.Body.X - PlayerX) > seenX + 80 || Math.Abs(mob.Body.Y - PlayerY) > seenY + 80) continue;
            double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between);
            if (mob.Kind.Id == Creatures.LampSnail) Lights.Add(new MovingLight { X = x, Y = y - 3, Reach = 4.6, Colour = SnailLight, Strength = 0.62, HaloRadius = 9, HaloHeight = 3 });
            else Lights.Add(new MovingLight { X = x, Y = y - 1, Reach = 1.6, Colour = Hues.Lights[mob.Kind.Id - Creatures.GemBeetleFirst], Strength = 0.7 });
        }

        int tx0 = Num.FloorToInt((PlayerX - seenX) / World.TS) - 1, tx1 = Num.FloorToInt((PlayerX + seenX) / World.TS) + 1, ty0 = Num.FloorToInt((PlayerY - seenY) / World.TS) - 1, ty1 = Num.FloorToInt((PlayerY + seenY + DripHigh) / World.TS) + 1;
        for (int ty = ty0; ty <= ty1; ty++)
            for (int tx = tx0; tx <= tx1; tx++)
                if (world.GetTile(TileLayer.Ground, tx, ty) == Tiles.RimstonePool && Hash.Below(tx, ty, 0x5C11, DripsOn) == 0 && world.GetTile(TileLayer.Object, tx, ty) == Tiles.None) Drip(world, tx, ty, clock);

        for (int cy = Num.FloorToInt((PlayerY - seenY) / DustEvery); cy <= Num.FloorToInt((PlayerY + seenY) / DustEvery); cy++)
            for (int cx = Num.FloorToInt((PlayerX - seenX) / DustEvery); cx <= Num.FloorToInt((PlayerX + seenX) / DustEvery); cx++)
            {
                double pace = 0.5 + Hash.Hash2(cx, cy, 0x5C21), x = (cx + Hash.Hash2(cx, cy, 0x5C22)) * DustEvery + 9 * Math.Sin(clock * 0.5 * pace + 7 * Hash.Hash2(cx, cy, 0x5C23)), y = (cy + Wrapped(Hash.Hash2(cx, cy, 0x5C24) - clock * 0.045 * pace)) * DustEvery;
                double strength = 0.46 * Math.Pow(Math.Max(0, Math.Sin(clock * 0.8 * pace + 9 * Hash.Hash2(cx, cy, 0x5C25))), 1.5);
                if (strength < 0.05 || OverFace(x, y)) continue;
                int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
                if (world.IsWall(tx, ty)) continue;
                ushort ground = world.GetTile(TileLayer.Ground, tx, ty);
                if (ground is not (Tiles.SlateGround or Tiles.DeeprockGround)) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x), Math.Round(y), ground == Tiles.DeeprockGround ? WineDust : (cx + cy) % 3 == 0 ? OpalDust : SlateDust, strength));
            }
    }

    // A drop and what it does to the water: a streak that grows as it comes, a ring that runs out and is gone, a few drops that jump.
    void Drip(World world, int tx, int ty, double clock)
    {
        double at = Wrapped(clock / DripEvery + Hash.Hash2(tx, ty, 0x5C12)) * DripEvery;
        int x = tx * World.TS + 3 + Hash.Below(tx, ty, 0x5C13, 10), y = ty * World.TS + 4 + Hash.Below(tx, ty, 0x5C14, 9);
        if (at < DripFalls)
        {
            double fallen = at / DripFalls, high = DripHigh * (1 - fallen * fallen);
            int head = (int)Math.Round(y - high), length = 3 + (int)(6 * fallen);
            if (OverFace(x, head) || world.IsWall(tx, Num.FloorToInt((double)head / World.TS))) return;
            for (int k = 0; k < length; k++) Temple.Lights.Add(new TempleView.Point(x, head - k, Dripping, 0.62 * (1 - (double)k / length), 1, Lit: true));
            return;
        }
        double u = (at - DripFalls) / DripRings;
        if (u >= 1) return;
        for (int ring = 0; ring < 2; ring++)
        {
            double r = 10 * u - 4 * ring, strength = 0.75 * (1 - u) * (1 - 0.3 * ring);
            if (r < 1) continue;
            // (Each pixel of it once: a quarter of it is walked by whichever of across and down goes faster, and laid four times.)
            for (int dx = 0; dx <= (int)r; dx++)
            {
                int dy = (int)Math.Round(0.6 * Math.Sqrt(Math.Max(0, r * r - dx * dx)));
                for (int side = 0; side < 4; side++)
                {
                    int px = x + ((side & 1) == 0 ? dx : -dx), py = y + ((side & 2) == 0 ? dy : -dy);
                    if ((dx == 0 && (side & 1) == 1) || (dy == 0 && (side & 2) == 2)) continue;
                    if (world.GetTile(TileLayer.Ground, Num.FloorToInt((double)px / World.TS), Num.FloorToInt((double)py / World.TS)) == Tiles.RimstonePool) Temple.Lights.Add(new TempleView.Point(px, py, Ringed, strength, 1, Lit: true));
                }
            }
        }
        if (u > 0.26) return;
        double leap = Math.Sin(Math.PI * u / 0.26);
        foreach ((int dx, int high) in Leaps) Temple.Lights.Add(new TempleView.Point(x + dx, y - Math.Round(high * leap), Ringed, 0.9, 1, Lit: true));
    }

    static readonly (int, int)[] Leaps = [(-2, 3), (2, 4), (0, 6)];
}
