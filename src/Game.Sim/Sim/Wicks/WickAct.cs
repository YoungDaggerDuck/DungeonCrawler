// What a light thief is about (Wicks.cs; decision 0217).

namespace Game.Sim;

public enum WickAct
{
    /// <summary>It stands about by the heap; it is on its way to another place there; it looks up at something bright in the player's hand, and goes after it.</summary>
    Rests, Goes, Stares,

    /// <summary>It is on its way to a torch; it takes it out of the ground; it carries it home; it adds it to the heap; and, caught at it, it runs, with nothing.</summary>
    Out, Grabs, Home, Sets, Flees,

    /// <summary>It hops for joy; it hangs its head; it goes to fetch something out of the heap, brings it, stands by it, and takes it back.</summary>
    Cheers, Sorry, Fetches, Brings, Shows, Returns,
}
