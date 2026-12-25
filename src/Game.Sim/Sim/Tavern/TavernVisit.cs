// The player's own part at the tavern (decision 0145): where they sit, what they have ordered and what stands before them, whom they talk with and what was said last, the bed they have paid for. One to a world, in TavernState. Saved (Saves/TavernVisitJson.cs)
// and hashed (Tavern.Mixed): a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class TavernVisit
{
    /// <summary>The place of AmberhollowPlan.Spots they sit at, or are on their way to or from; −1 for none. How long since they set out for it; how long since they got up from it, −1 while they have not; and where they stood before.</summary>
    public int Seat { get; set; } = -1;
    public double SeatFor { get; set; }
    public double OutFor { get; set; } = -1;
    public double FromX { get; set; }
    public double FromY { get; set; }

    /// <summary>What stands before them, how many times they can still take of it, and how long since they last did (−1 when that is over).</summary>
    public TavernServed Before { get; set; }
    public int Left { get; set; }
    public double TakesFor { get; set; } = -1;

    /// <summary>What they have ordered and not yet been brought; how long they have sat with nothing; and for how long nobody asks them again.</summary>
    public TavernServed Ordered { get; set; }
    public double Waits { get; set; }
    public double AskedFor { get; set; }

    /// <summary>The day of the last mug that was on the house.</summary>
    public int Treated { get; set; }

    /// <summary>Whom they talk with, nobody while None; which page of the talk that is; what was said last, its first letter how (TavernExchange.Mark); how long they have talked, and whether they have stood still since they began.</summary>
    public Folk With { get; set; }
    public TavernPage Page { get; set; }
    public string Says { get; set; } = "";
    public double TalksFor { get; set; }
    public bool Stood { get; set; }

    /// <summary>The game of dice they play with whoever they talk with; nothing while they play none.</summary>
    public DiceGame? Dice { get; set; }

    /// <summary>Until when the bed is theirs, in hours since the first midnight; and how long they have been asleep in it, −1 while they are not.</summary>
    public double RoomUntil { get; set; }
    public double SleepsFor { get; set; } = -1;

    /// <summary>For how much longer the whole house drinks to them.</summary>
    public double CheersFor { get; set; }

    /// <summary>The day they last patted the mole.</summary>
    public int Patted { get; set; }

    /// <summary>What they are to be given when this talk is over, and how many of each.</summary>
    public List<(ushort Item, int Count)> Gives { get; } = [];

    /// <summary>Which line of errands is spoken of, and which leaf of what is told (decision 0156).</summary>
    public int Line { get; set; }
    public int Leaf { get; set; }
}
