// A hall of the watchers that somebody has come near (Watchers.cs; decision 0239).

namespace Game.Sim;

public sealed class WatchHall
{
    /// <summary>The corner of its map, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>True while somebody is near it: only then does anything go on in it.</summary>
    public bool Here { get; set; }

    /// <summary>For how long nobody has been in it, in seconds.</summary>
    public double Empty { get; set; }

    /// <summary>How many pairs of them have been woken, and how long ago the last of these was; before the first, for how long the chest has been open. In seconds, and only while somebody is in there.</summary>
    public int Pairs { get; set; }
    public double Since { get; set; }

    public List<Watcher> Folk { get; init; } = [];
}
