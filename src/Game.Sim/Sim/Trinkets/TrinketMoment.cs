// What the player's trinkets do that is to be seen and heard (Trinkets.Told; decision 0211).

namespace Game.Sim;

public enum TrinketMoment
{
    /// <summary>A hit that counted double, where it landed; one that missed, and one that would have been the last, where the player stands.</summary>
    Echoes,
    Misses,
    Feather,

    /// <summary>Whoever struck them is stung, where that one stands.</summary>
    Stings,

    /// <summary>The hook is thrown, bites, finds nothing to bite, and has brought them there.</summary>
    Thrown,
    Bites,
    Slips,
    Hauled,

    /// <summary>A torch has been set down for them, there.</summary>
    Lights,

    /// <summary>The canary sings of something, there.</summary>
    Sings,

    /// <summary>The bell begins to ring, breaks off, and has brought them home.</summary>
    Rings,
    Breaks,
    Home,

    /// <summary>The firefly is let out, has found what it was looking for, there, and goes its own way.</summary>
    LetOut,
    Finds,
    Leaves,
}
