// How the gleaner lives off others (decision 0275; Scene.Foes.Wraiths.cs has the rest of him). He holds out a hand and something green gathers in it; a thread goes out of it, and takes hold of somebody. What it draws out of them goes along it to him, a swelling at a time. It sways while it is slack, and is
// drawn thin as it is stretched, which is how one sees that it is about to part; and it parts in the middle, and each end goes its own way. That is all there is: no ring, nothing on the floor. What his blade takes goes the same way, in three drops.
//
// The ice that breaks out of the floor round the white cloak is here too, and what one sees of a cloak that rushes.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Life, from the light in the middle of it to its dark edge.
    static readonly Rgba[] LifeTones = [Rgba.Hex("#f4ffdc"), Rgba.Hex("#9dff58"), Rgba.Hex("#3fd455"), Rgba.Hex("#126a3e")];
    static readonly Rgba LifeLight = new(140, 255, 110), UnderLife = Rgba.Hex("#0a3b2c");

    // How far one swelling of the thread is from the next, in art pixels, and how fast they go; how long a thread that has parted is still seen; and how long a drop is on its way.
    const double SwellsApart = 21, SwellsGo = 84, PartsFor = 0.30, DropFlies = 0.46;

    // A thread as it was last seen: where his hand was, where its other end was, how slack it was, when that was, and whether it had hold of anybody.
    readonly record struct Spun(double HandX, double HandY, double EndX, double EndY, double Slack, double At, bool Held);

    // Those out now, by whose each is and whom it holds; those that have parted; and drops on their way, to whom, from where, since when, and how far out each goes round.
    readonly Dictionary<int, Spun> spun = [];
    readonly List<Spun> parted = [];
    readonly List<(int To, double X, double Feet, double At, double Bow)> drops = [];

    void AttachReaping(GameSession session) => session.Fighting.Drained += (who, from, _) =>
    {
        if (Reap.Out(who)) return; // (that is seen on the thread)
        for (int k = 0; k < 3; k++)
        {
            if (drops.Count > 11) drops.RemoveAt(0);
            drops.Add((who.Id, from.Body.X, from.Body.Y + from.Body.HalfH, session.Clock + 0.055 * k, (k - 1) * 0.26));
        }
    };

    // Once a frame, after everybody: threads nobody holds any more part, and drops go on.
    void AddTaken(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        foreach ((int key, Spun was) in spun)
        {
            if (was.At == clock) continue;
            spun.Remove(key);
            if (clock - was.At > 0.2) continue;
            parted.Add(was with { At = clock });
            // Some of it comes down where it was.
            for (int k = 0; k < (was.Held ? 13 : 5); k++)
            {
                double u = fishChance.Between(0.0, 1.0);
                Temple.Dust.Add(new Dust.Speck { X = Num.Lerp(was.EndX, was.HandX, u), Y = Num.Lerp(was.EndY, was.HandY, u) + 10, H = 10, VX = fishChance.Between(-16.0, 16.0), VY = fishChance.Between(-9.0, 9.0), VH = fishChance.Between(6.0, 30.0), Lasts = fishChance.Between(0.3, 0.6), Colour = LifeTones[fishChance.Below(3)], Size = k < 3 ? 2 : 1, Weight = 110, Shines = true });
            }
        }
        for (int k = parted.Count - 1; k >= 0; k--)
        {
            Spun was = parted[k];
            double u = (clock - was.At) / PartsFor;
            if (u is < 0 or >= 1)
            {
                parted.RemoveAt(k);
                continue;
            }
            // Each end flies back to where it is held, and curls as it does.
            double back = 1 - (1 - u) * (1 - u);
            Thread(was, clock, was.Held ? 0.5 + 0.5 * back : back, 1, 1 - 0.8 * u, 7 * u);
            if (was.Held) Thread(was, clock, 0, 0.5 - 0.5 * back, 1 - 0.8 * u, 7 * u);
        }
        for (int k = drops.Count - 1; k >= 0; k--)
        {
            (int to, double x0, double feet0, double at, double bow) = drops[k];
            double u = (clock - at) / DropFlies;
            if (u < 0) continue;
            Mob? him = null;
            for (int i = 0; i < session.Mobs.All.Count && him == null; i++)
                if (session.Mobs.All[i].Id == to) him = session.Mobs.All[i];
            if (him == null || u >= 1)
            {
                drops.RemoveAt(k);
                if (him != null) flares.Add(new Flare(him.Body.X, him.Body.Y - 8, session.Clock, 0.26, 2.6, LifeLight));
                continue;
            }
            double x1 = Num.Lerp(him.PreviousX, him.Body.X, between), feet1 = Num.Lerp(him.PreviousY, him.Body.Y, between) + him.Body.HalfH, dx = x1 - x0, dy = feet1 - feet0;
            // (Its head, and five of where it has just been, each smaller.)
            for (int n = 5; n >= 0; n--)
            {
                double w = Math.Max(0, u - 0.035 * n), v = w * w * (1.8 - 0.8 * w), out_ = bow * Math.Sin(Math.PI * v), px = x0 + dx * v - dy * out_, py = feet0 + dy * v + dx * out_ - 13 - 5 * Math.Sin(Math.PI * v);
                int size = n == 0 ? 3 : n < 3 ? 2 : 1;
                Temple.Lights.Add(new TempleView.Point(Math.Round(px) - size / 2, Math.Round(py) - size / 2, LifeTones[n == 0 ? 1 : n < 4 ? 2 : 3], n == 0 ? 1 : 0.9 - 0.13 * n, size));
                if (n == 0) Temple.Lights.Add(new TempleView.Point(Math.Round(px) - 1, Math.Round(py) - 1, LifeTones[0], 1));
                if (n == 0) Lights.Add(new MovingLight { X = px, Y = py + 9, Reach = 1.3, Colour = LifeLight, Strength = 0.5 });
            }
        }
    }

    // He holds out his hand, and what there is of somebody goes over into it.
    void Reaps(Mob mob, BlowKind blow, double x, double feet, double high, double t, double clock, GameSession session, double between, ref FoePose pose)
    {
        double since = t - blow.Windup;
        pose = since < 0 && t < 0.14 ? FoePose.Ready0 : ((int)Math.Floor(clock * 5) & 1) == 0 ? FoePose.Takes0 : FoePose.Takes1;
        (double ox, double oy) = HandOut(mob, pose == FoePose.Takes1);
        double hx = x + ox, hy = feet - high + oy;
        if (since < 0)
        {
            // It gathers there: small lights come in from round about.
            double near = Math.Clamp(t / blow.Windup, 0, 1);
            for (int k = 0; k < 4; k++)
            {
                double v = (clock * 1.7 + k / 4.0) % 1, turn = k * Math.PI / 2 + clock * 2.4 + 1.8 * v, out_ = 13 * (1 - v) * (1 - v);
                Temple.Lights.Add(new TempleView.Point(Math.Round(hx + out_ * Math.Cos(turn)), Math.Round(hy + 0.8 * out_ * Math.Sin(turn)), LifeTones[v > 0.6 ? 1 : 2], near * Math.Min(1, 2.2 * v), v > 0.75 ? 1 : 2));
            }
            InHand(hx, hy, 0.6 + 2.2 * near, near, x, feet);
            return;
        }
        if (!Reap.Out(mob))
        {
            pose = FoePose.Stand;
            return;
        }
        if (!Reap.Draws(mob))
        {
            // On its way to whoever he is after, as far as it goes.
            Being to = session.Company.QuarryOf(mob, out _);
            (double ex, double ey) = Chest(to, between);
            double dx = ex - hx, dy = ey - hy, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), u = Math.Clamp(since / blow.Throws, 0, 1), goes = Math.Min(1, (blow.Radius * World.TS + 10) / far) * u * (2 - u);
            Holds(mob.Id * 2, new Spun(hx, hy, hx + dx * goes, hy + dy * goes, 0.4, clock, false), clock);
            Temple.Lights.Add(new TempleView.Point(Math.Round(hx + dx * goes) - 2, Math.Round(hy + dy * goes) - 1, LifeTones[1], 1, 4));
            Temple.Lights.Add(new TempleView.Point(Math.Round(hx + dx * goes) - 1, Math.Round(hy + dy * goes), LifeTones[0], 1, 2));
            InHand(hx, hy, 3, 1, x, feet);
            return;
        }
        if (Reap.Holds(mob, blow, session, session.Player)) Draws(mob.Id * 2, mob, blow, session.Player, hx, hy, clock, between);
        if (session.Company.Fights && session.Company.With is { } friend && Reap.Holds(mob, blow, session, friend)) Draws(mob.Id * 2 + 1, mob, blow, friend, hx, hy, clock, between);
        // Each time one gets there his hand is fuller for a moment.
        double comes = (clock * SwellsGo / SwellsApart) % 1;
        InHand(hx, hy, 2.6 + 1.5 * (1 - comes) * (1 - comes), 0.75 + 0.25 * (1 - comes), x, feet);
    }

    // The middle of somebody, as they are seen.
    static (double X, double Y) Chest(Being who, double between) => (Num.Lerp(who.PreviousX, who.Body.X, between), Num.Lerp(who.PreviousY, who.Body.Y, between) + who.Body.HalfH - 11);

    void Holds(int key, in Spun now, double clock)
    {
        spun[key] = now;
        Thread(now, clock, 0, 1, 1, 0);
    }

    // It is in somebody: the thread, what goes along it, and the end of it, which has three barbs and has hold of them.
    void Draws(int key, Mob mob, BlowKind blow, Being who, double hx, double hy, double clock, double between)
    {
        (double ex, double ey) = Chest(who, between);
        double far = Math.Sqrt((who.Body.X - mob.Body.X) * (who.Body.X - mob.Body.X) + (who.Body.Y - mob.Body.Y) * (who.Body.Y - mob.Body.Y)), slack = Math.Clamp(1 - far / (blow.Stretches * World.TS), 0, 1);
        // (Where it goes into them, on the side of them it comes from.)
        double way = Math.Atan2(ey - hy, ex - hx), beat = 1 - (clock * SwellsGo / SwellsApart) % 1;
        (ex, ey) = (ex - 5 * Math.Cos(way), ey - 4 * Math.Sin(way));
        Holds(key, new Spun(hx, hy, ex, ey, slack, clock, true), clock);
        for (int k = -1; k <= 1; k++)
            for (int n = 1; n <= 3; n++)
            {
                double turn = way + k * (0.60 + 0.16 * n), out_ = n * (0.95 + 0.20 * beat);
                Temple.Lights.Add(new TempleView.Point(Math.Round(ex + out_ * Math.Cos(turn)), Math.Round(ey + out_ * Math.Sin(turn)), LifeTones[n < 2 ? 0 : 1], 1));
            }
        Lights.Add(new MovingLight { X = ex, Y = ey + 9, Reach = 1.6, Colour = LifeLight, Strength = 0.42 + 0.22 * beat });
        Lights.Add(new MovingLight { X = (ex + hx) / 2, Y = (ey + hy) / 2 + 10, Reach = 1.5, Colour = LifeLight, Strength = 0.34 });
    }

    // What lies in his hand: a round of it with the light in its middle; and he is lit by it.
    void InHand(double hx, double hy, double wide, double much, double x, double feet)
    {
        int most = (int)Math.Ceiling(wide);
        for (int j = -most; j <= most; j++)
            for (int i = -most; i <= most; i++)
            {
                double far = Math.Sqrt(i * i + j * j) - wide;
                if (far > 0.25) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(hx) + i, Math.Round(hy) + j, LifeTones[far < -1.6 ? 0 : far < -0.7 || i + j < 0 ? 1 : 2], Math.Min(1, 0.35 + much)));
            }
        Lights.Add(new MovingLight { X = hx, Y = hy + 8, Reach = 1.6 + 0.9 * much, Colour = LifeLight, Strength = 0.7 * much });
        Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 1.9, Colour = LifeLight, Strength = 0.30 * much });
    }

    // The thread from somebody (0) to his hand (1), or a part of it. It is laid along whichever way is the longer, a pixel at a time, so that it is one clean line whichever way it runs: light above, dark under it, and where something goes along it, thicker, with the light in its middle.
    void Thread(in Spun at, double clock, double from, double to, double strength, double curls)
    {
        double dx = at.HandX - at.EndX, dy = at.HandY - at.EndY, far = Math.Sqrt(dx * dx + dy * dy);
        if (far < 3 || to - from < 0.01) return;
        bool across = Math.Abs(dx) >= Math.Abs(dy);
        int first = (int)Math.Round(across ? at.EndX : at.EndY), last = (int)Math.Round(across ? at.HandX : at.HandY), step = last >= first ? 1 : -1, many = Math.Abs(last - first);
        double sways = 0.6 + 6.5 * at.Slack + curls, hangs = 7 * at.Slack;
        int before = int.MinValue;
        for (int k = 0; k <= many; k++)
        {
            double u = (double)k / Math.Max(1, many);
            if (u < from || u > to) continue;
            double along = u * far, side = Math.Sin(Math.PI * u) * sways * Math.Sin(along * 0.16 - clock * 11), y = Num.Lerp(at.EndY, at.HandY, u) + 4 * u * (1 - u) * hangs, x = Num.Lerp(at.EndX, at.HandX, u);
            int a = first + k * step, b = (int)Math.Round(across ? y + side : x + side);
            // What goes along it.
            double swells = 0;
            if (at.Held && curls == 0)
            {
                double n = (along - clock * SwellsGo) / SwellsApart, off = (n - Math.Floor(n + 0.5)) * SwellsApart;
                swells = Math.Max(0, 1 - Math.Abs(off) / 5.2) * 4 * Math.Min(1, 6 * u);
            }
            int thick = (at.Slack < 0.14 ? 1 : at.Slack < 0.26 ? 2 : 3) + (int)Math.Round(swells), top = b - (thick - 1) / 2, bottom = top + thick - 1;
            // (So that there is no gap where it runs steeply.)
            if (before != int.MinValue && Math.Abs(b - before) > 1)
            {
                if (b > before) top = Math.Min(top, before + 1);
                else bottom = Math.Max(bottom, before - 1);
            }
            before = b;
            for (int c = top - 1; c <= bottom + 1; c++)
            {
                // (Over it lies a little of its light, and under it a little shade: so it stands off a bright meadow too.)
                bool beside = c < top || c > bottom;
                double v = bottom == top ? 0 : (double)(c - top) / (bottom - top);
                Rgba tone = c > bottom ? UnderLife : beside ? LifeTones[2] : thick >= 4 ? v < 0.2 ? LifeTones[1] : v < 0.65 ? LifeTones[0] : v < 0.9 ? LifeTones[1] : LifeTones[3] : thick == 3 ? v < 0.3 ? LifeTones[1] : v < 0.7 ? LifeTones[0] : LifeTones[3] : c == bottom && bottom > top ? LifeTones[3] : LifeTones[1];
                double much = strength * (c > bottom ? 0.42 : beside ? 0.34 : 1);
                Temple.Lights.Add(across ? new TempleView.Point(a, c, tone, much) : new TempleView.Point(c, a, tone, much));
            }
        }
    }

    // Where the hand is that he holds out, from where he stands, by which of his six sides is seen and in which of its two pictures.
    static (double X, double Y) HandOut(Mob mob, bool other) => (mob.Heading, mob.Upward) switch
    {
        (Heading.South, _) => (other ? -5 : -6, -7), (Heading.East, false) => (other ? 8 : 7, -8), (Heading.West, false) => (-15, other ? -14 : -13),
        (Heading.North, _) => (5, other ? -34 : -31), (Heading.East, true) => (16, other ? -25 : -23), _ => (-10, other ? -31 : -29),
    };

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
