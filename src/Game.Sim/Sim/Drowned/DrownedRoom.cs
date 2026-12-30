// A drowned room that somebody has come to (Drowned.cs; decision 0228).

namespace Game.Sim;

public sealed class DrownedRoom
{
    /// <summary>The corner of its map, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>True while somebody is near it.</summary>
    public bool Here { get; set; }

    public DrownedPhase Phase { get; set; }

    /// <summary>For how long it has been at that, in seconds; and how much water is in it, from 1 to none.</summary>
    public double Since { get; set; }
    public double Level { get; set; } = 1;

    /// <summary>Which of its pots are broken, a bit each; how many of its slimes are left; how often the chest's lid has given, three times and it is open; and for how long it has been giving.</summary>
    public int Broken { get; set; }
    public int Slimes { get; set; } = Content.DrownedPlan.Slimes.Length;
    public int Turns { get; set; }
    public double Gives { get; set; } = -1;

    /// <summary>True once its coins have been left lying; and the day fish were last left in it.</summary>
    public bool Strewn { get; set; }
    public int FishOn { get; set; } = -1;

    /// <summary>True for one of which there is something to keep.</summary>
    public bool Told => Phase != DrownedPhase.Full || Broken != 0 || Slimes != Content.DrownedPlan.Slimes.Length || Turns > 0 || Strewn || FishOn >= 0;
}
