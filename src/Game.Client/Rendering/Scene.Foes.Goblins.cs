// The goblins (decision 0257; Scene.Foes.cs is the hub): which of their poses shows at a moment, what they carry that gives light, how one goes over on its back and is gone; and what goes from the witch to one of hers, and out of the horn.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    /// <summary>How far a goblin goes with a whole walk, both feet, in art pixels: they have short legs.</summary>
    public const double GoblinWay = 21;

    static readonly Rgba CandleOnHat = new(255, 180, 80), RageLight = new(255, 72, 48);
    static readonly Rgba[] RageMotes = [Rgba.Hex("#ffd0a0"), Rgba.Hex("#ff7a4a"), Rgba.Hex("#d83a2c")], SmokeBits = [Rgba.Hex("#d8d2c8"), Rgba.Hex("#a8a09c"), Rgba.Hex("#787078")];

    // Whom somebody has just mended or made furious, by number, whether it was mended, and when; and who has gone up in smoke already.
    readonly List<(int Id, bool Mended, double At)> helped = [];
    readonly HashSet<int> wentUp = [];

    void AttachGoblins(GameSession session) => session.Fighting.Helped += (_, other, mended) =>
    {
        if (helped.Count > 12) helped.RemoveAt(0);
        helped.Add((other.Id, mended, session.Clock));
        double x = other.Body.X, feet = other.Body.Y + other.Body.HalfH;
        Temple.Dust.Burst(x, feet - 2, mended ? 12 : 16, 34, 74, 0.7, mended ? GreenMotes : RageMotes, 2, 5, shines: true);
        flares.Add(new Flare(x, feet - 6, session.Clock, 0.35, 3, mended ? GreenLight : RageLight));
    };

    void AddGoblin(Mob mob, GameSession session, double between)
    {
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        FoePictures own = art.Foe(kind);
        bool dying = mob.State == MobState.Dying;
        if (dying && !StillThere(mob, x, feet, t)) return;
        FoePose pose = dying ? FoePose.Down0 + Math.Min(3, (int)(t / 0.075)) : GoblinPose(mob, x, y, clock, t);
        Picture picture = own.Of(dying ? Heading.South : mob.Heading, pose);
        double struck = StruckLeft(mob);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, struck);
        double up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0, high = 20 * up * (1 - up);
        // It hops as it laughs; and goes up a little as it is knocked over.
        if (mob.Does == Ploy.Jeers) high = 2.4 * Math.Abs(Math.Sin(clock * 11));
        if (dying) high = 26 * Math.Max(0, (t / 0.3) * (1 - t / 0.3));
        int wades = dying ? 0 : Math.Min(Wades(x, feet), colour.Height / 4);
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet + wades / 2, H = high, Sunk = wades, Order = 3, Id = mob.Id, ShadowWidth = wades > 0 ? 0 : kind == Creatures.GoblinBrute ? 19 : kind == Creatures.GoblinRunt ? 11 : 14 });
        if (dying) return;
        SettleOn(mob.Id, session.World, own.Of(mob.Heading, FoePose.Stand), picture, session.Clock, shows: struck <= 0);
        Stars(mob, x, feet, clock, own.Top + 2, 9);
        Steams(mob, x, feet, clock, own.Top - 8);

        double side = mob.Heading == Heading.West ? -7 : 7;
        if (kind == Creatures.MineGoblin) Lights.Add(new MovingLight { X = x, Y = feet - 8, Reach = 3.2, Colour = CandleOnHat, Strength = 0.80 + 0.06 * Math.Sin(clock * 10 + mob.Id) });
        else if (kind == Creatures.SootGoblin) Lights.Add(new MovingLight { X = x + side, Y = feet - 6, Reach = 1.7, Colour = BatEmber, Strength = 0.55 + 0.07 * Math.Sin(clock * 13 + mob.Id) });
        else if (kind == Creatures.GoblinWitch) Lights.Add(new MovingLight { X = x + side, Y = feet - 8, Reach = mob.State == MobState.Calls ? 3.0 : 1.7, Colour = GreenLight, Strength = mob.State == MobState.Calls ? 0.85 : 0.5 });
        if (mob.Fury > 0) Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 1.8, Colour = RageLight, Strength = 0.55 + 0.15 * Math.Sin(clock * 15) });
    }

    // One that is knocked over lies there for a moment, and is gone in a puff. False once there is nothing more to see of it.
    bool StillThere(Mob mob, double x, double feet, double t)
    {
        if (t < 0.46)
        {
            wentUp.Remove(mob.Id);
            return true;
        }
        if (wentUp.Count > 64) wentUp.Clear();
        if (wentUp.Add(mob.Id)) Temple.Dust.Burst(x, feet - 2, 20, 46, 40, 0.5, SmokeBits, 3, 5);
        return false;
    }

    FoePose GoblinPose(Mob mob, double x, double y, double clock, double t)
    {
        CreatureKind kind = mob.Kind;
        if (mob.Asleep) return FoePose.Sits;
        if (mob.State == MobState.Calls)
            return kind.Horn ? t < 0.16 ? FoePose.Ready0 : t < Helping.Blows_ - 0.15 ? FoePose.Ready : FoePose.Ready0 : t < 0.12 ? FoePose.Ready0 : t < Helping.DoneAt ? FoePose.Ready : t < Helping.DoneAt + 0.22 ? FoePose.Strike1 : FoePose.Strike2;
        if (mob.State == MobState.Attack)
        {
            if (kind.Shoots.Length > 0) return t < 0.13 ? FoePose.Ready0 : t < Attack.Aims ? FoePose.Ready : t < Attack.Aims + 0.16 ? FoePose.Strike1 : FoePose.Strike2;
            BlowKind blow = Blows.Named(kind.Blow)!;
            double since = t - blow.Windup;
            if (since < 0) return t < 0.11 ? FoePose.Ready0 : FoePose.Ready;
            // In a run its blade comes down as it gets there.
            if (blow.Runs > 0) return Charge.Running(mob) ? since < blow.Runs * 0.35 ? FoePose.Ready : FoePose.Strike0 : since < blow.Runs + 0.18 ? FoePose.Strike1 : FoePose.Strike2;
            return since < blow.LandsAt * 0.7 ? FoePose.Strike0 : since < blow.LandsAt + 0.26 ? FoePose.Strike1 : since < blow.LandsAt + 0.40 ? FoePose.Strike2 : FoePose.Stand;
        }
        if (mob.Does == Ploy.Jeers) return ((int)Math.Floor(clock * 8 + mob.Id) & 1) == 0 ? FoePose.Laugh0 : FoePose.Laugh1;
        if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs) return FoePose.Strike2;
        return Goes(mob) ? FoeStep(mob, x, y, GoblinWay) : FoePose.Stand;
    }

    // What goes from the witch's staff to whoever she helps, in a bow, green; or, for one she makes furious, red by the time it is there. And out of the horn: three rings, one after another, wider and fainter.
    void AddHelps(GameSession session, double between)
    {
        for (int i = 0; i < session.Mobs.All.Count; i++)
        {
            if (session.Mobs.All[i] is not { State: MobState.Calls } mob || !Creatures.IsGoblin(mob.Kind.Id)) continue;
            double t = mob.StateTime + (between - 1) * GameSession.Tick, x = Num.Lerp(mob.PreviousX, mob.Body.X, between), feet = Num.Lerp(mob.PreviousY, mob.Body.Y, between) + mob.Body.HalfH;
            if (mob.Kind.Horn) Blares(mob, x, feet, t);
            else if (Find(session, mob.Calling) is { } other)
            {
                double sx = x + (mob.Heading == Heading.West ? -7 : 7), sy = feet - 24, hx = other.Body.X, hy = other.Body.Y + other.Body.HalfH - 10, head = (t - 0.26) / (Helping.DoneAt - 0.26);
                bool mends = other.Health < other.MaxHealth * Helping.Hurt;
                if (t < 0.3)
                    for (int k = 0; k < 6; k++)
                    {
                        double far = 9 * (1 - t / 0.3), at = k * Math.PI / 3 + t * 6;
                        Temple.Lights.Add(new TempleView.Point(Math.Round(sx + far * Math.Cos(at)), Math.Round(sy + far * Math.Sin(at)), GreenMotes[k % 3], 0.9, k % 2 + 1));
                    }
                if (head is <= 0 or > 1.2) continue;
                for (int k = 9; k >= 0; k--)
                {
                    double v = head - k * 0.035;
                    if (v is <= 0 or >= 1) continue;
                    double px = sx + (hx - sx) * v, py = sy + (hy - sy) * v - 14 * Math.Sin(Math.PI * v);
                    Rgba tone = (mends || v < 0.55 ? GreenMotes : RageMotes)[Math.Min(2, k / 3)];
                    Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py), k == 0 ? Rgba.White : tone, 1 - 0.07 * k, k < 2 ? 3 : k < 6 ? 2 : 1));
                }
            }
        }
    }

    static readonly Rgba RingTone = Rgba.Hex("#fff0c0");

    void Blares(Mob mob, double x, double feet, double t)
    {
        (double dx, double dy) = mob.Heading switch { Heading.East => (1.0, 0.0), Heading.West => (-1.0, 0.0), Heading.South => (0.0, 1.0), _ => (0.0, -1.0) };
        for (int k = 0; k < 4; k++)
        {
            double u = (t - 0.20 - 0.22 * k) / 0.42;
            if (u is <= 0 or >= 1) continue;
            // An arc that opens out of the bell.
            double far = 7 + 13 * u, broad = 0.75;
            for (int n = -4; n <= 4; n++)
            {
                double at = n / 4.0 * broad, c = Math.Cos(at), s = Math.Sin(at);
                Temple.Lights.Add(new TempleView.Point(Math.Round(x + far * (dx * c - dy * s)), Math.Round(feet - 14 + far * 0.8 * (dy * c + dx * s)), RingTone, 0.9 * (1 - u)));
            }
        }
    }
}
