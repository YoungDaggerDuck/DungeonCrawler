// A chest that is opened, as a frame shows it (decision 0169; Scene.cs is the hub; Game.Sim's Chests says what happens; its pictures are tiles', by how far its lid is up: ObjectArt.Finds.cs). One nobody has opened lets gold light out as its lid goes up, over it and on the ground about it, with sparks in it, for as long as what it was found with is still in it; as it is shut the
// light goes in with it. One that has been emptied, or that the player keeps things in, has none.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    double chestLit, chestClock = double.NaN, chestMoted = -9;
    (double X, double Y) chestAt;

    void AttachChests(GameSession session)
    {
        session.Chests.Told += (moment, x, y, tile) =>
        {
            Dust dust = Temple.Dust;
            flowerClock = session.Clock;
            switch (moment)
            {
                case ChestMoment.Creaks: dust.Burst(x, y - 8, 10, 26, 40, 0.6, SandMotes, 2, 6); break;
                case ChestMoment.Found:
                    Rings_(x, y - 5, 44, 0.8, ChestGold);
                    dust.Burst(x, y - 12, 26, 40, 96, 0.9, GoldMotes, 2, 6, shines: true);
                    break;
                case ChestMoment.Holds: dust.Burst(x, y - 12, 4, 14, 18, 0.3, SandMotes, 2, 6); break;
                case ChestMoment.Sits:
                    dust.Burst(x, y - 3, 14, 34, 26, 0.5, SandMotes, 2, 6);
                    dust.Burst(x, y - 14, 8, 26, 60, 0.6, GoldMotes, 2, 6, shines: true);
                    break;
                case ChestMoment.Shuts: dust.Burst(x, y - 9, 5, 18, 22, 0.35, SandMotes, 2, 6); break;
            }
        };
    }

    // The metal of one nobody has opened catches the light now and then: on its lock, and on a band of its lid.
    void Glint(int tx, int ty, double clock)
    {
        double t = clock * 0.42 + Hash.Hash2(tx, ty, 0x61A7), turn = Math.Floor(t), u = (t - turn) * 7;
        if (u >= 1) return;
        (double x, double y) = (((int)turn & 1) == 0 ? (tx + 0.5) * World.TS : (tx + 0.5) * World.TS - 7, (ty + 1) * World.TS - (((int)turn & 1) == 0 ? 6 : 15));
        double much = Math.Sin(Math.PI * u);
        Star(x, y, 1 + (int)Math.Round(2 * much), ChestGold, much);
    }

    static readonly Rgba MoonOnALid = new(170, 200, 255), EmberInALid = new(255, 138, 60);

    // One of the lands that nobody has opened (decision 0212): its lock catches the light as any does; the fire in one of the ash lands is a little light of its own, and so is the moon on one that opens by night.
    void AddSealed(GameSession session, int tx, int ty, double clock)
    {
        int line = Chests.SealAt(session.World, tx, ty);
        if (line < 0) return;
        double x = (tx + 1) * World.TS, y = (ty + 1) * World.TS;
        AddSealedAt(x, y, clock, tx * 31 + ty);
        string chest = FoundChests.All[line].Chest;
        if (line == FoundChests.MoonByNight) Shines_(x, y - 14, 2.8, MoonOnALid, 0.55 + 0.05 * Math.Sin(clock * 1.7 + tx));
        else if (chest == "ember") Shines_(x, y - 8, 1.7, EmberInALid, 0.34 + 0.05 * Math.Sin(clock * 2.3 + tx) + 0.03 * Math.Sin(clock * 5.9 + ty));
    }

    // Its lock, or a band of its lid, catches the light.
    void AddSealedAt(double x, double y, double clock, int which)
    {
        double t = clock * 0.42 + Hash.Hash2(which, 7, 0x61A7), turn = Math.Floor(t), u = (t - turn) * 7;
        if (u >= 1) return;
        (double gx, double gy) = ((int)turn % 3) switch { 0 => (x, y - 9), 1 => (x - 11.0, y - 21), _ => (x + 11.0, y - 17) };
        double much = Math.Sin(Math.PI * u);
        Star(gx, gy, 1 + (int)Math.Round(2 * much), ChestGold, much);
    }

    void AddChests(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, dt = double.IsNaN(chestClock) ? 0 : Math.Clamp(clock - chestClock, 0, 0.1);
        chestClock = clock;
        bool shines = false;
        if (session.Chests.Open is { } open && session.Chests.In(open.X, open.Y) is { Shines: true })
        {
            (double X, double Y) at = ((open.X + Tiles.Of(session.World.GetTile(TileLayer.Object, open.X, open.Y)).Wide / 2.0) * World.TS, (open.Y + 1) * World.TS);
            if (at != chestAt) (chestAt, chestLit) = (at, 0);
            shines = true;
        }
        chestLit = shines ? Math.Min(1, chestLit + dt * 2.6) : Math.Max(0, chestLit - dt * 5);
        if (chestLit <= 0) return;
        double comes = Smooth(chestLit), flick = 0.92 + 0.08 * Math.Sin(clock * 9);
        PixelCanvas light = art.Finds.Chest();
        Temple.InAir.Add(new TempleView.Laid(light, chestAt.X, chestAt.Y - 10 - light.Height / 2, comes * flick * 0.85));
        Shines_(chestAt.X, chestAt.Y - 8, 3.4, ChestGold, 0.85 * comes * flick, 16);
        if (!shines || clock - chestMoted is <= 0.09 and >= 0) return;
        chestMoted = clock;
        Sparkle(chestAt.X, chestAt.Y - 12, 9, 14, GoldMotes, 1.1);
    }
}
