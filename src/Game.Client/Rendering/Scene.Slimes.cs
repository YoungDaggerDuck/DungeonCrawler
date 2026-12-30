// Slimes in the scene (decision 0114): which pose shows this moment, how high it is, and what flies off it. All of it is read
// from the creature: where in its hop it is (Mob.HopFor), how long it has been in its state, and the times its blow says. What
// burns on the ground and a skull in the air are here too. Nothing is kept from one frame to the next, and nothing here decides
// anything. Scene.cs is the hub.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    // The set order of what is about a slime (Mover.Order), after the shots, and of fires.
    const int StrewnOrder = 6, FireOrder = 7;

    /// <summary>How high a slime's hop goes, and its leap at the player, in pixels.</summary>
    public const double SlimeHop = 9, SlimeLeap = 20;

    static readonly Rgba EmberLight = new(255, 150, 72), Hot = Rgba.Hex("#ffd890"), SkullLight = new(168, 140, 236);

    // What a slime is seen doing at a moment.
    record struct SlimeLook(SlimePose Pose, SlimeMood Mood, double Lift = 0, bool Lies = false, bool Looks = false, bool ToUs = false, bool Glares = false, int Shakes = 0);

    void AddSlime(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + between * GameSession.Tick, t = mob.StateTime + between * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
        int tick = (int)Math.Floor(clock * (kind == Creatures.EmberSlime ? 9 : 5) + mob.Id * 0.37) & (SlimeArt.Ticks - 1);
        SlimeLook look = LookOf(mob, clock, t);
        Steams(mob, x, y, clock, 12);
        Stars(mob, x, y, clock, 18, 8);

        if (mob.State == MobState.Dying)
        {
            if (mob.Bursting) AddBurst(mob.Id, x, y, t);
            else AddDrops(kind, mob.Id, x, y, t / Die.Lasts, 9, 18, 13);
            if (mob.Bursting || t > 0.1) return;
        }
        if (mob.State == MobState.Stagger && t < 0.25) AddDrops(kind, mob.Id, x, y, t / 0.25, 4, 11, 9);
        if (mob.State == MobState.Hold && t < 0.35) AddDrops(kind, mob.Id, x, y, t / 0.35, 9, 20, 12);
        if (mob.State == MobState.Attack && Blows.Named(mob.Kind.Blow) is { Leaps: > 0, Swallows: false } blow && t >= blow.Windup + blow.Leaps)
        {
            double since = t - blow.Windup - blow.Leaps;
            if (since < 0.4) AddDrops(kind, mob.Id, x, y, since / 0.4, 7, 16, 11);
            int ring = (int)(since / 0.06);
            if (ring < SlimeArt.RingFrames)
            {
                PixelCanvas picture = art.SlimeRing(kind, ring);
                // Flat on the ground: behind whatever stands south of its north edge.
                Movers.Add(new Mover { Picture = picture, OriginX = picture.Width / 2, OriginY = picture.Height / 2, X = x, Y = y - 1, Depth = y - picture.Height / 2.0, Order = StrewnOrder, Id = mob.Id * 32 + 31 });
            }
        }

        // A light of its own: a little stronger and weaker as fire is, and more as it swells.
        if (kind == Creatures.EmberSlime)
        {
            double swells = mob.WindingUp ? Math.Clamp(t / 1.15, 0, 1) : 0;
            Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = 3.6 + 2.6 * swells, Colour = EmberLight, Strength = 0.88 + 0.08 * Math.Sin(clock * 11 + mob.Id) + 0.25 * swells, HaloRadius = 14, HaloHeight = 8 + look.Lift });
        }

        // What came off the slime that ate a chest shines a little, as it did (Scene.Gulps.cs).
        if (kind == Creatures.Slimelet) Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = 2.7, Colour = GulpLight, Strength = 0.6 });

        (Facing facing, bool mirrored) = look.ToUs ? (Facing.Front, false) : FacingOf(mob.Heading);
        Picture body = look.Lies ? art.SlimeLying(tick, look.Looks) : art.Slime(kind, facing, mirrored, look.Pose, look.Mood, tick);
        double struck = StruckLeft(mob);
        (PixelCanvas colour, PixelCanvas? glows) = struck > 0 ? Struck(body.Colour, body.Glow, struck) : look.Glares && art.Tinted(body.Colour, Hot, 0.65) is var hot ? (hot, hot) : (body.Colour, body.Glow);
        Movers.Add(new Mover
        {
            Picture = colour, Glow = glows, OriginX = body.OriginX, OriginY = body.OriginY,
            X = x + look.Shakes, Y = look.Lies ? y - 3 : y, H = look.Lift, Order = 3, Id = mob.Id,
            // One that lies is flat on the ground, and is walked over.
            Depth = look.Lies ? y - 3 - body.OriginY : 0,
            ShadowWidth = look.Lift > 3 ? body.ShadowWidth * 2 / 3 : body.ShadowWidth,
        });
        if (mob.State != MobState.Hold) return;
        // Its front, over whoever it holds.
        Picture front = art.SlimeFront(kind, look.Pose, tick);
        Movers.Add(new Mover { Picture = front.Colour, OriginX = front.OriginX, OriginY = front.OriginY, X = x, Y = y, Depth = y + 1, Order = StrewnOrder, Id = mob.Id * 32 + 30 });
    }

    static SlimeLook LookOf(Mob mob, double clock, double t)
    {
        SlimeMood mood = mob.Blind ? SlimeMood.None : mob.State == MobState.Idle ? SlimeMood.Calm : SlimeMood.Angry;
        switch (mob.State)
        {
            case MobState.Dying:
                return new(SlimePose.Splat, SlimeMood.Shut);
            case MobState.Stagger:
                return new(SlimePose.Hurt, mood);
            case MobState.Hold:
                return new(clock * 5 % 2 < 1 ? SlimePose.Holds : SlimePose.HoldsWide, SlimeMood.None, ToUs: true);
            case MobState.Attack:
                return mob.Kind.Shoots.Length > 0 ? Spitting(t, mood) : Striking(mob, t, clock);
            case MobState.Idle when mob.Kind.Hides:
                // It sinks into a puddle, and lies there; every few seconds it looks about.
                return t < 0.12 ? new(SlimePose.Stands, mood) : t < 0.24 ? new(SlimePose.Wells, mood) : new(SlimePose.Stand, mood, Lies: true, Looks: (clock + mob.Id * 1.3) % 6 < 0.35);
        }
        if (mob.HopFor >= 0 && mob.Kind.Hops is { } hops)
        {
            double h = mob.HopFor, air = h - hops.Squats, down = air - hops.Air;
            if (air < 0) return new(h < hops.Squats * 0.4 ? SlimePose.Squat : SlimePose.Crouch, mood);
            if (down < 0) return InAir(air / hops.Air, SlimeHop, mood);
            return new(down < hops.Rests * 0.45 ? SlimePose.Splat : SlimePose.Gather, mood);
        }
        // Standing, it breathes, and one that is calm blinks.
        double breath = (clock * 0.7 + mob.Id * 0.29) % 1;
        if (mood == SlimeMood.Calm && (clock + mob.Id * 0.83) % 3.7 < 0.13) return new(SlimePose.Blink, mood);
        return new(breath is > 0.25 and < 0.5 ? SlimePose.Tall : breath > 0.75 ? SlimePose.Wide : SlimePose.Stand, mood);
    }

    // So far through the air, from 0 to 1.
    static SlimeLook InAir(double u, double high, SlimeMood mood) =>
        new(u < 0.15 ? SlimePose.Launch : u < 0.72 ? SlimePose.Rise : SlimePose.Fall, mood, 4 * high * u * (1 - u));

    static SlimeLook Striking(Mob mob, double t, double clock)
    {
        if (Blows.Named(mob.Kind.Blow) is not { } blow) return new(SlimePose.Stand, SlimeMood.Angry);
        double k = t / blow.Windup;
        if (blow.Ends)
        {
            // It swells, faster and faster alight.
            SlimePose swells = k < 0.25 ? SlimePose.Swells : k < 0.5 ? SlimePose.SwellsMore : k < 0.75 ? SlimePose.SwellsMost : SlimePose.SwellsFull;
            double beats = k < 0.6 ? 6 : 14;
            return new(swells, SlimeMood.Angry, ToUs: true, Glares: k > 0.2 && clock * beats % 1 < 0.4, Shakes: k > 0.4 && clock * 30 % 2 < 1 ? 1 : 0);
        }
        if (blow.Swallows)
        {
            if (k < 0.35) return new(SlimePose.Stand, SlimeMood.Angry, Lies: true, Looks: true);
            if (k < 1) return new(k < 0.7 ? SlimePose.Wells : SlimePose.Stands, SlimeMood.Angry, ToUs: true);
        }
        else if (k < 1) return new(k < 0.25 ? SlimePose.Squat : SlimePose.Crouch, SlimeMood.Angry, Shakes: k > 0.6 && clock * 30 % 2 < 1 ? 1 : 0);

        double u = (t - blow.Windup) / blow.Leaps, high = blow.Swallows ? SlimeHop + 4 : mob.Kind.Splits.Length == 0 && blow.Harm < 8 ? SlimeHop + 2 : SlimeLeap;
        if (u < 1) return InAir(u, high, blow.Swallows ? SlimeMood.Gape : SlimeMood.Angry) with { ToUs = blow.Swallows };
        double since = t - blow.Windup - blow.Leaps;
        return new(since < 0.3 ? SlimePose.Splat : since < 0.42 ? SlimePose.Gather : SlimePose.Stand, since < 0.3 ? SlimeMood.Shut : SlimeMood.Angry);
    }

    static SlimeLook Spitting(double t, SlimeMood mood) =>
        t < 0.14 ? new(SlimePose.Squat, mood) : t < Attack.Aims - 0.1 ? new(SlimePose.Gapes, mood) : t < Attack.Aims ? new(SlimePose.Spits, mood) : new(SlimePose.Crouch, SlimeMood.None);

    // Drops thrown out all round, so far on their way: up and over, the smaller farther.
    void AddDrops(ushort kind, int id, double x, double y, double p, int count, double far, double high)
    {
        if (p >= 1) return;
        for (int i = 0; i < count; i++)
        {
            double a = i / (double)count * 2 * Math.PI + 0.4;
            PixelCanvas drop = art.SlimeDrop(kind, i % 2 == 0 && p < 0.75);
            Movers.Add(new Mover
            {
                Picture = drop, OriginX = drop.Width / 2, OriginY = drop.Height,
                X = x + Math.Cos(a) * far * p, Y = y - 2 + Math.Sin(a) * far * 0.5 * p, H = 2 + Math.Sin(Math.PI * p) * high * (0.7 + 0.3 * (i % 3)),
                Order = StrewnOrder, Id = id * 32 + i,
            });
        }
    }

    void AddBurst(int id, double x, double y, double t)
    {
        double p = t / Die.Lasts;
        Picture burst = art.SlimeBurst(Math.Clamp((int)(p * SlimeArt.BurstFrames), 0, SlimeArt.BurstFrames - 1));
        Movers.Add(new Mover { Picture = burst.Colour, Glow = burst.Glow, OriginX = burst.OriginX, OriginY = burst.OriginY, X = x, Y = y, Depth = y + 12, Order = StrewnOrder, Id = id * 32 });
        Lights.Add(new MovingLight { X = x, Y = y - 6, Reach = 7.5, Colour = EmberLight, Strength = 1.5 * (1 - 0.6 * p), HaloRadius = 30, HaloHeight = 8 });
    }

    // The ground on fire: it flickers, each patch out of step with the next, and is low in its last moments.
    void AddFires(GameSession session)
    {
        for (int i = 0; i < session.Fires.All.Count; i++)
        {
            Fire fire = session.Fires.All[i];
            double left = fire.Lasts - fire.Age;
            // One beside the next is not laid out as it is, and lies a little to one side.
            int own = (int)(Hash.Hash2(fire.Id, 1, 0xF12E) * 4096), way = own % SlimeArt.FireWays, aside = own / 4 % 7 - 3, on = own / 28 % 5 - 2;
            Picture picture = art.Fire((int)Math.Floor(session.Clock * 9 + fire.Id * 0.7) % 3, low: left < 0.7 || fire.Age < 0.08, way);
            Movers.Add(new Mover { Picture = picture.Colour, Glow = picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = fire.X + aside, Y = fire.Y + on, Order = FireOrder, Id = fire.Id });
            Lights.Add(new MovingLight { X = fire.X, Y = fire.Y - 3, Reach = 2.4, Colour = EmberLight, Strength = Math.Min(1, left / 0.7) * (0.62 + 0.08 * Math.Sin(session.Clock * 13 + fire.Id * 2.1)) });
        }
    }
}
