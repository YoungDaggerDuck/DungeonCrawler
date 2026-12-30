// A house of yesterday that somebody has come to (Yesterdays.cs; decision 0227).

using Game.Content;
using Game.Worlds;

namespace Game.Sim;

public sealed class YesterHouse
{
    /// <summary>The corner of its map, in tiles.</summary>
    public required int X { get; init; }
    public required int Y { get; init; }

    /// <summary>True while somebody is near it.</summary>
    public bool Here { get; set; }

    /// <summary>True while the player has the lantern; and how far its light has gone out from it, from 0 to 1.</summary>
    public bool Carried { get; set; }
    public double Open { get; set; }

    /// <summary>True once what was in the chest has been taken; and once somebody has eaten there, this time.</summary>
    public bool Emptied { get; set; }
    public bool Ate { get; set; }

    /// <summary>True once the lantern has been taken off its stone, ever.</summary>
    public bool Known { get; set; }

    /// <summary>For how long they have been waving, in seconds; less than none while they do not. And how long it is yet until the lantern burns again.</summary>
    public double Waves { get; set; } = -1;
    public double Dark { get; set; }

    /// <summary>Where the lantern stands when nobody has it: the top of its stone, in art pixels.</summary>
    public (double X, double Y) Stone => ((X + YesterdayPlan.PlinthX + 0.5) * World.TS, (Y + YesterdayPlan.PlinthY + 1) * World.TS - 12);

    /// <summary>True for one of which there is something to keep.</summary>
    public bool Told => Carried || Known || Open > 0 || Emptied || Ate || Waves >= 0 || Dark > 0;
}
