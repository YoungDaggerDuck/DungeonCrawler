// What the two wands throw, as a frame shows it (decision 0124; Scene.cs is the hub): a seed and a small whale on their way through the air, the flower that opens where the one falls, and the puddle and the
// drops where the other does. Where each came down is told by Flight as it happens; the pictures after it go by the game's clock. Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // A place where something came down, and when.
    struct Landed
    {
        public Splash Splash;
        public double At;
    }

    /// <summary>How long a flower stands open after its seed has fallen: as long as it holds what it hit. And how long its opening, its coming apart and a puddle take.</summary>
    const double FlowerStands = 1.2, FlowerOpens = 0.22, FlowerGoes = 0.40, RingRuns = 1.8;

    readonly Landed[] landed = new Landed[24];
    int nextLanded;

    static readonly Rgba[] BloomSpecks = [Rgba.Hex("#ee7fae"), Rgba.Hex("#ffc2d8"), Rgba.Hex("#ffd25a"), Rgba.Hex("#8fd87a")], WaterSpecks = [Rgba.Hex("#8fd6ee"), Rgba.Hex("#c8f0fa"), Rgba.Hex("#f4ffff")];
    static readonly Rgba BloomLight = new(255, 196, 176), CalfLight = new(110, 178, 255);

    void CameDown(GameSession session, in Splash splash)
    {
        if (splash.Kind.OfABlade) BladeCameDown(session, splash);
        if (splash.Kind.Name is not ("bloom-seed" or "star-calf")) return; // whatever else comes down says for itself what comes of it (Scene.Kit.cs, Scene.Arsenal.cs)
        landed[nextLanded] = new Landed { Splash = splash, At = session.Clock };
        nextLanded = (nextLanded + 1) % landed.Length;
        if (splash.Kind.Holds > 0) Temple.Dust.Burst(splash.X, splash.Y, 12, 62, 70, 0.6, BloomSpecks, 2, 5, shines: true);
        else
        {
            Temple.Dust.Burst(splash.X, splash.Y, 14, 44, 105, 0.9, WaterSpecks, 2, 5, shines: true);
            Temple.Dust.Burst(splash.X, splash.Y, 8, 22, 150, 0.9, WaterSpecks, 2, 2, shines: true);
        }
    }

    void AddLeaping(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), h = shot.HighAt((between - 1) * GameSession.Tick);
        bool seed = shot.Kind.Holds > 0;
        PixelCanvas picture;
        if (seed) picture = art.Seed((int)(session.Clock * 14) & 1);
        else
        {
            int way = ((int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) / (2 * Math.PI) * WandArt.Ways) + WandArt.Ways) % WandArt.Ways;
            picture = art.Calf(way, Math.Clamp((int)(shot.LeapFor / shot.LeapLasts * WandArt.Moments), 0, WandArt.Moments - 1));
        }
        Movers.Add(new Mover { Picture = picture, Glow = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = x, Y = y, H = h + (seed ? 7 * (1 - shot.LeapFor / shot.LeapLasts) : 3), Order = 5, Id = shot.Id, ShadowWidth = seed ? 4 : 18 });
        Lights.Add(new MovingLight { X = x, Y = y, Reach = seed ? 2.6 : 3.4, Colour = seed ? BloomLight : CalfLight, Strength = 0.7 });
        // A few drops run off the whale, and sparks off the seed.
        if (session.TickNo % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = x - shot.DirX * 6, Y = y - shot.DirY * 5, H = h + 2, VX = -shot.DirX * 12, VY = -shot.DirY * 10, VH = 6, Lasts = 0.42, Colour = (seed ? BloomSpecks : WaterSpecks)[(int)(session.TickNo / 2 % 3)], Size = 1, Weight = seed ? 0 : 200, Shines = true });
    }

    void AddSplashes(GameSession session, double between)
    {
        double clock = session.Clock + between * GameSession.Tick;
        for (int i = 0; i < landed.Length; i++)
        {
            if (landed[i].Splash.Kind is not { } kind) continue;
            double t = clock - landed[i].At;
            bool flower = kind.Holds > 0;
            double lasts = flower ? FlowerStands + FlowerGoes : RingRuns;
            if (t < 0 || t >= lasts) continue;
            (double x, double y) = (landed[i].Splash.X, landed[i].Splash.Y);
            PixelCanvas picture = flower
                ? art.Flower(t < FlowerOpens ? (int)(t / FlowerOpens * WandArt.Opening) : t < FlowerStands ? WandArt.Opening - 1 : WandArt.Opening + Math.Min(WandArt.Closing - 1, (int)((t - FlowerStands) / FlowerGoes * WandArt.Closing)))
                : art.WaterRing(Math.Min(WandArt.Rings - 1, (int)(t / RingRuns * WandArt.Rings)));
            // It lies on the ground: everything that stands on it, from its far edge on, is before it. A puddle is thin, and the ground shows through it.
            if (!flower) Temple.OnGround.Add(new TempleView.Laid(picture, x, y));
            else Movers.Add(new Mover { Picture = picture, Glow = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = x, Y = y, Depth = y - picture.Height / 2.0, Order = 1, Id = i });
            double left = flower ? Math.Min(1, (lasts - t) / FlowerGoes) : 1 - t / lasts;
            Lights.Add(new MovingLight { X = x, Y = y, Reach = flower ? 4.2 : 3.4, Colour = flower ? BloomLight : CalfLight, Strength = 0.85 * left });
        }
    }
}
