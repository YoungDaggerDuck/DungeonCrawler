// What is on its way from the shooters there is only one of (decision 0247; Scene.Shooters.cs is the hub): the captain's bolt, with one pale line behind it, and whoever it carries, and what comes of it against the rock; a moth of light, whose tails draw two threads that run together behind
// it, with powder that sinks; the plate off the old shell, which goes in a bow from one to the next; and an arrow with silk on it, a thread all the way from the bow to it.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // Whoever hangs on a bolt: whom, which way it went in, since when and until when.
    readonly List<(int Mob, double DirX, double DirY, double At, double Until)> hanging = [];

    // Where one was brought against the rock: the edge of it on the screen, which way, and when.
    readonly List<(double X, double Y, double DirX, double DirY, double At, int Number)> crashes = [];

    // What a moth leaves in the air: from where it went which way, when, how far it got; and how far beside its line it began, as the bow is held.
    sealed class MothWake
    {
        public int Shot;
        public double X, Y, DirX, DirY, At, Far, Fast, AsideX, AsideUp;
    }
    readonly List<MothWake> wakes = [];

    // Where the plate has just been, on the screen, and when.
    readonly List<(double X, double Y, double At)> skimmed = [];

    // One of theirs on its way; it says whether this was one.
    bool AddShooterShot(GameSession session, Shot shot, double between)
    {
        int of = ShooterOf(shot.Kind.Name);
        if (of < 0) return false;
        double clock = session.Clock + (between - 1) * GameSession.Tick, x = Num.Lerp(shot.PreviousX, shot.X, between), y = Num.Lerp(shot.PreviousY, shot.Y, between);
        var player = shot.Owner as Player;
        FigurePose pose = player != null ? PoseFor(shot, player) : FigurePose.Out;
        if (shotLeft < shot.Id && player != null)
        {
            shotLeft = shot.Id;
            (double ex, double ey) = EndOf(player, pose, shot.DirX, shot.DirY, of == OfIron ? 17 : 12);
            if (of != OfShell) leavings.Add(new Leaving(ex, ey, shot.DirX, shot.DirY, clock, of));
            if (of == OfMoth && shot.Kind.Pierces) bursts.Add((ex, ey, clock, 4.2, 0.22, MothLight));
            if (of == OfIron) bursts.Add((ex, ey, clock, 2.6, 0.10, IronLight));
        }
        double flown = Math.Sqrt((x - shot.LegX) * (x - shot.LegX) + (y - shot.LegY) * (y - shot.LegY));
        (double asideX, double asideUp) = player != null && of != OfShell && shot.Caught == null ? AsideOf(player, shot, pose, flown) : (0, 0);
        int way = (int)Math.Round(Math.Atan2(shot.DirY, shot.DirX) * ToolArt.Ways / Math.Tau) + ToolArt.Ways;
        switch (of)
        {
            case OfIron: AddBolt(shot, x + asideX, y, ArrowHigh + asideUp, way, between, flown); break;
            case OfMoth when shot.Kind.Pierces: AddMoth(player, shot, pose, x + asideX, y, ArrowHigh + 1 + asideUp, flown, clock); break;
            case OfMoth:
                PixelCanvas ray = art.Shooters.Ray(way);
                Movers.Add(new Mover { Picture = ray, Glow = ray, OriginX = ray.Width / 2, OriginY = ray.Height / 2, X = x + asideX, Y = y, H = ArrowHigh + asideUp, Order = 5, Id = shot.Id });
                Shines_(x + asideX, y, 1.8, MothLight, 0.5);
                break;
            case OfShell: AddShell(shot, x, y, flown, clock); break;
            case OfSilk: AddSilk(shot, pose, x + asideX, y, ArrowHigh + asideUp, way, clock); break;
        }
        return true;
    }

    // How far beside its line a shot is seen, across and up, that has flown so far: beside as what it left is held beside whoever shot it, less and less (as FromTheBow for every other bow).
    (double X, double Up) AsideOf(Player player, Shot shot, FigurePose pose, double flown)
    {
        if (flown >= ComesOverBy) return (0, 0);
        (int handX, int handY, _) = art.Figures.Hand(Towards(shot.DirX, shot.DirY, player.Heading), pose);
        double x = handX, y = player.Body.HalfH + handY + ArrowHigh, along = x * shot.DirX + y * shot.DirY, left = StillAside(flown);
        return ((x - along * shot.DirX) * left, -(y - along * shot.DirY) * left);
    }

    static double StillAside(double flown)
    {
        double left = 1 - Math.Clamp((flown - ComesOverFrom) / (ComesOverBy - ComesOverFrom), 0, 1);
        return left * left * (3 - 2 * left);
    }

    // ---- the bolt ----

    void AddBolt(Shot shot, double x, double y, double h, int way, double between, double flown)
    {
        double depth = 0, long_ = Math.Min(62, flown - 6);
        if (shot.Caught is { } mob)
        {
            // It is in whom it carries, its head out at their other side.
            (x, y) = (Num.Lerp(mob.PreviousX, mob.Body.X, between) + shot.DirX * 7, Num.Lerp(mob.PreviousY, mob.Body.Y, between) + shot.DirY * 5);
            (depth, long_) = (y + mob.Body.HalfH + 0.6, Math.Min(46, shot.Carried));
        }
        PixelCanvas bolt = art.Shooters.Bolt(way);
        Movers.Add(new Mover { Picture = bolt, OriginX = bolt.Width / 2, OriginY = bolt.Height / 2, X = x, Y = y, H = h, Depth = depth, Order = 5, Id = shot.Id, ShadowWidth = 6 });
        // One pale line behind it, thin at its far end.
        for (int k = 0; k < (int)long_; k++)
        {
            double back = 9 + k, u = k / long_;
            for (int side = -1; side <= 1; side++)
            {
                if (side != 0 && u > 0.58) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x - shot.DirX * back - shot.DirY * side), Math.Round(y - h - shot.DirY * back + shot.DirX * side), metTones[OfIron][side == 0 ? 2 : side < 0 ? 1 : 0], (side == 0 ? 0.95 : 0.5) * (1 - 0.75 * u)));
            }
        }
    }

    // Brought against the rock: a crash, small clouds, chips that fall; and there they hang.
    void Nailed(GameSession session, in Nailing nail)
    {
        double now = session.Clock, x = nail.X + nail.DirX * 13, y = nail.Y + nail.DirY * 10 - 6;
        hanging.Add((nail.Mob, nail.DirX, nail.DirY, now, now + nail.For));
        crashes.Add((x, y, nail.DirX, nail.DirY, now, nail.Mob * 31 + (int)session.TickNo));
        meetings.Add(new Meeting(x, y, now, OfIron, nail.Mob, -nail.DirX * 1.4, -nail.DirY, 0.9, 6));
        bursts.Add((x, y, now, 2.6, 0.16, IronLight));
        Rgba[] rock = MapRock(session.World.GetTile(TileLayer.Wall, Num.FloorToInt((nail.X + nail.DirX * 14) / World.TS), Num.FloorToInt((nail.Y + nail.DirY * 14) / World.TS)));
        Temple.Dust.Burst(nail.X + nail.DirX * 8, nail.Y + nail.DirY * 8 + 4, 9, 58, 84, 0.9, rock, 3, 2);
        if (Math.Abs(x - PlayerX) + Math.Abs(y - PlayerY) < 260) Shaking(1.3, 0.14);
    }

    void AddHanging(GameSession session, double between, double clock)
    {
        for (int i = hanging.Count - 1; i >= 0; i--)
        {
            (int number, double dx, double dy, double at, double until) = hanging[i];
            Mob? mob = null;
            for (int k = 0; k < session.Mobs.All.Count && mob == null; k++)
                if (session.Mobs.All[k].Id == number) mob = session.Mobs.All[k];
            if (mob == null || clock >= until || clock < at - 1)
            {
                hanging.RemoveAt(i);
                // (It gives way: it falls to pieces, or they have torn themselves loose of it.)
                if (mob != null) Temple.Dust.Burst(mob.Body.X + dx * 9, mob.Body.Y + dy * 8, 4, 36, 44, 0.5, metTones[OfIron], 1, 3);
                continue;
            }
            // It shakes a moment, faster than one can count.
            double t = clock - at, shakes = t < 0.22 ? Math.Round(Math.Sin(t * 95) * (1 - t / 0.22)) : 0;
            int way = (int)Math.Round(Math.Atan2(dy, dx) * ToolArt.Ways / Math.Tau) + ToolArt.Ways;
            PixelCanvas bolt = art.Shooters.Bolt(way);
            double x = Num.Lerp(mob.PreviousX, mob.Body.X, between) + dx * 7 - dy * shakes, y = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + dy * 5 + dx * shakes;
            Movers.Add(new Mover { Picture = bolt, OriginX = bolt.Width / 2, OriginY = bolt.Height / 2, X = x, Y = y, H = ArrowHigh, Depth = y + mob.Body.HalfH + 0.6, Order = 5, Id = 7_780_000 + number % 8192 });
        }
        for (int i = crashes.Count - 1; i >= 0; i--)
        {
            (double x, double y, double dx, double dy, double at, int number) = crashes[i];
            double f = (clock - at) * 30;
            if (f is >= 9.5 or < -30) { crashes.RemoveAt(i); continue; }
            const int many = 8;
            for (int k = 0; k < many; k++)
            {
                double a = Math.Tau * (k + 0.5 * Hash.Hash2(number, k, 0x5E4)) / many, far = (3 + 9.5 * (1 - Math.Exp(-f / 2.6))) * 1.1 * (0.7 + 0.5 * Hash.Hash2(number, k, 0x5E5)), reach = (4.6 - 0.5 * f) * 1.1 * (0.7 + 0.5 * Hash.Hash2(number, k, 0x5E6));
                if (reach >= 0.8) Temple.Soft.Add(new TempleView.Laid(art.Shooters.Cloud((int)Math.Round(reach)), x + Math.Cos(a) * far - dx * 0.5 * f, y + Math.Sin(a) * far * 0.74 - dy * 0.5 * f - f * 0.3, 0.92));
            }
        }
    }

    // ---- the moth ----

    void AddMoth(Player? player, Shot shot, FigurePose pose, double x, double y, double h, double flown, double clock)
    {
        MothWake? wake = null;
        foreach (MothWake w in wakes)
            if (w.Shot == shot.Id) wake = w;
        if (wake == null)
        {
            double fast = shot.Kind.Speed * World.TS;
            (double besideX, double besideUp) = player != null ? AsideOf(player, shot, pose, 0) : (0, 0);
            wakes.Add(wake = new MothWake { Shot = shot.Id, X = shot.LegX, Y = shot.LegY, DirX = shot.DirX, DirY = shot.DirY, At = clock - flown / fast, Fast = fast, AsideX = besideX, AsideUp = besideUp });
        }
        wake.Far = flown;
        // It comes out of the bow, not out of whoever holds it: by as much ahead as its tails are long, less and less.
        double ahead = 27 * StillAside(flown);
        (x, y) = (x + shot.DirX * ahead, y + shot.DirY * ahead);
        PixelCanvas moth = art.Shooters.Moth(MothWay(shot.DirX, shot.DirY), ((int)(clock * 26) & 3) switch { 0 => 0, 2 => 2, _ => 1 }, ShooterPictures.MothSizes - 1);
        Movers.Add(new Mover { Picture = moth, Glow = moth, OriginX = moth.Width / 2, OriginY = moth.Height / 2, X = x, Y = y, H = h, Order = 5, Id = shot.Id, ShadowWidth = 12 });
        Shines_(x, y - 4, 3.6, MothLight, 0.8);
    }

    void AddWakes(double clock)
    {
        for (int i = wakes.Count - 1; i >= 0; i--)
        {
            MothWake w = wakes[i];
            if (clock - w.At - w.Far / w.Fast > 0.65 || clock < w.At - 1) { wakes.RemoveAt(i); continue; }
            // Two threads off the tips of its tails, that run together.
            for (int side = -1; side <= 1; side += 2)
            {
                bool begun = false;
                (double lastX, double lastY) = (0, 0);
                for (double gone = 24; gone < w.Far - 18; gone += 5)
                {
                    double age = clock - w.At - (gone + 22) / w.Fast;
                    if (age is < 0 or >= 0.30) { begun = false; continue; }
                    double off = side * (6.2 * (1 - age / 0.42) + 1.1 * Math.Sin(gone * 0.09 + w.Shot));
                    (double px, double py) = On(w, gone, off);
                    if (begun) Thin(lastX, lastY, px, py, ShooterPictures.Luna[age > 0.12 ? 2 : 3], 0.85 * (1 - age / 0.30));
                    (lastX, lastY, begun) = (px, py, true);
                }
            }
            // And powder.
            int first = Math.Max(0, (int)((clock - w.At - 0.62) * w.Fast / 9.6));
            for (int k = first; k * 9.6 < w.Far; k++)
            {
                double gone = 20 + k * 9.6 + 5 * Hash.Hash2(w.Shot, k, 0x5E7), age = clock - w.At - gone / w.Fast;
                if (age is <= 0 or >= 0.62 || gone > w.Far) continue;
                (double px, double py) = On(w, gone - 8 * age, (Hash.Hash2(w.Shot, k, 0x5E8) - 0.5) * 15);
                Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py + 26 * age * age), k % 4 == 0 ? ShooterPictures.Rose[1] : ShooterPictures.Luna[age < 0.2 ? 4 : age < 0.42 ? 3 : 2], 1 - age / 0.8, age < 0.26 ? 2 : 1));
            }
        }

        static (double X, double Y) On(MothWake w, double gone, double off)
        {
            double left = StillAside(gone);
            return (w.X + w.DirX * gone - w.DirY * off + w.AsideX * left, w.Y + w.DirY * gone + w.DirX * off * 0.9 - ArrowHigh - 1 - w.AsideUp * left);
        }
    }

    // ---- the plate ----

    void AddShell(Shot shot, double x, double y, double flown, double clock)
    {
        // From one to the next it goes in a bow, to one side and then to the other.
        double u = shot.LegLong < 1 ? 1 : Math.Clamp(flown / shot.LegLong, 0, 1), bow = 4 * u * (1 - u) * Math.Min(0.2 * shot.LegLong, 12) * ((shot.Skipped + shot.Bounced) % 2 == 0 ? -1 : 1);
        (x, y) = (x - shot.DirY * bow, y + shot.DirX * bow * 0.8);
        const double h = 10;
        PixelCanvas shell = art.Shooters.Shell((int)(clock * 95));
        Movers.Add(new Mover { Picture = shell, OriginX = shell.Width / 2, OriginY = shell.Height / 2, X = x, Y = y, H = h, Order = 5, Id = shot.Id, ShadowWidth = 12 });
        if (skimmed.Count == 0 || clock > skimmed[^1].At) skimmed.Add((x, y - h, clock));
        shellAt = (Math.Round(x), Math.Round(y - h), clock);
    }

    // Where the plate is seen just now, and when that was: nothing is laid over it.
    (double X, double Y, double At) shellAt;

    // One curved line behind it, broad where it is and thin where it was.
    void AddSkimmed(double clock)
    {
        const double lasts = 0.165, wide = 7.6, deep = 6.2;
        bool flies = shellAt.At == clock;
        while (skimmed.Count > 0 && (clock - skimmed[0].At > lasts || clock < skimmed[0].At - 1)) skimmed.RemoveAt(0);
        if (skimmed.Count < 2) return;
        (double left, double right, double top, double bottom) = (double.MaxValue, double.MinValue, double.MaxValue, double.MinValue);
        foreach ((double x, double y, _) in skimmed) (left, right, top, bottom) = (Math.Min(left, x), Math.Max(right, x), Math.Min(top, y), Math.Max(bottom, y));
        if (right - left > 140 || bottom - top > 140) return; // (it was put somewhere else at once)
        for (int py = (int)top - 3; py <= bottom + 3; py++)
            for (int px = (int)left - 3; px <= right + 3; px++)
            {
                double most = -1, sx = (px - shellAt.X) / wide, sy = (py - shellAt.Y) / deep;
                if (flies && sx * sx + sy * sy < 1) continue;
                for (int k = 1; k < skimmed.Count; k++)
                {
                    ((double ax, double ay, double aAt), (double bx, double by, double bAt)) = (skimmed[k - 1], skimmed[k]);
                    double dx = bx - ax, dy = by - ay, along = Math.Clamp(((px - ax) * dx + (py - ay) * dy) / Math.Max(dx * dx + dy * dy, 1e-6), 0, 1), ox = px - ax - dx * along, oy = py - ay - dy * along, v = 1 - (clock - aAt - (bAt - aAt) * along) / lasts, half = 0.45 + 1.9 * Math.Pow(Math.Clamp(v, 0, 1), 1.6);
                    if (v > most && ox * ox + oy * oy <= half * half) most = v;
                }
                if (most > 0) Temple.Lights.Add(new TempleView.Point(px, py, metTones[OfShell][most > 0.5 ? 2 : 1], 0.16 + 0.56 * most));
            }
    }

    // ---- the arrow with silk on it ----

    void AddSilk(Shot shot, FigurePose pose, double x, double y, double h, int way, double clock)
    {
        PixelCanvas arrow = art.Shooters.Silk(way);
        Movers.Add(new Mover { Picture = arrow, Glow = arrow, Dims = 0.35, OriginX = arrow.Width / 2, OriginY = arrow.Height / 2, X = x, Y = y, H = h, Order = 5, Id = shot.Id, ShadowWidth = 4 });
        if (shot.Owner is not Player player) return;
        // Its thread, all the way from the bow, that waves.
        (double fromX, double fromY) = EndOf(player, pose, shot.DirX, shot.DirY, 3);
        (double toX, double toY) = (x - shot.DirX * 7, y - h - shot.DirY * 7);
        double dx = toX - fromX, dy = toY - fromY, far = Math.Sqrt(dx * dx + dy * dy), v = Math.Clamp(1 - shot.Life / shot.Kind.Life, 0, 1);
        if (far < 6) return;
        (double lastX, double lastY) = (fromX, fromY);
        const int parts = 28;
        for (int k = 1; k <= parts; k++)
        {
            double w = k / (double)parts, wave = 3.4 * Math.Sin(w * 9 - clock * 26) * Math.Sin(Math.PI * w) * (0.4 + v), px = fromX + dx * w - dy / far * wave, py = fromY + dy * w + dx / far * wave + 3 * Math.Sin(Math.PI * w);
            Thin(lastX, lastY, px, py, ShooterPictures.Threads[w > 0.5 ? 3 : 2], 0.9);
            (lastX, lastY) = (px, py);
        }
    }
}
