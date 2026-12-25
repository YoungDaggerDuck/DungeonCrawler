// What is between the player and somebody at the tavern (decision 0145): how often they have met, which of their stories were told, what the player has done for them. Saved and hashed with TavernState: a new field goes into both.

namespace Game.Sim;

public sealed class TavernTie
{
    /// <summary>How often they have talked; and the last day they did.</summary>
    public int Met { get; set; }
    public int Day { get; set; }

    /// <summary>Which of all they have to tell was told, a bit each (FolkWords.Chats).</summary>
    public uint Heard { get; set; }

    /// <summary>How many of their notes the player has seen to; and the day of the last.</summary>
    public int Helped { get; set; }
    public int HelpedOn { get; set; }

    /// <summary>How many games of dice they have played together, and how many of them, for coins, the player has won; how many of those on the last day they did (decision 0150).</summary>
    public int Played { get; set; }
    public int Beaten { get; set; }
    public int Lost { get; set; }
    public int LostOn { get; set; }

    /// <summary>Which of all they may ask for on the board they have asked for, a bit each (TavernWishes.Of); begun again once it is all of them.</summary>
    public uint Asked { get; set; }
}
