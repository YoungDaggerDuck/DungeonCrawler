// A wand used (decision 0237; Scene.cs is the hub; the owner, 30 December 2026: "Make first wand thing shoot one shot instead, and make it much nicer both character using animation and 'shot' with particles and hit explosion", and then "maybe the
// first wand here shoots leaves. So a mini leaf particle effect and pulverize into greens leaves/dust on hit"). Whoever casts flicks the wand from over their shoulder to where they aim; it kicks a little, and while they go on they draw it back again, and small leaves whirl in to its end.
// One leaf leaves it, and whirls as it flies, with bits of leaf after it; where it hits it goes to pieces, and some of it clings to whom it hit. Hit again, they shed all of it at once. One that hits nothing is a leaf like any other in the end, and comes down as one.
//
// The rules are Game.Sim's (Flight.Cling). Nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba LeafShine = new(190, 250, 126);
    static readonly Rgba[] WandGreens = [Rgba.Hex("#f2fcc4"), Rgba.Hex("#cdec7c"), Rgba.Hex("#98d052"), Rgba.Hex("#66b03f"), Rgba.Hex("#418a3b"), Rgba.Hex("#2b6237")], WandDust = [Rgba.Hex("#cdec7c"), Rgba.Hex("#98d052"), Rgba.Hex("#66b03f"), Rgba.Hex("#66b03f"), Rgba.Hex("#418a3b")];

    // How far in front of the hand the end of a wand is, in pixels; how fast its leaf whirls, in a second; and how long it takes to go to pieces.
    const double WandTip = 9, Whirls = 19, BurstLasts = 0.32, BlastLasts = 0.42;

    // Where a leaf has gone to pieces: where, how high, since when, and whether all that clung to somebody flew off with it.
    readonly List<(double X, double Y, double H, double Since, bool Large)> leafBursts = [];

    // The wand in their hand as this frame has it: what is about its end is laid once everything else is.
    (FigurePose Pose, int Way, double Since, double Lasts, bool GoesOn)? wand;

    // Which leaf was seen to leave last, and the tick what clings was last looked after in.
    int leafLeft = -1;
    long leafTick;

    /// <summary>What a wand does in a hand, so long after it was used: the pose they have, and how many of the sixteen ways it is still behind the way it points; nothing once they have lowered it.</summary>
    public static (FigurePose Pose, int Behind)? CastAt(double since, double lasts, bool goesOn)
    {
        if (since < 0.035) return (FigurePose.Blow4, 2);
        if (since < 0.10) return (FigurePose.Blow6, 0);
        // It kicks, and comes back.
        if (since < 0.155) return (FigurePose.Blow4, 2);
        if (since < 0.21) return (FigurePose.Blow5, 1);
        if (since < 0.30) return (FigurePose.Out, 0);
        if (!goesOn) return since < 0.40 ? (FigurePose.Out, 0) : null;
        // They go on: back over the shoulder.
        double left = lasts - since;
        return left > 0.13 ? (FigurePose.Blow4, 2) : left > 0.06 ? (FigurePose.Blow2, 4) : (FigurePose.Blow1, 5);
    }

    // Which way round a swing goes from each side: from over the shoulder to where they look.
    static int SwingsRound(Heading heading) => heading == Heading.East ? 1 : -1;

    static bool IsWand(ItemKind item) => item.Shoots.Length > 0 && Shots.Named(item.Shoots) is { Magic: true };

    // Where the end of the wand in their hand is just now, and how high.
    (double X, double Y, double H) TipOf(Player player, FigurePose pose, int way)
    {
        (int atX, int atY, _) = art.Figures.Hand(player.Heading, pose);
        double turn = way * Math.PI / 8;
        return (PlayerX + atX + WandTip * Math.Cos(turn), PlayerY + player.Body.HalfH, -atY - WandTip * Math.Sin(turn));
    }

    // Light at its end as the leaf goes, and what whirls in to it before the next.
    void AddTip(GameSession session, FigurePose pose, int way, double since, double lasts, bool goesOn)
    {
        (double x, double y, double h) = TipOf(session.Player, pose, way);
        double clock = session.Clock;
        if (since < 0.09)
        {
            double u = since / 0.09;
            Star(Math.Round(x), Math.Round(y - h), 2 + (int)(3 * (1 - u)), WandGreens[0], 1 - 0.7 * u);
            Shines_(x, y - h, 2.4, LeafShine, 0.8 * (1 - u));
            return;
        }
        double gathers = goesOn ? Math.Clamp(1 - (lasts - since) / 0.26, 0, 1) : 0;
        if (gathers <= 0) return;
        // Bits of leaf, round and in, faster the nearer.
        for (int k = 0; k < 7; k++)
        {
            double own = Hash.Hash2(k, 5, 0x5BA1), u = (clock * 4.2 + own) % 1, a = own * 40 + k * 0.9 + 3.4 * u * u, far = 11 * (1 - u) + 1;
            double px = Math.Round(x + far * Math.Cos(a)), py = Math.Round(y - h + 0.9 * far * Math.Sin(a)), much = Math.Min(1, 0.3 + gathers) * Math.Min(1, 3 * u);
            Temple.Lights.Add(new TempleView.Point(px, py, WandGreens[k % 3 + 1], much));
            if (k % 3 != 0) Temple.Lights.Add(new TempleView.Point(px + (k % 2 == 0 ? 1 : 0), py + (k % 2 == 0 ? 0 : 1), WandGreens[k % 3 + 2], much));
        }
        int ball = gathers < 0.5 ? 1 : 2;
        Temple.Lights.Add(new TempleView.Point(Math.Round(x - ball / 2.0), Math.Round(y - h - ball / 2.0), WandGreens[0], gathers, ball));
        Shines_(x, y - h, 1.3 + 1.0 * gathers, LeafShine, 0.5 * gathers);
    }

    // The leaf on its way: it whirls, both ends of it draw their lines through the air, and bits of leaf come after it and are left behind.
    void AddLeaf(GameSession session, Shot shot, double x, double y, double clock)
    {
        // (It comes out of the wand, and not out of whoever holds that.)
        double gone = (x - PlayerX) * shot.DirX + (y - PlayerY) * shot.DirY, turn = clock * Whirls + shot.Id * 1.7, fast = shot.Kind.Speed * World.TS;
        Dust dust = Temple.Dust;
        if (leafLeft != shot.Id)
        {
            leafLeft = shot.Id;
            for (int k = 0; k < 6; k++)
                dust.Leaf(PlayerX + shot.DirX * 15, PlayerY + shot.DirY * 12, 9, shot.DirX * fishChance.Between(20.0, 130.0) + fishChance.Between(-46.0, 46.0), shot.DirY * fishChance.Between(20.0, 100.0) + fishChance.Between(-34.0, 34.0), fishChance.Between(-6.0, 46.0),
                    fishChance.Between(0.45, 0.85), WandGreens[k % 3 + 1], WandGreens[k % 3 + 3], k % 3 == 0 ? 2 : 1, 0.6);
        }
        if (gone is < 13 and > -20 && shot.Owner is Player) return;
        for (int j = 11; j >= 1; j--)
        {
            double back = 2.4 * j, a = turn - back / fast * Whirls;
            if (gone - back < 13) continue;
            for (int end = -1; end <= 1; end += 2)
                Temple.Lights.Add(new TempleView.Point(Math.Round(x - shot.DirX * back + end * 5.2 * Math.Cos(a)), Math.Round(y - 9 - shot.DirY * back + end * 4.7 * Math.Sin(a)), WandGreens[Math.Min(j / 3, 4)], (end > 0 ? 0.80 : 0.50) * (1 - j / 12.5)));
        }
        for (int k = 1; k <= 3; k++)
        {
            double back = 8 + 6.5 * k, off = (3.2 + 0.9 * k) * Math.Sin(clock * 13 + k * 2.1 + shot.Id);
            if (gone - back < 13) continue;
            Picture bit = art.LeafBits[(int)(clock * 15 + 2.3 * k) % art.LeafBits.Length];
            Movers.Add(new Mover { Picture = bit.Colour, Glow = bit.Colour, Dims = 0.3 + 0.12 * k, OriginX = bit.OriginX, OriginY = bit.OriginY, X = x - shot.DirX * back - shot.DirY * off, Y = y - shot.DirY * back + shot.DirX * off, H = 9, Order = 5, Id = 7_700_000 + shot.Id % 4096 * 8 + k });
        }
        int frame = (int)Math.Floor((turn - 0.2) / (Math.PI / 6) + 0.5) % art.LeafShots.Length;
        Picture leaf = art.LeafShots[frame];
        Movers.Add(new Mover { Picture = leaf.Colour, Glow = leaf.Colour, Dims = 0.15, OriginX = leaf.OriginX, OriginY = leaf.OriginY, X = x, Y = y, H = 9, Order = 5, Id = shot.Id, ShadowWidth = 7 });
        Shines_(x, y - 4, 2.7, LeafShine, 0.55);
        if (session.TickNo % 3 == 0)
            dust.Leaf(x - shot.DirX * 5, y - shot.DirY * 4, 9, shot.DirX * 34 + fishChance.Between(-26.0, 26.0), shot.DirY * 28 + fishChance.Between(-20.0, 20.0), fishChance.Between(-4.0, 18.0), fishChance.Between(0.5, 0.95), WandGreens[(int)(session.TickNo / 3 % 3) + 1], WandGreens[4], 1, 0.5);
    }

    void LeafEnds(double x, double y, double now, KitMoment how)
    {
        Dust dust = Temple.Dust;
        if (how == KitMoment.LeafFalls)
        {
            // As far as it goes: a leaf like any other, and it comes down.
            dust.Leaf(x, y, 9, fishChance.Between(-14.0, 14.0), fishChance.Between(-8.0, 8.0), 14, 1.9, WandGreens[2], WandGreens[4], 2, 0.5);
            return;
        }
        bool large = how == KitMoment.LeavesFly, wall = how == KitMoment.LeafBreaks;
        leafBursts.Add((x, y, 9, now, large));
        dust.Burst(x, y, large ? 30 : wall ? 8 : 15, large ? 120 : 74, large ? 84 : 62, large ? 0.55 : 0.42, WandDust, 2, 2);
        dust.Leaves(x, y, 9, large ? 20 : wall ? 5 : 8, large ? 210 : 130, large ? 70 : 46, large ? 1.5 : 1.1, WandGreens);
        bursts.Add((x, y - 6, now, large ? 5.4 : wall ? 2.4 : 3.2, large ? 0.40 : 0.26, LeafShine));
    }

    void AddLeaves(GameSession session, double between, double clock)
    {
        if (wand is { } held) AddTip(session, held.Pose, held.Way, held.Since, held.Lasts, held.GoesOn);
        wand = null;
        for (int k = leafBursts.Count - 1; k >= 0; k--)
        {
            (double x, double y, double h, double since, bool large) = leafBursts[k];
            double u = (clock - since) / (large ? BlastLasts : BurstLasts);
            if (u is >= 1 or < -1)
            {
                leafBursts.RemoveAt(k);
                continue;
            }
            Picture[] frames = large ? art.LeafBlasts : art.LeafBursts;
            // (The pale flash is there for a moment only, and what is left of it for longer.)
            int frame = u < 0.13 ? 0 : u < 0.30 ? 1 : u < 0.48 ? 2 : u < 0.66 ? 3 : u < 0.84 ? 4 : 5;
            Picture seen = frames[Math.Min(frame, frames.Length - 1)];
            Movers.Add(new Mover { Picture = seen.Colour, Glow = seen.Colour, Dims = Math.Clamp(0.1 + 0.8 * u, 0, 1), OriginX = seen.OriginX, OriginY = seen.OriginY, X = Math.Round(x), Y = Math.Round(y), H = h, Depth = y + 14, Order = 6, Id = 7_740_000 + k });
        }
        // What clings to whom it hit: three small leaves that tremble, and fall off one after the other as their time is up.
        bool once = leafTick != session.TickNo;
        leafTick = session.TickNo;
        for (int k = 0; k < session.Mobs.All.Count; k++)
        {
            if (session.Mobs.All[k] is not { Leafy: > 0, Alive: true } mob) continue;
            double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), foot = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, half = mob.Body.HalfW + 1, high = 5 + mob.Body.HalfW * 1.1;
            for (int n = 0; n < 3; n++)
            {
                double until = 0.18 * (n + 1), at = x + (Hash.Hash2(mob.Id, n, 0x5BA4) * 0.5 + n - 1.25) * 0.72 * half, up = 3 + (Hash.Hash2(mob.Id, n, 0x5BA5) * 0.6 + (n == 1 ? 0.4 : 0.0)) * high;
                if (mob.Leafy <= until)
                {
                    if (once && mob.Leafy > until - GameSession.Tick) Temple.Dust.Leaf(at, foot, up, fishChance.Between(-20.0, 20.0), fishChance.Between(0.0, 12.0), 22, 1.2, WandGreens[2], WandGreens[4], 1, 0.4);
                    continue;
                }
                Picture bit = art.LeafBits[(Hash.Below(mob.Id, n, 0x5BA6, 6) + (int)(clock * 9 + n * 0.4) % 2) % art.LeafBits.Length];
                Movers.Add(new Mover { Picture = bit.Colour, Glow = bit.Colour, Dims = 0.45, OriginX = bit.OriginX, OriginY = bit.OriginY, X = Math.Round(at), Y = foot, H = up, Depth = foot + 0.4, Order = 6, Id = 7_750_000 + mob.Id % 8192 * 4 + n });
            }
        }
    }
}
