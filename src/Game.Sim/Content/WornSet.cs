// One set of what is worn (decision 0138). The sets there are, are in WornSets.cs.

namespace Game.Content;

/// <summary>A set: what it is called, what is said of it, in how many pieces it is whole, how much health it gives back and how often, and whether petals spring up in its wearer's steps, which the client shows.</summary>
public sealed record WornSet(string Name, string Title, string Says, int Pieces, double Mends = 0, double MendsEvery = 0, bool Petals = false)
{
    /// <summary>How much faster its wearer digs with a pick, as a share, and how many more pieces of ore each block and each lump gives (decision 0196).</summary>
    public double DigsFaster { get; init; }
    public int Ore { get; init; }

    /// <summary>True for one that the first blow of a fight glances off: every blow that comes once nothing has struck its wearer for a while (Player.Sore; decision 0196).</summary>
    public bool Glances { get; init; }
}
