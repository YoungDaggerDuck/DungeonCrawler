// The cranes of lantern paper as a frame shows them, and the silk of the bow of two legs (decision 0247; Scene.Shooters.cs is the hub; Game.Sim's Kit.Cranes.cs says what the cranes do). Cranes beat their wings as they go round, light from within; one that dives draws a line of
// light after it, and where it strikes it unfolds, a sheet of light creased in eight, and what is left of it comes down in scraps. Silk lies in a few threads round the legs of whoever it holds.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Where cranes have unfolded, on the screen, and when.
    readonly List<(double X, double Y, double At)> unfolded = [];

    // How long each stage of it is seen, in seconds.
    const double SheetFor = 0.038;

    void AttachCranes(GameSession session) => session.Kit.Told += (moment, x, y, more) =>
    {
        double now = session.Clock;
        switch (moment)
        {
            case KitMoment.CranesUp:
                (int handX, int handY, _) = art.Figures.Hand(session.Player.Heading, FigurePose.Bear);
                leavings.Add(new Leaving(session.Player.Body.X + handX, session.Player.Body.Y + session.Player.Body.HalfH + handY, 0, -1, now, OfPaper));
                bursts.Add((x, y - 6, now, 3.0, 0.3, PaperLight));
                break;
            case KitMoment.CraneUnfolds:
                unfolded.Add((x, y - 7, now));
                bursts.Add((x, y - 5, now, 4.0, 0.30, PaperLight));
                Scraps(x, y, 5, 60, more);
                break;
            case KitMoment.CraneFolds:
                Scraps(x, y + 10, 2, 16, more);
                break;
        }
    };

    // Bits of lantern paper that come down as leaves do.
    void Scraps(double x, double y, int many, double fast, int number)
    {
        for (int k = 0; k < many; k++)
        {
            double a = Math.Tau * (k + 0.4 * fishChance.Between(0.0, 1.0)) / many;
            Temple.Dust.Leaf(x + 6 * Math.Cos(a), y + 5 * Math.Sin(a), 9, fast * Math.Cos(a), fast * 0.7 * Math.Sin(a), fishChance.Between(4.0, 26.0), fishChance.Between(0.7, 1.1), ShooterPictures.Paper[(k + number) % 2 + 3], ShooterPictures.Paper[2], 1, 0.9);
        }
    }

    void AddCranes(GameSession session, double between, double clock)
    {
        for (int k = 0; k < session.Kit.Cranes.Count; k++)
        {
            PaperCrane c = session.Kit.Cranes[k];
            double x = Num.Lerp(c.PreviousX, c.X, between), y = Num.Lerp(c.PreviousY, c.Y, between), h = Num.Lerp(c.PreviousH, c.H, between);
            bool dives = c.Dives >= 0, west = dives ? c.ToX < c.FromX : c.X - c.PreviousX < 0;
            PixelCanvas seen;
            if (dives)
            {
                // Its beak goes before it, and light after it: where it was in the last few hundredths of a second.
                double down = Math.Atan2(y - h - (c.PreviousY - c.PreviousH), Math.Abs(x - c.PreviousX) + 1e-6), since = c.Dives + (between - 1) * GameSession.Tick;
                seen = art.Shooters.Dive((int)Math.Round(down * ToolArt.Ways / Math.Tau) + ToolArt.Ways, west);
                (double lastX, double lastY) = (x, y - h);
                for (int n = 1; n <= 8; n++)
                {
                    double v = (since - n * 0.014) / Kit.DiveLasts;
                    if (v < 0) break;
                    double e = v * v * (1.6 - 0.6 * v), px = c.FromX + (c.ToX - c.FromX) * e, py = c.FromY + (c.ToY - c.FromY) * e - (c.FromH + (7 - c.FromH) * e + 13 * Math.Sin(Math.PI * e) * (1 - 0.4 * e));
                    for (int side = 0; side < (n < 5 ? 2 : 1); side++) Thin(lastX, lastY + side, px, py + side, ShooterPictures.Paper[n < 5 ? 3 : 2], 0.72 - 0.08 * n);
                    (lastX, lastY) = (px, py);
                }
            }
            else
            {
                h += 1.6 * Math.Sin(clock * 7.5 + 2 * c.Place);
                seen = art.Shooters.Crane(((int)(clock * 15) + c.Place & 3) switch { 0 => 0, 2 => 2, _ => 1 }, west);
            }
            Movers.Add(new Mover { Picture = seen, Glow = seen, OriginX = seen.Width / 2, OriginY = seen.Height / 2, X = x, Y = y, H = h, Order = 5, Id = 7_790_000 + c.Place, ShadowWidth = 8 });
            Shines_(x, y - 6, 2.1, PaperLight, 0.5);
        }
        for (int i = unfolded.Count - 1; i >= 0; i--)
        {
            (double x, double y, double at) = unfolded[i];
            int stage = (int)Math.Floor((clock - at) / SheetFor);
            if (stage >= ShooterPictures.SheetStages || stage < -30) { unfolded.RemoveAt(i); continue; }
            if (stage >= 0) Temple.Soft.Add(new TempleView.Laid(art.Shooters.Sheet(stage), Math.Round(x), Math.Round(y), ShooterPictures.SheetThere(stage), 1));
        }
    }

    // Silk round the legs of whoever an arrow with silk on it has hit: a few threads, that tighten as they pull.
    void AddBound(GameSession session, double between, double clock)
    {
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            Mob mob = session.Mobs.All[k];
            if (mob.BoundFor <= 0 || !mob.Alive || OffScreen(mob.Body.X, mob.Body.Y)) continue;
            double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), foot = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, wide = mob.Body.HalfW + 2 + 0.7 * Math.Sin(clock * 21 + mob.Id), there = Math.Min(1, mob.BoundFor / 0.35);
            for (int m = 0; m < 3; m++) Thin(x - wide, foot - 6 + 2.4 * m + (m & 1), x + wide, foot - 5 + 2.4 * m - (m & 1), ShooterPictures.Threads[m == 1 ? 3 : 2], 0.9 * there, lit: true);
        }
    }

    void AddShooters(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        AddGathering(session);
        AddCranes(session, between, clock);
        AddBound(session, between, clock);
        AddChilled(session, between);
        AddHanging(session, between, clock);
        AddWakes(clock);
        AddSkimmed(clock);
        AddMeetings(clock);
    }
}
