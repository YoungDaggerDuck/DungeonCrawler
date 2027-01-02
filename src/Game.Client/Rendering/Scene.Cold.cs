// What is seen of cold (decision 0282; Scene.cs is the hub): a snowball in the air, and the snow it is when it lands; an arrow with a shard of ice at its tip, and a flake or two that fall off it; and whoever has been hit by either, with ice at their feet for as long as they go slower.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] ColdTones = [Rgba.Hex("#ffffff"), Rgba.Hex("#dff4ff"), Rgba.Hex("#a9dcf6"), Rgba.Hex("#74b6e4")];

    // A ball of it, seven pixels across, lit from the upper left.
    static readonly Lazy<PixelCanvas> Snow = new(() => Sprites.Sprite(["..aab..", ".aaabb.", "aaabbbc", "aabbbcd", "abbbccd", ".bccdd.", "..ddd.."], new Pal { { 'a', "#ffffff" }, { 'b', "#dbeafb" }, { 'c', "#9fc0e8" }, { 'd', "#7397d0" } }));

    bool AddColdShot(GameSession session, Shot shot, double x, double y, double between)
    {
        switch (shot.Kind.Name)
        {
            case "snowball":
                PixelCanvas ball = Snow.Value;
                Movers.Add(new Mover { Picture = ball, OriginX = ball.Width / 2, OriginY = ball.Height / 2, X = x, Y = y, H = shot.HighAt((between - 1) * GameSession.Tick) + 8, Order = 5, Id = shot.Id, ShadowWidth = 5 });
                return true;
            case "ice-arrow":
                (int way, double turn) = Tilt(shot.DirX, shot.DirY);
                PixelCanvas arrow = art.Arrow(way, ToolArt.OfIce);
                (double asideX, double asideUp) = shot.Owner == session.Player ? FromTheBow(session.Player, shot, between) : (0, 0);
                Movers.Add(new Mover { Picture = arrow, OriginX = arrow.Width / 2, OriginY = arrow.Height / 2, X = x + asideX, Y = y, H = ArrowHigh + asideUp, Turn = turn, Order = 5, Id = shot.Id, ShadowWidth = 4 });
                if (fishChance.Below(4) == 0) Temple.Dust.Add(new Dust.Speck { X = x + asideX, Y = y, H = ArrowHigh + asideUp, VH = -6, Lasts = 0.45, Colour = ColdTones[fishChance.Below(3)] });
                return true;
        }
        return false;
    }

    // It is snow when it lands, and a splinter or two when it is ice.
    void ColdMeets(Shot shot)
    {
        if (shot.Kind.Name == "snowball") Temple.Dust.Burst(shot.X, shot.Y - 6, 12, 46, 40, 0.42, ColdTones, 2, 2);
        else if (shot.Kind.Name == "ice-arrow") Temple.Dust.Burst(shot.X, shot.Y - 6, 7, 60, 44, 0.34, ColdTones, 2, 1, shines: true);
    }

    // Ice round the feet of whoever is cold: five small blades of it, that grow short as it passes; and one falls off now and then.
    void AddChilled(GameSession session, double between)
    {
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (mob.ChilledFor <= 0 || !mob.Alive || OffScreen(mob.Body.X, mob.Body.Y)) continue;
            double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), foot = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, wide = mob.Body.HalfW + 1, left = Math.Min(1, mob.ChilledFor / 0.8);
            for (int i = 0; i < 5; i++)
            {
                int high = (int)Math.Ceiling((2 + Hash.Below((int)mob.Id, i, 0xC01D, 3)) * left);
                double at = Math.Round(x + (i - 2) * wide * 0.5), down = Math.Round(foot - 1 + (i is 0 or 4 ? -1 : i == 2 ? 1 : 0));
                for (int h = 0; h < high; h++) Temple.Lights.Add(new TempleView.Point(at, down - h, ColdTones[h == high - 1 ? 0 : 1 + (i + h) % 3], 1, 1, Lit: true));
                if (high > 2) Temple.Lights.Add(new TempleView.Point(at + 1, down, ColdTones[3], 1, 1, Lit: true));
            }
            if (fishChance.Below(14) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-wide, wide), Y = foot, H = fishChance.Between(4.0, 12.0), VH = -8, Lasts = 0.5, Colour = ColdTones[fishChance.Below(3)] });
        }
    }
}
