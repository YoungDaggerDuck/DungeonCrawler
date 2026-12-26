// Somebody who is at the tavern just now (decision 0141): there is one of each while the player is near enough to see any of it, and nobody else. Where they are, where they are on their way to, and what stands before them. What they look like as they do it is the
// client's to say, from this and the clock. Saved (Saves/TavernJson.cs) and hashed (Tavern.Mixed): a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class Guest
{
    public required Folk Who { get; init; }

    /// <summary>Where their feet are, in pixels from the hollow's north-west corner, and which way they look.</summary>
    public double X { get; set; }
    public double Y { get; set; }
    public SpotWay Way { get; set; }

    /// <summary>What they are doing with their feet.</summary>
    public GuestStep Step { get; set; }

    /// <summary>The place of AmberhollowPlan.Spots they are at or on their way to; −1 for none of them.</summary>
    public int Spot { get; set; } = -1;

    /// <summary>The tile they walk to, and from there the very place, and how they stand at it.</summary>
    public int GoalX { get; set; }
    public int GoalY { get; set; }
    public double ToX { get; set; }
    public double ToY { get; set; }
    public SpotWay ToWay { get; set; }

    /// <summary>The middle of the tile they came to their seat from, which they get up to again.</summary>
    public double BackX { get; set; }
    public double BackY { get; set; }

    /// <summary>How long they have been where they are, and how long they will be, in seconds.</summary>
    public double For { get; set; }
    public double Stays { get; set; }

    /// <summary>How far they have walked, in pixels: their feet go by it.</summary>
    public double Walked { get; set; }

    /// <summary>What stands before them, how much longer it lasts, and how long they have been waiting for something: on their way, for a step nearer to where they walk.</summary>
    public TavernServed Before { get; set; }
    public double Lasts { get; set; }
    public double Waits { get; set; }

    /// <summary>How many things whoever serves has on the tray, and whom they are for next.</summary>
    public int Carries { get; set; }
    public Folk Serves { get; set; }

    /// <summary>True for one who serves, while they come to the player: with what was ordered, or to ask.</summary>
    public bool ForYou { get; set; }

    /// <summary>True once they are on their way out, and gone when they come to the road's foot.</summary>
    public bool Going { get; set; }

    /// <summary>What they did last, and before that, so that nobody does the same twice running.</summary>
    public TavernSpotKind Last { get; set; }
    public TavernSpotKind Before2 { get; set; }

    /// <summary>Which of TavernHides they run to, or hide in (decision 0149); −1 for none, as on any other evening.</summary>
    public int Hide { get; set; } = -1;

    /// <summary>How near to where they walk they have come, in steps of the map (TavernMap); and for how long they still take no heed of others in their way, having come no nearer in a while.</summary>
    public int Nearest { get; set; } = TavernMap.Never;
    public double Pushes { get; set; }

    /// <summary>True where they sit, stand or lie at a place, and not on their way.</summary>
    public bool There => Step == GuestStep.There;
}
