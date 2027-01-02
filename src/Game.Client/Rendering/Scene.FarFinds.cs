// What is seen of the things out of the far lands' chests (decision 0283; Scene.cs is the hub, Items.FarFinds.cs says what each does): a snowball off a sling, a ball of iron with smoke behind it, a disc that turns over as it flies, two sticks that go both ways; the lash of light, which is laid down along its
// line afresh each frame; a flash in the mirror; and the line that skates leave.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] CannonSmoke = [Rgba.Hex("#c4c0cc"), Rgba.Hex("#a09cae"), Rgba.Hex("#7e7a8e")], MuzzleTones = [Rgba.Hex("#fff2c0"), Rgba.Hex("#ffc45c"), Rgba.Hex("#ef7a34")];
    static readonly Rgba[] LashTones = [Rgba.Hex("#fbffff"), Rgba.Hex("#a6f7ee"), Rgba.Hex("#4fcfd8"), Rgba.Hex("#7a66d6")];
    static readonly Rgba MuzzleLight = new(255, 190, 110), LashLight = new(130, 236, 240);

    // How long the lash takes to go out, how long it is straight, and how long it is seen on its way back; and how far from the hand its handle ends, in art pixels.
    const double LashGoes = 0.075, LashStands = 0.055, LashBack = 0.15, LashFrom = 9;

    // Where the last mark of a skate was made.
    double skatedX, skatedY;
    int skated;

    void AttachFarFinds(GameSession session)
    {
        session.Flight.Mirrored += shot => Temple.Dust.Burst(shot.X, shot.Y - 8, 12, 62, 40, 0.34, ColdTones, 2, 2, shines: true);
        session.Flight.Met += (shot, _) =>
        {
            if (shot.Kind.Name == "slung-snow") Temple.Dust.Burst(shot.X, shot.Y - 6, 12, 46, 40, 0.42, ColdTones, 2, 2);
            else if (shot.Kind.Name == "cannon-shot")
            {
                Temple.Dust.Burst(shot.X, shot.Y - 6, 11, 74, 54, 0.40, CannonSmoke, 1, 3);
                Temple.Dust.Burst(shot.X, shot.Y - 6, 9, 96, 62, 0.24, MuzzleTones, 2, 1, shines: true);
            }
        };
    }

    // One of them in the air; it says whether this was one.
    bool AddFarFindShot(GameSession session, Shot shot, double between)
    {
        double x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between), clock = session.Clock + (between - 1) * GameSession.Tick;
        PixelCanvas look;
        int wide = 5;
        switch (shot.Kind.Name)
        {
            case "slung-snow": look = Snow.Value; break;
            case "cannon-shot":
                look = art.FarFinds.Ball;
                if (session.TickNo % 2 == 0) Temple.Dust.Add(new Dust.Speck { X = x - shot.DirX * 5, Y = y - shot.DirY * 5, H = 9, VX = fishChance.Between(-5.0, 5.0), VY = fishChance.Between(-4.0, 4.0), VH = 10, Lasts = 0.3, Colour = CannonSmoke[fishChance.Below(3)], Size = 1 });
                break;
            case "discus": (look, wide) = (art.FarFinds.Discus[(int)(clock * 26) & 7], 12); break;
            // (The one behind them is the blue one, whichever way it was aimed.)
            case "twin-stick": (look, wide) = (art.FarFinds.Sticks[((shot.Id & 1) << 3) + ((int)(clock * 24) & 7)], 9); break;
            default: return false;
        }
        Movers.Add(new Mover { Picture = look, OriginX = look.Width / 2, OriginY = look.Height / 2, X = x, Y = y, H = 9, Order = 5, Id = shot.Id, ShadowWidth = wide });
        return true;
    }

    // Once a frame, for what is used in the hand and what is worn.
    void AddFarFinds(GameSession session, double between)
    {
        Player player = session.Player;
        if (!player.Alive || player.Held.IsEmpty && !player.Bag.Has(Trick.Skates)) return;
        double since = player.SinceUse + between * GameSession.Tick;
        if (player.Held.Item == Items.LightLash && player.Struck is { Stroke: BlowStroke.Lash } blow) AddLash(player, blow, since);
        if (player.Held.Item == Items.HandCannon && since < 0.10) Muzzle(player, since);
        if (player.Skating && player.Striding) Scratches(player);
    }

    // Fire at the mouth of the cannon, for a moment, and the smoke that comes of it.
    void Muzzle(Player player, double since)
    {
        double far = Math.Sqrt(player.StruckX * player.StruckX + player.StruckY * player.StruckY);
        (double dx, double dy) = far < 1e-6 ? (0.0, 1.0) : (player.StruckX / far, player.StruckY / far);
        (double x, double y) = EndOf(player, FigurePose.Out, dx, dy, 15);
        Lights.Add(new MovingLight { X = x, Y = y, Reach = 4.5 * (1 - since / 0.10), Colour = MuzzleLight, Strength = 1 });
        for (int k = 0; k < 3; k++)
            Temple.Dust.Add(new Dust.Speck { X = x, Y = y + 9, H = 9, VX = dx * fishChance.Between(20.0, 90.0) + fishChance.Between(-22.0, 22.0), VY = dy * fishChance.Between(20.0, 90.0) + fishChance.Between(-14.0, 14.0), VH = fishChance.Between(4.0, 26.0), Lasts = since < 0.03 ? 0.14 : 0.5, Colour = (since < 0.03 ? MuzzleTones : CannonSmoke)[fishChance.Below(3)], Size = 2, Shines = since < 0.03 });
    }

    // A skate leaves a fine white line on the ice, a little to one side and then to the other, and a splinter or two.
    void Scratches(Player player)
    {
        double x = PlayerX, foot = PlayerY + player.Body.HalfH, dx = x - skatedX, dy = foot - skatedY, far = Math.Sqrt(dx * dx + dy * dy);
        if (far > 24) (skatedX, skatedY, far) = (x, foot, 0);
        for (double at = 1; at <= far; at++)
        {
            // (Each push goes out to a side, a long line that bends away from the last.)
            skated++;
            double u = at / far, push = skated / 26.0, side = (0.6 + 4.4 * (push - Math.Floor(push))) * (((int)Math.Floor(push) & 1) == 0 ? -1 : 1);
            Temple.Dust.Add(new Dust.Speck { X = skatedX + dx * u - dy / far * side, Y = skatedY + dy * u + dx / far * side, H = 0, Lasts = 1.4, Colour = ColdTones[1], Size = 1 });
            if (fishChance.Below(7) == 0) Temple.Dust.Add(new Dust.Speck { X = x, Y = foot, H = 1, VX = fishChance.Between(-18.0, 18.0), VY = fishChance.Between(-10.0, 10.0), VH = 26, Weight = 120, Lasts = 0.35, Colour = ColdTones[fishChance.Below(3)], Size = 1, Shines = true });
        }
        (skatedX, skatedY) = (x, foot);
    }

    // The lash: out of its handle and along the way it was aimed, a wave that runs out of it as it goes, straight at the end with a crack of light, and back. It is laid along whichever way is the longer, a pixel at a time, so that it is one clean line whichever way it goes: three pixels at the handle, one at its tip.
    void AddLash(Player player, BlowKind blow, double since)
    {
        if (since > LashGoes + LashStands + LashBack) return;
        double length = Math.Sqrt(player.StruckX * player.StruckX + player.StruckY * player.StruckY), dirX = length < 1e-6 ? 0 : player.StruckX / length, dirY = length < 1e-6 ? 1 : player.StruckY / length;
        (double x0, double y0) = EndOf(player, FigurePose.Out, dirX, dirY, LashFrom);
        double most = (blow.Reaches + blow.Radius) * World.TS - LashFrom - 2, goes = Math.Clamp(since / LashGoes, 0, 1), back = Math.Clamp((since - LashGoes - LashStands) / LashBack, 0, 1);
        double reach = most * (since < LashGoes ? 1 - (1 - goes) * (1 - goes) : 1 - back * back), wave = since < LashGoes ? 7.5 * (1 - goes) + 1.2 : 1.2 * (1 - back) + 5 * back, strength = 1 - 0.75 * back;
        bool across = Math.Abs(dirX) >= Math.Abs(dirY);
        int many = (int)Math.Round(reach * (across ? Math.Abs(dirX) : Math.Abs(dirY))), step = (across ? dirX : dirY) >= 0 ? 1 : -1, before = int.MinValue;
        for (int k = 0; k <= many; k++)
        {
            double u = (double)k / Math.Max(1, many), along = u * reach, aside = wave * Math.Sin(Math.PI * Math.Min(1, 1.15 * u)) * Math.Sin(along * 0.17 - since * 42);
            double x = x0 + dirX * along - dirY * aside, y = y0 + dirY * along + dirX * aside;
            int a = (int)Math.Round(across ? x0 : y0) + k * step, b = (int)Math.Round(across ? y : x), thick = u < 0.34 ? 3 : u < 0.78 ? 2 : 1, top = b - (thick - 1) / 2, bottom = top + thick - 1;
            if (before != int.MinValue && Math.Abs(b - before) > 1)
            {
                if (b > before) top = Math.Min(top, before + 1);
                else bottom = Math.Max(bottom, before - 1);
            }
            before = b;
            for (int c = top - 1; c <= bottom + 1; c++)
            {
                bool beside = c < top || c > bottom;
                Rgba tone = beside ? LashTones[3] : thick == 1 || c == top + (thick - 1) / 2 ? LashTones[0] : LashTones[c == top ? 1 : 2];
                double much = strength * (beside ? 0.42 : 1);
                Temple.Lights.Add(across ? new TempleView.Point(a, c, tone, much) : new TempleView.Point(c, a, tone, much));
            }
        }
        double tipX = x0 + dirX * reach, tipY = y0 + dirY * reach;
        for (int k = 0; k < 3; k++) Lights.Add(new MovingLight { X = Num.Lerp(x0, tipX, k / 2.0), Y = Num.Lerp(y0, tipY, k / 2.0) + 8, Reach = 2.4, Colour = LashLight, Strength = 0.7 * strength });
        // The crack at the end of it.
        if (since >= LashGoes && since < LashGoes + LashStands)
            for (int k = 0; k < 3; k++) Temple.Dust.Add(new Dust.Speck { X = tipX, Y = tipY + 8, H = 8, VX = dirX * 30 + fishChance.Between(-55.0, 55.0), VY = dirY * 30 + fishChance.Between(-38.0, 38.0), VH = fishChance.Between(-20.0, 40.0), Lasts = 0.24, Colour = LashTones[fishChance.Below(3)], Size = 1 + fishChance.Below(2), Shines = true });
    }
}
