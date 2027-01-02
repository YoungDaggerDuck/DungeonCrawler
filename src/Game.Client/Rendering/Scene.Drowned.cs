// The drowned room as a frame shows it (decision 0228; Scene.cs is the hub; Water/DrownedWater.cs is its water, Game.Sim's Drowned what it does): what is seen under the water; the stone and the chain that lifts it; the light over it, blue while it is full and gold when the floor is bare; what falls in from above, and what it throws up as it goes and comes.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba DrownedBlue = new(146, 206, 214), DrownedGold = new(244, 214, 164);
    static readonly Rgba[] WaterDrops = [Rgba.Hex("#eefcff"), Rgba.Hex("#a9dfe4"), Rgba.Hex("#6fb9c6")], ChainTones = [Rgba.Hex("#aeb4bd"), Rgba.Hex("#5a606c"), Rgba.Hex("#82888f")];

    /// <summary>The water of the drowned room near the player, for whoever draws the world (WorldRenderer.Drowned).</summary>
    public DrownedWater? DrownedPool { get; private set; }

    // Which items are fish as they are caught.
    static readonly bool[] isFish = [.. Enumerable.Range(0, Items.Count).Select(static k => Items.Of((ushort)k).Name is { Length: > 0 } name && Fishes.Named(name) != null)];

    int drownedShows = -1;
    double nextDrip, lidShakes = -9;

    void AttachDrowned(GameSession session)
    {
        session.Drowned.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case DrownedMoment.Pulls: (gulpShakes, gulpShakesBy) = (now, 0.7); break;
                case DrownedMoment.Opens:
                    (gulpShakes, gulpShakesBy) = (now, 1.6);
                    DrownedPool?.Surface.Press(x, y, 9, 12);
                    dust.Burst(x, y - 4, 26, 60, 90, 0.8, WaterDrops, 1, 5, shines: false);
                    break;
                case DrownedMoment.Gulps: dust.Burst(x, y - 2, 34, 46, 120, 0.8, WaterDrops, 1, 4, shines: false); break;
                case DrownedMoment.Warns:
                    (gulpShakes, gulpShakesBy) = (now, 1.0);
                    dust.Burst(x, y - 2, 14, 24, 70, 0.7, WaterDrops, 1, 3, shines: false);
                    break;
                case DrownedMoment.Comes:
                    (gulpShakes, gulpShakesBy) = (now, 2.0);
                    dust.Burst(x, y - 4, 60, 70, 190, 1.0, WaterDrops, 1, 6, shines: false);
                    break;
                case DrownedMoment.Washes:
                    dust.Burst(x, y - 6, 60, 110, 120, 0.9, WaterDrops, 1, 7, shines: false);
                    DrownedPool?.Surface.Press(x, y, 10, 11);
                    break;
                case DrownedMoment.Loosens: lidShakes = now; dust.Burst(x, y - 16, 10, 50, 40, 0.5, WaterDrops, 1, 3, shines: false); break;
                case DrownedMoment.Lid:
                    for (int k = 0; k < 16; k++) Sparkle(x, y - 12, 26, 18, CoinLights, 1.1);
                    bursts.Add((x, y - 8, now, 5, 0.9, DrownedGold));
                    break;
            }
        };
    }

    void AddDrowned(GameSession session, double clock)
    {
        DrownedRoom? near = null;
        for (int k = 0; k < session.Drowned.All.Count; k++)
            if (session.Drowned.All[k] is { Here: true } r) near = r;
        if (near != DrownedPool?.Room) (DrownedPool, drownedShows) = (near == null ? null : new DrownedWater(near), -1);
        if (near is not { } room || DrownedPool is not { } pool) return;
        double left = pool.Left, top = pool.Top, mx = left + DrownedPlan.DrainX, my = top + DrownedPlan.DrainY;
        bool closed = room.Phase is DrownedPhase.Full or DrownedPhase.Pulled;
        int shows = room.Broken | room.Turns << 8 | (closed ? 1 << 12 : 0);
        if (shows != drownedShows)
        {
            drownedShows = shows;
            pool.Floor(UnderWater(room, closed));
        }
        // A drip from the roof now and then, and rings under whatever moves in it.
        if (clock >= nextDrip || clock < nextDrip - 5)
        {
            nextDrip = clock + fishChance.Between(0.5, 1.7);
            double x = left + fishChance.Between(16.0, DrownedWater.Across - 16.0), y = top + fishChance.Between(16.0, DrownedWater.Down - 16.0);
            pool.Surface.Press(x, y, 3.4, 4);
            if (room.Level > 0.7) Temple.Dust.Burst(x, y, 3, 14, 40, 0.4, WaterDrops, 1, 1, shines: false);
        }
        if (room.Phase is DrownedPhase.Sinks or DrownedPhase.Rises)
        {
            (double sin, double cos) = Math.SinCos(clock * 11);
            pool.Surface.Press(mx + 16 * cos, my + 11 * sin, room.Phase == DrownedPhase.Sinks ? 0.22 : -0.7, 8);
            if (room.Phase == DrownedPhase.Rises && fishChance.Below(3) == 0) Temple.Dust.Burst(mx + fishChance.Between(-10.0, 10.0), my, 2, 30, 80, 0.5, WaterDrops, 1, 2, shines: false);
        }
        if (Watching(left, top, DrownedWater.Across, DrownedWater.Down))
        {
            pool.Surface.Step(clock);
            pool.Paint(clock);
        }
        // The stone beside the drain while it is out of it, and the chain over the floor to the post, taut as it is pulled.
        double pulled = room.Phase switch { DrownedPhase.Full => 0, DrownedPhase.Pulled => room.Since / Drowned.PullsFor, _ => 1 };
        Picture stone = art.Drowned.Stopper;
        double sx = mx + 20 * pulled, sy = my + 9 + 5 * pulled;
        if (!closed) Movers.Add(new Mover { Picture = stone.Colour, OriginX = stone.OriginX, OriginY = stone.OriginY, X = sx, Y = sy, Depth = sy - 3, Order = 1, Id = 7_670_000 });
        double px = (room.X + DrownedPlan.PostX + 0.5) * World.TS - 2, py = (room.Y + DrownedPlan.PostY + 1) * World.TS - 5;
        const int Links = 25;
        for (int k = 0; k <= Links; k++)
        {
            double u = k / (double)Links, x = sx + (px - sx) * u, y = sy - 6 + (py - sy + 6) * u, sag = Math.Sin(u * Math.PI) * (3 - 5 * Math.Min(1, pulled * 1.5)), h = 7 * Math.Max(0, (u - 0.80) / 0.20) + (closed ? 0 : 5 * (1 - u) * (1 - u));
            bool wet_ = pool.Stands > 0 ? h < pool.Stands : DrownedPlan.Film(room.Level) - DrownedPlan.Order(Math.Clamp(x - left, 0, DrownedWater.Across - 1), Math.Clamp(y - top, 0, DrownedWater.Down - 1)) > 0.03;
            if (y - top < DrownedWater.Down - 3 && wet_) continue;
            PixelCanvas link = art.Drowned.Links[k & 1];
            Movers.Add(new Mover { Picture = link, OriginX = 3, OriginY = 2, X = x, Y = y + sag, H = h, Depth = y - 2, Order = 1, Id = 7_670_010 + k });
        }
        double wet = room.Level;
        Lights.Add(new MovingLight { X = mx, Y = my, Reach = 11.5, Colour = Rgba.Lerp(DrownedGold, DrownedBlue, (int)(256 * wet)), Strength = 0.66 - 0.04 * wet + 0.05 * Math.Sin(clock * 1.3) });
        Lights.Add(new MovingLight { X = left + 26, Y = top + 60, Reach = 6.5, Colour = Rgba.Lerp(DrownedGold, DrownedBlue, (int)(256 * wet)), Strength = 0.42 - 0.08 * wet });
        Lights.Add(new MovingLight { X = left + DrownedWater.Across - 26, Y = top + 60, Reach = 6.5, Colour = Rgba.Lerp(DrownedGold, DrownedBlue, (int)(256 * wet)), Strength = 0.42 - 0.08 * wet });
        // What glints down there.
        if (wet > 0.8 && room.Turns < Drowned.LidTurns && Hash.Hash2((int)(clock * 2), 7, 0x9E69) > 0.72 && fishChance.Below(6) == 0) Sparkle(left + (DrownedPlan.ChestX - DrownedPlan.BasinX + 1) * World.TS, top + (DrownedPlan.ChestY - DrownedPlan.BasinY + 0.4) * World.TS, 18, 6, CoinLights, 0.8);
    }

    // What stands and lies on the floor, from the basin's corner: pots that are whole, the chest, weed, the chain, and the stone in the drain.
    IEnumerable<(PixelCanvas Picture, int OriginX, int OriginY, double X, double Y, bool Stays)> UnderWater(DrownedRoom room, bool closed)
    {
        const int TS = World.TS;
        double Foot(int tile, int from) => (tile - from + 0.5) * TS;
        for (int k = 0; k < 6; k++)
        {
            Picture weed = art.Drowned.Weeds[k % 3];
            yield return (weed.Colour, weed.OriginX, weed.OriginY, 30 + Hash.Below(k, 3, 0x9E6A, 160), 40 + Hash.Below(k, 5, 0x9E6B, 84), true);
        }
        if (closed) for (int k = 0; k <= 30; k++) yield return (art.Drowned.Links[k & 1], 2, 2, DrownedPlan.DrainX + (DrownedPlan.PostX - DrownedPlan.BasinX + 0.4) * TS * k / 30.0 - DrownedPlan.DrainX * k / 30.0, DrownedPlan.DrainY + 3 + (DrownedWater.Down + 6 - DrownedPlan.DrainY) * k / 30.0 + 3 * Math.Sin(k * 0.5), false);
        if (closed && art.Drowned.Stopper is var stone) yield return (stone.Colour, stone.OriginX, stone.OriginY, DrownedPlan.DrainX, DrownedPlan.DrainY + 9, false);
        for (int k = 0; k < DrownedPlan.Pots.Length; k++)
        {
            if ((room.Broken >> k & 1) != 0) continue;
            (string tile, int x, int y) = DrownedPlan.Pots[k];
            Picture pot = art.Object(Tiles.Named(tile)!.Id, ObjectArt.PictureAt(Tiles.Named(tile)!.Id, room.X + x, room.Y + y, 0));
            yield return (pot.Colour, pot.OriginX, pot.OriginY, Foot(x, DrownedPlan.BasinX), Foot(y, DrownedPlan.BasinY) + TS / 2, false);
        }
        Picture chest = art.Object(Tiles.DrownedChest, Math.Min(room.Turns, Drowned.LidTurns));
        yield return (chest.Colour, chest.OriginX, chest.OriginY, Foot(DrownedPlan.ChestX, DrownedPlan.BasinX), Foot(DrownedPlan.ChestY, DrownedPlan.BasinY) + TS / 2, false);
    }
}
