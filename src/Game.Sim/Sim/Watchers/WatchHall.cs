// A hall of the watchers that somebody has come near (Watchers.cs; decision 0219).

namespace Game.Sim;

public sealed class WatchHall
{
    /// <summary>The corner of its map, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>True while somebody is near it: only then are its watchers anywhere.</summary>
    public bool Here { get; set; }

    /// <summary>For how long nobody has been in it, in seconds.</summary>
    public double Empty { get; set; }

    /// <summary>How often the lock of its chest has been turned, and how long this turn takes yet; and for how long it has been open, in seconds.</summary>
    public int Turned { get; set; }
    public double Turning { get; set; }
    public double Dark { get; set; }

    public List<Watcher> Folk { get; init; } = [];
}
