// A place of five fires that somebody has come near (Vigils.cs; decision 0226).

namespace Game.Sim;

public sealed class Vigil
{
    /// <summary>The corner of its map, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>True while somebody is near it.</summary>
    public bool Here { get; set; }

    /// <summary>For how long each of the five has burnt, in seconds; less than none for one that does not.</summary>
    public double[] Burns { get; init; } = [-1, -1, -1, -1, -1];

    /// <summary>What is still to step out of a fire: what, in how long, and which fire.</summary>
    public List<(ushort Kind, double In, int Fire)> Coming { get; init; } = [];

    /// <summary>For how long its chest has been opening; less than none while it does not. And for how long whoever lit the fires has been away or dead.</summary>
    public double Opening { get; set; } = -1;
    public double Away { get; set; }

    /// <summary>How many fires burn, and of how many the fire has reached the chest.</summary>
    public int Lit => Count(0);
    public int Seals => Count(Vigils.RunsFor);

    int Count(double least)
    {
        int n = 0;
        foreach (double b in Burns) if (b >= least) n++;
        return n;
    }

    /// <summary>True while anything goes on there that is to be kept.</summary>
    public bool Busy => Lit > 0 || Coming.Count > 0 || Opening >= 0;
}
