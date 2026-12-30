// How each of a sword's strokes goes, a moment at a time (decision 0244; Scene.Swings.cs is the hub): from the right or back from the left; right round; a step in and one straight line; and over the head and down. `t` is how many ticks ago it began. Each says how whoever strikes stands and where their sword is, and paints what is
// seen of the stroke. Angles are in degrees from where one aims, as the stroke goes round; every number is the mock-up's (tools/mockups/swordart/arc.py), which the owner has seen and likes.

using Engine;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static double Slows(double u) => u <= 0 ? 0 : u >= 1 ? 1 : 1 - (1 - u) * (1 - u);
    static double Quick(double u) => u <= 0 ? 0 : u >= 1 ? 1 : 1 - (1 - u) * (1 - u) * (1 - u);
    static double Turned(double degrees) => degrees - 360 * Math.Floor((degrees + 180) / 360);
    static double AxisOf(Heading heading) => heading switch { Heading.East => 0, Heading.South => 90, Heading.West => 180, _ => -90 };
    static Heading Towards(double degrees) => Turned(degrees) is var a && Math.Abs(a) <= 50 ? Heading.East : Math.Abs(a) >= 130 ? Heading.West : a > 0 ? Heading.South : Heading.North;
    static int Way16(double degrees) => ((int)Math.Round(degrees / 22.5) % 16 + 16) % 16;

    // Drawn back, the arm is behind them, not behind their head; and how high over the ground a blade goes round, as it is told to the painter, whose middle is a pixel higher than that.
    const double Wound = -138, Round_ = 1;

    // When the blade sets off, and how many ticks it flies.
    double SetsOff => Math.Max(3, stroke.Lands - 1);
    double FliesFor => 3 + Math.Round(2 * stroke.Look.Heavy);

    // How far a blade of fire or water gives, in degrees at its point; none for any other.
    double Gives => !SwordArt.Gives(stroke.Item) ? 0 : SwordArt.IsAlight(stroke.Item) ? 14 : 20;

    // Whoever strikes, gone so far along where they aim.
    void GoesAlong(ref SwordSeen s, double far)
    {
        (double sin, double cos) = Math.SinCos(stroke.Aim * Math.PI / 180);
        (s.X, s.Y) = (Math.Round(far * cos), Math.Round(far * sin));
    }

    // Their arm pointing so many degrees round from where they aim, and whether what is in the hand is before them.
    void ArmTo(ref SwordSeen s, double arm)
    {
        int way = Way16(stroke.Aim + stroke.Side * arm);
        s.Pose = (stroke.Side > 0 ? FigurePose.Cut : FigurePose.Back) + way;
        s.Before = 8 * Math.Sin(way * Math.PI / 8) > -1;
    }

    // Where the arm and the blade are left, for what comes next.
    void LeavesOff(double arm, double point) => leftAt = (stroke.Aim + stroke.Side * arm, stroke.Aim + stroke.Side * point);

    void HoldsAt(ref SwordSeen s, double point, double bend = 0, double size = 1, double apart = 0)
    {
        (s.Degrees, s.Bend, s.Size) = (stroke.Aim + stroke.Side * point, stroke.Side * bend, size);
        HoldSword(ref s, clockNow, apart);
    }

    // ---- from the right, or back from the left ----

    SwordSeen Cuts(double t)
    {
        double go = SetsOff, flies = FliesFor, k = t - go, heavy = stroke.Look.Heavy, life = 6 + 2 * heavy;
        var s = new SwordSeen { Heading = stroke.Heading };
        // Where it leaves the arm and the blade: low across them; or, if it goes up behind them, held high beside them, so that the hand is seen.
        bool high = stroke.Heading is Heading.East or Heading.West && Math.Sin((stroke.Aim + stroke.Side * 60) * Math.PI / 180) < -0.2;
        (double endArm, double endPoint) = high ? (34, 97) : (62, 134);
        GoesAlong(ref s, k < 0 ? -1.5 * Smooth((t + 1) / go) : 4 * Slows((k + 1) / 2) * (1 - Smooth((k - flies - 6) / 7)));
        if (k < 0)
        {
            double u = Smooth((t + 1) / go), arm = stroke.Arm + (Wound - stroke.Arm) * u, point = stroke.Point + (-168 - 10 * heavy - stroke.Point) * u;
            ArmTo(ref s, arm);
            HoldsAt(ref s, point, Gives * Math.Sin(Math.PI * u));
            LeavesOff(arm, point);
            return s;
        }
        if (k < flies)
        {
            // (The arm goes round with it, and the sword is seen all the way, its trail behind it.)
            double v = Math.Min(1, (k + 1) / flies), on = -120 + 208 * (0.35 * v + 0.65 * Slows(v)), arm = Math.Clamp(on - 10, Wound, 70);
            ArmTo(ref s, arm);
            PaintsArc(s.X, s.Y, Math.Max(-124, on - 60 - 110 * v), on + 3, 0);
            HoldsAt(ref s, on, -Gives * 0.5, apart: Math.Sin(Math.PI * Math.Min(1, 0.35 + 0.5 * v)));
            s.Over = true;
            LeavesOff(arm, on);
            ThrowsBits(k, 70, 7, 0.70);
            return s;
        }
        double g = k - flies, rests = endPoint - (endPoint - 90) * (1 - Slows((g + 1) / 6));
        if (high) (s.Pose, s.Before) = (FigurePose.Raised, false);
        else ArmTo(ref s, endArm - 6 + 6 * Smooth(g / 5));
        if (g < life)
        {
            double n = (g + 1) / (life + 1);
            PaintsArc(s.X, s.Y, -86 + 128 * Smooth(n), 92 + 4 * n, n);
        }
        HoldsAt(ref s, rests, Gives * 1.2 * Math.Exp(-g / 5) * Math.Cos(g * 0.5), apart: 0.7 * Math.Exp(-g / 2.5));
        LeavesOff(endArm, rests);
        return s;
    }

    void PaintsArc(double x, double y, double tail, double head, double gone)
    {
        swingPainter.Arc(stroke.Look, x, y + Round_, stroke.Aim, stroke.Side, tail, head, stroke.Reach, gone);
        if (stroke.Look.Lights <= 0) return;
        // Its light goes with its head, and dies as it does.
        (double sin, double cos) = Math.SinCos((stroke.Aim + stroke.Side * (head - 25)) * Math.PI / 180);
        Lights.Add(new MovingLight { X = PlayerX + x + cos * stroke.Reach * 0.6, Y = PlayerY + y + sin * stroke.Reach * 0.6, Reach = 3.4, Colour = stroke.Look.Light, Strength = stroke.Look.Lights * (1 - gone) });
    }

    // ---- right round ----

    SwordSeen GoesRound(double t)
    {
        double go = SetsOff + 2, whirls = 10 + Math.Round(3 * stroke.Look.Heavy), k = t - go;
        const double Life = 8;
        var s = new SwordSeen { Heading = stroke.Heading };
        if (k < 0)
        {
            double u = Smooth((t + 1) / go), arm = stroke.Arm + (Wound - stroke.Arm) * u, point = stroke.Point + (-172 - stroke.Point) * u;
            GoesAlong(ref s, -2 * u);
            ArmTo(ref s, arm);
            HoldsAt(ref s, point);
            LeavesOff(arm, point);
            return s;
        }
        if (k < whirls)
        {
            double v = Math.Min(1, (k + 1) / whirls), on = -140 + 372 * (0.25 * v + 0.75 * Slows(v));
            // They look where the blade has just been, until the last of it.
            if (v < 0.9) s.Heading = Towards(stroke.Aim + stroke.Side * (on - 50));
            s.Up = Math.Round(3 * Math.Sin(Math.PI * v));
            GoesAlong(ref s, 4 * Slows(v));
            ArmTo(ref s, on - 10);
            PaintsArc(s.X, s.Y - Math.Round(s.Up * 0.5), Math.Max(-140, on - 60 - 190 * Math.Min(1, v * 1.5)), on + 3, 0);
            HoldsAt(ref s, on);
            s.Over = true;
            LeavesOff(Wound, -128);
            ThrowsBits(k - 2, 170, 9, 0.70);
            return s;
        }
        double g = k - whirls, rests = -128 - 26 * Slows((g + 1) / 6);
        GoesAlong(ref s, 4 * (1 - Smooth((g - 4) / 8)));
        ArmTo(ref s, Wound);
        if (g < Life)
        {
            double z = (g + 1) / (Life + 1);
            PaintsArc(s.X, s.Y, -10 + 200 * Smooth(z), 232 + 6 * z, z);
        }
        HoldsAt(ref s, rests);
        LeavesOff(Wound, rests);
        return s;
    }

    // ---- a step in, and one straight line ----

    // How far past the end of the blade the line goes: as far as they step, and a little.
    const double StepsIn = 15, PastIt = 16;

    SwordSeen Lunges(double t, double footY)
    {
        double go = SetsOff + 2, k = t - go, out_, far;
        var s = new SwordSeen { Heading = stroke.Heading };
        leftAt = null;
        if (k < 0)
        {
            double u = Smooth((t + 1) / go);
            (out_, far) = (5 - 10 * u, -4 * u);
        }
        else
        {
            double gone = Quick((k + 1) / 3), back = Smooth((k - 9) / 9);
            (out_, far) = (-5 + 15.5 * gone - 4 * back, -4 + 4 * gone);
        }
        GoesAlong(ref s, far);
        int way = Math.Clamp((int)Math.Round(Turned(stroke.Aim - AxisOf(stroke.Heading)) / 22.5) + 2, 0, 4);
        s.Pose = FigurePose.Lunge + 5 * (out_ < -1 ? 0 : out_ < 6.75 ? 1 : 2) + way;
        s.Before = 8 * Math.Sin((AxisOf(stroke.Heading) + (way - 2) * 22.5) * Math.PI / 180) > -1;
        if (k >= 0)
        {
            double long_ = SwordArt.At(stroke.Item, 0).Long + StepsIn + PastIt;
            swingPainter.Line(stroke.Look, stroke.FootX - PlayerX, stroke.FootY - footY + Round_, stroke.Aim, stroke.Side, long_, stroke.Reach, k);
            swingPainter.Wind(stroke.Look, s.X, s.Y - 2, stroke.Aim, k);
            ThrowsBits(k, 22, 7, 0.80);
            if (k < SwingPainter.LineLasts && stroke.Look.Lights > 0) Lights.Add(new MovingLight { X = stroke.FootX + Math.Cos(stroke.Aim * Math.PI / 180) * long_ * 0.6, Y = stroke.FootY + Math.Sin(stroke.Aim * Math.PI / 180) * long_ * 0.6, Reach = 3.4, Colour = stroke.Look.Light, Strength = stroke.Look.Lights * (1 - k / SwingPainter.LineLasts) });
        }
        HoldsAt(ref s, k >= 0 ? 0 : stroke.Point * (1 - Slows((t + 1) / go * 1.4)));
        return s;
    }

    // ---- over the head and down ----

    SwordSeen ComesDown(GameSession session, double t)
    {
        double go = SetsOff + 5, k = t - go, heavy = stroke.Look.Heavy, up = SwingPainter.Lifted(k, go);
        var s = new SwordSeen { Heading = stroke.Heading, Up = Math.Round(k < 0 ? 2 * Smooth((t + 1) / go) : 2 * (1 - Math.Clamp((k + 1) / 2, 0, 1))) };
        leftAt = null;
        double far = k < 0 ? -2.5 * Smooth((t + 1) / go) : -2.5 + (8 + 2 * heavy) * Slows((k + 1) / 3) - (5.5 + 2 * heavy) * Smooth((k - 10 - 5 * heavy) / 9);
        GoesAlong(ref s, far);
        int way = Math.Clamp((int)Math.Round(Turned(stroke.Aim - AxisOf(stroke.Heading)) / 45) + 1, 0, 2), place = up > 117 ? 0 : up > 66 ? 1 : up > 12 ? 2 : 3;
        s.Pose = FigurePose.Smash + 4 * way + place;
        s.Before = up < 100 && stroke.Heading != Heading.North;
        var way_ = new SwingPainter.Stroke(stroke.Aim, stroke.Heading switch { Heading.South => 1, Heading.North => -1, _ => 0 }, SwordArt.At(stroke.Item, 0).Long, s.X, s.Y + SwingPainter.High - s.Up);
        swingPainter.Band(stroke.Look, way_, stroke.Reach, k);
        (double degrees, double size) = way_.Points(up);
        HoldsAt(ref s, stroke.Side * (degrees - stroke.Aim), 0, size, k < 0 ? 0 : Math.Exp(-k / 4));
        s.Over = s.Before && k is >= 0 and < SwingPainter.Falls;
        // Down: cracks, and what flies up.
        double j = k - SwingPainter.Falls;
        if (j < 0) return s;
        (double x, double y) = (way_ with { Y = s.Y + SwingPainter.High }).Ends;
        swingPainter.Cracks(stroke.Look, x, y, stroke.Aim, j, stroke.Number);
        if (stroke.Struck) return s;
        stroke.Struck = true;
        (double gx, double gy) = (PlayerX + x, PlayerY + session.Player.Body.HalfH - SwingPainter.High + y);
        Temple.Dust.Burst(gx, gy, 8, 58 + 40 * heavy, 26, 0.24, Puffs, 2, 2);
        Temple.Dust.Burst(gx, gy, heavy > 0.5 ? 7 : 5, 62, 150, 0.45, stroke.Look.Bits, 1, 3, shines: stroke.Look.Shines > 0.7);
        Shaking(0.6 + 1.8 * heavy, 0.10 + 0.10 * heavy);
        if (stroke.Look.Lights > 0) flares.Add(new Flare(gx, gy, clockNow, 0.25, 3.6, stroke.Look.Light));
        return s;
    }

    static readonly Engine.Graphics.Rgba[] Puffs = [Engine.Graphics.Rgba.Hex("#ece4ce"), Engine.Graphics.Rgba.Hex("#d2c8b4"), Engine.Graphics.Rgba.Hex("#b4aa9c")];

    // A few bits of what it is of, thrown on the way the blade went, once a stroke, a tick after it set off; gone soon.
    void ThrowsBits(double k, double spread, int many, double from)
    {
        if (stroke.Threw || k < 1) return;
        stroke.Threw = true;
        SwingLook look = stroke.Look;
        for (int n = 0; n < many; n++)
        {
            double at = (stroke.Aim + stroke.Side * fishChance.Between(-0.4, 1.0) * spread) * Math.PI / 180, r = stroke.Reach * fishChance.Between(from, 0.98), fast = fishChance.Between(50.0, 95.0);
            (double sin, double cos) = Math.SinCos(at);
            Temple.Dust.Add(new Dust.Speck
            {
                X = PlayerX + r * cos, Y = PlayerY + 8 + r * sin, H = 9, VX = (-sin * stroke.Side + cos * 0.35) * fast, VY = (cos * stroke.Side + sin * 0.35) * fast, VH = fishChance.Between(0.0, 24.0), Lasts = fishChance.Between(0.12, 0.24), Colour = look.Bits[n % look.Bits.Length],
                Size = n % 3 == 0 ? 2 : 1, Weight = 160, Shines = look.Shines > 0.7,
            });
        }
    }
}
