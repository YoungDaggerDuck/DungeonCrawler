// How a creature goes that goes by hops (decision 0114): a line's Hops in Creatures.cs. It squats, is off the ground for a
// moment and then gathers itself, and only while it is up does it get anywhere; its kind's speed is what it makes over a
// whole hop, so a hopper and a walker of one speed keep pace. What it does is in Game.Sim's Hopping.

namespace Game.Content;

public sealed record HopKind
{
    /// <summary>Seconds it squats before it leaves the ground, is in the air, and gathers itself after.</summary>
    public double Squats { get; init; } = 0.20;
    public double Air { get; init; } = 0.34;
    public double Rests { get; init; } = 0.24;

    /// <summary>For one that zigzags (decision 0269): how far to a side of its way each hop goes, as a share of how far it goes on; one hop to one side and the next to the other.</summary>
    public double Zigs { get; init; }

    /// <summary>The sound of its coming down.</summary>
    public string Lands { get; init; } = "slime.plops";

    /// <summary>The whole of a hop, in seconds.</summary>
    public double Whole => Squats + Air + Rests;
}
