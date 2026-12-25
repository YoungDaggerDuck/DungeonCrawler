// The Stranger's second form (Dare.cs is the hub; decision 0152; the owner, 25 December 2026: "Really good boss fight! Keep all existing - add a second harder phase and more different attacks here! He should be quite a bit more difficult!!"). Three parts of him are gone,
// and he goes down on the floor. The house breathes out. Then the candles go out, one after the other, every feather in the hall comes back to him, and he gets up again: half as large again, four wings, a crown, and in his hand the quill he writes with.
//
// He holds two parts more. What he does in them is in Dare.Pen.cs (he strikes with the quill, and writes), Dare.Shadow.cs (he sinks into the floor), Dare.Lines.cs (his ravens abreast), Dare.Sky.cs (he goes up, and it rains feathers) and Dare.Three.cs (he is three).

using Game.Content;

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>For how long he lies there as if it were over; for how long he gets up, and when in it his four wings open; how far that is felt, and how hard.</summary>
    public const double FaltersFor = 2.6, CrownsFor = 3.1, CrownedAt = 2.2, CrownReach = 150, CrownPush = 560;

    /// <summary>True once he is what he is.</summary>
    public static bool IsCrowned(DareState st) => st.Part >= Crowned || st.Act == DareAct.Crowns && st.For >= CrownedAt;

    /// <summary>How long he staggers before he goes down.</summary>
    public const double StaggersFor = 0.45;

    // The nearest place in the hall with room about it, and nothing before it that would hide him.
    (double X, double Y) Clearing(double x, double y)
    {
        double left = s.Tavern.State!.X * TS, top = s.Tavern.State.Y * TS, least = double.MaxValue;
        (double, double) best = (x, y);
        for (int ty = (int)(North / TS) + 1; ty < (int)(South / TS) - 1; ty++)
            for (int tx = (int)(West / TS) + 1; tx < (int)(East / TS); tx++)
            {
                bool clear = true;
                for (int j = 0; j <= 2 && clear; j++)
                    for (int i = -1; i <= 1 && clear; i++) clear = TavernMap.Walks(tx + i, ty + j);
                double px = left + (tx + 0.5) * TS, py = top + (ty + 0.6) * TS, dx = px - x, dy = py - y, far = dx * dx + dy * dy;
                if (clear && far < least) (least, best) = (far, (px, py));
            }
        return best;
    }

    // It looks as if he had had enough.
    void Falter(DareState st)
    {
        st.Quills.Clear();
        st.Ravens.Clear();
        st.Him.Health = Math.Max(1, st.Him.Line);
        (st.FromX, st.FromY) = (st.Him.Body.X, st.Him.Body.Y);
        (st.ToX, st.ToY) = Clearing(st.Him.Body.X, st.Him.Body.Y);
        Tell(DareMoment.Falters, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Falters);
    }

    // He lies there; and then it is dark.
    void Lie(DareState st, double dt)
    {
        // He staggers to where there is room about him, and goes down there.
        double u = Math.Min(1, st.For / StaggersFor), eased = u * (2 - u);
        (st.Him.Body.X, st.Him.Body.Y, st.Him.Body.VX, st.Him.Body.VY) = (st.FromX + (st.ToX - st.FromX) * eased, st.FromY + (st.ToY - st.FromY) * eased, 0, 0);
        st.Him.Face(Heading.South);
        if (st.For < FaltersFor) return;
        Tell(DareMoment.Darkens, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Crowns);
    }

    void Crown(DareState st, double dt)
    {
        Hang(st, dt);
        st.Him.Face(Heading.South);
        if (st.For >= CrownedAt && st.For - dt < CrownedAt)
        {
            // Whoever stands beside him is thrown across the hall; it does not hurt.
            Blast(st.Him.Body.X, st.Him.Body.Y, CrownReach, CrownPush);
            Tell(DareMoment.Crowned, st.Him.Body.X, st.Him.Body.Y);
        }
        if (st.For < CrownsFor) return;
        (st.Part, st.Turn) = (Crowned, 0);
        st.Him.Line = LeftAfter(st.Part);
        Rested(st, 0.8);
    }

    // Blows everybody of the player's side away from a place, and what they have shot with them.
    void Blast(double x, double y, double reach, double push)
    {
        Blow(s.Player);
        if (s.Company.Fights) Blow(s.Company.With!);
        s.Flight.BlowBack(x, y, reach);

        void Blow(Being being)
        {
            double dx = being.Body.X - x, dy = being.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far >= reach) return;
            if (far < 0.5) (dx, dy, far) = (0, 1, 1);
            double much = push * (1 - 0.6 * far / reach);
            being.Body.VX += dx / far * much;
            being.Body.VY += dy / far * much;
        }
    }
}
