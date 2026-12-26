// A note on the tavern's board (decision 0147), from the hour it is pinned up until what it asks for is done or whoever wrote it has gone: which wish it is, for how many, what it pays, and, once the player has said that they will do it, how far it has come. Tavern.Board.cs keeps them. Saved (Saves/TavernNotesJson.cs)
// and hashed (Tavern.Mixed): a new field goes into both.

using Game.Content;

namespace Game.Sim;

public sealed class TavernNote
{
    public required TavernWish Wish { get; init; }

    /// <summary>Which of the board's places it is pinned at, from 0.</summary>
    public required int Place { get; init; }

    /// <summary>How many are asked for; and the coins for it.</summary>
    public required int Count { get; init; }
    public required int Coins { get; init; }

    /// <summary>When it is taken down if nobody has taken it on, in hours since the first midnight.</summary>
    public required double Until { get; init; }

    /// <summary>For a place to be seen: where it lies in the world, in tiles.</summary>
    public (int X, int Y, int Wide, int High) At { get; init; }

    /// <summary>True once the player does it; and how many were struck down since then, or 1 when the place was seen. What is to be brought is counted in the bag instead.</summary>
    public bool Taken { get; set; }
    public int Done { get; set; }
}
