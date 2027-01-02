// An old shell that somebody has come to (OldShells.cs; decision 0241).

using Game.Worlds;

namespace Game.Sim;

public sealed class OldShell
{
    /// <summary>The corner of the hollow it was found asleep in, in tiles: that is how it is known.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>Where the middle of it is on the ground, in art pixels, and a tick ago; and which way it looks.</summary>
    public double AtX { get; set; }
    public double AtY { get; set; }
    public double PreviousX { get; set; }
    public double PreviousY { get; set; }
    public Heading Way { get; set; } = Heading.South;

    /// <summary>What it is at, and for how long, in seconds.</summary>
    public ShellAct Act { get; set; }
    public double Since { get; set; }

    /// <summary>How often it has been knocked on; how long it is yet until that wakes it again, once it has gone somewhere; and how often it has.</summary>
    public int Knocked { get; set; }
    public double Full { get; set; }
    public int Trips { get; set; }

    /// <summary>True while the player is up on it, and for how long, in seconds; and how far it has walked, in art pixels.</summary>
    public bool Ridden { get; set; }
    public double RiddenFor { get; set; }

    /// <summary>For how long somebody has walked against it, or, up on it, off it, in seconds; and true once whoever is up there has let go of the keys that brought them.</summary>
    public double Leant { get; set; }
    public bool Settled { get; set; }
    public double Walked { get; set; }

    /// <summary>The place it is going to, by its corner; and the way there as far as it has thought it out, by the corners of tiles, with how much of it is behind it.</summary>
    public (int X, int Y)? Goal { get; set; }
    public List<(int X, int Y)> Route { get; } = [];
    public int Along { get; set; }

    /// <summary>True while somebody is near it.</summary>
    public bool Here { get; set; }

    /// <summary>The tile its middle is at the corner of.</summary>
    public (int X, int Y) Corner => ((int)Math.Round(AtX / World.TS), (int)Math.Round(AtY / World.TS));

    /// <summary>True for one of which there is something to keep.</summary>
    public bool Told => Act != ShellAct.Sleeps || Knocked > 0 || Full > 0 || Trips > 0;
}
