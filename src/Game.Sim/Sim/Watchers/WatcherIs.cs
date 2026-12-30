// What one of the watchers is just now (Watcher.cs; decision 0239).

namespace Game.Sim;

public enum WatcherIs
{
    /// <summary>Stone: nothing harms it, and nobody walks through it.</summary>
    Stone,

    /// <summary>The light of a lamp is in it, and it shakes off its dust.</summary>
    Stirs,

    /// <summary>A creature, that comes for whoever is in the hall.</summary>
    Up,

    /// <summary>Rubble.</summary>
    Fallen,
}
