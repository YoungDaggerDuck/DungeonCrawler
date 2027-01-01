// What the gleaner takes of somebody, and how it goes over to him (decision 0275; Scene.Foes.Wraiths.cs has the rest of him). Where his blade has met somebody one of their hearts comes out of them, flies to him in a bow, and is gone in his hood,
// and he is lit by it for a moment. While he holds out his hand a thread of it runs from them to the hand, with bright drops going along it, and lines on the floor draw in to where he stands. Of it there is one colour: what hearts are of.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>How long a heart is on its way to him, in seconds.</summary>
    const double HeartFlies = 0.62;

    static readonly Rgba[] Lives = [Rgba.Hex("#fff0e4"), Rgba.Hex("#ffa494"), Rgba.Hex("#ee4c56"), Rgba.Hex("#a8243e")];
    static readonly Rgba LifeLight = new(255, 84, 88);

    // Each heart on its way: to whom, from where, since when, how far out its bow goes, and how high up it began.
    readonly List<(int To, double X, double Feet, double At, double Bow)> taken = [];

    // How much of a reaping has gone over since the last heart did: one goes for so much of it.
    double reaped;
    const double HeartFor = 16;

    void AttachReaping(GameSession session) => session.Fighting.Drained += (who, from, much) =>
    {
        bool draws = Reap.Draws(who);
        if (draws && (reaped += much) < HeartFor) return;
        reaped = 0;
        if (taken.Count > 8) taken.RemoveAt(0);
        double side = ((taken.Count + who.Id) & 1) == 0 ? 1 : -1;
        taken.Add((who.Id, from.Body.X, from.Body.Y + from.Body.HalfH, session.Clock, side * fishChance.Between(0.24, 0.40)));
        if (!draws) Temple.Dust.Burst(from.Body.X, from.Body.Y + 2, 12, 52, 60, 0.45, Lives, 2, 4, shines: true);
    };

    void AddTaken(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int k = taken.Count - 1; k >= 0; k--)
        {
            (int to, double x0, double feet0, double at, double bow) = taken[k];
            double u = (clock - at) / HeartFlies;
            Mob? him = null;
            for (int i = 0; i < session.Mobs.All.Count && him == null; i++)
                if (session.Mobs.All[i].Id == to) him = session.Mobs.All[i];
            if (him == null || u >= 1)
            {
                taken.RemoveAt(k);
                if (him != null)
                {
                    // It is his.
                    Temple.Dust.Burst(him.Body.X, him.Body.Y + him.Body.HalfH - 2, 14, 34, 90, 0.55, Lives, 2, 6, shines: true);
                    flares.Add(new Flare(him.Body.X, him.Body.Y - 8, session.Clock, 0.34, 3.2, LifeLight));
                }
                continue;
            }
            if (u < 0) continue;
            // It hangs there for a moment, and then goes, faster and faster.
            double v = u * u * (1.7 - 0.7 * u), x1 = Num.Lerp(him.PreviousX, him.Body.X, between), feet1 = Num.Lerp(him.PreviousY, him.Body.Y, between) + him.Body.HalfH, dx = x1 - x0, dy = feet1 - feet0, out_ = bow * Math.Sin(Math.PI * v);
            double x = x0 + dx * v - dy * out_, feet = feet0 + dy * v + dx * out_ * 0.7, high = 15 + 6 * Math.Sin(Math.PI * Math.Min(1, u * 2.2)) * (1 - v) + 3 * v;
            double swells = 1 + 0.5 * Math.Max(0, 0.2 - u);
            PixelCanvas heart = art.Haunts.Heart;
            Movers.Add(new Mover { Picture = heart, Glow = heart, OriginX = heart.Width / 2, OriginY = heart.Height / 2, X = x, Y = feet + 2, H = high * swells, Order = 6, Id = 7_790_000 + k, ShadowWidth = 5 });
            Lights.Add(new MovingLight { X = x, Y = feet - 4, Reach = 1.7, Colour = LifeLight, Strength = 0.6 });
            if (v > 0.03)
                for (int n = 0; n < 2; n++) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-2.0, 2.0), Y = feet, H = high + fishChance.Between(-2.0, 2.0), VX = -dx * 0.2, VY = -dy * 0.2, VH = -6, Lasts = 0.34, Colour = Lives[1 + fishChance.Below(3)], Shines = true });
        }
    }

    // He holds out his hand, and what there is of somebody goes over into it.
    void Reaps(Mob mob, BlowKind blow, double x, double feet, double t, double clock, GameSession session, double between, ref FoePose pose)
    {
        double since = t - blow.Windup, wide = blow.Radius * World.TS;
        pose = since < 0 && t < 0.14 ? FoePose.Ready0 : ((int)Math.Floor(clock * 5) & 1) == 0 ? FoePose.Takes0 : FoePose.Takes1;
        if (since < 0)
        {
            // How far it will reach, before it does.
            double near = Math.Clamp(t / blow.Windup, 0, 1);
            Temple.Burning.Add(new TempleView.Laid(art.Takes.Round(Math.Max(3, wide * near)), x, feet, 0.10 + 0.12 * near));
            Temple.Burning.Add(new TempleView.Laid(art.Takes.Ring(wide), x, feet, 0.45 + 0.45 * near));
            return;
        }
        if (!Reap.Draws(mob))
        {
            pose = FoePose.Stand;
            return;
        }
        Temple.Burning.Add(new TempleView.Laid(art.Takes.Round(wide), x, feet, 0.15 + 0.03 * Math.Sin(clock * 9)));
        Temple.Burning.Add(new TempleView.Laid(art.Takes.Ring(wide), x, feet, 0.9));
        // All of it draws in to where he stands.
        for (int k = 0; k < 3; k++)
        {
            double v = (clock * 0.85 + k / 3.0) % 1;
            Temple.Burning.Add(new TempleView.Laid(art.Takes.Ring(Math.Max(4, wide * (1 - v * (0.55 + 0.45 * v)))), x, feet, 0.75 * Math.Sin(Math.PI * Math.Min(1, v * 1.15))));
        }
        (double hx, double hy) = HandOut(mob);
        if (Reap.Holds(mob, blow, session, session.Player)) Thread(Num.Lerp(session.Player.PreviousX, session.Player.Body.X, between), Num.Lerp(session.Player.PreviousY, session.Player.Body.Y, between) - 3, x + hx, feet + hy, clock);
        if (session.Company.Fights && session.Company.With is { } friend && Reap.Holds(mob, blow, session, friend)) Thread(friend.Body.X, friend.Body.Y - 3, x + hx, feet + hy, clock);
        Lights.Add(new MovingLight { X = x + hx, Y = feet + hy, Reach = 2.6, Colour = LifeLight, Strength = 0.75 + 0.1 * Math.Sin(clock * 17) });
    }

    // Where the hand is that he holds out, from where he stands, by which of his six sides is seen.
    static (double X, double Y) HandOut(Mob mob) => (mob.Heading, mob.Upward) switch { (Heading.South, _) => (-6, -15), (Heading.East, false) => (10, -17), (Heading.West, false) => (-11, -19), (Heading.North, _) => (6, -33), (Heading.East, true) => (12, -24), _ => (-9, -29) };

    // A thread from somebody to his hand, which sways, with bright drops on their way along it.
    void Thread(double x0, double y0, double x1, double y1, double clock)
    {
        double dx = x1 - x0, dy = y1 - y0, long_ = Math.Sqrt(dx * dx + dy * dy);
        if (long_ < 4) return;
        double nx = -dy / long_, ny = dx / long_;
        int many = (int)(long_ / 0.9);
        (double X, double Y) At(double u)
        {
            double sways = Math.Sin(Math.PI * u) * (5.5 * Math.Sin(clock * 4.2) + 2.6 * Math.Sin(clock * 7.1 + u * 9)) ;
            return (x0 + dx * u + nx * sways, y0 + dy * u + ny * sways - 4 * Math.Sin(Math.PI * u));
        }
        for (int k = 0; k <= many; k++)
        {
            double u = (double)k / many, runs = (u * 2.4 - clock * 2.2) % 1;
            if (runs < 0) runs += 1;
            (double px, double py) = At(u);
            // (A fine bright line with a darker one under it, and thicker in its middle.)
            Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py) + 1, Lives[3], 0.55));
            if (Math.Sin(Math.PI * u) > 0.55) Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py) - 1, Lives[2], 0.5));
            Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py), runs > 0.66 ? Lives[1] : Lives[2], runs > 0.66 ? 1 : 0.85));
        }
        for (int k = 0; k < 4; k++)
        {
            double u = (clock * 1.35 + k / 4.0) % 1;
            (double px, double py) = At(u * u * (1.6 - 0.6 * u));
            Temple.Lights.Add(new TempleView.Point(Math.Round(px) - 1, Math.Round(py) - 1, Lives[0], 1, 2));
            Temple.Lights.Add(new TempleView.Point(Math.Round(px) - 1, Math.Round(py) + 1, Lives[2], 0.9, 1));
        }
        if (fishChance.Below(3) == 0) Temple.Dust.Add(new Dust.Speck { X = x0 + fishChance.Between(-4.0, 4.0), Y = y0 + 8, H = fishChance.Between(4.0, 14.0), VX = dx * 0.5, VY = dy * 0.5, VH = 10, Lasts = 0.4, Colour = Lives[1 + fishChance.Below(3)], Shines = true });
    }

    // Ice breaks out of the floor all round one that has come up out of it: it is there at once, stands for a moment, and is gone.
    void IceOut(Mob mob, BlowKind blow, double x, double feet, double since)
    {
        if (since is < 0 or > 0.62) return;
        double wide = blow.Radius * World.TS;
        for (int k = 0; k < 19; k++)
        {
            bool inner = k >= 12;
            double own = Hash.Hash2(mob.Id, k, 0x1CE), turn = inner ? (k - 12) * Math.Tau / 7 + 0.4 : k * Math.Tau / 12, out_ = wide * (inner ? 0.52 : 0.90) * (0.94 + 0.12 * own);
            PixelCanvas spike = art.Haunts.Spike(inner ? 1 + (k & 1) : k & 1);
            double late = inner ? 0 : 0.035 + 0.03 * own, v = Math.Clamp((since - late) / 0.07, 0, 1) * Math.Clamp((0.58 - since) / 0.16, 0, 1);
            int hidden = (int)Math.Round(spike.Height * (1 - v));
            if (hidden >= spike.Height) continue;
            double sx = x + out_ * Math.Cos(turn), sy = feet + 0.66 * out_ * Math.Sin(turn);
            Movers.Add(new Mover { Picture = spike, Glow = spike, Dims = 0.45, OriginX = spike.Width / 2, OriginY = spike.Height, X = sx, Y = sy + 2 + hidden, H = 0, Sunk = hidden, Depth = sy + 2, Order = 3, Id = 7_791_000 + k, ShadowWidth = 0 });
            if (since < 0.05) Temple.Dust.Add(new Dust.Speck { X = sx, Y = sy, H = 2, VX = 26 * Math.Cos(turn), VY = 16 * Math.Sin(turn), VH = fishChance.Between(30.0, 80.0), Lasts = 0.45, Colour = SnowBits[k % 3], Shines = true });
        }
        Lights.Add(new MovingLight { X = x, Y = feet, Reach = 3.4, Colour = ColdLight, Strength = 0.8 * (1 - since / 0.62) });
    }

    // As one rushes, what one sees of it where it has just been: twice, and fainter.
    void Rushes(Mob mob, Picture picture, double x, double feet, double high)
    {
        for (int k = 1; k <= 3; k++)
            Movers.Add(new Mover { Picture = picture.Colour, Glow = picture.Glow, Dims = 0.5, Clear = (float)(0.48 + 0.14 * k), OriginX = picture.OriginX, OriginY = picture.OriginY, X = x - mob.Strikes.X * 7.5 * k, Y = feet - mob.Strikes.Y * 7.5 * k, H = high, Depth = feet - 1 - k, Order = 2, Id = 7_792_000 + mob.Id * 4 + k, ShadowWidth = 0 });
    }
}
