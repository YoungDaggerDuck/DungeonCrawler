// The old shell as a frame shows it (decision 0241; Scene.cs is the hub; Game.Sim's OldShells says what it is at): asleep it is a hill that breathes; knocked on, it has a head; and then it is up, and walks off through the rock, dust before it and glowcaps alight on its back, with whoever is up there sitting among them.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba ShellGlow = new(110, 226, 214);

    double shellHeard, shellKnocked = -9;

    // Where whoever is up on one climbed up from, and since when.
    (double X, double Y, double At) hillFrom;

    void AttachOldShells(GameSession session)
    {
        session.OldShells.Told += (moment, x, y, number) =>
        {
            double now = session.Clock, dx = x - session.Player.Body.X, dy = y - session.Player.Body.Y;
            bool close = dx * dx + dy * dy < 15 * 15 * World.TS * World.TS;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case ShellMoment.Knocks:
                    dust.Spark(x, y, 9);
                    dust.Burst(x, y - 6, 9, 60, 60, 0.6, StoneDust, 1, 3);
                    dust.Burst(x, y - 22, 9 + 5 * number, 50, 24, 1.1, MossBits, 2, 10);
                    if (close) (gulpShakes, gulpShakesBy) = (now, 0.4 + 0.3 * number);
                    shellKnocked = now;
                    break;
                case ShellMoment.Rises:
                    if (close) (gulpShakes, gulpShakesBy) = (now, 2.4);
                    for (int k = -3; k <= 3; k++) dust.Burst(x + 9 * k, y + 12 - Math.Abs(k) * 3, 12, 60, 60, 1.0, LoamTones, 2, 6);
                    dust.Burst(x, y - 30, 26, 70, 50, 1.2, MossBits, 2, 5);
                    bursts.Add((x, y - 24, now, 8, 1.4, ShellGlow));
                    break;
                case ShellMoment.Steps:
                    if (close) (gulpShakes, gulpShakesBy) = (now, 0.35);
                    dust.Burst(x - 16, y, 3, 26, 22, 0.5, LoamTones, 1, 4);
                    dust.Burst(x + 16, y, 3, 26, 22, 0.5, LoamTones, 1, 4);
                    break;
                case ShellMoment.Breaks:
                    Rgba[] rock = MapRock((ushort)number);
                    dust.Burst(x, y - 8, 9, 62, 80, 0.8, rock, 2, 6);
                    dust.Burst(x, y - 2, 4, 34, 24, 1.3, rock, 1, 6);
                    break;
                case ShellMoment.Comes or ShellMoment.Lies:
                    if (close) (gulpShakes, gulpShakesBy) = (now, 1.2);
                    for (int k = -3; k <= 3; k++) dust.Burst(x + 9 * k, y + 13 - Math.Abs(k) * 3, 7, 50, 34, 0.9, LoamTones, 2, 5);
                    break;
                case ShellMoment.Up:
                    hillFrom = (PlayerX, PlayerY + session.Player.Body.HalfH, now);
                    dust.Burst(x, y - 18, 8, 40, 30, 0.6, MossBits, 1, 4);
                    break;
                case ShellMoment.Down: dust.Settle(x, y + session.Player.Body.HalfH, 9, LoamTones, 0.4); break;
            }
        };
    }

    // What flies off a rock as it breaks: of its own tones.
    static Rgba[] MapRock(ushort wall) => Tiles.RockOf(wall) switch
    {
        Tiles.EarthWall => LoamTones, Tiles.BasaltWall => AshTones, _ => StoneDust,
    };

    void AddOldShells(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int k = 0; k < session.OldShells.All.Count; k++)
        {
            OldShell o = session.OldShells.All[k];
            if (!o.Here) continue;
            double x = Num.Lerp(o.PreviousX, o.AtX, between), y = Num.Lerp(o.PreviousY, o.AtY, between), since = o.Since + (between - 1) * GameSession.Tick;
            if (Math.Abs(x - PlayerX) > Rings.Ready * World.TS || Math.Abs(y - PlayerY) > Rings.Ready * World.TS) continue;
            OldShellPictures.Pose pose = ShellPose(o, since, clock);
            Picture look = art.OldShell.Of(o.Way, pose);
            bool up = o.Act is ShellAct.Stands or ShellAct.Walks or ShellAct.Rises or ShellAct.Lies;
            PixelCanvas shade = art.Shadow(62);
            Movers.Add(new Mover
            {
                Picture = look.Colour, Glow = look.Glow, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y, Depth = y + OldShells.HalfDeep - 1, Order = 1, Id = 7_680_000 + 8 * k, Broad = true,
                Cast = shade, CastX = -shade.Width / 2, CastY = 3 - shade.Height / 2,
            });
            double breath = 0.5 + 0.5 * Math.Sin(clock * 1.5);
            Lights.Add(new MovingLight { X = x, Y = y - 16, Reach = up ? 8.5 : 7.0, Colour = ShellGlow, Strength = up ? 0.86 : 0.66 + 0.14 * breath, HaloRadius = up ? 22 : 0, HaloHeight = 30 });
            if (up && fishChance.Below(9) == 0) dustOff(x, y);
            // It snores.
            if (o.Act == ShellAct.Sleeps && (clock >= shellHeard || clock < shellHeard - 9))
            {
                shellHeard = clock + 4.2;
                double dx = x - PlayerX, dy = y - PlayerY;
                if (dx * dx + dy * dy < 11 * 11 * World.TS * World.TS) Said.Add((Cues.ShellSnores, x, y, 0.7, 1.0));
                Temple.Dust.Burst(x, y + 13, 5, 14, 20, 1.4, PaleDust, 1, 5);
            }
        }

        void dustOff(double x, double y) => Temple.Dust.Burst(x + fishChance.Between(-22.0, 22.0), y - 26, 1, 8, -14, 1.4, CapDust, 1, 8, shines: true);
    }

    static OldShellPictures.Pose ShellPose(OldShell o, double since, double clock)
    {
        switch (o.Act)
        {
            case ShellAct.Sleeps: return Math.Sin(clock * 1.5) > 0.15 ? OldShellPictures.Pose.Breath : OldShellPictures.Pose.Sleep;
            // Knocked on, it puts out its head to see who that is; once more, and it has both eyes open.
            case ShellAct.Stirs:
                if (o.Knocked == 1) return since < 0.12 ? OldShellPictures.Pose.Sleep : since < 1.8 ? OldShellPictures.Pose.Peek : Math.Sin(clock * 1.5) > 0.15 ? OldShellPictures.Pose.Breath : OldShellPictures.Pose.Sleep;
                return since < 0.1 ? OldShellPictures.Pose.Peek : since < 3.6 ? clock % 2.3 < 0.16 ? OldShellPictures.Pose.Chew : OldShellPictures.Pose.Look : OldShellPictures.Pose.Peek;
            case ShellAct.Rises: return since < 0.8 ? OldShellPictures.Pose.Look : since < 1.5 ? OldShellPictures.Pose.Rise : OldShellPictures.Pose.Stand;
            case ShellAct.Lies: return since < 0.5 ? OldShellPictures.Pose.Rise : since < 1.3 ? OldShellPictures.Pose.Look : OldShellPictures.Pose.Peek;
            case ShellAct.Walks: return OldShellPictures.Pose.Walk + OldShellPictures.StepAt(o.Walked);
            default: return OldShellPictures.Pose.Stand;
        }
    }

    // Whoever is up on it: sitting among the glowcaps, a little behind its neck. They go wherever its back goes, a step of it at a time and just as far (OldShellPictures.Seat says how far, worked out from how it was made), and keep their head a little steadier than that. (They only went up and down at first, and he saw it at
    // once: "it moves more side to side fx than player does".)
    void AddHillRider(GameSession session, FigureLook look, OldShell o, double between)
    {
        double x = Num.Lerp(o.PreviousX, o.AtX, between), y = Num.Lerp(o.PreviousY, o.AtY, between), clock = session.Clock + (between - 1) * GameSession.Tick;
        (int wx, int wy) = o.Way switch { Heading.South => (0, 3), Heading.North => (0, -3), Heading.East => (4, 0), _ => (-4, 0) };
        (int sx, int sy) = o.Act == ShellAct.Walks ? art.OldShell.Seat(o.Way, OldShellPictures.StepAt(o.Walked)) : (0, 0);
        double low = o.Act == ShellAct.Rises ? 7 * (1 - Math.Clamp(o.Since / 1.5, 0, 1)) : 0;
        FigurePose pose = session.Clock % EyesShutEvery < EyesShutFor ? FigurePose.SitShut : FigurePose.Sit;
        Picture seat = art.Figure(look, o.Way, pose, pose, 0);
        PixelCanvas seen = Math.Abs(sx) >= 2 ? art.Leaning(seat.Colour, sx > 0 ? -1 : 1, seat.OriginY - 9) : seat.Colour;
        double px = x + wx + sx, py = y + wy, h = OldShells.BackHigh - 1 - sy - low;
        // Up they come in a hop, from where they stood.
        double u = (clock - hillFrom.At) / 0.30;
        if (u is >= 0 and < 1) (px, py, h) = (Num.Lerp(hillFrom.X, px, u), Num.Lerp(hillFrom.Y, py, u), h * u + 40 * u * (1 - u));
        Movers.Add(new Mover { Picture = seen, OriginX = seat.OriginX, OriginY = seat.OriginY, X = Math.Round(px), Y = py, H = Math.Round(h), Depth = y + OldShells.HalfDeep - 0.5, Order = WorldRenderer.PlayerOrder });
        (PlayerX, PlayerY) = (x, y - 5);
    }
}
