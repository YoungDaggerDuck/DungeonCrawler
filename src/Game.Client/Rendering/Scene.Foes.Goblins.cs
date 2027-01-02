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

    void AttachGoblins(GameSession session)
    {
        session.Fighting.Helped += Helps;
        session.Fighting.Blinked += (mob, fromX, fromY) =>
        {
            if (mob.Kind.Family == "rook")
            {
                GoneInFeathers(mob, fromX, fromY, session.Clock);
                return;
            }
            if (blinks.Count > 6) blinks.RemoveAt(0);
            blinks.Add((fromX, fromY + mob.Body.HalfH, mob.Body.X, mob.Body.Y + mob.Body.HalfH, session.Clock));
            Temple.Dust.Burst(fromX, fromY + mob.Body.HalfH - 8, 14, 58, 60, 0.45, GreenMotes, 2, 5, shines: true);
            flares.Add(new Flare(fromX, fromY, session.Clock, 0.22, 3.2, GreenLight));
            flares.Add(new Flare(mob.Body.X, mob.Body.Y, session.Clock + Blink.There - Blink.Goes - 0.06, 0.34, 3.4, GreenLight));
        };
        void Helps(Mob _, Mob other, bool mended)
        {
            if (helped.Count > 12) helped.RemoveAt(0);
            helped.Add((other.Id, mended, session.Clock));
            double x = other.Body.X, feet = other.Body.Y + other.Body.HalfH;
            Temple.Dust.Burst(x, feet - 2, mended ? 12 : 16, 34, 74, 0.7, mended ? GreenMotes : RageMotes, 2, 5, shines: true);
            flares.Add(new Flare(x, feet - 6, session.Clock, 0.35, 3, mended ? GreenLight : RageLight));
        }
    }

    // Who has gone from where to where, and when: green light that closes, runs across, and opens again.
    readonly List<(double FromX, double FromFeet, double ToX, double ToFeet, double At)> blinks = [];

    void AddGoblin(Mob mob, GameSession session, double between)
    {
        // (In its hut nobody sees it; nor while it is nowhere.)
        if (mob.Inside || mob.State == MobState.Blinks && mob.StateTime is >= Blink.Goes and < Blink.There) return;
        ushort kind = mob.Kind.Id;
        double clock = session.Clock + (between - 1) * GameSession.Tick, t = mob.StateTime + (between - 1) * GameSession.Tick;
        double x = Num.Lerp(mob.PreviousX, mob.Body.X, between), y = Num.Lerp(mob.PreviousY, mob.Body.Y, between), feet = y + mob.Body.HalfH;
        FoePictures own = art.Foe(kind);
        bool dying = mob.State == MobState.Dying;
        if (dying && !StillThere(mob, x, feet, t)) return;
        FoePose pose = dying ? FoePose.Down0 + Math.Min(3, (int)(t / 0.075)) : GoblinPose(mob, session, x, y, clock, t);
        // Out of its hut it comes from the door; down from the tower it falls, and lies there on its back.
        double fell = tumbled.TryGetValue(mob.Id, out double fellAt) ? clock - fellAt : 9, outFor = cameOut.TryGetValue(mob.Id, out double outAt) ? clock - outAt : 9, comes = outFor is >= 0 and < 0.22 ? 1 - outFor / 0.22 : 0;
        if (!dying && fell is >= 0 and < 0.86) pose = fell < 0.24 ? FoePose.Strike2 : fell < 0.32 ? FoePose.Down2 : fell < 0.72 ? FoePose.Down3 : FoePose.Down1;
        // Knocked over by something heavy (Scene.Rares.cs) it is thrown up, lies on its back, and gets to its feet again.
        double lay = -1;
        if (!dying && mob.Dazed && floored.TryGetValue(mob.Id, out (double At, double Lasts) down) && clock - down.At is >= 0 and var since && since < down.Lasts)
            (lay, pose) = (since, since < 0.07 ? FoePose.Down1 : since < 0.15 ? FoePose.Down2 : since < down.Lasts - 0.16 ? FoePose.Down3 : FoePose.Down1);
        feet -= 12 * comes;
        (Heading seen, bool up6) = (dying ? Heading.South : mob.Heading, mob.Upward);
        if (mob.Whirls) (seen, up6) = Rounds[(int)Math.Floor(clock * ChiefTurns * Rounds.Length) % Rounds.Length];
        Picture picture = own.Of(seen, pose, up6);
        double struck = StruckLeft(mob);
        (PixelCanvas colour, PixelCanvas? glows) = Struck(picture.Colour, picture.Glow, struck);
        double up = mob.Does == Ploy.Springs ? Math.Clamp(mob.MindFor / Ploys.SpringsFor, 0, 1) : 0, high = 20 * up * (1 - up);
        // It hops as it laughs; and goes up a little as it is knocked over.
        if (mob.Does == Ploy.Jeers) high = 2.4 * Math.Abs(Math.Sin(clock * 11));
        // Out of reach it skips, backwards, its face to them.
        if (mob.Does == Ploy.Backs && Goes(mob)) high = 4.5 * Math.Abs(Math.Sin(clock * 12 + mob.Id));
        if (dying) high = 26 * Math.Max(0, (t / 0.3) * (1 - t / 0.3));
        if (mob.State == MobState.Attack && mob.Blow is { } struckWith)
        {
            if (struckWith.Leaps > 0) high = AddLeap(mob, struckWith, x, feet, t);
            else if (struckWith.Spins > 0) AddWhirl(mob, struckWith, x, feet, t, clock);
            if (struckWith.Glints) AddGlint(picture, x, feet - high, t - (struckWith.Windup - struckWith.SetFor));
        }
        if (mob.State == MobState.Calls && mob.Kind.Musters.Length > 0) AddRoar(mob, x, feet, t);
        if (lay is >= 0 and < 0.22) high += 44 * lay / 0.22 * (1 - lay / 0.22);
        if (fell is >= 0 and < 0.24) high += Camps.TowerHigh * (1 - fell / 0.24 * (fell / 0.24));
        double? up_ = session.Camps.StandsOver(mob);
        int wades = dying ? 0 : Math.Min(Wades(x, feet), colour.Height / 4);
        Movers.Add(new Mover { Picture = colour, Glow = glows, OriginX = picture.OriginX, OriginY = picture.OriginY, X = x, Y = feet + wades / 2, H = high, Sunk = wades, Order = 3, Id = mob.Id, Depth = up_ is { } line ? line + 0.5 : 0, ShadowWidth = wades > 0 || up_ != null ? 0 : kind == Creatures.GoblinBrute ? 19 : kind == Creatures.GoblinRunt ? 11 : 14 });
        if (dying) return;
        if (mob.Camp > 0)
        {
            Speech speech = SpeechOf(mob.Id);
            AddSpeech(speech, x, feet, own.Top, GoblinTalk.VoiceOf(kind), clock, rookPassed);
            AddSawMark(mob, x, feet, own.Top, clock, speech);
            if (mob.Asleep) Snores(x + 4, feet - own.Top + 5, clock + mob.Id * 0.7);
        }
        SettleOn(mob.Id, session.World, own.Of(mob.Heading, FoePose.Stand, mob.Upward), picture, session.Clock, shows: struck <= 0);
        Stars(mob, x, feet, clock, lay > 0.15 ? 12 : own.Top + 2, 9);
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

    static FoePose Laughs(Mob mob, double clock) => ((int)Math.Floor(clock * 8 + mob.Id) & 1) == 0 ? FoePose.Laugh0 : FoePose.Laugh1;

    // In its camp, while nobody disturbs it: it sits by the fire, and slaps its knees now and then; it bends over what they have; it stands there.
    FoePose AtHome(Mob mob, GameSession session, double clock) => session.Camps.Does(mob) switch
    {
        CampAct.Sits => (clock + mob.Id * 2.3) % 7.4 < 0.9 ? Laughs(mob, clock) : FoePose.Sits,
        CampAct.Rummages => (clock * 0.9 + mob.Id) % 2.2 < 1.1 ? FoePose.Strike2 : FoePose.Stand,
        _ => FoePose.Stand,
    };

    FoePose GoblinPose(Mob mob, GameSession session, double x, double y, double clock, double t)
    {
        CreatureKind kind = mob.Kind;
        if (mob.Asleep) return FoePose.Sits;
        if (mob.State == MobState.Calls && kind.Musters.Length > 0) return t < 0.14 ? FoePose.Ready0 : t < Mustering.Throws - 0.1 ? FoePose.Ready : t < Mustering.Lasts - 0.12 ? Laughs(mob, clock) : FoePose.Stand;
        if (mob.State == MobState.Calls)
            return kind.Horn ? t < 0.16 ? FoePose.Ready0 : t < Helping.Blows_ - 0.15 ? FoePose.Ready : FoePose.Ready0 : t < 0.12 ? FoePose.Ready0 : t < Helping.DoneAt ? FoePose.Ready : t < Helping.DoneAt + 0.22 ? FoePose.Strike1 : FoePose.Strike2;
        if (mob.State == MobState.Attack)
        {
            if (mob.Shoots.Length > 0) return t < 0.13 ? FoePose.Ready0 : t < Attack.Aims ? FoePose.Ready : t < Attack.Aims + 0.16 ? FoePose.Strike1 : FoePose.Strike2;
            BlowKind blow = mob.Blow!;
            double since = t - blow.Windup;
            if (since < 0) return t < 0.11 ? FoePose.Ready0 : FoePose.Ready;
            // Round and round with its blade held out; up in the air with it over its head, and down with it as it lands.
            if (blow.Spins > 0) return since < blow.Spins ? FoePose.Strike1 : FoePose.Strike2;
            if (blow.Leaps > 0) return since < blow.Leaps * 0.72 ? FoePose.Ready : since < blow.Leaps ? FoePose.Strike0 : since < blow.Leaps + 0.30 ? FoePose.Strike1 : FoePose.Strike2;
            // In a run its blade comes down as it gets there.
            if (blow.Runs > 0) return Charge.Running(mob) ? since < blow.Runs * 0.35 ? FoePose.Ready : FoePose.Strike0 : since < blow.Runs + Gaze.LooksUpAfter ? FoePose.Strike1 : since < blow.Runs + Gaze.LooksUpAfter + 0.10 ? FoePose.Strike2 : FoePose.Stand;
            return since < blow.LandsAt * 0.7 ? FoePose.Strike0 : since < blow.LandsAt + Gaze.LooksUpAfter ? FoePose.Strike1 : since < blow.LandsAt + Gaze.LooksUpAfter + (kind.Steady ? 0.22 : 0.10) ? FoePose.Strike2 : FoePose.Stand;
        }
        if (mob.Does == Ploy.Jeers) return Laughs(mob, clock);
        if (mob.State == MobState.Blinks) return t < Blink.Goes ? FoePose.Ready : t < Blink.Stands ? FoePose.Ready0 : FoePose.Stand;
        if (mob.State == MobState.Stagger || mob.Does == Ploy.Springs) return FoePose.Hurt;
        return Goes(mob) ? FoeStep(mob, x, y, GoblinWay) : mob is { Camp: > 0, State: MobState.Idle } ? AtHome(mob, session, clock) : FoePose.Stand;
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

    // Somebody about to be somewhere else: a ring on the floor that closes round its feet, and light that winds up round it; then a line of light where it stood, that closes; a spark that runs across with a tail; and there a line that opens, and a ring.
    void AddBlinks(GameSession session, double between)
    {
        double clock = session.Clock + (between - 1) * GameSession.Tick;
        for (int i = 0; i < session.Mobs.All.Count; i++)
        {
            if (session.Mobs.All[i] is not { State: MobState.Blinks } mob) continue;
            if (mob.Kind.Family == "rook")
            {
                AddFeathered(mob, mob.StateTime + (between - 1) * GameSession.Tick);
                continue;
            }
            double t = mob.StateTime + (between - 1) * GameSession.Tick, u = t / Blink.Goes, x = mob.Body.X, feet = mob.Body.Y + mob.Body.HalfH;
            if (u is <= 0 or >= 1) continue;
            FloorRing(x, feet - 1, 15 - 10 * u, Math.Min(1, 2.4 * u));
            for (int k = 0; k < 12; k++)
            {
                double v = k / 12.0, at = k * 2.4 + t * 17, wide = 9 * (1 - 0.45 * u);
                if (v > 1.3 * u) continue;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x + wide * Math.Cos(at)), Math.Round(feet - 25 * v + 2.6 * Math.Sin(at)), GreenMotes[k % 3], 0.95, k % 3 == 0 ? 2 : 1));
            }
            Lights.Add(new MovingLight { X = x, Y = feet - 6, Reach = 1.8 + 1.6 * u, Colour = GreenLight, Strength = 0.4 + 0.6 * u });
        }
        for (int i = blinks.Count - 1; i >= 0; i--)
        {
            (double fromX, double fromFeet, double toX, double toFeet, double at) = blinks[i];
            double t = clock - at;
            const double comes = Blink.There - Blink.Goes;
            if (t < 0) continue;
            if (t > comes + 0.30)
            {
                blinks.RemoveAt(i);
                continue;
            }
            if (t < 0.12) Column(fromX, fromFeet - 12, 13 * (1 - t / 0.12), t < 0.05 ? 3 : 1);
            double head = (t - 0.02) / (comes - 0.04);
            if (head is > 0 and < 1.35)
                for (int k = 12; k >= 0; k--)
                {
                    double v = head - k * 0.045;
                    if (v is <= 0 or >= 1) continue;
                    double e = v * v * (3 - 2 * v);
                    Temple.Lights.Add(new TempleView.Point(Math.Round(fromX + (toX - fromX) * e), Math.Round(fromFeet - 12 + (toFeet - fromFeet) * e - 9 * Math.Sin(Math.PI * e)), k < 2 ? Rgba.White : GreenMotes[Math.Min(2, k / 4)], 1 - 0.065 * k, k < 3 ? 3 : k < 8 ? 2 : 1));
                }
            double opens = (t - comes + 0.07) / 0.09;
            if (opens is > 0 and < 1.6) Column(toX, toFeet - 12, 13 * Math.Min(1, opens), opens < 1 ? 1 : 3);
            double ring = (t - comes) / 0.28;
            if (ring is > 0 and < 1) FloorRing(toX, toFeet - 1, 4 + 13 * Math.Sqrt(ring), 1 - ring);
        }
    }

    // A line of light that stands: so far up and down from its middle, and so broad.
    void Column(double x, double middle, double half, int broad)
    {
        for (int r = -(int)half; r <= (int)half; r++)
        {
            double far = Math.Abs(r) / Math.Max(1, half);
            Temple.Lights.Add(new TempleView.Point(Math.Round(x) - (broad - 1) / 2, Math.Round(middle) + r, far < 0.5 ? Rgba.White : GreenMotes[far < 0.8 ? 0 : 1], 1, far < 0.7 ? broad : 1));
        }
    }

    // A ring on the floor, seen from above.
    void FloorRing(double x, double y, double wide, double much)
    {
        int many = Math.Max(10, (int)(wide * 3.4));
        for (int k = 0; k < many; k++)
        {
            double at = k * 2 * Math.PI / many;
            Temple.Lights.Add(new TempleView.Point(Math.Round(x + wide * Math.Cos(at)), Math.Round(y + 0.62 * wide * Math.Sin(at)), GreenMotes[k % 5 == 0 ? 0 : 1], much, k % 5 == 0 ? 2 : 1));
        }
    }
}
