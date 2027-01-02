// What there is to be seen and heard of a cart (decision 0214; Riding.Told).

namespace Game.Sim;

public enum RideMoment
{
    /// <summary>Somebody gets in; and out.</summary>
    GetsIn,
    GetsOut,

    /// <summary>It goes from one tile onto the next, and how fast.</summary>
    Rolls,

    /// <summary>It runs into the end of its rails, or into something on them, and how fast.</summary>
    Bumps,

    /// <summary>It runs somebody over.</summary>
    RunsOver,

    /// <summary>A jar over the rails wakes as it goes by.</summary>
    JarWakes,

    /// <summary>The ore in one that is full is tipped out.</summary>
    Tips,

    /// <summary>It runs into boards and they crack; it goes through them; it flies off the end of its rails; and is down on them again, on the other side (decision 0232).</summary>
    Cracks,
    Crashes,
    Leaps,
    Lands,
}
