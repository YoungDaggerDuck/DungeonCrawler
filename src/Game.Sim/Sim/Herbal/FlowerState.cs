// A flower of the green book out in the world, while an errand asks for it and it has not been found (Herbal.cs; decision 0158). Saved (Saves/HerbalJson.cs) and hashed (Herbal.Mixed): a new field goes into both. Places are in the world's art pixels.

using Game.Content;

namespace Game.Sim;

public sealed class FlowerState
{
    public required FlowerKind Kind { get; init; }

    /// <summary>True once a place has been found for it, for which the world there has to be made; and where its foot is. For the crab that is the crab's; for the lilies the middle of the four.</summary>
    public bool Stands { get; set; }
    public double X { get; set; }
    public double Y { get; set; }

    /// <summary>What it is at, and for how long, in seconds; and how far it is open, from 0 to 1.</summary>
    public FlowerAct Act { get; set; }
    public double For { get; set; }
    public double Open { get; set; }

    /// <summary>Where it belongs: the middle of the water the pad drifts on, where the queen sits, from where to where the crab runs.</summary>
    public double HomeX { get; set; }
    public double HomeY { get; set; }

    /// <summary>How much of it has happened: creatures come to the emberwort, songs sung back to the lilies.</summary>
    public int Count { get; set; }

    /// <summary>The lilies' song, two bits to a note, the first the lowest; and how many of its notes the player has sung back.</summary>
    public int Song { get; set; }
    public int Heard { get; set; }

    /// <summary>Which way the crab goes, −1 or 1, and how fast; the lily that sounded last, and how long ago that was.</summary>
    public int Way { get; set; } = 1;
    public double Fast { get; set; }
    public int Last { get; set; } = -1;
    public double Since { get; set; } = 9;
}
