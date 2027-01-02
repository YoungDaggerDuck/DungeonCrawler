// The slime that ate a chest as a frame shows it (decision 0218; Scene.cs is the hub; Game.Sim's Gulps says what it is doing): its body, what is left in it, the light on it and its face, laid one over the other. It breathes, it wobbles as it is struck, and all that hangs in it with it; it swells before it spits; and what it spits is in the air
// with its shadow under it, where it will come down.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Life;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] GulpTones = [Rgba.Hex("#1c7f8c"), Rgba.Hex("#34a8a6"), Rgba.Hex("#66d0ba"), Rgba.Hex("#a8efd2")];
    static readonly Rgba GulpLight = new(92, 226, 206), SpatWarns = new(255, 236, 170);

    // When it was last struck and how much of it there was, for its wobble; how hard the floor shakes, and since when.
    double gulpStruck = -9, gulpHad = -1, gulpShakes = -9, gulpShakesBy;

    // What of it lies about on the floor and dries: where, which shape, since when and for how long.
    readonly List<(double X, double Y, int Shape, double At, double Lasts)> puddles = [];

    void AttachGulps(GameSession session)
    {
        session.Gulps.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case GulpMoment.Wakes: for (int k = 0; k < 12; k++) dust.Burst(x + 60 * (k / 11.0 - 0.5), y - 30, 1, 50, 60, 0.6, GulpTones, 1, 4); break;
                case GulpMoment.Spits: dust.Burst(x, y - 26, 14, 60, 80, 0.5, GulpTones, 1, 4); break;
                case GulpMoment.Splats:
                    dust.Burst(x, y - 2, number >= Gulps.Supper.Length ? 18 : 9, 58, 52, 0.45, number is 1 or 3 ? BoneBits : GulpTones, 1, 4);
                    if (number >= Gulps.Supper.Length) puddles.Add((x, y - 3, PuddleAt(x, y), now, 14));
                    break;
                case GulpMoment.Slams:
                    for (int k = 0; k < 40; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * Math.Tau / 40);
                        dust.Burst(x + cos * 44, y + 2 + sin * 22, 1, 34, 40, 0.5, k % 3 == 0 ? GulpTones : FloorSmoke, 1, 4);
                    }
                    bursts.Add((x, y, now, 6, 0.5, GulpLight));
                    (gulpShakes, gulpShakesBy) = (now, 2.6);
                    break;
                case GulpMoment.Tears:
                    for (int k = 0; k < 34; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * Math.Tau / 34);
                        dust.Burst(x + cos * 40, y + 4 + sin * 20, 1, 60, 110, 0.7, GulpTones, 1 + k % 2, 5);
                    }
                    for (int k = 0; k < 6; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * 1.05 + 0.3);
                        puddles.Add((Math.Round(x + cos * 34), Math.Round(y + 6 + sin * 14), k % GulpPictures.PuddleShapes, now, 22 + 3 * k));
                    }
                    (gulpShakes, gulpShakesBy) = (now, 2.4);
                    break;
                case GulpMoment.Leaps:
                    dust.Burst(x, y + 8, 20 + 14 * number, 70, 46, 0.5, GulpTones, 1, 5);
                    puddles.Add((x, y + 4, PuddleAt(x, y), now, 9));
                    break;
                case GulpMoment.Roof:
                    for (int k = 0; k < 30; k++) dust.Burst(x + 60 * (Hash.Bits(k, 1, 0x6B5) / 4294967296.0 - 0.5), y - 150 - 30 * (k % 3), 1, 40, -20, 1.1, k % 3 == 0 ? GulpTones : FloorSmoke, 1, 5);
                    (gulpShakes, gulpShakesBy) = (now, 2.0);
                    break;
                case GulpMoment.Comes:
                    for (int k = 0; k < 28 + 20 * number; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * Math.Tau / (28 + 20 * number));
                        dust.Burst(x + cos * 36, y + 4 + sin * 18, 1, 40 + 30 * number, 40 + 20 * number, 0.5, k % 3 == 0 ? FloorSmoke : GulpTones, 1, 4);
                    }
                    bursts.Add((x, y, now, 5 + 2.5 * number, 0.5, GulpLight));
                    puddles.Add((x + 12, y + 5, PuddleAt(x, y), now, 11));
                    if (number == 1)
                        for (int k = 0; k < 5; k++)
                        {
                            (double sin, double cos) = Math.SinCos(k * 1.26 + x);
                            puddles.Add((Math.Round(x + cos * 46), Math.Round(y + 6 + sin * 26), k % GulpPictures.PuddleShapes, now, 10 + 2 * k));
                        }
                    (gulpShakes, gulpShakesBy) = (now, 2.2 + 1.8 * number);
                    break;
                case GulpMoment.Swallows: dust.Burst(x, y - 20, 26, 60, 70, 0.6, GulpTones, 1, 5); break;
                case GulpMoment.Tugs:
                    gulpStruck = now;
                    dust.Burst(x, y - 18, 8, 40, 40, 0.4, number is 1 or 3 ? BoneBits : GulpTones, 1, 3);
                    break;
                case GulpMoment.LetsOut: dust.Burst(x, y - 24, 30, 90, 90, 0.6, GulpTones, 1, 5); break;
                case GulpMoment.Buds: dust.Burst(x, y - 4, 8, 44, 50, 0.4, GulpTones, 1, 3); break;
                case GulpMoment.Bursts:
                    for (int k = 0; k < 90; k++) dust.Burst(x + 70 * (Hash.Bits(k, 1, 0x6B1) / 4294967296.0 - 0.5), y - 44 * (Hash.Bits(k, 2, 0x6B2) / 4294967296.0) + 8, 1, 130, 120, 0.9, GulpTones, 1 + k % 3, 5);
                    for (int k = 0; k < 16; k++) Sparkle(x, y - 16, 38, 34, CoinLights, 1.1);
                    bursts.Add((x, y - 14, now, 11, 0.9, GulpLight));
                    for (int k = 0; k < 8; k++)
                    {
                        (double sin, double cos) = Math.SinCos(k * 2.4 + 0.5);
                        double flung = 26 + 66 * (Hash.Bits(k, 3, 0x6B3) / 4294967296.0);
                        puddles.Add((Math.Round(x + cos * flung), Math.Round(y + 6 + sin * flung * 0.6), k % GulpPictures.PuddleShapes, now, 36 + 4 * (k * 5 % 8)));
                    }
                    (gulpShakes, gulpShakesBy) = (now, 3.4);
                    break;
            }
        };
    }

    // Which of the shapes of puddle lies at a place (a world has places on either side of nought).
    static int PuddleAt(double x, double y) => Hash.Below((int)Math.Floor(x), (int)Math.Floor(y), 0x6B7, GulpPictures.PuddleShapes);

    static readonly Rgba[] FloorSmoke = [Rgba.Hex("#8c8288"), Rgba.Hex("#b4aab0"), Rgba.Hex("#6c646c")];
    static readonly Rgba[] BoneBits = [Rgba.Hex("#efe6d0"), Rgba.Hex("#b6a8a0"), Rgba.Hex("#8e7e84")];

    void AddGulp(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, shakes = clock - gulpShakes;
        if (shakes is >= 0 and < 0.45)
        {
            double hard = gulpShakesBy * Math.Pow(1 - shakes / 0.45, 1.5);
            Shake = (Shake.X + (int)Math.Round(hard * Math.Sin(clock * 91)), Shake.Y + (int)Math.Round(hard * Math.Cos(clock * 117)));
        }
        AddPuddles(session, clock);
        if (session.Gulps.State is not { } st) return;
        double t = st.For + between * GameSession.Tick, m = st.Size;
        (double x, double my) = st.At;
        if (st.Act == GulpAct.Leaps)
        {
            double u = Math.Clamp(t / Gulps.LeapsFor, 0, 1);
            (x, my) = (Num.Lerp(st.FromX, st.ToX, u), Num.Lerp(st.FromY, st.ToY, u));
        }
        if (st.Self.Health < gulpHad - 0.01) gulpStruck = clock;
        gulpHad = st.Self.Health;
        AddSpat(st, between);
        if (FarOff(x, my)) return;
        GulpPictures own = art.Gulp;
        double hit = clock - gulpStruck, y = my + Gulps.Foot * m;
        bool sleeps = st.Act == GulpAct.Sleeps;
        int breath = (int)(clock * (sleeps ? 1.75 : 3.6) % GulpPictures.Breath);
        int shape = st.Act switch
        {
            GulpAct.Wakes => t < 0.18 ? GulpPictures.Lower : t < 0.36 ? GulpPictures.Swollen : t < 0.5 ? GulpPictures.Low : breath,
            GulpAct.Bulges => t < 0.16 ? GulpPictures.Low : t < 0.46 ? GulpPictures.Swollen : (int)(clock * 22) % 2 == 0 ? GulpPictures.Swollen : GulpPictures.Bursting,
            GulpAct.Settles => t < 0.14 ? GulpPictures.Lower : t < 0.26 ? GulpPictures.Low : GulpPictures.Swollen,
            GulpAct.Rears => t < 0.24 ? GulpPictures.Lower : t < 0.5 ? GulpPictures.Swollen : GulpPictures.Bursting,
            GulpAct.Lands => t < 0.2 ? GulpPictures.Lower : t < 0.36 ? GulpPictures.Low : breath,
            GulpAct.Bursts => (int)(clock * (10 + 16 * t)) % 2 == 0 ? GulpPictures.Swollen : t > 0.6 ? GulpPictures.Bursting : GulpPictures.Low,
            GulpAct.Springs => t < 0.7 ? (int)(clock * 17) % 2 == 0 ? GulpPictures.Low : GulpPictures.Swollen : GulpPictures.Bursting,
            GulpAct.Crouches => t < 0.1 ? GulpPictures.Low : GulpPictures.Lower,
            GulpAct.Leaps => t < 0.08 ? GulpPictures.Swollen : t < Gulps.LeapsFor * 0.72 ? GulpPictures.Bursting : GulpPictures.Swollen,
            GulpAct.Soars or GulpAct.Falls => GulpPictures.Bursting,
            GulpAct.Squats => t < 0.16 ? GulpPictures.Lower : t < 0.3 ? GulpPictures.Low : hit is >= 0 and < 0.09 ? GulpPictures.Low : breath,
            GulpAct.Swallows => t < 0.12 ? GulpPictures.Lower : (int)(t / 0.2) % 4 == 0 ? GulpPictures.Swollen : hit is >= 0 and < 0.1 ? GulpPictures.Bursting : breath,
            _ => hit is >= 0 and < 0.09 ? GulpPictures.Low : hit is >= 0.09 and < 0.2 ? GulpPictures.Swollen : breath,
        };
        double lift = st.Act == GulpAct.Rears ? 9 * Math.Clamp((t - 0.5) / 0.4, 0, 1) : st.Act == GulpAct.Springs ? 11 * Math.Clamp((t - 0.7) / 0.3, 0, 1) : HighOf(st, t), sway = hit is >= 0 and < 1.2 ? 2.6 * Math.Sin(hit * 21) * Math.Exp(-3.4 * hit) : 0;
        double trembles = st.Act is GulpAct.Bursts or GulpAct.Springs || st.Act == GulpAct.Crouches && t > 0.2 ? Math.Round(1.2 * Math.Sin(clock * 63)) : 0;
        (double wide, double tall) = GulpPictures.Of(shape);
        bool flash = st.Self.FlashFor > 0 && hit < 0.07 || st.Act == GulpAct.Bursts && t > 0.9 && (int)(clock * 14) % 2 == 0, reddens = !flash && st.Self.FlashFor > 0;
        int id = 7_600_000;
        // (All of it is seen in the dark, a good part of the way: it shines from inside.)
        double shines = sleeps ? 0.40 : 0.52;
        void Lay(Picture of, double ax, double up, int n, bool lights = false)
        {
            PixelCanvas colour = flash ? art.Tinted(of.Colour, Rgba.White, 0.38) : reddens ? art.Tinted(of.Colour, StruckRed, 0.30) : of.Colour; // (Not all white: it is too large for that.)
            Movers.Add(new Mover { Picture = colour, Glow = colour, Dims = lights ? 0 : 1 - shines, OriginX = of.OriginX, OriginY = of.OriginY, X = x + trembles + ax, Y = y, H = lift + up, Order = 3, Depth = n >= 20 && st.Act == GulpAct.Swallows ? y + 1 : 0, Id = id + n, ShadowWidth = n == 0 ? (int)(80 * m * (1 - 0.45 * Math.Min(1, lift / 200))) : 0 });
        }
        Lay((st.Loose ? own.BodiesLess : own.Bodies)[shape], 0, 0, 0);
        int spent = session.Gulps.Spent(st);
        for (int k = 0; k < GulpPictures.Hangs.Length; k++)
        {
            (int what, int supper, double hx, double hup) = GulpPictures.Hangs[k];
            if (supper >= 0 && supper < spent) continue;
            double bob = 1.3 * Math.Sin(clock * (sleeps ? 0.9 : 1.6) + k * 1.7), swings = sway * (k % 2 == 0 ? 1 : -0.8);
            Lay(own.Things[what], Math.Round(hx * wide * m + swings), Math.Round((6 + (hup - 6) * tall) * m + bob), 1 + k);
        }
        Lay((st.Loose ? own.ShinesLess : own.Shines)[shape], 0, 0, 20, lights: true);
        int face = sleeps ? GulpPictures.Asleep : hit is >= 0 and < 0.22 || st.Act == GulpAct.Bursts ? GulpPictures.Struck : st.Act is GulpAct.Bulges or GulpAct.Rears or GulpAct.Springs or GulpAct.Crouches or GulpAct.Falls or GulpAct.Swallows || clock % 4.3 < 0.12 ? GulpPictures.Shut : GulpPictures.Awake;
        // It looks after whoever is there.
        double toX = face == GulpPictures.Awake ? Math.Clamp((PlayerX - x) / 26, -4, 4) : 0;
        // (With somebody in it its face is low, under them.)
        Lay(own.Faces[face], Math.Round(toX), Math.Round((st.Act == GulpAct.Swallows ? 3 : 10 * tall + 5) * m), 21);
        if (lift < 60) Lights.Add(new MovingLight { X = x, Y = y - 16, Reach = 7.8 + (st.Act == GulpAct.Bursts ? 3 * t : 0), Colour = GulpLight, Strength = 1.02 + 0.07 * Math.Sin(clock * 1.7), HaloRadius = 30, HaloHeight = 40 });
        if (sleeps) Snores(x + 24, y - 44 * tall, clock * 0.6);
        // Where it will be felt when it comes down.
        if (st.Act == GulpAct.Leaps) AddRound(st.ToX, st.ToY + 3, Gulps.HalfAcross * m + Gulps.LeapReach, Gulps.HalfDown * m + Gulps.LeapReach, Math.Clamp(t / Gulps.LeapsFor, 0, 1), id + 30);
        if (st.Act is GulpAct.Soars or GulpAct.Falls && t < 9) AddRound(x, my + 3, Gulps.HalfAcross * m + Gulps.FallReach, Gulps.HalfDown * m + Gulps.FallReach, st.Act == GulpAct.Falls ? 1 : Math.Clamp((t - Gulps.RisesFor) / (Gulps.SoarsFor - Gulps.RisesFor), 0, 1), id + 30);
        if (st.Act == GulpAct.Rears) AddRound(x, my + 3, Gulps.HalfAcross + Gulps.SlamReach, Gulps.HalfDown + Gulps.SlamReach, Math.Clamp(t / Gulps.RearsFor, 0, 1), id + 30);
    }

    // How high it is between two ticks.
    static double HighOf(GulpState st, double t)
    {
        double u;
        switch (st.Act)
        {
            case GulpAct.Leaps:
                u = Math.Clamp(t / Gulps.LeapsFor, 0, 1);
                return 4 * Gulps.LeapHigh * u * (1 - u);
            case GulpAct.Soars:
                u = 1 - Math.Clamp(t / Gulps.RisesFor, 0, 1);
                return Gulps.SoarHigh * (1 - u * u);
            case GulpAct.Falls:
                u = Math.Clamp(t / Gulps.FallsFor, 0, 1);
                return Gulps.SoarHigh * (1 - u * u);
            default: return 0;
        }
    }

    // What lies of it on the floor, not where there is rock or where something stands: it shines a little, and is less and less.
    void AddPuddles(GameSession session, double clock)
    {
        for (int k = puddles.Count - 1; k >= 0; k--)
        {
            (double x, double y, int shape, double at, double lasts) = puddles[k];
            // (A frame shows a moment just before the tick it was told in.)
            double gone = Math.Max(0, clock - at) / lasts;
            int tx = Num.FloorToInt(x / World.TS), ty = Num.FloorToInt(y / World.TS);
            if (gone >= 1 || !Wayfinding.Open(session.World, tx, ty))
            {
                puddles.RemoveAt(k);
                continue;
            }
            if (FarOff(x, y)) continue;
            Picture of = art.Gulp.Puddles[(gone < 0.55 ? 0 : gone < 0.85 ? 1 : 2) * GulpPictures.PuddleShapes + shape];
            // (It lies flat: whatever stands on it is in front of it, from its far edge on.)
            Movers.Add(new Mover { Picture = of.Colour, Glow = of.Colour, Dims = 0.45 + 0.4 * gone, OriginX = of.OriginX, OriginY = of.OriginY, X = x, Y = y - 8, Order = 0, Id = 7_600_300 + k });
            if (k % 2 == 0) Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.6, Colour = GulpLight, Strength = 0.5 * (1 - gone) });
        }
    }

    // What is on its way through the air, higher in the middle of it; and a mark on the floor where it is going to come down.
    void AddSpat(GulpState st, double between)
    {
        for (int k = 0; k < st.InAir.Count; k++)
        {
            Spat spat = st.InAir[k];
            double u = Math.Clamp((spat.For + between * GameSession.Tick) / Gulps.Flies, 0, 1), x = Num.Lerp(spat.FromX, spat.ToX, u), y = Num.Lerp(spat.FromY + 12, spat.ToY, u);
            // (One that comes down from the roof falls straight; before it does there is nothing to be seen of it but where.)
            bool falls = spat.FromX == spat.ToX && spat.FromY == spat.ToY;
            if (falls) y = spat.ToY;
            Picture of = art.Gulp.Spat[GulpPictures.Outside[Math.Min(spat.What, GulpPictures.Outside.Length - 1)]];
            Movers.Add(new Mover { Picture = of.Colour, OriginX = of.OriginX, OriginY = of.OriginY, X = x, Y = y, H = falls ? 230 * (1 - u * u) : 26 * (1 - u) + 6 + 118 * u * (1 - u), Order = 6, Id = 7_600_100 + k, ShadowWidth = (int)(8 + 10 * u) });
            AddRound(spat.ToX, spat.ToY - 1, Gulps.SpatReach, Gulps.SpatReach * 0.6, u, 7_600_200 + k);
        }
    }

    // A round on the floor that says something is coming down there, closing as it comes.
    void AddRound(double x, double y, double across, double down, double near, int id, Rgba? tone = null)
    {
        Rgba warns = tone ?? SpatWarns;
        double much = 0.25 + 0.55 * near;
        for (int k = 0; k < 40; k++)
        {
            (double sin, double cos) = Math.SinCos(k * Math.Tau / 40);
            Temple.Lights.Add(new TempleView.Point(Math.Round(x + cos * across), Math.Round(y + sin * down), warns, k % 2 == 0 ? much : much * 0.5));
            if (k % 2 == 0) Temple.Lights.Add(new TempleView.Point(Math.Round(x + cos * across * near), Math.Round(y + sin * down * near), warns, much * 0.6));
        }
    }
}
