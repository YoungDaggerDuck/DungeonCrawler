// The Stranger's ravens abreast (Dare.cs is the hub; decision 0152): they gather along one side of the hall, from its north wall to its south, wing to wing, and fly across it. There is one gap. Or one makes one: any of them that is struck is gone.

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How far one raven of a line is from the next; how long they gather, and how fast they come; how much of the line is left open, to either side of its middle; what one does.</summary>
    public const double LineApart = 12.5, LineGathers = 1.0, LinePace = 116, LineOpen = 22, LineHarm = 13, LinePush = 170, CallsFor = 0.85;

    /// <summary>How long after the first the second comes, from the other side, in his second form.</summary>
    public const double LineAgain = 1.5;

    void Call(DareState st, double dt)
    {
        Hang(st, dt);
        Being quarry = Quarry(st);
        st.Him.LookTo(quarry.Body.X - st.Him.Body.X, quarry.Body.Y - st.Him.Body.Y);
        if (st.For < CallsFor / Pace(st)) return;
        if (st.Again-- > 0) Line(st, st.Again % 2 == 0);
        if (st.Again > 0) Do(st, DareAct.Calls);
        else Rested(st, st.Part < Crowned ? 1.6 : 2.2);
    }

    // One line: from the west or from the east, with its gap where somebody can be by the time it is there.
    void Line(DareState st, bool other)
    {
        TavernState tavern = s.Tavern.State!;
        double left = tavern.X * TS, top = tavern.Y * TS, px = s.Player.Body.X - left, py = s.Player.Body.Y - top;
        // From the side that is further from them; the second from the other.
        bool west = px > (West + East) / 2;
        if (other) west = !west;
        double x = west ? West - 24 : East + 24, way = west ? 1 : -1, there = LineGathers + Math.Max(0, Math.Abs(px - x) - 10) / LinePace, can = Player.Speed * Math.Max(0.4, there - 0.55);
        ushort[] far = s.Tavern.FarFrom(px, py);
        int column = (int)Math.Floor(px / TS), best = -1, seen = 0;
        double nearest = double.MaxValue;
        int fallback = (int)Math.Floor(py / TS);
        for (int row = (int)(North / TS) - 1; row <= (int)(South / TS); row++)
        {
            double goes = double.MaxValue;
            for (int i = -2; i <= 2; i++)
                if (column + i is >= 0 and < TavernMap.Wide && far[row * TavernMap.Wide + column + i] is not TavernMap.Never and var tenths) goes = Math.Min(goes, tenths * TS / 10.0);
            if (goes < nearest) (nearest, fallback) = (goes, row);
            // Not where they stand, if there is another: they are to move for it.
            if (goes > can || Math.Abs((row + 0.5) * TS - py) < 26) continue;
            if (tavern.Chance.Below(++seen) == 0) best = row;
        }
        double open = ((best >= 0 ? best : fallback) + 0.5) * TS;
        int number = 16 * (st.Ravens.Exists(static r => r.Number < 16) ? 1 : 0);
        st.Ravens.RemoveAll(r => r.Number >= number && r.Number < number + 16);
        for (double y = North - 20; y <= South + 8; y += LineApart, number++)
        {
            if (Math.Abs(y - open) < LineOpen) continue;
            var raven = new Raven { Id = -10 - number, Number = number, Side = Side.Wild, Health = 1, MaxHealth = 1, HurtRadius = RavenHurt, SafeFor = 0.3, Act = RavenAct.Abreast, WayX = way, WayY = 0, Body = new Body { X = left + x, Y = top + y, HalfW = 3, HalfH = 3 } };
            raven.StandAt(left + x, top + y);
            st.Ravens.Add(raven);
        }
        Tell(DareMoment.Abreast, left + x, top + (North + South) / 2);
    }

    // They hang there until all of them are, and go.
    void Rush(DareState st, double dt)
    {
        if (st.Ravens.Count == 0 || st.Act is DareAct.Flocks or DareAct.Falls or DareAct.Mends || s.Tavern.State is not { } tavern) return;
        double left = tavern.X * TS;
        bool goes = false;
        for (int k = st.Ravens.Count - 1; k >= 0; k--)
        {
            Raven r = st.Ravens[k];
            if (!r.Alive)
            {
                Tell(DareMoment.Scatters, r.Body.X, r.Body.Y);
                st.Ravens.RemoveAt(k);
                continue;
            }
            r.For += dt;
            if (r.Act == RavenAct.Abreast)
            {
                if (r.For < LineGathers) continue;
                (r.Act, r.For) = (RavenAct.Rushes, 0);
                goes = true;
            }
            (r.Body.VX, r.Body.VY) = (r.WayX * LinePace, 0);
            r.Body.X += r.Body.VX * dt;
            if (!r.Landed) r.Landed = Harm(st, r.Body.X, r.Body.Y + 4, DiveReach, LineHarm, r.WayX * LinePush, 0);
            if (r.WayX > 0 ? r.Body.X > left + East + 34 : r.Body.X < left + West - 34) st.Ravens.RemoveAt(k);
        }
        if (goes) Tell(DareMoment.Rushes, s.Player.Body.X, s.Player.Body.Y);
    }
}
