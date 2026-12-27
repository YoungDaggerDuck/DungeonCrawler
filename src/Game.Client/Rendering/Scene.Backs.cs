// The backs in the scene (decision 0170; the pictures are BackArt.cs's): which pose shows this moment, and the light of what they carry. All of it is read from the creature: how far it has come, how long it has been in its state, what its blow says. Nothing is kept from one frame to the next, and nothing here decides
// anything. Scene.cs is the hub.
//
// A walk goes by the way and not by the clock: its step is where on the ground the beast is, along the way it looks. So its feet stay where they are set down, however fast it goes, and one that is held stands still. Of its run the same.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba CapLight = new(96, 226, 214), CinderLight = new(255, 132, 56);

    /// <summary>How long a breath is, in and out, in seconds.</summary>
    const double BreathLasts = 1.7;

    void AddBack(Mob mob, GameSession session, double between)
    {
        // A dying one flickers out, as any creature does.
        if (mob.State == MobState.Dying && (int)(mob.StateTime * 30) % 2 == 1) return;
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + between * GameSession.Tick, t = mob.StateTime + between * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between);
        BackPose pose = PoseOf(mob, x, y, clock, t);
        Picture picture = art.Back(kind).Of(mob.Heading, pose);
        Throws(mob, session.World, x, y + mob.Body.HalfH, pose);
        Steams(mob, x, y + mob.Body.HalfH, clock, 9);
        Stars(mob, x, y + mob.Body.HalfH, clock, picture.OriginY + 3, 10);

        bool flash = mob.FlashFor > 0 || mob.State == MobState.Dying;
        PixelCanvas colour = flash ? art.Flash(picture.Colour) : picture.Colour, shade = art.Shadow(BackArt.Broad);
        // Off the ground for as long as it springs back.
        double up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0, lift = 22 * up * (1 - up);
        double feet = y + mob.Body.HalfH;
        int wades = Math.Min(Wades(x, feet), picture.Colour.Height / 4);
        Movers.Add(new Mover
        {
            Picture = colour, Glow = flash ? colour : picture.Glow, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet + wades / 2, H = lift, Sunk = wades, Order = 3, Id = mob.Id,
            // (Under its middle, not under its near feet: it is as deep as it is broad.)
            Cast = wades > 0 ? null : shade, CastX = -shade.Width / 2, CastY = -(int)mob.Body.HalfH - shade.Height / 2 + 1,
        });
        SettleOn(mob.Id, session.World, art.Back(kind).Of(mob.Heading, BackPose.Stand), picture, session.Clock, shows: !flash);

        switch (BackArt.Of(kind))
        {
            case BackStuff.Glowcaps:
                Lights.Add(new MovingLight { X = x, Y = y - 7, Reach = 2.8, Colour = CapLight, Strength = 0.55 });
                break;
            case BackStuff.Fire:
                double much = Charge.Running(mob) || mob.WindingUp ? 1.3 : 1;
                Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = 3.3 * much, Colour = CinderLight, Strength = (0.80 + 0.07 * Math.Sin(clock * 2.4 + mob.Id * 1.3 + 0.8 * Math.Sin(clock * 5.1))) * much });
                break;
        }
    }

    static BackPose PoseOf(Mob mob, double x, double y, double clock, double t)
    {
        CreatureKind kind = mob.Kind;
        if (mob.State == MobState.Attack && Blows.Named(kind.Blow) is { } blow)
        {
            double since = t - blow.Windup;
            // A bite is a short run: up to warn, forward as it goes, and its jaws together as it ends.
            if (blow.Runs > 0 && !BackArt.Horned(kind.Id))
            {
                double after = since - blow.Runs;
                return since < 0 ? t < 0.07 ? BackPose.Warns : BackPose.Rears : Charge.Running(mob) ? BackPose.Lunges : after < 0.17 ? BackPose.Bites : after < 0.24 ? BackPose.Lunges : BackPose.Stand;
            }
            // Its horn down, and one foot that scrapes the ground, twice; then it runs; and then it stands and blows.
            if (blow.Runs > 0) return since < 0 ? t > 0.2 && t % 0.3 < 0.13 ? BackPose.Charge1 : BackPose.Charge : !Charge.Running(mob) ? Breathes(mob, clock * 2) : BackPose.Charge + StepAt(mob, x, y, BackArt.RunWay);
            return since < 0 ? t < 0.07 ? BackPose.Warns : BackPose.Rears : since < 0.04 || since is > 0.2 and < 0.28 ? BackPose.Lunges : since < 0.28 ? BackPose.Bites : BackPose.Stand;
        }
        // Shut up in its shell it is a stone, and stirs before it bursts open (decision 0171).
        if (mob.ShutUp) return mob.ShutFor > Shell.Stirs ? BackPose.Stone : (int)(clock * 12) % 2 == 0 ? BackPose.Looks : BackPose.Stone;
        // One that hides lies there as a stone, and looks up from it for as long as it takes to get up.
        if (kind.Hides && mob.State == MobState.Idle) return BackPose.Stone;
        if (kind.Hides && mob.State == MobState.Chase && mob.Held > 0) return BackPose.Looks;
        if (mob.State == MobState.Stagger && t < 0.12 || mob.Does == Ploy.Springs) return BackPose.Warns;
        double dx = mob.Body.X - mob.PreviousX, dy = mob.Body.Y - mob.PreviousY;
        return dx * dx + dy * dy > 0.0004 ? BackPose.Walk + StepAt(mob, x, y, BackArt.WayOf(kind.Id)) : Breathes(mob, clock);
    }

    static readonly Rgba[] SteamTones = [new(240, 236, 244), new(214, 208, 224)];

    // The last puff each of them has let go, by its number and when it was due.
    readonly Dictionary<int, int> steamed = [];

    // One that is roused, or beside itself, steams (decision 0171): that is how one sees that nothing will put it off. Thick and fast while it is at its blow, a puff now and then else.
    void Steams(Mob mob, double x, double feet, double clock, double high)
    {
        if (!mob.Alive || !mob.Roused && !mob.Wild) return;
        bool now = mob.State == MobState.Attack && !mob.Strikes.Equals(default);
        int beat = (int)(clock / (now ? 0.055 : 0.42) + mob.Id * 0.37);
        if (steamed.TryGetValue(mob.Id, out int last) && last == beat) return;
        if (steamed.Count > 64) steamed.Clear();
        steamed[mob.Id] = beat;
        (double hx, double hy) = mob.Heading switch { Heading.East => (7.0, 0.0), Heading.West => (-7.0, 0.0), Heading.South => (0.0, 5.0), _ => (0.0, -5.0) };
        int side = (beat & 1) == 0 ? 1 : -1;
        Temple.Dust.Add(new Dust.Speck
        {
            X = x + hx + side * (hy != 0 ? 4 : 1), Y = feet + 1 + hy * 0.5, H = high + (beat % 3), VX = side * 9 + hx, VY = 0, VH = 24 + 5 * (beat % 4), Lasts = 0.42, Colour = SteamTones[beat & 1], Size = 1 + (beat % 3 == 0 ? 1 : 0), Weight = -20,
        });
    }

    static readonly Rgba[] LoamTones = [Rgba.Hex("#8f7f5e"), Rgba.Hex("#6f6346"), Rgba.Hex("#b3a076")], AshTones = [Rgba.Hex("#8f867c"), Rgba.Hex("#6b635c"), Rgba.Hex("#b5aca0")],
        MossBits = [Rgba.Hex("#4f8a34"), Rgba.Hex("#7ab545"), Rgba.Hex("#8c8e8a")], CinderBits = [Rgba.Hex("#ff8a2c"), Rgba.Hex("#ffc65a"), Rgba.Hex("#6b6468")];

    // What each of them was seen doing in the last frame, by its number, and whether it was shut up in its shell: dust is thrown up as that changes, once for each time. It is the client's alone, as the dust is.
    readonly Dictionary<int, (BackPose Pose, bool Shut)> backsWere = [];

    // What it throws up: dust from a foot that scrapes, as it throws itself forward, from each step of its run and as it stops; chips, if it stopped against something; grit, as it shuts itself up; and what had grown over it, as a stone gets up or bursts open.
    void Throws(Mob mob, World world, double x, double feet, BackPose pose)
    {
        if (!backsWere.TryGetValue(mob.Id, out (BackPose Pose, bool Shut) was)) was = (pose, mob.ShutUp);
        if (backsWere.Count > 64) backsWere.Clear();
        backsWere[mob.Id] = (pose, mob.ShutUp);
        if (pose == was.Pose && mob.ShutUp == was.Shut) return;
        Dust dust = Temple.Dust;
        bool fire = BackArt.Of(mob.Kind.Id) == BackStuff.Fire;
        Rgba[] ground = fire ? AshTones : LoamTones, grown = fire ? CinderBits : MossBits;
        double dx = mob.Strikes.X, dy = mob.Strikes.Y;
        if (mob.ShutUp)
        {
            // It shuts itself up; and later it stirs in there.
            dust.Burst(x, feet - 5, was.Shut ? 4 : 18, 40, 60, 0.45, RockMotes, 2, 8);
        }
        else if (was.Shut)
        {
            dust.Puff(x, feet - 3, 24, ground, 0.5);
            dust.Burst(x, feet - 6, 30, 90, 110, 0.7, grown, 3, 9, shines: fire);
            dust.Burst(x, feet - 6, 16, 80, 90, 0.7, RockMotes, 3, 8);
        }
        else if (was.Pose == BackPose.Stone)
        {
            dust.Burst(x, feet - 4, 18, 34, 74, 0.6, grown, 2, 9);
            dust.Burst(x, feet - 2, 10, 30, 26, 0.5, ground, 2, 9);
        }
        else if (pose == BackPose.Lunges && was.Pose == BackPose.Rears) dust.Burst(x - dx * 7, feet - 1 - dy * 5, 7, 34, 38, 0.4, ground, 2, 3);
        else if (pose == BackPose.Charge1 && mob.WindingUp) dust.Burst(x - dx * 7, feet - dy * 5, 4, 24, 40, 0.4, ground, 2, 2);
        else if (pose >= BackPose.Charge && Charge.Running(mob))
        {
            dust.Burst(x - dx * 8, feet - 1 - dy * 6, 5, 26, 40, 0.5, ground, 2, 3);
            if (fire) dust.Burst(x - dx * 6, feet - 6 - dy * 5, 3, 20, 46, 0.5, FireMotes, 1, 4, shines: true);
        }
        else if (was.Pose >= BackPose.Charge && !mob.WindingUp)
        {
            dust.Burst(x + dx * 6, feet + dy * 5, 14, 52, 40, 0.5, ground, 2, 6);
            if (Charge.Crashes(mob, world)) dust.Burst(x + dx * 11, feet - 7 + dy * 8, 22, 60, 96, 0.8, fire ? AshTones : RockMotes, 3, 4);
        }
    }

    static BackPose Breathes(Mob mob, double clock) => (clock / BreathLasts + mob.Id * 0.37) % 1 < 0.5 ? BackPose.Stand : BackPose.Breath;

    // Which of the six steps it is in: by where it is, along the way it looks.
    static int StepAt(Mob mob, double x, double y, double way)
    {
        double along = (mob.Heading switch { Heading.East => x, Heading.West => -x, Heading.South => y, _ => -y }) / way + mob.Id * 0.37;
        return Math.Min(BackPictures.Steps - 1, (int)((along - Math.Floor(along)) * BackPictures.Steps));
    }
}
