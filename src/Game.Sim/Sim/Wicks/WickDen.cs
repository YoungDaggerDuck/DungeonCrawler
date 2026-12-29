// How it stands with one den of the light thieves (Wicks.cs; decision 0217). Its people are there only while the player is near.

namespace Game.Sim;

public sealed class WickDen
{
    /// <summary>The corner of the den, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    public bool Here { get; set; }
    public List<Wick> Folk { get; init; } = [];

    /// <summary>How many torches of the player's lie on the heap; and how many bright things they have been given.</summary>
    public int Taken { get; set; }
    public int Gifts { get; set; }

    /// <summary>How bright the last gift was (WickPlan.Brightness), which says what is set out for it; and whether nothing has been chosen for it yet: three things lie there to choose from, or will as soon as they have done cheering.</summary>
    public int Gave { get; set; }
    public bool Owes { get; set; }
    public double Cheer { get; set; }

    /// <summary>How long until another of them goes out for a torch, in seconds; and until which hour of the world none does.</summary>
    public double Next { get; set; }
    public double Quiet { get; set; }

    internal ulong Mixed(ulong h)
    {
        h = Hashing.Mix(Hashing.Mix(h, (ulong)(uint)X << 32 | (uint)Y), (uint)Taken | (ulong)(uint)Gifts << 16 | (ulong)(uint)Gave << 40 | (Owes ? 1UL << 47 : 0) | (Here ? 1UL << 48 : 0));
        foreach (double v in (ReadOnlySpan<double>)[Cheer, Next, Quiet]) h = Hashing.Mix(h, v);
        foreach (Wick w in Folk) h = w.Mixed(h);
        return h;
    }
}
