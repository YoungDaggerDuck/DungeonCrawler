// One of the watchers (Watchers.cs; decision 0219): the tile it stands on, and, while it moves, the one it comes from.

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class Watcher
{
    public required int X { get; set; }
    public required int Y { get; set; }
    public required int FromX { get; set; }
    public required int FromY { get; set; }

    /// <summary>How much of the way from the one tile to the other it has gone: 1 once it stands.</summary>
    public double Gone { get; set; } = 1;

    public SpotWay Looks { get; set; }

    /// <summary>How it bears itself: 0 with its hands folded, 1 with one put out, 2 with both raised.</summary>
    public int Pose { get; set; }

    /// <summary>How long it stands yet before it moves again; and for how long it has stood by somebody who does not look at it.</summary>
    public double Rest { get; set; }
    public double Near { get; set; }

    /// <summary>True while somebody looks at it, and it is stone.</summary>
    public bool Seen { get; set; }

    /// <summary>For how long somebody has leant on it; and true while it goes a tile because they did.</summary>
    public double Leant { get; set; }
    public bool Pushed { get; set; }

    /// <summary>Its middle on the floor, in art pixels.</summary>
    public double AtX => (FromX + (X - FromX) * Gone + 0.5) * World.TS;
    public double AtY => (FromY + (Y - FromY) * Gone + 0.5) * World.TS;

    internal ulong Mixed(ulong h)
    {
        h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)X << 32 | (uint)Y), (ulong)(uint)FromX << 32 | (uint)FromY);
        h = Hashing.Mix(h, (uint)Looks | (ulong)(uint)Pose << 4 | (Seen ? 1UL << 8 : 0) | (Pushed ? 1UL << 9 : 0));
        foreach (double v in (ReadOnlySpan<double>)[Gone, Rest, Near, Leant]) h = Hashing.Mix(h, v);
        return h;
    }
}
