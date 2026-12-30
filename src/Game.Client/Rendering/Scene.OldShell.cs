// The old shell as a frame shows it (decision 0229; Scene.cs is the hub; Game.Sim's OldShells says what it is at): asleep it is a hill that breathes; fed, it has a head; and then it is up, and walks off through the rock, dust before it and glowcaps alight on its back, with whoever is up there sitting among them.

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

    double shellHeard;

    void AttachOldShells(GameSession session)
    {
        session.OldShells.Told += (moment, x, y, number) =>
        {
            double now = session.Clock, dx = x - session.Player.Body.X, dy = y - session.Player.Body.Y;
            bool close = dx * dx + dy * dy < 15 * 15 * World.TS * World.TS;
            Dust dust = Temple.Dust;
            switch (moment)
            {
                case ShellMoment.Eats: dust.Burst(x, y - 6, 8, 30, 30, 0.5, CapDust, 1, 5, shines: true); break;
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
                case ShellMoment.Up or ShellMoment.Down: dust.Burst(x, y - 18, 8, 40, 30, 0.6, MossBits, 1, 4); break;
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
            Lights.Add(new MovingLight { X = x, Y = y - 16, Reach = up ? 8.5 : 5.2, Colour = ShellGlow, Strength = up ? 0.72 : 0.40 + 0.10 * breath, HaloRadius = up ? 22 : 0, HaloHeight = 30 });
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
            // Its head comes out, and it chews with its eyes shut.
            case ShellAct.Eats: return since < 0.35 && o.Fed == 1 ? OldShellPictures.Pose.Peek : (int)(since * 5) % 2 == 0 ? OldShellPictures.Pose.Chew : OldShellPictures.Pose.Look;
            case ShellAct.Looks: return clock % 3.7 < 0.22 ? OldShellPictures.Pose.Chew : OldShellPictures.Pose.Look;
            case ShellAct.Rises: return since < 0.8 ? OldShellPictures.Pose.Look : since < 1.5 ? OldShellPictures.Pose.Rise : OldShellPictures.Pose.Stand;
            case ShellAct.Lies: return since < 0.5 ? OldShellPictures.Pose.Rise : since < 1.3 ? OldShellPictures.Pose.Look : OldShellPictures.Pose.Peek;
            case ShellAct.Walks: return OldShellPictures.Pose.Walk + (int)(o.Walked / OldShells.Stride * OldShellPictures.Steps) % OldShellPictures.Steps;
            default: return OldShellPictures.Pose.Stand;
        }
    }

    // Whoever is up on it: sitting among the glowcaps, a little behind its neck, going up and down as it goes.
    void AddHillRider(GameSession session, FigureLook look, OldShell o, double between)
    {
        double x = Num.Lerp(o.PreviousX, o.AtX, between), y = Num.Lerp(o.PreviousY, o.AtY, between);
        (int wx, int wy) = o.Way switch { Heading.South => (1, 3), Heading.North => (1, -4), Heading.East => (7, 1), _ => (-7, 1) };
        double sways = o.Act == ShellAct.Walks ? Math.Round(1.1 * Math.Cos(4 * Math.PI * (o.Walked / OldShells.Stride))) : 0;
        double low = o.Act == ShellAct.Rises ? 7 * (1 - Math.Clamp(o.Since / 1.5, 0, 1)) : 0;
        FigurePose pose = session.Clock % EyesShutEvery < EyesShutFor ? FigurePose.SitShut : FigurePose.Sit;
        Picture seat = art.Figure(look, o.Way, pose, pose, 0);
        Movers.Add(new Mover { Picture = seat.Colour, OriginX = seat.OriginX, OriginY = seat.OriginY, X = x + wx, Y = y + wy, H = OldShells.BackHigh - sways - low, Depth = y + OldShells.HalfDeep - 0.5, Order = WorldRenderer.PlayerOrder });
        (PlayerX, PlayerY) = (x, y - 5);
    }
}
