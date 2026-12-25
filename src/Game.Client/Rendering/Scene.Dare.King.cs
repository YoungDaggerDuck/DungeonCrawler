// The Stranger's second form as a frame shows it, and what it leaves in the hall (decision 0152; Scene.Dare.cs is the hub): how he goes down and gets up again, his quill as it goes round, what he writes and how it burns, the pool he is in the floor, the marks of the feathers
// on their way down, his ravens abreast, and the three of him. All of it comes from the session (Game.Sim's Dare); nothing here decides anything.

using Engine;
using Engine.Graphics;
using Game.Art;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Rendering;

public sealed partial class Scene
{
    static readonly Rgba InkWet = Rgba.Hex("#2a2150"), InkDeep = Rgba.Hex("#17112e"), InkSheen = Rgba.Hex("#6f64b8"), ColdLine = Rgba.Hex("#8fb6ff");

    // The shower that has just come down, and when: its feathers stand there for a moment.
    int fellLast = -1;
    double fellAt = double.NegativeInfinity;

    // Which picture of his second form it is.
    static KingPose KingPoseOf(DareState st, double t, double clock)
    {
        KingPose hovers = KingPose.Hover0 + (int)(clock * 6.4) % 4;
        switch (st.Act)
        {
            case DareAct.Crowns: return t < Dare.CrownedAt + 0.42 ? KingPose.Burst : hovers;
            case DareAct.Raises: return Dare.SwingOf(st) is var up && up == 0 ? KingPose.Reap0 : up % 2 == 1 ? KingPose.Reap2 : KingPose.Reap3;
            case DareAct.Reaps:
            {
                int swing = Dare.SwingOf(st);
                double u = t / Dare.ReapsFor;
                bool back = swing % 2 == 1;
                return u < 0.22 ? swing == 0 ? KingPose.Reap0 : back ? KingPose.Reap2 : KingPose.Reap3 : u < 0.62 ? KingPose.Reap1 : back ? KingPose.Reap3 : KingPose.Reap2;
            }
            case DareAct.Dips: return KingPose.Write0;
            case DareAct.Writes: return KingPose.Write0 + (int)(t * 11) % 2;
            case DareAct.Sinks or DareAct.Creeps or DareAct.Boils: return KingPose.Fold;
            case DareAct.Erupts or DareAct.Calls: return KingPose.Burst;
            case DareAct.Soars: return (int)(t * 9) % 2 == 0 ? KingPose.Sweep0 : KingPose.Hover2;
            case DareAct.Plunges: return KingPose.Burst;
            case DareAct.Draws or DareAct.Gathers: return KingPose.Sweep0;
            case DareAct.Sweeps: return t < Dare.SweepsFor * 0.8 ? KingPose.Sweep1 : KingPose.Sweep2;
            // How he hangs there with nothing left goes by what he has just done.
            case DareAct.Spent: return t > 0.55 ? KingPose.Hover2 : st.Rest == Dare.ReapSpent ? st.Part == Dare.Crowned ? KingPose.Reap3 : KingPose.Reap2 : st.Rest == Dare.BurstSpent ? KingPose.Throw1 : KingPose.Sweep2;
            case DareAct.Aims: return KingPose.Throw0;
            case DareAct.Looses: return KingPose.Throw1;
            case DareAct.Beats: return t < 0.12 ? KingPose.Hover2 : t < 0.26 ? KingPose.Sweep2 : hovers;
            case DareAct.Dazed or DareAct.Yields: return (int)(t * 2.4) % 2 == 0 ? KingPose.Dazed0 : KingPose.Dazed1;
            default: return hovers;
        }
    }

    // How much of him is in the floor, 0 to 1; and how high over it he is besides what he always is: up under the roof, and down again.
    static double GoneInto(DareState st, double t) => st.Act switch
    {
        DareAct.Sinks => Math.Clamp(t / Dare.SinksFor, 0, 1), DareAct.Creeps or DareAct.Boils => 1, DareAct.Erupts => Math.Clamp(1 - t / 0.11, 0, 1), _ => 0,
    };

    static double UpUnder(DareState st, double t)
    {
        if (st.Act == DareAct.Soars) return 300 * Math.Pow(Math.Clamp(t / Dare.SoarsFor, 0, 1), 2.2);
        if (st.Act == DareAct.Plunges) return 330 * (1 - Math.Clamp((t - Dare.PlungesFor + 0.26) / 0.26, 0, 1));
        return 0;
    }

    // While he gets up all the feathers of the hall come back to him.
    void AddGathering(DareState st, double x, double y, double t)
    {
        if (st.Act != DareAct.Crowns || t > Dare.CrownedAt) return;
        double u = t / Dare.CrownedAt;
        for (int k = 0; k < 1 + (int)(3 * u); k++)
        {
            double turn = plumeChance.Next() * Math.Tau, far = 60 + 130 * plumeChance.Next(), quick = 2.4 + 2.2 * u;
            plumes[nextPlume++ % plumes.Length] = new Plume { X = x + far * Math.Cos(turn), Y = y + 0.62 * far * Math.Sin(turn), H = 4 + 20 * plumeChance.Next(), VX = -far * Math.Cos(turn) * quick, VY = -0.62 * far * Math.Sin(turn) * quick, VH = 20 + 30 * u, Lasts = 0.62, Turn = plumeChance.Below(4) };
        }
        Lights.Add(new MovingLight { X = x, Y = y - 6, Reach = 2.2 + 4.2 * u, Colour = HisLight, Strength = 0.35 + 0.7 * u * (0.8 + 0.2 * Math.Sin(t * 31)) });
        Temple.InAir.Add(new TempleView.Laid(art.Halo(16, HisLight), x, y - 20, 0.9 * u));
    }

    // What of the floor will feel something of his: a round, or a part of one, under whatever stands there; the nearer the moment the clearer.
    void AddZone(double x, double y, double radius, double way, double half, double near, double clock, int id)
    {
        PixelCanvas zone = art.King.Zone((int)Math.Round(radius), (int)Math.Round(way / Math.Tau * KingArt.Ways + KingArt.Ways) % KingArt.Ways, half, (int)(clock * 9));
        Movers.Add(new Mover { Picture = art.Grove.Blank, Glow = zone, Dims = 0.62 - 0.52 * Math.Clamp(near, 0, 1), OriginX = zone.Width / 2, OriginY = zone.Height / 2, X = x, Y = y, Depth = placeTop + 2.5, Order = 1, Id = id });
    }

    // ---- the quill ----

    // Where the quill will go round, as a thin cold line on the floor once he has stopped turning; and the streak it leaves in the air as it does.
    void AddReaping(DareState st, double x, double y, double t, double clock)
    {
        if (st.Act is not (DareAct.Raises or DareAct.Reaps) || st.Part < Dare.Crowned) return;
        double way = Math.Atan2(st.WayY, st.WayX), half = Math.Acos(Dare.ReapRound);
        if (st.Act == DareAct.Raises)
        {
            double left = Dare.RaisesFor(st) - t;
            if (left > Dare.StopsTurning) return;
            AddZone(x, y, Dare.ReapReach + 3, way, half, 1 - left / Dare.StopsTurning, clock, 952);
            return;
        }
        // The first and the third go from his right to his left, the second back.
        bool back = Dare.SwingOf(st) % 2 == 1;
        double u = Math.Clamp(t / Dare.ReapsFor, 0, 1), at = way + (back ? -1 : 1) * half * (1 - 2 * u) * -1;
        for (int k = 0; k < 34; k++)
        {
            double behind = k / 34.0 * 1.5, a = at - (back ? -1 : 1) * behind * -1;
            if (Math.Abs(a - way) > half) continue;
            double fades = (1 - k / 34.0) * (1 - 0.4 * u);
            for (int n = 0; n < 5; n++)
            {
                double far = Dare.ReapReach - 3 * n - 2 * (k / 34.0) * n;
                Temple.Lights.Add(new TempleView.Point(Math.Round(x + far * Math.Cos(a)), Math.Round(y - 13 + 0.86 * far * Math.Sin(a)), n == 0 ? Rgba.White : n < 3 ? ColdSparks[1] : ColdLine, 0.62 * fades * (1 - 0.16 * n), n < 2 ? 2 : 1));
            }
        }
    }

    // What he is about to write; what he has written, wet; and how it burns.
    void AddWritten(GameSession session, DareState st, double between, double clock)
    {
        if (Dare.Plans(st))
        {
            Stroke plan = session.Dare.Planned(st);
            for (int k = 0; k <= 60; k++)
            {
                (double px, double py) = plan.At(k / 60.0);
                if ((k + (int)(clock * 30)) % 5 < 3) Temple.Lights.Add(new TempleView.Point(Math.Round(px), Math.Round(py), ColdLine, 0.85, 2));
            }
        }
        for (int n = 0; n < st.Strokes.Count; n++)
        {
            Stroke stroke = st.Strokes[n];
            double t = stroke.For + between * GameSession.Tick, written = Math.Clamp(t / Dare.WritesFor, 0, 1), since = t - Dare.WritesFor - Dare.InkDries;
            // Broad where the nib was pressed, thin where it was drawn; its middle wet.
            const int many = 110;
            for (int k = 0; k <= many * written; k++)
            {
                double u = (double)k / many, burnt = since - Dare.InkRuns * u;
                if (burnt > Dare.InkBurns) continue;
                (double px, double py) = stroke.At(u);
                int broad = 3 + (int)Math.Round(2.4 * Math.Abs(Math.Sin(u * 7.4 + 0.6)) * Math.Min(1, 6 * Math.Min(u, 1 - u) + 0.2));
                Temple.OnFloor.Add(new TempleView.Point(Math.Round(px - broad / 2.0), Math.Round(py - broad / 2.0), burnt > 0 ? InkDeep : InkWet, 0.92, broad));
                if (burnt < 0 && k % 5 == 2) Temple.OnFloor.Add(new TempleView.Point(Math.Round(px - 1), Math.Round(py - 1), InkSheen, 0.8, 1));
            }
            // It shivers before it takes fire.
            if (since is > -0.24 and < 0)
                for (int k = 0; k < 14; k++) if (stroke.At(plumeChance.Next()) is var (sx, sy)) Temple.Lights.Add(new TempleView.Point(Math.Round(sx), Math.Round(sy), ColdSparks[k % 3], 0.9));
            if (since < 0) continue;
            for (int k = 0; k <= 26; k++)
            {
                double u = k / 26.0, burns = since - Dare.InkRuns * u;
                if (burns is < 0 or > Dare.InkBurns) continue;
                (double px, double py) = stroke.At(u);
                // Up at once, and down at the end.
                double grown = Math.Min(1, burns / 0.10) * Math.Min(1, (Dare.InkBurns - burns) / 0.28);
                if (grown < 0.3) continue;
                PixelCanvas flame = art.King.Flame((int)(clock * 13) + k * 5);
                Movers.Add(new Mover { Picture = flame, Glow = flame, Dims = 1 - grown, OriginX = KingArt.FlameWide / 2, OriginY = KingArt.FlameHigh - 1, X = px + (k % 3 - 1), Y = py + 1, Order = 5, Id = 6000 + 40 * n + k });
                if (k % 5 == 0) Lights.Add(new MovingLight { X = px, Y = py, Reach = 2.3, Colour = HisLight, Strength = 0.55 * grown });
                if (k % 7 == 3) Temple.InAir.Add(new TempleView.Laid(art.Halo(12, HisLight), px, py - 5, 0.34 * grown));
            }
        }
    }

    // ---- the floor ----

    // The pool he is while he is in the floor; two eyes look up out of it.
    void AddPool(DareState st, double x, double y, double t, double clock)
    {
        if (st.Act is not (DareAct.Sinks or DareAct.Creeps or DareAct.Boils or DareAct.Erupts)) return;
        double grown = st.Act switch { DareAct.Sinks => t / Dare.SinksFor, DareAct.Erupts => 1 - t / Dare.BurstsFor, _ => 1 };
        int lies = (int)(clock * (st.Act == DareAct.Boils ? 17 : 7));
        PixelCanvas pool = art.King.Pool((int)Math.Round(KingArt.PoolGrows * Math.Clamp(grown, 0, 1)), lies);
        // On the floor, under whatever stands there.
        Movers.Add(new Mover { Picture = pool, OriginX = KingArt.PoolWide / 2, OriginY = KingArt.PoolHigh / 2, X = x, Y = y, Depth = placeTop + 2, Order = 1, Id = 950 });
        Lights.Add(new MovingLight { X = x, Y = y, Reach = 2.6, Colour = HisLight, Strength = 0.45 });
        if (st.Act == DareAct.Creeps)
        {
            for (int e = -1; e <= 1; e += 2)
            {
                double ex = Math.Round(x + 4 * e + 2 * st.WayX * 0), ey = Math.Round(y - 1 + Math.Sin(clock * 3));
                Temple.Lights.Add(new TempleView.Point(ex, ey, HisEyes, 1, 2));
                Temple.Lights.Add(new TempleView.Point(ex, ey, Rgba.White, 0.8));
            }
        }
        if (st.Act != DareAct.Boils) return;
        // How far it will be felt, and what comes up in it.
        double near = Math.Clamp(t / Dare.BoilsFor, 0, 1);
        AddZone(x, y, Dare.BurstReach + 3, 0, Math.PI, near, clock, 953);
        if (plumeChance.Below(2) == 0) Temple.Dust.Burst(x + 24 * (plumeChance.Next() - 0.5), y + 12 * (plumeChance.Next() - 0.5), 1, 14, 70 + 60 * near, 0.4, ColdSparks, 1, 3, shines: true);
        Plumes(x, y - 6, 1, 40, 40 + 50 * near);
    }

    // ---- the sky ----

    // Where feathers will come down: a ring on the floor that draws together; and they themselves in the last of it. And those that have just come down.
    void AddShower(DareState st, double t, double clock)
    {
        if (st.Shower >= 0)
        {
            double u = Math.Clamp((st.ShowerFor + 0.5 * GameSession.Tick) / Dare.ShowerFalls, 0, 1), left = (1 - u) * Dare.ShowerFalls;
            PixelCanvas mark = art.King.Mark((int)(u * KingArt.MarkSteps));
            int k = -1;
            for (int at = 0; at < Pelted; at++)
            {
                (int tx, int ty) = (PeltedLeft + at % PeltedWide, PeltedTop + at / PeltedWide);
                if (!Dare.Falls(st.Shower, tx, ty)) continue;
                k++;
                double x = placeLeft + tx * World.TS + 8, y = placeTop + ty * World.TS + 8;
                Movers.Add(new Mover { Picture = art.Grove.Blank, Glow = mark, Dims = 0.55 - 0.5 * u, OriginX = KingArt.MarkWide / 2, OriginY = KingArt.MarkHigh / 2, X = x, Y = y, Depth = placeTop + 3, Order = 1, Id = 7000 + k });
                double late = left - 0.05 * (k * 7 % 5) / 5;
                if (late > 0.36) continue;
                PixelCanvas falls = art.Quill(8);
                Movers.Add(new Mover { Picture = falls, Glow = art.Tinted(falls, ColdSparks[1], 0.35), OriginX = QuillArt.Side / 2, OriginY = QuillArt.Side / 2 + QuillArt.Reach, X = x, Y = y + 1, H = Math.Max(0, late) * 460, Depth = y + 20, Order = 5, Id = 7200 + k, ShadowWidth = 6 });
            }
        }
        double stood = tavernClock - fellAt;
        if (fellLast < 0 || stood is < 0 or > 0.55) return;
        int n = -1;
        for (int at = 0; at < Pelted; at++)
        {
            (int tx, int ty) = (PeltedLeft + at % PeltedWide, PeltedTop + at / PeltedWide);
            if (!Dare.Falls(fellLast, tx, ty)) continue;
            n++;
            double x = placeLeft + tx * World.TS + 8, y = placeTop + ty * World.TS + 8, shivers = stood < 0.25 ? Math.Round(Math.Sin(stood * 60 + n)) : 0;
            if (stood > 0.4 && (int)(clock * 20 + n) % 2 == 0) continue;
            Movers.Add(new Mover { Picture = art.Quill(8), Glow = art.Tinted(art.Quill(8), ColdSparks[1], 0.2), Dims = Math.Clamp(stood / 0.55, 0, 1), OriginX = QuillArt.Side / 2, OriginY = QuillArt.Side / 2 + QuillArt.Reach, X = x + shivers, Y = y + 1, Order = 4, Id = 7200 + n, ShadowWidth = 5 });
        }
    }

    // The tiles of the hall that a shower may come down on, from its corner behind the bar, counted from the hollow's own.
    const int PeltedLeft = 21, PeltedTop = 7, PeltedWide = 20, PeltedHigh = 13, Pelted = PeltedWide * PeltedHigh;

    // His shadow before he comes down: it grows, and where it will be felt is drawn round it once it has stopped.
    void AddFalling(DareState st, double x, double y, double t, double clock)
    {
        if (st.Act != DareAct.Plunges) return;
        double u = Math.Clamp(t / Dare.PlungesFor, 0, 1);
        PixelCanvas pool = art.King.Pool((int)Math.Round(KingArt.PoolGrows * (0.2 + 0.8 * u)), 0);
        Movers.Add(new Mover { Picture = pool, OriginX = KingArt.PoolWide / 2, OriginY = KingArt.PoolHigh / 2, X = x, Y = y, Depth = placeTop + 2, Order = 1, Id = 951 });
        bool stopped = t > Dare.PlungesFor - Dare.PlungeStops;
        AddZone(x, y, Dare.PlungeReach + 3, 0, Math.PI, stopped ? 1 : 0.35 * u, clock, 954);
        Lights.Add(new MovingLight { X = x, Y = y, Reach = 1.6 + 2.2 * u, Colour = HisLight, Strength = 0.6 * u });
    }

    // ---- the three ----

    // Three of him, all alike, and thin as smoke until their eyes light up: that one goes next.
    void AddShades(DareState st, StrangerPictures own, double between, double t, double clock)
    {
        if (st.Act != DareAct.Splits) return;
        foreach (Shade e in st.Shades)
        {
            if (e.Gone && e.Number < 2) continue;
            double x = Num.Lerp(e.PreviousX, e.X, between), y = Num.Lerp(e.PreviousY, e.Y, between), until = Dare.ThriceWaits + Dare.ThriceEvery * e.Number - t;
            bool wakes = until < Dare.ThriceStops + 0.24, goes = until < 0;
            SpotWay way = Math.Abs(e.WayX) > 1.25 * Math.Abs(e.WayY) ? e.WayX > 0 ? SpotWay.East : SpotWay.West : e.WayY > -0.1 ? SpotWay.South : SpotWay.North;
            FolkPictures.Look look = own.King(way, goes ? -until < Dare.ThriceFor * 0.8 ? KingPose.Sweep1 : KingPose.Sweep2 : wakes ? KingPose.Sweep0 : KingPose.Hover0 + (int)(clock * 6.4 + e.Number) % 4);
            double comes = Math.Clamp(t / 0.3, 0, 1);
            SeenBehind(x, y + 14, 66, 4);
            PixelCanvas colour = wakes || goes ? art.Tinted(look.Colour, HisLight, goes ? 0.10 : 0.18) : own.Ghost(look.Colour);
            Movers.Add(new Mover { Picture = comes < 1 && (int)(clock * 24) % 2 == 0 ? art.Grove.Blank : colour, Glow = wakes || goes ? own.KingShine(look.Colour) : null, OriginX = look.OriginX, OriginY = look.OriginY, X = x, Y = y, H = 4 + 1.6 * Math.Sin(clock * 6 + e.Number), Depth = y + 14, Order = 3, Id = -3 - e.Number, ShadowWidth = 40 });
            Lights.Add(new MovingLight { X = x, Y = y - 2, Reach = wakes ? 4 : 2.6, Colour = HisLight, Strength = wakes ? 0.75 : 0.35 });
            if (wakes && !goes) Temple.InAir.Add(new TempleView.Laid(art.Halo(18, HisLight), x, y - 36, 0.7));
            // Once it has stopped looking, the way it will go.
            if (!goes && until < Dare.ThriceStops)
                for (int k = 2; k < 30; k++) if (k % 3 > 0) Temple.Lights.Add(new TempleView.Point(Math.Round(e.FromX + (e.ToX - e.FromX) * k / 30), Math.Round(e.FromY + (e.ToY - e.FromY) * k / 30), ColdLine, 0.4));
        }
    }
}
