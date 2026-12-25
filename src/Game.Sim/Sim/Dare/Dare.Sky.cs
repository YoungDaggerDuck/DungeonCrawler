// The Stranger goes up under the roof (Dare.cs is the hub; decision 0152), where nothing reaches him, and it rains feathers: they are seen coming by their shadows on the floor, everywhere but in some lanes, and in the lanes nobody is hurt. Then his own shadow comes after
// somebody, and he with it.
//
// Between the two parts of his second form it is a storm: feathers, his ravens abreast from one side and from the other, and feathers again. Whoever is still on their feet then has him before them on the floor, out of breath.

namespace Game.Sim;

public sealed partial class Dare
{
    /// <summary>How long he goes up; how long a shower is seen coming, and how long after it the next one comes; what a feather does; how long his own shadow is there before him, and for how much of that it follows; how far the floor is felt to give, and what that does; how long he is spent then.</summary>
    public const double SoarsFor = 0.60, ShowerFalls = 1.0, ShowerAgain = 0.35, ShowerHarm = 13, PlungesFor = 1.05, PlungeStops = 0.38, PlungeReach = 30, PlungeHarm = 18, PlungePush = 300, PlungeSpent = 1.0;

    /// <summary>How many showers there are in one of his tricks; and what comes in the storm, one after the other: a shower, or ravens from the one side and from the other.</summary>
    public const int Showers = 3;
    const string storm = "fwfefwf";

    void Soar(DareState st, double dt)
    {
        Hang(st, dt);
        if (st.For < SoarsFor) return;
        (st.Shower, st.ShowerFor, st.Rest) = (-1, 0, 0.1);
        Do(st, DareAct.Rains);
    }

    void Rain(DareState st, double dt)
    {
        // He is over the middle of the hall, and nobody sees him.
        (st.Him.Body.VX, st.Him.Body.VY) = (0, 0);
        if (st.Shower >= 0)
        {
            st.ShowerFor += dt;
            if (st.ShowerFor < ShowerFalls) return;
            Tell(DareMoment.Rains, s.Player.Body.X, s.Player.Body.Y);
            Pelt(s.Player);
            if (s.Company.Fights) Pelt(s.Company.With!);
            (st.Shower, st.ShowerFor, st.Rest) = (-1, 0, ShowerAgain);
            return;

            void Pelt(Being being)
            {
                if (Pelted(st.Shower, being.Body.X - s.Tavern.State!.X * TS, being.Body.Y - s.Tavern.State.Y * TS)) Lands(st, being, ShowerHarm, 0, 60);
            }
        }
        st.Rest = Math.Max(0, st.Rest - dt);
        if (st.Rest > 0) return;
        if (st.Again <= 0)
        {
            // The shadow begins where they are.
            Being quarry = Quarry(st);
            double left = s.Tavern.State!.X * TS, top = s.Tavern.State.Y * TS;
            st.Him.StandAt(Math.Clamp(quarry.Body.X, left + West, left + East), Math.Clamp(quarry.Body.Y, top + North, top + South));
            Tell(DareMoment.Plunges, st.Him.Body.X, st.Him.Body.Y);
            Do(st, DareAct.Plunges);
            return;
        }
        char comes = st.Storm ? storm[storm.Length - Math.Min(storm.Length, st.Again)] : 'f';
        st.Again--;
        if (comes == 'f')
        {
            (st.Shower, st.ShowerFor) = (Pattern(st), 0);
            Tell(DareMoment.Showers, s.Player.Body.X, s.Player.Body.Y);
        }
        else
        {
            Line(st, comes == 'e');
            st.Rest = 1.7;
        }
    }

    /// <summary>
    /// True for a tile of the hall, told from the hollow's corner, that a shower comes down on. A shower is one of three kinds, and how far its lanes are shifted: lanes from north to south, lanes from west to east, or lanes aslant; three tiles of feathers, and two without.
    /// </summary>
    public static bool Falls(int shower, int tx, int ty) => shower >= 0 && ((shower / 8) switch { 0 => tx, 1 => ty, _ => tx + ty } + shower % 8) % 5 < 3;

    // Whether somebody stands where feathers come down: not if they are as good as in a lane.
    static bool Pelted(int shower, double x, double y)
    {
        const double within = 3;
        for (int k = 0; k < 4; k++)
            if (!Falls(shower, (int)Math.Floor((x + (k % 2 == 0 ? -within : within)) / TS), (int)Math.Floor((y + (k < 2 ? -within : within)) / TS))) return false;
        return true;
    }

    // Which shower it is: one with a lane near enough to be reached, and where they stand not in it already.
    int Pattern(DareState st)
    {
        TavernState tavern = s.Tavern.State!;
        double px = s.Player.Body.X - tavern.X * TS, py = s.Player.Body.Y - tavern.Y * TS, can = Player.Speed * (ShowerFalls - 0.4);
        ushort[] far = s.Tavern.FarFrom(px, py);
        int x = (int)Math.Floor(px / TS), y = (int)Math.Floor(py / TS), best = -1, seen = 0, fallback = 0;
        double nearest = double.MaxValue;
        for (int kind = 0; kind < 3; kind++)
            for (int shift = 0; shift < 5; shift++)
            {
                int shower = kind * 8 + shift;
                double goes = double.MaxValue;
                for (int j = -3; j <= 3; j++)
                    for (int i = -3; i <= 3; i++)
                        if (x + i is >= 0 and < TavernMap.Wide && y + j is >= 0 and < TavernMap.High && !Falls(shower, x + i, y + j) && far[(y + j) * TavernMap.Wide + x + i] is not TavernMap.Never and var tenths) goes = Math.Min(goes, tenths * TS / 10.0);
                if (goes < nearest) (nearest, fallback) = (goes, shower);
                if (goes < 1 || goes > can) continue;
                if (tavern.Chance.Below(++seen) == 0) best = shower;
            }
        return best >= 0 ? best : fallback;
    }

    // Down he comes, where his shadow is.
    void Plunge(DareState st, double dt)
    {
        double lasts = PlungesFor / Math.Min(1.2, Pace(st));
        if (st.For < lasts - PlungeStops)
        {
            Being quarry = Quarry(st);
            Towards(st, quarry.Body.X, quarry.Body.Y, 120, dt);
        }
        else (st.Him.Body.VX, st.Him.Body.VY) = (0, 0);
        if (st.For < lasts) return;
        double x = st.Him.Body.X, y = st.Him.Body.Y;
        Tell(DareMoment.Crashes, x, y);
        bool met = Thrown(s.Player);
        if (s.Company.Fights) met |= Thrown(s.Company.With!);
        if (met) Tell(DareMoment.Strikes, x, y);
        s.Flight.BlowBack(x, y, PlungeReach + 16);
        st.Him.Face(Heading.South);
        if (!st.Storm)
        {
            st.Again = 0;
            Spends(st, PlungeSpent);
            return;
        }
        st.Storm = false;
        st.Ravens.Clear();
        Tell(DareMoment.Drops, x, y);
        Do(st, DareAct.Dazed);

        bool Thrown(Being being)
        {
            double dx = being.Body.X - x, dy = being.Body.Y - y, far = Math.Sqrt(dx * dx + dy * dy);
            if (far > PlungeReach + being.HurtRadius) return false;
            if (far < 0.5) (dx, dy, far) = (0, 1, 1);
            return Lands(st, being, PlungeHarm, dx / far * PlungePush, dy / far * PlungePush);
        }
    }

    // The first part of his second form is over: up, and the storm.
    void Rage(DareState st)
    {
        st.Quills.Clear();
        st.Ravens.Clear();
        (st.Part, st.Turn, st.Storm, st.Again) = (st.Part + 1, 0, true, storm.Length);
        st.Him.Line = LeftAfter(st.Part);
        Tell(DareMoment.Soars, st.Him.Body.X, st.Him.Body.Y);
        Do(st, DareAct.Soars);
    }
}
