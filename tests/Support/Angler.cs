// Somebody who fishes as Birger says (decision 0157): asked each tick, it says whether to press, whether to hold and which way to lean, from what a player sees: the float, whether it is under, how what is on the line behaves, how tight the line looks. Told how late it notices anything, it is a quick hand or a slow one.
// The tests catch every fish there is with it, and the film plays the same with a mouse in the window.

using Game.Content;
using Game.Sim;

namespace Tests;

public sealed class Angler(GameSession s, double notices = 0.24, bool leans = false)
{
    /// <summary>What it wants of this tick: a new press, use held, and a push either way.</summary>
    public record struct Wish(bool Press, bool Hold, double X, double Y);

    bool saw, fought;
    double since, turned;

    // How tight the line was, a tick to a place: what it sees is as old as what it notices is late.
    readonly Queue<double> looked = new();

    public Wish Next()
    {
        if (s.Angling.State is not { } st)
        {
            (saw, since) = (false, 0);
            return default;
        }
        switch (st.Act)
        {
            case AngleAct.Bites:
                since += GameSession.Tick;
                if (since < notices) return default;
                return new Wish(true, true, 0, 0);
            case AngleAct.Fights:
                since = 0;
                // What it sees is a moment old.
                if (st.Fighting != fought)
                {
                    turned += GameSession.Tick;
                    if (turned >= notices) (fought, turned) = (st.Fighting, 0);
                }
                else turned = 0;
                looked.Enqueue(st.Tight);
                double tight = looked.Peek();
                if (looked.Count > notices / GameSession.Tick) looked.Dequeue();
                bool holds = fought ? leans && tight < 0.55 : tight < 0.75;
                double dx = st.ToX - st.BankX, dy = st.ToY - st.BankY, far = Math.Max(1, Math.Sqrt(dx * dx + dy * dy));
                // Against the way it runs.
                return new Wish(holds && !saw, saw = holds, leans && fought ? -st.Side * -dy / far : 0, leans && fought ? -st.Side * dx / far : 0);
            default:
                (since, fought, turned, saw) = (0, false, 0, false);
                looked.Clear();
                return default;
        }
    }

    /// <summary>Plays one throw of a session's own, tick by tick, until the line is in again: from where the player stands, at a place in the world. It gives back how many seconds it took.</summary>
    public double Throw(double aimX, double aimY, double atMost = 90)
    {
        s.Input = s.Input with { AimX = aimX, AimY = aimY, UseHeld = false, UsePressed = false, MoveX = 0, MoveY = 0 };
        s.Step();
        s.Input = s.Input with { UseHeld = true, UsePressed = true };
        s.Step();
        s.Input = s.Input with { UseHeld = false };
        double took = 0;
        while (s.Angling.State != null && took < atMost)
        {
            Wish wish = Next();
            s.Input = s.Input with { UsePressed = wish.Press, UseHeld = wish.Hold, MoveX = wish.X, MoveY = wish.Y, AimX = aimX, AimY = aimY };
            s.Step();
            took += GameSession.Tick;
        }
        s.Input = s.Input with { UseHeld = false, UsePressed = false, MoveX = 0, MoveY = 0 };
        return took;
    }
}
