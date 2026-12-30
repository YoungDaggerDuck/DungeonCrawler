// A place of five fires that somebody has come near (Vigils.cs; decision 0240).

namespace Game.Sim;

public sealed class Vigil
{
    /// <summary>The corner of its map, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>True while somebody is near it.</summary>
    public bool Here { get; set; }

    /// <summary>For how long each of the five has burnt, in seconds; less than none for one that does not. And which was lit last.</summary>
    public double[] Burns { get; init; } = [-1, -1, -1, -1, -1];
    public int Latest { get; set; } = -1;

    /// <summary>How many waves have been stood: as many seals of the chest are alight.</summary>
    public int Won { get; set; }

    /// <summary>What is still to step out of a fire: what, in how long, and which fire.</summary>
    public List<(ushort Kind, double In, int Fire)> Coming { get; init; } = [];

    /// <summary>Since when the fire lit last has been running to the chest, in seconds: nothing of it is left to fight. Less than none before that.</summary>
    public double Runs { get; set; } = -1;

    /// <summary>What the chest has in it so far, for whoever stops here.</summary>
    public List<(ushort Item, int Count)> Held { get; init; } = [];

    /// <summary>For how long its chest has been opening; less than none while it does not. And for how long whoever lit the fires has been away or dead.</summary>
    public double Opening { get; set; } = -1;
    public double Away { get; set; }

    /// <summary>How many fires burn.</summary>
    public int Lit
    {
        get
        {
            int n = 0;
            foreach (double b in Burns) if (b >= 0) n++;
            return n;
        }
    }

    /// <summary>True from when a fire is lit until it has been stood and has run to the chest.</summary>
    public bool Fighting => Lit > Won;

    /// <summary>True while it is somebody's to say whether that was all, or whether they light the next.</summary>
    public bool Asks => Won > 0 && !Fighting && Opening < 0;

    /// <summary>True while anything goes on there that is to be kept.</summary>
    public bool Busy => Lit > 0 || Coming.Count > 0 || Opening >= 0;
}
