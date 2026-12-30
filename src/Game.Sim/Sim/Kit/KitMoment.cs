// What is to be seen and heard of the useful things out of the lands' chests (Kit.cs, decision 0236): each told once, with a place in art pixels and a number that says more where there is more to say.

namespace Game.Sim;

public enum KitMoment
{
    /// <summary>A bomb has come down and lies there; it goes off, and how many tiles went with it.</summary>
    BombLies, BombBursts,

    /// <summary>A jar of fire has burst.</summary>
    JarBursts,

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

    /// <summary>A spark goes on from what it has hit to the next.</summary>
    SparkJumps,

    /// <summary>A dart has made something slow.</summary>
    Slowed,

    /// <summary>A draught has been drunk (the number says which, Draught); it will soon be over; and it is over.</summary>
    Drunk, WearsOff, WoreOff,

    /// <summary>Water has stopped bearing somebody.</summary>
    Sinks,
}
