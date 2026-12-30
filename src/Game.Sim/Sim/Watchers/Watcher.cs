// One of the watchers (Watchers.cs; decision 0239): stone, stirring, up and about, or fallen. Up it is a creature like any other (Creatures.Watcher), and this says which.

using Game.Content;

namespace Game.Sim;

public sealed class Watcher
{
    /// <summary>Where it stands: the middle of it on the floor, in art pixels. And which way it looks.</summary>
    public required double X { get; set; }
    public required double Y { get; set; }
    public SpotWay Looks { get; set; }

    public WatcherIs Is { get; set; }

    /// <summary>For how long it has been that, in seconds; under nothing while the light is on its way to it.</summary>
    public double For { get; set; }

    /// <summary>The number of the creature it is while it is up; and what health it had left as it turned to stone again, 0 for one that has not been hurt.</summary>
    public int Mob { get; set; }
    public double Health { get; set; }

    /// <summary>True once it has stepped down from its slab; and true from when its hands come down until it is done with that blow.</summary>
    public bool Down { get; set; }
    public bool Struck { get; set; }

    internal ulong Mixed(ulong h)
    {
        h = Hashing.Mix(h, (uint)Looks | (ulong)(uint)Is << 4 | (Down ? 1UL << 8 : 0) | (Struck ? 1UL << 9 : 0) | (ulong)(uint)Mob << 16);
        foreach (double v in (ReadOnlySpan<double>)[X, Y, For, Health]) h = Hashing.Mix(h, v);
        return h;
    }
}
