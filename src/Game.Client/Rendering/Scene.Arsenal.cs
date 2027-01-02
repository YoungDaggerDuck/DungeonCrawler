// What is seen of the arms for every way of fighting (decision 0285; Scene.cs is the hub, Items.Arsenal.cs says what each does): small lights, stones, sparks, bubbles, a bola, a whirl of sand, bolts, glaives and a javelin in the air, the five colours of an opal; the ring of a gong; and what comes of each
// where it hits or comes down.
//
// Everything here goes by the clock and by the shot's own number; nothing of it is kept but the dust.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] SparkBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#fff0a0"), Rgba.Hex("#ffc04a"), Rgba.Hex("#ff8a3c")], FilmBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#bfe9ff"), Rgba.Hex("#7fc4ec")], SplinterBits = [Rgba.Hex("#ffffff"), Rgba.Hex("#c8f2fa"), Rgba.Hex("#7ec4e0")];
    static readonly Rgba[] SmallLights = [Rgba.Hex("#ffffff"), Rgba.Hex("#e4fa8a"), Rgba.Hex("#a4dc54")], WhirlBits = [Rgba.Hex("#fff0c4"), Rgba.Hex("#e8c988"), Rgba.Hex("#bd9258")], ShardBits = [Rgba.Hex("#fff8e6"), Rgba.Hex("#dccdaa")], BallBits = [Rgba.Hex("#fff6d8"), Rgba.Hex("#d8dce8")];
    static readonly Rgba[] CoralBits = [Rgba.Hex("#ffd2d6"), Rgba.Hex("#f08a98")], SteelSparks = [Rgba.Hex("#ffffff"), Rgba.Hex("#cfe0f6"), Rgba.Hex("#8ca4d0")], SporeBits_ = [Rgba.Hex("#f0d8ff"), Rgba.Hex("#c890f0")], StringTones = [Rgba.Hex("#e0cca0"), Rgba.Hex("#a98e5c")];
    static readonly Rgba GongTone = new(255, 214, 120), TwigLight = new(190, 240, 110);
    static readonly Rgba[] OpalLights = [new(255, 120, 130), new(130, 200, 255), new(130, 240, 150), new(255, 220, 120), new(200, 150, 255)];
    static readonly string[] opals = Shots.Named("opal-light")!.OneOf;
    static readonly Rgba[][] opalBits = [.. ArsenalArt.Opals.Select(static t => t.Select(Rgba.Hex).Reverse().ToArray())];

    void AttachArsenal(GameSession session)
    {
        session.Flight.CameDown += splash =>
        {
            (double x, double y) = (splash.X, splash.Y);
            switch (splash.Kind.Name)
            {
                case "bubble":
                    Temple.Dust.Burst(x, y, 12, 62, 46, 0.34, FilmBits, 1, 10, shines: true);
                    Rings_(x, y - 3, 12, 0.24, FilmBits[1]);
                    break;
                case "slung-stone": Temple.Dust.Burst(x, y, 14, 84, 64, 0.45, RockMotes, 2, 3); Temple.Dust.Burst(x, y, 7, 50, 20, 0.35, DustTones, 2, 1); break;
                case "gong-ring":
                    for (int k = 0; k < 3; k++) Rings_(x, y + 5, splash.Kind.Burst * World.TS * (1 - 0.14 * k), 0.46, GongTone, 0.075 * k);
                    bursts.Add((x, y - 4, session.Clock, 5.5, 0.4, GongTone));
                    Temple.Dust.Burst(x, y + 8, 16, 150, 16, 0.3, DustTones, 1, 1);
                    break;
                case "opal-red": Temple.Dust.Burst(x, y, 16, 104, 70, 0.4, opalBits[0], 2, 8, shines: true); bursts.Add((x, y - 5, session.Clock, 4, 0.28, OpalLights[0])); break;
                case "fire-arrow": Temple.Dust.Burst(x, y, 7, 52, 56, 0.35, FlameBits, 1, 4, shines: true); break;
            }
            if (splash.Kind.Clouds == "shot-spores") Temple.Dust.Burst(x, y, 6, 40, 40, 0.4, SporeBits_, 1, 6);
        };
        session.Flight.Met += (shot, met) =>
        {
            (double x, double y) = (shot.X, shot.Y);
            switch (shot.Kind.Name)
            {
                case "small-light": Temple.Dust.Burst(x, y, 6, 46, 36, 0.3, SmallLights, 1, 9, shines: true); break;
                case "sharp-stone": Temple.Dust.Burst(x, y, 5, 50, 40, 0.3, RockMotes, 1, 7); break;
                case "glass-knife": Temple.Dust.Burst(x, y, 8, 72, 60, 0.36, SplinterBits, 1, 8, shines: true); break;
                case "iron-star" or "lodestone-disc" or "glaive" or "steel-javelin" or "repeater-bolt" or "iron-bolt": Temple.Dust.Burst(x, y, met == null ? 5 : 6, 62, 46, 0.24, SteelSparks, 1, 8, shines: true); break;
                case "long-ball": Temple.Dust.Burst(x, y, 12, 110, 60, 0.3, SparkBits, 2, 8, shines: true); break;
                case "thunder-stone":
                    Temple.Dust.Burst(x, y, 14, 112, 74, 0.3, ArcTones, 1, 8, shines: true);
                    bursts.Add((x, y - 6, session.Clock, 5, 0.22, ArcLight));
                    break;
                case "dust-devil": Temple.Dust.Burst(x, y, 3, 46, 50, 0.4, WhirlBits, 1, 6); break;
                case var name when name.StartsWith("opal-", StringComparison.Ordinal) && Math.Max(0, Array.IndexOf(opals, name)) is var hue:
                    Temple.Dust.Burst(x, y, 8, 72, 50, 0.32, opalBits[hue], 1, 8, shines: true);
                    bursts.Add((x, y - 5, session.Clock, 2.6, 0.2, OpalLights[hue]));
                    break;
            }
            // (What a bullet has in it is seen where it hits.)
            if (shot.Kind.Chills > 0 && TakesALoad(shot.Kind.Name)) Temple.Dust.Burst(x, y, 4, 54, 44, 0.32, ColdTones, 1, 7, shines: true);
        };
    }

    // One of them in the air; it says whether this was one.
    bool AddArsenalShot(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), clock = session.Clock + (between - 1) * GameSession.Tick, high = 9, turn = 0, dims = 0;
        double flown = (shot.Kind.Life - shot.Life + (between - 1) * GameSession.Tick) * shot.Kind.Speed * shot.Pace * World.TS;
        // (It leaves from what is held, beside whoever shot it, and comes over to its own line on its way.)
        if (shot.Owner is Player player && shot.Bounced == 0 && shot.Kind.Leaps == 0)
        {
            (double asideX, double asideUp) = shot.Kind.Name is "steel-arrow" or "fire-arrow" or "feather-arrow" ? FromTheBow(player, shot, between) : AsideOf(player, shot, FigurePose.Out, flown);
            (x, high) = (x + asideX, high + asideUp);
        }
        PixelCanvas look;
        PixelCanvas? glow = null;
        int wide = 6;
        PixelCanvas Along(PixelCanvas[] both)
        {
            (int way, double off) = Tilt(shot.DirX, shot.DirY);
            turn = off;
            return both[way == 0 ? 0 : 1];
        }
        // A short line of light behind a thing so small that nobody would see it else; out of a gun it is seen from the gun's mouth on.
        void Streak(ReadOnlySpan<Rgba> tones, double longs, double strong, bool lit, double from = 0)
        {
            for (int k = 0; k < longs && k <= flown - from; k++) Temple.Lights.Add(new TempleView.Point(x - shot.DirX * k, y - high - shot.DirY * k, tones[Math.Min(tones.Length - 1, (int)(k * tones.Length / longs))], strong * (1 - k / (longs + 1)), k < 2 ? 2 : 1, lit));
        }
        // Out of a gun, once for all that come of one shot: fire and smoke at its mouth (Scene.Finds.Shots.cs).
        void GoesOff()
        {
            if (shot.Id <= lastBall) return;
            lastBall = shot.Id;
            if (clock - fired.At is > 0.1 or < 0) Fires(session, shot, clock);
        }
        switch (shot.Kind.Name)
        {
            case "small-light":
                look = glow = art.Arsenal.Light[(int)(clock * 12 + shot.Id) & 1];
                high += 1.6 * Math.Sin(clock * 13 + 2 * shot.Id);
                Shines_(x, y, 1.9, TwigLight, 0.5);
                if (fishChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = high, VH = 6, Lasts = 0.35, Colour = SmallLights[1 + fishChance.Below(2)], Size = 1, Shines = true });
                wide = 0;
                break;
            case "sharp-stone": (look, wide) = (art.Arsenal.SharpStone[(int)(clock * 18 + shot.Id) & 7], 4); break;
            case "slung-stone": (look, high, wide) = (art.Arsenal.SlungStone[(int)(clock * 12) & 7], 8 + shot.HighAt((between - 1) * GameSession.Tick), 7); break;
            case "iron-star": (look, wide) = (art.Arsenal.IronStar[(int)(clock * 26 + shot.Id) & 7], 5); break;
            case "lodestone-disc": (look, wide) = (art.Arsenal.Disc[(int)(clock * 20) & 7], 9); break;
            case "glaive": (look, wide) = (art.Arsenal.Glaive[((int)(clock * 24) * (shot.Bend > 0 ? 1 : -1)) & 7], 10); break;
            case "thunder-stone":
                (look, wide) = (art.Arsenal.ThunderStone[(int)(clock * 16) & 7], 5);
                if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = high, VX = fishChance.Between(-46.0, 46.0), VY = fishChance.Between(-34.0, 34.0), VH = fishChance.Between(-20.0, 40.0), Lasts = 0.13, Colour = ArcTones[fishChance.Below(3)], Size = 1, Shines = true });
                break;
            case "glass-knife": (look, wide) = (Along(art.Arsenal.GlassKnife), 6); break;
            case "iron-bolt" or "repeater-bolt" when flown < 14: return true;
            case "iron-bolt": (look, wide) = (Along(art.Arsenal.IronBolt), 8); break;
            case "repeater-bolt": (look, wide) = (Along(art.Arsenal.RepeaterBolt), 7); break;
            case "steel-javelin": (look, wide) = (Along(art.Arsenal.Javelin), 11); break;
            case "steel-arrow": (look, wide) = (Along(art.Arsenal.SteelArrow), 7); break;
            case "feather-arrow": (look, wide) = (Along(art.Arsenal.FeatherArrow), 7); break;
            case "fire-arrow":
                (look, wide) = (Along(art.Arsenal.FireArrow), 7);
                Shines_(x, y, 1.8, EmberGlow, 0.5);
                if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + 4 * shot.DirX, Y = y + 4 * shot.DirY, H = high, VX = -14 * shot.DirX, VY = -14 * shot.DirY, VH = 16, Lasts = 0.3, Colour = FlameBits[fishChance.Below(FlameBits.Length)], Size = 1 + fishChance.Below(2), Shines = true });
                break;
            case "bubble":
                // (It wobbles as it goes, and grows a little in its first moment.)
                look = art.Arsenal.Bubbles[Math.Min(2, shot.Id % 3 + (shot.Kind.Life - shot.Life < 0.12 ? -1 : 0) is >= 0 and var size ? size : 0)];
                high += 1 + 2.4 * Math.Sin(clock * 4 + 1.9 * shot.Id) + 2 * (shot.Kind.Life - shot.Life);
                Movers.Add(new Mover { Picture = look, Glow = look, Dims = 0.45, OriginX = look.Width / 2, OriginY = look.Height / 2, X = x + 1.2 * Math.Sin(clock * 5 + shot.Id), Y = y, H = high, Clear = 0.25f, Order = 5, Id = shot.Id, ShadowWidth = 6 });
                return true;
            case "bola": AddBola(shot, x, y, clock); return true;
            case "dust-devil":
                look = art.Arsenal.Whirl[(int)(clock * 17) & 7];
                double comes = Math.Clamp((shot.Kind.Life - shot.Life) / 0.18, 0.3, 1), goes = Math.Clamp(shot.Life / 0.3, 0, 1);
                Movers.Add(new Mover { Picture = look, OriginX = look.Width / 2, OriginY = look.Height - 1, X = x + 1.5 * Math.Sin(clock * 9), Y = y + 6, H = 0, Clear = (float)(1 - 0.96 * comes * goes), Order = 5, Id = shot.Id, ShadowWidth = 11 });
                if (fishChance.Below(2) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-7.0, 7.0), Y = y + 6, H = fishChance.Between(1.0, 6.0), VX = fishChance.Between(-30.0, 30.0), VY = fishChance.Between(-12.0, 12.0), VH = fishChance.Between(4.0, 26.0), Weight = 90, Lasts = 0.4, Colour = WhirlBits[fishChance.Below(3)], Size = 1 });
                return true;
            case "spark":
                // (Out of the stones, not out of whoever knocks them together: and each throws off smaller ones, which fall.)
                if (flown < 13) return true;
                Streak(SparkBits, 5, 1, false);
                if (flown < 24) Shines_(x, y, 2.6, EmberGlow, 0.35);
                for (int k = 0; k < 2; k++)
                {
                    double aside = fishChance.Between(-58.0, 58.0), on = fishChance.Between(20.0, 130.0);
                    Temple.Dust.Add(new Dust.Speck { X = x, Y = y, H = high + fishChance.Between(-2.0, 3.0), VX = shot.DirX * on - shot.DirY * aside, VY = shot.DirY * on + shot.DirX * aside, VH = fishChance.Between(0.0, 46.0), Weight = 210, Lasts = fishChance.Between(0.10, 0.34), Colour = SparkBits[fishChance.Below(4)], Size = 1, Shines = true });
                }
                return true;
            case "bone-splinter": Streak(ShardBits, 3, 1, true); return true;
            case "glass-splinter": Streak(SplinterBits, 3, 1, false); return true;
            case "buck-ball": GoesOff(); Streak(BallBits, 4, 0.9, false, 20); return true;
            case "coral-ball": GoesOff(); Streak(CoralBits, 4, 1, true, 20); return true;
            case "long-ball": GoesOff(); Streak(SparkBits, 26, 1, false, 26); return true;
            case "gong-ring": return true;
            case var name when name.StartsWith("opal-", StringComparison.Ordinal) && Math.Max(0, Array.IndexOf(opals, name)) is var hue:
                look = glow = art.Arsenal.Opal[hue];
                wide = 0;
                Shines_(x, y, 2.3, OpalLights[hue], 0.6);
                for (int k = 1; k < 6; k++) Temple.Lights.Add(new TempleView.Point(x - shot.DirX * (3 + 1.8 * k), y - high - shot.DirY * (3 + 1.8 * k) + Math.Sin(clock * 30 + k) * 0.8, opalBits[hue][1], 0.75 - 0.12 * k, k < 3 ? 2 : 1));
                break;
            default: return false;
        }
        Movers.Add(new Mover { Picture = look, Glow = glow, Dims = dims, OriginX = look.Width / 2, OriginY = look.Height / 2, X = x, Y = y, H = high, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = wide });
        return true;
    }

    // The balls of a gun and the bolts of a crossbow, which have something of what is put in them.
    static bool TakesALoad(string shot) => shot is "small-ball" or "buck-ball" or "long-ball" or "cannon-shot" or "iron-bolt" or "repeater-bolt" or "bone-bolt";

    // What is in one of those goes after it through the air: cold, fire or spores.
    void AddLoad(Shot shot, double between)
    {
        if (!TakesALoad(shot.Kind.Name)) return;
        Rgba[]? of = shot.Kind.Chills > 0 ? ColdTones : shot.Kind.Burns > 0 ? FlameBits : shot.Kind.Clouds.Length > 0 ? SporeBits_ : null;
        if (of == null) return;
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between);
        Temple.Dust.Add(new Dust.Speck { X = x - 4 * shot.DirX, Y = y - 4 * shot.DirY, H = 9, VX = fishChance.Between(-10.0, 10.0), VH = fishChance.Between(-4.0, 14.0), Lasts = 0.28, Colour = of[fishChance.Below(of.Length)], Size = 1, Shines = true });
        if (shot.Kind.Burns > 0) Shines_(x, y, 1.8, EmberGlow, 0.5);
    }

    // Three weights go round each other on their strings, flat over the ground.
    void AddBola(Shot shot, double x, double y, double clock)
    {
        PixelCanvas weight = art.Arsenal.Weight;
        for (int k = 0; k < 3; k++)
        {
            double at = clock * 15 + shot.Id + k * 2 * Math.PI / 3, wx = 6.5 * Math.Cos(at), wy = 4.4 * Math.Sin(at);
            for (int n = 1; n < 6; n++) Temple.Lights.Add(new TempleView.Point(x + wx * n / 6, y - 8 + wy * n / 6, StringTones[n & 1], 1, 1, true));
            Movers.Add(new Mover { Picture = weight, OriginX = weight.Width / 2, OriginY = weight.Height / 2, X = x + wx, Y = y + wy, H = 8, Order = 5, Id = shot.Id * 4 + k, ShadowWidth = 4 });
        }
    }
}
