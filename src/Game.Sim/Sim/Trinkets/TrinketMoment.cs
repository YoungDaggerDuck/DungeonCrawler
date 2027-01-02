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

    /// <summary>A vase has taken a blow, and is whole again; cold goes out from them; they have hopped out of a shot's way; something rings on stone; they are in the jar, and out of it; there was a coin in the sack; an ember has burnt somebody, there (decision 0284).</summary>
    VaseBreaks,
    VaseWhole,
    Rimes,
    HopsAside,
    StatueRings,
    JarShuts,
    JarOpens,
    SackHolds,
    EmberBurns,

    /// <summary>A bell rings for a chest, on the side of them where it lies; their shield has let nothing of a blow through; their flask is full again (decision 0286).</summary>
    Tolls,
    ShieldStops,
    Fills,

    /// <summary>The firefly is let out, has found what it was looking for, there, and goes its own way.</summary>
    LetOut,
    Finds,
    Leaves,
}
