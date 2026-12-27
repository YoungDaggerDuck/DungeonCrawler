// Where along the shore a kind of find lies (FindKind.cs; decision 0168).

namespace Game.Content;

public enum FindLies
{
    /// <summary>On the strand's sand.</summary>
    Sand,

    /// <summary>In the shallows, where feet go in to the shins.</summary>
    Shallows,

    /// <summary>In a grotto (Game.Gen's Grottos): its chest, which is no line of the table, and whose squares are the grottos' own.</summary>
    Grotto,
}
