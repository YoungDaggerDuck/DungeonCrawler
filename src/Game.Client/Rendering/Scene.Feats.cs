// What the swords do that there is only one of, as a frame shows it (decision 0238; the owner, 30 December 2026: "Think terraria! And more more cool effects!"; Scene.cs is the hub; Game.Sim's Feats says what happens). Here: what goes on by itself over the ground, teeth of rock, a wave of fire, stars that fall, a long step and the petals
// after it, a cart on rails of light, and the old whale. Scene.Feats.Shots.cs has what flies from them and what their blades let fall as they are swung. All of it is by the game's clock and what the session holds; nothing here decides anything.

using System.Numerics;
using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba EmberLight_ = new(255, 150, 66), FallenLight = new(255, 232, 160), GhostLight = new(150, 226, 255), OldWhaleLight = new(120, 188, 255), WardenLight = new(255, 220, 130), StoneSign = new(140, 246, 206), PetalLight = new(255, 190, 214);
    static readonly Rgba[] RockDust = [Rgba.Hex("#c4bfcf"), Rgba.Hex("#9a95ab"), Rgba.Hex("#75708a"), Rgba.Hex("#82be46"), Rgba.Hex("#528a36")], FireDust = [Rgba.Hex("#fffde4"), Rgba.Hex("#ffeb8c"), Rgba.Hex("#ffc64c"), Rgba.Hex("#fb8f32"), Rgba.Hex("#e05632")],
        StarDust = [Rgba.Hex("#ffffff"), Rgba.Hex("#fff8cc"), Rgba.Hex("#ffe08a"), Rgba.Hex("#c0a8ff"), Rgba.Hex("#9ac8ff")], RosePetals = [Rgba.Hex("#fff6fa"), Rgba.Hex("#ffcada"), Rgba.Hex("#f694b2"), Rgba.Hex("#d6628a"), Rgba.Hex("#984470")],
        CartSparks = [Rgba.Hex("#fffde0"), Rgba.Hex("#ffe06c"), Rgba.Hex("#f29c36")], GhostDust = [Rgba.Hex("#ffffff"), Rgba.Hex("#c8f4ff"), Rgba.Hex("#8fdcf4")], SeaDust = [Rgba.Hex("#ffffff"), Rgba.Hex("#dff8ff"), Rgba.Hex("#9ad8f2"), Rgba.Hex("#5aa8dc")];

    // A light that flares and is gone, a line that is drawn and is gone, and somebody's likeness left standing where they went through.
    readonly record struct Flare(double X, double Y, double At, double Lasts, double Reach, Rgba Tone);
    readonly record struct Slash(double X0, double Y0, double X1, double Y1, double At, double Lasts, double Thick, Rgba Tone);
    readonly record struct Left_(PixelCanvas Picture, double X, double Y, double Foot, double At);

    readonly List<Flare> flares = [];
    readonly List<Slash> slashes = [];
    readonly List<Left_> likenesses = [];
    readonly List<(double X, double Y, double At, int Look)> wetSpots = [];
    readonly List<(double X, double Y, double At, Feat Feat, int Look)> impacts = [];

    // For how long it is seen that a blade has met somebody.
    const double ImpactLasts = 0.09;

    // What has come down, a star (0) or a cart (1), where and when; and for how long the ring and the flash of it are seen.
    readonly List<(double X, double Y, double At, int Look)> landings = [];
    const double LandsFor = 0.30;
    static readonly Rgba Rose = Rgba.Hex("#ffc6dc");

    // The old whale, made as her sword is first chosen; and which long step has had its cut drawn.
    StarWhale? oldWhale;
    int cutOf = -1;

    void AttachFeats(GameSession session)
    {
        session.Feats.Told += (moment, x, y, dx, dy, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case FeatMoment.Met:
                    impacts.Add((x + fishChance.Between(-3.0, 3.0), y + fishChance.Between(-2.0, 2.0), now, (Feat)number, fishChance.Below(RelicPictures.ImpactLooks)));
                    break;
                case FeatMoment.Fang:
                    dust.Burst(x, y, 3, 40, 80, 0.45, RockDust, 2, 3);
                    if (number == 1) Shaking(1.6, 0.16);
                    break;
                case FeatMoment.Burns:
                    flares.Add(new Flare(x, y, now, 0.3, 5, EmberLight_));
                    break;
                case FeatMoment.StarLands:
                    dust.Burst(x, y, 9, 74, 96, 0.5, StarDust, 1, 3, shines: true);
                    flares.Add(new Flare(x, y, now, 0.35, 4.6, FallenLight));
                    landings.Add((x, y, now, 0));
                    break;
                case FeatMoment.Steps: flares.Add(new Flare(x, y, now, 0.3, 4, PetalLight)); break;
                case FeatMoment.PetalsCut: Cuts(x, y, dx, dy, now); break;
                case FeatMoment.Stung: dust.Burst(x, y - 8, 5, 34, 50, 0.4, HoneyDrops, 1, 3); break;
                case FeatMoment.Bursts:
                    dust.Burst(x, y - 6, 4, 60, 80, 0.4, GeodeDust, 1, 3, shines: true);
                    flares.Add(new Flare(x, y, now, 0.25, 3.4, GeodePink));
                    break;
                case FeatMoment.CartGoes: flares.Add(new Flare(x, y, now, 0.4, 4.5, GhostLight)); break;
                case FeatMoment.CartCrashes:
                    dust.Burst(x, y - 5, 8, 80, 100, 0.5, CartSparks, 1, 3, shines: true);
                    dust.Burst(x, y - 5, 9, 52, 74, 0.6, GhostDust, 2, 4, shines: true);
                    landings.Add((x, y - 2, now, 1));
                    flares.Add(new Flare(x, y, now, 0.3, 4.4, WardenLight));
                    if (number > 0) Shaking(1.8, 0.2);
                    break;
                case FeatMoment.WhaleRises:
                    dust.Burst(x, y, 8, 46, 120, 0.7, SeaDust, 1, 4, shines: true);
                    wetSpots.Add((x, y, now, 0));
                    break;
                case FeatMoment.WhaleLands:
                    dust.Burst(x, y, 14, 80, 130, 0.75, SeaDust, 2, 6, shines: true);
                    flares.Add(new Flare(x, y, now, 0.4, 5.5, OldWhaleLight));
                    wetSpots.Add((x, y, now, 0));
                    Shaking(2.2, 0.25);
                    break;
                case FeatMoment.Coin: Sparkle(x, y - 6, 8, 12, CoinLights, 0.8); break;
                case FeatMoment.ShotHits or FeatMoment.ShotEnds: BladeShotEnds(Shots.All[number], x, y, dx, dy, moment == FeatMoment.ShotHits, now); break;
            }
        };
    }

    void AddFeats(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        IReadOnlyList<FeatAt> all = session.Feats.All;
        for (int k = 0; k < all.Count; k++)
        {
            FeatAt f = all[k];
            double since = f.Since + (between - 1) * GameSession.Tick;
            switch (f.Of.Feat)
            {
                case Feat.Fangs: AddFangs(f, since); break;
                case Feat.Fire: AddFireWave(f, since, clock); break;
                case Feat.Stars: AddFallingStar(f, since, clock); break;
                case Feat.Petals: AddPetalStep(session, f, since, clock); break;
                case Feat.Cart: AddGhostCart(f, since, clock); break;
                case Feat.Whale: AddOldWhale(f, since, clock); break;
            }
        }
        AddHeldRelic(session, clock);
        AddStung(session, clock);
        for (int k = flares.Count - 1; k >= 0; k--)
        {
            Flare f = flares[k];
            double u = (clock - f.At) / f.Lasts;
            if (u >= 1 || u < -0.5) { flares.RemoveAt(k); continue; }
            Lights.Add(new MovingLight { X = f.X, Y = f.Y, Reach = f.Reach * (0.75 + 0.25 * Math.Clamp(u * 4, 0, 1)), Colour = f.Tone, Strength = 1.1 * (1 - Math.Max(0, u)) });
        }
        for (int k = slashes.Count - 1; k >= 0; k--)
        {
            Slash s = slashes[k];
            double u = (clock - s.At) / s.Lasts;
            if (u >= 1 || u < -3) { slashes.RemoveAt(k); continue; }
            if (u >= 0) Draws(s, u);
        }
        for (int k = likenesses.Count - 1; k >= 0; k--)
        {
            Left_ l = likenesses[k];
            double u = (clock - l.At) / 0.34;
            if (u >= 1 || u < -0.5) { likenesses.RemoveAt(k); continue; }
            // Rose, and seen through: laid over what is there, fainter and fainter.
            Temple.Soft.Add(new TempleView.Laid(art.Tinted(l.Picture, Rose, u < 0.35 ? 0.74 : 0.94), l.X, l.Y, 0.72 * (1 - u), 1));
        }
        for (int k = impacts.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at, Feat feat, int look) = impacts[k];
            double u = (clock - at) / ImpactLasts;
            if (u >= 1 || u < -1) { impacts.RemoveAt(k); continue; }
            PixelCanvas seen = art.Relics.Impact(feat, look, Math.Clamp((int)(u * RelicPictures.ImpactMoments), 0, RelicPictures.ImpactMoments - 1));
            Movers.Add(new Mover { Picture = seen, Glow = seen, OriginX = seen.Width / 2, OriginY = seen.Height / 2, X = x, Y = y + 10, H = 17, Depth = y + 26, Order = 5, Id = 7_770_000 + k });
        }
        for (int k = landings.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at, int look) = landings[k];
            double u = (clock - at) / LandsFor;
            if (u >= 1 || u < -1) { landings.RemoveAt(k); continue; }
            if (u < 0) continue;
            (Rgba bright, Rgba soft) = look == 0 ? (StarDust[1], StarDust[2]) : (GhostDust[0], GhostDust[2]);
            Temple.InAir.Add(new TempleView.Laid(art.Relics.Ring(Math.Min(RelicPictures.Rings - 1, (int)(u * RelicPictures.Rings)), bright, soft), x, y + 1, 0.9));
            if (u < 0.55) Temple.InAir.Add(new TempleView.Laid(art.Relics.Flash(Math.Min(RelicPictures.Flashes - 1, (int)(u / 0.55 * RelicPictures.Flashes)), bright, soft), x, y - 7));
        }
        for (int k = wetSpots.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at, int look) = wetSpots[k];
            double t = clock - at, lasts = look == 0 ? 0.85 : 0.9;
            if (t >= lasts || t < -0.5) { wetSpots.RemoveAt(k); continue; }
            if (look == 0) Temple.OnGround.Add(new TempleView.Laid(art.Relics.Splashed(Math.Clamp((int)(t / lasts * RelicPictures.Splashes), 0, RelicPictures.Splashes - 1)), x, y));
            else AddSplat(x, y, t / lasts);
        }
    }

    // ---- teeth of rock ----

    void AddFangs(FeatAt f, double since)
    {
        const double Rises = 0.055, Stands = 0.40, Sinks = 0.22;
        for (int k = 0; k < f.Steps; k++)
        {
            double t = since - k * Feats.FangsApart / f.Of.Fast;
            if (t < 0 || t > Rises + Stands + Sinks) continue;
            (double x, double y) = f.At((Feats.FangsFrom + k * Feats.FangsApart) * World.TS);
            Picture tooth = art.Relics.Fangs[(k * 3 + f.Id) & 3];
            // It comes up out of the ground and goes back into it: what is under it yet is left out (Mover.Sunk).
            double up = t < Rises ? Math.Pow(t / Rises, 0.6) : t < Rises + Stands ? 1 : 1 - Math.Pow((t - Rises - Stands) / Sinks, 1.6);
            int hidden = (int)Math.Round((1 - up) * (tooth.Colour.Height - 2));
            if (hidden >= tooth.Colour.Height - 2) continue;
            Movers.Add(new Mover { Picture = tooth.Colour, Glow = tooth.Glow, OriginX = tooth.OriginX, OriginY = tooth.OriginY, X = x, Y = y + 4, H = -hidden, Sunk = hidden, Order = 5, Id = 7_710_000 + f.Id * 16 + k, ShadowWidth = hidden == 0 ? 15 : 0 });
            if (k % 2 == 0) Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.4, Colour = StoneSign, Strength = 0.5 * up });
        }
    }

    // ---- a wave of fire ----

    void AddFireWave(FeatAt f, double since, double clock)
    {
        // Where it has got to, and, once it is over, how much of it is yet to burn down.
        double far = f.Over ? f.Since * f.Of.Fast * World.TS : Math.Min(f.Far, since * f.Of.Fast * World.TS), left = f.Over ? Math.Clamp(f.Far / Feats.Lingers, 0, 1) : 1;
        if (f.Over) far = Math.Min(far, f.Of.Far * World.TS);
        double nx = -f.DirY, ny = f.DirX;
        for (int row = 0; row < 3; row++)
        {
            double at = far - row * 11;
            if (at < 4) continue;
            int half = 2;
            for (int k = -half; k <= half; k++)
            {
                double aside = k * 7.6 + 2.5 * Math.Sin(k * 2.7 + row * 1.9), bent = at - k * k * 1.7;
                if (bent < 0) continue;
                (double x, double y) = f.At(bent);
                (x, y) = (x + nx * aside, y + ny * aside * 0.86);
                int size = 2 - row - (Math.Abs(k) > 1 ? 1 : 0) - (left < 0.66 ? 1 : 0) - (left < 0.33 ? 1 : 0);
                if (size < 0) continue;
                PixelCanvas flame = art.Relics.Flame(size, (int)(clock * 15 + k * 3 + row * 5 + 800) % RelicPictures.Flames);
                Movers.Add(new Mover { Picture = flame, Glow = flame, OriginX = flame.Width / 2, OriginY = flame.Height, X = x, Y = y + 4, Order = 5, Id = 7_720_000 + f.Id * 64 + row * 7 + k + half });
            }
        }
        (double lx, double ly) = f.At(Math.Max(0, far - 8));
        Temple.InAir.Add(new TempleView.Laid(art.Relics.Glow(30, FireDust[2]), lx, ly + 2, (0.50 + 0.06 * Math.Sin(clock * 17)) * left));
        for (int k = 1; k <= 3; k++)
        {
            double at = far - 14 - 15 * k;
            if (at > 6) Temple.InAir.Add(new TempleView.Laid(art.Relics.Glow(13, FireDust[2]), f.At(at).X, f.At(at).Y + 3, 0.34 * left * (1 - k / 4.0)));
        }
        Lights.Add(new MovingLight { X = lx, Y = ly, Reach = 4.6, Colour = EmberLight_, Strength = (0.8 + 0.06 * Math.Sin(clock * 21)) * left });
        if (!f.Over && fishChance.Below(8) == 0) Temple.Dust.Burst(lx + nx * fishChance.Between(-20.0, 20.0), ly + ny * fishChance.Between(-16.0, 16.0), 2, 24, 110, 0.7, FireDust, 1, 3, shines: true);
    }

    // ---- a star that falls ----

    void AddFallingStar(FeatAt f, double since, double clock)
    {
        if (f.Over || since < 0) return;
        double u = Math.Clamp(since / Feats.StarFalls, 0, 1);
        (double X, double Y, double H) At(double v) => (f.X - 74 * (1 - v), f.Y, 168 * (1 - v * v * 0.35 - v * 0.65));
        (double x, double y, double h) = At(u);
        // The tail it draws after it: white and broad behind it, then gold, then violet, thinner and fainter to nothing.
        (double fromX, double fromY, double fromH) = At(Math.Max(0, u - 0.34));
        double alongX = x - fromX, alongY = y - h - (fromY - fromH);
        int many = (int)Math.Max(Math.Abs(alongX), Math.Abs(alongY));
        for (int k = 0; k < many; k++)
        {
            double v = k / (double)many, px = fromX + alongX * v, py = fromY - fromH - 5 + alongY * v, broad = 2.6 * v * v;
            Rgba tone = v > 0.80 ? StarDust[0] : v > 0.55 ? StarDust[1] : v > 0.28 ? StarDust[2] : StarDust[3];
            Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py), tone, 0.85 * v, 1));
            for (int side = 1; side <= (int)Math.Round(broad); side++)
            {
                Temple.Lights.Add(new TempleView.Point(Math.Round(px) + side, Math.Round(py), tone, 0.85 * v * (1 - side / (broad + 1)), 1));
                Temple.Lights.Add(new TempleView.Point(Math.Round(px) - side, Math.Round(py), tone, 0.85 * v * (1 - side / (broad + 1)), 1));
            }
        }
        Temple.InAir.Add(new TempleView.Laid(art.Relics.Glow(13, StarDust[2]), x, y - h - 5, 0.75));
        Picture star = art.Relics.Stars[(int)(clock * 18) & 1];
        Movers.Add(new Mover { Picture = star.Colour, Glow = star.Glow, OriginX = star.Colour.Width / 2, OriginY = star.Colour.Height / 2, X = x, Y = y, H = h + 5, Depth = f.Y + 60, Order = 5, Id = 7_730_000 + f.Id });
        Lights.Add(new MovingLight { X = f.X, Y = f.Y, Reach = 1.2 + 2 * u, Colour = FallenLight, Strength = 0.2 + 0.4 * u });
        // Where it will be: a star of light on the ground, that draws together and grows bright.
        double ring = 17 * (1 - u) + 5;
        Temple.InAir.Add(new TempleView.Laid(art.Relics.Glow(16, StarDust[2]), f.X, f.Y, 0.15 + 0.35 * u));
        for (int k = 0; k < 40; k++)
        {
            double turn = k * Math.Tau / 40 + clock * 1.6, far = ring * (0.52 + 0.48 * Math.Pow(Math.Abs(Math.Cos((turn - clock * 1.6) * 2.5)), 1.6));
            (double sin, double cos) = Math.SinCos(turn);
            Temple.Lights.Add(new TempleView.Point(Math.Round(f.X + far * cos), Math.Round(f.Y + far * 0.72 * sin), StarDust[k % 4 == 0 ? 0 : 2], 0.35 + 0.5 * u, 1));
        }
        if (fishChance.Below(5) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = h, VX = fishChance.Between(-16.0, 6.0), VH = fishChance.Between(-10.0, 22.0), Lasts = 0.5, Colour = StarDust[fishChance.Below(StarDust.Length)], Size = 1 + fishChance.Below(2), Shines = true });
    }

    // ---- a long step, and petals ----

    void AddPetalStep(GameSession session, FeatAt f, double since, double clock)
    {
        if (f.Over) return;
        if (since < f.Of.Far / f.Of.Fast + 0.03)
        {
            // Their likeness, where they are just now; and petals that they leave behind.
            for (int k = 0; k < Movers.Count; k++)
                if (Movers[k] is { Order: WorldRenderer.PlayerOrder, Id: 0 } me)
                {
                    if (likenesses.Count == 0 || clock - likenesses[^1].At > 0.05 || clock < likenesses[^1].At) likenesses.Add(new Left_(me.Picture, me.X + me.Picture.Width / 2.0 - me.OriginX, me.Y - me.H - me.OriginY + me.Picture.Height / 2.0, me.Y, clock));
                    break;
                }
            if (fishChance.Below(2) == 0)
            {
                int tone = fishChance.Below(3);
                Temple.Dust.Leaf(PlayerX + fishChance.Between(-6.0, 6.0), PlayerY + fishChance.Between(-4.0, 6.0), fishChance.Between(3.0, 22.0), f.DirX * fishChance.Between(-6.0, 26.0) + fishChance.Between(-9.0, 9.0), f.DirY * fishChance.Between(-6.0, 20.0) + fishChance.Between(-6.0, 6.0),
                    fishChance.Between(-2.0, 12.0), fishChance.Between(0.6, 1.2), RosePetals[tone], RosePetals[tone + 1], 1 + fishChance.Below(2), 1);
            }
        }
        // The one long cut, as they go.
        if (f.Steps > 0 && since < 0.24 && slashes.Count < 40 && cutOf != f.Id)
        {
            cutOf = f.Id;
            (double x1, double y1) = f.At(f.Far + 20);
            slashes.Add(new Slash(f.X - f.DirX * 8, f.Y - f.DirY * 8 - 9, x1, y1 - 9, clock, 0.16, 2.4, StarDust[0]));
        }
        Lights.Add(new MovingLight { X = f.X + f.DirX * f.Far / 2, Y = f.Y + f.DirY * f.Far / 2, Reach = 3.4, Colour = PetalLight, Strength = 0.5 });
    }

    // The petals cut: short lines across the way somebody went, one after another, every way.
    void Cuts(double x, double y, double dx, double dy, double now)
    {
        double far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), way = Math.Atan2(dy, dx);
        const int Many = 3;
        for (int k = 0; k < Many; k++)
        {
            double at = (k + 0.5) / Many, turn = way + Math.PI / 2 + (k % 2 == 0 ? 0.55 : -0.62) + fishChance.Between(-0.3, 0.3), cx = x + dx * at, cy = y + dy * at - 9, half = fishChance.Between(13.0, 20.0);
            (double sin, double cos) = Math.SinCos(turn);
            slashes.Add(new Slash(cx - cos * half, cy - sin * half, cx + cos * half, cy + sin * half, now + k * 0.04, 0.14, 1.6, k % 3 == 0 ? RosePetals[1] : StarDust[0]));
            Temple.Dust.Leaves(cx, cy + 9, 9, 2, 40, 40, 0.6, RosePetals);
        }
        flares.Add(new Flare(x + dx / 2, y + dy / 2, now, 0.2, far / World.TS + 1, PetalLight));
    }

    // A line drawn from one end to the other, thick in its middle and thin at both ends, and gone from the end where it began.
    void Draws(in Slash s, double u)
    {
        double dx = s.X1 - s.X0, dy = s.Y1 - s.Y0, far = Math.Sqrt(dx * dx + dy * dy), from = Math.Max(0, u * 1.7 - 0.7), to = Math.Min(1, u * 2.6);
        int many = (int)far;
        for (int k = 0; k <= many; k++)
        {
            double v = k / (double)Math.Max(1, many);
            if (v < from || v > to) continue;
            double thick = s.Thick * Math.Sin(Math.PI * v);
            Temple.Lights.Add(new TempleView.Point(Math.Round(s.X0 + dx * v), Math.Round(s.Y0 + dy * v), s.Tone, 1 - 0.5 * u, thick > 1.5 ? 2 : 1));
            if (thick > 1.0) Temple.Lights.Add(new TempleView.Point(Math.Round(s.X0 + dx * v - dy / far * thick), Math.Round(s.Y0 + dy * v + dx / far * thick), s.Tone == BeeTrail[0] ? BeeTrail[1] : RosePetals[1], 0.7 * (1 - u), 1));
        }
    }

    // ---- a cart on rails there are not ----

    void AddGhostCart(FeatAt f, double since, double clock)
    {
        double far = f.Over ? f.Of.Far * World.TS : f.Far, at = f.Over ? double.PositiveInfinity : Math.Min(far, since * f.Of.Fast * World.TS), left = f.Over ? Math.Clamp(f.Far / Feats.Lingers, 0, 1) : 1, nx = -f.DirY, ny = f.DirX * 0.86;
        // (Over, how far it had come is in how long it ran.)
        double end = f.Over ? Math.Min(far, Math.Max(0, f.Since - (Feats.Lingers - f.Far)) * f.Of.Fast * World.TS) : far;
        for (double d = 0; d <= end; d += 1)
        {
            double ahead = d - at, much = (f.Over ? 0.7 * left : ahead > 0 ? Math.Clamp(1 - ahead / 70, 0, 1) : Math.Clamp(1 + ahead / 90, 0.15, 1)) * 0.9;
            if (much <= 0.02) continue;
            (double x, double y) = f.At(d);
            bool sleeper = (int)d % 8 == 0;
            for (int side = -1; side <= 1; side += 2) Temple.OnFloor.Add(new TempleView.Point(Math.Round(x + nx * 5 * side), Math.Round(y + ny * 5 * side + 4), GhostDust[ahead is > -26 and < 8 ? 0 : 1], much, 1));
            if (sleeper) for (int k = -7; k <= 7; k++) Temple.OnFloor.Add(new TempleView.Point(Math.Round(x + nx * k), Math.Round(y + ny * k + 4), GhostDust[2], 0.70 * much, 1));
        }
        if (f.Over) return;
        (double cx, double cy) = f.At(at);
        Picture cart = art.Cart(YawOf(f.DirX, f.DirY));
        PixelCanvas seen = art.Relics.Ghost(cart.Colour);
        double lift = ((int)(at / 9) & 1) == 0 ? 0 : 1;
        Movers.Add(new Mover { Picture = seen, Glow = seen, Clear = 0.22f, OriginX = cart.OriginX, OriginY = cart.OriginY, X = cx, Y = cy + 7, H = lift, Order = 5, Id = 7_740_000 + f.Id });
        // (It leaves a little of itself behind, twice, and lights the ground before it.)
        for (int k = 1; k <= 2; k++)
            if (at > 11 * k) Movers.Add(new Mover { Picture = seen, Glow = seen, Clear = 0.42f + 0.24f * k, OriginX = cart.OriginX, OriginY = cart.OriginY, X = f.At(at - 11 * k).X, Y = f.At(at - 11 * k).Y + 7 - 0.1 * k, H = lift, Order = 5, Id = 7_742_000 + f.Id * 4 + k });
        Temple.InAir.Add(new TempleView.Laid(art.Relics.Glow(22, CartSparks[1]), cx + f.DirX * 27, cy + f.DirY * 23 + 3, 0.55));
        Temple.InAir.Add(new TempleView.Laid(art.Relics.Glow(20, GhostDust[2]), cx, cy + 2, 0.40));
        Lights.Add(new MovingLight { X = cx + f.DirX * 12, Y = cy + f.DirY * 10, Reach = 5.2, Colour = WardenLight, Strength = 0.85, HaloRadius = 9, HaloHeight = 9 });
        Lights.Add(new MovingLight { X = cx, Y = cy, Reach = 3.6, Colour = GhostLight, Strength = 0.6 });
        // A lamp on the front of it.
        for (int k = 0; k < 3; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(cx + f.DirX * 13) - k, Math.Round(cy + f.DirY * 9 - 7) - k, CartSparks[k == 2 ? 2 : k], k == 0 ? 1 : 0.55, 1 + 2 * k));
        for (int side = -1; side <= 1; side += 2)
            if (fishChance.Below(4) == 0) Temple.Dust.Add(new Dust.Speck
            {
                X = cx + nx * 6 * side - f.DirX * 8, Y = cy + ny * 6 * side + 4, H = 1, VX = -f.DirX * fishChance.Between(30.0, 100.0) + nx * side * 18, VY = -f.DirY * fishChance.Between(24.0, 80.0) + ny * side * 14, VH = fishChance.Between(20.0, 80.0), Lasts = 0.34,
                Colour = CartSparks[fishChance.Below(3)], Size = 1, Weight = 300, Shines = true,
            });
    }

    // ---- the old whale ----

    void AddOldWhale(FeatAt f, double since, double clock)
    {
        if (f.Over || since < 0) return;
        double u = Math.Clamp(since / f.Of.Fast, 0, 1);
        StarWhale whale = oldWhale ??= new StarWhale(66, 1.25);
        // She goes along one great arc, her back bent as it is: up out of the ground, over, and down into it. (No deeper under it than hides her, or her picture would have to be as large as all of that.)
        Span<Vector3> spine = stackalloc Vector3[StarWhale.Joints];
        Span<float> roll = stackalloc float[StarWhale.Joints];
        double long_ = f.Far + 26, high = 44 + f.Far * 0.14, body = 64.0 / (long_ * 1.28), head = -0.12 + (1.24 + body) * (u * 0.90 + 0.05);
        for (int i = 0; i < StarWhale.Joints; i++)
        {
            double s = StarWhale.First + (StarWhale.Last - StarWhale.First) * i / (StarWhale.Joints - 1), v = head - s * body, along = v * long_ - 20;
            spine[i] = new Vector3((float)(f.DirX * along), (float)(f.DirY * along / StarWhale.Flat), (float)Math.Max(-20, high * 4 * v * (1 - v)));
            roll[i] = f.DirX >= 0 ? -0.5f : 0.5f;
        }
        whale.Paint(spine, roll, new StarWhale.Pose(clock * 0.8, 1.4, 0.4, 0.5 - u, 0.5, Stars: true));
        // What is under the ground yet is not seen. (Only a part of her picture is painted each time: the rest is what it was the last time.)
        PixelCanvas picture = whale.Picture;
        Span<uint> to = picture.Edit();
        (int px, int py) = whale.Painted;
        for (int y = 0; y < picture.Height; y++)
            for (int x = 0; x < picture.Width; x++)
                if (x < px || x >= px + whale.PaintedWide || y < py || y >= py + whale.PaintedHigh || whale.Height[y * picture.Width + x] < -1) to[y * picture.Width + x] = 0;
        Movers.Add(new Mover { Picture = picture, Glow = picture, Dims = 0.25, OriginX = -whale.Left, OriginY = -whale.Top, X = f.X, Y = f.Y, Depth = f.Y + Math.Max(0, f.DirY * f.Far) + 26, Order = 5, Id = 7_750_000 + f.Id });
        (double lx, double ly) = f.At(f.Far * u);
        Lights.Add(new MovingLight { X = lx, Y = ly, Reach = 4.5, Colour = OldWhaleLight, Strength = 0.6 });
        if (fishChance.Below(6) == 0) Temple.Dust.Add(new Dust.Speck { X = lx + fishChance.Between(-14.0, 14.0), Y = ly + 6, H = high * 4 * u * (1 - u) * StarWhale.Up, VX = fishChance.Between(-12.0, 12.0), VH = fishChance.Between(-14.0, 10.0), Lasts = 0.8, Colour = SeaDust[fishChance.Below(SeaDust.Length)], Size = 1 + fishChance.Below(2), Weight = 150, Shines = true });
    }
}
