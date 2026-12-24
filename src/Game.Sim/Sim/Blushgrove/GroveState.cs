// The Blushgrove as it stands (decision 0137): all of what is under way there and what was done that no tile can say. There is one in a world, made when somebody first comes to it and kept from then on; what is lit, picked and opened is in its tiles.
// It is saved (Saves/GroveJson.cs) and hashed (Blushgrove.Mixed): a new field goes into both.

namespace Game.Sim;

public sealed class GroveState
{
    /// <summary>Its north-west corner, in tiles: every place in BlushgrovePlan is counted from there.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>What has been given for good, a bit each (Blushgrove.Hat and the rest).</summary>
    public int Gave { get; set; }

    /// <summary>The old man: whether he has been spoken to; where he is or is on his way to, and from where, the same while he stays; how far along that way he is, in pixels; and how long he has been as he is.</summary>
    public bool Told { get; set; }
    public GroveSeat Man { get; set; }
    public GroveSeat ManFrom { get; set; }
    public double ManGone { get; set; }
    public double ManFor { get; set; }

    /// <summary>His tea: 0 none, 1 he pours, 2 the cup stands ready, 3 it has been drunk, and he has a hat in mind. And how long.</summary>
    public int Tea { get; set; }
    public double TeaFor { get; set; }

    /// <summary>True of an evening; how far the dusk has come, from 0 by day to 1; how long this day or this evening has lasted.</summary>
    public bool Evening { get; set; }
    public double Dusk { get; set; }
    public double DayFor { get; set; }

    /// <summary>True while the player carries a flame.</summary>
    public bool Flame { get; set; }

    /// <summary>Whether the lights are out on the water and for how long, and whether the paper lanterns under the old cherry burn.</summary>
    public bool Boats { get; set; }
    public double BoatsFor { get; set; }
    public bool Papers { get; set; }

    /// <summary>How long ago crumbs were thrown; −1 while there are none.</summary>
    public double CrumbsFor { get; set; } = -1;

    /// <summary>How many bells of the tune have been rung, and how long ago the last was.</summary>
    public int Tune { get; set; }
    public double TuneFor { get; set; }

    /// <summary>Where the player sits (0 nowhere, 1 in the spring, 2 on the cushion), for how long, from where they came; and how long they have been getting out, −1 while they are not.</summary>
    public int Sits { get; set; }
    public double SitsFor { get; set; }
    public double FromX { get; set; }
    public double FromY { get; set; }
    public double OutFor { get; set; } = -1;

    /// <summary>The fox of light: 0 not there, 1 it comes, 2 it goes on, 3 it sits. How long, where it is, in pixels from the corner, the middle of the tile it is on its way to, and which way it looks.</summary>
    public int Fox { get; set; }
    public double FoxFor { get; set; }
    public double FoxX { get; set; }
    public double FoxY { get; set; }
    public double FoxToX { get; set; }
    public double FoxToY { get; set; }
    public bool FoxWest { get; set; }

    /// <summary>How long ago the old cherry was woken; −1 while it sleeps.</summary>
    public double WakesFor { get; set; } = -1;
}
