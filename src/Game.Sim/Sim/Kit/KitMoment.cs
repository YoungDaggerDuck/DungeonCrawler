// What is to be seen and heard of the useful things out of the lands' chests (Kit.cs, decision 0236): each told once, with a place in art pixels and a number that says more where there is more to say.

namespace Game.Sim;

public enum KitMoment
{
    /// <summary>A bomb has come down and lies there; it goes off, and how many tiles went with it.</summary>
    BombLies, BombBursts,

    /// <summary>A jar of fire has burst; and a hot coal.</summary>
    JarBursts, CoalBursts,

    /// <summary>A straw man is set up; is struck; and falls apart.</summary>
    StrawUp, StrawStruck, StrawFalls,

    /// <summary>A wren has come; has struck something; and goes.</summary>
    WrenComes, WrenPecks, WrenGoes,

    /// <summary>One more tile of a bridge has rolled out; and it lies.</summary>
    BridgeRolls, BridgeLies,

    /// <summary>A torn map has been read; and what it told of has been found where it said.</summary>
    MapRead, CrossLies,

    /// <summary>A berry sticks where it was thrown.</summary>
    BerrySticks,

    /// <summary>A leaf off a wand has hit somebody, and some of it clings to them (the number is whom); one has hit somebody who has leaves on them, and all of them fly; one has gone to pieces on a wall; and one has gone as far as it goes, and is a leaf like any other (decision 0237).</summary>
    LeavesCling,
    LeavesFly,
    LeafBreaks,
    LeafFalls,

    /// <summary>A hatchet of ice sticks in somebody (the number is whom), and bursts with the next (decision 0284).</summary>
    HatchetSticks,
    HatchetBursts,

    /// <summary>The powder in a pick has gone off; how many blocks it took along.</summary>
    PickBursts,

    /// <summary>A draught has been drunk (the number says which, Draught); it will soon be over; and it is over.</summary>
    Drunk, WearsOff, WoreOff,

    /// <summary>Water has stopped bearing somebody.</summary>
    Sinks,

    /// <summary>Cranes of paper are thrown up (decision 0247); one dives; it unfolds where it strikes; and one that found nobody folds itself away (the number is which of the three).</summary>
    CranesUp, CraneDives, CraneUnfolds, CraneFolds,
}
