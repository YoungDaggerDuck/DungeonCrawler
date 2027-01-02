// A mine cart on its way, and whoever is in it (decision 0214; Scene.cs is the hub; Game.Sim's Riding says where it is): the cart by which way it goes, an eighth of half a turn at a time; the rider in it to the waist (Scene.Player.cs draws them, and asks here where); sparks where its wheels
// go round a corner, dust and splinters where it runs into the end of its rails, and jars that wake one after another as it goes by.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] RailSparks = [Rgba.Hex("#fff4c0"), Rgba.Hex("#ffd070"), Rgba.Hex("#ff9a3c")], Splinters = [Rgba.Hex("#c69c66"), Rgba.Hex("#7b5538"), Rgba.Hex("#8f8a90"), Rgba.Hex("#ecd2a0")], OreBits = [Rgba.Hex("#c88a5c"), Rgba.Hex("#8f8a90"), Rgba.Hex("#fce6c8"), Rgba.Hex("#4a4650")];

    /// <summary>How much of whoever rides is hidden by the cart, in rows from their feet up.</summary>
    const int RiderDeep = 8;

    void AttachRiding(GameSession session)
    {
        session.Riding.Told += (moment, x, y, number) =>
        {
            Dust dust = Temple.Dust;
            double now = session.Clock;
            switch (moment)
            {
                case RideMoment.Rolls:
                    if (session.Riding.Now is { } ride && ride.In != ride.Out && number > 90) dust.Burst(x, y + 4, 5, 46, 30, 0.3, RailSparks, 1, 3, shines: true);
                    break;
                case RideMoment.Bumps:
                    dust.Burst(x, y + 2, 6 + (int)(number / 12), 60, 70, 0.5, Splinters, 2, 4);
                    dust.Burst(x, y + 5, 4 + (int)(number / 20), 70, 34, 0.35, RailSparks, 1, 3, shines: true);
                    break;
                case RideMoment.RunsOver: dust.Burst(x, y, 8, 60, 60, 0.4, Splinters, 2, 4); break;
                case RideMoment.Tips: dust.Burst(x, y - 10, 14, 50, 70, 0.6, OreBits, 2, 4); break;
                case RideMoment.Cracks:
                    dust.Burst(x, y - 8, 14, 60, 60, 0.6, Splinters, 2, 6);
                    (gulpShakes, gulpShakesBy) = (now, 1.0);
                    break;
                case RideMoment.Crashes:
                    // Planks and splinters, on ahead of it and up.
                    for (int k = -2; k <= 2; k++) dust.Burst(x + 8 * k, y - 10, 16, 120, 120, 1.0, Splinters, 4, 5);
                    dust.Puff(x, y - 2, 26, PaleDust, 0.7);
                    (gulpShakes, gulpShakesBy) = (now, number > 0 ? 3.0 : 0.8);
                    break;
                case RideMoment.Leaps: dust.Burst(x, y + 4, 12, 70, 40, 0.4, RailSparks, 1, 4, shines: true); break;
                case RideMoment.Lands:
                    dust.Burst(x, y + 5, 26, 90, 50, 0.45, RailSparks, 2, 4, shines: true);
                    dust.Burst(x, y + 5, 8, 50, 30, 0.6, PaleDust, 1, 5);
                    (gulpShakes, gulpShakesBy) = (now, 2.2);
                    break;
                case RideMoment.JarWakes:
                    bursts.Add((x, y - 14, now, 5, 0.9, CapGlow));
                    dust.Burst(x, y - 15, 6, 16, 14, 0.8, CapDust, 1, 6, shines: true);
                    break;
            }
        };
    }

    void AddRiding(GameSession session, double between)
    {
        if (session.Riding.Now is not { } ride) return;
        (double x, double y, double dx, double dy) = CartNow(ride, between);
        Picture cart = art.Cart(YawOf(dx, dy));
        // (Its shade lies under it, between the rails.)
        PixelCanvas shade = art.Shadow(24);
        Movers.Add(new Mover
        {
            Picture = cart.Colour, OriginX = cart.OriginX, OriginY = cart.OriginY, X = x, Y = y + World.TS / 2, H = Rattles(ride) + ride.High, Order = WorldRenderer.PlayerOrder, Id = 7_300_000,
            Cast = OverNothing(session, ride) ? null : shade, CastX = -shade.Width / 2, CastY = -5 - shade.Height / 2,
        });
    }

    // Over a hole there is no ground for its shade to lie on.
    static bool OverNothing(GameSession session, Ride ride) => ride.Flies > 0 && session.World.GetTile(Game.Content.TileLayer.Ground, ride.X, ride.Y) == Game.Content.Tiles.None;

    // Where it is seen in a frame: back from where it is now by what is left of the tick, along the way it came.
    static (double X, double Y, double DX, double DY) CartNow(Ride ride, double between)
    {
        double back = (1 - between) * GameSession.Tick * ride.Speed;
        Ride was = ride.Along >= back ? ride with { Along = ride.Along - back } : ride with { Along = 0 };
        (double x, double y, double dx, double dy) = was.Place;
        double left = Math.Max(0, back - ride.Along);
        return (x - dx * left, y - dy * left, dx, dy);
    }

    static int YawOf(double dx, double dy) => (int)Math.Round(Math.Atan2(dy, dx) / (Math.PI / 8)) & 7;

    // Every other joint of the rails lifts it a pixel for a moment.
    static double Rattles(Ride ride) => ride.Speed > 40 && ride.Along < 3.5 && ((ride.X + ride.Y) & 1) == 0 ? 1 : 0;

    // Where whoever rides is seen: the line their cart hides them below, over the ground the cart stands on.
    static (double X, double Y, double H) Rider(Ride ride, double between)
    {
        (double x, double y, double dx, double dy) = CartNow(ride, between);
        return (x, y + World.TS / 2 + 0.3, 16 - Math.Round(1.2 * Math.Abs(dy)) + Rattles(ride) + ride.High);
    }
}
