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

    /// <summary>It is a chest, and runs from whoever would open it (decision 0212).</summary>
    Bolt,

    /// <summary>It is a heap of bones (decision 0256): it lies there, and may get up again.</summary>
    Fallen,

    /// <summary>It calls such a heap up again (decision 0256); or it mends one of its own, or blows its horn (decision 0257).</summary>
    Calls,

    /// <summary>It is about to be somewhere else, is nowhere, and is there (decision 0259, Blink).</summary>
    Blinks,

    /// <summary>It runs from whoever is near, and strikes nobody (decision 0265, Flee).</summary>
    Flees,

    /// <summary>It takes down the rock between it and whoever it is after (decision 0265, Tunnel).</summary>
    Digs,

    /// <summary>It goes up its thread, is gone under the roof, and comes down before them (decision 0268, Climb).</summary>
    Climbs,

    /// <summary>It is off through the air, having struck (decision 0269, Glide).</summary>
    Glides,

    /// <summary>It is a cloak on the floor, and goes along it (decision 0274, Sink).</summary>
    Sinks,
}

public sealed partial class Mob : Being
{
    public required CreatureKind Kind { get; init; }

    public MobState State { get; private set; } = MobState.Idle;

    /// <summary>Seconds in the state it is in.</summary>
    public double StateTime { get; internal set; }

    /// <summary>Seconds until it may strike again; under 0, for how long it has been ready to (decision 0171: whoever has waited longest is next).</summary>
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
    /// Chase's own (decision 0171, Ploys.cs): what it is at between its blows, for how much longer in seconds, which way about it goes (1 or -1), and how far off it means to be, in tiles.
    /// </summary>
    internal (Ploy Is, double For, int Way, double Off) Mind = (Ploy.Comes, 0, 1, 0);

    /// <summary>How many blows it has struck on the heels of the first; how many it has taken since it last shut itself up; whether its last blow met anybody; and whether it means to strike again on the heels of it.</summary>
    internal int Struck, Taken;
    internal bool Met, Heels;

    /// <summary>True for one that is roused: it answers a blow, and nothing puts it off that. It is seen to steam.</summary>
    public bool Roused { get; internal set; }

    /// <summary>What it is at, while it is after somebody.</summary>
    public Ploy Does => State == MobState.Chase ? Mind.Is : Ploy.Comes;

    /// <summary>True while it has forgotten what it was about to do (decision 0171): stars go round over its head.</summary>
    public bool Dazed => State is MobState.Stagger or MobState.Chase && Mind.Is == Ploy.Dazed;

    /// <summary>What it will be at as soon as it has come to itself, or its blow is over.</summary>
    public Ploy Meant => Mind.Is;

    /// <summary>For how much longer it is at that, in seconds.</summary>
    public double MindFor => Mind.For;

    /// <summary>True while it has shut itself up, and for how long yet.</summary>
    public bool ShutUp => State == MobState.Chase && Mind.Is == Ploy.Shut;
    public double ShutFor => ShutUp ? Mind.For : 0;

    /// <summary>True for one that is beside itself: so little of its health is left that it does not care any more.</summary>
    public bool Wild => Alive && (Health < MaxHealth * Kind.Manner.Wild || Fury > 0);

    /// <summary>For how many seconds yet it is furious, because somebody of its own has made it so (decision 0257, Helping): it is beside itself, and hits harder.</summary>
    public double Fury { get; set; }

    /// <summary>For how long yet it is at having slipped, in seconds (States/Slip.cs): 0 for one that is on its feet.</summary>
    public double Slipping { get; internal set; }

    /// <summary>For how long yet it cannot be somewhere else again, in seconds (CreatureKind.Blinks).</summary>
    public double BlinkRest { get; internal set; }

    /// <summary>How much harder one hits that is furious.</summary>
    public const double FuryHits = 1.35;

    /// <summary>How it differs from others of its kind in one thing or another, from -1 to 1: by its number, and always the same.</summary>
    internal double Own(int thing) => 2 * Engine.Hash.Hash2(Id, thing, 0x171) - 1;

    /// <summary>Which way its blow goes, or went last: what a run is drawn by (decision 0170).</summary>
    public (double X, double Y) Strikes => (Strike.X, Strike.Y);

    /// <summary>
    /// For one that goes by hops (Hopping): seconds into its hop, or under 0 while it stands; and the way it goes, the speed it
    /// makes over the whole of it.
    /// </summary>
    internal (double For, double X, double Y) Hop = (-1, 0, 0);

    /// <summary>For one that zigzags: to which side its last hop went (HopKind.Zigs).</summary>
    internal int Zig = 1;

    /// <summary>Seconds into its hop, or under 0 while it stands: what it is drawn by.</summary>
    public double HopFor => Hop.For;

    /// <summary>Hold's own: how many blows more open it; and Bolt's: how many it has had.</summary>
    internal int Grip;

    /// <summary>Seconds it is held where it stands yet (decision 0124): it cannot walk or hop, though it may still strike what is beside it.</summary>
    public double Held { get; internal set; }

    /// <summary>For how long yet leaves off a wand cling to it, in seconds (decision 0237): the next that hits it sets them all flying.</summary>
    public double Leafy { get; internal set; }

    /// <summary>For how long it goes on hurting from the bees' own sword, and how many stings are in it (Feats.cs, decision 0238).</summary>
    public double StungFor { get; internal set; }

    /// <summary>How much of its pace a creature has left with silk round its legs; and one that is heavy (CreatureKind.Steady), which tears at it.</summary>
    public const double Crawls = 0.36, HeavyCrawls = 0.6;

    /// <summary>For how long yet it has silk round its legs, in seconds (decision 0247; ShotKind.Binds); 0 for one that has none.</summary>
    public double BoundFor { get; internal set; }

    /// <summary>How much of its pace a creature has left while it is cold; and for how long yet it is, in seconds (decision 0282; ShotKind.Chills).</summary>
    public const double ColdPace = 0.6;
    public double ChilledFor { get; internal set; }
    public int Stings { get; internal set; }

    /// <summary>For how long yet poison is in it, in seconds (decision 0284; BlowKind.Venom). It hurts, and puts it off nothing.</summary>
    public double VenomedFor { get; internal set; }

    /// <summary>True for one that a hatchet of ice sticks in, where others have leaves on them (Leafy).</summary>
    public bool Iced { get; internal set; }

    /// <summary>It is knocked over, and lies there for so many seconds with its head going round (decision 0284).</summary>
    internal void FallsOver(double lasts)
    {
        if (!Alive || State is MobState.Fallen or MobState.Dying) return;
        Enter(MobState.Chase);
        (Mind, Held, Rest) = ((Ploy.Dazed, lasts, Mind.Way, 0), Math.Max(Held, lasts), Math.Max(Rest, lasts + 0.3));
    }

    /// <summary>For one that is there only for a while (bees out of their hive, decision 0213): for how long it has been, in seconds.</summary>
    public double Lived { get; internal set; }

    /// <summary>
    /// True while what it shoots is out (decision 0114): it sees nothing, stands, and is hurt twice as much. Worked out from the
    /// shots each tick.
    /// </summary>
    public bool Blind { get; internal set; }

    /// <summary>Twice as much while its skull is out (decision 0114); a fifth while it is shut up in its shell (decision 0171).</summary>
    public override double Suffers(in Hit hit) => Blind ? 2 : Kind.OfStone && (ShutUp || State == MobState.Idle) ? hit.Cracks ? StoneBy : 0.2 : hit.Cleaves ? 1 : ShutUp ? 0.2 : Kind.Brittle && !hit.Within ? hit.Cracks ? CrackedBy : hit.Breaks ? 1.2 : Blunts : 1;

    /// <summary>How many of the things it is made of still stand one on another (CreatureKind.Stacked); 0 for one that is a single thing.</summary>
    public int Pieces => Kind.Stacked == 0 ? 0 : Math.Clamp((int)Math.Ceiling(Kind.Stacked * Health / MaxHealth - 1e-9), 1, Kind.Stacked);

    /// <summary>What a pick's stroke does to fired clay, times over, and what of any other blow gets through (CreatureKind.Brittle).</summary>
    public const double CrackedBy = 7, Blunts = 0.3;

    /// <summary>What a pick's stroke does to one of stone, times over, while it is stone (CreatureKind.OfStone).</summary>
    public const double StoneBy = 3;

    /// <summary>True for one that is dying of its own blow, and is not merely killed: an ember slime gone off.</summary>
    public bool Bursting => State == MobState.Dying && Strike.Landed && Blow is { Ends: true };

    /// <summary>
    /// True for a creature the spawn director brought (decision 0062): it roams, and is let go far from the player
    /// (decision 0063). Generation's creatures (guardians) and the console's are not.
    /// </summary>
    public bool Roaming { get; internal set; }

    /// <summary>
    /// For one that lives in a camp (decision 0216): the number of its camp, 0 for any other creature; which of its places is its own (CampPlan's posts); whether it sleeps; and how many of the player's coins it has on it.
    /// </summary>
    public int Camp { get; internal set; }
    public int Post { get; internal set; }
    public bool Asleep { get; internal set; }
    public int Purse { get; internal set; }

    /// <summary>For a goblin (decision 0258): it is in its hut, where nobody sees it or can touch it; it is up in the tower, where no blade reaches it, and its body is where it is seen.</summary>
    public bool Inside { get; internal set; }
    public bool Perched { get; internal set; }

    /// <summary>Up there one stands with all of oneself in the way: an arrow that is seen to meet it does.</summary>
    public override double HurtRadius { get => base.HurtRadius + (Perched ? 3 : 0); init => base.HurtRadius = value; }

    /// <summary>True for one that belongs to the water of a drowned room: it is there while that is out, and goes with it as it comes back (Drowned.cs, decision 0228).</summary>
    public bool OfWater { get; internal set; }

    /// <summary>Turns it to look one way.</summary>
    internal void LooksTo(SpotWay way) => (Heading, Upward) = way switch { SpotWay.East => (Heading.East, false), SpotWay.North => (Heading.North, true), SpotWay.West => (Heading.West, false), _ => (Heading.South, false) };

    /// <summary>Ticks running a roaming creature has been far from the player; at Spawning.LetGoAfter it is let go.</summary>
    public int FarFor { get; internal set; }

    /// <summary>True from the moment it makes ready to strike until that has landed, or missed, or is on its way.</summary>
    public bool AtIt => State == MobState.Attack && !Strike.Landed && !(Strike.Lunged && Shoots.Length > 0);

    /// <summary>How impatient it is, from 0 to 1: it has been ready to strike for a while, and nothing has come of it. The more so, the farther off it lets fly.</summary>
    public double Itches => Rest >= 0 ? 0 : Math.Clamp((-Rest - 0.35) / 0.9, 0, 1);

    /// <summary>True while it winds up for a blow: the warning. The client shows it rearing.</summary>
    public bool WindingUp => State == MobState.Attack && StateTime < (Shoots.Length > 0 ? AimsFor : Blow?.Windup ?? 0);

    /// <summary>For one that shoots: how long it makes ready, in seconds.</summary>
    public double AimsFor => Kind.AimsFor > 0 ? Kind.AimsFor : Attack.Aims;

    /// <summary>Puts back the state it was in, how long it had been in it, and how long it had still to rest.</summary>
    internal void Resume(MobState state, double stateTime, double rest) => (State, StateTime, Rest) = (state, stateTime, rest);

    internal void Enter(MobState state)
    {
        State = state;
        StateTime = 0;
    }

    /// <summary>
    /// True while it looks up the screen. One that keeps its eyes on somebody (MannerKind.Eyes) and looks to a side is drawn half toward us or, looking up, half from behind (decision 0261): straight from the side it is never seen.
    /// </summary>
    public bool Upward { get; internal set; }

    /// <summary>The way it looks, as it is seen to: the length of it is one.</summary>
    public (double X, double Y) LooksAlong => Heading switch
    {
        Heading.South => (0, 1),
        Heading.North => (0, -1),
        var side => !Kind.Manner.Eyes ? (side == Heading.East ? 1 : -1, 0) : Upward ? (side == Heading.East ? 0.87 : -0.87, -0.5) : (side == Heading.East ? 0.8 : -0.8, 0.6),
    };

    // How far aside of straight down the screen one that is drawn from six sides still shows its front, and aside of straight up its back, as slopes; how much farther once it does; and how far over level it looks before it looks the other way, up or down. (Without the last two it would flicker between two pictures.)
    const double Front = 0.53, Back = 0.49, Keeps = 1.22, Level = 0.09;

    /// <summary>Turns it to face a direction.</summary>
    internal void Face(double x, double y)
    {
        double across = Math.Abs(x), along = Math.Abs(y);
        if (across < 1e-9 && along < 1e-9) return;
        if (Kind.Manner.Eyes) (Heading, Upward) = Side6(x, y, keeps: false);
        else Heading = across >= along ? (x > 0 ? Heading.East : Heading.West) : (y > 0 ? Heading.South : Heading.North);
    }

    /// <summary>The same, but not from one side to another over nothing: going nearly aslant it stays as it is, or it would flicker between two pictures (decision 0171).</summary>
    internal void Turn(double x, double y)
    {
        if (SinceTurn < Kind.TurnsEvery || Math.Abs(x) < 1e-9 && Math.Abs(y) < 1e-9) return;
        (Heading, bool) was = (Heading, Upward);
        if (Kind.Manner.Eyes) (Heading, Upward) = Side6(x, y, keeps: true);
        else
        {
            (double hx, double hy) = LooksAlong;
            double along = x * hx + y * hy, across = Math.Abs(x * hy) + Math.Abs(y * hx);
            if (along <= 0 || along < 0.68 * across) Face(x, y);
        }
        if ((Heading, Upward) != was) SinceTurn = 0;
    }

    // Which of its six sides is seen of one that looks that way: toward us, away from us, and to either side up the screen or down it.
    (Heading, bool) Side6(double x, double y, bool keeps)
    {
        double across = Math.Abs(x), along = Math.Abs(y), straight = y > 0 ? Front : Back;
        Heading ahead = y > 0 ? Heading.South : Heading.North;
        if (keeps) straight *= Heading == ahead ? Keeps : 1 / Keeps;
        return (across < straight * along ? ahead : x > 0 ? Heading.East : Heading.West, y < (!keeps ? 0 : Upward ? Level : -Level) * across);
    }

    /// <summary>Where it looks this tick, if not at whoever it is after (Gaze): a way. It is forgotten as each tick begins, so whatever has it look elsewhere says so each tick.</summary>
    internal (double X, double Y)? Looks;

    /// <summary>How long ago it turned so, in seconds: it does not do it twice in a quarter of a second.</summary>
    internal double SinceTurn = 1;

    internal void BeginTick(double dt)
    {
        (PreviousX, PreviousY) = (Body.X, Body.Y);
        (PushX, PushY, Looks) = (0, 0, null);
        Rest = Math.Max(-60, Rest - dt);
        Held = Math.Max(0, Held - dt);
        Leafy = Math.Max(0, Leafy - dt);
        Fury = Math.Max(0, Fury - dt);
        BlinkRest = Math.Max(0, BlinkRest - dt);
        SinceTurn = Math.Min(1, SinceTurn + dt);
        StepHits(dt);
    }

    // A creature that is hit can do nothing for a moment; one that is killed is dying.
    public override BodySounds Voice => BodySounds.Of(Kind.Family);

    // How long he takes, in seconds, to think of something else once he has been made to let go.
    const double LetGoRests = 0.3;

    // One that holds the player keeps its hold until it has been struck often enough.
    public override void WasHit(in Hit hit)
    {
        // (What is in it already hurts, and puts it off nothing.)
        if (Alive && hit.Within && VenomedFor > 0) return;
        if (Alive && State == MobState.Hold && --Grip > 0) return;
        if (State == MobState.Fallen || !Alive && Kind.Heaps)
        {
            Falls();
            return;
        }
        // Somebody who draws on others lets go of them as soon as he is struck himself (decision 0275).
        if (Alive && Reap.Out(this))
        {
            if (hit.Slight || hit.Within) return;
            Repertoire.Over(this);
            Rest = Math.Max(Rest, LetGoRests);
            Enter(MobState.Stagger);
            return;
        }
        // One shut up in its shell hardly feels it. And one that has begun to make ready to strike goes through with it (decision 0171, the owner's word), unless what struck it is heavy, and it is not off yet, and is not too heavy itself (decision 0170).
        bool breaks = AtIt && hit.Breaks && WindingUp && !Kind.Steady;
        if (Alive && !breaks && (Kind.Reels <= 0 || ShutUp || AtIt || State == MobState.Blinks || State is MobState.Calls or MobState.Attack && Kind.Steady)) return;
        // (Struck again while it still reels from the last, it does not begin to reel anew: or whoever only strikes fast enough holds anybody where they stand, a brute too, and is never struck back.)
        if (Alive && State == MobState.Stagger && !breaks) return;
        Enter(Alive ? MobState.Stagger : MobState.Dying);
        if (Alive && breaks) (Mind, Rest) = ((Ploy.Dazed, Ploys.DazedFor, Mind.Way, Mind.Off), Math.Max(Rest, Ploys.DazedFor + 0.5));
    }
}
