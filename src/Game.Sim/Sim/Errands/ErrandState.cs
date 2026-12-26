// How far one line of errands has come (Errands.cs; decision 0156). Saved (Saves/ErrandsJson.cs) and, but for whether it is shown, hashed (Errands.Mixed): a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class ErrandState
{
    public required ErrandLine Line { get; init; }

    /// <summary>Which of its errands is the next to be asked for, or is under way: as many as it has when all are done.</summary>
    public int Step { get; set; }

    /// <summary>True once the player has said that they will do it; and how far it has come, for what is counted as it is done.</summary>
    public bool Taken { get; set; }
    public int Done { get; set; }

    /// <summary>Where it leads, one to each of the errand's Leads; none until it is taken on.</summary>
    public ErrandPlace[] Places { get; set; } = [];

    /// <summary>True while it is shown at the corner of the screen. It decides nothing.</summary>
    public bool Shown { get; set; } = true;

    /// <summary>The errand there is now; nothing once all are done.</summary>
    public Errand? Now => Step < Line.Errands.Length ? Line.Errands[Step] : null;

    /// <summary>True once an errand of this line has been done, by its name: for whatever it has changed for good.</summary>
    public bool Past(string errand)
    {
        for (int k = 0; k < Step && k < Line.Errands.Length; k++)
            if (Line.Errands[k].Name == errand) return true;
        return false;
    }

    /// <summary>True when there is nothing more to it.</summary>
    public bool Over => Step >= Line.Errands.Length;

    /// <summary>Who takes what is asked for now.</summary>
    public Folk Taker => Now is { Taker: not Folk.None } now ? now.Taker : Line.Who;
}
