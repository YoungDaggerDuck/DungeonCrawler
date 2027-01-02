// What is fired and thrown from the shore's chests (decision 0168; Scene.Finds.cs is the hub): a pirate's gun, its fire and its smoke and the five small balls that fly out of it; and the harpoon, always with its head away from whoever threw it, its line running out behind it and hanging a little, home as it went out.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] SmokeTones = [Rgba.Hex("#d9d6e0"), Rgba.Hex("#b4b0c2"), Rgba.Hex("#8f8ba2")];
    static readonly Rgba GunFire = new(255, 190, 96), CordTone = Rgba.Hex("#d8c39a"), CordShade = Rgba.Hex("#8f7752");

    // The last ball seen, so that each shot smokes once; and where and when the gun was last fired, and which way.
    int lastBall;
    (double X, double Y, int Way, double At) fired = (0, 0, 0, -9);

    // Shots of the shore's own; it says whether this was one.
    bool AddShoreShot(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), clock = session.Clock + (between - 1) * GameSession.Tick;
        if (shot.Kind.Many > 1)
        {
            if (shot.Id > lastBall)
            {
                lastBall = shot.Id;
                if (clock - fired.At is > 0.1 or < 0) Fires(session, shot, clock);
            }
            // A dark ball with a gleam on it, and the way it has come.
            for (int k = 3; k > 0; k--) Temple.Lights.Add(new TempleView.Point(x - shot.DirX * 3.4 * k, y - 7 - shot.DirY * 3.4 * k, SmokeTones[0], 0.42 - 0.11 * k, 1));
            Temple.Lights.Add(new TempleView.Point(x - 1, y - 8, Rgba.Hex("#33364a"), 1, 2));
            Temple.Lights.Add(new TempleView.Point(x - 1, y - 8, Rgba.Hex("#e8ecf4"), 1, 1));
            return true;
        }
        if (!shot.Kind.Reels) return false;
        double ax = x - PlayerX, ay = y - PlayerY, far = Math.Sqrt(ax * ax + ay * ay);
        (int way, double turn) = far < 2 ? Tilt(shot.DirX, shot.DirY) : Tilt(ax, ay);
        if (art.Tool(Items.Harpoon, way, false) is not { } iron) return true;
        Movers.Add(new Mover { Picture = iron, OriginX = ToolArt.Middle, OriginY = ToolArt.Middle, X = x, Y = y, H = 7, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = 8 });
        // The line: a pixel for each two of its way, hanging between the hand and the butt of it, slacker the nearer it is.
        int many = (int)Math.Min(far, 200);
        double slack = Math.Max(0, 9 - far * 0.05) * (shot.Bounced > 0 ? 0.35 : 1), fromX = PlayerX + (far > 0.1 ? ax / far * 6 : 0), fromY = PlayerY - 8;
        for (int n = 0; n < many; n++)
        {
            double u = (n + 0.5) / many, lx = fromX + (x - fromX) * u, ly = fromY + (y - 7 - fromY) * u + slack * 4 * u * (1 - u) + 0.8 * Math.Sin(u * 9 - clock * 22) * (1 - u);
            Temple.Lights.Add(new TempleView.Point(lx, ly, n % 4 < 2 ? CordTone : CordShade, 1, 1, true));
        }
        return true;
    }

    // A gun goes off: fire at its mouth, smoke that rolls out ahead of it and hangs, a kick of dust at the feet.
    void Fires(GameSession session, Shot shot, double clock)
    {
        double aimX = session.Input.AimX - PlayerX, aimY = session.Input.AimY - PlayerY, far = Math.Max(1, Math.Sqrt(aimX * aimX + aimY * aimY)), dx = aimX / far, dy = aimY / far;
        // (At the mouth of the gun as it is held, and not beside it: a long one reaches farther.)
        (double x, double y) = EndOf(session.Player, FigurePose.Out, dx, dy, session.Player.Held.Item == Items.LongGun ? 18 : 14);
        fired = (x, y, GullArt.WayOf(dx, dy), clock);
        for (int k = 0; k < 16; k++)
            Temple.Dust.Add(new Dust.Speck
            {
                X = x + fishChance.Between(-2.0, 2.0), Y = y + 7 + fishChance.Between(-2.0, 2.0), H = 7, VX = dx * fishChance.Between(12.0, 74.0) + fishChance.Between(-10.0, 10.0), VY = dy * fishChance.Between(12.0, 74.0) + fishChance.Between(-8.0, 8.0), VH = fishChance.Between(3.0, 17.0),
                Lasts = fishChance.Between(0.35, 0.95), Colour = SmokeTones[fishChance.Below(3)], Size = 1 + fishChance.Below(3), Weight = 0,
            });
        Temple.Dust.Burst(PlayerX - dx * 5, PlayerY + 9, 5, 22, 22, 0.4, SandMotes, 2, 4);
    }

    // The fire itself is there for the blink of an eye.
    void AddFlash(double clock)
    {
        double t = clock - fired.At;
        if (t is < 0 or > 0.085) return;
        PixelCanvas flash = art.Finds.Flash(fired.Way, t < 0.045 ? 0 : 1);
        double turn = fired.Way * 2 * Math.PI / GullArt.Ways;
        Temple.InAir.Add(new TempleView.Laid(flash, fired.X + 4 * Math.Cos(turn), fired.Y + 4 * Math.Sin(turn), 1));
        Shines_(fired.X, fired.Y + 6, 4.6, GunFire, 1.1 * (1 - t / 0.12), 18);
    }
}
