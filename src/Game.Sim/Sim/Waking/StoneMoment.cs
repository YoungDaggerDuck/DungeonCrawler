// A moment of the fight with the waking stone that is seen and heard (Waking.Told; decision 0122): the client throws up dust and shakes the screen by it. Nothing in the simulation reads one.

namespace Game.Sim;

public enum StoneMoment : byte
{
    /// <summary>It has woken, and comes up out of the floor.</summary>
    Wakes,

    /// <summary>A hand goes up, or it moves where it stands: stone on stone.</summary>
    Grinds,

    /// <summary>A hand has fallen on a tile.</summary>
    Falls,

    /// <summary>A loosened hand has fallen beside a tile, and shaken it.</summary>
    Shakes,

    /// <summary>It has come down from a hop, or stamped.</summary>
    Lands,

    /// <summary>A pick has struck one of the stones that bind it.</summary>
    Chips,

    /// <summary>One of them has broken, or a piece of the mask.</summary>
    Breaks,

    /// <summary>It goes down into the moss.</summary>
    Dives,

    /// <summary>It has burst up out of the moss.</summary>
    Bursts,

    /// <summary>It drinks the light.</summary>
    Drinks,

    /// <summary>A block of the floor has shot up.</summary>
    Rises,

    /// <summary>A line of blocks goes down again.</summary>
    Sinks,

    /// <summary>The mask is off.</summary>
    Frees,

    /// <summary>The coffer has opened.</summary>
    Opens,
}
