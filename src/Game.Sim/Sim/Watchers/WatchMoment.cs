// What there is to be seen and heard of the watchers (Watchers.Told; decision 0219): the number is which of them, or 0.

namespace Game.Sim;

public enum WatchMoment
{
    /// <summary>One goes a tile; somebody has looked round, and it stands still where it is; it strikes; and the chest is open, and all of them know it.</summary>
    Scrapes, Stops, Strikes, Wakes,

    /// <summary>The lock is turned (the number is how often it has been); and a lamp goes out.</summary>
    Turns, LampDies,
}
