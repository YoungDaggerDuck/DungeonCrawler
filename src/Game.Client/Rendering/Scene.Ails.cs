// What ails the player, as it is seen on them (decision 0256; Scene.cs is the hub; the rules are Game.Sim's Player.Ailments.cs, the signs beside the droplets Ui/MealsView.cs's): small flames on whoever burns, green bubbles off whoever is poisoned, and pale specks that sink about the feet of whoever is slowed. Few of each, and gone with it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba BurnLight = new(255, 142, 58);
    static readonly Rgba[] BurnBits = [Rgba.Hex("#fff0a8"), Rgba.Hex("#ffc65a"), Rgba.Hex("#ff8a2c")], PoisonBits = [Rgba.Hex("#c8f59a"), Rgba.Hex("#8fe36a"), Rgba.Hex("#5bb848")], SlowBits = [Rgba.Hex("#e2d4fa"), Rgba.Hex("#b8a2ee"), Rgba.Hex("#8d78d8")];

    // Where on them the flames sit, beside the middle of their feet and over it: a shoulder, the other side of the hip, the hair.
    static readonly (double X, double H)[] licks = [(-6, 11), (6, 6), (2, 19)];

    void AddAils(GameSession session, double clock)
    {
        Player player = session.Player;
        if (!player.Alive) return;
        double feet = PlayerY + player.Body.HalfH;
        long tick = session.TickNo;
        if (player.Ails(Ailment.Burns))
        {
            for (int i = 0; i < licks.Length; i++)
            {
                Picture lick = art.Lick((int)Math.Floor(clock * 10 + i * 1.3));
                Movers.Add(new Mover { Picture = lick.Colour, Glow = lick.Glow, OriginX = lick.OriginX, OriginY = lick.OriginY, X = PlayerX + licks[i].X, Y = feet, H = licks[i].H, Depth = feet + 0.4, Order = 4, Id = 90 + i });
            }
            if (tick % 5 == 0) Temple.Dust.Add(new Dust.Speck { X = PlayerX + fishChance.Between(-6.0, 6.0), Y = feet, H = fishChance.Between(8.0, 20.0), VX = fishChance.Between(-6.0, 6.0), VH = 26, Weight = 0, Lasts = 0.45, Colour = BurnBits[fishChance.Below(3)], Size = 1, Shines = true });
            Lights.Add(new MovingLight { X = PlayerX, Y = PlayerY, Reach = 2.5, Colour = BurnLight, Strength = 0.5 + 0.06 * Math.Sin(clock * 17) });
        }
        // (Bubbles come off their sides and over their head, never before the face.)
        if (player.Ails(Ailment.Poisoned) && tick % 7 == 0)
        {
            bool over = fishChance.Below(3) == 0;
            double side = fishChance.Below(2) == 0 ? -1 : 1;
            Temple.Dust.Add(new Dust.Speck { X = PlayerX + (over ? fishChance.Between(-5.0, 5.0) : side * fishChance.Between(7.0, 10.0)), Y = feet, H = over ? 24 : fishChance.Between(3.0, 18.0), VX = over ? 0 : side * 2, VH = 13, Weight = 0, Lasts = 0.8, Colour = PoisonBits[fishChance.Below(3)], Size = 1 + fishChance.Below(2), Shines = true });
        }
        // (They wade in it: specks that go round their feet, and sink.)
        if (player.Ails(Ailment.Slowed) && tick % 3 == 0)
        {
            double at = clock * 4.4 + fishChance.Below(3) * 2.09, out_ = fishChance.Between(6.0, 10.0);
            Temple.Dust.Add(new Dust.Speck { X = PlayerX + out_ * Math.Cos(at), Y = feet - 1 + 0.5 * out_ * Math.Sin(at), H = fishChance.Between(1.0, 6.0), VX = -11 * Math.Sin(at), VY = 6 * Math.Cos(at), VH = -3, Weight = 0, Lasts = 0.7, Colour = SlowBits[fishChance.Below(3)], Size = 1 + (fishChance.Below(3) == 0 ? 1 : 0), Shines = true });
        }
    }
}
