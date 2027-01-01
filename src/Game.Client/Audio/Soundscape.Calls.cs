// What creatures say of themselves (Soundscape.cs is the hub; decision 0074): a creature whose kind has a call
// (CreatureKind.Call: the mudhop's) is heard now and then while it is within hearing of the listener. Each calls once a
// wait of its own, CallShortest to CallLongest seconds of real time, and at a point in that wait of its own, both by its
// id alone; so it never calls oftener than its wait, two side by side are out of step, and nothing is kept or drawn for
// it. It is heard from its side at its distance's strength, at CallLevel, and not under AmbientFloor. It reads bodies
// and changes nothing; the simulation says nothing and draws nothing for it.

using Engine;
using Engine.Audio;
using Game.Content;
using Game.Sim;
using Game.Worlds;

namespace Game.Audio;

public sealed partial class Soundscape
{
    /// <summary>The shortest and longest wait of a creature's call, in seconds of real time.</summary>
    public const double CallShortest = 6, CallLongest = 14;

    /// <summary>What a call is played at against the sounds of what is done (before Lift).</summary>
    public const double CallLevel = 0.7;

    // By creature id: its call (none if it has none, or the bank has it not).
    readonly Sound?[] callSound = new Sound?[Creatures.Count];

    // Seconds of real time the session has been listened to.
    double listened;

    /// <summary>How many calls have been heard.</summary>
    public int Calls { get; private set; }

    /// <summary>A creature's wait between two calls, in seconds, by its id alone.</summary>
    public static double CallWait(int id) => CallShortest + (CallLongest - CallShortest) * (Hash.Bits(id, 0, 0xCA11) / 4294967296.0);

    // Where in its wait a creature calls, as a share of it, by its id alone.
    static double CallPhase(int id) => Hash.Bits(id, 1, 0xCA11) / 4294967296.0;

    void ResolveCalls()
    {
        foreach (CreatureKind kind in Creatures.All)
            callSound[kind.Id] = kind.Call.Length > 0 ? bank.Named(kind.Call) : null;
    }

    // Each creature within hearing whose wait came round in these seconds calls.
    void HearCalls(double seconds)
    {
        double before = listened;
        listened += seconds;
        Body ear = session!.Player.Body;
        IReadOnlyList<Mob> all = session.Mobs.All;
        for (int i = 0; i < all.Count; i++)
        {
            Mob mob = all[i];
            if (callSound[mob.Kind.Id] is not { } sound || !mob.Alive) continue;
            double wait = CallWait(mob.Id), at = CallPhase(mob.Id) * wait;
            if (Math.Floor((listened + at) / wait) == Math.Floor((before + at) / wait)) continue;
            if (Placed(mob.Body.X - ear.X, mob.Body.Y - ear.Y) is not { } from) continue;
            // (Some are quiet while somebody is beside them: decision 0270.)
            if (mob.Kind.Hushes > 0 && (mob.Body.X - ear.X) * (mob.Body.X - ear.X) + (mob.Body.Y - ear.Y) * (mob.Body.Y - ear.Y) < mob.Kind.Hushes * World.TS * mob.Kind.Hushes * World.TS) continue;
            double gain = from.Gain * CallLevel;
            if (gain < AmbientFloor) continue;
            Calls++;
            Play(sound, gain, from.Pan);
        }
    }
}
