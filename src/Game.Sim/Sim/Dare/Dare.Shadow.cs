// The Stranger goes into the floor (Dare.cs is the hub; decision 0152): he melts, and what is left of him is a pool of shadow that comes gliding after somebody, under tables and all. It stops, it boils, and he is out of it at one stroke with all his feathers. Whoever keeps
// going, and does not stand still when it boils, has him before them with nothing left in his wings.

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How long he sinks, and glides at the most; how fast; how near it must be, and for how long, to stop; how long it boils; how far it is felt when he bursts out, what that does, and how long he is spent after it.</summary>
    public const double SinksFor = 0.50, CreepPace = 71, CreepNear = 13, CreepHolds = 0.14, BoilsFor = 0.48, BurstReach = 27, BurstHarm = 17, BurstPush = 280, BurstsFor = 0.30, BurstSpent = 0.85;
    static readonly double[] creepsFor = [2.0, 2.0, 2.2, 2.6, 2.9];

    void Sink(DareState st, double dt)
    {
        Hang(st, dt);
        if (st.For < SinksFor / Pace(st)) return;
        st.Near = 0;
        Do(st, DareAct.Creeps);
    }

    void Creep(DareState st, double dt)
    {
        Being quarry = Quarry(st);
        double dx = quarry.Body.X - st.Him.Body.X, dy = quarry.Body.Y - st.Him.Body.Y, far = Math.Sqrt(dx * dx + dy * dy), fast = CreepPace * Math.Min(1.25, Pace(st)), keep = Engine.StableMath.Exp(-6 * dt);
        // Straight at them, as fast as it can until it is under them.
        double much = far < 1 ? 0 : fast * Math.Min(1, far / 9);
        (double vx, double vy) = far < 1 ? (0.0, 0.0) : (dx / far * much, dy / far * much);
        (st.Him.Body.VX, st.Him.Body.VY) = (vx + (st.Him.Body.VX - vx) * keep, vy + (st.Him.Body.VY - vy) * keep);
        st.Near = far < CreepNear ? st.Near + dt : 0;
        if (st.Near < CreepHolds && st.For < creepsFor[st.Part]) return;
        (st.Him.Body.VX, st.Him.Body.VY, st.Near) = (0, 0, 0);
        Tell(DareMoment.Boils, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Boils);
    }

    void Boil(DareState st)
    {
        (st.Him.Body.VX, st.Him.Body.VY) = (0, 0);
        if (st.For < BoilsFor / Math.Min(1.2, Pace(st))) return;
        double x = st.Him.Body.X, y = st.Him.Body.Y;
        Tell(DareMoment.Erupts, x, y);
        bool met = Thrown(s.Player);
        if (s.Company.Fights) met |= Thrown(s.Company.With!);
        if (met) Tell(DareMoment.Strikes, x, y);
        s.Flight.BlowBack(x, y, BurstReach + 12);
        Do(st, DareAct.Erupts);

        bool Thrown(Being being)
        {
            double dx = being.Body.X - x, dy = being.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > BurstReach + being.HurtRadius) return false;
            if (far < 0.5) (dx, dy, far) = (0, 1, 1);
            return Lands(st, being, BurstHarm, dx / far * BurstPush, dy / far * BurstPush);
        }
    }

    void Erupt(DareState st, double dt)
    {
        Hang(st, dt);
        st.Him.Face(Heading.South);
        if (st.For < BurstsFor) return;
        st.Again--;
        // In the last part he goes down again at once.
        if (st.Again > 0 && WithinReach(st)) Do(st, DareAct.Sinks);
        else
        {
            st.Again = 0;
            Spends(st, BurstSpent);
        }
    }
}
