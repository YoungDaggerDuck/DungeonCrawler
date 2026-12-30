// The roof of the mother lode as a frame shows it (decision 0231; Scene.cs is the hub; Game.Sim's Sites.Roof.cs says what comes down and when): grit that runs down from it, stones whose shadow is seen before they are, and the moment it is down, when the dust stands in the first light that ever fell there.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba[] Grit = [new(116, 128, 168), new(152, 164, 200), new(84, 96, 140), new(196, 204, 226)];
    static readonly Rgba[] DayDust = [new(206, 202, 190), new(232, 226, 206), new(168, 170, 182), new(140, 148, 176)];

    static readonly Rgba RoofWarns = new(196, 206, 238);

    // From how high a stone comes down.
    const double RoofHigh = 240;

    // For how long dust still stands in the light where a roof has come down, and where.
    double roofDown = -99, roofGrit;
    (double X, double Y) roofAt;

    // Where stones have struck of late, and when: a puff of dust each.
    readonly List<(double X, double Y, double At)> roofPuffs = [];

    void AttachRoof(GameSession session)
    {
        session.Sites.Told += (moment, x, y, number) =>
        {
            double now = session.Clock;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case SiteMoment.RoofGroans:
                    (gulpShakes, gulpShakesBy) = (now, 0.5 + 0.12 * number);
                    for (int k = 0; k < 3 + number; k++) Trickle(x + fishChance.Between(-90.0, 90.0), y + fishChance.Between(-60.0, 60.0), 7);
                    break;
                case SiteMoment.RoofStone:
                    dust.Burst(x, y, 10, 60, 60, 0.7, Grit, 2, 3);
                    roofPuffs.Add((x, y, now));
                    if (Math.Abs(x - PlayerX) + Math.Abs(y - PlayerY) < 160) (gulpShakes, gulpShakesBy) = (now, 0.9);
                    break;
                case SiteMoment.RoofGives: (gulpShakes, gulpShakesBy) = (now, 1.6); break;
                case SiteMoment.RoofFalls:
                    (gulpShakes, gulpShakesBy) = (now, 4.4);
                    (roofDown, roofAt) = (now, (x, y));
                    for (int k = 0; k < 150; k++) dust.Burst(x + fishChance.Between(-96.0, 96.0), y + fishChance.Between(-70.0, 50.0), 2, 60, 90, 2.6, k % 3 == 0 ? DayDust : Grit, 3, 6);
                    break;
            }
        };
    }

    // Grit that runs down from the roof in a thread.
    void Trickle(double x, double y, int many)
    {
        for (int k = 0; k < many; k++)
            Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-1.5, 1.5), Y = y, H = 120 + 11 * k, VH = -40, Weight = 260, Lasts = 1.5, Colour = Grit[fishChance.Below(Grit.Length)], Size = 1 });
    }

    void AddRoof(GameSession session, double clock)
    {
        for (int k = 0; k < session.Sites.Falling.Count; k++)
        {
            SiteStone stone = session.Sites.Falling[k];
            if (stone.For < 0) continue;
            double u = Math.Clamp(stone.For / Sites.StoneFallsFor, 0, 1);
            Picture look = art.RoofStones[Hash.Below((int)stone.X, (int)stone.Y, 0x570, art.RoofStones.Length)];
            // Its shadow is there before it is, small and faint, and closes as it comes.
            Movers.Add(new Mover { Picture = look.Colour, OriginX = look.OriginX, OriginY = look.OriginY, X = stone.X, Y = stone.Y, H = RoofHigh * (1 - u * u * u), Order = 6, Id = 7_695_000 + k, ShadowWidth = 4 + (int)(12 * u) });
            if (Math.Abs(stone.X - PlayerX) + Math.Abs(stone.Y - PlayerY) < 90) AddRound(stone.X, stone.Y - 1, Sites.StoneReach, Sites.StoneReach * 0.6, u, 0, RoofWarns);
        }
        for (int k = roofPuffs.Count - 1; k >= 0; k--)
        {
            (double x, double y, double at) = roofPuffs[k];
            double t = (clock - at) / 0.7;
            if (t is < 0 or > 1) roofPuffs.RemoveAt(k);
            else for (int i = -1; i <= 1; i++) Temple.Soft.Add(new TempleView.Laid(art.Dusts.Puff(3.5 + 4 * t, k + i + 1), x + i * (4 + 9 * t), y - 2 - 5 * t + (i == 0 ? -2 : 0), 0.62 * (1 - t)));
        }
        for (int k = 0; k < session.Sites.Roofs.Count; k++)
        {
            SiteRoof roof = session.Sites.Roofs[k];
            if (roof.Gives < 0 || clock < roofGrit) continue;
            // It shakes more and more, and grit runs down everywhere.
            roofGrit = clock + 0.10;
            (gulpShakes, gulpShakesBy) = (clock, 0.8 + 1.6 * roof.Gives / Sites.GivesFor);
            Trickle(PlayerX + fishChance.Between(-170.0, 170.0), PlayerY + fishChance.Between(-110.0, 110.0), 5);
        }
        // And in the end the dust stands in the light, for some time.
        double since = clock - roofDown;
        if (since is >= 0 and < 5.2)
            // It rolls out over the whole floor, so that for a moment nothing is to be seen; then it lifts, and there is the light.
            for (int k = 0; k < 96; k++)
            {
                double u = (since - 0.004 * (k % 24)) / (2.0 + 0.03 * Hash.Below(k, 3, 0xD057, 100)), ax = (Hash.Below(k, 1, 0xD057, 200) - 100) / 100.0, ay = (Hash.Below(k, 2, 0xD057, 200) - 100) / 100.0;
                if (u is < 0 or > 1) continue;
                double out_ = 0.72 + 0.5 * Math.Sqrt(u);
                Temple.Soft.Add(new TempleView.Laid(art.Dusts.Puff(9 + 11 * Math.Sqrt(u), k), roofAt.X + ax * 118 * out_ + 5 * Math.Sin(u * 4 + k), roofAt.Y + ay * 78 * out_ - 26 * u, 0.86 * Math.Pow(1 - u, 1.3)));
            }
        if (since is < 0 or > 14 || clock < roofGrit) return;
        roofGrit = clock + 0.05 + 0.02 * since;
        Temple.Dust.Add(new Dust.Speck
        {
            X = roofAt.X + fishChance.Between(-74.0, 74.0), Y = roofAt.Y + fishChance.Between(-50.0, 34.0), H = fishChance.Between(6.0, 70.0), VX = fishChance.Between(-4.0, 4.0), VH = -fishChance.Between(3.0, 9.0), Lasts = fishChance.Between(2.4, 4.4),
            Colour = DayDust[fishChance.Below(2)], Size = 1, Shines = since > 1.5,
        });
    }
}
