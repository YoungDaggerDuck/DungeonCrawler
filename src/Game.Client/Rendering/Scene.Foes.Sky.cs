// The hare with antlers and the small cloud as a frame shows them (decision 0269; Scene.Foes.cs is the hub): hops this way and that, a kick, a glide on two small wings and how that ends; a cloud that leans as it goes, its rain and the splashes of it, and what comes down when it has gone dark. Rain out of
// a bottle is the same rain.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How high the cloud is over its shadow.
    const double CloudFlies = 20;

    static readonly Rgba BoltLight = new(255, 240, 190);
    static readonly Rgba[] RainTones = [Rgba.Hex("#8cc8f4"), Rgba.Hex("#c8ecff"), Rgba.Hex("#a8dcf8")], BoltTones = [Rgba.Hex("#fffbe0"), Rgba.Hex("#ffe680"), Rgba.Hex("#ffb834")];
    static readonly Rgba[] HareBits = [Rgba.Hex("#e09c62"), Rgba.Hex("#fff0d2"), Rgba.Hex("#7cd0ba")], MistBits = [Rgba.Hex("#f0f7fb"), Rgba.Hex("#d0dfec"), Rgba.Hex("#a8bcd8")], ScorchBits = [Rgba.Hex("#fffbe0"), Rgba.Hex("#ffe680"), Rgba.Hex("#8a7458")];

    void AttachSky(GameSession session)
    {
        session.Flight.CameDown += splash =>
        {
            if (splash.Kind.Name != "rain-bottle") return;
            Temple.Dust.Burst(splash.X, splash.Y, 16, 60, 70, 0.5, RainTones, 1, 4);
            Temple.Dust.Burst(splash.X, splash.Y, 10, 30, 40, 0.9, MistBits, 2, 5);
        };
    }

    void AddHare(Mob mob, GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, high = 0, aside = 0;
        bool dying = mob.State == MobState.Dying;
        if (dying && Goes(mob, x, feet, t)) return;
        HopKind hops = mob.Kind.Hops!;
        double hop = mob.HopFor + (between - 1) * GameSession.Tick, air = (hop - hops.Squats) / hops.Air;
        FoePose pose = FoePose.Stand;
        if (dying) pose = FoePose.Down0 + Math.Min(3, (int)(t / 0.10));
        else if (mob.State == MobState.Glides)
        {
            // Up on its wings, which beat for all they are worth; and the last of it is a fall.
            double u = Math.Clamp(t / Glide.Air, 0, 1);
            high = Glide.High * (u < 0.7 ? Math.Sin(Math.PI * u / 1.4) : 1 - Math.Pow((u - 0.7) / 0.3, 2));
            pose = u > 0.82 ? FoePose.Fly2 : (int)(t * 18) % 2 == 0 ? FoePose.Other0 : FoePose.Fly1;
        }
        else if (mob.Dazed)
        {
            pose = FoePose.Other1;
            if (mob.MindFor > Glide.Lies - 0.06) Temple.Dust.Settle(x, feet, 7, PaleDust, 0.35);
        }
        else if (mob.State == MobState.Attack && mob.Blow is { } blow)
        {
            double since = t - blow.Windup;
            if (since < 0) (pose, aside) = (t < 0.10 ? FoePose.Ready0 : FoePose.Ready, t > blow.Windup - 0.16 ? (int)(clock * 30) % 2 == 0 ? 0.5 : -0.5 : 0);
            else if (since < blow.Leaps) (pose, high) = (since < blow.Leaps * 0.55 ? FoePose.Strike0 : FoePose.Strike1, 44 * since / blow.Leaps * (1 - since / blow.Leaps));
            else pose = FoePose.Strike1;
        }
        else if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs) pose = FoePose.Hurt;
        else if (mob.HopFor >= 0)
        {
            if (air < 0) pose = FoePose.Ready0;
            else if (air < 1) (pose, high) = (air < 0.35 ? FoePose.Fly0 : air < 0.7 ? FoePose.Fly1 : FoePose.Fly2, 34 * air * (1 - air));
        }
        // (It is still, and then its ears go.)
        else if ((clock * 0.7 + mob.Id * 0.3) % 1 < 0.12) pose = FoePose.Walk0;

        Picture picture = art.Foe(Creatures.Wolpertinger).Of(dying ? Heading.South : mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = high > 14 ? 8 : high > 4 ? 10 : 13 });
        if (!dying) Stars(mob, x, feet, clock, art.Foe(Creatures.Wolpertinger).Top + 1, 8);
        if (mob.State == MobState.Glides && fishChance.Below(4) == 0) Temple.Dust.Add(new Dust.Speck { X = x + fishChance.Between(-5.0, 5.0), Y = feet, H = high + 8, VX = fishChance.Between(-8.0, 8.0), Lasts = 0.8, Weight = 30, Colour = HareBits[2], Size = 1 });
    }

    void AddCloudlet(Mob mob, GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH, high = CloudFlies + 1.6 * Math.Sin(clock * 2.1 + mob.Id), aside = 0;
        bool dying = mob.State == MobState.Dying, strikes = mob.State == MobState.Attack && mob.Blow is not null;
        BlowKind blow = Blows.Named(mob.Kind.Blow)!;
        double ready = strikes ? Math.Clamp(t / blow.Windup, 0, 1) : 0, since = t - blow.Windup;
        FoePose pose;
        if (dying)
        {
            int at = (int)(t / 0.14);
            if (at > 3) return;
            pose = FoePose.Down0 + at;
            if (fishChance.Below(2) == 0) Temple.Dust.Burst(x, feet - 12, 2, 22, 24, 0.8, MistBits, 2, 5);
        }
        else if (strikes)
        {
            pose = t < 0.16 ? FoePose.Ready0 : since < 0 ? FoePose.Ready : since < 0.22 ? FoePose.Strike0 : since < 0.4 ? FoePose.Ready0 : FoePose.Stand;
            // It swells, and shakes, before it lets go; and as it does it drops.
            if (since is > -0.5 and < 0) aside = (int)(clock * 34) % 2 == 0 ? 0.6 : -0.6;
            high += since < 0 ? 5 * ready : since < 0.3 ? 5 - 9 * Math.Sin(Math.PI * since / 0.3) : 0;
        }
        else if (mob.State == MobState.Stagger) pose = FoePose.Hurt;
        else pose = Goes(mob) ? (int)(clock * 2.4) % 2 == 0 ? FoePose.Walk0 : FoePose.Walk1 : FoePose.Stand;

        // (Right over somebody it has its face to us: to a side only as it is on its way.)
        bool near = Math.Abs(mob.Body.X - session.Player.Body.X) + Math.Abs(mob.Body.Y - session.Player.Body.Y) < 2.2 * World.TS;
        Picture picture = art.Foe(Creatures.Drizzle).Of(dying || near || strikes ? Heading.South : mob.Heading, pose);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, StruckLeft(mob));
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x + aside, Y = feet, H = high, Order = 3, Id = mob.Id, ShadowWidth = dying ? 0 : 24 });
        if (dying) return;
        // (Asleep it only drips. And it holds its breath while it is dark.)
        bool rains = !strikes || since > 0.35;
        if (rains) AddRain(x, feet, mob.Kind.Rains * World.TS, clock, mob.State == MobState.Idle ? 0.16 : 1, mob.Id, 12 + high);
        if (mob.State != MobState.Idle) Temple.OnGround.Add(new TempleView.Laid(art.Webs.Wet(mob.Kind.Rains * World.TS), x, feet, rains ? 0.75 : 1));
        if (!strikes) return;
        double tx = mob.Strikes.X, ty = mob.Strikes.Y;
        if (since < 0) Marked(tx, ty, blow.Radius * World.TS, ready);
        else if (since < 0.17) AddBolt(x, feet - high - 12, tx, ty, clock, since / 0.17, mob.Id);
        // (Small lights go about in it as it gathers itself.)
        if (since < 0 && fishChance.Below(5) == 0) Temple.Lights.Add(new TempleView.Point(Math.Round(x + fishChance.Between(-9.0, 9.0)), Math.Round(feet - high - fishChance.Between(8.0, 22.0)), BoltTones[fishChance.Below(2)], 1, 2));
        if (since is >= 0 and < 0.05 && !flares.Exists(f => Math.Abs(f.X - tx) < 1 && session.Clock - f.At < 0.2))
        {
            flares.Add(new Flare(tx, ty, session.Clock, 0.30, 7.5, BoltLight));
            Temple.Dust.Burst(tx, ty, 22, 110, 90, 0.5, ScorchBits, 1, 3, shines: true);
            Temple.Dust.Burst(tx, ty, 12, 50, 30, 0.7, PaleDust, 2, 5);
        }
    }

    // From the foot of the cloud to the ground, in a crooked line that is another every thirtieth of a second: white within, yellow about it, and one short branch.
    void AddBolt(double x0, double y0, double x1, double y1, double clock, double gone, int own)
    {
        int shape = (int)(clock * 30), steps = 7;
        double px = x0, py = y0;
        for (int k = 1; k <= steps; k++)
        {
            double u = k / (double)steps, off = k == steps ? 0 : (Engine.Hash.Hash2(shape, k, 0xB017) - 0.5) * 15, nx = Num.Lerp(x0, x1, u) + off, ny = Num.Lerp(y0, y1, u);
            int many = (int)Math.Max(Math.Abs(nx - px), Math.Abs(ny - py)) + 1;
            for (int i = 0; i <= many; i++)
            {
                double v = i / (double)many, bx = Math.Round(Num.Lerp(px, nx, v)), by = Math.Round(Num.Lerp(py, ny, v));
                if (gone < 0.75) Temple.Lights.Add(new TempleView.Point(bx - 1, by, BoltTones[gone < 0.4 ? 1 : 2], 1 - gone * 0.6, 3));
                Temple.Lights.Add(new TempleView.Point(bx, by, BoltTones[0], 1, gone < 0.5 ? 2 : 1));
            }
            if (k == 3 + shape % 3)
                for (int i = 1; i < 9; i++) Temple.Lights.Add(new TempleView.Point(Math.Round(nx + (off > 0 ? i : -i)), Math.Round(ny + i * 0.9), BoltTones[1], 1 - i * 0.1, 1));
            (px, py) = (nx, ny);
        }
    }

    // Rain that falls on a round of the ground: each drop a short line that comes down to a place of its own, and a splash there; another place the next time.
    void AddRain(double x, double y, double reach, double clock, double much, int own, double from)
    {
        int drops = (int)(reach * reach * 0.056 * much);
        for (int k = 0; k < drops; k++)
        {
            double pace = 2.3 + 0.7 * Engine.Hash.Hash2(own, k, 0x4A10), at = clock * pace + Engine.Hash.Hash2(own, k, 0x4A11) * 7, u = at - Math.Floor(at);
            int time = (int)Math.Floor(at);
            double turn = Engine.Hash.Hash2(time, k + own * 977, 0x4A12) * 2 * Math.PI, far = Math.Sqrt(Engine.Hash.Hash2(time, k + own * 977, 0x4A13)) * reach;
            double gx = Math.Round(x + Math.Cos(turn) * far), gy = Math.Round(y + Math.Sin(turn) * far * 0.8);
            if (u < 0.74)
            {
                double h = from * (1 - u / 0.74);
                for (int i = 0; i < 4; i++) Temple.Lights.Add(new TempleView.Point(gx, Math.Round(gy - h - i), RainTones[i < 2 ? 1 : 0], i < 2 ? 0.9 : 0.55, 1, Lit: true));
            }
            else
            {
                double v = (u - 0.74) / 0.26;
                int out_ = 1 + (int)(v * 2.5), up = v < 0.5 ? 1 : 0;
                Temple.Lights.Add(new TempleView.Point(gx - out_, gy - up, RainTones[2], 0.9 - 0.6 * v, 1, Lit: true));
                Temple.Lights.Add(new TempleView.Point(gx + out_, gy - up, RainTones[2], 0.9 - 0.6 * v, 1, Lit: true));
                if (v < 0.4) Temple.OnFloor.Add(new TempleView.Point(gx, gy, RainTones[2], 0.8, 1));
            }
        }
    }

    // What came out of a bottle: a low dark mist over the place, and rain out of that.
    void AddRainCloud(Cloud cloud, double age, double goes, double clock)
    {
        double reach = cloud.Kind.ReachAt(age) * World.TS, there = Math.Clamp(age / 1.2, 0, 1) * goes;
        AddRain(cloud.X, cloud.Y, reach, clock, there * 0.72, cloud.Id + 40_000, 52);
        Temple.OnGround.Add(new TempleView.Laid(art.Webs.Wet(reach), cloud.X, cloud.Y, there));
        // What was in the bottle: a cloud with its back to us, high up, that is less and less.
        Picture puff = art.Foe(Creatures.Drizzle).Of(Heading.North, goes < 1 ? FoePose.Hurt : FoePose.Stand);
        double comes = Math.Clamp(age / 0.5, 0, 1);
        if (goes > 0.3) Movers.Add(new Mover { Picture = puff.Colour, OriginX = puff.OriginX, OriginY = puff.OriginY, X = cloud.X + 5 * Math.Sin(clock * 0.7), Y = cloud.Y, H = 8 + 32 * comes * (2 - comes) + 1.5 * Math.Sin(clock * 2), Order = 5, Id = 7_770_000 + cloud.Id, ShadowWidth = 0 });
    }
}
