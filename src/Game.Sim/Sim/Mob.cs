// A creature in the world (engine guide §8.6): a being of a kind, in one of its states. Its numbers are its
// kind's (Game.Content.Creatures). What every creature does is in Mobs; what a state does is in that state's
// file (States/); what only one state needs is kept in that state's own record here, and nowhere else.

using Game.Content;

namespace Game.Sim;

public enum MobState
{
    /// <summary>Nothing to chase: it stands or wanders.</summary>
    Idle,

    /// <summary>It has noticed something hostile and goes for it.</summary>
    Chase,

    /// <summary>It winds up, strikes and recovers, and cannot turn until it is done.</summary>
    Attack,

    /// <summary>It has just been hit and can do nothing for a moment.</summary>
    Stagger,

    /// <summary>It is dead and about to be gone.</summary>
    Dying,

    /// <summary>It has the player inside it (decision 0114).</summary>
    Hold,
}

public sealed class Mob : Being
{
    public required CreatureKind Kind { get; init; }

    public MobState State { get; private set; } = MobState.Idle;

    /// <summary>Seconds in the state it is in.</summary>
    public double StateTime { get; internal set; }

    /// <summary>Seconds until it may strike again.</summary>
    public double Rest { get; internal set; }

    /// <summary>The push its state asks for this tick. Mobs moves the body with it.</summary>
    internal double PushX, PushY;

    /// <summary>Idle's own: which way it wanders, and for how much longer.</summary>
    internal (double X, double Y, double For) Wander;

    /// <summary>Which way it wanders, each from −1 to 1 or, for a flight, further; (0, 0) while it stands.</summary>
    public (double X, double Y) Wandering => (Wander.X, Wander.Y);

    /// <summary>How many seconds of its wander, or its flight, are left.</summary>
    public double WanderLeft => Wander.For;

    /// <summary>True while it is in flight from the player (decision 0083): its wander is longer than 1.</summary>
    public bool Fleeing => Wander.X * Wander.X + Wander.Y * Wander.Y > 1.0002;

    /// <summary>Chase's own: seconds since it last saw what it chases.</summary>
    internal double Unseen;

    /// <summary>Attack's own: the way the blow was aimed as it began, and what of it has happened.</summary>
    internal (double X, double Y, bool Lunged, bool Landed) Strike;

    /// <summary>
    /// For one that goes by hops (Hopping): seconds into its hop, or under 0 while it stands; and the way it goes, the speed it
    /// makes over the whole of it.
    /// </summary>
    internal (double For, double X, double Y) Hop = (-1, 0, 0);

    /// <summary>Seconds into its hop, or under 0 while it stands: what it is drawn by.</summary>
    public double HopFor => Hop.For;

    /// <summary>Hold's own: how many blows more open it.</summary>
    internal int Grip;

    /// <summary>Seconds it is held where it stands yet (decision 0124): it cannot walk or hop, though it may still strike what is beside it.</summary>
    public double Held { get; internal set; }

    /// <summary>
    /// True while what it shoots is out (decision 0114): it sees nothing, stands, and is hurt twice as much. Worked out from the
    /// shots each tick.
    /// </summary>
    public bool Blind { get; internal set; }

    /// <summary>Twice as much while its skull is out (decision 0114).</summary>
    public override double Suffers(in Hit hit) => Blind ? 2 : 1;

    /// <summary>True for one that is dying of its own blow, and is not merely killed: an ember slime gone off.</summary>
    public bool Bursting => State == MobState.Dying && Strike.Landed && Blows.Named(Kind.Blow) is { Ends: true };

    /// <summary>
    /// True for a creature the spawn director brought (decision 0062): it roams, and is let go far from the player
    /// (decision 0063). Generation's creatures (guardians) and the console's are not.
    /// </summary>
    public bool Roaming { get; internal set; }

    /// <summary>Ticks running a roaming creature has been far from the player; at Spawning.LetGoAfter it is let go.</summary>
    public int FarFor { get; internal set; }

    /// <summary>True while it winds up for a blow: the warning. The client shows it rearing.</summary>
    public bool WindingUp => State == MobState.Attack && StateTime < (Kind.Shoots.Length > 0 ? Attack.Aims : Blows.Named(Kind.Blow)?.Windup ?? 0);

    /// <summary>Puts back the state it was in, how long it had been in it, and how long it had still to rest.</summary>
    internal void Resume(MobState state, double stateTime, double rest) => (State, StateTime, Rest) = (state, stateTime, rest);

    internal void Enter(MobState state)
    {
        State = state;
        StateTime = 0;
    }

    /// <summary>Turns it to face a direction.</summary>
    internal void Face(double x, double y)
    {
        if (Math.Abs(x) < 1e-9 && Math.Abs(y) < 1e-9) return;
        Heading = Math.Abs(x) >= Math.Abs(y) ? (x > 0 ? Heading.East : Heading.West) : (y > 0 ? Heading.South : Heading.North);
    }

    internal void BeginTick(double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        (PushX, PushY) = (0, 0);
        Rest = Math.Max(0, Rest - dt);
        Held = Math.Max(0, Held - dt);
        StepHits(dt);
    }

    // A creature that is hit can do nothing for a moment; one that is killed is dying.
    public override BodySounds Voice => BodySounds.Of(Kind.Family);

    // One that holds the player keeps its hold until it has been struck often enough.
    public override void WasHit(in Hit hit)
    {
        if (Alive && State == MobState.Hold && --Grip > 0) return;
        Enter(Alive ? MobState.Stagger : MobState.Dying);
    }
}
