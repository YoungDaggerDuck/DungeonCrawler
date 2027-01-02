// What a creature is at between its blows (decision 0171): Ploys.cs says when it is at which, and where that takes it.

namespace Game.Sim;

public enum Ploy
{
    /// <summary>It comes on, to strike as soon as it is near enough; or because it cannot see whoever it is after, and looks for them.</summary>
    Comes,

    /// <summary>It goes round them, so far off as it means to be just now, and waits for its turn.</summary>
    Rounds,

    /// <summary>It stands and looks at them.</summary>
    Looks,

    /// <summary>It goes backwards, its eyes on them.</summary>
    Backs,

    /// <summary>It turns tail and is off.</summary>
    Flees,

    /// <summary>It has been struck, and springs back out of reach.</summary>
    Springs,

    /// <summary>It has shut itself up in its shell.</summary>
    Shut,

    /// <summary>It was about to strike and has been struck with something heavy: it stands there and has forgotten what it was about to do.</summary>
    Dazed,

    /// <summary>It has hit them and got away with it: it stands there and laughs (decision 0257).</summary>
    Jeers,
}
