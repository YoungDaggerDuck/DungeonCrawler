// The Stranger as a whirlwind (decision 0153; Scene.Dare.cs is the hub, Dare.Whirl.cs the rules): he turns, wound up in his wings and then with all four of them out; feathers go round him in a funnel, narrow at the floor and broad above, some before him and some behind; and with them whatever stood on the tables. On the floor one sees how far it is felt, and how the
// wind draws. When it is over, everything comes down.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;

namespace Game.Rendering;

public sealed partial class Scene
{
    // How far round he has gone, in turns, clockwise; how fast he goes, in turns a second; and how much of the funnel is up, from 0 to 1.
    double whirlTurn, whirlFast, whirlUp;

    // When it was last over, and where: then what went round in it falls.
    double droppedAt = double.NegativeInfinity, droppedX, droppedY;
    bool broken;

    /// <summary>How fast he turns in the end, in turns a second; how many feathers go round, large and small.</summary>
    const double WhirlTurns = 3.2;
    const int WhirlLarge = 18, WhirlSmall = 44;

    // What of the hall goes round with him, and what of it breaks.
    static readonly TavernServed[] loose = [TavernServed.Mug, TavernServed.Bread, TavernServed.EmptyPlate, TavernServed.Pie, TavernServed.EmptyMug, TavernServed.Tea, TavernServed.Stew];

    // The part of a number after its point, for a number of either sign.
    static double Part(double v) => v - Math.Floor(v);

    // Which way he goes round: while he winds himself up it is the way he will go.
    static double WhirlWay(DareState st) => st.Act == DareAct.Winds ? -st.Side : st.Side;

    // He from the side he has turned to; seen in a mirror he goes round the other way.
    FolkPictures.Look Whirled(DareState st, StrangerPictures own)
    {
        bool back = WhirlWay(st) < 0;
        int eighth = (int)Math.Floor(-Math.Abs(whirlTurn) * 8) & 7;
        SpotWay way = (eighth >> 1) switch { 0 => SpotWay.South, 1 => SpotWay.East, 2 => SpotWay.North, _ => SpotWay.West };
        bool odd = (eighth & 1) != 0, wound = st.Act == DareAct.Winds;
        FolkPictures.Look look = own.King(way, wound ? odd ? KingPose.Wind1 : KingPose.Wind0 : odd ? KingPose.Whirl1 : KingPose.Whirl0);
        return back ? own.Mirrored(look) : look;
    }

    // Moves the whirl on. It is asked for in every frame of the fight, so that what it leaves runs down.
    void TurnWhirl(DareState? st, double between, double passed)
    {
        double t = st == null ? 0 : st.For + between * GameSession.Tick, u = st is { Act: DareAct.Winds } ? Math.Clamp(t / Dare.WindsFor(st), 0, 1) : 0;
        double fast = st?.Act switch { DareAct.Winds => 0.5 + 2.1 * u * u, DareAct.Whirls => WhirlTurns, _ => 0 }, up = st?.Act switch { DareAct.Winds => 0.45 * u * u, DareAct.Whirls => 1, _ => 0 };
        if (st is not { Act: DareAct.Winds or DareAct.Whirls }) (whirlFast, whirlUp) = (0, 0);
        whirlFast += (fast - whirlFast) * (1 - Math.Exp(-8 * passed));
        whirlUp += (up - whirlUp) * (1 - Math.Exp(-6 * passed));
        // Which way it goes is known by its sign, and changes only while it stands still.
        if (st != null && whirlFast > 0) whirlTurn = (Math.Abs(whirlTurn) + whirlFast * passed) * WhirlWay(st);
    }

    void AddWhirl(DareState st, double x, double y, double depth, double up, double t, double clock)
    {
        if (st.Act is not (DareAct.Winds or DareAct.Whirls)) return;
        bool whirls = st.Act == DareAct.Whirls;
        double way = WhirlWay(st), near = whirls ? 1 : t / Dare.WindsFor(st), spin = whirlTurn * Math.Tau;
        AddZone(x, y, Dare.WhirlReach + 3, 0, Math.PI, 0.25 + 0.75 * near, clock, 952);
        Lights.Add(new MovingLight { X = x, Y = y - 4, Reach = 3 + 2.4 * whirlUp, Colour = HisLight, Strength = 0.55 * whirlUp * (0.9 + 0.1 * Math.Sin(clock * 40)) });

        // The wind on the floor, going in and round, under whatever stands there; and the whirlwind itself, half of it behind him and half before.
        bool back = way < 0;
        double shown = whirls ? Math.Min(1, 0.6 + t / 0.4) : 0.7 * near, turned = Math.Abs(whirlTurn);
        PixelCanvas wind = art.King.Wind((int)(turned * 0.42 * 3 * KingArt.WindFrames), back);
        Movers.Add(new Mover { Picture = art.Grove.Blank, Glow = wind, Dims = 1 - 0.62 * shown, OriginX = KingArt.WindReach, OriginY = KingArt.WindReach, X = x, Y = y, Depth = placeTop + 2.4, Order = 1, Id = 955 });
        // While he winds himself up only the wind of it is seen, coming.
        if (whirlUp > 0.08)
            for (int half = 0; half < 2; half++)
            {
                int frame = (int)(turned * 2 * KingArt.WhirlFrames);
                Movers.Add(new Mover { Picture = whirls ? art.King.Whirl(frame, half == 1, back, light: false) : art.Grove.Blank, Glow = art.King.Whirl(frame, half == 1, back, light: true), Dims = 1 - whirlUp * (half == 1 ? 0.92 : 0.70), OriginX = KingArt.WhirlWide / 2, OriginY = KingArt.WhirlFoot, X = x, Y = y, H = 0.25 * up, Depth = depth + (half == 1 ? 0.35 : -0.9), Order = 3, Id = 956 + half });
            }

        // Feathers: the lower the narrower and the quicker. Those of the near half are before him.
        for (int k = 0; k < WhirlLarge + WhirlSmall; k++)
        {
            bool large = k < WhirlLarge;
            double high = Part(k * 0.618034 + (large ? 0.3 : 0)), wide = Part(k * 0.377 + 0.11), here = Part(k * 0.7549);
            if (here > whirlUp * 1.02) continue;
            double a = (Part(k * 0.2741) + whirlTurn * (1.10 - 0.42 * high)) * Math.Tau, far = (12 + 19 * high + 7 * wide) * (0.55 + 0.45 * whirlUp), c = Math.Cos(a), n = Math.Sin(a);
            double bobs = 2.4 * Math.Sin(clock * 5 + k * 1.7), h = 3 + 50 * high * (0.4 + 0.6 * whirlUp) + bobs;
            PixelCanvas picture;
            int half;
            if (large)
            {
                picture = art.Quill((int)Math.Round(Math.Atan2(0.5 * c * way - 0.12, -n * way) / Math.Tau * QuillArt.Turns) & QuillArt.Turns - 1);
                half = QuillArt.Side / 2;
            }
            else
            {
                picture = art.SmallQuill((int)Math.Floor(a * 1.3 + k) & 3);
                half = 2;
            }
            bool before = n > 0;
            Movers.Add(new Mover { Picture = picture, Glow = large && k % 3 != 0 ? art.Tinted(picture, ColdSparks[before ? 1 : 0], 0.35) : null, Dims = before ? 0.1 : 0.45, OriginX = half, OriginY = half, X = x + far * c, Y = y + 0.5 * far * n, H = h + up * 0.25, Depth = depth + (before ? 0.4 + 0.3 * n : -0.7 + 0.3 * n), Order = 3, Id = 5200 + k });
        }

        // And what stood on the tables, further out and slower, each going up and down as it likes.
        for (int k = 0; k < loose.Length; k++)
        {
            if ((k + 1.0) / (loose.Length + 1) > whirlUp) continue;
            (double tx, double ty, double th, bool before) = Loosened(k, x, y, clock);
            Picture thing = TavernOf.Tabled[(int)loose[k] - 1];
            Movers.Add(new Mover { Picture = thing.Colour, Glow = thing.Glow, OriginX = thing.OriginX, OriginY = thing.OriginY - 3, X = tx, Y = ty, H = th, Depth = depth + (before ? 0.9 : -1.2), Order = 3, Id = 5300 + k });
        }
        if (!whirls) return;
        if (plumeChance.Below(3) == 0) Temple.Dust.Burst(x + 20 * Math.Cos(spin), y + 11 * Math.Sin(spin), 2, 70, 40, 0.45, DustTones, 1, 4);
        Shaking(1, 0.1);
    }

    // Where one of the loose things is as it goes round: over which place of the floor, how high, and whether it is before him.
    (double X, double Y, double H, bool Before) Loosened(int k, double x, double y, double clock)
    {
        double a = (Part(k * 0.381966) + whirlTurn * (0.60 + 0.05 * (k % 3))) * Math.Tau, far = 31 + 4 * (k % 3), n = Math.Sin(a);
        return (x + far * Math.Cos(a), y + 0.5 * far * n, 15 + 5 * (k % 4) + 7 * Math.Sin(clock * 3.1 + 2.3 * k), n > 0);
    }

    // It is over: his feathers let go of the air, and the hall gets its mugs back.
    void DropWhirl(double x, double y)
    {
        Plumes(x, y - 24, 46, 150, 70);
        Temple.Dust.Burst(x, y, 26, 130, 40, 0.6, DustTones, 1, 8);
        (droppedAt, droppedX, droppedY, broken) = (tavernClock, x, y, false);
        Shaking(2, 0.25);
    }

    void AddDropped()
    {
        const double lasts = 0.52;
        double t = tavernClock - droppedAt;
        if (t is < 0 or > 1) return;
        if (t < lasts)
            for (int k = 0; k < loose.Length; k++)
            {
                (double fx, double fy, double fh, bool before) = Loosened(k, droppedX, droppedY, droppedAt);
                double u = t / lasts, dx = fx - droppedX, dy = fy - droppedY;
                Picture thing = TavernOf.Tabled[(int)loose[k] - 1];
                Movers.Add(new Mover { Picture = thing.Colour, Glow = thing.Glow, OriginX = thing.OriginX, OriginY = thing.OriginY - 3, X = fx + dx * 0.9 * u, Y = fy + dy * 0.9 * u, H = Math.Max(0, fh * (1 - u * u) + 9 * Math.Sin(Math.PI * u)), Depth = fy + dy * 0.9 * u + (before ? 14 : 2), Order = 3, Id = 5300 + k, ShadowWidth = 5 });
            }
        else if (!broken)
        {
            broken = true;
            for (int k = 0; k < loose.Length; k++)
            {
                (double fx, double fy, _, _) = Loosened(k, droppedX, droppedY, droppedAt);
                bool glass = loose[k] is not (TavernServed.Bread or TavernServed.Pie);
                Temple.Dust.Burst(fx + (fx - droppedX) * 0.9, fy + (fy - droppedY) * 0.9, glass ? 6 : 3, 50, 60, 0.5, glass ? GlassBits : DustTones, 1, 3);
            }
        }
    }
}
