// The fight with the Stranger as it stands (Dare.cs; decision 0149): everything of it that decides what happens next, and so what a save holds (Saves/DareJson.cs) and a hash mixes (Dare.Mixed). There is none while he sits at his table and nobody sits across from him.

namespace Game.Sim;

public sealed class DareState
{
    public DareAct Act;

    /// <summary>Seconds in this act.</summary>
    public double For;

    /// <summary>Seconds since his wings opened: by it the fright goes through the house.</summary>
    public double Since;

    public required Stranger Him { get; init; }

    /// <summary>How many times he has been beaten before: he is a little quicker each time.</summary>
    public int Times;

    /// <summary>How many times he has come apart in this fight, which says what he does; which of his tricks is next; and how many sweeps are still to come in one breath.</summary>
    public int Part, Turn, Again;

    /// <summary>How long he hovers before the next trick; and for how long somebody has stood right under him.</summary>
    public double Rest, Near;

    /// <summary>To which side of them he goes round, 1 or −1.</summary>
    public double Side = 1;

    /// <summary>The way of what is under way, a length of 1; and from where to where he goes in a sweep.</summary>
    public double WayX, WayY = 1, FromX, FromY, ToX, ToY;

    /// <summary>Whether this sweep has met somebody.</summary>
    public bool Landed;

    public List<Raven> Ravens = [];
    public List<Quill> Quills = [];

    /// <summary>How long until the next raven dives.</summary>
    public double Dives;

    /// <summary>A mug on its way to the player, or on the floor; and how many have been thrown.</summary>
    public ThrownMug? Mug;
    public int Mugs;

    /// <summary>How long nobody has been in the hall to be gone for.</summary>
    public double Away;
}
