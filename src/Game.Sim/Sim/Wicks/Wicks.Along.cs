// A light thief that comes along (Wicks.cs is the hub; decision 0217): it goes wherever the player goes, its light with it, for a day or more, and carries nothing. Left behind, it is beside them again a moment later. When its time is up it says goodbye and goes out.

using Engine;
using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed partial class Wicks
{
    /// <summary>How fast it goes after the player, how near it stays, from how far off it is put beside them, in art pixels; and how long it takes its leave, in seconds.</summary>
    public const double After = 96, Near = 27, Behind = 15 * TS, Farewell = 2.2;

    /// <summary>Whoever has come along; nothing if nobody has.</summary>
    public WickFriend? Friend { get; private set; }

    void Joins(WickDen d, Wick w)
    {
        d.Folk.Remove(w);
        Friend = new WickFriend { Until = Math.Max(Now, Friend?.Until ?? 0) + 24 * d.Gave };
        Friend.Self.Put(w.Self.X, w.Self.Y, w.Self.Way);
        Tell(WickMoment.Joins, w.Self.X, w.Self.Y);
    }

    void StepFriend(double dt)
    {
        if (Friend is not { } f) return;
        Walker w = f.Self;
        (w.PreviousX, w.PreviousY) = (w.X, w.Y);
        Body body = s.Player.Body;
        double feet = body.Y + body.HalfH, off = OffPlayer(w);
        if (f.Leaves > 0)
        {
            f.Leaves += dt;
            w.Turn(body.X - w.X, feet - w.Y);
            if (f.Leaves < Farewell) return;
            s.Sounds.At(Cues.WickGoesOut, w.X, w.Y);
            Tell(WickMoment.Parts, w.X, w.Y);
            Friend = null;
            return;
        }
        if (Now >= f.Until && off < 6 * TS)
        {
            f.Leaves = dt;
            s.Sounds.At(Cues.WickSqueaks, w.X, w.Y);
            return;
        }
        if (off > Behind || !Wayfinding.Open(s.World, Num.FloorToInt(w.X / TS), Num.FloorToInt(w.Y / TS)))
        {
            Beside(w, body.X, feet);
            return;
        }
        if (off < Near)
        {
            w.Walks = false;
            if (off > 6) w.Turn(body.X - w.X, feet - w.Y);
            return;
        }
        // (Slower as it comes near, so that it does not run into whoever stands still.)
        s.Wayfinding.Walk(w, body.X, feet, off > 3 * TS ? After * 1.35 : After * Math.Clamp((off - Near) / 30 + 0.35, 0.35, 1), dt, out bool lost);
        if (lost && off > 6 * TS) Beside(w, body.X, feet);
    }

    // The nearest place beside the player where it can stand.
    void Beside(Walker w, double x, double y)
    {
        ReadOnlySpan<(int X, int Y)> round = [(-1, 0), (1, 0), (0, 1), (0, -1), (-1, 1), (1, 1), (0, 0)];
        int tx = Num.FloorToInt(x / TS), ty = Num.FloorToInt(y / TS);
        foreach ((int dx, int dy) in round)
        {
            if (!Wayfinding.Open(s.World, tx + dx, ty + dy)) continue;
            w.Put((tx + dx + 0.5) * TS, (ty + dy + 0.6) * TS, w.Way);
            w.Turn(x - w.X, y - w.Y);
            Tell(WickMoment.CatchesUp, w.X, w.Y);
            return;
        }
    }
}
