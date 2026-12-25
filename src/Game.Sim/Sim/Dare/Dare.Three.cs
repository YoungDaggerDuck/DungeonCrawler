// The Stranger is three (Dare.cs is the hub; decision 0152): he is gone in a gust of feathers, and there is one of him on each side of somebody. Their eyes light up one after the other, and one after the other they go through where that one stands. The last of them is he, and
// there is nothing left in his wings.

using Engine;

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How long they stand about somebody before the first goes, how long from one to the next, and when before it goes each stops looking; how far off they stand; what one does.</summary>
    public const double ThriceWaits = 0.85, ThriceEvery = 0.50, ThriceStops = 0.26, ThriceFor = 0.30, ThriceOff = 74, ThriceHarm = 28, ThriceSpent = 1.0;

    void Split(DareState st)
    {
        Being quarry = Quarry(st);
        TavernState tavern = s.Tavern.State!;
        double left = tavern.X * TS, top = tavern.Y * TS, turned = 2 * Math.PI * tavern.Chance.Between(0.0, 1.0);
        Tell(DareMoment.Splits, st.Him.Body.X, st.Him.Body.Y);
        st.Shades.Clear();
        for (int k = 0; k < 3; k++)
        {
            double turn = turned + 2 * Math.PI * k / 3, x = Math.Clamp(quarry.Body.X + ThriceOff * StableMath.Cos(turn), left + West, left + East), y = Math.Clamp(quarry.Body.Y + 0.82 * ThriceOff * StableMath.Sin(turn), top + North, top + South);
            st.Shades.Add(new Shade { Number = k, X = x, Y = y, PreviousX = x, PreviousY = y });
        }
        st.Him.StandAt(st.Shades[2].X, st.Shades[2].Y);
        Do(st, DareAct.Splits);
    }

    void Thrice(DareState st, double dt)
    {
        TavernState tavern = s.Tavern.State!;
        double left = tavern.X * TS, top = tavern.Y * TS, waits = ThriceWaits / Math.Min(1.25, Pace(st));
        Being quarry = Quarry(st);
        foreach (Shade shade in st.Shades)
        {
            (shade.PreviousX, shade.PreviousY) = (shade.X, shade.Y);
            if (shade.Gone) continue;
            double goes = waits + ThriceEvery * shade.Number, t = st.For - goes;
            if (t < -ThriceStops)
            {
                double dx = quarry.Body.X - shade.X, dy = quarry.Body.Y - shade.Y, far = Math.Sqrt(dx * dx + dy * dy);
                if (far > 0.5) (shade.WayX, shade.WayY) = (dx / far, dy / far);
                double on = Math.Clamp(far + 40, SweepsLeast, SweepsMost);
                (shade.FromX, shade.FromY) = (shade.X, shade.Y);
                (shade.ToX, shade.ToY) = (Math.Clamp(shade.X + shade.WayX * on, left + West, left + East), Math.Clamp(shade.Y + shade.WayY * on, top + North, top + South));
                continue;
            }
            if (t < 0) continue;
            if (t < dt) Tell(DareMoment.Sweeps, shade.X, shade.Y);
            double u = Math.Min(1, t / ThriceFor), eased = 1 - (1 - u) * (1 - u);
            (shade.X, shade.Y) = (shade.FromX + (shade.ToX - shade.FromX) * eased, shade.FromY + (shade.ToY - shade.FromY) * eased);
            if (!shade.Landed && Harm(st, shade.X + shade.WayX * 8, shade.Y + shade.WayY * 6, SweepReach, ThriceHarm, shade.WayX * SweepPush, shade.WayY * SweepPush))
            {
                shade.Landed = true;
                Tell(DareMoment.Strikes, shade.X, shade.Y);
            }
            if (u < 1) continue;
            shade.Gone = true;
            if (shade.Number < 2) Tell(DareMoment.Scatters, shade.X, shade.Y);
        }
        Shade he = st.Shades[2];
        (st.Him.Body.X, st.Him.Body.Y, st.Him.Body.VX, st.Him.Body.VY) = (he.X, he.Y, 0, 0);
        (st.WayX, st.WayY) = (he.WayX, he.WayY);
        st.Him.LookTo(he.WayX, he.WayY);
        if (!he.Gone) return;
        st.Shades.Clear();
        (st.Him.Body.VX, st.Him.Body.VY, st.Again) = (he.WayX * 40, he.WayY * 40, 0);
        Spends(st, ThriceSpent);
    }
}
