// What is seen of the useful things for iron and steel (decision 0286; Scene.cs is the hub, Items.Aids.cs says what each does): a spyglass and a rod held up, the rod turning to ore by itself; the bell that rings for a chest, on the side it lies; a shield that throws a blow back; a flask that runs full; dust at the
// heels of whoever goes straight on, and sparks of the night at their boots.
//
// Where the glass and the rod point is the client's alone: nothing in the world depends on it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] GulpTones_ = [Rgba.Hex("#f0fbff"), Rgba.Hex("#a8dcf4"), Rgba.Hex("#6cb0dc")], NightTones = [Rgba.Hex("#a8b8ff"), Rgba.Hex("#6a78d8"), Rgba.Hex("#8f7bf0")], HeelTones = [Rgba.Hex("#fffaee"), Rgba.Hex("#e9dfcd")];
    static readonly Rgba BootLight = new(120, 140, 255);

    /// <summary>How often the rod asks where there is ore, in seconds; how fast it turns there; and how much it trembles over some that is near.</summary>
    const double DowseEvery = 0.2, DowseTurns = 7, DowseTrembles = 0.16;

    // When a shield last let nothing through; what the rod was last told, and when; and how it is turned just now.
    double shieldAt = -9, dowsedAt = -9, rodTurn = Math.PI / 2, rodAt = -9;

    // When the bell last rang, and which way it lies.
    double tollAt = -9, tollTurn;
    (double X, double Y)? dowsed;

    void AttachAids(GameSession session) =>
        session.Trinkets.Told += (what, x, y) =>
        {
            switch (what)
            {
                case TrinketMoment.Tolls:
                    // (Three arcs out of their bag to the side it lies, as a bell is heard; they go with whoever carries it.)
                    (tollAt, tollTurn) = (session.Clock, Math.Atan2(y - PlayerY, x - PlayerX));
                    break;
                case TrinketMoment.ShieldStops:
                    shieldAt = session.Clock;
                    Temple.Dust.Burst(x + 9 * Aside(session.Player.Heading), y + 2, 14, 96, 60, 0.32, SteelSparks, 1, 10, shines: true);
                    break;
                case TrinketMoment.Fills:
                    filled = true;
                    Temple.Dust.Burst(x, y, 16, 46, 74, 0.5, GulpTones_, 1, 2, shines: true);
                    Rings_(x, y, 9, 0.6, GulpTones_[1]);
                    Rings_(x, y, 6, 0.6, GulpTones_[1], 0.18);
                    break;
            }
        };

    static int Aside(Heading heading) => heading == Heading.East ? 1 : heading == Heading.West ? -1 : 0;

    // Once a frame, for what goes on by itself.
    void AddAids(GameSession session, double between)
    {
        Player player = session.Player;
        double clock = session.Clock + (between - 1) * GameSession.Tick, feet = PlayerY + player.Body.HalfH;
        if (!player.Alive) return;
        // (Puffs at the heels of whoever goes straight on, the more and the larger the faster they are.)
        double races = player.Striding ? session.Trinkets.Racing / Trinkets.RaceMost : 0;
        for (int k = 0; k < 2 && races > 0.25 && fishChance.Below(100) < 75 * races; k++)
        {
            double fast = Math.Max(1, Math.Sqrt(player.Body.VX * player.Body.VX + player.Body.VY * player.Body.VY)), dx = player.Body.VX / fast, dy = player.Body.VY / fast;
            Temple.Dust.Add(new Dust.Speck { X = PlayerX - 5 * dx + fishChance.Between(-4.0, 4.0), Y = feet - 3 * dy, H = 1, VX = -26 * dx, VY = -18 * dy, VH = fishChance.Between(8.0, 26.0), Weight = 90, Lasts = 0.24 + 0.18 * races, Colour = HeelTones[fishChance.Below(2)], Size = 1 + (fishChance.Below(100) < 90 * races ? 1 : 0) });
        }
        if (player.Striding && session.Trinkets.InTheDark && fishChance.Below(3) == 0)
        {
            Temple.Dust.Add(new Dust.Speck { X = PlayerX + fishChance.Between(-5.0, 5.0), Y = feet, H = 1, VH = fishChance.Between(3.0, 12.0), Lasts = 0.7, Colour = NightTones[fishChance.Below(3)], Size = 1, Shines = true });
            Shines_(PlayerX, feet, 1.3, BootLight, 0.18);
        }
        // One arc, two, three, and they go out from the nearest on.
        if (clock - tollAt is >= 0 and < 0.62 and var rings)
        {
            int arcs = rings < 0.09 ? 1 : rings < 0.18 ? 3 : rings < 0.36 ? 7 : rings < 0.50 ? 6 : 4;
            (int way, double more) = Tilt(Math.Cos(tollTurn), Math.Sin(tollTurn));
            PixelCanvas seen = art.Aids.Tolls[way == 0 ? 0 : 1][arcs];
            Movers.Add(new Mover { Picture = seen, Glow = seen, OriginX = way == 0 ? 0 : seen.Width - 1, OriginY = seen.Height / 2, Turn = more, X = PlayerX, Y = feet, H = 12, Depth = feet + 0.5, Order = WorldRenderer.PlayerOrder, Id = 5 });
        }
        // For a blink the shield itself is there, before them, and gone again.
        double t = clock - shieldAt;
        if (t is < 0 or > 0.34) return;
        PixelCanvas shield = art.Item(Items.KiteShield);
        int side = Aside(player.Heading);
        double comes = Math.Min(1, t / 0.05), goes = Math.Clamp((t - 0.16) / 0.18, 0, 1);
        Movers.Add(new Mover { Picture = t < 0.07 ? art.Flash(shield) : shield, Glow = t < 0.12 ? shield : null, OriginX = shield.Width / 2, OriginY = shield.Height, X = PlayerX + side * (7 + 3 * comes), Y = feet + (player.Heading == Heading.North ? -1 : 2), H = 3 + (player.Heading == Heading.North ? 4 : 0) + 2 * comes, Clear = (float)goes, Order = WorldRenderer.PlayerOrder, Id = 7_699_400 });
    }

    // A glass or a rod in the hand; it says whether it was one.
    bool AddHeldAid(GameSession session, ushort item, FigurePose pose, double y, double h, double now)
    {
        if (item != Items.Spyglass && item != Items.DowsingRod) return false;
        Player player = session.Player;
        (int atX, int atY, bool behind) = art.Figures.Hand(player.Heading, pose);
        double aimX = session.Input.AimX - PlayerX, aimY = session.Input.AimY - PlayerY, turn;
        PixelCanvas[] looks;
        int originX, originY;
        if (item == Items.Spyglass)
        {
            (looks, originX, originY) = (art.Aids.Spyglass, 5, 4);
            turn = Math.Atan2(aimY, aimX);
        }
        else
        {
            (looks, originX, originY) = (art.Aids.Rod, 1, 4);
            if (now - dowsedAt is > DowseEvery or < 0) (dowsed, dowsedAt) = (Dowsing.Nearest(session.World, player.Body.X, player.Body.Y, Dowsing.Wanted(player.Bag, player.Slot)), now);
            // (It turns there by itself, and trembles the more the nearer it is; with nothing to find it hangs down.)
            double wants = Math.PI / 2, trembles = 0;
            if (dowsed is { } ore)
            {
                double dx = ore.X - PlayerX, dy = ore.Y - PlayerY, far = Math.Sqrt(dx * dx + dy * dy) / World.TS;
                (wants, trembles) = (Math.Atan2(dy, dx), DowseTrembles * Math.Clamp(1.2 - far / 9, 0, 1));
            }
            double off = Math.IEEERemainder(wants - rodTurn, 2 * Math.PI);
            rodTurn += off * (1 - Math.Exp(-DowseTurns * Math.Clamp(now - rodAt, 0, 0.1)));
            rodAt = now;
            turn = rodTurn + trembles * Math.Sin(now * 47);
        }
        (int way, double more) = Tilt(Math.Cos(turn), Math.Sin(turn));
        PixelCanvas look = looks[way == 0 ? 0 : 1];
        // (About the pixel that is in the hand; the one that points to the left is its mirror.)
        Movers.Add(new Mover
        {
            Picture = look, OriginX = way == 0 ? originX : look.Width - 1 - originX, OriginY = originY, Turn = more, X = PlayerX + atX, Y = y, H = h - atY + (item == Items.Spyglass ? 3 : 0), Depth = behind ? y - 0.1 : y + 0.1, Order = WorldRenderer.PlayerOrder, Id = 1,
        });
        return true;
    }
}
