// One light thief while somebody is near its den (Wicks.cs; decision 0217).

using Game.Content;

namespace Game.Sim;

public sealed class Wick
{
    public Walker Self { get; init; } = new();
    public WickAct Act { get; set; }

    /// <summary>For how many seconds it has been at that, and for how many it stays where it is.</summary>
    public double For { get; set; }
    public double Stays { get; set; }

    /// <summary>Which of the den's places is its own just now (WickPlan.Spots).</summary>
    public int Spot { get; set; }

    /// <summary>True while it carries a torch that burns; and the tile of the one it is after.</summary>
    public bool Torch { get; set; }
    public int AtX { get; set; }
    public int AtY { get; set; }

    /// <summary>Which of the three things is its to fetch, to show and to take back; -1 for none.</summary>
    public int Thing { get; set; } = -1;

    internal void Does(WickAct act) => (Act, For) = (act, 0);

    internal ulong Mixed(ulong h)
    {
        h = Self.Mixed(Hashing.Mix(h, (uint)Act | (ulong)(uint)Spot << 8 | (Torch ? 1UL << 16 : 0) | (ulong)(uint)(Thing + 1) << 20));
        h = Hashing.Mix(Hashing.Mix(h, For), Stays);
        return Hashing.Mix(h, (ulong)(uint)AtX << 32 | (uint)AtY);
    }
}
