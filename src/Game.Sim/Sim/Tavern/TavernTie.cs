// What is between the player and somebody at the tavern (decision 0145): how often they have met, which of their stories were told, what the player has done for them. Saved and hashed with TavernState: a new field goes into both.

namespace Game.Sim;

public sealed class TavernTie
{
    /// <summary>How often they have talked; and the last day they did.</summary>
    public int Met { get; set; }
    public int Day { get; set; }

    /// <summary>Which of all they have to tell was told, a bit each (FolkWords.Chats).</summary>
    public uint Heard { get; set; }

    /// <summary>How many of their notes the player has seen to.</summary>
    public int Helped { get; set; }
}
