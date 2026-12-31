// The five things that shoot which there is only one of, as a frame shows them (decision 0247; Scene.cs is the hub; Game.Sim's Flight.Nails.cs, Flight.Skips.cs, Player.Draws.cs and Sim/Kit say what happens). In files by subject:
//
//   Scene.Shooters.cs         what is in the hand while it is used, what is about the end of it, and what is seen where something is met
//   Scene.Shooters.Shots.cs   what is on its way: the bolt and whoever it carries, the moth and what it leaves in the air, the plate, the arrow with its thread
//   Scene.Shooters.Cranes.cs  the cranes of paper, and the webs on the ground
//
// They are seen as in the film of the trial the owner chose them by: one clear shape each, in few colours, soon gone. All of it is by the game's clock; nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba MothLight = new(150, 255, 210), PaperLight = new(255, 184, 86), SilkLight = new(206, 204, 240), IronLight = new(214, 220, 255), ShellLight = new(206, 236, 160);

    // What flies off where each of them meets somebody: from deep to pale, the last two its star.
    static readonly Rgba[][] metTones =
    [
        [Rgba.Hex("#7a80a0"), Rgba.Hex("#b8c0d8"), Rgba.Hex("#eef2fa"), Rgba.White],
        [Rgba.Hex("#3cab88"), Rgba.Hex("#7edcb4"), Rgba.Hex("#c2f6d8"), Rgba.White],
        [Rgba.Hex("#6c8c58"), Rgba.Hex("#a0bc70"), Rgba.Hex("#dcecaa"), Rgba.Hex("#fbffe0")],
        [Rgba.Hex("#f49a40"), Rgba.Hex("#ffcc6c"), Rgba.Hex("#fff0b4"), Rgba.White],
        [Rgba.Hex("#8c8aa8"), Rgba.Hex("#b4b2cc"), Rgba.Hex("#dcdaec"), Rgba.White],
    ];
    const int OfIron = 0, OfMoth = 1, OfShell = 2, OfPaper = 3, OfSilk = 4;

    // Somebody or something is met: where on the screen, since when, by which of them, how large it is seen and which way what flies off leans; and something has just left a hand.
    readonly record struct Meeting(double X, double Y, double At, int Of, int Number, double LeanX, double LeanY, double Large, int Many);
    readonly record struct Leaving(double X, double Y, double DirX, double DirY, double At, int Of);
    readonly List<Meeting> meetings = [];
    readonly List<Leaving> leavings = [];

    // Which shot was last seen to leave, and when the plate was last back in the hand.
    int shotLeft = -1;
    double shellBack = -9;

    /// <summary>How long after it was shot the captain's crossbow has a bolt on it again, for as long as it is held; how long it kicks; and for how long it is still seen when no other is to follow, in seconds.</summary>
    const double BoltLaidOn = 0.72, CrossbowKicks = 0.09, CrossbowSeen = 0.5, CranesThrown = 0.34, ShellCaught = 0.13;

    static int ShooterOf(string shot) => shot switch { "black-bolt" => OfIron, "moon-arrow" or "moon-moth" => OfMoth, "skimmer" => OfShell, "paper-crane" => OfPaper, "silk-arrow" => OfSilk, _ => -1 };

    void AttachShooters(GameSession session)
    {
        session.Flight.Met += (shot, being) =>
        {
            int of = ShooterOf(shot.Kind.Name);
            if (of < 0) return;
            double now = session.Clock;
            // On whoever is met, by their body; on rock, where it ended.
            (double x, double y) = being == null ? (shot.X, shot.Y - ArrowHigh) : (being.Body.X - shot.DirX * 3, being.Body.Y - 6 - shot.DirY * 3);
            bool moth = shot.Kind.Pierces;
            meetings.Add(new Meeting(x, y, now, of, shot.Id * 7 + shot.Struck.Count, being == null ? -shot.DirX * 1.4 : shot.DirX * 2.3, being == null ? -shot.DirY * 1.1 : shot.DirY * 1.9, being == null && !moth ? 0.7 : 1.0, moth ? 7 : 6));
            bursts.Add((x, y, now, moth ? 3.0 : 2.0, 0.14, of switch { OfIron => IronLight, OfMoth => MothLight, OfShell => ShellLight, _ => SilkLight }));
            if (being == null && of is OfIron or OfShell) Temple.Dust.Burst(shot.X, shot.Y - 6, 5, 52, 60, 0.5, RockIn(session, shot), 1, 3);
        };
        session.Flight.Nailed += nail => Nailed(session, nail);
        session.Flight.Home += shot =>
        {
            if (shot.Kind.Skips == 0) return;
            shellBack = session.Clock;
            (int handX, int handY, _) = art.Figures.Hand(session.Player.Heading, FigurePose.Out);
            meetings.Add(new Meeting(session.Player.Body.X + handX, session.Player.Body.Y + session.Player.Body.HalfH + handY, session.Clock, OfShell, shot.Id, 0, 0, 0.5, 4));
        };
        AttachCranes(session);
    }

    // The tones of the rock something ended against.
    static Rgba[] RockIn(GameSession session, Shot shot) => MapRock(session.World.GetTile(TileLayer.Wall, Num.FloorToInt((shot.X + shot.DirX * 6) / World.TS), Num.FloorToInt((shot.Y + shot.DirY * 6) / World.TS)));

    // ---- in the hand ----

    /// <summary>What is seen of the moth's bow, drawn so long, or so long after it was let go: whether both hands are drawn back or laying an arrow on, and the string; null once it is put away.</summary>
    static (bool Drawn, BowString String)? MothBowAt(double drawn, double since) =>
        drawn > 0 ? drawn < 0.16 ? (false, BowString.Nocked) : (true, BowString.Drawn) : since < StringFlies ? (true, BowString.Loosed) : since < BowSeen ? (true, BowString.Rests) : null;

    // The pose of whoever uses one of them that is no bow; null once it is put away.
    static FigurePose? ShooterPose(ItemKind held, double since, double lasts, bool goesOn) =>
        held.Trick == Trick.Cranes ? since < CranesThrown ? FigurePose.Bear : null
        : held.Id == Items.Skimmer ? since < Loosing ? FigurePose.Out : null
        : since < CrossbowSeen || goesOn && since < lasts + 0.1 ? FigurePose.Out : null;

    // The crossbow as it is so long after it was shot: with a bolt on it or not, and by how many of the sixteen ways its nose is up.
    PixelCanvas CrossbowNow(int way, Heading heading, double since) => art.Shooters.Crossbow(way - (since < CrossbowKicks ? SwingsRound(heading) : 0), since >= BoltLaidOn);

    // Where on the screen the end of what they hold is, so many pixels before the hand that holds it.
    (double X, double Y) EndOf(Player player, FigurePose pose, double dirX, double dirY, double before)
    {
        Heading heading = Towards(dirX, dirY, player.Heading);
        (int handX, int handY, _) = art.Figures.Hand(heading, pose);
        return (PlayerX + handX + dirX * before, PlayerY + player.Body.HalfH + handY + dirY * before);
    }

    static Heading Towards(double dirX, double dirY, Heading otherwise) =>
        Math.Abs(Math.Abs(dirX) - Math.Abs(dirY)) < 0.02 ? otherwise : Math.Abs(dirX) > Math.Abs(dirY) ? dirX > 0 ? Heading.East : Heading.West : dirY > 0 ? Heading.South : Heading.North;

    // Which pose they had as they let go of a shot: a bow is held out along where it points.
    static FigurePose PoseFor(Shot shot, Player player)
    {
        if (shot.Kind.Nails > 0 || shot.Kind.Skips > 0) return FigurePose.Out;
        int way = (int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) * ToolArt.Ways / Math.Tau);
        return FigurePose.Aim + PlaceOf((way + ToolArt.Ways) % ToolArt.Ways, Towards(shot.DirX, shot.DirY, player.Heading));
    }

    // While the moth's bow is drawn light gathers on it: motes in to its point from all round, and a small moth there, larger and clearer; and a spark as it is drawn full.
    void AddGathering(GameSession session)
    {
        Player player = session.Player;
        if (player.DrawnFor < 0.16 || player.SwallowedBy != 0) return;
        double dx = session.Input.AimX - player.Body.X, dy = session.Input.AimY - player.Body.Y, far = Math.Max(1e-6, Math.Sqrt(dx * dx + dy * dy)), clock = session.Clock, gone = player.DrawnFor - 0.16, full = Items.Of(player.Held.Item).FullAfter - 0.16;
        (dx, dy) = (dx / far, dy / far);
        (double x, double y) = EndOf(player, FigurePose.Aim + PlaceOf(WayTo(player, session.Input), player.Heading), dx, dy, 11);
        double w = Math.Min(1, gone / full);
        Shines_(x, y, 1.5 + 1.7 * w, MothLight, 0.25 + 0.6 * w);
        for (int k = 0; k < 7; k++)
        {
            double v = (gone * 1.7 + k / 7.0) % 1, a = Math.Tau * k / 7 + v * 2.6, reach = 21 * Math.Pow(1 - v, 1.2);
            if (gone + 0.02 > v / 1.7 && v < 0.94) Temple.Lights.Add(new TempleView.Point(Math.Round(x + reach * Math.Cos(a)), Math.Round(y + 0.84 * reach * Math.Sin(a)), ShooterPictures.Luna[v < 0.55 ? 3 : 4], 0.55 + 0.45 * v, v > 0.4 ? 2 : 1));
        }
        if (w > 0.3)
        {
            PixelCanvas small = art.Shooters.Moth(MothWay(dx, dy), ((int)(clock * 11) & 3) switch { 0 => 0, 2 => 2, _ => 1 }, w < 0.55 ? 0 : w < 0.8 ? 1 : 2);
            Temple.Soft.Add(new TempleView.Laid(small, x + dx * 3, y + dy * 3, Math.Min(1, 0.35 + 0.8 * (w - 0.3)), 1, true));
        }
        if (gone >= full && gone - full < 0.1) Star4(x + dx * 4, y + dy * 4, 11, ShooterPictures.Luna[4], Rgba.White);
    }

    static int MothWay(double dirX, double dirY) => (int)Math.Round(Math.Atan2(dirY, dirX) * ShooterPictures.MothWays / Math.Tau) + ShooterPictures.MothWays;

    // ---- what is met, and what has just left ----

    void AddMeetings(double clock)
    {
        for (int i = meetings.Count - 1; i >= 0; i--)
        {
            Meeting m = meetings[i];
            double f = (clock - m.At) * 30;
            if (f is >= 7.5 or < -30) { meetings.RemoveAt(i); continue; }
            if (f < 0) continue;
            Rgba[] tones = metTones[m.Of];
            if (f < 2) Star4(m.X, m.Y, (f < 1 ? 10 : 13) * m.Large, tones[^2], tones[^1]);
            double g = 1 + f, out_ = Math.Pow(g, 0.74);
            for (int k = 0; k < m.Many; k++)
            {
                if (f >= 7 - (int)(3 * Hash.Hash2(m.Number, k, 0x5E1))) continue;
                double a = Math.Tau * (k + 0.6 * Hash.Hash2(m.Number, k, 0x5E2)) / m.Many, fast = (4.0 + 3.4 * Hash.Hash2(m.Number, k, 0x5E3)) * m.Large;
                Temple.Lights.Add(new TempleView.Point(Math.Round(m.X + Math.Cos(a) * fast * out_ + m.LeanX * g), Math.Round(m.Y + Math.Sin(a) * fast * 0.8 * out_ + m.LeanY * g + 0.22 * g * g), tones[Math.Max(0, 2 - (int)f / 2)], 1, f < 2 ? 3 : f < 5 ? 2 : 1));
            }
        }
        for (int i = leavings.Count - 1; i >= 0; i--)
        {
            Leaving l = leavings[i];
            double t = clock - l.At, f = t * 30;
            if (f is >= 6 or < -30) { leavings.RemoveAt(i); continue; }
            Rgba[] tones = metTones[l.Of];
            if (f < (l.Of == OfMoth ? 2 : 1)) Star4(l.X, l.Y, l.Of switch { OfMoth => 13 - 4 * Math.Max(0, Math.Floor(f)), OfIron => 9, _ => 7 }, tones[^2], tones[^1]);
            if (l.Of != OfIron) continue;
            // What the captain's crossbow blows out of its way.
            for (int k = -1; k <= 1; k++)
            {
                double reach = 3.6 - 0.55 * f;
                if (reach >= 0.8) Temple.Soft.Add(new TempleView.Laid(art.Shooters.Cloud((int)Math.Round(reach)), l.X + l.DirX * (f * 2.6 - 2 + k) - l.DirY * k * (3 + 1.3 * f), l.Y + l.DirY * (f * 2.6 - 2 + k) + l.DirX * k * (3 + 1.3 * f), 0.9));
            }
        }
    }

    // A star of four points, so many pixels to each, its middle paler.
    void Star4(double x, double y, double arm, Rgba tone, Rgba middle)
    {
        const double thin = 0.52;
        int far = (int)Math.Ceiling(arm);
        (double cx, double cy) = (Math.Round(x), Math.Round(y));
        for (int j = -far; j <= far; j++)
            for (int i = -far; i <= far; i++)
            {
                double d = Math.Min(Math.Abs(i) * 2.6 + Math.Abs(j) * thin, Math.Abs(j) * 2.6 + Math.Abs(i) * thin);
                if (d < arm * thin) Temple.Lights.Add(new TempleView.Point(cx + i, cy + j, d < arm * thin * 0.55 ? middle : tone));
            }
    }

    // A thread one pixel broad between two places on the screen.
    void Thin(double x0, double y0, double x1, double y1, Rgba tone, double strength, bool lit = false)
    {
        int steps = Math.Max(1, (int)Math.Ceiling(Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0))));
        for (int k = 0; k < steps; k++) Temple.Lights.Add(new TempleView.Point(Math.Round(x0 + (x1 - x0) * k / steps), Math.Round(y0 + (y1 - y0) * k / steps), tone, strength, 1, lit));
    }
}
