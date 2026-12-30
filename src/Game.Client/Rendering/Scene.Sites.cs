// The sites as they move (decision 0213; Scene.cs is the hub; Game.Sim's Sites says what happens): steam off a hot spring is the lagoon's (Scene.Lagoon.cs), and so are the beasts that lie in it. Here are the dust that comes down out of a great glowcap, fire poppies that swell and spit, bees about their
// hives and out of them, and the light that runs through crystal when it is struck. Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] CapDust = [Rgba.Hex("#e8fff6"), Rgba.Hex("#a0f4e2"), Rgba.Hex("#58d4cc"), Rgba.Hex("#c8fff0")], PoppySparks = [Rgba.Hex("#fff4b4"), Rgba.Hex("#ffd86c"), Rgba.Hex("#ffa844"), Rgba.Hex("#f8702a")], HoneyDrops = [Rgba.Hex("#ffd04c"), Rgba.Hex("#f4a81c")],
        BeeTones = [Rgba.Hex("#ffd04c"), Rgba.Hex("#5a3416"), Rgba.Hex("#ffe89a")];
    static readonly Rgba CapGlow = new(130, 236, 214), PoppyGlow = new(255, 150, 70);

    // Light that runs out through crystal: from where, since when, in whose colour.
    readonly List<(double X, double Y, double Since, int Hue)> rung = [];

    // Poppies that swell: where, since when, until when.
    readonly List<(double X, double Y, double Since, double Until)> swelling = [];

    // A burst of light that dies away: where, since when, how far, for how long, of what colour.
    readonly List<(double X, double Y, double Since, double Reach, double Lasts, Rgba Tone)> bursts = [];

    /// <summary>How fast the light runs through crystal, in tiles a second, and how far.</summary>
    const double RungAt = 13, RungTo = 11;

    double dustSince = double.NegativeInfinity;

    void AttachSites(GameSession session)
    {
        session.Sites.Told += (moment, x, y, number) =>
        {
            Dust dust = Temple.Dust;
            double now = session.Clock;
            switch (moment)
            {
                case SiteMoment.DustFalls:
                    dustSince = now;
                    bursts.Add((x, y - 20, now, 12, 1.6, CapGlow));
                    break;
                case SiteMoment.PoppySwells: swelling.Add((x, y, now, now + number * GameSession.Tick)); break;
                case SiteMoment.PoppySpits:
                    dust.Burst(x, y - 11, 18, 84, 96, 0.62, PoppySparks, 2, 2, shines: true);
                    dust.Burst(x, y - 9, 8, 40, 40, 0.4, PoppySparks, 3, 2, shines: true);
                    bursts.Add((x, y - 8, now, 3.6, 0.45, PoppyGlow));
                    break;
                case SiteMoment.HoneyTaken: dust.Burst(x, y - 8, 7, 22, 30, 0.6, HoneyDrops, 2, 3); break;
                case SiteMoment.BeesGo: dust.Burst(x, y - 10, 14, 60, 60, 0.8, BeeTones, 1, 6); break;
                case SiteMoment.Mends: dust.Burst(x, y, 5, 14, 40, 0.8, CapDust, 2, 5, shines: true); break;
                case SiteMoment.Steeps:
                    dust.Burst(x, y - 2, 14, 40, 60, 0.5, SplashTones, 2, 4);
                    foreach (OpenWater pool in Waters) if (pool.Wet(x, y)) pool.Surface?.Press(x, y, 2.6, 5);
                    break;
                case SiteMoment.ChestHauled: Hauled(session, x, y); break;
                case SiteMoment.Soaks:
                    Rgba[] tones = SteepTones((MealKind)number);
                    for (int k = 0; k < 26; k++) Sparkle(x, y - 10, 20, 18, tones, 1.4);
                    bursts.Add((x, y - 8, now, 5, 0.9, tones[0]));
                    break;
                case SiteMoment.StepsIn or SiteMoment.StepsOut: dust.Burst(x, y - 2, 12, 34, 44, 0.45, SplashTones, 2, 4); break;
                case SiteMoment.PickComes: dust.Burst(x, y - 8, 14, 46, 60, 0.6, OreBits, 2, 4); break;
                case SiteMoment.Rings:
                    if (rung.Count > 5) rung.RemoveAt(0);
                    rung.Add((x, y, now, HueOf((ushort)number)));
                    break;
            }
        };
    }

    // The three lights of what is in a spring: for the sparks over it, and what is seen as it goes over into somebody.
    static Rgba[] SteepTones(MealKind what) => what switch
    {
        MealKind.Mends => steepTones[0], MealKind.Sight => steepTones[1], MealKind.Glow => steepTones[2], MealKind.Stout => steepTones[3], MealKind.Digs => steepTones[4], MealKind.Blows => steepTones[5], MealKind.Strides => steepTones[6], _ => steepTones[7],
    };

    static readonly Rgba[][] steepTones =
    [
        [Rgba.Hex("#ff9eb0"), Rgba.Hex("#ffd6cc"), Rgba.Hex("#ec6a90")], [Rgba.Hex("#8cf0a0"), Rgba.Hex("#dcfcc0"), Rgba.Hex("#3cc890")], [Rgba.Hex("#c49cff"), Rgba.Hex("#ecd4ff"), Rgba.Hex("#8a5cd6")], [Rgba.Hex("#e4b46a"), Rgba.Hex("#f6e2ae"), Rgba.Hex("#aa763c")],
        [Rgba.Hex("#ccd8e0"), Rgba.Hex("#ffffff"), Rgba.Hex("#8c9cb0")], [Rgba.Hex("#ff9a46"), Rgba.Hex("#ffe0a0"), Rgba.Hex("#e25e2c")], [Rgba.Hex("#d0f06a"), Rgba.Hex("#f4fcb8"), Rgba.Hex("#8ec242")], [Rgba.Hex("#ffd860"), Rgba.Hex("#fff6c0"), Rgba.Hex("#e4a434")],
    ];

    // What is in a spring near, told to its water; and a spark of it that goes up off it here and there.
    void SteepsIn(GameSession session, OpenWater water, double clock)
    {
        water.Steeped = null;
        IReadOnlyList<SiteSteep> steeps = session.Sites.Steeps;
        for (int k = 0; k < steeps.Count; k++)
        {
            SiteSteep steep = steeps[k];
            if (!water.Holds(steep.X, steep.Y)) continue;
            double gone = Sites.SteepsFor - steep.Left;
            water.Steeped = ((steep.X + 0.5) * World.TS, (steep.Y + 0.5) * World.TS, steep.What, gone, Math.Clamp(steep.Left / 12, 0, 1));
            Rgba[] tones = SteepTones(steep.What);
            if (gone > 1 && fishChance.Below(5) == 0)
            {
                double x = water.Left + fishChance.Between(0.0, 1.0) * water.Wide, y = water.Top + fishChance.Between(0.0, 1.0) * water.High;
                if (water.Wet(x, y)) Sparkle(x, y - 2, 3, 2, tones, 1.6);
            }
            Lights.Add(new MovingLight { X = water.Left + water.Wide / 2.0, Y = water.Top + water.High / 2.0, Reach = 7.5, Colour = tones[0], Strength = 0.55 * Math.Clamp(gone / 4, 0, 1) * Math.Clamp(steep.Left / 12, 0, 1) });
        }
    }

    static readonly Rgba[] SplashTones = [Rgba.Hex("#eefcf8"), Rgba.Hex("#bae8e2"), Rgba.Hex("#89f6fa")];

    static int HueOf(ushort tile) => Tiles.OfHues(tile, Tiles.GeodeWallFirst) ? tile - Tiles.GeodeWallFirst : Math.Clamp((tile - Tiles.CrystalFirst) % Hues.Count, 0, 3);

    void AddSites(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        AddDust(session, clock);
        AddRung(session, clock);
        AddSwelling(session, clock);
        AddFriends(session, clock);
        AddHives(session, clock);
        AddLake(session, clock);
        AddBounces(session, clock);
        AddChimes(session, clock);
        AddVigils(session, clock);
        AddDrowned(session, clock);
        AddOldShells(session, between);
        AddStones(session, clock);
        AddRoof(session, clock);
        AddBells(session, between);
        for (int k = bursts.Count - 1; k >= 0; k--)
        {
            (double x, double y, double since, double reach, double lasts, Rgba tone) = bursts[k];
            double u = (clock - since) / lasts;
            if (u >= 1) bursts.RemoveAt(k);
            else if (u >= 0) Shines_(x, y, reach, tone, (1 - u) * (1 - u));
        }
    }

    // Its dust, all over whoever shook it: it comes down round them for a while, thick at first, and then there is a spark of it now and then for as long as they shine.
    void AddDust(GameSession session, double clock)
    {
        Player player = session.Player;
        if (!player.Alive) return;
        double since = clock - dustSince;
        if (since is >= 0 and < 2.6)
        {
            for (int n = 0; n < 46; n++)
            {
                double at = 1.5 * Hash.Hash2(n, 3, 0x5D01), v = (since - at * 0.6) / 1.5;
                if (v is < 0 or > 1) continue;
                double x = PlayerX + 40 * (Hash.Hash2(n, 5, 0x5D02) - 0.5) + 5 * Math.Sin(v * 6 + n), y = PlayerY + 6 + 18 * (Hash.Hash2(n, 7, 0x5D03) - 0.5) - 44 * (1 - v);
                Star(x, y, n % 5 == 0 ? 1 : 0, CapDust[n % 4], Math.Sin(Math.PI * Math.Clamp(v, 0.02, 0.98)));
            }
        }
    }


    // Every crystal the light goes through flares up as it passes.
    void AddRung(GameSession session, double clock)
    {
        for (int k = rung.Count - 1; k >= 0; k--)
        {
            (double cx, double cy, double since, int hue) = rung[k];
            double front = (clock - since) * RungAt;
            if (front > RungTo + 3)
            {
                rung.RemoveAt(k);
                continue;
            }
            if (front < 0) continue;
            int tx = Num.FloorToInt(cx / World.TS), ty = Num.FloorToInt(cy / World.TS), reach = Math.Min((int)RungTo, (int)front + 2);
            double fades = Math.Clamp(1.15 - front / RungTo, 0, 1);
            Shines_(cx, cy - 4, 2 + front * 0.6, Hues.Lights[hue], 0.7 * fades);
            for (int y = ty - reach; y <= ty + reach; y++)
                for (int x = tx - reach; x <= tx + reach; x++)
                {
                    double far = Math.Sqrt((x - tx) * (x - tx) + (y - ty) * (y - ty)), ago = front - far;
                    if (ago is < 0 or > 5 || far > RungTo) continue;
                    ushort tile = session.World.GetTile(TileLayer.Object, x, y);
                    bool wall = false;
                    if (!Sites.Rings(tile))
                    {
                        tile = session.World.GetTile(TileLayer.Wall, x, y);
                        if (!Sites.Rings(tile) || !Art.Terrain.TerrainPainter.IsFaced(session.World, x, y)) continue;
                        wall = true;
                    }
                    double much = Math.Exp(-ago * 0.75) * fades;
                    if (much < 0.05) continue;
                    Picture picture = art.Object(tile, ObjectArt.PictureAt(tile, x, y, 0));
                    if (picture.Glow is { } glow)
                    {
                        double px = (x + 0.5) * World.TS, py = (y + 1) * World.TS;
                        Temple.InAir.Add(new TempleView.Laid(glow, px - picture.OriginX + glow.Width / 2.0, py - picture.OriginY + glow.Height / 2.0, much));
                        if (((x * 7 + y * 3) & 1) == 0 && !wall) Star(px - 1, py - picture.OriginY + 3, 1 + (int)Math.Round(2 * much), White, much);
                    }
                }
        }
    }

    void AddSwelling(GameSession session, double clock)
    {
        // Those near the player glow, the nearer the more: a word of warning.
        int px = Num.FloorToInt(PlayerX / World.TS), py = Num.FloorToInt(PlayerY / World.TS);
        for (int ty = py - 3; ty <= py + 3; ty++)
            for (int tx = px - 3; tx <= px + 3; tx++)
            {
                if (session.World.GetTile(TileLayer.Object, tx, ty) != Tiles.FirePoppy) continue;
                double dx = (tx + 0.5) * World.TS - PlayerX, dy = (ty + 0.8) * World.TS - PlayerY, near = 1 - Math.Sqrt(dx * dx + dy * dy) / (3.4 * World.TS);
                if (near > 0) Shines_((tx + 0.5) * World.TS, (ty + 1) * World.TS - 10, 0.9 + 0.7 * near, PoppyGlow, 0.5 * near * (0.8 + 0.2 * Math.Sin(clock * 7 + tx * 2 + ty)));
            }
        for (int k = swelling.Count - 1; k >= 0; k--)
        {
            (double x, double y, double since, double until) = swelling[k];
            if (clock >= until || clock < since - 1)
            {
                swelling.RemoveAt(k);
                continue;
            }
            double u = Math.Clamp((clock - since) / Math.Max(0.05, until - since), 0, 1), beats = 0.5 + 0.5 * Math.Sin(clock * (18 + 26 * u));
            Shines_(x, y - 10, 1.2 + 1.6 * u, PoppyGlow, 0.35 + 0.6 * u * beats);
            Star(x, y - 12, 1 + (int)Math.Round(2 * u * beats), PoppySparks[0], 0.5 + 0.5 * u);
        }
    }

    // Bees about their hive, each on a way of its own round it and off to the flowers and back; more of them, and nearer, while they remember that somebody took from them.
    void AddHives(GameSession session, double clock)
    {
        int x0 = Num.FloorToInt((PlayerX - seenX) / World.TS) - 3, x1 = Num.FloorToInt((PlayerX + seenX) / World.TS) + 3, y0 = Num.FloorToInt((PlayerY - seenY) / World.TS) - 3, y1 = Num.FloorToInt((PlayerY + seenY) / World.TS) + 3;
        bool stirred = session.Sites.Stirred;
        for (int ty = y0; ty <= y1; ty++)
            for (int tx = x0; tx <= x1; tx++)
            {
                ushort tile = session.World.GetTile(TileLayer.Object, tx, ty);
                if (tile is not (Tiles.Hive or Tiles.HiveEmpty)) continue;
                double hx = (tx + 0.5) * World.TS, hy = (ty + 1) * World.TS;
                // In smoke they are drowsy: few, slow and close by.
                bool drowsy = session.Sites.Drowsy(tx, ty);
                if (drowsy) AddSmoke(session, tx, ty, clock);
                int many = tile == Tiles.Hive ? drowsy ? 4 : stirred ? 16 : 9 : 3;
                for (int n = 0; n < many; n++)
                {
                    double own = Hash.Hash2(n + 31 * tx, ty, 0xBEE1), t = clock * (drowsy ? 0.3 : stirred ? 2.1 : 1.0) * (0.7 + 0.6 * own) + 60 * own, wide = n < 5 ? 11 + 7 * own : 22 + 34 * own;
                    double x = hx + wide * Math.Sin(t * 0.9) * Math.Cos(t * 0.23 + own * 6) + 2.4 * Math.Sin(t * 7.1), y = hy + 3 + 0.5 * wide * Math.Sin(t * 0.71 + own * 9), h = 9 + 5 * Math.Sin(t * 1.3 + own * 4) + 1.6 * Math.Sin(t * 9.3);
                    AddBee(x, y, h, Math.Cos(t * 0.9) > 0, n);
                }
            }
    }

    // Smoke from the fires beside a hive, that goes over to it and lies about it.
    void AddSmoke(GameSession session, int hx, int hy, double clock)
    {
        for (int j = -Sites.SmokesWithin; j <= Sites.SmokesWithin; j++)
            for (int i = -Sites.SmokesWithin; i <= Sites.SmokesWithin; i++)
            {
                if (!Tiles.IsFire[session.World.GetTile(TileLayer.Object, hx + i, hy + j)]) continue;
                double fx = (hx + i + 0.5) * World.TS, fy = (hy + j + 1) * World.TS - 14, tx = (hx + 0.5) * World.TS, ty = (hy + 1) * World.TS - 13;
                for (int k = 0; k < 9; k++)
                {
                    double u = Wrapped(clock * 0.24 + k / 9.0), near = 1 - Math.Pow(1 - u, 1.6);
                    Puff(art.Dusts, Num.Lerp(fx, tx, near) + 5 * Math.Sin(k * 2.4 + clock * 0.7) * u, Num.Lerp(fy, ty, near) - 7 * Math.Sin(Math.PI * u) - 5 * u, 2.2 + 5.5 * u, 0.42 * Math.Pow(Math.Sin(Math.PI * u), 0.8), k);
                }
            }
    }

    // Those that have come along: round their friend in a wide, easy ring, and close about whatever they go for.
    void AddFriends(GameSession session, double clock)
    {
        if (session.Sites.Swarm is not { } swarm) return;
        double dx = swarm.X - session.Player.Body.X, dy = swarm.Y - session.Player.Body.Y, away = Math.Clamp((Math.Sqrt(dx * dx + dy * dy) - 6) / 16, 0, 1), leaving = Math.Clamp(swarm.Left / 3, 0, 1);
        int many = (int)Math.Ceiling(15 * leaving);
        for (int n = 0; n < many; n++)
        {
            double own = Hash.Hash2(n, 7, 0xBEE4), t = clock * (1.7 + 1.1 * own + 2.4 * away) + 40 * own, wide = Num.Lerp(15 + 9 * own, 5 + 6 * own, away) + 14 * (1 - leaving);
            AddBee(swarm.X + wide * Math.Sin(t), swarm.Y + 8 + 0.55 * wide * Math.Cos(t * 1.07 + own * 5), 12 + 7 * Math.Sin(t * 0.8 + own * 7), Math.Cos(t) > 0, 90_000 + n);
        }
    }

    void AddBee(double x, double y, double h, bool east, int id) =>
        Movers.Add(new Mover { Picture = art.Bee(east, (id + (int)(x * 0.5)) & 1), OriginX = 2, OriginY = 3, X = x, Y = y, H = Math.Max(2, h), Order = 6, Id = 7_200_000 + id, ShadowWidth = 0 });

    // All the bees of a hive in one: a cloud that turns over and over in itself, drawn out behind as it goes.
    void AddSwarm(Mob mob, double between)
    {
        if (mob.State == MobState.Dying && mob.StateTime > 0.2) return;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, clock = flowerClock + mob.Lived, share = Math.Clamp(mob.Health / mob.MaxHealth, 0.25, 1);
        int many = (int)(24 * share);
        for (int n = 0; n < many; n++)
        {
            double own = Hash.Hash2(n, mob.Id, 0xBEE2), t = mob.Lived * (5.0 + 4 * own) + 40 * own, wide = 4 + 9 * own, back = own * 0.10;
            double bx = x - mob.Body.VX * back + wide * Math.Sin(t), by = y - mob.Body.VY * back + 0.55 * wide * Math.Cos(t * 1.17 + own * 5), h = 11 + 7 * Math.Sin(t * 0.83 + own * 7);
            AddBee(bx, by, h, Math.Cos(t) > 0, 100 * (mob.Id & 0xFFF) + n + 500);
        }
    }
}
