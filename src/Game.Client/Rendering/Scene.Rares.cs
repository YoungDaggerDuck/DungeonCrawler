// What is seen of the rare things creatures leave (decision 0284; Scene.cs is the hub, Items.Rares.cs says what each does): the gold that rises where one of them falls; feathers, ice, petals, a spear, a needle and an anchor on its chain in the air; lightning from one to another; a hatchet that
// sticks in somebody; a lunge; embers that go round; a vase in pieces; and whoever plays as stone, as mist, under a veil and in a jar.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] RareGold = [Rgba.Hex("#fffbe0"), Rgba.Hex("#ffe48a"), Rgba.Hex("#f2b84a")], VenomTones = [Rgba.Hex("#d8ff8a"), Rgba.Hex("#8ee04a"), Rgba.Hex("#4fa838")];
    static readonly Rgba[] ArcTones = [Rgba.Hex("#ffffff"), Rgba.Hex("#fff6a8"), Rgba.Hex("#ffe14a")], VaseBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#a9c8f6"), Rgba.Hex("#5f8fe0"), Rgba.Hex("#f2c94e")];
    static readonly Rgba[] PetalBits = [Rgba.Hex("#ffd6e6"), Rgba.Hex("#f58ab4"), Rgba.Hex("#c95a90")], GlueBits = [Rgba.Hex("#fff3a8"), Rgba.Hex("#f0c44a"), Rgba.Hex("#c08a2a")], BangBits = [Rgba.Hex("#f0a8ff"), Rgba.Hex("#a468c8"), Rgba.Hex("#5a4470"), Rgba.Hex("#3c3048")];
    static readonly Rgba[] RavenBits = [Rgba.Hex("#8a90b0"), Rgba.Hex("#6a6aa0"), Rgba.Hex("#4a4a78")];
    static readonly Rgba[] FogBits = [Rgba.Hex("#eef6f2"), Rgba.Hex("#cfe2da"), Rgba.Hex("#a9c4bc")], LinkTones = [Rgba.Hex("#c6d2e0"), Rgba.Hex("#7f90a6"), Rgba.Hex("#55647a")];
    static readonly Rgba ArcLight = new(255, 240, 150), EmberGlow = new(255, 160, 70), FoilTone = Rgba.Hex("#f4f8ff"), FoilShade = Rgba.Hex("#8f86d0");

    // Lightning on its way from one to another: from where to where, since when, and a number of its own, so that no two are bent alike. And a lunge, from where and how far.
    readonly List<(double X0, double Y0, double X1, double Y1, double At, int Own)> arcs = [];
    readonly List<(double X, double Y, double DX, double DY, double At)> lunges = [];
    const double ArcLasts = 0.17, LungeLasts = 0.22;

    // Small bones on their way off a club, and pieces of a vase: from where, how fast along the ground and up, since when and for how long, and what. One that goes back flies the same way from its end to its beginning.
    readonly List<(double X, double Y, double VX, double VY, double VH, double At, double Lasts, PixelCanvas Of, bool Back)> bits = [];
    const double BitsFall = 420, BitsFrom = 9;

    // So many of them from a place to all sides.
    void Scatters(double x, double y, PixelCanvas[] of, int many, double slow, double fast, double low, double high, double lasts, double now, bool back = false)
    {
        for (int k = 0; k < many; k++)
        {
            double turn = 2 * Math.PI * (k + fishChance.Between(-0.3, 0.3)) / many, goes = fishChance.Between(slow, fast);
            bits.Add((x, y, Math.Cos(turn) * goes, Math.Sin(turn) * goes * 0.7, fishChance.Between(low, high), now, lasts, of[k % of.Length], back));
        }
    }

    // Who lies on their back, since when and for how long.
    readonly Dictionary<int, (double At, double Lasts)> floored = [];

    void AttachRares(GameSession session)
    {
        session.Fighting.Floored += (mob, lasts) =>
        {
            if (floored.Count > 24) floored.Clear();
            floored[mob.Id] = (session.Clock, lasts);
            Temple.Dust.Burst(mob.Body.X, mob.Body.Y + mob.Body.HalfH, 8, 52, 30, 0.4, DustTones, 2, 4);
        };
        session.Spoils.Left += (_, x, y) =>
        {
            bursts.Add((x, y - 4, session.Clock, 3.2, 0.7, RareGold[1]));
            for (int k = 0; k < 20; k++) Sparkle(x, y + 2, 16, 10, RareGold, 1.1);
        };
        session.Flight.Arced += (x0, y0, x1, y1) =>
        {
            arcs.Add((x0, y0, x1, y1, session.Clock, fishChance.Below(1000)));
            Temple.Dust.Burst(x1, y1 - 7, 9, 90, 60, 0.26, ArcTones, 1, 2, shines: true);
        };
        session.Flight.Met += (shot, _) =>
        {
            Rgba[]? of = shot.Kind.Name switch { "icicle" => ColdTones, "ice-hatchet" => ColdTones, "petal-knife" => PetalBits, "bone-bolt" => BoneBits, "raven-dart" => RavenBits, _ => null };
            if (of != null) Temple.Dust.Burst(shot.X, shot.Y - 8, shot.Kind.Many > 1 ? 4 : 8, 54, 44, 0.34, of, 1, 2);
        };
        session.Flight.CameDown += splash =>
        {
            switch (splash.Kind.Name)
            {
                case "brew-frost": Coldly(splash.X, splash.Y, 30, 92, session.Clock); break;
                case "brew-bang":
                    bursts.Add((splash.X, splash.Y - 4, session.Clock, 5, 0.34, BangBits[0]));
                    Temple.Dust.Burst(splash.X, splash.Y, 26, 150, 110, 0.5, BangBits, 2, 4);
                    Temple.Dust.Puff(splash.X, splash.Y, 22, CannonSmoke, 0.4);
                    break;
                case "brew-glue": Temple.Dust.Burst(splash.X, splash.Y, 24, 84, 78, 0.7, GlueBits, 2, 3); break;
                case "brew-spores": Temple.Dust.Burst(splash.X, splash.Y, 20, 70, 50, 0.7, VenomTones, 1, 3); break;
            }
        };
        session.Trinkets.Told += (what, x, y) =>
        {
            switch (what)
            {
                case TrinketMoment.VaseBreaks:
                    vaseAt = session.Clock;
                    Scatters(x, y + 6, art.Rares.Shards, 9, 34, 78, 60, 120, 1.3, session.Clock + 0.09);
                    Temple.Dust.Burst(x, y - 4, 9, 90, 80, 0.5, VaseBits, 1, 5);
                    break;
                case TrinketMoment.VaseWhole:
                    Scatters(x, y + 6, art.Rares.Shards, 7, 34, 60, 60, 100, 0.42, session.Clock, back: true);
                    for (int k = 0; k < 6; k++) Sparkle(x, y + 8, 12, 14, VaseBits, 0.8);
                    break;
                case TrinketMoment.Rimes: Coldly(x, y + 4, 40, 128, session.Clock); break;
                case TrinketMoment.HopsAside: Temple.Dust.Burst(x, y + 9, 7, 34, 26, 0.35, PaleDust, 1, 1); break;
                case TrinketMoment.StatueRings: Temple.Dust.Burst(x, y - 8, 8, 70, 60, 0.4, StoneBits_, 1, 4); break;
                case TrinketMoment.JarShuts or TrinketMoment.JarOpens: Temple.Dust.Burst(x, y + 9, 9, 42, 30, 0.4, PaleDust, 2, 1); break;
                case TrinketMoment.SackHolds: for (int k = 0; k < 4; k++) Sparkle(x, y + 2, 6, 6, RareGold, 0.6); break;
                case TrinketMoment.EmberBurns: Temple.Dust.Burst(x, y - 6, 7, 64, 52, 0.35, FlameBits, 1, 3, shines: true); break;
            }
        };
        session.Feats.Told += (moment, x, y, dx, dy, _) =>
        {
            if (moment == FeatMoment.Lunges)
            {
                lunges.Add((x, y, dx, dy, session.Clock));
                Temple.Dust.Burst(x, y + 9, 7, 40, 24, 0.35, PaleDust, 1, 1);
            }
            else if (moment == FeatMoment.Rattles)
            {
                Scatters(x, y - 2, art.Rares.Bones, 6, 46, 84, 56, 104, 0.5, session.Clock);
                Temple.Dust.Burst(x, y - 3, 6, 62, 74, 0.4, BoneBits, 1, 9);
            }
        };
        session.Kit.Told += (moment, x, y, more) =>
        {
            switch (moment)
            {
                case KitMoment.HatchetSticks: Temple.Dust.Burst(x, y - 8, 6, 50, 40, 0.3, ColdTones, 1, 2); break;
                case KitMoment.HatchetBursts: Coldly(x, y, 34, 112, session.Clock); break;
                case KitMoment.PickBursts:
                    blasts.Add((x, y, session.Clock, 1));
                    (gulpShakes, gulpShakesBy) = (session.Clock, 2.2);
                    Temple.Dust.Puff(x, y, 24, PaleDust, 0.4);
                    Temple.Dust.Burst(x, y, 16 + 2 * more, 120, 120, 0.8, BlastChips, 2, 6);
                    Temple.Dust.Burst(x, y - 4, 16, 130, 90, 0.4, FlameBits, 2, 4, shines: true);
                    bursts.Add((x, y - 6, session.Clock, 7, 0.34, BlastFire));
                    break;
            }
        };
    }

    // Cold goes out from a place: splinters all ways along the ground, and a pale light.
    void Coldly(double x, double y, int many, double fast, double now)
    {
        bursts.Add((x, y - 4, now, 4.6, 0.36, ColdTones[2]));
        for (int k = 0; k < many; k++)
        {
            double turn = 2 * Math.PI * k / many, goes = fast * fishChance.Between(0.7, 1.1);
            Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = fishChance.Between(1.0, 5.0), VX = Math.Cos(turn) * goes, VY = Math.Sin(turn) * goes * 0.8, VH = fishChance.Between(10.0, 46.0), Weight = 120, Lasts = fishChance.Between(0.3, 0.5), Colour = ColdTones[fishChance.Below(4)], Size = 1 + fishChance.Below(2), Shines = true });
        }
    }

    // One of them in the air; it says whether this was one.
    bool AddRareShot(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), clock = session.Clock + (between - 1) * GameSession.Tick, high = 9, turn = 0;
        PixelCanvas look;
        int wide = 6;
        PixelCanvas Along(PixelCanvas[] both)
        {
            (int way, double off) = Tilt(shot.DirX, shot.DirY);
            turn = off;
            return both[way == 0 ? 0 : 1];
        }
        switch (shot.Kind.Name)
        {
            case "raven-dart": look = Along(art.Rares.Dart); break;
            case "icicle": look = Along(art.Rares.Icicle); break;
            case "eel-spear":
                (look, wide) = (Along(art.Rares.Spear), 11);
                // Sparks run off its point.
                if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + shot.DirX * 9, Y = y + shot.DirY * 9, H = 9, VX = fishChance.Between(-40.0, 40.0), VY = fishChance.Between(-30.0, 30.0), VH = fishChance.Between(-10.0, 40.0), Lasts = 0.14, Colour = ArcTones[fishChance.Below(3)], Size = 1, Shines = true });
                break;
            case "weavers-needle":
                (look, wide) = (Along(art.Rares.Needle), 8);
                // Its thread goes after it.
                for (int k = 0; k < 16; k++) Temple.Lights.Add(new TempleView.Point(x - shot.DirX * (9 + 1.5 * k) - shot.DirY * 1.6 * Math.Sin(k * 0.8 - clock * 30), y - 9 - shot.DirY * (9 + 1.5 * k) + shot.DirX * 1.6 * Math.Sin(k * 0.8 - clock * 30), LashTones[1], 0.9 - 0.05 * k, 1));
                break;
            case "bone-bolt": (look, wide) = (Along(art.Rares.Bolt), 8); break;
            case "ice-hatchet": (look, wide) = (art.Rares.Hatchet[(int)(clock * 22) & 7], 9); break;
            case "petal-knife":
                look = art.Rares.Petals[(shot.Id & 1) * 8 + ((int)(clock * 13 + shot.Id * 3) & 7)];
                high = 10 + 2 * Math.Sin(clock * 11 + shot.Id);
                wide = 4;
                break;
            case "small-anchor": AddAnchor(shot, x, y, clock); return true;
            case var name when name.StartsWith("brew-", StringComparison.Ordinal):
                look = art.Rares.Flasks[Math.Max(0, Array.IndexOf(brews, name))][(int)(clock * 20) & 7];
                high = 8 + shot.HighAt((between - 1) * GameSession.Tick);
                break;
            default: return false;
        }
        Movers.Add(new Mover { Picture = look, OriginX = look.Width / 2, OriginY = look.Height / 2, X = x, Y = y, H = high, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = wide });
        return true;
    }

    static readonly string[] brews = Shots.Named("brew")!.OneOf;

    // An anchor on its chain: its ring is always to whoever threw it. The chain hangs between the two, a link of two pixels and a gap.
    void AddAnchor(Shot shot, double x, double y, double clock)
    {
        double ax = x - PlayerX, ay = y - PlayerY, far = Math.Sqrt(ax * ax + ay * ay);
        int way = (int)Math.Round((far < 2 ? Math.Atan2(shot.DirY, shot.DirX) : Math.Atan2(ay, ax)) * ToolArt.Ways / Math.Tau);
        PixelCanvas look = art.Rares.Anchor[((way % ToolArt.Ways) + ToolArt.Ways) % ToolArt.Ways];
        Movers.Add(new Mover { Picture = look, OriginX = look.Width / 2, OriginY = look.Height / 2, X = x, Y = y, H = 7, Order = 5, Id = shot.Id, ShadowWidth = 13 });
        if (far < 12) return;
        double fromX = PlayerX + ax / far * 6, fromY = PlayerY - 7, toX = x - ax / far * 8, toY = y - 7 - ay / far * 8, slack = Math.Max(0, 8 - far * 0.06) * (shot.Bounced > 0 ? 0.3 : 1);
        int many = (int)Math.Min(far, 220);
        for (int n = 0; n < many; n++)
        {
            if (n % 4 == 3) continue;
            double u = (n + 0.5) / many;
            Temple.Lights.Add(new TempleView.Point(fromX + (toX - fromX) * u, fromY + (toY - fromY) * u + slack * 4 * u * (1 - u) + 0.6 * Math.Sin(u * 11 - clock * 26) * (1 - u), LinkTones[n % 4], 1, 1, true));
        }
    }

    // Once a frame, for what goes on by itself.
    double vaseAt = double.NegativeInfinity;

    void AddRares(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        Player player = session.Player;
        for (int k = arcs.Count - 1; k >= 0; k--)
        {
            (double x0, double y0, double x1, double y1, double at, int own) = arcs[k];
            double gone = (clock - at) / ArcLasts;
            if (gone is > 1 or < -1)
            {
                arcs.RemoveAt(k);
                continue;
            }
            Jagged(x0, y0 - 8, x1, y1 - 8, own + (int)(Math.Max(0, gone) * 3) * 37, 1 - 0.8 * Math.Max(0, gone));
            Shines_((x0 + x1) / 2, (y0 + y1) / 2, 4.5, ArcLight, 0.9 * (1 - Math.Max(0, gone)));
        }
        for (int k = lunges.Count - 1; k >= 0; k--)
        {
            (double x, double y, double dx, double dy, double at) = lunges[k];
            double gone = (clock - at) / LungeLasts, far = Math.Sqrt(dx * dx + dy * dy);
            if (gone is > 1 or < -1 || far < 10)
            {
                lunges.RemoveAt(k);
                continue;
            }
            // The line of the blade, from where they stood to close behind them, and it closes up from where it began.
            double ends = far - 7;
            for (double on = Math.Max(0, gone) * ends; on < ends; on++)
            {
                double u = on / ends, px = x + dx / far * on, py = y - 9 + dy / far * on;
                Temple.Lights.Add(new TempleView.Point(px, py, u > 0.55 ? FoilTone : FoilShade, (0.25 + 0.75 * u) * (1 - 0.6 * Math.Max(0, gone)), 1));
                if (u > 0.3) Temple.Lights.Add(new TempleView.Point(px - dy / far, py + dx / far, FoilShade, 0.5 * u * (1 - Math.Max(0, gone)), 1));
            }
        }
        for (int k = bits.Count - 1; k >= 0; k--)
        {
            (double x, double y, double vx, double vy, double vh, double at, double lasts, PixelCanvas of, bool back) = bits[k];
            double gone = clock - at;
            if (gone > lasts || gone < -1)
            {
                bits.RemoveAt(k);
                continue;
            }
            if (gone < 0) continue;
            // (Where it comes down it lies, and goes out. One that goes back picks itself up from there.)
            double on = back ? lasts - gone : gone, lands = (vh + Math.Sqrt(vh * vh + 2 * BitsFall * BitsFrom)) / BitsFall, flies = Math.Min(on, lands);
            (double px, double py) = back ? (PlayerX, PlayerY + 6) : (x, y);
            Movers.Add(new Mover
            {
                Picture = of, OriginX = of.Width / 2, OriginY = of.Height / 2, X = px + vx * flies, Y = py + vy * flies, H = Math.Max(1, BitsFrom + vh * flies - BitsFall * flies * flies / 2), Turn = (vx > 0 ? 11 : -11) * flies,
                Clear = (float)(back ? 0 : Math.Clamp((gone - lasts + 0.25) / 0.25, 0, 0.95)), Order = 5, Id = 7_920_000 + k, ShadowWidth = flies < lands ? 3 : 0,
            });
        }
        // The vase itself is seen for a blink before it is in pieces.
        if (clock - vaseAt is >= 0 and < 0.1)
            Movers.Add(new Mover { Picture = art.Rares.Vase, Glow = art.Rares.Vase, Dims = 0.4, OriginX = 8, OriginY = 15, X = PlayerX, Y = PlayerY + 8, H = 2, Depth = PlayerY + player.Body.HalfH + 0.5, Order = 5, Id = 7_919_999 });
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (mob.VenomedFor <= 0 && !mob.Iced || !mob.Alive || OffScreen(mob.Body.X, mob.Body.Y)) continue;
            double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between);
            if (mob.VenomedFor > 0 && fishChance.Below(5) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-6.0, 6.0), Y = y + mob.Body.HalfH, H = fishChance.Between(4.0, 16.0), VH = 14, Lasts = 0.5, Colour = VenomTones[fishChance.Below(3)], Size = 1 + fishChance.Below(2) });
            if (!mob.Iced || mob.Leafy <= 0) continue;
            PixelCanvas sticks = art.Rares.Hatchet[7];
            Movers.Add(new Mover { Picture = sticks, OriginX = sticks.Width / 2, OriginY = sticks.Height / 2, X = x + 3, Y = y + mob.Body.HalfH, H = 11, Depth = y + mob.Body.HalfH + 0.3, Order = 3, Id = 7_900_000 + mob.Id });
        }
        if (!player.Alive) return;
        if (player.Bag.Has(Trick.Embers)) AddEmbers(session, clock, between);
        if (player.Misty && fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = PlayerX + fishChance.Between(-8.0, 8.0), Y = PlayerY + 10, H = fishChance.Between(2.0, 20.0), VX = fishChance.Between(-12.0, 12.0), VH = 8, Lasts = 0.6, Colour = FogBits[fishChance.Below(3)], Size = 1 + fishChance.Below(3) });
    }

    // Three embers round them, each where the rules have it, a little up from the ground.
    void AddEmbers(GameSession session, double clock, double between)
    {
        for (int k = 0; k < Trinkets.Embers; k++)
        {
            (double ex, double ey) = session.Trinkets.EmberAt(k, (between - 1) * GameSession.Tick);
            // (Round where they are seen to be, and not where the last tick had them.)
            double x = ex - session.Player.Body.X + PlayerX, y = ey - session.Player.Body.Y + PlayerY + 4;
            PixelCanvas look = art.Rares.Ember[((int)(clock * 11) + k) % art.Rares.Ember.Length];
            Movers.Add(new Mover { Picture = look, Glow = look, OriginX = 2, OriginY = 5, X = x, Y = y, H = 7 + 1.5 * Math.Sin(clock * 5 + 2 * k), Order = 4, Id = 7_910_000 + k, ShadowWidth = 4 });
            Shines_(x, y, 2.1, EmberGlow, 0.55);
            if (fishChance.Below(7) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = 9, VX = fishChance.Between(-8.0, 8.0), VH = 20, Lasts = 0.45, Colour = FlameBits[fishChance.Below(FlameBits.Length)], Size = 1, Shines = true });
        }
    }

    // A line of light from one place to another that is never straight: bent at every fifth of its way, a pixel broad with a brighter heart.
    void Jagged(double x0, double y0, double x1, double y1, int own, double strength)
    {
        const int Bends = 6;
        double dx = x1 - x0, dy = y1 - y0, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), px = x0, py = y0;
        for (int k = 1; k <= Bends; k++)
        {
            double u = (double)k / Bends, off = k == Bends ? 0 : (Hash.Hash2(own, k, 0x2841) - 0.5) * Math.Min(13, far * 0.28), tx = x0 + dx * u - dy / far * off, ty = y0 + dy * u + dx / far * off;
            int many = (int)Math.Ceiling(Math.Max(Math.Abs(tx - px), Math.Abs(ty - py)));
            for (int n = 0; n < many; n++)
            {
                double v = (double)n / many, x = px + (tx - px) * v, y = py + (ty - py) * v;
                Temple.Lights.Add(new TempleView.Point(x, y, ArcTones[0], strength));
                Temple.Lights.Add(Math.Abs(dx) > Math.Abs(dy) ? new TempleView.Point(x, y + 1, ArcTones[2], 0.6 * strength) : new TempleView.Point(x + 1, y, ArcTones[2], 0.6 * strength));
            }
            (px, py) = (tx, ty);
        }
    }

    // Whoever plays, in a jar: shut, but for a look out now and then; and on two boots as it goes.
    void AddJar(GameSession session, int step)
    {
        double clock = session.Clock;
        FoePose pose = step >= 0 ? FoePose.Walk0 + step : clock % 3.1 < 1.5 ? FoePose.Stand : FoePose.Hides;
        Picture jar = art.FoeCalled("big-jar").Of(session.Player.Heading, pose);
        double y = PlayerY + session.Player.Body.HalfH;
        int wades = Wades(PlayerX, y);
        Movers.Add(new Mover { Picture = Struck(jar.Colour, null, session.Player.FlashFor).Colour, OriginX = jar.OriginX, OriginY = jar.OriginY, X = PlayerX, Y = y + wades / 2, Sunk = wades, Order = WorldRenderer.PlayerOrder, ShadowWidth = wades > 0 ? 0 : 15 });
    }
}
